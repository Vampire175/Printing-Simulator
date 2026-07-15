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
        void Start()
        {
            character = GetComponent<ThirdPersonCharacter>();
            character.Move(Vector3.zero, false, false);//Set worker as idle
        }

        string CleanString(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            return input
                        .Replace("%", "")
                        .Replace("\r", "")
                        .Replace("\n", "")
                        .Trim('\uFEFF', '\u200B', ' ').ToLower();
        }

        public void TakeOrder(string filamentName,string color, int infill,NPCOrder npc)
        {
            customer= npc;
            FilamentChecker.instance.FindFilament(true, 0, out bool filamentFound, out FilamentData filamentData, CleanString(filamentName), CleanString(color), infill);
            if (filamentFound == true) {
                //Accept order and start printing
                customer.AcceptOrder();

                
            }
            else
            {
                //Reject order if filament not found
                customer.RejectOrder();
            }
        }
    }
}