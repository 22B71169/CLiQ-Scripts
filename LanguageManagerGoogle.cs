using System.Collections.Generic;
using UnityEngine;
using System.IO;
using TMPro;
using UnityEngine.UI;

public class LanguageManagerGoogle : MonoBehaviour
{
    public static LanguageManagerGoogle Instance { get; private set; }
    public int CurrentLanguageIndex => (int)currentLanguage;

    [Header("Language Settings")]
    public SupportedLanguage currentLanguage = SupportedLanguage.Japanese;

    [System.Serializable]
    [Tooltip("Languages with specific fonts")]
    public class LanguageFontPair
    {
        public SupportedLanguage language;
        public TMP_FontAsset fontAsset;  // First font (primary)
        public TMP_FontAsset secondaryFontAsset;  // Second font (secondary)
    }

    [Header("Default Font")]
    public TMP_FontAsset defaultFont;

    public List<LanguageFontPair> languageFonts = new List<LanguageFontPair>();
    private Dictionary<string, LanguageFontPair> fontLookup = new Dictionary<string, LanguageFontPair>();

    private List<List<string>> rawCsvRows = new List<List<string>>();

    public delegate void OnLanguageChanged();
    public static event OnLanguageChanged LanguageChanged;

    public enum SupportedLanguage
    {
        Japanese,
        Korean,
        SimplifiedChinese,
        English,
        Dutch,
        French,
        German
    }

    public readonly Dictionary<SupportedLanguage, string> languageCodeMap = new Dictionary<SupportedLanguage, string>
    {
        { SupportedLanguage.Japanese, "ja" },
        { SupportedLanguage.Korean, "ko" },
        { SupportedLanguage.SimplifiedChinese, "zh-CN" },
        { SupportedLanguage.English, "en-GB" },
        { SupportedLanguage.Dutch, "nl" },
        { SupportedLanguage.French, "fr" },
        { SupportedLanguage.German, "de" }
    };

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Debug.LogWarning("Multiple instances of LanguageManagerGoogle detected.");
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        LoadCSV();
        BuildFontLookup();
        LanguageSelect.OnLanguageChange += HandleLanguageChange;
        LanguageChanged?.Invoke();
        Debug.Log("Language set to: " + currentLanguage + " (" + languageCodeMap[currentLanguage] + ")");
    }

    private void OnDestroy()
    {
        LanguageSelect.OnLanguageChange -= HandleLanguageChange;
    }

    private void HandleLanguageChange(int langIndex)
    {
        SoundManager.Instance.PlaySE(SESoundData.SE.Click);
        
        if (langIndex >= 0 && langIndex < System.Enum.GetValues(typeof(SupportedLanguage)).Length)
        {
            currentLanguage = (SupportedLanguage)langIndex;
            LanguageChanged?.Invoke();
            Debug.Log("Switched to language: " + currentLanguage);
        }
    }

    public string GetLocalizedTextByRow(int rowIndex)
    {
        if (rowIndex >= 0 && rowIndex < rawCsvRows.Count)
        {
            List<string> row = rawCsvRows[rowIndex];
            int languageColumnIndex = (int)currentLanguage;

            if (languageColumnIndex < row.Count)
            {
                string text = row[languageColumnIndex];
                string langCode = languageCodeMap[currentLanguage];

                if (langCode.StartsWith("ja") || langCode.StartsWith("zh"))
                {
                    text = text
                        .Replace('\uFF1F', '?')
                        .Replace('\uFF01', '!')
                        .Replace('\u3002', '。');
                }

                return text;
            }
        }

        return "[Missing Row]";
    }

     private void BuildFontLookup()
    {
        fontLookup.Clear();
        foreach (var pair in languageFonts)
        {
            if (languageCodeMap.TryGetValue(pair.language, out string langCode))
            {
                if (!fontLookup.ContainsKey(langCode))
                {
                    fontLookup.Add(langCode, pair);
                }
            }
            else
            {
                Debug.LogWarning($"Language code not found for enum: {pair.language}");
            }
        }
    }

    public TMP_FontAsset GetFontForCurrentLanguage(bool useSecondaryFont = false)
    {
        string langCode = languageCodeMap[currentLanguage];
        if (fontLookup.TryGetValue(langCode, out LanguageFontPair fontPair))
        {
            if (useSecondaryFont && fontPair.secondaryFontAsset != null)
            {
                return fontPair.secondaryFontAsset;  
            }

            return fontPair.fontAsset; 
        }

        return defaultFont;  
    }

    private void LoadCSV()
    {
        TextAsset csvFile = Resources.Load<TextAsset>("LocalizationData");
        if (csvFile == null)
        {
            Debug.LogError("Localization CSV file not found in Resources folder!");
            return;
        }

        rawCsvRows.Clear();

        string[] lines = csvFile.text.Split(new char[] { '\n' }, System.StringSplitOptions.RemoveEmptyEntries);
        //Debug.Log($"Loaded {lines.Length} lines from CSV.");

        if (lines.Length < 2)
        {
            Debug.LogError("CSV must contain at least a header and one row of data.");
            return;
        }

        string[] headerCols = lines[0].Trim().Split(',');
        if (headerCols.Length != languageCodeMap.Count)
        {
            Debug.LogWarning("Header column count doesn't match defined languages.");
        }

        for (int i = 1; i < lines.Length; i++)
        {
            string[] row = lines[i].Trim().Split(',');
            rawCsvRows.Add(new List<string>(row));
            //Debug.Log($"Row {i}: {string.Join(", ", row)}");
        }

       // Debug.Log($"Loaded {rawCsvRows.Count} text rows from CSV.");
    }
}
