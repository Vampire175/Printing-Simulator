using UnityEngine;

namespace VampireStudios.Systems
{
    public class InternetChecker : MonoBehaviour
    {
        [SerializeField] private GameObject noInternetUI;
        private void Start()
        {
            InvokeRepeating(nameof(CheckInternetConnection), 0f, 5f);
        }

        public void CheckInternetConnection()
        {
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                Time.timeScale = 0f;
                noInternetUI.SetActive(true);
            }
            else
            {
                Time.timeScale = 1f;
                noInternetUI.SetActive(false);
            }
        }
    }
}