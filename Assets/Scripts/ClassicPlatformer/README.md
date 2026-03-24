# Classic Platformer

**2D platformer** with movement, jump, ground check, HP, and simple **interactables**.

## Scene

- `Assets/Scenes/ClassicPlatformer.unity`

## Code (namespace `ClassicPlatformer`)

| Script | Role |
|--------|------|
| `Player.cs` | Move, jump, ground check, invincibility, UI HP |
| `Enemy.cs` | Enemy behaviour |
| `GameManager.cs` | Level / game flow |
| `Health.cs` | Shared health helper |
| `Interactables/*` | `BaseInteractable`, doors, levers, pickups, stairs, etc. |

## Input (typical)

- **Move:** Horizontal / Vertical axes (keyboard)
- **Jump:** Jump button / Space (see `Player`)

## Setup notes

- `Player` expects a **Rigidbody2D**, **ground check** transform, and **ground** `LayerMask`.
- Optional **SpriteRenderer** on `Player` for left/right flip.
