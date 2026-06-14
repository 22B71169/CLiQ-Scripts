using System.Collections.Generic;
using UnityEngine;
using TMPro;
using naichilab;
using DG.Tweening;
public class RankDisplayManager : MonoBehaviour
{
    [Header("Result Menu Elements")]
    public GameObject resultPrefab;  
    public Transform rankParent;     

    private List<GameObject> spawnedResultPrefabs = new List<GameObject>();
    private List<GameObject> spawnedStatusMessages = new List<GameObject>();

    private TextMeshProUGUI noPlayerTextComponent;    
    private TextMeshProUGUI noGamePlayedTextComponent;
    private int noplayerRowIndex = 69;
    private int nogameRowIndex = 72;
    private int easyRowIndex = 45;
    private int hardRowIndex = 46;

    void Start()
    {
        if (PlayerRankHistory.Instance == null)
        {
            Debug.LogError("PlayerRankHistory instance not found!");
            return;
        }

        PlayerRankHistory.Instance.OnPlayerChanged += OnPlayerChanged;
        PlayerRankHistory.Instance.OnRankLogged += OnRankLogged;

        LanguageManagerGoogle.LanguageChanged += OnLanguageChanged;

        RefreshDisplay();
    }

    private void OnDestroy()
    {
        if (PlayerRankHistory.Instance != null)
        {
            PlayerRankHistory.Instance.OnPlayerChanged -= OnPlayerChanged;
            PlayerRankHistory.Instance.OnRankLogged -= OnRankLogged;
        }

        LanguageManagerGoogle.LanguageChanged -= OnLanguageChanged;
    }

    private void OnPlayerChanged()
    {
        ClearResultPrefabs();
        RefreshDisplay();
    }

    private void OnRankLogged(string rank, bool isHard)
    {
        var sessions = PlayerRankHistory.Instance.GetCurrentPlayerSessions();
        var latestSession = sessions.Count > 0 ? sessions[sessions.Count - 1] : null;

        if (latestSession != null)
        {
            ClearStatusMessages();
            SpawnResultPrefab(latestSession);
        }
    }

    private void RefreshDisplay()
    {
        ClearResultPrefabs();
        ClearStatusMessages();

        var stats = PlayerRankHistory.Instance.CurrentPlayerStats;

        if (stats == null)
        {
            SpawnNoPlayerMessage();
            return;
        }

        if (stats.Sessions.Count == 0)
        {
            SpawnNoGamePlayedMessage();
            return;
        }

        foreach (var session in stats.Sessions)
        {
            SpawnResultPrefab(session);
        }

        //when all the prefabs have been spawned, all the fonts will be updated here
        UpdateAllFontsAndTexts();
    }

    private void SpawnNoPlayerMessage()
    {
        ClearStatusMessages();

        var go = new GameObject("NoPlayerText");
        go.transform.SetParent(rankParent, false);

        noPlayerTextComponent = go.AddComponent<TextMeshProUGUI>();
        noPlayerTextComponent.font = LanguageManagerGoogle.Instance.GetFontForCurrentLanguage(false);

        noPlayerTextComponent.text = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(noplayerRowIndex);

        noPlayerTextComponent.fontSize = 35;
        noPlayerTextComponent.alignment = TMPro.TextAlignmentOptions.Center;

        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 0);
        rect.anchorMax = new Vector2(1, 1);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        spawnedStatusMessages.Add(go);
    }

    private void SpawnNoGamePlayedMessage()
    {
        ClearStatusMessages();

        var go = new GameObject("NoGamePlayedText");
        go.transform.SetParent(rankParent, false);

        noGamePlayedTextComponent = go.AddComponent<TextMeshProUGUI>();
        noGamePlayedTextComponent.font = LanguageManagerGoogle.Instance.GetFontForCurrentLanguage(false);

        noGamePlayedTextComponent.text = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(nogameRowIndex);

        noGamePlayedTextComponent.fontSize = 35;
        noGamePlayedTextComponent.alignment = TMPro.TextAlignmentOptions.Center;

        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 0);
        rect.anchorMax = new Vector2(1, 1);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        spawnedStatusMessages.Add(go);
    }

    private void ClearResultPrefabs()
    {
        foreach (var go in spawnedResultPrefabs)
        {
            Destroy(go);
        }
        spawnedResultPrefabs.Clear();
    }

    private void ClearStatusMessages()
    {
        foreach (var go in spawnedStatusMessages)
        {
            Destroy(go);
        }
        spawnedStatusMessages.Clear();

        noPlayerTextComponent = null;
        noGamePlayedTextComponent = null;
    }

    private void SpawnResultPrefab(PlayerRankHistory.GameSession session)
    {
        var go = Instantiate(resultPrefab, rankParent);
        spawnedResultPrefabs.Add(go);

        // store mode for localization update
        var sessionHolder = go.GetComponent<SessionHolder>();
        if (sessionHolder == null)
            sessionHolder = go.AddComponent<SessionHolder>();
        sessionHolder.Mode = session.Mode;

        // find the text components
        var modeText = go.transform.Find("ModeText")?.GetComponent<TextMeshProUGUI>();
        var starsText = go.transform.Find("StarsText")?.GetComponent<TextMeshProUGUI>();
        var correctText = go.transform.Find("CorrectText")?.GetComponent<TextMeshProUGUI>();
        var mistakesText = go.transform.Find("MistakesText")?.GetComponent<TextMeshProUGUI>();
        var rankText = go.transform.Find("RankText")?.GetComponent<TextMeshProUGUI>();

        // assign localized mode
        if (modeText != null)
        {
            string modeLower = session.Mode.ToLowerInvariant();
            if (modeLower == "easy")
            {
                modeText.text = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(easyRowIndex);
            }
            else if (modeLower == "hard")
            {
                modeText.text = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(hardRowIndex);
            }
            else
            {
                modeText.text = session.Mode;
            }
        }

        if (starsText != null) starsText.text = $"{session.Stars}";
        if (correctText != null) correctText.text = $"{session.Correct}";
        if (mistakesText != null) mistakesText.text = $"{session.Mistakes}";
        if (rankText != null) rankText.text = $"{session.Rank}";

        // set font for all texts
        var currentFont = LanguageManagerGoogle.Instance.GetFontForCurrentLanguage(false);
        foreach (var text in go.GetComponentsInChildren<TextMeshProUGUI>())
        {
            text.font = currentFont;
        }

        // apply color and animation to rankText
        if (rankText != null)
        {
            string rank = session.Rank.Trim().ToUpperInvariant();

            // choose color based on rank
            Color rankColor = Color.white;
            switch (rank)
            {
                case "S": rankColor = Color.yellow; break;
                case "A": rankColor = Color.red; break;
                case "B": rankColor = Color.green; break;
                case "C": rankColor = Color.green; break;
                default: rankColor = Color.gray; break;
            }
            rankText.color = rankColor;

            // Animate the rank text like in ResultAnim
            rankText.alpha = 0f;
            rankText.transform.localScale = Vector3.one * 0.5f;

            // Sequence: fade in, pop scale, and then start looping spin
            Sequence animSeq = DOTween.Sequence()
                .Append(rankText.DOFade(1f, 0.5f))
                .Join(rankText.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack))
                .AppendInterval(0.2f)
                .AppendCallback(() =>
                {
                    // loop spin animation
                    rankText.transform
                        .DORotate(new Vector3(0, 360, 0), 3f, RotateMode.FastBeyond360)
                        .SetLoops(-1, LoopType.Restart)
                        .SetEase(Ease.Linear);
                });
        }

        // warnings if any are missing
        if (modeText == null) Debug.LogWarning("ModeText TMP component not found in prefab.");
        if (starsText == null) Debug.LogWarning("StarsText TMP component not found in prefab.");
        if (correctText == null) Debug.LogWarning("CorrectText TMP component not found in prefab.");
        if (mistakesText == null) Debug.LogWarning("MistakesText TMP component not found in prefab.");
        if (rankText == null) Debug.LogWarning("RankText TMP component not found in prefab.");
    }

    private void OnLanguageChanged()
    {
        UpdateAllFontsAndTexts();
    }

    private void UpdateAllFontsAndTexts()
    {
        var font = LanguageManagerGoogle.Instance.GetFontForCurrentLanguage(false);

        foreach (var go in spawnedResultPrefabs)
        {
            var texts = go.GetComponentsInChildren<TextMeshProUGUI>();
            foreach (var text in texts)
            {
                text.font = font;
            }

            var modeText = go.transform.Find("ModeText")?.GetComponent<TextMeshProUGUI>();
            var sessionHolder = go.GetComponent<SessionHolder>();
            if (modeText != null && sessionHolder != null)
            {
                string modeLower = sessionHolder.Mode.ToLowerInvariant();
                if (modeLower == "easy")
                {
                    modeText.text = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(easyRowIndex);
                }
                else if (modeLower == "hard")
                {
                    modeText.text = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(hardRowIndex);
                }
                else
                {
                    modeText.text = sessionHolder.Mode;
                }
            }
        }

        foreach (var go in spawnedStatusMessages)
        {
            var text = go.GetComponent<TextMeshProUGUI>();
            if (text != null)
            {
                text.font = font;
            }
        }

        if (noPlayerTextComponent != null)
        {
            noPlayerTextComponent.font = font;
            noPlayerTextComponent.text = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(noplayerRowIndex);
        }

        if (noGamePlayedTextComponent != null)
        {
            noGamePlayedTextComponent.font = font;
            noGamePlayedTextComponent.text = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(nogameRowIndex);
        }
    }
}

public class SessionHolder : MonoBehaviour
{
    public string Mode;
}
