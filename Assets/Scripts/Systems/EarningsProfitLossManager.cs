using UnityEngine;

namespace VampireStudios.Systems
{
    public class EarningsProfitLossManager : MonoBehaviour
    {
        public static EarningsProfitLossManager instance;
        public int earnings;
        public int cost;
        public int profit;
        public int loss;

        private void Awake()
        {
            instance = this;
        }

        private void Start()
        {
            earnings = PlayerPrefs.GetInt("Earnings", 0);
            cost = PlayerPrefs.GetInt("Cost", 0);
            profit = PlayerPrefs.GetInt("Profit", 0);
            loss = PlayerPrefs.GetInt("Loss", 0);
        }

        public void UpdateEarnings(int amount)
        {
            earnings += amount;
            profit = earnings - cost;
            loss = cost - earnings;
            PlayerPrefs.SetInt("Earnings", earnings);
            PlayerPrefs.SetInt("Profit", profit);
            PlayerPrefs.SetInt("Loss", loss);
            PlayerPrefs.Save();
            
        }

        public void UpdateCosts(int amount)
        {
            cost += amount;
            profit = earnings - cost;
            loss = cost - earnings;
            PlayerPrefs.SetInt("Cost", cost);
            PlayerPrefs.SetInt("Profit", profit);
            PlayerPrefs.SetInt("Loss", loss);
            PlayerPrefs.Save();
            
        }
        public void ResetEarningsAndCosts()
        {
            earnings = 0;
            cost = 0;
            profit = 0;
            loss = 0;
            PlayerPrefs.SetInt("Earnings", earnings);
            PlayerPrefs.SetInt("Cost", cost);
            PlayerPrefs.SetInt("Profit", profit);
            PlayerPrefs.SetInt("Loss", loss);
            PlayerPrefs.Save();
        }
    }
}