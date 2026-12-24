using UnityEngine;
using UnityEngine.EventSystems;

namespace VampireStudios.Systems.UI
{
    /// <summary>
    /// Gives buttons a soft hover / press squash-and-stretch so taps feel responsive.
    /// </summary>
    public class UIButtonJuice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        public float hoverScale = 1.05f;
        public float pressScale = 0.9f;
        public float speed = 18f;

        private Vector3 baseScale;
        private float target = 1f;
        private bool hovered;
        private bool pressed;

        private void Awake()
        {
            baseScale = transform.localScale;
        }

        private void OnDisable()
        {
            hovered = false;
            pressed = false;
            target = 1f;
            transform.localScale = baseScale;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            hovered = true;
            target = pressScale;
            if (!pressed) target = hoverScale;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            hovered = false;
            pressed = false;
            target = 1f;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            pressed = true;
            target = pressScale;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            pressed = false;
            target = hovered ? hoverScale : 1f;
        }

        private void Update()
        {
            float current = transform.localScale.x / Mathf.Max(0.0001f, baseScale.x);
            float next = Mathf.Lerp(current, target, 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime));
            transform.localScale = baseScale * next;
        }
    }
}
