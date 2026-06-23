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
        [HideInInspector] public GameObject orderPanel, timeSliderObj, angryModePanel, happyModePanel,imageShowingTab;
        [HideInInspector] public Text filamentName, filamentColor, infill;
        private bool hasOrdered = false;
        private string orderDetails;
      
        private bool standingAtPlayerDesk = false;
        [HideInInspector]public Slider timeslider;
        [HideInInspector]public Button acceptButton,rejectButton;
        [HideInInspector] public Sprite productImageonSlicingApp;
        private Image image;
        public GameObject modelReadyText;
        public int imageIndex;
        public bool orderDelivered=false;
        public int waitingBoxPriority;
        public GameObject waitingBox;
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
                int infillIndex = Random.Range(0, 101);

                if (waitingBox.GetComponent<WaitingBox>().priority==0)
                {
                    standingAtPlayerDesk = true;
                    SoundManager.PlaySound(SoundType.Order);
                    orderPanel.SetActive(true);
                    filamentName.text = $"Filament:-{FilamentColorList.filaments[filamentIndex]}";
                    filamentColor.text = $"Color:-{FilamentColorList.filamentColors[colorIndex]}";
                    infill.text = $"Infill:-{infillIndex}%";
                    acceptButton.gameObject.SetActive(true);
                    rejectButton.gameObject.SetActive(true);
                }


                orderDetails = $"Order Details:\nFilament: {FilamentColorList.filaments[filamentIndex]}\nColor: {FilamentColorList.filamentColors[colorIndex]}\nInfill: {infillIndex}%";
                
            }
            else
            {
                //donothing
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
            Invoke(nameof(AngryMode), 180f);//If the player takes more than 3 minutes to complete the order, the NPC will get angry and leave


        }

        private void UpdateTimeSlider()
        {
            timeslider.value--;
        }

        private void AngryMode()
        {
            print("NPC is angry");
            if (standingAtPlayerDesk) {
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

            return input.ToLower()
                        .Replace("%", "")
                        .Replace("\r", "") // Removes Carriage Returns
                        .Replace("\n", "") // Removes Newlines
                        .Trim('\uFEFF', '\u200B', ' '); // Trims hidden chars AND spaces all at once at the end
        }

        private void Update()
        {
            if (orderDelivered)
            {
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
                if (string.Equals(CleanString(model.orderDetailsonModel),CleanString(orderDetails)))
                {
                    print("Correct order delivered");
                    gameObject.GetComponent<RatingSystem>().Rate(true, model.time, model.quality);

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