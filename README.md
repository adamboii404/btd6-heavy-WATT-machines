# Deathbringer (BTD6 mod)

A custom BTD6 tower for [BTD6 Mod Helper](https://github.com/gurrenm3/BTD-Mod-Helper) / MelonLoader.

**Deathbringer** costs 4600 (Medium). A giant walking war machine that roams the map, shoots, stomps, and
overheats if you run it too hard.

## Base kit
- Machine gun: 8 damage, one shot every 0.7 (treated as seconds)
- Stomp: 30 damage plus a stun shockwave when it walks over bloons
- Control system in the upgrade menu: **Slow / Fast / Flank** speed
- Temperature meter: faster mode = hotter. At 110 degrees it stalls, sits down and beeps until it cools to 50

## Upgrades (single path)
| Tier | Name | Cost | Effect |
|---|---|---|---|
| 1 | Explosions Galore | 1200 | Rocket launcher, 50 splash damage, 2s cooldown |
| 2 | Overclocked Systems | 2350 | Machine gun 12 damage, faster fire rate |
| 3 | Slam Jump | 4500 | Ability: jump onto a target, 300 damage + shockwave, 20s cooldown |
| 4 | Flaming Speed | 7900 | Faster, more pierce, short-range flamethrower (2 damage per tick, burns) |
| 5 | The Doom Machine | 47000 | Doom gun (500 damage, 6s cooldown), buffs all weapons, Slam Jump does 1200 on a 10s cooldown |

## Status
All the features above are now written, but **nothing has been compiled or run** (building needs a BTD6 install),
so expect some compile errors and tuning on the first build. Files:
- `Deathbringer.cs`, `Upgrades.cs`, `Weapons.cs`: tower, 5 upgrades, weapons, Slam Jump ability
- `HeatSystem.cs`: Slow/Fast/Flank speed, temperature, stall (sits down, weapons stop), synthesized beep
- `ControlPanel.cs`: control system buttons and temperature meter in the tower menu (Harmony patches)

Most likely to need fixing in-game (these touch BTD6 internals that Mod Helper's docs don't cover):
- `ControlPanel.cs`: menu patch targets, panel position and sprite names
- `HeatSystem.cs`: runtime model edits via `UpdateRootModel`, heli speed, stall behavior
- `Upgrades.cs` `SlamAbility`: copies a vanilla map-targeted ability; no real jump arc or landing visuals yet
- `Weapons.cs`: weapons are cloned from vanilla attacks (Bomb Shooter, Dart Monkey, Sniper); ranges and visuals are guesses
- Art: add your own `Deathbringer-Icon.png`, `Deathbringer-Portrait.png` and a display to `Resources/`.
  Until then the tower shows as the Heli Pilot.

## Building
1. Install MelonLoader and BTD6 Mod Helper into BTD6.
2. Use the Mod Helper "Create Mod" button once so the `BTD6 Mod Sources` folder (with `btd6.targets`) exists.
3. Put this repo in that folder, open `DeathbringerMod.csproj` and build.
4. Copy the built `DeathbringerMod.dll` into BTD6's `Mods` folder.

Docs: [Making a Custom Tower](https://doombubbles.github.io/BTD-Mod-Helper/wiki/Making-a-Custom-Tower)
