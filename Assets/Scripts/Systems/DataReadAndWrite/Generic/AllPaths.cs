using System.IO;
using System.Text;
using UnityEngine;

namespace VampireStudios.Systems.Data
{
    public class AllPaths : MonoBehaviour
    {
        public static string dataPath
        {
            get
            {
                string path = Application.persistentDataPath + "/Data/";
                return path;
            }
        }
        public static string filamentDirectoryPath { get
            {
                string path = dataPath + "/FilamentData/";
                return path;
            }
        }   

        public static string filamentInfoPath { get
            {
                string path = filamentDirectoryPath + "filamentInfo";
                return path;
            }
        }

        public static string filamentCount
        {
            get
            {
                string path = dataPath + "filamentCount";
                return path;
            }
        }

        public static string playerDirectoryPath
        {
            get
            {
                string path = dataPath + "/Player/";
                return path;
            }
        }

        public static string ratingPath
        {
            get
            {
                string path = playerDirectoryPath + "rating";
                return path;
            }
        }
        public static string firsttime
        {
            get
            {
                string path = playerDirectoryPath + "fs";
                return path;
            }
        }

        public static string storeData
        {
            get
            {
                string path = dataPath + "/Store/";
                return path;
            }
        }

        public static string playernamePath
        {
            get
            {
                string path = playerDirectoryPath + "username";
                return path;
            }
        }

        public static string playerPassPath
        {
            get
            {
                string path = playerDirectoryPath + "pass";
                return path;
            }
        }
        public static string lastdayearning
        {
            get
            {
                string path = playerDirectoryPath + "lastdayearning";
                return path;
            }
        }




        private void Start()
        {
            if(!Directory.Exists(dataPath)) Directory.CreateDirectory(dataPath);
        }

    

        [ContextMenu("Delete All Paths")]
        public void DeleteAllPaths()
        {
            if (Directory.Exists(dataPath))
            {
                Directory.Delete(dataPath, true);
                PlayerPrefs.DeleteAll();
                Debug.Log("All paths deleted successfully.");
            }
            else
            {
                //donothing
            }
        }
    }
}