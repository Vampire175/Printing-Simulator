
namespace VampireStudios.Systems.TimeManager
{
    using UnityEngine;
    using TMPro;
    using UnityEngine.UI;
    using VampireStudios.Systems.SaveAndReadFiles;
    using VampireStudios.Systems.Data;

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
        [SerializeField] private TextMeshProUGUI earningstext;
        [SerializeField] private TextMeshProUGUI losstext;
        [SerializeField] private TextMeshProUGUI profittext;
        [SerializeField]private GameObject endDayUI;
        public int hour24;

        private void Start()
        {
            timeText = GetComponent<Text>();
            LoadTime();
 // Quit on the day summary: finish the day again so the summary comes back
 if (!isRunning && currentMinutes >= endHour * 60) { isRunning = true; currentMinutes = endHour * 60 - 1; }
 Time.timeScale = 1f;
 UpdateTimeText();
        }

        // Call this to begin a fresh day at 9 AM
        public void StartDay()
        {
            TinySauce.TrackCustomEvent("ShopOpened");
            
            Time.timeScale = 1f;
            currentMinutes = startHour * 60;
            timer = 0f;
            isRunning = true;
            UpdateTimeText();
            SaveTime();
            PlayerPrefs.SetInt("Day", PlayerPrefs.GetInt("Day", 0) + 1);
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
                    Time.timeScale = 0f;
                  
                    TinySauce.TrackCustomEvent("ShopClosed");
                    endDayUI.SetActive(true);
                    var rankSystem = FindFirstObjectByType<VampireStudios.NPC.RankSystem>(FindObjectsInactive.Include);
                    VampireStudios.Systems.GameJuice.ShowTomorrow(endDayUI, rankSystem ? rankSystem.NextRankTeaser() : "");
                    int earnings=EarningsProfitLossManager.instance.earnings;
                    int cost=EarningsProfitLossManager.instance.cost;
                    int profit=EarningsProfitLossManager.instance.profit;
                    int loss=EarningsProfitLossManager.instance.loss;
                    if (earnings > cost)
                    {
                      
                        profittext.text=$"${profit}";
                        losstext.text="$0";
                        earningstext.text=$"${earnings}";
                    }
                    else if(earnings < cost)
                    {
                       
                        losstext.text=$"${Mathf.Abs(loss)}";
                        profittext.text="$0";
                        earningstext.text=$"${earnings}";
                    }
                    else
                    {
                        profittext.text="$0";
                        losstext.text="$0";
                        earningstext.text = $"${earnings}";
                    }
                    

                }

                SaveTime();
            }

            
        }
        [ContextMenu("Delete Day Properties")]
        public void DeleteDayProperties()
        {
            ClearSave();
            PlayerPrefs.DeleteKey("Earnings");
            PlayerPrefs.DeleteKey("Cost");
            PlayerPrefs.DeleteKey("Profit");
            PlayerPrefs.DeleteKey("Loss");
        }

        private void UpdateTimeText()
        {
            hour24 = currentMinutes / 60;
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