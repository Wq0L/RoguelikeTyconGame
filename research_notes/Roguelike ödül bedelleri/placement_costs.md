# Costly rewards, content locks and mutually exclusive choices in placement, board and city roguelites

Research date: 2026-12-05. Games: Against the Storm (ATS), Loop Hero, Islanders and Islanders: New Shores, Dorfromantik, Thronefall, BALL x PIT, Super Fantasy Kingdom (SFK). All passed the success bar in `research_notes/Kotalı roguelike kırılma eşiği/placement_quota_games.md` (section 1). That file's numbers are reused here only where they bear on costs, locks or exclusions.

Source tags on each line:
- **[VP]** verified page: I fetched the page and read the text.
- **[SS]** search snippet or search summary only. The page was not fetched, usually because the site refused automated access.
- **[FAN]** fan guide or fan wiki. **[FAN·f]** means I fetched it.
- **[COM]** community evidence (Steam forum or Reddit). **[COM·f]** means I fetched the thread.
- **[AGG]** Vaporlens review mining, carried over from the earlier notes. Weights are comparable only within one game.
- **[CALC]** my own arithmetic or classification.
- **[PREV]** a finding taken from the earlier notes file. The original source and tag are kept.

Fetch problems: the official Hooded Horse wikis (ATS and SFK) returned HTTP 403. The Fandom wikis returned 402 and loophero.wiki.gg returned 401 in the earlier session. NamuWiki returned 403, and gamenguides, Destructoid and deltiasgaming refused too. Many ATS numbers are therefore snippets of the official wiki, and several of those pages say they were last updated for 1.8.6 or 1.9.4, while the game is later than that.

---

## 1. Against the Storm: cost types, magnitudes, exclusivity, presentation, reception, designer statements

### Takeaway
ATS has the widest range of costs in this group, but almost every cost falls into one of four kinds:
- **(a) A one-shot stock wipe** when you pick something: lose all stored food, fuel or amber.
- **(b) Ongoing attrition:** resolve, hostility, or lost citizens.
- **(c) Villager lives as currency** at the Forsaken Altar.
- **(d) Hard caps or choice cuts:** 3 Stormforged per settlement, 3 annual cornerstones under Silent Dominion, 4→2 choices on Prestige rungs.

There is one true content lock among the rewards: a cornerstone that removes trading for the run (Deserted Caravans). Players split sharply on it. The costs players dislike most are citizen losses. Stock wipes are seen as manageable with preparation. I found **no game feature called "Forbidden cornerstones"**. "Forbidden" refers to glades. The cornerstone-with-a-price system is the Stormforged altar.

### Cited Findings
**Cost type (a): one-shot stock wipe on pick**
- **Back to Nature:** +100% yield in all buildings that use fertile soil. "You will lose all stored food (cooked and raw) upon choosing this cornerstone." The Stormforged version gives +150% — [Official wiki, Cornerstones](https://wiki.hoodedhorse.com/Against_the_Storm/Cornerstones,_Perks_and_Effects) [SS]; [Fandom Cornerstone](https://against-the-storm.fandom.com/wiki/Cornerstone) [SS]
- **Woodcutter's Prayer:** +1 to Wood production. Lose all stored fuel on picking. The flavour text, "If you want to take, you must first give", frames the cost as a deal — [Official wiki, Removed Content / cornerstone lists](https://wiki.hoodedhorse.com/Against_the_Storm/List_of_annual_Cornerstones) [SS]
- **Stormguide's Tax:** +15 amber every time you accept a newcomer group. You lose all stored amber on choosing it — [Fandom Cornerstone](https://against-the-storm.fandom.com/wiki/Cornerstone) [SS]
- **No Quality Control:** a player calls its "lose all stored wood" trade-off strong because it is predictable: "deleting your wood stocks every year is very strong". The same player reports a bug where it triggered mid-Storm with season-length modifiers — [Steam: Cornerstone tier list, Dec 2022](https://steamcommunity.com/app/1336490/discussions/0/3711559379112561572) [COM·f]

**Cost type (b): ongoing attrition (community ratings on a 0–5 scale, Dec 2022)** — all from [Steam: Cornerstone tier list](https://steamcommunity.com/app/1336490/discussions/0/3711559379112561572) [COM·f]
- **Baptism of Fire** (rated 4): lowers hostility at the cost of a sacrifice ability. One player says the nerf from "10 every 2" to "15 every 3" made it much weaker, and that "the penalty hurts the most when you're vulnerable".
- **Improvised Tools** (rated 2; a reply suggests 3–4): costs about 2–4 beaver resolve. "You take them off during storm so the cost is fine." Another player calls them "free tools for very manageable downside".
- **Mist Piercers** (rated 3): the downside is "a non-factor" on low and medium difficulty, but "On high difficulties it might be as costly as ancient pact".
- **Firekeeper's Prayer** (rated 3): the downside is "a non factor" at low levels.
- **Cheap Construction** (rated 2): "The downside isn't that terrible … but the upside isn't that great either."
- **Chicken or Egg** (rated 2): "insane population comes at a cost" (population control).
- **Blood Price Contract** and **Cannibalism** (both rated 1): these cost citizens. "Losing citizens is not a good plan." The poster still sees them as rescue tools that help "in dire situations rather than a win-more thing".

**Content lock as a reward cost**
- **Deserted Caravans** (a cornerstone that removes trading): the original poster rated it 0 ("Whut no trading !?"). Another player answered: "Some of my most satisfying wins have been based on this cornerstone", and said the forced focus helped — [Steam: Cornerstone tier list](https://steamcommunity.com/app/1336490/discussions/0/3711559379112561572) [COM·f]. The upside's exact numbers were not retrieved (see Gaps).
- **Ancient Pact** (Legendary, removed in 1.7): it revealed glade contents, but every Dangerous or Forbidden glade you opened killed a villager — [Official wiki, Removed Content](https://wiki.hoodedhorse.com/Against_the_Storm/Removed_Content) [SS]. A player priced the cost at "4-5 citizens over a whole game" — [Steam tier list](https://steamcommunity.com/app/1336490/discussions/0/3711559379112561572) [COM·f]. A similar rule ("discovering Dangerous or Forbidden Glades kills 1 villager") appears in the Cursed Battlefield update material, but the snippet does not show what it is attached to — [Eremite, Cursed Battlefield update](https://eremitegames.com/cursed-battlefield-update/) [SS]

**Cost type (c): villager lives as currency at the Forsaken Altar (Stormforged cornerstones)**
- The Altar appears only in Prestige runs and only during the Storm, and needs an Altar Activation bought from the Reputation bar. The priestess offers **1 of 3** Stormforged cornerstones. You pay with Meta Rewards, villager lives, or both, and you may decline all three — [Official wiki, Forsaken Altar](https://wiki.hoodedhorse.com/Against_the_Storm/Forsaken_Altar) [SS; page last updated for 1.9.4]
- Example prices: Crowded Caravan (Stormforged) and Forsaken Seal (Stormforged) cost **40 meta + 2 villagers** new. If you already own the regular version, the price falls to **40 meta + 0 villagers** — [Official wiki, Stormforged Cornerstones table](https://wiki.hoodedhorse.com/Against_the_Storm/Stormforged_Cornerstones) [SS]
- At most 50% of the price can be paid in lives. **Max 3 Stormforged per settlement.** The same set stays on offer until you buy or decline — [PREV: Official wiki, Stormforged Cornerstones](https://wiki.hoodedhorse.com/Against_the_Storm/Stormforged_Cornerstones) [SS]
- If you decline, the next Altar milestone offers a different set, and there is no make-up offer — [Official wiki, Forsaken Altar](https://wiki.hoodedhorse.com/Against_the_Storm/Forsaken_Altar) [SS]
- Community: the altar is expensive enough to be "nonviable until midgame". Another player says "the only downside is it consumes resources" — [Steam discussions summarised in search](https://steamcommunity.com/app/1336490/discussions/0/830448327606718757) [COM/SS]

**Cost type (d): caps and choice cuts**
- **Silent Dominion** (world modifier, Nightwatchers DLC): only **3 annual cornerstones** can be kept. Choosing a 4th forces you to delete one you already own, and you choose which — [Official wiki, World Map modifiers](https://wiki.hoodedhorse.com/Against_the_Storm/World_Map_modifiers) [SS]; [Fandom Cornerstone](https://against-the-storm.fandom.com/wiki/Cornerstone) [SS]
- Another modifier (listed next to "Statue of the Forefathers") means you **choose from one fewer cornerstone** — [Official wiki, World Map modifiers](https://wiki.hoodedhorse.com/Against_the_Storm/World_Map_modifiers) [SS; the attribution to that modifier is uncertain]
- Prestige rungs that limit options — [PREV: Fandom Difficulty](https://against-the-storm.fandom.com/wiki/Difficulty) [SS]:
  - P4: blueprint rerolls cost amber (10, +5 each).
  - P12: **2 blueprint choices instead of 4**.
  - P13: **2 cornerstone choices instead of 4**.
  - P16: you start with only 2 blueprints.
- Annual cornerstones: **1 pick per year from 4 options**. Rerolls stay within the same rarity — [PREV: Official wiki, annual Cornerstones](https://wiki.hoodedhorse.com/Against_the_Storm/List_of_annual_Cornerstones) [SS]

**Trader assault (taking a reward by force at a cost)**
- Gain: roughly 50% of the trader's goods (one player says 1/3 to 1/2), plus on average ~2 non-item rewards such as a blueprint or cornerstone — [Gamepressure](https://www.gamepressure.com/newsroom/against-the-storm-attack-the-trader-explained/z84c0a) [SS]; [Steam](https://steamcommunity.com/app/1336490/discussions/0/3484123157247931978) [COM/SS]
- Cost, which varies by trader — [Official wiki, Trader pages](https://wiki.hoodedhorse.com/Against_the_Storm/Sahilda) [SS]:
  - 1–4 villager deaths and +2 Impatience (one trader), or 3–6 deaths and +3 Impatience (another).
  - −50% trader arrival speed.
  - −50 City Score.
- [CALC] Against the 14-point Impatience loss bar, +2 is 14% of the bar and +3 is 21%.
- Whether the attacked trader returns is disputed among players. Guides generally advise against assaulting unless there is no other option — [Steam](https://steamcommunity.com/app/1336490/discussions/0/4209245188605149523) [COM/SS]

**Glade events with costs**
- Dangerous and Forbidden glade events have timers. "All have negative effects if you leave them alone for too long" — [Official wiki, Beginner's Guide](https://wiki.hoodedhorse.com/Against_the_Storm/Beginner%27s_Guide) [SS]
- Decisions marked Empathy lower Hostility by 40, and Loyalty decisions by 10. A perk makes the Empathy reduction retroactive — [Official wiki, Lowering Hostility](https://wiki.hoodedhorse.com/Against_the_Storm/Lowering_Hostility) [SS]
- Each Hostility level above 0 lowers global Resolve by 2 — [Official wiki, Hostility](https://hoodedhorse.com/wiki/Against_the_Storm/Hostility) [SS]
- Eremite changed one glade-event drawback: it no longer raises hostility, and instead spawns a Blightrot Cyst each time a resource node is depleted — [GOG changelog](https://gog.com/forum/against_the_storm/updates_and_changelogs/page1) [SS]
- Opening glades raises Hostility, and dangerous and forbidden glades raise it more — [PREV: walk-through.games](https://walk-through.games/against-the-storm-guide-how-reputation-impatience-and-hostility-work/) [FAN]

**Orders ("Queen's requests")**
- Players report that orders are drawn from options and that "The game did not design for you to fulfill every order". A player asked for a "pass" option, which implies none existed in April 2023 — [Steam](https://steamcommunity.com/app/1336490/discussions/0/7155698768546544954) [COM/SS]

**Presentation**
- The cost appears in the same description as the benefit ("…upon choosing this cornerstone") — [Official wiki](https://wiki.hoodedhorse.com/Against_the_Storm/Cornerstones,_Perks_and_Effects) [SS; the wiki is assumed to mirror the in-game text, which was not verified]
- Update 1.7 added a **Global Effects tab** that summarises all bonuses and effects on the town — [GOG changelog](https://gog.com/forum/against_the_storm/updates_and_changelogs/page1) [SS]
- Stormforged prices are listed per cornerstone as separate meta and villager amounts, with a discounted row for upgrading one you own — [Official wiki table](https://wiki.hoodedhorse.com/Against_the_Storm/Stormforged_Cornerstones) [SS]

**Designer statements (Eremite)**
- Ogłoziński: because a run lasts only a short time, "we can allow ourselves to make this tool ridiculous, overpowered, and very situational". Short runs push players into "trying things they would never dare in a more linear game" — [Game Developer](https://www.gamedeveloper.com/business/how-against-the-storm-managed-to-mix-city-building-and-roguelite-play) [VP]
- On exploration: opening a glade can be "the final nail in the coffin" or enable a comeback. Exploration exists so the player is "never stuck" — [same](https://www.gamedeveloper.com/business/how-against-the-storm-managed-to-mix-city-building-and-roguelite-play) [VP]
- No Eremite statement specifically on cornerstone drawbacks was found.

### Inferences
- ATS's most accepted cost is **"pay once, now, from a stock you can prepare"**: food, fuel, amber or wood. Players rate these 2–4 and talk about mitigation ("micro management"). Its least accepted cost is **permanent loss of population** (rated 1), unless it is used as a rescue. For ERIGONE, a one-shot cost such as "lose current gold" or "lose this round's stored harvest" is likely to read as a deal. A permanent cut to an engine the player already owns is likely to read as a punishment.
- Community ratings make **the value of a drawback depend on difficulty**: a "non-factor" at low difficulty, costly at high prestige. A cost that does not scale with pressure becomes free in easy runs and crushing in hard ones. ERIGONE's strong stage (R22+) sits where pressure is highest, so cost sizes should be tested against late-quota pressure, not early.
- Deserted Caravans is the closest ATS analogue to "lock 2×3 planters". It is polarising: rated 0 by one player, "most satisfying wins" for another. The players who liked it were those whose run did not need the locked content. This suggests the lock works when the offer appears to a build that can do without the locked thing.
- The Stormforged **upgrade discount** (0 villagers if you own the regular version) is a design pattern: **a cost is waived for continuing an existing line**. This mirrors ERIGONE's "mid rewards costly only as family continuations" in reverse: ATS makes the continuation *cheaper*.

### Gaps
- The full drawback text and upside numbers for Deserted Caravans, Blood Price Contract, Cannibalism, Mist Piercers and Firekeeper's Prayer were not retrieved, because the official wiki returned 403.
- No current (1.11+) Stormforged price list. Prices are from a wiki page last updated for 1.9.4.
- No in-game UI screenshot was checked, so how costs are coloured or iconised in the cornerstone picker is unknown.
- "Queen's requests" as a distinct mechanic (as opposed to orders) was not found. If the developer meant something else, such as Royal envoys or Queen's Hand trials, it was not covered.
- No Reddit threads were read directly.

---

## 2. Loop Hero: cards whose power spawns threats, and tile trade-offs

### Takeaway
In Loop Hero, **the cost of a card is the danger it adds to the map**. Almost every powerful tile has one of three hooks:
- **a spawn timer** (an enemy every N days);
- **a count threshold** (every 2 villages → a bandit camp; 12 kills → a Flesh Golem; 20 swaps → an abandoned Bookery);
- **a transformation** that first costs something and then pays (Vampire Mansion + Village: 3 loops of Ransacked Village, then a permanent Count's Lands).

On top of this, every placement fills the boss meter. The cost is **spatial and self-inflicted**: you choose where the danger lives, and Road Lanterns can cap it.

### Cited Findings
**Tiles: benefit, cost and threshold** — [MagicGameWorld tile combinations guide](https://www.magicgameworld.com/loop-hero-tile-combinations-resources-guide/) [FAN·f, 2021-era]
- **Village:** heals 15 + 5×Loop HP on entry and gives a quest. **Every 2 Villages create a Bandit Camp**, which spawns Bandits every 2 days.
- **Vampire Mansion:** adds a Vampire to battles on adjacent tiles. Next to a Village it creates a **Ransacked Village**: no healing, and up to 4 Ghouls per loop. **After 3 loops** that becomes a **Count's Lands**, which heals 15 + 5×Loop and gives better quests.
- **Battlefield:** a chest *or a Mimic* each loop; killed enemies nearby may become Ghosts.
- **Blood Grove:** executes enemies below 15% HP. **After 12 kills it spawns a Flesh Golem.**
- **Hungry Grove** (made by removing the adjacent grove): the execute threshold rises to 20%, but it sometimes damages the hero.
- **Wheat Fields:** +5×Loop HP to Village healing; spawns a Scarecrow every 4 days.
- **Mountain Peak** (a 3×3 block of Rock or Mountain): +48% HP; spawns Harpies every 2 days.
- **Goblin Camp:** one appears per 10 Rock or Mountain tiles.
- **Arsenal:** +1 equipment slot, but **lower item quality**.
- **Bookery:** swaps up to 3 cards per pass; **after 20 swaps** it becomes an Abandoned Bookery that adds a Tome enemy.
- **Smith's Forge:** consumes up to 2 items for 20% damage reduction (10 hits per item); spawns Living Armor.
- **Empty Treasury** (surrounded): spawns Gargoyles every 3 days.
- **Desert / Dunes:** −0.5% / −1% max HP to *all* creatures.
- **Road Lantern:** caps enemies on adjacent tiles, and lanterns stack. This is the player's own tool for limiting the danger they created.

**Other sources**
- Blood Grove's threshold is reported inconsistently: 15% in guides, 10% in Vice — [Vice review](https://www.vice.com/en/article/loop-hero-review/) [SS]
- Removing the Vampire Mansion after Count's Lands forms does **not** revert it — [Steam / guide summaries](https://steamcommunity.com/app/1282730/discussions/0/3114771735683732654) [COM/SS]
- Postmortem: bandits "appear if you place too many villages". They can steal and delete equipped items, which other enemies cannot. The devs called the bandit mechanic "Very interesting but very confusing" — [Game Developer postmortem](https://www.gamedeveloper.com/design/postmortem-loop-hero) [VP]
- Postmortem, on an early concept: Cemetery skeletons "are more powerful, but drop better loot" — [same](https://www.gamedeveloper.com/design/postmortem-loop-hero) [VP]
- Postmortem, on inventory pressure: "the oldest item will be destroyed when picking up a new one" — [same](https://www.gamedeveloper.com/design/postmortem-loop-hero) [VP]
- The boss meter fills only from placed cards and tiles. Oblivion lowers it — [PREV: PCGamesN, HappyMag](https://www.pcgamesn.com/loop-hero/beginners-guide-tips-tricks) [SS]

**Presentation and framing**
- PC Gamer's combo guide sorts tile interactions into "'Bad' combos" and "'Good' combos", a community framing of risk versus reward — [PC Gamer](https://www.pcgamer.com/loop-hero-combos-cards-tile) [VP, page structure only; the body was truncated]
- The designer (blinch) told GamesBeat that the hero was meant to handle whatever the player placed and grow stronger — [GamesBeat](https://gamesbeat.com/the-d20-beat-loop-hero-has-cast-a-calm-strategic-spell-over-me/) [SS]

### Inferences
- Loop Hero's costs are **counters and timers attached to space**. That makes them legible ("2 villages = bandits", "12 kills = golem"), and the player can plan around them, for example by placing a lantern or spacing tiles. ERIGONE's strong-reward costs could be written the same way: a cost that triggers at a visible count ("every 3rd 2×3 planter you buy…") instead of a silent percentage.
- **The deferred-payoff transformation** (3 bad loops, then a permanent upgrade that does not revert) is a model for "costly now, strong later". Fittingly, the permanence protects the investment once it pays.
- The cost is **local** (adjacent tiles), so the player's spatial decision decides how much it hurts. In ERIGONE, a lock that hits only one area of the field or one planter size is closer to this than a global penalty.

### Gaps
- Exact current-version (post-2021 patches) numbers were not verified, because loophero.wiki.gg refused fetches.
- No measured player sentiment on whether "this card spawns enemies" feels fair; only the earlier [AGG] data on repetition and dominant strategies.
- The deck-size limit and pre-expedition deck building (a form of exclusion) were not researched.

---

## 3. Islanders and Islanders: New Shores: negative neighbours and pack choice as exclusion

### Takeaway
Islanders' costs are **entirely spatial and permanent**:
- buildings that score negatively next to the wrong neighbours;
- buildings that cannot be removed or built over;
- a run that ends when **space or buildings run out**.

Exclusion is a **1-of-2 pack choice** at each threshold. The pack you skip is gone for that step. New Shores keeps 1-of-2 choices for island types and boons. Points are **previewed before placement**, which is what turns a negative neighbour into a calculated choice rather than a surprise.

### Cited Findings
- At each point threshold the player chooses **one of two themes** for the next building pack. Placed buildings "cannot be removed or built over". The run ends when you run out of buildings or space — [Wikipedia: Islanders](https://en.wikipedia.org/wiki/Islanders_(video_game)) [VP via PREV]
- A visible radius sphere shows scoring, and the score is previewed before placement — [same](https://en.wikipedia.org/wiki/Islanders_(video_game)) [VP via PREV]
- Negative-neighbour magnitudes (fan-tested, version-dependent) — [PREV: SteamAH complete guide](https://steamah.com/islanders-complete-guide/) [FAN]:
  - Same-type penalties: City Centre −40, Seaweed Farm −24, Mill −20, Fountain −15, Sawmill −12.
  - Temple: base **−75**, +40 per Statue, −20 for each of 7 industrial or commercial types nearby.
- [CALC] A Temple needs 2 Statues in range just to break even (−75 + 2×40 = +5). Each industrial neighbour cancels half a Statue.
- Community tip: "save the City Pack for as late as possible" — [SteamAH tips](https://steamah.com/islanders-tips-and-tricks-to-plan-forward/) [FAN/SS]. Reviewers say the pack choice should depend on the island you are on — [search summary of reviews](https://gamegrin.com/reviews/islanders-review) [SS]
- **New Shores** — [Turn Based Lovers review](https://turnbasedlovers.com/review/islanders-new-shores-impressions/) [VP]:
  - After each level you pick **1 of 2 island types**, which "will often come with their own bonus/boon".
  - Boons unlock at score checkpoints within a level as a **choice of 2 powers**, activated later. Effects include modifying buildings, spawning flora or fauna, and skipping the level.
  - The game has 44 building types. Some buildings have "hefty base negative scores but strong bonus points".
  - A snow biome "may cut you off from farming-based industries", but the reviewer says most biomes do not change play much.
  - The reviewer: most boons are "far simpler" than they could be, and "Level Up" is noticeably better than the rest, so choice balance is uneven. Dense, formulaic building "is forced" by the scoring.
- Player complaints: "useless building packs / unwinnable maps" (0.27) and randomness (0.39) — [PREV: Vaporlens Islanders](https://vaporlens.app/app/1046030/islanders.md) [AGG]
- Designer (Allmenröder, Grizzly Games): "Can we make it simpler?" The team replaced a day-cycle quota with "more buildings for more points" — [PREV: Game World Observer](https://gameworldobserver.com/2019/06/14/islanders) [VP]

### Inferences
- In Islanders, **space is the cost currency**. Every placement uses up the finite island, and negative neighbours make some spots worse for other buildings. A large ERIGONE planter (2×3) is already a spatial cost in this sense. A reward that adds "−X to neighbours of a different family" would be a pure Islanders-style cost.
- The 1-of-2 pack choice creates exclusion **without ever removing anything the player owns**. It only shapes what comes next. The main complaint, "useless packs", comes from offering two options that both fit the board badly. In ERIGONE, a lock offered as an option should come with a free alternative that fits (the developer's "every offer has a free option" rule already matches this).
- New Shores shows the risk of 1-of-2 power choices: if one option ("Level Up") is clearly better, the choice collapses.

### Gaps
- No current per-building radius or score values verified in-game.
- No designer statement found on why negative neighbours exist or how they are tuned.
- The exact New Shores boon list and checkpoint thresholds were not found.

---

## 4. Dorfromantik: quest failure, tile-stack pressure, hard mode

### Takeaway
Dorfromantik has **no reward-with-a-price mechanic**. Its only "costs" are:
- **opportunity loss** when a count quest fails because you over-built it, or when you close an area that had a quest;
- the **tile stack** as a life bar;
- Hard Mode, which turns parameters up.

Failure is deliberately soft: the failed feature stays usable, and nothing else is penalised.

### Cited Findings
- Exceeding a count quest's number fails it, but "aside from opportunity lost, the game does not penalize the player" — [itemlevel.net quests guide](https://itemlevel.net/dorfromantik-all-about-quests-guide/) [FAN]
- A failed quest's bubble turns red, and the feature "can still be used for future connections" — [Shapes fan wiki](https://shapes.inc/fandom/dorfromantik/challenges) [FAN/SS, low reliability]
- Closing an area that has an active quest fails the quest. Players sometimes fail a quest on purpose to collect the tiles from closing flags when the stack is low — [Steam discussion](https://steamcommunity.com/app/1455840/discussions/0/3185738120273761317) [COM/SS]
- Quest rewards: +100 points and +5 tiles (flag quests: +50 points and +5 tiles). A perfect placement gives +1 tile and 60 points — [PREV: itemlevel.net, progameguides](https://itemlevel.net/dorfromantik-all-about-quests-guide/) [FAN/SS]
- Hard Mode: "fewer quests, steeper difficulty curve and more complex tiles", added because "some players had mastered Classic Mode" — [PREV: GOG patch notes](https://www.gog.com/forum/dorfromantik/master_branch_patch_notes) [SS]
- Designer (Toukana): rebalancing risks hurting "already achieved highscores" — [PREV: 80.lv](https://80.lv/articles/how-dorfromantik-expands-its-cozy-world-through-minimalist-design) [VP]

### Inferences
- Dorfromantik's count quests are an **anti-over-investment cost built into the target**: "at most N of X". The only penalty is the lost reward. This is the softest possible "lock": you may exceed the count, you just do not get paid. An ERIGONE equivalent would be a reward that pays only while the player owns ≤ N planters of a size, rather than banning that size outright.
- Players **deliberately fail quests** when it pays. Soft costs invite calculated trade-offs instead of resentment.

### Gaps
- No cost, lock or exclusive-choice mechanic exists in the main reward loop, so there are no magnitudes to report beyond the above.
- No player-reception data specific to quest failure.

---

## 5. Thronefall: perk drawbacks and mutators (penalties that pay in score)

### Takeaway
Thronefall shows the clearest **paired-number perks**:
- Glass Cannon: +100% damage / −80% health.
- Commander Mode: units and buildings +45% damage / your own damage −60%.
- Warrior Mode: weapon up to +160% / units and buildings −40%.

It also has **content-lock mutators** that pay in score: No Walls +10%, No Towers +20%, No Units +20%. Exclusion comes from **few perk slots** (1 → 2 at level 8 → 3 at level 24 in a fan source; "up to 5" on the store page). It does not come from explicit "this blocks that" rules. The fan page lists no mutually exclusive perks. Designer Tyroller openly notes that "people often don't like when you take things away from them".

### Cited Findings
**Perk slots and drawback perks** — [throne-fall.github.io Leveling](https://throne-fall.github.io/about/leveling.html) [FAN·f; version older than 1.71]
- Perk slots: +1 at level 8 (2 total) and +1 at level 24 (3 total), which implies 1 at the start.
- The store page says "up to 5 perks from 50+" — [PREV: Steam store](https://store.steampowered.com/app/2239150/Thronefall/) [VP]. The fan page and the store disagree, probably because of version changes.

| Perk | Benefit | Cost | [CALC] multipliers |
|---|---|---|---|
| Heavy Armor | +350% health | horse 20% slower at night | HP ×4.5, night speed ×0.8 |
| Commander Mode | units & buildings +45% damage | own damage 60% less effective | ×1.45 army, ×0.4 hero |
| Warrior Mode | weapon grows up to +160% over nights | units & buildings −40% damage from the start | ×2.6 hero (late), ×0.6 army (now) |
| Gladiator School | units train 75% faster | barracks and upgrades +1 gold each | — |
| Glass Cannon | +100% damage | −80% health | dmg ×2, HP ×0.2 (product 0.4) |
| Elite Warriors | units +100% health | night training speed −60% | HP ×2, training ×0.4 |
| Pumpkin Fields | fields +1 gold/day and +900% health | +2 gold to build | — |

- The page lists **no mutually exclusive perks**. Commander Mode and Warrior Mode point in opposite directions, but nothing forbids taking both.

**Mutators (from the same page)**
- **Content-lock pacts:** No Walls (+10% points and XP), No Towers (+20%), No Units (+20%).
- **Others:** Falcon God +20%, God of Destruction +20%, Wasp God +20%, God of Death +20%, Phoenix God +30%.
- Multipliers stack multiplicatively — [PREV: throne-fall.github.io Score](https://throne-fall.github.io/about/score.html) [FAN]
- [CALC] All three pacts together give 1.1 × 1.2 × 1.2 = **×1.584**.

**Build fit and reception**
- A Steam perk guide (v1.71) says Glass Cannon pairs with a tower-damage perk on campaign maps, but becomes "completely unusable" in Eternal Trials, where tanking and healing perks accumulate — [Steam guide](https://steamcommunity.com/sharedfiles/filedetails/?id=3276702564) [COM/SS]
- A fan "deep dive" describes a "Glass Cannon King" archetype that skips health perks for cooldown and damage — [Shapes fan page](https://cf-inc.shapes.inc/fandom/thronefall/deep-dive) [FAN/SS, low reliability]
- Players praise customisable difficulty and modifiers (0.17), and complain about fixed build spots (0.30) and useless perks (0.08) — [PREV: Vaporlens Thronefall](https://vaporlens.app/app/2239150/thronefall.md) [AGG]

**Designer statements** — [Game Developer: Mastering minimalism… Thronefall](https://gamedeveloper.com/design/mastering-minimalism-and-layering-complexity-with-strategy-game-thronefall) [VP]
- Tyroller: they "took away the player's ability to choose what to build and where", leaving timing as the main decision. "people often don't like when you take things away from them".
- The game blocks degenerate placement: "We automatically prevent players from building three walls around the spawn point."
- Goals: "as forgiving as possible" and "reduce frustration as much as possible". Destroyed buildings are "not a big deal", but rebuilt economic buildings produce no gold right away, a soft cost that keeps protection meaningful.
- Thronefall keeps the classic trade-off: a "decision between upgrading your economy and building out your forces".

### Inferences
- Thronefall's drawback perks **multiply one axis and divide another the build may not rely on**. Glass Cannon is great on a tower build where the hero stays back, and useless where the hero tanks. This makes the perk a **build-identity marker**: the cost is cheap only for one kind of build. It suits the developer's "lock 2×3 for power" idea: the lock is nearly free for a small-planter build and expensive for a big-planter one.
- The pacts (No Walls, Towers or Units) are the **purest content lock in the group**, sized at ×1.1–1.2 score each. They are opt-in and set before play [inference from the "winning gives X% more" wording], so they never break a run mid-way.
- Note for ERIGONE's "no movement-stat costs" rule: Heavy Armor uses movement speed (−20% horse speed at night) as its cost. Thronefall does use this kind of cost. No reception data on that perk was found.

### Gaps
- No current (1.71+) perk list with values. The fan page is older, and the in-game values may differ.
- No designer statement specifically on mutators or drawback perks. The Pragmatic Engineer podcast chapter on difficulty was not transcribed.
- No data on mutator pick rates.

---

## 6. BALL x PIT: fusion trade-offs and building choices

### Takeaway
BALL x PIT's cost structure is **slot scarcity**:
- Evolving or fusing two level-3 balls frees a slot, but uses up both parents and needs specific pairs (for evolution).
- Character kits change the slot economy itself. Ballbearer trades every passive slot for double ball slots. Hoary Hoarder keeps only 2 ball slots and turns the rest into passive slots.

Sources disagree on fusion details. No explicit "reward with a drawback" system was found.

### Cited Findings
- Both evolution and fusion need balls at max level 3. Evolution needs a specific compatible pair, and the evolved ball keeps both parents' properties and frees a slot. Fusion combines two level-3 balls without a specific evolution and keeps both abilities. One source says fused balls cannot be fused again — [search summary of guides](https://www.pcgamesn.com/ball-x-pit/evolutions-tier-list) [SS; sources conflict]
- Ballbearer: "trades every passive slot for double the ball slots". Hoary Hoarder: runs only 2 ball slots and turns every other equipment slot into a passive slot — [Dexerto Ballbearer](https://www.dexerto.com/wikis/ball-x-pit/best-the-ballbearer-build/), [Dexerto Hoary Hoarder](https://www.dexerto.com/wikis/ball-x-pit/best-hoary-hoarder-build/) [SS]
- Guide advice: hold level-3 balls for a specific combination when that beats an immediate power boost — [same summary](https://studio-asv.pages.dev/blog/ball-x-pit/ball-x-pit-complete-strategy-guide) [SS/FAN]
- Reception: fusion and evolution is the top praise (0.46). "imbalanced builds push players toward one strategy" (0.11) — [PREV: Vaporlens BALL x PIT](https://vaporlens.app/app/2062430/ball_x_pit.md) [AGG]

### Inferences
- **Character-level slot trades** (Ballbearer and Hoary Hoarder) are the BALL x PIT parallel to ERIGONE's farmer and scythe start choices. A whole slot type is given up for a run, and players accept it because it is chosen *before* the run and defines the build.

### Gaps
- The city-building layer (meta base on a grid, with harvesting) was not researched for spatial costs. No source on building-placement trade-offs was retrieved.
- No exact fusion slot rules from an authoritative source.

---

## 7. Super Fantasy Kingdom (Early Access): where data exists

### Takeaway
Data is thin. There are a few drawback relics (Hellfire: Burn duration −66%, damage ×2), "rule-breaking" kingdom-specific relics, opt-in escalation through Bonfire Outposts (+10% enemy spawns each, max 5), and limited building space as a stated pillar. No reception data on costs.

### Cited Findings
- Hellfire: "Reduce Burn duration by 66% but doubles the damage" — [Destructoid relics guide](https://www.destructoid.com/all-relics-and-how-they-work-in-super-fantasy-kingdom/) [SS]; [raiderking](https://raiderking.com/super-fantasy-kingdom-all-relics-guide/) [SS]
- Amaya's Kingdom relics are available only in their own kingdoms, and each "break a rule" of the game — [Official SFK wiki, Relics](https://wiki.hoodedhorse.com/Super_Fantasy_Kingdom/Relics) [SS; the wiki notes some content is from the demo]
- Prohibition changes the Brewery recipe from water to beer, with 50% boost efficiency — [same](https://wiki.hoodedhorse.com/Super_Fantasy_Kingdom/Relics) [SS]
- Bonfire Outposts: each raises enemy spawns by 10%, max 5 — [PREV: intoindiegames](https://intoindiegames.com/walkthroughs/tips-tricks/super-fantasy-kingdom-advance-level-guide/) [FAN]
- Space as a pillar: "more options than available room" — [PREV: Steam store](https://store.steampowered.com/app/2289750/Super_Fantasy_Kingdom/) [VP]

### Inferences
- [CALC] Hellfire gives ×2 damage for 34% of the duration, so one burn deals about 0.68 of its original total. It front-loads damage, and comes out ahead only when burn is re-applied often or targets die before a normal burn would finish. This is a "different shape, slightly smaller budget" trade: the cost is real, but it depends on the build.

### Gaps
- The SFK "Curse" page exists on the official wiki but returned no readable content. No sentiment data. Early Access content may change.

---

## 8. Key question A: how do placement games make a lock or spatial cost feel like a strategic commitment rather than a punishment?

### Takeaway
Six patterns recur:
1. The cost is **stated in the same line as the benefit** and seen before committing.
2. The cost is **one-shot or predictable**, so it can be prepared for.
3. The cost hits **an axis the intended build does not use**, so its price depends on your build. This is what creates identity.
4. The cost is **opt-in, with a paid multiplier**.
5. The cost is **local or spatial**, so placement skill decides how much it hurts.
6. The payoff is **deferred but permanent** once it arrives.

Costs that read as punishment remove population or engine pieces the player already owns, or hit hardest "when you're vulnerable".

### Cited Findings
- Stated at the decision point: ATS cornerstones describe the wipe in the cornerstone text ("upon choosing this cornerstone") — [Official wiki](https://wiki.hoodedhorse.com/Against_the_Storm/Cornerstones,_Perks_and_Effects) [SS]. Islanders previews points and shows the radius before placement — [Wikipedia](https://en.wikipedia.org/wiki/Islanders_(video_game)) [VP]
- One-shot and predictable: "With some micro management you can make sure the downside doesn't bite you too hard" (Back to Nature); "deleting your wood stocks every year is very strong" (No Quality Control) — [Steam tier list](https://steamcommunity.com/app/1336490/discussions/0/3711559379112561572) [COM·f]
- Cost on an unused axis: Glass Cannon pairs with tower damage but is "completely unusable" in Eternal Trials — [Steam guide](https://steamcommunity.com/sharedfiles/filedetails/?id=3276702564) [COM/SS]. Deserted Caravans (no trading) behind "most satisfying wins" for one player, rated 0 by another — [Steam tier list](https://steamcommunity.com/app/1336490/discussions/0/3711559379112561572) [COM·f]
- Opt-in and paid: Thronefall pacts lock walls, towers or units for +10% or +20% points and XP — [throne-fall.github.io](https://throne-fall.github.io/about/leveling.html) [FAN·f]
- Local and spatial: Loop Hero threats spawn on or next to the tile you placed, and Road Lanterns cap them — [MagicGameWorld](https://www.magicgameworld.com/loop-hero-tile-combinations-resources-guide/) [FAN·f]
- Deferred and permanent: Vampire Mansion + Village gives 3 loops of Ransacked Village (Ghouls, no healing), then a Count's Lands that does not revert if the mansion is removed — [MagicGameWorld](https://www.magicgameworld.com/loop-hero-tile-combinations-resources-guide/) [FAN·f]; [Steam/guide summaries](https://steamcommunity.com/app/1282730/discussions/0/3114771735683732654) [COM/SS]
- Punishment signals: "Losing citizens is not a good plan" (rated 1); "the penalty hurts the most when you're vulnerable" — [Steam tier list](https://steamcommunity.com/app/1336490/discussions/0/3711559379112561572) [COM·f]. Tyroller: "people often don't like when you take things away from them" — [Game Developer](https://gamedeveloper.com/design/mastering-minimalism-and-layering-complexity-with-strategy-game-thronefall) [VP]
- Framing a cost as a deal in flavour text: Woodcutter's Prayer, "If you want to take, you must first give" — [Official wiki snippet](https://wiki.hoodedhorse.com/Against_the_Storm/List_of_annual_Cornerstones) [SS]
- Designer framing: short runs allow tools that are "ridiculous, overpowered, and very situational" — [Game Developer, Eremite](https://www.gamedeveloper.com/business/how-against-the-storm-managed-to-mix-city-building-and-roguelite-play) [VP]

### Inferences
- For ERIGONE's "2×3 can't be bought for the rest of this run, for extra power":
  - Present it like a Thronefall pact: both halves on one card. Show the player's current stake, e.g. "you own 0 / 2 planters of 2×3".
  - Offer it when it is likely to be cheap for that build. That is when it reads as commitment.
  - The developer's "every offer has a free option" rule matches ATS's "decline all" at the altar. The free option keeps the costly one feeling chosen.
- Size benchmarks from the cited games [CALC]:
  - Content-lock pacts pay **×1.1–×1.2** each on score.
  - Two-axis drawback perks pay **×1.45–×4.5** on one axis for **×0.2–×0.8** on another.
  - One-shot stock wipes pay **+100% on a production line**, or **+1 production per building**.
  - ERIGONE's size lock removes one of several planter options rather than a whole category, so it is closer to a pact than to Glass Cannon. That suggests a modest power gain unless 2×3 planters are central to the late game.
- "Take away a card choice": in ATS, cutting choices (4→2) is a **difficulty rung** (P12/P13) and a map modifier, not a reward cost. No game in this set sells a choice cut as the price of a reward, so this is untested territory (see Gaps). One player phrase suggests the risk: costs that bite "when you're vulnerable" feel worst. A choice cut bites hardest exactly when the player needs a specific card.

### Gaps
- No game in this set uses "fewer future card choices" as the price of a reward, and none sells a "can't buy size X" lock in exchange for power. The closest are ATS Deserted Caravans (a system lock) and Thronefall's pacts (opt-in category locks). Reception data on a mid-run size lock does not exist for these games.
- No player-sentiment data that compares costs shown with numbers against costs shown only in words.

---

## 9. Key question B: how do they keep a locked option from ruining a run that already relied on it?

### Takeaway
Every lock found applies **to the future, not to what the player already owns**:
- Placed buildings stay (Islanders cannot even remove them).
- Converted tiles do not revert (Count's Lands).
- Failed quests leave the feature usable (Dorfromantik).
- Pacts are chosen before play (Thronefall).
- Choice cuts shrink *offers*, not owned blueprints (ATS P12/P13).

The one case of losing something owned, ATS Silent Dominion's 3-cornerstone cap, lets the player choose which to delete. ATS also **waives the cost for continuing a line you already own** (Stormforged upgrade: 0 villagers).

### Cited Findings
- Islanders: placed buildings "cannot be removed or built over"; the pack choice affects only the next pack — [Wikipedia](https://en.wikipedia.org/wiki/Islanders_(video_game)) [VP]
- Loop Hero: once a Count's Lands forms, removing the Vampire Mansion does not change it back — [Steam/guide summaries](https://steamcommunity.com/app/1282730/discussions/0/3114771735683732654) [COM/SS]
- Dorfromantik: a failed quest's feature "can still be used for future connections", and there is no penalty beyond opportunity — [Shapes fan wiki](https://shapes.inc/fandom/dorfromantik/challenges) [FAN/SS]; [itemlevel.net](https://itemlevel.net/dorfromantik-all-about-quests-guide/) [FAN]
- ATS Silent Dominion: picking a 4th cornerstone "will force you to delete one of your previous ones", and you choose which — [Official wiki, World Map modifiers](https://wiki.hoodedhorse.com/Against_the_Storm/World_Map_modifiers) [SS]
- ATS Stormforged: the upgrade price for an owned regular cornerstone is 40 meta + **0 villagers**, against 40 + 2 new — [Official wiki table](https://wiki.hoodedhorse.com/Against_the_Storm/Stormforged_Cornerstones) [SS]
- ATS Prestige: P12/P13 reduce *offered* choices from 4 to 2. P16 reduces *starting* blueprints to 2 — [PREV: Fandom Difficulty](https://against-the-storm.fandom.com/wiki/Difficulty) [SS]
- ATS trader assault: the trader stops visiting (sources conflict), but goods already taken are kept — [Gamepressure](https://www.gamepressure.com/newsroom/against-the-storm-attack-the-trader-explained/z84c0a) [SS]; [Steam](https://steamcommunity.com/app/1336490/discussions/0/4209245188605149523) [COM/SS]
- Thronefall: rebuilt economic buildings come back but produce no gold right away, a soft cost instead of a permanent loss — [Game Developer](https://gamedeveloper.com/design/mastering-minimalism-and-layering-complexity-with-strategy-game-thronefall) [VP]

### Inferences
- For ERIGONE, a "2×3 lock" should **never remove or disable 2×3 planters already placed**. It should only remove 2×3 from future shop or offer pools. This matches every case found.
- Two safeguards follow from the evidence:
  - **(a) Offer the lock only when the player owns none, or few, of that size**, or price it by how many they own. This is the inverse of the ATS upgrade discount.
  - **(b) If a lock must touch owned content, let the player pick which piece goes**, as in Silent Dominion.
- Because the developer's mid-stage rule makes costs apply only to **family continuations**, a lock should not cut off the family the player is continuing. Otherwise the reward contradicts the build it was offered to.

### Gaps
- No example was found where a reward cost retroactively disables owned content that a run depended on. So there is no reception data on that worst case, only the inference that designers avoid it.

---

## 10. Key question C: how do mutually exclusive rewards create build identity?

### Takeaway
None of these games relies on explicit "A blocks B" tags. Exclusion is created by:
1. **Pick 1 of N** with no return: ATS 1 of 4 (2 on high Prestige) cornerstones; Stormforged 1 of 3; Islanders and New Shores 1 of 2.
2. **Hard caps on how many you hold**: 3 Stormforged per settlement; 3 annual cornerstones under Silent Dominion; Thronefall's 1–3 (or up to 5) perk slots.
3. **Opposing modifiers** that make two choices work against each other: Thronefall Commander Mode (army ×1.45, hero ×0.4) against Warrior Mode (hero up to ×2.6, army ×0.6).
4. **Character or slot kits**: BALL x PIT Ballbearer against Hoary Hoarder.
5. **Tile state changes**: Loop Hero Blood Grove → Hungry Grove, Village → Ransacked Village.

Identity comes from the player declaring an axis, such as hero versus army or production versus trade, and the costs only being cheap along that axis.

### Cited Findings
- ATS: one annual cornerstone per year from 4 options, cut to 2 at P13. Stormforged: 1 of 3, max 3 per settlement, decline allowed, with no make-up offer — [PREV: Official wiki](https://wiki.hoodedhorse.com/Against_the_Storm/List_of_annual_Cornerstones) [SS]; [Official wiki, Forsaken Altar](https://wiki.hoodedhorse.com/Against_the_Storm/Forsaken_Altar) [SS]
- ATS Silent Dominion: a 3-cornerstone cap with forced deletion of the player's choice — [Official wiki](https://wiki.hoodedhorse.com/Against_the_Storm/World_Map_modifiers) [SS]
- Islanders: 1 of 2 packs per threshold — [Wikipedia](https://en.wikipedia.org/wiki/Islanders_(video_game)) [VP]. New Shores: 1 of 2 island types and 1 of 2 boons, with uneven balance ("Level Up" noticeably better) — [Turn Based Lovers](https://turnbasedlovers.com/review/islanders-new-shores-impressions/) [VP]
- Thronefall: no mutually exclusive perks listed. Commander Mode and Warrior Mode have opposite effects. Slots go 1 → 2 → 3 — [throne-fall.github.io](https://throne-fall.github.io/about/leveling.html) [FAN·f]. A "Glass Cannon King" archetype exists — [Shapes fan page](https://cf-inc.shapes.inc/fandom/thronefall/deep-dive) [FAN/SS]
- BALL x PIT: Ballbearer (no passive slots, double ball slots) against Hoary Hoarder (2 ball slots, the rest passive) — [Dexerto](https://www.dexerto.com/wikis/ball-x-pit/best-the-ballbearer-build/) [SS]
- Loop Hero: removing the grove next to a Blood Grove turns it into a Hungry Grove (execute at 20% instead of 15%, but it can hurt the hero). A Vampire Mansion next to a Village replaces the Village's healing with Ghouls for 3 loops — [MagicGameWorld](https://www.magicgameworld.com/loop-hero-tile-combinations-resources-guide/) [FAN·f]
- ATS designer: players may take "the easiest parts of each source", so the team wants to devalue shortcuts and push commitment to a playstyle — [Game Developer](https://www.gamedeveloper.com/business/how-against-the-storm-managed-to-mix-city-building-and-roguelite-play) [VP]

### Inferences
- For ERIGONE's "some strong rewards lock each other", the cited games suggest building the lock out of **opposing axes** rather than arbitrary tags. Examples: a "big planter" reward that locks 1×1 purchases, against a "dense small planter" reward that locks 2×3. Each strong reward then names the build it belongs to, and taking it declares the run's identity, as with Commander Mode and Warrior Mode.
- A **hold cap** (ATS's 3 Stormforged, or Silent Dominion's 3) is the lightest-weight way to make strong rewards exclusive without writing pairwise blocks. "At most K strong-stage rewards per run" forces the same commitment.
- The New Shores "Level Up" problem shows that exclusivity only creates identity if the options are **close in value for different builds**. If one is better for everyone, the exclusion just removes options.

### Gaps
- No game here shows the UI for "taking A will lock B" ahead of time, so there is no presentation precedent for pairwise locks. The nearest is Silent Dominion's deletion prompt, and its UI was not seen.
- No reception data specific to the 3-cornerstone cap.
