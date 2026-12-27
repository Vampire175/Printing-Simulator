using System;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using VampireStudios.Systems.Data;
using VampireStudios.Systems.SaveAndReadFiles;

namespace VampireStudios.Systems
{
    public class StockMarket : MonoBehaviour
    {
        [Serializable]
        public class Stock
        {
            public string name;
            public int basePrice;
            public float volatility;   // max swing per tick, 0.05 = about 5%
            public Text nameText, priceText, changeText, ownedText;
            public Button buyButton, sellButton;

            [NonSerialized] public float price, lastPrice;
            [NonSerialized] public int owned;
        }

        [Serializable]
        private class SaveData
        {
            public float[] prices;
            public int[] owned;
        }

        [SerializeField] private Button closeButton;
        [SerializeField] private Text portfolioText;
        [SerializeField] private Text statusText;
        [SerializeField] private float tickSeconds = 5f;
        [SerializeField] private float feePercent = 2f;
        [SerializeField] private float reversion = 0.02f; // pull back towards base price
        [SerializeField] private Stock[] stocks;

        private float lastTickTime; // 0 = game start
        private int shownCoins;

        private static string SavePath => AllPaths.playerDirectoryPath + "stocks.vmbin";

        // This object is a screen inside Computer Canvas, so these only run while it is open.
        private void Awake()
        {
            closeButton.onClick.AddListener(() => gameObject.SetActive(false));

            foreach (Stock s in stocks)
            {
                Stock stock = s;
                stock.nameText.text = stock.name;
                stock.price = stock.lastPrice = stock.basePrice;
                stock.buyButton.onClick.AddListener(() => Buy(stock));
                stock.sellButton.onClick.AddListener(() => Sell(stock));
            }

            Load();
        }

        private void OnEnable()
        {
            statusText.text = "Buy low, sell high. Fee: " + feePercent + "% per trade.";
            CatchUp();
            Refresh();
        }

        private void Update()
        {
            CatchUp();
            if (shownCoins != CurrencySystem.coins) Refresh();
        }

        // Applies the price moves that are due, including those missed while closed.
        private void CatchUp()
        {
            int due = Mathf.FloorToInt((Time.unscaledTime - lastTickTime) / tickSeconds);
            if (due <= 0) return;

            lastTickTime += due * tickSeconds;
            for (int i = 0; i < Mathf.Min(due, 60); i++) Tick();
            Save();
            Refresh();
        }

        private void Tick()
        {
            foreach (Stock s in stocks)
            {
                s.lastPrice = s.price;
                float drift = reversion * Mathf.Log(s.basePrice / s.price);
                float noise = UnityEngine.Random.Range(-s.volatility, s.volatility);
                s.price = Mathf.Clamp(s.price * Mathf.Exp(drift + noise), s.basePrice * 0.3f, s.basePrice * 3f);
            }
        }

        private int BuyCost(Stock s) => Mathf.CeilToInt(s.price * (1f + feePercent / 100f));
        private int SellValue(Stock s) => Mathf.FloorToInt(s.price * (1f - feePercent / 100f));

        private void Buy(Stock s)
        {
            int cost = BuyCost(s);
            if (CurrencySystem.coins < cost)
            {
                statusText.text = "Not enough coins.";
                return;
            }

            s.owned++;
            CurrencySystem.instance.UpdateCoins(-cost);
            Save();
            statusText.text = "Bought 1 " + s.name + " for " + cost + ".";
            Refresh();
        }

        private void Sell(Stock s)
        {
            if (s.owned <= 0) return;

            int value = SellValue(s);
            s.owned--;
            CurrencySystem.instance.UpdateCoins(value);
            Save();
            statusText.text = "Sold 1 " + s.name + " for " + value + ".";
            Refresh();
        }

        private void Refresh()
        {
            shownCoins = CurrencySystem.coins;
            int total = 0;

            foreach (Stock s in stocks)
            {
                float change = (s.price - s.lastPrice) / s.lastPrice * 100f;
                s.priceText.text = s.price.ToString("0.0", CultureInfo.InvariantCulture);
                s.changeText.text = change.ToString("+0.0;-0.0;0.0", CultureInfo.InvariantCulture) + "%";
                s.changeText.color = change > 0 ? new Color(0.3f, 0.9f, 0.4f)
                                   : change < 0 ? new Color(1f, 0.4f, 0.4f)
                                   : Color.white;
                s.ownedText.text = s.owned.ToString();
                s.buyButton.GetComponentInChildren<Text>().text = "Buy " + BuyCost(s);
                s.sellButton.GetComponentInChildren<Text>().text = "Sell " + SellValue(s);
                s.buyButton.interactable = shownCoins >= BuyCost(s);
                s.sellButton.interactable = s.owned > 0;
                total += s.owned * SellValue(s);
            }

            portfolioText.text = "Portfolio: " + total;
        }

        private void Save()
        {
            var data = new SaveData { prices = new float[stocks.Length], owned = new int[stocks.Length] };
            for (int i = 0; i < stocks.Length; i++)
            {
                data.prices[i] = stocks[i].price;
                data.owned[i] = stocks[i].owned;
            }
            SaveFiles.Save(JsonUtility.ToJson(data), SavePath);
        }

        private void Load()
        {
            if (!File.Exists(SavePath)) return;

            SaveData data = JsonUtility.FromJson<SaveData>(ReadFiles.Load(SavePath));
            if (data?.prices == null || data.owned == null) return;

            for (int i = 0; i < stocks.Length && i < data.prices.Length && i < data.owned.Length; i++)
            {
                if (data.prices[i] > 0) stocks[i].price = stocks[i].lastPrice = data.prices[i];
                stocks[i].owned = data.owned[i];
            }
        }
    }
}
