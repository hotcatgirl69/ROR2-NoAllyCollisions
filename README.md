# NoAllyCollisions

Allies stop getting in each other's way: players, drones, turrets and minions walk and fly through each other instead of bumping, pushing or standing on each other.

Want your attacks to pass through allies too? Use it together with [NoAllyAttackBlock](https://thunderstore.io/package/Gorakh/NoAllyAttackBlock/).

## Config

In `BepInEx/config/SeveredEnvy.NoAllyCollisions.cfg`:

| Setting | Default | |
| --- | --- | --- |
| `Players` | on | Players pass through each other. |
| `Minions` | on | Drones, turrets and other minions pass through players and each other. |

## Multiplayer

The host's copy makes drones, turrets and minions pass through everyone. Each player also needs the mod for their own character to pass through others. Players without it can still join; their own character just collides as normal.
