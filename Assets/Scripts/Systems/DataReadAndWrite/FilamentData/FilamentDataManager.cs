using UnityEngine;
using System.Threading.Tasks;
using NUnit.Framework;
using System.Collections.Generic;
using System.IO;

namespace VampireStudios.System.Data
{
    public class FilamentDataManager : MonoBehaviour
    {
        [SerializeField]private GameObject[] filamentsPrefab;
        private void Start()
        {
            string[] files = Directory.GetFiles(AllPaths.filamentDirectoryPath, "*.json");
            try
            {
                foreach (var item in files)
                {
                    ReadFiles.Load(item);
                }
            }
            catch(DirectoryNotFoundException ex)
            {
                
            }
        }

        [ContextMenu("Save Data")]
        public void SaveFilamentData()
        {
            GameObject[] filaments = GameObject.FindGameObjectsWithTag("Filament");

            List<FilamentData> filamentDataList = new List<FilamentData>();

            foreach (GameObject filament in filaments)
            {
                filamentDataList.Add(filament.GetComponent<FilamentData>());//Here we add all the filament data to FilamentData list
            }

            foreach (var item in filamentDataList)
            {
                string data = JsonUtility.ToJson(item);
                SaveAsync(data);
            }
        }


        async void SaveAsync(string json)
        {
            await Task.Run(() => SaveFiles.Save(json,AllPaths.filamentInfoPath));
        }

        private void FilamentDataInstantiator(string data)
        {
            FilamentData filamentData = JsonUtility.FromJson<FilamentData>(data);
            foreach (var item in filamentsPrefab)
            {
                if (item.name == filamentData.filamentName)
                {
                   
                    if (filamentData.filamentColor == "Red")
                    {
                        
                    }
      
                    //filament.GetComponent<FilamentData>().left = filamentData.left;
                }
            }
        }
    }
}