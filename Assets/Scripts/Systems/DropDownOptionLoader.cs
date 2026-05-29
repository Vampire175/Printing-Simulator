using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace VampireStudios.System.Shop
{
    public class DropDownOptionLoader : MonoBehaviour
    {
        public List<string> filamentOptions = new List<string>();
        private TMP_Dropdown dropdown;
        private void Start()
        {
            dropdown = GetComponent<TMP_Dropdown>();
            dropdown.AddOptions(filamentOptions);
        }
    }
}