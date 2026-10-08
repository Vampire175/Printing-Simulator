using UnityEngine;
using TMPro;
using VampireStudios.Systems.Data;
using VampireStudios.Systems.SaveAndReadFiles;

namespace VampireStudios.Systems
{
    public class UsernameInitializor : MonoBehaviour
    {
        void Update()
        {

            gameObject.GetComponent<TextMeshProUGUI>().text = ReadFiles.Load(AllPaths.playernamePath + ".vmbin");
        }
    }
}