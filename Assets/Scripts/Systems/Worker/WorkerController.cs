using UnityEngine;
using UnityStandardAssets.Characters.ThirdPerson;
using VampireStudios.NPC;
using VampireStudios.Systems.Data;

namespace VampireStudios.Systems.Worker
{
    public class WorkerController : MonoBehaviour
    {
        private NPCOrder customer;
        public bool printingDone;
        public string printedFilamentName, printedColor;
        public int printedInfill;

        void Start()
        {
            // Optional: a worker without this component just plays its Animator's idle.
            if (TryGetComponent(out ThirdPersonCharacter character))
                character.Move(Vector3.zero, false, false);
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

        public void TakeOrder(string filamentName, string color, int infill, NPCOrder npc)
        {
            customer = npc;
            filamentName = CleanString(filamentName);
            color = CleanString(color);

            var printing = GetComponent<PrintModelForWorker>();
            bool filamentFound = false;
            FilamentData filamentData = null;

            if (printing != null && FilamentChecker.instance != null)
                FilamentChecker.instance.FindFilament(false, 1, out filamentFound, out filamentData, filamentName, color, infill);

            if (!filamentFound)
            {
                customer.RejectOrder();
                return;
            }

            customer.AcceptOrder();
            StartCoroutine(printing.Print(filamentData, filamentName, color, infill, Deliver));
        }

        private void Deliver(GameObject model)
        {
            if (customer == null)   // the customer left while we were printing
            {
                Destroy(model);
                return;
            }

            model.transform.SetParent(customer.transform);
            customer.orderDelivered = true;
        }
    }
}
