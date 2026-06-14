using System.Collections;
using System.Collections.Generic;
using Lean.Localization;
using UnityEngine;
using System;

public class LanguageSelect : MonoBehaviour
{
    public static int L_Num = 0;
    public static event Action<int> OnLanguageChange;

    private void Start() {

        L_Num = 0;//L_Numの初期化
    }

    public void Reset_L(){
        LanguageSelect.L_Num=0;
    }
    
    public void EtoJ_Change(){
        SoundManager.Instance.PlaySE(SESoundData.SE.Click);
        LanguageSelect.L_Num=1;
        var language = GameObject.Find("LanguageManager").GetComponent<LeanLocalization>();
        language.CurrentLanguage="Japanese";
        OnLanguageChange?.Invoke(L_Num);
    }



    public void JtoE_Change(){
        SoundManager.Instance.PlaySE(SESoundData.SE.Click);
        LanguageSelect.L_Num=2;
        var language = GameObject.Find("LanguageManager").GetComponent<LeanLocalization>();
        language.CurrentLanguage="English";
        OnLanguageChange?.Invoke(L_Num);
    }
}