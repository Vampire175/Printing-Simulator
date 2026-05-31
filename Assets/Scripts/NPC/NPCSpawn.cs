using System.Collections.Generic;
using System;
using UnityEngine;
using VampireStudios.System.Shop;
using UnityEngine.UI;

namespace VampireStudios.NPC
{
    public class NPCSpawn : MonoBehaviour
    {
        [SerializeField] private GameObject[] npcPrefabs;
        private WaitingBox[] waitingBoxes;
        private List<GameObject> waitingBoxesNO;
        [SerializeField] private GameObject orderPanel, timeSliderObj, angryModePanel, happyModePanel, imageShowingTab;
        [SerializeField] private Text filamentName, filamentColor, infill;
        [SerializeField] private Button acceptButton,rejectButton;
        [SerializeField] private Sprite[] productImagesonSlicingApp;

        private void Start()
        {
            waitingBoxes = FindObjectsOfType<WaitingBox>();

            // Sort boxes by their priority field so queue order is predictable
            Array.Sort(waitingBoxes, (a, b) => a.priority.CompareTo(b.priority));

            waitingBoxesNO = new List<GameObject>();
            for (int i = 0; i < waitingBoxes.Length; i++)
            {
                if (!waitingBoxes[i].isOccupied)
                {
                    waitingBoxesNO.Add(waitingBoxes[i].gameObject);
                }
            }

            if (waitingBoxesNO.Count > 0)
            {
                Spawn();
            }
        }

        [ContextMenu("Spawn NPC")]
        private void Spawn()
        {
            int randomIndexforNPC = UnityEngine.Random.Range(0, npcPrefabs.Length);
            int randomIndexforImage = UnityEngine.Random.Range(0, productImagesonSlicingApp.Length);

            // Always take the first box in the queue — no random
            GameObject targetBox = waitingBoxesNO[0];

            GameObject npc = Instantiate(npcPrefabs[randomIndexforNPC], transform.position, Quaternion.identity);
            npc.GetComponent<NPCController>().target = targetBox.transform;

            NPCOrder npcOrder = npc.GetComponent<NPCOrder>();
            npcOrder.orderPanel = orderPanel;
            npcOrder.filamentName = filamentName;
            npcOrder.filamentColor = filamentColor;
            npcOrder.infill = infill;
            npcOrder.timeSliderObj = timeSliderObj;
            npcOrder.timeslider = timeSliderObj.GetComponentInChildren<Slider>();
            npcOrder.acceptButton = acceptButton;
            npcOrder.rejectButton = rejectButton;
            npcOrder.angryModePanel = angryModePanel;
            npcOrder.happyModePanel = happyModePanel;
            npcOrder.imageShowingTab = imageShowingTab;
            npcOrder.productImageonSlicingApp = productImagesonSlicingApp[randomIndexforImage];
            targetBox.GetComponent<WaitingBox>().isOccupied = true;
            waitingBoxesNO.RemoveAt(0);
        }
    }
}