using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

[ExecuteAlways]
public class LocalizedScriptableUpdater : MonoBehaviour
{
    [Serializable]
    public class LocalizedEntryData
    {
        [Tooltip("CSV file name for localization (must be in the Resources folder)")]
        public string csvFileName = ""; // For example: "TutorialData"

        [Tooltip("Name of the list field in the ScriptableObject | if empty = not in a list")]
        public string listFieldName = ""; //the name that the list has that the string is put in, in case it not nested you can leave this empty

        [Tooltip("Name of the string field in the list element or scriptable object")]
        public string stringFieldName = "string1"; //the name of the string that you want to update

        [Tooltip("Line index in the CSV file to use (0 = first data row)")]
        public int lineIndex = 0; //the line index of the csv file that you want to use 

        [Tooltip("Filter to match specific element in list (leave empty for direct field update)")]
        public string filter = ""; // the filter is the "indentifier" that says which element has to be updates (don't forget to add "public string identifier;" in the element class)
    }

    [Serializable]
    public class ScriptableLocalizationGroup
    {
        [Tooltip("the scriptable object you want to localize")]
        public ScriptableObject scriptable; // the scriptable object with the field 

        [Tooltip("field to translate")]
        public List<LocalizedEntryData> entries = new List<LocalizedEntryData>(); // the list of fields that you want to localize in the scriptable object
    }

    [Tooltip("List of ScriptableObjects")]
    public List<ScriptableLocalizationGroup> scriptableGroups = new List<ScriptableLocalizationGroup>();

    private void OnEnable()
    {
        LanguageManagerGoogle.LanguageChanged += PopulateScriptableLists;
        PopulateScriptableLists();
    }

    private void OnDisable()
    {
        LanguageManagerGoogle.LanguageChanged -= PopulateScriptableLists;
    }

    private void OnValidate()
    {
        PopulateScriptableLists();
    }

    private void PopulateScriptableLists()
    {
        if (LanguageManagerGoogle.Instance == null)
            return;

        foreach (var group in scriptableGroups)
        {
            if (group.scriptable == null) continue;

            foreach (var entry in group.entries)
            {
                if (string.IsNullOrEmpty(entry.csvFileName)) continue;

                TextAsset csv = Resources.Load<TextAsset>(entry.csvFileName);
                if (csv == null)
                {
                    Debug.LogWarning($"CSV file '{entry.csvFileName}' not found in Resources.");
                    continue;
                }

                if (string.IsNullOrEmpty(entry.listFieldName))
                {
                    PopulateDirectFieldFromCSV(group.scriptable, csv, entry.lineIndex, entry.stringFieldName);
                }
                else
                {
                    PopulateListFromCSV(group.scriptable, csv, entry.lineIndex, entry.filter, entry.listFieldName, entry.stringFieldName);
                }
            }
        }
    }

    private void PopulateDirectFieldFromCSV(ScriptableObject scriptable, TextAsset csv, int lineIndex, string stringFieldName)
    {
        string[] lines = csv.text.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
        if (lineIndex + 1 >= lines.Length)
        {
            Debug.LogWarning($"Line index {lineIndex} is out of bounds for CSV file '{csv.name}'.");
            return;
        }

        string delimiter = csvConfig.GetDelimiter(csv.name);
        string[] columns = lines[lineIndex + 1].Split(new[] { delimiter }, StringSplitOptions.None);
        int langIndex = LanguageManagerGoogle.Instance?.CurrentLanguageIndex ?? 0;

        if (langIndex >= columns.Length)
        {
            Debug.LogWarning($"Language index {langIndex} exceeds available columns in CSV file '{csv.name}'.");
            return;
        }

        string localizedText = columns[langIndex].Trim();

        FieldInfo stringField = scriptable.GetType().GetField(stringFieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        if (stringField != null && stringField.FieldType == typeof(string))
        {
            stringField.SetValue(scriptable, localizedText);
            Debug.Log($"Updated direct field '{stringFieldName}' in {scriptable.name}.");
        }
        else
        {
            Debug.LogWarning($"Field '{stringFieldName}' not found or not a string in {scriptable.name}.");
        }
    }

    private void PopulateListFromCSV(ScriptableObject scriptable, TextAsset csv, int lineIndex, string filter, string listFieldName, string stringFieldName)
    {
        string[] lines = csv.text.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length < 2)
        {
            Debug.LogWarning($"CSV file '{csv.name}' does not contain enough rows.");
            return;
        }

        FieldInfo listField = scriptable.GetType().GetField(listFieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        if (listField == null || !listField.FieldType.IsGenericType || listField.FieldType.GetGenericTypeDefinition() != typeof(List<>))
        {
            Debug.LogWarning($"Field '{listFieldName}' is not a valid list in {scriptable.name}.");
            return;
        }

        IList list = listField.GetValue(scriptable) as IList;
        if (list == null)
        {
            list = (IList)Activator.CreateInstance(listField.FieldType);
            listField.SetValue(scriptable, list);
        }

        Type listElementType = listField.FieldType.GetGenericArguments()[0];

        if (lineIndex + 1 >= lines.Length)
        {
            Debug.LogWarning($"Line index {lineIndex} is out of bounds for CSV file '{csv.name}'.");
            return;
        }

        string delimiter = csvConfig.GetDelimiter(csv.name);
        string[] columns = lines[lineIndex + 1].Split(new[] { delimiter }, StringSplitOptions.None);
        int langIndex = LanguageManagerGoogle.Instance?.CurrentLanguageIndex ?? 0;

        if (langIndex >= columns.Length)
        {
            Debug.LogWarning($"Language index {langIndex} exceeds available columns in CSV file '{csv.name}'.");
            return;
        }

        string localizedText = columns[langIndex].Trim();
        object targetElement = null;

        foreach (var item in list)
        {
            FieldInfo identifierField = listElementType.GetField("identifier", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (identifierField != null && (identifierField.GetValue(item) as string) == filter)
            {
                targetElement = item;
                break;
            }
        }

        if (targetElement != null)
        {
            FieldInfo stringField = listElementType.GetField(stringFieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (stringField != null && stringField.FieldType == typeof(string))
            {
                stringField.SetValue(targetElement, localizedText);
                //Debug.Log($"Updated element with identifier '{filter}' in {scriptable.name}.");
            }
            else
            {
                Debug.LogWarning($"Field '{stringFieldName}' not found or not a string in list element.");
            }
        }
        else
        {
            Debug.LogError($"Filter '{filter}' did not match any element in list '{listFieldName}' of {scriptable.name}.");
        }
    }
}
