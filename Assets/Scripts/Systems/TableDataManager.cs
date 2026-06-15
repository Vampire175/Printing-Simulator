using System;
using System.Collections.Generic;
using UnityEngine;

namespace VampireStudios.Systems
{
    public class TableDataManager : MonoBehaviour
    {
        public static List<Printer> printers = new List<Printer>();
        
        private void Start()
        {
            GameObject[] printerObjects = GameObject.FindGameObjectsWithTag("Printer");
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