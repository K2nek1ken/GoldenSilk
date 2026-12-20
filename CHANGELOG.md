# Changelog

The detailed per-version history (in Russian) is in [CHANGELOG.ru.md](CHANGELOG.ru.md).

## 1.0.1
- Seafarer: the extra mask after a 3-mask heal now actually shows up (it was added without the heal event before).
- Seafarer: normal attacks can hook any enemy, including ones the game forbids (flyers and others), the same as the Clawline (`Seafarer > HookAnyEnemy`).
- Seafarer (upgraded crest), healing at full health: heals as many "virtual masks" as charges are missing (each part restores a charge), costs the same silk as that many masks (2 / 4 / 7) and gives 1 s of invulnerability afterwards (`Seafarer > FullHealthHealInvulnerabilitySeconds`).
- The bind button does nothing when binding would give nothing (`Bind > BlockUselessBind`). At full health it still works for Beast and Witch (damage), for Architect when there are tools to refill, and for the upgraded Seafarer when charges are missing. Always works while maggoted or cursed. With the bell tool (shield on bind) equipped, the limit can be lifted with `Bind > BellAllowsAnyBind` (off by default).

## 1.0.0
First public release under the MIT license. Everything from the 0.9.x test builds, see the README for the full feature list:
- silk economy (cheaper skills and healing, silk from the Needolin, Clawline, Sharpdart and Cross Stitch parries);
- fair contact damage, peaceful creatures, stunned enemies;
- breaking free from two-hit attacks, the Wraith and other grabs (only after the first hit has landed);
- crest rework, including the Sea of Sorrow Seafarer crest (tiered healing, charges lost one per hit, Clawline hook *experimental*);
- tougher bosses without breaking phase changes;
- focus attack, Drifter's Cloak, flyers, tools, cutscene skipping, custom Needolin tracks, HUD icons near Hornet;
- flying enemies now hurt with 85% of their hitbox instead of 60% (old default values in an existing config are migrated automatically).
