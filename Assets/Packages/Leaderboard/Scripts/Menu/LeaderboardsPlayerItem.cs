using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Unity.Services.Authentication;
using TMPro;
using Unity.Services.Leaderboards.Models;
using UnityEngine.UI;
using VampireStudios.Systems.SaveAndReadFiles;
using VampireStudios.Systems.Data;

public class LeaderboardsPlayerItem : MonoBehaviour
{

    [SerializeField] public TextMeshProUGUI rankText = null;
    [SerializeField] public TextMeshProUGUI nameText = null;
    [SerializeField] public TextMeshProUGUI scoreText = null;
    [SerializeField] private Button selectButton = null;

    private LeaderboardEntry player = null;

    private void Start()
    {
        selectButton.onClick.AddListener(Clicked);
    }


    public void Initialize(LeaderboardEntry player)
    {
        this.player = player;
        rankText.text = (player.Rank + 1).ToString();
        nameText.text = player.PlayerName.Split('#')[0];
        scoreText.text = player.Score.ToString();

        // For the signed-in player, show the latest local score if it is saved
        if (player.PlayerId == AuthenticationService.Instance.PlayerId
            && int.TryParse(ReadLocal(AllPaths.ratingPath + ".vmbin"), out int rating)
            && int.TryParse(ReadLocal(AllPaths.playerDirectoryPath + "/coins.vmbin"), out int coins))
        {
            scoreText.text = (rating + coins).ToString();
        }
    }

    private string ReadLocal(string path)
    {
        return File.Exists(path) ? ReadFiles.Load(path) : null;
    }

    private void Clicked()
    {

    }

}