using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using TMPro;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class Tweet : MonoBehaviour
{
    public TextAsset csvfile;
    public TextMeshProUGUI thisTweet;

    public TextMeshProUGUI selectedTweet;

    public List<string[]> csvData = new List<string[]>(); // CSVファイルの中身を入れるリスト

    private int totalLine;   //CSVの行数
    private int lineNum; //CSVの行番号
    private int columnNum;   //ツイート生成時の列番号

    public string activeSceneName;

    public GameManager gameManager;

    public Sprite[] Tweeter_ImageList;//ランダムでツイートする人の顔が変わるシステム用
    public Image Tweeter_Image;//プログラムでイメージ取得用

    public Image SelectedTweet_Image;

    public Image Announcer;
    public Sprite[] AnnouncerList;
    public int TweeterNum;//上の配列番号指定用

    public int totalTweet;//ツイート数の総和
    public int tutorial;//チュートリアル何個までにするか
    public int easy;
    
    // public Sprite GoodThumbs;
    // public Sprite BadThumbs;
    // public ParticleSystem ThumbsParticle;

    public Subtimer subtimer;

    private TimersInGame gametimers;

    void Start()
    {
        gametimers = FindObjectOfType<TimersInGame>();
        totalTweet = 0;
        totalLine = 0;
        //medium = 8;

        activeSceneName = SceneManager.GetActiveScene().name;
        Set_TweeterImage();

        if (LanguageSelect.L_Num == 1)//selected tweet の初期値，日本語Ver
        {
            selectedTweet.text = "視聴者からの投稿募集中！";
            columnNum = 0;
        }
        else//英語Ver
        {
            selectedTweet.text = "Viewers' opinions on news are welcome!";
            columnNum = 1;
        }


        if (activeSceneName=="Game1")//Game1のCSV読み込み
        {
            csvfile = Resources.Load("News1") as TextAsset;
        }
        else if (activeSceneName=="Game2")//Game2のCSV読み込み
        {
            csvfile = Resources.Load("News2") as TextAsset; // Resouces下のCSV読み込み
        }


        StringReader reader = new StringReader(csvfile.text);
        while (reader.Peek() != -1) // reader.Peakが-1になるまで
        {
            string line = reader.ReadLine(); // 一行ずつ読み込み
            csvData.Add(line.Split(',')); // , 区切りでリストに追加
            totalLine++;//行数を加算して数える
        }
        lineNum = Random.Range(0, easy+1);//最初は簡単なの確定
        thisTweet.text = csvData[lineNum][columnNum];//テキストを表示
    }


public void Circle_clicked()//ツイートを流すボタンを押した時の処理
{
    SelectedTweet_Image.sprite = Tweeter_ImageList[TweeterNum];//selectedtweetのアイコンを合わせて変更
    selectedTweet.text = thisTweet.text;
    gametimers.TooLeaveTimer = 0;
    
    if (csvData[lineNum][2] == "bias" || csvData[lineNum][2] == "mis") // 誤情報かバイアスツイートを流したら，ゲージ減らす
    {
        gameManager.damageFlag = true;
        ChangeText(totalTweet);
        totalTweet++;
        Set_TweeterImage();
    }
    else
    {
        if (activeSceneName == "GameNHK")
        {
            SoundManager.Instance.PlaySE(SESoundData.SE.NHK_Correct1);
            Announcer.sprite = AnnouncerList[0];
        }
        else
        {
            SoundManager.Instance.PlaySE(SESoundData.SE.Correct);
        }
        ChangeText(totalTweet);
        totalTweet++;
        Set_TweeterImage();
    }
}

public void Cross_clicked()//ツイートを流さないボタンを押した時の処理
{
    
    gametimers.TooLeaveTimer = 0;
    
    if (csvData[lineNum][2]=="no")
    {
        // if (activeSceneName == "GameNHK")
        // {
        //     SoundManager.Instance.PlaySE(SESoundData.SE.NHK_False);
        // }
        // else
        // {
        //     SoundManager.Instance.PlaySE(SESoundData.SE.False);
        // }
        gameManager.damageFlag = true;
        ChangeText(totalTweet);
        totalTweet++;
        Set_TweeterImage();
    }
    else
    {
        if (activeSceneName == "GameNHK")
        {
            SoundManager.Instance.PlaySE(SESoundData.SE.NHK_Correct1);
            Announcer.sprite = AnnouncerList[0];
        }
        else
        {
            SoundManager.Instance.PlaySE(SESoundData.SE.Correct);
        }
        ChangeText(totalTweet);
        totalTweet++;
        Set_TweeterImage();
    }
}

public void ChangeText(int totalTweet)
{
    subtimer.seconds = gametimers.TooLeaveLimit;
    double tmpNum = Random.Range(0.0f, 1.0f);
    
    if (totalTweet < tutorial)
    {
        if (tmpNum < 0.8f)
        {
            lineNum = Random.Range(0, easy+1);//Excel上では，1〜easyで指定した数の行まで
        }
        else
        {
            lineNum = Random.Range(easy+1, totalLine);
        }
        Debug.Log(lineNum);
    }
    else
    {
        if (tmpNum < 0.2f)
        {
            lineNum = Random.Range(0, easy+1);
        }
        else
        {
            lineNum = Random.Range(easy+1, totalLine);
        }
        Debug.Log(lineNum);
    }
        Debug.Log(csvData[lineNum][columnNum]);
        thisTweet.text = csvData[lineNum][columnNum];
}
public void Set_TweeterImage()
{
    TweeterNum = Random.Range(0,Tweeter_ImageList.Length);//乱数で配列番号指定
    Tweeter_Image.sprite = Tweeter_ImageList[TweeterNum];//その番号で初期化
}
}
