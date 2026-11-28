using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Pengaturan Skala Hover & Klik")]
    [SerializeField] private float hoverScale = 1.08f;
    [SerializeField] private float clickScale = 0.95f;
    [SerializeField] private float smoothSpeed = 14f;

    private Vector3 defaultScale;
    private Vector3 targetScale;
    private bool isHovered;

    private void Awake()
    {
        defaultScale = transform.localScale;
        targetScale = defaultScale;
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * smoothSpeed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        targetScale = defaultScale * hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        targetScale = defaultScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        targetScale = defaultScale * clickScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        targetScale = isHovered ? defaultScale * hoverScale : defaultScale;
    }

    private void OnDisable()
    {
        isHovered = false;
        transform.localScale = defaultScale;
        targetScale = defaultScale;
    }
}