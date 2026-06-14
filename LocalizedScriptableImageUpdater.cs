using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

[ExecuteAlways]
public class LocalizedScriptableImageUpdater : MonoBehaviour
{
    [Serializable]
    public class LocalizedEntryData
    {
        [Tooltip("Language Index to Sprite mapping")]
        public List<Sprite> languageSprites = new List<Sprite>(); // List of sprites for each language index

        [Tooltip("Filter to match specific element in list (leave empty for direct field update)")]
        public string filter = ""; // the filter is the "identifier" that says which element has to be updated

        [Tooltip("Name of the list field in the ScriptableObject | if empty = not in a list")]
        public string listFieldName = ""; // the name that the list has that the sprite is put in

        [Tooltip("Name of the string field to update")]
        public string stringFieldName = "Slide"; // Default field name to update if not specified
    }

    [Serializable]
    public class ScriptableLocalizationGroup
    {
        [Tooltip("The scriptable object you want to localize")]
        public ScriptableObject scriptable;

        [Tooltip("List of sprite fields to translate")]
        public List<LocalizedEntryData> entries = new List<LocalizedEntryData>();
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

        int langIndex = LanguageManagerGoogle.Instance?.CurrentLanguageIndex ?? 0; // Use the language index

        foreach (var group in scriptableGroups)
        {
            if (group.scriptable == null) continue;

            foreach (var entry in group.entries)
            {
                // Check if the language index is within bounds
                if (langIndex >= 0 && langIndex < entry.languageSprites.Count)
                {
                    Sprite sprite = entry.languageSprites[langIndex];

                    // Apply filter if necessary
                    if (string.IsNullOrEmpty(entry.filter) && string.IsNullOrEmpty(entry.listFieldName))
                    {
                        UpdateSpriteInScriptable(group.scriptable, sprite, entry.listFieldName, entry.stringFieldName);
                    }
                    else if (!string.IsNullOrEmpty(entry.listFieldName))
                    {
                        // Populate list field with sprites
                        PopulateListWithSprite(group.scriptable, entry.listFieldName, sprite, entry.filter, entry.stringFieldName);
                    }
                    else
                    {
                        // Apply filter logic for direct field update
                        if (FilterMatches(group.scriptable, entry.filter))
                        {
                            UpdateSpriteInScriptable(group.scriptable, sprite, entry.listFieldName, entry.stringFieldName);
                        }
                        else
                        {
                            Debug.LogWarning($"Filter '{entry.filter}' did not match for {group.scriptable.name}.");
                        }
                    }
                }
                else
                {
                    Debug.LogWarning($"No sprite assigned for language index '{langIndex}' in {group.scriptable.name}.");
                }
            }
        }
    }

    private bool FilterMatches(ScriptableObject scriptable, string filter)
    {
        // Filter matching logic based on 'identifier'
        FieldInfo identifierField = scriptable.GetType().GetField("identifier", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        if (identifierField != null)
        {
            string identifierValue = identifierField.GetValue(scriptable) as string;
            return !string.IsNullOrEmpty(identifierValue) && identifierValue.Equals(filter, StringComparison.OrdinalIgnoreCase);
        }
        return false;
    }

    private void UpdateSpriteInScriptable(ScriptableObject scriptable, Sprite sprite, string listFieldName, string stringFieldName)
    {

        if (string.IsNullOrEmpty(listFieldName))
        {
            // No list, just update the direct field
            FieldInfo fieldInfo_A = scriptable.GetType().GetField(stringFieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            
            if (fieldInfo_A != null && fieldInfo_A.FieldType == typeof(Sprite))
            {
                fieldInfo_A.SetValue(scriptable, sprite);
                //Debug.Log($"Updated sprite for field '{stringFieldName}' in {scriptable.name}.");
            }
            else
            {
                Debug.LogWarning($"Field '{stringFieldName}' not found or is not of type Sprite in {scriptable.name}.");
            }
        }
        // Use reflection to update the sprite in the correct field
        FieldInfo fieldInfo = scriptable.GetType().GetField(listFieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

        if (fieldInfo != null)
        {
            // Check if it's a List<>
            if (fieldInfo.FieldType.IsGenericType && fieldInfo.FieldType.GetGenericTypeDefinition() == typeof(List<>))
            {
                IList list = fieldInfo.GetValue(scriptable) as IList;
                if (list != null)
                {
                    // Iterate through the list and update the field (specified by stringFieldName)
                    foreach (var item in list)
                    {
                        FieldInfo slideField = item.GetType().GetField(stringFieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (slideField != null && slideField.FieldType == typeof(Sprite))
                        {
                            slideField.SetValue(item, sprite);
                            Debug.Log($"Updated sprite for list element in {scriptable.name}.");
                        }
                    }
                }
                else
                {
                    Debug.LogWarning($"List in '{listFieldName}' is null in {scriptable.name}.");
                }
            }
            else
            {
                // If the field isn't a list, we can update it directly
                FieldInfo field = fieldInfo.GetValue(scriptable).GetType().GetField(stringFieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (field != null && field.FieldType == typeof(Sprite))
                {
                    field.SetValue(fieldInfo.GetValue(scriptable), sprite);
                    Debug.Log($"Updated sprite for field '{stringFieldName}' in {scriptable.name}.");
                }
            }
        }
        else
        {
            //Debug.LogWarning($"Field '{listFieldName}' not found in {scriptable.name}.");
        }
    }

    private void PopulateListWithSprite(ScriptableObject scriptable, string listFieldName, Sprite sprite, string filter, string stringFieldName)
    {
        // Get the list field from the ScriptableObject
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

        // Find the correct element in the list based on the filter
        foreach (var item in list)
        {
            FieldInfo identifierField = item.GetType().GetField("identifier", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (identifierField != null)
            {
                string identifierValue = identifierField.GetValue(item) as string;
                if (identifierValue == filter)
                {
                    FieldInfo field = item.GetType().GetField(stringFieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    if (field != null && field.FieldType == typeof(Sprite))
                    {
                        field.SetValue(item, sprite);
                        //Debug.Log($"Updated sprite for list element with identifier '{filter}' in {scriptable.name}.");
                    }
                    return;
                }
            }
        }

        Debug.LogWarning($"No matching element found with filter '{filter}' in list '{listFieldName}' of {scriptable.name}.");
    }
}
