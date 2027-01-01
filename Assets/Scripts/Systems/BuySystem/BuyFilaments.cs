using UnityEngine;
using VampireStudios.Systems.Data;


namespace VampireStudios.Systems
{
    public class BuyFilaments : MonoBehaviour
    {
        [SerializeField] private GameObject[] websiteScreens;
        [SerializeField] private GameObject errorText;
        
        public void BuyFilament()
        {
            
            foreach (var item in websiteScreens)
            {
                if (item.activeInHierarchy)
                {
                    FilamentConnector filamentConnector = item.GetComponent<FilamentConnector>();
                    string wanted = filamentConnector.filamentScriptableObject.filamentName;
                    if (!VampireStudios.NPC.RankSystem.IsFilamentUnlocked(wanted))
                    {
                        GameJuice.Notice($"{wanted} unlocks at {VampireStudios.NPC.RankSystem.FilamentRankName(wanted)}");
                        continue;
                    }
                    if (CurrencySystem.coins >= filamentConnector.filamentScriptableObject.price)
                    {
                        SoundManager.PlaySound(SoundType.PurchaseSound);
 if (!TutorialSystem.isTutorialFinished) TutorialSystem.currentTask++;
 GameJuice.Cheer("FILAMENT STOCKED!");
                        GameObject filament=filamentConnector.filamentScriptableObject.filamentPrefab;
                        GameObject instantiatedFilament = Instantiate(filament, new Vector3(0, 0, 0), Quaternion.identity);
                        instantiatedFilament.GetComponent<FilamentData>().filamentName = filamentConnector.filamentScriptableObject.filamentName;
                        instantiatedFilament.GetComponent<FilamentData>().left = 100;
                        instantiatedFilament.GetComponent<FilamentData>().isAnythingChanged = true;
                        FilamentChecker.filamentObjects.Add(instantiatedFilament.GetComponent<FilamentData>());
                    
                        CurrencySystem.instance.UpdateCoins(-filamentConnector.filamentScriptableObject.price);
                        EarningsProfitLossManager.instance.UpdateCosts(filamentConnector.filamentScriptableObject.price);
                    }
                    else
                    {
                        errorText.SetActive(true);
                        Invoke(nameof(SetErrorTextFalse), 2f);
                    }
                }
            }
            FilamentSaveSystem.SaveFilaments();
        }

        private void SetErrorTextFalse()
        {
            errorText.SetActive(false);
        }
    }
}