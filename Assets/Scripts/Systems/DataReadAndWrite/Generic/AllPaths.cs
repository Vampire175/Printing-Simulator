using System.Text;
using UnityEngine;

namespace VampireStudios.System.Data
{
    public class AllPaths
    {
        public static readonly string filamentDirectoryPath = Application.persistentDataPath + "/Data/Filaments/";

        public static readonly string filamentInfoPath = filamentDirectoryPath + "filamentInfo.json";
        

        public static readonly byte[] KEY = Encoding.UTF8.GetBytes("1234567890123456"); // 16 chars
        public static readonly byte[] IV = Encoding.UTF8.GetBytes("abcdefghijklmnop"); // 16 chars
    }
}