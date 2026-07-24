Week 2 Report

- Project: AntsFlow2D
- Period: July 17, 2026 - July 24, 2026
- Internship content: Continuing gameplay analysis, reviewing runtime logic, refining movement and level configuration, and documenting Week 2 progress for the 2D puzzle game Ants Flow on the Unity platform.

1. Weekly Objectives

- Continue analyzing the detailed gameplay flow of the project.
- Review ant movement logic and pathfinding behavior in the runtime system.
- Examine win/lose conditions and interaction flow during level execution.
- Review and adjust level configuration data and scene setup.
- Prepare the Week 2 progress report in English and update the project repository.

2. Completed Tasks

- Continued reviewing the gameplay logic of the AntsFlow2D project with focus on runtime interaction between the player, cards, ants, and target cells.
- Re-analyzed the main execution flow in `GameController`, especially:
  - card selection validation,
  - moving cards into waiting slots,
  - spawning ants,
  - checking win and lose conditions after each action.
- Reviewed the pathfinding and grid management logic in `MapManager`, including:
  - grid generation,
  - world-to-grid and grid-to-world conversion,
  - reachable target cell reservation,
  - path calculation for ant movement.
- Reviewed the ant movement implementation in `Ant.cs` and examined how movement between waypoints is processed during gameplay.
- Refined the movement handling approach to improve transition stability while ants travel between path points.
- Reviewed debugging-related code and runtime logs in order to reduce unnecessary console output during testing.
- Checked the level loading flow in `LevelBuilder` and the relationship between scene setup and level data.
- Reviewed and adjusted level configuration data for several levels, including queue lane positions, map origin settings, and active level setup used for gameplay testing.
- Reviewed scene configuration updates related to level flow presentation and in-game UI behavior.
- Continued organizing project documentation and preparing the weekly internship report in English.

3. Achieved Results

- Gained a deeper understanding of the gameplay execution flow in AntsFlow2D.
- Better understood how movement, target reservation, and level flow interact during runtime.
- Identified important relationships between gameplay scripts, scene configuration, and level data.
- Improved the clarity of the testing process by reviewing and reducing unnecessary debug output.
- Completed the Week 2 report for project tracking and internship documentation.

4. Difficulties and Issues

- Some gameplay behaviors depend on multiple interconnected scripts, so reviewing one feature often required tracing logic across several files.
- Level data and scene configuration are closely linked, which makes balancing and testing more time-consuming.
- Additional testing is still needed to confirm that movement refinement and level setup changes behave consistently across all levels.

5. Plan for Next Week

- Continue testing runtime behavior in different levels.
- Review edge cases related to pathfinding, waiting slots, and unavailable targets.
- Evaluate the consistency of level data after recent configuration adjustments.
- Continue improving gameplay stability and identifying opportunities for code cleanup.
- Update documentation and prepare the next weekly report based on development progress.

6. Overall Evaluation

During Week 2, the project review moved from general requirement analysis to a more detailed examination of gameplay execution, movement behavior, and level configuration. The work completed this week provided a clearer understanding of how the runtime system behaves in practice and created a stronger basis for further testing and refinement in the following stage.
