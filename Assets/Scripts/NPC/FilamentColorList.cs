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
            // Load colors.csv
            AsyncOperationHandle<TextAsset> colorHandle = Addressables.LoadAssetAsync<TextAsset>("colors");
            yield return colorHandle;

            if (colorHandle.Status == AsyncOperationStatus.Succeeded)
            {
                string[] colorCsvData = colorHandle.Result.text.Split('\n');
                filamentColors = new List<string>(colorCsvData);
            }
            else
            {
                Debug.LogError("Failed to load colors.csv from Addressables: " + colorHandle.OperationException);
                filamentColors = new List<string>();
            }
            Addressables.Release(colorHandle);

            // Load filaments.csv
            AsyncOperationHandle<TextAsset> filamentHandle = Addressables.LoadAssetAsync<TextAsset>("filaments");
            yield return filamentHandle;

            if (filamentHandle.Status == AsyncOperationStatus.Succeeded)
            {
                string[] filamentCsvData = filamentHandle.Result.text.Split('\n');
                filaments = new List<string>(filamentCsvData);
            }
            else
            {
                Debug.LogError("Failed to load filaments.csv from Addressables: " + filamentHandle.OperationException);
                filaments = new List<string>();
            }
            Addressables.Release(filamentHandle);

            filamentColors.RemoveAll(color => color.Trim() == ""); // Remove empty lines
            filaments.RemoveAll(filament => filament.Trim() == ""); // Remove empty lines
            filamentsForDropDown = filaments.Skip(1).ToList();
        }

        private void Update()
        {
            
        }
    }

    
}