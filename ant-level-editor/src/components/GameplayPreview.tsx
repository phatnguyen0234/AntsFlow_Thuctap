import {
  GAMEPLAY_VISUAL,
} from "../config/gameplay-visual";

import {
  calculateBlockPixelMetrics,
} from "../layout/cell-size";

import type {
  AutoLayoutResult,
} from "../layout/auto-layout";

import {
  getCellDisplayColor,
  type CellType,
} from "../level/colors";

import type {
  QueueLaneCards,
} from "../queue/generate-queue";

interface GameplayPreviewProps {
  gridWidth: number;
  gridHeight: number;

  mapWidth: number;
  mapHeight: number;

  previewCellSize: number;
  worldCellSize: number;

  cells: readonly CellType[];
  layout: AutoLayoutResult;
  lanes: readonly QueueLaneCards[];
}

function getReadableTextColor(
  hex: string
): string {
  const value = Number.parseInt(
    hex.replace("#", ""),
    16
  );

  const red = (value >> 16) & 255;
  const green = (value >> 8) & 255;
  const blue = value & 255;

  const brightness =
    red * 0.299 +
    green * 0.587 +
    blue * 0.114;

  return brightness > 160
    ? "#171717"
    : "#FFFFFF";
}

export function GameplayPreview({
  gridWidth,
  gridHeight,
  mapWidth,
  mapHeight,
  previewCellSize,
  worldCellSize,
  cells,
  layout,
  lanes,
}: GameplayPreviewProps) {
  const stageWidth =
    gridWidth * previewCellSize;

  const stageHeight =
    gridHeight * previewCellSize;

  const {
    blockSize,
    inset,
  } = calculateBlockPixelMetrics(
    previewCellSize
  );

  const holeWidth =
    previewCellSize * 2.2;

  const holeHeight =
    previewCellSize * 1.35;

  const waitingSlotSize =
    previewCellSize * 1.55;

  // Kích thước nhỏ để ba card nằm gọn trong grid.
  const cardWidth =
    previewCellSize * 5.2;

  const cardHeight =
    previewCellSize * 1.65;

  const cardGap =
    previewCellSize * 0.35;

  function getCellCenterX(x: number) {
    return (
      (x + 0.5) *
      previewCellSize
    );
  }

  function getCellCenterY(y: number) {
    return (
      (
        gridHeight -
        1 -
        y +
        0.5
      ) *
      previewCellSize
    );
  }

  function getCellTop(y: number) {
    return (
      (
        gridHeight -
        1 -
        y
      ) *
      previewCellSize
    );
  }

  return (
    <section className="gameplay-preview">
      <header className="gameplay-preview-header">
        <div>
          <h2>Gameplay Preview</h2>

          <p>
            Grid {gridWidth} × {gridHeight}
            {" · "}
            cellSize {worldCellSize}
          </p>
        </div>

        <p>
          Map origin: (
          {layout.mapOrigin.x},{" "}
          {layout.mapOrigin.y})
        </p>
      </header>

      <div className="gameplay-stage-scroll">
        <div
          className="gameplay-stage"
          style={{
            width: stageWidth,
            height: stageHeight,
          }}
        >
          {/* Vẽ map 40×40 vào level grid 40×64 */}
          {cells.map((cell, index) => {
            if (cell === "Empty") {
              return null;
            }

            const localX =
              index % mapWidth;

            const localY =
              Math.floor(
                index / mapWidth
              );

            if (
              localX >= mapWidth ||
              localY >= mapHeight
            ) {
              return null;
            }

            const gridX =
              layout.mapOrigin.x +
              localX;

            const gridY =
              layout.mapOrigin.y +
              localY;

            return (
              <span
                key={`block-${index}`}
                className="gameplay-block"
                style={{
                  left:
                    gridX *
                    previewCellSize +
                    inset,

                  top:
                    getCellTop(gridY) +
                    inset,

                  width: blockSize,
                  height: blockSize,

                  backgroundColor:
                    getCellDisplayColor(
                      cell
                    ),
                }}
              />
            );
          })}

          {/* Hole */}
          <span
            className="gameplay-hole"
            style={{
              left: getCellCenterX(
                layout.hole.x
              ),

              top: getCellCenterY(
                layout.hole.y
              ),

              width: holeWidth,
              height: holeHeight,
            }}
          />

          {/* Năm waiting slot */}
          {layout.waitingSlots.map(
            (slot, index) => (
              <span
                key={`waiting-${index}`}
                className={
                  "gameplay-waiting-slot"
                }
                style={{
                  left:
                    getCellCenterX(
                      slot.x
                    ),

                  top:
                    getCellCenterY(
                      slot.y
                    ),

                  width:
                    waitingSlotSize,

                  height:
                    waitingSlotSize,
                }}
              />
            )
          )}

          {/* Ba queue lane */}
          {layout.lanes.map(
            layoutLane => {
              const queueLane =
                lanes.find(
                  lane =>
                    lane.id ===
                    layoutLane.id
                );

              const visibleCards =
                (
                  queueLane?.cards ??
                  []
                ).slice(
                  0,
                  GAMEPLAY_VISUAL
                    .visibleCardsPerLane
                );

              return (
                <div
                  key={
                    `gameplay-lane-` +
                    layoutLane.id
                  }
                  className="gameplay-lane"
                  style={{
                    left:
                      getCellCenterX(
                        layoutLane
                          .position.x
                      ),

                    top:
                      getCellTop(
                        layoutLane
                          .position.y
                      ),

                    gap: cardGap,
                  }}
                >
                  {visibleCards.map(
                    (
                      card,
                      cardIndex
                    ) => {
                      const backgroundColor =
                        getCellDisplayColor(
                          card.color
                        );

                      return (
                        <div
                          key={
                            `${layoutLane.id}-` +
                            `${cardIndex}-` +
                            `${card.color}`
                          }
                          className={
                            cardIndex === 0
                              ? "gameplay-card gameplay-front-card"
                              : "gameplay-card"
                          }
                          style={{
                            width:
                              cardWidth,

                            height:
                              cardHeight,

                            backgroundColor,

                            color:
                              getReadableTextColor(
                                backgroundColor
                              ),
                          }}
                        >
                          {card.antCount}
                        </div>
                      );
                    }
                  )}
                </div>
              );
            }
          )}
        </div>
      </div>
    </section>
  );
}