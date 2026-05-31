using System.IO;
using System.Security.Cryptography;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.InputSystem;

namespace VampireStudios.System.Data
{
    public class ReadFiles : MonoBehaviour
    {
        public static string Load(string path)
        {
            if (!File.Exists(path)) return null;
            byte[] data = File.ReadAllBytes(path);
            using var aes = Aes.Create();
            aes.Key = AllPaths.KEY; aes.IV = AllPaths.IV;
            using var ms = new MemoryStream(data);
            using var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using var sr = new StreamReader(cs);
            return sr.ReadToEnd();
        }
    }
}