using UnityEngine;
using UnityEngine.UI;

public class DeckPileUI : MonoBehaviour
{
    public DeckManager playerDeck;
    public HandManager hand;
    void Awake() { GetComponent<Button>()?.onClick.AddListener(() => { if (playerDeck && hand) playerDeck.DrawCard(hand); }); }
}
