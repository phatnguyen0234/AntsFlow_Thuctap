import type {
  QueueCardV1,
} from "../level/level-v1";

import type {
  MapColorCount,
} from "../map/count-map-colors";

export interface QueueLaneCards {
  id: 0 | 1 | 2;
  cards: QueueCardV1[];
}

export const DEFAULT_MAX_ANTS_PER_CARD =
  35;

export function createEmptyQueueLanes():
  QueueLaneCards[] {
  return [
    {
      id: 0,
      cards: [],
    },
    {
      id: 1,
      cards: [],
    },
    {
      id: 2,
      cards: [],
    },
  ];
}

export function splitAntCount(
  totalAntCount: number,
  maxAntsPerCard =
    DEFAULT_MAX_ANTS_PER_CARD
): number[] {
  if (
    !Number.isInteger(totalAntCount) ||
    totalAntCount <= 0
  ) {
    throw new Error(
      "Total ant count must be a positive integer."
    );
  }

  if (
    !Number.isInteger(maxAntsPerCard) ||
    maxAntsPerCard <= 0
  ) {
    throw new Error(
      "Max ants per card must be a positive integer."
    );
  }

  const cardCount =
    Math.ceil(
      totalAntCount /
      maxAntsPerCard
    );

  const baseAntCount =
    Math.floor(
      totalAntCount /
      cardCount
    );

  const cardsWithExtraAnt =
    totalAntCount % cardCount;

  return Array.from(
    {
      length: cardCount,
    },
    (_, cardIndex) =>
      baseAntCount +
      (
        cardIndex <
        cardsWithExtraAnt
          ? 1
          : 0
      )
  );
}

export function generateQueueFromMap(
  colorCounts:
    readonly MapColorCount[],
  maxAntsPerCard =
    DEFAULT_MAX_ANTS_PER_CARD
): QueueLaneCards[] {
  const lanes =
    createEmptyQueueLanes();

  const cardGroups:
    QueueCardV1[][] =
    colorCounts
      .filter(
        colorCount =>
          colorCount.count > 0
      )
      .map(colorCount => {
        const antCounts =
          splitAntCount(
            colorCount.count,
            maxAntsPerCard
          );

        return antCounts.map(
          antCount => ({
            color:
              colorCount.color,
            antCount,
          })
        );
      });

  let waveIndex = 0;

  while (true) {
    let addedAnyCard = false;

    cardGroups.forEach(
      (cards, colorIndex) => {
        const card =
          cards[waveIndex];

        if (!card) {
          return;
        }

        const laneIndex =
          (
            colorIndex +
            waveIndex
          ) % 3;

        const targetLane =
          lanes[laneIndex];

        if (!targetLane) {
          return;
        }

        targetLane.cards.push({
          ...card,
        });

        addedAnyCard = true;
      }
    );

    if (!addedAnyCard) {
      break;
    }

    waveIndex += 1;
  }

  return lanes;
}