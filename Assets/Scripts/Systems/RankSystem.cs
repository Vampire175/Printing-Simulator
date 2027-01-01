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
                VampireStudios.Systems.GameJuice.Cheer("RANK UP!");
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