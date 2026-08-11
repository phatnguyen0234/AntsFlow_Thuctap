import {
  ANT_COLOR_PALETTE,
  tokenToCell,
} from "../level/colors";

import type {
  AntColorName,
  GridPosition,
  LevelV1,
} from "../level/level-v1";

import type {
  MapColorCount,
} from "../map/count-map-colors";

import {
  validateQueue,
} from "./queue-validator";

export interface LevelValidationIssue {
  code: string;
  path: string;
  message: string;
}

export interface LevelValidationResult {
  errors: LevelValidationIssue[];
  warnings: LevelValidationIssue[];
  isValid: boolean;
}

const LEVEL_ID_PATTERN =
  /^[A-Za-z0-9_-]+$/;

const CROSS_QUEUE_CODES =
  new Set<string>([
    "MAP_COLOR_HAS_NO_CARD",
    "QUEUE_COLOR_NOT_ON_MAP",
    "COLOR_TOTAL_MISMATCH",
  ]);

function addError(
  errors: LevelValidationIssue[],
  code: string,
  path: string,
  message: string
) {
  errors.push({
    code,
    path,
    message,
  });
}

function addWarning(
  warnings: LevelValidationIssue[],
  code: string,
  path: string,
  message: string
) {
  warnings.push({
    code,
    path,
    message,
  });
}

function positionKey(
  position: GridPosition
): string {
  return (
    `${position.x},` +
    `${position.y}`
  );
}

function validatePosition(
  position:
    | GridPosition
    | null
    | undefined,
  path: string,
  grid:
    | LevelV1["grid"]
    | null
    | undefined,
  errors: LevelValidationIssue[]
): boolean {
  if (!position) {
    addError(
      errors,
      "POSITION_REQUIRED",
      path,
      `${path} is required.`
    );

    return false;
  }

  if (
    !Number.isInteger(position.x) ||
    !Number.isInteger(position.y)
  ) {
    addError(
      errors,
      "POSITION_NOT_INTEGER",
      path,
      `${path} coordinates must be integers.`
    );

    return false;
  }

  if (
    position.x < 0 ||
    position.y < 0
  ) {
    addError(
      errors,
      "POSITION_NEGATIVE",
      path,
      `${path} must not contain negative coordinates.`
    );

    return false;
  }

  const canCheckBounds =
    grid !== null &&
    grid !== undefined &&
    Number.isInteger(grid.width) &&
    Number.isInteger(grid.height) &&
    grid.width > 0 &&
    grid.height > 0;

  if (
    canCheckBounds &&
    (
      position.x >= grid.width ||
      position.y >= grid.height
    )
  ) {
    addError(
      errors,
      "POSITION_OUT_OF_BOUNDS",
      path,
      `${path} (${position.x}, ${position.y}) ` +
      `is outside grid ` +
      `${grid.width}×${grid.height}.`
    );

    return false;
  }

  return true;
}

export function validateLevel(
  level: LevelV1
): LevelValidationResult {
  const errors:
    LevelValidationIssue[] = [];

  const warnings:
    LevelValidationIssue[] = [];

  if (!level) {
    addError(
      errors,
      "ROOT_NULL",
      "$",
      "Level root is null."
    );

    return {
      errors,
      warnings,
      isValid: false,
    };
  }

  // Root metadata
  if (level.schemaVersion !== 1) {
    addError(
      errors,
      "SCHEMA_VERSION",
      "schemaVersion",
      "schemaVersion must be 1."
    );
  }

  if (
    typeof level.levelId !==
      "string" ||
    level.levelId.trim() === ""
  ) {
    addError(
      errors,
      "LEVEL_ID_EMPTY",
      "levelId",
      "levelId must not be empty."
    );
  } else if (
    !LEVEL_ID_PATTERN.test(
      level.levelId
    )
  ) {
    addError(
      errors,
      "LEVEL_ID_INVALID",
      "levelId",
      "levelId may only contain letters, " +
      "numbers, '-' and '_'."
    );
  }

  if (
    !Number.isInteger(level.order) ||
    level.order <= 0
  ) {
    addError(
      errors,
      "ORDER_INVALID",
      "order",
      "order must be a positive integer."
    );
  }

  // Grid
  const grid = level.grid;

  let gridIsValid = true;

  if (!grid) {
    addError(
      errors,
      "GRID_REQUIRED",
      "grid",
      "grid is required."
    );

    gridIsValid = false;
  } else {
    if (
      !Number.isInteger(grid.width) ||
      grid.width <= 0
    ) {
      addError(
        errors,
        "GRID_WIDTH",
        "grid.width",
        "grid.width must be a positive integer."
      );

      gridIsValid = false;
    }

    if (
      !Number.isInteger(grid.height) ||
      grid.height <= 0
    ) {
      addError(
        errors,
        "GRID_HEIGHT",
        "grid.height",
        "grid.height must be a positive integer."
      );

      gridIsValid = false;
    }

    if (
      !Number.isFinite(grid.cellSize) ||
      grid.cellSize <= 0
    ) {
      addError(
        errors,
        "GRID_CELL_SIZE",
        "grid.cellSize",
        "grid.cellSize must be finite and greater than 0."
      );

      gridIsValid = false;
    }
  }

  // Map
  const map = level.map;

  const mapCountByColor =
    new Map<AntColorName, number>();

  let mapCanBeCounted = false;

  if (!map) {
    addError(
      errors,
      "MAP_REQUIRED",
      "map",
      "map is required."
    );
  } else {
    const originIsValid =
      validatePosition(
        map.origin,
        "map.origin",
        grid,
        errors
      );

    const rows =
      map.rowsTopToBottom;

    let mapStructureIsValid = true;
    let expectedWidth = -1;
    let blockCount = 0;

    if (
      !Array.isArray(rows) ||
      rows.length === 0
    ) {
      addError(
        errors,
        "MAP_ROWS_REQUIRED",
        "map.rowsTopToBottom",
        "Map must contain at least one row."
      );

      mapStructureIsValid = false;
    } else {
      rows.forEach(
        (row, rowIndex) => {
          const rowPath =
            `map.rowsTopToBottom[${rowIndex}]`;

          if (
            typeof row !== "string"
          ) {
            addError(
              errors,
              "MAP_ROW_INVALID",
              rowPath,
              `${rowPath} must be a string.`
            );

            mapStructureIsValid = false;
            return;
          }

          if (expectedWidth < 0) {
            expectedWidth =
              row.length;
          } else if (
            row.length !==
            expectedWidth
          ) {
            addError(
              errors,
              "MAP_ROW_WIDTH",
              rowPath,
              `${rowPath} has width ` +
              `${row.length}, expected ` +
              `${expectedWidth}.`
            );

            mapStructureIsValid = false;
          }

          for (
            let x = 0;
            x < row.length;
            x++
          ) {
            const token = row[x];
            const cell =
              tokenToCell(token);

            if (cell === null) {
              addError(
                errors,
                "MAP_TOKEN_INVALID",
                `${rowPath}[${x}]`,
                `Invalid map token '${token}'.`
              );

              mapStructureIsValid =
                false;

              continue;
            }

            if (cell === "Empty") {
              continue;
            }

            blockCount++;

            const currentCount =
              mapCountByColor.get(
                cell
              ) ?? 0;

            mapCountByColor.set(
              cell,
              currentCount + 1
            );
          }
        }
      );
    }

    if (expectedWidth <= 0) {
      addError(
        errors,
        "MAP_WIDTH_EMPTY",
        "map.rowsTopToBottom",
        "Map rows must contain at least one column."
      );

      mapStructureIsValid = false;
    }

    if (blockCount === 0) {
      addError(
        errors,
        "MAP_EMPTY",
        "map.rowsTopToBottom",
        "Map must contain at least one colored block."
      );

      mapStructureIsValid = false;
    }

    if (
      originIsValid &&
      grid &&
      gridIsValid &&
      expectedWidth > 0 &&
      Array.isArray(rows)
    ) {
      const rightExclusive =
        map.origin.x +
        expectedWidth;

      const topExclusive =
        map.origin.y +
        rows.length;

      if (
        rightExclusive >
        grid.width
      ) {
        addError(
          errors,
          "MAP_EXCEEDS_WIDTH",
          "map",
          "Map exceeds grid width after applying map.origin."
        );
      }

      if (
        topExclusive >
        grid.height
      ) {
        addError(
          errors,
          "MAP_EXCEEDS_HEIGHT",
          "map",
          "Map exceeds grid height after applying map.origin."
        );
      }

      const leftMargin =
        map.origin.x;

      const rightMargin =
        grid.width -
        rightExclusive;

      const bottomMargin =
        map.origin.y;

      const topMargin =
        grid.height -
        topExclusive;

      if (
        leftMargin < 1 ||
        rightMargin < 1 ||
        bottomMargin < 1 ||
        topMargin < 1
      ) {
        addWarning(
          warnings,
          "MAP_CORRIDOR_SMALL",
          "map.origin",
          "Map should leave at least one empty grid cell " +
          "around every side for ant pathfinding."
        );
      }
    }

    mapCanBeCounted =
      mapStructureIsValid;
  }

  const mapColorCounts:
    MapColorCount[] =
    ANT_COLOR_PALETTE
      .map(definition => ({
        color: definition.name,
        token: definition.token,
        hex: definition.hex,

        count:
          mapCountByColor.get(
            definition.name
          ) ?? 0,
      }))
      .filter(
        item => item.count > 0
      );

  // Layout
  const layout = level.layout;

  const occupiedLayoutPositions =
    new Set<string>();

  if (!layout) {
    addError(
      errors,
      "LAYOUT_REQUIRED",
      "layout",
      "layout is required."
    );
  } else {
    const holeIsValid =
      validatePosition(
        layout.hole,
        "layout.hole",
        grid,
        errors
      );

    if (holeIsValid) {
      occupiedLayoutPositions.add(
        positionKey(
          layout.hole
        )
      );
    }

    if (
      !Array.isArray(
        layout.waitingSlots
      )
    ) {
      addError(
        errors,
        "WAITING_SLOTS_REQUIRED",
        "layout.waitingSlots",
        "layout.waitingSlots is required."
      );
    } else {
      if (
        layout.waitingSlots.length !==
        5
      ) {
        addError(
          errors,
          "WAITING_SLOT_COUNT",
          "layout.waitingSlots",
          "layout.waitingSlots must contain exactly 5 positions."
        );
      }

      layout.waitingSlots.forEach(
        (position, index) => {
          const path =
            `layout.waitingSlots[${index}]`;

          const isValid =
            validatePosition(
              position,
              path,
              grid,
              errors
            );

          if (!isValid) {
            return;
          }

          const key =
            positionKey(position);

          if (
            occupiedLayoutPositions.has(
              key
            )
          ) {
            addError(
              errors,
              "LAYOUT_POSITION_OVERLAP",
              path,
              `${path} overlaps another layout position.`
            );

            return;
          }

          occupiedLayoutPositions.add(
            key
          );
        }
      );
    }
  }

  // Queue configuration và lane positions
  const queue = level.queue;

  let queueCanBeValidated = true;

  if (!queue) {
    addError(
      errors,
      "QUEUE_REQUIRED",
      "queue",
      "queue is required."
    );

    queueCanBeValidated = false;
  } else {
    if (
      queue.visibleCardsPerLane !==
      3
    ) {
      addError(
        errors,
        "VISIBLE_CARD_COUNT",
        "queue.visibleCardsPerLane",
        "queue.visibleCardsPerLane must be 3."
      );
    }

    if (
      queue.onlyFrontCardClickable !==
      true
    ) {
      addError(
        errors,
        "FRONT_CARD_CLICKABLE",
        "queue.onlyFrontCardClickable",
        "queue.onlyFrontCardClickable must be true."
      );
    }

    if (
      !Array.isArray(queue.lanes)
    ) {
      addError(
        errors,
        "QUEUE_LANES_REQUIRED",
        "queue.lanes",
        "queue.lanes is required."
      );

      queueCanBeValidated = false;
    } else {
      const lanePositionKeys =
        new Set<string>();

      queue.lanes.forEach(
        (lane, laneIndex) => {
          const lanePath =
            `queue.lanes[${laneIndex}]`;

          if (!lane) {
            addError(
              errors,
              "QUEUE_LANE_NULL",
              lanePath,
              `${lanePath} must not be null.`
            );

            queueCanBeValidated =
              false;

            return;
          }

          const positionIsValid =
            validatePosition(
              lane.position,
              `${lanePath}.position`,
              grid,
              errors
            );

          if (positionIsValid) {
            const key =
              positionKey(
                lane.position
              );

            if (
              lanePositionKeys.has(
                key
              )
            ) {
              addError(
                errors,
                "LANE_POSITION_DUPLICATE",
                `${lanePath}.position`,
                "Lane position overlaps another lane."
              );
            }

            if (
              occupiedLayoutPositions.has(
                key
              )
            ) {
              addError(
                errors,
                "LANE_LAYOUT_OVERLAP",
                `${lanePath}.position`,
                "Lane overlaps hole or waiting slot."
              );
            }

            lanePositionKeys.add(key);
          }

          if (
            !Array.isArray(
              lane.cards
            )
          ) {
            addError(
              errors,
              "LANE_CARDS_REQUIRED",
              `${lanePath}.cards`,
              `${lanePath}.cards is required.`
            );

            queueCanBeValidated =
              false;
          } else if (
            lane.cards.some(
              card => !card
            )
          ) {
            addError(
              errors,
              "QUEUE_CARD_NULL",
              `${lanePath}.cards`,
              `${lanePath}.cards contains a null card.`
            );

            queueCanBeValidated =
              false;
          }
        }
      );
    }
  }

  // Tái sử dụng queue validator hiện tại.
  if (
    queue &&
    queueCanBeValidated
  ) {
    const queueResult =
      validateQueue(
        mapColorCounts,
        queue.lanes
      );

    queueResult.errors.forEach(
      issue => {
        // Không báo lỗi cân bằng dây chuyền
        // nếu bản thân map chưa đếm được.
        if (
          !mapCanBeCounted &&
          CROSS_QUEUE_CODES.has(
            issue.code
          )
        ) {
          return;
        }

        const path =
          issue.laneId === undefined
            ? "queue"
            : issue.cardIndex ===
                undefined
              ? `queue.lanes[id=${issue.laneId}]`
              : `queue.lanes[id=${issue.laneId}].cards[${issue.cardIndex}]`;

        addError(
          errors,
          issue.code,
          path,
          issue.message
        );
      }
    );

    queueResult.warnings.forEach(
      issue => {
        const path =
          issue.laneId === undefined
            ? "queue"
            : `queue.lanes[id=${issue.laneId}]`;

        addWarning(
          warnings,
          issue.code,
          path,
          issue.message
        );
      }
    );
  }

  return {
    errors,
    warnings,
    isValid:
      errors.length === 0,
  };
}