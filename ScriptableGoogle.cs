using System.Collections.Generic;
using UnityEngine;
using System.IO;
using TMPro;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Google Test", menuName = "Translation")]
public class ScriptableGoogle : ScriptableObject
{
    [Header("List field name")]
    public List<strings> Strings = new List<strings>();
}

[System.Serializable]
public class strings
{
    [Header("Filter identifier")]
    public string identifier;
    [Header("String field name")]
    [TextArea]
    public string string1;
}