using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ModeButton : MonoBehaviour
{
    public Button easyModeButton;
    public Button hardModeButton;
    public TextMeshProUGUI easyButtonText;
    public TextMeshProUGUI hardButtonText;
    public GameObject hardRayCastBlock; 
    public GameObject easyRayCastBlock;

    public Sprite SelectedSprite;
    public Sprite UnselectedSprite;

    private string hardText;
    private string easyText;

    private LanguageManagerGoogle languagemanagergoogle;

    private bool initialized = false;

    void Awake()
    {
        //DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        GameMan.Instance.Hard = false;
        LoadTexts();
        ApplyButtonVisuals();

        easyModeButton.onClick.AddListener(SetEasyMode);
        hardModeButton.onClick.AddListener(SetHardMode);
    }

    void Update()
    {
        if (!initialized)
        {
            initialized = TryInitialize();
        }

        if (languagemanagergoogle == null)
        {
            languagemanagergoogle = FindObjectOfType<LanguageManagerGoogle>();
            if (languagemanagergoogle != null)
                LanguageManagerGoogle.LanguageChanged += UpdateFont;
        }
    }

    private bool TryInitialize()
    {
        FindUITextReferences();

        if (easyButtonText == null || hardButtonText == null)
            return false;

        LoadTexts();
        ApplyButtonVisuals();
        return true;
    }

    private void UpdateFont()
    {
        if (languagemanagergoogle == null)
            languagemanagergoogle = FindObjectOfType<LanguageManagerGoogle>();

        if (easyButtonText != null)
            easyButtonText.font = languagemanagergoogle.GetFontForCurrentLanguage(true);

        if (hardButtonText != null)
            hardButtonText.font = languagemanagergoogle.GetFontForCurrentLanguage(true);

        easyButtonText.ForceMeshUpdate();
        hardButtonText.ForceMeshUpdate();
    }

    private void OnDestroy()
    {
        LanguageManagerGoogle.LanguageChanged -= UpdateFont;
        LanguageManagerGoogle.LanguageChanged -= LoadTexts;
    }

    private void OnEnable()
    {
        LanguageManagerGoogle.LanguageChanged += LoadTexts;
        StartCoroutine(DelayedInit());
    }

    private IEnumerator DelayedInit()
    {
        yield return null;

        LoadTexts();
        ApplyButtonVisuals();
    }


    private void OnDisable()
    {
        LanguageManagerGoogle.LanguageChanged -= LoadTexts;
    }

    private void LoadTexts()
    {
        FindUITextReferences();

        easyText = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(45);
        hardText = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(46);

        if (easyButtonText != null) easyButtonText.text = easyText;
        if (hardButtonText != null) hardButtonText.text = hardText;

        UpdateFont();
    }
    
    private void FindUITextReferences()
    {
        if (easyButtonText == null)
        {
            GameObject easyTextObj = GameObjectFinder.FindInactive("EasyButtonText"); // Replace with actual name
            if (easyTextObj != null)
                easyButtonText = easyTextObj.GetComponent<TextMeshProUGUI>();
        }

        if (hardButtonText == null)
        {
            GameObject hardTextObj = GameObjectFinder.FindInactive("HardButtonText"); // Replace with actual name
            if (hardTextObj != null)
                hardButtonText = hardTextObj.GetComponent<TextMeshProUGUI>();
        }
    }

    private void SetEasyMode()
    {
        if (GameMan.Instance.Hard == false)
            return;

        GameMan.Instance.Hard = false;

        SoundManager.Instance.PlaySE(SESoundData.SE.Click);
        ApplyButtonVisuals();
        Debug.Log("Easy mode set");
    }

    private void SetHardMode()
    {
        if (GameMan.Instance.Hard == true)
            return; 

        GameMan.Instance.Hard = true;

        SoundManager.Instance.PlaySE(SESoundData.SE.Click);
        ApplyButtonVisuals();
        Debug.Log("Hard mode set");
    }

    private void ApplyButtonVisuals()
    {
        bool isHard = GameMan.Instance.Hard;

        if (easyModeButton.image != null)
            easyModeButton.image.sprite = isHard ? UnselectedSprite : SelectedSprite;

        if (easyRayCastBlock != null)
            easyRayCastBlock.gameObject.SetActive(!isHard); 

        if (hardModeButton.image != null)
            hardModeButton.image.sprite = isHard ? SelectedSprite : UnselectedSprite;

        if (hardRayCastBlock != null)
            hardRayCastBlock.gameObject.SetActive(isHard); 
    }
}
