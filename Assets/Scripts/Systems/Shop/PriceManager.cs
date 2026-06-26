using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using VampireStudios.Systems.Data;
using VampireStudios.Systems.SaveAndReadFiles;

namespace VampireStudios.Systems.Shop
{
    public class PriceManager : MonoBehaviour
    {
        private static Dictionary<string, int> filamentPrices = new Dictionary<string, int>();

        void Awake()
        {
            if (!Directory.Exists(AllPaths.storeData))
            {
                Directory.CreateDirectory(AllPaths.storeData);
                SaveFiles.Save("6", AllPaths.storeData + "PLA.vmbin");
                SaveFiles.Save("6", AllPaths.storeData + "PLA+.vmbin");
                SaveFiles.Save("6", AllPaths.storeData + "PETG.vmbin");
                SaveFiles.Save("6", AllPaths.storeData + "ABS.vmbin");
                SaveFiles.Save("6", AllPaths.storeData + "TPU.vmbin");//Default price will be 6
            }
        }

        private void Start()
        {
            InitializePrices();
        }

        private void InitializePrices()
        {
            filamentPrices.Add("PLA", int.Parse(ReadFiles.Load(AllPaths.storeData + "PLA.vmbin")));
            filamentPrices.Add("PETG", int.Parse(ReadFiles.Load(AllPaths.storeData + "PETG.vmbin")));
            filamentPrices.Add("ABS", int.Parse(ReadFiles.Load(AllPaths.storeData + "ABS.vmbin")));
            filamentPrices.Add("TPU", int.Parse(ReadFiles.Load(AllPaths.storeData + "TPU.vmbin")));
            filamentPrices.Add("PLA+", int.Parse(ReadFiles.Load(AllPaths.storeData + "PLA+.vmbin")));
        }

        public static int GetPrice(string filamentName)
        {
            if (filamentPrices.TryGetValue(filamentName, out int price))
            {
                return price;
            }
            else
            {
                
                return -1;
            }
        }

        public void AddFilamentPrice(string filamentName, int price)
        {
            if (filamentPrices.ContainsKey(filamentName))
            {
                filamentPrices[filamentName] = price;
                SaveFiles.Save(price.ToString(), AllPaths.storeData + $"{filamentName}.vmbin");
            }
        }
    }
}