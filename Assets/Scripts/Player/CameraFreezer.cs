using FirstPersonMobileTools;
using UnityEngine;

// Attach to an object that is ALWAYS active, not to one of the panels.
namespace VampireStudios.Player
{
    public class CameraFreezer : MonoBehaviour
    {
        public GameObject[] freezeWhenOpen;    // RepairUI, Computer Canvas, etc.
        public Behaviour[] disableWhileOpen;   // camera look script
        public GameObject[] hideWhileOpen;     // joystick / jump button canvas
        [SerializeField]private Joystick joystick;
        bool frozen;
        bool[] wasEnabled, wasShown;
        CursorLockMode previousLock;
        bool previousCursorVisible;

        void LateUpdate()
        {
            bool anyOpen = false;
            foreach (GameObject panel in freezeWhenOpen)
                if (panel != null && panel.activeInHierarchy) anyOpen = true;

            if (anyOpen && !frozen) Freeze();
            else if (!anyOpen && frozen) Unfreeze();
        }

        void Freeze()
        {
            frozen = true;
            previousLock = Cursor.lockState;
            previousCursorVisible = Cursor.visible;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            joystick.OnPointerUp(null);
            // Remember each state so we only restore what was on before
            wasEnabled = new bool[disableWhileOpen.Length];
            for (int i = 0; i < disableWhileOpen.Length; i++)
            {
                wasEnabled[i] = disableWhileOpen[i].enabled;
                disableWhileOpen[i].enabled = false;
            }

            wasShown = new bool[hideWhileOpen.Length];
            for (int i = 0; i < hideWhileOpen.Length; i++)
            {
                wasShown[i] = hideWhileOpen[i].activeSelf;
                hideWhileOpen[i].SetActive(false);
            }
        }

        void Unfreeze()
        {
            frozen = false;
            Cursor.lockState = previousLock;
            Cursor.visible = previousCursorVisible;

            for (int i = 0; i < disableWhileOpen.Length; i++)
                disableWhileOpen[i].enabled = wasEnabled[i];

            for (int i = 0; i < hideWhileOpen.Length; i++)
                hideWhileOpen[i].SetActive(wasShown[i]);
        }
    }
}