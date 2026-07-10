using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class QueueManager : MonoBehaviour
{
    [SerializeField] private QueueLane[] lanes;
    [SerializeField] private Card cardPrefab;
    [SerializeField] private bool onlyFrontCardClickable = true;

    public void InitializeQueue()
    {
        if (lanes == null)
        {
            Debug.Log("QueueManager: Lanes are not properly initialized. Please ensure there are exactly 3 lanes.");
            return;
        }
        foreach(var land in lanes)
        {
            if (land == null)
            {
                Debug.Log("QueueManager: One or more lanes are not properly initialized.");
                return;
            }
        }
        if (!cardPrefab)
        {
            Debug.Log("QueueManager: Card prefab is not assigned.");
            return;
        }
        foreach (var land in lanes)
        {
            land.InitializeLane();
        }
    }

    public void ClearQueue()
    {
        foreach (var lane in lanes)
        {
            if (lane != null) lane.ClearLane();
        }
    }

    public void BuildQueue(List<QueueCardData> queueCards)
    {
        ClearQueue();
        foreach(var lane in lanes) lane.InitializeLane();
        foreach(var item in queueCards)
        {
            if (item.laneIndex < 0 || item.laneIndex >= lanes.Length) continue;
            Card newCard = Instantiate(cardPrefab);
            newCard.Setup(item.color, item.antCount);
            lanes[item.laneIndex].AddCard(newCard);
        }
        UpdateCardInteractableState();
    }


    public bool CanTakeCard(Card card)
    {
        if (card == null) return false;
        QueueLane lane = GetLaneOfCard(card);
        if (lane == null) return false;
        if (onlyFrontCardClickable) return lane.IsFrontCard(card);
        return true;
    }

    public QueueLane GetLaneOfCard(Card card)
    {
        if (card == null) return null;
        foreach(var item in lanes)
        {
            if (item.ContainsCard(card)) return item; 
        }
        return null;
    }

    public void TryTakeCard(Card card)
    {
        if (CanTakeCard(card))
        {
            QueueLane lane = GetLaneOfCard(card);
            lane.RemoveFrontCard();
            UpdateCardInteractableState();
        }
    }


    public void UpdateCardInteractableState()
    {
        foreach(var lane in lanes)
        {
            if (lane == null) continue;
            List<Card> cards = lane.GetCards();
            for(int i = 0; i < cards.Count; i++)
            {
                if (cards[i] == null) continue;
                if (onlyFrontCardClickable)
                {
                    cards[i].SetInteractable(i == 0);
                }
                else
                {
                    cards[i].SetInteractable(true);
                }
            }
        }
    }
}
