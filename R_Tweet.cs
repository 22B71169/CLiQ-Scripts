using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class R_Tweet : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI mainText;
    [SerializeField] private TextMeshProUGUI expText;
    [SerializeField] private TextMeshProUGUI biasText;
    [SerializeField] private Image icon;
    [SerializeField] private Sprite[] icons;
    [SerializeField] private Sprite[] CW_BackGround;
    [SerializeField] private Image CW_BG;
    //[SerializeField] private Image tweetExpBG;
    private LanguageManagerGoogle languageManager;

    void Start() //updates the font based on the language that was selected
    {
        languageManager = FindObjectOfType<LanguageManagerGoogle>();
        if (languageManager != null)
        {
            LanguageManagerGoogle.LanguageChanged += UpdateLanguageUI;
            UpdateLanguageUI();
        }
    }

    private void OnDestroy()
    {
        if (languageManager != null){
            LanguageManagerGoogle.LanguageChanged -= UpdateLanguageUI;
        }
    }

    private void UpdateLanguageUI()
    {
        TMP_FontAsset font = LanguageManagerGoogle.Instance.GetFontForCurrentLanguage(true);
        TMP_FontAsset secondaryFont = LanguageManagerGoogle.Instance.GetFontForCurrentLanguage(false);

        mainText.font = font;
        expText.font = secondaryFont;
        biasText.font = font;
    }

    public void Icon_Initialize(int iconNum)
    {
        icon.sprite = icons[iconNum];
    }
    public IEnumerator List_Initialize(int index)
    {

        mainText.text = NHK_Tweet.resultData[index];
        expText.text = NHK_Tweet.resultData[index + 2];
        biasText.text = NHK_Tweet.resultData[index+ 1];
        yield return null;//wait 1frameto avoid unity crash
    }
    public void TweetBG_Initialize(bool CorrectFlag)
    {
        if (!CorrectFlag)
        {
            CW_BG.sprite = CW_BackGround[0];
            //tweetExpBG.sprite = CW_BackGround[0];
        }
        else//WrongFlag = true
        {
            CW_BG.sprite = CW_BackGround[1];
            //tweetExpBG.sprite = CW_BackGround[1];
        }
    }
}

