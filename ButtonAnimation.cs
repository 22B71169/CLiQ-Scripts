using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class ButtonAnimation : UIBehaviour,IPointerEnterHandler,IPointerExitHandler,IPointerClickHandler
{
    [SerializeField] private float Rate;
    private Vector3 BaseScale;

    protected override void Start() {
        base.Start();
        BaseScale = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.DOScale(BaseScale*Rate, 0.25f).SetLink(gameObject).SetEase(Ease.OutBounce).Play();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        transform.DOScale(BaseScale, 0.25f).SetLink(gameObject).SetEase(Ease.OutBounce).Play();
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        transform.DOScale(BaseScale, 0.25f).SetLink(gameObject).SetEase(Ease.OutBounce).Play();
    }
}
