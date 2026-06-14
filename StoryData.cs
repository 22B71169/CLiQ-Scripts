using System.Collections;
using System.Collections.Generic;
using System.IO.Enumeration;
using UnityEngine;


[CreateAssetMenu(fileName = "New Data",menuName = "StoryData")]

public class StoryData : ScriptableObject   //クラス継承が必要
{
    public List<Story>stories=new List<Story>();
    //public SoundManager.BGM bgm;
}




[System.Serializable]//inspectorで操作できるようになる
public class Story{
    public string identifier; //これは 「new language system」が機能するために使用される。
    public Sprite BackGround;
    public Sprite CharacterImage;
    [TextArea]
    public string StoryText;
    //public string CharacterName;
}
