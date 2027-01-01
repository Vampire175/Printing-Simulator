using UnityEngine;

namespace VampireStudios.Systems
{
    // The electricity meter. Printer adds to it, the billing system reads it when a bill is issued.
    public class ElectricityCalculations : MonoBehaviour
    {
        private const string UsageKey = "costofday";

        // Returns the usage since the last bill and resets the meter.
        public static int TakeReading()
        {
            int usage = PlayerPrefs.GetInt(UsageKey, 0);
            PlayerPrefs.SetInt(UsageKey, 0);
            return usage;
        }
    }
}
