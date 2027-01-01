using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace VampireStudios.Systems
{
    public class Printer : MonoBehaviour
    {
        public const int MaxLevel = 2;

        [Tooltip("Unique per printer, e.g. printer_1. If empty, the printer's index is used.")]
        [SerializeField] private string printerKey;
        [SerializeField] private GameObject npcDataObject;
        public int printingTime = 60, printingQuality = 1;
        public bool isPrinting = false;
        public CashCounterManager npcData;
        public int index = 0;
        private int totalprints = 0;
        [SerializeField] private GameObject printButton, printerRepairUpgrader, repairNeededText,upgrader;

        // Keys taken by printers that are alive, so two can never share a save.
        private static readonly HashSet<string> usedKeys = new HashSet<string>();
        private static float costRemainder;     // fractions of a dollar not yet added
        private string saveKey;

        public int TimeLevel => printingTime <= 20 ? 2 : printingTime <= 40 ? 1 : 0;
        public int QualityLevel => Mathf.Clamp(printingQuality - 1, 0, MaxLevel);

        private void Start()
        {
            npcData = npcDataObject.GetComponent<CashCounterManager>();
            index = TableDataManager.printers.IndexOf(this);
            totalprints = PlayerPrefs.GetInt($"TotalModelsPrinted{index}", 0);
            LoadProperties();
        }

        private void OnDestroy()
        {
            if (saveKey != null) usedKeys.Remove(saveKey);
        }

        private void LoadProperties()
        {
            string key = !string.IsNullOrWhiteSpace(printerKey) ? printerKey.Trim()
                       : index >= 0 ? $"Printer{index}" : null;

            if (key == null || !usedKeys.Add(key))
            {
                Debug.LogError($"{name}: missing or duplicate printer key '{key}'. Its upgrades won't be saved.", this);
                return;
            }

            saveKey = key;
            printingTime = PlayerPrefs.GetInt($"{saveKey}_PrintingTime", printingTime);
            printingQuality = PlayerPrefs.GetInt($"{saveKey}_PrintingQuality", printingQuality);
        }

        private void SaveProperties()
        {
            if (saveKey == null) return;

            PlayerPrefs.SetInt($"{saveKey}_PrintingTime", printingTime);
            PlayerPrefs.SetInt($"{saveKey}_PrintingQuality", printingQuality);
            PlayerPrefs.Save();
        }

        public void CalculateCosts()
        {
            if (printingTime == 60)
            {
                AddElectricityCost(130, 60);//Lets suppose a printer with 130 watts is running for 60 seconds
            }
            else if (printingTime == 40)
            {
                AddElectricityCost(350, 40);//350 watts for 40 seconds
            }
            else if (printingTime == 20)
            {
                AddElectricityCost(500, 20);//500 watts for 20 seconds
            }
        }

        // "costofday" is shared by all printers, so read the latest total before adding to it.
        private void AddElectricityCost(int watts, int seconds)
        {
            costRemainder += watts * seconds * 0.0003f;//0.0003 is the cost of electricity per watt in dollars
            int dollars = Mathf.FloorToInt(costRemainder);
            costRemainder -= dollars;
            PlayerPrefs.SetInt("costofday", PlayerPrefs.GetInt("costofday", 0) + dollars);
        }

        // Returns true only if something was upgraded.
        public bool UpgradePrinter(int torq)
        {
            if (torq == 0)
            {
                if (printingTime == 60)
                {
                    printingTime = 40;
                }
                else if (printingTime == 40)
                {
                    printingTime = 20;
                }
                else
                {
                    return false;
                }
            }
            else
            {
               
                printingQuality++;
            }
           


                SaveProperties();
            return true;
        }
        private bool IsNumeric(string str)
        {
            if (str == "0")
            {
                return false;
            }
            try
            {
                str = str.Trim();
                int foo = int.Parse(str);
                return (true);
            }
            catch (FormatException)
            {
                // Not a numeric value
                return (false);
            }
        }
        public bool NeedsRepair => PlayerPrefs.GetInt($"TotalModelsPrinted{index}", 0) >= 5;
 private void Update() {
            totalprints = PlayerPrefs.GetInt($"TotalModelsPrinted{index}", 0);

            // Worker printers have no buttons or repair zone, so every reference is optional.
            bool needsRepair = IsNumeric((totalprints / 5).ToString());

            if (printButton && needsRepair) printButton.GetComponent<Button>().interactable = false;
            if (printerRepairUpgrader) printerRepairUpgrader.SetActive(needsRepair);
            if (repairNeededText) repairNeededText.SetActive(needsRepair);

            if (upgrader && printingQuality == 3 && printingTime == 20)
            {
                upgrader.SetActive(false);
            }
        }

    }
}