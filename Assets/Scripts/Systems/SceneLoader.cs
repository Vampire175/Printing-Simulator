using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace VampireStudios.Systems
{
    public class SceneLoader : MonoBehaviour
    {
        [SerializeField] private Slider slider;
        [SerializeField] private GameObject loadingUI;
        public void Play()
        {
            loadingUI.SetActive(true);
            slider.value = 0;
            
            StartCoroutine(LoadSceneAsync());
        }

        public void Exit()
        {
            Application.Quit();
        }

        IEnumerator LoadSceneAsync()
        {
            AsyncOperation load = SceneManager.LoadSceneAsync(1);

            while (!load.isDone)
            {
                slider.value = load.progress;
                yield return null;
            }
        }
    }
}