import {
  GAMEPLAY_VISUAL,
} from "../config/gameplay-visual";

import {
  getCellDisplayColor,
} from "../level/colors";

import type {
  QueueLaneCards,
} from "../queue/generate-queue";

interface QueuePreviewProps {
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

export function QueuePreview({
  lanes,
}: QueuePreviewProps) {
  const totalCardCount =
    lanes.reduce(
      (total, lane) =>
        total + lane.cards.length,
      0
    );

  return (
    <section className="queue-preview">
      <h2>Gameplay Queue Preview</h2>

      {totalCardCount === 0 ? (
        <p>
          Bấm Generate Cards để tạo queue.
        </p>
      ) : (
        <div className="queue-lanes">
          {lanes.map(lane => {
            const visibleCards =
              lane.cards.slice(
                0,
                GAMEPLAY_VISUAL
                  .visibleCardsPerLane
              );

            const hiddenCardCount =
              lane.cards.length -
              visibleCards.length;

            return (
              <div
                className="queue-lane"
                key={lane.id}
              >
                <h3>Lane {lane.id}</h3>

                <div
                  className="queue-card-list"
                  style={{
                    gap:
                      GAMEPLAY_VISUAL
                        .cardGapPx,
                  }}
                >
                  {visibleCards.map(
                    (card, cardIndex) => {
                      const backgroundColor =
                        getCellDisplayColor(
                          card.color
                        );

                      return (
                        <div
                          className={
                            cardIndex === 0
                              ? "queue-card front-card"
                              : "queue-card"
                          }
                          key={
                            `${lane.id}-` +
                            `${cardIndex}-` +
                            `${card.color}`
                          }
                          style={{
                            width:
                              GAMEPLAY_VISUAL
                                .cardWidthPx,
                            height:
                              GAMEPLAY_VISUAL
                                .cardHeightPx,
                            backgroundColor,
                            color:
                              getReadableTextColor(
                                backgroundColor
                              ),
                          }}
                        >
                          <strong>
                            {card.antCount}
                          </strong>
                        </div>
                      );
                    }
                  )}
                </div>

                {hiddenCardCount > 0 && (
                  <p className="hidden-card-count">
                    +{hiddenCardCount} card ẩn
                  </p>
                )}
              </div>
            );
          })}
        </div>
      )}
    </section>
  );
}