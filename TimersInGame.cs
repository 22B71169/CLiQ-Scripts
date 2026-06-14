using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimersInGame : MonoBehaviour
{
    public float gameTime;
    public float TooLeaveTimer = 0;
    public float TooLeaveLimit = 10.0f; //何にもしない人対策のタイマー

    public float R_timer;//リハ経過時間数えるタイマー,Timer for counting elapsed rehearsal time
    public float R_Limit; //インスペクタからリハ時間入れる,Inspectors to put in rehearsal time.

    private void Start()
    {
        Debug.Log("GameTimers started");
    }
}
