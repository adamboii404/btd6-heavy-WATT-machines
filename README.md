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
This is a first scaffold. **It has not been compiled or run**, because building needs a BTD6 install.
What is written:
- Tower, all 5 upgrades with the stats/costs/descriptions above (`Deathbringer.cs`, `Upgrades.cs`, `Weapons.cs`)
- Heat / stall state machine with the three speed modes (`HeatSystem.cs`)

Still to do (marked `TODO` in the code):
- Hooking the speed modes into actual movement speed
- Sit-down stall and the beep sound
- The Slow/Fast/Flank + temperature meter UI in the upgrade menu (Mod Helper `ModHelperPanel`)
- Slam Jump: `SlamAbility.Build` clones a placeholder vanilla ability and probably needs rebuilding
- Art: add your own `Deathbringer-Icon.png`, `Deathbringer-Portrait.png` and a display to `Resources/`.
  The tower currently has no custom model, so it will show the Heli Pilot until you add one.

## Building
1. Install MelonLoader and BTD6 Mod Helper into BTD6.
2. Use the Mod Helper "Create Mod" button once so the `BTD6 Mod Sources` folder (with `btd6.targets`) exists.
3. Put this repo in that folder, open `DeathbringerMod.csproj` and build.
4. Copy the built `DeathbringerMod.dll` into BTD6's `Mods` folder.

Docs: [Making a Custom Tower](https://doombubbles.github.io/BTD-Mod-Helper/wiki/Making-a-Custom-Tower)
