using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace VampireStudios.NPC
{
    // Sits on the Rank canvas. The rank comes from the points total, so it needs no save file.
    public class RankSystem : MonoBehaviour
    {
        [Serializable]
        public class Rank
        {
            public string name;
            public int pointsNeeded;
            public Color color = Color.white;
            public Sprite badge;
        }

        [SerializeField] private Text currentPointsText;
        [SerializeField] private Text maxPointsText;
        [SerializeField] private Image badgeImage;
        [SerializeField] private Text rankNameText;
        [SerializeField] private Rank[] ranks; // lowest first

        public int CurrentRank { get; private set; } = -1; // 0 = first entry (Bronze I)

        public int RankCount => ranks.Length;

        // Reads the points directly, so it works even before LateUpdate has run.
        public int RankNow() =>
            int.TryParse(currentPointsText.text, out int points) ? RankFor(points) : Mathf.Max(CurrentRank, 0);

        // ---- Filament unlocks: the number is the position in the ranks list (0 = Bronze I) ----
        private static readonly (string filament, int rank)[] filamentUnlocks =
        {
            ("PLA", 0),
            ("PLA+", 1),   // Bronze II
            ("ABS", 3),    // Silver I
            ("PETG", 6),   // Gold I
            ("TPU", 9),    // Platinum I
        };
        private static RankSystem instance;

        private static RankSystem Instance
        {
            get
            {
                if (!instance) instance = FindFirstObjectByType<RankSystem>(FindObjectsInactive.Include);
                return instance;
            }
        }

        private static int RequiredRank(string filament)
        {
            string name = (filament ?? "").Replace("%", "").Trim('\r', '\n', '\uFEFF', '\u200B', ' ');
            foreach (var unlock in filamentUnlocks)
                if (string.Equals(unlock.filament, name, StringComparison.OrdinalIgnoreCase)) return unlock.rank;
            return 0;   // filaments not listed above are always available
        }

        public static bool IsFilamentUnlocked(string filament) =>
            !Instance || Instance.RankNow() >= RequiredRank(filament);

        public static string FilamentRankName(string filament) =>
            Instance.ranks[Mathf.Min(RequiredRank(filament), Instance.ranks.Length - 1)].name.Trim();

        // Filaments that open up after rank "from", up to and including rank "to"
        private static string FilamentsUnlockedBetween(int from, int to)
        {
            string names = "";
            foreach (var unlock in filamentUnlocks)
                if (unlock.rank > from && unlock.rank <= to) names += (names == "" ? "" : ", ") + unlock.filament;
            return names;
        }

        // Shown on the end-of-day screen to give a reason to play the next day.
        public string NextRankTeaser()
        {
            if (!int.TryParse(currentPointsText.text, out int points)) return "";
            int next = RankFor(points) + 1;
            if (next >= ranks.Length) return "";
            string text = $"{ranks[next].pointsNeeded - points} points to {ranks[next].name}";
            var vip = VampireStudios.Player.TraceChallenge.VipShapes;
            string filament = FilamentsUnlockedBetween(next - 1, next);
            if (filament != "") text += $", which unlocks {filament} filament";
            if (next <= vip.Length) text += $"{(filament != "" ? " and" : ", which unlocks")} the {vip[next - 1]} VIP design";
            return text;
        }

        private int RankFor(int points)
        {
            int rank = 0;
            for (int i = 1; i < ranks.Length; i++)
                if (points >= ranks[i].pointsNeeded) rank = i;
            return rank;
        }

        private string shownPoints;
        private Vector3 badgeScale;

        private void Awake() => badgeScale = badgeImage.rectTransform.localScale;

        private void LateUpdate()
        {
            if (currentPointsText.text == shownPoints) return;
            shownPoints = currentPointsText.text;
            if (!int.TryParse(shownPoints, out int points) || ranks.Length == 0) return;

            int rank = RankFor(points);

            rankNameText.text = ranks[rank].name;
            rankNameText.color = ranks[rank].color;
            maxPointsText.text = rank + 1 < ranks.Length ? ranks[rank + 1].pointsNeeded.ToString() : "MAX";

            // Use this rank's badge, or the closest lower one if its slot is empty.
            for (int i = rank; i >= 0; i--)
            {
                if (ranks[i].badge == null) continue;
                badgeImage.sprite = ranks[i].badge;
                break;
            }

            if (CurrentRank >= 0 && rank > CurrentRank)
            {
                string unlocked = FilamentsUnlockedBetween(CurrentRank, rank);
                VampireStudios.Systems.GameJuice.Cheer(unlocked == "" ? "RANK UP!" : $"RANK UP! {unlocked} UNLOCKED");
 StopAllCoroutines();
                StartCoroutine(PopBadge());
            }
            CurrentRank = rank;
        }

        private IEnumerator PopBadge()
        {
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.6f)
            {
                badgeImage.rectTransform.localScale = badgeScale * (1f + 0.5f * Mathf.Sin(t * Mathf.PI));
                yield return null;
            }
            badgeImage.rectTransform.localScale = badgeScale;
        }
    }
}