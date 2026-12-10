# Pacman

Pacman is a 2D arcade-style maze game made with Unity. Guide Pacman through the maze, collect pellets and bonus fruit, avoid the ghosts, and clear levels while building your score.

## Languages & Tools

<p align="left">
  <img src="https://img.shields.io/badge/Unity-6000.6.1f1-000000?style=for-the-badge&logo=unity&logoColor=white" alt="Unity 6000.6.1f1" height="36" />
  <img src="https://raw.githubusercontent.com/dotnet/vscode-csharp/main/images/csharpIcon.png" alt="C# logo" height="36" />
  <img src="https://upload.wikimedia.org/wikipedia/commons/6/6e/JetBrains_Rider_Icon.svg" alt="JetBrains Rider logo" height="36" />
</p>

## Features

- Classic maze gameplay with grid-based movement
- Collectible pellets and power pellets
- Four ghosts with different movement behaviors
- Temporarily turn the tables with power pellets and eat vulnerable ghosts
- Bonus fruit that appears as you progress through a level
- Score tracking, lives, and level progression
- Player and ghost animations, sound effects, and gameplay UI
- Unity 2D project using the Universal Render Pipeline (URP)

## Controls

- `W`, `A`, `S`, `D` or `Arrow Keys` - Move Pacman
- `Space` - Confirm / continue after Game Over
- `P` or `Escape` - Pause / resume the game
- `M` - Toggle sound mute

## How To Play

1. Open the game scene and begin the round.
2. Move Pacman through the maze and collect the pellets.
3. Collect power pellets to make the ghosts vulnerable for a limited time.
4. Eat vulnerable ghosts and bonus fruit to earn extra points.
5. Avoid the ghosts, keep your lives, and clear the maze to advance.

## Getting Started

### Requirements

- Unity `6000.6.1f1`
- JetBrains Rider or another C# editor

### Open The Project

1. Clone the repository.
2. Open the project folder in Unity Hub.
3. Select Unity version `6000.6.1f1`.
4. Open the project and let Unity import the assets.
5. Open `Assets/Scenes/GameScene.unity` to play.

## Project Structure

- `Assets/Scenes` - Gameplay scene
- `Assets/Scripts` - Player, ghosts, levels, pellets, fruit, scoring, audio, and UI logic
- `Assets/Prefabs` - Player, level, pellet, fruit, and UI prefabs
- `Assets/ScriptableObjects` - Level, ghost, pellet, fruit, and audio data
- `Assets/Sprites` - Pacman, ghost, fruit, and other game sprites
- `Assets/Tiles` - Maze wall and gameplay tiles
- `Assets/Animations` - Player animations and animation controllers
- `Assets/Audio` - Music and sound effects
- `ProjectSettings` - Unity project configuration

## Play the Game

- [Play on Itch.io](https://laksondev.itch.io/pacman)
- [Play on Unity Play](https://play.unity.com/en/games/286f2ca0-e5b6-43f0-abfd-7bebde30ba62/pacman)

## Notes

- This project uses the Unity Input System package.
- Gameplay data such as level settings, ghost scoring, pellets, and fruit is configured with ScriptableObjects.