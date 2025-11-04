using System.Collections.Generic;
using UnityEngine;
using CardGameTutorial;

public class DeckManager : MonoBehaviour
{
    [SerializeField] private string resourcesPath = "Cards/Player";

    [Tooltip("true면 discard에서 덱으로 리필, false면 리필하지 않음")]
    public bool recycleDiscard = true;

    public List<Card> allCards = new();   // 덱
    public List<Card> discard = new();    // 묘지

    void Start()
    {
        LoadAllCards();
        Shuffle(allCards);
    }

    public void DrawCard(HandManager hand)
    {
        if (!hand) return;
        if (allCards.Count == 0 && recycleDiscard)
            RefillFromDiscard();
        if (allCards.Count == 0) return;

        var c = allCards[0];
        allCards.RemoveAt(0);
        hand.AddCardToHand(c);
    }

    public void Discard(Card c)
    {
        if (c) discard.Add(c);
    }

    public void ShuffleFromGrave() => RefillFromDiscard();

    void RefillFromDiscard()
    {
        if (discard.Count == 0) return;
        allCards.AddRange(discard);
        discard.Clear();
        Shuffle(allCards);
    }

    void Shuffle(List<Card> list)
    {
        for (int i = list.Count - 1; i > 0; --i)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    void LoadAllCards()
    {
        allCards.Clear();
        discard.Clear();
        allCards.AddRange(Resources.LoadAll<Card>(resourcesPath));
    }
}
