using System;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VampireStudios.Systems
{

    public class UnityServiceInitializer : MonoBehaviour
    {
        // Default environment is usually "production"
        [SerializeField] private string environmentName = "production";

        async void Awake()
        {
            TinySauce.OnGameStarted(SceneManager.GetActiveScene().buildIndex);
            
            try
            {
                // Configure initialization options (e.g., setting the environment)
                var options = new InitializationOptions()
                    .SetEnvironmentName(environmentName);

            

                // Core initialization method
                await UnityServices.InitializeAsync(options);

        

                // Proceed to authenticate your player or use other services here
                AuthenticationService.Instance.SignedIn += () =>
                {
                    
    
                };
                AuthenticationService.Instance.SignInFailed += s =>
                {
                    // Take some action here...
                    
                };
                AuthenticationService.Instance.SignedOut += () =>
                {
                    
                };
                gameObject.SetActive(true);
            }
            catch (Exception exception)
            {
                
            }
        }

        
    }
}
