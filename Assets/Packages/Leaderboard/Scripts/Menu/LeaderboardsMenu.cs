using Newtonsoft.Json;
using System;
using System.IO;
using System.Threading.Tasks;
using TMPro;
using Unity.Services.Authentication;

using Unity.Services.Leaderboards;
using UnityEngine;
using UnityEngine.UI;
using VampireStudios.Systems.Data;
using VampireStudios.Systems.SaveAndReadFiles;


public class LeaderboardsMenu : Panel
{
    [SerializeField] private int playersPerPage = 25;
    [SerializeField] private LeaderboardsPlayerItem playerItemPrefab = null;
    [SerializeField] private LeaderboardsPlayerItem useritem = null;
    [SerializeField] private RectTransform playersContainer = null;
    [SerializeField] public TextMeshProUGUI pageText = null;
    [SerializeField] private Button nextButton = null;
    [SerializeField] private Button prevButton = null;
    [SerializeField] private Button closeButton = null;
    [SerializeField] private Button addScoreButton = null;

    private int currentPage = 1;
    private int totalPages = 0;

    public override void Initialize()
    {
        if (IsInitialized)
        {
            return;
        }
        ClearPlayersList();
        closeButton.onClick.AddListener(ClosePanel);
        nextButton.onClick.AddListener(NextPage);
        prevButton.onClick.AddListener(PrevPage);
        addScoreButton.onClick.AddListener(() => AddScore());
        base.Initialize();
    }


    public override void Open()
    {
        pageText.text = "Loading...";
        nextButton.interactable = false;
        prevButton.interactable = false;
        addScoreButton.interactable = false;
        base.Open();
        ClearPlayersList();
        currentPage = 1;
        totalPages = 0;

        // Initialize services first, then load players
        InitializeAndLoad();
    }

    private void InitializeAndLoad()
    {
        
            LoadPlayers(1);
            addScoreButton.interactable = true;
        
        
    }

    



    private void OnSignInFailed(Exception exception)
    {
        Debug.LogError($"Sign in failed: {exception.Message}");
        if (exception.Message == "username already exists") { 
            MenuManager.ShowError(ErrorMenu.Action.SignIn, "Username already exists.", "OK");
        }
    }

    public static void AddScore()
    {

            if (File.Exists(AllPaths.ratingPath + ".vmbin") && File.Exists(AllPaths.playerDirectoryPath + "/coins.vmbin"))
                AddScoreAsync(false);
            else AddScoreAsync(true);//100 is initial score
        

       
    }

    public static async void AddScoreAsync(bool isfirsttime)
    {
        try
        {
            if (isfirsttime)
            {
                var playerEntry = await LeaderboardsService.Instance.AddPlayerScoreAsync("PrintingSimulator", 100);
                Debug.Log($"Score added: {playerEntry.Score}");
            }
            else
            {
                
                int score = int.Parse(ReadFiles.Load(AllPaths.ratingPath + ".vmbin")) + int.Parse(ReadFiles.Load(AllPaths.playerDirectoryPath + "/coins.vmbin"));
               
                await LeaderboardsService.Instance.AddPlayerScoreAsync("PrintingSimulator", score);
                

            }
        }
        catch (Exception exception)
        {
            Debug.LogError($"Failed to add score: {exception.Message}");
        }

    }

   

    private async void LoadPlayers(int page)
    {
        nextButton.interactable = false;
        prevButton.interactable = false;

        try
        {
            GetScoresOptions options = new GetScoresOptions
            {
                Offset = (page - 1) * playersPerPage,
                Limit = playersPerPage
            };

            var scores = await LeaderboardsService.Instance.GetScoresAsync("PrintingSimulator", options);
            ClearPlayersList();
            string playername= ReadFiles.Load(AllPaths.playerDirectoryPath + "/username.vmbin");
            bool isUserInLeaderboard = false;
            for (int i = 0; i < scores.Results.Count; i++)
            {
                if (!isUserInLeaderboard)
                {
                    if (scores.Results[i].PlayerName.Split("#")[0] == playername)
                    {
                        LeaderboardsPlayerItem item = Instantiate(useritem, playersContainer);
                        item.Initialize(scores.Results[i]);
                       
                        isUserInLeaderboard = true;
                    }
                    else
                    {
                        LeaderboardsPlayerItem item = Instantiate(playerItemPrefab, playersContainer);
                        item.Initialize(scores.Results[i]);
                    }
                }
                else
                {
                                       LeaderboardsPlayerItem item = Instantiate(playerItemPrefab, playersContainer);
                    item.Initialize(scores.Results[i]);
                }
            }

            totalPages = Mathf.CeilToInt((float)scores.Total / (float)scores.Limit);
            currentPage = page;
        }
        catch (Exception exception)
        {
            Debug.LogError($"Failed to load players: {exception.Message}");
        }

        pageText.text = $"{currentPage}/{totalPages}";
        nextButton.interactable = currentPage < totalPages && totalPages > 1;
        prevButton.interactable = currentPage > 1 && totalPages > 1;
    }

    private void NextPage()
    {
        if (currentPage + 1 > totalPages)
        {
            LoadPlayers(1);
        }
        else
        {
            LoadPlayers(currentPage + 1);
        }
    }

    private void PrevPage()
    {
        if (currentPage - 1 <= 0)
        {
            LoadPlayers(totalPages);
        }
        else
        {
            LoadPlayers(currentPage - 1);
        }
    }

    private void ClosePanel()
    {
        Close();
    }

    private void ClearPlayersList()
    {
        LeaderboardsPlayerItem[] items = playersContainer.GetComponentsInChildren<LeaderboardsPlayerItem>();
        if (items != null)
        {
            for (int i = 0; i < items.Length; i++)
            {
                Destroy(items[i].gameObject);
            }
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe from events
        if (AuthenticationService.Instance != null)
        {
            AuthenticationService.Instance.SignedIn -= OnSignedIn;
            AuthenticationService.Instance.SignInFailed -= OnSignInFailed;
        }
    }

    private void OnSignedIn()
    {
        //donothing
    }

   
}