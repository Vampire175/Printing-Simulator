using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VampireStudios.Systems;

// Attach to the oil can. Its pivot is the spout tip.
namespace VampireStudios.Systems
{
    public class OilGearTask : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public Image[] gears;
        public RectTransform oilDrop;
        public float secondsPerGear = 1.5f;
        public float oilRadius = 45f;          // canvas units
        public float spinSpeed = 120f;
        public Color rustyColor = new Color(0.65f, 0.38f, 0.2f);
        public AudioClip pourSound, gearDoneSound;
        public UnityEvent onTaskComplete;

        float[] oil;
        int oiled;
        bool held;
        Vector2 startPosition;
        Vector3 grabOffset;
        Canvas canvas;
        Camera uiCamera;
        AudioSource pourSource, doneSource;

        RectTransform Rect => (RectTransform)transform;

        void Awake()
        {
            canvas = GetComponentInParent<Canvas>(true);
            startPosition = Rect.anchoredPosition;

            pourSource = gameObject.AddComponent<AudioSource>();
            pourSource.playOnAwake = false;
            pourSource.loop = true;

            // Separate object, so the last sound still plays after the panel closes
            doneSource = new GameObject("OilTaskAudio").AddComponent<AudioSource>();
            doneSource.playOnAwake = false;
        }

        // Makes the gears rusty again every time the panel opens
        void OnEnable()
        {
            oil = new float[gears.Length];
            oiled = 0;
            Release();

            foreach (Image gear in gears)
            {
                gear.color = rustyColor;
                gear.rectTransform.localRotation = Quaternion.identity;
            }
        }

        void OnDisable() => CancelInvoke();

        public void OnPointerDown(PointerEventData e)
        {
            held = true;
            uiCamera = e.pressEventCamera;
            grabOffset = transform.position - PointerWorld(e);
        }

        public void OnDrag(PointerEventData e)
        {
            transform.position = PointerWorld(e) + grabOffset;
        }

        public void OnPointerUp(PointerEventData e) => Release();

        void Update()
        {
            bool pouring = false;

            for (int i = 0; i < gears.Length; i++)
            {
                // Oiled gears spin, neighbours in opposite directions
                if (oil[i] >= 1f)
                {
                    float direction = i % 2 == 0 ? 1f : -1f;
                    gears[i].rectTransform.Rotate(0, 0, direction * spinSpeed * Time.unscaledDeltaTime);
                    continue;
                }

                if (!held || pouring) continue;

                Vector2 tip = RectTransformUtility.WorldToScreenPoint(uiCamera, transform.position);
                Vector2 gearPos = RectTransformUtility.WorldToScreenPoint(uiCamera, gears[i].transform.position);
                if (Vector2.Distance(tip, gearPos) > oilRadius * canvas.scaleFactor) continue;

                pouring = true;
                oil[i] += Time.unscaledDeltaTime / secondsPerGear;
                gears[i].color = Color.Lerp(rustyColor, Color.white, oil[i]);

                if (oil[i] >= 1f) FinishGear();
            }

            ShowPouring(pouring);
        }

        void FinishGear()
        {
            if (gearDoneSound != null) doneSource.PlayOneShot(gearDoneSound);

            // short pause so the player sees all gears turning
            if (++oiled == gears.Length) Invoke(nameof(Finish), 1.2f);
        }

        void Finish()
        {
            RepairCaller[] repair = GameObject.FindObjectsOfType<RepairCaller>();
            foreach (RepairCaller r in repair)
            {
                if (r.isRepairing)
                {
                    r.NextTask();
                    break;
                }
            }
        }

        void ShowPouring(bool pouring)
        {
            Rect.localRotation = Quaternion.Euler(0, 0, pouring ? 25f : 0f);
            oilDrop.gameObject.SetActive(pouring);

            if (pouring)
            {
                float fall = Mathf.Repeat(Time.unscaledTime * 3f, 1f) * 40f;
                oilDrop.position = transform.position + Vector3.down * fall * canvas.scaleFactor;
            }

            if (pouring && !pourSource.isPlaying && pourSound != null)
            {
                pourSource.clip = pourSound;
                pourSource.Play();
            }
            else if (!pouring && pourSource.isPlaying) pourSource.Stop();
        }

        void Release()
        {
            held = false;
            Rect.anchoredPosition = startPosition;
        }

        Vector3 PointerWorld(PointerEventData e)
        {
            RectTransformUtility.ScreenPointToWorldPointInRectangle(
                (RectTransform)transform.parent, e.position, e.pressEventCamera, out Vector3 world);
            return world;
        }
    }
}