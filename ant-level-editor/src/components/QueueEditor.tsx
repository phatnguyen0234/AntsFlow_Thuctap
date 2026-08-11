import {
  ANT_COLOR_PALETTE,
  getCellDisplayColor,
} from "../level/colors";

import type {
  AntColorName,
  QueueCardV1,
} from "../level/level-v1";

import type {
  QueueLaneCards,
} from "../queue/generate-queue";

type LaneId = QueueLaneCards["id"];

interface QueueEditorProps {
  lanes: readonly QueueLaneCards[];

  onChange: (
    nextLanes: QueueLaneCards[]
  ) => void;
}

export function QueueEditor({
  lanes,
  onChange,
}: QueueEditorProps) {
  function updateCard(
    laneId: LaneId,
    cardIndex: number,
    patch: Partial<QueueCardV1>
  ) {
    onChange(
      lanes.map(lane => {
        if (lane.id !== laneId) {
          return lane;
        }

        return {
          ...lane,

          cards: lane.cards.map(
            (card, index) =>
              index === cardIndex
                ? {
                    ...card,
                    ...patch,
                  }
                : card
          ),
        };
      })
    );
  }

  function addCard(
    laneId: LaneId
  ) {
    onChange(
      lanes.map(lane =>
        lane.id === laneId
          ? {
              ...lane,
              cards: [
                ...lane.cards,
                {
                  color: "Red",
                  antCount: 1,
                },
              ],
            }
          : lane
      )
    );
  }

  function removeCard(
    laneId: LaneId,
    cardIndex: number
  ) {
    onChange(
      lanes.map(lane =>
        lane.id === laneId
          ? {
              ...lane,
              cards:
                lane.cards.filter(
                  (_, index) =>
                    index !== cardIndex
                ),
            }
          : lane
      )
    );
  }

  function moveCardInLane(
    laneId: LaneId,
    cardIndex: number,
    offset: -1 | 1
  ) {
    onChange(
      lanes.map(lane => {
        if (lane.id !== laneId) {
          return lane;
        }

        const targetIndex =
          cardIndex + offset;

        if (
          targetIndex < 0 ||
          targetIndex >=
            lane.cards.length
        ) {
          return lane;
        }

        const cards = [...lane.cards];

        const currentCard =
          cards[cardIndex];

        const targetCard =
          cards[targetIndex];

        if (
          !currentCard ||
          !targetCard
        ) {
          return lane;
        }

        cards[cardIndex] =
          targetCard;

        cards[targetIndex] =
          currentCard;

        return {
          ...lane,
          cards,
        };
      })
    );
  }

  function moveCardToLane(
    sourceLaneId: LaneId,
    cardIndex: number,
    targetLaneId: LaneId
  ) {
    if (
      sourceLaneId === targetLaneId
    ) {
      return;
    }

    const sourceLane =
      lanes.find(
        lane =>
          lane.id === sourceLaneId
      );

    const movingCard =
      sourceLane?.cards[cardIndex];

    if (!movingCard) {
      return;
    }

    onChange(
      lanes.map(lane => {
        if (
          lane.id === sourceLaneId
        ) {
          return {
            ...lane,
            cards:
              lane.cards.filter(
                (_, index) =>
                  index !== cardIndex
              ),
          };
        }

        if (
          lane.id === targetLaneId
        ) {
          return {
            ...lane,
            cards: [
              ...lane.cards,
              {
                ...movingCard,
              },
            ],
          };
        }

        return lane;
      })
    );
  }

  return (
    <section className="queue-editor">
      <h2>Edit Queue</h2>

      <p>
        Card index 0 là card phía trước.
        Preview chỉ hiện ba card đầu.
      </p>

      <div className="queue-editor-lanes">
        {lanes.map(lane => (
          <article
            className="queue-editor-lane"
            key={lane.id}
          >
            <header className="queue-editor-lane-header">
              <h3>Lane {lane.id}</h3>

              <span>
                {lane.cards.length} cards
              </span>
            </header>

            <div className="queue-editor-card-list">
              {lane.cards.length === 0 && (
                <p>Lane đang trống.</p>
              )}

              {lane.cards.map(
                (card, cardIndex) => (
                  <div
                    className="queue-editor-card"
                    key={
                      `${lane.id}-` +
                      `${cardIndex}`
                    }
                  >
                    <div className="queue-editor-card-header">
                      <span
                        className="queue-editor-swatch"
                        style={{
                          backgroundColor:
                            getCellDisplayColor(
                              card.color
                            ),
                        }}
                      />

                      <strong>
                        Card {cardIndex}
                      </strong>

                      {cardIndex === 0 && (
                        <span className="front-badge">
                          Front
                        </span>
                      )}
                    </div>

                    <label className="queue-editor-field">
                      <span>Color</span>

                      <select
                        value={card.color}
                        onChange={event => {
                          const color =
                            event
                              .currentTarget
                              .value as
                              AntColorName;

                          updateCard(
                            lane.id,
                            cardIndex,
                            {
                              color,
                            }
                          );
                        }}
                      >
                        {ANT_COLOR_PALETTE.map(
                          color => (
                            <option
                              key={
                                color.name
                              }
                              value={
                                color.name
                              }
                            >
                              {color.name}
                            </option>
                          )
                        )}
                      </select>
                    </label>

                    <label className="queue-editor-field">
                      <span>Ant Count</span>

                      <input
                        type="number"
                        min={1}
                        step={1}
                        value={
                          card.antCount
                        }
                        onChange={event => {
                          const parsed =
                            Number.parseInt(
                              event
                                .currentTarget
                                .value,
                              10
                            );

                          const antCount =
                            Number.isFinite(
                              parsed
                            )
                              ? Math.max(
                                  1,
                                  parsed
                                )
                              : 1;

                          updateCard(
                            lane.id,
                            cardIndex,
                            {
                              antCount,
                            }
                          );
                        }}
                      />
                    </label>

                    <label className="queue-editor-field">
                      <span>Move to lane</span>

                      <select
                        value={lane.id}
                        onChange={event => {
                          const targetLaneId =
                            Number(
                              event
                                .currentTarget
                                .value
                            ) as LaneId;

                          moveCardToLane(
                            lane.id,
                            cardIndex,
                            targetLaneId
                          );
                        }}
                      >
                        <option value={0}>
                          Lane 0
                        </option>

                        <option value={1}>
                          Lane 1
                        </option>

                        <option value={2}>
                          Lane 2
                        </option>
                      </select>
                    </label>

                    <div className="queue-editor-actions">
                      <button
                        type="button"
                        disabled={
                          cardIndex === 0
                        }
                        onClick={() =>
                          moveCardInLane(
                            lane.id,
                            cardIndex,
                            -1
                          )
                        }
                      >
                        ↑
                      </button>

                      <button
                        type="button"
                        disabled={
                          cardIndex ===
                          lane.cards.length - 1
                        }
                        onClick={() =>
                          moveCardInLane(
                            lane.id,
                            cardIndex,
                            1
                          )
                        }
                      >
                        ↓
                      </button>

                      <button
                        type="button"
                        className="remove-card-button"
                        onClick={() =>
                          removeCard(
                            lane.id,
                            cardIndex
                          )
                        }
                      >
                        Remove
                      </button>
                    </div>
                  </div>
                )
              )}
            </div>

            <button
              type="button"
              className="add-card-button"
              onClick={() =>
                addCard(lane.id)
              }
            >
              + Add Card
            </button>
          </article>
        ))}
      </div>
    </section>
  );
}