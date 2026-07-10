using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QueueLane : MonoBehaviour
{
    [SerializeField] private Transform[] slotPoints;
    private List<Card> cards = new List<Card>();
    

    public void InitializeLane()
    {
        if (slotPoints == null || slotPoints.Length == 0) {
            Debug.Log("Khong co slotPoints");
            return;
        }
        foreach(var item in slotPoints)
        {
            if (item == null)
            {
              //  Debug.Log
                Debug.Log("QueueLane: One or more slot points are not properly initialized.");
                return;
            }
        }
        ClearLane();
    }

    public void ClearLane()
    {
        foreach(var car in cards)
        {
            if (car) Destroy(car.gameObject);
        }
        cards.Clear();
    }

    public void AddCard(Card card)
    {
        if(card != null) cards.Add(card);
        if(cards.Count == 3) RefreshLayout();
    }

    public bool ContainsCard(Card card)
    {
        return cards.Contains(card);
    }

    public Card GetFrontCard()
    {
        if (cards.Count == 0) return null;
        return cards[0];
    }

    public void RemoveFrontCard()
    {
        if (cards.Count == 0) return;
        else cards.RemoveAt(0);
        RefreshLayout();
    }

    public bool IsFrontCard(Card card)
    {
        if (cards.Count > 0 && card == cards[0]) return true;
        return false;
    }

    public List<Card> GetCards()
    {
        return cards;
    }    
    public void RefreshLayout()
    {
        for(int i = 0; i < cards.Count; i++)
        {
            if (i >= slotPoints.Length) break;
            cards[i].transform.position = slotPoints[i].position;
            cards[i].transform.rotation = slotPoints[i].rotation;
        }
    }
}
