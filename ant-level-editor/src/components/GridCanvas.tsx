import {
  useEffect,
  useRef,
  type PointerEvent as ReactPointerEvent,
} from "react";

import {
  calculateBlockPixelMetrics,
} from "../layout/cell-size";

import {
  getCellDisplayColor,
  type CellType,
} from "../level/colors";


interface GridCanvasProps {
  width: number;
  height: number;
  cellPixelSize: number;
  cells: CellType[];
  onPaintCell: (index: number) => void;
}


export function GridCanvas({
  width,
  height,
  cellPixelSize,
  cells,
  onPaintCell,
}: GridCanvasProps) {
  const canvasRef =
    useRef<HTMLCanvasElement | null>(null);

  const isPaintingRef = useRef(false);
  const lastPaintedIndexRef = useRef(-1);

  const canvasWidth =
    width * cellPixelSize;

  const canvasHeight =
    height * cellPixelSize;

  useEffect(() => {
    const canvas = canvasRef.current;

    if (!canvas) {
      return;
    }

    const context =
      canvas.getContext("2d");

    if (!context) {
      return;
    }

    const pixelRatio =
      window.devicePixelRatio || 1;

    canvas.width =
      Math.round(canvasWidth * pixelRatio);

    canvas.height =
      Math.round(canvasHeight * pixelRatio);

    canvas.style.width =
      `${canvasWidth}px`;

    canvas.style.height =
      `${canvasHeight}px`;

    context.setTransform(
      pixelRatio,
      0,
      0,
      pixelRatio,
      0,
      0
    );

    context.clearRect(
      0,
      0,
      canvasWidth,
      canvasHeight
    );

    const {
      blockSize,
      inset,
    } = calculateBlockPixelMetrics(
      cellPixelSize
    );

    for (let gridY = 0;
         gridY < height;
         gridY++) {
      for (let gridX = 0;
           gridX < width;
           gridX++) {
        const index =
          gridY * width + gridX;

        const cell =
          cells[index] ?? "Empty";

        // Canvas Y đi từ trên xuống,
        // grid Unity Y đi từ dưới lên.
        const screenRow =
          height - 1 - gridY;

        const screenX =
          gridX * cellPixelSize;

        const screenY =
          screenRow * cellPixelSize;

        // Nền của cell.
        context.fillStyle = "#181818";

        context.fillRect(
          screenX,
          screenY,
          cellPixelSize,
          cellPixelSize
        );

        // Chỉ vẽ block nếu cell không rỗng.
        if (cell !== "Empty") {
          context.fillStyle =
            getCellDisplayColor(cell);

          context.fillRect(
            screenX + inset,
            screenY + inset,
            blockSize,
            blockSize
          );
        }

        // Đường grid.
        context.strokeStyle = "#3f3f3f";
        context.lineWidth = 1;

        context.strokeRect(
          screenX + 0.5,
          screenY + 0.5,
          cellPixelSize - 1,
          cellPixelSize - 1
        );
      }
    }
  }, [
    width,
    height,
    cellPixelSize,
    cells,
    canvasWidth,
    canvasHeight,
  ]);

  function getCellIndex(
    event: ReactPointerEvent<HTMLCanvasElement>
  ): number | null {
    const canvas = canvasRef.current;

    if (!canvas) {
      return null;
    }

    const rect =
      canvas.getBoundingClientRect();

    const pointerX =
      (event.clientX - rect.left) *
      (canvasWidth / rect.width);

    const pointerY =
      (event.clientY - rect.top) *
      (canvasHeight / rect.height);

    const gridX =
      Math.floor(pointerX / cellPixelSize);

    const screenRow =
      Math.floor(pointerY / cellPixelSize);

    const gridY =
      height - 1 - screenRow;

    if (
      gridX < 0 ||
      gridY < 0 ||
      gridX >= width ||
      gridY >= height
    ) {
      return null;
    }

    return gridY * width + gridX;
  }

  function paintFromPointer(
    event: ReactPointerEvent<HTMLCanvasElement>
  ) {
    const index = getCellIndex(event);

    if (
      index === null ||
      index === lastPaintedIndexRef.current
    ) {
      return;
    }

    lastPaintedIndexRef.current = index;
    onPaintCell(index);
  }

  function handlePointerDown(
    event: ReactPointerEvent<HTMLCanvasElement>
  ) {
    event.preventDefault();

    event.currentTarget.setPointerCapture(
      event.pointerId
    );

    isPaintingRef.current = true;
    lastPaintedIndexRef.current = -1;

    paintFromPointer(event);
  }

  function handlePointerMove(
    event: ReactPointerEvent<HTMLCanvasElement>
  ) {
    if (!isPaintingRef.current) {
      return;
    }

    paintFromPointer(event);
  }

  function stopPainting() {
    isPaintingRef.current = false;
    lastPaintedIndexRef.current = -1;
  }

  return (
    <canvas
      ref={canvasRef}
      className="grid-canvas"
      onPointerDown={handlePointerDown}
      onPointerMove={handlePointerMove}
      onPointerUp={stopPainting}
      onPointerCancel={stopPainting}
      onLostPointerCapture={stopPainting}
    />
  );
}