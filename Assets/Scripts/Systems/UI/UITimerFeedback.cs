using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VampireStudios.Systems.UI
{
    /// <summary>
    /// Turns the order timer bar from green to red as time runs out, and pulses a warning when low.
    /// </summary>
    public class UITimerFeedback : MonoBehaviour
    {
        public Slider slider;
        public Image fillImage;
        public RectTransform pulseTarget;

        private Vector3 baseScale = Vector3.one;
        private Color green = new Color(0.25f, 0.9f, 0.4f, 1f);
        private Color yellow = new Color(1f, 0.85f, 0.25f, 1f);
        private Color red = new Color(1f, 0.25f, 0.2f, 1f);

        private void Awake()
        {
            if (pulseTarget != null) baseScale = pulseTarget.localScale;
        }

        private void OnDisable()
        {
            if (pulseTarget != null) pulseTarget.localScale = baseScale;
        }

        private void Update()
        {
            if (slider == null) return;
            if (!slider.gameObject.activeInHierarchy)
            {
                if (pulseTarget != null) pulseTarget.localScale = baseScale;
                return;
            }

            float max = Mathf.Max(0.0001f, slider.maxValue);
            float ratio = Mathf.Clamp01(slider.value / max);

            if (fillImage != null)
            {
                Color c = ratio > 0.5f
                    ? Color.Lerp(yellow, green, (ratio - 0.5f) * 2f)
                    : Color.Lerp(red, yellow, ratio * 2f);
                fillImage.color = c;
            }

            if (pulseTarget != null)
            {
                if (ratio < 0.25f)
                {
                    float wave = Mathf.Sin(Time.unscaledTime * 10f);
                    pulseTarget.localScale = baseScale * (1f + wave * 0.08f);
                }
                else
                {
                    pulseTarget.localScale = baseScale;
                }
            }
        }
    }
}
