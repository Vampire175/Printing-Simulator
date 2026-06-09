using UnityEngine;

namespace VampireStudios.System
{
    public class ScreenController : MonoBehaviour
    {
        [SerializeField] private GameObject[] FilamentScreens;


        public void DisableAllScreens()
        {
            foreach (var item in FilamentScreens)
            {
                item.SetActive(false);
            }
        }

        public void EnableChildren()
        {
            FilamentScreens[0].SetActive(true);
        }
    }
}