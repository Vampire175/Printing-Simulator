using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

namespace VampireStudios.Systems.SaveAndReadFiles
{
    public class SaveFiles : MonoBehaviour
    {
        public static SaveFiles instance;

        private void Awake()
        {
            instance = this;
        }


        public static void Save(string data, string path)
        {
            
            BinaryFormatter formatter = new BinaryFormatter();
            try {
                FileStream stream = new FileStream(path, FileMode.Create);
                formatter.Serialize(stream, data);
                stream.Close();
                //print($"Saved {data} to {path}");
            }
            catch (DirectoryNotFoundException)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
            }
    }
    } }