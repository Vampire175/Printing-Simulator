using ExcelDataReader;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace VampireStudios.Systems
{
    public class UsernameRegister : MonoBehaviour
    {
        private static List<string> bannedWords = new List<string>();
        private const string bannedWordsAddress = "abusivewords";

        private void Start()
        {



            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            StartCoroutine(LoadBannedWords());
        }

        private IEnumerator LoadBannedWords()
        {
            // Load the .bytes file as a TextAsset via Addressables
            var handle = Addressables.LoadAssetAsync<TextAsset>(bannedWordsAddress);
            yield return handle;

            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError($"Failed to load banned words: {handle.OperationException}");
                yield break;
            }

            // Get the raw bytes of the .xlsx file
            byte[] data = handle.Result.bytes;

            using (MemoryStream stream = new MemoryStream(data))
            using (var reader = ExcelReaderFactory.CreateReader(stream))
            {
                while (reader.Read())
                {
                    if (reader.FieldCount == 0) continue;

                    var value = reader.GetValue(0);
                    if (value == null) continue;

                    string word = value.ToString().Trim().ToLower();
                    if (!string.IsNullOrEmpty(word))
                        bannedWords.Add(word);
                }
            }

            // Release the asset handle to free memory
            Addressables.Release(handle);

            Debug.Log($"Loaded {bannedWords.Count} banned words.");
        }




        public static bool CheckForProfanity(string username)
        {
            print("Checking username for profanity: " + username);
            username = username.ToLower().Trim();

            foreach (string word in bannedWords)
            {
                if (username.Contains(word))
                    return true;
            }

            username = username.Replace(" ", "");
            username = username.Replace("@", "a");
            username = username.Replace("*", "a");
            username = username.Replace("4", "a");

            foreach (string word in bannedWords)
            {
                if (username.Contains(word))
                    return true;
            }

            username = username.Replace(" ", "");
            username = username.Replace("*", "i");
            username = username.Replace("l", "i");
            username = username.Replace("1", "i");

            foreach (string word in bannedWords)
            {
                if (username.Contains(word))
                    return true;
            }

            username = username.Replace(" ", "");
            username = username.Replace("*", "o");
            username = username.Replace("0", "o");
            username = username.Replace("@", "o");

            foreach (string word in bannedWords)
            {
                if (username.Contains(word))
                    return true;
            }


            username = username.Replace(" ", "");
            username = username.Replace("*", "v");
            username = username.Replace("u", "v");

            foreach (string word in bannedWords)
            {
                if (username.Contains(word))
                    return true;
            }

            username = username.Replace(" ", "");
            username = username.Replace("1", "l");

            foreach (string word in bannedWords)
            {
                if (username.Contains(word))
                    return true;
            }

            username = username.Replace(" ", "");
            username = username.Replace("3", "e");
            username = username.Replace("*", "e");

            foreach (string word in bannedWords)
            {
                if (username.Contains(word))
                    return true;
            }

            username = username.Replace(" ", "");
            username = username.Replace("5", "s");
            username = username.Replace("$", "s");

            foreach (string word in bannedWords)
            {
                if (username.Contains(word))
                    return true;
            }

            username = username.Replace(" ", "");
            username = username.Replace("7", "t");

            foreach (string word in bannedWords)
            {
                if (username.Contains(word))
                    return true;
            }

            return false;
        }

        public async void DeleteAccount()
        {
            try
            {
                
                await Unity.Services.Authentication.AuthenticationService.Instance.DeleteAccountAsync();
                Debug.Log("Account deleted successfully");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Delete account failed: {ex}");
            }
        }

    }
}