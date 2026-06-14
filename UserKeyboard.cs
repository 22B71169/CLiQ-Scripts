using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public enum KeyboardState
{
    Typing,
    Confirming,
    Locked
}

public class UserKeyboard : MonoBehaviour
{
    public TMP_Text inputDisplay;
    public TMP_Text finalOutputDisplay;
    public List<Button> keys = new List<Button>(); // Buttons A-Z, Enter, Backspace
    public GameObject Menu;

    private string currentInput = "";
    private LanguageManagerGoogle languagemanagergoogle;

    private int rowIndex = 63;
    private int rowIndex2 = 64;
    private int rowIndex3 = 65;
    private int rowIndex4 = 66;
    private string welcometext;

    private KeyboardState state = KeyboardState.Typing;
    private bool hasSubmittedName = false;
    private string submittedName = "";

    public Button randomButton;
    public List<GameObject> objectsToDisableOnSubmit = new List<GameObject>();

    private List<string> randomNames = new List<string>()
    {
        "Emma","Liam","Noah","Mila","Sven","Jens","Lara","Finn","Elin","Anke",
        "Marie","Lucas","Hugo","Paul","Otto","Rolf","Clara","Luca","Fynn","Nina",
        "Yuki","Sora","Rina","Kaito","Ren","Mina","Akio","Hana","Tomo","Yuna",
        "Min","Jin","Hye","Seo","Dae","Joo","Soo","Eun","Jin","Yoon",
        "Li","Mei","Chen","Hao","Fang","Wei","Lin","Yan","Jun","Lei",
        "Elsa","Sofie","Jules","Noel","Léa","Éric","Jean", "René","Axel",
        "Erik","Otis","Hans","Lies","Koen","Bram","Tess","Rik","Saar","Jorn",
        "June","Evan","Ivy","Alex","Zoe","Max","Rose","John","Owen","Mark",
        "Yui","Riku","Saki","Kazu","Aoi","Mio","Hiro","Taka","Nori","Ryo",
        "Min","Jae","Kyun","Hyun","Su","Bin","Won","Tae","Ha","Ri",
        "Bo","An","Fei","Kai","Zhu","Lin","Qin","Tao","Lei","Yu",
        "Jade","Liam","Noah","Ella","Léon","Paul","Éva","Axel","Mila","Sven","Naomi", "Mami", "Yuna"
    };

    void Start()
    {
        if (randomButton != null)
        {
            randomButton.onClick.AddListener(RandomizeName);
        }

        languagemanagergoogle = FindObjectOfType<LanguageManagerGoogle>();
        LanguageManagerGoogle.LanguageChanged += UpdateFont;

        if (GameMan.Instance != null && !string.IsNullOrEmpty(GameMan.Instance.PlayerName))
        {
            Debug.Log("GameMan already has a player name: " + GameMan.Instance.PlayerName);
            LoadSubmittedName(GameMan.Instance.PlayerName);
            SetObjectsToDisable(false); // Fade them in
        }
        else
        {
            Debug.Log("GameMan does not have a player name yet, waiting for user input.");
            welcometext = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(rowIndex);
            finalOutputDisplay.text = welcometext;
            SetObjectsToDisable(true); // Hide them
        }

        for (int i = 0; i < keys.Count; i++)
        {
            int index = i;
            keys[i].onClick.AddListener(() => OnKeyClick(index));

            Navigation nav = keys[i].navigation;
            nav.mode = Navigation.Mode.None;
            keys[i].navigation = nav;
        }

        UpdateFont(); // Initial font and text setup
    }

    public void LoadSubmittedName(string name)
    {
        submittedName = name;
        hasSubmittedName = true;

        if (finalOutputDisplay != null)
        {
            welcometext = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(rowIndex);
            finalOutputDisplay.text = "Hello!" + " " + submittedName;
        }

        currentInput = "";
        inputDisplay.text = "";
        Menu.SetActive(false);
    }

    void RandomizeName()
    {
        if (state != KeyboardState.Typing || randomNames.Count == 0) return;

        int randomIndex = Random.Range(0, randomNames.Count);
        currentInput = randomNames[randomIndex].ToUpper();
        inputDisplay.text = currentInput;
    }

    void Update()
    {
        if (state == KeyboardState.Locked) return;

        if (state == KeyboardState.Confirming)
        {
            if (Input.GetKeyDown(KeyCode.Return)) OnKeyClick(26);
            if (Input.GetKeyDown(KeyCode.Backspace) || Input.GetKeyDown(KeyCode.Delete)) OnKeyClick(27);
            return;
        }

        for (KeyCode k = KeyCode.A; k <= KeyCode.Z; k++)
        {
            if (Input.GetKeyDown(k))
            {
                int index = k - KeyCode.A;
                OnKeyClick(index);
            }
        }

        if (Input.GetKeyDown(KeyCode.Backspace) || Input.GetKeyDown(KeyCode.Delete)) OnKeyClick(27);
        if (Input.GetKeyDown(KeyCode.Return)) OnKeyClick(26);
    }

    void OnKeyClick(int index)
    {
        if (state == KeyboardState.Locked) return;

        switch (state)
        {
            case KeyboardState.Typing:
                HandleTypingInput(index);
                break;

            case KeyboardState.Confirming:
                HandleConfirmationInput(index);
                break;
        }
    }

    void HandleTypingInput(int index)
    {
        if (index >= 0 && index <= 25)
        {
            if (currentInput.Length < 5)
            {
                currentInput += ((char)('A' + index)).ToString();
                inputDisplay.text = currentInput;
            }
            else
            {
                string warning = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(rowIndex2);
                StartCoroutine(ShowTemporaryMessage(warning, 1f));
            }
        }
        else if (index == 26)
        {
            if (currentInput.Length == 0)
            {
                string noInputMsg = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(rowIndex4);
                StartCoroutine(ShowTemporaryMessage(noInputMsg, 1.5f));
            }
            else
            {
                StartCoroutine(EnterConfirmationState());
            }
        }
        else if (index == 27)
        {
            if (currentInput.Length > 0)
            {
                currentInput = currentInput.Substring(0, currentInput.Length - 1);
                inputDisplay.text = currentInput;
            }
        }
    }

    void HandleConfirmationInput(int index)
    {
        if (index == 26)
        {
            StartCoroutine(SubmitInput());
        }
        else if (index == 27)
        {
            StartCoroutine(ExitConfirmationState());
        }
    }

    IEnumerator EnterConfirmationState()
    {
        state = KeyboardState.Locked;

        string confirmMsg = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(rowIndex3);
        inputDisplay.text = confirmMsg.Replace("...", FormatInput(currentInput));

        SetKeyVisibility(false);
        keys[26].gameObject.SetActive(true);
        keys[27].gameObject.SetActive(true);

        yield return new WaitForSeconds(0.2f);
        state = KeyboardState.Confirming;
    }

    IEnumerator ExitConfirmationState()
    {
        state = KeyboardState.Locked;

        inputDisplay.text = currentInput;
        SetKeyVisibility(true);

        yield return new WaitForSeconds(0.2f);
        state = KeyboardState.Typing;
    }

    IEnumerator SubmitInput()
    {
        state = KeyboardState.Locked;

        submittedName = FormatInput(currentInput);
        Debug.Log("Submitted: " + submittedName);

        if (finalOutputDisplay != null)
            finalOutputDisplay.text = "Hello!" + " " + submittedName;

        hasSubmittedName = true;

        if (GameMan.Instance != null)
        {
            GameMan.Instance.SetPlayer(submittedName);
        }

        currentInput = "";
        inputDisplay.text = "";
        Menu.SetActive(false);

        SetObjectsToDisable(false); // fade in UI

        yield return ExitConfirmationState();
    }

    IEnumerator ShowTemporaryMessage(string message, float duration)
    {
        state = KeyboardState.Locked;

        string cachedInput = currentInput;
        inputDisplay.text = message;

        yield return new WaitForSeconds(duration);

        inputDisplay.text = cachedInput;
        state = KeyboardState.Typing;
    }

    void SetKeyVisibility(bool lettersVisible)
    {
        for (int i = 0; i <= 25; i++)
            keys[i].gameObject.SetActive(lettersVisible);

        keys[26].gameObject.SetActive(true);
        keys[27].gameObject.SetActive(true);
    }

    string FormatInput(string input)
    {
        if (string.IsNullOrEmpty(input)) return "";
        if (input.Length == 1) return input.ToUpper();
        return char.ToUpper(input[0]) + input.Substring(1).ToLower();
    }

    void UpdateFont()
    {
        if (languagemanagergoogle == null) return;

        TMP_FontAsset fontToUse = languagemanagergoogle.GetFontForCurrentLanguage(true);
        TMP_FontAsset fontToUse2 = languagemanagergoogle.GetFontForCurrentLanguage(false);

        if (finalOutputDisplay != null)
        {
            finalOutputDisplay.font = fontToUse2;
        }

        if (inputDisplay != null)
        {
            inputDisplay.font = fontToUse;

            // Update inputDisplay text according to current keyboard state
            switch (state)
            {
                case KeyboardState.Typing:
                    inputDisplay.text = currentInput;
                    break;

                case KeyboardState.Confirming:
                    string confirmMsg = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(rowIndex3);
                    inputDisplay.text = confirmMsg.Replace("...", FormatInput(currentInput));
                    break;

                case KeyboardState.Locked:
                    // Keep current display as is
                    break;
            }
        }

        welcometext = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(rowIndex);

        if (hasSubmittedName)
        {
            finalOutputDisplay.text = "Hello!" + " " + submittedName;
        }
        else
        {
            finalOutputDisplay.text = welcometext;
        }
    }

    void SetObjectsToDisable(bool show)
    {
        foreach (GameObject obj in objectsToDisableOnSubmit)
        {
            if (obj == null) continue;

            CanvasGroup cg = obj.GetComponent<CanvasGroup>();
            if (cg == null)
                cg = obj.AddComponent<CanvasGroup>();

            if (show)
            {
                obj.SetActive(false);
                cg.alpha = 0f;
                cg.interactable = false;
                cg.blocksRaycasts = false;
            }
            else
            {
                StartCoroutine(FadeInCanvasGroup(cg, 0.5f));
            }
        }
    }

    IEnumerator FadeInCanvasGroup(CanvasGroup canvasGroup, float duration)
    {
        canvasGroup.gameObject.SetActive(true);
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Clamp01(elapsed / duration);
            yield return null;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    private void OnDestroy()
    {
        LanguageManagerGoogle.LanguageChanged -= UpdateFont;
    }
}
