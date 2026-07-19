using UnityEngine;
using UnityStandardAssets.Characters.ThirdPerson;
using VampireStudios.NPC;
using VampireStudios.Systems.Data;

namespace VampireStudios.Systems.Worker
{
    public class WorkerController : MonoBehaviour
    {
        private ThirdPersonCharacter character;
        private NPCOrder customer;
        public bool printingDone;
        public string printedFilamentName, printedColor;
        public int printedInfill;
        private GameObject printedModel;
        void Start()
        {
            character = GetComponent<ThirdPersonCharacter>();
            character.Move(Vector3.zero, false, false);//Set worker as idle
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

        public void TakeOrder(string filamentName,string color, int infill,NPCOrder npc)
        {
            customer= npc;
            FilamentChecker.instance.FindFilament(false, 1, out bool filamentFound, out FilamentData filamentData, CleanString(filamentName), CleanString(color), infill);
            print("Checking filament");
            if (filamentFound == true) {
                //Accept order and start printing
                customer.AcceptOrder();

                StartPrint(filamentData, CleanString(filamentName), CleanString(color), infill);


                print("Printing started");
            }
            else
            {
                //Reject order if filament not found
                customer.RejectOrder();
            }
        }

        private void Update()
        {
            if (printingDone)
            {
                printedModel.transform.SetParent(customer.transform);
                customer.orderDelivered = true;
                printingDone = false;
            }

        }

        private async void StartPrint(FilamentData filamentData, string filamentName, string color, int infill)
        {
            printedModel = await GetComponent<PrintModelForWorker>().StartPrintingAsync(filamentData, CleanString(filamentName), CleanString(color), infill,this);
            
        }
    }
}