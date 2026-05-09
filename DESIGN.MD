# Tile Trip Match — Design Notes

## Overview
This project is a simplified recreation of the Tile Adventure gameplay loop built with Unity 6 and C#.

The game consists of 3 scenes:
- Loading Scene
- Home Scene
- Gameplay Scene

Players will select exposed tiles from a layered board and place them into a rack. Matching 3 adjacent tiles of the same type clears them from the rack. The goal is to clear the required number of matches before the rack overflows.

---

# Architecture Decisions
The project follows a lightweight separation of responsibilities:

## BoardManager
Handles:
- level loading
- tile spawning
- gameplay flow
- exposed tile checking
- win/loss state management

## RackManager
Handles:
- rack insertion logic
- grouping matching tile types
- match detection
- rack overflow detection
- rack animations

## TileData
A plain C# data class representing gameplay state:
- tile type
- layer
- position
- removed state

## TileView
Handles only presentation and interaction:
- visuals
- sprite rendering
- click input
- blocked/unblocked visuals

## ScriptableObjects
Used for:
- level data (Level_1 -> Level_10)
- tile sprite database

This allows levels to be authored directly inside the Unity editor without hardcoding layouts.

---

# Level Data Structure

Each level is stored as a ScriptableObject containing:
- tile positions
- tile layers
- tile types
- target match count

The Home Scene contains a level selector for Levels 1–10.

Progression is saved using PlayerPrefs.

---

# Tile Exposure Logic

A tile is considered exposed only if:
- there are no overlapping tiles on higher layers

The system checks overlap using tile positions and layer comparisons.

Blocked tiles are visually dimmed to improve readability.

---

# Rack Logic

When a tile is selected:
- it moves into the rack
- if matching tile types already exist in the rack, the tile is inserted beside them

Whenever 3 adjacent matching tiles exist:
- they are cleared
- a pop animation and sound effect are played

The player loses if:
- the rack reaches maximum capacity without creating a match

---

# Level Solvability

Levels were manually designed and playtested to ensure solvability.

Difficulty progression increases gradually through:
- additional layers
- denser layouts
- more tile type variety

---

# Audio & Visuals

The game includes:
- background music
- tap sound effects
- match clear sound effects
- tween animations using DOTween
- responsive UI for portrait and landscape layouts

Tile visuals use:
- a shared tile base sprite
- icon sprites rendered on top

---

# Asynchronous Loading

The Loading Scene uses async/await with Task-based loading before transitioning to the Home Scene.

No coroutines are used in the project.

---

# Trade-offs / Future Improvements

With more development time, possible improvements include:
- full MVC architecture separation
- improve mobile optimization

- procedural solvable level generation
- additional gameplay mechanics such as combo systems, special tiles, and power-up items
- hint and shuffle systems

- more advanced UI transitions
- more polished visual feedback and UI presentation
- enhance effects and animation juice
- expand audio feedback and dynamic music transitions