using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class SmoothButtonAnimation : UIBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    [Header("Scale Settings")]
    [SerializeField] private float hoverScaleMultiplier = 1.1f;
    [SerializeField] private float selectScaleMultiplier = 1.15f;
    [SerializeField] private float animationDuration = 0.2f;

    [Header("Image Colors")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField]private Color hoverColor = Color.white;
    [SerializeField]private Color selectedColor = Color.white;
    [SerializeField]private Color deselectedColor = Color.white;

    [Header("Text Colors")]
    [SerializeField]private Color selectedTextColor = new Color(0.1921569f, 0.3372549f, 0.3686275f, 1f);
    [SerializeField]private Color deselectedTextColor = Color.white;
    [SerializeField]private Color hoverSelectedTextColor = new Color(0.3607843f, 0.5372549f, 0.5764706f, 1f); 

    private Vector3 baseScale;
    private Vector3 textBaseScale;
    private Image buttonImage;
    private TextMeshProUGUI tmpText;
    private bool isSelected = false;

    protected override void Start()
    {
        base.Start();

        baseScale = transform.localScale;

        buttonImage = GetComponent<Image>();
        if (buttonImage != null)
        {
            buttonImage.color = normalColor;
        }

        tmpText = GetComponentInChildren<TextMeshProUGUI>();
        if (tmpText != null)
        {
            textBaseScale = tmpText.rectTransform.localScale;
            tmpText.color = deselectedTextColor;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (transform == null || gameObject == null) return;

        Vector3 scaleA = baseScale * hoverScaleMultiplier * 1.1f;
        Vector3 scaleB = baseScale * hoverScaleMultiplier;
        AnimateScale(scaleA, scaleB);

        if (!isSelected && buttonImage != null)
        {
            buttonImage.DOColor(hoverColor, animationDuration).Play();
        }

        if (!isSelected && tmpText != null)
        {
            tmpText.DOColor(hoverSelectedTextColor, animationDuration).Play();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (transform == null || gameObject == null) return;

        Vector3 scaleA = baseScale * 0.95f;
        Vector3 scaleB = baseScale;
        AnimateScale(scaleA, scaleB);

        if (!isSelected && buttonImage != null)
        {
            buttonImage.DOColor(normalColor, animationDuration).Play();
        }

        if (tmpText != null)
        {
            if (isSelected)
                tmpText.DOColor(selectedTextColor, animationDuration).Play();
            else
                tmpText.DOColor(deselectedTextColor, animationDuration).Play();
        }
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (transform == null || gameObject == null) return;

        isSelected = true;
        Vector3 scale = baseScale * selectScaleMultiplier;
        AnimateScale(scale);

        if (buttonImage != null)
        {
            buttonImage.DOColor(selectedColor, animationDuration).Play();
        }

        if (tmpText != null)
        {
            tmpText.DOColor(selectedTextColor, animationDuration).Play();
        }
    }

    public void OnDeselect(BaseEventData eventData)
    {
        if (transform == null || gameObject == null) return;

        isSelected = false;
        ResetButtonVisuals();
    }

    private void AnimateScale(Vector3 targetScale, Vector3? finalScale = null)
    {
        if (transform == null || gameObject == null) return;

        transform.DOKill();
        transform.DOScale(targetScale, 0.2f)
            .SetEase(Ease.OutBack)
            .OnComplete(() =>
            {
                if (finalScale.HasValue && this != null && gameObject != null)
                {
                    transform.DOScale(finalScale.Value, 0.1f).SetEase(Ease.InOutQuad).Play();
                }
            }).Play();

        if (tmpText != null && tmpText.rectTransform != null)
        {
            Vector3 textTargetScale = GetRelativeScale(targetScale, baseScale, textBaseScale);
            tmpText.rectTransform.DOKill();
            tmpText.rectTransform.DOScale(textTargetScale, 0.2f)
                .SetEase(Ease.OutBack)
                .OnComplete(() =>
                {
                    if (finalScale.HasValue && this != null && tmpText != null && tmpText.rectTransform != null)
                    {
                        Vector3 textFinalScale = GetRelativeScale(finalScale.Value, baseScale, textBaseScale);
                        tmpText.rectTransform.DOScale(textFinalScale, 0.1f).SetEase(Ease.InOutQuad).Play();
                    }
                }).Play();
        }
    }

    private Vector3 GetRelativeScale(Vector3 newScale, Vector3 referenceScale, Vector3 originalTextScale)
    {
        return new Vector3(
            (newScale.x / referenceScale.x) * originalTextScale.x,
            (newScale.y / referenceScale.y) * originalTextScale.y,
            (newScale.z / referenceScale.z) * originalTextScale.z
        );
    }

    private void ResetButtonVisuals()
    {
        if (transform == null || gameObject == null) return;

        AnimateScale(baseScale);

        if (buttonImage != null)
        {
            buttonImage.DOColor(deselectedColor, animationDuration).Play();
        }

        if (tmpText != null)
        {
            tmpText.DOColor(deselectedTextColor, animationDuration).Play();
        }
    }

    protected override void OnDestroy()
    {
        if (transform != null)
            transform.DOKill();

        if (tmpText != null && tmpText.rectTransform != null)
            tmpText.rectTransform.DOKill();

        if (buttonImage != null)
            buttonImage.DOKill();
    }
}
