using UnityEngine;
using VampireStudios.NPC;
using VampireStudios.Systems;
using VampireStudios.Systems.Data;
using VampireStudios.Systems.SaveAndReadFiles;

namespace VampireStudios.Player
{
    public class Interaction : MonoBehaviour
    {
        #region Variables
        private bool hasModelinHand = false;
        private GameObject model;
        private bool canInteractWithCustomer = false;
        [SerializeField] private GameObject orderPanel;
        #endregion

        #region Unity Methods
        public void MakeTransparent(GameObject obj, float alphaAmount)
        {
            Renderer renderer = obj.GetComponent<Renderer>();
            if (renderer == null) return;

            // Use material instead of sharedMaterial so you don't affect other objects
            Material mat = renderer.material;

            // 1. Change the Surface Type to Transparent
            mat.SetFloat("_Surface", 1); // 0 = Opaque, 1 = Transparent

            // 2. Adjust Blend Modes (Equivalent to choosing 'Alpha' blend in the inspector)
            mat.SetFloat("_Blend", 0);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0); // Disable depth writing for transparency

            // 3. Disable culling if you want to see the inside/back of the transparent object
            mat.SetFloat("_Cull", (int)UnityEngine.Rendering.CullMode.Off);

            // 4. Set Keyword changes required by URP shaders
            mat.DisableKeyword("_SURFACE_TYPE_OPAQUE");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.EnableKeyword("_BLENDMODE_ALPHA");

            // 5. Finally, change the alpha channel of the base color
            Color color = mat.GetColor("_BaseColor"); // URP uses "_BaseColor" instead of "_Color"
            color.a = Mathf.Clamp01(alphaAmount); // Ensure it's between 0 and 1
            mat.SetColor("_BaseColor", color);

            // 6. Reset render queue
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }

        private void Update()
        {
            if (hasModelinHand)
            {
                canInteractWithCustomer= true;
            }
        }
        #endregion

        #region Interaction Logic
        public void HandleInteraction()
        {
            Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);

            if (Physics.Raycast(ray, out RaycastHit hit, 8f) &&
                hit.collider.TryGetComponent(out Interact interact) && interact.isInteractable)
            {
                if (hit.collider.CompareTag("Computer"))
                {
                    hit.collider.GetComponent<ComputerInteract>().ToggleComputer();
                    if (TutorialSystem.currentTask == Tasks.AccessComputer)
                    {
                        TutorialSystem.currentTask++;
                    }
                }

                if (hit.collider.CompareTag("Model"))
                {
                    var picked = hit.collider.gameObject;
 if (hasModelinHand && model && picked != model) // swap, so a stale print never blocks the hand
 { model.transform.SetParent(null); model.transform.position = picked.transform.position; }
 picked.GetComponent<ModelLogic>().PickupModel();
 hasModelinHand = true;
 model = picked;
                    
                }

                if (hit.collider.CompareTag("Customer") && hasModelinHand && canInteractWithCustomer
 && hit.collider.TryGetComponent(out NPC.NPCOrder order) && order.CanReceive) {
                    orderPanel.SetActive(false);
                    if (!TutorialSystem.isTutorialFinished) TutorialSystem.currentTask++;
 order.orderDelivered = true;
                    model.transform.SetParent(hit.transform);
                    hasModelinHand= false;
                    foreach (var r in model.GetComponentsInChildren<Renderer>()) r.enabled = false;
 foreach (var c in model.GetComponentsInChildren<Collider>()) c.enabled = false;
                }
            }
        }

        #endregion


    }
}