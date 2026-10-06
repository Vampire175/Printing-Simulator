using System.Collections;
using System.IO;
using Unity.Services.Authentication;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace VampireStudios.Systems
{
    public class SceneLoader : MonoBehaviour
    {
        [SerializeField] private Slider slider;
        [SerializeField] private GameObject loadingScreen;
        public void Play()
        {
            slider.value = 0;
            
            StartCoroutine(LoadSceneAsync());
        }

        public void Exit()
        {
            Application.Quit();
        }

        public void MainMenu()
        {
            SceneManager.LoadScene(0);
        }


        IEnumerator LoadSceneAsync()
        {
            loadingScreen.SetActive(true);
            AsyncOperation load = SceneManager.LoadSceneAsync(1);

            while (!load.isDone)
            {
                slider.value = load.progress;
                yield return null;
            }
        }
    }
}