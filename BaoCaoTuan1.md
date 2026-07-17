Week 1 Report

- Project: AntsFlow2D
- Period: July 10, 2026 - July 17, 2026
- Internship content: Studying the project, analyzing requirements, and planning the implementation of the 2D puzzle game Ants Flow on the Unity platform.

1. Weekly Objectives

- Understand the overall project topic and development direction.
- Review the source code structure of the Unity project.
- Analyze the gameplay flow, core processing logic, and major system components.
- Identify functional requirements, non-functional requirements, and the scope of work.
- Prepare the project outline and standardize the project description on GitHub.

2. Completed Tasks

- Studied the overall concept of the Ants Flow 2D puzzle game, its product goals, and the target player group.
- Reviewed the Unity project folder structure, including `Assets`, `Packages`, `ProjectSettings`, and related resources.
- Read and analyzed the main modules in the source code:
  - `GameController`: manages gameplay flow, processes card selection, and checks win/lose conditions.
  - `MapManager`: builds the grid map, manages target cells, and handles pathfinding for moving objects.
  - `QueueManager`, `WaitingSlot`, `Card`: manage ant cards, the queue system, and temporary waiting slots.
  - `LevelBuilder`, `LevelData`, `LevelCatalog`: manage level data and level loading flow.
  - `LevelEditorWindow`: supports creating and editing levels inside the Unity Editor.
- Analyzed the core gameplay flow:
  - The player selects ant cards by color.
  - Ants move toward target cells of the matching color.
  - After processing the target, ants move back to the destination point.
  - The system checks win/lose conditions based on the board state and remaining valid actions.
- Identified functional requirements:
  - Multi-level management.
  - Ant card control and turn processing.
  - Pathfinding on a 2D grid.
  - Object state management and level ending conditions.
  - Support for expanding level content and game data.
- Identified non-functional requirements:
  - User-friendly interface.
  - Stable system performance.
  - Source code structure that is maintainable and extensible.
  - Well-organized data for easier updates and expansion.
- Prepared the project outline, including project requirements analysis and implementation planning.
- Updated `README.md` to present project information more clearly on GitHub.
- Synchronized the project source code and documentation with the project repository on GitHub.

3. Achieved Results

- Gained a clear understanding of the project problem and development direction of AntsFlow2D.
- Understood the main source code structure and the role of each gameplay module.
- Completed the initial project requirements analysis.
- Completed the implementation plan across development phases.
- Standardized the GitHub repository for easier tracking and reporting.

4. Difficulties and Issues

- The project contains multiple interconnected components, so additional time was required to fully understand the overall gameplay flow.
- Further review is still needed to evaluate gameplay consistency, level balance, and edge cases during play.
- A deeper performance evaluation has not yet been carried out for cases with a larger number of active objects.

5. Plan for Next Week

- Continue analyzing the gameplay logic and ant movement flow in more detail.
- Test individual levels to compare expected requirements with actual in-game behavior.
- Review win/lose scenarios and possible issues that may occur during gameplay.
- Propose improvements for gameplay, user interface, and level data organization.
- Continue updating the internship report based on project progress.

6. Overall Evaluation

During Week 1, the initial objectives related to understanding the project, analyzing requirements, and planning implementation were completed. These results provide a solid foundation for continued research, gameplay evaluation, and further product improvement in the following weeks.
