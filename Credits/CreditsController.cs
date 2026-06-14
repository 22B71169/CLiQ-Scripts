using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;

public class CreditsController : MonoBehaviour
{
    public CreditsData creditsData;
    public GameObject imageObject;         // Used for fade overlay
    public Image scrollableImage;          // The scrolling image
    public float fadeDuration = 2f;
    public float scrollSpeed = 30f;

    private RectTransform imageRectTransform;
    private RectTransform viewportRectTransform;
    private Image fadeImage;

    private void Start()
    {
        fadeImage = imageObject.GetComponent<Image>();
        imageRectTransform = scrollableImage.GetComponent<RectTransform>();
        viewportRectTransform = imageObject.GetComponent<RectTransform>(); 
        SoundManager.Instance.PauseBGM();
        SoundManager.Instance.PlayBGM(BGMSoundData.BGM.Ending);

        InitializeImagePosition(); 

        StartCoroutine(Sequence());
    }

    private void InitializeImagePosition()
    {
        if (creditsData != null && scrollableImage != null)
        {
            scrollableImage.sprite = creditsData.creditsImage;
            scrollableImage.preserveAspect = true;

            scrollableImage.SetNativeSize();

            float screenWidth = viewportRectTransform.rect.width;
            float nativeWidth = imageRectTransform.rect.width;
            float scaleFactor = screenWidth / nativeWidth;

            imageRectTransform.sizeDelta = new Vector2(screenWidth, imageRectTransform.sizeDelta.y * scaleFactor);

            imageRectTransform.anchorMin = new Vector2(0.5f, 1f);
            imageRectTransform.anchorMax = new Vector2(0.5f, 1f);
            imageRectTransform.pivot = new Vector2(0.5f, 1f);

            imageRectTransform.anchoredPosition = new Vector2(0f, 0f);
        }
    }

    private IEnumerator Sequence()
    {
        yield return StartCoroutine(FadeImage(1f, 0f, fadeDuration));
        yield return new WaitForSeconds(1f);

        yield return StartCoroutine(ScrollImage());
        yield return new WaitForSeconds(1f);

        yield return StartCoroutine(FadeImage(0f, 1f, fadeDuration));
        yield return new WaitForSeconds(1f);

        var sequence = DOTween.Sequence();
        sequence.Append(fadeImage.DOFade(0f, 1.5f));

        string sceneName = SceneDatabase.SceneMap[LogicalScene.Start].easy;
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator FadeImage(float startAlpha, float endAlpha, float duration)
    {
        float timeElapsed = 0f;
        Color startColor = fadeImage.color;
        startColor.a = startAlpha;
        Color endColor = fadeImage.color;
        endColor.a = endAlpha;

        while (timeElapsed < duration)
        {
            fadeImage.color = Color.Lerp(startColor, endColor, timeElapsed / duration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        fadeImage.color = endColor;
    }

    private IEnumerator ScrollImage()
    {
        float totalHeight = imageRectTransform.rect.height;
        float viewportHeight = viewportRectTransform.rect.height;

        Vector2 startPosition = new Vector2(0f, 0f);
        Vector2 targetPosition = new Vector2(0f, totalHeight - viewportHeight);

        imageRectTransform.anchoredPosition = startPosition;

        float journeyLength = targetPosition.y - startPosition.y;
        float startTime = Time.time;

        while (imageRectTransform.anchoredPosition.y < targetPosition.y)
        {
            float distanceCovered = (Time.time - startTime) * scrollSpeed;
            float fractionOfJourney = distanceCovered / journeyLength;
            imageRectTransform.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, fractionOfJourney);
            yield return null;
        }

        imageRectTransform.anchoredPosition = targetPosition;
    }
}
