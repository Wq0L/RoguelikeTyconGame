# Multi-layer power vs scaling in successful roguelites and cursor incrementals (Nodebuster, Keep on Mining!, DRG: Survivor, Halls of Torment, Ball x Pit, Hades, Dead Cells, Brotato, Risk of Rain 2, Monster Train)

Research date: 2026-12-04. Scope: games that stack a meta/persistent layer on top of in-run picks, items and rewards in timed runs, as reference points for ERIGONE (cursor-only clicker roguelike: persistent + in-run skill tree, level-up tile cards, tile-family resonance, boss rewards, farmer + scythe start loadout, timed rounds, a quota every 3–4 rounds, 50 rounds).

The aim is principles, not content to copy. This file adds only what is NOT already in `research_notes/Roguelike güç ve zorluk eğrisi/action_scaling_curves.md`. That file already covers the Brotato HP/Danger tables, the RoR2 difficulty formula and item stacking types, the VS minute table and Reaper, 20MTD Darkness, and the store-page Keep on Mining!/Nodebuster basics. None of that is repeated here.

Confidence and source labels used on every number:
- **[PAGE]**: read on the source page itself (store page, wiki, official patch notes, interview).
- **[SNIPPET]**: search-result summary only. The page was not opened or was unreachable.
- **[FAN]**: an unofficial fan guide or fan wiki.
- **[COMMUNITY]**: a Steam forum post, or a review-theme aggregator (vaporlens.app, which clusters Steam reviews into weighted themes).
- **[CALC]**: my own arithmetic from the cited numbers.
- **[INFERENCE]**: my reasoning, not a source claim.

Steam review counts are what the store page showed on 2026-12-04. The store displays the **English-review** count, so all-language totals are higher. Boxleiter estimates use 30–60 sales per review on that English count, so they probably *under*-estimate.

---

## Q0. Which games pass the success bar (≥~10k sold and "Very Positive" or better)?

### Takeaway
All 10 candidate games pass. Seven have published sales of at least 1 million (DRG:S, Halls of Torment, Ball x Pit, Hades, Dead Cells, Brotato, plus Ball x Pit at 2M). Nodebuster, Keep on Mining!, Risk of Rain 2 and Monster Train have no published figure I could find, and their Boxleiter estimates are well above 10k. Keep on Mining! is the weakest: about 94k–188k by Boxleiter, rated "Very Positive" at 91%.

### Cited Findings

| Game | Steam rating (store page, 2026-12-04) | Reviews shown | Published sales | Boxleiter 30–60× [CALC] | Release |
|---|---|---|---|---|---|
| Nodebuster (Goblobin, $1.99) | Overwhelmingly Positive, 97% [PAGE] | 10,756 | None found. Raijin.gg estimates ~338.5k "medium confidence"; SteamSpy shows 200k–500k owners [SNIPPET] | 323k–645k | 13 Aug 2024 |
| Keep on Mining! (EagleEye Games, $2.99) | Very Positive, 91% [PAGE] | 3,140 | None found | 94k–188k | 30 Jul 2025 |
| Deep Rock Galactic: Survivor (Funday / Ghost Ship Publishing) | Very Positive, 87% [PAGE] | 24,363 | 500k in the first week, 1M about one month after the EA launch of 14 Feb 2024 [SNIPPET, multiple outlets] | — | EA 14 Feb 2024, full 17 Sep 2025 |
| Halls of Torment (Chasing Carrots) | Overwhelmingly Positive, 95% [PAGE] | 21,523 | >1M on Steam, announced Oct 2024 [SNIPPET] | — | EA 24 May 2023, 1.0 24 Sep 2024 |
| Ball x Pit (Kenny Sun & Friends / Devolver) | Overwhelmingly Positive, 95% [PAGE] | 16,231 | 300k in 5 days; 1M by Dec 2025; 2M by Aug 2026 [SNIPPET, press releases] | — | 15 Oct 2025 |
| Hades (Supergiant) | Overwhelmingly Positive, 98% [PAGE] | 143,670 | 1M by Sept 2020, ~700k of it in EA (studio figure). Alinea Analytics estimates 9M+ Steam copies by Sept 2025 (third-party) [SNIPPET] | — | 17 Sep 2020 |
| Dead Cells (Motion Twin / Evil Empire) | Overwhelmingly Positive, 96% [PAGE] | 44,976 | >10M (studio announcement) [SNIPPET] | — | 6 Aug 2018 |
| Brotato (Blobfish) | Overwhelmingly Positive, 96% [PAGE] | 33,805 | >1M by Sept 2022 (EA). >2M on Steam at the 1.0 press release. "Over 10M by 2025" appears only on a Wikipedia mirror, unverified [SNIPPET] | — | 23 Jun 2023 (1.0) |
| Risk of Rain 2 (Hopoo / Gearbox) | Overwhelmingly Positive, 95% [PAGE] | 166,008 | Not searched successfully | ~5.0M–10.0M | 11 Aug 2020 |
| Monster Train (Shiny Shoe / Good Shepherd) | Overwhelmingly Positive, 96% [PAGE] | 12,285 | None found | ~369k–737k | 21 May 2020 |

Sources:
- Store pages: [Nodebuster](https://store.steampowered.com/app/3107330/Nodebuster/), [Keep on Mining!](https://store.steampowered.com/app/3769130/Keep_on_Mining/), [DRG:S](https://store.steampowered.com/app/2321470/Deep_Rock_Galactic_Survivor/), [Halls of Torment](https://store.steampowered.com/app/2218750/Halls_of_Torment/), [Ball x Pit](https://store.steampowered.com/app/2062430/BALL_x_PIT/), [Hades](https://store.steampowered.com/app/1145360/Hades/), [Dead Cells](https://store.steampowered.com/app/588650/Dead_Cells/), [Brotato](https://store.steampowered.com/app/1942280/Brotato/), [RoR2](https://store.steampowered.com/app/632360/Risk_of_Rain_2/), [Monster Train](https://store.steampowered.com/app/1102190/Monster_Train/)
- Sales coverage:
  - Nodebuster: [Raijin.gg](https://raijin.gg/app/3107330/Nodebuster), [SteamSpy](https://steamspy.com/app/3107330)
  - DRG:S: [PC Gamer 1M](https://pcgamer.com/games/roguelike/deep-rock-galactic-survivor-sails-past-a-million-sold-as-developers-salute-players-ravenous-appetite-for-space-dwarf-content), [GameSpot 500k first week](https://gamespot.com/articles/deep-rock-galactic-spin-off-sells-half-a-million-copies-in-its-first-week/1100-6521307/)
  - Halls of Torment: [TweakTown 1M](https://www.tweaktown.com/news/107495/vampire-survivors-like-halls-of-torment-breaks-1-million-sales-coming-to-playstation-and-xbox/index.html), [Game*Spark](https://www.gamespark.jp/article/2024/10/18/146102.html)
  - Ball x Pit: [PC Gamer 300k](https://www.pcgamer.com/games/roguelike/ball-bouncing-city-building-off-the-wall-roguelike-ball-x-pit-is-a-huge-hit-selling-300-000-copies-in-just-its-first-five-days-on-sale/), [Gematsu 1M](https://www.gematsu.com/2025/12/ball-x-pit-sales-top-one-million-three-free-content-updates-set-for-2026), [Game Developer 2M](https://www.gamedeveloper.com/press-release/devolver-digital-s-ball-x-pit-s-final-free-update-the-naturalist-update-arrives-today-as-the-ball-hit-crosses-2-million-copies-sold)
  - Hades: [GameSpot 1M](https://gamespot.com/articles/hades-has-sold-1-million-copies-nearly-one-third-sold-in-last-few-days/1100-6482388/), [icon-era (Alinea estimate)](https://icon-era.com/statistics/?p=6205)
  - Dead Cells: [PC Gamer 10M](https://www.pcgamer.com/dead-cells-sells-over-10-million)
  - Brotato: [Brotato 1.0 press release](https://www.gamespress.com/Brotato-10-Release), [Wikipedia](https://en.wikipedia.com/wiki/Brotato)

### Inferences
- Nodebuster's raw review count (10.7k) is the most relevant data point for ERIGONE. A $2 cursor incremental with a 3–6 h total length still reached Hades-like approval (97%), which suggests a short, front-loaded power curve is not penalised when the game ends before the "trivial" phase drags on (see Q4).

### Gaps
- No published sales for Nodebuster, Keep on Mining!, RoR2 or Monster Train were found. Gamalytic pages were not reached.
- The Steam store shows English-only review counts. All-language totals were not collected.

---

## Q1. Per-game power layers, how they stack, scaling, and break threshold

### Takeaway
Every successful game in the set keeps the persistent layer *small and mostly non-damage* relative to the in-run layer, or explicitly claws it back with a difficulty layer:
- Hades: Routine Inspection switches Mirror talents off; God Mode is opt-in.
- Dead Cells: Boss Cells remove flasks and fountains.
- DRG:S: meta damage tops out around +24% while in-run cards and overclocks reach +50% to +175% each.

The exceptions are Nodebuster and Ball x Pit, where meta stats are the game ("pretending that you're getting better by getting better stats", Kenny Sun). Their community complaint is exactly the predictable one: a slow start, then trivial content.

Within a layer, designers default to **additive** stacking:
- Hades moved bonuses to additive in EA patch 022.
- DRG:S level-up bonuses are additive.

Multiplication is kept to a few named, bounded sources:
- DRG:S overclocks.
- Dead Cells' 1.15^stat scaling, offset by item level per biome and BC item levels.
- Hades crits.

### Cited Findings

#### 1.1 Nodebuster (cursor incremental, timed/attrition runs)
- **Meta layer (skill tree, bought between runs with collected currencies)**. The tree is purely additive flat tiers that jump by orders of magnitude [FAN] ([Mejoress guide](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/)):
  - Damage: Power +1 (15 levels), Proficiency +3 (10), Potency +6 (10), Nodeblade +25 (3), Netblade +100 (5).
  - Max HP: Endurance +4 (10), Better Endurance +8 (8), Big Heart +80 (10), Transplant +300 (10), Blood Injection +4,000 (3), Indomitable +50,000 (5), Beyond +100,000 (5).
  - The guide lists no costs.
  - **[CALC]** If all damage tiers are maxed, flat damage is 15 + 30 + 60 + 75 + 500 = **+680**. If all HP tiers are maxed, HP is 40 + 64 + 800 + 3,000 + 12,000 + 250,000 + 500,000 ≈ **+765,900**, about 4.3 orders of magnitude of tree-driven growth.
- **Per-kill growth**: Unending Parasite +1, Parasite Evolution +3, Insatiable +8 max HP per kill. The guide calls these "permanent max-health upgrades". It is unclear whether the per-kill gain persists between runs [FAN] ([Mejoress](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/)).
- **Milestones tab**: unlocked by one upgrade. Contents are not documented [FAN] (same source).
- **Run structure**:
  - A run ends at HP 0, on boss kill, or manually.
  - "Enemy health and damage increase over time" within a run.
  - The early goal is to survive "approximately 60 seconds".
  - Beating the boss unlocks the next **prestige**, which brings tougher enemies and higher rewards. The guide mentions prestige 0, 24 and 25.
  - The guide advises staying at a prestige to farm before moving up, and dialling back after a failed boss.
  - Source: [FAN] ([Mejoress](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/))
- **In-run picks**: none are described in any source. Power during a run comes from the tree (plus per-kill HP) [INFERENCE from the same guide and the [store page](https://store.steampowered.com/app/3107330/Nodebuster/), which only says "Explore the upgrade skill tree"].
- **Break threshold** [FAN]:
  - The guide names **Blood Armor** (converts a % of max HP into armor) plus Bloodblade (0.1% of max HP as damage) as the turning point, after which "the game speeds up drastically" and you can "plow through prestiges easily".
  - Crit chance can reach 100%.
  - Source: [Mejoress](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/); see also the previous file.
  - **[INFERENCE]** The break comes from a *cross-stat conversion*: HP growth, which is huge, feeds armor and damage. Two independently budgeted axes become one multiplied axis.

#### 1.2 Keep on Mining! (cursor/hover mining incremental)
- **Layers** [PAGE] ([store](https://store.steampowered.com/app/3769130/Keep_on_Mining/)):
  - Talent cards: each level-up gives a point, which reveals 3 random cards, and you keep 1. "Choosing a card increases the talent level, but also increases rock HP."
  - Skill tree bought with crafted material bars.
  - Pickaxes crafted from materials.
  - The Mine: an idle auto-miner that auto-crafts bars.
  - The store page mentions no runs, timer or prestige.
- **Sequel structure**: Keep on Mining! – Worlds: buying a new world shows 5 cards and you pick 2; there are 8 worlds [FAN] ([unofficial Worlds guide, March 2026](https://keep-on-mining-worlds.pages.dev/guides/beginners-guide); page timed out when fetched, snippet only).
- **Scaling control**: *coupled* scaling. Every card pick raises world resistance (rock HP), so the card layer cannot run away by itself [PAGE].
- **Break threshold**: no numbers. Community themes [COMMUNITY] ([vaporlens](https://vaporlens.app/app/3769130/keep_on_mining.md)):
  - "No Challenge" (weight 0.01).
  - Talent cards have "too many useless or imbalanced choices" (0.11).
  - The skill tree is "poorly placed" (0.13).
  - The top complaint is "Short, Repetitive, Grindy Gameplay" (0.52).

#### 1.3 Deep Rock Galactic: Survivor (5-stage dives, Hazard 1–5)

| Layer | When available | Typical magnitude | Stacking |
|---|---|---|---|
| **Meta upgrades** (18 stats, Credits + minerals) [PAGE] | Between dives | Heavy Bullets damage in **2% steps to +24%**; Reload in 1% steps to +12%; Fire Rate about +11–12%; Crit chance to +12%; Status dmg to +12%; Move speed to +12%; XP gain to +24%; Pickup radius to +36%; Armor to 24; Luck to 18; starting Gold/Nitra. Top ranks cost 16,000–20,000 Credits + 160–200 mineral each | Small %; magnitudes are at single-digit to ~+24% scale |
| **Morkite Reactor Cores** (June 2024 Masteries update) [PAGE] | Dropped only in Anomalies and Masteries | Unlock new meta upgrades and "the last stages of older ones". Players who had finished meta "can no longer buy all meta upgrades until they obtain Morkite Reactor Cores". Meta currency was refunded | Meta cap raised but gated behind a scarce, harder-mode currency |
| **Weapon Masteries** [PAGE] | Unlock at weapon level 12; complete a dive with special rules | A permanent weapon upgrade whose reward "scales with the Mastery's hazard level" | Persistent per weapon |
| **Mid-dive level-up cards** (5 rarities) [PAGE] | Every level-up; also bought at the drop pod with Gold/Nitra between stages; Gold rerolls | Weapon damage +10/15/25/35/50%; all-weapon damage –/5/10/15/20%; crit chance +3–15%; crit dmg +5–50%; max HP +15–80 | **Additive**: "two 50% bonuses give a 100% increase over the base value, not 225%" |
| **Overclocks** [PAGE] | Weapon level 6 and 12 (balanced), 18 (Unstable) | Balanced: e.g. +75% damage, or +25% dmg +25% reload. Unstable: e.g. **+175% damage −40% lifetime**; +100% fire rate/reload/clip; The Favourite +75% dmg/+75% potency but −20% on other weapons | "mix multipliers with additive values": the main multiplicative source |
| **Artifacts** [PAGE] | One supply pod per stage, choose 1 of 3 (Rare/Epic); most unique, 9 stackable | Diver's Manual +10% dmg +10% reload +5% crit +15% crit dmg; Squint-EE5 +30% crit chance +100% crit dmg −30% dmg. Scaling ones: Pay2Win +2.5% dmg per reroll (cap 100); Gold-Tipped Bullets +1% dmg per 5 gold (cap 250 stacks); Pickled Nitra +2% dmg per Nitra held; Turbo Encabulator +3% dmg/reload per equipped overclock; Ultraclock (an extra Unstable OC) needs a Hazard 6 mastery | Build-around scaling with explicit stack caps |
| **Hazard 1–5** [PAGE stub] | Unlocked by completing missions at the previous hazard | "Greater Hazards offer more Resources and higher-level Gear, but the bugs are stronger". No multipliers published on the wiki | — |
| **Alien Threat Level** [PAGE stub] | In-run | Rises when the player is "dilly dallying"; +1 every 60 s during boss battles in Elimination | Time pressure inside a stage |

- **[CALC]** Using the caps above:
  - Pay2Win max is 100 × 2.5% = +250% damage.
  - Gold-Tipped Bullets max is 250 stacks × 1% = +250% damage.
  - One Unstable OC alone (+175%) is about 7× the fully maxed meta damage upgrade (+24%).
- Community [COMMUNITY] ([vaporlens](https://vaporlens.app/app/2321470/deep_rock_galactic_survivor.md)):
  - "harsh difficulty spikes, particularly around Hazard 3-4" (0.30).
  - Enemy scaling "outpaces the player" (0.03).
  - Overclocks "drastically alter power and playstyle" (0.21).
  - Meta progression is "slow and grindy with little payoff" (0.19).
  - No "too easy" complaints were found.
- Sources: [Meta Upgrades](https://deeprockgalactic.wiki.gg/wiki/Survivor:Meta_Upgrades), [Mid-dive Upgrades](https://deeprockgalactic.wiki.gg/wiki/Survivor:Mid-dive_Upgrades), [Overclocks](https://deeprockgalactic.wiki.gg/wiki/Survivor:Overclocks), [Artifacts](https://deeprockgalactic.wiki.gg/wiki/Survivor:Artifacts), [Hazard Level](https://deeprockgalactic.wiki.gg/wiki/Survivor:Hazard_Level), [Alien Threat Level](https://deeprockgalactic.wiki.gg/wiki/Survivor:Alien_Threat_Level), [PCGamesN Masteries update, 25 Jun 2024](https://pcgamesn.com/deep-rock-galactic-survivor/masteries-update)

#### 1.4 Halls of Torment (30-minute runs)
- **Store-page layer inventory** [PAGE] ([store](https://store.steampowered.com/app/2218750/Halls_of_Torment/)):
  - "25 blessings that make you stronger for each run" (persistent meta).
  - "1000+ traits that upgrade characters and abilities" (level-up picks).
  - "60 unique items to retrieve and unlock, plus 240 higher rarity item variants".
  - "74 abilities and ability upgrades".
  - "Quick and casual 30 minute runs".
  - "35+ unique bosses".
- **Blessing magnitudes** [FAN] ([Prima Games](https://primagames.com/tips/best-blessings-in-halls-of-torment-ranked), search snippets):
  - Regen +0.75 HP/s at max rank (the guide says that is about 1,350 HP over a 30-min run).
  - Gold +50% at max rank.
  - Crit and Multistrike +6% per rank.
  - 6 blessings are available at the start, growing to 16 as you progress (counts may predate 1.0's 25).
- **Items as meta, rate-limited** [FAN] ([The Nerd Stash](https://thenerdstash.com/how-to-get-items-in-halls-of-torment); [Dot Esports](https://dotesports.com/general/news/all-items-and-equipment-in-halls-of-torment); snippets):
  - There are 7 equipment slots: head, garment, feet, gloves, necklace, two rings.
  - Items found in a run are lost on death, except **one item per run** sent up the Wellkeeper's well. It can then be equipped as a starting loadout for gold.
  - Character level resets every run.
- **Agony (dynamic difficulty)**. Patch-note snippets [SNIPPET] ([SteamDB patch notes](https://steamdb.info/patchnotes/12570578); [patchbot 2026-10-26](https://patchbot.io/games/halls-of-torment/articles/1854-hot-experimental-update-2026-10-26)); exact patch attribution is unverified:
  - Introduced in 2023: "monster count, monster health, and XP drops are dynamically scaled based on your performance".
  - Later changed so Agony is "generated over time instead of killing monsters".
  - Agony decay from monsters got a delay.
  - "damage scaling for all stages (stronger on lower stages) -> 2.5% - 10% per Agony level".
  - Agony scaling was adjusted "so that Agony 5 difficulty is similar on each stage".
  - Another patch: "Agony will add 1 Defense to each enemy per rank", and health scaling "x1.12 instead of x1.2". That patch may refer to Torment Level rather than Agony.
  - The 2026-10-26 experimental note references a formula using (Agony Rank + Torment Level) with a Time Factor "always <= 1.0". It also says the old Kill Mode scoring made it worthwhile "not killing enemies and wait for Agony to rise to the highest rank before starting to kill", so the score formula was changed.
- **Break threshold** [COMMUNITY] ([vaporlens](https://vaporlens.app/app/2218750/halls_of_torment.md)):
  - "poor balancing where two abilities trivialize all content" (0.16).
  - Boredom "does nothing after acquiring dominant abilities" (0.05).
  - "DLC tasks become quite easy at some point" (0.04).
  - Praise includes the "power fantasy of building an overpowered character" (0.11) and "gradual strength growth" (0.09).
  - The aggregator's "endgame unlock threshold" is about 30 h.

#### 1.5 Ball x Pit (10–20 min runs, base-building meta)
- **Meta layer** [PAGE] ([store](https://store.steampowered.com/app/2062430/BALL_x_PIT/)):
  - New Ballbylon with "over 70 unique buildings that offer gameplay bonuses and unlock power-ups and characters".
  - Automated resource tasks for homebound heroes.
  - The Guildhall rerolls previously chosen character upgrades.
- **Meta magnitudes** [FAN] ([ballxpit fan buildings guide](https://ballxpit-org-astro.pages.dev/guides/buildings-guide); [Deltia's Snowy Trophy guide](https://deltiasgaming.com/?p=384464); snippets):
  - Stat buildings rank D→C→B→A→S. One guide claims "40-50% permanent power increases" at S, which is unsourced.
  - Hospital gives +1 Intelligence and is upgradable "infinitely".
  - Trophy buildings give +0.05 AOE Power per character that cleared a level, plus +0.005 per Fast tier per character.
  - Characters gain permanent stats by being played.
- **In-run layer** [PAGE]: 60+ balls, Ball Fusion with "hundreds of possible outcomes", character upgrades.
- **Difficulty**:
  - Fast tiers (a New Game+-style speed/difficulty ladder). Fan guides **conflict**: Fast 1.5× and Fast+2 2.5× enemy scaling in one; Fast+3 "4x+ health/damage" in another [FAN] ([Fast Mode guide](https://ballxpit-org-astro.pages.dev/guides/fast-mode), snippet only).
  - Endless Mode arrived in the Regal Update [PAGE].
- **Designer statement** [PAGE] ([Game File interview, Stephen Totilo, 6 Nov 2025](https://www.gamefile.news/p/ball-x-pit-x-interview)):
  - Kenny Sun: "it is very much a game about pretending that you're getting better by getting better stats, actually."
  - On skill: "a bit of a skill curve, but I do think it plateaus pretty quickly… Once you get it, there's not much you can do to improve your play."
  - "I kind of like the idea of having it start off as one thing and then slowly evolve into an idle game."
- **Community** [COMMUNITY] ([vaporlens](https://vaporlens.app/app/2062430/ball_x_pit.md)):
  - "difficulty spikes that rely on meta-progression rather than skill" (0.11).
  - "Slow and difficult start" (0.12).
  - "too easy or grindy after a few hours" (0.07).
  - "Discover overpowered combinations" via fusion is the top praise (0.46).
  - "powercreep" (0.06).
  - "Passives become useless late" (0.05).

#### 1.6 Hades (Mirror, Boons, Hammers, Keepsakes, Heat)
- **Mirror of Night (persistent)**. Full table [PAGE] ([Fextralife](https://hades.wiki.fextralife.com/Mirror+of+the+Night)). Key offensive and defensive maxima:

| Talent | Max | Darkness total | Keys to unlock batch |
|---|---|---|---|
| Shadow Presence / Fiery Presence | +50% backstab / +75% vs undamaged | 100 | free |
| Chthonic Vitality / Dark Regeneration | +3 HP per chamber / heal 60% of Darkness picked up | 70 / 90 | free |
| Death Defiance / Stubborn Defiance | 3 revives at 50% HP / 1 per chamber at 30% | 1,530 / 600 | free |
| Boiling Blood / Abyssal Blood | +20% vs Bloodstone-hit foes / −30% their speed & damage | ~40 / 300 | 5 |
| Thick Skin / High Confidence | +50 max HP / +25% damage at ≥80% HP | 635 / 750 | 10 |
| Privileged Status / Family Favorite | +40% vs 2+ curses / +2.5% damage per Olympian boon owned, per rank (2 ranks; page lists max "+5%", presumably per boon) | 550 / 200 | 20 |
| Olympian Favor / Dark Foresight | +40% Rare boon chance / +20% Gold Laurel chance | 2,000 / 1,500 | 20 |
| Gods' Pride / Gods' Legacy | +20% Epic chance / +10% Legendary/Duo chance | 2,000 / 2,500 | 30 |
| Fated Authority / Fated Persuasion | 8 / 4 reroll charges | 11,000 / 10,000 | 30 |

  - **[CALC]** The primary column costs about 18,600 Darkness and the alternate column about 16,565. Darkness costs grow steeply in late tiers, and key gates of 5/10/20/30 pace unlocks.
- **In-run stacking**. Official EA Patch 022 "The HIGH SPEED Update", 11 Jun 2019 [PAGE] ([Supergiant blog](https://www.supergiantgames.com/blog/hades-the-high-speed-update-patch-notes/)):
  - "Power Shot damage bonuses now additive instead of multiplicative".
  - "Damage Reduction effects such as Different League (Aphrodite) now additive instead of multiplicative".
  - "Re-balanced Attack, Special, and Cast damage bonuses for each Olympian".
- A fan guide [SNIPPET] ([gameplay.tips](https://gameplay.tips/guides/hades-guide-to-damage.html), page 404 when opened):
  - Ordinary +X% bonuses add together, for example +50% boon, +50% Boiling Blood and +50% Shadow Presence give +150%.
  - Crit multipliers are a separate bucket (Heart Rend).
  - A few bonuses are multiplicative (e.g. trap damage from Stygian Shards).
  - The same guide calls damage reduction multiplicative, which **conflicts** with the patch line above for at least Different League. The final behaviour may differ by effect.
- **Pom of Power** (in-run levelling) [PAGE] ([Fextralife](https://hades.wiki.fextralife.com/Pom+of+Power)):
  - Per-level gains vary by boon. Ares' Doom boons get "a moderate first boost, then fall off drastically" (diminishing).
  - Legendary, Duo, Hermes and Chaos boons cannot be pommed.
- **Daedalus Hammers**: about two per run [SNIPPET, guide].
- **Keepsakes**: deity keepsakes raise the rarity of that god's boons once per run [SNIPPET] ([GameSpot gallery, Hades II](https://gamespot.com/gallery/hades-2-keepsakes-unlock-guide/2900-5377/); this is Hades II, so treat it as structure only).
- **Heat (Pact of Punishment)** [PAGE] ([RPG Site](https://www.rpgsite.net/feature/10287-hades-pact-of-punishment-heat-modifiers-and-how-to-maximize-your-rewards)):

| Condition | Per rank | Max ranks | Heat |
|---|---|---|---|
| Hard Labor | Foes +20% damage | 5 | 1 each |
| Lasting Consequences | Healing −25% | 4 | 1 each |
| Convenience Fee | Obol prices +40% | 2 | 1 each |
| Jury Summons | +20% enemies | 3 | 1 each |
| Extreme Measures | A boss gets new techniques | 3 | 1, 2, 2 |
| Calisthenics Program | Enemies +15% HP | 2 | 1 each |
| Benefits Package | Armored foes +1 perk | 2 | 2, 3 |
| Middle Management | +1 elite per mini-boss | 2 | 2 |
| Underworld Customs | Lose 1 Boon leaving each region | 2 | 2 |
| Forced Overtime | Enemies 20% faster | 2 | 3 |
| Heightened Security | Traps/magma +400% | 1 | 1 |
| **Routine Inspection** | **Deactivates 3 Mirror of Night talents** (from the bottom) | 4 | 2 |
| Damage Control | Enemies +1 shield | 2 | 1 |
| Approval Process | −1 choice for boons/upgrades | 2 | 2, 3 |
| **Tight Deadline** | Region timer starts at 9:00, −2:00 per rank | 2 | 2, 3 |

  - **[CALC]** RPG Site's table sums to 61 Heat.
  - A search snippet cites 63 for the final game, and other sources suggest 64 in Hell Mode [SNIPPET] ([TheGamer](https://www.thegamer.com/hades-heat-pact-punishment-trivia/)). This is a version conflict and is unresolved.
  - Heat gates rewards *per weapon*: each new Heat level unlocks another Titan Blood/Diamond/Ambrosia bounty, so skipping Heat levels forfeits rewards [PAGE] (RPG Site).
- **God Mode**: 20% damage resistance at start, +2% per death, cap 80% [PAGE] ([Inverse, Kasavin interview, 2021/2024](https://inverse.com/gaming/hades-god-mode-interview)).
- **Break threshold**: no measured source. **[INFERENCE]**:
  - Hades front-loads Mirror effects that are mostly *conditional* (backstab, curses, ≥80% HP) or *defensive* (Death Defiance, HP). Additive boon stacking means late-run boon totals dilute the Mirror's share.
  - "Overpowered" is then answered by Heat axes that attack non-damage resources: fewer choices, lost boons, Mirror disabled, timer, healing.

#### 1.7 Dead Cells (scrolls, gear, Boss Cells)
- **In-run scrolls** [PAGE] ([Dead Cells wiki: Stats](https://deadcells.wiki.gg/wiki/Stats)):
  - **Damage**: each stat point raises items of that colour by +15%, compounding: "[Base DPS] × 1.15^(Stats − 1)". Stat 4 = 1.52×, stat 10 = 3.52×, stat 20 = 14.23×. DPS roughly doubles every +5 stats, with no cap.
  - Colorless and Legendary items scale with your highest stat. Dual-stat scrolls are more likely to offer your two lowest stats.
  - **Health**: max HP = 100 × f_B × f_T × f_S, where each f is a *diminishing quadratic* with a hard cap: Brutality 12.375 (after s > 34), Tactics 7.25 (s > 24), Survival 22 (s > 59).
- **Meta**: Health Flask I–IV, unlocked with 5/50/150/300 cells, gives 1→4 charges. Each charge restores 60% max HP. Charges are added; heal size is not [PAGE] ([Health Flask](https://deadcells.wiki.gg/wiki/Health_Flask)). Other meta is mostly unlocks (blueprints, mutations), not covered in detail here.
- **Boss Stem Cells (difficulty 0–5)** [PAGE] ([Boss Stem Cells](https://deadcells.wiki.gg/wiki/Boss_Stem_Cells)):
  - BC1: health fountains only at every other passage.
  - BC2: no fountains; cells ×2; forge cap up.
  - BC3: only 3 flask refills per run; **item levels +1**; scroll fragments appear (4 fragments = 1 scroll).
  - BC4: no flask refills in passages; **item levels +3**; cells ×3; enemies teleport and have longer detection.
  - BC5: Malaise.
  - You earn BC n by beating a qualifying boss with n−1 active. Using Aspects blocks earning the next BC.
- **Designer** [SNIPPET, French; translation by search tool] ([CNC interview, Sébastien Bénard](https://www.cnc.fr/jeu-video/actualites/sebastien-benard-dead-cells---la-plus-grosse-difficulte-etait-de-ne-pas-lasser-le-joueur_905050)): the "die but keep some progression" loop was the part of the game that "changed the most" during development.
- **Designer** [PAGE] ([Game Developer, 31 Aug 2018](https://gamedeveloper.com/business/tuning-i-dead-cells-i-to-appeal-to-players-both-fast-and-slow)): Bénard: "Is it meant to be a challenge? If it's not a challenge, you should succeed."
- **[INFERENCE]**:
  - Dead Cells' in-run damage is exponential per scroll. It stays bounded because scroll count per run is fixed by level layout, with extra scroll fragments only at BC3+.
  - Enemy and item tiers advance per biome together.
  - BC levels take away the *meta* healing (flasks/fountains) while raising item levels. Difficulty therefore claws back exactly the layer the meta gave.

#### 1.8 Brotato (multi-axis structure only)
- **No vertical meta**: community consensus is "Horizontal progress, not vertical. You don't get stronger, you simply unlock new characters and items" [COMMUNITY] ([Steam discussion](https://steamcommunity.com/app/1942280/discussions/0/3493130356494276052)).
- **Stat caps** [PAGE] ([Brotato wiki: Stats](https://brotato.wiki.spellsandguns.com/Stats)):
  - Dodge 60% (70% for Cryptid, 90% for Ghost).
  - Attack speed: "can't attack faster than 12 times per second".
  - Crit chance max 100%.
  - Life Steal max 10 HP/s.
  - Damage +1% per point.
  - Armor: "Each point of armor means it takes 6.66% more damage to kill you" (linear effective HP, i.e. hyperbolic damage reduction).
  - Harvesting +5% per activation.

#### 1.9 Risk of Rain 2 (multi-axis interplay; formula already collected)
- **No vertical meta**: Eclipse is per survivor, +1 level per successful run, max 8. "Eclipse has no associated challenges or unlocks" [PAGE] ([RoR2 wiki: Eclipse](https://riskofrain2.wiki.gg/wiki/Eclipse)).
- **Eclipse modifiers** (cumulative, Monsoon base), which deliberately target *non-HP* axes [PAGE]:
  - E1: start at 50% health.
  - E2: holdout radius −50% (area −75%).
  - E3: fall damage +100% and lethal.
  - E4: enemy speed +40%.
  - E5: healing −50%.
  - E6: enemy gold −20%.
  - E7: enemy cooldowns −50%.
  - E8: permanent damage curse (stacks = 40 × dmg/maxHP; resets per stage).

#### 1.10 Monster Train (Covenant)
- **Layers** [PAGE] ([store](https://store.steampowered.com/app/1102190/Monster_Train/)):
  - "25 covenant (difficulty) levels".
  - "Upgrade any card twice".
  - Champion upgrades.
  - Artifacts.
- Expert Challenges lock Covenant at 25 [SNIPPET] ([Monster Train wiki](https://monster-train.fandom.com/wiki/Expert_Challenges?oldid=9905)).
- Per-rank effects were not retrievable: the fandom wiki returned HTTP 402.

### Inferences
- Break thresholds by layer combination, where community or designer evidence exists:
  - **Nodebuster**: a meta conversion node (HP → armor/damage). "Early slow → quickly overpowered" [COMMUNITY].
  - **Halls of Torment**: in-run, when 2 dominant abilities are acquired [COMMUNITY].
  - **Ball x Pit**: meta stat buildings plus fusion combos. Skill plateaus early (designer).
  - **DRG:S**: in-run overclocks (Unstable at weapon level 18) and stacking artifacts. The community reports scaling outpacing players more than trivialisation.
  - **Dead Cells**: in-run scroll exponent, bounded by a fixed scroll supply and per-biome item level.
- The persistent layer in successful games is usually bounded at about **+20–50% conditional damage** plus survivability. DRG:S meta damage maxes at +24%; Hades Mirror damage at +50% backstab or +75% vs undamaged, +20% Bloodstone, +40% curses, +25% high HP, all conditional. The in-run layer supplies **×3 to ×14** (Dead Cells stat 10–20 = 3.5×–14×; DRG:S Unstable OC +175%; artifact caps +250%).

### Gaps
- No published per-Hazard multipliers for DRG:S (the wiki pages are stubs) and no official Agony formula for Halls of Torment. Only patch-note fragments exist.
- No Hades boon base magnitudes per rarity, and no Pom increment table. The fandom wiki was blocked (HTTP 402).
- Ball x Pit Fast-tier multipliers conflict across fan guides.
- Monster Train per-Covenant effects were not retrieved.
- No measured "time to overpowered" (round/minute) exists for any game. All break points come from guides and review themes.

---

## Q2. What fraction of end-of-run power comes from meta progression versus in-run choices?

### Takeaway
No game publishes this split, so everything below is a careful estimate from documented magnitudes. The games fall into three groups:
- **~0% meta damage, by design** (horizontal unlocks only): Brotato, RoR2, Monster Train.
- **Small meta (roughly 5–25% of end-of-run damage, more of survivability)**: Hades, Dead Cells, DRG:S, Halls of Torment.
- **Meta-dominant (most of the power)**: Nodebuster and Ball x Pit. Nodebuster has no in-run draft. Ball x Pit's designer says it is "about… getting better stats".

The meta-dominant group is exactly where players report "slow start → trivial" curves.

### Cited Findings
- Brotato: "Horizontal progress, not vertical" [COMMUNITY] ([Steam](https://steamcommunity.com/app/1942280/discussions/0/3493130356494276052)). RoR2 Eclipse has "no associated challenges or unlocks" and only raises difficulty [PAGE] ([RoR2 wiki](https://riskofrain2.wiki.gg/wiki/Eclipse)).
- DRG:S:
  - Meta damage caps at +24% (Heavy Bullets), crit chance at +12% and fire rate at about +12% [PAGE] ([Meta Upgrades](https://deeprockgalactic.wiki.gg/wiki/Survivor:Meta_Upgrades)).
  - In-run: weapon damage cards give up to +50% each and stack additively; overclocks give up to +175% [PAGE] ([Mid-dive](https://deeprockgalactic.wiki.gg/wiki/Survivor:Mid-dive_Upgrades), [Overclocks](https://deeprockgalactic.wiki.gg/wiki/Survivor:Overclocks)).
- Hades: Mirror damage talents are additive with boons, e.g. "+50% boon + 50% Boiling Blood + 50% Shadow Presence = +150%" [SNIPPET] ([gameplay.tips](https://gameplay.tips/guides/hades-guide-to-damage.html)). Bonuses were changed to additive in EA patch 022 [PAGE] ([Supergiant](https://www.supergiantgames.com/blog/hades-the-high-speed-update-patch-notes/)).
- Dead Cells: in-run scroll damage is 1.15^(n−1), giving 3.52× at stat 10 and 14.23× at stat 20 [PAGE] ([Stats](https://deadcells.wiki.gg/wiki/Stats)). The meta flask gives 4 charges × 60% HP heal [PAGE] ([Health Flask](https://deadcells.wiki.gg/wiki/Health_Flask)).
- Ball x Pit: "it is very much a game about pretending that you're getting better by getting better stats, actually" (Kenny Sun) [PAGE] ([Game File](https://www.gamefile.news/p/ball-x-pit-x-interview)).
- Nodebuster: tree damage tiers from +1 to +100, HP tiers from +4 to +100,000 [FAN] ([Mejoress](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/)).

### Inferences
- **[CALC, illustrative]** DRG:S, assuming meta Heavy Bullets sits in the same additive damage bucket as mid-dive cards (the wiki does not state the bucket):
  - Take an end-of-dive weapon with +300% from cards (e.g. six legendary/epic cards) and +24% meta. Meta's share of the bonus is 24/324 ≈ **7%**, and total damage is ×4.24 vs ×4.0 without meta, a **+6%** relative gain.
  - An Unstable overclock multiplying on top (e.g. +175%) shrinks meta's share further, to about 2–3%.
  - If meta is instead a separate multiplier, it is ×1.24, about 15–20% of log-power.
  - Either way, it is a minor share.
- **[CALC, illustrative]** Hades, max Mirror: Shadow Presence +50% (backstab only) + Boiling Blood +20% (Bloodstone-hit only) + Privileged Status +40% (2+ curses only). Against a mid-run boon total of e.g. +150–300% attack bonus:
  - When *all* conditions hold, Mirror is about 110/(100+300+110) ≈ **22%** of the damage multiplier.
  - When none hold, it is 0%.
  - Its unconditional contribution is defensive: +50 HP, 3 revives, healing.
  - This is an estimate. Boon base values are not verified here.
- **[CALC, illustrative]** Dead Cells: if a typical late run has about 15–20 points in the main stat, in-run damage is about 7×–14× base (1.15^14 = 7.1; 1.15^19 = 14.2). Meta contributes no damage multiplier, only healing charges and item variety. The in-run share of *damage* is about 100%, and meta's share of *survivability* is large (4 × 60% HP heals).
- **[INFERENCE]** For ERIGONE's five levers, the evidence-based pattern is:
  - Keep the persistent tree plus the start loadout at about **≤1.2–1.5× of end-of-run DPS** (DRG:S ×1.24; Hades conditional ×1.1–1.3).
  - Let in-run levers (tile cards, resonance, boss rewards) supply the **×3–×10+**.
  - Push meta value into *survivability/economy/variety* rather than raw damage.
  - The meta-dominant designs (Nodebuster, Ball x Pit) are the ones whose reviews complain about "slow start → overpowered → idle".

### Gaps
- No telemetry or designer-published split exists for any game. Every share above is my calculation from wiki magnitudes, with assumed in-run totals.
- Halls of Torment blessing totals (all 25 at max) are not documented. Only fan snippets for 3–4 blessings exist.

---

## Q3. Which layers multiply each other, and how do designers stop the multiplication from exploding?

### Takeaway
Six recurring controls appear across the games:
1. **Additive buckets within a layer**: Hades made bonuses additive in 2019; DRG:S level-ups are additive.
2. **Few, named multiplicative sources with built-in costs**: DRG:S Unstable overclocks with −40% lifetime or penalties to other weapons; Brotato armor as effective HP.
3. **Hard caps and stack caps**: Brotato dodge 60%, 12 attacks/s, crit 100%, lifesteal 10/s; DRG:S artifacts 100–500 stacks; Hades about 2 hammers per run; Dead Cells HP caps per stat.
4. **Diminishing returns**: Dead Cells health quadratic; Hades Pom increments; RoR2 hyperbolic items.
5. **Supply limits instead of value caps**: Halls of Torment's 1 item extracted per run; Dead Cells' fixed scroll supply; DRG:S's 1 artifact pod per stage.
6. **Difficulty axes that attack a *layer* rather than HP**:
   - Hades Routine Inspection disables Mirror talents, Approval Process removes choices, Underworld Customs takes boons.
   - Dead Cells BC removes flasks.
   - RoR2 Eclipse cuts healing and gold and shrinks the zone.
   - Halls of Torment Agony scales by performance/time.
   - Keep on Mining! couples rock HP to each card.

### Cited Findings
- Additive by design: "Power Shot damage bonuses now additive instead of multiplicative"; "Damage Reduction effects such as Different League (Aphrodite) now additive instead of multiplicative" — Hades EA patch 022, 11 Jun 2019 [PAGE] ([Supergiant](https://www.supergiantgames.com/blog/hades-the-high-speed-update-patch-notes/)).
- Additive level-ups and mixed overclocks: "two 50% bonuses give a 100% increase over the base value, not 225%"; overclocks "mix multipliers with additive values" — DRG:S [PAGE] ([Mid-dive Upgrades](https://deeprockgalactic.wiki.gg/wiki/Survivor:Mid-dive_Upgrades)).
- Unstable overclocks carry costs: +175% damage with −40% lifetime; The Favourite +75% damage but −20% potency and reload on all *other* weapons [PAGE] ([Overclocks](https://deeprockgalactic.wiki.gg/wiki/Survivor:Overclocks)).
- Stack caps on scaling artifacts: Pay2Win (100 rerolls), Gold-Tipped Bullets (250), Mortini (200), Nitragenic Powder (500) [PAGE] ([Artifacts](https://deeprockgalactic.wiki.gg/wiki/Survivor:Artifacts)).
- Brotato caps: dodge, attack speed, crit, lifesteal, and armor as linear effective HP [PAGE] ([Stats](https://brotato.wiki.spellsandguns.com/Stats)).
- Dead Cells: compounding damage (1.15^n, uncapped) but **capped, diminishing** health per stat (12.375 / 7.25 / 22). Dual scrolls bias toward the lowest stats, which spreads investment [PAGE] ([Stats](https://deadcells.wiki.gg/wiki/Stats)).
- Dead Cells BC3/BC4: item levels +1/+3 together with flask removal [PAGE] ([Boss Stem Cells](https://deadcells.wiki.gg/wiki/Boss_Stem_Cells)).
- Hades Pom: "moderate first boost, then fall off drastically" (Ares); Legendary/Duo cannot be leveled [PAGE] ([Pom of Power](https://hades.wiki.fextralife.com/Pom+of+Power)).
- Hades Heat attacks layers: Routine Inspection "Deactivates 3 Mirror of Night talents" per rank (4 ranks); Approval Process −1 choice; Underworld Customs lose 1 boon per region; Tight Deadline timer 9:00 −2:00 per rank [PAGE] ([RPG Site](https://www.rpgsite.net/feature/10287-hades-pact-of-punishment-heat-modifiers-and-how-to-maximize-your-rewards)).
- Halls of Torment Agony moved from kill-based to time-based generation, and was normalised "so that Agony 5 difficulty is similar on each stage". A score exploit (waiting to kill at high Agony) was patched in 2026 [SNIPPET] ([patchbot](https://patchbot.io/games/halls-of-torment/articles/1854-hot-experimental-update-2026-10-26); [SteamDB](https://steamdb.info/patchnotes/12570578)).
- Halls of Torment: one item per run extracted to the meta stash [FAN] ([The Nerd Stash](https://thenerdstash.com/how-to-get-items-in-halls-of-torment)).
- RoR2 Eclipse hits healing (−50%), gold (−20%), holdout area (−75%) and enemy cooldowns (−50%) [PAGE] ([Eclipse](https://riskofrain2.wiki.gg/wiki/Eclipse)).
- Keep on Mining!: "Choosing a card increases the talent level, but also increases rock HP" [PAGE] ([store](https://store.steampowered.com/app/3769130/Keep_on_Mining/)).

### Inferences
- **Which layers multiply in practice** [INFERENCE from the above]:
  - Damage% × attack rate × crit × multi-hit/area × conditional bonuses (backstab, status) is the universal multiplicative chain.
  - Designers make *within-category* stacking additive and allow only *cross-category* multiplication.
  - DRG:S: cards additive; OC and artifact categories multiply.
  - Hades: boon %, Mirror % and hammer % additive; crit separate.
- **Explosion is controlled less by caps on the damage bucket and more by caps on *rate-like* stats and on *supply*.** Brotato caps attack speed and dodge but not damage. Dead Cells caps HP but not damage, and controls damage through a fixed scroll supply plus per-biome enemy/item level.
- **Cross-stat conversion nodes are the usual break trigger** (Nodebuster Blood Armor/Bloodblade; DRG:S Pickled Nitra and Gold-Tipped Bullets convert economy into damage). The successful games put explicit stack caps on them (DRG:S) or accept the break as the designed late-game "power fantasy" (Nodebuster, which then ends soon).
- **Mapping to ERIGONE** [INFERENCE]. Treat each lever as one named bucket:
  - Persistent tree, start loadout, tile cards and boss rewards each as an *additive-within, multiplicative-across* bucket.
  - Resonance as a capped multiplier (it is already ×3 capped per the existing project research).
  - Give any economy→damage conversion (e.g. gold- or harvest-scaling rewards) an explicit stack cap, as DRG:S does.

### Gaps
- Exact bucket assignment for DRG:S meta upgrades (same bucket as mid-dive cards or separate) is not documented.
- No source documents Halls of Torment's damage formula, i.e. how blessings, traits and items combine.

---

## Q4. Cursor incrementals (Nodebuster, Keep on Mining!): how do run length, upgrade tree and timer interact, and when does a run "break"?

### Takeaway
Both are short-total-length games (Nodebuster about 3–6 h to finish everything) where the *run* is a measuring stick for tree progress:
- **Nodebuster**: an attrition timer. Enemy HP and damage rise with time in the run, and the run ends at HP 0, on boss kill, or manually. Beating the boss unlocks the next prestige (tougher, richer).
- **Keep on Mining!**: no run timer is documented. Pressure comes from coupled scaling, with rock HP rising per talent card.

Both "break" in the late game. Nodebuster's tree contains orders-of-magnitude tiers and an HP→armor/damage conversion, after which you "plow through prestiges easily". Reviews describe a slow start, then "quickly become overpowered", then semi-idle/AFK. Players forgive this because the game *ends* soon after the break.

### Cited Findings
- Nodebuster run rules:
  - Runs end at HP 0, on boss kill, or manually.
  - "Enemy health and damage increase over time".
  - Early target is to survive "approximately 60 seconds".
  - Prestige = "tougher enemies" + higher rewards. Farm the current prestige before moving up and step back after a boss failure.
  - Source: [FAN] ([Mejoress](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/))
- Nodebuster break: after Blood Armor "the game speeds up drastically", you "plow through prestiges easily", and crit can reach 100% [FAN] (same).
- Nodebuster reviews [COMMUNITY] ([vaporlens](https://vaporlens.app/app/3107330/nodebuster.md)):
  - The difficulty curve is "inconsistent": early progress is slow and grindy, then players "quickly become overpowered, making challenges trivial" (0.58).
  - Late game becomes an "unsatisfying AFK grind" (0.58).
  - Play shifts to "semi-idle or even fully idle" in mid-to-late stages (0.13).
  - Completion takes "3-5 hours" / "3-6 hours".
  - The top praise is "ideal short length and excellent pacing that ensures it never overstays its welcome" (weight 1).
  - "trivial maxing of stats and limited build variety" (0.09).
- Keep on Mining! [PAGE] ([store](https://store.steampowered.com/app/3769130/Keep_on_Mining/)):
  - Talent cards are drafted 3, pick 1, and each raises rock HP.
  - The skill tree is bought with bars, plus pickaxes and an idle mine.
  - Reviews [COMMUNITY] ([vaporlens](https://vaporlens.app/app/3769130/keep_on_mining.md)): "too many useless or imbalanced choices" in cards; "No Challenge"; "Short, Repetitive, Grindy" (0.52); some say progression was "too fast".

### Inferences
- **[INFERENCE]** In Nodebuster, power is all meta, so a single run cannot break. The *game* breaks at a tree node (a conversion stat). After that, the prestige ladder is cleared in quick succession, and the designer ends the game rather than adding more ladder.
- For ERIGONE, which has real in-run levers *and* a persistent tree across a 50-round run, the Nodebuster lesson applies at the meta level:
  - Avoid tree nodes that convert one big axis into another without a cap.
  - Make each difficulty step (like prestige) also require *in-run* build quality, not only tree depth.
- **[INFERENCE]** Keep on Mining!'s "card raises rock HP" is the simplest available tool against card-layer runaway. It does not stop tree, pickaxe or idle-mine growth, which are not coupled. Reviews call the game unchallenging, which suggests coupling only one layer is insufficient.

### Gaps
- No timer length, cost curve or prestige multiplier is published for Nodebuster. The run "timer" is attrition (enemy damage grows with time), not a documented countdown.
- Keep on Mining! has no wiki. Rock-HP increase per card, any run timer and the tree costs are undocumented.

---

## Q5. How is meta progression budgeted so it does not trivialize runs? Designer statements

### Takeaway
Six budgeting patterns appear:
1. **Offset meta with an opt-in ladder whose rungs remove meta**: Hades Routine Inspection disables Mirror talents and Heat rewards are paid per level; Dead Cells BC removes flasks and fountains.
2. **Keep meta conditional or defensive**: Hades Mirror.
3. **Gate the last meta ranks behind a scarce currency from harder modes**: DRG:S Morkite Reactor Cores, June 2024.
4. **Rate-limit meta acquisition per run**: Halls of Torment's one item per run.
5. **No vertical meta at all**: Brotato, RoR2, Monster Train. Ascension-style ladders are the long-term goal.
6. **Accept meta dominance as the genre's fantasy**: Ball x Pit, Nodebuster. Players then complain about meta-gated spikes and late triviality.

Designer quotes support 1, 3 and 6.

### Cited Findings
- **Hades / Supergiant**:
  - Greg Kasavin on God Mode: "If you could just blow through it, what's interesting about the game goes away"; "What if we just make you a little bit tougher?"; "the way to approach difficulty settings may need to be proprietary to the game." 20% start, +2% per death, 80% cap [PAGE] ([Inverse, 11 Aug 2021, updated 20 Feb 2024](https://inverse.com/gaming/hades-god-mode-interview)).
  - The Pact was inspired by Slay the Spire's Ascension and "allows players to fine-tune the difficulty level" [SNIPPET] (Kasavin interviews, e.g. [Tom's Guide](https://www.tomsguide.com/features/hades-exclusive-interview-supergiant)).
  - Heat rewards are per weapon per Heat level [PAGE] ([RPG Site](https://www.rpgsite.net/feature/10287-hades-pact-of-punishment-heat-modifiers-and-how-to-maximize-your-rewards)).
  - Routine Inspection disables Mirror talents [PAGE] (same).
- **Supergiant balance practice**: switching multiplicative bonuses to additive plus "Re-balanced Attack, Special, and Cast damage bonuses for each Olympian"; "As always, we'll be monitoring feedback and making follow-up changes". Patch 024 rolled back a change that "introduced new issues" [PAGE] ([Supergiant patch notes, June 2019](https://www.supergiantgames.com/blog/hades-the-high-speed-update-patch-notes/)).
- **DRG:S / Funday**:
  - Morkite Reactor Cores "unlock new meta upgrades and the last stages of older ones"; previously-maxed players "can no longer buy all meta upgrades until they obtain Morkite Reactor Cores".
  - "This is part of the early access process, and we hope that you'll see it as a challenge instead of a loss."
  - Source: [PAGE] ([PCGamesN, 25 Jun 2024](https://pcgamesn.com/deep-rock-galactic-survivor/masteries-update))
- **Dead Cells / Motion Twin**:
  - BC1–BC5 remove fountains and flask refills (the meta-earned healing) while raising item levels and forge caps; using Aspects blocks BC progression [PAGE] ([Boss Stem Cells](https://deadcells.wiki.gg/wiki/Boss_Stem_Cells)).
  - Bénard: "If it's not a challenge, you should succeed" [PAGE] ([Game Developer, 2018](https://gamedeveloper.com/business/tuning-i-dead-cells-i-to-appeal-to-players-both-fast-and-slow)).
- **Ball x Pit / Kenny Sun**: "a game about pretending that you're getting better by getting better stats"; skill "plateaus pretty quickly"; "slowly evolve into an idle game"; "Vampire Survivors is all about not playing the game" [PAGE] ([Game File, 6 Nov 2025](https://www.gamefile.news/p/ball-x-pit-x-interview)).
- **Halls of Torment / Chasing Carrots** (patch-note fragments) [SNIPPET] ([patchbot 2026-10-26](https://patchbot.io/games/halls-of-torment/articles/1854-hot-experimental-update-2026-10-26)):
  - Agony 5 was normalised to be similar on each stage.
  - Damage scaling "stronger on lower stages" at 2.5–10% per Agony level.
  - Kill-mode scoring was changed because waiting at high Agony was exploitable.
- **RoR2**: Eclipse raises difficulty per survivor per win, with "no associated challenges or unlocks" [PAGE] ([Eclipse](https://riskofrain2.wiki.gg/wiki/Eclipse)).

### Inferences
- **[INFERENCE]** The cleanest analogue for ERIGONE's persistent tree is Hades' Mirror + Routine Inspection pairing. Each step of a higher difficulty ladder could *switch off* a slice of the persistent tree (from the newest/strongest nodes down), so the ladder re-exposes the in-run levers.
- **[INFERENCE]** Dead Cells shows that when the meta gives *healing/safety*, difficulty should remove *healing/safety* rather than add enemy HP. Otherwise meta players still trivialise, and new players hit an HP wall. For ERIGONE, a meta lever that relaxes the quota (start gold, economy) would be offset by quota tightness, not by plant HP.
- **[INFERENCE]** DRG:S shows that late meta ranks paid in a currency that only harder modes drop let the meta cap rise without trivialising the base difficulty.

### Gaps
- I found no developer statement giving a numeric power budget (e.g. "meta should be X% of power") for any of these games.
- I found no Brotato, RoR2 or Monster Train designer quote on vertical meta. Their "no vertical meta" status rests on community and wiki descriptions.
- The Kasavin GDC podcast and the Game Developer pieces on Hades EA were not opened.

---

## Q6. What do players praise and complain about regarding these power layers?

### Takeaway
The same three complaints recur:
1. **"Slow start, then trivial"** when meta dominates: Nodebuster, Ball x Pit.
2. **"Two dominant abilities trivialise everything"** when one in-run pick out-scales the rest: Halls of Torment.
3. **"Meta is grindy with little payoff" plus difficulty spikes** when meta is small and enemy scaling is steep: DRG:S at Hazard 3–4.

Praise centres on the *power fantasy* of an overpowered build and on short runs. Players reward breaking the game when they *earn* it through in-run combos (Ball x Pit fusion, Halls of Torment builds) and when the game ends soon after (Nodebuster's "never overstays its welcome").

### Cited Findings
All entries below are [COMMUNITY], from vaporlens weighted Steam-review themes. Weights are mention frequency, not percentages.

- **Nodebuster** ([vaporlens](https://vaporlens.app/app/3107330/nodebuster.md)):
  - Praise: "ideal short length and excellent pacing" (1.0); "deeply satisfying progression system" (0.49).
  - Complaints: "inconsistent" curve, early slow and grindy, then "quickly become overpowered" (0.58); "unsatisfying AFK grind" (0.58); short/repetitive (0.55); "trivial maxing of stats and limited build variety" (0.09).
- **Keep on Mining!** ([vaporlens](https://vaporlens.app/app/3769130/keep_on_mining.md)):
  - Praise: "meaningful progression" (0.15); "numbers go up" (0.19).
  - Complaints: "Short, Repetitive, Grindy" (0.52); cards "too many useless or imbalanced choices" (0.11); "No Challenge" (0.01).
- **DRG:S** ([vaporlens](https://vaporlens.app/app/2321470/deep_rock_galactic_survivor.md)):
  - Praise: progression "feels rewarding and motivating" (0.12).
  - Complaints: grind (0.37); "meta-progression is slow and grindy with little payoff" (0.19); "harsh difficulty spikes, particularly around Hazard 3-4" (0.30); scaling "outpaces the player" (0.03); weak weapons (0.14).
- **Halls of Torment** ([vaporlens](https://vaporlens.app/app/2218750/halls_of_torment.md)):
  - Praise: "power fantasy of building an overpowered character" (0.11); "rich meta-progression" (0.06); build variety (0.16).
  - Complaints: "two abilities trivialize all content" (0.16); "30-minute runs feel too long" (0.16); monotony (0.22); "meta progression requires a heavy volume of runs" (0.01).
- **Ball x Pit** ([vaporlens](https://vaporlens.app/app/2062430/ball_x_pit.md)):
  - Praise: fusion and "overpowered combinations" (0.46); short runs (0.34); NG+ "increased difficulty and scaling" (0.14).
  - Complaints: "difficulty spikes that rely on meta-progression rather than skill" (0.11); "Slow and difficult start" (0.12); "too easy or grindy after a few hours" (0.07); "powercreep" (0.06); "Passives become useless late" (0.05).
- **Brotato** [COMMUNITY] ([Steam](https://steamcommunity.com/app/1942280/discussions/0/3493130356494276052)): players describe its unlocks as "side-grades", which is the horizontal meta model.

### Inferences
- **[INFERENCE]** Complaint (1) appears exactly where meta supplies most power (Nodebuster, Ball x Pit). Complaint (3) appears where meta is small but the difficulty ladder is steep (DRG:S). The middle ground that avoids both is the Hades/Dead Cells model: a small, conditional/defensive meta plus an opt-in ladder that removes meta.
- **[INFERENCE]** "Dominant pick trivialises all content" (Halls of Torment) is the in-run version of the break. The counter used elsewhere is additive buckets plus cost-carrying multipliers (DRG:S Unstable OCs with penalties) and capped conversion artifacts.
- **[INFERENCE]** Players accept a late "god mode" break if (a) it came from in-run choices, (b) it is visible as a power fantasy, and (c) the run or game ends soon after. Run length is a balance lever: Halls of Torment's 30-min runs are criticised as too long *after* dominance, and Nodebuster's short total length is praised.

### Gaps
- vaporlens is a third-party aggregator with undisclosed methodology. Its weights are relative mention frequencies, and its theme wording is paraphrased from reviews. No raw Steam review sample was read directly.
- No Hades, Dead Cells, RoR2 or Monster Train review-theme data was collected; their community sentiment on meta is not covered here.
