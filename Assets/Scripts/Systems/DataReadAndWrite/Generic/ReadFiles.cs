using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace VampireStudios.Systems.SaveAndReadFiles
{
    public class ReadFiles : MonoBehaviour
    {
        public static ReadFiles instance;

        private void Awake()
        {
            instance = this;
        }

       
        public static string Load(string path)
        {
            try
            {
                BinaryFormatter formatter = new BinaryFormatter();
                FileStream stream = new FileStream(path, FileMode.Open);
                string data = formatter.Deserialize(stream) as string;
                stream.Close();
                return data;
            }
            catch (DirectoryNotFoundException)
            {
                print("File Not Found!");
                return "";
            }
            catch (NullReferenceException)
            {
                return ""; // Wrong password or corrupted data
            }
            catch (SerializationException) {
                print("Player is caught cheating!");
                return ""; 
            }
        }
    }
}