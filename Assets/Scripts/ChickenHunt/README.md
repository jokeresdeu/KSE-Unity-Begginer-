# Chicken Hunt

First-person style **2D shooting** minigame: chickens, chests, ammo, and reload.

## Scene

- `Assets/Scenes/ChickenHunt.unity`

## Code (namespace `ChickenHunt`)

| Script | Role |
|--------|------|
| `Weapon.cs` | Shooting, ammo, reload input |
| `Chicken.cs` | Chicken behaviour / `IShootable` |
| `Chest.cs` | Chest / `IShootable` |
| `ChickensManager.cs` | Spawning / wave logic |
| `SpawnPoint.cs` | Spawn helpers |
| `IShootable.cs` | Interface for shootable targets |

## Input (typical)

- **Fire:** mouse click (see `Weapon` implementation)
- **Reload:** `R` (if configured on `Weapon`)

## Setup notes

- Assign **camera**, **UI**, and prefabs on components in the scene as wired in the inspector.
- Shooting uses **Physics2D** raycasts from the mouse position; layers and colliders must match your scene.
