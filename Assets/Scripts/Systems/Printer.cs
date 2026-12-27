using System;
using UnityEngine;
using UnityEngine.UI;

namespace VampireStudios.Systems
{
    public class Printer : MonoBehaviour
    {
        [SerializeField]private GameObject npcDataObject;
        public int printingTime = 100,printingQuality=1;
        public bool isPrinting = false;
        public CashCounterManager npcData;
        public int index=0;
        private int totalprints = 0;
        private float costofday = 0;
        [SerializeField] private GameObject printButton,printerRepairUpgrader,repairNeededText;
        
        private void Start()
        {
            npcData = npcDataObject.GetComponent<CashCounterManager>();
            costofday = PlayerPrefs.GetInt("costofday", 0);
            index = TableDataManager.printers.IndexOf(this);
            totalprints = PlayerPrefs.GetInt($"TotalModelsPrinted{index}", 0);
        }

        public void CalculateCosts()
        {
            if (printingTime == 60)
            {
                int electricityConsumed = 130 * 60;//Lets suppose a printer with 130 watts is running for 60 seconds
                costofday += electricityConsumed * 0.0003f;//0.0003 is the cost of electricity per watt in dollars
                PlayerPrefs.SetInt("costofday", Mathf.RoundToInt(costofday));
            }
            else if (printingTime == 40)
            {
                int electricityConsumed = 350 * 40;//Lets suppose a printer with 350 watts is running for 100 seconds
                costofday += electricityConsumed * 0.0003f;//0.0003 is the cost of electricity per watt in dollars
                PlayerPrefs.SetInt("costofday", Mathf.RoundToInt(costofday));
            }
            else if (printingTime == 20)
            {
                int electricityConsumed = 500 * 20;//Lets suppose a printer with 500 watts is running for 100 seconds
                costofday += electricityConsumed * 0.0003f;//0.0003 is the cost of electricity per watt in dollars
                PlayerPrefs.SetInt("costofday", Mathf.RoundToInt(costofday));
            }
        }

        public void UpgradePrinter()
        {
            if (printingTime == 60)
            {
                printingTime = 40;
            }
            else if (printingTime == 40)
            {
                printingTime = 20;
            }
            else if (printingTime == 20)
            {
                printingQuality++;
            }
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
        private void Update()
        {
            totalprints = PlayerPrefs.GetInt($"TotalModelsPrinted{index}", 0);
           
            if (IsNumeric((totalprints / 5).ToString()))
            {
                printButton.GetComponent<Button>().interactable = false;
                printerRepairUpgrader.SetActive(true);
                repairNeededText.SetActive(true);
     
            }
            else
            {
                printButton.GetComponent<Button>().interactable = true;
                printerRepairUpgrader.SetActive(false);
                repairNeededText.SetActive(false);
              
            }
        }

    }
}