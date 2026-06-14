using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Title : MonoBehaviour
{
    void Start()
    {
        Debug.Log(SoundManager.gameloop);
        SoundManager.Instance.PlayBGM(BGMSoundData.BGM.Title);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
