
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Unity.Services.CloudSave;
using UnityEngine;
using UnityEngine.UI;
using VampireStudios.Systems.Data;
using VampireStudios.Systems.SaveAndReadFiles;

namespace VampireStudios.Systems
{
    public class CurrencySystem : MonoBehaviour
    {
        public static int coins=100;
        [SerializeField] private Text currencyText;
        public static CurrencySystem instance;

        private void Awake()
        {
            instance = this;
            if (!File.Exists(AllPaths.playerDirectoryPath + "coins.vmbin"))
            {
                SaveFiles.Save("100", AllPaths.playerDirectoryPath + "coins.vmbin");
            }

            coins = int.Parse(ReadFiles.Load(AllPaths.playerDirectoryPath + "coins.vmbin"));
        }

        private void Update()
        {
            currencyText.text = coins.ToString();
        }
        public void UpdateCoins(int value)
        {
            coins += value;
            SaveFiles.Save(coins.ToString(),AllPaths.playerDirectoryPath+"coins.vmbin");

            LeaderboardsMenu.AddScore();  
            _ = SaveCoinsToCloud();
        }

        private static async Task SaveCoinsToCloud()
        {
            var cloudCoins = new Dictionary<string, object> { { "coins", coins.ToString() } };
            await CloudSaveService.Instance.Data.Player.SaveAsync(cloudCoins);
        }
    }
}