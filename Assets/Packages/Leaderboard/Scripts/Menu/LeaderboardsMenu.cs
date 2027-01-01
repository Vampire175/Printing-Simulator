using Newtonsoft.Json;
using System;
using System.IO;
using System.Threading.Tasks;
using TMPro;
using Unity.Services.Authentication;

using Unity.Services.Leaderboards;
using Unity.Services.Leaderboards.Exceptions;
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

    [SerializeField] private Button findMeButton = null;

    private bool isLoading = false;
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
        findMeButton.onClick.AddListener(FindMe);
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

        _ = LoadPlayers(1);
        addScoreButton.interactable = true;


    }





    private void OnSignInFailed(Exception exception)
    {

        if (exception.Message == "username already exists")
        {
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



    private async void FindMe()
    {
        if (isLoading) return;
        findMeButton.interactable = false;

        try
        {
            // Rank starts at 0, so ranks 0-9 are on page 1 when playersPerPage is 10
            var myEntry = await LeaderboardsService.Instance.GetPlayerScoreAsync("PrintingSimulator");
            int myPage = myEntry.Rank / playersPerPage + 1;

            RectTransform myRow = await LoadPlayers(myPage);
            if (myRow != null)
            {
                ScrollTo(myRow);
            }
        }
        catch (LeaderboardsException exception) when (exception.Reason == LeaderboardsExceptionReason.EntryNotFound)
        {
            MenuManager.ShowError(ErrorMenu.Action.None, "You are not on the leaderboard yet.", "OK");
        }
        catch (Exception exception)
        {
            Debug.LogError($"Failed to find player: {exception.Message}");
            MenuManager.ShowError(ErrorMenu.Action.None, "Could not find your entry. Please try again.", "OK");
        }
        finally
        {
            if (findMeButton != null) findMeButton.interactable = true;
        }
    }

    // Loads a page and returns the signed-in player's row, or null if it is not on that page
    private async Task<RectTransform> LoadPlayers(int page)
    {
        if (isLoading) return null;
        isLoading = true;

        nextButton.interactable = false;
        prevButton.interactable = false;
        RectTransform myRow = null;

        try
        {
            GetScoresOptions options = new GetScoresOptions
            {
                Offset = (page - 1) * playersPerPage,
                Limit = playersPerPage
            };

            var scores = await LeaderboardsService.Instance.GetScoresAsync("PrintingSimulator", options);
            ClearPlayersList();
            string myId = AuthenticationService.Instance.PlayerId;

            foreach (var entry in scores.Results)
            {
                bool isMe = entry.PlayerId == myId;
                LeaderboardsPlayerItem item = Instantiate(isMe ? useritem : playerItemPrefab, playersContainer);
                item.Initialize(entry);

                if (isMe)
                {
                    myRow = (RectTransform)item.transform;
                }
            }

            totalPages = Mathf.CeilToInt((float)scores.Total / (float)scores.Limit);
            currentPage = page;
        }
        catch (Exception exception)
        {
            Debug.LogError($"Failed to load players: {exception.Message}");
        }
        finally
        {
            isLoading = false;
        }

        pageText.text = $"{currentPage}/{totalPages}";
        nextButton.interactable = currentPage < totalPages && totalPages > 1;
        prevButton.interactable = currentPage > 1 && totalPages > 1;
        return myRow;
    }

    private void ScrollTo(RectTransform row)
    {
        ScrollRect scroll = playersContainer.GetComponentInParent<ScrollRect>();
        if (scroll == null) return;

        LayoutRebuilder.ForceRebuildLayoutImmediate(playersContainer);

        RectTransform viewport = scroll.viewport != null ? scroll.viewport : (RectTransform)scroll.transform;
        float hidden = playersContainer.rect.height - viewport.rect.height;

        scroll.StopMovement();
        if (hidden <= 0f) return; // everything is already visible

        float rowY = playersContainer.InverseTransformPoint(row.TransformPoint(row.rect.center)).y;
        float fromTop = playersContainer.rect.yMax - rowY;
        float offset = fromTop - viewport.rect.height / 2f; // center the row
        scroll.verticalNormalizedPosition = 1f - Mathf.Clamp01(offset / hidden);
    }

    private void NextPage()
    {
        _ = LoadPlayers(currentPage + 1 > totalPages ? 1 : currentPage + 1);
    }

    private void PrevPage()
    {
        _ = LoadPlayers(currentPage - 1 <= 0 ? totalPages : currentPage - 1);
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
                items[i].gameObject.SetActive(false); // Destroy is delayed, so hide it from the layout now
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