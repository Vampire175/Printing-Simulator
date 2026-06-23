using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using VampireStudios.Systems.Shop;

namespace VampireStudios.NPC
{
    public class NPCSpawn : MonoBehaviour
    {
        [SerializeField] private GameObject[] npcPrefabs;
        private List<GameObject> waitingBoxesNO = new List<GameObject>();
        [SerializeField] private GameObject orderPanel, timeSliderObj, angryModePanel, happyModePanel, imageShowingTab, modelReadyText;
        [SerializeField] private Text filamentName, filamentColor, infill, rating;
        [SerializeField] private Button acceptButton, rejectButton;
        [SerializeField] private Sprite[] productImagesonSlicingApp;
        public static int randomIndexforModel;

        public WaitingBox[] waitingBoxesAll;


        private void SearchForBoxes()
        {
            waitingBoxesAll = FindObjectsByType<WaitingBox>(FindObjectsSortMode.None);
            waitingBoxesNO.Clear();
            foreach (var item in waitingBoxesAll)
            {
                if (!item.isOccupied)
                {
                    waitingBoxesNO.Add(item.gameObject);
                }
            }
        }


        [ContextMenu("Spawn NPC")]
        public void Spawn()
        {
            SearchForBoxes();
            if (waitingBoxesNO.Count > 0)
            {
                int randomIndexforNPC = Random.Range(0, npcPrefabs.Length);
                randomIndexforModel = Random.Range(0, productImagesonSlicingApp.Length);


                GameObject targetBox = waitingBoxesNO[Random.Range(0, waitingBoxesNO.Count)];
                targetBox.GetComponent<WaitingBox>().isOccupied = true;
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
                npcOrder.productImageonSlicingApp = productImagesonSlicingApp[randomIndexforModel];
                npcOrder.imageIndex = randomIndexforModel;
                npc.GetComponent<RatingSystem>().ratingText = rating;
                npcOrder.modelReadyText = modelReadyText;
                NavMeshAgent npcNav = npc.GetComponent<NavMeshAgent>();

                if (!npcNav.pathPending)
                {
                    if (npcNav.remainingDistance <= npcNav.stoppingDistance)
                    {
                        if (!npcNav.hasPath || npcNav.velocity.sqrMagnitude == 0f)
                        {
                            
                            print("Ordered");
                            npcOrder.waitingBox = targetBox;
                            npcOrder.Order();
                        }
                    }
                }
            }

            else
            {
                print("Customers are present");
            }
        }
    }
}