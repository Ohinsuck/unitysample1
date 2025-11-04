// Assets/Scripts/Deck/GraveDropZone.cs
using UnityEngine;
using UnityEngine.EventSystems;

public class GraveDropZone : MonoBehaviour, IDropHandler
{
    public enum Mode { Auto, Delete, DiscardToDeck }
    public Mode mode = Mode.Auto;

    public DeckManager targetDeck; // Auto/DiscardToDeck일 때 필요

    public void OnDrop(PointerEventData eventData)
    {
        if (!eventData.pointerDrag) return;
        var go = eventData.pointerDrag;

        var disp = go.GetComponent<CardDisplay>();
        bool isCard = disp != null;
        bool isToken = isCard && disp.treatAsTokenOrUnit;

        switch (mode)
        {
            case Mode.Auto:
                if (isToken)
                {
                    Destroy(go); // 유닛/토큰: 삭제
                }
                else if (isCard && targetDeck)
                {
                    if (disp.cardData) targetDeck.Discard(disp.cardData); // 카드: Discard
                    Destroy(go);
                }
                else
                {
                    Destroy(go); // 기타: 삭제
                }
                break;

            case Mode.Delete:
                Destroy(go);
                break;

            case Mode.DiscardToDeck:
                if (isCard && targetDeck && disp.cardData) targetDeck.Discard(disp.cardData);
                Destroy(go);
                break;
        }
    }
}
