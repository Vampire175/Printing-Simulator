using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.RemoteConfig;
using UnityEngine;
using UnityEngine.UI;
using VampireStudios.NPC;

namespace VampireStudios.Systems
{
    public class PriceSetter : MonoBehaviour
    {
        private struct userAttributes { };
        private struct appAttributes { };

        [SerializeField] private FilamentScriptableObject plared;
        [SerializeField] private FilamentScriptableObject plablack;
        [SerializeField] private FilamentScriptableObject playellow;
        [SerializeField] private FilamentScriptableObject plagrey;
        [SerializeField] private FilamentScriptableObject plablue;
        [SerializeField] private FilamentScriptableObject plagreen;
        [SerializeField] private FilamentScriptableObject plawhite;
        [SerializeField] private FilamentScriptableObject plaplusred;
        [SerializeField] private FilamentScriptableObject plaplusblack;
        [SerializeField] private FilamentScriptableObject plaplusyellow;
        [SerializeField] private FilamentScriptableObject plaplusgrey;
        [SerializeField] private FilamentScriptableObject plaplusblue;
        [SerializeField] private FilamentScriptableObject plaplusgreen;
        [SerializeField] private FilamentScriptableObject plapluswhite;
        [SerializeField] private FilamentScriptableObject absred;
        [SerializeField] private FilamentScriptableObject absblack;
        [SerializeField] private FilamentScriptableObject absyellow;
        [SerializeField] private FilamentScriptableObject absgrey;
        [SerializeField] private FilamentScriptableObject absblue;
        [SerializeField] private FilamentScriptableObject absgreen;
        [SerializeField] private FilamentScriptableObject abswhite;
        [SerializeField] private FilamentScriptableObject tpured;
        [SerializeField] private FilamentScriptableObject tpublack;
        [SerializeField] private FilamentScriptableObject tpuyellow;
        [SerializeField] private FilamentScriptableObject tpugrey;
        [SerializeField] private FilamentScriptableObject tpublue;
        [SerializeField] private FilamentScriptableObject tpugreen;
        [SerializeField] private FilamentScriptableObject tpuwhite;
        [SerializeField] private FilamentScriptableObject petgred;
        [SerializeField] private FilamentScriptableObject petgblack;
        [SerializeField] private FilamentScriptableObject petgyellow;
        [SerializeField] private FilamentScriptableObject petggrey;
        [SerializeField] private FilamentScriptableObject petgblue;
        [SerializeField] private FilamentScriptableObject petggreen;
        [SerializeField] private FilamentScriptableObject petgwhite;

        [SerializeField] private bool ispla;
        [SerializeField] private bool isplaplus;
        [SerializeField] private bool isabs;
        [SerializeField] private bool istpu;
        [SerializeField] private bool ispetg;

        async Task InitializeRemote()
        {
            RemoteConfigService.Instance.FetchCompleted += SetSettings;
            RemoteConfigService.Instance.SetEnvironmentID("production");
            await RemoteConfigService.Instance.FetchConfigsAsync(new userAttributes(), new appAttributes());
        }

        private async void Awake()
        {
            try
            {
                await InitializeRemote();
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Remote config init failed: {e.Message}");
            }
        }

        private void Start()
        {
            caller();
        }

        private void OnDestroy()
        {
            RemoteConfigService.Instance.FetchCompleted -= SetSettings;
        }

        private void SetSettings(ConfigResponse response)
        {
            if (!plared) return; // app-icon copies have no filament assets
 try { var cfg = RemoteConfigService.Instance.appConfig;

                // Read each key once
                int plaPrice = cfg.GetInt("PLAPrice", plared.price);
                int plaPlusPrice = cfg.GetInt("PLAPlusPrice", plaplusred.price);
                int absPrice = cfg.GetInt("ABSPrice", absred.price);
                int tpuPrice = cfg.GetInt("TPUPrice", tpured.price);
                int petgPrice = cfg.GetInt("PETGPrice", petgred.price);

                int plaMarketPrice = cfg.GetInt("PLAMarketPrice", plared.marketPrice);
                int plaPlusMarketPrice = cfg.GetInt("PLAPlusMarketPrice", plaplusred.marketPrice);
                int absMarketPrice = cfg.GetInt("ABSMarketPrice", absred.marketPrice);
                int tpuMarketPrice = cfg.GetInt("TPUMarketPrice", tpured.marketPrice);
                int petgMarketPrice = cfg.GetInt("PETGMarketPrice", petgred.marketPrice);


                // ---------- PLA ----------
                plared.price = plaPrice;
                plablack.price = plaPrice;
                playellow.price = plaPrice;
                plagrey.price = plaPrice;
                plablue.price = plaPrice;
                plagreen.price = plaPrice;
                plawhite.price = plaPrice;

                plared.marketPrice = plaMarketPrice;
                plablack.marketPrice = plaMarketPrice;
                playellow.marketPrice = plaMarketPrice;
                plagrey.marketPrice = plaMarketPrice;
                plablue.marketPrice = plaMarketPrice;
                plagreen.marketPrice = plaMarketPrice;
                plawhite.marketPrice = plaMarketPrice;

                // ---------- PLA+ ----------
                plaplusred.price = plaPlusPrice;
                plaplusblack.price = plaPlusPrice;
                plaplusyellow.price = plaPlusPrice;
                plaplusgrey.price = plaPlusPrice;
                plaplusblue.price = plaPlusPrice;
                plaplusgreen.price = plaPlusPrice;
                plapluswhite.price = plaPlusPrice;
                
                plaplusred.marketPrice = plaPlusMarketPrice;
                plaplusblack.marketPrice = plaPlusMarketPrice;
                plaplusyellow.marketPrice = plaPlusMarketPrice;
                plaplusgrey.marketPrice = plaPlusMarketPrice;
                plaplusblue.marketPrice = plaPlusMarketPrice;
                plaplusgreen.marketPrice = plaPlusMarketPrice;
                plapluswhite.marketPrice = plaPlusMarketPrice;

                // ---------- ABS ----------
                absred.price = absPrice;
                absblack.price = absPrice;
                absyellow.price = absPrice;
                absgrey.price = absPrice;
                absblue.price = absPrice;
                absgreen.price = absPrice;
                abswhite.price = absPrice;
                absred.marketPrice = absMarketPrice;
                absblack.marketPrice = absMarketPrice;
                absyellow.marketPrice = absMarketPrice;
                absgrey.marketPrice = absMarketPrice;
                absblue.marketPrice = absMarketPrice;
                absgreen.marketPrice = absMarketPrice;



                // ---------- TPU ----------
                tpured.price = tpuPrice;
                tpublack.price = tpuPrice;
                tpuyellow.price = tpuPrice;
                tpugrey.price = tpuPrice;
                tpublue.price = tpuPrice;
                tpugreen.price = tpuPrice;
                tpuwhite.price = tpuPrice;
                tpured.marketPrice = tpuMarketPrice;
                tpublack.marketPrice = tpuMarketPrice;
                tpuyellow.marketPrice = tpuMarketPrice;
                tpugrey.marketPrice = tpuMarketPrice;
                tpublue.marketPrice = tpuMarketPrice;
                tpugreen.marketPrice = tpuMarketPrice;
                

                // ---------- PETG ----------
                petgred.price = petgPrice;
                petgblack.price = petgPrice;
                petgyellow.price = petgPrice;
                petggrey.price = petgPrice;
                petgblue.price = petgPrice;
                petggreen.price = petgPrice;
                petgwhite.price = petgPrice;
                petgred.marketPrice = petgMarketPrice;
                petgblack.marketPrice = petgMarketPrice;
                petgyellow.marketPrice = petgMarketPrice;
                petggrey.marketPrice = petgMarketPrice;
                petgblue.marketPrice = petgMarketPrice;
                petggreen.marketPrice = petgMarketPrice;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error fetching remote config: {e.Message}");
            }
        }

        private void Update()
        {
            if (ispla)
            {
                gameObject.GetComponent<Text>().text = $"$ {plared.price}";
            }
            else if (isplaplus)
            {
                gameObject.GetComponent<Text>().text = $"$ {plaplusred.price}";
            }
            else if (isabs)
            {
                gameObject.GetComponent<Text>().text = $"$ {absred.price}";
            }
            else if (istpu)
            {
                gameObject.GetComponent<Text>().text = $"$ {tpured.price}";
            }
            else if (ispetg)
            {
                gameObject.GetComponent<Text>().text = $"$ {petgred.price}";
            }
        }

        public void caller()
        {
            RemoteConfigService.Instance.FetchConfigsAsync(new userAttributes(), new appAttributes());
        }

        public static int GetMarketPrice(string filamentType)
        {
            switch (filamentType.ToLower())
            {
                case "pla":
                    return RemoteConfigService.Instance.appConfig.GetInt("PLAMarketPrice");
                case "pla+":
                    return RemoteConfigService.Instance.appConfig.GetInt("PLAPlusMarketPrice");
                case "abs":
                    return RemoteConfigService.Instance.appConfig.GetInt("ABSMarketPrice");
                case "tpu":
                    return RemoteConfigService.Instance.appConfig.GetInt("TPUMarketPrice");
                case "petg":
                    return RemoteConfigService.Instance.appConfig.GetInt("PETGMarketPrice");
                default:
                    Debug.LogWarning($"Unknown filament type: {filamentType}");
                    return 0;
            }
        }
    }
}