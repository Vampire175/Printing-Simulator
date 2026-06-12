using System;
using System.Collections.Generic;
using System.Linq; // Required for FirstOrDefault
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VampireStudios.System.Data;


namespace VampireStudios.Systems
{
    public class FilamentChecker : MonoBehaviour
    {
        public static List<FilamentData> filamentObjects = new List<FilamentData>();
        [SerializeField] private List<FilamentData> filamentDataList = new List<FilamentData>();
        [SerializeField] private TextMeshProUGUI nameText, colorText, leftText;
        [SerializeField] private Text avaibalityText;
        private void Awake()
        {
            // Link them when the game starts so the static list has the Inspector data
            filamentObjects = filamentDataList;
        }

        private void Start()
        {
            FindFilament(false);
        }


        public void FindFilament(bool foundFilament)
        {
            if (!foundFilament)
            {
                foreach (var filament in filamentObjects)
                {
                    if(nameText.text.Trim() == filament.filamentName.Trim()&& colorText.text.Trim() == filament.color.Trim()&& int.Parse(leftText.text.Replace("%", "").Trim()) <= int.Parse(filament.left.Trim()))
                    {
                        print("Filament Found: " + filament.filamentName.Trim());
                        avaibalityText.text = "Available";
                        avaibalityText.color = Color.green;
                        foundFilament = true;
                        return;
                    }

                    else
                    {
                                               print("Filament Not Found: " + filament.filamentName.Trim());
                        avaibalityText.text = "Not Available";
                        avaibalityText.color = Color.red;
                    }

                    
                        
                }
            }
            else
            {
                //donothing
            }
        }
    }
}