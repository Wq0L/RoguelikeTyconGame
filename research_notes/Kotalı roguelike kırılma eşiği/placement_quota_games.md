# Placement / board / city-builder roguelites with a score target or quota: demand curves, power axes, adjacency design and break thresholds

Research date: 2026-12-04. Games: Against the Storm (ATS), Islanders (and Islanders: New Shores), Dorfromantik, Loop Hero, Thronefall, Super Fantasy Kingdom (SFK), BALL x PIT. Bad North passes the success bar but has no score target, so it is mentioned only in section 1.

Confidence and source tags on each line:
- **[VP]** verified page: I fetched the page and read the text.
- **[SS]** search snippet or search summary only. The page itself was not fetched, usually because the site refused automated access.
- **[FAN]** fan guide or fan wiki.
- **[COM]** community anecdote (Steam forum or Reddit).
- **[AGG]** review-mining aggregator (Vaporlens). Its theme weights are only comparable within one game.
- **[CALC]** my own arithmetic or classification from the cited numbers.

Fetch problems: the official Hooded Horse ATS wiki (HTTP 403), the ATS and Dorfromantik Fandom wikis (HTTP 402), loophero.wiki.gg (HTTP 401) and Steam community guides (HTTP 429) all refused automated fetches. Many ATS and Loop Hero numbers therefore come from search snippets of those pages. Steam store pages show **English review counts only**, so all-language totals are higher.

Loop Hero tile basics (Rock, Mountain and Peak percentages; River doubling; Meadow/Blooming Meadow; Goblin Camp at 10 rocks; Village every 10 forests) are already in `research_notes/Roguelike güç ve zorluk eğrisi/synergy_breaking_design.md`. Luck be a Landlord's rent schedule is already in `score_target_curves.md` in the same folder. Neither is repeated here.

---

## 1. Which games pass the success bar (at least ~10,000 sales and "Very Positive" or better on Steam)?

### Takeaway
All seven core games pass the bar by a wide margin. Five have published sales of 1 million or more: ATS (2M), BALL x PIT (2M), Loop Hero (1M on PC), Islanders (1M) and Thronefall (1M). Dorfromantik, Super Fantasy Kingdom, Islanders: New Shores and Bad North pass through review counts and Boxleiter estimates. Peglin and Dicey Dungeons were not checked: they are not placement or adjacency games, so they are out of scope.

### Cited Findings
| Game (release) | Steam rating, English reviews, as of 2026-12-04 | Published sales | Sources |
|---|---|---|---|
| Against the Storm (1.0: 8 Dec 2023; EA from 2022) | Overwhelmingly Positive, 95% of 19,476. Recent: Very Positive, 92% of 368 | 500k (Jun 2023), 1M on Steam (Mar 2024), **2M on all platforms (12 Aug 2026)**. That release cited "94% Very Positive, 32,000+ reviews" across all languages | [Steam store](https://store.steampowered.com/app/1336490/Against_the_Storm/) [VP]; [Game Developer press release](https://www.gamedeveloper.com/press-release/critically-acclaimed-city-builder-against-the-storm-hits-2-million-copies-sold) [SS]; [Worthplaying 2M](https://worthplaying.com/article/2026/8/12/news/150690-against-the-storm-surpasses-2-million-copies-sold-across-all-platforms/) [SS]; [PC Gamer 1M](https://www.pcgamer.com/games/city-builder/one-of-our-favorite-city-builders-has-sold-over-a-million-copies-on-steam-and-theres-an-expansion-on-the-way) [SS] |
| Islanders (4 Apr 2019) | Overwhelmingly Positive, 95% of 10,233 | "over 1 million copies" on all platforms (Coatsink, May 2022) | [Steam store](https://store.steampowered.com/app/1046030/ISLANDERS/) [VP]; [Coatsink "The future of Islanders"](https://coatsink.com/?p=15312) [SS] |
| Islanders: New Shores (10 Jul 2025; dev The Station, pub. Coatsink/Thunderful) | Overwhelmingly Positive, 96% of 1,279 | none found. Boxleiter **38k–77k** [CALC: 1,279 × 30–60] | [Steam store](https://store.steampowered.com/app/2368930/ISLANDERS_New_Shores/) [VP] |
| Dorfromantik (1.0: 28 Apr 2022; EA from 25 Mar 2021) | Overwhelmingly Positive, 96% of 15,870 | no official figure found. Third-party estimates range from 1.31M to ~2M | [Steam store](https://store.steampowered.com/app/1455840/Dorfromantik/) [VP]; [gamerevenuedata estimate](https://gamerevenuedata.pages.dev/games/dorfromantik/) [SS/AGG]. Boxleiter on English reviews alone: **476k–952k** [CALC] |
| Loop Hero (4 Mar 2021) | Very Positive, 91% of 16,158 | 500k in the first week (Mar 2021); 1M on Steam / PC (Dec 2021) | [Steam store](https://store.steampowered.com/app/1282730/Loop_Hero/) [VP]; [GameSpot](https://gamespot.com/articles/loop-hero-sells-half-a-million-copies-in-first-week-more-content-coming/1100-6488798/) [SS]; [TechRaptor 1M](https://techraptor.net/gaming/news/loop-hero-sales-hits-1-million-copies-on-steam) [SS] |
| Thronefall (1.0: 11 Oct 2024; EA from 2 Aug 2023; Grizzly Games, the Islanders team) | Overwhelmingly Positive, 95% of 11,270 | "over one million copies" | [Steam store](https://store.steampowered.com/app/2239150/Thronefall/) [VP]; [gamesmarket.global](https://www.gamesmarket.global/indie-hit-thronefall-sells-over-one-million-copies-588b03986d04328e71544cbcb1d1b454/) [SS] |
| Super Fantasy Kingdom (Early Access, 24 Oct 2025; pub. Hooded Horse) | Very Positive, 87% of 3,217 | none official. Peak of almost 13,000 concurrent players at EA launch; one third-party estimate is ~264k copies. Boxleiter **97k–193k** [CALC] | [Steam store](https://store.steampowered.com/app/2289750/Super_Fantasy_Kingdom/) [VP]; [gamesmarket.global CCU](https://www.gamesmarket.global/super-fantasy-kingdom-reached-nearly-13-000-concurrent-players-on-steam/) [SS]; [gamerevenuedata](https://gamerevenuedata.pages.dev/games/super-fantasy-kingdom) [SS/AGG] |
| BALL x PIT (15 Oct 2025) | Overwhelmingly Positive, 95% of 16,231 | 300k in 5 days; 1M (2 Dec 2025); **2M (Aug 2026)** | [Steam store](https://store.steampowered.com/app/2062430/BALL_x_PIT/) [VP]; [Gematsu 1M](https://www.gematsu.com/2025/12/ball-x-pit-sales-top-one-million-three-free-content-updates-set-for-2026) [SS]; [VGChartz 2M](https://www.vgchartz.com/article/468682/ball-x-pit-sales-top-2-million-units-free-update-out-now/) [SS] |
| Bad North (16 Nov 2018) | Very Positive, 94% of 5,772 | Boxleiter 173k–346k [CALC]. No score quota, so not analysed further | [Steam store](https://store.steampowered.com/app/688420/Bad_North_Jotunn_Edition/) [VP] |

### Inferences
- The Boxleiter numbers for Dorfromantik, Thronefall and the others are lower bounds. They use English reviews only, while the ATS press release counted 32k+ reviews in all languages against the store's 19.5k English.

### Gaps
- Peglin and Dicey Dungeons were not verified: they are not placement or adjacency games. Station to Station, Isle of Arrows, Rogue Tower and The Last Spell were found (their Steam app IDs) but not researched.
- No official Dorfromantik or Super Fantasy Kingdom sales figure was found.

---

## 2. Demand curve: target, quota, impatience or enemy scaling per stage

### Takeaway
None of these games uses a pure exponential score quota like Balatro. Each ties demand to **time**, to the **player's own growth**, or to **opt-in multipliers**:
- **ATS:** a *fixed* reputation target per difficulty, raced against a *linear* impatience clock. The escalating part is Hostility, which rises with years and with the player's own expansion.
- **Islanders:** rising point thresholds per building pack and island.
- **Dorfromantik:** each quest target equals the player's **largest open group + a base amount**. Demand automatically tracks the size of your biggest cluster.
- **Loop Hero:** linear per-loop enemy scaling, and a boss summoned by a meter that **only tile placement fills**.
- **Thronefall:** a fixed campaign, with demand raised by opt-in mutators whose score multipliers **multiply** together.

### Cited Findings
**Against the Storm** (version-dependent; the wiki snippets refer to 1.9–1.10. The Over-Haulers update came in Aug 2026)
- Reputation needed to win: **12 at Settler, 14 at Pioneer to Viceroy, 18 from Prestige 1**. Prestige 1 is "+4 reputation (18 total)" — [Official wiki, Reputation/Difficulty](https://wiki.hoodedhorse.com/Against_the_Storm/Reputation) [SS]; [Fandom Difficulty](https://against-the-storm.fandom.com/wiki/Difficulty) [SS]
- Queen's Impatience: base speed **0.255 points per minute**. Reaching **14 points** loses the game (or triggers a Last Stand). Each reputation point removes **1 impatience point** (0.5 from Prestige 14). Leaving or dying villagers and attacking traders add impatience — [Official wiki, Queen's Impatience](https://wiki.hoodedhorse.com/Against_the_Storm/Queen%27s_Impatience) [SS]; [walk-through.games guide](https://walk-through.games/against-the-storm-guide-how-reputation-impatience-and-hostility-work/) [FAN, fetched]
- [CALC] From an empty bar, 14 / 0.255 ≈ **55 minutes** of game time with no reputation gains. (Starting impatience was not confirmed, so treat this as an upper bound.) The clock is linear, and the target does not rise during a run.
- Reputation sources: Queen's orders give 1 point each; species Resolve above a threshold trickles reputation (faster with more villagers); glade events (dangerous and forbidden glades pay more); returning abandoned caches — [walk-through.games](https://walk-through.games/against-the-storm-guide-how-reputation-impatience-and-hostility-work/) [FAN]. Designer: reputation comes from "Queen's Orders, Resolve, and Exploration", and exploration was added so the player is never stuck — [Game Developer, Ogłoziński](https://www.gamedeveloper.com/business/how-against-the-storm-managed-to-mix-city-building-and-roguelite-play) [VP]
- The escalating side is **Hostility**. It rises with each year, with opened glades (dangerous and forbidden ones add more), with settlement size (villagers) and with active woodcutters, the biggest switchable source. Higher levels lower all villagers' Resolve and unlock harsher storm "Forest Mysteries". Each full impatience point *lowers* hostility by 15 — [walk-through.games](https://walk-through.games/against-the-storm-guide-how-reputation-impatience-and-hostility-work/) [FAN]

**Islanders**
- The first threshold meter starts at "0/20" — [SteamAH complete guide](https://steamah.com/islanders-complete-guide/) [FAN, fetched]
- "When the player reaches a given threshold of points, they may choose from one of two new themes for their next building pack." "The number of points required to restock the inventory and move to new islands increases with each unlock." Points are cumulative across islands. The run ends when you run out of buildings or space before unlocking the next island — [Wikipedia: Islanders](https://en.wikipedia.org/wiki/Islanders_(video_game)) [VP]
- No per-threshold table exists in any source read. One player reported ~100K points on island 20, and achievements go up to island 21 — [Steam discussions](https://steamcommunity.com/app/1046030/discussions/0/3570700856102807765) [COM]. New Shores' high-score mode has 20 islands per run — [Softpedia review](https://www.softpedia.com/reviews/games/pc/islanders-new-shores-review-537850.shtml) [SS]

**Dorfromantik**
- The run is limited by the **tile stack**: the game ends when it runs out. Quests and perfect placements refill it — [Steam guide / progameguides summaries](https://steamcommunity.com/sharedfiles/filedetails/?id=2819778239) [SS]
- Quest rewards: ordinary and count-restricted quests give **+100 points and +5 tiles**; flag ("closing") quests give **+50 points and +5 tiles** — [itemlevel.net quests guide](https://itemlevel.net/dorfromantik-all-about-quests-guide/) [FAN, fetched]. Another source says 5–8 tiles depending on quest type — [progameguides](https://progameguides.com/dorfromantik/how-to-get-more-tiles-in-dorfromantik/) [SS]
- A perfect placement (every edge matches) gives **+1 tile and 60 points**. One mismatched edge effectively costs 2 potential perfects — [progameguides high score](https://progameguides.com/dorfromantik/how-to-get-a-high-score-in-dorfromatik/) [SS]
- **Quest target ≈ largest open group of that terrain + a base amount**, and it also grows with time. Closing the largest group lowers future targets — [Steam: Quest size thread](https://steamcommunity.com/app/1455840/discussions/0/4840897142196780305/), [Steam: Tiles and quests](https://steamcommunity.com/app/1455840/discussions/0/764058062403270918/) [COM; the formula is not officially documented]
- Hard Mode: "fewer quests, steeper difficulty curve and more complex tiles"; "all difficulty parameters are therefore turned up because some players had mastered Classic Mode". Custom-mode parameters: tile stack height, tile limit, quest probability, quest difficulty, flag-quest probability, landscape density — [GOG patch notes copy](https://www.gog.com/forum/dorfromantik/master_branch_patch_notes) [SS]

**Loop Hero** (new information only)
- Enemy stats scale **linearly with the loop number, plus a small percentage bonus** shown on the expedition screen. Example: "10hp -> 20.2 hp -> 30.5hp". Chapter and placed cards also affect stats — [SteamAH mechanics guide, Mar 2021](https://steamah.com/loop-hero-wiki-guide-manual-mechanics-and-sheets/) [FAN, fetched; pre-patch]
- [CALC] That example works out to about ×2.02 and then ×1.51 per loop. The ratio between loops shrinks: linear growth is front-loaded in *ratio* terms, the same shape as Balatro's antes.
- **Boss meter**: it fills only from cards and tiles placed, not from kills (one guide disagrees). Tile types fill different amounts. Oblivion, which removes a tile, lowers the bar. When it is full, the boss replaces the camp — [PCGamesN](https://www.pcgamesn.com/loop-hero/beginners-guide-tips-tricks), [HappyMag](https://happymag.tv/loop-hero-how-to-beat-chapter-1/), [ResetEra](https://www.resetera.com/threads/loop-hero-ot-one-way-heroics.388721/page-12), [Gamepur](https://www.gamepur.com/guides/how-to-find-and-fight-bosses-in-loop-hero) [SS]
- Chapter 1 boss: 7 palace tiles (one Steam thread says 8) spawn around the Lich, **each giving it +5% stats** — [Gamepur Lich guide](https://www.gamepur.com/guides/how-to-beat-the-lich-in-loop-hero), [HappyMag](https://happymag.tv/loop-hero-how-to-beat-chapter-1/) [SS; the count conflicts]
- Exit rules: dying keeps **30%** of the loop's resources, retreating mid-loop keeps **60%**, retreating on the camp tile keeps **100%** — [GameSkinny](https://www.gameskinny.com/tips/loop-hero-tips-tricks-guide-for-conquering-the-loop/), [Gfinity](https://www.gfinityesports.com/article/loop-hero-death-what-happens-when-you-die) [SS; 2021 guides]

**Thronefall** (score formula from a fan wiki)
- Base score per night = **100** for surviving + **up to 250** for realm protected (250 × (undestroyed ÷ total buildings)²) + **up to 250** time bonus (250 × ((90 s − overtime) ÷ 85 s)²). Unspent gold × 10 is added. The total is multiplied by the mutator multiplier and by ×1.1 if you never restart. In Eternal Trials, losing adds (won stages)² × 10,000 — [throne-fall.github.io Score](https://throne-fall.github.io/about/score.html) [FAN, fetched; the page's own two formulas disagree slightly]
- Mutator multipliers **multiply**: most are ×1.2, Snake God ×1.3, Turtle God ×1.4. Seven stacked give ×4.529 — [same page](https://throne-fall.github.io/about/score.html) [FAN]. A community wiki mirror lists 15 mutators with +10% to +60% each — [thronefall.app](https://thronefall.app/mutators/) [FAN, fetched]
- Patch 1.7 (9 Jul 2024) cut Turtle God's enemy health bonus from +75% to +60% — [SteamDB patch 1.7](https://steamdb.info/patchnotes/14977238/) [SS]

**Super Fantasy Kingdom (EA)**
- "Monsters attack your gates every night, growing more vicious as the night goes on". There are powerful bosses — [Steam store](https://store.steampowered.com/app/2289750/Super_Fantasy_Kingdom/) [VP]
- You pick a boss path every 6 days. **Each Bonfire Outpost raises enemy spawns by 10% (max 5)**, as voluntary escalation — [intoindiegames advanced guide](https://intoindiegames.com/walkthroughs/tips-tricks/super-fantasy-kingdom-advance-level-guide/) [FAN, fetched; single source]

**BALL x PIT**
- Difficulty is chosen as speed tiers (Normal, Fast, Fast+2, Fast+3?). Fan guides disagree: "Fast = 1.5× enemy scaling" versus "Fast+2 = 2.5×, +50% loot quality" — [ballxpit fan guide, Fast Mode](https://ballxpit-org-astro.pages.dev/guides/fast-mode) [FAN; conflicting, low confidence]

### Inferences
- These games show three ways to set demand that differ from a fixed exponential quota:
  - **(a) Fixed target plus a clock** (ATS). Pressure is time-based, so a faster engine shortens the run instead of overshooting the score.
  - **(b) Demand that follows the player's own cluster** (Dorfromantik quests). A giant group makes the next quest of that type bigger.
  - **(c) Opt-in multiplicative difficulty that pays in score** (Thronefall mutators).
- For ERIGONE's quota every 3–4 rounds, (b) is the most direct anti-snowball idea. Part of the period quota could scale with the player's *largest resonance cluster* or current harvest rate, not only with the round number.
- Loop Hero's placement-driven boss meter means **power and the boss arrive together**. Every tile placed (more power, more loot) brings the boss closer. ERIGONE's Sınama comes on a fixed calendar. A placement-driven trigger is a different lever, noted here only as a contrast.

### Gaps
- No exact ATS per-difficulty starting impatience or per-difficulty hostility thresholds. The official wiki refused fetches.
- No Islanders per-threshold score table and no exact New Shores threshold table.
- No exact Loop Hero boss-meter amount per tile, and no per-chapter multiplier.
- No official Dorfromantik quest-target formula; it comes only from community observation.

---

## 3. Power axes: each independent source of power and how it stacks

### Takeaway
The city-builders (ATS, SFK) have the most axes. The pure placement scorers (Islanders, Dorfromantik) have very few: the only power is *where* you place the next piece, plus the size of the remaining stack. The more axes a game has, the more it relies on **limited picks with shrinking choice counts** (ATS) or a **fixed number of slots** (Thronefall's 5 perks) to keep the total in check.

### Cited Findings
**Against the Storm**
- **Annual cornerstones** (run perks): one pick per year, offered in Drizzle (the wiki lists them for years 1–10). Years 2, 4 and 6 offer Legendary picks; the other years offer Epic. Rerolls stay inside the same rarity tier. The default is **4 choices**, cut to **2 from Prestige 13** — [Official wiki, List of annual Cornerstones](https://wiki.hoodedhorse.com/Against_the_Storm/List_of_annual_Cornerstones) [SS]; [Steam discussion](https://steamcommunity.com/app/1336490/discussions/0/3792632416051835773) [COM]; [Fandom Difficulty](https://against-the-storm.fandom.com/wiki/Difficulty) [SS]
- **Stormforged cornerstones** (Forsaken Altar): during the Storm, choose 1 of 3. They are paid with meta rewards and/or villager lives (at most 50% of the price in lives). The same set is offered until you buy or decline. **Max 3 per settlement** — [Official wiki, Stormforged Cornerstones](https://wiki.hoodedhorse.com/Against_the_Storm/Stormforged_Cornerstones) [SS]
- **Blueprints** (buildings): 4 choices by default, **2 from Prestige 12**. Prestige 16 starts you with only 2 initial blueprints. Rerolls cost amber from Prestige 4 (10 amber, +5 per reroll) — [Fandom Difficulty](https://against-the-storm.fandom.com/wiki/Difficulty) [SS]
- **Species and Resolve**: species above their resolve threshold generate reputation, and more villagers make it faster — [walk-through.games](https://walk-through.games/against-the-storm-guide-how-reputation-impatience-and-hostility-work/) [FAN]
- **Meta (Smoldering City)**: 80 upgrades after Cycles Reforged — [Eremite: Cycles Reforged](https://eremitegames.com/cycles-reforged-update/) [VP]. Obsidian Archive upgrades cut the impatience rate by **2% each, up to −40%** (to 0.153/min). With a Human Firekeeper the total cut is up to −65% (0.089/min) — [Official wiki, Queen's Impatience](https://wiki.hoodedhorse.com/Against_the_Storm/Queen%27s_Impatience) [SS]. The human firekeeper alone gives −25% — [walk-through.games](https://walk-through.games/against-the-storm-guide-how-reputation-impatience-and-hostility-work/) [FAN]
- [CALC] A −40% rate means 1/0.6 = **1.67× more time** before impatience maxes out. At −65% it is 1/0.35 = **2.86×**. Meta progression therefore acts on the *demand clock*, not just on production.

**Islanders**
- The only axes are: which of 2 packs you pick at each threshold; each building's base score; and additive neighbour bonuses or penalties inside each building's radius sphere. Examples: City Centre base 15; Mansion base 1, +8 per City Centre nearby; Temple base −75 but +40 per Statue nearby — [SteamAH guide](https://steamah.com/islanders-complete-guide/) [FAN, fetched]; [Wikipedia](https://en.wikipedia.org/wiki/Islanders_(video_game)) [VP]
- Stacking is additive. The points preview before placement, and placed buildings "cannot be removed or built over" — [Wikipedia](https://en.wikipedia.org/wiki/Islanders_(video_game)) [VP]
- New Shores adds "line of sight, distance bonuses, inter-island strategies" plus "Boons", described as single-use power-ups — [Steam store, New Shores](https://store.steampowered.com/app/2368930/ISLANDERS_New_Shores/) [VP]

**Dorfromantik**
- Axes: the tile stack (lives), perfect-placement refunds, quest refunds, and new tile types and biomes unlocked through challenges (meta). Challenges "behave like achievements" — [Game Developer, 2021](https://www.gamedeveloper.com/disciplines/sparking-joy-through-tile-placement-in-idyllic-village-builder-i-dorfromantik-i-) (already cited in the earlier notes)

**Loop Hero** (new information only)
- Traits on level-up were added late: "The right trait at the right moment can determine how the run will go." Perks dropped by bosses also "happened at the very end of development" — [Game Developer postmortem](https://www.gamedeveloper.com/design/postmortem-loop-hero) [VP]
- Road Lantern: "Reduce the maximum amount of monsters on a tile by one". Battlefield chest loot level scales with the loop level — [SteamAH mechanics](https://steamah.com/loop-hero-wiki-guide-manual-mechanics-and-sheets/) [FAN]

**Thronefall**
- Buildings sit on fixed build spots and are upgraded with gold. You equip **up to 5 perks from 50+ unlockable** perks, plus a weapon — [Steam store](https://store.steampowered.com/app/2239150/Thronefall/) [VP]. Players call the fixed build spots narrowing (0.30) — [Vaporlens Thronefall](https://vaporlens.app/app/2239150/thronefall.md) [AGG]

**Super Fantasy Kingdom**
- Axes: guardian or hero choice, 50+ recruitable units, hero XP from food (Berries +1 up to Good Meat +4), Witches and relics (a second Witch "roughly doubles early power"), Beer +25% attack speed — [intoindiegames](https://intoindiegames.com/walkthroughs/tips-tricks/super-fantasy-kingdom-advance-level-guide/) [FAN]. Limited space is a stated design pillar: "more options than available room" — [Steam store](https://store.steampowered.com/app/2289750/Super_Fantasy_Kingdom/) [VP]

**BALL x PIT**
- In-run: balls, fusions and evolutions, passives, characters. Meta: 70+ city buildings. Stat buildings such as Barracks (Strength) and Schoolhouse (Intelligence) give **+1 stat at level 1, rising to +5 at level 5** — [Steam store](https://store.steampowered.com/app/2062430/BALL_x_PIT/) [VP]; [ballxpit fan buildings guide](https://ballxpit-org-astro.pages.dev/guides/buildings-guide) [FAN]

### Inferences
- ATS caps its strongest run-perk axis by **frequency** (1 pick per year, 3 Stormforged max) and by **pick quality** (4 → 2 choices on ladder rungs). It does not cap the numbers themselves. Ogłoziński explicitly lets tools be "ridiculous" because runs are short (section 9).
- In Islanders, the "power" is almost entirely the board itself. Additive per-neighbour scores mean the break comes from *density of the right mix*, not from multipliers (section 4).

### Gaps
- Whether ATS cornerstone percentage bonuses stack additively or multiplicatively was not found; the wiki refused fetches.
- No source quantified BALL x PIT's meta stat bonuses as a share of total power. One fan page claims "40-50% permanent power", but I could not verify it.

---

## 4. Adjacency and placement synergy: how neighbour bonuses scale, stacking limits, and cluster versus variety

### Takeaway
Islanders is the clearest model for ERIGONE's resonance redesign. **Same-type neighbours are mostly penalised**, sometimes heavily (City Centre −40 per other City Centre, Seaweed Farm −24, Sawmill −12, Fountain −15). **Cross-type neighbours are rewarded.** So the best district is a *mixed* cluster, and one mono-type blob scores badly. Dorfromantik goes the other way: same-type groups are rewarded, but **the next quest's demand grows with your largest group**. Loop Hero rewards mono-type clusters but makes the cluster **spawn its own threat**. All three stop "one giant cluster of one type" from dominating forever, each with a different brake.

### Cited Findings
**Islanders: per-building neighbour values** (fan-tested, version-dependent) — [SteamAH complete guide](https://steamah.com/islanders-complete-guide/) [FAN, fetched]
- Self-penalties for the same type in range:
  - Sawmill −12
  - Lumberjack −6
  - Seaweed Farm −24
  - Mill −20
  - Brewery −11
  - City Centre −40
  - Shaman −13
  - Fisher −11
  - Fountain −15
- Small self-bonuses exist only for "filler" types: Field +2 Field, Hop Field +2 Hop Field, Mansion +1 Mansion, House +1 House, Seaweed Field +1 Seaweed Field.
- Producer/consumer pairs: Lumberjack +5 per Sawmill, Sawmill +7 per Lumberjack; Seaweed Field +9 per Seaweed Farm, Seaweed Farm +4 per Field; Gold Mine +35 per Gold Vein, Jewelry +30 per Gold Mine; Market +20 per Warehouse; Tavern +18 per Brewery.
- Hub pieces: Mansion +8, House +6 and Hut +6 per nearby City Centre. Statue is a universal positive, e.g. Temple +40 per Statue and Circus +10 per Statue.
- High-risk pieces: Temple has base **−75**, plus +40 per Statue, +25 per Mason and +15 per Shaman, but −20 each for Tavern, Gold Mine, Warehouse, Circus, Market, Mill and Brickyard. Resort Oasis loses −10 for each of 6 industrial types.
- Scoring uses a visible radius sphere around each building, and the score is previewed before you place it — [Wikipedia](https://en.wikipedia.org/wiki/Islanders_(video_game)) [VP]
- Players praise this most: "placement-based scoring" (0.35) and "strategic placement" (0.20) — [Vaporlens Islanders](https://vaporlens.app/app/1046030/islanders.md) [AGG]

**Dorfromantik**
- Groups of the same terrain grow quest progress. But a new "+" quest is "BASE + BigGroup", so the target is relative to the largest open group of that type, and closing a group resets it — [Steam Quest size thread](https://steamcommunity.com/app/1455840/discussions/0/4840897142196780305/) [COM]
- Perfect placement rewards *matching every edge*, a local fit rule, not cluster size: +60 points and +1 tile — [progameguides](https://progameguides.com/dorfromantik/how-to-get-a-high-score-in-dorfromatik/) [SS]
- Count-restricted quests fail if you *exceed* the number. "Exceeding the specified number of terrain features will result in quest failure" — [itemlevel.net](https://itemlevel.net/dorfromantik-all-about-quests-guide/) [FAN]. This is an over-investment cap built into the target itself.

**Loop Hero** (new information beyond the existing notes)
- Placing too many villages spawns bandits: "They appear if you place too many villages" — [Game Developer postmortem](https://www.gamedeveloper.com/design/postmortem-loop-hero) [VP]
- Surrounding a Treasury completely turns it into an Abandoned Treasury that spawns a monster. Road Lantern caps monsters per tile — [SteamAH mechanics](https://steamah.com/loop-hero-wiki-guide-manual-mechanics-and-sheets/) [FAN]
- The tile-interaction space itself is the draw: "tiles don't exist in a vacuum" — [Destructoid](https://www.destructoid.com/closing-the-loop-four-quarters-on-the-making-of-loop-hero/) [SS]

**Super Fantasy Kingdom**
- No adjacency bonus system was documented. Placement matters through travel distance to resource nodes and keeping ≥3 adjacent plots free for farms and lumberyards — [intoindiegames](https://intoindiegames.com/walkthroughs/tips-tricks/super-fantasy-kingdom-advance-level-guide/) [FAN]; [Destructoid build order](https://www.destructoid.com/best-building-order-for-super-fantasy-kingdom/) [SS]

### Inferences
- **The three brakes on mono-clusters:**
  - Islanders: same-type penalty, so variety is required for score.
  - Dorfromantik: demand tracks your largest cluster, so a giant cluster raises its own target.
  - Loop Hero: cluster thresholds spawn enemies, so a cluster creates danger.
- For ERIGONE's family resonance, adapting the Islanders shape would mean keeping a per-neighbour bonus but making it partly cross-family (a planter next to two different families earns more than next to the same family twice). Alternatively, same-family resonance could *saturate* after a few neighbours. Either breaks the "fill everything with one family" solution without removing clusters.
- Islanders' "producer + consumer" pairs (Lumberjack ↔ Sawmill) give two *different* pieces mutual bonuses. This makes the spatial puzzle "which pair goes where", not "how big is my blob". That fits a planter-plus-tile system, where the planter is the "consumer" and tiles are "producers".
- High-variance pieces (Temple −75 base, +40 per Statue) are where Islanders' big scores come from. The break is *earned* because a misplaced Temple is a disaster. An ERIGONE rare tile with a negative base and huge conditional resonance would copy this.
- Dorfromantik's "exceed and you fail" quests are a cheap way to make over-building a specific family *cost* something inside the quota system itself.

### Gaps
- Islanders' radius sizes per building and its current-version values were not verified against the game. The SteamAH numbers are fan-tested and may predate patches.
- No source gives Islanders: New Shores' line-of-sight scoring numbers.

---

## 5. How do these games make placement matter for score without one optimal layout solving every run?

### Takeaway
Four tools recur:
1. **Procedural boards with permanent placement**: Islanders islands and Dorfromantik stacks; Islanders buildings cannot be moved.
2. **Random, limited offers**: 1 of 2 packs, 1 of 4 cornerstones or blueprints, a random tile draw.
3. **Targets that react to what you built**: Dorfromantik quests sized to your largest group, ATS hostility tied to your expansion.
4. **Same-type penalties that force mixed layouts**: Islanders.

The games that removed one of these drew complaints. Thronefall's *fixed* build spots are its second-biggest complaint (0.30).

### Cited Findings
- Islanders: procedural islands; 1-of-2 pack choice; "once placed, buildings cannot be removed or built over" — [Wikipedia](https://en.wikipedia.org/wiki/Islanders_(video_game)) [VP]. Designer: "we put together a script that assembled things from blocks", and Allmenröder values "the fun that you can still have with a procedurally generated system" — [Game World Observer](https://gameworldobserver.com/2019/06/14/islanders) [VP]
- ATS: "your goals are randomly drawn and the map you play on is procedurally generated" — [PCGamesInsider, Korzanowski](https://www.pcgamesinsider.biz/interviews-and-opinion/72578/the-big-indie-interviews-eremite-games-discuss-successfully-blending-the-city-builder-and-roguelite-genres-into-one-award-winning-game/) [VP]. "Probably the most significant design challenge was to make each game different from the previous ones" — [Game Developer, Ogłoziński](https://www.gamedeveloper.com/business/how-against-the-storm-managed-to-mix-city-building-and-roguelite-play) [VP]
- Thronefall: players cite "fixed building placement" (0.30) as limiting freedom and pushing a few narrow strategies — [Vaporlens Thronefall](https://vaporlens.app/app/2239150/thronefall.md) [AGG]
- Dorfromantik: tile randomness is the top complaint (0.36), and bad draws "ruin runs" — [Vaporlens Dorfromantik](https://vaporlens.app/app/1455840/dorfromantik.md) [AGG]. Islanders: randomness (0.39) and "unwinnable maps and useless building packs" (0.27) — [Vaporlens Islanders](https://vaporlens.app/app/1046030/islanders.md) [AGG]
- Dorfromantik: "Optimal scores often produce ugly maps" (0.08) — [Vaporlens Dorfromantik](https://vaporlens.app/app/1455840/dorfromantik.md) [AGG]

### Inferences
- Randomness that blocks a solved layout is also the top source of complaints in both pure placement scorers. Islanders and Dorfromantik pay for "no solved layout" with "RNG ruined my run". ERIGONE's random level-up tile cards carry the same risk. Mitigations seen elsewhere include rerolls (ATS) and choosing from 2–4 offers instead of a single forced draw.
- Permanence (no moving buildings, no removing tiles except Loop Hero's Oblivion, which is rare and has weight 2) is what makes early placements matter. If ERIGONE lets players move planters freely, the "solve once, reuse" risk is higher.

### Gaps
- No designer statement was found that explicitly addresses "one optimal layout" in Islanders or Dorfromantik.

---

## 6. Break threshold: when do good players win easily or overshoot the target, and through which axes?

### Takeaway
Hard numbers on break thresholds are scarce. The documented patterns:
- **ATS:** experienced players clear base difficulties easily, and the game answers with 20 Prestige rungs. Whether meta upgrades make P20 "too easy" is disputed in the community.
- **Loop Hero:** the base game is breakable into effectively endless loops (13,283 loops reported), and modders call it too easy.
- **Dorfromantik:** Hard Mode was added because players "mastered Classic".
- **BALL x PIT:** players report runs becoming "too easy" after a few hours, with dominant balls.
- **Thronefall:** few "too easy" complaints; difficulty complaints are about late *spikes*.

In placement scorers the "break" shows up as **score overshoot that rolls into the next threshold**. Islanders' cumulative score and rising thresholds absorb it, so there is no reported "solved" state, only a long late game.

### Cited Findings
- ATS: one Steam poster relays a secondhand Reddit claim that the game was "too easy" after reaching P20 without maxing the upgrade tree. A reply says a player beat the Adamantine seal (the hardest, at P20) without all city upgrades. Another argues ATS's P20 completion rates are lower than a comparable game's A20 rates — [Steam discussion](https://steamcommunity.com/app/1336490/discussions/0/4288061352815620461) [COM; via search summary]
- ATS: players report that some meta upgrades directly counteract specific prestige penalties, which "makes the system feel pointless" — [Steam discussions summarised in search](https://steamcommunity.com/app/1336490/discussions/0/4040355479657138340/) [COM/SS]
- ATS designer: "players may be tempted to get the Reputation from the easiest parts of each source", and the team must "devalue secondary Reputation sources" so no single source dominates — [Game Developer](https://www.gamedeveloper.com/business/how-against-the-storm-managed-to-mix-city-building-and-roguelite-play) [VP]
- ATS (before Cycles Reforged): players played late-cycle games on low difficulty to farm negative-modifier bonuses. The minimum-3-years rule was added "to prevent cheesing and playing below your skill level" — [Eremite, Cycles Reforged](https://eremitegames.com/cycles-reforged-update/) [VP]
- Loop Hero: "This Loop Hero madman found a way to get to 13,283 loops and farm infinite resources" — [PC Gamer headline](https://pcgamer.com/loop-hero-infinite-loop) [SS, headline only]
- Dorfromantik: "all difficulty parameters are therefore turned up because some players had mastered Classic Mode" — [GOG patch notes copy](https://www.gog.com/forum/dorfromantik/master_branch_patch_notes) [SS]. Some players call the game too simple or too easy (0.23, "lack of depth and challenge") — [Vaporlens Dorfromantik](https://vaporlens.app/app/1455840/dorfromantik.md) [AGG]
- Islanders: ~100K points on island 20 [COM]; threshold "jumps sharply around island 20" (speculation) — [Steam discussion](https://steamcommunity.com/app/1046030/discussions/0/3570700856102807765) [COM]
- BALL x PIT: "runs become too easy or grindy after a few hours" (0.07); "some balls are far stronger than others" (0.09); "imbalanced builds push players toward one strategy" (0.11) — [Vaporlens BALL x PIT](https://vaporlens.app/app/2062430/ball_x_pit.md) [AGG]
- Thronefall: no significant "too easy" complaint; "steep late-game difficulty" (0.20) instead — [Vaporlens Thronefall](https://vaporlens.app/app/2239150/thronefall.md) [AGG]. High-score players stack mutators: three mutators gave "+116%", and a quest set gave "+326%" — [Steam discussions via search](https://steamcommunity.com/app/2239150/discussions/0/4844274293905146957) [COM]. [CALC] +116% matches 1.5 × 1.2 × 1.2 = 2.16 (for example Growth God plus two ×1.2 mutators), which supports multiplicative stacking.

### Inferences
- **Axis of the break per game:**
  - ATS: the reputation engine (Resolve trickle across many villagers, or the "easiest" source) plus meta clock reduction.
  - Loop Hero: tile combos and retreat economics. It has no hard target, only a summoned boss.
  - BALL x PIT: dominant fusions plus meta stats.
  - Islanders and Dorfromantik: mastery of local placement rules (perfect fits, pair bonuses), with no multiplier axis.
- Where the target is time-based (ATS) or summoned by the player (Loop Hero), "overshoot" means *winning early*, not hitting ×10 the score. ERIGONE's score quota is closer to Islanders. Islanders' answer is that the target keeps rising and the score is *cumulative*, so overshoot pays forward into the next threshold instead of being wasted.

### Gaps
- No measured win rates or "multiples of target" data exist for any of these games. ATS Steam global achievement percentages per Prestige level were not retrieved.
- The PC Gamer infinite-loop article was not fetched, so its mechanism is unknown.

---

## 7. How breaking stays earned, and how difficulty ladders divide pressure between the target and the player's tools

### Takeaway
The two biggest ladders spend most of their rungs on **taxing tools, the economy and attrition, not on raising the target**:
- **ATS P1–20:** by my classification, ~4 rungs hit the target or clock, ~9 tax tools or the economy, and ~7 add hazards or attrition.
- **Thronefall's 15 mutators:** 8 raise enemy strength, 5 remove tools, and 2 are other effects. Every rung pays a **multiplicative score bonus**, so the player *buys* a higher score by accepting a handicap.

The over-investment brakes are the ones in section 4: Loop Hero bandits and goblin camps, Dorfromantik's exceed-and-fail quests, and ATS hostility rising with woodcutters, glades and villagers.

### Cited Findings
**ATS Prestige 1–20** (cumulative; from a Fandom list via search summary [SS]. Pre/post-1.8 sources differ on some levels — [Fandom Difficulty](https://against-the-storm.fandom.com/wiki/Difficulty); [Official wiki Difficulty](https://wiki.hoodedhorse.com/Against_the_Storm/Difficulty); [SteamAH older list](https://steamah.com/against-the-storm-all-prestige-difficulty-modifiers-guide/))
- P1: +4 reputation to win (18 total), harder orders
- P2: storm lasts twice as long
- P3: Blightrot (cysts)
- P4: blueprint rerolls cost amber (10, +5 each)
- P5: villagers leave twice as fast at low resolve
- P6: buildings cost 50% more
- P7: 50% chance to eat double food
- P8: 50% chance to use double luxuries
- P9: glade events worked 33% slower
- P10: goods worth 50% less to traders
- P11: cysts 150% faster
- P12: 2 blueprint choices instead of 4
- P13: 2 cornerstone choices instead of 4
- P14: reputation removes only 0.5 impatience instead of 1
- P15: more resolve needed to gain reputation
- P16: start with 2 blueprints
- P17: starving villagers lose double resolve
- P18: sacrificed resources burn 35% faster
- P19: glade discovery costs amber or villagers
- P20: each lost villager adds 0.5 impatience
- [CALC] My classification:
  - **Target or clock (4):** P1, P14, P15, P20.
  - **Tool, choice or economy taxes (9):** P4, P6, P7, P8, P10, P12, P13, P16, P18.
  - **Hazards and attrition (7):** P2, P3, P5, P9, P11, P17, P19.
- Prestige is unlocked after beating the first Impossible (Viceroy) map. "Each Prestige Level adds one new challenge on top of the modifiers from previous levels" — [Prestige update announcement](https://www.moddb.com/news/prestige-update-available) [SS]
- Higher difficulty gives more meta resources. A player notes that "harder difficulties, especially Prestige, reward greater meta resources" — [Steam discussion](https://steamcommunity.com/app/1336490/discussions/0/4139437492716773584) [COM/SS]
- Cycles Reforged ties minimum difficulty to distance from the Smoldering City. "No actual content is gated behind the difficulty." Modifier spawns aim to make "the first games in a Cycle a bit easier and faster, and the later ones a tad harder" — [Eremite](https://eremitegames.com/cycles-reforged-update/) [VP]

**Thronefall mutators** — [thronefall.app](https://thronefall.app/mutators/) [FAN, fetched]
- **Enemy strength (8):**
  - Elite God +60% (every third spawn elite)
  - Growth God +50% (enemies grow each night up to +75% HP and damage)
  - Turtle God +40% (+75% HP; +60% after patch 1.7)
  - Phoenix God +30% (8% HP regeneration per second)
  - Tiger God +20% (+75% damage)
  - Range God +20%
  - Falcon God +20%
  - Wasp God +20% (double spawns in the first 3 nights)
- **Tool removal (5):**
  - No Towers +20%
  - No Units +20%
  - No Walls +10%
  - Death God +20% (no unit revives)
  - Destruction God +20% (buildings heal only 25%)
- **Other (2):**
  - Snake God +30% (−50% gold drops; an economy tax)
  - Pray to the War Gods −40% (an easy mode that also lowers score)
- Multipliers stack multiplicatively — [throne-fall.github.io](https://throne-fall.github.io/about/score.html) [FAN]

**Dorfromantik Hard Mode**: "fewer quests" (fewer stack refills, a tool tax), "steeper difficulty curve" (target) and "more complex tiles" (tool tax) — [GOG patch notes](https://www.gog.com/forum/dorfromantik/master_branch_patch_notes) [SS]

**Super Fantasy Kingdom**: Bonfire Outposts are opt-in escalation, each giving +10% enemy spawns, up to 5 — [intoindiegames](https://intoindiegames.com/walkthroughs/tips-tricks/super-fantasy-kingdom-advance-level-guide/) [FAN]

**Over-investment punishments**
- ATS hostility rises with active woodcutters, opened glades and settlement size — [walk-through.games](https://walk-through.games/against-the-storm-guide-how-reputation-impatience-and-hostility-work/) [FAN]
- Loop Hero: bandits from too many villages — [postmortem](https://www.gamedeveloper.com/design/postmortem-loop-hero) [VP]. Goblin Camp and Harpy are in the earlier notes.
- Dorfromantik: count-restricted quests fail on excess — [itemlevel.net](https://itemlevel.net/dorfromantik-all-about-quests-guide/) [FAN]

### Inferences
- ATS raises its *target* only once in 20 rungs (P1). Its other demand-side rungs (P14, P20) make the *clock* harsher. Most of its difficulty comes from **choice reduction** (4 → 2 blueprints, 4 → 2 cornerstones), which directly limits the player's ability to *assemble* a break. This differs from Balatro, where 2 of 8 stakes steepen the score curve (see `score_target_curves.md`).
- Thronefall shows a ladder where *the player sets* the pressure split and is paid in multiplicative score. For a score-quota game this turns the "break" into a leaderboard dial. A strong build can take on 3–4 handicaps instead of overshooting a fixed quota. An ERIGONE "Kapris" or Sınama option such as "−1 planter / +20% score multiplier" would be the direct analogue.
- Over-investment taxes in these games are **self-inflicted and visible**. The player sees the woodcutter count, the village count or the quest limit, so the tax feels like a choice rather than a nerf.

### Gaps
- The official ATS difficulty table could not be read directly. The P1–P20 list comes from a Fandom snippet, and some rungs differ in older guides (pre-1.8).
- No data on what share of ATS or Thronefall players reach the top rung.

---

## 8. How much of a winning player's power comes from meta progression versus in-run choices?

### Takeaway
There is a spectrum:
- **Almost none:** Islanders (no meta) and Dorfromantik (meta adds tile *types* and biomes, not power).
- **Moderate, mostly unlocks:** Loop Hero camp (cards and classes), Thronefall (perk pool unlocked by XP, 5 equipped).
- **Substantial:** ATS. Meta can stretch the impatience clock by up to 1.67×, or 2.86× with a firekeeper.
- **Heavy and criticised:** BALL x PIT, where players say difficulty "depends on meta-progression rather than skill".

### Cited Findings
- ATS: Obsidian Archive −2% impatience per upgrade, up to −40%; with a Human Firekeeper up to −65% — [Official wiki](https://wiki.hoodedhorse.com/Against_the_Storm/Queen%27s_Impatience) [SS]. [CALC] That is 1.67× or 2.86× more clock time.
- ATS designer: carried-over progress fits "city as an avatar", where "it feels very natural to spend its hard-earned coins on an upgrade" — [Game Developer](https://www.gamedeveloper.com/business/how-against-the-storm-managed-to-mix-city-building-and-roguelite-play) [VP]. A community argument holds that "citadel meta progression is designed for higher difficulty" — [Steam discussion](https://steamcommunity.com/app/1336490/discussions/0/4288061352815620461) [COM/SS]
- ATS designer on the meta layer's state before 2025: "the meta layer has unfortunately been left behind"; "Cycles lack structure, risk, and goals"; "no meaningful choices ... and no potential failure state" — [Eremite, Cycles Reforged](https://eremitegames.com/cycles-reforged-update/) [VP]
- BALL x PIT: "difficulty depends on meta-progression rather than skill" (0.11); "unlock system feels grindy" (0.12); "base building is unengaging" (0.11); fun begins "after roughly 30% of buildings are unlocked" — [Vaporlens BALL x PIT](https://vaporlens.app/app/2062430/ball_x_pit.md) [AGG]
- Thronefall: perks are "unlockable"; you equip up to 5 of 50+ — [Steam store](https://store.steampowered.com/app/2239150/Thronefall/) [VP]
- Islanders: the game "intentionally omits many features common to city-builders", and its only multiplayer element is a global high-score board — [Wikipedia](https://en.wikipedia.org/wiki/Islanders_(video_game)) [VP]
- Dorfromantik: challenges unlock biomes and tiles and "behave like achievements" — [Game Developer 2021](https://www.gamedeveloper.com/disciplines/sparking-joy-through-tile-placement-in-idyllic-village-builder-i-dorfromantik-i-) (cited in the earlier notes)
- Super Fantasy Kingdom: new heroes, explored lands and starting guardians, relics and allies carry over — [Steam store](https://store.steampowered.com/app/2289750/Super_Fantasy_Kingdom/) [VP]

### Inferences
- The best-reviewed pure placement scorers (Islanders and Dorfromantik, both 95–96%) keep meta power near zero, so a high score is pure in-run skill. The game with the loudest "meta decides difficulty" complaint (BALL x PIT) still reviews at 95%, but grind and base building are its main complaints.
- ATS shows a useful pattern: some meta power is aimed at the **demand clock** (impatience rate) rather than at output. This keeps the player's in-run engine as the source of winning, while meta just gives more time. ERIGONE could aim a meta upgrade at "+X seconds per round" or "−Y% Sınama demand" instead of +damage or +harvest, so the in-run resonance and tile engine stays the source of the break.

### Gaps
- No source gives a quantitative split of meta versus in-run power for any of these games.

---

## 9. Designer statements on tuning target against player power, and on meta progression

### Takeaway
- **Eremite (ATS)** accepts overpowered tools because runs are short. It wants pressure to return through seasons and events, admits players gravitate to the easiest reputation source, and redesigned the meta layer because it lacked risk.
- **Grizzly Games (Islanders)** replaced a day-cycle quota with "more buildings for more points" and kept cutting features.
- **Toukana (Dorfromantik)** worries that rebalancing would invalidate existing high scores, and turned all parameters up for a Hard Mode once players mastered Classic.
- **Four Quarters (Loop Hero)** framed the whole game as tuning the "right balance of difficulty", and added traits and boss perks late.

### Cited Findings
- ATS, Ogłoziński: "There has to be someone or something that will come and judge you." The Queen's meter is "merely two bars: blue for doing well and red for doing poorly." On stabilised cities: "the seasons and events do the poking". Short runs mean "we can allow ourselves to make this tool ridiculous, overpowered, and very situational". "Probably the most significant design challenge was to make each game different from the previous ones". "The design is still far from perfect and we are well aware of it" — [Game Developer](https://www.gamedeveloper.com/business/how-against-the-storm-managed-to-mix-city-building-and-roguelite-play) [VP]
- ATS, Korzanowski: "a new perspective on replayability"; perks "synergize with each other"; "all systems are modular and can be tweaked and changed very easily" — [PCGamesInsider](https://www.pcgamesinsider.biz/interviews-and-opinion/72578/the-big-indie-interviews-eremite-games-discuss-successfully-blending-the-city-builder-and-roguelite-genres-into-one-award-winning-game/) [VP]
- ATS origin: the team focused on the first ~2 hours of a city builder because players "drift away after the first 2-3 hours, when challenges diminish and growth stagnates" — [Epic Games Store interview](https://store.epicgames.com/en-US/news/against-the-storm-don-t-sink-under-the-challenge-of-roguelike-city-building) [SS]
- Islanders, Allmenröder: "With Islanders, we initially had a day cycle in the game. You had to make enough points to earn access to the next day." "Then we realized we could just cut the day cycle and simply give you more buildings for more points". "Every time we made a decision, we asked ourselves: Can we make it simpler?" — [Game World Observer](https://gameworldobserver.com/2019/06/14/islanders) [VP]
- Dorfromantik, Toukana: "There's a risk that altering the balance too much could negatively affect the overall experience", including "already achieved highscores and ranks for players" — [80.lv](https://80.lv/articles/how-dorfromantik-expands-its-cozy-world-through-minimalist-design) [VP]. Hard Mode was created because "some players had mastered Classic Mode" — [GOG patch notes](https://www.gog.com/forum/dorfromantik/master_branch_patch_notes) [SS]. Earlier notes already cite the "increasing difficulty curve" and "not too punishing" statements.
- Loop Hero, blinch (Four Quarters): the concept was a hero who "just walks the loop, encountering obstacles he handles himself, with the right balance of difficulty" — [Windows Central](https://www.windowscentral.com/loop-hero-interview) [SS; the fetch was truncated]. Postmortem: "The right trait at the right moment can determine how the run will go"; boss perks came "at the very end of development"; bandits "appear if you place too many villages" — [Game Developer postmortem](https://www.gamedeveloper.com/design/postmortem-loop-hero) [VP]

### Inferences
- Islanders' "more buildings for more points" is the original quota idea. **The reward for hitting the quota is more placement material**, so the quota and power growth form one loop. Dorfromantik does the same with tiles. ERIGONE's quota rewards (boss rewards, cards) fit this pattern. The design question is whether the reward *adds board material* (more tiles or planters) or *multiplies existing output*. The first keeps placement central.
- Ogłoziński's "ridiculous, overpowered, and very situational" is a deliberate stance: strong tools are fine when (a) the run is short and (b) the tool is situational, i.e. it depends on the random map or species. ERIGONE's resonance breaks could be acceptable under the same two conditions.

### Gaps
- No GDC talk on balancing by Eremite, Grizzly, Toukana or Four Quarters was found. The Sausage Factory podcast #360 with Paul Schnepf (Islanders) was not transcribed.

---

## 10. What players praise and complain about regarding power curve, difficulty and synergy (community evidence)

### Takeaway
Across the group, the top praise is **placement itself mattering**: Islanders "placement-based scoring" 0.35, and BALL x PIT fusion and evolution 0.46. The top complaints are **repetition** (Islanders 0.47, BALL x PIT 0.27, Dorfromantik 0.23, ATS 0.20) and **randomness ruining runs** (Islanders 0.39, Dorfromantik 0.36). Too-easy complaints are moderate: Dorfromantik "lack of challenge" 0.23, BALL x PIT 0.07, and essentially none for Thronefall. Unfair-difficulty complaints come with RNG (ATS 0.15) or late spikes (Thronefall 0.20).

### Cited Findings (all [AGG] Vaporlens review mining; weights are within-game only)
- **Against the Storm:**
  - Praise: "challenging but relaxing" (0.22); "scalable, customizable difficulty" (0.21); progression systems (0.24); short 1–2 hour sessions (0.15); "replayability" (0.31).
  - Complaints: frustration with high difficulty plus RNG unfairness (0.15); repetitive loop (0.20); steep learning curve (0.06).
  - The ticking timer is praised as engaging (0.03).
  - [Vaporlens ATS](https://vaporlens.app/app/1336490/against_the_storm.md)
- **Islanders:**
  - Praise: placement-based scoring (0.35); placement mechanics (0.23); maximising points (0.19); "balanced challenge" (0.11).
  - Complaints: repetition (0.47); finicky placement without grid or undo (0.41); island-21 achievement grind (0.40); randomness (0.39); content (0.33); useless packs or unwinnable maps (0.27); score pressure (0.16).
  - [Vaporlens Islanders](https://vaporlens.app/app/1046030/islanders.md)
- **Dorfromantik:**
  - Praise: high-score chasing (0.19); mode variety (0.10).
  - Complaints: tile randomness (0.36); lack of depth and challenge (0.23); repetitive loop (0.23); RNG making it too difficult (0.14); "not relaxing despite promise" (0.10); score progression unrewarding (0.07).
  - [Vaporlens Dorfromantik](https://vaporlens.app/app/1455840/dorfromantik.md)
- **Thronefall:**
  - Praise: easy to learn, hard to master (0.43); customizable difficulty and modifiers (0.17, rated 0.39 at the gameplay level); endless mode (0.28).
  - Complaints: fixed build spots (0.30); steep late-game difficulty (0.20); insufficient content (0.20); useless perks (0.08).
  - No "too easy" theme.
  - [Vaporlens Thronefall](https://vaporlens.app/app/2239150/thronefall.md)
- **BALL x PIT:**
  - Praise: fusion and evolution (0.46); diverse balls (0.40); progression (0.20).
  - Complaints: repetitive (0.27); grindy unlocks (0.12); slow and difficult start (0.12); meta-dependent difficulty (0.11); imbalanced builds pushing one strategy (0.11); unengaging base building (0.11); some balls far stronger (0.09); runs too easy after a few hours (0.07); power creep (0.06).
  - [Vaporlens BALL x PIT](https://vaporlens.app/app/2062430/ball_x_pit.md)
- **Loop Hero:** repetition is the top complaint (0.7), and there are dominant-strategy complaints (0.07). These are already in `power_curve_sentiment.md` and are not repeated.
- **ATS community:** some players feel meta upgrades "directly counteract some prestige difficulties", which makes the ladder feel pointless. Others say the grind is "padding" — [Steam discussions](https://steamcommunity.com/app/1336490/discussions/0/4040355479657138340/) [COM/SS]

### Inferences
- Players of placement scorers forgive a lot when *each placement visibly moves the score*. Islanders previews the points before placing and is praised for it. When placement feels finicky or invisible, it becomes the second-largest complaint.
- "RNG ruined my run" is the price of "no solved layout" (section 5). Both 95%+ placement scorers carry it as a top complaint, yet still review extremely well. Accept some of it, but give rerolls or choices.
- "Too easy" is rarely the dominant complaint in this group. Repetition is. The late-game problem players actually voice is *sameness*, not trivial difficulty. This matches ERIGONE's own measured "long boring late runs" diagnosis in the project memory. The cure in these games is new placement material (packs, tiles, biomes) and opt-in difficulty dials, not steeper quotas.

### Gaps
- Vaporlens weights are machine-extracted. The Reddit threads behind the ATS "too easy at P20" claim were not read directly.
- No sentiment data was retrieved for Super Fantasy Kingdom or Islanders: New Shores.
