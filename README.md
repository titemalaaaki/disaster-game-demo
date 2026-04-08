# Disaster Game

Finished Unity demo project created for a client commission. This prototype follows a player escaping a disaster scenario across multiple connected stages, using mobile-style movement, environmental interactions, simple cinematic events, and guided progression.

## Project Snapshot

- **Status:** Completed demo / commission prototype
- **Engine version:** Unity `2022.3.0f1`
- **Render pipeline:** Universal Render Pipeline (URP)
- **Primary target:** Android-style prototype with on-screen joystick controls
- **Scene flow:** `Main Menu` -> `Stage 1` -> `Last Stage`

## Gameplay Overview

1. Start from a stylized main menu and enter the first playable stage.
2. Explore an office-like environment while dialogue bubbles and earthquake moments guide the player.
3. Collect items and unlock gated interactions such as keys, door access, and fire-response actions.
4. Progress into the final parking-lot stage with additional hazards, shader-based visibility effects, and a final exit sequence.
5. Reach the win state after clearing the last set of obstacles.

## Demo Features

- Mobile-ready joystick movement with animation blending
- Cinemachine camera shake for earthquake beats
- Fade-based transitions between interactions and scenes
- Context-sensitive dialogue bubbles with typewriter text
- Item pickup flow for progression and puzzle gating
- Fire extinguisher interaction sequence
- Door teleport / relocation transitions
- Custom shader experiments including pixelize and wall cutout effects
- Main menu camera presentation and UI transitions

## Screenshots

### Main Menu

![Main Menu Preview](docs/screenshots/main-menu-shot.jpg)

### Stage 1

![Stage 1 Preview](docs/screenshots/stage-1-office.jpg)

### Last Stage

![Last Stage Preview](docs/screenshots/last-stage-cutout.jpg)

### Demo Clip

[Watch the preview clip](docs/media/demo-preview.mp4)

## Getting Started

1. Open this folder in Unity Hub using **Unity 2022.3.0f1**.
2. Allow Unity to restore packages from `Packages/manifest.json`.
3. Open **Build Settings** and confirm the included scenes:
   - `Assets/Scenes/Main Menu.unity`
   - `Assets/Scenes/Stage 1.unity`
   - `Assets/Scenes/Last Stage.unity`
4. Press Play in the editor or build for Android if you want to test the mobile-oriented control setup.

## Project Structure

- `Assets/` contains scenes, scripts, materials, shaders, prefabs, UI, and gameplay content
- `Packages/` contains Unity package dependencies
- `ProjectSettings/` contains Unity project configuration
- `docs/` contains the screenshots and preview media used in this README

## Tech Notes

- Uses `com.unity.cinemachine` for cinematic camera behavior and impulse shake
- Uses `com.unity.ai.navigation` and `com.unity.render-pipelines.universal`
- Includes custom gameplay scripts for dialogue, item pickup, door logic, fire interaction, and scene transitions

## Portfolio / Usage Note

This repository is shared as a finished demo and portfolio archive of commissioned work. If you plan to reuse the code or assets outside personal viewing/reference, please make sure you have permission to do so.
