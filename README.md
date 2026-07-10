# AntsFlow2D

Project requirements analysis and implementation planning for the 2D puzzle game "Ants Flow 2D" developed with Unity.

## Project Requirements Analysis

### Problem Description
The project aims to develop a 2D puzzle game in which players interact with colored ant cards to control ants moving toward corresponding target cells on the map and then returning to the destination point. The game should provide an experience that is easy to understand, simple to interact with, challenging enough to engage players, and flexible enough to expand into multiple levels.

### Project Objectives
- Build a 2D puzzle game with clear and intuitive gameplay.
- Organize level data in a way that is easy to expand and modify.
- Ensure that the game includes reasonable win, lose, and level progression conditions.
- Create a foundation for adding more levels, interface improvements, and additional features in later stages.

### Functional Requirements
- Level management: the system must support multiple levels, store map information, object positions, and card configuration data, and support restarting the current level and loading the next level.
- Player interaction: players must be able to select ant cards to perform actions, the system must validate whether player actions follow the game rules, and the interface must provide clear feedback for player actions.
- Gameplay processing: each ant card must correctly display its color and ant quantity, activated ants must move to the appropriate target cells, and after completing the target objective they must continue moving to the final destination.
- Pathfinding and movement: the system must calculate movement paths for characters on a 2D grid-based map, ant movement must be stable and accurate, and the system must handle cases where no valid path is available.
- Object state management: target cells must support different states, including unprocessed, being processed, and completed, and the system must update object states accurately after each action.
- Level completion conditions: a level is won when all targets are completed, and a level is lost when no valid moves remain while unfinished targets still exist.
- Content extensibility: level data should be separated from gameplay logic, and the system should support level editing tools to make content creation and adjustment easier.

### Non-functional Requirements
- The interface should be intuitive and easy to use.
- The game should run smoothly without lag during gameplay.
- The program structure should be clear for maintenance and future upgrades.
- Data should be organized logically for easy expansion.
- The system should be testable and support error detection during development.

### System Inputs and Outputs
Inputs:
- Player actions when selecting and using cards.
- Configured level data.

Outputs:
- Updated map and object states during gameplay.
- Win or lose results for each level.
- Visual feedback through movement and interface responses.

### Target Users
- Players who enjoy light puzzle games.
- Users who prefer simple controls with strategic decision-making elements.

## Project Implementation Plan

### Phase 1: Requirement Study and Analysis
- Study the gameplay concept and product goals.
- Identify the essential game functions.
- Analyze functional and non-functional requirements.
- Define the project scope for the internship period.

### Phase 2: Solution Design
- Design the overall gameplay flow.
- Identify the main modules such as gameplay, levels, user interface, and result checking.
- Design the level data structure for effective management and future expansion.

### Phase 3: Implementation
- Build or refine the core gameplay logic.
- Implement the pathfinding and movement system.
- Develop the level system and player interface.
- Add supporting functions such as restart, level transition, and result notifications.

### Phase 4: Testing and Evaluation
- Test each function individually.
- Test the full gameplay flow in each level.
- Evaluate system stability, gameplay logic, and user experience.
- Adjust and fix issues if necessary.

### Phase 5: Report Completion
- Summarize the project requirements analysis.
- Summarize the implementation plan and development results.
- Complete the internship report and presentation materials.

## Expected Schedule

### Week 1
- Understand the project topic.
- Analyze the problem and write the internship outline.

### Week 2
- Analyze functional and non-functional requirements in detail.
- Define the implementation scope and direction.

### Week 3
- Design the gameplay flow and data structure.
- List the main modules to be implemented.

### Week 4
- Implement the main game functions.
- Build and organize level data.

### Week 5
- Test, fix issues, and improve the gameplay experience.
- Evaluate how well the project meets the initial requirements.

### Week 6
- Summarize the project results.
- Finalize the internship report.

## Expected Outcomes

- A completed project requirements analysis document.
- A clear implementation plan divided into development phases.
- A solid foundation for developing and completing the 2D puzzle game.
