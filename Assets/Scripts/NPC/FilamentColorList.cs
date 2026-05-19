using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace VampireStudios.NPC
{
    public class FilamentColorList : MonoBehaviour
    {
 
        public static List<string> filamentColors;
        public static List<string> filaments;

        private void Awake()
        {
            string colorpath = Path.Combine(Application.streamingAssetsPath, "colors.csv");
            string[] colorcsvdata = File.ReadAllLines(colorpath);
            filamentColors = new List<string>(colorcsvdata);

            string filamentPath = Path.Combine(Application.streamingAssetsPath, "filaments.csv");
            string[] filamentCsvData = File.ReadAllLines(filamentPath);
            filaments = new List<string>(filamentCsvData);
        }
    

    }
}