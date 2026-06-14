using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    [Header("Assign in Inspector")]
    [SerializeField] private GameObject pausePanel;           // The whole pause UI panel (♦ PauseImage)
    [SerializeField] private Button resumeButton;            // Resume Button
    [SerializeField] private TextMeshProUGUI resumeText;     // TMP on Resume Button
    [SerializeField] private Button quitButton;              // Quit Button
    [SerializeField] private TextMeshProUGUI quitText;       // TMP on Quit Button
    [SerializeField] private TextMeshProUGUI pausingText;    // TMP for "Paused" text

    private void OnEnable()
    {
        LanguageManagerGoogle.LanguageChanged += OnLanguageChanged;
    }

    private void OnDisable()
    {
        LanguageManagerGoogle.LanguageChanged -= OnLanguageChanged;
    }

    private void Start()
    {
        // Hook up buttons
        if (resumeButton != null)
        {
            resumeButton.onClick.RemoveAllListeners();
            resumeButton.onClick.AddListener(Resume_Pressed);
        }

        if (quitButton != null)
        {
            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(Quit_Pressed);
        }

        UpdateAllFontsAndTexts();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PauseChanger();
        }
    }

    private void OnLanguageChanged()
    {
        UpdateAllFontsAndTexts();
    }

    private void UpdateAllFontsAndTexts()
    {
        if (LanguageManagerGoogle.Instance == null) return;

        var font = LanguageManagerGoogle.Instance.GetFontForCurrentLanguage(false);

        if (resumeText != null)
        {
            resumeText.text = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(14);
            resumeText.font = font;
        }

        if (quitText != null)
        {
            quitText.text = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(12);
            quitText.font = font;
        }

        if (pausingText != null)
        {
            pausingText.text = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(13);
            pausingText.font = font;
        }
    }

    public void PauseChanger()
    {
        Time.timeScale = (Time.timeScale == 1f) ? 0f : 1f;
        if (pausePanel != null)
            pausePanel.SetActive(!pausePanel.activeSelf);
    }

    public void Resume_Pressed()
    {
        PauseChanger();
    }

    public void Quit_Pressed()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
