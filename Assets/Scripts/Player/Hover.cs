using UnityEngine;

namespace VampireStudios.Player
{
    public class Hover : MonoBehaviour
    {
        [SerializeField] private GameObject interactButton;
        private bool toggle=false;
        // Update is called once per frame
        void Update()
        {
            Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            Debug.DrawRay(ray.origin, ray.direction, Color.red);

            if (Physics.Raycast(ray, out RaycastHit hit, 8f))
            {
                Interact interact = hit.collider.GetComponent<Interact>();
                if (interact == null)
                {
                    toggle=false;
                    return;
                }
                if (!interact.isInteractable)
                {
                    toggle=false;
                    return;
                }
                toggle=true;
                
            }


            if(toggle)
            {
                interactButton.SetActive(true);
            }
            else
            {
                interactButton.SetActive(false);
            }
        }
    }
}