using UnityEngine;
using UnityEngine.UI;
namespace VampireStudios.NPC
{
    public class NPCOrder : MonoBehaviour
    {
        [HideInInspector] public GameObject orderPanel;
        [HideInInspector] public Text filamentName, filamentColor, infill;
        private bool hasOrdered = false;
        public void Order()
        {
            if (!hasOrdered)
            {
                hasOrdered = true;
                SoundManager.PlaySound(SoundType.Order);
                orderPanel.SetActive(true);
                int filamentIndex = Random.Range(0, FilamentColorList.filaments.Count);
                int colorIndex = Random.Range(0, FilamentColorList.filamentColors.Count);
                int infillIndex = Random.Range(0, 101);

                filamentName.text = $"Filament:-{FilamentColorList.filaments[filamentIndex]}";
                filamentColor.text = $"Color:-{FilamentColorList.filamentColors[colorIndex]}";
                infill.text = $"Infill:-{infillIndex}%";
            }
            else
            {
                //donothing
            }
        }
    }
}