using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace VampireStudios.System.Data
{
    public class SaveFiles : MonoBehaviour
    {

        public static void Save(string data,string path)
        {
            using var aes = Aes.Create();
            aes.Key = AllPaths.KEY; aes.IV = AllPaths.IV;
            byte[] encrypted;
            using (var ms = new MemoryStream())
            {
                using var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write);
                using var sw = new StreamWriter(cs);
                sw.Write(data);
                cs.FlushFinalBlock();
                encrypted = ms.ToArray();
            }
            File.WriteAllBytes(path, encrypted);
        }

        
    }
}