using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaitingSlot : MonoBehaviour
{
    [SerializeField] private Transform[] slotPoints;
    [SerializeField] private List<Card> cards = new List<Card>();

    public void InitializeWaitingSlot()
    {
        if (slotPoints == null || slotPoints.Length == 0) return;
        foreach(var item in slotPoints)
        {
            if (item == null) return;
        }
        cards.Clear();
    }

    public bool HasFreeSlot()
    {
        return cards.Count < slotPoints.Length;
    }

    public void ClearAllCards()
    {
        foreach (var card in cards)
        {
            if (card != null) Destroy(card.gameObject);
        }
        cards.Clear();
    }
    public void AddCard(Card card)
    {
        if (card == null) return;
        if (!HasFreeSlot()) return;

        cards.Add(card);
        RefreshLayout();
    }

    public void ReleaseCard(Card card)
    {
        if (card == null) return;
        if (card.HasAnt()) return;
        if (cards.Contains(card)) cards.Remove(card);
        Destroy(card.gameObject);
        RefreshLayout();
    }


    public bool ContainsCard(Card card)
    {
        return cards.Contains(card);
    }

    public List<Card> GetCards()
    {
        return cards;
    }

    private void RefreshLayout()
    {
        for (int i = 0; i < cards.Count; i++)
        {
            if (i >= slotPoints.Length) break;
            if (cards[i] == null) continue;

            cards[i].transform.SetParent(transform);
            cards[i].transform.position = slotPoints[i].position;
            cards[i].transform.rotation = slotPoints[i].rotation;
        }
    }
}
