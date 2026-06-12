using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

namespace VampireStudios.NPC
{
    public class FilamentColorList : MonoBehaviour
    {
 
        public static List<string> filamentColors;
        public static List<string> filaments,filamentsForDropDown;

        private void Awake()
        {
            StartCoroutine(LoadCSVFiles());
            
        }
        
        private IEnumerator LoadCSVFiles()
        {
            // Load colors.csv
            string colorPath = Path.Combine(Application.streamingAssetsPath, "colors.csv");
            using (UnityWebRequest colorRequest = UnityWebRequest.Get(colorPath))
            {
                yield return colorRequest.SendWebRequest();
                string[] colorCsvData = colorRequest.downloadHandler.text.Split('\n');
                filamentColors = new List<string>(colorCsvData);
                
            }

            // Load filaments.csv
            string filamentPath = Path.Combine(Application.streamingAssetsPath, "filaments.csv");
            using (UnityWebRequest filamentRequest = UnityWebRequest.Get(filamentPath))
            {
                yield return filamentRequest.SendWebRequest();
                string[] filamentCsvData = filamentRequest.downloadHandler.text.Split('\n');
                filaments = new List<string>(filamentCsvData);
            }

            filamentColors.RemoveAll(color => color.Trim() == ""); // Remove empty lines
                filaments.RemoveAll(filament => filament.Trim() == ""); // Remove empty lines
            filamentsForDropDown=filaments.Skip(1).ToList();

        }



    }
}