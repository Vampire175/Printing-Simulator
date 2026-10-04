using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.RemoteConfig;
using UnityEngine;
using UnityEngine.UI;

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

        private void OnDestroy()
        {
            RemoteConfigService.Instance.FetchCompleted -= SetSettings;
        }

        private void SetSettings(ConfigResponse response)
        {
            try
            {
                plared.price = RemoteConfigService.Instance.appConfig.GetInt("PLAPrice");
                plablack.price = RemoteConfigService.Instance.appConfig.GetInt("PLAPrice");
                playellow.price = RemoteConfigService.Instance.appConfig.GetInt("PLAPrice");
                plagrey.price = RemoteConfigService.Instance.appConfig.GetInt("PLAPrice");
                plablue.price = RemoteConfigService.Instance.appConfig.GetInt("PLAPrice");
                plagreen.price = RemoteConfigService.Instance.appConfig.GetInt("PLAPrice");
                plawhite.price = RemoteConfigService.Instance.appConfig.GetInt("PLAPrice");
                plaplusred.price = RemoteConfigService.Instance.appConfig.GetInt("PLAPlusPrice");
                plaplusblack.price = RemoteConfigService.Instance.appConfig.GetInt("PLAPlusPrice");
                plaplusyellow.price = RemoteConfigService.Instance.appConfig.GetInt("PLAPlusPrice");
                plaplusgrey.price = RemoteConfigService.Instance.appConfig.GetInt("PLAPlusPrice");
                plaplusblue.price = RemoteConfigService.Instance.appConfig.GetInt("PLAPlusPrice");
                plaplusgreen.price = RemoteConfigService.Instance.appConfig.GetInt("PLAPlusPrice");
                plapluswhite.price = RemoteConfigService.Instance.appConfig.GetInt("PLAPlusPrice");
                absred.price = RemoteConfigService.Instance.appConfig.GetInt("ABSPrice");
                absblack.price = RemoteConfigService.Instance.appConfig.GetInt("ABSPrice");
                absyellow.price = RemoteConfigService.Instance.appConfig.GetInt("ABSPrice");
                absgrey.price = RemoteConfigService.Instance.appConfig.GetInt("ABSPrice");
                absblue.price = RemoteConfigService.Instance.appConfig.GetInt("ABSPrice");
                absgreen.price = RemoteConfigService.Instance.appConfig.GetInt("ABSPrice");
                abswhite.price = RemoteConfigService.Instance.appConfig.GetInt("ABSPrice");
                tpured.price = RemoteConfigService.Instance.appConfig.GetInt("TPUPrice");
                tpublack.price = RemoteConfigService.Instance.appConfig.GetInt("TPUPrice");
                tpuyellow.price = RemoteConfigService.Instance.appConfig.GetInt("TPUPrice");
                tpugrey.price = RemoteConfigService.Instance.appConfig.GetInt("TPUPrice");
                tpublue.price = RemoteConfigService.Instance.appConfig.GetInt("TPUPrice");
                tpugreen.price = RemoteConfigService.Instance.appConfig.GetInt("TPUPrice");
                tpuwhite.price = RemoteConfigService.Instance.appConfig.GetInt("TPUPrice");
                petgred.price = RemoteConfigService.Instance.appConfig.GetInt("PETGPrice");
                petgblack.price = RemoteConfigService.Instance.appConfig.GetInt("PETGPrice");
                petgyellow.price = RemoteConfigService.Instance.appConfig.GetInt("PETGPrice");
                petggrey.price = RemoteConfigService.Instance.appConfig.GetInt("PETGPrice");
                petgblue.price = RemoteConfigService.Instance.appConfig.GetInt("PETGPrice");
                petggreen.price = RemoteConfigService.Instance.appConfig.GetInt("PETGPrice");
                petgwhite.price = RemoteConfigService.Instance.appConfig.GetInt("PETGPrice");

                plared.demand = RemoteConfigService.Instance.appConfig.GetFloat("PLADemand");
                plablack.demand = RemoteConfigService.Instance.appConfig.GetFloat("PLADemand");
                playellow.demand = RemoteConfigService.Instance.appConfig.GetFloat("PLADemand");
                plagrey.demand = RemoteConfigService.Instance.appConfig.GetFloat("PLADemand");
                plablue.demand = RemoteConfigService.Instance.appConfig.GetFloat("PLADemand");
                plagreen.demand = RemoteConfigService.Instance.appConfig.GetFloat("PLADemand");
                plawhite.demand = RemoteConfigService.Instance.appConfig.GetFloat("PLADemand");
                plaplusred.demand = RemoteConfigService.Instance.appConfig.GetFloat("PLAPlusDemand");
                plaplusblack.demand = RemoteConfigService.Instance.appConfig.GetFloat("PLAPlusDemand");
                plaplusyellow.demand = RemoteConfigService.Instance.appConfig.GetFloat("PLAPlusDemand");
                plaplusgrey.demand = RemoteConfigService.Instance.appConfig.GetFloat("PLAPlusDemand");
                plaplusblue.demand = RemoteConfigService.Instance.appConfig.GetFloat("PLAPlusDemand");
                plaplusgreen.demand = RemoteConfigService.Instance.appConfig.GetFloat("PLAPlusDemand");
                plapluswhite.demand = RemoteConfigService.Instance.appConfig.GetFloat("PLAPlusDemand");
                absred.demand = RemoteConfigService.Instance.appConfig.GetFloat("ABSDemand");
                absblack.demand = RemoteConfigService.Instance.appConfig.GetFloat("ABSDemand");
                absyellow.demand = RemoteConfigService.Instance.appConfig.GetFloat("ABSDemand");
                absgrey.demand = RemoteConfigService.Instance.appConfig.GetFloat("ABSDemand");
                absblue.demand = RemoteConfigService.Instance.appConfig.GetFloat("ABSDemand");
                absgreen.demand = RemoteConfigService.Instance.appConfig.GetFloat("ABSDemand");
                abswhite.demand = RemoteConfigService.Instance.appConfig.GetFloat("ABSDemand");
                tpured.demand = RemoteConfigService.Instance.appConfig.GetFloat("TPUDemand");
                tpublack.demand = RemoteConfigService.Instance.appConfig.GetFloat("TPUDemand");
                tpuyellow.demand = RemoteConfigService.Instance.appConfig.GetFloat("TPUDemand");
                tpugrey.demand = RemoteConfigService.Instance.appConfig.GetFloat("TPUDemand");
                tpublue.demand = RemoteConfigService.Instance.appConfig.GetFloat("TPUDemand");
                tpugreen.demand = RemoteConfigService.Instance.appConfig.GetFloat("TPUDemand");
                tpuwhite.demand = RemoteConfigService.Instance.appConfig.GetFloat("TPUDemand");
                petgred.demand = RemoteConfigService.Instance.appConfig.GetFloat("PETGDemand");
                petgblack.demand = RemoteConfigService.Instance.appConfig.GetFloat("PETGDemand");
                petgyellow.demand = RemoteConfigService.Instance.appConfig.GetFloat("PETGDemand");
                petggrey.demand = RemoteConfigService.Instance.appConfig.GetFloat("PETGDemand");
                petgblue.demand = RemoteConfigService.Instance.appConfig.GetFloat("PETGDemand");
                petggreen.demand = RemoteConfigService.Instance.appConfig.GetFloat("PETGDemand");
                petgwhite.demand = RemoteConfigService.Instance.appConfig.GetFloat("PETGDemand");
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
    }
}