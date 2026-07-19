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

        private void Start()
        {
            printer = GetComponentInChildren<Printer>();
        }



        public async Task<GameObject> StartPrintingAsync(FilamentData data, string filamentName, string color, int infill, WorkerController worker)
    {
        int printingTime = printer.printingTime;
        printer.isPrinting = true;

        await Task.Delay(printingTime*1000);

        data.left -= infill;
        data.isAnythingChanged = true;

        GameObject printedModel = new GameObject();
        printedModel.AddComponent<ModelLogic>().orderDetailsonModel =
            $"Order Details:\nFilament: {filamentName}\nColor: {color}\nInfill: {infill}%";
            printedModel.GetComponent<ModelLogic>().quality = printer.printingQuality;
            printedModel.GetComponent<ModelLogic>().time= printer.printingTime;
        printer.isPrinting = false;
        print("Printing done");
            worker.printingDone = true;
            FilamentSaveSystem.SaveFilaments();
        return printedModel;
    }
}
}
