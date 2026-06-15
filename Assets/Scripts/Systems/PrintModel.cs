using UnityEngine;
using VampireStudios.Systems.Data;
using System.Collections.Generic;

namespace VampireStudios.Systems
{
    public class PrintModel : MonoBehaviour
    {
        private static int tableidGiven;
        private static FilamentData filamentDataGiven;
        [SerializeField] private GameObject modelReadyText;
        private int infillGiven;
        public void Print(FilamentData data,int tableid,int infill)
        {
            tableidGiven = tableid;
            filamentDataGiven = data;
            infillGiven = infill;
            if (tableid == 0)
            {
                data.gameObject.transform.localPosition= new Vector3(295.391998f, 3.13499999f, 147.110001f);
                data.gameObject.transform.localRotation = Quaternion.Euler(53.3060226f, 270, 90.0000153f);
            }

            TableDataManager.printers[tableid].isPrinting = true;
            Invoke(nameof(PrintingComplete), TableDataManager.printers[tableid].printingTime);
        }

        private void PrintingComplete()
        {
            
            TableDataManager.printers[tableidGiven].isPrinting = false;
            if(tableidGiven == 0)
            {
                SoundManager.PlaySound(SoundType.PrintComplete);
                filamentDataGiven.gameObject.transform.localPosition = Vector3.zero;
                filamentDataGiven.gameObject.transform.localRotation = Quaternion.identity;
                modelReadyText.SetActive(true);
            }
            int remainingFilament = int.Parse(filamentDataGiven.left.Replace("%", "").Trim());
            remainingFilament -= infillGiven;
            filamentDataGiven.left = remainingFilament.ToString();
            
        }
    }
}