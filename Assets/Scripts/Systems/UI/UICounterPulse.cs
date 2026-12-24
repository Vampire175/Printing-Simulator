using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VampireStudios.Systems.UI
{
    /// <summary>
    /// Watches a number label and pops / flashes it whenever the value changes (coins, rank).
    /// </summary>
    public class UICounterPulse : MonoBehaviour
    {
        public Text legacyText;
        public TMP_Text tmpText;
        public RectTransform pulseTarget;
        public RectTransform bounceTarget;
        public float popScale = 1.25f;
        public float duration = 0.38f;
        public Color flashColor = new Color(1f, 0.9f, 0.35f, 1f);
        public float bounceAngle = 18f;

        private string lastValue;
        private float elapsed = -1f;
        private Vector3 targetBaseScale = Vector3.one;
        private Quaternion targetBaseRot = Quaternion.identity;
        private Color baseColor = Color.white;
        private Graphic textGraphic;
        private bool initialized;

        private void Start()
        {
            Initialize();
        }

        private void Initialize()
        {
            if (initialized) return;
            initialized = true;
            if (pulseTarget != null) targetBaseScale = pulseTarget.localScale;
            if (bounceTarget != null) targetBaseRot = bounceTarget.localRotation;
            textGraphic = legacyText != null ? (Graphic)legacyText : tmpText;
            if (textGraphic != null) baseColor = textGraphic.color;
            lastValue = ReadValue();
        }

        private string ReadValue()
        {
            if (legacyText != null) return legacyText.text;
            if (tmpText != null) return tmpText.text;
            return null;
        }

        private void OnDisable()
        {
            if (pulseTarget != null) pulseTarget.localScale = targetBaseScale;
            if (bounceTarget != null) bounceTarget.localRotation = targetBaseRot;
            if (textGraphic != null) textGraphic.color = baseColor;
            elapsed = -1f;
        }

        private void Update()
        {
            if (!initialized) Initialize();

            string now = ReadValue();
            if (now != null && now != lastValue)
            {
                lastValue = now;
                elapsed = 0f;
            }

            float t = elapsed < 0f ? 1f : Mathf.Clamp01(elapsed / duration);

            if (pulseTarget != null)
            {
                float pop = elapsed < 0f ? 0f : Mathf.Sin(Mathf.Clamp01(elapsed / duration) * Mathf.PI) * (popScale - 1f);
                pulseTarget.localScale = targetBaseScale * (1f + pop);
            }

            if (bounceTarget != null)
            {
                float angle = elapsed < 0f ? 0f : Mathf.Sin(t * Mathf.PI * 2f) * (1f - t) * bounceAngle;
                bounceTarget.localRotation = targetBaseRot * Quaternion.Euler(0f, 0f, angle);
            }

            if (textGraphic != null)
            {
                float flash = elapsed < 0f ? 0f : Mathf.Sin(t * Mathf.PI);
                textGraphic.color = Color.Lerp(baseColor, flashColor, flash);
            }

            if (elapsed >= 0f)
            {
                elapsed += Time.unscaledDeltaTime;
                if (elapsed >= duration) elapsed = -1f;
            }
        }
    }
}
