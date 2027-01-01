using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VampireStudios.Systems.Data;
using VampireStudios.Systems.SaveAndReadFiles;

namespace VampireStudios.Systems.Shop
{
    public class PriceManager : MonoBehaviour
    {
        // Remove 'static' to prevent data persistence issues
        private static Dictionary<string, int> filamentPrices = new Dictionary<string, int>();

        [SerializeField] private Button pla, plaplus, abs, petg, tpu;
        [SerializeField] private TextMeshProUGUI plaprice, plaplusprice, absprice, petgprice, tpuprice;

        // Filament definitions for cleaner code
        private static readonly string[][] FilamentData = new[]
        {
            new[] { "PLA", "PLA.vmbin" },
            new[] { "PLA+", "PLA+.vmbin" },
            new[] { "ABS", "ABS.vmbin" },
            new[] { "PETG", "PETG.vmbin" },
            new[] { "TPU", "TPU.vmbin" }
        };

        private const int DEFAULT_PRICE = 6;
        private const int INVALID_PRICE = -1;

        void Awake()
        {
            // Ensure directory and files exist
            EnsureStoreDataDirectoryAndFiles();
        }

        private void EnsureStoreDataDirectoryAndFiles()
        {
            if (!Directory.Exists(AllPaths.storeData))
            {
                Directory.CreateDirectory(AllPaths.storeData);
            }

            // Create default price files if missing
            foreach (var filament in FilamentData)
            {
                string filePath = Path.Combine(AllPaths.storeData, filament[1]);
                if (!File.Exists(filePath))
                {
                    try
                    {
                        SaveFiles.Save(DEFAULT_PRICE.ToString(), filePath);
                    }
                    catch (System.Exception ex)
                    {
                        Debug.LogError($"Failed to create default price file {filament[0]}: {ex.Message}");
                    }
                }
            }
        }

        private void Start()
        {
            InitializePrices();
            RegisterButtonListeners();
        }


        string CleanString(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            return input
                        .Replace("%", "")
                        .Replace("\r", "")
                        .Replace("\n", "")
                        .Trim('\uFEFF', '\u200B', ' ');
        }


        private void RegisterButtonListeners()
        {
            pla.onClick.AddListener(() => SafeAddFilamentPrice("PLA", plaprice));
            plaplus.onClick.AddListener(() => SafeAddFilamentPrice("PLA+", plaplusprice));
            abs.onClick.AddListener(() => SafeAddFilamentPrice("ABS", absprice));
            petg.onClick.AddListener(() => SafeAddFilamentPrice("PETG", petgprice));
            tpu.onClick.AddListener(() => SafeAddFilamentPrice("TPU", tpuprice));
        }

        private void InitializePrices()
        {
            // FIX #2: Clear before adding to prevent duplicate key exceptions
            filamentPrices.Clear();

            foreach (var filament in FilamentData)
            {
                string filamentName = filament[0];
                string filePath = Path.Combine(AllPaths.storeData, filament[1]);

                // FIX #3: Validate file data before parsing
                try
                {
                    string data = ReadFiles.Load(filePath);

                    if (string.IsNullOrWhiteSpace(data))
                    {
                        Debug.LogWarning($"Price file for {filamentName} is empty, using default: {DEFAULT_PRICE}");
                        filamentPrices[filamentName] = DEFAULT_PRICE;
                        continue;
                    }

                    if (int.TryParse(data.Trim(), out int price) && price > 0)
                    {
                        filamentPrices[filamentName] = price;
                    }
                    else
                    {
                        Debug.LogWarning($"Invalid price data for {filamentName}: '{data}', using default: {DEFAULT_PRICE}");
                        filamentPrices[filamentName] = DEFAULT_PRICE;
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Failed to load price for {filamentName}: {ex.Message}");
                    filamentPrices[filamentName] = DEFAULT_PRICE;
                }
            }
        }

        /// <summary>
        /// Gets the price for a filament. Returns -1 if not found.
        /// </summary>
        

        public static int GetPrice(string filamentName)
        {
            if (string.IsNullOrWhiteSpace(filamentName))
            {
                Debug.LogWarning("Filament name cannot be null or empty");
                return INVALID_PRICE;
            }

            if (filamentPrices.TryGetValue(filamentName, out int price))
            {
                return price;
            }
            else
            {
                Debug.LogWarning($"Filament '{filamentName}' not found in price list");
                return INVALID_PRICE;
            }
        }

        /// <summary>
        /// Safely adds/updates a filament price with UI text validation.
        /// </summary>
        private void SafeAddFilamentPrice(string filamentName, TextMeshProUGUI priceUI)
        {
            // FIX #4: Validate UI text before parsing
            if (priceUI == null)
            {
                Debug.LogError($"Price UI for {filamentName} is not assigned");
                return;
            }

            string priceText = CleanString(priceUI.text.Trim());

            if (!int.TryParse(priceText, out int price))
            {
                Debug.LogError($"Invalid price format for {filamentName}: '{priceText}' is not a number");
                return;
            }

            if (price <= 0)
            {
                Debug.LogWarning($"Price for {filamentName} must be positive. Got: {price}");
                return;
            }

            AddFilamentPrice(filamentName, price);
        }

        /// <summary>
        /// Updates a filament price and saves it to file.
        /// </summary>
        public void AddFilamentPrice(string filamentName, int price)
        {
            if (string.IsNullOrWhiteSpace(filamentName))
            {
                Debug.LogError("Filament name cannot be null or empty");
                return;
            }

            if (price <= 0)
            {
                Debug.LogError($"Price must be positive for {filamentName}. Got: {price}");
                return;
            }

            if (!filamentPrices.ContainsKey(filamentName))
            {
                Debug.LogWarning($"Filament '{filamentName}' not found in price list");
                return;
            }

            try
            {
                // Update in-memory dictionary
                filamentPrices[filamentName] = price;

                // Save to file using Path.Combine for cross-platform compatibility (FIX #5)
                string filePath = Path.Combine(AllPaths.storeData, $"{filamentName}.vmbin");
                SaveFiles.Save(price.ToString(), filePath);

                Logger.Log($"Price updated for {filamentName}: {price}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to save price for {filamentName}: {ex.Message}");
                // Revert in-memory change if file save fails
                InitializePrices();
            }
        }

        private float nextCheck;
 private void Update() {
 if (Time.unscaledTime < nextCheck) return;
 nextCheck = Time.unscaledTime + 0.25f;
            List<WaitingBox> waitingBoxes = new List<WaitingBox>(FindObjectsOfType<WaitingBox>());
            bool anyOccupied = false;
            foreach (var box in waitingBoxes)
            {
                if (box.isOccupied)
                {
                    anyOccupied = true;
                    break;
                }
            }

            if (anyOccupied)
            {
                pla.interactable = false;
                plaplus.interactable = false;
                abs.interactable = false;
                petg.interactable = false;
                tpu.interactable = false;//Do not allow changing prices while waiting boxes are occupied
            }
            else {                 pla.interactable = true;
                plaplus.interactable = true;
                abs.interactable = true;
                petg.interactable = true;
                tpu.interactable = true;
            }
        }
    }
}