using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HelpButton : MonoBehaviour
{
    [SerializeField] private GameObject help;
    public ScrollRect scrollRect;

    [Header("Fade Groups")]
    public List<Image> Down;  // Images to fade out when at bottom
    public List<Image> Up;    // Images to fade in when at bottom

    public float fadeDuration = 0.5f;
    public float threshold = 0.01f;

    private List<CanvasGroup> groupACanvas;
    private List<CanvasGroup> groupBCanvas;

    private bool isAtBottom = false;

    // public void HelpSet()
    // {
    //     if (help != null)
    //     {
    //         bool isActive = help.activeSelf;
    //         help.SetActive(!isActive);
    //     }
    // }

    [System.Serializable]
    public class ClickableElement
    {
        public Sprite elementHeaderSprite;  
        public Sprite elementUpgradeImage;
    }

    public List<ClickableElement> clickableElements;  
    private void Start()
    {
        groupACanvas = SetupCanvasGroups(Down, 1f); 
        groupBCanvas = SetupCanvasGroups(Up, 0f); 
    }

    private List<CanvasGroup> SetupCanvasGroups(List<Image> images, float startAlpha)
    {
        List<CanvasGroup> canvasGroups = new List<CanvasGroup>();

        foreach (var img in images)
        {
            CanvasGroup group = img.GetComponent<CanvasGroup>();
            if (group == null)
            {
                group = img.gameObject.AddComponent<CanvasGroup>();
            }

            group.alpha = startAlpha;
            canvasGroups.Add(group);
        }

        return canvasGroups;
    }

    private void Update()
    {
        float position = scrollRect.verticalNormalizedPosition;

        if (!isAtBottom && position <= threshold)
        {
            isAtBottom = true;
            StopAllCoroutines();
            StartCoroutine(CrossFade(groupACanvas, groupBCanvas));
        }
        else if (isAtBottom && position > threshold)
        {
            isAtBottom = false;
            StopAllCoroutines();
            StartCoroutine(CrossFade(groupBCanvas, groupACanvas));
        }
    }


    private IEnumerator CrossFade(List<CanvasGroup> fadeOutGroup, List<CanvasGroup> fadeInGroup)
    {
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float lerpOut = Mathf.Lerp(1f, 0f, t / fadeDuration);
            float lerpIn = Mathf.Lerp(0f, 1f, t / fadeDuration);

            foreach (var group in fadeOutGroup)
                group.alpha = lerpOut;

            foreach (var group in fadeInGroup)
                group.alpha = lerpIn;

            yield return null;
        }

        foreach (var group in fadeOutGroup)
            group.alpha = 0f;

        foreach (var group in fadeInGroup)
            group.alpha = 1f;
    }

}
