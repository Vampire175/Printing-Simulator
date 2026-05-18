using UnityEngine;

namespace VampireStudios.System.Shop
{
    public class WaitingBox : MonoBehaviour
    {
        public bool isOccupied = false;
        public int priority = 0; // Lower numbers have higher priority
    }
}