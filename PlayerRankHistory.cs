using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerRankHistory : MonoBehaviour
{
    public static PlayerRankHistory Instance;

    [Serializable]
    public class GameSession
    {
        public string Mode;
        public int Stars;
        public int Correct;
        public int Mistakes;
        public string Rank;
        public DateTime Timestamp;
    }

    [Serializable]
    public class PlayerStats
    {
        public string PlayerName;
        public string PlayerID;
        public List<GameSession> Sessions = new List<GameSession>();
    }

    public PlayerStats CurrentPlayerStats { get; private set; }

    // Declare events for when player changes and rank logs
    public event Action OnPlayerChanged;
    public event Action<string, bool> OnRankLogged;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            //DontDestroyOnLoad(gameObject);

            GameMan.OnPlayerChanged += OnPlayerChangedHandler;
            GameMan.OnRankLogged += OnRankLoggedHandler;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnPlayerChangedHandler()
    {
        var gm = GameMan.Instance;

        CurrentPlayerStats = new PlayerStats
        {
            PlayerName = gm.PlayerName,
            PlayerID = gm.PlayerID,
            Sessions = new List<GameSession>()
        };

        Debug.Log($"[PlayerRankHistory] New player set: {gm.PlayerName} ({gm.PlayerID}). Cleared previous session data.");

        OnPlayerChanged?.Invoke();
    }

    private void OnRankLoggedHandler(string rank, bool isHard)
    {
        var gm = GameMan.Instance;

        if (CurrentPlayerStats == null || CurrentPlayerStats.PlayerID != gm.PlayerID)
        {
            Debug.LogWarning("[PlayerRankHistory] No valid current player to log session.");
            return;
        }

        var session = new GameSession
        {
            Mode = isHard ? "Hard" : "Easy",
            Stars = isHard ? gm.HardStars : gm.EasyStars,
            Correct = CountTrue(gm.loggedBoolList),
            Mistakes = CountFalse(gm.loggedBoolList),
            Rank = rank,
            Timestamp = DateTime.Now
        };

        CurrentPlayerStats.Sessions.Add(session);

        Debug.Log($"[PlayerRankHistory] Logged session for {CurrentPlayerStats.PlayerName}: {session.Mode}, Rank {session.Rank}, ✅ {session.Correct}, ❌ {session.Mistakes}");

        OnRankLogged?.Invoke(rank, isHard);
    }

    public List<GameSession> GetCurrentPlayerSessions()
    {
        return CurrentPlayerStats?.Sessions ?? new List<GameSession>();
    }

    private int CountTrue(List<bool> list)
    {
        int count = 0;
        foreach (var b in list) if (b) count++;
        return count;
    }

    private int CountFalse(List<bool> list)
    {
        int count = 0;
        foreach (var b in list) if (!b) count++;
        return count;
    }

    void OnDestroy()
    {
        GameMan.OnPlayerChanged -= OnPlayerChangedHandler;
        GameMan.OnRankLogged -= OnRankLoggedHandler;
    }
}
