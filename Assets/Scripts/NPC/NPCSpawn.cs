using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VampireStudios.Player;
using VampireStudios.Systems;
using VampireStudios.Systems.Shop;


namespace VampireStudios.NPC
{
    public class NPCSpawn : MonoBehaviour
    {
        [Header("NPC Settings")]
        [SerializeField] private GameObject[] npcPrefabs;
        [SerializeField] private Sprite[] productImagesonSlicingApp;
        public static int randomIndexforModel;

        [Header("UI & Reference Panels")]
        [SerializeField] private GameObject orderPanel;
        [SerializeField] private GameObject timeSliderObj;
        [SerializeField] private GameObject angryModePanel;
        [SerializeField] private GameObject happyModePanel;
        [SerializeField] private GameObject imageShowingTab;
        [SerializeField] private GameObject modelReadyText;
        [SerializeField] private Text filamentName, filamentColor, infill, rating;
        [SerializeField] private Button acceptButton, rejectButton;
        [SerializeField] private BargainPanel bargainPanel;

        [Header("Spawn Timing")]
        public float minSpawnTime = 4f;
        public float maxSpawnTime = 60f;
        private float nextPriceNoticeTime;

        private List<GameObject> waitingBoxesNO = new List<GameObject>();
        private WaitingBox[] waitingBoxesAll;
        private float spawnTimer;
        private float currentSpawnDelay;
        private bool firstCustomerSpawned = false;
        [SerializeField] private Text timeText;
        private void Start()
        {
            // Calculate our first spawn delay interval
            UpdateSpawnDelay();
        }

        private void Update()
        {

            if (int.TryParse(rating.text, out int startRating) && startRating == 0 && !firstCustomerSpawned)
            {
                Invoke(nameof(Spawn), 10f);
                firstCustomerSpawned = true;

                // Reset the main timer to 0 so it starts ticking ONLY after the first spawn
                spawnTimer = 0f;
                return;
            }


            spawnTimer += Time.deltaTime;
            if (spawnTimer >= currentSpawnDelay && timeText.text.Split(":")[0] != "05")
            {
                Spawn();
                spawnTimer = 0f; // Reset timer
                UpdateSpawnDelay(); // Recalculate next delay based on rating
            }
        }

        private void UpdateSpawnDelay()
        {
            if (int.TryParse(rating.text, out int currentRank))
            {
                currentSpawnDelay = SpawnTime(currentRank);
            }
            else
            {
                currentSpawnDelay = maxSpawnTime; // Fallback
            }
        }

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
            // No customers while the shop is closed for an unpaid bill.
            if (VampireStudios.Systems.Business.BusinessManager.IsShopClosed) return;

            // Customers only order filaments the player's rank has unlocked
            var available = FilamentColorList.filaments.FindAll(f => RankSystem.IsFilamentUnlocked(CleanString(f)));
            if (available.Count == 0) return;
            string rawFilamentName = CleanString(available[Random.Range(0, available.Count)]);

            int market = PriceSetter.GetMarketPrice(rawFilamentName); // 0 = not downloaded (offline)
 if (TutorialSystem.isTutorialFinished && market > 0 && market < PriceManager.GetPrice(rawFilamentName))
            {

                // Skip spawning if the market price is lower than the set price, and say why
                SearchForBoxes();
                if (waitingBoxesNO.Count > 0 && Time.time >= nextPriceNoticeTime)
                {
                    nextPriceNoticeTime = Time.time + 30f;
                    VampireStudios.Systems.GameJuice.Notice($"Customer left: your {rawFilamentName} price is too high");
                }
                return;

            }
            else
            {

                SearchForBoxes();

                if (waitingBoxesNO.Count <= 0)
                {
                    
                    return;
                }

                int randomIndexforNPC = Random.Range(0, npcPrefabs.Length);
                randomIndexforModel = Random.Range(0, productImagesonSlicingApp.Length);

                // Select and occupy a random empty box
                GameObject targetBox = waitingBoxesNO[Random.Range(0, waitingBoxesNO.Count)];
                targetBox.GetComponent<WaitingBox>().isOccupied = true;

                // Spawn the NPC
                GameObject npc = Instantiate(npcPrefabs[randomIndexforNPC], transform.position, Quaternion.identity);

                if (targetBox.GetComponent<WaitingBox>().priority > 0)
                {
                    npc.GetComponent<Interact>().isInteractable = false;
                }

                if (!npc.GetComponent<NPCPolish>()) npc.AddComponent<NPCPolish>();
 // Set up the movement target
                npc.GetComponent<NPCController>().target = targetBox.transform;

                // Pass down UI data to the NPC's order script
                NPCOrder npcOrder = npc.GetComponent<NPCOrder>();

                npcOrder.rawFilamentName = rawFilamentName;
                npcOrder.orderPanel = orderPanel;
                npcOrder.filamentName = filamentName;
                npcOrder.filamentColor = filamentColor;
                npcOrder.infill = infill;
                npcOrder.timeSliderObj = timeSliderObj;
                npcOrder.timeslider = timeSliderObj.GetComponentInChildren<Slider>();
                npcOrder.acceptButton = acceptButton;
                npcOrder.rejectButton = rejectButton;
                npcOrder.bargainPanel = bargainPanel;
                npcOrder.angryModePanel = angryModePanel;
                npcOrder.happyModePanel = happyModePanel;
                npcOrder.imageShowingTab = imageShowingTab;
                npcOrder.productImageonSlicingApp = productImagesonSlicingApp[randomIndexforModel];
                npcOrder.imageIndex = randomIndexforModel;
                npcOrder.modelReadyText = modelReadyText;
                npcOrder.waitingBox = targetBox;

                npc.GetComponent<RatingSystem>().ratingText = rating;

                // NOTE: The NavMesh checking logic should be handled inside the NPCController script 
                // when it actually detects it has reached 'targetBox.transform'.
            }
        }

        string CleanString(string input)
        {
            return input
                        .Replace("%", "")
                        .Replace("\r", "")
                        .Replace("\n", "")
                        .Replace("\uFEFF", "")
                        .Replace("\u200B", "")
                        .Trim();
        }

        private float SpawnTime(int rank)
        {
            // Clamp the rank so it never exceeds your max score or drops below 0
            float clampedRank = Mathf.Clamp((float)rank, 0f, 108000f);

            // Normalize the score to a 0.0 to 1.0 range
            float normalizedRank = clampedRank / 108000f;

            // Control how aggressive the curve drops. 
            // A value of 3.0 means it drops quickly at first, then slows down.
            float curveSharpness = 3.0f;
            float decayFactor = Mathf.Exp(-normalizedRank * curveSharpness);

            // This smoothly transitions from maxSpawnTime down toward minSpawnTime
            return minSpawnTime + (maxSpawnTime - minSpawnTime) * decayFactor;
        }
    }
}