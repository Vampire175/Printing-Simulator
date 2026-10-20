using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Unity.Services.CloudSave;
using Unity.Services.CloudSave.Models;
using UnityEngine;
using VampireStudios.Systems.Data;
using VampireStudios.Systems.SaveAndReadFiles;

namespace VampireStudios.Systems
{
    public class LoadOnSignIn : MonoBehaviour
    {
        public static async void LoadAll()
        {
           
                List<string> filamentJsons = await LoadFilamentJsonsFromCloud();
                if (filamentJsons.Count > 0)
                {
                    // Save the loaded filaments locally
                    for (int i = 0; i < filamentJsons.Count; i++)
                    {
                        SaveFiles.Save(filamentJsons[i], $"{AllPaths.filamentDirectoryPath}filament_{i + 1}.vmbin");
                    }
                    SaveFiles.Save(filamentJsons.Count.ToString(), $"{AllPaths.filamentCount}.vmbin");
                }
                await LoadRating();
            await LoadCoins();

        }
        private static async Task<List<string>> LoadFilamentJsonsFromCloud()
        {
            var jsons = new List<string>();
            

            try
            {
                // Get the count of filaments saved locally, or just load all keys by guessing a max.
                // Better: load all keys for the player, then filter.
                var allKeys = await CloudSaveService.Instance.Data.Player.ListAllKeysAsync();

                var filamentKeys = new HashSet<string>();
                foreach (var keyItem in allKeys)
                {
                    if (keyItem.Key.StartsWith("filament_"))
                        filamentKeys.Add(keyItem.Key);
                }

                if (filamentKeys.Count == 0)
                    return jsons;

                Dictionary<string, Item> data =
                    await CloudSaveService.Instance.Data.Player.LoadAsync(filamentKeys);

                // Sort by index so order matches the save order
                var sortedKeys = new List<string>(data.Keys);
                sortedKeys.Sort((a, b) => ExtractIndex(a).CompareTo(ExtractIndex(b)));

                foreach (var key in sortedKeys)
                    jsons.Add(data[key].Value.GetAs<string>());

               
            }
            catch (CloudSaveException e)
            {
                Debug.LogError($"Cloud load failed: {e}");
            }

            return jsons;
        }

        private static async Task LoadRating()
        {
            var data = await CloudSaveService.Instance.Data.Player.LoadAsync(new HashSet<string> { "rating" });

            if (data.TryGetValue("rating", out var item))
            {
                int rating = item.Value.GetAs<int>();
                print($"Loaded rating: {rating}");
                SaveFiles.Save(rating.ToString(), AllPaths.ratingPath + ".vmbin");
            }
            
        }

        private static async Task LoadCoins()
        {
            var data = await CloudSaveService.Instance.Data.Player.LoadAsync(new HashSet<string> { "coins" });

            if (data.TryGetValue("coins", out var item))
            {
                int coins = item.Value.GetAs<int>();
                SaveFiles.Save(coins.ToString(), AllPaths.playerDirectoryPath + "coins.vmbin");
            }
        }

        private static int ExtractIndex(string key)
        {
            // "filament_12" -> 12
            return int.TryParse(key.Substring("filament_".Length), out int n) ? n : 0;
        }
    }
}