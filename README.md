# Balance Racing Game

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Balance-Racing-Game/)**

A small Unity driving game about keeping your car balanced on the track. Drive to the goal while managing speed and rotation so the car stays upright and on course.

## Gameplay / Features

- Physics-based car controller with speed and rotation control
- Keyboard driving (W/S for movement, A/D for rotation) plus on-screen UI buttons for touch
- Camera that follows the car through the level
- Goal trigger and end-game handling when you reach the finish
- Single handcrafted level (`MainLevel`) with physics materials for the track

## Tech Stack

- Unity 2021.3.12f1
- C#
- TextMesh Pro, Unity UI (uGUI), Visual Scripting package

## Project Structure

- `Assets/Scripts/` — `CarController`, `CameraController`, `Goal`, `EndGame` and UI button handling
- `Assets/MainLevel.unity` — the playable level scene
- `Assets/Sprites/`, `Assets/UIArtwork/`, `Assets/PhysicsMat/` — art and physics materials
- `Packages/` and `ProjectSettings/` — Unity package and project configuration

## Getting Started

1. Open the project in Unity 2021.3.12f1 (or a compatible 2021.3 LTS version).
2. Open `Assets/MainLevel.unity`.
3. Press Play and drive with W/A/S/D or the on-screen buttons.

## Notes

- This is a compact prototype-style project: one level and a handful of scripts, easy to extend with more tracks.
