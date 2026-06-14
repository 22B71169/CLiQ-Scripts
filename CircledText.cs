using UnityEngine.UI;
using System.Collections; 
using UnityEngine;
using TMPro;
using DG.Tweening;
public class CircledText : MonoBehaviour
{
    [Header("Timer Elements")]
    public TMP_Text timerText;
    //public GameManager gameManager;
    private RectTransform rectTransform;
    [Header("Background Elements")]
    public GameObject Background;
    private Image backgroundImage;
    private Color initialColour = new Color(0.361f, 0.608f, 0.659f, 1f);
    private TimersInGame gametimers;
    void Start()
    {
        gametimers = FindObjectOfType<TimersInGame>();
        
        rectTransform = GetComponent<RectTransform>();
        if (timerText != null)
        {
            timerText.text = "10"; // Initialize timer display
        }
        if (Background != null)
        {
            backgroundImage = Background.GetComponent<Image>();
        }
        // if (gameManager == null)
        // {
        //     gameManager = FindObjectOfType<GameManager>(); //if gamemanager is not assigned it will assign it itself 
        //     if (gameManager == null)
        //     {
        //         Debug.LogError("GameManager not found in the scene!");
        //     }
        // }
    }
    void Update()
    {
        if (gametimers == null) return;
        float timer = gametimers.TooLeaveTimer;
        float texttimer = Mathf.Clamp(11f - timer, 1f, 10f); //make sure that the counting down goes 10,9,7,6,5,4,3,2,1.. instead of 10,9,7,6,5,4,3,2,1,0...
        if (timer <= 0.01f && backgroundImage != null)
        {
            backgroundImage.color = initialColour;
        }
        if (timer >= 6f && backgroundImage != null && !DOTween.IsTweening(backgroundImage)) //red flashing when the timer is close to hitting 0
        {
            backgroundImage.DOColor(new Color(0.945f, 0.369f, 0.353f, 1f), 0.1f).OnComplete(() =>
            {
                backgroundImage.DOColor(initialColour, 0.1f);
            });
        }
        if (timerText != null)
        {
            timerText.text = Mathf.FloorToInt(texttimer).ToString();
        }
        //Debug.Log($"TooLeaveTimer: {timer}, TextTimer: {texttimer}"); debugging method
    }
}