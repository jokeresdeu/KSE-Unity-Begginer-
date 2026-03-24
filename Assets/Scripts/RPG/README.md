# RPG

Light **top-down / click-to-move** RPG slice: movement, **NPC** raycast interaction, optional **camera** follow.

## Scene

- `Assets/Scenes/RPG.unity`

## Code (namespace `RPG`)

| Script | Role |
|--------|------|
| `Player.cs` | Keyboard move, click destination, `E` to interact, visual facing |
| `NPC.cs` | NPC interaction |
| `CameraMover.cs` | Camera follow / framing |

## Input (typical)

- **Move:** WASD / arrows
- **Click:** Set move target (only if ground is valid under click — see `Player` ground probe settings)
- **Interact:** `E` for nearby NPCs; click NPCs when in range per scene setup

## Setup notes

- Assign **`Camera.main`** (or the camera used by `Player`).
- Configure **NPC** and **interaction** layers on `Player` to match colliders.
- **Visual hierarchy:** optional `Transform` for facing (scale or Y-rotation modes) so complex character roots flip correctly.
