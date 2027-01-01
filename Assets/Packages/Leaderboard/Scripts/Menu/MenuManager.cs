using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Services.Authentication;
using Unity.Services.Core;
using VampireStudios.Systems;
using VampireStudios.Systems.Data;
using VampireStudios.Systems.SaveAndReadFiles;
using System.Threading.Tasks;
using System.IO;

public class MenuManager : MonoBehaviour
{

    private bool initialized = false;
    private bool eventsInitialized = false;
    private bool isSigningUp = false;

    private static MenuManager singleton = null;

    public static MenuManager Singleton
    {
        get
        {
            if (singleton == null)
            {
                singleton = FindFirstObjectByType<MenuManager>();
                singleton.Initialize();
            }
            return singleton;
        }
    }

    private void Initialize()
    {
        if (initialized) { return; }
        initialized = true;
    }

    private void OnDestroy()
    {
        if (singleton == this)
        {
            singleton = null;
        }
    }


    private void Awake()
    {
        Application.runInBackground = true;
        StartClientService();
    }

    public async void StartClientService()
    {
        PanelManager.CloseAll();
        PanelManager.Open("loading");
        try
        {
            if (UnityServices.State != ServicesInitializationState.Initialized)
            {
                var options = new InitializationOptions();
                options.SetProfile("production");
                await UnityServices.InitializeAsync();
            }

            if (!eventsInitialized)
            {
                SetupEvents();
            }

            if (AuthenticationService.Instance.SessionTokenExists)
            {
                if (AuthenticationService.Instance.IsSignedIn)
                {
                    SignInConfirmAsync();
                }
                else
                {
                    SignInAnonymouslyAsync();
                }
            }
            else
            {
                PanelManager.Open("auth");
            }
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            ShowError(ErrorMenu.Action.StartService, "Failed to connect to the network.", "Retry");
        }
    }

    public async void SignInAnonymouslyAsync()
    {
        PanelManager.Open("loading");
        try
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
        catch (AuthenticationException exception)
        {
            Debug.LogException(exception);
            ShowError(ErrorMenu.Action.OpenAuthMenu, "Failed to sign in.", "OK");
        }
        catch (RequestFailedException exception)
        {
            Debug.LogException(exception);
            ShowError(ErrorMenu.Action.SignIn, "Failed to connect to the network.", "Retry");
        }
    }

    public async void SignInWithUsernameAndPasswordAsync(string username, string password)
    {
        PanelManager.Open("loading");
        try
        {
            await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(username, password);
            SaveFiles.Save(username, AllPaths.playernamePath + ".vmbin");
            SaveFiles.Save(password, AllPaths.playerPassPath + ".vmbin");
            LoadOnSignIn.LoadAll();
        }
        catch (AuthenticationException exception)
        {
            Debug.LogException(exception);
            ShowError(ErrorMenu.Action.OpenAuthMenu, "Username or password is wrong.", "OK");
        }
        catch (RequestFailedException exception)
        {
            Debug.LogException(exception);
            ShowError(ErrorMenu.Action.OpenAuthMenu, "Failed to connect to the network.", "OK");
        }
    }

    public async void SignUpWithUsernameAndPasswordAsync(string username, string password)
    {
        if (username == "Player" || UsernameRegister.CheckForProfanity(username))
        {
            ShowError(ErrorMenu.Action.OpenAuthMenu, "Username contains inappropriate words. Please choose a different username.", "OK");
            return;
        }

        PanelManager.Open("loading");
        isSigningUp = true; // stops SignInConfirmAsync from naming the account mid sign-up
        try
        {
            await AuthenticationService.Instance.SignUpWithUsernamePasswordAsync(username, password);

            SaveFiles.Save(username, AllPaths.playernamePath + ".vmbin");
            SaveFiles.Save(password, AllPaths.playerPassPath + ".vmbin");

            await AuthenticationService.Instance.UpdatePlayerNameAsync(username);
            LeaderboardsMenu.AddScore(); // only after the name is set

            PanelManager.CloseAll();
            PanelManager.Open("main");
        }
        catch (AuthenticationException exception)
        {
            Debug.LogException(exception);
            if (exception.ErrorCode == AuthenticationErrorCodes.AccountAlreadyLinked)
            {
                ShowError(ErrorMenu.Action.OpenAuthMenu, "This username is already taken. Please choose a different username.", "OK");
            }
            else
            {
                ShowSignUpError("Failed to sign you up.");
            }
        }
        catch (RequestFailedException exception)
        {
            Debug.LogException(exception);
            ShowSignUpError("Failed to connect to the network.");
        }
        finally
        {
            isSigningUp = false;
        }
    }

    // If the account was created but a later step failed, "Retry" finishes the sign-in.
    private void ShowSignUpError(string message)
    {
        if (AuthenticationService.Instance.IsSignedIn)
        {
            ShowError(ErrorMenu.Action.StartService, message, "Retry");
        }
        else
        {
            ShowError(ErrorMenu.Action.OpenAuthMenu, message, "OK");
        }
    }

    public void SignOut()
    {
        AuthenticationService.Instance.SignOut();
        PanelManager.CloseAll();
        PanelManager.Open("auth");
    }

    private void SetupEvents()
    {
        eventsInitialized = true;
        AuthenticationService.Instance.SignedIn += () =>
        {
            SignInConfirmAsync();
        };

        AuthenticationService.Instance.SignedOut += () =>
        {
            PanelManager.CloseAll();
            PanelManager.Open("auth");
        };

        AuthenticationService.Instance.Expired += () =>
        {
            SignInAnonymouslyAsync();
        };
    }

    public static void ShowError(ErrorMenu.Action action = ErrorMenu.Action.None, string error = "", string button = "")
    {
        PanelManager.Close("loading");
        ErrorMenu panel = (ErrorMenu)PanelManager.GetSingleton("error");
        panel.Open(action, error, button);
    }

    private async void SignInConfirmAsync()
    {
        if (isSigningUp) return;

        try
        {
            // false = don't auto-generate a name
            string playerName = await AuthenticationService.Instance.GetPlayerNameAsync(false);
            bool hasNoName = string.IsNullOrEmpty(playerName);

            // Also repairs username accounts that were already named "Player"
            if (hasNoName || playerName.StartsWith("Player#"))
            {
                var info = await AuthenticationService.Instance.GetPlayerInfoAsync();

                if (!string.IsNullOrEmpty(info.Username))
                {
                    await AuthenticationService.Instance.UpdatePlayerNameAsync(ReadFiles.Load(AllPaths.playernamePath + ".vmbin"));
                }
                else if (hasNoName)
                {
                    await AuthenticationService.Instance.UpdatePlayerNameAsync("Player");
                }
            }

            PanelManager.CloseAll();
            PanelManager.Open("main");
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            ShowError(ErrorMenu.Action.StartService, "Failed to load your profile.", "Retry");
        }
    }

}