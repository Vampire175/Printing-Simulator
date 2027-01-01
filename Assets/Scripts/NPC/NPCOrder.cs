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
        [HideInInspector] public BargainPanel bargainPanel;
        public int imageIndex;
        public bool orderDelivered = false;
        public int waitingBoxPriority;
        public GameObject waitingBox;
        private int infillIndex, colorIndex;
        private const int unhappyBelowAccuracy = 50; // below this the customer leaves unhappy
        private int agreedPrice = -1;
        private int payMultiplier = 1;              // above 1 for VIP designs
 private bool accepted, finished;
 public bool CanReceive => accepted && !finished; // -1 = no bargaining, use the normal price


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
                    if (!TutorialSystem.isTutorialFinished) {
 rawFilamentName = "PLA";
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
                    rejectButton.gameObject.SetActive(TutorialSystem.isTutorialFinished);
                    acceptButton.onClick.AddListener(OnAcceptClicked);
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

        // Player pressed Accept: haggle first, then accept at the agreed price.
        private void OnAcceptClicked()
        {
            // Keep the tutorial simple: no bargaining until it is finished.
           
            if (!TutorialSystem.isTutorialFinished || bargainPanel == null)
            {
                AcceptOrder();
                return;
            }

            int quote = Mathf.RoundToInt(ListPrice());
            bargainPanel.Open(quote,
                price =>
                {
                    if (this == null) return;   // customer is already gone
                    agreedPrice = price;
                    AcceptOrder();
                },
                () =>
                {
                    if (this != null) RejectOrder();
                });
        }

        private float ListPrice()
        {
            return PriceManager.GetPrice(CleanString(rawFilamentName.ToUpper())) * infillIndex;
        }

        // The buttons are reused, so each customer must unhook itself.
        private void RemoveButtonListeners()
        {
            if (acceptButton != null) acceptButton.onClick.RemoveListener(OnAcceptClicked);
            if (rejectButton != null) rejectButton.onClick.RemoveListener(RejectOrder);
        }

        private void OnDestroy()
        {
            RemoveButtonListeners();

            // The box is freed here, so every way a customer can leave releases it exactly once.
            if (waitingBox != null) waitingBox.GetComponent<WaitingBox>().isOccupied = false;
        }

        public void AcceptOrder() {
 accepted = true;
            RemoveButtonListeners();
            if (standingAtPlayerDesk)
            {
                TinySauce.TrackCustomEvent("OrderAccepted");
                if (TraceChallenge.Instance != null)
                {
                    TraceChallenge.Instance.SetOrder(imageIndex); // player must draw this product's trace
                    payMultiplier = TraceChallenge.Instance.PayMultiplier;
                }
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

        private void AngryMode() {
 finished = true;
 CancelInvoke(nameof(UpdateTimeSlider));
 if (standingAtPlayerDesk) {
 VampireStudios.Systems.GameJuice.Lost();
 if (timeslider) timeslider.value = timeslider.maxValue;
 if (timeSliderObj) timeSliderObj.SetActive(false);
 if (modelReadyText) modelReadyText.SetActive(false);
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
            if (image) image.color = Color.black;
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
                if (finished) { orderDelivered = false; return; }
 finished = true;
 orderDelivered = false; CancelInvoke(nameof(AngryMode));        // delivered, so stop the patience timer
                CancelInvoke(nameof(UpdateTimeSlider));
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
                    float fullPrice = agreedPrice >= 0 ? agreedPrice : ListPrice();
                    int pay = Mathf.RoundToInt(fullPrice * accuracy / 100f) * payMultiplier;
                    gameObject.GetComponent<RatingSystem>().Rate(true, model.time, model.quality, accuracy);
                    TinySauce.OnUpgradeEvent("Coins", pay);

                    CurrencySystem.instance.UpdateCoins(pay);
                    EarningsProfitLossManager.instance.UpdateEarnings(pay);
                    VampireStudios.Systems.Business.BusinessManager.OnSale(pay);   // loan repayment
                    VampireStudios.Systems.GameJuice.Sale(pay, accuracy);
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
                    }
                }
                else
                {
                    gameObject.GetComponent<RatingSystem>().Rate(false, model.time, model.quality);
                    AngryMode();

                }

                LeaderboardsMenu.AddScore();
            }
        }

        public void RejectOrder()
        {
            RemoveButtonListeners();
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