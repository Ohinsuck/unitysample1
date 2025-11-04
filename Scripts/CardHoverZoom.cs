using UnityEngine;
using UnityEngine.EventSystems;

public class CardHoverZoom : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float scale = 1.4f;
    public float speed = 12f;

    Vector3 _origScale;
    bool _hover;

    void Awake() { _origScale = transform.localScale; }

    void Update()
    {
        var target = _hover ? _origScale * scale : _origScale;
        transform.localScale = Vector3.Lerp(transform.localScale, target, Time.unscaledDeltaTime * speed);
    }

    public void OnPointerEnter(PointerEventData eventData) => _hover = true;
    public void OnPointerExit(PointerEventData eventData) => _hover = false;
}
