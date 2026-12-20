# GoldenSilk

A gameplay overhaul for **Hollow Knight: Silksong** (BepInEx 5 + HarmonyX), including the **Sea of Sorrow** DLC.

GoldenSilk makes silk the center of the economy, makes combat fairer (no surprise contact damage, you can fight your way out of grabs), adds quality-of-life fixes, reworks several crests and makes bosses tougher so the fights last longer. Every feature has its own switch and numbers in the config, so you can keep only what you like.

> Русская версия: [README.ru.md](README.ru.md)

Author: **neko-chan**. Source and releases: https://github.com/K2nek1ken/GoldenSilk

GoldenSilk is a fan mod. It is not affiliated with or endorsed by Team Cherry.

## Installation

1. Install [BepInEx 5](https://github.com/BepInEx/BepInEx/releases) (x64, Mono) into the game folder and run the game once.
2. Unpack the release archive into the game folder. The mod lives in `BepInEx/plugins/GoldenSilk/` (`GoldenSilk.dll`, `notes.*.txt`, the `hud` and `needolin` folders).
3. Start the game. The config appears at `BepInEx/config/local.goldensilk.cfg`. [Configuration Manager](https://github.com/BepInEx/BepInEx.ConfigurationManager) works too.

**Without the release archive:** the ready-to-use mod is also in the [`files`](files) folder of this repository (`GoldenSilk.dll`, `notes.*.txt` and the `hud` and `needolin` folders). Create `BepInEx/plugins/GoldenSilk` in the game folder and copy the contents of `files` there.

To uninstall, delete the `BepInEx/plugins/GoldenSilk` folder. An old `GoldenSilk.dll` directly in `BepInEx/plugins` must be removed, otherwise the mod loads twice.

## Features

All values below are defaults; every one of them can be changed in the config (the section is given in brackets).

### Silk and healing (`Silk`, `Skills`, `Bind`)
- Silk skills cost **3** silk instead of 4. Each skill's cost can be set separately. The Flea Charm egg lowers every skill's cost by 1 (at full health, as in the base game).
- Healing costs **7** silk instead of 9 (still 9 on the Beast and Architect crests) and the heal animation is 15% slower.
- **No useless binds** (`Bind`): at full health the bind button does nothing unless binding gives you something: Beast and Witch always (damage), Architect when there are tools to refill, the upgraded Seafarer when charges are missing, any crest while maggoted or cursed. With the bell tool (shield on bind) equipped, the limit can be lifted with `BellAllowsAnyBind` (off by default).
- Silk Hearts regenerate 1 silk every 0.3 s.
- Hitting an enemy whose body deals more than 1 mask gives +1 silk per extra mask.
- Silk is remembered between sessions.
- **Clawline** returns 2 silk on an enemy hit and 1 silk on a ring or Bounce Pod.
- **Cross Stitch:** a successful parry refunds its cost and gives 3 more silk.
- **Rune Rage:** wind-up and recovery 1.5x faster; runes strike the center of enemies' bodies, extra runes form a ring around enemies within a radius of 10.
- **Sharpdart:** every enemy hit gives silk like a needle hit (up to 4 per dash).
- **Pale Nails** *(experimental):* summon and pauses 1.5x faster.

### Fair combat (`Contact`, `Peaceful`)
- An enemy's **body** only hurts while it moves (and for 0.15 s after it stops). Attacks hurt as usual; a body that grows during an attack counts as an attack.
- Flying enemies only hurt when you touch the center of their hitbox (85%).
- After a body hit an enemy cannot hurt you with its body for 0.5 s; a dash gives 0.25 s of contact immunity.
- **Stunned** enemies and bosses deal no contact damage.
- **Peaceful creatures** (Pond Skater, Fields Goomba, Fields Flyer, Bone Hopper; configurable) deal no contact damage.
- After healing, enemies cannot hurt you until the heal animation ends, plus 0.3 s (lava and spikes still hurt).
- Invulnerability after a hit lasts 25% longer.
- **Magnetite Dice:** a floating chance to negate a hit (5%, x1.5 after every hit without a proc, max 60%).

### Breaking free (`MultiHit`, `Wraith`)
- **Two-hit attacks** (one mask, a short pause, another mask): press **attack** or a **silk skill** to break free. It works only after the first hit has landed, plus 0.2 s; earlier presses are ignored and not buffered. The second hit is skipped, the enemy plays its recovery and you get 0.5 s of invulnerability.
  - With the attack button Hornet strikes right away.
  - With a skill (only if you have enough silk for it) Hornet hovers in place, casts it and only then falls. **Cross Stitch** works as a successful parry.
- **Wraith:** break free 0.4 s after being grabbed; you get 3 / 2 / 1 silk depending on the Wraith's health and a short invulnerability.
- **Other grabs** (Dustroach and others): break free 0.3 s after the grab with the game's own escape animation, plus 0.6 s of invulnerability.

### Crests (`Crests`, `Seafarer`)
| Crest | Changes |
|---|---|
| Hunter | Combo damage x1.15, +0.05 per upgrade. Upgraded focus breaks only on the **second** hit |
| Wanderer | Crit chance x0.8 |
| Reaper | Silk payout x0.72; Reaper mode lasts 15% longer per upgrade |
| Beast | Rage lasts 25% longer per upgrade; heal cap 4 / 5 / 6 masks; damage does not end rage; healing gives a free mask |
| Witch | Heal cap 3 / 4 / 5 masks; healing gives a free mask and is 25% faster; smart down-attack pogo that bounces off spikes and jump pads instead of pulling you in |
| Seafarer *(DLC)* | See below |

**Seafarer:**
- **Tiered healing:** 1 missing mask costs 2 silk (one part of the animation), 2 masks cost 4 (two parts), 3+ masks cost 7 (three parts). After a 3-mask heal Hornet heals one more mask if one is missing; at full health she gets +2 silk and 2 s of invulnerability instead. You can heal with just 2 silk. At full health the upgraded crest heals as many "virtual masks" as charges are missing (each part restores a charge, silk is spent as for that many masks) and gives 1 s of invulnerability afterwards. At full health with all charges in place, the bind button does nothing.
- Every heal part is 1.5x faster.
- Upgraded crest charges are lost **one per hit**, not all at once; spikes, lava, acid and pits take no charges.
- Salt builds up 2x slower.
- The down-attack dash is 1.3x longer.
- Attacks can hook **any** enemy, including flyers that the base game does not allow to hook.
- While hooked onto an enemy, Hornet is invulnerable for the first 0.6 s.
- *(Experimental)* **Clawline hooks the enemy:** after the needle hits, Hornet dashes in with the hook animation and latches onto the enemy for 1 s, invulnerable from the dash until the first 0.6 s of the hook. From there she can attack, jump, dash or drop as with the crest's own hook.
- **Benches** keep the Hunter's focus and the Seafarer's charges.

### Focus attack (`NailArt`)
- Charges 40% faster and starts charging right away, even during a normal attack (the attack itself is not delayed). Releasing a full charge mid-attack cancels the attack into the focus attack.
- Every focus attack hit deals at least 1.5x needle damage.

### Bosses (`Bosses`)
- Bosses and mini-bosses take **half** damage, and only a **third** below half health, so the second half of a fight lasts longer than the first.
- HP itself is not changed, so phase changes (which usually depend on a share of HP) stay where they are.
- An enemy with at least 150 starting HP counts as a boss; detected bosses are written to the log, and enemies can be excluded by name.

### Needolin (`Needolin`)
- Works in 1-second ticks. With no listeners a tick costs 1 silk; every listening creature gives 1 silk per tick (up to 3).
- Creatures can break free (25% per tick with one listener, growing with more; +5% per failed attempt; 3 s of immunity). Spider Strings lower the chance.
- NPCs are a separate group: they cost and give nothing and never break free. Objects (bells, gates, mechanisms) are never touched, so music puzzles work as in the base game.
- Reactions and thoughts appear 3x faster. Weaver gates open after 1.5 s instead of 3.
- **Custom tracks:** put `.ogg` or `.wav` files into `plugins/GoldenSilk/needolin` (random, cycle or a fixed track). Places with a special melody always play the original one.

### Tools (`Tools`)
- Healing restores fully used **red tools** for shell shards (once per tool until the next bench; not on the Architect).
- Cogwork Flier: at most 5 active.
- Barbed Wire damage x3; Silkspeed Anklets burn silk 2x slower.
- Warding Bell returns the silk spent on healing (15 s cooldown) and deals 10 damage to the enemy that hit you.
- Rosaries and shell shards are always attracted; magnet tools extend the radius to the whole screen.
- Plasmium Phial and Flea Brew hold twice as much.
- Starting shell shard cap 600, upgrades grow proportionally. Currency does not burn in acid or lava.
- **Linecaster** (fishing) costs no silk to cast.

### Movement and quality of life (`Misc`, `Movement`, `Sprint`, `Frost`, `Quests`)
- **Drifter's Cloak on jump + down:** in the air, jump while holding straight down (within 25°) to open the cloak without a double jump first.
- **Prototype sprint** before Swift Step: the dash button sprints at 75% speed without the dash itself *(experimental)*.
- Coyote time 7 physics steps instead of 4; sprint jump buffer 0.2 s instead of 0.1 s.
- **Flyers stay in reach:** enemies that keep their distance stay below the screen edge and not too high above Hornet, and retreat 2x slower.
- Frost builds 2x slower while moving.
- Built-in Compass (always on, no slot, removed from the shop); the Quill is given automatically.
- Silver Bells drop 2x more often; timed courier deliveries (the meat delivery by default) get 1.3x more time.

### Interface and cutscenes (`Hud`, `Cutscenes`, `Texts`)
- **Icons next to Hornet:** enough silk to heal / cast a skill / use the Clawline, and red tools with charges (idea from the CharacterAttachedHud mod). Custom PNGs can go into `plugins/GoldenSilk/hud`.
- **Hold Start (Esc)** in a cutscene to speed it up 3x; hold for 1.2 s to skip it, even if the game marks it as unskippable. Rides on the Bell Beast and the submarine can be skipped automatically (off by default).
- Item, skill and crest descriptions get a short "GoldenSilk:" note about the changes (English and Russian; other languages fall back to English). Can be turned off with `Texts > ShowNotes`.

## Debug tools
- **Ctrl+G** toggles an overlay above enemies (whether the body can hurt you, the journal record name).
- **Ctrl+H** writes `BepInEx/enemy_dump.txt`, `journal_dump.txt`, `nearby_dump.txt` and `texts_all_<language>.txt`.
- `BepInEx/fsm_dump.txt` contains Hornet's PlayMaker FSMs with variable names (written on load).

## Compatibility
GoldenSilk patches many game methods through Harmony. It may conflict with mods that change the same things (healing cost, skills, Needolin, magnets, contact damage, HUD icons, custom Needolin songs). Disable the matching feature in the config.

## Building from source
You need the .NET SDK and the game with BepInEx installed.

```
./GoldenSilk/build.sh "/path/to/Hollow Knight Silksong"
```

The script builds the project and installs the mod into `BepInEx/plugins/GoldenSilk`. `tools/gszip.sh` takes the newest release archive from your Downloads folder, unpacks it and runs the build.

## License
[MIT](LICENSE), © 2026 neko-chan.
