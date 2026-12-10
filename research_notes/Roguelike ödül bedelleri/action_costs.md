# Costly rewards in action roguelites and deckbuilders: cost types, sizes, offer mixing, presentation, reception, and design principles

Source-type labels used on every claim:
**[verified page]** = non-wiki page fetched this session · **[fan wiki]** = fan wiki page fetched this session · **[snippet]** = search-result snippet only, page not opened · **[community]** = player opinion (Steam, Reddit, tier lists), always combined with how it was obtained · **[calc]** = my own arithmetic from the cited numbers · **[earlier notes → …]** = taken from `research_notes/Kotalı roguelike kırılma eşiği/multi_layer_incremental_games.md`, with that file's own source type.
Research date: 2026-12-05. Scope: costs and drawbacks only.

---

## 1. What costs do these games attach to power, how are they classified, and how big are they?

### Takeaway
Every game studied prices power with a small set of cost types. The most common are **locking a service or content stream** (StS energy relics, Isaac's devil→angel lock), **reducing choice breadth** (Busted Crown, Hades Heat "Approval Process"), **raising the target or enemy strength** (Philosopher's Stone, Brotato Curse, Monster Train Pact Shards, Celery Tea), and **paired stat trades** (RoR2 lunars, DRG:S Unstable overclocks, Brotato items). Typical size: the gain is a large, round step (+1 of 3 energy, i.e. +33%; ×2 damage; +150–175% damage). The cost is roughly similar in raw size but sits on a **different axis**: a resource the build may not need, or a temporary window.

### Cited Findings

**Slay the Spire (boss relics, Neow, event relics)**
- Exact boss relic texts [fan wiki] ([Relics List](https://slaythespire.wiki.gg/wiki/Relics_List)):
  - Busted Crown: "Gain 1 Energy at the start of your turn. Future card rewards have 2 less cards to choose from."
  - Coffee Dripper: "+1 Energy… You can no longer Rest at Rest Sites."
  - Fusion Hammer: "+1 Energy… You can no longer Smith at Rest Sites."
  - Ectoplasm: "+1 Energy… You can no longer gain Gold."
  - Sozu: "+1 Energy… You can no longer obtain potions."
  - Cursed Key: "+1 Energy… Whenever you open a non-Boss chest, obtain a Curse."
  - Philosopher's Stone: "+1 Energy… ALL enemies start combat with 1 Strength."
  - Runic Dome: "+1 Energy… You can no longer see enemy intents."
  - Velvet Choker: "+1 Energy… You cannot play more than 6 cards per turn."
  - Mark of Pain (Ironclad): "+1 Energy… At the start of combat, shuffle 2 Wounds into your draw pile."
  - Snecko Eye: "draw 2 additional cards. Start each combat Confused."
  - Calling Bell: "Upon pickup, obtain a unique Curse and 3 relics."
- Drawback-free boss relics in the same pool [fan wiki] ([Relics List](https://slaythespire.wiki.gg/wiki/Relics_List)):
  - Astrolabe, Black Star, Empty Cage, Pandora's Box, Runic Pyramid, Sacred Bark, Tiny House.
  - Slaver's Collar is the "conditional energy" variant: "+1 Energy during Boss and Elite combats", with no drawback.
- **[calc]** 11 of the 19 shared boss relics (58%) carry an explicit drawback: the 9 energy-plus-drawback relics, Snecko Eye and Calling Bell.
  - In 9 of those 11 the gain is identical (+1 Energy). Only the cost differs.
  - Assuming the standard base of 3 Energy (game knowledge, not fetched this session), +1 Energy is +33% of per-turn resources.
- Classification of StS boss relic costs:
  - **Locking a service or content:** Coffee Dripper (rest), Fusion Hammer (smith), Sozu (potions), Ectoplasm (gold).
  - **Reducing choices:** Busted Crown. Card choices drop from 3 to 1, which is **−67%** [calc].
  - **Raising the target or difficulty:** Philosopher's Stone (all enemies +1 Strength).
  - **Removing information:** Runic Dome (enemy intents hidden).
  - **Capping actions:** Velvet Choker (6 cards per turn).
  - **Deck pollution (self-harm in content):** Mark of Pain, Cursed Key, Calling Bell.
  - **Risk or chance:** Snecko Eye (Confused randomizes card costs).
  - All of these are permanent for the rest of the run.
- Neow (run start) [fan wiki] ([Neow](https://slaythespire.wiki.gg/wiki/Neow)):
  - Four slots.
  - Slot 1 (card effects) and Slot 2 (Max HP, common relic, 100 Gold, 3 potions, "Neow's Lament") have no drawback.
  - Slot 4 is "Replace your starter relic with a random Boss Relic" (the "Boss Swap").
  - **Slot 3 is the only slot with a drawback.** It pairs one drawback with one larger reward.
  - Drawbacks: "Lose Max HP" (−8/7/7/7), "Take X damage" with X = floor(Current HP/10)×3, "Obtain a Curse", "Lose all Gold".
  - Rewards: "Remove 2 cards", "Transform 2 cards", "Gain 250 Gold", "Choose a Rare Card", "Choose a Rare Colorless Card", "Obtain a random Rare Relic", "Gain Max HP" (+16/12/14/14).
  - Illogical pairs are excluded. "Remove 2 cards" never pairs with "Obtain a Curse", and "Gain 250 Gold" never pairs with "Lose all Gold".
- **[calc]** In Neow, the costly reward is about **2–2.5× the free version of the same reward**:
  - Remove 1 → Remove 2; Transform 1 → 2.
  - Max HP +8 → +16.
  - 100 → 250 Gold.
  - Random common relic → random rare relic.
  - The damage drawback equals **~30% of current HP**, because floor(HP/10)×3 ≈ 0.3×HP.
- Non-boss relics with drawbacks also exist [fan wiki] ([Relics List](https://slaythespire.wiki.gg/wiki/Relics_List)):
  - Mark of the Bloom (event): "You can no longer heal."
  - Mutagenic Strength: "At the end of your first turn, lose 3 Strength."
  - Gremlin Visage: "Start each combat with 1 Weak."
  - Necronomicon: "obtain a special Curse."
  - N'loth's Hungry Face: "The next non-Boss chest you open is empty."
  - Maw Bank: "No longer works when you spend any Gold at a shop."
- **Slay the Spire 2:** boss relic picks are replaced by "Ancients" who appear at the entrance of each act. Neow is the Act 1 Ancient [verified page] ([PCGamesN](https://www.pcgamesn.com/slay-the-spire-2/ancients)).
  - Tezcatara (Act 2) offers three blessings. Each has its own cost type [verified page] ([PCGamesN](https://www.pcgamesn.com/slay-the-spire-2/ancients); [FinalBoss](https://finalboss.io/i-just-saw-slay-the-spire-2s-ancients)):
  - "Golden Path" turns the act map into a single route. This **locks content** (route choice).
  - "Wax Relics" gives four relics that melt one at a time after every 3 combats. This is a **temporary gain**.
  - "Ember on Strikes" makes Strikes cheaper but impossible to remove. This **locks content** (deck thinning).
- More StS2 Ancient examples [snippet] ([Mobalytics](https://mobalytics.gg/slay-the-spire-2/guides/ancients); [guide](https://slay-the-spire-2.pages.dev/guides/ancients/)):
  - Pael's Wing: sacrifice card rewards; every 2 sacrifices give a relic. This trades choices for a different reward.
  - Vakuu's Sere Talon: "adds 2 random Curses and 3 Wishes to your Deck."
- Some StS2 events now force a cost [verified page] ([PCGamesN](https://www.pcgamesn.com/slay-the-spire-2/events-redesign)).
  - "Slippery Bridge": you must remove a specific card to continue. You can pay HP to randomize which card is removed.

**Hades (Chaos boons, Heat)**
- A Chaos Gate costs HP to enter: "Sacrificing a portion of Zagreus' health is required to enter a Chaos Gate" [fan wiki] ([Fextralife: Chaos](https://hades.wiki.fextralife.com/Chaos)).
  - One guide gives "about 20 health" per gate. The Cosmic Egg removes the cost, and you cannot enter at too-low HP [snippet; exact source among results not confirmed] ([SegmentNext](https://segmentnext.com/2020/09/22/hades-boons-and-blessings)).
- **Structure:** a curse lasts N encounters, after which a permanent blessing activates. The boon's name is a prefix (the curse) plus a suffix (the blessing) [snippet] (same results; [Hades Wiki stub](https://hades.fandom.com/wiki/Boons?oldid=6594)).
  - Chaos boons cannot be upgraded with Pom of Power or sold [fan wiki, snippet] ([Hades Wiki stub](https://hades.fandom.com/wiki/Boons?oldid=6594)).
- **Original Hades magnitudes** [snippet] ([Indie Game Culture](https://indiegameculture.com/guides/hades-chaos-boons-guide); the page returned 404 when fetched):
  - Halting: "Dash has a 20–50% reduced range" for 3–4 encounters.
  - Excruciating: +20–50% damage taken for 3–4 encounters.
  - Blessing example: Strike, main attack damage "up to 50%".
- **Hades II magnitudes** [snippet]:
  - Excruciating +21% damage taken for 4 encounters [snippet] ([GameSpot](https://www.GameSpot.com/articles/hades-2-chaos-boons-guide/1100-6523316/)).
  - An earlier version listed +44% [snippet] ([Game8](https://game8.co/games/Hades-2/archives/453813)). This is a version conflict.
  - Atrophic: −24 max Health for 4 encounters, against a 30 base [snippet] ([Hades II Health](https://breezewiki.discard.no/hades/wiki/Health/Hades_II)).
  - Blessing examples: Strike "+26%" attack damage, Flourish "+56%" special damage [snippet] ([GameSpot](https://www.GameSpot.com/articles/hades-2-chaos-boons-guide/1100-6523316/)).
  - One guide gives curses an overall range of 2–5 encounters [snippet] ([Switchblade](https://www.switchbladegaming.com/hades-2/chaos-gates-guide/)).
- **Classification:** a resource tax (HP at the gate) plus a **temporary** penalty (curse) in exchange for a **permanent** gain.
  - Curses target damage taken, mobility, max HP, or "paying health to attack" [snippet] (Hades II guides above).
- **Heat (Pact of Punishment)** is a run-start difficulty contract. Its axes [earlier notes → verified page] ([RPG Site](https://www.rpgsite.net/feature/10287-hades-pact-of-punishment-heat-modifiers-and-how-to-maximize-your-rewards)):
  - Hard Labor: foes +20% damage per rank.
  - Lasting Consequences: healing −25% per rank.
  - Convenience Fee: prices +40%.
  - **Approval Process: −1 choice for boons/upgrades per rank.**
  - Underworld Customs: lose 1 boon leaving each region.
  - Routine Inspection: deactivates 3 Mirror talents per rank.
  - Tight Deadline: timer 9:00, −2:00 per rank.
  - Rewards (Titan Blood, Diamonds, Ambrosia bounties) unlock per new Heat level per weapon.

**Risk of Rain 2 (Lunar items, Eclipse)**
- Exact lunar trades [fan wiki] ([Items](https://riskofrain2.wiki.gg/wiki/Items)):
  - Shaped Glass: +100% base damage; downside −50% max health (per stack).
  - Stone Flux Pauldron: +100% max HP; downside −50% movement speed.
  - Light Flux Pauldron: −50% skill cooldowns; downside −50% attack speed.
  - Focused Convergence: teleporter charges 30% faster, but the zone is 50% smaller.
  - Gesture of the Drowned: equipment cooldown −50%, but "forces your Equipment to activate whenever it is off cooldown".
  - Brittle Crown: 30% chance on hit to gain gold, but you lose gold when hit, proportional to the % of max HP lost.
  - Purity: cooldowns −2 s, but "all random effects are rolled +1 times for an unfavorable outcome".
  - Eulogy Zero: "Items have a 5% (+5% per stack) chance to become a Lunar item instead."
  - Longstanding Solitude: all gold converts to XP, and "Anything that costs gold is increased by 50%."
  - Corpsebloom: +100% healing, but healing is spread over time and capped at 10% HP/s.
  - Egocentrism: orbiting bombs, but every 60 s a random item converts into Egocentrism.
  - Transcendence: converts all but 1 HP into regenerating shields, +50% max health.
  - Mercurial Rachis: a ward buffs **enemies and allies** by +50% damage.
- **Classification:** mostly paired stat trades of about ±50–100%.
  - **Loss of control:** Gesture's forced activation.
  - **Risk:** Purity, Brittle Crown.
  - **Corruption of the item pool:** Eulogy Zero, Egocentrism, a self-destruction cost that eats other items.
  - **Resource tax:** Longstanding Solitude.
  - **Raising the target:** Mercurial Rachis.
- **[calc]** A single Shaped Glass gives 2.0× damage × 0.5× HP. The product is 1.0. The trade is neutral in a damage×HP sense. Its value comes from killing before being hit.
- Lunar Coins drop at 0.5%, halving after each drop, and **persist between runs**. The Bazaar Between Time sells lunar items for coins [fan wiki] ([Lunar Coin](https://riskofrain2.wiki.gg/wiki/Lunar_Coin)). A lunar item therefore also costs a **meta-currency**.
- Eclipse, the opt-in difficulty ladder, uses non-HP costs [earlier notes → fan wiki] ([Eclipse](https://riskofrain2.wiki.gg/wiki/Eclipse)):
  - E1: start at 50% HP.
  - E2: holdout radius −50%.
  - E5: healing −50%.
  - E8: permanent damage curse.

**Dead Cells (Curse, cursed chests, Malaise)**
- Curse is a point counter [fan wiki] ([Curse](https://deadcells.wiki.gg/wiki/Curse)):
  - A cursed chest adds **10 points**, and **each kill removes 1**. "Nearly all damage is fatal while cursed."
  - Other sources of curse points:
    - Cursed Flask mutation: 20 per flask use.
    - Acceptance: 5 per food.
    - Anathema: 1 per attack that hits.
    - Misericorde: 1 per non-crit hit.
    - Machete and Pistol altar: 1.
    - Cursed Sword: adds curse while held (value not given).
  - Cursed Biomes appear from 2 Boss Stem Cells, with a 25% chance per exit. They raise cursed-chest chance by 10 points, e.g. 5%→15%.
- **Classification:** a **temporary**, **risk-based** penalty (one-hit death) whose length is measured in **player actions (kills)**, not time.
- Malaise (5 BSC) is a tempo tax rather than a reward cost [fan wiki] ([Malaise](https://deadcells.wiki.gg/wiki/Malaise)):
  - The meter has 10 tiers of 50 points. It rises at 1.3 points/s while 100% of enemies remain, about 42 s per tier.
  - Kills reduce it: mob 1.8, elite 25, boss 250.
  - Tiers add faster spawns, halved and then quartered attack delay, and up to +60% strength.
  - **[calc]** About 28 mob kills offset one tier (50 ÷ 1.8).

**The Binding of Isaac (devil vs angel deals)**
- Devil items cost "1 or 2 Red Heart Containers", and prices "roughly correspond to their power" [fan wiki] ([Devil Room](https://bindingofisaacrebirth.wiki.gg/wiki/Devil_Room)).
  - With no red containers, an item costs 3 Soul Hearts. Keeper pays 15 or 30 coins. Repentance+ "devilsacrifice" items cost spikes.
- **Taking any deal that costs health stops Angel Rooms for the rest of the run** [fan wiki] (same page).
  - In Repentance, "skipping the first offered Devil Room guarantees the next offer is an Angel Room".
  - Devil chance starts at a 1% base, gains +99% for taking no red-heart damage on a floor, and is multiplied by ×0.5 or ×0.25 after a recent sighting.
- **Classification:** a resource tax (max HP, a permanent loss of max HP), sized by power, plus **locking content** (the angel path).
- **[calc]** On 6 heart containers, a 1-heart deal removes 17% of max HP and a 2-heart deal removes 33%.

**Brotato (negative stats, Curse in Abyssal Terrors)**
- Exact item trades [fan wiki] ([Items](https://brotato.wiki.spellsandguns.com/Items)):

| Item | Tier | Gain | Cost |
|---|---|---|---|
| Glass Cannon | 3 | +25% Damage | −3 Armor |
| Jet Pack | 4 | +15% Speed, +10% Dodge | −5 Max HP, −1 Armor |
| Sad Tomato | 3 | +8 HP Regen | start each wave at −50% HP |
| Mammoth | 4 | +20 Melee, +5 Regen, +5 Knockback | −8% Damage, −3% Speed |
| Cape | 4 | +5% Life Steal, +20% Dodge | −2 Melee/Ranged/Elemental |
| Ritual | 2 | +6% Damage, +2% Life Steal | −2 Engineering |
| Alien Magic | 3 | +8 Max HP, +3 Regen | −8 Luck |
| Celery Tea | 2 | +50% XP next wave | **+100% Enemy health next wave** |
| Torture | 4 | +15 Max HP | heals only via 5 HP/s |

- About **two-thirds** of the first ~50 items list at least one negative stat. This is the fetch tool's estimate from a truncated page [fan wiki] ([Items](https://brotato.wiki.spellsandguns.com/Items)).
- **[calc]** At low armor, Glass Cannon's −3 Armor costs about −20% effective HP: 3 × 6.66% [earlier notes → fan wiki] ([Stats](https://brotato.wiki.spellsandguns.com/Stats)).
- Curse (Abyssal Terrors DLC, 2024-10-25 [snippet] ([DLC page](https://brotato.wiki.spellsandguns.com/Abyssal_Terrors_DLC))) [fan wiki] ([Curse](https://brotato.wiki.spellsandguns.com/Curse)):
  - Shop items and weapons spawn cursed with chance 15×C/(50+C).
  - A cursed item's enhancements are **multiplied**, and its downsides **divided**, by a ratio of 1.4 ± 0.3 + 0.02×min(wave, 20).
  - Cursed items add Curse based on their price.
  - Enemies spawn cursed with chance 50×C/(50+C) and get +25% damage, +15% speed, and +150% HP plus 2% per Curse.
  - Black Flag: +10% enemies, enemy HP and enemy damage.
- **[calc]** Brotato curse values:
  - At Curse 10: 2.5% of items cursed and 8.3% of enemies cursed.
  - At Curse 50: 7.5% of items and 25% of enemies. A cursed enemy then has +250% HP, i.e. ×3.5.
  - Upper limits: 15% of items and 50% of enemies.
  - The cursed ratio is 1.12–1.72 at wave 1 and 1.5–2.1 from wave 20.
- **Classification:** item trades are paired stat costs. Curse is a **target/difficulty increase** that grows with each powered item taken: the price of better items is a stronger enemy population.

**Deep Rock Galactic: Survivor (overclocks)**
- Balanced overclocks are offered at weapon levels 6 and 12, and **Unstable overclocks at weapon level 18** [fan wiki] ([Overclocks](https://deeprockgalactic.wiki.gg/wiki/Survivor:Overclocks)).
- Unstable examples [fan wiki] (same page):
  - Overcharged Fuelcells: **+175% Damage / −40% Lifetime**.
  - Lead Wrapped Ammo: **+150% Damage / −20% Fire Rate, −20% Reload Speed**.
  - The Favourite: +75% Damage and +75% Potency, **but −20% Potency and −20% Reload on all *other* weapons**.
  - Fan of Axes: +20% Potency / −50% Damage.
  - Sawn-Off: −50% Range, −10 Accuracy.
  - Several Unstable overclocks list **no penalty**: Amped Up, Bigger Hammerhead, Colossal Twinblade.
- **[calc]** Approximate net effect:
  - Fuelcells: 2.75 × 0.60 = **1.65×**, if damage scales with lifetime.
  - Lead Wrapped: 2.5 × 0.8 = **2.0×** before the reload penalty.
- **Classification:** a paired stat trade, plus a "tax on the rest of the build" (The Favourite). That steers investment toward one weapon.

**Halls of Torment (Agony)**
- Agony is performance/time-based dynamic difficulty with an on-screen meter [snippet] ([Prima Games](https://primagames.com/gaming/halls-of-torment-what-is-agony-mode)):
  - Each level raises enemy count, enemy HP and XP dropped.
  - Agony adds Champion enemies and green "Uncommon" items found only in Agony.
- Patch notes cite "damage scaling … 2.5% – 10% per Agony level" and normalisation "so that Agony 5 difficulty is similar on each stage" [earlier notes → snippet] ([SteamDB](https://steamdb.info/patchnotes/12570578); [patchbot](https://patchbot.io/games/halls-of-torment/articles/1854-hot-experimental-update-2026-10-26)).
- A Steam user says powered-up Agony equipment has an "extra penalty", without specifics [community, snippet] ([Steam](https://steamcommunity.com/app/2218750/discussions/0/4344355079687703902)).
- **Classification:** a **target/difficulty increase** in exchange for better loot.

**Monster Train (Covenant, Pact Shards, Pyre, Corruption)**
- Pact Shards (The Last Divinity DLC) [snippet] ([Sprites & Dice](https://spritesanddice.com/reviews/monster-train-last-divinity-dlc-review/); [RPGFan](https://www.rpgfan.com/review-dlc/monster-train-the-last-divinity-dlc/); [official DLC page](https://www.themonstertrain.com/dlc/the-last-divinity)):
  - You benefit when you *gain* shards: Divine Temple upgrades, artifacts, gold and infusions.
  - Shards "enhance the power of your enemies", and bosses scale with shards.
  - 100+ shards unlock a harder final boss.
  - A tracker shows "how dangerous your next fight is likely to be".
- **Classification:** a **target/difficulty increase** whose size the player controls, plus a jackpot gate at 100 shards.
- Covenant has 25 difficulty levels [earlier notes → verified page] ([Steam store](https://store.steampowered.com/app/1102190/Monster_Train/)).
- The Pyre is the player's HP, and its damage persists between battles [snippet] ([search summary of Monster Train reviews](https://www.pcgamer.com/monster-train-review)).
- **Premise check:** "Corruption" in Monster Train 2 is an **enemy-applied** stacking damage effect, not a cost the player accepts for power [verified page] ([GamerBlurb](https://gamerblurb.com/articles/monster-train-2-corruption-explained)). It is not evidence for costly rewards.

### Inferences
- **[inference]** The successful pattern is a "**standard gain, varying cost**" family. StS keeps +1 Energy fixed and changes only the cost, so the choice becomes "which cost can my build absorb?".
  - For ERIGONE's strong tier, one reward family could keep the same headline gain and differ only in cost: lose a card choice, lock a planter size, a higher Sınama target, and so on.
- **[inference]** The developer's two examples map directly onto proven costs:
  - **"Take away a card choice"** = Busted Crown, and Hades "Approval Process" (−1 choice per rank).
  - **"Lock planter size 2×3 for the rest of the run"** = Coffee Dripper, Fusion Hammer, Sozu and Ectoplasm: a service or content stream closed permanently.
- **[inference]** Proven magnitudes:
  - A costly variant is about **2–2.5× the free variant** (Neow), or one large round step (+33% core resource; ×2 damage; +150–175%).
  - A choice-reduction cost is usually **−1 choice**. Busted Crown's −2 (3→1, −67%) is the harsh outlier and the most debated (Section 4).
  - **[calc]** ERIGONE's −1 of 3 is −33%.
- **[inference]** ERIGONE has a proven, unused cost axis: **"raise the target"** (Philosopher's Stone, Brotato Curse, Celery Tea, Pact Shards). The Sınama quota is the natural target.

### Gaps
- Original Hades Chaos curse and blessing tables could not be fetched; Fandom returned 402 and Indie Game Culture 404. Numbers are snippet-level and conflict across versions.
- No Halls of Torment item-level drawback list was found. The official wiki was not located.
- The Monster Train per-Covenant-rank effects and Pact Shard thresholds were not retrieved. Monster Train 2 "Pyre Hearts" were not researched.
- RoR2 Artifacts (opt-in run modifiers) and Lunar Pod / Cleansing Pool rules were not retrieved. Whether lunar items can be removed mid-run is unverified here.
- The Dead Cells cursed-chest reward contents and the Cursed Sword's exact curse value are not on the fetched page.
- DRG:S: the number of overclock choices offered per threshold, and the share of Unstable overclocks that have a penalty, are not documented on the fetched part of the page.

---

## 2. How are costly and free options mixed in an offer, and how often do costly offers appear?

### Takeaway
StS boss relics do **not** guarantee a free option. With 11 of 19 relics costly, about 17% of 3-relic offers contain no drawback-free choice [calc]. Neow is the closer model to ERIGONE's rule: four slots, exactly one costly slot, and the costly reward is a doubled version of a free one. Costly power is concentrated **late in progression** (DRG:S Unstable at weapon level 18; StS boss relics only after bosses; Hades Chaos gates spaced apart). It is also **opt-in by location** (Isaac devil door, Hades Chaos gate, Dead Cells cursed chest, Monster Train shard node).

### Cited Findings
- StS: boss relics drop only from bosses, "after which you are given a choice of 3 boss relics" [fan wiki] ([Relics](https://slaythespire.wiki.gg/wiki/Relics)).
  - A boss relic choice can also replace the starter relic with its upgraded version (e.g. Black Blood) [fan wiki] ([Relics](https://slaythespire.wiki.gg/wiki/Relics)).
- **[calc]** StS 3-relic boss offer, uniform draw from the 19 shared relics with 11 costly, ignoring act and character restrictions:
  - P(all 3 costly) = C(11,3)/C(19,3) = 165/969 = **17.0%**.
  - P(at least one costly) = 1 − 56/969 = **94.2%**.
  - Ironclad (22 relics, 12 costly): P(all costly) = 220/1540 = **14.3%**.
- Ectoplasm can only be acquired in Act 1, according to a commenter [community, snippet] ([Steam comments](https://steamcommunity.com/sharedfiles/filedetails/comments/2382014418)). The pool is therefore act-restricted; the calc above ignores this.
- Neow: 4 options; slot 3 is the only one with a drawback; slot 4 is a random boss relic swap [fan wiki] ([Neow](https://slaythespire.wiki.gg/wiki/Neow)).
  - **[calc]** 1 of 4 options, 25%, is explicitly costly. 2 of 4 are free small bonuses. 1 of 4 is a gamble.
- StS2 Ancients appear once per act entrance, so the costly-blessing offer comes about 3 times per run. PCGamesN shows three Tezcatara blessings but calls them "just a selection of the possible options" [verified page] ([PCGamesN](https://www.pcgamesn.com/slay-the-spire-2/ancients)).
  - Act 2 and Act 3 Ancients offer "more dramatic blessings than Neow does" [snippet] ([Mobalytics](https://mobalytics.gg/slay-the-spire-2/guides/ancients)).
  - Within Tezcatara's offer, the three options carry three different cost types: route lock, temporary gain, unremovable cards [verified page] (same).
- Mega Crit, on StS2 events: "we're trying to avoid having any options where you simply do nothing and pass through" [verified page] ([PCGamesN](https://www.pcgamesn.com/slay-the-spire-2/events-redesign)). Some StS2 events therefore have **no free option**.
- DRG:S: Balanced overclocks at weapon levels 6 and 12; **Unstable** (the penalty tier) at level 18 [fan wiki] ([Overclocks](https://deeprockgalactic.wiki.gg/wiki/Survivor:Overclocks)). Costly power comes last in each weapon's progression.
- Isaac:
  - Devil Room chance starts at a 1% base, with +99% for a floor without red-heart damage.
  - A sighting reduces later chances ×0.5 or ×0.25.
  - Doors appear only from Chapter 1 floor 2 through Chapter 4.
  - All items in a Devil Room cost health [fan wiki] ([Devil Room](https://bindingofisaacrebirth.wiki.gg/wiki/Devil_Room)).
  - The **free** alternative is a different room (Angel), not a different slot in the same offer.
- Hades II: a minimum of 13 chambers separates two Chaos gates in a run [snippet; attribution among Hades II guide results not confirmed] ([Sportskeeda](https://www.sportskeeda.com/esports/what-chaos-gates-hades-2)). Chaos is an optional side door; the main room reward stays free.
- Dead Cells: cursed chests are optional. Chance is 5% normally and 15% in Cursed Biomes [fan wiki] ([Curse](https://deadcells.wiki.gg/wiki/Curse)).
- Brotato: about two-thirds of early items carry a negative stat [fan wiki] ([Items](https://brotato.wiki.spellsandguns.com/Items)). Costs are therefore the norm in a 4-slot shop, not a special tier.
  - Cursed versions appear in up to 15% of shop slots, depending on the Curse stat [fan wiki] ([Curse](https://brotato.wiki.spellsandguns.com/Curse)).
- RoR2: lunar items are a separate tier bought with persistent Lunar Coins [fan wiki] ([Lunar Coin](https://riskofrain2.wiki.gg/wiki/Lunar_Coin)). They are opt-in purchases, separate from the normal free item flow.

### Inferences
- **[inference]** Two proven mixing models:
  1. **Same-slot mixing**: StS boss relics, StS2 Ancients, Brotato shops. Costly and free options sit side by side and the player compares them directly. StS uses it at its highest-power reward without guaranteeing a free option.
  2. **Separate-door mixing**: Isaac devil/angel, Hades Chaos gate, Dead Cells cursed chest, RoR2 Bazaar. The default reward stays free, and the costly one is an optional detour.
  - ERIGONE's rule "every offer has ≥1 free option" is a softened same-slot model, closest to Neow (1 of 4 costly). It is stricter than StS boss relics. That is a defensible choice for a 50-round game with ~15 offers, where a no-free offer could feel like a forced tax.
- **[inference]** "Costly mostly in the strong tier (R22+)" matches DRG:S (Unstable only at the last overclock threshold) and StS2 (Act 2/3 Ancients more dramatic than Neow). It also matches the general pattern that costs appear once the player can read their build.
- **[calc]** From R22 to R50 is 28 rounds. With a Sınama every 3–4 rounds, that gives **~7–9 strong-tier offers**. A permanent "−1 choice" taken at R22 affects all of them; taken at R43 it affects about 2. A permanent cost's weight depends strongly on when it is taken.

### Gaps
- Whether the StS boss relic screen can be skipped with no pick was not confirmed on the fetched pages.
- No official StS1 pick-rate data for boss relics was found. A community spreadsheet notes that only 5–15% of run-outcome variance is explained by card/relic picks [community, snippet] ([spreadsheet](https://docs.google.com/spreadsheets/d/1U8YT9N6sFcIdJJR0NTrnbMaQsKOcanr1gnX8dXgj1Ys/edit)). StS2 tracker samples (MetaBot, 519 runs) are too small to use [snippet] ([MetaBot](https://metabot.gg/en/slay-the-spire-2)).
- The number of options per StS2 Ancient offer is not confirmed.

---

## 3. How are costs presented to the player, and are they reversible?

### Takeaway
Successful games put gain and cost **in the same sentence or the same card**, in plain declarative wording such as "+X. You can no longer Y." Colour coding is used where stats are numeric (Brotato green/red, DRG:S +/−, RoR2 "Downside"). Danger is shown with distinct frames or outlines (lunar frame; purple cursed enemies; Pact Shard danger tracker). Permanent costs are mostly **irreversible**. Temporary costs end by **player action** (kills, encounters), not by a clock.

### Cited Findings
- StS wording joins gain and cost in one text [fan wiki] ([Relics List](https://slaythespire.wiki.gg/wiki/Relics_List)):
  - "Gain 1 Energy at the start of your turn. You can no longer Rest at Rest Sites."
  - "Future card rewards have 2 less cards to choose from."
  - The verbs are absolute ("no longer", "cannot", "ALL enemies").
- Neow presents the drawback and reward as one option line ("lose X, gain Y") [fan wiki] ([Neow](https://slaythespire.wiki.gg/wiki/Neow)).
- StS2 Ancients use **flavour framing** for the cost. Tezcatara's blessings are "generally known for burning bright but extinguishing quickly", and "some of their blessings may come with significant tradeoffs" [verified page] ([PCGamesN](https://www.pcgamesn.com/slay-the-spire-2/ancients)).
- Brotato: "enhancements show in green, downsides in red, and neutral effects in white"; cursed enemies have a purple outline [fan wiki] ([Curse](https://brotato.wiki.spellsandguns.com/Curse)).
- DRG:S: penalties are listed as separate lines prefixed with "−"; each overclock carries a Balanced or Unstable type icon [fan wiki] ([Overclocks](https://deeprockgalactic.wiki.gg/wiki/Survivor:Overclocks)).
- RoR2:
  - The wiki marks lunar drawbacks as "Downside" [fan wiki] ([Items](https://riskofrain2.wiki.gg/wiki/Items)).
  - Lunar items use a distinct item frame (BgLunar) [fan wiki] (same).
  - A guide's title calls lunar items "blue" [snippet] ([Yekbot](https://www.yekbot.com/risk-of-rain-2-lunar-items-blue/)).
- Isaac:
  - Prices "roughly correspond to their power" (1 or 2 hearts) [fan wiki] ([Devil Room](https://bindingofisaacrebirth.wiki.gg/wiki/Devil_Room)).
  - The angel lockout is not stated in-offer on the fetched page. The wiki explains it as a rule ("Taking any deal that costs health stops Angel Rooms for the rest of the run").
- Dead Cells: curse is shown as an effect icon and a point count [fan wiki] ([Curse](https://deadcells.wiki.gg/wiki/Curse)).
- Monster Train: a tracker shows "how dangerous your next fight is likely to be" as shards accumulate [snippet] ([Sprites & Dice](https://spritesanddice.com/reviews/monster-train-last-divinity-dlc-review/)).
- Hades Chaos: the boon name combines curse prefix and blessing suffix, so both halves are visible at pick time [snippet] ([SegmentNext](https://segmentnext.com/2020/09/22/hades-boons-and-blessings)). In Hades II an "encounter" is a battle with a distinct reward, so multi-reward areas end the curse faster [snippet] ([GameSpot](https://www.GameSpot.com/articles/hades-2-chaos-boons-guide/1100-6523316/)).
- **Reversibility:**
  - Dead Cells curse: cleared by kills, 1 point each [fan wiki] ([Curse](https://deadcells.wiki.gg/wiki/Curse)).
  - Hades Chaos curse: expires after N encounters [snippet] (GameSpot).
  - StS2 Wax Relics: the gain itself expires [verified page] ([PCGamesN](https://www.pcgamesn.com/slay-the-spire-2/ancients)).
  - Isaac angel loss: permanent for the run [fan wiki] ([Devil Room](https://bindingofisaacrebirth.wiki.gg/wiki/Devil_Room)).
  - Brotato Curse: players report it "can't ever decrease" (Endless context) [community, snippet] ([Steam](https://steamcommunity.com/app/1942280/discussions/0/4631483212915316142)); the wiki page does not say whether Curse can be reduced [fan wiki] ([Curse](https://brotato.wiki.spellsandguns.com/Curse)).
  - StS boss relic costs: written as permanent ("no longer", "future"); no removal path was found in the fetched pages.

### Inferences
- **[inference]** Presentation rules that recur across all titles:
  - (a) The cost is on the same card as the gain, never hidden in a tooltip.
  - (b) Absolute, short verbs ("no longer", "cannot", "−20%").
  - (c) A colour/sign channel separates gain and cost.
  - (d) A distinct visual tier marks "this reward has a price" (lunar frame, Unstable icon, cursed outline).
  - For ERIGONE, this argues for a cost line rendered in the UI role colour for "danger/cost". Per the project's colour-role rule, that colour must be defined as a role, not ad hoc. Use wording like "2×3 saksı bu koşuda artık satın alınamaz".
- **[inference]** Long-lasting locks that close a *path* (Isaac angel) are explained by the wiki rather than the offer UI, and players learn them by community knowledge. A planter-size lock in ERIGONE should show its consequence where it bites too, e.g. the locked 2×3 shown as locked in the shop. It should not appear only on the reward card.
- **[inference]** Temporary costs are measured in **player actions** (kills, encounters). That ties the cost to play, so skill shortens it. A Chaos-like reward in ERIGONE would count "rounds" or "harvests", not seconds.

### Gaps
- Whether Isaac's in-game UI warns that a devil deal closes angel rooms was not confirmed.
- No screenshots or UI-text sources were collected for StS or Hades colouring of drawbacks.

---

## 4. How do players react to costly items? (community evidence)

### Takeaway
Costly items that are **loved** have costs the player can **plan around or make irrelevant**: Sozu (potions), Coffee Dripper for strong decks, Shaped Glass, Busted Crown "once the deck is nearly ready". **Hated or divisive** costs take away **information or a universally needed resource** (Runic Dome hiding intents; Ectoplasm's gold), or are harsh early (Busted Crown). Enemy-side penalties with no obvious counterplay are called "unfair" or "unfun" (MT2 Corruption, MT1 Covenant 10 daze).

### Cited Findings
- **StS energy relics** [community, snippet; per-thread attribution inside the search summary not individually verified] ([Steam thread 1](https://steamcommunity.com/app/646570/discussions/0/1743356517522351525); [Steam thread 2](https://steamcommunity.com/app/646570/discussions/0/1640913421075645135)):
  - **Sozu** is generally rated highly. One player "never skips it unless the alternative is Mark of Pain or Cursed Key".
  - **Coffee Dripper** is the most divisive: "if you're resting, you're losing", versus "either really bad or amazing" and "a win-more relic".
  - **Ectoplasm** draws mixed-to-negative opinions: "gold and enemy intents are too important to give up". One commenter calls "Ectoplasm and Dome two of the worst boss relics".
- **Busted Crown** [fan wiki, snippet] ([Fandom: Busted Crown](https://slay-the-spire.fandom.com/wiki/Busted_Crown)):
  - "effectively a free source of Energy once your deck is nearly ready, but early on it can be a serious handicap".
- A Steam Workshop mod ("Bossed Relics") changes Busted Crown to −1 card instead of −2 [snippet] ([mod changelog](https://steamcommunity.com/sharedfiles/filedetails/changelog/2382014418)). This is a mod, not an official patch. The official wiki still reads "2 less cards" [fan wiki] ([Relics List](https://slaythespire.wiki.gg/wiki/Relics_List)).
- Tier lists conflict:
  - One search summary placed Busted Crown in C and Ectoplasm in D on Destructoid's list.
  - A second summary of the same article said Ectoplasm is B [snippet, conflicting] ([Destructoid](https://www.destructoid.com/?p=631681)).
  - Unresolved; not used for conclusions.
- **RoR2 lunars** [community, snippet] ([games.gg](https://games.gg/risk-of-rain-2/guides/risk-of-rain-2-all-lunar-items-the-full-list-of-25-and-which-id-take/); [GamersDecide](https://gamersdecide.com/articles/risk-of-rain-2-best-lunar-items)):
  - Shaped Glass is S tier or "the item they'd take first", with a caution about giving up equipment actives.
  - Gesture of the Drowned is second.
  - Egocentrism and Mercurial Rachis are "left alone".
  - Players are split on whether lunars "were supposed to be punishing" [community, snippet] ([Steam](https://steamcommunity.com/app/632360/discussions/0/1648792158812916000)).
- **Hades II Chaos:**
  - Excruciating is "fine during easy stretches but dangerous right before a boss" [community/guide, snippet] ([Rogue Ranker](https://rogueranker.com/chaos-hades-2/)).
  - A guide ranks curses by tier and rates Excruciating as high-risk [snippet] ([Switchblade](https://www.switchbladegaming.com/hades-2/chaos-gates-guide/)).
- **Brotato Curse:** a complaint that "you can't avoid building up curse and you can't ever decrease it" (Endless) [community, snippet] ([Steam](https://steamcommunity.com/app/1942280/discussions/0/4631483212915316142)). Another player notes that cursed items are simply stronger [community, snippet] (same search).
- **Isaac:** players describe Angel Rooms as "the free alternative" and weigh the risk that "you might not get another deal up to floor 5" [community, snippet] ([Steam](https://steamcommunity.com/app/250900/discussions/0/3068614788770070844/?ctp=2)).
- **Monster Train:**
  - MT2 Corruption is called "unfair" because the counterplay isn't obvious [verified page] ([GamerBlurb](https://gamerblurb.com/articles/monster-train-2-corruption-explained)).
  - An MT1 Covenant 10 daze effect is called "unfun" [community, snippet] ([Steam](https://steamcommunity.com/app/1102190/discussions/0/2527030866856060084)).
  - Pact Shards: "harder enemies yes, but they're balanced out by the player being stronger in return" [community, snippet] ([Steam](https://steamcommunity.com/app/1102190/discussions/0/595139065567850760)).

### Inferences
- **[inference]** Loved costs share three traits:
  - (1) The cost hits something **some builds don't need**: Sozu (potions), Coffee Dripper (rest, for strong decks), Fusion Hammer for already-upgraded decks.
  - (2) Its weight **falls as the run matures**: Busted Crown late.
  - (3) The player **controls the risk**: Pact Shards tracker, Shaped Glass for players who avoid hits.
- **[inference]** Hated costs share three traits:
  - (1) They remove **information** (Runic Dome).
  - (2) They hit a **universal resource** (gold, early card quality).
  - (3) They have **no visible counterplay** (MT2 Corruption).
  - This supports ERIGONE's existing rule that **movement stats (attack interval, radius) are never costs**. The cursor is the core verb and the main information/control channel. Taxing it resembles Runic Dome or Velvet Choker more than Sozu.
  - Note that RoR2 (Stone Flux −50% move speed) and Hades (Halting dash range) *do* tax movement. So this is a design choice, not a universal rule.
- **[inference]** "Win-more" is the main risk of late costly picks: Coffee Dripper is only safe in already strong decks. ERIGONE's strong-tier costs should be checked in the simulator for whether they only pay off in builds that already win.

### Gaps
- No Reddit threads were returned by search. Community evidence here is Steam/guide snippets only.
- No reception data was found for DRG:S Unstable overclocks, Dead Cells cursed chests, Halls of Torment Agony items, or StS Velvet Choker, Philosopher's Stone or Runic Dome individually, beyond the one "two of the worst" comment.
- No StS2 Ancient reception data beyond guide framing.

---

## 5. What have designers said about drawbacks and costly rewards?

### Takeaway
Few direct quotes exist. Mega Crit frames its whole design as "risk versus reward" and explicitly built StS2 Ancients and events around "significant tradeoffs", while removing "do nothing" options. Hopoo describes lunar items as powerful with "a cost for their use" and as situational or playstyle-dependent. No usable McMillen or Supergiant statement specifically about devil deals or Chaos was found.

### Cited Findings
- Anthony Giovannetti (Mega Crit): "The core design of Slay the Spire is risk versus reward." [verified page; podcast show notes] ([Think Like A Game Designer](https://justingarydesign.substack.com/p/anthony-giovannetti-crafting-slay)).
- Mega Crit on StS2 Ancients [verified page] ([PCGamesN](https://www.pcgamesn.com/slay-the-spire-2/ancients)):
  - "some of their blessings may come with significant tradeoffs."
  - "their offerings will differ greatly from one another."
  - Tezcatara's are "burning bright but extinguishing quickly."
- Mega Crit on StS2 events [verified page] ([PCGamesN](https://www.pcgamesn.com/slay-the-spire-2/events-redesign)):
  - "we're trying to avoid having any options where you simply do nothing and pass through."
  - Events "don't all have positive choices for the player."
- PCGamesN describes Ancient boons as "a replacement for the original game's boss relics" [verified page] (same Ancients article).
- Hopoo Games (RoR2 announcement): lunar items are "powerful … but there's a cost for their use. Some lunar items may be situational, some may be playstyle dependent…" [snippet; likely the PC Gamer first-look article] ([PC Gamer](https://www.pcgamer.com/we-finally-get-our-first-look-at-risk-of-rain-2)).
- Hopoo Games (developer Q&A): "Giving players a choice is always something we want to weave into our item designs whenever possible." [snippet; attribution among results not confirmed] ([PC Gamer](https://www.pcgamer.com/risk-of-rain-2-devs-talk-hitting-500000-players-mod-support-and-whats-coming-next)).
- Greg Kasavin (Supergiant) said roguelikes "are just about managing randomness and chaos" [snippet] ([Inlander](https://inlander.com/culture/hades-writer-greg-kasavin-on-how-he-made-video-game-deaths-drive-a-feel-good-story-22725237)). This is not specific to Chaos boons.

### Inferences
- **[inference]** Mega Crit's direction from StS1 to StS2 moves toward **more** varied cost types per offer (route, time, deck permanence), not fewer. This supports ERIGONE using several distinct cost types inside the strong tier rather than one generic tax.
- **[inference]** Hopoo's "situational / playstyle dependent" is the designer-side version of the community finding in Section 4: a good cost is irrelevant to some builds and crippling to others.

### Gaps
- No Edmund McMillen statement on devil-deal design was retrieved. Interviews by GameGrin, GamesRadar and Destructoid were surfaced but not readable.
- No Supergiant statement on Chaos curse/blessing design was found.
- Giovannetti's GDC 2019 talk "Metrics Driven Design and Balance" was not reached. It may contain boss relic pick-rate commentary.

---

## 6. What makes a cost an interesting decision instead of a trap or a free lunch?

### Takeaway
A cost is interesting when its weight **depends on the build and the timing**: the same item is excellent in one run and terrible in another. It becomes a **free lunch** when it hits a resource the build never uses. It becomes a **trap** when it hits a universally needed resource, removes information or control, or cannot be planned around.

### Cited Findings
- Build-dependence:
  - Coffee Dripper is "either really bad or amazing" [community, snippet] ([Steam](https://steamcommunity.com/app/646570/discussions/0/1743356517522351525)).
  - Busted Crown is "a free source of Energy once your deck is nearly ready, but early on … a serious handicap" [fan wiki, snippet] ([Fandom](https://slay-the-spire.fandom.com/wiki/Busted_Crown)).
  - Lunars are "situational … playstyle dependent" [snippet] ([PC Gamer](https://www.pcgamer.com/we-finally-get-our-first-look-at-risk-of-rain-2)).
- Proportional pricing: Isaac prices "roughly correspond to their power" [fan wiki] ([Devil Room](https://bindingofisaacrebirth.wiki.gg/wiki/Devil_Room)). Neow's costly rewards are about 2–2.5× the free versions [fan wiki + calc] ([Neow](https://slaythespire.wiki.gg/wiki/Neow)).
- Free-lunch examples:
  - Brotato Ritual (−2 Engineering) costs nothing for a non-Engineering build [fan wiki] ([Items](https://brotato.wiki.spellsandguns.com/Items)).
  - Brotato cursed items scale enhancements up *and* divide downsides [fan wiki] ([Curse](https://brotato.wiki.spellsandguns.com/Curse)). Their real cost is moved to the enemy population.
- Trap examples:
  - Runic Dome (hidden intents) and Ectoplasm (gold) are called among the worst [community, snippet] ([Steam](https://steamcommunity.com/app/646570/discussions/0/1640913421075645135)).
  - MT2 Corruption is called "unfair" because counterplay isn't obvious [verified page] ([GamerBlurb](https://gamerblurb.com/articles/monster-train-2-corruption-explained)).
- Strategy-shaping costs:
  - The Favourite taxes *other* weapons (−20% Potency/Reload) [fan wiki] ([Overclocks](https://deeprockgalactic.wiki.gg/wiki/Survivor:Overclocks)).
  - Velvet Choker caps cards per turn at 6 [fan wiki] ([Relics List](https://slaythespire.wiki.gg/wiki/Relics_List)).
  - Focused Convergence shrinks the zone by 50% [fan wiki] ([Items](https://riskofrain2.wiki.gg/wiki/Items)).
  - These do not just subtract numbers; they change how you play.
- Skill-controlled risk:
  - A Dead Cells cursed chest means 10 kills without being hit [fan wiki] ([Curse](https://deadcells.wiki.gg/wiki/Curse)).
  - Monster Train shows a danger tracker for shards [snippet] ([Sprites & Dice](https://spritesanddice.com/reviews/monster-train-last-divinity-dlc-review/)).

### Inferences
- **[inference]** A checklist distilled from the sources:
  1. **Contextual:** the cost targets a resource that matters for some builds and not for others, e.g. a specific planter size or a reward family.
  2. **Proportional and readable:** the gain is a clear step (2× the free variant, or one round unit), and the cost is stated on the same card.
  3. **Plannable:** the player can see the consequence and build around it (Sozu, Coffee Dripper). Invisible or random-only costs feel like traps.
  4. **Not on the core information/control channel:** no Runic Dome analogs. In ERIGONE that is the cursor's attack interval and radius, consistent with the approved rule.
  5. **Time-aware:** a permanent cost's weight scales with the rounds left. A cost taken at R22 has ~7–9 future Sınama offers to bite [calc from Section 2]. The same cost at R43 bites ~2. Tune or vary by stage.
  6. **No silent free lunch:** test whether the locked content (e.g. 2×3 planters) is actually bought after R22 in the current profile. If late purchase rate is near zero, the lock is free; if it is near-universal, it is a trap. This check fits the project's RunSimulator workflow.
- **[inference]** "Mid rewards are costly only when they continue a family" resembles StS's character boss relics, which upgrade an existing starter relic. It also resembles the Hades rule that Chaos boons can't be pommed. Paying more to deepen a commitment is a well-understood pattern.

### Gaps
- No quantitative study (pick rate versus win rate) of costly versus free relics in StS1 was found to confirm the "contextual = interesting" claim with data.

---

## 7. Which cost types fit a reward that is chosen once and lasts the whole run, and which fit a temporary one?

### Takeaway
Permanent rewards are paired with **structural, permanent costs**: a locked service or content stream, fewer future choices, a raised target, or a paired stat trade. Their bite changes over the run, which makes timing part of the decision. Temporary effects use **harsh but bounded** costs, counted in encounters or kills. Hades Chaos pays a temporary curse for a permanent blessing. StS2 Wax Relics and Brotato Celery Tea give a temporary gain or cost a temporary enemy boost. One-off resource taxes (HP, gold, a curse card) are used for **immediate one-time** rewards (Neow, Isaac).

### Cited Findings
- Permanent reward with permanent cost:
  - StS boss relics: "no longer", "Future card rewards have 2 less" [fan wiki] ([Relics List](https://slaythespire.wiki.gg/wiki/Relics_List)).
  - RoR2 lunars: stat halving or doubling per stack [fan wiki] ([Items](https://riskofrain2.wiki.gg/wiki/Items)).
  - DRG:S Unstable overclocks [fan wiki] ([Overclocks](https://deeprockgalactic.wiki.gg/wiki/Survivor:Overclocks)).
  - Isaac: max-HP loss plus the angel lock for the run [fan wiki] ([Devil Room](https://bindingofisaacrebirth.wiki.gg/wiki/Devil_Room)).
- Temporary cost, permanent gain:
  - Hades Chaos: curse for 3–4 encounters (original Hades, snippet) or 2–5 (Hades II, snippet), then a permanent blessing [snippet] ([Indie Game Culture](https://indiegameculture.com/guides/hades-chaos-boons-guide); [Switchblade](https://www.switchbladegaming.com/hades-2/chaos-gates-guide/)).
  - The curse is sharp: +20–50% damage taken, or −20–50% dash range [snippet] (Indie Game Culture).
- Temporary cost, immediate reward:
  - Dead Cells cursed chest: 10 kills of one-hit death [fan wiki] ([Curse](https://deadcells.wiki.gg/wiki/Curse)).
  - Brotato Celery Tea: +100% enemy HP for the *next wave* only [fan wiki] ([Items](https://brotato.wiki.spellsandguns.com/Items)).
- Temporary gain:
  - StS2 Wax Relics: 4 relics, one melts every 3 combats [verified page] ([PCGamesN](https://www.pcgamesn.com/slay-the-spire-2/ancients)).
  - StS1 Neow's Lament: the next 3 combats have enemies at 1 HP [fan wiki] ([Neow](https://slaythespire.wiki.gg/wiki/Neow)).
- One-off resource tax for an immediate reward: Neow drawbacks (−8 max HP, ~30% current HP, a curse, all gold) [fan wiki + calc] ([Neow](https://slaythespire.wiki.gg/wiki/Neow)).
- Cumulative target increase across the run:
  - Brotato Curse grows with each cursed item and raises cursed-enemy odds toward 50% [fan wiki] ([Curse](https://brotato.wiki.spellsandguns.com/Curse)).
  - Monster Train Pact Shards accumulate and scale bosses [snippet] ([RPGFan](https://www.rpgfan.com/review-dlc/monster-train-the-last-divinity-dlc/)).

### Inferences
- **[inference]** Fit table for ERIGONE's reward types:

| ERIGONE reward kind | Proven cost types that fit | Proven analogs |
|---|---|---|
| Strong, once-per-run, permanent (R22+) | Lock a content stream (planter size / reward family); −1 future choice; raise Sınama target by a fixed %; paired stat trade on a *non-movement* stat | Coffee Dripper/Sozu/Fusion Hammer; Busted Crown/Approval Process; Philosopher's Stone/Black Flag; Shaped Glass |
| Mid family-continuation | A smaller permanent cost on the same family (deepen commitment) | Character boss relic upgrades; Hades "can't pom Chaos" |
| Temporary / Chaos-like | A harsh cost for the next N rounds or N Sınama, then a permanent bonus; or a large gain that decays | Hades Chaos; StS2 Wax Relics; Dead Cells curse (counted in kills) |
| One-shot immediate | A one-time resource tax (gold, a planter, HP-analog) for an immediate effect | Neow slot 3; Isaac heart price |

- **[inference]** **"−1 card choice" fits a permanent reward**, because it compounds across all future offers (Busted Crown). Keep it at −1 (−33%), not −2, given the Busted Crown complaint and the mod. It should be weighed against rounds remaining.
- **[inference]** **"Lock 2×3 planter" fits a permanent reward**, as a Coffee Dripper/Sozu-style lock. Its fairness depends on 2×3 being build-relevant but not universal.
- **[inference]** Temporary costs should be **sharper** than permanent ones, because duration bounds them (Dead Cells one-hit death, Chaos +20–50%). They should be counted in player actions or rounds, not seconds.

### Gaps
- No source quantifies how long a Hades run is in encounters, so the ratio of curse to blessing duration could not be computed.

---

## 8. How do these games use exclusion?

### Takeaway
Exclusion shows up at three levels:
- **Within an offer:** pick 1 of 3 boss relics (StS), 1 of 4 Neow blessings, 1 Ancient blessing.
- **Between paths:** taking any devil deal permanently closes angel rooms (Isaac); Golden Path removes route choice (StS2).
- **Through accumulation thresholds:** Monster Train's 100 Pact Shards unlocks a final boss; Brotato Curse feeds enemy odds.

Exclusion itself acts as a cost, because choosing one path forecloses another for the run.

### Cited Findings
- StS: "a choice of 3 boss relics", one taken [fan wiki] ([Relics](https://slaythespire.wiki.gg/wiki/Relics)). Neow: one of four [fan wiki] ([Neow](https://slaythespire.wiki.gg/wiki/Neow)).
- Neow excludes illogical pairs: "Remove 2 cards" never pairs with "Obtain a Curse"; "Gain 250 Gold" never pairs with "Lose all Gold"; "Gain Max HP" never pairs with "Lose Max HP" [fan wiki] (same). This is **cost–gain exclusion inside one option**.
- Isaac:
  - "Taking any deal that costs health stops Angel Rooms for the rest of the run."
  - In Repentance, "skipping the first offered Devil Room guarantees the next offer is an Angel Room."
  - Black Hearts, Red Chests and free items do not count [fan wiki] ([Devil Room](https://bindingofisaacrebirth.wiki.gg/wiki/Devil_Room)).
- StS2: Golden Path turns the next act into a single route. The Act 3 Ancient pool is separate, and guides advise choosing Act 2 blessings with Act 3 in mind [verified page] ([PCGamesN](https://www.pcgamesn.com/slay-the-spire-2/ancients)); [snippet] ([Mobalytics](https://mobalytics.gg/slay-the-spire-2/guides/ancients)).
- DRG:S: Unstable overclocks are offered at weapon level 18 from each weapon's list [fan wiki] ([Overclocks](https://deeprockgalactic.wiki.gg/wiki/Survivor:Overclocks)). The Favourite's penalty on *other* weapons is a soft exclusion of multi-weapon investment [fan wiki] (same).
- Hades: Chaos gates are spaced at least 13 chambers apart in Hades II [snippet] ([Sportskeeda](https://www.sportskeeda.com/esports/what-chaos-gates-hades-2)). Heat is chosen as a contract before the run [earlier notes → verified page] ([RPG Site](https://www.rpgsite.net/feature/10287-hades-pact-of-punishment-heat-modifiers-and-how-to-maximize-your-rewards)).
- Monster Train: 100+ Pact Shards unlock the Last Divinity fight [snippet] ([official DLC page](https://www.themonstertrain.com/dlc/the-last-divinity)).

### Inferences
- **[inference]** ERIGONE's "mutual exclusion groups" for strong rewards map best onto **Isaac's devil/angel lock**: choosing reward A removes group B from future offers. Isaac shows two things:
  - (a) The rule should be **simple and run-long** ("any devil deal" closes angels).
  - (b) A **guaranteed fallback** softens it (Repentance: skip the first devil, get an angel).
  - ERIGONE could state on the card "Bu seçim X grubunu bu koşu için kapatır".
- **[inference]** Neow's pair-exclusion rule (no gain paired with its own opposite cost) is a direct template for ERIGONE's cost generator. A costly reward should never pair a gain with a cost on the same resource; for example, don't grant +planter power while locking that planter.
- **[inference]** Exclusion groups should be **visible in advance** (the StS2 advice to plan Act 2 with Act 3 in mind). Otherwise players perceive a lock-out as a hidden trap.

### Gaps
- No source describes how StS2 or other games present exclusion-group information in the UI.
- The DRG:S rule for how many overclocks per weapon can coexist was not confirmed on the fetched page.
