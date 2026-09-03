using System;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using UnityEngine;

namespace VampireStudios.Systems
{

    public class UnityServiceInitializer : MonoBehaviour
    {
        // Default environment is usually "production"
        [SerializeField] private string environmentName = "production";

        async void Awake()
        {
            try
            {
                // Configure initialization options (e.g., setting the environment)
                var options = new InitializationOptions()
                    .SetEnvironmentName(environmentName);

                Debug.Log("Initializing Unity Services...");

                // Core initialization method
                await UnityServices.InitializeAsync(options);

                Debug.Log("Unity Services successfully initialized!");

                // Proceed to authenticate your player or use other services here
                AuthenticationService.Instance.SignedIn += () =>
                {
                    Debug.Log("Signed in as: " + AuthenticationService.Instance.PlayerId);
    
                };
                AuthenticationService.Instance.SignInFailed += s =>
                {
                    // Take some action here...
                    Debug.Log(s);
                };
                AuthenticationService.Instance.SignedOut += () =>
                {
                    Debug.LogWarning("Signed out from Unity Authentication");
                };
                await AuthenticationService.Instance.SignInAnonymouslyAsync(new SignInOptions() { CreateAccount = true });
            }
            catch (Exception exception)
            {
                Debug.LogError($"An error occurred during Unity Services initialization: {exception.Message}");
            }
        }

        private void Update()
        {
            if (UnityServices.State == ServicesInitializationState.Initialized)
            {
                print("Initialized");
            }

            else
            {
                print("Not Initialized");
            }
        }
    }
}
