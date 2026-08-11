using System.Collections.Generic;
using UnityEngine;

public class QueueLane : MonoBehaviour
{
    private const int MaximumVisibleCards = 3;

    [SerializeField]
    private Transform[] slotPoints;

    private readonly List<QueueCardData> logicalCards =
        new List<QueueCardData>();

    private readonly List<Card> visibleCards =
        new List<Card>();

    private Card cardPrefab;
    [SerializeField]
    private float cardScaleInCells;

    [SerializeField]
    private float cardSpacingInCells;

    private float cellSize = 1f;



    public void ConfigureVisual(float newCellSize)
    {
        cellSize = Mathf.Max(0.01f, newCellSize);
    }

    public bool BuildQueue(
        IReadOnlyList<QueueCardData> cardDataList,
        Card newCardPrefab)
    {
        ClearLane();

        if (!ValidateSlots())
        {
            return false;
        }

        if (newCardPrefab == null)
        {
            Debug.LogError(
                $"{name}: Card prefab is missing."
            );

            return false;
        }

        cardPrefab = newCardPrefab;

        if (cardDataList != null)
        {
            for (int i = 0; i < cardDataList.Count; i++)
            {
                QueueCardData cardData = cardDataList[i];

                if (cardData == null)
                {
                    continue;
                }

                logicalCards.Add(cardData);
            }
        }

        RefreshVisibleCards();
        return true;
    }

    private bool ValidateSlots()
    {
        if (slotPoints == null ||
            slotPoints.Length < MaximumVisibleCards)
        {
            Debug.LogError(
                $"{name}: QueueLane requires at least " +
                $"{MaximumVisibleCards} slot points."
            );

            return false;
        }

        for (int i = 0; i < MaximumVisibleCards; i++)
        {
            if (slotPoints[i] == null)
            {
                Debug.LogError(
                    $"{name}: Slot point {i} is null."
                );

                return false;
            }
        }

        return true;
    }

    public void RefreshVisibleCards()
    {
        if (cardPrefab == null || !ValidateSlots())
        {
            return;
        }

        int desiredVisibleCount = Mathf.Min(
            MaximumVisibleCards,
            logicalCards.Count
        );

        CreateMissingVisibleCards(desiredVisibleCount);
        RefreshLayout();
    }


    private void CreateMissingVisibleCards(
        int desiredVisibleCount)
    {
        while (visibleCards.Count < desiredVisibleCount)
        {
            int dataIndex = visibleCards.Count;

            QueueCardData cardData =
                logicalCards[dataIndex];

            Transform targetSlot =
                slotPoints[dataIndex];

            Card newCard = Instantiate(
                cardPrefab,
                targetSlot.position,
                targetSlot.rotation,
                transform
            );

            newCard.transform.localScale =
    cardPrefab.transform.localScale * cellSize * cardScaleInCells;

            newCard.Setup(
                cardData.color,
                cardData.antCount
            );

            newCard.SetInteractable(false);
            visibleCards.Add(newCard);
        }
    }

    public bool TakeFrontCard(Card card)
    {
        if (!IsFrontCard(card))
        {
            return false;
        }

        logicalCards.RemoveAt(0);
        visibleCards.RemoveAt(0);

        // QueueLane không còn sở hữu card này.
        // GameController sẽ chuyển nó sang WaitingSlot.
        card.transform.SetParent(null, true);

        RefreshVisibleCards();
        return true;
    }

    public bool IsFrontCard(Card card)
    {
        return card != null &&
               visibleCards.Count > 0 &&
               visibleCards[0] == card;
    }

    public bool ContainsCard(Card card)
    {
        return card != null &&
               visibleCards.Contains(card);
    }

    public Card GetFrontCard()
    {
        if (visibleCards.Count == 0)
        {
            return null;
        }

        return visibleCards[0];
    }

    public IReadOnlyList<Card> GetVisibleCards()
    {
        return visibleCards;
    }

    public int GetRemainingCardCount()
    {
        return logicalCards.Count;
    }

    public int GetHiddenCardCount()
    {
        return Mathf.Max(
            0,
            logicalCards.Count - visibleCards.Count
        );
    }

    public void RefreshLayout()
    {
        int displayCount = Mathf.Min(
            visibleCards.Count,
            MaximumVisibleCards
        );

        for (int i = 0; i < displayCount; i++)
        {
            Card card = visibleCards[i];

            if (card == null)
            {
                continue;
            }

            card.transform.SetParent(transform, false);

            card.transform.localPosition =
                new Vector3(
                    0f,
                    -i * cellSize * cardSpacingInCells,
                    0f
                );

            card.transform.localRotation = Quaternion.identity;
        }
    }

    public void ClearLane()
    {
        for (int i = 0; i < visibleCards.Count; i++)
        {
            Card card = visibleCards[i];

            if (card != null)
            {
                Destroy(card.gameObject);
            }
        }

        visibleCards.Clear();
        logicalCards.Clear();
        cardPrefab = null;
    }
}