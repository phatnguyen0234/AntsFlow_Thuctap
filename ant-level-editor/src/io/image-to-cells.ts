import { GAMEPLAY_VISUAL } from
  "../config/gameplay-visual";

import {
  ANT_COLOR_PALETTE,
  type CellType,
} from "../level/colors";

interface PaletteRgb {
  cell: CellType;
  r: number;
  g: number;
  b: number;
}

export interface ImageToCellsOptions {
  alphaCutoff?: number;

  // Sai lệch tối đa cho từng kênh RGB.
  channelTolerance?: number;
}

function hexToRgb(hex: string) {
  const value =
    hex.replace("#", "");

  if (value.length !== 6) {
    throw new Error(
      `Invalid hex color: ${hex}`
    );
  }

  return {
    r: Number.parseInt(
      value.slice(0, 2),
      16
    ),

    g: Number.parseInt(
      value.slice(2, 4),
      16
    ),

    b: Number.parseInt(
      value.slice(4, 6),
      16
    ),
  };
}

const RGB_PALETTE: PaletteRgb[] =
  ANT_COLOR_PALETTE.map(definition => {
    const rgb =
      hexToRgb(definition.hex);

    return {
      cell: definition.name,
      r: rgb.r,
      g: rgb.g,
      b: rgb.b,
    };
  });

export function imageCanvasToCells(
  canvas: HTMLCanvasElement,
  options: ImageToCellsOptions = {}
): CellType[] {
  const width =
    GAMEPLAY_VISUAL.importImageWidth;

  const height =
    GAMEPLAY_VISUAL.importImageHeight;

  if (
    canvas.width !== width ||
    canvas.height !== height
  ) {
    throw new Error(
      `Normalized image must be ` +
      `${width}×${height}, received ` +
      `${canvas.width}×${canvas.height}.`
    );
  }

  const alphaCutoff =
    options.alphaCutoff ?? 10;

  const channelTolerance =
    options.channelTolerance ?? 16;

  const context =
    canvas.getContext("2d", {
      willReadFrequently: true,
    });

  if (!context) {
    throw new Error(
      "Cannot read normalized image."
    );
  }

  const imageData =
    context.getImageData(
      0,
      0,
      width,
      height
    );

  const pixels = imageData.data;

  const cells: CellType[] =
    Array.from(
      { length: width * height },
      () => "Empty"
    );

  const unknownSamples: string[] = [];
  let unknownCount = 0;

  for (
    let sourceY = 0;
    sourceY < height;
    sourceY++
  ) {
    for (
      let x = 0;
      x < width;
      x++
    ) {
      const pixelIndex =
        (sourceY * width + x) * 4;

      const r = pixels[pixelIndex];
      const g = pixels[pixelIndex + 1];
      const b = pixels[pixelIndex + 2];
      const a = pixels[pixelIndex + 3];

      // Pixel trong suốt là cell rỗng.
      if (a <= alphaCutoff) {
        continue;
      }

      let closestColor:
        CellType | null = null;

      let closestDistance =
        Number.POSITIVE_INFINITY;

      for (const color of RGB_PALETTE) {
        const distance = Math.max(
          Math.abs(r - color.r),
          Math.abs(g - color.g),
          Math.abs(b - color.b)
        );

        if (distance < closestDistance) {
          closestDistance = distance;
          closestColor = color.cell;
        }
      }

      if (
        closestColor === null ||
        closestDistance >
          channelTolerance
      ) {
        unknownCount++;

        if (unknownSamples.length < 10) {
          unknownSamples.push(
            `(${x}, ${sourceY}) ` +
            `rgb(${r}, ${g}, ${b})`
          );
        }

        continue;
      }

      // Ảnh Y=0 ở trên.
      // State/Unity Y=0 ở dưới.
      const gridY =
        height - 1 - sourceY;

      const cellIndex =
        gridY * width + x;

      cells[cellIndex] =
        closestColor;
    }
  }

  if (unknownCount > 0) {
    throw new Error(
      `PNG contains ${unknownCount} ` +
      `unknown color pixels. ` +
      `Examples: ` +
      unknownSamples.join(", ")
    );
  }

  return cells;
}