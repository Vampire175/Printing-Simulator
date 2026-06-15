using UnityEngine;

namespace VampireStudios.Player
{
    public class Hover : MonoBehaviour
    {
        [SerializeField] private GameObject interactButton;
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
                    interactButton.SetActive(false);
                    return;
                }
                if (!interact.isInteractable)
                {
                    interactButton.SetActive(false);
                    return;
                }
                interactButton.SetActive(true);
            }

        }
    }
}