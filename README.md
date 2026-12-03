# Brick Breaker

A 2D arcade brick breaker game built with **Unity 6000.5.8f1**, featuring procedural symmetrical level generation, multi-hit and indestructible bricks, and Multi-Ball power-ups.

## Gameplay & Mechanics
- **Procedural Symmetrical Levels:** `LevelGenerator` builds mirrored brick layouts (`5` rows × `11` columns) with increasing density and difficulty as levels progress.
- **Brick Types (`Brick`):**
  - **Red:** `1` HP
  - **Blue:** `2` HP (introduced after level 10)
  - **Grey:** Indestructible obstacle bricks (introduced after level 30)
- **Lives & Progression:** You start each level with `3` lives (`GameManager`). Clearing all Red and Blue bricks completes the level; selected level progress is saved in `PlayerPrefs`.
- **Multi-Ball Power-Up:** Destroying a brick has a `15%` chance (`PowerUpManager`) to drop a Multi-Ball power-up that spawns extra balls (`2–5` total active balls) from the paddle.

## Controls
- **Move Paddle:** `A` / `D` or `Left` / `Right` Arrow (`Input.GetAxis("Horizontal")` in `Paddle.cs`)
- **Launch Ball:** `Space` (`Ball.cs`)

## Project Structure
- `Assets/Scenes/` — `MainMenu.unity`, `game.unity`
- `Assets/Scripts/` — `Paddle.cs`, `Ball.cs`, `Brick.cs`, `LevelGenerator.cs`, `PowerUp.cs`, `PowerUpManager.cs`, `GameManager.cs`, `MainMenuManager.cs`
- Study guides in root: `Brick_Breaker_Full_Code_Study_Guide.pdf`, `Brick_Breaker_Viva_Guide.pdf`

## Running in Unity
1. Clone this repository and open the folder in **Unity Hub** using **Unity 6000.5.8f1** (or compatible Unity 6 editor).
2. Open `Assets/Scenes/MainMenu.unity` and press **Play**.
