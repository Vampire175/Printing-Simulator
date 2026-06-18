using UnityEngine;

namespace VampireStudios.Systems
{
    public class Printer : MonoBehaviour
    {
        [SerializeField]private GameObject npcDataObject;
        public float printingTime = 100,printingQuality=30;
        public bool isPrinting = false;
        public CashCounterManager npcData;

        private void Start()
        {
            npcData = npcDataObject.GetComponent<CashCounterManager>();
        }

        
    }
}