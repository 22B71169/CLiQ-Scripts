using TMPro;
using UnityEngine;
using DG.Tweening;
using System;
using UnityEngine.Video;
using UnityEngine.UI;
using System.Collections;
public class GameManager : MonoBehaviour 
{

    private TimersInGame timersingame;
    public bool damageFlag = false;//ゲージを減らしたい時，立つフラグ

    public static bool gaming;//ゲームプレイ中かどうか
    public static bool rehearsal;

    public static bool ClearFlag;//ゲームクリアしたのかのフラグ
    public bool clickedFlag;//ツイートを放置せずちゃんとクリックしたかのフラグ

    public static bool VideoFinFlag;
    public GameObject gameOver;

    public GameObject gameClear;

    public GameObject Rehearsal_Obj;//リハのオブジェクト
    
    
    public TextMeshProUGUI rehearsalText;

    public VideoPlayer videoPlayer;
    public RawImage BreakingNews;
    public Image Breaking_BG;
    public GameObject timertext;//forNHK
    public GameObject timerbackground;//forNHK

    public GameObject Tweet;
    private NHK_Tweet tweet;
    //private Subtimer subtimer; doesn't get used

    public ParticleSystem GameStartEffect;

    private void Start() {
        SoundManager.Instance.PauseBGM();
        timersingame = FindObjectOfType<TimersInGame>();
        AdjustFontSizeBasedOnTextSize(rehearsalText); //change the font size of the text based on the text length
        //----timer----
        timertext.SetActive(false);
        timerbackground.SetActive(false);
        //----tweets----
        tweet = Tweet.GetComponent<NHK_Tweet>();
        //----bools----
        rehearsal = false;
        gaming = true;
        ClearFlag = false;
        clickedFlag = false;
        VideoFinFlag = false;
        //----breaking news----
        BreakingNews.gameObject.SetActive(true);
        videoPlayer.Play();
        videoPlayer.loopPointReached += videoController;
    }
    private void Update() 
    {
        //Debug.Log(GameOverEffect.isPlaying);
        if (rehearsal)//オンエア前の時
        {
            timersingame.R_timer -= Time.deltaTime;
            int rowIndex = 6; //this gets counted after the very first line, so the 2nd line = 0 , 3rd line = 1 , etc.
            string localizedText = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(rowIndex); //get localizedtext from CSV "LocalizationData" 
        
            rehearsalText.text = localizedText + Environment.NewLine + (int)timersingame.R_timer;      

            if (timersingame.R_timer <= 1)
            {
                Rehearsal_Obj.SetActive(false);
                gaming = true;//オンエア開始
                rehearsal = false;
                GameStartEffect.Play();
                SoundManager.Instance.PlaySE(SESoundData.SE.GameStart);

            }
        }


        else//オンエア開始した時(!rehearssal)
        {
            if (gaming && VideoFinFlag)//ゲーム中(!rehearsal && gaming)
            {
                timersingame.TooLeaveTimer+=Time.deltaTime;
                timertext.SetActive(true);
                timerbackground.SetActive(true);
                bool TooLeave = clickedFlag;

                if(timersingame.TooLeaveLimit < timersingame.TooLeaveTimer)//クリックしない人対策部分
                {
                    if (!TooLeave)
                    {
                        damageFlag = true;
                        tweet.SelectedTweet_Image.sprite = tweet.Tweeter_ImageList[tweet.TweeterNum];//selectedtweetのアイコンを合わせて変更
                        tweet.selectedTweet.text = tweet.thisTweet.text;
                        tweet.Set_TweeterImage();
                        tweet.ChangeText(NHK_Tweet.totalTweet);
                        NHK_Tweet.RW_boolList.Add(false);
                        timersingame.TooLeaveTimer = 0;
                    }
                }

                if (ClearFlag)//(!rehearsal && gaming && ClearFlag) ゲーム制限時間経っても生き残っている＝クリア　した時の処理
                {
                    gaming = false;
                    SoundManager.Instance.PauseBGM();
                    SoundManager.Instance.PlayBGM(BGMSoundData.BGM.GameClear);
                    gameClear.SetActive(true);
                }
            }
        
            else //ゲームオーバー(!rehearsal && !gaming)
            {
                if(!ClearFlag && VideoFinFlag)//(!rehearsal && !gaming && !ClearFlag)
                {
                    gaming = false;
                    SoundManager.Instance.PauseBGM();
                    SoundManager.Instance.PlayBGM(BGMSoundData.BGM.GameOver);
                    gameOver.SetActive(true);
                }
            }
        }
    }

    private void AdjustFontSizeBasedOnTextSize(TextMeshProUGUI storyText) //font size adjustment
    {
        float originalFontSize = storyText.fontSize;

        float preferredWidth = storyText.preferredWidth;
        float preferredHeight = storyText.preferredHeight;

        float widthRatio = storyText.rectTransform.rect.width / preferredWidth;
        float heightRatio = storyText.rectTransform.rect.height / preferredHeight;

        float scaleFactor = Mathf.Min(widthRatio, heightRatio);

        float textLengthFactor = Mathf.Clamp01(storyText.text.Length / 150f); 

        float finalScale = Mathf.Min(scaleFactor, 1f - textLengthFactor * 0.2f); 

        if (finalScale < 1f)
        {
            storyText.fontSize = Mathf.Max(originalFontSize * finalScale, originalFontSize * 0.85f);
        }
        else
        {
            storyText.fontSize = originalFontSize;
        }
    }

    private void videoController(VideoPlayer vp)
    {
        Breaking_BG.gameObject.SetActive(false);
        BreakingNews.DOFade(0f,1f).OnComplete(() => 
        {
            rehearsal = true;
            gaming = false;
            VideoFinFlag = true;
            BreakingNews.gameObject.SetActive(false);
            videoPlayer.Stop();
            videoPlayer.enabled = false;
            timersingame.R_timer = timersingame.R_Limit+1;
            SoundManager.Instance.PlayBGM(BGMSoundData.BGM.Play);
        });
    }

    public void Rehearsal_SKip()
    {
        timersingame.R_timer = 0;
    }

}

