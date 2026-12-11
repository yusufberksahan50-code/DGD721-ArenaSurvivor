# Arena Survivor (DGD721 – Final Project Step 1)

Arena Survivor is a small 3D Unity game made with basic shapes. The player is a cube that moves around an arena with WASD / arrow keys. Red enemy cubes chase the player and take away health, and green potions give health back. If health reaches 0 the game is over.

## Roles

- **Main character** = `Player` (MonoBehaviour, keyboard movement, `[SerializeField]` values, start values in `Start()`)
- **Protected value** = `Health` in `Player` (guarded setter: never below 0, never above MaxHealth; calculated property `IsAlive`)
- **Decreases it** = `Enemy` (chases the player, `TakeDamage(damage)` on touch)
- **Increases it** = `Potion` (`Heal(healAmount)` on touch, then it disappears)
- **Data class** = `CharacterStats(name, speed, maxHealth)` (normal C# class, created with `new` in `Player.Start()`)

## Scene setup (Unity 6)

1. **Ground:** GameObject > 3D Object > Plane, position (0, 0, 0), scale (3, 1, 3).
2. **Player:** 3D Object > Cube, position (0, 0.5, 0). Add Component > Rigidbody and tick **Is Kinematic**. Add the `Player` script.
3. **Enemy:** 3D Object > Cube, position (6, 0.5, 6), red material. On the Box Collider tick **Is Trigger**. Add the `Enemy` script and drag the Player object into the **Target** field.
4. **Potion:** 3D Object > Sphere, position (-4, 0.5, 3), green material. On the Sphere Collider tick **Is Trigger**. Add the `Potion` script.
5. **Camera:** position (0, 12, -10), rotation (50, 0, 0).
6. Press Play.

If Unity shows an error about the `Input` class: Edit > Project Settings > Player > Active Input Handling = **Both**.
