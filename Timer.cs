using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using DG.Tweening;
using TMPro;
public class Timer : MonoBehaviour
{
    public DateTime currentTime;
    public Image gauge;
    public TextMeshProUGUI gameTimeText; // For NHK
    private float timer; // Game time
    public GameManager gameManager;
    public Image timerObj; 
    private RectTransform rectTransform;
    private Tweener shake;
    private bool ringFlag;
    private Color initialGaugeColor;
    private bool isBlinking;
    private bool fastBlinking;

    private TimersInGame gametimers;
    void Start()
    {
        gametimers = FindObjectOfType<TimersInGame>();
        ringFlag = false;
        isBlinking = false;
        fastBlinking = false;
        timer = gametimers.gameTime + gametimers.R_Limit;
        currentTime = DateTime.Now;
        rectTransform = timerObj.rectTransform;
        initialGaugeColor = gauge.color;
    }
    void Update()
    {
        if (GameManager.rehearsal)
        {
            currentTimeSet();
            gametimers.TooLeaveTimer = 0;
        }
        if (GameManager.gaming && !GameManager.rehearsal && GameManager.VideoFinFlag)
        {
            TimeSpan diff = DateTime.Now - currentTime;
            float remainingTime = gametimers.gameTime - (float)diff.TotalSeconds;
            if (remainingTime <= 0)
            {
                remainingTime = 0;
                GameManager.ClearFlag = true;
            }
            UpdateGameTimeDisplay(remainingTime);
            
            float param = Mathf.Lerp(1.0f, 0.0f, (float)diff.TotalSeconds / gametimers.gameTime);
            gauge.fillAmount = param;
            if (param <= 0.167f)
            {
                if (!ringFlag)
                {
                    SoundManager.Instance.PlaySE(SESoundData.SE.Ring);
                    ringFlag = true;
                }
                if (shake != null)
                {
                    shake.Kill();
                }
                shake = timerObj.transform.DOShakePosition(0.1f, 1, 5);
            }
            if (remainingTime <= 10f && !fastBlinking)
            {
                fastBlinking = true;
                BlinkGauge(0.18f);
            }
            else if (remainingTime <= 20f && !isBlinking)
            {
                isBlinking = true;
                BlinkGauge(0.5f);
            }
        }
    }
    private void UpdateGameTimeDisplay(float remainingTime)
    {
        if (gameTimeText != null)
        {
            int minutes = Mathf.FloorToInt(remainingTime / 60);
            int seconds = Mathf.FloorToInt(remainingTime % 60);
            gameTimeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }
    private void BlinkGauge(float duration)
    {
        if (gauge != null)
        {
            gauge.DOColor(new Color(0.996f, 0.424f, 0.404f, 1f), duration).OnComplete(() =>
            {
                gauge.DOColor(initialGaugeColor, duration).OnComplete(() =>
                {
                    if (GameManager.gaming && GameManager.VideoFinFlag)
                    {
                        BlinkGauge(duration); 
                    }
                    else
                    {
                        isBlinking = false;
                        fastBlinking = false;
                    }
                });
            });
        }
    }
    private void currentTimeSet()
    {
        currentTime = DateTime.Now;
    }
}