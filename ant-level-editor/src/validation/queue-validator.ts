import {
  ANT_COLOR_PALETTE,
} from "../level/colors";

import type {
  AntColorName,
} from "../level/level-v1";

import type {
  MapColorCount,
} from "../map/count-map-colors";

import type {
  QueueLaneCards,
} from "../queue/generate-queue";

export interface QueueValidationIssue {
  code: string;
  message: string;
  color?: AntColorName;
  laneId?: number;
  cardIndex?: number;
}

export interface QueueColorBalance {
  color: AntColorName;
  hex: string;
  blockCount: number;
  antCount: number;
  difference: number;
  isBalanced: boolean;
}

export interface QueueValidationResult {
  errors: QueueValidationIssue[];
  warnings: QueueValidationIssue[];
  balances: QueueColorBalance[];
  isValid: boolean;
}

const validColorNames =
  new Set<AntColorName>(
    ANT_COLOR_PALETTE.map(
      definition =>
        definition.name
    )
  );

export function validateQueue(
  mapColorCounts:
    readonly MapColorCount[],
  lanes:
    readonly QueueLaneCards[]
): QueueValidationResult {
  const errors:
    QueueValidationIssue[] = [];

  const warnings:
    QueueValidationIssue[] = [];

  const blockCountByColor =
    new Map<AntColorName, number>();

  const antCountByColor =
    new Map<AntColorName, number>();

  for (
    const mapColorCount
    of mapColorCounts
  ) {
    blockCountByColor.set(
      mapColorCount.color,
      mapColorCount.count
    );
  }

  if (lanes.length !== 3) {
    errors.push({
      code: "QUEUE_LANE_COUNT",
      message:
        `Queue phải có đúng 3 lane, ` +
        `hiện có ${lanes.length}.`,
    });
  }

  const foundLaneIds =
    new Set<number>();

  for (const lane of lanes) {
    if (
      foundLaneIds.has(lane.id)
    ) {
      errors.push({
        code:
          "QUEUE_LANE_ID_DUPLICATE",
        message:
          `Lane id ${lane.id} bị trùng.`,
        laneId: lane.id,
      });
    }

    foundLaneIds.add(lane.id);

    if (lane.cards.length === 0) {
      warnings.push({
        code: "QUEUE_LANE_EMPTY",
        message:
          `Lane ${lane.id} không có card.`,
        laneId: lane.id,
      });
    }

    lane.cards.forEach(
      (card, cardIndex) => {
        if (
          !validColorNames.has(
            card.color
          )
        ) {
          errors.push({
            code:
              "CARD_COLOR_INVALID",
            message:
              `Lane ${lane.id}, ` +
              `card ${cardIndex} ` +
              `có màu không hợp lệ.`,
            laneId: lane.id,
            cardIndex,
          });

          return;
        }

        if (
          !Number.isInteger(
            card.antCount
          ) ||
          card.antCount <= 0
        ) {
          errors.push({
            code:
              "CARD_ANT_COUNT_INVALID",
            message:
              `Lane ${lane.id}, ` +
              `card ${cardIndex}: ` +
              `antCount phải là ` +
              `số nguyên lớn hơn 0.`,
            color: card.color,
            laneId: lane.id,
            cardIndex,
          });

          return;
        }

        const currentTotal =
          antCountByColor.get(
            card.color
          ) ?? 0;

        antCountByColor.set(
          card.color,
          currentTotal +
            card.antCount
        );
      }
    );
  }

  const expectedLaneIds =
    [0, 1, 2] as const;

  for (
    const expectedLaneId
    of expectedLaneIds
  ) {
    if (
      !foundLaneIds.has(
        expectedLaneId
      )
    ) {
      errors.push({
        code:
          "QUEUE_LANE_ID_MISSING",
        message:
          `Thiếu lane id ` +
          `${expectedLaneId}.`,
        laneId: expectedLaneId,
      });
    }
  }

  const balances:
    QueueColorBalance[] = [];

  for (
    const colorDefinition
    of ANT_COLOR_PALETTE
  ) {
    const color =
      colorDefinition.name;

    const blockCount =
      blockCountByColor.get(
        color
      ) ?? 0;

    const antCount =
      antCountByColor.get(
        color
      ) ?? 0;

    if (
      blockCount === 0 &&
      antCount === 0
    ) {
      continue;
    }

    const difference =
      antCount - blockCount;

    balances.push({
      color,
      hex: colorDefinition.hex,
      blockCount,
      antCount,
      difference,
      isBalanced:
        difference === 0,
    });

    if (
      blockCount > 0 &&
      antCount === 0
    ) {
      errors.push({
        code:
          "MAP_COLOR_HAS_NO_CARD",
        message:
          `${color}: map có ` +
          `${blockCount} block nhưng ` +
          `queue không có card.`,
        color,
      });

      continue;
    }

    if (
      blockCount === 0 &&
      antCount > 0
    ) {
      errors.push({
        code:
          "QUEUE_COLOR_NOT_ON_MAP",
        message:
          `${color}: queue có ` +
          `${antCount} kiến nhưng ` +
          `map không có block màu này.`,
        color,
      });

      continue;
    }

    if (difference !== 0) {
      const differenceMessage =
        difference > 0
          ? `thừa ${difference}`
          : `thiếu ${Math.abs(
              difference
            )}`;

      errors.push({
        code:
          "COLOR_TOTAL_MISMATCH",
        message:
          `${color}: map có ` +
          `${blockCount} block, ` +
          `queue có ${antCount} kiến ` +
          `(${differenceMessage}).`,
        color,
      });
    }
  }

  return {
    errors,
    warnings,
    balances,
    isValid: errors.length === 0,
  };
}