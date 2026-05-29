using UnityEngine;

namespace VampireStudios.Player
{
    public class ComputerInteract : MonoBehaviour
    {
        [SerializeField] private GameObject computerUI;

        private void Start()
        {
            computerUI.SetActive(false);
        }

        public void ToggleComputer()
        {
            if (computerUI.activeSelf)
            {
                computerUI.SetActive(false);
            }
            else
            {
                computerUI.SetActive(true);
            }
        }
    }
}