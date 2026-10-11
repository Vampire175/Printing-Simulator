using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;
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

        private static readonly byte[] SecretKey = Encoding.UTF8.GetBytes("662b22d9f74fb76cc1d6f1061de3f40ec890cf768b096ea738d8eadb437903e4");

        private static string ComputeHmac(string data)
        {
            using (HMACSHA256 hmac = new HMACSHA256(SecretKey))
            {
                byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
                return Convert.ToBase64String(hash);
            }
        }

        public static void Save(string data, string path)
        {
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir); // does nothing if it already exists

            using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (BinaryWriter writer = new BinaryWriter(stream))
            {
                writer.Write(data);                // the actual save data
                writer.Write(ComputeHmac(data));   // signature of the data
            }

            
        }

    }
}