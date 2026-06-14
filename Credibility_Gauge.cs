using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;


public class Credibility_Gauge : MonoBehaviour
{
[SerializeField] private Image GreenGauge;
[SerializeField] private Image RedGauge;
public float duration=0.5f;

public float strength=20f;
public int vibrate=100;
public float debugDamageRate;//ダメージ量を入れる
public static float currentRate;

public float gameOverRate;
public GameManager gameManager;

public GameObject Tweet;
[HideInInspector]public NHK_Tweet tweet;//Tweet型，changetext呼び出す用

public float SENum2;//forNHK
public float SENum3;//other 

public GameObject subtitlesback;
public TextMeshProUGUI subtitles;

private PersonalitySoundManager personalitySoundManager;



private void Start() {
    personalitySoundManager = FindObjectOfType<PersonalitySoundManager>();
    subtitles.text = "";
    subtitlesback.SetActive(false);

    tweet = Tweet.GetComponent<NHK_Tweet>();
    currentRate = 1.0f;
}
private void Update() {


    if (GameManager.gaming)
    {

        if (gameManager.damageFlag)//ダメージを与える指示が出たら
        {
            TakeDamage(debugDamageRate);
            //tweet.ChangeText();//テキスト変換処理
            //tweet.Set_TweeterImage();
        }


        if (currentRate <= gameOverRate)
        {
            GameManager.gaming = false;
        }
    }
}

public void SetGauge(float targetRate){
    GreenGauge.DOFillAmount(targetRate,duration).OnComplete(()=>
    {
        RedGauge.DOFillAmount(targetRate,duration*0.5f).SetDelay(0.5f).SetLink(gameObject);
    });

    this.transform.DOShakePosition(duration*0.5f,strength,vibrate).SetLink(gameObject);
    currentRate=targetRate;
    gameManager.damageFlag = false;
}

public void TakeDamage(float rate){
        if (tweet.activeSceneName == "GameNHK") //nhk
        {
            SENum2 = Random.Range(0.0f, 1.0f);

            if (SENum2<=0.5f)
            {
                SoundManager.Instance.PlaySE(SESoundData.SE.NHK_False1); // false sound 1  "booo"
                int rowIndex = 18; // this gets counted after the very first line, so the 2nd line = 0, 3rd line = 1, etc.
                string sub1 = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(rowIndex); // get localized text from CSV "LocalizationData"
                subtitles.text = sub1; // set the text based on the CSV data  
                subtitlesback.SetActive(true); 

                StartCoroutine(ClearTextAfterDelay(2f));
            }
            // else if(SENum2<=0.666f)
            // {
            //     SoundManager.Instance.PlaySE(SESoundData.SE.NHK_False2);
            // }
            else
            {
                SoundManager.Instance.PlaySE(SESoundData.SE.NHK_False2); // false sound 2  "campfire"
                int rowIndex = 19; // this gets counted after the very first line, so the 2nd line = 0, 3rd line = 1, etc.
                string sub2 = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(rowIndex); // get localized text from CSV "LocalizationData"
                subtitles.text = sub2; // set the text based on the CSV data  
                subtitlesback.SetActive(true);  
                StartCoroutine(ClearTextAfterDelay(4f)); 
            }
            tweet.Announcer.sprite = tweet.announcerData.announcerSprites[1];
        }
        else //other
        {
            SENum3 = Random.Range(0.0f, 1.0f);

            if (SENum3<=0.5f)
            {
                //SoundManager.Instance.PlaySE(SESoundData.SE.NHK_False1); // false sound 1  "booo"
                personalitySoundManager.PlayPersonalitySE(false, 1); 
                //subtitles
                int rowIndex = personalitySoundManager.GetSubtitleRowIndex(false, 1); 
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
            // else if(SENum2<=0.666f)
            // {
            //     SoundManager.Instance.PlaySE(SESoundData.SE.NHK_False2);
            // }
            else
            {
                personalitySoundManager.PlayPersonalitySE(false, 2); //false sound 2 campfire
                //subtitles
                int rowIndex = personalitySoundManager.GetSubtitleRowIndex(false, 2); 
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
            tweet.Announcer.sprite = tweet.announcerData.announcerSprites[1];
        }
        SoundManager.Instance.PlaySE(SESoundData.SE.False);
        SetGauge(currentRate-rate);
}

    private IEnumerator ClearTextAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        subtitlesback.SetActive(false); 
        subtitles.text = "";
    }
    
}
