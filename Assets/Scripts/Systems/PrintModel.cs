using System;
using UnityEngine;
using UnityEngine.UI;
using VampireStudios.NPC;
using VampireStudios.Player;
using VampireStudios.Systems.Data;
using VampireStudios.Systems.Worker;

namespace VampireStudios.Systems
{
    public class PrintModel : MonoBehaviour
    {
        private int tableidGiven;
        private FilamentData filamentDataGiven;
        [SerializeField] private GameObject modelReadyText, currentlyPrintingUI;
        private int infillGiven;
        private string colorGiven, filamentNameGiven;
        public string orderDetails;
        [SerializeField] private GameObject[] printedObjects;
        [SerializeField] private Transform playerHand;
        private WorkerController workerdataGiven;
        private int accuracyGiven = 100;
        private Mesh drawnMeshGiven;   // the shape the player drew
        [SerializeField] private Slider slider;
        public void Print(FilamentData data, int tableid, string filamentName, string color, int infill,WorkerController workerdata=null)
        {
            if (TableDataManager.printers[tableid].isPrinting) return; // no double print
 TinySauce.TrackCustomEvent("PrintModel");
            if (!TutorialSystem.isTutorialFinished)
            {
                TutorialSystem.currentTask++;
            }
            tableidGiven = tableid;
            filamentDataGiven = data;
            workerdataGiven= workerdata;
            accuracyGiven = 100;
            if (workerdata == null && TraceChallenge.Instance != null)
            {
                if (TraceChallenge.Instance.HasSubmitted)
                {
                    accuracyGiven = TraceChallenge.Instance.Accuracy;
                    drawnMeshGiven = TraceChallenge.Instance.TakeDrawnMesh();
                }
                TraceChallenge.Instance.FinishOrder();
            }
            if (tableid == 0)
            {
                data.gameObject.transform.localPosition = new Vector3(295.391998f, 3.13499999f, 147.110001f);
                data.gameObject.transform.localRotation = Quaternion.Euler(53.3060226f, 270, 90.0000153f);
                slider.maxValue = TableDataManager.printers[tableid].PrintDuration;
                slider.value = 0;
                InvokeRepeating(nameof(UpdatePrintingUI), 0, 1);
            }

            TableDataManager.printers[tableid].isPrinting = true;
            TableDataManager.printers[tableid].CalculateCosts();
            Invoke(nameof(PrintingComplete), TableDataManager.printers[tableid].PrintDuration);
            
            
            filamentNameGiven = filamentName;
            colorGiven = color;
            infillGiven = infill;
        }

        private void UpdatePrintingUI()
        {
            slider.value += 1f;
        }

        private void PrintingComplete()
        {
            orderDetails = $"Order Details:\nFilament: {filamentNameGiven}\nColor: {colorGiven}\nInfill: {infillGiven}%";
            TableDataManager.printers[tableidGiven].isPrinting = false;
            if (tableidGiven == 0)
            {
                SoundManager.PlaySound(SoundType.PrintComplete);
                filamentDataGiven.gameObject.transform.localPosition = Vector3.zero;
                filamentDataGiven.gameObject.transform.localRotation = Quaternion.identity;
                modelReadyText.SetActive(true);
 GameJuice.Cheer("PRINT READY!");
            }
            int remainingFilament = int.Parse(filamentDataGiven.left.ToString().Replace("%", "").Trim());
          
            remainingFilament -= infillGiven;
            filamentDataGiven.left = remainingFilament;
            filamentDataGiven.isAnythingChanged = true;
            FilamentSaveSystem.SaveFilaments();
            currentlyPrintingUI.SetActive(false);

            //3d printed object instantiate only if the tableid is 0
            if (tableidGiven == 0)
            {
                GameObject printedObject = Instantiate(printedObjects[TableDataManager.printers[tableidGiven].npcData.imageIndex]);

                ModelLogic model = printedObject.GetComponent<ModelLogic>();
                model.playerHand = playerHand;
                CancelInvoke(nameof(UpdatePrintingUI));
                
                slider.value = 0;
                // the printed object takes the shape the player drew
                if (drawnMeshGiven != null)
                {
                    if (TraceChallenge.Instance != null) TraceChallenge.Instance.ApplyDrawnMesh(printedObject, drawnMeshGiven);
                    else Destroy(drawnMeshGiven);
                    drawnMeshGiven = null;
                }

                #region Assigning Color
                if (colorGiven.Trim().ToLower() == "red")
                {
                    printedObject.GetComponent<Renderer>().material.color = Color.red;
                }
                if (colorGiven.Trim().ToLower() == "blue")
                {
                    printedObject.GetComponent<Renderer>().material.color = Color.blue;
                }
                if (colorGiven.Trim().ToLower() == "green")
                {
                    printedObject.GetComponent<Renderer>().material.color = Color.green;
                }
                if (colorGiven.Trim().ToLower() == "yellow")
                {
                    printedObject.GetComponent<Renderer>().material.color = Color.yellow;
                }
                if (colorGiven.Trim().ToLower() == "white")
                {
                    printedObject.GetComponent<Renderer>().material.color = Color.white;
                }
                if (colorGiven.Trim().ToLower() == "grey")
                {
                    printedObject.GetComponent<Renderer>().material.color = Color.grey;
                }
                if (colorGiven.Trim().ToLower() == "black")
                {
                    printedObject.GetComponent<Renderer>().material.color = Color.black;
                }
                #endregion

                model.orderDetailsonModel = orderDetails;
                model.quality = TableDataManager.printers[tableidGiven].printingQuality;
                model.time = TableDataManager.printers[tableidGiven].printingTime;
                model.accuracy = accuracyGiven;
                PlayerPrefs.SetInt($"TotalModelsPrinted{tableidGiven}", PlayerPrefs.GetInt($"TotalModelsPrinted{tableidGiven}", 0) + 1);
            }
            else
            {
                workerdataGiven.printingDone = true;
                workerdataGiven.printedFilamentName=filamentNameGiven;
                workerdataGiven.printedColor=colorGiven;
                workerdataGiven.printedInfill=infillGiven;

            }
        }
    }
}