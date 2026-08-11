import {
  useState,
  type ChangeEvent,
} from "react";
import "./App.css";

import {
  GridCanvas,
} from "./components/GridCanvas";

import {
  ANT_COLOR_PALETTE,
  type CellType,
} from "./level/colors";

import {
  normalizeImageTo40x40,
} from "./io/normalize-image";

import {
  imageCanvasToCells,
} from "./io/image-to-cells";

import {
  countMapColors,
} from "./map/count-map-colors";

import {
  GameplayPreview,
} from "./components/GameplayPreview";

import {
  createAutoLayout,
} from "./layout/auto-layout";

import {
  calculateCellSize,
} from "./layout/cell-size";

import {
  createEmptyQueueLanes,
  generateQueueFromMap,
  type QueueLaneCards,
} from "./queue/generate-queue";

import {
  QueueEditor,
} from "./components/QueueEditor";

import {
  validateQueue,
} from "./validation/queue-validator";

import {
  QueueValidationPanel,
} from "./components/QueueValidationPanel";

import {
  buildLevelV1,
} from "./level/build-level-v1";

import {
  validateLevel,
} from "./validation/level-validator";

import {
  LevelValidationPanel,
} from "./components/LevelValidationPanel";

import { downloadLevelJson } from "./io/level-json";
function App() {
  const width = 40;
  const height = 40;
  const cellPixelSize = 22;
  const levelGridWidth = 48;
const levelGridHeight = 64;

// Preview: 10 pixel cho mỗi grid cell.
const gameplayPreviewCellSize = 10;

const [
  levelId,
  setLevelId,
] = useState("level-001");

const [
  levelOrder,
  setLevelOrder,
] = useState(1);

  const [isImportingPng, setIsImportingPng] = useState(false);
const [importError, setImportError] =
  useState<string | null>(null);
const [importMessage, setImportMessage] =
  useState<string | null>(null);
  const [
    selectedBrush,
    setSelectedBrush,
  ] = useState<CellType>("Red");

  const [cells, setCells] =
    useState<CellType[]>(
      Array.from(
        { length: width * height },
        () => "Empty"
      )
    );

    const [queueLanes, setQueueLanes] =
  useState<QueueLaneCards[]>(
    () => createEmptyQueueLanes()
  );

    const mapColorCounts =
  countMapColors(cells);

const totalBlockCount =
  mapColorCounts.reduce(
    (total, item) =>
      total + item.count,
    0
  );

  const queueValidation =
  validateQueue(
    mapColorCounts,
    queueLanes
  );

  const gameplayLayout =
  createAutoLayout({
    gridWidth: levelGridWidth,
    gridHeight: levelGridHeight,

    // Map vẫn là 40×40.
    mapWidth: width,
    mapHeight: height,
  });

const levelCellSize =
  calculateCellSize(
    levelGridWidth,
    levelGridHeight
  );

  const currentLevel =
  buildLevelV1({
    levelId,
    order: levelOrder,

    gridWidth:
      levelGridWidth,

    gridHeight:
      levelGridHeight,

    cellSize:
      levelCellSize,

    mapWidth: width,
    mapHeight: height,

    cells,

    layout:
      gameplayLayout,

    queueLanes,
  });

const levelValidation =
  validateLevel(
    currentLevel
  );

  function paintCell(index: number) {
    setCells(currentCells => {
      const newCells = [...currentCells];

      newCells[index] = selectedBrush;

      return newCells;
    });
  }

  function handleGenerateCards() {
  if (mapColorCounts.length === 0) {
    return;
  }

  const generatedLanes =
    generateQueueFromMap(
      mapColorCounts
    );

  setQueueLanes(generatedLanes);
}
  
function handlePreviewJson() {
  console.log(
    JSON.stringify(
      currentLevel,
      null,
      2
    )
  );
}

function handleExportJson() {
  if (!levelValidation.isValid) {
    setImportError("Level đang có lỗi validation, chưa thể export JSON.");
    return;
  }

  downloadLevelJson(currentLevel);
  setImportMessage(`${currentLevel.levelId}.json exported successfully.`);
  setImportError(null);
}

  async function handleImportPng(
  event: ChangeEvent<HTMLInputElement>
) {
  const input = event.currentTarget;
  const file = input.files?.[0];

  if (!file) {
    return;
  }

  setImportError(null);
  setImportMessage(null);
  setIsImportingPng(true);

  try {
    const isPng =
      file.type === "image/png" ||
      file.name
        .toLowerCase()
        .endsWith(".png");

    if (!isPng) {
      throw new Error(
        "Please select a PNG file."
      );
    }

    const normalizedCanvas =
      await normalizeImageTo40x40(
        file,
        10
      );

    const importedCells =
      imageCanvasToCells(
        normalizedCanvas,
        {
          alphaCutoff: 10,
          channelTolerance: 16,
        }
      );

    // Chỉ thay Canvas khi toàn bộ ảnh hợp lệ.
    setCells(importedCells);
    
    const importedColorCounts =
  countMapColors(
    importedCells
  );

const generatedLanes =
  generateQueueFromMap(
    importedColorCounts
  );

setQueueLanes(
  generatedLanes
);
    setImportMessage(
      `${file.name} imported successfully ` +
      `and normalized to 40×40.`
    );
  } catch (error) {
    const message =
      error instanceof Error
        ? error.message
        : "Cannot import PNG.";

    setImportError(message);
  } finally {
    setIsImportingPng(false);

    // Cho phép chọn lại cùng một file.
    input.value = "";
  }
} 

  return (
    <div className="level-editor">
      <header className="toolbar">
        <button
  type="button"
  onClick={handlePreviewJson}
>
  Preview JSON
</button>

<button
  type="button"
  onClick={handleExportJson}
  disabled={!levelValidation.isValid}
>
  Export JSON
</button>

<button type="button">
  New Level
</button>
        <label
    className={
      isImportingPng
        ? "file-button disabled"
        : "file-button"
    }
  >
    {isImportingPng
      ? "Importing..."
      : "Import PNG"}

    <input
      className="file-input"
      type="file"
      accept="image/png,.png"
      disabled={isImportingPng}
      onChange={handleImportPng}
    />
  </label>
      </header>

      <main className="editor-content">
        <aside className="sidebar">
      <section className="level-metadata">
  <h2>Level Metadata</h2>

  <label>
    <span>Level ID</span>

    <input
      type="text"
      value={levelId}
      onChange={event =>
        setLevelId(
          event.currentTarget.value
        )
      }
    />
  </label>

  <label>
    <span>Order</span>

    <input
      type="number"
      min={1}
      step={1}
      value={levelOrder}
      onChange={event => {
        const value =
          Number.parseInt(
            event.currentTarget.value,
            10
          );

        setLevelOrder(
          Number.isNaN(value)
            ? 0
            : value
        );
      }}
    />
  </label>
</section>
  <h2>Brush</h2>

  {/* Nút xóa cell */}
  <button
    className={
      selectedBrush === "Empty"
        ? "brush-button selected"
        : "brush-button"
    }
    onClick={() =>
      setSelectedBrush("Empty")
    }
  >
    <span
      className="brush-swatch empty-swatch"
    />

    <span>Erase</span>
  </button>

  {/* Tự tạo button cho toàn bộ 14 màu */}
  {ANT_COLOR_PALETTE.map(color => (
    <button
      key={color.name}
      className={
        selectedBrush === color.name
          ? "brush-button selected"
          : "brush-button"
      }
      onClick={() =>
        setSelectedBrush(color.name)
      }
    >
      <span
        className="brush-swatch"
        style={{
          backgroundColor: color.hex,
        }}
      />

      <span>{color.name}</span>
    </button>
  ))}

  <p>
    Brush hiện tại:{" "}
    <strong>{selectedBrush}</strong>
  </p>
  {importMessage && (
  <p className="import-message">
    {importMessage}
  </p>
)}

{importError && (
  <p className="import-error">
    {importError}
  </p>
)}
<section className="map-statistics">
  <h3>Map Colors</h3>

  <p>
    Total blocks:{" "}
    <strong>
      {totalBlockCount}
    </strong>
  </p>

  {mapColorCounts.length === 0 ? (
    <p>Map chưa có block.</p>
  ) : (
    mapColorCounts.map(item => (
      <div
        className="map-color-count"
        key={item.color}
      >
        <span
          className="count-swatch"
          style={{
            backgroundColor: item.hex,
          }}
        />

        <span>{item.color}</span>

        <strong>{item.count}</strong>
      </div>
    ))
  )}

  <button
  type="button"
  className="generate-queue-button"
  disabled={
    mapColorCounts.length === 0
  }
  onClick={handleGenerateCards}
>
  Generate Cards From Map
</button>
</section>

</aside>

        <section className="map-area">
          <h2>Map Preview 40 × 40</h2>

          <div className="map-scroll">
            <GridCanvas
              width={width}
              height={height}
              cellPixelSize={cellPixelSize}
              cells={cells}
              onPaintCell={paintCell}
            />
          </div>
          <GameplayPreview
  gridWidth={levelGridWidth}
  gridHeight={levelGridHeight}
  mapWidth={width}
  mapHeight={height}
  previewCellSize={
    gameplayPreviewCellSize
  }
  worldCellSize={levelCellSize}
  cells={cells}
  layout={gameplayLayout}
  lanes={queueLanes}
/>
          <QueueEditor
          lanes={queueLanes}
          onChange={setQueueLanes}
          />
          <QueueValidationPanel
  result={queueValidation}
/>
<LevelValidationPanel
  result={levelValidation}
/>
        </section>
      </main>
    </div>
  );
}

export default App;