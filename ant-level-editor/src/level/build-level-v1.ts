import type {
  LevelV1,
} from "./level-v1";

import type {
  CellType,
} from "./colors";

import type {
  AutoLayoutResult,
} from "../layout/auto-layout";

import type {
  QueueLaneCards,
} from "../queue/generate-queue";

import {
  cellsToRowsTopToBottom,
} from "../map/cells-to-rows";

export interface BuildLevelV1Input {
  levelId: string;
  order: number;

  gridWidth: number;
  gridHeight: number;
  cellSize: number;

  mapWidth: number;
  mapHeight: number;
  cells: readonly CellType[];

  layout: AutoLayoutResult;

  queueLanes:
    readonly QueueLaneCards[];
}

const LANE_IDS =
  [0, 1, 2] as const;

export function buildLevelV1({
  levelId,
  order,
  gridWidth,
  gridHeight,
  cellSize,
  mapWidth,
  mapHeight,
  cells,
  layout,
  queueLanes,
}: BuildLevelV1Input): LevelV1 {
  const lanes =
    LANE_IDS.map(laneId => {
      const layoutLane =
        layout.lanes.find(
          lane =>
            lane.id === laneId
        );

      const queueLane =
        queueLanes.find(
          lane =>
            lane.id === laneId
        );

      if (!layoutLane) {
        throw new Error(
          `Missing layout lane ${laneId}.`
        );
      }

      if (!queueLane) {
        throw new Error(
          `Missing queue lane ${laneId}.`
        );
      }

      return {
        id: laneId,

        position: {
          x:
            layoutLane.position.x,

          y:
            layoutLane.position.y,
        },

        // Copy toàn bộ card,
        // không chỉ ba card preview.
        cards:
          queueLane.cards.map(
            card => ({
              color: card.color,
              antCount:
                card.antCount,
            })
          ),
      };
    });

  return {
    schemaVersion: 1,

    levelId:
      levelId.trim(),

    order,

    grid: {
      width: gridWidth,
      height: gridHeight,
      cellSize,
    },

    map: {
      origin: {
        x: layout.mapOrigin.x,
        y: layout.mapOrigin.y,
      },

      rowsTopToBottom:
        cellsToRowsTopToBottom(
          cells,
          mapWidth,
          mapHeight
        ),
    },

    layout: {
      hole: {
        x: layout.hole.x,
        y: layout.hole.y,
      },

      waitingSlots:
        layout.waitingSlots.map(
          slot => ({
            x: slot.x,
            y: slot.y,
          })
        ),
    },

    queue: {
      visibleCardsPerLane: 3,
      onlyFrontCardClickable: true,
      lanes,
    },
  };
}