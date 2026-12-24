using UnityEngine;

namespace VampireStudios.Systems.UI
{
    /// <summary>
    /// Gentle looping breathing / wiggle used for HUD hints (tutorial text, crosshair, buttons).
    /// </summary>
    public class UIPulse : MonoBehaviour
    {
        public float scaleAmplitude = 0.05f;
        public float speed = 3f;
        public float phase = 0f;
        public float rotationAmplitude = 0f;

        private RectTransform rt;
        private Vector3 baseScale;
        private float baseZ;

        private void Awake()
        {
            rt = transform as RectTransform;
            baseScale = transform.localScale;
            baseZ = transform.localEulerAngles.z;
        }

        private void OnEnable()
        {
            if (rt == null) return;
            float s = 1f + Mathf.Sin(Time.unscaledTime * speed + phase) * scaleAmplitude;
            transform.localScale = baseScale * s;
        }

        private void OnDisable()
        {
            if (rt == null) return;
            transform.localScale = baseScale;
            transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y, baseZ);
        }

        private void Update()
        {
            if (rt == null) return;
            float wave = Mathf.Sin(Time.unscaledTime * speed + phase);
            transform.localScale = baseScale * (1f + wave * scaleAmplitude);
            if (rotationAmplitude != 0f)
            {
                var e = transform.localEulerAngles;
                transform.localEulerAngles = new Vector3(e.x, e.y, baseZ + wave * rotationAmplitude);
            }
        }
    }
}
