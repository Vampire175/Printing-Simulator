
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;
using VampireStudios.Systems.SaveAndReadFiles;

namespace VampireStudios.Systems.Data
{

    public class FilamentSaveSystem : MonoBehaviour
    {
        [Header("Filament Database")]
        [SerializeField] private FilamentScriptableObject[] allFilaments;

        private void Start()
        {
            if (!Directory.Exists(AllPaths.filamentDirectoryPath))
            {
                Directory.CreateDirectory(AllPaths.filamentDirectoryPath);
            }

            if (!File.Exists(AllPaths.filamentCount + ".vmbin"))
            {
                SaveFiles.Save("0", $"{AllPaths.filamentCount}.vmbin");
            }
            LoadFilaments();
        }

        [ContextMenu("Save Filaments")]
        public static void SaveFilaments()
        {
            GameObject[] activeFilaments = GameObject.FindGameObjectsWithTag("Filament");

            List<GameObject> filamentsToSave = new List<GameObject>();
            foreach (var item in activeFilaments)
            {
                if (item.GetComponent<FilamentData>().isAnythingChanged)
                {
                    filamentsToSave.Add(item);
                }
                else;//doNothing
            }

            for (int i=0; i< filamentsToSave.Count; i++)
            {
                FilamentData data = filamentsToSave[i].GetComponent<FilamentData>();
                string json = JsonUtility.ToJson(data, prettyPrint: true);
                SaveFiles.Save(json, $"{AllPaths.filamentDirectoryPath}filament_{Directory.GetFiles(AllPaths.filamentDirectoryPath, "*.vmbin", SearchOption.AllDirectories).Length+1}.vmbin");

                SaveFiles.Save(Directory.GetFiles(AllPaths.filamentDirectoryPath, "*.vmbin", SearchOption.AllDirectories).Length.ToString(), $"{AllPaths.filamentCount}.vmbin");
                data.isAnythingChanged = false;
            }

            Debug.Log($"FilamentSaveSystem: Successfully saved {filamentsToSave.Count} filaments.");
        }


        public void LoadFilaments()
        {
            
            int fileCount = int.Parse(ReadFiles.Load($"{AllPaths.filamentCount}.vmbin"));

            for (int i = 0; i < fileCount; i++)
            {
                string filePath = $"{AllPaths.filamentDirectoryPath}filament_{i}.vmbin";

                if (!File.Exists(filePath)) continue;

                string json = ReadFiles.Load(filePath);

                // 1. Extract the color string directly from the raw JSON text using a Regex match
                string targetColor = ExtractColorFromJsonText(json);

                // 2. Find the correct prefab matching that color
                GameObject filamentPrefab = Array.Find(allFilaments, f => f.color == targetColor)?.filamentPrefab;

                if (filamentPrefab != null)
                {
                    // 3. Instantiate the prefab first
                    GameObject instantiatedFilament = Instantiate(filamentPrefab, Vector3.zero, Quaternion.identity);
                    FilamentData component = instantiatedFilament.GetComponent<FilamentData>();

                    // 4. Safely overwrite the newly created component with your JSON file
                    JsonUtility.FromJsonOverwrite(json, component);
                    FilamentChecker.filamentObjects.Add(component);

                }
                else
                {
                    Debug.LogWarning($"FilamentSaveSystem: Could not find a prefab with color '{targetColor}' in the database.");
                }
            }

        }

        // Helper method to grab the value of "color" straight out of the text
        private string ExtractColorFromJsonText(string json)
        {
            // Looks for "color": "value" inside the text file
            Match match = Regex.Match(json, @"""color""\s*:\s*""([^""]+)""");
            return match.Success ? match.Groups[1].Value : string.Empty;
        }
    }
}
