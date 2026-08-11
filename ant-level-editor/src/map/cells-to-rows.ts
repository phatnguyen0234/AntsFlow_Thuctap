import {
  cellToToken,
  type CellType,
} from "../level/colors";

export function cellsToRowsTopToBottom(
  cells: readonly CellType[],
  width: number,
  height: number
): string[] {
  if (
    !Number.isInteger(width) ||
    !Number.isInteger(height) ||
    width <= 0 ||
    height <= 0
  ) {
    throw new Error(
      "Map width and height must be positive integers."
    );
  }

  const expectedCellCount =
    width * height;

  if (
    cells.length !==
    expectedCellCount
  ) {
    throw new Error(
      `Expected ${expectedCellCount} cells, ` +
      `received ${cells.length}.`
    );
  }

  const rows: string[] = [];

  // JSON row 0 phải là hàng trên cùng.
  for (
    let rowIndex = 0;
    rowIndex < height;
    rowIndex++
  ) {
    const gridY =
      height - 1 - rowIndex;

    let row = "";

    for (
      let x = 0;
      x < width;
      x++
    ) {
      const cellIndex =
        gridY * width + x;

      const cell =
        cells[cellIndex] ??
        "Empty";

      row += cellToToken(cell);
    }

    rows.push(row);
  }

  return rows;
}