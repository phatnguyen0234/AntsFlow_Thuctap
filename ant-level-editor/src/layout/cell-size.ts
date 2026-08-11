import { GAMEPLAY_VISUAL } from
  "../config/gameplay-visual";

export function calculateCellSize(
  gridWidth: number,
  gridHeight: number
): number {
  if (
    !Number.isInteger(gridWidth) ||
    !Number.isInteger(gridHeight) ||
    gridWidth <= 0 ||
    gridHeight <= 0
  ) {
    throw new Error(
      "Grid width and height must be positive integers."
    );
  }

  const widthCellSize =
    GAMEPLAY_VISUAL.unitySafeWorldWidth /
    gridWidth;

  const heightCellSize =
    GAMEPLAY_VISUAL.unitySafeWorldHeight /
    gridHeight;

  const result = Math.min(
    widthCellSize,
    heightCellSize
  );

  // Hạn chế JSON có quá nhiều chữ số thập phân.
  return Math.round(result * 10000) / 10000;
}

export function calculateBlockWorldSize(
  cellSize: number
): number {
  if (!Number.isFinite(cellSize) || cellSize <= 0) {
    throw new Error(
      "cellSize must be greater than 0."
    );
  }

  return (
    cellSize *
    GAMEPLAY_VISUAL.blockFillRatio
  );
}

export function calculateBlockPixelMetrics(
  cellPixelSize: number
) {
  const blockSize =
    cellPixelSize *
    GAMEPLAY_VISUAL.blockFillRatio;

  const inset =
    (cellPixelSize - blockSize) / 2;

  return {
    blockSize,
    inset,
  };
}