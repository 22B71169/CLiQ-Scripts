using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameMan : MonoBehaviour
{
    public static GameMan Instance;

    public bool Tutorial = true;
    public bool SkipToGame = false;
    public bool Hard = false;
    public float GaugeRate = 0f;
    public int EasyStars = 0;
    public int HardStars = 0;

    public bool EverWonEasy = false;
    public bool EverWonHard = false;

    public bool wasInEasyGame = false;
    public bool wasInHardGame = false;

    // Counters
    private int playCount = 0;
    private int easyWins = 0;
    private int hardWins = 0;
    private int easyLosses = 0;
    private int hardLosses = 0;

    private bool tutorialLastState = true;
    private bool skipToGameLastState = false;
    private bool hardLastState = false;

    public string PlayerName { get; private set; } = "";
    public string PlayerID = "";

    public List<string> loggedResultData = new List<string>();
    public List<bool> loggedBoolList = new List<bool>();

    private string logFilePath;

    public string CurrentRank { get; private set; } = "N/A";
    public static event System.Action<string, bool> OnRankLogged;

    public static event System.Action OnPlayerChanged;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;

            logFilePath = Path.Combine(Application.persistentDataPath, "GameManLog.txt");
            Debug.Log("Log file path: " + logFilePath);

            tutorialLastState = Tutorial;
            skipToGameLastState = SkipToGame;
            hardLastState = Hard;

            LogHeader("Constant Check");
            LogConstantStates(); 
            LogHeader("Gameplay Check");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LogResultData(List<string> data, List<bool> boolList)
    {
        loggedResultData.Clear();
        loggedResultData.AddRange(data);

        loggedBoolList.Clear();
        loggedBoolList.AddRange(boolList);

        Debug.Log("Result data and bool list logged. Count: " + loggedResultData.Count);
    }

    void Update()
    {
        //Debug.Log(CurrentRank);
        CheckConstantBools();
    }

    private void CheckConstantBools()
    {
        if (tutorialLastState != Tutorial)
        {
            tutorialLastState = Tutorial;
            LogConstant($"Tutorial changed to {Tutorial}");
        }

        if (skipToGameLastState != SkipToGame)
        {
            skipToGameLastState = SkipToGame;
            LogConstant($"SkipToGame changed to {SkipToGame}");
        }

        if (hardLastState != Hard)
        {
            hardLastState = Hard;
            string mode = Hard ? "Hard" : "Easy";
            LogConstant($"Mode switched to {mode}");
        }
    }

    public void SetPlayer(string name)
    {
        PlayerName = name;
        PlayerID = GeneratePlayerID(name);
        ResetState();
        
        OnPlayerChanged?.Invoke(); 

        try
        {
            using (StreamWriter writer = new StreamWriter(logFilePath, true))
            {
                writer.WriteLine();
                writer.WriteLine($"Player {PlayerName} (ID: {PlayerID})");
                writer.WriteLine(new string('-', 30));
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Failed to write player header to log: " + e.Message);
        }

        LogGameplay($"SetPlayer: Name={PlayerName}, ID={PlayerID} - State reset");
    }

    private string GeneratePlayerID(string name)
    {
        return name.GetHashCode().ToString("X");
    }

    private void ResetState()
    {
        Tutorial = true;
        SkipToGame = false;
        Hard = false;
        GaugeRate = 0f;
        EasyStars = 0;
        HardStars = 0;

        EverWonEasy = false;
        EverWonHard = false;

        wasInEasyGame = false;
        wasInHardGame = false;

        playCount = 0;
        easyWins = 0;
        hardWins = 0;
        easyLosses = 0;
        hardLosses = 0;

        loggedResultData.Clear();
        loggedBoolList.Clear();
    }

    public void IncrementPlayCount()
    {
        playCount++;
        LogGameplay($"PlayCount incremented: {playCount}");
    }

    public void IncrementEasyWins()
    {
        easyWins++;
        LogGameplay($"EasyWins incremented: {easyWins}");
    }

    public void IncrementHardWins()
    {
        hardWins++;
        LogGameplay($"HardWins incremented: {hardWins}");
    }

    public void IncrementEasyLosses()
    {
        easyLosses++;
        LogGameplay($"EasyLosses incremented: {easyLosses}");
    }

    public void IncrementHardLosses()
    {
        hardLosses++;
        LogGameplay($"HardLosses incremented: {hardLosses}");
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        string sceneName = scene.name;

        if (sceneName == "8_Game_TokyoGameShow_Easy")
        {
            wasInEasyGame = true;
            IncrementPlayCount();
            LogGameplay($"Entered Easy Game");
        }
        else if (sceneName == "8_Game_TokyoGameShow_Hard")
        {
            wasInHardGame = true;
            IncrementPlayCount();
            LogGameplay($"Entered Hard Game");
        }

        if (sceneName == "10a_ClearBoss")
        {
            if (wasInEasyGame)
            {
                EverWonEasy = true;
                IncrementEasyWins();
                wasInEasyGame = false;
                LogGameplay($"Won Easy Game with {EasyStars} stars");
            }

            if (wasInHardGame)
            {
                EverWonHard = true;
                IncrementHardWins();
                wasInHardGame = false;
                LogGameplay($"Won Hard Game with {HardStars} stars");
            }
        }

        if (sceneName == "10b_FailBoss")
        {
            if (wasInEasyGame)
            {
                IncrementEasyLosses();
                wasInEasyGame = false;
                LogGameplay($"Lost Easy Game with {EasyStars} stars");
            }

            if (wasInHardGame)
            {
                IncrementHardLosses();
                wasInHardGame = false;
                LogGameplay($"Lost Hard Game with {HardStars} stars");
            }
        }
    }

    public void LogPersonalityResults(Dictionary<string, float> traits, string highestTrait, bool wasRandomized, List<string> answerList)
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(logFilePath, true)) // Append mode
            {
                writer.WriteLine($"  === Personality Test Result ===");
                writer.WriteLine("  Date: " + DateTime.Now);
                writer.WriteLine($"  Was Randomized: {wasRandomized}");

                if (answerList != null)
                {
                    writer.WriteLine("  Answers: " + string.Join(", ", answerList));
                }

                foreach (var trait in traits)
                {
                    writer.WriteLine($"  {trait.Key}: {trait.Value:F2}");
                }

                writer.WriteLine("  Highest Trait: " + highestTrait);
                writer.WriteLine();
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Failed to write personality results to log: " + e.Message);
        }

        Debug.Log("Results logged to file: " + logFilePath);
    }

    private void LogHeader(string header)
    {
        try
        {
            File.AppendAllText(logFilePath, $"\n=== {header} ===\n");
        }
        catch (Exception e)
        {
            Debug.LogError("Failed to write log header: " + e.Message);
        }
    }

    private void LogConstant(string message)
    {
        Log($"[Constant Check] {message}");
    }

    private void LogGameplay(string message)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        string logMessage = $"  [{timestamp}] [Gameplay Check] {message}";

        try
        {
            File.AppendAllText(logFilePath, logMessage + Environment.NewLine);

            if (message.Contains("Won") || message.Contains("Lost"))
            {
                File.AppendAllText(logFilePath, "=== Game Result ===\n");

                int rwIndex = 0;
                for (int i = 0; i < loggedResultData.Count; i++)
                {
                    if (i % 3 == 0)
                    {
                        if (rwIndex < loggedBoolList.Count)
                        {
                            bool wasCorrect = loggedBoolList[rwIndex];
                            string correctness = wasCorrect ? "✅ Correct choice" : "❌ Incorrect choice";
                            File.AppendAllText(logFilePath, $"  [RW_Bool: {wasCorrect}] - {correctness}\n");
                        }
                        else
                        {
                            File.AppendAllText(logFilePath, $"    🔘 Next Tweet that would be shown:\n");
                        }
                        rwIndex++;
                    }

                    File.AppendAllText(logFilePath, "    " + loggedResultData[i] + "\n");
                }

                File.AppendAllText(logFilePath, "\n");

                //
                // while (rwIndex < loggedBoolList.Count)
                // {
                //     bool wasCorrect = loggedBoolList[rwIndex];
                //     string correctness = wasCorrect ? "✅ Correct choice" : "❌ Incorrect choice";
                //     File.AppendAllText(logFilePath, $"  [RW_Bool: {wasCorrect}] - {correctness}\n");
                //     rwIndex++;
                // }

                File.AppendAllText(logFilePath, "=== End of Game Result ===\n");
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Failed to write log: " + e.Message);
        }
    }

   public void LogGameRank(string rank)
    {
        if (string.IsNullOrEmpty(rank)) return;

        CurrentRank = rank;

        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        string logMessage = $"  [{timestamp}] [Gameplay Check] Rank: {rank}";

        try
        {
            File.AppendAllText(logFilePath, logMessage + Environment.NewLine);

            int correctCount = 0;
            int incorrectCount = 0;

            foreach (bool b in loggedBoolList)
            {
                if (b) correctCount++;
                else incorrectCount++;
            }

            string mode = Hard ? "Hard" : "Easy";
            string summary = $"  Rank: {rank} | Mode: {mode} | ✅ Correct: {correctCount} | ❌ Incorrect: {incorrectCount}";

            File.AppendAllText(logFilePath, summary + Environment.NewLine);
        }
        catch (Exception e)
        {
            Debug.LogError("Failed to write rank to log: " + e.Message);
        }

        OnRankLogged?.Invoke(rank, Hard);
    }


    private void LogConstantStates()
    {
        LogConstant($"Tutorial initial state: {Tutorial}");
        LogConstant($"SkipToGame initial state: {SkipToGame}");
        LogConstant($"Hard initial state: {(Hard ? "Hard" : "Easy")}");
    }

    private void Log(string message)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        string logMessage = $"  [{timestamp}] {message}";

        try
        {
            File.AppendAllText(logFilePath, logMessage + Environment.NewLine);
        }
        catch (Exception e)
        {
            Debug.LogError("Failed to write log: " + e.Message);
        }
    }
}
