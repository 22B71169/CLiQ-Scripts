using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class StarRating : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    public List<Image> stars;
    public Sprite filledStar;
    public Sprite emptyStar;

    public float selectedScale = 1.3f;
    public float normalScale = 1f;
    public float animationTime = 0.1f;

    private int currentRating = 0;
    private bool isDragging = false;

    public int CurrentRating => currentRating;

    public void OnPointerDown(PointerEventData eventData)
    {
        isDragging = true;
        UpdateRating(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isDragging)
        {
            UpdateRating(eventData);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isDragging = false;
        ResetStarsScale();
        //Debug.Log(gameObject.name + " selected stars: " + currentRating);
    }

    private void UpdateRating(PointerEventData eventData)
    {
        int newRating = 0;
        for (int i = 0; i < stars.Count; i++)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(stars[i].rectTransform, eventData.position, eventData.pressEventCamera))
            {
                newRating = i + 1;
            }
        }

        if (newRating != currentRating)
        {
            currentRating = newRating;
            UpdateStarVisuals();
        }
    }

    private void UpdateStarVisuals()
    {
        if (!gameObject.activeInHierarchy)
            return;

        for (int i = 0; i < stars.Count; i++)
        {
            bool shouldFill = i < currentRating;
            stars[i].sprite = shouldFill ? filledStar : emptyStar;

            float targetScale = (isDragging && shouldFill) ? selectedScale : normalScale;

            StartCoroutine(WaitAndAnimate(stars[i].rectTransform, targetScale));
        }
    }

    private void ResetStarsScale()
    {
        if (!gameObject.activeInHierarchy)
            return;

        for (int i = 0; i < stars.Count; i++)
        {
            StartCoroutine(WaitAndAnimate(stars[i].rectTransform, normalScale));
        }
    }

    private IEnumerator WaitAndAnimate(RectTransform star, float targetScale)
    {
        yield return new WaitUntil(() => gameObject.activeInHierarchy);
        yield return AnimateScaleCoroutine(star, targetScale);
    }

    private IEnumerator AnimateScaleCoroutine(RectTransform star, float targetScale)
    {
        Vector3 startScale = star.localScale;
        Vector3 endScale = new Vector3(targetScale, targetScale, 1f);
        float elapsed = 0f;

        while (elapsed < animationTime)
        {
            star.localScale = Vector3.Lerp(startScale, endScale, elapsed / animationTime);
            elapsed += Time.deltaTime;
            yield return null;
        }

        star.localScale = endScale;
    }

    public void ResetRating()
    {
        currentRating = 0;
        UpdateStarVisuals();
    }
}
