using UnityEngine;

namespace VampireStudios.Systems
{
    public class UpgraderLogic : MonoBehaviour
    {
        [SerializeField]private Printer printer;

        public void UpgradePrinter()
        {
            printer.UpgradePrinter();
        }
    }
}