using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResultManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        SoundManager.Instance.PlayBGM(BGMSoundData.BGM.Result);
        GameMan.Instance.LogResultData(NHK_Tweet.resultData, NHK_Tweet.RW_boolList);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
