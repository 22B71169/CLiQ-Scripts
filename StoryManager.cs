using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class StoryManager : MonoBehaviour
{
    [SerializeField] public StoryData[] storyDatas;
    [SerializeField] private Image background;
    [SerializeField] private Image characterImage;
    [SerializeField] public TextMeshProUGUI storyText;
    //[SerializeField] private TextMeshProUGUI characterName;
    public int storyIndex {get ; private set;}
    public int textIndex {get ; private set;}
    private bool finishText = false;// 会話が終わる前に切り替わるのを防ぐbool

    public TextMeshProUGUI PressN_Text;
    public GameObject NButton;
    //private bool ResetTextFlag = false;

    private bool isHoldingSpace = false;
    private float spaceHoldCooldown = 0.5f; 
    private float spaceHoldTimer = 0f;

    private LanguageManagerGoogle languagemanagergoogle;
    

    private void Start() {

        PressN_Text.enabled = false;
        NButton.SetActive(false);
        storyText.text = "";
        //characterName.text = "";
        SetStoryElement(storyIndex,textIndex);
    }
    
        
    private void UpdateFont()
    {
        if (languagemanagergoogle == null)
            languagemanagergoogle = FindObjectOfType<LanguageManagerGoogle>();

        if (storyText == null)
            return;

        storyText.font = languagemanagergoogle.GetFontForCurrentLanguage(true);

        string currentText = storyText.text;
        storyText.text = "";
        storyText.text = currentText;
        storyText.ForceMeshUpdate();
    }
    private void OnDestroy() {
        LanguageManagerGoogle.LanguageChanged -= UpdateFont;
    }

private void Update() {
        languagemanagergoogle = FindObjectOfType<LanguageManagerGoogle>();
        LanguageManagerGoogle.LanguageChanged += UpdateFont;
        UpdateFont();
        
    if (Input.GetKey(KeyCode.Space)) //speed up text
        {
            spaceHoldTimer += Time.deltaTime;
            if (spaceHoldTimer >= spaceHoldCooldown)
            {
                isHoldingSpace = true;
            }
        }
        else
        {
            spaceHoldTimer = 0f;
            isHoldingSpace = false;
        }
    if(GameManager.rehearsal)//O.A.前
    {
        if (Input.GetKeyDown(KeyCode.Space) && finishText == true)
        {
            textIndex++;
            storyText.text = "";
            ProgressionStory(storyIndex);
        }
    }

    else//O.A.開始後
    {
        // if (!ResetTextFlag)//(!GameManager.rehearsal && !ResetTextFlag)
        // {
        //     textIndex = 0;
        //     storyText.text = "";            
        //     if (LanguageSelect.L_Num ==1)
        //     {
        //         storyText.text = storyDatas[storyIndex].stories[textIndex].StoryText;        
        //     }
        //     else
        //     {
        //         storyText.text = storyDatas[storyIndex].stories[textIndex].StoryText_E;
        //     }
        //     ResetTextFlag = true;
        // }
        
        if (Input.GetKeyDown(KeyCode.Space) && finishText == true)
        {
            textIndex++;
            storyText.text = "";
            ProgressionStory(storyIndex);
        }
    }
}

private void SetStoryElement(int storyIndex, int textIndex){
    

    var storyElement = storyDatas[storyIndex].stories[textIndex];

    background.sprite = storyElement.BackGround;
    characterImage.sprite = storyElement.CharacterImage;
    //（いらない）storyText.text = storyElement.StoryText;
    StartCoroutine(TypeSentence(storyIndex,textIndex));
    //characterName.text = storyElement.CharacterName;
}

private void ProgressionStory(int storyIndex){

    finishText = false;
    if (textIndex < storyDatas[storyIndex].stories.Count)
    {
        SetStoryElement(storyIndex,textIndex);
    }
    else
    {
        //シーンチェンジ，選択肢だす，別のスクリプタブルオブジェクトなど
        ChangeStoryElement();
        return;
    }
}

private void ChangeStoryElement(){
        textIndex = 0;
        //storyIndex++;
        SetStoryElement(storyIndex,textIndex);
}

private IEnumerator TypeSentence(int storyIndex, int textIndex)
{
    while (!GameManager.VideoFinFlag)
    {
        yield return null;
    }

    PressN_Text.enabled = false;
    NButton.SetActive(false);

    string processedText = storyDatas[storyIndex].stories[textIndex].StoryText;

    float baseSpeed = 0.05f;
    float fastSpeed = 0.015f;
    float minSpeed = 0.01f;
    float currentSpeed = baseSpeed;

    storyText.text = "";

    foreach (var letter in processedText.ToCharArray())
    {
        storyText.text += letter;

        float targetSpeed = isHoldingSpace ? fastSpeed : baseSpeed; //speed up method
        
        currentSpeed = targetSpeed;

        currentSpeed = Mathf.Max(currentSpeed, minSpeed);

        storyText.ForceMeshUpdate(); //force the font to resize based on the text size
        float preferredHeight = storyText.preferredHeight;
        float containerHeight = storyText.rectTransform.rect.height;

        if (preferredHeight > containerHeight && storyText.fontSize > storyText.fontSizeMin)
        {
            storyText.fontSize = Mathf.Lerp(storyText.fontSize, storyText.fontSize - 0.5f, 0.5f);
        }

        yield return new WaitForSeconds(currentSpeed);                
    }

    finishText = true;
    PressN_Text.enabled = true;
    NButton.SetActive(true);
}


}