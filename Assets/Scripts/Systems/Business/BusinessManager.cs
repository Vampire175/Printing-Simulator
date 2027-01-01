using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using VampireStudios.Systems.Data;
using VampireStudios.Systems.SaveAndReadFiles;

namespace VampireStudios.Systems.Business
{
    // Creates itself in any scene with a CurrencySystem. To tune the numbers in the
    // Inspector, add this component to an empty object in the scene instead.
    public partial class BusinessManager : MonoBehaviour
    {
        public static BusinessManager instance;
        public BusinessData data { get; private set; }

        private BusinessUI ui;

        private static string SavePath => AllPaths.playerDirectoryPath + "business.vmbin";

        // TimeManager stores 0 for the first day.
        public static int Today => PlayerPrefs.GetInt("Day", 0) + 1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Hook()
        {
            SceneManager.sceneLoaded -= Loaded;
            SceneManager.sceneLoaded += Loaded;
        }

        private static void Loaded(Scene scene, LoadSceneMode mode)
        {
            if (!FindFirstObjectByType<CurrencySystem>() || FindFirstObjectByType<BusinessManager>()) return;
            new GameObject("Business").AddComponent<BusinessManager>();
        }

        private void Awake()
        {
            instance = this;
            Load();
        }

        private void Start()
        {
            ui = gameObject.AddComponent<BusinessUI>();
            ui.Init(this);
        }

        // Watches the day counter, so it runs after every "Start New Day" button action.
        private void Update()
        {
            int today = Today;
            if (today == data.lastDay) return;

            if (today < data.lastDay)   // day counter was reset: keep debts, move the dates
            {
                int shift = data.lastDay - today;
                data.nextBillDay -= shift;
                data.billDueDay -= shift;
                data.lastDay = today;
                Save();
                return;
            }

            data.lastDay = today;

            if (!TutorialSystem.isTutorialFinished)
            {
                data.nextBillDay = today + billEveryDays;
                Save();
                return;
            }

            var report = new MorningReport();
            ResolveNight(report);       // last night's thief
            ProcessBilling(report);
            ForecastNight();            // tonight's thief, announced now so you can prepare
            Save();
            ui.ShowReport(report);
        }

        private void Load()
        {
            if (File.Exists(SavePath))
            {
                string json = ReadFiles.Load(SavePath);
                if (!string.IsNullOrEmpty(json)) data = JsonUtility.FromJson<BusinessData>(json);
            }

            if (data != null) return;

            data = new BusinessData { lastDay = Today, nextBillDay = Today + billEveryDays };
            ElectricityCalculations.TakeReading();  // don't bill usage from before billing existed
            Save();
        }

        private void Save()
        {
            SaveFiles.Save(JsonUtility.ToJson(data), SavePath);
            PlayerPrefs.Save();     // keep the day counter and meter in step (mobile can kill the app)
        }

        private static void Earn(int amount)
        {
            CurrencySystem.instance.UpdateCoins(amount);
            EarningsProfitLossManager.instance.UpdateEarnings(amount);
        }

        private static void Spend(int amount)
        {
            CurrencySystem.instance.UpdateCoins(-amount);
            EarningsProfitLossManager.instance.UpdateCosts(amount);
        }

        private static bool TrySpend(int amount)
        {
            if (CurrencySystem.coins < amount) return false;
            Spend(amount);
            return true;
        }

        // ---------- Testing (right-click the component while playing) ----------

        [ContextMenu("Test: Skip To Next Day")]
        private void TestNextDay() => PlayerPrefs.SetInt("Day", PlayerPrefs.GetInt("Day", 0) + 1);

        [ContextMenu("Test: Strongest Thief Tonight")]
        private void TestThief()
        {
            data.threatTier = thiefTiers.Length;
            data.threatRoll = Random.value;
            Save();
        }

        [ContextMenu("Test: Reset Business Data")]
        private void TestReset()
        {
            data = new BusinessData { lastDay = Today, nextBillDay = Today + billEveryDays };
            ElectricityCalculations.TakeReading();
            Save();
        }
    }
}
