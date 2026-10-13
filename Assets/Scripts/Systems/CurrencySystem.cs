using System.IO;
using UnityEngine;
using UnityEngine.UI;
using VampireStudios.Systems.Data;
using VampireStudios.Systems.SaveAndReadFiles;

namespace VampireStudios.Systems
{
    public class CurrencySystem : MonoBehaviour
    {
        private static int coins=100;
        [SerializeField] private Text currencyText;

        private void Start()
        {
            if(!File.Exists(AllPaths.playerDirectoryPath + "coins.vmbin"))
            {
                SaveFiles.Save("100", AllPaths.playerDirectoryPath + "coins.vmbin");
            }

            coins = int.Parse(ReadFiles.Load(AllPaths.playerDirectoryPath + "coins.vmbin"));
        }

        private void Update()
        {
            currencyText.text = coins.ToString();
        }
        public static void UpdateCoins(int value)
        {
            coins += value;
            SaveFiles.Save(coins.ToString(),AllPaths.playerDirectoryPath+"coins.vmbin");
            LeaderboardsMenu.AddScore();
            
        }
    }
}