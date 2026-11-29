using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform), typeof(Image))]
public class ObjectiveArrow : MonoBehaviour
{
    public enum ObjectiveCondition
    {
        AfterTalkedToBuSari,
        AlwaysActiveWhenTargetAssigned
    }

    [Header("Objective Target")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform target;
    [SerializeField] private ObjectiveCondition activationCondition = ObjectiveCondition.AfterTalkedToBuSari;

    [Header("Arrow HUD Settings")]
    [SerializeField] private float edgePadding = 90f;
    [SerializeField] private float hideDistance = 2.0f;

    [Tooltip("0 jika sprite asli panah menghadap KANAN, -90 jika ATAS, 90 jika BAWAH, 180 jika KIRI.")]
    [SerializeField] private float spriteAngleOffset = 0f;

    [Header("On-Screen Target Behavior")]
    [Tooltip("Offset posisi panah saat toko sudah terlihat di dalam layar (misal Y = 80 agar melayang tepat di atas pintu).")]
    [SerializeField] private Vector2 onScreenOffset = new Vector2(0f, 80f);

    private RectTransform arrowRect;
    private RectTransform canvasRect;
    private Image arrowImage;
    private Canvas rootCanvas;
    private Camera mainCamera;

    private void Awake()
    {
        arrowRect = GetComponent<RectTransform>();
        arrowImage = GetComponent<Image>();
        mainCamera = Camera.main;

        Canvas parentCanvas = GetComponentInParent<Canvas>();
        if (parentCanvas != null)
        {
            rootCanvas = parentCanvas.rootCanvas;
            canvasRect = rootCanvas.GetComponent<RectTransform>();
        }

        arrowRect.anchorMin = new Vector2(0.5f, 0.5f);
        arrowRect.anchorMax = new Vector2(0.5f, 0.5f);
        arrowRect.pivot = new Vector2(0.5f, 0.5f);

        arrowImage.preserveAspect = true;
        arrowImage.raycastTarget = false;
    }

    private void Start()
    {
        RefreshVisibilityState();
    }

    private void LateUpdate()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (!IsObjectiveActive() || player == null || target == null ||
            canvasRect == null || mainCamera == null)
        {
            SetArrowVisible(false);
            return;
        }

        // 1. Langsung hilangkan panah saat pemain sudah tiba di dekat pintu toko.
        float worldDistance = Vector2.Distance(player.position, target.position);
        if (worldDistance <= hideDistance)
        {
            SetArrowVisible(false);
            return;
        }

        Vector3 targetScreen3D = mainCamera.WorldToScreenPoint(target.position);
        if (targetScreen3D.z < 0f)
        {
            targetScreen3D.x = Screen.width - targetScreen3D.x;
            targetScreen3D.y = Screen.height - targetScreen3D.y;
        }

        Vector2 targetScreen = new Vector2(targetScreen3D.x, targetScreen3D.y);
        Vector2 screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

        Camera uiCamera = (rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
            ? null
            : rootCanvas.worldCamera;

        bool isOnScreen =
            targetScreen.x >= edgePadding &&
            targetScreen.x <= Screen.width - edgePadding &&
            targetScreen.y >= edgePadding &&
            targetScreen.y <= Screen.height - edgePadding;

        SetArrowVisible(true);

        if (isOnScreen)
        {
            // 2. Toko sudah masuk ke layar -> panah bergeser masuk melayang tepat di atas pintu toko
            // dan menunjuk ke bawah ke arah pintu.
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect, targetScreen, uiCamera, out Vector2 targetLocalPos))
            {
                arrowRect.anchoredPosition = targetLocalPos + onScreenOffset;
                arrowRect.localRotation = Quaternion.Euler(0f, 0f, -90f + spriteAngleOffset);
            }
        }
        else
        {
            // 3. Toko masih di luar layar -> panah nempel di pinggir layar menunjuk ke arah toko.
            Vector2 direction = (targetScreen - screenCenter).normalized;
            if (direction.sqrMagnitude < 0.0001f)
                return;

            float halfW = Mathf.Max((Screen.width * 0.5f) - edgePadding, 10f);
            float halfH = Mathf.Max((Screen.height * 0.5f) - edgePadding, 10f);

            float scaleX = Mathf.Abs(direction.x) > 0.0001f ? halfW / Mathf.Abs(direction.x) : float.MaxValue;
            float scaleY = Mathf.Abs(direction.y) > 0.0001f ? halfH / Mathf.Abs(direction.y) : float.MaxValue;

            Vector2 clampedScreenPos = screenCenter + direction * Mathf.Min(scaleX, scaleY);

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect, clampedScreenPos, uiCamera, out Vector2 localPos))
            {
                arrowRect.anchoredPosition = localPos;
            }

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            arrowRect.localRotation = Quaternion.Euler(0f, 0f, angle + spriteAngleOffset);
        }
    }

    public bool IsObjectiveActive()
    {
        if (GameProgress.IsMissionCompleted)
            return false;

        if (activationCondition == ObjectiveCondition.AfterTalkedToBuSari)
            return GameProgress.HasTalkedToKarto;

        return target != null;
    }

    public void RefreshVisibilityState()
    {
        bool shouldShow = IsObjectiveActive() && target != null && player != null;
        if (shouldShow)
            shouldShow = Vector2.Distance(player.position, target.position) > hideDistance;

        SetArrowVisible(shouldShow);
    }

    private void SetArrowVisible(bool visible)
    {
        if (arrowImage != null && arrowImage.enabled != visible)
            arrowImage.enabled = visible;
    }
}