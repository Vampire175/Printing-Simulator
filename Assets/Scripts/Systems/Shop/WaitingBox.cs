using Unity.VisualScripting;
using UnityEngine;
using VampireStudios.Systems.Worker;

namespace VampireStudios.Systems.Shop
{
    public class NPCOrderDetails { 
        public string filamentType,color;
        public float infill;
    }
  
    public class WaitingBox : MonoBehaviour
    {
        public bool isOccupied = false;
        public int priority = 0; // Lower numbers have higher priority
        public WorkerController assignedWorker;


    }
}