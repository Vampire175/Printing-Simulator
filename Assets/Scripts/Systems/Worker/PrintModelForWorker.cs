using System;
using System.Collections;
using UnityEngine;
using VampireStudios.Player;
using VampireStudios.Systems.Business;
using VampireStudios.Systems.Data;

namespace VampireStudios.Systems.Worker
{
    public class PrintModelForWorker : MonoBehaviour
    {
      

        [SerializeField] private Printer printer;

        // A coroutine stops with the object and pauses with Time.timeScale (end of day).
        public IEnumerator Print(FilamentData data, string filamentName, string color, int infill, Action<GameObject> onDone)
        {
            // Take the filament now, so nothing else can spend it while this prints.
            data.left -= infill;
            data.isAnythingChanged = true;
            FilamentSaveSystem.SaveFilaments();

            printer.isPrinting = true;
            printer.CalculateCosts();   // workers use electricity too

            yield return new WaitForSeconds(printer.PrintDuration);

            GameObject printedModel = new GameObject("Worker Print");
            ModelLogic model = printedModel.AddComponent<ModelLogic>();
            model.orderDetailsonModel =
                $"Order Details:\nFilament: {filamentName}\nColor: {color}\nInfill: {infill}%";
            model.quality = printer.printingQuality;
            model.time = printer.printingTime;
            model.accuracy = BusinessManager.RollWorkerAccuracy();   // depends on worker level
            printer.isPrinting = false;

            onDone(printedModel);
        }
    }
}
