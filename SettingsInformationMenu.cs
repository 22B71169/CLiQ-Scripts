using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingsInformationMenu : MonoBehaviour
{
    public GameObject targetObject;       
    public GameObject settingsorhelp;
    public GameObject SkipToGame;

    public void Update()
    {
        //check if gameman either EverWonEasy or EverWonHard is true
        if (GameMan.Instance.EverWonEasy || GameMan.Instance.EverWonHard)
        {
            SkipToGame.SetActive(true);
        }
        else
        {
            SkipToGame.SetActive(false);
        }
    }
    

    public void ToggleActive()
    {
        if ((settingsorhelp != null && settingsorhelp.activeSelf))
        {
            return;
        }

        targetObject.SetActive(!targetObject.activeSelf);
    }
}