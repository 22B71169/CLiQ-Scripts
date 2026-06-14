using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using System.IO;
using TMPro;
using System.Linq;
using UnityEngine.SceneManagement;
using System;

public class NHK_Tweet : MonoBehaviour 
{
    [Header("CSV")]
    public TextAsset csvfile;
    public List<string[]> csvData = new List<string[]>(); // CSVファイルの中身を入れるリスト

    [Header("Managers")]
    public GameManager gameManager;
    public Subtimer subtimer;
    public static List<string> resultData;//リザルト用リスト
    public static List<int> iconNumList;//リザルトアイコン番号リスト
    public static List<bool> RW_boolList;//正誤判定リスト
    private int totalLine;   //CSVの行数
    private int lineNum; //CSVの行番号
    private int columnNum;   //ツイート生成時の列番号
    private int tmpLineNum;
    private GameMan gameMan;
    [HideInInspector]public string activeSceneName;

    [Header("UI")]
    public TextMeshProUGUI thisTweet;
    public TextMeshProUGUI selectedTweet;
    public Sprite[] Tweeter_ImageList;//ランダムでツイートする人の顔が変わるシステム用
    public Image Tweeter_Image;//プログラムでイメージ取得用
    public Image SelectedTweet_Image;
    public TextMeshProUGUI subtitles;
    public GameObject subtitlesback;
    [HideInInspector] public int TweeterNum;//上の配列番号指定用
    public static int totalTweet;//選別したツイート数の総和，確率主にづけよう
    
    public Image Announcer;
    public AnnouncerHappySad announcerData;
    


    public int TweetLanguageColumnIndex { get; private set; } //index for the tweet text
    public int BiasTypeColumnIndex { get; private set; } //index for the bias type
    public int explanationColumnIndex { get; private set; } //index for the explanation text

    private TimersInGame gametimers;
    private LanguageManagerGoogle languagemanagergoogle;
    private Credibility_Gauge credibilityGauge;
    private PersonalitySoundManager personalitySoundManager;

    private List<TweetSet> tweetSets = new List<TweetSet>();

    [System.Serializable]
    public class TweetSet
    {
        public int starRequirement; //amount of stars that have to be selected for this set 
        public int startLine; //first line
        public int endLine; //last line 
        public float requiredCrediblity; //it's the same for all of them, but if you want the player to reach a certain rank for certain sets to win, than you can change this. 
        public int tweetsInSet; // Number of tweets in this set
        public bool randomOrder; //does this need to be randomised
        [System.NonSerialized] public List<int> availableLines;
    }

    void Start()
    {   
        gameMan = GameMan.Instance;
        personalitySoundManager = FindObjectOfType<PersonalitySoundManager>();
        credibilityGauge = FindObjectOfType<Credibility_Gauge>();
        announcerData = Resources.Load<AnnouncerHappySad>("AnnouncerDataList");
        gametimers = FindObjectOfType<TimersInGame>();
        subtitles.text = "";
        subtitlesback.SetActive(false);

        // Initialize tweet sets
        if (!gameMan.Hard) //EASY MODE ------------------------------------------------------------------
        {
            // Easy mode has 20 tweets each
            tweetSets.Add(new TweetSet //star 1
            {
                starRequirement = 1,
                startLine = 0,
                endLine = 19,
                requiredCrediblity = 0.01f,
                tweetsInSet = 20,
                randomOrder = false
            });

            tweetSets.Add(new TweetSet //star 2
            {
                starRequirement = 2,
                startLine = 20,
                endLine = 39,
                requiredCrediblity = 0.01f,
                tweetsInSet = 20,
                randomOrder = false
            });

            tweetSets.Add(new TweetSet //star 3
            {
                starRequirement = 3,
                startLine = 40,
                endLine = 59,
                requiredCrediblity = 0.01f,
                tweetsInSet = 20,
                randomOrder = true
            });
        }
        else //HARD MODE ------------------------------------------------------------------
        {
            tweetSets.Add(new TweetSet //star 1
            {
                starRequirement = 1,
                startLine = 0,
                endLine = 14,
                requiredCrediblity = 0.01f,
                tweetsInSet = 15,
                randomOrder = false
            });

            tweetSets.Add(new TweetSet //star 2
            {
                starRequirement = 2,
                startLine = 15,
                endLine = 29,
                requiredCrediblity = 0.01f,
                tweetsInSet = 15,
                randomOrder = false
            });

            tweetSets.Add(new TweetSet //star 3, set 1, randomly decided which set 
            {
                starRequirement = 3,
                startLine = 30,
                endLine = 44,
                requiredCrediblity = 0.01f,
                tweetsInSet = 15,
                randomOrder = true
            });

            tweetSets.Add(new TweetSet //star 3, set 2, randomly decided which set 
            {
                starRequirement = 3,
                startLine = 45,
                endLine = 59,
                requiredCrediblity = 0.01f,
                tweetsInSet = 15,
                randomOrder = true
            });

        }

        foreach (TweetSet set in tweetSets)
        {
            set.availableLines = new List<int>();
            for (int i = set.startLine; i <= set.endLine; i++)
            {
                set.availableLines.Add(i);
            }

            if (set.randomOrder)
            {
                ShuffleList(set.availableLines);
            }
        }
    	
        languagemanagergoogle = FindObjectOfType<LanguageManagerGoogle>();

        totalTweet = 1;
        totalLine = 0;
        activeSceneName = SceneManager.GetActiveScene().name;

        int rowIndex = 9;
        string localizedText = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(rowIndex);
        selectedTweet.text = localizedText;

        if (csvfile == null)
        {
            Debug.LogError("CSV file is not assigned.");
            return;
        }
        
        StringReader reader = new StringReader(csvfile.text);
        while (reader.Peek() != -1)
        {
            string line = reader.ReadLine();
            csvData.Add(line.Split('|'));
            totalLine++;
        }
        
        resultData = new List<string>();
        iconNumList = new List<int>();
        RW_boolList = new List<bool>();

        ProcessTweetData(lineNum);
        Set_TweeterImage();
        Set_FirstTweet(SoundManager.gameloop);
        
        tmpLineNum = lineNum;
    }

    //if 3 stars are selected the list needs to be randomised, which is done here
    private void ShuffleList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            T temp = list[i];
            int randomIndex = UnityEngine.Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    private void UpdateFont()
    {
        if (languagemanagergoogle == null) languagemanagergoogle = FindObjectOfType<LanguageManagerGoogle>();
        thisTweet.font = languagemanagergoogle.GetFontForCurrentLanguage(false);
        selectedTweet.font = languagemanagergoogle.GetFontForCurrentLanguage(false);
        subtitles.font = languagemanagergoogle.GetFontForCurrentLanguage(true);
    }

    private void OnDestroy() {
        LanguageManagerGoogle.LanguageChanged -= UpdateFont;
    }

    void Update()
    {
        LanguageManagerGoogle.LanguageChanged += UpdateFont;
        UpdateFont();

        if (gametimers.TooLeaveTimer == 0 && gameManager.damageFlag == true)
        {
            //NynkeGraph();
        }
    }

    public void Circle_clicked()
    {
        SelectedTweet_Image.sprite = Tweeter_ImageList[TweeterNum];
        selectedTweet.text = thisTweet.text;
        gametimers.TooLeaveTimer = 0;
        string biasFlag = csvData[lineNum][7].Trim().ToLower();

        Debug.Log($"Circle clicked, biasFlag = '{biasFlag}' at line {lineNum}");
        if (biasFlag == "bias" || biasFlag == "mis")
        {
            HandleFalseAction();
        }
        else if (biasFlag == "no")
        {
            HandleCorrectAction();
        } 
        else 
        { 
            Debug.LogWarning("Unexpected biasFlag value: " + biasFlag); 
        }
    
    }

    public void Cross_clicked()
    {
        gametimers.TooLeaveTimer = 0;
        string biasFlag = csvData[lineNum][7].Trim().ToLower();
        Debug.Log($"Cross clicked, biasFlag = '{biasFlag}' at line {lineNum}");

        if (biasFlag == "no")
        {
            HandleFalseAction();
        }
        else if (biasFlag == "bias" || biasFlag == "mis")
        {
            HandleCorrectAction();
        } 
        else 
        { 
            Debug.LogWarning("Unexpected biasFlag value: " + biasFlag); 
        }
    }

    public void HandleFalseAction()
    {
        Debug.Log("False");
        gameManager.damageFlag = true;
        ChangeText(totalTweet);
        totalTweet++;
        Set_TweeterImage();
        RW_boolList.Add(false);
        Announcer.sprite = announcerData.announcerSprites[1];
    }

    public void HandleCorrectAction()
    {
        Debug.Log("Correct");
        if (credibilityGauge.tweet.activeSceneName == "GameNHK")
        {
            float SENum = UnityEngine.Random.Range(0.0f, 1.0f);
            if (SENum <= 0.333f)
            {
                SoundManager.Instance.PlaySE(SESoundData.SE.NHK_Correct1);
                int rowIndex = 15;
                string sub1 = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(rowIndex);
                subtitles.text = sub1;
                subtitlesback.SetActive(true);
                StartCoroutine(ClearTextAfterDelay(2f));
            }
            else if (SENum <= 0.666f)
            {
                SoundManager.Instance.PlaySE(SESoundData.SE.NHK_Correct2);
                int rowIndex = 16;
                string sub2 = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(rowIndex);
                subtitles.text = sub2;
                subtitlesback.SetActive(true);
                StartCoroutine(ClearTextAfterDelay(4f));
            }
            else
            {
                SoundManager.Instance.PlaySE(SESoundData.SE.NHK_Correct3);
                int rowIndex = 17;
                string sub3 = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(rowIndex);
                subtitles.text = sub3;
                subtitlesback.SetActive(true);
                StartCoroutine(ClearTextAfterDelay(2f));
            }

            SoundManager.Instance.PlaySE(SESoundData.SE.Correct);
            Announcer.sprite = announcerData.announcerSprites[0];
            ChangeText(totalTweet);
            totalTweet++;
            Set_TweeterImage();
            RW_boolList.Add(true);
        }
        else
        {
            float SENum2 = UnityEngine.Random.Range(0.0f, 1.0f);
            if (SENum2 <= 0.333f)
            {
                personalitySoundManager.PlayPersonalitySE(true, 1);
                int rowIndex = personalitySoundManager.GetSubtitleRowIndex(true, 1);
                if (rowIndex >= 0)
                {
                    string sub1 = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(rowIndex);
                    subtitles.text = sub1;
                    subtitlesback.SetActive(true);
                    StartCoroutine(ClearTextAfterDelay(3f));
                }
                else
                {
                    Debug.LogWarning("Subtitle row index was invalid.");
                }
            }
            else if (SENum2 <= 0.666f)
            {
                personalitySoundManager.PlayPersonalitySE(true, 2);
                int rowIndex = personalitySoundManager.GetSubtitleRowIndex(true, 2);
                if (rowIndex >= 0)
                {
                    string sub2 = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(rowIndex);
                    subtitles.text = sub2;
                    subtitlesback.SetActive(true);
                    StartCoroutine(ClearTextAfterDelay(3f));
                }
                else
                {
                    Debug.LogWarning("Subtitle row index was invalid.");
                }
            }
            else
            {
                personalitySoundManager.PlayPersonalitySE(true, 3);
                int rowIndex = personalitySoundManager.GetSubtitleRowIndex(true, 3);
                if (rowIndex >= 0)
                {
                    string sub3 = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(rowIndex);
                    subtitles.text = sub3;
                    subtitlesback.SetActive(true);
                    StartCoroutine(ClearTextAfterDelay(3f));
                }
                else
                {
                    Debug.LogWarning("Subtitle row index was invalid.");
                }
            }

            SoundManager.Instance.PlaySE(SESoundData.SE.Correct);
            Announcer.sprite = announcerData.announcerSprites[0];
            ChangeText(totalTweet);
            totalTweet++;
            Set_TweeterImage();
            RW_boolList.Add(true);
        }
    }

    public void ChangeText(int totalTweet)
    {
        subtimer.seconds = gametimers.TooLeaveLimit;
        UnityEngine.Random.InitState(DateTime.Now.Millisecond);

        TweetSet currentSet = GetCurrentSet();

        // Check if we've completed the required number of tweets for this set
        if (totalTweet > currentSet.tweetsInSet)
        {
            CheckSetCompletion(currentSet);
            return;
        }

        bool isLooping = SoundManager.gameloop >= 0 && SoundManager.gameloop <= 2;
        bool tweetAvailable = totalTweet < currentSet.tweetsInSet; // Now uses the set-specific count

        if (isLooping && !tweetAvailable)
        {
            GameManager.ClearFlag = true;
            return;
        }

        if (currentSet.randomOrder)
        {
            if (currentSet.availableLines.Count > 0)
            {
                lineNum = currentSet.availableLines[0];
                currentSet.availableLines.RemoveAt(0);
            }
            else
            {
                for (int i = currentSet.startLine; i <= currentSet.endLine; i++)
                {
                    currentSet.availableLines.Add(i);
                }
                ShuffleList(currentSet.availableLines);
                lineNum = currentSet.availableLines[0];
                currentSet.availableLines.RemoveAt(0);
            }
        }
        else
        {
            //int newLineNum;
                if (isLooping && tweetAvailable)
                {
                    lineNum++;
                    if (lineNum > currentSet.endLine)
                    {
                        lineNum = currentSet.startLine;
                    }
                }
                else
                {
                    lineNum = UnityEngine.Random.Range(currentSet.startLine, currentSet.endLine + 1);
                }

                //newLineNum = lineNum;
                //while (newLineNum == tmpLineNum);
        }

            //tmpLineNum = newLineNum;
            thisTweet.text = csvData[lineNum][TweetLanguageColumnIndex];

            int rowIndex = 59;
            string none_a = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(rowIndex);

            string biasText = csvData[lineNum][BiasTypeColumnIndex];
            if (string.IsNullOrWhiteSpace(biasText))
            {
                biasText = none_a;
            }

            resultData.Add(csvData[lineNum][TweetLanguageColumnIndex]);
            resultData.Add(biasText);
            resultData.Add(csvData[lineNum][explanationColumnIndex]);
            tmpLineNum = lineNum;
        }
    

    private TweetSet GetCurrentSet()
    {
        int stars = gameMan.Hard ? gameMan.HardStars : gameMan.EasyStars;
        
        // Get all sets that match the current star requirement
        List<TweetSet> matchingSets = tweetSets.Where(set => set.starRequirement == stars).ToList();
        
        // If there's only one matching set, return it
        if (matchingSets.Count == 1)
        {
            return matchingSets[0];
        }
        // If there are multiple matching sets, like for example in hard mode with the 3 stars, return either one of them 
        else if (matchingSets.Count > 1)
        {
            Debug.Log("Choose a random set");
            int randomIndex = UnityEngine.Random.Range(0, matchingSets.Count);
            return matchingSets[randomIndex];
        }
        
        // Fallback to first set in case something goes wrong 
        return tweetSets[0];
    }

    private void CheckSetCompletion(TweetSet currentSet)
    {
        if (Credibility_Gauge.currentRate >= currentSet.requiredCrediblity)
        {
            GameManager.ClearFlag = true;
            Debug.Log("Completed the set successfully!");
            
        }
        else
        {
            GameManager.ClearFlag = false;
            Debug.Log("Failed to meet credibility requirement for this set.");
        }
    }

    public void Set_TweeterImage()
    {
        TweeterNum = UnityEngine.Random.Range(0, Tweeter_ImageList.Length);
        Tweeter_Image.sprite = Tweeter_ImageList[TweeterNum];
        iconNumList.Add(TweeterNum);
    }

    public void Set_FirstTweet(int gameloop)
    {
        TweetSet currentSet = GetCurrentSet();

        if (currentSet.randomOrder)
        {
            if (currentSet.randomOrder)
            {
                if (currentSet.availableLines.Count > 0)
                {
                    lineNum = currentSet.availableLines[0];
                    currentSet.availableLines.RemoveAt(0);
                }
            }
            else
            {
                lineNum = currentSet.startLine;
            }
        }
        else
        {
            lineNum = currentSet.startLine;
        }

        thisTweet.text = csvData[lineNum][TweetLanguageColumnIndex];

        string biasTextB = csvData[lineNum][BiasTypeColumnIndex];
        int rowIndex_b = 59;
        string none_b = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(rowIndex_b);

        if (string.IsNullOrWhiteSpace(biasTextB))
        {
            biasTextB = none_b;
        }

        resultData.Add(csvData[lineNum][TweetLanguageColumnIndex]);
        resultData.Add(biasTextB);
        resultData.Add(csvData[lineNum][explanationColumnIndex]);
    }

    private IEnumerator ClearTextAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        subtitlesback.SetActive(false); 
        subtitles.text = "";
    }

    public void ProcessTweetData(int lineNum)
    {
        LanguageManagerGoogle.SupportedLanguage selectedLanguage = LanguageManagerGoogle.Instance.currentLanguage;
        List<string> resultData = GetLocalizedTweetData(lineNum, selectedLanguage);
        Debug.Log("Localized Data: " + string.Join("|", resultData));
    }

    private List<string> GetLocalizedTweetData(int lineNum, LanguageManagerGoogle.SupportedLanguage selectedLanguage)
    {
        List<string> resultData = new List<string>();

        Dictionary<LanguageManagerGoogle.SupportedLanguage, int> tweetLanguageColumnMap = new Dictionary<LanguageManagerGoogle.SupportedLanguage, int>
        {
            { LanguageManagerGoogle.SupportedLanguage.Japanese, 0 },
            { LanguageManagerGoogle.SupportedLanguage.Korean, 1 },
            { LanguageManagerGoogle.SupportedLanguage.SimplifiedChinese, 2 },
            { LanguageManagerGoogle.SupportedLanguage.English, 3 },
            { LanguageManagerGoogle.SupportedLanguage.Dutch, 4 },
            { LanguageManagerGoogle.SupportedLanguage.French, 5 },
            { LanguageManagerGoogle.SupportedLanguage.German, 6 }
        };

        if (tweetLanguageColumnMap.TryGetValue(selectedLanguage, out int tweettextindex))
        {
            TweetLanguageColumnIndex = tweettextindex;
        }

        Dictionary<LanguageManagerGoogle.SupportedLanguage, int> biasTypeColumnMap = new Dictionary<LanguageManagerGoogle.SupportedLanguage, int>
        {
            { LanguageManagerGoogle.SupportedLanguage.Japanese, 8 },
            { LanguageManagerGoogle.SupportedLanguage.Korean, 9 },
            { LanguageManagerGoogle.SupportedLanguage.SimplifiedChinese, 10 },
            { LanguageManagerGoogle.SupportedLanguage.English, 11 },
            { LanguageManagerGoogle.SupportedLanguage.Dutch, 12 },
            { LanguageManagerGoogle.SupportedLanguage.French, 13 },
            { LanguageManagerGoogle.SupportedLanguage.German, 14 }
        };

        if (biasTypeColumnMap.TryGetValue(selectedLanguage, out int biastypeindex))
        {
            BiasTypeColumnIndex = biastypeindex;
        }

        Dictionary<LanguageManagerGoogle.SupportedLanguage, int> explanationColumnMap = new Dictionary<LanguageManagerGoogle.SupportedLanguage, int>
        {
            { LanguageManagerGoogle.SupportedLanguage.Japanese, 15 },
            { LanguageManagerGoogle.SupportedLanguage.Korean, 16 },
            { LanguageManagerGoogle.SupportedLanguage.SimplifiedChinese, 17 },
            { LanguageManagerGoogle.SupportedLanguage.English, 18 },
            { LanguageManagerGoogle.SupportedLanguage.Dutch, 19 },
            { LanguageManagerGoogle.SupportedLanguage.French, 20 },
            { LanguageManagerGoogle.SupportedLanguage.German, 21 }
        };

        if (explanationColumnMap.TryGetValue(selectedLanguage, out int explanationindex))
        {
            explanationColumnIndex = explanationindex;
        }

        return resultData;
    }
}