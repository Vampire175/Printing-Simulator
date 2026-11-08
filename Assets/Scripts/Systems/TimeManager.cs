
namespace VampireStudios.Systems.TimeManager
{
    using UnityEngine;
    using TMPro;
    using UnityEngine.UI;

    public class TimeManager : MonoBehaviour
    {
        private Text timeText;

        [Header("Settings")]
        [SerializeField] private int startHour = 9;   // 9 AM
        [SerializeField] private int endHour = 18;    // 6 PM
        [SerializeField] private float secondsPerGameMinute = 1f; // 1 real second = 1 game minute

        private const string SaveKey_Minutes = "TimeManager_Minutes";
        private const string SaveKey_Running = "TimeManager_Running";

        private int currentMinutes;   // minutes since midnight
        private float timer;
        private bool isRunning;

        private void Start()
        {
            timeText = GetComponent<Text>();
            LoadTime();
            UpdateTimeText();
        }

        // Call this to begin a fresh day at 9 AM
        public void StartDay()
        {
            currentMinutes = startHour * 60;
            timer = 0f;
            isRunning = true;
            UpdateTimeText();
            SaveTime();
        }

        private void Update()
        {
            if (!isRunning) return;

            timer += Time.deltaTime;

            // While loop keeps time accurate even if a frame takes longer than 1 second
            while (timer >= secondsPerGameMinute && isRunning)
            {
                timer -= secondsPerGameMinute;
                currentMinutes++;
                UpdateTimeText();

                if (currentMinutes >= endHour * 60)
                {
                    isRunning = false;
                    print("Ended");
                }

                SaveTime();
            }
        }

        private void UpdateTimeText()
        {
            int hour24 = currentMinutes / 60;
            int minute = currentMinutes % 60;

            string suffix = hour24 >= 12 ? "PM" : "AM";
            int hour12 = hour24 % 12;
            if (hour12 == 0) hour12 = 12;

            if (timeText != null)
                timeText.text = $"{hour12:00}:{minute:00} {suffix}";
        }

        // ---------- Saving / Loading ----------

        private void SaveTime()
        {
            PlayerPrefs.SetInt(SaveKey_Minutes, currentMinutes);
            PlayerPrefs.SetInt(SaveKey_Running, isRunning ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void LoadTime()
        {
            if (PlayerPrefs.HasKey(SaveKey_Minutes))
            {
                currentMinutes = PlayerPrefs.GetInt(SaveKey_Minutes);
                isRunning = PlayerPrefs.GetInt(SaveKey_Running, 0) == 1;
                timer = 0f;
            }
            else
            {
                // Nothing saved yet: start a fresh day automatically at 9 AM
                currentMinutes = startHour * 60;
                timer = 0f;
                isRunning = true;
                SaveTime();
            }
        }

        // Optional: wipe the saved time (e.g. for a "New Game" button)
        public void ClearSave()
        {
            PlayerPrefs.DeleteKey(SaveKey_Minutes);
            PlayerPrefs.DeleteKey(SaveKey_Running);
            PlayerPrefs.Save();

            currentMinutes = startHour * 60;
            isRunning = false;
            timer = 0f;
            UpdateTimeText();
        }

        // Safety saves for when the app is closed or sent to background (mobile)
        private void OnApplicationPause(bool paused) { if (paused) SaveTime(); }
        private void OnApplicationQuit() { SaveTime(); }
    }
}