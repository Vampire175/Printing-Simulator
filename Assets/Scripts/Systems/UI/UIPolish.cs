using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VampireStudios.Systems.UI
{
    /// <summary>
    /// Adds life to the HUD: panel enter animations, button feel, coin / rank pops,
    /// timer color feedback and small breathing hints. Attach to the "---UI---" root.
    /// </summary>
    public class UIPolish : MonoBehaviour
    {
        private void Awake()
        {
            SetupPanels();
            SetupButtons();
            SetupCounters();
            SetupTimer();
            SetupHints();
        }

        private void SetupPanels()
        {
            // Order card: two images pop in with a small stagger
            SetPop(Find("Order Info/Image (1)"), UIPopStyle.Pop, 0.72f, 0.38f, 0f, 1.07f);
            SetPop(Find("Order Info/Image"), UIPopStyle.Pop, 0.72f, 0.34f, 0.06f, 1.07f);

            // Wait timer panel pops up from the bottom
            SetPop(Find("Timer/Bg"), UIPopStyle.Pop, 0.7f, 0.34f, 0f, 1.06f);

            // Full screen mood overlays flash in
            SetPop(Find("AngryPanel/Panel"), UIPopStyle.Flash, 1f, 0.42f, 0f, 1f);
            SetPop(Find("HappyPanel/Panel"), UIPopStyle.Flash, 1f, 0.45f, 0f, 1f);

            // End of day screen fades in smoothly
            SetPop(Find("Day End/Panel"), UIPopStyle.Fade, 1f, 0.5f, 0f, 1f);

            // Always-on HUD pieces slide in at game start
            SetPop(Find("Currency/Bg"), UIPopStyle.SlideFromTop, 1f, 0.45f, 0.15f, 1.05f, new Vector2(0f, 70f));
            SetPop(Find("Rank/Bg"), UIPopStyle.SlideFromTop, 1f, 0.45f, 0.28f, 1.05f, new Vector2(0f, 70f));
            SetPop(Find("TIME/BG"), UIPopStyle.SlideFromTop, 1f, 0.45f, 0.4f, 1.05f, new Vector2(0f, 70f));
        }

        private void SetupButtons()
        {
            foreach (var button in GetComponentsInChildren<Button>(true))
            {
                if (button.GetComponent<UIButtonJuice>() == null)
                    button.gameObject.AddComponent<UIButtonJuice>();
            }
        }

        private void SetupCounters()
        {
            var currencyBg = Find("Currency/Bg");
            if (currencyBg != null)
            {
                var counter = currencyBg.gameObject.AddComponent<UICounterPulse>();
                counter.legacyText = FindComponent<Text>(currencyBg, "Current Points");
                counter.pulseTarget = FindRect(currencyBg, "Current Points");
                counter.bounceTarget = FindRect(currencyBg, "Image");
                counter.popScale = 1.25f;
                counter.flashColor = new Color(1f, 0.92f, 0.4f, 1f);
            }

            var rankBg = Find("Rank/Bg");
            if (rankBg != null)
            {
                var counter = rankBg.gameObject.AddComponent<UICounterPulse>();
                counter.legacyText = FindComponent<Text>(rankBg, "Current Points");
                counter.pulseTarget = FindRect(rankBg, "Medal Bg");
                counter.bounceTarget = FindRect(rankBg, "Medal");
                counter.popScale = 1.3f;
                counter.bounceAngle = 16f;
                counter.flashColor = new Color(0.6f, 1f, 0.55f, 1f);
            }
        }

        private void SetupTimer()
        {
            var timerBg = Find("Timer/Bg");
            if (timerBg == null) return;
            var slider = timerBg.GetComponentInChildren<Slider>(true);
            if (slider == null) return;

            var feedback = slider.gameObject.AddComponent<UITimerFeedback>();
            feedback.slider = slider;
            var fill = FindTransform(timerBg, "Slider/Image");
            if (fill != null) feedback.fillImage = fill.GetComponent<Image>();
            feedback.pulseTarget = FindRect(timerBg, "Text (TMP)");
        }

        private void SetupHints()
        {
            // Tutorial hint gently pulses so the player notices it
            var tutorialText = Find("Tutorial/Text (TMP)");
            if (tutorialText != null)
            {
                var pulse = tutorialText.gameObject.AddComponent<UIPulse>();
                pulse.scaleAmplitude = 0.05f;
                pulse.speed = 3.2f;
            }

            // Crosshair softly breathes
            var crosshair = FindDeep(transform, "CrossHair");
            if (crosshair != null)
            {
                var pulse = crosshair.gameObject.AddComponent<UIPulse>();
                pulse.scaleAmplitude = 0.07f;
                pulse.speed = 1.8f;
            }

            // Interact prompt pulses
            var interact = FindDeep(transform, "Interact");
            if (interact != null)
            {
                var pulse = interact.gameObject.AddComponent<UIPulse>();
                pulse.scaleAmplitude = 0.06f;
                pulse.speed = 4.2f;
            }
        }

        private void SetPop(Transform target, UIPopStyle style, float startScale, float duration, float delay, float overshoot, Vector2? slideOffset = null)
        {
            if (target == null) return;
            var pop = target.GetComponent<UIPanelPop>();
            if (pop == null) pop = target.gameObject.AddComponent<UIPanelPop>();
            pop.style = style;
            pop.startScale = startScale;
            pop.duration = duration;
            pop.delay = delay;
            pop.overshoot = overshoot;
            if (slideOffset.HasValue) pop.slideOffset = slideOffset.Value;
        }

        private Transform Find(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            var parts = path.Split('/');
            Transform current = transform;
            for (int i = 0; i < parts.Length; i++)
            {
                current = FindDirectChild(current, parts[i]);
                if (current == null) return null;
            }
            return current;
        }

        private static Transform FindDirectChild(Transform parent, string name)
        {
            if (parent == null) return null;
            for (int i = 0; i < parent.childCount; i++)
            {
                var child = parent.GetChild(i);
                if (child.name == name) return child;
            }
            return null;
        }

        private static Transform FindTransform(Transform root, string path)
        {
            if (root == null) return null;
            var parts = path.Split('/');
            Transform current = root;
            for (int i = 0; i < parts.Length; i++)
            {
                current = FindDirectChild(current, parts[i]);
                if (current == null) return null;
            }
            return current;
        }

        private static RectTransform FindRect(Transform root, string path)
        {
            var t = FindTransform(root, path);
            return t as RectTransform;
        }

        private static T FindComponent<T>(Transform root, string path) where T : Component
        {
            var t = FindTransform(root, path);
            return t != null ? t.GetComponent<T>() : null;
        }

        private static Transform FindDeep(Transform root, string name)
        {
            if (root == null) return null;
            for (int i = 0; i < root.childCount; i++)
            {
                var child = root.GetChild(i);
                if (child.name == name) return child;
                var found = FindDeep(child, name);
                if (found != null) return found;
            }
            return null;
        }
    }
}
