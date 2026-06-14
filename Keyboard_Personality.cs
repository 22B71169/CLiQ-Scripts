using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using System.IO;
using DG.Tweening;

public class Keyboard_Personality : MonoBehaviour
{
    public static Keyboard_Personality Instance { get; private set; }

    private string tmp = "";
    private int currentQuestionIndex = 0;
    public QuestionData questionData;
    private List<string> answers = new List<string>();
    public Button oneButton;
    public Button twoButton;
    public Button threeButton;
    public Button fourButton;
    public Button fiveButton;
    public Button sixButton;
    public Button sevenButton;
    public Button confirmButton;
    public TextMeshProUGUI valueText;
    public TextMeshProUGUI questionText;
    public GameObject NextScene;
    public GameObject buttonsParent;
    private Coroutine calculatingDotsCoroutine;
    public List<GameObject> traitSprites;
    public List<Sprite> CharacterSpriteStoryData = new List<Sprite>();
    public List<StoryData> storyDataList = new List<StoryData>();
    public Button randomResultButton;
    public Slider progressBar;
    public TextMeshProUGUI progressText;
    public TextMeshProUGUI rateText;
    //[SerializeField] private RadarChartCopyController radarChartCopyController;
    

    [System.Serializable]
    public class HappySadSprite
    {
        public Sprite happySprite;
        public Sprite sadSprite;
    }
    public List<HappySadSprite> happysadSprite;
    public AnnouncerHappySad announcerHappySad;

    private string highestTraitInternal;
    public string HighestTrait => highestTraitInternal;
    private Coroutine progressAnimCoroutine;

    [SerializeField]
    private naichilab.RadarChartPolygonUGUI radarChartPolygon;
    public TMP_Text labelPrefab;
    private TMP_Text[] radarLabels;
    private string[] currentTraitNames; 
    public List<Sprite> traitIcons;
    private List<Vector2> customLabelPositions;
    [SerializeField] private GameObject radarChartGameObject;

    private void Awake()
    {
        customLabelPositions = new List<Vector2>
        {
            new Vector2(32,280), // Extraversion - middle top
            new Vector2(428,62), // Agreeableness - upper right
            new Vector2(359,-175), // Conscientiousness - lower right
            new Vector2(-278,-175), // Emotional Stability - lower left
            new Vector2(-352,62) // Openness to Experience - upper left
        };

        var allInstances = FindObjectsOfType<Keyboard_Personality>();
        if (allInstances.Length > 1)
        {
            foreach (var instance in allInstances)
            {
                if (instance != this)
                {
                    Destroy(instance.gameObject);
                }
            }
        }
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "1a_Warning")
        {
            Destroy(Instance.gameObject);
        }
    }

    private void Start()
    {
        if (radarChartGameObject != null)
        {
            radarChartGameObject.SetActive(false);
        } else if (radarChartPolygon == null)
        {
            return;
        }

        randomResultButton.onClick.AddListener(SkipAndShowRandomResult);
        NextScene.SetActive(false);
        if (announcerHappySad == null)
        {
            announcerHappySad = Resources.Load<AnnouncerHappySad>("AnnouncerDataList");
        }
        foreach (var obj in traitSprites)
        {
            if (obj != null) obj.SetActive(false);
        }
        if (questionData == null || questionData.questions.Count == 0)
        {
            Debug.LogError("QuestionData is not assigned");
            return;
        }

        currentTraitNames = GetLocalizedTraitNames();

        if (labelPrefab != null && radarChartPolygon != null)
        {
            int count = 5;
            radarLabels = new TMP_Text[count];
            for (int i = 0; i < count; i++)
            {
                TMP_Text lbl = Instantiate(labelPrefab, radarChartPolygon.transform);
                lbl.text = "";
                lbl.font = LanguageManagerGoogle.Instance.GetFontForCurrentLanguage();
                radarLabels[i] = lbl;

                if (i < traitIcons.Count)
                {
                    Transform child = lbl.transform.Find("ChibiImage"); 
                    if (child != null)
                    {
                        Image img = child.GetComponent<Image>();
                        if (img != null)
                        {
                            img.sprite = traitIcons[i];
                        }
                    }
                }
            }
        }

        oneButton.onClick.AddListener(() => SetValue("1"));
        twoButton.onClick.AddListener(() => SetValue("2"));
        threeButton.onClick.AddListener(() => SetValue("3"));
        fourButton.onClick.AddListener(() => SetValue("4"));
        fiveButton.onClick.AddListener(() => SetValue("5"));
        sixButton.onClick.AddListener(() => SetValue("6"));
        sevenButton.onClick.AddListener(() => SetValue("7"));
        confirmButton.onClick.AddListener(ConfirmAnswer);

        if (progressBar != null)
        {
            progressBar.minValue = 0;
            progressBar.maxValue = questionData.questions.Count;
            progressBar.value = 0;
        }

        ShowQuestion();
        UpdateValueText();
        UpdateProgressUI();
    }

    private void SetValue(string value)
    {
        tmp = value;
        UpdateValueText();
    }

    private void ConfirmAnswer()
    {
        if (string.IsNullOrEmpty(tmp))
        {
            Debug.LogWarning("No selection made!");
            return;
        }
        answers.Add(tmp);
        tmp = "";
        currentQuestionIndex++;
        if (currentQuestionIndex < questionData.questions.Count)
        {
            ShowQuestion();
            UpdateValueText();
            UpdateProgressUI();
        }
        else
        {
            UpdateProgressUI();
            EndQuestionnaire();
        }
    }

    private void ShowQuestion()
    {
        if (questionText != null)
        {
            questionText.text = questionData.questions[currentQuestionIndex].question;
        }
    }

    private void UpdateValueText()
    {
        valueText.text = string.IsNullOrEmpty(tmp) ? "_" : tmp;
    }

    private void UpdateProgressUI()
    {
        if (questionData == null || questionData.questions.Count == 0) return;
        int total = questionData.questions.Count;
        float targetValue = currentQuestionIndex;
        if (progressBar != null)
            SetProgressAnimated(targetValue);
        if (progressText != null)
            progressText.text = $"{Mathf.Min(currentQuestionIndex, total)}/{total}";
    }

    private void SetProgressAnimated(float target)
    {
        if (progressAnimCoroutine != null)
            StopCoroutine(progressAnimCoroutine);
        progressAnimCoroutine = StartCoroutine(AnimateProgressBar(target));
    }

    private IEnumerator AnimateProgressBar(float target)
    {
        float start = progressBar.value;
        float time = 0f;
        float duration = 0.5f;
        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;
            progressBar.value = Mathf.Lerp(start, target, t);
            yield return null;
        }
        progressBar.value = target;
    }

    private void EndQuestionnaire()
    {
        questionText.text = "";
        oneButton.interactable = false;
        twoButton.interactable = false;
        threeButton.interactable = false;
        fourButton.interactable = false;
        fiveButton.interactable = false;
        sixButton.interactable = false;
        sevenButton.interactable = false;
        confirmButton.interactable = false;

        List<int> intAnswers = answers.ConvertAll(int.Parse);
        intAnswers[1] = RecodeReverseScore(intAnswers[1]);
        intAnswers[3] = RecodeReverseScore(intAnswers[3]);
        intAnswers[5] = RecodeReverseScore(intAnswers[5]);
        intAnswers[7] = RecodeReverseScore(intAnswers[7]);
        intAnswers[9] = RecodeReverseScore(intAnswers[9]);

        //計算式は英語版TIPIで統一されている．日本語版計算式はコメント参照．配列番号と項目番号のずれに注意．
        
        float extraversion = (intAnswers[0] + intAnswers[5]) / 2f; //項目1　＋　8ー項目6
        float agreeableness = (intAnswers[1] + intAnswers[6]) / 2f;//8-項目2 + 項目7
        float conscientiousness = (intAnswers[2] + intAnswers[7]) / 2f;//項目3＋　8ー項目8
        float emotionalStability = (intAnswers[3] + intAnswers[8]) / 2f;//項目4＋8ー項目9
        float openness = (intAnswers[4] + intAnswers[9]) / 2f;//項目5＋8ー項目10

        float maxScore = 7f;
        float extraversionNorm = extraversion / maxScore;
        float agreeablenessNorm = agreeableness / maxScore;
        float conscientiousnessNorm = conscientiousness / maxScore;
        float emotionalStabilityNorm = emotionalStability / maxScore;
        float opennessNorm = openness / maxScore;

        if (radarChartPolygon != null)
        {
            radarChartPolygon.Volumes = new float[5]
            {
                extraversionNorm,
                agreeablenessNorm,
                conscientiousnessNorm,
                emotionalStabilityNorm,
                opennessNorm
            };
            radarChartPolygon.SetVerticesDirty();

            UpdateRadarLabels(new float[] {
                extraversion, agreeableness, conscientiousness, emotionalStability, openness
            });
        }

        string[] traitNames = GetLocalizedTraitNames();
        currentTraitNames = traitNames;
        ApplyFontToLabels();

        string calculatingText = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(35) ?? "Calculating...";
        string highestTraitPrefix = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(36) ?? "Your highest personality trait is:";
        questionText.text = calculatingText;
        valueText.text = "";
        if (calculatingDotsCoroutine != null)
            StopCoroutine(calculatingDotsCoroutine);
        calculatingDotsCoroutine = StartCoroutine(AnimateCalculatingDots(calculatingText));
        StartCoroutine(FadeOutAndMoveButtonsParent(1f));
        StartCoroutine(ShowFinalResultAfterDelay(5f, traitNames, extraversion, agreeableness, conscientiousness, emotionalStability, openness, highestTraitPrefix, false, new List<string>(answers)));
    }

    private void UpdateRadarLabels(float[] rawValues)
    {
        if (radarLabels == null || radarChartPolygon == null) return;

        int axisCount = rawValues.Length;

        for (int i = 0; i < axisCount; i++)
        {
            if (customLabelPositions != null && i < customLabelPositions.Count)
            {
                radarLabels[i].rectTransform.anchoredPosition = customLabelPositions[i];
            }
            else
            {
                RectTransform chartRect = radarChartPolygon.GetComponent<RectTransform>();
                float radius = chartRect.rect.width * 0.5f;
                float angle = (Mathf.PI * 2f / axisCount) * i - Mathf.PI * 0.5f;
                float x = Mathf.Cos(angle) * radius * 1.2f;
                float y = Mathf.Sin(angle) * radius * 1.2f;
                radarLabels[i].rectTransform.anchoredPosition = new Vector2(x, y);
            }

            string traitName = (currentTraitNames != null && i < currentTraitNames.Length) ? currentTraitNames[i] : $"Trait{i + 1}";
            radarLabels[i].text = $"{traitName}\n{rawValues[i]:0.0}/7";
        }
    }

    private void ApplyFontToLabels()
    {
        if (radarLabels == null) return;
        TMP_FontAsset currentFont = LanguageManagerGoogle.Instance.GetFontForCurrentLanguage(true);
        foreach (var lbl in radarLabels)
        {
            if (lbl != null)
            {
                lbl.font = currentFont;
            }
        }
    }

    private int RecodeReverseScore(int value)
    {
        switch (value)
        {
            case 1: return 7;
            case 2: return 6;
            case 3: return 5;
            case 5: return 3;
            case 6: return 2;
            case 7: return 1;
            default: return value;
        }
    }

    private string[] GetLocalizedTraitNames()
    {
        return new string[5]
        {
            LanguageManagerGoogle.Instance.GetLocalizedTextByRow(30) ?? "Extraversion",
            LanguageManagerGoogle.Instance.GetLocalizedTextByRow(31) ?? "Agreeableness",
            LanguageManagerGoogle.Instance.GetLocalizedTextByRow(32) ?? "Conscientiousness",
            LanguageManagerGoogle.Instance.GetLocalizedTextByRow(33) ?? "Emotional Stability",
            LanguageManagerGoogle.Instance.GetLocalizedTextByRow(34) ?? "Openness"
        };
    }

    private IEnumerator AnimateCalculatingDots(string baseText)
    {
        int dotCount = 0;
        while (true)
        {
            dotCount = (dotCount % 3) + 1;
            questionText.text = baseText + new string('.', dotCount);
            yield return new WaitForSeconds(0.5f);
        }
    }

    private IEnumerator FadeOutAndMoveButtonsParent(float duration)
    {
        CanvasGroup canvasGroup = buttonsParent.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = buttonsParent.AddComponent<CanvasGroup>();
        }
        Vector3 originalPosition = buttonsParent.transform.localPosition;
        Vector3 targetPosition = originalPosition + new Vector3(0, -1000f, 0);
        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, t);
            buttonsParent.transform.localPosition = Vector3.Lerp(originalPosition, targetPosition, t);
            yield return null;
        }
        canvasGroup.alpha = 0f;
        buttonsParent.SetActive(false);
    }

    private IEnumerator ShowFinalResultAfterDelay(
        float delay,
        string[] traitNames,
        float extraversion, float agreeableness, float conscientiousness, float emotionalStability, float openness,
        string highestTraitPrefix, bool wasRandomized = false, List<string> answerList = null)
    {
        yield return new WaitForSeconds(delay);

        randomResultButton.gameObject.SetActive(false);
        if (calculatingDotsCoroutine != null)
        {
            StopCoroutine(calculatingDotsCoroutine);
            calculatingDotsCoroutine = null;
        }

        // determine highestTraitInternal
        Dictionary<string, float> traits = new Dictionary<string, float>()
        {
            { traitNames[0], extraversion },
            { traitNames[1], agreeableness },
            { traitNames[2], conscientiousness },
            { traitNames[3], emotionalStability },
            { traitNames[4], openness }
        };
        float highestValue = float.MinValue;
        List<string> highestTraits = new List<string>();
        foreach (var trait in traits)
        {
            if (trait.Value > highestValue)
            {
                highestValue = trait.Value;
                highestTraits.Clear();
                highestTraits.Add(trait.Key);
            }
            else if (trait.Value == highestValue)
            {
                highestTraits.Add(trait.Key);
            }
        }
        highestTraitInternal = highestTraits.Count == 1
            ? highestTraits[0]
            : highestTraits[Random.Range(0, highestTraits.Count)];

        string highestTrait = highestTraitInternal;
        int traitIndex = System.Array.IndexOf(traitNames, highestTrait);

        // Update announcer sprites in the scriptable object
        if (traitIndex >= 0 && traitIndex < CharacterSpriteStoryData.Count)
        {
            Sprite selectedSprite = CharacterSpriteStoryData[traitIndex];

            foreach (var data in storyDataList)
            {
                if (data == null) continue;

                foreach (var story in data.stories)
                {
                    story.CharacterImage = selectedSprite;
                }

                #if UNITY_EDITOR
                UnityEditor.EditorUtility.SetDirty(data);
                UnityEditor.AssetDatabase.SaveAssets();
                #endif
            }
            
            if (traitIndex >= 0 && traitIndex < happysadSprite.Count)
            {
                announcerHappySad.announcerSprites = new Sprite[2];
                announcerHappySad.announcerSprites[0] = happysadSprite[traitIndex].happySprite;
                announcerHappySad.announcerSprites[1] = happysadSprite[traitIndex].sadSprite;

                #if UNITY_EDITOR
                UnityEditor.EditorUtility.SetDirty(announcerHappySad);
                UnityEditor.AssetDatabase.SaveAssets();
                #endif
            }
        }

        // type effect
        yield return StartCoroutine(TypeText($"{highestTraitPrefix} {highestTrait}!"));

        // pop animation
        questionText.rectTransform.localScale = Vector3.one;
        questionText.rectTransform.DOPunchScale(Vector3.one * 0.2f, 0.5f, 5, 0.5f);

        // wait a moment
        yield return new WaitForSeconds(0.8f);

        // fade out question/value/progress/progressBar
        List<CanvasGroup> toFadeOut = new List<CanvasGroup>
        {
            AddOrGetCanvasGroup(questionText.gameObject),
            AddOrGetCanvasGroup(rateText.gameObject),
            AddOrGetCanvasGroup(valueText.gameObject),
            AddOrGetCanvasGroup(progressText.gameObject),
            AddOrGetCanvasGroup(progressBar.gameObject),
            AddOrGetCanvasGroup(traitSprites[traitIndex])
        };

        foreach (var cg in toFadeOut)
        {
            cg.DOFade(0f, 0.8f);
        }

        yield return new WaitForSeconds(1f);

        // fade in radar chart and next scene
        radarChartGameObject.SetActive(true);
        for (int i = 0; i < traitSprites.Count; i++)
            traitSprites[i].SetActive(i == traitIndex);

        CanvasGroup radarCg = AddOrGetCanvasGroup(radarChartGameObject);
        CanvasGroup nextCg = AddOrGetCanvasGroup(NextScene);

        radarCg.alpha = 0f;
        nextCg.alpha = 0f;

        radarCg.DOFade(1f, 1f).OnComplete(() =>
        {
            GameObject radarChartCopy = Instantiate(radarChartGameObject);
            radarChartCopy.AddComponent<RadarChartCopyController>();
            NextScene.SetActive(true);
            nextCg.DOFade(1f, 1f);
        });

        traitSprites[traitIndex].GetComponent<CanvasGroup>().DOFade(1f, 1f);

        confirmButton.gameObject.SetActive(false);
        GameMan.Instance.LogPersonalityResults(traits, highestTrait, wasRandomized, answerList);
    }

    private IEnumerator TypeText(string fullText, float delay = 0.05f)
    {
        questionText.text = "";
        foreach (char c in fullText)
        {
            questionText.text += c;
            yield return new WaitForSeconds(delay);
        }
    }

    private CanvasGroup AddOrGetCanvasGroup(GameObject go)
    {
        var cg = go.GetComponent<CanvasGroup>();
        if (cg == null) cg = go.AddComponent<CanvasGroup>();
        return cg;
    }
    // private void SaveAnswerList(List<string> answerList)
    // {
    //     string answerText = string.Join(" ", answerList);
    //     string path = Path.Combine(Application.persistentDataPath, "answer.txt");
    //     File.WriteAllText(path, answerText);
    // }

    private void SkipAndShowRandomResult()
    {
        randomResultButton.gameObject.SetActive(false);
        progressAnimCoroutine = StartCoroutine(AnimateProgressBar(10));
        progressText.text = $"10/10";
        if (answers.Count < questionData.questions.Count)
        {
            answers.Clear();
            for (int i = 0; i < questionData.questions.Count; i++)
            {
                answers.Add(Random.Range(1, 8).ToString());
            }
        }
        EndQuestionnaire();
    }
}
