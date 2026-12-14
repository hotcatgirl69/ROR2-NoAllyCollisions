# NoAllyCollisions

Allies stop getting in each other's way: players, drones, turrets and minions walk and fly through each other instead of bumping, pushing or standing on each other.

Want your attacks to pass through allies too? Use it together with [NoAllyAttackBlock](https://thunderstore.io/package/Gorakh/NoAllyAttackBlock/).

## Configuration

In `BepInEx/config/SeveredEnvy.NoAllyCollisions.cfg`, or in game with [Risk of Options](https://thunderstore.io/c/riskofrain2/p/Rune580/Risk_Of_Options/) if you have it installed. Changes apply immediately.

| Setting | Default | |
| --- | --- | --- |
| `Enabled` | on | Turns the whole mod on or off. |
| `Players` | on | Players pass through each other. |
| `Minions` | on | Drones, turrets and other minions pass through players and each other. |

## Multiplayer

The host's copy makes drones, turrets and minions pass through everyone. Each player also needs the mod for their own character to pass through others. Players without it can still join; their own character just collides as normal.

## Installation

Requires [BepInExPack](https://thunderstore.io/c/riskofrain2/p/bbepis/BepInExPack/). Install with r2modman, or download the zip from [Thunderstore](https://thunderstore.io/c/riskofrain2/p/SeveredEnvy/NoAllyCollisions/) or [GitHub](https://github.com/hotcatgirl69/ROR2-NoAllyCollisions/releases), then copy its `plugins/NoAllyCollisions` folder into `BepInEx/plugins/`.

Found a bug? [Open an issue on GitHub](https://github.com/hotcatgirl69/ROR2-NoAllyCollisions/issues).
