# Player power vs enemy/world scaling in action roguelites and cursor incrementals (Brotato, Vampire Survivors, Risk of Rain 2, 20 Minutes Till Dawn, Halls of Torment, Nodebuster, Keep on Mining!)

Research date: 2026-12-04. Labels used below:
- **[DOC]**: the number is quoted from the source.
- **[CALC]**: I computed it from a documented formula. The arithmetic is mine, the formula is the source's.
- **[UNVERIFIED]**: the number comes from a search snippet or a fan or forum post that I did not open or could not confirm.

No figures were invented. Where a number does not exist in public sources, it is listed under Gaps.

---

## Q1. What are the documented scaling formulas and numbers per wave or minute?

### Takeaway
Each game uses a different enemy-scaling model, and three are well documented:
- **Brotato:** linear per wave. HP = base + perWave × (wave−1). Danger adds a flat multiplier of up to +40%. Endless Mode adds a quadratic "Endless Factor" after wave 20.
- **Risk of Rain 2:** time-linear and stage-exponential. coeff = (playerFactor + minutes × 0.0506 × difficulty) × 1.15^stages. Each enemy level adds +30% HP and +20% damage.
- **Vampire Survivors:** scripts density per minute (minimum enemy count and spawn interval per stage). HP scales with the player's level for flagged enemies, and Curse multiplies HP, speed, quantity and frequency.

20 Minutes Till Dawn documents only per-Darkness modifiers. Halls of Torment, Nodebuster and Keep on Mining! publish almost no numbers.

### Cited Findings

#### Brotato: enemy stat formula (per wave)
- Enemies start at base HP and gain the "+hp/wave" value for each wave after the first. The wiki's worked example: a Pursuer on wave 11 has "10 HP + 10x24 HP = 250 HP". Damage scales the same way. Speed does not scale with wave [DOC]. — [Brotato Wiki: Enemies](https://brotato.wiki.spellsandguns.com/Enemies)
- Base and per-wave values for common enemies [DOC] — [Brotato Wiki: Enemies](https://brotato.wiki.spellsandguns.com/Enemies):

| Enemy | Base HP | HP per wave | Base dmg | Dmg per wave |
|---|---|---|---|---|
| Tree | 10 | 5 | 0 | 0 |
| Baby Alien | 3 | 2.0 | 1 | 0.6 |
| Chaser | 1 | 1.0 | 1 | 0.6 |
| Spitter | 8 | 1.0 | 1 | projectile 0.75 / contact 0.6 |
| Charger | 4 | 2.5 | 1 | 0.85 |
| Pursuer | 10 | 24.0 | 1 | 1.2 |
| Bruiser | 20 | 11.0 | 2 | 0.85 |
| Buffer | 20 | 3.0 | 1 | 0.6 |
| Horned Bruiser | 30 | 22.0 | 1 | 1.15 |

- **[CALC]** Enemy HP by wave from the formula above, with no Danger modifier. Danger 5 multiplies every value by 1.40. In-game rounding is not documented, so the numbers are unrounded.

| Wave | Chaser HP | Baby Alien HP | Bruiser HP | Horned Bruiser HP | Pursuer HP | Pursuer HP at D5 (×1.4) | Chaser dmg | Pursuer dmg |
|---|---|---|---|---|---|---|---|---|
| 1 | 1 | 3 | 20 | 30 | 10 | 14 | 1.0 | 1.0 |
| 5 | 5 | 11 | 64 | 118 | 106 | 148 | 3.4 | 5.8 |
| 10 | 10 | 21 | 119 | 228 | 226 | 316 | 6.4 | 11.8 |
| 11 | 11 | 23 | 130 | 250 | 250 (wiki example) | 350 | 7.0 | 13.0 |
| 15 | 15 | 31 | 174 | 338 | 346 | 484 | 9.4 | 17.8 |
| 20 | 20 | 41 | 229 | 448 | 466 | 652 | 12.4 | 23.8 |

  From wave 1 to wave 20, HP is ×20 for Chaser, ×11.5 for Bruiser and ×46.6 for Pursuer. Growth is additive per wave, but the multiple is large because base HP is tiny. Some enemy types only appear from certain waves, so not every row is reachable for every enemy.

- Wave length [DOC] — [Brotato Wiki: Waves](https://brotato.wiki.spellsandguns.com/Waves):
  - Wave 1 lasts 20 s and each wave adds 5 s, up to 60 s from wave 9 on.
  - Wave 20 (the boss wave) lasts 90 s.
  - A standard run is 20 waves. Beating wave 20 counts as a win.
- Brotato Danger levels [DOC] — [Brotato Wiki: Dangers](https://brotato.wiki.spellsandguns.com/Dangers). The wiki says the HP/damage numbers are totals per level, not stacked sums.

| Danger | Enemy HP & damage | Elite/Horde waves | Other |
|---|---|---|---|
| 0 | — | none | — |
| 1 | — | none | new enemies appear |
| 2 | — | 1 (wave 11 or 12) | new enemies |
| 3 | +12% | 1 | — |
| 4 | +26% | 3 (waves 11–18) | — |
| 5 | +40% | 3 | two bosses on wave 20, each at "-25% less HP" |
| Nightmare | +60% HP, +60% dmg, +10% speed | as D5 | environmental projectiles, fog |

  - The wiki says accessibility sliders multiply with the Danger modifier, for example 140% × 25% = 35% damage. They were additive before patch 1.1.0.0.
  - A third-party guide describes the bonuses as stacking (+12/+26/+40%). This conflicts with the wiki's "total" wording. — [gameplay.tips Danger 5 guide](https://gameplay.tips/guides/brotato-danger-5-guide.html) (search snippet only)
- **[CALC]** D5 boss wave: each boss has 0.75 × 1.40 = 1.05× its base HP, and there are two of them, so the total boss HP to chew through is about 2.1× the Danger-0 single boss. — derived from [Brotato Wiki: Dangers](https://brotato.wiki.spellsandguns.com/Dangers) and [Brotato Wiki: Enemies](https://brotato.wiki.spellsandguns.com/Enemies)
- Elite/Horde wave timing [DOC] — [Brotato Wiki: Waves](https://brotato.wiki.spellsandguns.com/Waves):
  - Challenge slots fall on "wave 11 or 12", "wave 14 or 15" and "wave 17 or 18".
  - The first two slots are a 40% chance of Horde and 60% chance of Elite. The third is always an Elite wave.
  - Elites drop a Legendary Loot Crate with a guaranteed tier-4 item. Elites on wave 11/12 spawn with 75% HP. — [Brotato Wiki: Enemies](https://brotato.wiki.spellsandguns.com/Enemies)
  - Horde waves reduce material drops per enemy by 35%. — [Brotato Wiki search result: Elite Wave](https://brotato.wiki.spellsandguns.com/Elite_Wave) (search snippet; page not opened)
- Endless Mode formulas, quoted verbatim [DOC] — [Brotato Wiki: Endless Mode](https://brotato.wiki.spellsandguns.com/Endless_Mode):
  - `Endless_wave = max(0, current_wave - 20)`
  - `Endless_mult = 2.0 + max(0, (current_wave - 35) * 0.2)`
  - `Endless_factor = max(0, ((endless_wave * (endless_wave + 1)) / 2) / 100) * endless_mult`
  - Damage = round(Damage × (1 + EF)). Max HP = round(Max HP × (1 + EF × 2.25)).
  - Speed = round(Speed × (1 + min(1.75, EF/13.33))). The page is internally inconsistent about the speed cap (175% vs 275%).

| Wave | Endless Factor | Dmg + | HP + | Speed | Material drop chance |
|---|---|---|---|---|---|
| 21 | 0.02 [CALC] | +2% | +4.5% | — | — |
| 25 | 0.30 [DOC] | 30% | 68% | 102% | 62.5% |
| 30 | 1.10 [DOC] | 110% | 248% | 108% | 55% |
| 35 | 2.40 [CALC] | 240% | 540% | — | — |
| 40 | 6.30 [DOC] | 630% | 1418% | 147% | 50% (floor) |
| 50 | 23 [DOC] (formula gives 23.25) | 2325% | 5231% | 277% | 50% |
| 60 | 57.4 [CALC] | +5740% | +12,915% | capped | 50% |

  - **[CALC]** These multipliers stack on top of the linear per-wave base. If the per-wave formula keeps running past wave 20 (assumed, not stated on the wiki), a Pursuer would have about 946 × 15.2 ≈ 14,400 HP at wave 40 and about 1,186 × 53.3 ≈ 63,000 HP at wave 50, before Danger.
  - Other Endless rules:
    - Both bosses appear every 10th wave.
    - Horde waves stop after wave 20.
    - Elite and boss waves get +1 elite per 10-wave block.
    - Material drop chance falls 1.5% per wave, with a 50% floor.
    - After wave 20, elites and bosses no longer guarantee Legendary crates.
- Shop prices grow linearly with wave [DOC] — [Brotato Wiki: Shop](https://brotato.wiki.spellsandguns.com/Shop):
  - `Final Price = (Base_Price + Wave + (Base_Price * 0.1 * Wave)) * Shop_Price`
  - Reroll increase = floor(0.40 × wave), minimum 1. First reroll = floor(0.75 × wave) + increase. That gives a first reroll of 1, 5, 11, 17 and 23 at waves 1, 5, 10, 15 and 20.
  - In Endless, item price "also increases with the Endless Factor" (no formula given), and the reroll price is multiplied by the Endless Factor.
  - **[CALC]** A base-20 item costs 23 after wave 1 and 20 + 20 + 40 = 80 after wave 20, about ×3.5. Over the same span, Pursuer HP rises ×46.6.

#### Risk of Rain 2: difficulty coefficient (time + stages)
- Formulas, quoted verbatim [DOC] — [Risk of Rain 2 Wiki (wiki.gg): Difficulty](https://riskofrain2.wiki.gg/wiki/Difficulty):
  - `playerFactor = 1+0.3×(playerCount−1)`
  - `timeFactor = 0.0506×difficultyValue×playerCount^0.2`
  - `stageFactor = 1.15^stagesCompleted`
  - `coeff = (playerFactor + timeInMinutes×timeFactor)×stageFactor`
  - difficultyValue: Drizzle = 1, Rainstorm = 2, Monsoon = 3. The wiki page gave no Eclipse value.
  - `enemyLevel = 1+(coeff−playerFactor)/0.33`
  - Each enemy level above 1 adds **+30% base HP and +20% base damage**.
  - Labels run Easy → Normal → Hard → Very Hard → Insane → Impossible → I SEE YOU → I'M COMING FOR YOU → HAHAHAHA. In singleplayer each label spans 1.0 coeff, for example Easy = coeff 1–2. The wiki summary notes a cap at level 99 tied to HAHAHAHA.
  - The Director earns credits **linearly with coeff**. It buys spawn groups of up to 4 enemies. Elite cost is 6× for Blazing/Overloading/Glacial and 36× for Malachite/Celestine.
- **[CALC]** Singleplayer enemy level and multipliers from the formula above. The (minutes, stages) pairs are illustrative and assume about 5 min per stage. That pacing is my assumption, not a documented number. Levels shown are continuous, while the game uses discrete level-ups.

| Minutes / stages cleared | Monsoon coeff | Monsoon enemy lvl | HP × | Dmg × | Rainstorm coeff | Rainstorm lvl |
|---|---|---|---|---|---|---|
| 0 / 0 | 1.00 | 1 | 1.00 | 1.00 | 1.00 | 1 |
| 5 / 1 | 2.02 | 4.1 | 1.93 | 1.62 | 1.73 | 3.2 |
| 10 / 2 | 3.33 | 8.1 | 3.12 | 2.41 | 2.66 | 6.0 |
| 20 / 4 | 7.06 | 19.4 | 6.51 | 4.67 | 5.29 | 14.0 |
| 30 / 6 | 12.85 | 36.9 | 11.8 | 8.18 | 9.34 | 26.3 |
| 40 / 8 | 21.63 | 63.5 | 19.8 | 13.5 | 15.44 | 44.8 |
| 60 / 12 | 54.1 | ≈162 → cap 99 | 30.4 (at L99) | 20.6 (at L99) | 37.8 | ≈112 → cap 99 |

  - Stage clears are exponential (1.15^n), and they also multiply the time term. Looping, or spending many stages, therefore compounds difficulty faster than time alone.
  - After the level cap, Director credits keep rising linearly with coeff, which is not capped. Pressure then comes from more and more expensive elite spawns (Malachite/Celestine) rather than higher per-enemy stats. This is my inference from the credit rule on the same page.

#### Vampire Survivors: per-minute scripted density, HP × Level, Curse
- Mad Forest per-minute wave table, selected rows [DOC] — [VS Wiki: Mad Forest](https://vampire.survivors.wiki/w/Mad_Forest):

| Minute | Min enemies | Spawn interval (s) | Boss/chest | Notes |
|---|---|---|---|---|
| 0:00 | 15 | 1.0 | — | bats |
| 1:00 | 30 | 1.0 | Glowing Bat | evolution-capable chest (exception, see Q2) |
| 2:00 | 50 | 0.5 | — | Bat Swarm |
| 5:00 | 10 | 1.0 | Mantichana | Flower Wall |
| 8:00 | 100 | 1.5 | Giant Bat | — |
| 10:00 | 10 | 0.5 | Giant Mantichana | Flower Wall 60 s |
| 11:00 | 300 | 0.1 | Glowing Bat (Arcana) | Skeleton flood |
| 13:00 | 150 | 0.5 | — | Ghost Swarms ×21 |
| 15:00 | 100 | 0.1 | Giant Werewolf | — |
| 20:00 | 100 | 0.1 | Giant Mummy | — |
| 21:00 | 300 | 0.1 | Glowing Bat (Arcana) | — |
| 22:00–24:00 | 200–300 | 0.1 | various | — |
| 27:00–29:00 | 300 | 0.1 | various | Ghost/Bat swarms ×20 |
| 30:00+ | — | — | The Reaper | screen cleared; +1 Reaper per minute |

  - The density curve is not monotonic. "Breather" minutes such as 5:00, 10:00 and 17:00 drop to 10–20 minimum enemies, while "flood" minutes such as 11:00 and 21:00+ hit 300.
- Spawn rules [DOC] — [VS Wiki: Enemies](https://vampire.survivors.wiki/w/Enemies):
  - One wave per minute. Each wave defines a minimum count and a spawn interval. If the minimum isn't met, enemies spawn until it is; otherwise one enemy of each type in the wave spawns per interval.
  - At ≥300 living enemies, periodic spawning stops. Only bosses and map events spawn until the count reaches 500, and at 500 nothing spawns.
  - Enemies with the "HP x Level" skill multiply their HP by the player's level at spawn. This is not updated later.
- Curse [DOC] — [VS Wiki: Curse](https://vampire.survivors.wiki/w/Curse):
  - Curse raises enemy **speed, health, quantity and spawn frequency** by the Curse percentage. Base is 100%.
  - effectiveSpawnInterval = spawnInterval / totalCurse. The wiki's rendered fraction was lost, so the division is inferred.
  - HP changes apply to newly spawned enemies immediately. Other effects apply at the next minute.
  - "Total enemy quantity allowed on screen is capped at 500, regardless of Curse and Charm value." Curse has no upper limit.
  - Typical sources:
    - PowerUp: +10% per rank, max +50%.
    - Skull O'Maniac: +10% per level, max +50%.
    - Torrona's Box: +100% at level 9.
    - Some characters gain +0.5–1% Curse per player level, uncapped.
- Endless Mode per 30-minute cycle **[UNVERIFIED]** (patch-note coverage and a guide, search snippets only, not opened):
  - +100% base max HP per cycle.
  - +25% enemy damage per cycle.
  - +50% spawn frequency and amount per cycle.
  - Reapers do not spawn in Endless. — [GameSpot 1.0 patch notes](https://gamespot.com/articles/vampire-survivors-1-0-patch-notes-new-stage-and-modes/1100-6508498/); [Destructoid](https://www.destructoid.com/how-to-unlock-endless-mode-in-vampire-survivors/). The "no Reapers in Endless" part is also on [VS Wiki: The Reaper](https://vampire.survivors.wiki/w/The_Reaper) [DOC].

#### 20 Minutes Till Dawn: Darkness levels (cumulative)
- Each Darkness level keeps all lower levels' effects [DOC] — [20MTD Wiki: Darkness](https://20minutestilldawn.wiki.gg/wiki/Darkness):

| Darkness | Added effect |
|---|---|
| 1 | Small enemies spawn 25% more often |
| 2 | Small enemies +25% HP |
| 3 | Elites +50% HP |
| 4 | Bosses +50% HP |
| 5 | Elites deal double damage |
| 6 | Bosses deal double damage |
| 7 | Small enemies +15% speed |
| 8 | Elites +25% speed |
| 9 | One fewer upgrade choice |
| 10 | Small enemies deal double damage in the last 5 minutes |
| 11 | XP gain −15% |
| 12 | Small enemies +50% more HP (75% total) |
| 13 | Elites +75% more HP (125% total) |
| 14 | Bosses +100% more HP (150% total) |
| 15 | Bosses attack 80% more often |

- Spawns are defined in "sessions" with Enemy, Start, End, HP, Max, SpawnCD and Num p/spawn [DOC] — [20MTD Wiki: Enemies](https://20minutestilldawn.wiki.gg/wiki/Enemies):
  - "Max" is the cap of simultaneous enemies from that session and is not affected by Darkness.
  - SpawnCD is affected by Darkness 1+. Num per spawn is multiplied by the darkness modifier and rounded down.
  - Base HP of bosses and mini-bosses:
    - Elder: 1,000
    - Winged Terror: 18,000
    - Shub-Niggurath: 2,500
    - Mysterious Tree: 45,000
    - Reaper: 35,000
    - Shoggoth: 35,000
    - Hastur: 30,000
    - Yog: 10,000
  - Common enemies are listed with HP ranges such as "24-300" or "60-500". The page does not explain the ranges. My guess is that they span early to late sessions, but this is not confirmed.
  - When a boss spawns, an electric barrier traps the player for 1 minute.

#### Halls of Torment
- Fan guides say each Agony level raises enemy count, enemy health and XP dropped, and adds Champion enemies (elite HP plus abilities). — [PC Invasion](https://www.pcinvasion.com/?p=380733); [Prima Games](https://primagames.com/gaming/halls-of-torment-what-is-agony-mode) (search snippets, not opened)
- **[UNVERIFIED]** Steam forum users disagree on the mechanics:
  - One says Agony rises with kills and falls while enemies are alive.
  - Another says it rises about one level every 5 minutes and drops one level when the character dies.
  - The maximum is given as IV or V by different users.
  - Sources: [Steam discussions](https://steamcommunity.com/app/2218750/discussions/0/4029095104373831884), [another thread](https://steamcommunity.com/app/2218750/discussions/0/3816292165308187402). The snippets were not mapped to specific threads, so attribution is unverified.
- **[UNVERIFIED]** A forum commenter says the boss does not scale over time, only normal enemies do. — [Steam discussion](https://steamcommunity.com/app/2218750/discussions/0/7015010673774196135)

#### Nodebuster (cursor incremental)
- The only published scaling statement is qualitative: "Enemy health and damage increase over time". Higher prestige means "tougher enemies" and bigger rewards. — [Mejoress Nodebuster guide](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/)
- Players report that nodes "hit back" when attacked, and that "the longer you live, the more damage enemies deal to you", which can lead to one-shots relative to tech-tree progress. These are player comments, not the developer. — [Steam discussion](https://steamcommunity.com/app/3107330/discussions/0/597387988019789691)

#### Keep on Mining! (cursor incremental, EagleEye Games, released 30 Jul 2025)
- The official description of the card mechanic, per the store page:
  - Each level-up gives a talent point. Spending a point shows 3 random talent cards and you keep one.
  - "Taking a card increases the talent level, but also increases rock HP."
  - Rocks are mined by hovering the cursor, and the Mine is an idle auto-miner.
  - Reviews: 91% positive of 3,140. Price: $2.99.
  - Source: [Steam store: Keep on Mining!](https://store.steampowered.com/app/3769130/Keep_on_Mining/)
- Sequel *Keep on Mining! - Worlds*: buying a new world shows 5 talent cards and you choose 2. — [Steam store (search snippet)](https://store.steampowered.com/app/4286550/)

### Inferences
- The three documented games represent three distinct enemy-scaling shapes:
  - **Brotato:** linear-additive per wave inside the 20-wave run, then quadratic-times-ramp in Endless.
  - **RoR2:** linear in time, exponential in stages, linear HP per level, with a level cap and then credit-driven density.
  - **VS:** hand-scripted per-minute density with deliberate breathers. HP is tied to the *player's* level rather than to time.
- Brotato's shop price grows about ×3.5 over 20 waves (base-20 item) while enemy HP grows ×11–47. In Brotato, power therefore has to come from compounding stats and multipliers, not from buying the same thing repeatedly. This is my inference, and Brotato's material income per wave is not documented here.
- VS's "HP x Level" ties enemy durability to the player's own level. Leveling up therefore makes some enemies (and the Reaper) tankier, a built-in rubber band.
- RoR2's player per-level stat growth matches enemy per-level growth exactly. Commando gets +33 HP per level, which is 30% of its 110 base, and +2.4 damage, which is 20% of its 12 base. Monsters get +30% HP and +20% damage per level. The level race is a wash, so items are what decide outscaling. — computed from [RoR2 Wiki: Item Stacking](https://riskofrain2.wiki.gg/wiki/Item_Stacking) and [RoR2 Wiki: Difficulty](https://riskofrain2.wiki.gg/wiki/Difficulty)

### Gaps
- No public per-wave Brotato enemy *count/density* table. The Waves page lacks it, and community spreadsheets (ArosRising's guide/calculator) were found but not opened.
- No exact Halls of Torment scaling numbers. No wiki page with Agony multipliers was found, and forum claims conflict.
- No Nodebuster numbers for node HP per tier, damage growth rate, upgrade cost curve or prestige multipliers. A community spreadsheet exists but its cells were unreadable via search.
- No Keep on Mining! numbers for base rock HP, % HP added per talent card, or upgrade cost growth. There is no wiki; only the store-page statement exists.
- The RoR2 Eclipse difficulty value and the minute at which each label occurs are not on the wiki page (they depend on player count and stage count). My table uses an assumed 5 min/stage pacing.
- VS Endless per-cycle numbers come from patch-note coverage via search snippets and may have changed since 1.0. The VS wiki pages I opened did not state them.
- 20MTD per-minute spawn schedules are on map pages (Forest, Temple), which I did not open.

---

## Q2. How does typical player power grow by comparison, and when or how do builds "break" the game?

### Takeaway
Player power in these games compounds multiplicatively across categories, while enemy stats grow linearly within a run:
- In Brotato and in-run RoR2, enemy stats grow linearly (Brotato additive per wave, RoR2 +30% HP per level).
- In VS, enemy durability grows through HP × player level and scripted density.

Strong builds therefore outscale mid-run. Documented power spikes:
- **VS:** evolutions, which need a max-level weapon, its passive, and a boss chest usually at or after 10:00.
- **RoR2:** exponential items such as Shaped Glass, plus multiplying item categories. Linear stacks dilute late.

Reliable public data on *typical* player stat totals or DPS by wave or minute does not exist for any of these games.

### Cited Findings
- **RoR2 item stacking types** [DOC] — [RoR2 Wiki: Item Stacking](https://riskofrain2.wiki.gg/wiki/Item_Stacking):
  - Linear: f(x) = 1 + a·x. Soldier's Syringe gives +15% attack speed per stack, +150% at 10 stacks.
  - Hyperbolic: f(x) = 1 − 1/(1 + a·x), used for chances and reductions. Tougher Times gives about 13.04% at 1 stack and 60% at 10.
  - Exponential: f(x) = a^x. Shaped Glass gives final damage ×4 at 2 stacks, and going from 5 to 6 doubles relative damage.
  - The wiki contrasts diminishing linear stacks: Soldier's Syringe from 50 to 51 stacks goes from +750% to +765%, "negligible".
  - Hard caps: Shaped Glass is capped at 24 copies because the 25th kills the player, and every item has a hard cap of 2,147,483,647 stacks.
- **RoR2 player level growth** [DOC]: Commando "HP: 110 (+33 per level)", "Damage: 12 (+2.4 per level)". — [RoR2 Wiki: Item Stacking](https://riskofrain2.wiki.gg/wiki/Item_Stacking)
- **[CALC]** RoR2 comparison:
  - Enemy HP at Monsoon is about ×6.5 at 20 min/4 stages and about ×11.8 at 30 min/6 stages (Q1 table).
  - A player with 10 linear attack-speed stacks has ×2.5 attack speed from that item alone.
  - Combining independent categories (damage%, attack speed, crit, on-hit procs, Shaped Glass) multiplies them, so a build with ×2–3 in each of 3–4 categories reaches ×16–81 DPS. These category multipliers are illustrative, not measured.
- **VS evolutions as power spikes** [DOC] — [VS Wiki: Evolution](https://vampire.survivors.wiki/w/Evolution):
  - Requirements: a fully leveled base weapon, usually the fully leveled passive, and an evolution-capable Treasure Chest. In most stages those chests drop from bosses "at or after the 10-minute mark".
  - Exceptions: the first Glowing Bat chest in Mad Forest (about 1:00), and several stages where any chest works regardless of time.
  - One chest usually evolves up to 3 weapons, and up to 5 in some chests.
  - Arcana chests (11:00 and 21:00) evolve only if the player already has max Arcana.
  - Evolved weapons keep base stats and add effects, often extra Area. The page lists no damage numbers.
- **VS breaking points:**
  - The 300/500 enemy caps limit density.
  - Players can freeze the Reaper with Clock Lancet, Orologion or Jail of Crystal.
  - Players kill it with Crimson Shroud (caps incoming damage and amplifies retaliation) plus Infinite Corridor (halves enemy HP). Killing it unlocks Mask of the Red Death. The pre-v0.6.1 method was a level-200 Toastie with max Armor and healing.
  - Sources: [VS Wiki: The Reaper](https://vampire.survivors.wiki/w/The_Reaper), [VS Wiki: Enemies](https://vampire.survivors.wiki/w/Enemies)
- **Brotato:**
  - Community reports say players have reached above wave 100 in Endless at Danger 5, which is anecdotal. — [Brotato Wiki: ArosRising's Guide to Endless Mode](https://brotato.wiki.spellsandguns.com/ArosRising%27s_Guide_to_Endless_Mode) (search snippet; not opened)
  - A player comment in a Steam thread on 20-wave runs: enemy "hp is still low so you can build damage more efficiently with the regular damage stats". — [Steam Brotato discussions (search snippet)](https://steamcommunity.com/app/1942280/discussions/0/3781372149102116087) [UNVERIFIED: snippet only, exact thread attribution not confirmed]
- **Nodebuster player upgrade magnitudes** [DOC, guide] — [Mejoress Nodebuster guide](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/):
  - Player power growth is visibly super-linear, because later tiers are orders of magnitude bigger than early ones.
  - Damage: Power +1 (max 15), Proficiency +3, Potency +6, Nodeblade +25, Netblade +100.
  - Max HP: Endurance +4, then Big Heart +80, Transplant +300, Blood Injection +4,000, Indomitable +50,000, Beyond +100,000.
  - Armor: Firewall +0.2, up to Net Armor +200.
  - Spawn rate: Crowding +50% (×15), Swarming +200%, Infesting +100% (×5), Overloading +400% (×5).
  - Scaling regen: +1% max HP per second.
  - Blood Armor turns a % of max HP into armor. The guide calls it a "power spike", and Bloodblade adds 0.1% of max HP as damage.
- **Keep on Mining!:** player power grows through talent cards, the skill tree (bars) and better pickaxes, and each card also raises rock HP, so every power pick is paired with a world-scaling tick. — [Steam store: Keep on Mining!](https://store.steampowered.com/app/3769130/Keep_on_Mining/)

### Inferences
- Common pattern: enemy HP grows linearly in-run (Brotato additive, RoR2 +30% base per level, VS HP × level) while player damage compounds across categories. Breaking points therefore happen mid-to-late run:
  - VS: after 10:00 evolutions.
  - Brotato: around waves 12–18, once key items and multipliers stack.
  - RoR2: after the first loop, as items accumulate.
  This timing is an inference from the formulas, not a measured player DPS curve.
- Nodebuster's tiered upgrades (for example HP +4 → +100,000) and Blood-stat conversions are a design for orders-of-magnitude player growth. Enemy growth is not published, so I can't quantify the ratio.
- Keep on Mining!'s "card raises rock HP" is a self-balancing pairing. Player power and resistance rise together at every pick, which prevents runaway growth from the card system alone.

### Gaps
- **No source gives typical Brotato player stat totals by wave** (Max HP, %Damage, Attack Speed, Armor, Harvesting). Searches returned only build advice. A measurement or replay analysis would be needed.
- No VS source gives typical player DPS or level by minute. The player level at 30:00 matters for Reaper HP but is not documented as typical.
- No RoR2 source gives a typical item count or DPS per stage. My multiplicative example is illustrative only.
- Nodebuster and Keep on Mining! upgrade **cost** curves (cost growth vs damage growth) are not published.

---

## Q3. What mechanisms restore pressure or end the run before power stops mattering?

### Takeaway
Every game caps or ends the run before player power becomes meaningless:
- **VS:** a hard stop at 30:00 (15/20 on some stages). The Reaper has 655,350 HP × player level and 65,535 power, and one more Reaper spawns every minute.
- **Brotato:** wave 20 is the win and end. Endless applies a quadratic factor (HP +5,231% at wave 50).
- **RoR2:** pressure never stops. Time is linear but stage clears compound at 1.15^n, and after the level cap the Director's linearly growing credits buy expensive elites.

Optional difficulty ladders (Brotato Danger, VS Curse, 20MTD Darkness, Halls of Torment Agony) let players re-introduce pressure on purpose. Cursor incrementals instead tie the world to the player's own progress: Keep on Mining! rock HP rises per card, and Nodebuster raises enemy HP and damage over time and with prestige.

### Cited Findings
- **VS Reaper (hard stop)** [DOC] — [VS Wiki: The Reaper](https://vampire.survivors.wiki/w/The_Reaper):
  - It spawns "once every minute after the time limit". The time limit is 30:00 on most stages, 20:00 on several (for example Whiteout, Bat Country) and 15:00 on Il Molise, Moongolow, Carlo Cart and Hectic Highway.
  - Stats: **HP 655,350 × player level**, **power 65,535** (ends the run on contact), speed 1,200, −50% knockback resistance.
  - It resists Freeze, Instant kill and Debuff. It gives no XP.
  - At 30:00 "All enemies on the screen are cleared. For every minute past 30, another Reaper spawns." — [VS Wiki: Mad Forest](https://vampire.survivors.wiki/w/Mad_Forest)
  - **[CALC]** At player level 100, one Reaper has about 65.5 million HP.
  - Surviving to the end grants 500 Gold. A July 2022 hotfix counts killing the Reaper before 31:00 as surviving 31 minutes.
- **VS Curse as opt-in pressure** [DOC]: +X% to speed, HP, quantity and frequency, uncapped. Some characters gain Curse per level. — [VS Wiki: Curse](https://vampire.survivors.wiki/w/Curse)
- **VS Endless** [UNVERIFIED snippets]: the waves restart each 30-minute cycle, with +100% HP, +25% damage and +50% spawns per cycle, and no Reapers. — [GameSpot](https://gamespot.com/articles/vampire-survivors-1-0-patch-notes-new-stage-and-modes/1100-6508498/), [Destructoid](https://www.destructoid.com/how-to-unlock-endless-mode-in-vampire-survivors/)
- **VS on-screen cap**: 500 enemies, no matter the Curse. Density pressure therefore saturates, and later pressure must come from per-enemy HP (HP × Level, Curse, Endless). — [VS Wiki: Curse](https://vampire.survivors.wiki/w/Curse); [VS Wiki: Enemies](https://vampire.survivors.wiki/w/Enemies)
- **Brotato end and late pressure** [DOC]:
  - Wave 20 boss(es) end the run as a win. — [Brotato Wiki: Waves](https://brotato.wiki.spellsandguns.com/Waves)
  - Danger 4–5 add 3 elite/horde waves (11–18). D5 adds a double boss. — [Brotato Wiki: Dangers](https://brotato.wiki.spellsandguns.com/Dangers)
  - Endless has the quadratic Endless Factor.
  - Endless removes guaranteed Legendary crates and cuts the material drop chance (−1.5% per wave, 50% floor). Prices rise with the Endless Factor, and rerolls are multiplied by it.
  - Endless adds +1 elite per 10 waves, with double bosses every 10th wave.
  - Sources: [Brotato Wiki: Endless Mode](https://brotato.wiki.spellsandguns.com/Endless_Mode); [Brotato Wiki: Shop](https://brotato.wiki.spellsandguns.com/Shop)
- **RoR2** [DOC]:
  - The time-based coefficient keeps rising whatever the player does. Stage clears multiply it by 1.15 each.
  - Enemy level converts it into +30% HP and +20% damage per level.
  - Director credits scale linearly with coeff and fund elite tiers that cost 6× and 36×.
  - Hex of Rain (Hallowed Concepts) "increases difficulty over time" per team stack.
  - Shaped Glass self-limits at 24 copies (the 25th kills).
  - Sources: [RoR2 Wiki: Difficulty](https://riskofrain2.wiki.gg/wiki/Difficulty); [RoR2 Wiki: Item Stacking](https://riskofrain2.wiki.gg/wiki/Item_Stacking)
- **20 Minutes Till Dawn**:
  - The run is a fixed 20 minutes, as the title says.
  - Darkness 0–15 add HP, damage, speed and spawn rate cumulatively, and remove one upgrade choice (D9) and 15% XP (D11).
  - D10 specifically doubles small-enemy damage in the **last 5 minutes**, an explicit late-run pressure spike.
  - Boss spawns cage the player in a 1-minute electric barrier.
  - Sources: [20MTD Wiki: Darkness](https://20minutestilldawn.wiki.gg/wiki/Darkness); [20MTD Wiki: Enemies](https://20minutestilldawn.wiki.gg/wiki/Enemies)
- **Halls of Torment Agony**: an escalating level that raises enemy count, HP and XP, and adds Champions. — [PC Invasion](https://www.pcinvasion.com/?p=380733); [Prima Games](https://primagames.com/gaming/halls-of-torment-what-is-agony-mode). The rate and maximum are [UNVERIFIED], see Q1.
- **Nodebuster**: enemy HP and damage rise over time within a session, and prestige raises enemy toughness together with rewards. The boss ends or resets the run, and dying (HP 0) ends it. — [Mejoress Nodebuster guide](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/)
- **Keep on Mining!**: each talent card raises rock HP, so taking power raises world resistance. — [Steam store: Keep on Mining!](https://store.steampowered.com/app/3769130/Keep_on_Mining/)

### Inferences
- The games use four families of pressure-restoring mechanisms:
  - **Hard timer with an unwinnable enforcer:** VS Reaper (HP scaled by player level, insta-kill damage). 20MTD and Brotato use a fixed end (20 min / wave 20 boss).
  - **Accelerating, uncapped world clock:** RoR2 coeff (linear time × exponential stages), and Brotato Endless's quadratic factor with a ramping multiplier from wave 36.
  - **Opt-in difficulty ladders with multiplicative modifiers:** Brotato Danger (+12/26/40/60%), VS Curse (uncapped %), 20MTD Darkness (cumulative, up to +75% small HP, +125% elite HP, +150% boss HP), Halls of Torment Agony.
  - **Coupled scaling:** resistance tied directly to player progress. VS HP × Level, Keep on Mining! rock HP per card, Nodebuster prestige → tougher enemies.
- **Economy squeeze** also restores pressure in Brotato Endless: lower material drops, Endless-scaled prices and rerolls, and no Legendary crates. The player's *growth rate* slows while enemy growth accelerates.
- Density caps (VS 500, 20MTD per-session Max) mean late pressure has to shift from enemy count to per-enemy durability, damage, elites and special rules.

### Gaps
- No data on how often typical (non-expert) builds actually die to the late-pressure mechanisms (for example the % of Brotato Endless runs ending by wave X, or the VS player level at 30:00).
- Halls of Torment's run end condition and Agony numbers are unconfirmed by an official or wiki source.
- I found no developer statements or postmortems explaining *why* these curves were chosen (for example a Brotato developer comment on the Endless formula). None surfaced in the searches.
