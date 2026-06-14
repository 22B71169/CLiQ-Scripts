using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using TMPro;

public class FakeClock : MonoBehaviour
{
    public TextMeshProUGUI clockText;

    void Start()
    {
        StartCoroutine(UpdateClock());
    }

    IEnumerator UpdateClock()
    {
        while (true)
        {
            DateTime now = DateTime.Now;
            clockText.text = now.ToString("HH:mm"); 

            int secondsToNextMinute = 60 - now.Second;
            yield return new WaitForSeconds(secondsToNextMinute);
        }
    }
}
