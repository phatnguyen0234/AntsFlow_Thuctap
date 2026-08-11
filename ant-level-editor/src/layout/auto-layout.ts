import { GAMEPLAY_VISUAL } from
  "../config/gameplay-visual";

export interface GridPosition {
  x: number;
  y: number;
}

export interface AutoLayoutInput {
  gridWidth: number;
  gridHeight: number;

  // Đây là colored/transparent-cropped bounds,
  // không phải lúc nào cũng là 40×40.
  mapWidth: number;
  mapHeight: number;
}

export interface AutoLayoutLane {
  id: 0 | 1 | 2;
  position: GridPosition;
}

export interface AutoLayoutResult {
  mapOrigin: GridPosition;
  hole: GridPosition;
  waitingSlots: GridPosition[];
  lanes: AutoLayoutLane[];
}

function isInsideGrid(
  position: GridPosition,
  width: number,
  height: number
): boolean {
  return (
    position.x >= 0 &&
    position.y >= 0 &&
    position.x < width &&
    position.y < height
  );
}

export function createAutoLayout(
  input: AutoLayoutInput
): AutoLayoutResult {
  const {
    gridWidth,
    gridHeight,
    mapWidth,
    mapHeight,
  } = input;

  if (
    !Number.isInteger(gridWidth) ||
    !Number.isInteger(gridHeight) ||
    gridWidth <= 0 ||
    gridHeight <= 0
  ) {
    throw new Error(
      "Grid size must contain positive integers."
    );
  }

  if (
    !Number.isInteger(mapWidth) ||
    !Number.isInteger(mapHeight) ||
    mapWidth <= 0 ||
    mapHeight <= 0
  ) {
    throw new Error(
      "Map size must contain positive integers."
    );
  }

  if (
    mapWidth > gridWidth ||
    mapHeight > gridHeight
  ) {
    throw new Error(
      "Map is larger than the level grid."
    );
  }

  const centerX =
    Math.floor((gridWidth - 1) / 2);

  const topMargin = Math.max(
    1,
    Math.round(
      gridHeight *
      GAMEPLAY_VISUAL.mapTopMarginRatio
    )
  );

  const mapOriginX = Math.floor(
    (gridWidth - mapWidth) / 2
  );

  const mapOriginY =
    gridHeight - topMargin - mapHeight;

  const hole: GridPosition = {
    x: centerX,
    y:
      mapOriginY -
      GAMEPLAY_VISUAL.mapHoleGapCells,
  };

  const waitingY = Math.round(
    (gridHeight - 1) *
    GAMEPLAY_VISUAL.waitingYRatioFromBottom
  );

  const laneY = Math.round(
    (gridHeight - 1) *
    GAMEPLAY_VISUAL.laneYRatioFromBottom
  );

  const waitingGap = Math.max(
    2,
    Math.round(
      gridWidth *
      GAMEPLAY_VISUAL.waitingXGapRatio
    )
  );

  const laneGap = Math.max(
    3,
    Math.round(
      gridWidth *
      GAMEPLAY_VISUAL.laneXGapRatio
    )
  );

  const waitingSlots: GridPosition[] =
    [-2, -1, 0, 1, 2].map(offset => ({
      x: centerX + offset * waitingGap,
      y: waitingY,
    }));

  const lanes: AutoLayoutLane[] = [
    {
      id: 0,
      position: {
        x: centerX - laneGap,
        y: laneY,
      },
    },
    {
      id: 1,
      position: {
        x: centerX,
        y: laneY,
      },
    },
    {
      id: 2,
      position: {
        x: centerX + laneGap,
        y: laneY,
      },
    },
  ];

  if (mapOriginY < 0) {
    throw new Error(
      "Map does not leave enough vertical space."
    );
  }

  if (hole.y <= waitingY) {
    throw new Error(
      "Not enough space between map, hole and waiting slots."
    );
  }

  if (waitingY <= laneY) {
    throw new Error(
      "Waiting slots must be above queue lanes."
    );
  }

  const allLayoutPositions = [
    hole,
    ...waitingSlots,
    ...lanes.map(lane => lane.position),
  ];

  const hasOutOfBoundsPosition =
    allLayoutPositions.some(
      position =>
        !isInsideGrid(
          position,
          gridWidth,
          gridHeight
        )
    );

  if (hasOutOfBoundsPosition) {
    throw new Error(
      "Generated layout exceeds grid bounds."
    );
  }

  return {
    mapOrigin: {
      x: mapOriginX,
      y: mapOriginY,
    },
    hole,
    waitingSlots,
    lanes,
  };
}