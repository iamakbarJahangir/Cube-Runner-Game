<p align="center">
  <img src="docs/cover.jpg" alt="Cube Runner – 3D endless runner made in Unity" width="100%">
</p>

<h1 align="center">Cube Runner</h1>
<p align="center"><b>A 3D endless runner for mobile, made in Unity and C#</b></p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6000.1-000000?logo=unity&logoColor=white" alt="Unity 6">
  <img src="https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white" alt="C#">
  <img src="https://img.shields.io/badge/Platform-Android-3DDC84?logo=android&logoColor=white" alt="Android">
  <img src="https://img.shields.io/badge/Genre-Endless%20Runner-FFB000" alt="Endless runner">
</p>

---

## About the game

The player steers a cube that keeps moving forward on an endless road. Dodge the obstacles, collect coins, and see how far you can go. The game is built for phones, with an on-screen joystick for steering.

## Features

- **Endless road** – road segments are reused from a pool and moved to the front as the player runs, so the road never ends and memory stays low
- **Joystick controls** – smooth left and right steering made for touch screens
- **Coins** – collect coins on every segment; coins come back when a segment is reused
- **Saved progress** – total coins and the player position are saved with PlayerPrefs, so a run can be continued
- **Full game flow** – main menu, countdown, pause menu and game over screen
- **Sound** – audio for start, coin pickup, respawn and game over
- **Follow camera** – a smooth camera that follows the cube

## Code overview

| Script | What it does |
|---|---|
| `PlayerController.cs` | Forward movement, joystick steering, obstacle hits and coin pickups |
| `GroundSpawner.cs` (`RoadManager`) | Object pool of road segments that keeps the road endless |
| `UIManager.cs` | Game states, menus, countdown, coin total, save and load |
| `cameraFollow.cs` | Smooth third-person camera |

## Built with

- Unity 6 (6000.1.3f1)
- C#
- TextMeshPro
- Joystick Pack (on-screen joystick)

## How to run

1. Clone the repository
   ```bash
   git clone https://github.com/iamakbarJahangir/Cube-Runner-Game.git
   ```
2. Open the folder in **Unity Hub** with Unity **6000.1.3f1** or newer.
3. Open `Assets/Scenes/FirstScene.unity` and press **Play**.
4. To build for Android: **File → Build Profiles → Android → Build**.

## Author

**Akbar Jahangir** – Unity Mobile Game Developer
[LinkedIn](https://www.linkedin.com/in/akbarjahangir) · [YouTube](https://www.youtube.com/@akbarjahangirdev) · [Portfolio](https://claude.ai/artifact/E46KJeiCwfFj1VmHad8PPD) · jahangirakbar015@gmail.com
