using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.UI;
using naichilab;

public class ResultAnim : MonoBehaviour
{

    [SerializeField] private Image ResultDialog;
    [SerializeField] private Image Gauge;
    [SerializeField] private Image TitleLine1;
    [SerializeField] private Image TitleLine2;
    [SerializeField] private CanvasGroup ResultDetails_CanvasGroup;
    public CanvasGroup RadorChart_CanvasGroup;
    [SerializeField] private RectTransform ResultRect;
    //[SerializeField] private RectTransform ResultRect;
    [SerializeField] private RectTransform tweetListRect;
    [SerializeField] private TextMeshProUGUI TitleText;
    [SerializeField] private TextMeshProUGUI RankTItleText;
    [SerializeField] private TextMeshProUGUI RankAlpha;
    //[SerializeField] private TextMeshProUGUI BossComment;
    [SerializeField] private TextMeshProUGUI NotesText;
    [SerializeField] private string NotesContent;//後で消すかも
    [SerializeField] private GameObject nextButton;
    [SerializeField] private GameObject tweetList;
    [SerializeField] private GameObject returnButton;
    [SerializeField] private GameObject titleButton;

    private Vector2 FramesizeDelta;
    private float resultPosX;
    private float tweetListPosX;
    [SerializeField] public float GaugeRate;//後で消すかも
    //[SerializeField] private RadarChartPolygonUGUI radarChartPolygonUGUI;//頂点操作用

    private LanguageManagerGoogle languagemanagergoogle;

    private GameMan gameMan;

    void Start()
    {
        if (gameMan == null)
            gameMan = FindObjectOfType<GameMan>();

        if (gameMan != null)
        {
            gameMan.loggedBoolList = new List<bool>(NHK_Tweet.RW_boolList);
            gameMan.loggedResultData = new List<string>(NHK_Tweet.resultData);
        }

        ResultAnimation();
        SoundManager.Instance.PauseBGM();
        SoundManager.Instance.PlayBGM(BGMSoundData.BGM.Result);
    }
    public void SetRadarChart(CanvasGroup radarChartGroup)
    {
        RadorChart_CanvasGroup = radarChartGroup;
    }
        
    private void UpdateFont()
    {
        if (languagemanagergoogle == null)
            languagemanagergoogle = FindObjectOfType<LanguageManagerGoogle>();

        if (NotesText == null)
            return;

        NotesText.font = languagemanagergoogle.GetFontForCurrentLanguage(true);

        string currentText = NotesText.text;
        NotesText.text = "";
        NotesText.text = currentText;
        NotesText.ForceMeshUpdate();
    }
    
    private void OnDestroy()
    {
        LanguageManagerGoogle.LanguageChanged -= UpdateFont;
        
    }

    private void Update()
    {
        languagemanagergoogle = FindObjectOfType<LanguageManagerGoogle>();
        LanguageManagerGoogle.LanguageChanged += UpdateFont;
        UpdateFont();
    }


    public void ResultAnimation()
    {
        Initialize();

        Sequence loopSequence = DOTween.Sequence()
            .AppendInterval(4f)
            .AppendCallback(() =>
            {
                if (RankAlpha == null) return;
                RankAlpha.transform.localScale = Vector3.one * 1.25f;
            })
            .Append(RankAlpha.transform.DORotate(new Vector3(0, 360, 0), 3f, RotateMode.FastBeyond360))
            .SetLoops(-1, LoopType.Restart)
            .Pause(); //will be played later hence here pause

        //main result animation 
        Sequence resultSequence = DOTween.Sequence()
            .Append(ResultDialog.DOFade(1f, 0.2f))
            .Join(ResultRect.DOSizeDelta(new Vector2(FramesizeDelta.x, 2), 1.5f))
            .Append(ResultRect.DOSizeDelta(FramesizeDelta, 1f))
            .Append(TitleText.DOFade(1f, 1f))
            .Join(TitleLine1.DOFillAmount(0f, 1f).From())
            .Join(TitleLine2.DOFillAmount(0f, 1f).From())
            .AppendCallback(() => TitleText.transform.localScale = Vector3.one * 1.25f)
            .Append(TitleText.transform.DOScale(Vector3.one, 0.5f))
            .AppendInterval(0.5f)
            .Append(TitleText.DOFade(0f, 0.2f))
            .Join(TitleLine1.DOFade(0f, 0.2f))
            .Join(TitleLine2.DOFade(0f, 0.2f))
            .AppendCallback(() => ResultDetails_CanvasGroup.DOFade(1f, 0.75f))
            .Append(Gauge.DOFillAmount(GaugeRate, 0.75f))
            .Append(RankTItleText.DOFade(1f, 1f))
            .Append(RankAlpha.DOFade(1f, 1f))

            .Join(RankAlpha.transform.DORotate(new Vector3(0, 360, 0), 3.0f, RotateMode.FastBeyond360))
            .Join(NotesText.DOFade(1.0f, 2f))
            .Join(RadorChart_CanvasGroup.DOFade(1f, 1f))
            .AppendCallback(() =>
            {
                if (nextButton != null)
                    nextButton.gameObject.SetActive(true);
                loopSequence.Play();
            });
}

    public void NextButton_clicked()
    {
        transform.DOKill();
        nextButton.SetActive(false);
        tweetList.SetActive(true);
        var sequence = DOTween.Sequence()
            .Append(ResultRect.DOAnchorPosX(resultPosX - 2000f, 1.0f))
            .Join(tweetListRect.DOAnchorPosX(tweetListPosX - 2000f, 1.0f))
            .AppendCallback(() =>{
                titleButton.gameObject.SetActive(true);
                returnButton.gameObject.SetActive(true);
            });
    }
    public void ReturnButton_clicked()
    {
        transform.DOKill();
        returnButton.gameObject.SetActive(false);
        titleButton.SetActive(false);
        var sequence = DOTween.Sequence()
            .Append(tweetListRect.DOAnchorPosX(tweetListPosX, 1.0f))
            .Join(ResultRect.DOAnchorPosX(resultPosX, 1.0f))
            .AppendCallback(() =>{
                titleButton.gameObject.SetActive(false);
                nextButton.SetActive(true);
            });
    }
    
    public void Initialize()
    {
        GaugeRate = Credibility_Gauge.currentRate;//ゲームのクレディビリティを受け取る
        GameMan.Instance.GaugeRate = GaugeRate;
        TitleText.alpha = 0;
        Gauge.fillAmount = 0;
        ResultDetails_CanvasGroup.alpha = 0;
        RadorChart_CanvasGroup.alpha = 0;
        RankTItleText.alpha = 0;
        NotesText.alpha = 0;
        resultPosX = ResultRect.anchoredPosition.x;
        tweetListPosX = tweetListRect.anchoredPosition.x;
        FramesizeDelta = ResultRect.sizeDelta;
        ResultRect.sizeDelta = Vector2.zero;
        nextButton.gameObject.SetActive(false);
        returnButton.gameObject.SetActive(false);
        titleButton.gameObject.SetActive(false);
        tweetList.SetActive(false);
        RankInitialize();
        RankAlpha.alpha = 0;//Must be put after RankInitialize
        CommentInitialize();
        //RadorChartInitialize(GaugeRate);
    }
    public void RankInitialize()
    {
        if (GaugeRate >= 1.0f)
        {
            RankAlpha.text = "S";
            RankAlpha.color = Color.yellow;
        }
        else if (GaugeRate >= 0.6f)
        {
            RankAlpha.text = "A";
            RankAlpha.color = Color.red;
        }
        else if (GaugeRate >= 0.4f)
        {
            RankAlpha.text = "B";
            RankAlpha.color = Color.green;
        }
        else if (GaugeRate > 0.01f)
        {
            RankAlpha.text = "C";
            RankAlpha.color = Color.green;
        }
        else
        {
            RankAlpha.text = "E";
            RankAlpha.color = Color.gray;
        }
        
        if (GameMan.Instance != null)
        {
            GameMan.Instance.LogGameRank(RankAlpha.text);
        }
    }
    public void CommentInitialize()
    {
        string gauge1 = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(39);
        string gauge2 = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(40);
        string gauge3 = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(41);
        string gauge4 = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(42);

        if (GaugeRate >= 1)
        {
            NotesContent = gauge1;
        }
        else if (GaugeRate >= 0.6f)
        {
            NotesContent = gauge2;
        }
        else if (GaugeRate >= 0.4f)
        {
            NotesContent = gauge3;
        }
        else
        {
            NotesContent = gauge4;
        }
        NotesText.text = NotesContent;
    }
}