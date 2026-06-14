using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class Dialogue : MonoBehaviour
{
    [SerializeField] public IntroductionData[] IntroDatas;
    //[SerializeField] private Image background;
    //[SerializeField] private Image characterImage;
    [SerializeField] public TextMeshProUGUI storyText;
    //[SerializeField] private TextMeshProUGUI characterName;
    //[SerializeField] private SoundManager soundManager;
    public int storyIndex { get; private set; }
    public int textIndex { get; private set; }
    private bool finishText = false;    // 会話が終わる前に切り替わるのを防ぐbool

    public SceneChanger sceneChanger;

    public TextMeshProUGUI SpaceText;//1セリフ終わったらSpaceと表示
    public Image space;

    private bool isHoldingSpace = false;

    private float spaceHoldCooldown = 0.5f;
    private float spaceHoldTimer = 0f;

    private AudioSource audioSource;

    private IEnumerator Start()
    {
        audioSource = GameObject.Find("SoundManager").GetComponent<AudioSource>();
        SoundManager.Instance.PauseBGM();
        SoundManager.Instance.PlayBGM(BGMSoundData.BGM.Story);
        yield return new WaitForSeconds(2f);
        SetStoryElement(storyIndex, textIndex);
        LanguageManagerGoogle.LanguageChanged += UpdateLanguageUI;
        UpdateLanguageUI();
    }

    private void OnDestroy()
    {
        LanguageManagerGoogle.LanguageChanged -= UpdateLanguageUI;
    }

    private void UpdateLanguageUI()
    {
        TMP_FontAsset font = LanguageManagerGoogle.Instance.GetFontForCurrentLanguage(false);

        storyText.font = font;
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.Space))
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

        if (Input.GetKeyDown(KeyCode.Space) && finishText == true)
        {
            textIndex++;
            storyText.text = "";
            ProgressionStory(storyIndex);
        }
    }


    private void SetStoryElement(int storyIndex, int textIndex)
    {

        //soundManager.PlayBGM(storyDatas[storyIndex].bgm);       //BGMが選べる

        var storyElement = IntroDatas[storyIndex].intros[textIndex];

        //background.sprite = storyElement.BackGround;
        //characterImage.sprite = storyElement.CharacterImage;
        //（いらない）storyText.text = storyElement.StoryText;
        StartCoroutine(TypeSentence(storyIndex, textIndex));
        //characterName.text = storyElement.CharacterName;
    }

    private void ProgressionStory(int storyIndex)
    {

        finishText = false;
        if (textIndex < IntroDatas[storyIndex].intros.Count)
        {
            SetStoryElement(storyIndex, textIndex);
        }
        else
        {
            //シーンチェンジ，選択肢だす，別のスクリプタブルオブジェクトなど
            ChangeStoryElement();
            return;
        }
    }

    private void ChangeStoryElement()
    {
        textIndex = 0;
        storyIndex++;
        if (storyIndex == IntroDatas.Length)
        {
            //sceneChanger.MoveScene("Game1");

            sceneChanger.FadeScene();//フェードしながらシーンチェンジ，BGMのフェードも含んでるよ
        }
        else
        {
            SetStoryElement(storyIndex, textIndex);
        }
    }

    private IEnumerator TypeSentence(int storyIndex, int textIndex)
    {
        space.enabled = false;
        SpaceText.enabled = false;

        string processedText = IntroDatas[storyIndex].intros[textIndex].IntroductionText.Replace("\\n", "\n"); //は「richtext」を使えるようにする。

        float baseSpeed = 0.05f;
        float fastSpeed = 0.015f;
        float minSpeed = 0.01f;
        float currentSpeed = baseSpeed;

        storyText.text = "";

        foreach (var letter in processedText.ToCharArray())
        {
            storyText.text += letter;

            float targetSpeed = isHoldingSpace ? fastSpeed : baseSpeed;

            currentSpeed = targetSpeed;

            currentSpeed = Mathf.Max(currentSpeed, minSpeed);

            storyText.ForceMeshUpdate();
            float preferredHeight = storyText.preferredHeight;
            float containerHeight = storyText.rectTransform.rect.height;

            if (preferredHeight > containerHeight && storyText.fontSize > storyText.fontSizeMin)
            {
                storyText.fontSize = Mathf.Lerp(storyText.fontSize, storyText.fontSize - 0.5f, 0.5f);
            }

            yield return new WaitForSeconds(currentSpeed);
        }

        finishText = true;
        space.enabled = true;
        SpaceText.enabled = true;
    }

    private void OnEnable()
    {
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    private void OnSceneUnloaded(Scene scene)
    {
        audioSource.DOFade(1f, 2f).OnComplete(() =>
        {
            SoundManager.Instance.PauseBGM();
        });
    }

}