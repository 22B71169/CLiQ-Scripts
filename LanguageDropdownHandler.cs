using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LanguageDropdownHandler : MonoBehaviour
{
    [Header("Dropdown Component")]
    public TMP_Dropdown languageDropdown;

    private LanguageManagerGoogle languageManager;

    private void Awake()
    {
        // Find the LanguageManager in the scene
        languageManager = LanguageManagerGoogle.Instance;
        if (languageManager == null)
        {
            Debug.LogError("LanguageManagerGoogle not found in the scene.");
            enabled = false;
            return;
        }

        // Find or assign the dropdown
        if (languageDropdown == null)
            languageDropdown = GetComponent<TMP_Dropdown>();

        if (languageDropdown == null)
        {
            Debug.LogError("TMP_Dropdown component is not assigned or found.");
            enabled = false;
            return;
        }

        SetupDropdown();
    }

    private void SetupDropdown()
    {
        // Populate dropdown with localized language names
        languageDropdown.ClearOptions();
        List<string> options = new List<string>();

        Dictionary<LanguageManagerGoogle.SupportedLanguage, string> languageDisplayNames = new Dictionary<LanguageManagerGoogle.SupportedLanguage, string>
        {
            { LanguageManagerGoogle.SupportedLanguage.Japanese, "<font=\"NotoSansJP-Black SDF NHK\">日本語</font>"},
            { LanguageManagerGoogle.SupportedLanguage.Korean, "<font=\"NotoSansKR-Regular SDF_VersionC_Bold\">한국어</font>"},
            { LanguageManagerGoogle.SupportedLanguage.SimplifiedChinese, "<font=\"NotoSansSC-Regular SDF BOLD\">简体中文</font>"},
            { LanguageManagerGoogle.SupportedLanguage.English, "<font=\"NotoSansJP-Black SDF NHK\">English</font>" },
            { LanguageManagerGoogle.SupportedLanguage.Dutch, "<font=\"NotoSansJP-Black SDF NHK\">Nederlands</font>" },
            { LanguageManagerGoogle.SupportedLanguage.French, "<font=\"NotoSansJP-Black SDF NHK\">français</font>" },
            { LanguageManagerGoogle.SupportedLanguage.German, "<font=\"NotoSansJP-Black SDF NHK\">Deutsch</font>" }
        };

        foreach (LanguageManagerGoogle.SupportedLanguage lang in System.Enum.GetValues(typeof(LanguageManagerGoogle.SupportedLanguage)))
        {
            if (languageDisplayNames.TryGetValue(lang, out string displayName))
                options.Add(displayName);
            else
                options.Add(lang.ToString());
        }

        languageDropdown.AddOptions(options);
        languageDropdown.value = languageManager.CurrentLanguageIndex;
        languageDropdown.RefreshShownValue();

        // Bind dropdown change event
        languageDropdown.onValueChanged.AddListener(OnDropdownValueChanged);
    }

    private void OnDropdownValueChanged(int index)
    {
        if (languageManager != null)
        {
            // Call the handler in LanguageManager
            languageManager.SendMessage("HandleLanguageChange", index, SendMessageOptions.DontRequireReceiver);
        }
    }

    private void OnDestroy()
    {
        if (languageDropdown != null)
            languageDropdown.onValueChanged.RemoveListener(OnDropdownValueChanged);
    }
}
