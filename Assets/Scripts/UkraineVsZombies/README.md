# Ukraine vs Zombies

**Lane defense:** spawn **towers** on a grid, zombies walk in **lanes**, towers acquire targets and shoot **projectiles**.

## Scene

- `Assets/Scenes/UkraineVsZombies.unity`

## Code (namespace `UkraineVsZombies`)

| Script | Role |
|--------|------|
| `GameManager.cs` | Spawn enemies, lanes, tower ↔ enemy targeting |
| `Grid.cs` | Tower placement from mouse, cooldown UI, cell → world |
| `Tower.cs` | Range, fire rate, HP, spawning projectiles |
| `Enemy.cs` | Walk toward base, attack tower when in contact |
| `Projectile.cs` | Homing / damage to assigned target |
| `SpawnPoint.cs` | Enemy prefab spawn |

## Important wiring

- **`GameManager`** must reference the scene **`Grid`** component so **enemy lanes** match **grid rows** (world Y → lane). Without it, the manager falls back to spawn-point array index (often wrong).
- **Tower prefab:** one `Tower` component on the root; projectile prefab and **fire point** assigned.
- Zombies move **left** (from **+X** toward the base). Towers only target walkers **still to the right** of the tower (`enemy.x > tower.x`), within **range** ahead; the **leftmost** of those is chosen (closest to the base / first along the lane). This avoids locking onto zombies that already passed the tower, which made shots look reversed.
- If the bullet **sprite** faces the wrong way, set **Rotation Offset Degrees** on the `Projectile` component (e.g. `180`).

## Input (typical)

- **Place tower:** Left click valid grid cell when cooldown allows (`Grid`).
