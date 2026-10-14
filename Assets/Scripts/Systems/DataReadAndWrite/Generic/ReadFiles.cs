using Microsoft.CodeAnalysis.CSharp.Syntax;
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
        private static readonly byte[] SecretKey = Encoding.UTF8.GetBytes("662b22d9f74fb76cc1d6f1061de3f40ec890cf768b096ea738d8eadb437903e4");

        private static string ComputeHmac(string data)
        {
            using (HMACSHA256 hmac = new HMACSHA256(SecretKey))
            {
                byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
                return Convert.ToBase64String(hash);
            }
        }

        public static string Load(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    print("File Not Found!");
                    throw new FileNotFoundException();
                }

                string data;
                string storedHmac;

                using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read))
                using (BinaryReader reader = new BinaryReader(stream))
                {
                    data = reader.ReadString();        // must be read in the same order as written
                    storedHmac = reader.ReadString();
                }

                // Recompute the signature and compare
                if (ComputeHmac(data) != storedHmac)
                {
                    print("Player is caught cheating!");
                    return "";
                }

                return data;
            }
            catch (EndOfStreamException)
            {
                print("Player caught cheating!");   // file too short
                return "";
            }
            catch (IOException)
            {
                print("Player caught cheating!");  // locked file, disk error, bad length prefix
                return "";
            }
            catch (ArgumentException)
            {
                print("Player caught cheating!");   // garbage string data
                return "";
            }
        }
    }
}