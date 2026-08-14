FINAL PROJECT REPORT FOR ANTSFLOW2D

- Project name: AntsFlow2D
- Development platform: Unity 2D
- Main programming language: C#
- Extended tools: React + TypeScript + Vite for the external level editor
- Report date: August 14, 2026
- Repository: https://github.com/phatnguyen0234/AntsFlow_Thuctap

1. Project Overview

AntsFlow2D is a 2D puzzle game developed in Unity. The player interacts with ant cards of different colors, moves cards from the queue into waiting slots, and then lets ants travel along valid paths to matching colored blocks on the board, process those targets, and carry them back to the destination point. The project is designed to create gameplay that is easy to understand, strategic to play, expandable in terms of level content, and supported by tooling that speeds up content production during development.

2. Project Objectives

- Build a 2D puzzle game with clear and interactive gameplay.
- Organize the source code in a way that supports maintenance and future expansion.
- Separate level data from runtime gameplay logic.
- Support multiple level creation workflows, including manual editing, image import, and JSON import.
- Create a technical foundation for expanding levels, user interface, tools, and game content in future stages.

3. Technologies and Tools Used

- Unity 2022.3 LTS
- C#
- ScriptableObject for level data management
- Unity Editor scripting for level creation and import tools
- A JSON level pipeline for reading, validating, and generating `LevelData` assets
- React, TypeScript, and Vite for preparing a standalone level editor
- Git and GitHub for source control and project documentation

4. Gameplay Description

The gameplay of AntsFlow2D focuses on color-based interaction:

- Each card represents a group of ants with a specific color and quantity.
- Cards are arranged inside queue lanes.
- The player can only take a valid card from the front position of a lane.
- When a card is moved into a waiting slot, ants are spawned gradually.
- Each ant finds a path to a board target of the same color.
- After reaching the target, the ant picks up the block and moves to the final destination.
- A level ends when all target blocks are processed or when there are no valid moves left.

The game combines decision-making on card order, waiting-slot management, and pathfinding logic on a 2D grid.

5. System Architecture

The current system is organized into four main groups:

5.1. Runtime gameplay group

- `GameController`: orchestrates gameplay flow, handles card interactions, checks win/lose states, resets levels, and advances levels.
- `QueueManager`: manages the full queue system, groups cards by lane, and updates interaction availability.
- `QueueLane`: manages logical queue data and visible cards inside each lane, including front-card interaction.
- `WaitingSlot`: manages cards that are moved into temporary holding slots.
- `Card`: represents ant cards and displays both color and ant count.
- `Ant`: controls individual ant movement on the map, waypoint handling, and carrying blocks back to the destination.
- `AntPool`: reuses ant objects to reduce repeated instantiation and destruction.
- `BlockCell`: represents colored target blocks on the board.
- `MapManager`: builds the grid, converts coordinates, places blocks, performs pathfinding, reserves targets, and updates nodes after block removal.

5.2. Data and level management group

- `LevelData`: stores level data including grid settings, hole position, waiting slots, queue lanes, queue cards, map cells, and map pattern.
- `LevelCatalog`: stores the list of levels used at runtime.
- `LevelBuilder`: loads the active level and applies map, queue, and layout data.
- `MapCellData` and `QueueCardData`: lightweight data structures for board and queue content.
- `MapColorTokenUtility`: central utility for converting tokens, colors, and display colors for all supported ant colors.

5.3. Unity Editor tools group

- `LevelEditorWindow`: custom Unity Editor window for editing levels through map preview, queue settings, waiting slots, lane positions, and layout controls.
- `ImageToMapConverter`: imports a 40x40 PNG map, reads pixels, matches colors, and counts colored, empty, and unknown cells.
- `MapImportPalette`: maps image colors to in-game ant colors.
- `LevelJsonImporter`: imports level JSON files manually through the Unity Editor menu.
- `LevelJsonAutoImporter`: automatically imports JSON files when they are added or updated inside the target folder.
- `LevelDataAssetWriter`: creates or updates `LevelData` assets from validated and converted input data.

5.4. External level editor group

The `ant-level-editor` folder is the foundation for a standalone level editor:

- Built with React, TypeScript, and Vite.
- Includes modules for queue editing, grid canvas rendering, gameplay preview, validation panels, and level JSON I/O.
- Supports the direction of creating levels outside Unity and then feeding them back into the project pipeline.

6. Level Data Workflow

The project currently supports multiple level-authoring methods:

6.1. Direct level creation inside Unity

- Edit `LevelData` through the custom `LevelEditorWindow`.
- Paint the map, place the hole, configure waiting slots, queue lanes, and queue cards.
- Convert the local preview into `mapPattern` and then generate `mapCells`.

6.2. Importing maps from PNG images

- Select a 40x40 map image.
- Use `MapImportPalette` to match image pixels to `AntColor`.
- Generate a preview map and import statistics.
- Validate unknown pixels before applying the result to `LevelData`.

6.3. Importing levels from JSON

- Read the JSON file into DTO structures.
- Validate schema, grid, map, layout, queue lanes, and color counts.
- Convert the DTO into `LevelDefinition`.
- Create or update `LevelData.asset` in Unity.

This workflow allows the project to evolve from fully manual level editing into a more structured and scalable data pipeline.

7. Implemented Features

As of the reporting date, the project has completed the following major feature groups:

7.1. Gameplay features

- Lane-based card selection
- Waiting slot system
- Ant spawning and path-based movement
- 2D grid pathfinding
- Colored block reservation and processing
- Basic win/lose conditions and level progression
- Object pooling for ants

7.2. Data and level features

- Support for multiple levels
- Level storage using ScriptableObject assets
- Map storage through both `mapPattern` and `mapCells`
- Validation of color count consistency between queue data and map data
- Level catalog management for runtime usage

7.3. Unity Editor features

- Level editor with map preview
- Queue, hole, waiting slot, and lane position editing
- Map import from PNG
- Exact and nearest color matching
- Unknown-pixel warnings
- Applying previewed maps into `LevelData`
- Level import from JSON
- Automatic JSON-to-LevelData asset import

7.4. Expanded color system

The project has expanded beyond the initial basic colors into a wider supported set:

- Red
- White
- Pink
- Blue
- Green
- Yellow
- Purple
- Cyan
- DarkBlue
- Orange
- Brown
- Gray
- Black
- Beige

All of these are synchronized through `MapColorTokenUtility` to avoid duplicated logic across cards, blocks, maps, and import pipelines.

7.5. External level editor features

- Initial scaffold for `ant-level-editor`
- Component structure and validation panels
- JSON level I/O preparation
- Gameplay preview and queue preview inside the web-based level editor

8. Progress Achieved Across Development Stages

The project has progressed through several clear stages:

- Stage 1: understanding the problem domain, gameplay, and source-code structure
- Stage 2: analyzing requirements, gameplay flow, win/lose rules, and level structure
- Stage 3: expanding the color system, adding image-based map import, and improving the Unity level editor
- Stage 4: building the JSON level pipeline, enabling auto-import, and refactoring the runtime queue system
- Stage 5: preparing the foundation for an external standalone level editor

The most important result is not only that the gameplay is functional, but also that the project now has a content-production pipeline and tooling that can support faster future development.

9. Source Code Folder Structure

The most important project folders in the repository are:

- `Assets/Scripts`: runtime gameplay source code
- `Assets/Editor`: Unity Editor tool source code
- `Assets/Scripts/LevelJson`: data structures, converter, and validator for JSON levels
- `Assets/Editor/LevelJson`: importer, auto-importer, and asset writer for JSON levels
- `Assets/Data`: level assets, palettes, JSON data, and map import resources
- `Assets/Scenes`: game scenes
- `ProjectSettings`: Unity project configuration
- `ant-level-editor`: external level editor built with React + TypeScript + Vite

10. Current Difficulties and Limitations

- The project includes many interconnected modules, so each gameplay change must be tested across multiple components.
- Pathfinding, block reservation, and waiting-slot logic require careful testing to avoid edge-case failures.
- The JSON import pipeline has been established, but it still requires broader testing with more data sets.
- The standalone level editor is still at the foundation stage and is not yet a finished production tool.
- The current `README.md` still does not fully reflect every recent technical improvement in the project.

11. Future Development Directions

- Complete and fully test the JSON-based level import pipeline
- Improve synchronization between the standalone level editor and the Unity runtime workflow
- Expand the level system with more playable stages
- Improve the in-game interface and overall level flow
- Strengthen validation, debugging tools, and gameplay testing coverage
- Further optimize the queue system, movement behavior, and scene integration

12. Final Evaluation

AntsFlow2D has evolved from a basic gameplay prototype into a more structured project with a clearer data pipeline and stronger content-creation tooling, both inside Unity and outside Unity. The most important strength of the project in its current state is its extensibility: gameplay, data, level import, validation, and editor tooling are all being separated into dedicated layers that are easier to maintain and upgrade.

13. Conclusion

As of August 14, 2026, AntsFlow2D has established a solid development foundation for a Unity-based 2D puzzle game. The project now includes not only the core gameplay loop, but also important supporting systems such as a level editor, image import, JSON import, and a standalone editor scaffold. This is a meaningful practical result for the internship process and a strong base for turning the project into a more complete product in the next stage of development.
