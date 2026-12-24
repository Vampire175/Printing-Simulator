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
        public string rawFilamentName;
        private bool standingAtPlayerDesk = false;
        [HideInInspector] public Slider timeslider;
        [HideInInspector] public Button acceptButton, rejectButton;
        [HideInInspector] public Sprite productImageonSlicingApp;
        private RawImage image;
        public GameObject modelReadyText;
        public int imageIndex;
        public bool orderDelivered = false;
        public int waitingBoxPriority;
        public GameObject waitingBox;
        private int infillIndex, colorIndex;
        private const int unhappyBelowAccuracy = 50; // below this the customer leaves unhappy


        public void Order()
        {
            if (!hasOrdered)
            {
                
                hasOrdered = true;

                

                colorIndex = Random.Range(0, FilamentColorList.filamentColors.Count);
                infillIndex = Random.Range(1, 101);

                if (waitingBox.GetComponent<WaitingBox>().priority == 0)
                {
                    standingAtPlayerDesk = true;
                    SoundManager.PlaySound(SoundType.Order);
                    orderPanel.SetActive(true);
                    if (CurrencySystem.coins==100)
                    {
                        filamentName.text = "Filament:-PLA";
                        filamentColor.text = "Color:-Red";
                        orderDetails = $"Order Details:\nFilament: PLA\nColor: Red\nInfill: {infillIndex}%";
                        infill.text = $"Infill:-{infillIndex}%";
                    }
                    else
                    {
                        filamentName.text = $"Filament:-{rawFilamentName}";
                        filamentColor.text = $"Color:-{FilamentColorList.filamentColors[colorIndex]}";
                        infill.text = $"Infill:-{infillIndex}%";
                        orderDetails = $"Order Details:\nFilament: {rawFilamentName}\nColor: {FilamentColorList.filamentColors[colorIndex]}\nInfill: {infillIndex}%";
                    }
                    acceptButton.gameObject.SetActive(true);
                    rejectButton.gameObject.SetActive(true);
                    acceptButton.onClick.AddListener(AcceptOrder);
                    rejectButton.onClick.AddListener(RejectOrder);
                }
                else
                {
                    waitingBox.GetComponent<WaitingBox>().assignedWorker.TakeOrder(rawFilamentName, FilamentColorList.filamentColors[colorIndex], infillIndex, this);
                    orderDetails = $"Order Details:\nFilament: {rawFilamentName}\nColor: {FilamentColorList.filamentColors[colorIndex]}\nInfill: {infillIndex}%";
                }
                waitingBox.GetComponent<WaitingBox>().isOccupied = true;
            }
        }

        public void AcceptOrder()
        {
            if (standingAtPlayerDesk)
            {
                TinySauce.TrackCustomEvent("OrderAccepted");
                if (TraceChallenge.Instance != null) TraceChallenge.Instance.SetOrder(imageIndex); // player must draw this product's trace
                image = imageShowingTab.GetComponent<RawImage>();
                image.color = Color.white;
                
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
            if (TutorialSystem.isTutorialFinished)
            {
                Invoke(nameof(AngryMode), 180f);
            }
            else
            {
                //donothing
            }
        }

        private void UpdateTimeSlider()
        {
            timeslider.value--;
        }

        private void AngryMode()
        {

            if (standingAtPlayerDesk)
            {
                angryModePanel.SetActive(true);
                HapticFeedback.MediumFeedback();
                SoundManager.PlaySound(SoundType.Angry);
                filamentName.text = "";
                filamentColor.text = "";
                infill.text = "";
                transform.Find("Bad Experience").gameObject.SetActive(true);
                if (TraceChallenge.Instance != null) TraceChallenge.Instance.ClearOrder();   // no trace without an order
                Invoke(nameof(Leave), 10f);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Leave()
        {
            angryModePanel.SetActive(false);
            happyModePanel.SetActive(false);
            image.color = Color.black;
            TinySauce.TrackCustomEvent("CustomerLeft");
            Destroy(gameObject);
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

        private void Update()
        {
            if (orderDelivered)
            {
                orderDelivered = false;
                TinySauce.TrackCustomEvent("OrderCompleted");
                if (standingAtPlayerDesk)
                {
                    modelReadyText.SetActive(false);
                    timeSliderObj.GetComponentInChildren<Slider>().value = timeSliderObj.GetComponentInChildren<Slider>().maxValue;
                    timeSliderObj.SetActive(false);
                    filamentName.text = "";
                    filamentColor.text = "";
                    infill.text = "";
                }

                ModelLogic model = gameObject.GetComponentInChildren<ModelLogic>();
                if (string.Equals(CleanString(model.orderDetailsonModel.ToLower()), CleanString(orderDetails.ToLower())))
                {

                    // The customer judges the model: rating and money are reduced by its accuracy
                    int accuracy = Mathf.Clamp(model.accuracy, 0, 100);
                    int pay = Mathf.RoundToInt(PriceManager.GetPrice(CleanString(rawFilamentName.ToUpper())) * infillIndex * accuracy / 100f);
                    gameObject.GetComponent<RatingSystem>().Rate(true, model.time, model.quality, accuracy);
                    TinySauce.OnUpgradeEvent("Coins", pay);
                    
                    CurrencySystem.instance.UpdateCoins(pay);
                    EarningsProfitLossManager.instance.UpdateEarnings(pay);
                    if (accuracy < unhappyBelowAccuracy)
                    {
                        AngryMode();
                    }
                    else if (standingAtPlayerDesk)
                    {
                        happyModePanel.SetActive(true);
                        transform.Find("Good Experience").gameObject.SetActive(true);
                        SoundManager.PlaySound(SoundType.Happy);
                        Invoke(nameof(Leave), 5f);
                    }
                    else
                    {
                        Destroy(gameObject);
                        waitingBox.GetComponent<WaitingBox>().isOccupied = false;
                    }
                }
                else
                {
                    gameObject.GetComponent<RatingSystem>().Rate(false, model.time, model.quality);
                    AngryMode();

                }

                waitingBox.GetComponent<WaitingBox>().isOccupied = false;


                LeaderboardsMenu.AddScore();
            }
        }

        public void RejectOrder()
        {
            if (standingAtPlayerDesk)
            {
                TinySauce.TrackCustomEvent("OrderRejected");
                filamentName.text = "";
                filamentColor.text = "";
                infill.text = "";
                acceptButton.gameObject.SetActive(false);
                rejectButton.gameObject.SetActive(false);
                if (TraceChallenge.Instance != null) TraceChallenge.Instance.ClearOrder();   // no trace without an order
            }
            waitingBox.GetComponent<WaitingBox>().isOccupied = false;
            Destroy(gameObject);
        }
    }
}