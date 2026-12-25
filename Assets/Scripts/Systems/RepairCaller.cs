using UnityEngine;

namespace VampireStudios.Systems
{
    public enum RepairTasks
    {
        OpenPrinter,
        CleanMotherboard,
        FixWires,
        OilGears,
        ClosePrinter
    }
    public class RepairCaller : MonoBehaviour
    {
        [SerializeField] private GameObject repairUI;
        private RepairTasks currentTask;
        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            repairUI.SetActive(true);
        }

        public void PrinterRepair()
        {

        }

        private void Update()
        {
            if(currentTask == RepairTasks.OpenPrinter)
            {

            }
        }

    }
}