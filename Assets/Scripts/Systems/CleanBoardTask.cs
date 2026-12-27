using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Attach to the brush UI Image (pivot at the bristles).
namespace VampireStudios.Systems
{
    public class CleanBoardTask : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public Image[] dirtSpots;
        public float scrubNeeded = 300f;   // brush movement needed per spot (canvas units)
        public float brushRadius = 45f;    // canvas units
        public AudioClip scrubSound;          // loops while brushing dirt
        public AudioClip spotCleanedSound;
        public UnityEvent onTaskComplete;

        float[] dirtLeft, startAlpha;
        int cleaned;
        Vector2 startPosition;
        Vector3 grabOffset;
        Canvas canvas;
        AudioSource audioSource, scrubSource;
        float lastScrubTime;

        RectTransform Rect => (RectTransform)transform;

        void Awake()
        {
            canvas = GetComponentInParent<Canvas>(true);
            startPosition = Rect.anchoredPosition;

            startAlpha = new float[dirtSpots.Length];
            for (int i = 0; i < dirtSpots.Length; i++)
                startAlpha[i] = dirtSpots[i].color.a;

            // Separate object, so the last sound still plays after the panel closes
            audioSource = new GameObject("CleanTaskAudio").AddComponent<AudioSource>();
            audioSource.playOnAwake = false;

            scrubSource = gameObject.AddComponent<AudioSource>();
            scrubSource.playOnAwake = false;
            scrubSource.loop = true;
        }

        // Makes the board dirty again every time it opens
        void OnEnable()
        {
            cleaned = 0;
            lastScrubTime = -1f;
            Rect.anchoredPosition = startPosition;
            dirtLeft = new float[dirtSpots.Length];

            for (int i = 0; i < dirtSpots.Length; i++)
            {
                dirtLeft[i] = 1f;
                SetAlpha(i, startAlpha[i]);
                dirtSpots[i].gameObject.SetActive(true);
            }
        }

        void Update()
        {
            if (scrubSound == null) return;

            bool scrubbing = Time.unscaledTime - lastScrubTime < 0.12f;

            if (scrubbing && !scrubSource.isPlaying)
            {
                scrubSource.clip = scrubSound;
                scrubSource.Play();
            }
            else if (!scrubbing && scrubSource.isPlaying) scrubSource.Pause();
        }

        public void OnBeginDrag(PointerEventData e)
        {
            grabOffset = transform.position - PointerWorld(e);
        }

        public void OnDrag(PointerEventData e)
        {
            transform.position = PointerWorld(e) + grabOffset;

            float moved = e.delta.magnitude / canvas.scaleFactor;
            Vector2 tip = RectTransformUtility.WorldToScreenPoint(e.pressEventCamera, transform.position);

            for (int i = 0; i < dirtSpots.Length; i++)
            {
                if (dirtLeft[i] <= 0f) continue;

                Vector2 spot = RectTransformUtility.WorldToScreenPoint(
                    e.pressEventCamera, dirtSpots[i].transform.position);
                if (Vector2.Distance(tip, spot) > brushRadius * canvas.scaleFactor) continue;

                if (moved > 0f) lastScrubTime = Time.unscaledTime;
                dirtLeft[i] -= moved / scrubNeeded;
                SetAlpha(i, startAlpha[i] * Mathf.Clamp01(dirtLeft[i]));

                if (dirtLeft[i] > 0f) continue;

                dirtSpots[i].gameObject.SetActive(false);
                if (spotCleanedSound != null) audioSource.PlayOneShot(spotCleanedSound);

                if (++cleaned == dirtSpots.Length)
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
                    return;
                }
            }
        }

        public void OnEndDrag(PointerEventData e)
        {
            Rect.anchoredPosition = startPosition;
        }

        void SetAlpha(int i, float alpha)
        {
            Color c = dirtSpots[i].color;
            c.a = alpha;
            dirtSpots[i].color = c;
        }

        Vector3 PointerWorld(PointerEventData e)
        {
            RectTransformUtility.ScreenPointToWorldPointInRectangle(
                (RectTransform)transform.parent, e.position, e.pressEventCamera, out Vector3 world);
            return world;
        }
    }
}