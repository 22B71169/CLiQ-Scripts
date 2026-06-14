using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlaceholderTag : MonoBehaviour
{
    public TMP_Text rankText;
    public TMP_Text correctText;
    public TMP_Text wrongText;
    public TMP_Text modeText;

    public void UpdatePlaceholderTexts(string newText)
    {
        if (rankText != null) rankText.text = newText;
        if (correctText != null) correctText.text = newText;
        if (wrongText != null) wrongText.text = newText;
        if (modeText != null) modeText.text = newText;
    }
}
