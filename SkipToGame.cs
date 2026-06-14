using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SkipToGame : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
{
    public Button skipButton;
    public Image targetImage;
    public Sprite checkmarkSprite;
    public Sprite xSprite;

    public bool SkipTogame = false;
    private bool isHighlighted = false;

    private Outline outline;
    private Coroutine blinkRoutine;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        outline = skipButton.GetComponent<Outline>();
        if (outline == null)
            outline = skipButton.gameObject.AddComponent<Outline>();

        outline.effectDistance = new Vector2(4f, 4f); 

        SkipTogame = GameMan.Instance.SkipToGame;
        targetImage.sprite = SkipTogame ? checkmarkSprite : xSprite;
        targetImage.color = Color.white;

        StartBlink();

        skipButton.onClick.AddListener(ToggleImage);
    }

    void ToggleImage()
    {
        SkipTogame = !SkipTogame;
        GameMan.Instance.SkipToGame = SkipTogame;

        targetImage.sprite = SkipTogame ? checkmarkSprite : xSprite;
        Debug.Log(SkipTogame ? "Checkmark sprite set" : "X sprite set");

        StartBlink();
    }

    private void StartBlink()
    {
        if (blinkRoutine != null) StopCoroutine(blinkRoutine);
        blinkRoutine = StartCoroutine(BlinkOutline());
    }

    private IEnumerator BlinkOutline()
    {
        Color baseColor = SkipTogame ? HexToColor("00FF6D") : HexToColor("FF0009");
        float t = 0f;

        while (true)
        {
            t += Time.deltaTime * 2f; 
            float alpha = Mathf.PingPong(t, 1f); 
            Color c = baseColor;
            c.a = Mathf.Lerp(0.2f, 1f, alpha);
            outline.effectColor = c;
            yield return null;
        }
    }

    private Color HexToColor(string hex)
    {
        Color col;
        ColorUtility.TryParseHtmlString("#" + hex, out col);
        return col;
    }

    public void OnPointerEnter(PointerEventData eventData) { SetHighlight(true); }
    public void OnPointerExit(PointerEventData eventData) { SetHighlight(false); }
    public void OnPointerDown(PointerEventData eventData) { SetHighlight(true); }
    public void OnPointerUp(PointerEventData eventData) { SetHighlight(true); }
    public void OnSelect(BaseEventData eventData) { SetHighlight(true); }
    public void OnDeselect(BaseEventData eventData) { SetHighlight(false); }

    void SetHighlight(bool highlight)
    {
        isHighlighted = highlight;
        targetImage.color = highlight ? Color.black : Color.white;
    }
}
