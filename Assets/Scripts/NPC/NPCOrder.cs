using UnityEngine;
using UnityEngine.UI;
using CandyCoded.HapticFeedback;
using VampireStudios.Systems;
using VampireStudios.Player;
using TMPro;
using VampireStudios.Systems.Shop;

namespace VampireStudios.NPC
{
    public class NPCOrder : MonoBehaviour
    {
        [HideInInspector] public GameObject orderPanel, timeSliderObj, angryModePanel, happyModePanel, imageShowingTab;
        [HideInInspector] public Text filamentName, filamentColor, infill;
        private bool hasOrdered = false;
        private string orderDetails;
        private string rawFilamentName;
        private bool standingAtPlayerDesk = false;
        [HideInInspector] public Slider timeslider;
        [HideInInspector] public Button acceptButton, rejectButton;
        [HideInInspector] public Sprite productImageonSlicingApp;
        private Image image;
        public GameObject modelReadyText;
        public int imageIndex;
        public bool orderDelivered = false;
        public int waitingBoxPriority;
        public GameObject waitingBox;
        private int infillIndex;
        private void Start()
        {
            acceptButton.onClick.AddListener(AcceptOrder);
        }

        public void Order()
        {
            if (!hasOrdered)
            {
                hasOrdered = true;

                int filamentIndex = Random.Range(0, FilamentColorList.filaments.Count);
                int colorIndex = Random.Range(0, FilamentColorList.filamentColors.Count);
                infillIndex = Random.Range(0, 101);

                rawFilamentName = FilamentColorList.filaments[filamentIndex];

                if (waitingBox.GetComponent<WaitingBox>().priority == 0)
                {
                    standingAtPlayerDesk = true;
                    SoundManager.PlaySound(SoundType.Order);
                    orderPanel.SetActive(true);
                    filamentName.text = $"Filament:-{rawFilamentName}";
                    filamentColor.text = $"Color:-{FilamentColorList.filamentColors[colorIndex]}";
                    infill.text = $"Infill:-{infillIndex}%";
                    acceptButton.gameObject.SetActive(true);
                    rejectButton.gameObject.SetActive(true);
                }

                orderDetails = $"Order Details:\nFilament: {rawFilamentName}\nColor: {FilamentColorList.filamentColors[colorIndex]}\nInfill: {infillIndex}%";
            }
        }

        public void AcceptOrder()
        {
            if (standingAtPlayerDesk)
            {
                image = imageShowingTab.GetComponent<Image>();
                image.color = Color.white;
                image.sprite = productImageonSlicingApp;
                acceptButton.gameObject.SetActive(false);
                rejectButton.gameObject.SetActive(false);
            }
            StartWaiting();
        }

        private void StartWaiting()
        {
            if (standingAtPlayerDesk)
            {
                CashCounterManager cashCounterManager = waitingBox.GetComponent<CashCounterManager>();
                cashCounterManager.imageIndex = imageIndex;
                timeSliderObj.SetActive(true);
                InvokeRepeating(nameof(UpdateTimeSlider), 0f, 1f);
            }
            Invoke(nameof(AngryMode), 180f);
        }

        private void UpdateTimeSlider()
        {
            timeslider.value--;
        }

        private void AngryMode()
        {
            print("NPC is angry");
            if (standingAtPlayerDesk)
            {
                angryModePanel.SetActive(true);
                HapticFeedback.MediumFeedback();
                SoundManager.PlaySound(SoundType.Angry);
                filamentName.text = "";
                filamentColor.text = "";
                infill.text = "";
                Invoke(nameof(Leave), 3f);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Leave()
        {
            angryModePanel.SetActive(false);
            image.color = Color.black;
            Destroy(gameObject);
        }

        string CleanString(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            return input
                        .Replace("%", "")
                        .Replace("\r", "")
                        .Replace("\n", "")
                        .Trim('\uFEFF', '\u200B', ' ');
        }

        private void Update()
        {
            if (orderDelivered)
            {
                orderDelivered = false;

                
                timeSliderObj.GetComponentInChildren<Slider>().value = timeSliderObj.GetComponentInChildren<Slider>().maxValue;
                timeSliderObj.SetActive(false);
                filamentName.text = "";
                filamentColor.text = "";
                infill.text = "";

                if (standingAtPlayerDesk)
                {
                    modelReadyText.SetActive(false);
                }

                ModelLogic model = gameObject.GetComponentInChildren<ModelLogic>();
                if (string.Equals(CleanString(model.orderDetailsonModel.ToLower()), CleanString(orderDetails.ToLower())))
                {
                    print("Correct order delivered");
                    gameObject.GetComponent<RatingSystem>().Rate(true, model.time, model.quality);
                    CurrencySystem.UpdateCoins(PriceManager.GetPrice(CleanString(rawFilamentName.ToUpper())) * infillIndex);
                }
                else
                {
                    print("Wrong order");
                    gameObject.GetComponent<RatingSystem>().Rate(false, model.time, model.quality);
                }

                waitingBox.GetComponent<WaitingBox>().isOccupied = false;
            }
        }
    }
}