// Assets/Scripts/Board/SpawnOnDrag.cs
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SpawnOnDrag :
    MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Tooltip("꺼내올 실제 UI 프리팹 (RectTransform 루트, Image/TMP, CanvasGroup, SummonDragHandler 포함)")]
    public GameObject prefab;

    [Tooltip("없으면 자동으로 루트 Canvas를 잡습니다.")]
    public RectTransform parentForSpawn;

    GameObject _clone;
    RectTransform _cloneRT;
    RectTransform _dragLayer;
    Canvas _rootCanvas;

    void CacheCanvas()
    {
        if (_rootCanvas) return;
        _rootCanvas = GetComponentInParent<Canvas>()?.rootCanvas;
        if (!_rootCanvas) _rootCanvas = Object.FindFirstObjectByType<Canvas>(FindObjectsInactive.Include);
        if (_rootCanvas) _dragLayer = _rootCanvas.transform.Find("DragLayer") as RectTransform;
        if (!parentForSpawn && _rootCanvas) parentForSpawn = _rootCanvas.transform as RectTransform;
    }

    bool IsValidUIPrefab(GameObject go)
    {
        if (!go) return false;
        if (!go.GetComponent<RectTransform>()) return false;
        if (!go.GetComponentInChildren<Graphic>(true)) return false; // Image/TMP
        return true;
    }

    public void OnPointerDown(PointerEventData e)
    {
        CacheCanvas();
        TrySpawn(e, spawnToDragLayer: true);
        if (_clone)
        {
            e.pointerDrag = _clone;
            ExecuteEvents.Execute(_clone, e, ExecuteEvents.beginDragHandler);
        }
    }

    public void OnBeginDrag(PointerEventData e)
    {
        CacheCanvas();
        if (_clone) return;
        TrySpawn(e, spawnToDragLayer: true);
        if (_clone)
        {
            e.pointerDrag = _clone;
            ExecuteEvents.Execute(_clone, e, ExecuteEvents.beginDragHandler);
        }
    }

    public void OnDrag(PointerEventData e)
    {
        if (_clone) ExecuteEvents.Execute(_clone, e, ExecuteEvents.dragHandler);
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (_clone)
        {
            ExecuteEvents.Execute(_clone, e, ExecuteEvents.endDragHandler);
            _clone = null; _cloneRT = null;
        }
    }

    void TrySpawn(PointerEventData e, bool spawnToDragLayer)
    {
        if (!prefab) return;
        CacheCanvas();

        if (!IsValidUIPrefab(prefab))
        {
            Debug.LogError($"[SpawnOnDrag] Prefab '{prefab?.name}'는 UI 프리팹이 아닙니다. " +
                           $"RectTransform + Image/TMP + (권장: CanvasGroup, SummonDragHandler)가 필요합니다.");
            return;
        }

        var parent = (spawnToDragLayer && _dragLayer) ? _dragLayer : parentForSpawn;
        if (!parent) return;

        _clone = Object.Instantiate(prefab, parent);
        _clone.name = prefab.name + "_Clone";
        _cloneRT = _clone.GetComponent<RectTransform>();
        _cloneRT.localScale = Vector3.one;
        _clone.transform.SetAsLastSibling();

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parent, e.position, e.pressEventCamera, out var local);
        _cloneRT.anchoredPosition = local;
    }
}
