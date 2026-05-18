using System.Collections.Generic;
using System;
using UnityEngine;
using VampireStudios.System.Shop;

namespace VampireStudios.NPC
{
    public class NPCSpawn : MonoBehaviour
    {
        [SerializeField] private GameObject[] npcPrefabs;
        private WaitingBox[] waitingBoxes;
        private List<GameObject> waitingBoxesNO;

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

            // Always take the first box in the queue — no random
            GameObject targetBox = waitingBoxesNO[0];

            GameObject npc = Instantiate(npcPrefabs[randomIndexforNPC], transform.position, Quaternion.identity);
            npc.GetComponent<NPCController>().target = targetBox.transform;

            targetBox.GetComponent<WaitingBox>().isOccupied = true;
            waitingBoxesNO.RemoveAt(0);
        }
    }
}