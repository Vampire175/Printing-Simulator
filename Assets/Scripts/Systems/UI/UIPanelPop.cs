using System.Collections;
using UnityEngine;

namespace VampireStudios.Systems.UI
{
    public enum UIPopStyle
    {
        Pop,
        Fade,
        Flash,
        SlideFromTop
    }

    /// <summary>
    /// Small enter animation for UI panels: pop, fade, flash or slide in.
    /// Plays every time the object is enabled, using unscaled time.
    /// </summary>
    public class UIPanelPop : MonoBehaviour
    {
        public UIPopStyle style = UIPopStyle.Pop;
        public float duration = 0.35f;
        public float delay = 0f;
        public float startScale = 0.7f;
        public float overshoot = 1.06f;
        public Vector2 slideOffset = new Vector2(0f, 60f);

        private RectTransform rt;
        private CanvasGroup group;
        private Vector3 baseScale;
        private Vector2 basePosition;
        private bool captured;
        private Coroutine routine;

        private void Awake()
        {
            Capture();
        }

        private void Capture()
        {
            if (captured) return;
            rt = transform as RectTransform;
            if (rt != null)
            {
                baseScale = rt.localScale;
                basePosition = rt.anchoredPosition;
            }
            group = GetComponent<CanvasGroup>();
            if (group == null) group = gameObject.AddComponent<CanvasGroup>();
            captured = true;
        }

        private void OnEnable()
        {
            Capture();
            if (rt == null) return;
            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(Play());
        }

        private void OnDisable()
        {
            if (routine != null)
            {
                StopCoroutine(routine);
                routine = null;
            }
            if (!captured || rt == null) return;
            rt.localScale = baseScale;
            rt.anchoredPosition = basePosition;
            if (group != null) group.alpha = 1f;
        }

        private IEnumerator Play()
        {
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);

            if (style == UIPopStyle.Fade || style == UIPopStyle.Flash)
            {
                if (group != null) group.alpha = 0f;
                float t = 0f;
                while (t < duration)
                {
                    t += Time.unscaledDeltaTime;
                    float k = Mathf.Clamp01(t / duration);
                    if (group != null)
                    {
                        float a = style == UIPopStyle.Flash ? Mathf.Clamp01(k * 2.2f) : k;
                        group.alpha = Mathf.SmoothStep(0f, 1f, a);
                    }
                    yield return null;
                }
                if (group != null) group.alpha = 1f;
                routine = null;
                yield break;
            }

            Vector3 fromScale = style == UIPopStyle.Pop ? baseScale * startScale : baseScale;
            Vector2 fromPos = style == UIPopStyle.SlideFromTop ? basePosition + slideOffset : basePosition;

            rt.localScale = fromScale;
            rt.anchoredPosition = fromPos;
            if (group != null) group.alpha = 0f;

            float time = 0f;
            while (time < duration)
            {
                time += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(time / duration);
                float ease = EaseOutBack(k, overshoot);
                rt.localScale = Vector3.LerpUnclamped(fromScale, baseScale, ease);
                rt.anchoredPosition = Vector2.LerpUnclamped(fromPos, basePosition, EaseOutCubic(k));
                if (group != null) group.alpha = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(k * 2f));
                yield return null;
            }

            rt.localScale = baseScale;
            rt.anchoredPosition = basePosition;
            if (group != null) group.alpha = 1f;
            routine = null;
        }

        private static float EaseOutCubic(float t)
        {
            t = 1f - Mathf.Clamp01(t);
            return 1f - t * t * t;
        }

        private static float EaseOutBack(float t, float overshoot)
        {
            t = Mathf.Clamp01(t);
            float c1 = 1.70158f * Mathf.Max(0f, overshoot - 1f) / 0.06f;
            float c3 = c1 + 1f;
            float u = t - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }
    }
}
