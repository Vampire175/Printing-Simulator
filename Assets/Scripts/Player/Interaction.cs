using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VampireStudios.Player
{
    public class Interaction : MonoBehaviour
    {
        #region References
        
        #endregion

        #region Unity Methods
      
        #endregion

        #region Interaction Logic
        public void HandleInteraction()
        {
            Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);

            if (Physics.Raycast(ray, out RaycastHit hit, 8f) &&
                hit.collider.GetComponent<Interact>().isInteractable)
            {
                if(hit.collider.CompareTag("Computer"))
                {
                    hit.collider.GetComponent<ComputerInteract>().ToggleComputer();
                }
            }
        }

        #endregion

    }
}
