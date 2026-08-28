using ExcelDataReader;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
namespace VampireStudios.NPC
{
    public class FilamentColorList : MonoBehaviour
    {

        public static List<string> filamentColors;
        public static List<string> filaments, filamentsForDropDown;
        private void Awake()
        {
            StartCoroutine(LoadCSVFiles());

        }

        private IEnumerator LoadCSVFiles()
        {
            #region colors
            // Load the file as a TextAsset via Addressables
            var handle = Addressables.LoadAssetAsync<TextAsset>("colors");
            yield return handle;
            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError($"Failed to load banned words: {handle.OperationException}");
                yield break;
            }
            
            byte[] data = handle.Result.bytes;
            using (MemoryStream stream = new MemoryStream(data))
            using (var reader = ExcelReaderFactory.CreateReader(stream))
            {
                while (reader.Read())
                {
                    if (reader.FieldCount == 0) continue;
                    var value = reader.GetValue(0);
                    if (value == null) continue;
                    string word = value.ToString().Trim().ToLower();
                    if (!string.IsNullOrEmpty(word))
                        filamentColors.Add(word);
                }
            }
            // Release the asset handle to free memory
            Addressables.Release(handle);
            #endregion

            #region filament
            // Load the .bytes file as a TextAsset via Addressables
            var filamentHandler = Addressables.LoadAssetAsync<TextAsset>("filaments");
            yield return filamentHandler;
            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError($"Failed to load banned words: {filamentHandler.OperationException}");
                yield break;
            }

            byte[] filamentData = filamentHandler.Result.bytes;
            using (MemoryStream filamentStream = new MemoryStream(filamentData))
            using (var filamentReader = ExcelReaderFactory.CreateReader(filamentStream))
            {
                while (filamentReader.Read())
                {
                    if (filamentReader.FieldCount == 0) continue;
                    var value = filamentReader.GetValue(0);
                    if (value == null) continue;
                    string word = value.ToString().Trim().ToLower();
                    if (!string.IsNullOrEmpty(word))
                        filaments.Add(word);
                }
            }
            // Release the asset handle to free memory
            Addressables.Release(filamentHandler);
            #endregion
            filamentColors.RemoveAll(color => color.Trim() == ""); // Remove empty lines
            filaments.RemoveAll(filament => filament.Trim() == ""); // Remove empty lines
            filamentsForDropDown = filaments.Skip(1).ToList();
        }
    }
}