using UnityEngine;

namespace VampireStudios.Systems.Shop
{
    public class WaitingBox : MonoBehaviour
    {
        public bool isOccupied = false;
        public int priority = 0; // Lower numbers have higher priority
    }
}