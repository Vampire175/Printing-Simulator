using Unity.Services.Authentication;
using UnityEngine;
using VampireStudios.Systems.Data;
using VampireStudios.Systems.SaveAndReadFiles;

namespace VampireStudios.Systems
{
    public class SingIn : MonoBehaviour
    {
        [SerializeField]private GameObject AuthMenu;
        async void Start()
        {
           
                try
                {
                    await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(ReadFiles.Load(AllPaths.playernamePath+".vmbin"), ReadFiles.Load(AllPaths.playerPassPath+".vmbin"));
                }

                catch (System.Exception e)
                {
                    Debug.LogError($"Error initializing Unity Services: {e.Message}");
                
                }
            }
           
        }
    }
