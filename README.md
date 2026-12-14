# Stealth Archer

*Stealth Archer* is a short stealth-action game prototype inspired by the stealth archer playstyle of *The Elder Scrolls V: Skyrim*. Players infiltrate a guarded compound, eliminate enemies using a bow, and use their surroundings to avoid detection.

Developed independently by Brandon Phillips for CCT382 at the University of Toronto during Fall 2026.

## Gameplay Previews

### Stealth and Archery

![Stealth approach and headshot](gameplay1.gif)

### Enemy AI and Distractions

![Enemy elimination, auditory perception, and pursuit](gameplay2.gif)

## Gameplay Features

### Character Controller

- First-person and third-person perspectives with seamless switching.
- Walking, sprinting, crouching, sneaking, and jumping.
- Keyboard, mouse, and gamepad support.

### Archery

- Animated bow equipping, drawing, and firing.
- Physics-based arrow projectiles with object pooling.
- Surface penetration, localized damage, and headshots.
- Audiovisual feedback for shooting and impacts.

### Enemy AI and Stealth

- Finite-state machine governing enemy behaviour.
- Visual and auditory perception.
- Patrolling, investigation, pursuit, and melee combat.
- Enemy communication and awareness indicators.
- NavMesh navigation with custom jump traversal.
- Ragdoll physics upon death.

### Level Design and Scoring

- Dedicated tutorial level introducing the core mechanics.
- Main level featuring alternative infiltration routes and rooftop traversal.
- Scoring system that rewards accuracy, enemy elimination, and avoiding detection.

## Technical Architecture

The project follows a modular, component-based architecture, separating gameplay responsibilities across specialized C# scripts.

| System | Key Components |
|---|---|
| Player | `PlayerMovement`, `PlayerCamera`, `PlayerAnimation`, `PlayerArchery` |
| Enemy AI | `EnemyAI`, `EnemyMovement`, `EnemyCombat`, `EnemyAnimation` |
| Perception | `Perception`, `NoiseSystem`, `EnemyAwarenessIndicator` |
| Archery | `ArrowProjectile`, `ArrowPool`, `ArcheryTarget` |
| Health and Physics | `Health`, `PlayerHealth`, `Ragdoll` |
| Scoring | `ScoreManager`, `ScoreVariableSO`, `ScoreUI` |

## Technologies

- Unity 6 (6000.5.4f1)
- C#
- Universal Render Pipeline (URP)
- Cinemachine
- Unity Input System
- Unity AI Navigation
- ProBuilder

## Controls

| Action | Keyboard & Mouse | Gamepad (Xbox) |
|---|---|---|
| Move | WASD | Left Stick |
| Look / Aim | Mouse | Right Stick |
| Sprint | Left Shift | L3 |
| Crouch | Left Ctrl | B |
| Jump | Space | A |
| Equip / Unequip Bow | R | X |
| Draw / Fire Bow | Left Mouse Button | RT |
| Switch Perspective | V | View |
| Camera Zoom | Mouse Scroll | LT / LB |
| Reset Camera | Middle Mouse Button | R3 |
| Interact | E | Y |
| Restart Level | F5 | Menu |

## Running the Project

### Unity Editor

1. Clone the repository.
2. Open the project through Unity Hub using Unity version `6000.5.4f1`.
3. Allow Unity to import the assets and resolve package dependencies.
4. Open `Assets/Scenes/MainMenu/MainMenu.unity`.
5. Enter Play Mode.

### Standalone Build

Extract the distributed build archive and launch the game executable.

## Asset Credits

This project incorporates third-party character models, animations, environmental assets, textures, fonts, music, and sound effects.

A complete list of asset credits is available in [Assets/credits.txt](Assets/credits.txt).
