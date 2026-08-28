using System;
using UnityEngine;
using Unity.Services.Core;
using System.Threading.Tasks;

namespace VampireStudios.Systems
{

    public class UnityServiceInitializer : MonoBehaviour
    {
        async void Start()
        {
            await InitializeServicesAsync();
        }

        private async Task InitializeServicesAsync()
        {
            try
            {
                // Initializes all installed UGS packages at once
                await UnityServices.InitializeAsync();
                Debug.Log("Unity Services Initialized Successfully!");

                // Pro Tip: Most services also require signing in right after
                // await AuthenticationService.Instance.SignInAnonymouslyAsync();
            }
            catch (Exception e)
            {
                Debug.LogError($"Unity Services Initialization Failed: {e.Message}");
            }
        }
    }
}
