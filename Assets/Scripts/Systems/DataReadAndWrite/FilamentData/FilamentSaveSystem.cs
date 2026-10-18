
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.CloudSave;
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

            // delete old local files
            string[] existingFiles = Directory.GetFiles(AllPaths.filamentDirectoryPath, "*.vmbin", SearchOption.AllDirectories);
            foreach (string file in existingFiles)
                File.Delete(file);

            List<string> filamentJsons = new List<string>();

            for (int i = 0; i < activeFilaments.Length; i++)
            {
                FilamentData data = activeFilaments[i].GetComponent<FilamentData>();
                string json = JsonUtility.ToJson(data, prettyPrint: true);

                SaveFiles.Save(json, $"{AllPaths.filamentDirectoryPath}filament_{i + 1}.vmbin");
                filamentJsons.Add(json);
                data.isAnythingChanged = false;
            }

            SaveFiles.Save(activeFilaments.Length.ToString(), $"{AllPaths.filamentCount}.vmbin");

            _ = SaveFilamentsToCloud(filamentJsons);

            
        }

        private static async Task SaveFilamentsToCloud(List<string> filamentJsons)
        {
            foreach(var item in filamentJsons)
            {
                var cloudFilaments = new Dictionary<string, object> { { $"filament_{filamentJsons.IndexOf(item)+1}", item } };
                await CloudSaveService.Instance.Data.Player.SaveAsync(cloudFilaments);
            }
        }

        public void LoadFilaments()
        {
            string dir = AllPaths.filamentDirectoryPath;

            if (!Directory.Exists(dir))
            {
                Debug.Log("FilamentSaveSystem: No filament directory found, nothing to load.");
                return;
            }

            // Build the color -> prefab lookup once, instead of Array.Find per file
            var prefabByColor = new Dictionary<string, GameObject>();
            foreach (var f in allFilaments)
            {
                if (f != null && f.filamentPrefab != null && !prefabByColor.ContainsKey(f.color))
                    prefabByColor.Add(f.color, f.filamentPrefab);
            }

            // The "filament_*" filter keeps the count file (or anything else) from being picked up
            string[] files = Directory.GetFiles(dir, "filament_*.vmbin", SearchOption.TopDirectoryOnly);

            int loaded = 0;

            foreach (string filePath in files)
            {
                try
                {
                    string json = ReadFiles.Load(filePath);

                    if (string.IsNullOrEmpty(json))
                    {
                        Debug.LogWarning($"FilamentSaveSystem: Empty or invalid file skipped: {filePath}");
                        continue;
                    }

                    string targetColor = ExtractColorFromJsonText(json);

                    if (!prefabByColor.TryGetValue(targetColor, out GameObject filamentPrefab))
                    {
                        Debug.LogWarning($"FilamentSaveSystem: Could not find a prefab with color '{targetColor}' in the database.");
                        continue;
                    }

                    GameObject instance = Instantiate(filamentPrefab, Vector3.zero, Quaternion.identity);
                    FilamentData component = instance.GetComponent<FilamentData>();

                    JsonUtility.FromJsonOverwrite(json, component);
                    FilamentChecker.filamentObjects.Add(component);

                    loaded++;
                }
                catch (Exception e)
                {
                    // One corrupted file shouldn't stop the rest from loading
                    Debug.LogWarning($"FilamentSaveSystem: Failed to load {filePath}: {e.Message}");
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
