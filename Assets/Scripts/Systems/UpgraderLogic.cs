using System;
using TMPro;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.RemoteConfig;
using UnityEngine;
using UnityEngine.UI;

namespace VampireStudios.Systems
{
    public class UpgraderLogic : MonoBehaviour
    {
        // The value is also the index passed to Printer.UpgradePrinter().
        private enum UpgradeType { Time = 0, Quality = 1 }

        private struct UserAttributes { }
        private struct AppAttributes { }

        private const int MaxUpgrades = Printer.MaxLevel; // first pip is the base level
        private const float ServicesTimeout = 10f;      // seconds

        [SerializeField] private Printer printer;
        [SerializeField] private Button upgradeTimeButton, upgradeQualityButton, yes;
        [SerializeField] private RawImage time1, time2, quality1, quality2;

        [Header("Confirmation popup")]
        [Tooltip("Optional. Found automatically next to the Yes button if left empty.")]
        [SerializeField] private TMP_Text confirmText;
        [SerializeField] private Color ownedColor = new Color(0f, 1f, 0.063f, 1f);

        [Header("Fallback prices (used if Remote Config is unavailable)")]
        [SerializeField] private int[] timePrices = { 30, 60 };
        [SerializeField] private int[] qualityPrices = { 30, 60 };

        // Remote Config keys: index 0 = level 2, index 1 = level 3
        private static readonly string[] TimeKeys =
            { "printer_time_price_level_2", "printer_time_price_level_3" };
        private static readonly string[] QualityKeys =
            { "printer_quality_price_level_2", "printer_quality_price_level_3" };

        private GameObject confirmPanel;
        private RawImage[] timePips, qualityPips;
        private Color[] timeLockedColors, qualityLockedColors;
        private UpgradeType? pending;
        private int pendingPrice;
        private bool pricesLoaded, pricesLoading;

        private void Awake()
        {
            if (!upgradeTimeButton || !upgradeQualityButton || !yes ||
                !time1 || !time2 || !quality1 || !quality2)
            {
                Debug.LogError($"{nameof(UpgraderLogic)}: assign all buttons and images in the Inspector.", this);
                enabled = false;
                return;
            }

            confirmPanel = yes.transform.parent.gameObject;
            if (!confirmText)
                confirmText = confirmPanel.GetComponentInChildren<TMP_Text>(true);

            timePips = new[] { time1, time2 };
            qualityPips = new[] { quality1, quality2 };
            timeLockedColors = new[] { time1.color, time2.color };
            qualityLockedColors = new[] { quality1.color, quality2.color };

            upgradeTimeButton.onClick.AddListener(UpgradePrinterTime);
            upgradeQualityButton.onClick.AddListener(UpgradePrinterQuality);
            yes.onClick.AddListener(ConfirmUpgrade);
        }

        private void OnDestroy()
        {
            if (upgradeTimeButton) upgradeTimeButton.onClick.RemoveListener(UpgradePrinterTime);
            if (upgradeQualityButton) upgradeQualityButton.onClick.RemoveListener(UpgradePrinterQuality);
            if (yes) yes.onClick.RemoveListener(ConfirmUpgrade);
        }

        private void OnEnable()
        {
            CloseConfirmation();
            Refresh();
            LoadPrices();
        }

        public void SetPrinter(Printer newPrinter)
        {
            printer = newPrinter;
            if (!isActiveAndEnabled) return;

            CloseConfirmation();
            Refresh();
        }

        public void UpgradePrinterTime() => AskConfirmation(UpgradeType.Time);

        public void UpgradePrinterQuality() => AskConfirmation(UpgradeType.Quality);

        private void AskConfirmation(UpgradeType type)
        {
            if (!isActiveAndEnabled) return;

            if (!printer)
            {
                Debug.LogWarning($"{nameof(UpgraderLogic)}: no printer assigned.", this);
                CloseConfirmation();
                return;
            }

            int level = GetLevel(type);
            if (level >= MaxUpgrades)
            {
                CloseConfirmation();
                Refresh();
                return;
            }

            pendingPrice = GetPrice(type, level);

            if (CurrencySystem.coins < pendingPrice)
            {
                pending = null;     // Yes only closes the popup
                ShowPopup($"Not enough money. You need ${pendingPrice}.");
                return;
            }

            pending = type;
            ShowPopup($"Do you want to upgrade printer {type.ToString().ToLower()} at ${pendingPrice}?");
        }

        private void ShowPopup(string message)
        {
            if (confirmText) confirmText.text = message;
            confirmPanel.SetActive(true);
        }

        private void ConfirmUpgrade()
        {
            if (pending == null) return;    // guards against double clicks

            UpgradeType type = pending.Value;
            int price = pendingPrice;
            CloseConfirmation();

            if (!printer)
            {
                Debug.LogWarning($"{nameof(UpgraderLogic)}: printer was removed before upgrading.", this);
                return;
            }

            if (GetLevel(type) >= MaxUpgrades) return;

            if (!CurrencySystem.instance)
            {
                Debug.LogError($"{nameof(UpgraderLogic)}: no CurrencySystem in the scene.", this);
                return;
            }

            // The balance may have changed while the popup was open.
            if (CurrencySystem.coins < price) return;

            bool upgraded;
            try
            {
                upgraded = printer.UpgradePrinter((int)type);
            }
            catch (Exception e)
            {
                // Nothing is charged if the upgrade fails.
                Debug.LogException(e, this);
                return;
            }

            if (!upgraded) return;

            Refresh();

            // Money is deducted here, only after a successful upgrade.
            CurrencySystem.instance.UpdateCoins(-price);
        }

        private void CloseConfirmation()
        {
            pending = null;
            if (confirmPanel) confirmPanel.SetActive(false);
        }

        private int GetLevel(UpgradeType type)
        {
            if (!printer) return 0;

            return type == UpgradeType.Time ? printer.TimeLevel : printer.QualityLevel;
        }

        private int GetPrice(UpgradeType type, int level)
        {
            int[] fallback = type == UpgradeType.Time ? timePrices : qualityPrices;
            string key = type == UpgradeType.Time ? TimeKeys[level] : QualityKeys[level];
            int price = fallback != null && level < fallback.Length ? fallback[level] : 30;

            if (pricesLoaded && RemoteConfigService.Instance.appConfig.HasKey(key))
                price = RemoteConfigService.Instance.appConfig.GetInt(key, price);

            return Mathf.Max(0, price);
        }

        private void Refresh()
        {
            if (timePips == null) return;

            RefreshRow(UpgradeType.Time, timePips, timeLockedColors, upgradeTimeButton);
            RefreshRow(UpgradeType.Quality, qualityPips, qualityLockedColors, upgradeQualityButton);
        }

        private void RefreshRow(UpgradeType type, RawImage[] pips, Color[] lockedColors, Button button)
        {
            int level = GetLevel(type);

            for (int i = 0; i < pips.Length; i++)
                pips[i].color = i < level ? ownedColor : lockedColors[i];

            button.interactable = printer && level < MaxUpgrades;
        }

        private async void LoadPrices()
        {
            if (pricesLoaded || pricesLoading) return;
            pricesLoading = true;

            try
            {
                // Waits for your service initializer / login to finish.
                float deadline = Time.realtimeSinceStartup + ServicesTimeout;
                while (UnityServices.State != ServicesInitializationState.Initialized ||
                       !AuthenticationService.Instance.IsSignedIn)
                {
                    if (Time.realtimeSinceStartup > deadline)
                        throw new TimeoutException("Unity Services not initialized or player not signed in.");

                    await Awaitable.NextFrameAsync(destroyCancellationToken);
                }

                await RemoteConfigService.Instance.FetchConfigsAsync(new UserAttributes(), new AppAttributes());
                if (this == null) return;

                pricesLoaded = true;
            }
            catch (OperationCanceledException)
            {
                // Object was destroyed while loading.
            }
            catch (Exception e)
            {
                Debug.LogWarning($"{nameof(UpgraderLogic)}: using fallback prices. {e.Message}", this);
            }
            finally
            {
                pricesLoading = false;
            }
        }
    }
}