using UnityEngine;

using System.Collections.Generic;

public class CardSystem : MonoBehaviour
{
    [SerializeField] private List<CardData> deck = new List<CardData>();
    [SerializeField] private int handSize = 4;

    private List<CardData> hand = new List<CardData>();
    private Queue<CardData> queue = new Queue<CardData>();

    public int HandCount => hand.Count;
    public CardData NextCard => queue.Count > 0 ? queue.Peek() : null;

    public event System.Action HandChanged;

    private void Awake()
    {
        for (int i = 0; i < deck.Count; i++)
        {
            if (i < handSize)
                hand.Add(deck[i]);
            else
                queue.Enqueue(deck[i]);
        }
    }

    public CardData GetHandCard(int index)
    {
        return hand[index];
    }

    public void CycleCard(int handIndex)
    {
        if (queue.Count == 0) return;

        CardData used = hand[handIndex];
        hand[handIndex] = queue.Dequeue();
        queue.Enqueue(used);

        HandChanged?.Invoke();
    }

    [ContextMenu("Test Play Card 0")]
    private void TestPlay()
    {
        CycleCard(0);

        string text = "Рука: ";
        foreach (CardData card in hand)
            text += card.displayName + ", ";
        Debug.Log(text);
    }
}
