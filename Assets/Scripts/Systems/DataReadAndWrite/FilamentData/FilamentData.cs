using UnityEngine;
using System;

namespace VampireStudios.Systems.Data
{
    public class FilamentData : MonoBehaviour
    {
        public string filamentName;
        public string color;
        public string left;

        [NonSerialized]
        public bool isAnythingChanged=false;
    }
}