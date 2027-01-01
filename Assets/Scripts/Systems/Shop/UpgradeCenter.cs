using System;
using UnityEngine;
using UnityEngine.UI;
using VampireStudios.Systems.Business;

namespace VampireStudios.Systems.Shop
{
    // The "Upgrades" computer app: second counter, worker training and security.
    public class UpgradeCenter : MonoBehaviour
    {
        [Serializable]
        public class Card
        {
            public Color accent;
            public Text title, level, labels, now, next, upNext, hint, buttonText;
            public Image[] pips;
            public Button button;
        }

        private static readonly Color Dim = new Color(1f, 1f, 1f, 0.16f);
        private static readonly Color Muted = new Color(0.65f, 0.7f, 0.8f);
        private static readonly Color Alert = new Color(1f, 0.82f, 0.25f);

        [SerializeField] private ShopExpansion expansion;
        [SerializeField] private RectTransform content;
        [SerializeField] private Text alertText;
        [SerializeField] private Card counter, worker, security;

        private float nextCheck;

        private void Awake()
        {
            counter.button.onClick.AddListener(() => { expansion.Buy(); Refresh(); });
            worker.button.onClick.AddListener(() => { BusinessManager.instance.UpgradeWorker(); Refresh(); });
            security.button.onClick.AddListener(() => { BusinessManager.instance.BuySecurity(); Refresh(); });
        }

        private void OnEnable() => nextCheck = 0f;

        private void Update()
        {
            // The design is 800x450; shrink it to fit wider phone screens.
            Rect area = ((RectTransform)transform).rect;
            content.localScale = Vector3.one * Mathf.Min(area.width / 800f, area.height / 450f);

            if (Time.unscaledTime >= nextCheck) Refresh();
        }

        private void Refresh()
        {
            nextCheck = Time.unscaledTime + 0.25f;
            var b = BusinessManager.instance;
            if (!b || b.data == null || !expansion) return;

            int threat = b.data.threatTier;
            var thief = b.Thief(threat);
            alertText.text = thief == null
                ? "No thief rumours for tonight."
                : $"Thief alert tonight: a {thief.name} takes {thief.lootPercent}% of your cash.";
            alertText.color = thief == null ? Muted : Alert;

            string tutorial = TutorialSystem.isTutorialFinished ? null : "Finish the tutorial first";
            bool owned = ShopExpansion.IsOwned;

            // Second counter
            var current = b.CurrentWorker;
            string built = $"2\n2\n${current.dailyWage}";
            Show(counter, owned ? "Open" : "Not built", owned ? 1 : 0, 1,
                 "Counters\nPrinters\nWage a day",
                 owned ? built : "1\n1\n$0",
                 owned ? "-\n-\n-" : built,
                 owned ? "Your worker is serving" : "Adds a worker who sells",
                 owned ? -1 : expansion.Price, "Build", "Built", tutorial);

            // Worker
            var trained = b.NextWorker;
            Show(worker, owned ? current.name : "Not hired",
                 owned ? Array.IndexOf(b.workerTiers, current) + 1 : 0, b.workerTiers.Length,
                 "Accuracy\nUnhappy\nWage a day",
                 $"{current.AverageAccuracy}%\n{current.UnhappyPercent}%\n${current.dailyWage}",
                 trained == null ? "-\n-\n-" : $"{trained.AverageAccuracy}%\n{trained.UnhappyPercent}%\n${trained.dailyWage}",
                 trained == null ? "Best worker there is" : $"Next: {trained.name}",
                 trained == null ? -1 : trained.upgradeCost, "Train", "Max level",
                 owned ? tutorial : "Build the counter first");

            // Security
            int level = Mathf.Min(b.data.securityLevel, b.securityTiers.Length);
            var better = b.NextSecurity;
            Show(security, level == 0 ? "Unprotected" : b.securityTiers[level - 1].name, level, b.securityTiers.Length,
                 "Stops up to\nLoot saved\nCatch tonight",
                 $"{(level == 0 ? "none" : "Lv " + level)}\n{level * b.lootCutPerSecurityLevel}%\n{Chance(b, thief, threat, level)}",
                 better == null ? "-\n-\n-"
                     : $"Lv {level + 1}\n{(level + 1) * b.lootCutPerSecurityLevel}%\n{Chance(b, thief, threat, level + 1)}",
                 better == null ? "Fully protected" : $"Next: {better.name}",
                 better == null ? -1 : better.cost, "Install", "Max level", tutorial);
        }

        private static string Chance(BusinessManager b, ThiefTier thief, int threat, int securityLevel) =>
            thief == null ? "-" : $"{Mathf.RoundToInt(b.CatchChance(threat, securityLevel) * 100)}%";

        // cost below 0 means there is nothing left to buy.
        private static void Show(Card c, string title, int filled, int max, string labels, string now, string next,
                                 string upNext, int cost, string verb, string done, string locked)
        {
            c.title.text = title;
            c.level.text = $"Level {filled} of {max}";
            for (int i = 0; i < c.pips.Length; i++) c.pips[i].color = i < filled ? c.accent : Dim;
            c.labels.text = labels;
            c.now.text = now;
            c.next.text = next;
            c.upNext.text = upNext;

            bool finished = cost < 0;
            int missing = cost - CurrencySystem.coins;
            c.buttonText.text = finished ? done : locked != null ? "Locked" : $"{verb} for ${cost}";
            c.hint.text = finished ? "" : locked ?? (missing > 0 ? $"You need ${missing} more" : "");
            c.button.interactable = !finished && locked == null && missing <= 0;
        }
    }
}
