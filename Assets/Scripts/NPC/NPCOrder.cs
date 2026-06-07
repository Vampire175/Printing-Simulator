using UnityEngine;
using UnityEngine.UI;
using CandyCoded.HapticFeedback;

namespace VampireStudios.NPC
{
    public class NPCOrder : MonoBehaviour
    {
        [HideInInspector] public GameObject orderPanel, timeSliderObj, angryModePanel, happyModePanel,imageShowingTab;
        [HideInInspector] public Text filamentName, filamentColor, infill;
        private bool hasOrdered = false;
        public string orderDetails;
      
        private bool standingAtPlayerDesk = false;
        [HideInInspector]public Slider timeslider;
        [HideInInspector]public Button acceptButton,rejectButton;
        [HideInInspector] public Sprite productImageonSlicingApp;
        private Image image;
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

                if (standingAtPlayerDesk)
                {
                    SoundManager.PlaySound(SoundType.Order);
                    orderPanel.SetActive(true);
                    filamentName.text = $"Filament:-{FilamentColorList.filaments[filamentIndex]}";
                    filamentColor.text = $"Color:-{FilamentColorList.filamentColors[colorIndex]}";
                    infill.text = $"Infill:-{infillIndex}%";
                }


                orderDetails = $"Order Details:\nFilament: {FilamentColorList.filaments[filamentIndex]}\nColor: {FilamentColorList.filamentColors[colorIndex]}\nInfill: {infillIndex}%";
            }
            else
            {
                //donothing
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("PlayerDesk"))
            {
                standingAtPlayerDesk = true;
            }
        }

        public void AcceptOrder()
        {
            if (standingAtPlayerDesk)
            {
                image = imageShowingTab.GetComponent<Image>();
                image.color = Color.white;
                image.sprite = productImageonSlicingApp;
                Destroy(acceptButton.gameObject);
                Destroy(rejectButton.gameObject);
            }
            StartWaiting();

        }

        private void StartWaiting()
        {
            if (standingAtPlayerDesk)
            {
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
    }
}