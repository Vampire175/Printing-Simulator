using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VampireStudios.Systems.Data;
namespace VampireStudios.Systems
{
    public class FilamentChecker : MonoBehaviour
    {
        public static List<FilamentData> filamentObjects = new List<FilamentData>();
        [SerializeField] private List<FilamentData> filamentDataList = new List<FilamentData>();
        [SerializeField] private TextMeshProUGUI nameText, colorText, leftText;
        [SerializeField] private Text avaibalityText;
        [SerializeField] private Button printButton;
        [SerializeField] private GameObject printingUI;
        private PrintModel printModel;
        public static FilamentChecker instance;
        private void Awake()
        {
            // Link them when the game starts so the static list has the Inspector data
            filamentObjects = filamentDataList;
            printModel = GetComponent<PrintModel>();
            instance = this;
        }

        public void OnTableDropdownChanged(int tableid)
        {
            bool found;
            FilamentData data;
            FindFilament(false, tableid, out found, out data);
        }

        public void FindFilament(bool foundFilament, int tableid,out bool filamentFound,out FilamentData filamentData, string filamnentName = null, string color = null, int infill = 0)
        {
            filamentFound = false; // default so all code paths have it assigned (e.g. empty list)
            filamentData = null; // default so all code paths have it assigned

            if (!foundFilament)
            {
                foreach (var filament in filamentObjects)
                {
                    if (tableid == 0)
                    {
                        if (nameText.text.Trim() == filament.filamentName.Trim() && colorText.text.Trim() == filament.color.Trim() && int.Parse(leftText.text.Replace("%", "").Trim()) <= int.Parse(filament.left.Trim()))
                        {
                            print("Filament Found: " + filament.filamentName.Trim());
                            avaibalityText.text = "Available";
                            avaibalityText.color = Color.green;
                            foundFilament = true;
                            printButton.gameObject.SetActive(true);
                            printButton.onClick.RemoveAllListeners(); // Clear previous listeners to avoid multiple calls
                            printButton.onClick.AddListener(() =>
                            {
                                printingUI.SetActive(true);
                                // You can also pass filament data to the printing UI here if needed
                                printModel.Print(filament, tableid, nameText.text.Trim(), colorText.text.Trim(), int.Parse(leftText.text.Replace("%", "").Trim()));
                            });
                            filamentFound = true;
                            foundFilament = true;
                            filamentData = filament; // Assign the found filament data
                            return;
                        }
                        else
                        {
                            print("Filament Not Found: " + filament.filamentName.Trim());
                            avaibalityText.text = "Not Available";
                            avaibalityText.color = Color.red;
                            printButton.gameObject.SetActive(false);
                        }
                        filamentFound = false;
                    }

                    //For worker
                    else
                    {
                        if (filamnentName == filament.filamentName.Trim() && color == filament.color.Trim() && infill <= int.Parse(filament.left.Trim()))
                        {
                            filamentFound = true;
                            filamentData=filament; // Assign the found filament data
                            return;
                        }
                    }
                    filamentFound = false;
                }
            }
            else
            {
                //donothing
                filamentFound = false;
            }
        }
    }
}