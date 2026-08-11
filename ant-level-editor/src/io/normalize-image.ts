import { GAMEPLAY_VISUAL } from
  "../config/gameplay-visual";

export async function normalizeImageTo40x40(
  file: File,
  alphaCutoff = 10
): Promise<HTMLCanvasElement> {
  const bitmap =
    await createImageBitmap(file);

  // Canvas chứa ảnh gốc.
  const sourceCanvas =
    document.createElement("canvas");

  sourceCanvas.width = bitmap.width;
  sourceCanvas.height = bitmap.height;

  const sourceContext =
    sourceCanvas.getContext("2d", {
      willReadFrequently: true,
    });

  if (!sourceContext) {
    bitmap.close();

    throw new Error(
      "Cannot create source canvas context."
    );
  }

  sourceContext.imageSmoothingEnabled = false;

  sourceContext.drawImage(
    bitmap,
    0,
    0
  );

  bitmap.close();

  const sourceImageData =
    sourceContext.getImageData(
      0,
      0,
      sourceCanvas.width,
      sourceCanvas.height
    );

  const pixels = sourceImageData.data;

  let minX = sourceCanvas.width;
  let minY = sourceCanvas.height;
  let maxX = -1;
  let maxY = -1;

  // Tìm bounds chứa pixel không trong suốt.
  for (
    let y = 0;
    y < sourceCanvas.height;
    y++
  ) {
    for (
      let x = 0;
      x < sourceCanvas.width;
      x++
    ) {
      const pixelIndex =
        (y * sourceCanvas.width + x) * 4;

      const alpha =
        pixels[pixelIndex + 3];

      if (alpha <= alphaCutoff) {
        continue;
      }

      minX = Math.min(minX, x);
      minY = Math.min(minY, y);
      maxX = Math.max(maxX, x);
      maxY = Math.max(maxY, y);
    }
  }

  if (maxX < minX || maxY < minY) {
    throw new Error(
      "PNG contains no visible pixels."
    );
  }

  const croppedWidth =
    maxX - minX + 1;

  const croppedHeight =
    maxY - minY + 1;

  const targetWidth =
    GAMEPLAY_VISUAL.importImageWidth;

  const targetHeight =
    GAMEPLAY_VISUAL.importImageHeight;

  // Canvas kết quả luôn đúng 40×40.
  const targetCanvas =
    document.createElement("canvas");

  targetCanvas.width = targetWidth;
  targetCanvas.height = targetHeight;

  const targetContext =
    targetCanvas.getContext("2d", {
      willReadFrequently: true,
    });

  if (!targetContext) {
    throw new Error(
      "Cannot create target canvas context."
    );
  }

  targetContext.clearRect(
    0,
    0,
    targetWidth,
    targetHeight
  );

  // Quan trọng với pixel-art.
  targetContext.imageSmoothingEnabled = false;

  // Giữ đúng tỷ lệ ảnh, không kéo méo.
  const scale = Math.min(
    targetWidth / croppedWidth,
    targetHeight / croppedHeight
  );

  const drawnWidth = Math.max(
    1,
    Math.round(croppedWidth * scale)
  );

  const drawnHeight = Math.max(
    1,
    Math.round(croppedHeight * scale)
  );

  // Căn giữa ảnh trong canvas 40×40.
  const offsetX = Math.floor(
    (targetWidth - drawnWidth) / 2
  );

  const offsetY = Math.floor(
    (targetHeight - drawnHeight) / 2
  );

  targetContext.drawImage(
    sourceCanvas,

    // Vùng lấy từ ảnh gốc.
    minX,
    minY,
    croppedWidth,
    croppedHeight,

    // Vùng vẽ vào canvas 40×40.
    offsetX,
    offsetY,
    drawnWidth,
    drawnHeight
  );

  return targetCanvas;
}