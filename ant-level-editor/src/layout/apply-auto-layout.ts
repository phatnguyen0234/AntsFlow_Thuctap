import type {
  LevelV1,
} from "../level/level-v1";

import type {
  AutoLayoutResult,
} from "./auto-layout";

export function applyAutoLayoutToLevel(
  level: LevelV1,
  autoLayout: AutoLayoutResult
): LevelV1 {
  return {
    // Giữ schemaVersion, levelId,
    // order và grid.
    ...level,

    map: {
      // Giữ rowsTopToBottom.
      ...level.map,

      // Chỉ đổi origin.
      origin: {
        ...autoLayout.mapOrigin,
      },
    },

    layout: {
      hole: {
        ...autoLayout.hole,
      },

      waitingSlots:
        autoLayout.waitingSlots.map(
          position => ({
            ...position,
          })
        ),
    },

    queue: {
      // Giữ visibleCardsPerLane và
      // onlyFrontCardClickable.
      ...level.queue,

      lanes: level.queue.lanes.map(
        lane => {
          const generatedLane =
            autoLayout.lanes.find(
              item => item.id === lane.id
            );

          if (!generatedLane) {
            return lane;
          }

          return {
            // Giữ id và toàn bộ cards.
            ...lane,

            // Chỉ đổi vị trí lane.
            position: {
              ...generatedLane.position,
            },
          };
        }
      ),
    },
  };
}