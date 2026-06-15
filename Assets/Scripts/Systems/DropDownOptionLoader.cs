using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using VampireStudios.NPC;

namespace VampireStudios.Systems.Shop
{
    public class DropDownOptionLoader : MonoBehaviour
    {
        private TMP_Dropdown dropdown;
        public bool infillDropdown = false, colorDropdown = false, filamentDropdown = false;
        private void Start()
        {
            dropdown = GetComponent<TMP_Dropdown>();

            if (infillDropdown)
            {
                List<string> infillOptions = new List<string>();
                for (int i = 1; i <= 100; i++)
                {
                    infillOptions.Add(i + "%");
                }
                dropdown.AddOptions(infillOptions);
                return;
            }

            if (colorDropdown)
            {
                dropdown.AddOptions(FilamentColorList.filamentColors);
                return;
            }

            if (filamentDropdown)
            {
                
                dropdown.AddOptions(FilamentColorList.filamentsForDropDown);
                return;
            }
        }
    }
}