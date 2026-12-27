using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using VampireStudios.Systems;

// Attach to the Fix Wires panel. Element 0 of each array is the same color, and so on.
namespace VampireStudios.Systems
{
    public class WireTask : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public RectTransform[] leftPlugs;
        public RectTransform[] rightPlugs;
        public RectTransform[] wires;       // pivot (0, 0.5), same parent as the plugs
        public float snapDistance = 40f;    // canvas units
        public AudioClip connectSound;
        public UnityEvent onTaskComplete;

        bool[] done;
        int current = -1, connected;
        Vector2[] rightSlots;
        AudioSource audioSource;

        void Awake()
        {
            rightSlots = new Vector2[rightPlugs.Length];
            for (int i = 0; i < rightPlugs.Length; i++)
                rightSlots[i] = rightPlugs[i].anchoredPosition;

            // Separate object, so the last sound still plays after the panel closes
            audioSource = new GameObject("WireTaskAudio").AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        // Resets the wires and shuffles the right side every time the panel opens
        void OnEnable()
        {
            done = new bool[wires.Length];
            current = -1;
            connected = 0;

            for (int i = rightSlots.Length - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (rightSlots[i], rightSlots[j]) = (rightSlots[j], rightSlots[i]);
            }

            for (int i = 0; i < wires.Length; i++)
            {
                rightPlugs[i].anchoredPosition = rightSlots[i];
                Stretch(i, leftPlugs[i].anchoredPosition);
            }
        }

        void OnDisable() => CancelInvoke();

        public void OnBeginDrag(PointerEventData e)
        {
            GameObject hit = e.pointerPressRaycast.gameObject;

            for (int i = 0; i < leftPlugs.Length; i++)
                if (!done[i] && hit == leftPlugs[i].gameObject) current = i;
        }

        public void OnDrag(PointerEventData e)
        {
            if (current >= 0) Stretch(current, PointerLocal(e));
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (current < 0) return;

            Vector2 target = rightPlugs[current].anchoredPosition;

            if (Vector2.Distance(PointerLocal(e), target) <= snapDistance)
            {
                Stretch(current, target);
                done[current] = true;
                if (connectSound != null) audioSource.PlayOneShot(connectSound);
                else SoundManager.PlaySound(SoundType.NotConnected);
                // short pause so the player sees the last wire
                if (++connected == wires.Length) Invoke(nameof(Finish), 0.6f);
            }
            else Stretch(current, leftPlugs[current].anchoredPosition);

            current = -1;
        }

        void Finish()
        {
            SoundManager.PlaySound(SoundType.TaskComplete);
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

        void Stretch(int i, Vector2 end)
        {
            Vector2 start = leftPlugs[i].anchoredPosition;
            Vector2 dir = end - start;

            wires[i].anchoredPosition = start;
            wires[i].sizeDelta = new Vector2(dir.magnitude, wires[i].sizeDelta.y);
            wires[i].localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
        }

        Vector2 PointerLocal(PointerEventData e)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                (RectTransform)leftPlugs[0].parent, e.position, e.pressEventCamera, out Vector2 local);
            return local;
        }
    }
}