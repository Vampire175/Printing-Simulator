
using System;
using UnityEngine;

namespace VampireStudios.Systems
{
    public class ElectricityCalculations : MonoBehaviour
    {
        [SerializeField] private GameObject billreddot;
        void Update()
        {
            GiveBill();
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
        void GiveBill()
        {
            
            if (IsNumeric((PlayerPrefs.GetInt("Day", 0) / 30).ToString()))
            {
                int bill = PlayerPrefs.GetInt("costofday", 0);
                billreddot.SetActive(true);
            }
        }
    }
}