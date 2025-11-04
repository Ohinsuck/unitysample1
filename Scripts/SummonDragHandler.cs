using UnityEngine;
using UnityEngine.EventSystems;

public class SummonDragHandler :
    MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler,
    IPointerEnterHandler, IPointerExitHandler
{
    RectTransform rt;
    Canvas rootCanvas;
    Transform originalParent;
    int originalIndex;
    Vector2 originalAnchored;
    CanvasGroup cg;

    [Header("Options")]
    public bool handOnly = true;
    public RectTransform dragLayer; // 비어 있으면 런타임에 자동 할당

    public void InitForHandOnly() => handOnly = true;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        cg = gameObject.GetComponent<CanvasGroup>();
        if (!cg) cg = gameObject.AddComponent<CanvasGroup>();

        rootCanvas = GetComponentInParent<Canvas>()?.rootCanvas;

        // 🔌 자동 연결: dragLayer가 비어 있으면 루트 캔버스에서 "DragLayer" 찾기
        if (!dragLayer && rootCanvas)
        {
            var t = rootCanvas.transform.Find("DragLayer");
            if (t) dragLayer = t as RectTransform;
        }
    }

    public void OnPointerEnter(PointerEventData e) { }
    public void OnPointerExit(PointerEventData e) { }

    public void OnBeginDrag(PointerEventData e)
    {
        if (!rt) return;
        if (!rootCanvas) rootCanvas = GetComponentInParent<Canvas>()?.rootCanvas;

        originalParent = rt.parent;
        originalIndex = rt.GetSiblingIndex();
        originalAnchored = rt.anchoredPosition;

        cg.blocksRaycasts = false; // ★ 드롭존이 Raycast 받도록
        var parent = (dragLayer != null) ? (Transform)dragLayer : rootCanvas.transform;
        rt.SetParent(parent, worldPositionStays: false);
        rt.SetAsLastSibling(); // 최상단
    }

    public void OnDrag(PointerEventData e)
    {
        if (!rt || !rootCanvas) return;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rootCanvas.transform as RectTransform,
            e.position, e.pressEventCamera, out var local);
        rt.anchoredPosition = local;
    }

    public void OnEndDrag(PointerEventData e)
    {
        cg.blocksRaycasts = true;

        if (handOnly && originalParent)
        {
            rt.SetParent(originalParent, worldPositionStays: false);
            rt.SetSiblingIndex(originalIndex);
            rt.anchoredPosition = originalAnchored;
        }
    }
}
