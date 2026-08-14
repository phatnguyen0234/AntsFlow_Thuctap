# AntsFlow2D

**AntsFlow2D** is a 2D puzzle game developed in Unity. The player selects ant cards to command matching ant groups toward target cells on the board, then sends them back to the nest. The order in which cards are chosen determines whether the player can clear the entire map efficiently.

---

## Features

- Color-based puzzle gameplay: each card summons a group of ants with a matching color.
- Ants automatically find paths on the grid to target cells of the same color, then continue moving back to the nest.
- Multi-lane queue system: only the front card of each lane can be selected at a time.
- Limited waiting slots add an extra layer of strategy when choosing cards.
- Clear win/lose conditions: clear all target cells to win; run out of valid moves and available waiting space to lose.
- Supports level restart and progression to the next level.
- Reuses ant objects through an object pool to reduce runtime instantiation and destruction.

## Technology

- `Unity 2022.3.62f3`
- `C#`
- `TextMeshPro`
- Level data stored with `ScriptableObject` and JSON
- A* pathfinding on a 2D grid

## Architecture

The project is organized into the following main components:

- `LevelBuilder`: loads the current level and builds the board and ant-card queue.
- `LevelCatalog` / `LevelData`: stores the level list, grid configuration, target cells, nest position, waiting slots, and queue data.
- `MapManager` / `GridNode`: manages the grid, target cells, and A* pathfinding.
- `QueueManager` / `QueueLane`: creates, displays, and controls the front cards in each queue lane.
- `GameController`: handles card selection flow, win/lose state, restart, and level progression.
- `Ant` / `AntPool`: controls ant movement and reuses ant objects.
- `BlockCell`: represents color-based target cells and their processed state.

## How To Play

1. Observe the colors of the target cells on the board and the ant cards at the front of each queue lane.
2. Click a card to move it into a waiting slot and release the corresponding ant group.
3. Ants move toward target cells of the same color and then return to the nest.
4. Choose the card order carefully so the waiting slots do not fill up before all target cells are cleared.

## Gameplay Screenshots

### Board At Level Start

| Board 1 | Board 2 |
| --- | --- |
| ![Board at level start 1](docs/images/gameplay-board-start-1.png) | ![Board at level start 2](docs/images/gameplay-board-start-2.png) |
| ![Board at level start 3](docs/images/gameplay-board-start-3.png) | ![Board at level start 4](docs/images/gameplay-board-start-4.png) |

### Ants Moving Toward Target Cells

![Ants moving toward target cells](docs/images/gameplay-action.png)

### Level Completion

![Level completion screen](docs/images/next-level.png)

## Web Level Editor

The web editor supports painting maps from PNG images, configuring ant-card queues, previewing gameplay flow, and validating level data before importing it into Unity.

### Map Editing

![Map editing interface](docs/images/level-editor-map.png)

### Gameplay Preview

![Gameplay preview interface](docs/images/level-editor-gameplay-preview.png)

### Queue Editing

![Queue editing interface](docs/images/level-editor-queue.png)

### Level Validation

![Level validation results](docs/images/level-editor-validation.png)

## Open The Project

1. Install Unity Hub and Unity `2022.3.62f3`.
2. Clone the repository:

   ```bash
   git clone https://github.com/phatnguyen0234/AntsFlow_Thuctap.git
   ```

3. Open the project folder with Unity Hub.
4. Open a scene inside `Assets/Scenes` and press **Play** to run the game.
