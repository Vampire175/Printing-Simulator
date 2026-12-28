using UnityEngine;

namespace VampireStudios.Systems
{
    // Attach to the upgrader zone. Its collider must have "Is Trigger" ticked.
    public class UpgradeCaller : MonoBehaviour
    {
        [SerializeField] private UpgraderLogic upgraderLogic;
        [SerializeField] private Printer printer;

        private void OnTriggerEnter(Collider other)
        {
            if (!IsPlayer(other)) return;

            if (!upgraderLogic || !printer)
            {
                Debug.LogError($"{name}: assign Upgrader Logic and Printer in the Inspector.", this);
                return;
            }

            upgraderLogic.SetPrinter(printer);
            upgraderLogic.gameObject.SetActive(true);
        }

        private void OnTriggerExit(Collider other)
        {
            if (IsPlayer(other) && upgraderLogic)
                upgraderLogic.gameObject.SetActive(false);
        }

        private static bool IsPlayer(Collider other) => other.GetComponent<CharacterController>() != null;
    }
}