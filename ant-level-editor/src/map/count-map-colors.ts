import {
  ANT_COLOR_PALETTE,
  type CellType,
} from "../level/colors";

import type {
  AntColorName,
} from "../level/level-v1";

export interface MapColorCount {
  color: AntColorName;
  token: string;
  hex: string;
  count: number;
}

export function countMapColors(
  cells: readonly CellType[]
): MapColorCount[] {
  const countByColor =
    new Map<AntColorName, number>();

  for (const cell of cells) {
    if (cell === "Empty") {
      continue;
    }

    const currentCount =
      countByColor.get(cell) ?? 0;

    countByColor.set(
      cell,
      currentCount + 1
    );
  }

  return ANT_COLOR_PALETTE
    .map(definition => ({
      color: definition.name,
      token: definition.token,
      hex: definition.hex,
      count:
        countByColor.get(
          definition.name
        ) ?? 0,
    }))
    .filter(item => item.count > 0);
}