using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class LocalizedText : MonoBehaviour
{
    [System.Serializable]
    public class LocalizedEntry
    {
        [Tooltip("Text to localize")]
        public TMP_Text textComponent;

        [Tooltip("Row index. On which row can you find the text?, be aware that the first line indicating the language is ignored and the second line with the first data is returned as 0")]
        public int rowIndex;

        [Tooltip("CSV file specific to this entry")]
        public string csvFileName = "";
        public bool useSecondaryFont = false; 

        [Tooltip("If true, the text size will NOT be adjusted automatically.")]
        public bool disableAutoSize = false; 
    }

    [Tooltip("List of all the text that has to be localized")]
    public List<LocalizedEntry> localizedEntries = new List<LocalizedEntry>();

    private void OnEnable()
    {
        LanguageManagerGoogle.LanguageChanged += UpdateTexts;
        UpdateTexts();
    }

    private void OnDisable()
    {
        LanguageManagerGoogle.LanguageChanged -= UpdateTexts;
    }

    private void UpdateTexts()
    {
        foreach (var entry in localizedEntries)
        {
            if (entry.textComponent == null)
                continue;

            string localizedText = "";

            // Load text from CSV 
            if (!string.IsNullOrEmpty(entry.csvFileName))
            {
                TextAsset csv = Resources.Load<TextAsset>(entry.csvFileName);
                if (csv != null)
                {
                    localizedText = GetLocalizedTextFromCSV(csv, entry.rowIndex);
                }
                else
                {
                    Debug.LogWarning($"CSV file '{entry.csvFileName}' not found in Resources folder.");
                }
            }
            else if (LanguageManagerGoogle.Instance != null)
            {
                localizedText = LanguageManagerGoogle.Instance.GetLocalizedTextByRow(entry.rowIndex);
            }

            entry.textComponent.text = localizedText;

            if (!entry.disableAutoSize)
            {
                AdjustFontSize(entry.textComponent);
            }

            // Set the correct font for the current language
            if (LanguageManagerGoogle.Instance != null)
            {
                TMP_FontAsset font = LanguageManagerGoogle.Instance.GetFontForCurrentLanguage(entry.useSecondaryFont);
                if (font != null)
                {
                    entry.textComponent.font = font;
                }

                if (font == null || font.material == null)
                {
                    Debug.LogError("Font or its material is null for language: " + LanguageManagerGoogle.Instance.currentLanguage);
                    return;
                }
            }
        }
    }
    private void AdjustFontSize(TMP_Text textComponent)
    {
        float originalFontSize = textComponent.fontSize;

        float preferredWidth = textComponent.preferredWidth;
        float preferredHeight = textComponent.preferredHeight;

        float widthRatio = textComponent.rectTransform.rect.width / preferredWidth;
        float heightRatio = textComponent.rectTransform.rect.height / preferredHeight;

        float scaleFactor = Mathf.Min(widthRatio, heightRatio);

        float textLengthFactor = Mathf.Clamp01(textComponent.text.Length / 150f); 

        float finalScale = Mathf.Min(scaleFactor, 1f - textLengthFactor * 0.35f); 

        if (finalScale < 1f)
        {
            textComponent.fontSize = Mathf.Max(originalFontSize * finalScale, originalFontSize * 0.85f);
        }
        else
        {
            textComponent.fontSize = originalFontSize;
        }
    }


   private string GetLocalizedTextFromCSV(TextAsset csv, int row)
    {
        if (csv == null)
            return "";

        string[] lines = csv.text.Split(new[] { '\n' }, System.StringSplitOptions.RemoveEmptyEntries);

        if (row < 0 || row >= lines.Length)
            return "";

        string delimiter = csvConfig.GetDelimiter(csv.name);

        string[] columns = lines[row].Split(new[] { delimiter }, System.StringSplitOptions.None);

        int langIndex = LanguageManagerGoogle.Instance?.CurrentLanguageIndex ?? 0;

        return langIndex < columns.Length ? columns[langIndex].Trim().Replace("\\n", "\n") : "";
    }

}
