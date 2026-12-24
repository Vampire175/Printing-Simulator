using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using VampireStudios.Player;
using VampireStudios.Systems.Data;

namespace VampireStudios.Systems.Worker
{
    public class PrintModelForWorker : MonoBehaviour
    {
        private Printer printer;

        [Header("Worker accuracy chances (relative weights)")]
        [SerializeField] private int chanceOf20 = 30;
        [SerializeField] private int chanceOf50 = 40;
        [SerializeField] private int chanceOf100 = 30;

        private void Start()
        {
            printer = GetComponentInChildren<Printer>();
        }



        // A worker's model is 20%, 50% or 100% accurate
        private int RollAccuracy()
        {
            int total = Mathf.Max(1, chanceOf20 + chanceOf50 + chanceOf100);
            int roll = Random.Range(0, total);
            if (roll < chanceOf20) return 20;
            if (roll < chanceOf20 + chanceOf50) return 50;
            return 100;
        }

        public async Task<GameObject> StartPrintingAsync(FilamentData data, string filamentName, string color, int infill, WorkerController worker)
        {
            int printingTime = printer.printingTime;
            printer.isPrinting = true;

            await Task.Delay(printingTime * 1000);

            data.left -= infill;
            data.isAnythingChanged = true;

            GameObject printedModel = new GameObject();
            printedModel.AddComponent<ModelLogic>().orderDetailsonModel =
                $"Order Details:\nFilament: {filamentName}\nColor: {color}\nInfill: {infill}%";
            printedModel.GetComponent<ModelLogic>().quality = printer.printingQuality;
            printedModel.GetComponent<ModelLogic>().time = printer.printingTime;
            printedModel.GetComponent<ModelLogic>().accuracy = RollAccuracy();
            printer.isPrinting = false;
            print("Printing done");
            worker.printingDone = true;
            FilamentSaveSystem.SaveFilaments();
            return printedModel;
        }
    }
}