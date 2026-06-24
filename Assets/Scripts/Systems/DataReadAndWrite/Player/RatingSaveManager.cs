using System.IO;

using UnityEngine;
using UnityEngine.UI;
using VampireStudios.Systems.Data;

namespace VampireStudios.Systems.SaveAndReadFiles
{
    public class RatingSaveManager : MonoBehaviour
    {

        [SerializeField]private Text ratingText;

        public static RatingSaveManager instance;

        private void Awake()
        {
            instance = this;
        }

        private void Start()
        {
            if (!Directory.Exists(AllPaths.playerDirectoryPath))
            {
                Directory.CreateDirectory(AllPaths.playerDirectoryPath);
                
            }

            if (!File.Exists(AllPaths.ratingPath + ".vmbin"))
            {
                SaveFiles.Save("0", $"{AllPaths.ratingPath}.vmbin");
            }
            LoadRating();
        }

        public void SaveRating()
        {
            
            SaveFiles.Save(ratingText.text, AllPaths.ratingPath + ".vmbin");
        }

        private void LoadRating()
        {
            ratingText.text = ReadFiles.Load(AllPaths.ratingPath + ".vmbin");
        }
    }
}