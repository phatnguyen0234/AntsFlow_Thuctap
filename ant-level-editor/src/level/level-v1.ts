export type AntColorName =
  | "Red"
  | "White"
  | "Pink"
  | "Blue"
  | "Green"
  | "Yellow"
  | "Purple"
  | "Cyan"
  | "DarkBlue"
  | "Orange"
  | "Brown"
  | "Gray"
  | "Black"
  | "Beige";

export interface GridPosition {
  x: number;
  y: number;
}

export interface QueueCardV1 {
  color: AntColorName;
  antCount: number;
}

export interface QueueLaneV1 {
  id: 0 | 1 | 2;
  position: GridPosition;
  cards: QueueCardV1[];
}

export interface LevelV1 {
  schemaVersion: 1;
  levelId: string;
  order: number;

  grid: {
    width: number;
    height: number;
    cellSize: number;
  };

  map: {
    origin: GridPosition;
    rowsTopToBottom: string[];
  };

  layout: {
    hole: GridPosition;
    waitingSlots: GridPosition[];
  };

  queue: {
    visibleCardsPerLane: 3;
    onlyFrontCardClickable: true;
    lanes: QueueLaneV1[];
  };
}