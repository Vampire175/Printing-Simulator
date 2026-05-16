using TMPro;
using UnityEngine;

public class FPSMeter : MonoBehaviour
{
    [SerializeField]private TextMeshProUGUI fpsText;

    // Update is called once per frame
    void Update()
    {
        float currentFPS = 1f / Time.deltaTime;
        fpsText.text = $"{(int)currentFPS} FPS";
    }
}
