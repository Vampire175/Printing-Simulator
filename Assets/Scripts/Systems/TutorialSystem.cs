using System;
using System.IO;
using TMPro;
using UnityEngine;
using VampireStudios.Player;
using VampireStudios.Systems.Data;
using VampireStudios.Systems.SaveAndReadFiles;

namespace VampireStudios.Systems
{
    public enum Tasks
    {
        WaitForCustomer,
        AccessComputer,
        BuyFilament,
        PrintObject,
        GiveDelivery,
        TutorialOver
    }
    public class TutorialSystem : MonoBehaviour
    {
        [SerializeField] private bool firstTime;
        private Interact[] interactables;
        public static Tasks currentTask;
        public static bool isTutorialFinished;
        [SerializeField] private GameObject tutorialUI, buttonsForFilament, buttonForColors, printButton, shopEditButton;
        [SerializeField] private TextMeshProUGUI tutorialText, tutorialComplete;
        [SerializeField] private Interact computerInteract;
        void Start()
        {

            try
            {
                firstTime = Boolean.Parse(ReadFiles.Load(AllPaths.firsttime + ".vmbin"));
            }
            catch (FileNotFoundException)
            {
                firstTime = true;
                SaveFiles.Save(firstTime.ToString(), AllPaths.firsttime + ".vmbin");
            }
            interactables = FindObjectsByType<Interact>(FindObjectsSortMode.None);
            if (firstTime)
            {
                print("Starting Tutorial");
                foreach (var interaction in interactables)
                {
                    interaction.isInteractable = false;//Make all interactables false
                    currentTask = Tasks.WaitForCustomer;
                }
                isTutorialFinished = false;
            }
            else
            {
                foreach (var item in interactables)
                {
                    item.isInteractable = true;
                }

                Destroy(tutorialUI);
                Destroy(tutorialComplete.gameObject);
                Destroy(tutorialText.gameObject);
                Destroy(gameObject);
            }
        }

        private void Update()
        {
            if (currentTask == Tasks.WaitForCustomer)
            {
                tutorialUI.SetActive(true);
                tutorialText.text = "Wait for a customer to arrive";
            }

            if (currentTask == Tasks.AccessComputer)
            {
                computerInteract.isInteractable = true;
                tutorialText.text = "Access computer on table";
            }

            if (currentTask == Tasks.BuyFilament)
            {
                tutorialText.text = "Buy filament from the website";
                shopEditButton.SetActive(false);
                printButton.SetActive(false);
                buttonForColors.SetActive(false);
                buttonsForFilament.SetActive(false);//Force player to buy filament from the website
            }

            if (currentTask == Tasks.PrintObject)
            {
                printButton.SetActive(true);
                tutorialText.fontSize = 18;
                tutorialText.text = "Print the object according to given details";
            }

            if (currentTask == Tasks.GiveDelivery)
            {
                tutorialText.text = "Wait for printing and give it to customer";
            }

            if (currentTask == Tasks.TutorialOver)
            {
                print("Tutorial Over");
                FinishTutorial();
                firstTime = false;

            }

            if (!firstTime)
            {
                foreach (var item in interactables)
                {
                    item.isInteractable = true;
                }
                Destroy(tutorialUI);
                Destroy(tutorialComplete.gameObject);
                Destroy(tutorialText.gameObject);
                Destroy(gameObject);
            }
        }

        private void FinishTutorial()
        {

            isTutorialFinished = true;
            tutorialUI.SetActive(false);
            firstTime = false;
            SaveFiles.Save(firstTime.ToString(), AllPaths.firsttime + ".vmbin");
            buttonForColors.SetActive(true);
            buttonsForFilament.SetActive(true);
            shopEditButton.SetActive(true);
            printButton.SetActive(true);
            tutorialComplete.gameObject.SetActive(true);
            SoundManager.PlaySound(SoundType.TutCom);
            Invoke(nameof(RemoveCompleteText), 4f);

        }

        private void RemoveCompleteText()
        {
            tutorialComplete.gameObject.SetActive(true);
            CurrencySystem.UpdateCoins(50);//Give a bonus of $50
            
            Destroy(tutorialUI);
            Destroy(gameObject);
        }

    }
}