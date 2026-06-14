using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ToggleObject1 : MonoBehaviour
{
    public GameObject Language; 
    public GameObject OtherLanguage; 
    public Button DeactivateLanguage;
    public Button LanguageButton; 
    public Button OtherLanguageButton;

    public void Update()
    {
        DeactivateLanguage.onClick.AddListener(OnButtonAClicked);
        LanguageButton.onClick.AddListener(TurnOn);
        OtherLanguageButton.onClick.AddListener(TurnOtherOff);
    }

    public void TurnOtherOff()
    {
        Language.SetActive(false);
    }

    public void TurnOn()
    {
        Language.SetActive(true);
    }

    void OnButtonAClicked()
    {
        Language.SetActive(false);
    }
}