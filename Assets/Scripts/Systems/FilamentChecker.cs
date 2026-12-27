using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VampireStudios.Player;
using VampireStudios.Systems.Data;

namespace VampireStudios.Systems
{
    public class FilamentChecker : MonoBehaviour
    {
        public static List<FilamentData> filamentObjects = new List<FilamentData>();
        [SerializeField] private List<FilamentData> filamentDataList = new List<FilamentData>();
        [SerializeField] private TextMeshProUGUI nameText, colorText, leftText;
        [SerializeField]private TMP_Dropdown nameD,colorD,leftD;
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

        public void CheckDefaultFilament()
        {
            bool found;
            FilamentData data;
            nameD.value = 0;
            colorD.value = 0;
            leftD.value = 0;
            FindFilament(false, -1, out found, out data,"PLA","Red",1);
            if(found)
            {
                avaibalityText.text = "Available";
                avaibalityText.color = Color.green;
                printButton.gameObject.SetActive(true);
                printButton.onClick.RemoveAllListeners(); // Clear previous listeners to avoid multiple calls
                printButton.onClick.AddListener(() =>
                {
                    // Player orders: the trace must be drawn and submitted before printing
                    if (TutorialSystem.isTutorialFinished && TraceChallenge.Instance != null && !TraceChallenge.Instance.HasSubmitted)
                    {
                        TraceChallenge.Instance.AskToDrawFirst();
                        return;
                    }
                    printingUI.SetActive(true);
                    // You can also pass filament data to the printing UI here if needed
                    printModel.Print(data, 0, "PLA", "Red", 1);
                });
            }
            else
            {
                avaibalityText.text = "Not Available";
                avaibalityText.color = Color.red;
                printButton.gameObject.SetActive(false);
            }
        }

        public void OnTableDropdownChanged(int tableid)
        {
            bool found;
            FilamentData data;
            FindFilament(false, tableid, out found, out data);
        }

        public void FindFilament(bool foundFilament, int tableid, out bool filamentFound, out FilamentData filamentData, string filamnentName = null, string color = null, int infill = 0)
        {
            filamentFound = false; // default so all code paths have it assigned (e.g. empty list)
            filamentData = null; // default so all code paths have it assigned

            if (!foundFilament)
            {
                foreach (var filament in filamentObjects)
                {
                    if (tableid == 0)
                    {
                        string uiName = CleanString(nameText.text);
                        string uiColor = CleanString(colorText.text);
                        string leftui = CleanString(leftText.text.Split(".")[0]);

                        int uiLeft = int.TryParse(leftui, out int result) ? result : 0;

                        string filName = CleanString(filament.filamentName);
                        string filColor = CleanString(filament.color);
                        int filLeft = int.Parse(filament.left.ToString().Trim());

                        if (uiName == filName && uiColor == filColor && uiLeft <= filLeft)
                        {

                            avaibalityText.text = "Available";
                            avaibalityText.color = Color.green;
                            foundFilament = true;
                            printButton.gameObject.SetActive(true);
                            printButton.onClick.RemoveAllListeners(); // Clear previous listeners to avoid multiple calls
                            printButton.onClick.AddListener(() =>
                            {
                                // Player orders: the trace must be drawn and submitted before printing
                                if (TutorialSystem.isTutorialFinished && TraceChallenge.Instance != null && !TraceChallenge.Instance.HasSubmitted)
                                {
                                    TraceChallenge.Instance.AskToDrawFirst();
                                    return;
                                }
                                printingUI.SetActive(true);
                                // You can also pass filament data to the printing UI here if needed
                                printModel.Print(filament, tableid, uiName, uiColor, uiLeft);
                            });
                            filamentFound = true;
                            foundFilament = true;
                            filamentData = filament; // Assign the found filament data
                            return;
                        }
                        else
                        {


                            avaibalityText.text = "Not Available";
                            avaibalityText.color = Color.red;
                            printButton.gameObject.SetActive(false);
                        }
                        filamentFound = false;
                    }

                    //For worker
                    else
                    {
                        string filName = filament.filamentName.Trim();
                        string filColor = filament.color.Trim();

                        if (filamnentName == filName && color == filColor && infill <= filament.left)
                        {
                            filamentFound = true;
                            filamentData = filament; // Assign the found filament data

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


        string CleanString(string input)
        {
            return input
                        .Replace("%", "")
                        .Replace("\r", "")
                        .Replace("\n", "")
                        .Replace("\uFEFF", "")
                        .Replace("\u200B", "")
                        .Trim();
        }
    }
}