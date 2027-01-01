using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace VampireStudios.Systems
{
    // Creates itself in any scene with a CurrencySystem. No Inspector setup needed.
    public class GameJuice : MonoBehaviour
    {
        static GameJuice i;
        Transform root; Text hud; Image flash; Font font; int combo;
        static int Level => PlayerPrefs.GetInt("GoalLevel", 0);
        static int Done => PlayerPrefs.GetInt("GoalDone", 0);
        static int Target => 3 + Mathf.Min(Level, 7);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Hook() { SceneManager.sceneLoaded -= Loaded; SceneManager.sceneLoaded += Loaded; }

        static void Loaded(Scene s, LoadSceneMode m)
        {
            if (!FindFirstObjectByType<CurrencySystem>() || i) return;
            new GameObject("GameJuice").AddComponent<GameJuice>();
            var ui = GameObject.Find("---UI---");
            if (ui && !ui.GetComponent<UI.UIPolish>()) ui.AddComponent<UI.UIPolish>();
        }

        void Awake()
        {
            i = this;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var c = gameObject.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 3278;
            var scale = gameObject.AddComponent<CanvasScaler>();
            scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scale.referenceResolution = new Vector2(1920, 1080); scale.matchWidthOrHeight = 0.5f;
            root = transform;
            flash = Box(Vector2.zero, new Vector2(4000, 3000), Color.clear);
            hud = Label("", new Vector2(0, -140), 30, Color.white);
            hud.rectTransform.anchorMin = hud.rectTransform.anchorMax = new Vector2(0.5f, 1);
            Hud();
        }

        void Hud() => hud.text = $"Goal {Done}/{Target} customers" + (combo > 1 ? $"   •   Streak x{combo}" : "");

        Image Box(Vector2 pos, Vector2 size, Color color)
        {
            var img = new GameObject("fx").AddComponent<Image>();
            img.transform.SetParent(root, false);
            img.raycastTarget = false; img.color = color;
            img.rectTransform.anchoredPosition = pos; img.rectTransform.sizeDelta = size;
            return img;
        }

        Text Label(string msg, Vector2 pos, int size, Color color)
        {
            var t = new GameObject("text").AddComponent<Text>();
            t.transform.SetParent(root, false);
            t.font = font; t.text = msg; t.fontSize = size; t.color = color;
            t.fontStyle = FontStyle.Bold; t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
            t.gameObject.AddComponent<Outline>().effectDistance = new Vector2(3, -3);
            t.rectTransform.anchoredPosition = pos;
            return t;
        }

        public static void Cheer(string msg)
        {
            if (!i) return;
            i.StartCoroutine(i.Float(msg, new Vector2(0, 180), 56, Color.cyan));
            i.Burst(25);
        }

        // Hides the goal line while a full-screen window is open.
        public static void ShowGoal(bool show)
        {
            if (i && i.hud) i.hud.enabled = show;
        }

        // A message without confetti, for bad or neutral news.
        public static void Notice(string msg)
        {
            if (i) i.StartCoroutine(i.Float(msg, new Vector2(0, 300), 34, new Color(1f, 0.6f, 0.2f)));
        }

        // Stays on screen for as long as the panel is open.
        public static void ShowTomorrow(GameObject panel, string rankTeaser)
        {
            if (!i || !panel) return;
            string msg = $"TOMORROW: {Mathf.Max(1, Target - Done)} more customers for your goal bonus";
            if (!string.IsNullOrEmpty(rankTeaser)) msg += "\n" + rankTeaser;
            // The day summary draws above every other canvas, so the text has to be inside it.
            var label = i.Label(msg, Vector2.zero, 14, Color.cyan);
            label.transform.SetParent(panel.transform, false);
            label.rectTransform.anchorMin = label.rectTransform.anchorMax = new Vector2(0.5f, 0f);
            label.rectTransform.anchoredPosition = new Vector2(0, 76);
            label.GetComponent<Outline>().effectDistance = new Vector2(1, -1);
            i.StartCoroutine(i.While(panel, label));
        }

        IEnumerator While(GameObject panel, Text label)
        {
            while (panel && panel.activeInHierarchy) yield return null;
            Destroy(label.gameObject);
        }

        public static void Sale(int pay, int accuracy)
        {
            if (!i) return;
            if (accuracy < 50) { Lost(); return; }
            i.combo++;
            int bonus = Mathf.RoundToInt(pay * 0.1f * Mathf.Min(i.combo - 1, 5));
            if (Random.value < 0.1f) { bonus += pay / 2 + 5; Cheer("VIP TIP!"); }
            i.StartCoroutine(i.Float($"+${pay}", Vector2.zero, 90, Color.yellow));
            if (bonus > 0) i.StartCoroutine(i.Float($"STREAK x{i.combo}  +${bonus}", new Vector2(0, -100), 46, Color.green));
            if (accuracy >= 90) Cheer("PERFECT PRINT!");
            i.Burst(20 + i.combo * 8);
            i.StartCoroutine(i.Punch(-5f));

            int done = Done + 1;
            if (done >= Target)
            {
                int reward = 25 + 10 * Level;
                bonus += reward;
                PlayerPrefs.SetInt("GoalLevel", Level + 1);
                done = 0;
                Cheer($"GOAL COMPLETE!  +${reward}");
            }
            PlayerPrefs.SetInt("GoalDone", done);
            if (bonus > 0)
            {
                CurrencySystem.instance.UpdateCoins(bonus);
                EarningsProfitLossManager.instance.UpdateEarnings(bonus);
            }
            i.Hud();
        }

        public static void Lost()
        {
            if (!i) return;
            i.combo = 0; i.Hud();
            i.StartCoroutine(i.Flash());
            i.StartCoroutine(i.Punch(4f));
        }

        IEnumerator Float(string msg, Vector2 pos, int size, Color color)
        {
            var t = Label(msg, pos, size, color);
            for (float k = 0; k < 1; k += Time.unscaledDeltaTime / 1.4f)
            {
                t.transform.localScale = Vector3.one * (1 + 0.4f * Mathf.Sin(Mathf.Min(k * 4, 1) * Mathf.PI));
                t.rectTransform.anchoredPosition = pos + Vector2.up * (120 * k);
                color.a = Mathf.Clamp01((1 - k) * 3); t.color = color;
                yield return null;
            }
            Destroy(t.gameObject);
        }

        void Burst(int count) { for (int n = 0; n < Mathf.Min(count, 70); n++) StartCoroutine(Confetti()); }

        IEnumerator Confetti()
        {
            var p = Box(Vector2.zero, Vector2.one * Random.Range(10, 22), Color.HSVToRGB(Random.value, 0.8f, 1));
            var v = new Vector2(Random.Range(-700f, 700f), Random.Range(200f, 1000f));
            float spin = Random.Range(-600f, 600f);
            for (float t = 0; t < 1.2f; t += Time.unscaledDeltaTime)
            {
                v.y -= 1800 * Time.unscaledDeltaTime;
                p.rectTransform.anchoredPosition += v * Time.unscaledDeltaTime;
                p.transform.Rotate(0, 0, spin * Time.unscaledDeltaTime);
                yield return null;
            }
            Destroy(p.gameObject);
        }

        IEnumerator Flash()
        {
            for (float a = 0.4f; a > 0; a -= Time.unscaledDeltaTime) { flash.color = new Color(1, 0, 0, a); yield return null; }
            flash.color = Color.clear;
        }

        float baseFov; int punch;
        IEnumerator Punch(float amount)
        {
            var cam = Camera.main;
            if (!cam) yield break;
            if (baseFov == 0) baseFov = cam.fieldOfView;
            int mine = ++punch;
            for (float k = 0; k < 1 && mine == punch; k += Time.unscaledDeltaTime / 0.35f)
            {
                cam.fieldOfView = baseFov + amount * Mathf.Sin(k * Mathf.PI);
                yield return null;
            }
            if (mine == punch) cam.fieldOfView = baseFov;
        }
    }
}
