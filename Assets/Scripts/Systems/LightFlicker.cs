using UnityEngine;

namespace VampireStudios.Systems
{
    /// <summary>
    /// Very subtle warm breathing / flicker for point lights so the shop feels alive.
    /// </summary>
    [RequireComponent(typeof(Light))]
    public class LightFlicker : MonoBehaviour
    {
        public float amount = 0.06f;
        public float speed = 2.2f;
        public float seed = 0f;

        private Light targetLight;
        private float baseIntensity;

        private void Awake()
        {
            targetLight = GetComponent<Light>();
            baseIntensity = targetLight.intensity;
            if (seed == 0f) seed = Random.Range(0f, 100f);
        }

        private void OnDisable()
        {
            if (targetLight != null) targetLight.intensity = baseIntensity;
        }

        private void Update()
        {
            float noise = Mathf.PerlinNoise(seed, Time.time * speed) - 0.5f;
            float fast = Mathf.Sin(Time.time * 11f + seed) * 0.25f;
            targetLight.intensity = baseIntensity * (1f + (noise + fast * 0.3f) * amount * 2f);
        }
    }
}
