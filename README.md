# Pac-Man 2D Remake (Unity / C#)

A recreation of **Pac-Man** built from scratch in Unity and C#, featuring custom grid-based movement, ghost AI personalities, state machines, and event-driven UI and animation systems.

### 🕹️ [Play Live in Browser on itch.io](https://nguyencuong098.itch.io/pac-man-remake-in-unity)

---

## 🎮 Gameplay Features

* **Authentic Ghost AI Personalities:**
  * **Blinky (Red):** Direct aggressive pursuit targeting Pac-Man's current tile.
  * **Pinky (Pink):** Ambush behavior targeting 4 tiles ahead of Pac-Man's active movement direction.
  * **Inky (Cyan):** Flanking behavior calculated by doubling the vector from Blinky to 2 tiles ahead of Pac-Man.
  * **Clyde (Orange):** Proximity-aware pursuit that chases Pac-Man directly until within 8 tiles, then retreats to his scatter corner.
* **Responsive Input Buffering:** Queues player turn inputs before reaching an intersection so Pac-Man executes corners smoothly without dropping keypresses.
* **Classic Wave & Frightened Cycles:** Timed `Scatter` and `Chase` waves interrupted by Power Pellets, turning ghosts vulnerable (`Frighten`) before regenerating (`Dead`) inside the spawn house.
* **Spawn House Release System:** Ghosts start inside the ghost house and exit sequentially as Pac-Man consumes pellets.
* **Side Wrap-Around Tunnels:** Seamless horizontal teleportation across map boundaries for both Pac-Man and ghosts.
* **Complete Game Loop:** Start-on-first-input trigger, win condition when all pellets are cleared, game-over state on collision, and instant replay/retry flow.

---

## 🏗️ Software Architecture & Technical Highlights

This project was built with a focus on **clean code, decoupling, and scalability** without relying on Unity's physics engine for tile navigation:

* **Custom Grid Movement (`GridMovement.cs`):** Reusable tile-to-tile movement component shared by Pac-Man and all four ghosts. Validates walkability directly against Unity `Tilemap` cells (`WorldToCell`) and handles corner turn buffering and wrap-around tunnels.
* **Object-Oriented Inheritance (`Ghost.cs` & Subclasses):** Encapsulates shared state transitions, speed modifiers, spawn room entry/exit overrides, and collision handling in a base `Ghost` class while exposing `protected virtual` hooks (`SetChaseTarget`) for each ghost personality.
* **Hierarchical State Machines:** Manages global game flow (`WaitingToStart`, `Playing`, `GameWon`, `GameLost`), ghost behavior states (`Scatter`, `Chase`, `Frighten`, `Dead`), and sub-state phases (`ReturningToSpawn`, `EnteringSpawn`, `ExitingSpawn`).
* **Event-Driven Architecture (Observer Pattern):** Uses C# `EventHandler` events (`OnStateChanged`, `OnPelletEaten`, `OnPowerPelletEaten`, `OnEntityMoved`, `OnPacmanDies`) to decouple core gameplay logic from `UIManager`, `PacmanVisual`, and `GhostVisual`.
* **Performance-Conscious Math:** Uses `Vector3.sqrMagnitude` instead of `Vector3.Distance` for proximity checks (such as Clyde's 8-tile flee threshold) to avoid unnecessary square-root calculations every frame.

---

## 🕹️ Controls

| Action | Keys |
| :--- | :--- |
| **Move Up** | `W` |
| **Move Down** | `S` |
| **Move Left** | `A` |
| **Move Right** | `D` |

---

## 📂 Project Structure

```text
Assets/
├── Animations/       # Pac-Man and Ghost animation clips & Animator Controllers
├── Prefabs/          # Reusable entities (Pac-Man, Ghosts, Pellets, Power Pellets)
├── Scenes/           # Main playable arcade level
└── Scripts/
    ├── GameManager.cs             # Global game state, wave timers, and pellet tracking
    ├── GridMovement.cs            # Shared tilemap grid movement and tunnel wrapping
    ├── Pacman.cs                  # Player input buffering and collision detection
    ├── Ghost.cs                   # Base ghost state machine and spawn room logic
    ├── GhostPathfindingLogic.cs   # Intersection lookahead and directional tile evaluation
    ├── RedGhost.cs                # Blinky AI targeting
    ├── PinkGhost.cs               # Pinky AI targeting
    ├── CyanGhost.cs               # Inky AI targeting
    ├── OrangeGhost.cs             # Clyde AI targeting
    ├── UIManager.cs               # Event-driven UI state panels and scene reload
    ├── PacmanVisual.cs            # Player animation state & SignedAngle sprite rotation
    └── GhostVisual.cs             # Ghost state sprite toggles & directional eye sprites
```

---

## 🚀 How to Run Locally

1. Clone the repository:
   ```bash
   git clone https://github.com/NguyenCuong098/unity-pacman-remake.git
   ```
2. Open **Unity Hub** and add the cloned project folder *(built with Unity 6000.6.2f1)*.
3. Open the main scene inside `Assets/Scenes/` and press **Play** in the Unity Editor.
