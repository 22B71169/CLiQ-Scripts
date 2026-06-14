using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//UIを使うので追記
using UnityEngine.UI;

public class Subtimer : MonoBehaviour
{
    //画像コンポーネント用変数を宣言
    public Image SubTimer;
    public float seconds;

    public GameManager gameManager;
    private TimersInGame gametimers;

    private void Start()
    {
        gametimers = FindObjectOfType<TimersInGame>();
        //自身の画像コンポーネントを取得
        SubTimer = GetComponent<Image>();
        seconds = gametimers.TooLeaveLimit;
    }

    private void Update() 
    {
        if (GameManager.gaming && GameManager.VideoFinFlag)
        {
            UpdateClock(_updateTimer());
        }
    }

    public void UpdateClock(float second)//_updateTimerの返り値にサブタイマーを設定する
    {
        //受け取ったfloat型の値を代入する
        SubTimer.fillAmount = second;
    }
    public float _updateTimer()
        {
            seconds -= Time.deltaTime;
            float timer = seconds / gametimers.TooLeaveLimit;
            
            //追加　float型のtimerを返す
            return timer;
        }
}