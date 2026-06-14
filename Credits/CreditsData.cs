using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Credits", menuName = "Credits Data")]
public class CreditsData : ScriptableObject
{
    [Header("Filter identifier")]
    public string identifier;  //これは 「new language system」が機能するために使用される。

    [Header("Credits Image")]
    public Sprite creditsImage;
}
