using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class QueueManager : MonoBehaviour
{
    [SerializeField] private QueueLane[] lanes;
    [SerializeField] private Card cardPrefab;
    [SerializeField] private bool onlyFrontCardClickable = true;


    public void ClearQueue()
    {
        foreach (var lane in lanes)
        {
            if (lane != null) lane.ClearLane();
        }
    }

    public void BuildQueue(
    List<QueueCardData> queueCards)
    {
        if (lanes == null || lanes.Length == 0)
        {
            Debug.LogError(
                "QueueManager: No lanes configured."
            );

            return;
        }

        if (cardPrefab == null)
        {
            Debug.LogError(
                "QueueManager: Card prefab is missing."
            );

            return;
        }

        List<QueueCardData>[] cardsByLane =
            new List<QueueCardData>[lanes.Length];

        for (int i = 0; i < lanes.Length; i++)
        {
            cardsByLane[i] =
                new List<QueueCardData>();
        }

        if (queueCards != null)
        {
            for (int i = 0; i < queueCards.Count; i++)
            {
                QueueCardData cardData = queueCards[i];

                if (cardData == null)
                {
                    continue;
                }

                if (cardData.laneIndex < 0 ||
                    cardData.laneIndex >= lanes.Length)
                {
                    Debug.LogWarning(
                        $"QueueManager: Invalid lane index " +
                        $"{cardData.laneIndex} at card {i}."
                    );

                    continue;
                }

                cardsByLane[cardData.laneIndex]
                    .Add(cardData);
            }
        }

        for (int laneIndex = 0;
             laneIndex < lanes.Length;
             laneIndex++)
        {
            QueueLane lane = lanes[laneIndex];

            if (lane == null)
            {
                Debug.LogError(
                    $"QueueManager: Lane {laneIndex} is null."
                );

                continue;
            }

            lane.BuildQueue(
                cardsByLane[laneIndex],
                cardPrefab
            );
        }

        UpdateCardInteractableState();
    }


    public bool CanTakeCard(Card card)
    {
        if (card == null)
        {
            return false;
        }

        QueueLane lane = GetLaneOfCard(card);

        return lane != null &&
               lane.IsFrontCard(card);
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

    public bool TryTakeCard(Card card)
    {
        if (!CanTakeCard(card))
        {
            return false;
        }

        QueueLane lane = GetLaneOfCard(card);

        if (lane == null)
        {
            return false;
        }

        bool taken = lane.TakeFrontCard(card);

        if (taken)
        {
            UpdateCardInteractableState();
        }

        return taken;
    }


    public void UpdateCardInteractableState()
    {
        for (int laneIndex = 0;laneIndex < lanes.Length; laneIndex++)
        {
            QueueLane lane = lanes[laneIndex];

            if (lane == null)
            {
                continue;
            }

            IReadOnlyList<Card> visibleCards = lane.GetVisibleCards();

            for (int cardIndex = 0; cardIndex < visibleCards.Count; cardIndex++)
            {
                Card card = visibleCards[cardIndex];

                if (card == null)
                {
                    continue;
                }

                card.SetInteractable(cardIndex == 0);
            }
        }
    }
}
