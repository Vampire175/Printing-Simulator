using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;


// Attach to the screwdriver UI Image.
namespace VampireStudios.Systems
{
    public class ScrewdriverTask : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public bool closing;                 // tick to tighten instead of open
        public RectTransform[] nuts;
        public float degreesToOpen = 720f;   // 2 full turns
        public float snapDistance = 40f;     // canvas units
        public UnityEvent onTaskComplete;

        [Header("Sounds")]
        public AudioClip turnSound;          // click while turning
        public AudioClip openSound;          // nut comes off
        public float degreesPerClick = 45f;
        [Range(0f, 1f)] public float volume = 1f;

        AudioSource audioSource;

        float[] progress;
        int current = -1;                    // nut the tip is locked on
        int opened;
        float lastAngle;
        Vector3 grabOffset;
        Vector2 startPosition;
        Canvas canvas;

        RectTransform Rect => (RectTransform)transform;

        void Awake()
        {
            canvas = GetComponentInParent<Canvas>(true);
            startPosition = Rect.anchoredPosition;

            // Separate object, so the last sound still plays after RepairUI closes
            audioSource = new GameObject("RepairTaskAudio").AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        // Resets the task every time the panel is opened
        void OnEnable()
        {
            progress = new float[nuts.Length];
            opened = 0;
            current = -1;
            ResetScrewdriver();

            foreach (RectTransform nut in nuts)
            {
                nut.gameObject.SetActive(true);
                nut.localRotation = Quaternion.identity;
                nut.localScale = Vector3.one * (closing ? 1.25f : 1f);   // loose nuts look bigger
            }
        }

        void ResetScrewdriver()
        {
            Rect.anchoredPosition = startPosition;
            Rect.localRotation = Quaternion.identity;
        }

        public void OnBeginDrag(PointerEventData e)
        {
            grabOffset = transform.position - PointerWorld(e);
        }

        public void OnDrag(PointerEventData e)
        {
            if (current < 0)
            {
                transform.position = PointerWorld(e) + grabOffset;
                TrySnap(e);
                return;
            }

            Vector2 dir = e.position - ScreenPos(nuts[current], e);
            if (dir.magnitude < 20f * canvas.scaleFactor) return;   // too close to the centre to read an angle

            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            float delta = Mathf.DeltaAngle(lastAngle, angle);
            lastAngle = angle;

            // Open: anticlockwise. Close: clockwise.
            int clicksBefore = (int)(progress[current] / degreesPerClick);
            progress[current] = Mathf.Clamp(progress[current] + (closing ? -delta : delta), 0f, degreesToOpen);

            if ((int)(progress[current] / degreesPerClick) > clicksBefore) Play(turnSound);

            float t = progress[current] / degreesToOpen;
            nuts[current].localEulerAngles = new Vector3(0, 0, closing ? -progress[current] : progress[current]);
            nuts[current].localScale = Vector3.one * (1f + 0.25f * (closing ? 1f - t : t));
            transform.rotation = Quaternion.Euler(0, 0, angle - 90f);

            if (t >= 1f) OpenNut();
        }

        public void OnEndDrag(PointerEventData e)
        {
            current = -1;
            ResetScrewdriver();
        }

        void TrySnap(PointerEventData e)
        {
            Vector2 tip = ScreenPos((RectTransform)transform, e);

            for (int i = 0; i < nuts.Length; i++)
            {
                if (progress[i] >= degreesToOpen) continue;   // already done
                if (Vector2.Distance(tip, ScreenPos(nuts[i], e)) > snapDistance * canvas.scaleFactor) continue;

                current = i;
                transform.position = nuts[i].position;
                Vector2 dir = e.position - ScreenPos(nuts[i], e);
                lastAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                return;
            }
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

        void OnDisable() => CancelInvoke();

        void Play(AudioClip clip)
        {
            if (clip != null) audioSource.PlayOneShot(clip, volume);
        }

        void OpenNut()
        {
            Play(openSound);
            if (!closing) nuts[current].gameObject.SetActive(false);
            current = -1;
            grabOffset = Vector3.zero;
            transform.localRotation = Quaternion.identity;

            // short pause so the player sees the last nut
            if (++opened == nuts.Length) Invoke(nameof(Finish), 0.5f);
        }

        Vector2 ScreenPos(RectTransform rt, PointerEventData e)
        {
            return RectTransformUtility.WorldToScreenPoint(e.pressEventCamera, rt.position);
        }

        Vector3 PointerWorld(PointerEventData e)
        {
            RectTransformUtility.ScreenPointToWorldPointInRectangle(
                (RectTransform)transform.parent, e.position, e.pressEventCamera, out Vector3 world);
            return world;
        }
    }
}