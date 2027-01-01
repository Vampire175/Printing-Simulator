using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Unity.Services.CloudSave;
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

        public async Task SaveRating()
        {
            
            SaveFiles.Save(ratingText.text, AllPaths.ratingPath + ".vmbin");
            LeaderboardsMenu.AddScore();
            var cloudrating = new Dictionary<string, object> { { "rating", ratingText.text } };
            try { await CloudSaveService.Instance.Data.Player.SaveAsync(cloudrating); }
 catch (System.Exception e) { Debug.LogWarning("Cloud save skipped: " + e.Message); }
        }

        private void LoadRating()
        {
            ratingText.text = int.TryParse(ReadFiles.Load(AllPaths.ratingPath + ".vmbin"), out int r) ? r.ToString() : "0";
        }
    }
}