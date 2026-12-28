using System;
using System.Collections.Generic;
using UnityEngine;

namespace VampireStudios.Systems
{
    public class TableDataManager : MonoBehaviour
    {
        public static List<Printer> printers = new List<Printer>();
        
        // Awake runs before every Printer.Start(), so each printer can find its index.
        private void Awake()
        {
            GameObject[] printerObjects = GameObject.FindGameObjectsWithTag("Printer");
            printers.Clear(); // the list is static and would keep old printers after a scene reload
            Array.Reverse(printerObjects); // Reverse the array to maintain the order of printers in the scene
            foreach (GameObject printerObject in printerObjects) { 
                Printer printer = printerObject.GetComponent<Printer>();
                if (printer != null)
                {
                    printers.Add(printer);
                }
            }
        }
    } 
}