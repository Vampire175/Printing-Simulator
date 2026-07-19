using UnityEngine;
using System;

namespace VampireStudios.Systems.Data
{
    public class FilamentData : MonoBehaviour
    {
        public string filamentName;
        public string color;
        public int left;

        [NonSerialized]
        public bool isAnythingChanged=false;
    }
}