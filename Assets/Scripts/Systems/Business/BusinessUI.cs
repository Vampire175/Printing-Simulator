using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VampireStudios.Player;
using VampireStudios.Systems.Shop;

namespace VampireStudios.Systems.Business
{
    // Builds all business screens in code. Added by BusinessManager.
    public class BusinessUI : MonoBehaviour
    {
        private static readonly Color CardColor = new Color(0.09f, 0.11f, 0.17f);
        private static readonly Color RowColor = new Color(0.16f, 0.19f, 0.28f);
        private static readonly Color Green = new Color(0.15f, 0.6f, 0.35f);
        private static readonly Color Red = new Color(0.75f, 0.22f, 0.22f);
        private static readonly Color Blue = new Color(0.2f, 0.4f, 0.75f);
        private static readonly Color Grey = new Color(0.35f, 0.37f, 0.42f);
        private static readonly Color Gold = new Color(1f, 0.82f, 0.25f);

        private BusinessManager b;
        private Font font;
        private Text hud;
        private GameObject app, report, redDot, computer;
        private RectTransform appContent, reportContent;
        private bool paused;
        private float nextCheck;
        private string shownState;

        public void Init(BusinessManager manager)
        {
            b = manager;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            var root = new GameObject("Business UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.transform.SetParent(transform, false);
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 3277; // above the HUD (money is 3275), below GameJuice, NoInternet and the day summary
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;

            hud = Label(root.transform, "", 0, 0, 1100, 32, 22, Gold);
            hud.rectTransform.anchorMin = hud.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            hud.rectTransform.anchoredPosition = new Vector2(0, -130);
            hud.gameObject.AddComponent<Outline>().effectDistance = new Vector2(2, -2);

            app = Modal(root.transform, "App", out appContent);
            report = Modal(root.transform, "Morning Report", out reportContent);

            // Freeze the camera and hide the joystick while these are open.
            var freezer = FindFirstObjectByType<CameraFreezer>();
            if (freezer)
                freezer.freezeWhenOpen = new List<GameObject>(freezer.freezeWhenOpen) { app, report }.ToArray();

            AddHomeIcons();
        }

        private void Update()
        {
            if (b == null || Time.unscaledTime < nextCheck) return;
            nextCheck = Time.unscaledTime + 0.25f;

            if (redDot) redDot.SetActive(b.HasBill);
            GameJuice.ShowGoal(!app.activeSelf && !report.activeSelf);
            RefreshHud();

            // Rebuild only when something changed, so taps are never swallowed.
            if (app.activeSelf && State() != shownState) DrawApp();
        }

        private string State() =>
            $"{CurrencySystem.coins}|{JsonUtility.ToJson(b.data)}|{PlayerPrefs.GetInt("costofday", 0)}";

        private void RefreshHud()
        {
            bool covered = app.activeSelf || report.activeSelf || (computer && computer.activeInHierarchy);
            hud.enabled = !covered;

            var d = b.data;
            string text = "";
            bool urgent = false;

            if (d.shopClosed)
            {
                text = "SHOP CLOSED - pay your bill on the computer";
                urgent = true;
            }
            else
            {
                if (b.HasBill)
                {
                    urgent = d.lastDay >= d.billDueDay;
                    text = urgent ? $"Bill ${b.AmountToPay} due TODAY" : $"Bill ${b.AmountToPay} due Day {d.billDueDay}";
                }

                var thief = b.Thief(d.threatTier);
                if (thief != null) text += (text == "" ? "" : "   •   ") + $"Thief alert tonight: {thief.name}";
            }

            hud.text = text;
            hud.color = urgent ? new Color(1f, 0.4f, 0.35f) : Gold;
        }

        // ---------- Computer icons ----------

        private void AddHomeIcons()
        {
            foreach (var c in FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (c.name == "Computer Canvas") { computer = c.gameObject; break; }

            Transform home = computer ? computer.transform.Find("Home Screen") : null;
            if (!home)
            {
                Debug.LogWarning("BusinessUI: 'Computer Canvas/Home Screen' not found, app icons not added.");
                return;
            }

            Transform bill = home.Find("Bill icon");
            if (bill && bill.TryGetComponent(out Button button))
            {
                button.onClick = new Button.ButtonClickedEvent();   // drop the copied shop actions
                button.onClick.AddListener(Open);
                bill.gameObject.SetActive(true);
                Transform dot = bill.Find("Image");
                if (dot) redDot = dot.gameObject;
            }
            else AddIcon(home, "Bills", new Vector2(262, -184), new Color(0.7f, 0.57f, 0.17f), Open);
        }

        private void AddIcon(Transform home, string title, Vector2 position, Color color, UnityAction open)
        {
            var button = MakeButton(home, title, 0, 0, 74, 35, color, open, true, 13);
            button.gameObject.layer = home.gameObject.layer;
            var rect = (RectTransform)button.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
            rect.anchoredPosition = position;
        }

        // ---------- App window ----------

        private void Open()
        {
            report.SetActive(false);
            app.SetActive(true);
            DrawApp();
        }

        // From the morning report: switch on the computer and show the Upgrades app.
        private void OpenUpgrades()
        {
            Close();
            var upgrades = computer ? computer.GetComponentInChildren<UpgradeCenter>(true) : null;
            if (!upgrades) return;

            computer.SetActive(true);
            upgrades.gameObject.SetActive(true);
        }

        private void Close()
        {
            app.SetActive(false);
            report.SetActive(false);
            if (paused) Time.timeScale = 1f;
            paused = false;
        }

        private void DrawApp()
        {
            shownState = State();
            Clear(appContent);

            Label(appContent, "BILLS", 0, 275, 500, 40, 30, Color.white);
            Label(appContent, $"${CurrencySystem.coins}", -330, 275, 180, 40, 28, Gold);
            MakeButton(appContent, "X", 410, 275, 50, 45, Red, Close);

            DrawBills();
        }

        private void DrawBills()
        {
            var d = b.data;

            if (b.HasBill)
            {
                Label(appContent, $"AMOUNT DUE: ${b.AmountToPay}", 0, 160, 800, 50, 40, Gold);
                string due = d.shopClosed ? "OVERDUE - your shop is closed"
                           : d.lastDay >= d.billDueDay ? $"Due TODAY (Day {d.billDueDay}) or the shop closes"
                           : $"Due by the end of Day {d.billDueDay}";
                Label(appContent, due, 0, 112, 800, 32, 23, d.lastDay >= d.billDueDay ? Red : Color.white);
                Label(appContent, $"Electricity ${d.billElectricity}     Worker wages ${d.billWages}     Late fee ${d.billLateFee}",
                      0, 72, 800, 30, 21, Color.white);
                if (b.Discount > 0)
                    Label(appContent, $"Pay today and save ${b.Discount} ({b.DiscountPercent}% off)", 0, 38, 800, 30, 21, Green);

                bool canPay = CurrencySystem.coins >= b.AmountToPay;
                MakeButton(appContent, $"PAY ${b.AmountToPay}", b.CanTakeLoan ? -170 : 0, -25, 300, 60, Green,
                           () => { b.PayBill(); DrawApp(); }, canPay, 26);
                if (b.CanTakeLoan)
                    MakeButton(appContent, $"EMERGENCY LOAN (+{b.loanInterestPercent}%)", 170, -25, 300, 60, Blue,
                               () => { b.TakeLoan(); DrawApp(); }, true, 19);
            }
            else
            {
                Label(appContent, "All bills paid!", 0, 100, 800, 50, 38, Green);
                Label(appContent, $"Next bill arrives on Day {d.nextBillDay}", 0, 45, 800, 32, 22, Color.white);
            }

            int electricity = Mathf.RoundToInt(PlayerPrefs.GetInt("costofday", 0) * b.electricityTariff);
            Label(appContent, $"Adding to the next bill:  electricity ${electricity}  +  wages ${d.wagesOwed}",
                  0, -105, 820, 30, 20, Color.white);
            Label(appContent, $"On-time streak: {d.onTimeStreak}  (longer streak = bigger early discount, max {b.maxDiscountPercent}%)",
                  0, -145, 820, 30, 20, Color.white);
            if (d.loanOwed > 0)
                Label(appContent, $"Loan left: ${d.loanOwed}  ({b.loanSharePercent}% of every sale repays it)",
                      0, -185, 820, 30, 20, Gold);
            Label(appContent, $"Bills come every {b.billEveryDays} days. Miss the due date: {b.lateFeePercent}% late fee and the shop closes until you pay.",
                  0, -260, 840, 50, 17, Grey * 2f);
        }

        // ---------- Morning report ----------

        public void ShowReport(MorningReport r)
        {
            var d = b.data;
            var tonight = b.Thief(d.threatTier);
            if (r.night == Night.Quiet && tonight == null && !b.HasBill) return;

            app.SetActive(false);
            report.SetActive(true);
            paused = true;
            Time.timeScale = 0f;
            Clear(reportContent);

            Label(reportContent, $"DAY {d.lastDay}  -  MORNING REPORT", 0, 260, 800, 40, 30, Color.white);

            // Last night
            var thief = b.Thief(r.thiefTier);
            Box(reportContent, 0, 150, 840, 140, RowColor);
            if (r.night == Night.Caught)
            {
                Label(reportContent, "THIEF CAUGHT!", 0, 190, 800, 45, 36, Green);
                Label(reportContent, $"Your security stopped a {thief.name}. Police reward:", 0, 150, 800, 30, 21, Color.white);
                StartCoroutine(Count(Label(reportContent, "", 0, 110, 400, 40, 32, Gold), r.money, "+$"));
                SoundManager.PlaySound(SoundType.TaskComplete);
                GameJuice.Cheer("BUSTED!");
            }
            else if (r.night == Night.Robbed)
            {
                Label(reportContent, "YOU WERE ROBBED!", 0, 190, 800, 45, 36, Red);
                string what = r.money > 0 ? $"A {thief.name} got away with:" : $"A {thief.name} broke in but found nothing to take.";
                Label(reportContent, what, 0, 150, 800, 30, 21, Color.white);
                if (r.money > 0)
                    StartCoroutine(Count(Label(reportContent, "", 0, 110, 400, 40, 32, Red), r.money, "-$"));
                SoundManager.PlaySound(SoundType.Angry);
                GameJuice.Lost();
            }
            else
            {
                Label(reportContent, "QUIET NIGHT", 0, 170, 800, 45, 32, Green);
                Label(reportContent, "Nobody tried anything.", 0, 125, 800, 30, 21, Color.white);
            }

            // Bill
            if (b.HasBill)
            {
                string bill;
                Color color = Color.white;
                if (d.shopClosed)
                {
                    bill = (r.justClosed ? "You missed the due date. " : "") +
                           $"SHOP CLOSED! Pay ${d.billAmount} (late fee ${d.billLateFee}) to reopen.";
                    color = Red;
                }
                else if (d.lastDay >= d.billDueDay)
                {
                    bill = $"LAST DAY: pay ${b.AmountToPay} today or your shop closes.";
                    color = Red;
                }
                else
                {
                    bill = $"{(r.newBill ? "New bill" : "Unpaid bill")}: ${d.billAmount} (electricity ${d.billElectricity} + wages ${d.billWages}), due Day {d.billDueDay}." +
                           (b.Discount > 0 ? $"\nPay today and save ${b.Discount}." : "");
                }
                Label(reportContent, bill, 0, 25, 840, 70, 21, color);
            }

            // Tonight
            string rumour = tonight == null
                ? "Streets look calm tonight."
                : $"RUMOUR: a Lv {d.threatTier} {tonight.name} is planning a visit tonight!\nYour chance to catch them: {Mathf.RoundToInt(b.CatchChance(d.threatTier) * 100)}%";
            Label(reportContent, rumour, 0, -65, 840, 70, 22, tonight == null ? Green : Gold);

            MakeButton(reportContent, "Upgrades", -260, -185, 230, 60, Red, OpenUpgrades, true, 23);
            MakeButton(reportContent, "Pay Bill", 0, -185, 230, 60, Blue, Open, b.HasBill, 23);
            MakeButton(reportContent, d.shopClosed ? "Continue" : "Open Shop", 260, -185, 230, 60, Green, Close, true, 23);

            StartCoroutine(Pop(reportContent));
        }

        private IEnumerator Count(Text text, int target, string prefix)
        {
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime)
            {
                if (!text) yield break;
                text.text = prefix + Mathf.RoundToInt(target * t);
                yield return null;
            }
            if (text) text.text = prefix + target;
        }

        private IEnumerator Pop(Transform card)
        {
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.3f)
            {
                card.localScale = Vector3.one * (0.8f + 0.2f * t + 0.08f * Mathf.Sin(t * Mathf.PI));
                yield return null;
            }
            card.localScale = Vector3.one;
        }

        // ---------- UI building ----------

        private GameObject Modal(Transform parent, string title, out RectTransform content)
        {
            var dim = Box(parent, 0, 0, 0, 0, new Color(0, 0, 0, 0.75f));
            dim.name = title;
            dim.raycastTarget = true;
            dim.rectTransform.anchorMin = Vector2.zero;
            dim.rectTransform.anchorMax = Vector2.one;

            content = Box(dim.transform, 0, 0, 900, 620, CardColor).rectTransform;
            dim.gameObject.SetActive(false);
            return dim.gameObject;
        }

        private static void Clear(Transform parent)
        {
            foreach (Transform child in parent) Destroy(child.gameObject);
        }

        private static Image Box(Transform parent, float x, float y, float w, float h, Color color)
        {
            var image = new GameObject("box", typeof(RectTransform)).AddComponent<Image>();
            image.transform.SetParent(parent, false);
            image.color = color;
            image.raycastTarget = false;
            image.rectTransform.anchoredPosition = new Vector2(x, y);
            image.rectTransform.sizeDelta = new Vector2(w, h);
            return image;
        }

        private Text Label(Transform parent, string value, float x, float y, float w, float h, int size, Color color,
                           TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            var text = new GameObject("text", typeof(RectTransform)).AddComponent<Text>();
            text.transform.SetParent(parent, false);
            color.a = 1f;
            text.font = font;
            text.text = value;
            text.fontSize = size;
            text.fontStyle = FontStyle.Bold;
            text.color = color;
            text.alignment = anchor;
            text.raycastTarget = false;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.rectTransform.anchoredPosition = new Vector2(x, y);
            text.rectTransform.sizeDelta = new Vector2(w, h);
            return text;
        }

        private Button MakeButton(Transform parent, string label, float x, float y, float w, float h, Color color,
                                  UnityAction action, bool interactable = true, int size = 21)
        {
            var image = Box(parent, x, y, w, h, color);
            image.name = label + " Button";
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.interactable = interactable;
            button.onClick.AddListener(action);
            Label(image.transform, label, 0, 0, w, h, size, Color.white);
            return button;
        }
    }
}
