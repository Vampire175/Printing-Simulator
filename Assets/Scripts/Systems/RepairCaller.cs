using System;
using UnityEngine;
using UnityEngine.UI;

namespace VampireStudios.Systems
{
    public enum RepairTasks
    {
        OpenPrinter,
        CleanMotherboard,
        FixWires,
        OilGears,
        ClosePrinter,
        RepairComplete
    }
    public class RepairCaller : MonoBehaviour
    {

        [SerializeField]private Printer printer;
        [SerializeField] private GameObject repairUI,printeropen,cleanboardUI,fixwiresUI,oilGears,closePrinter,confirmationUI;
        private RepairTasks currentTask;
        public bool isRepairing = false;

        [SerializeField] private Button yesButton;

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<CharacterController>() != null)
                repairUI.SetActive(true);
                yesButton.onClick.RemoveAllListeners();
 yesButton.onClick.AddListener(StartRepair);
        }


        public void StartRepair()
        {
            isRepairing = true;
            currentTask= RepairTasks.OpenPrinter;
        }

        public void NextTask()
        {
            currentTask++;
        }

        private void OnTriggerExit(Collider other) {
 if (!isRepairing && other.GetComponent<CharacterController>() != null) repairUI.SetActive(false);
 }
 private void Update() {
 if (!isRepairing) return; // run only for the printer being repaired
            if(currentTask == RepairTasks.CleanMotherboard)
            {
                cleanboardUI.SetActive(true);
                printeropen.SetActive(false);
            }
            if(currentTask == RepairTasks.FixWires)
            {
                cleanboardUI.SetActive(false);
                fixwiresUI.SetActive(true);
            }
            if(currentTask == RepairTasks.OilGears)
            {
                fixwiresUI.SetActive(false);
                oilGears.SetActive(true);
            }
            if (currentTask == RepairTasks.ClosePrinter)
            {
                closePrinter.SetActive(true);
                oilGears.SetActive(false);
            }
            if(currentTask == RepairTasks.RepairComplete)
            {
                closePrinter.SetActive(false);
                confirmationUI.SetActive(true);
                repairUI.SetActive(false);
                isRepairing = false;
 GameJuice.Cheer("PRINTER FIXED!");
 PlayerPrefs.SetInt($"TotalModelsPrinted{printer.index}", 0);
            }
        }

    }
}