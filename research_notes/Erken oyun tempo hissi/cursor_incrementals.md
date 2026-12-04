# Early-game tempo in cursor-area incremental games (Keep on Mining!, Keep on Mining! Worlds, Nodebuster, peers)

Scope note: researched 2026-12-03. Hard numbers on the very first 1–5 minutes (targets per second, rocks on screen, exact cost multipliers) are **not published** in any official or wiki source I could reach. The Nodebuster Steam guides and the Game Vault guide, which probably hold cost tables, returned HTTP 403/429. Many figures below come from reviewers or from an unofficial fan wiki that reads like SEO content. Each one is labelled. Labels used: **[official]** = Steam store page or patch notes; **[review]** = press or Steam user review; **[fan/unsourced]** = fan wiki or guide with no stated method; **[derived]** = my own arithmetic on cited inputs; **[unverified]** = text from a search snippet whose page I could not open.

Basic facts:
- Keep on Mining! (KoM): EagleEye Games (Norway), released 30 Jul 2025. Steam store: "Very Positive", 91% of 3,139 English reviews. Other aggregators report ~8,325 reviews across all languages. [official] — [Steam](https://store.steampowered.com/app/3769130/); [skich.app](https://skich.app/games/keep-on-mining)
- Keep on Mining! – Worlds (KoMW): same developer, released 30 Mar 2026. English all-time 79% of 780 ("Mostly Positive"). Last 30 days 95% of 140 ("Overwhelmingly Positive"). [official] — [Steam](https://store.steampowered.com/app/4286550/)
- Nodebuster: Goblobin, released 13 Aug 2024, $1.99. 97% of 10,756 English reviews ("Overwhelmingly Positive"). [official] — [Steam](https://store.steampowered.com/app/3107330/Nodebuster/)
- Space Rock Breaker (peer): WAKA WAKA, released 19 Dec 2025. 96% of 2,792 English reviews. [official] — [Steam](https://store.steampowered.com/app/4035270/)

## 1. How is a run/session structured in each game (timer per run, run length, meta upgrades between runs)?

### Takeaway
KoM uses very short **timed sessions**: 15 s at the very start according to one reviewer, extended by upgrades, with ~30 s cited by players later and "never over a minute" estimated. Between sessions the player shops in a permanent skill tree, and the whole game takes ~4–5 h. Nodebuster has **no fixed timer**. Instead your HP is the clock: every hit you land strikes back, and enemies scale up during the run. A run ends at 0 HP, on a boss kill, or by quitting. Neither game has classic prestige in the opening. Nodebuster adds selectable "prestige difficulty" tiers only after the first boss.

### Cited Findings
**Keep on Mining!**
- "At the start of the game, you have 15 seconds to gather resources." Upgrades extend this. The reviewer estimates a run will "never go over a minute". Between runs "you return to the skill tree or start another run." [review] — [Missi the Achievement Huntress](https://www.missitheachievementhuntress.com/keep-on-mining-review/)
- Steam reviews quoted in search snippets describe a **30-second** round, for example "spinning your mouse in a circle for 30 seconds before buying upgrades". This is probably an upgraded timer, but no source confirms that. [unverified] — [Steam reviews](https://steamcommunity.com/app/3769130/reviews/?browsefilter=toprated); [beforeyoubuy.games](https://beforeyoubuy.games/3769130/Keep_on_Mining)
- A round timer clearly exists: a third-party cheat mod offers "Freeze Time or change round timer". [official-adjacent / mod] — [Nexus Mods](https://www.nexusmods.com/keeponmining/mods/1)
- A Steam discussion thread is titled "Timer no fun". Only the title was visible; the content was not read. — [Steam discussion listing](https://steamcommunity.com/app/3769130/discussions/0/686366529729726908/)
- Meta progression: bars are spent on a skill tree that "permanently boost[s] your stats". Leveling up grants talent points, and each point reveals **3 random talent cards**. Choosing a card raises that talent **but also increases rock HP**. Unlocking "the Mine" adds an idle component that mines and crafts bars automatically. [official] — [Steam](https://store.steampowered.com/app/3769130/)
- After the tree is complete, an "Endless Upgrades" patch (11 Aug 2025) added 8 repeatable upgrades whose price "will increase each time it is purchased". [official patch] — [SteamPeaks patch list](https://steampeaks.com/app/3769130/keep-on-mining/patches)
- Total length: "around 4 to 5 hours" ([review](https://www.missitheachievementhuntress.com/keep-on-mining-review/)). Steam reviewers report 100% in about 4–4.5 h ([Steam reviews](https://steamcommunity.com/app/3769130/reviews/?browsefilter=toprated)). One player finished "in one single day" ([Steam discussion](https://steamcommunity.com/app/3769130/discussions/0/686366529729726908/)).

**Keep on Mining! – Worlds**
- Shop items are bought **before a mining session**, and their buffs last one entire session. Items can be upgraded with gems. [official] — [Steam](https://store.steampowered.com/app/4286550/)
- Worlds are bought with talent points from leveling. Each world purchase reveals **5 talent cards, of which you keep 2**. The skill tree has 200+ permanent upgrades. Pickaxes are crafted from bars and have an "Equip Bonus". [official] — [Steam](https://store.steampowered.com/app/4286550/)
- 8 biomes plus a Secret World (unlocked by an artifact map), 6 pickaxes, 64 achievements. The first session purchase usually recommended is "3 Mines". [fan/unsourced] — [keeponminingworlds.wiki FAQ](https://keeponminingworlds.wiki/faq/)
- No energy system is mentioned in any source. Session-timer length for Worlds was not found.

**Nodebuster**
- A run ends when "your health hits zero", when you defeat the boss, or when you end it manually. Enemy health and damage **increase over time during a run**. Defeating the boss unlocks a choice of prestige difficulty. Higher prestige means tougher enemies and more rewards, and prestige 24–25 is mentioned for late grinding. [fan/unsourced guide] — [Mejoress guide](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/)
- HP drain: when you attack a node, "it strikes back and damages you immediately" ([Mejoress](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/)). The drain gets "faster and faster the longer you stay in a wave of enemies" ([Higher Plain Games](https://higherplaingames.com/pc/nodebuster-review/)). [review]
- Two screens: the upgrade skill tree and a "breach session". [review] — [The Mancunion](https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/)
- Structure: bosses give rare resources and "access to the next level". [review] — [Elliot C Smith](https://www.elliotcsmith.com/nodebuster/)
- Total length: "just over four hours" ([Mancunion](https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/)) and 3.5 h ([Higher Plain](https://higherplaingames.com/pc/nodebuster-review/)). Steam reviewers report ~3–4.5 h ([Steam reviews](https://steamcommunity.com/app/3107330/reviews/?browsefilter=toprated)). An aggregated review summary gives 3–6 h ([Vaporlens](https://vaporlens.app/app/3107330/nodebuster.md)).
- Higher Plain describes the goal as "survive 20 waves" and mentions dodging enemy fire. Other sources describe levels/bosses rather than waves, so this may be the reviewer's own terminology. [review, possibly inaccurate] — [Higher Plain Games](https://higherplaingames.com/pc/nodebuster-review/)
- Idle layer: a "Crypto Mine" converts Bits to Netcoin, and Processors upgrade its speed. [fan/unsourced] — [Mejoress](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/)

### Inferences
- Both games make the **run itself very short** (KoM ~15–30 s; Nodebuster bounded by a small HP pool) so the player returns to the shop/tree after only a few dozen seconds. The "meta upgrade" moment is therefore the real early-game beat, and the run is a short burst between purchases.
- Nodebuster's "HP as timer" ties run length to player power. Health upgrades lengthen runs organically, and reviewers name health as the main early bottleneck. KoM instead makes **time itself an upgrade**.
- Both games put the idle layer (KoM's Mine, Nodebuster's Crypto Mine) **after** the active opening and use it to carry the late game. Reviewers describe the arc as active early, semi-idle late ([Vaporlens](https://vaporlens.app/app/3107330/nodebuster.md); [Mancunion](https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/)).
- The genre framing is consistent: "short incremental" priced around $2–7 and finished in ~3–5 h. Pacing targets total length, not endless play.

### Gaps
- Exact KoM timer progression (15 s → ? per upgrade, cap) was not found; the 15 s figure comes from a single reviewer.
- KoM Worlds session length was not found.
- Nodebuster starting max HP, hit-back damage per attack, and typical first-run duration were not found (guides returned 403/429).
- No energy/stamina system was found in any of these games.

## 2. How is the player's damage delivered (hover vs click, attack cadence, area)?

### Takeaway
All three are **hover, not click**. A circle/reticle follows the mouse and auto-attacks whatever is inside it on a fixed interval. The player's skill is positioning and sweeping. Area, cadence and damage are separate upgrade stats, and secondary auto-attackers add damage on top: KoM pickaxes, lightning and lasers; Nodebuster weapons and chain lightning.

### Cited Findings
- KoM: "Hover your cursor over rocks to automatically mine them." Rocks inside the mining area "spawn pickaxes that mine for you". [official] — [Steam](https://store.steampowered.com/app/3769130/)
- KoM: "no clicking and no aiming, just a white mining area that follows the mouse while a timer counts down". A guide says players who park the cursor waste most of the session, and that sweeping dense clusters yields more. [unverified snippet; likely fan guide] — [keeponminingworlds.wiki](https://keeponminingworlds.wiki/guides/beginners-guide/); [tap-guides](https://tap-guides.com/2026/09/03/keep-on-mining-skill-tree-guide/)
- KoM: early tree upgrades improve the "range, power, and speed of mining rocks". Later extra attacks ("laser beams, lightning strikes, giant energy orbs") "cause more damage across the map". [review] — [Higher Plain Games KoM](https://higherplaingames.com/pc/keep-on-mining-review/)
- KoM proc tuning in Patch #4 (6 Aug 2025): Midas Touch chance 15%→20%; Energy Drinker 6%→7%; Inflate Burst given the same chance and a 3-second effect time. [official patch] — [SteamPeaks](https://steampeaks.com/app/3769130/keep-on-mining/patches)
- KoM is "not so wearying on your hand as a clicker game"; no auto clicker is needed. [review] — [Missi](https://www.missitheachievementhuntress.com/keep-on-mining-review/)
- Nodebuster: "move your cursor on top of the enemies while triggering automatic attacks". [review] — [Elliot C Smith](https://www.elliotcsmith.com/nodebuster/). The reticle "fires at invading red square enemies at regular intervals". [review] — [Mancunion](https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/)
- Nodebuster stat upgrades (base values not stated) [fan/unsourced] — [Mejoress](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/):
  - Attack size: Influence +10% ×10 levels, Domain Expansion +50% ×1, B.I.G. +100 ×3.
  - Attack speed: Repeating +20% ×1, Repeat-Repeating +20% ×1.
  - Damage (flat): Power +1 ×15, Proficiency +3 ×10, Potency +6 ×10, Nodeblade +25 ×3, Netblade +100 ×5.
- Nodebuster: drops must be **hovered to collect**, otherwise they vanish when the round ends. [fan/unsourced] — [Mejoress](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/)
- Space Rock Breaker (peer) mines with "guns, missiles, and lasers". The store page does not say whether the player hovers or clicks. [official] — [Steam](https://store.steampowered.com/app/4035270/)

### Inferences
- [derived] Nodebuster's flat damage upgrades total +680 damage (15 + 30 + 60 + 75 + 500), while attack speed gets only +40% in the cited nodes. Late power growth therefore comes mostly from damage and area (and spawn rate, Q3), not from cadence. The early cadence feel is fixed and fast, and the early levers are small flat +1 damage steps.
- Hover + auto-attack removes click fatigue and lets the game raise event density freely. The skill expressed is *where* you are, not *how fast you click*.
- Nodebuster's "hover to collect drops" makes the cursor do two jobs (kill and collect), which keeps hands busy even when killing is easy.

### Gaps
- Base attack interval (seconds per hit), base radius and base damage were not found for either game.
- KoM pickaxe spawn rate per rock and pickaxe hit cadence were not found.

## 3. How dense are targets at the very start, and what spawns/refills them?

### Takeaway
No source gives a count of targets on screen or kills per second. Qualitatively, KoM starts with "a grid field and some rocks" that the timer session then fills, and spawn density is itself an upgrade. Nodebuster spawns enemies continuously, and spawn rate is an upgrade line that can multiply density many times. Players explicitly complain when density drops ("needs more rocks"; little spawns near the end of the timer).

### Cited Findings
- KoM opens with "a grid field and some rocks placed on the map". [review] — [Higher Plain Games KoM](https://higherplaingames.com/pc/keep-on-mining-review/)
- KoM: "Rocks fill the screen, a countdown starts, and the goal is to break as many as you can before it hits zero." [unverified snippet; fan guide] — [keeponminingworlds.wiki](https://keeponminingworlds.wiki/guides/beginners-guide/)
- KoM player feedback, quoted in a snippet: "the 30 second spawn rate is amazing however when the timer runs down to 3 seconds, hardly anything spawns". [unverified snippet] — [beforeyoubuy.games](https://beforeyoubuy.games/3769130/Keep_on_Mining)
- KoM Steam review: "7/10 needs more rocks" (Michelle, 3.5 h). [review] — [Steam reviews](https://steamcommunity.com/app/3769130/reviews/?browsefilter=toprated)
- KoM rocks respawn during a session: the cheat mod exposes "respawn of rocks… pick what ore/rock, rate of spawns, and area". [mod] — [Nexus Mods](https://www.nexusmods.com/keeponmining/mods/1)
- KoM Patch #4: "Gilded Treasure" ore spawn count 40→50; regular chest spawn chance 0.5%→0.6%. [official patch] — [SteamPeaks](https://steampeaks.com/app/3769130/keep-on-mining/patches)
- KoM rock composition: a full node gives 1 ore, other pieces give 5 nuggets, and rocks have "a small chance to give you 1–3 nuggets". [player post] — [Steam discussion](https://steamcommunity.com/app/3769130/discussions/0/686366529729726908/)
- KoMW marketing: mining escalates to "chaotic levels of destruction". [official] — [Steam](https://store.steampowered.com/app/4286550/)
- Nodebuster spawn-rate upgrades: Crowding +50% ×15, Swarming +200% ×1, Infesting +100% ×5, Overloading +400% ×5. Red enemies drop Bits, blue drop Nodes, and yellow Processors spawn occasionally. [fan/unsourced] — [Mejoress](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/)
- Nodebuster: "The screen gets busy fast", and "even busier!" after automating attacks and collection. [review] — [Higher Plain Games](https://higherplaingames.com/pc/nodebuster-review/)
- Nodebuster: blue enemies "appear later" (not at the start). [review] — [Mancunion](https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/)

### Inferences
- [derived] If Nodebuster's spawn-rate bonuses stack additively (not confirmed), their sum is +3,450% (750 + 200 + 500 + 2,000). That means late-game spawn density reaches **~35× the starting density**. The opening is therefore comparatively sparse, and the "busy screen" is something the player buys.
- In both games **density is a purchasable stat** and also the reward the player sees. Upgrades make the screen visibly fuller, so the player sees the power gain in the playfield, not just in numbers.
- KoM's complaint about spawns drying up near the end of the timer suggests the spawn schedule or rock pool is front-loaded within a session. Players notice and dislike a density drop at the end of a session.
- Rare "treasure" events (40–50 ore burst; ~0.5% chests) add spikes on top of steady density.

### Gaps
- No numeric rocks-on-screen, enemies-on-screen, or kills/breaks per second exist for the first minutes of any of these games. Measuring would require play-testing or frame-counting gameplay video; I did not do this.
- KoM's rock refill rule (continuous spawn vs. fixed field) is only indirectly confirmed via the mod options.

## 4. How quickly does the first upgrade come, and how frequent are upgrades in the first minutes?

### Takeaway
No source gives a clocked time-to-first-upgrade. The structure implies a purchase after every short run or every few runs. One unsourced fan figure says KoM's first 50-bar upgrade takes 2–3 min of play. Players praise KoM's first 20–30 minutes as the best part and say upgrades are "small, but there are a lot". Nodebuster's opening is more often called "slow and grindy" until health upgrades are bought.

### Cited Findings
- KoM(W): the recommended first buy is "Ore Value Level 1 (costs 50 bars)". "Your first 50 bars should arrive within 2–3 minutes of active play." [fan/unsourced, SEO-style page] — [keeponminingworlds.wiki beginner guide](https://keeponminingworlds.wiki/guides/beginners-guide/)
- KoM: "The upgrades … don't feel as big, they are small, but there are a lot." You "really see the difference in how many resources you can collect each run." [review] — [Missi](https://www.missitheachievementhuntress.com/keep-on-mining-review/)
- KoM Steam reviewers [review] — [Steam reviews](https://steamcommunity.com/app/3769130/reviews/?browsefilter=toprated):
  - brettboy555 (6.1 h): "the best part of the game was the first 20–30 minutes."
  - vatszero (4.9 h): "For the first few hours there is a good loop of getting meaningful upgrade you can feel."
  - mai (5.1 h): "a perfectly slow beginning, a way too exciting middle and a very boring end."
  - Alex (4.7 h): "Getting new upgrades was such the dopamine hit."
- KoM: a "skill tree lull in the middle of the game where nothing new is happening" ([Higher Plain KoM](https://higherplaingames.com/pc/keep-on-mining-review/)) and a "lull in being able to afford any upgrades as you get closer to the end" ([incrementaldb](https://www.incrementaldb.com/community/review/5998)). [review]
- KoM level-ups give a talent card choice (3 random cards) ([Steam](https://store.steampowered.com/app/3769130/)). Level-up frequency/XP curve was not found.
- Nodebuster: early progress is often described as "slow and grindy" (weight 0.58 in an aggregated review summary). The early game is more active, then shifts to semi-idle. [aggregated reviews] — [Vaporlens](https://vaporlens.app/app/3107330/nodebuster.md)
- Nodebuster: "the first two hours are … a brutal battle of small gains that feel bigger than they are". Health is the main blocker. [review] — [Higher Plain Games](https://higherplaingames.com/pc/nodebuster-review/)
- Nodebuster: a guide advises running "a few quick rounds to collect Bits … then spend them on basic tech-tree upgrades", with damage first and survivability second. [unverified snippet; page 403] — [Game Vault guide](https://game-vault.net/wiki/Guide:Nodebuster_Beginners_Guide)
- Nodebuster: "Very chill with little challenge beyond the first hour" (peppage, 3.4 h). Another reviewer: "a pure dopamine machine beginning to end" (Mythrax, 6.4 h). [review] — [Steam reviews](https://steamcommunity.com/app/3107330/reviews/?browsefilter=toprated)
- Nodebuster milestones tab: rewards bits or nodes for reaching kill thresholds, a second reward stream besides the tree. [review] — [Mancunion](https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/)

### Inferences
- [derived, low confidence] With 15–30 s runs, a "2–3 min to first 50 bars" figure would mean roughly **4–12 runs before the first purchase**. That seems slow given reviewers' praise for the opening. Either the fan figure is wrong, or cheaper/free first nodes exist. Treat it with caution.
- The reported early pattern in both games is **many cheap, small, visible increments** rather than a few large ones. The "felt" gain shows up as more stuff collected per run, not as a stat sheet.
- Both games add a second decision stream on level-up or milestones (KoM talent cards; Nodebuster milestones) alongside the shop. The player gets a decision from two directions in the early minutes.
- Nodebuster's early "slow and grindy" reputation fits its HP-limited runs: until health is upgraded, runs are short *and* unproductive. KoM's fixed timer guarantees a minimum harvest per run.

### Gaps
- No measured time-to-first-upgrade or upgrades-per-minute for minutes 1–5 in any game.
- No XP/level curve for KoM talent cards.
- Nodebuster's first-node costs were not found (Steam guides rate-limited).

## 5. What is known about upgrade cost growth (multiplier per level) and income growth?

### Takeaway
No source gives a per-level cost multiplier for any of these games. Only scattered data points exist: KoM node L1 = 50 bars, max-level branch totals in the thousands, "price increases each purchase" for endless upgrades, and Nodebuster "each level costs more". Income growth is driven by multiplicative ore-value sources (pickaxe ×2.22, halo +0.25× to all) plus density and area increases. KoM also has a self-imposed difficulty tax: every talent card raises rock HP.

### Cited Findings
- KoM Endless Upgrades: "price … will increase each time it is purchased". Affects Ore Value, XP Increase, Pickaxe Stats, and 2× double ore/XP chance. [official patch] — [SteamPeaks](https://steampeaks.com/app/3769130/keep-on-mining/patches)
- KoM(W) cost points [fan/unsourced] — [keeponminingworlds.wiki](https://keeponminingworlds.wiki/guides/beginners-guide/):
  - Ore Value L1 = 50 bars, and L3 requires "800 bars total across the branch".
  - Max-level totals: Ore Value 12,000; Mining Speed 20,000; Gem Value 30,000; Mine Output 35,000; Explosion Anomaly 50,000; Artifact Spawn 90,000.
  - Mine Output L5 = +50%; gem upgrade to 3 Mines = +15% output.
- KoM(W) income multipliers: Dynamo pickaxe "2.22x ore value multiplier"; Halos "+0.25x to your all-multiplier" (+0.5x with Halo Absorption). [fan/unsourced] — [keeponminingworlds.wiki](https://keeponminingworlds.wiki/guides/beginners-guide/)
- KoM: "for every card you take, the rocks gain HP and become harder to destroy" ([incrementaldb review](https://www.incrementaldb.com/community/review/5998)). The Steam page confirms that choosing a card "increases rock HP" ([Steam](https://store.steampowered.com/app/3769130/)).
- KoM late-game: upgrade requirements become "absurdly high and do basically nothing" (vatszero, 4.9 h) ([Steam reviews](https://steamcommunity.com/app/3769130/reviews/?browsefilter=toprated)). "Outside of the core upgrades, absolutely nothing is balanced at all" ([incrementaldb](https://www.incrementaldb.com/community/review/5998)). [review]
- KoM economy chain: rocks → ores/nuggets → smelted 1:1 into bars → bars buy tree nodes and craft pickaxes. [player post] — [Steam discussion](https://steamcommunity.com/app/3769130/discussions/0/686366529729726908/); [Steam](https://store.steampowered.com/app/3769130/)
- Nodebuster: "Most nodes have multiple levels, and each level costs more." [review] — [Higher Plain Games](https://higherplaingames.com/pc/nodebuster-review/)
- Nodebuster currencies by tier: Bits (red enemies, basic), Nodes (blue, intermediate), Cores (bosses, late), Netcoin (converted from Bits in the Crypto Mine, high tier), plus SP and Processors. [fan/unsourced] — [Mejoress](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/)
- Nodebuster: "after about half to two thirds of the game, the numbers increase exponentially" (search snippet). The late game "sped through … as if it hadn't been balanced out". [unverified snippet / review] — [Higher Plain Games](https://higherplaingames.com/pc/nodebuster-review/)
- A Nodebuster community spreadsheet of prices per level is referenced on the Steam guides hub but was not accessed. — [Steam guides](https://steamcommunity.com/app/3107330/guides/)

### Inferences
- [derived, speculative] If the 800-bar figure covered only Ore Value L1–L3 with geometric pricing from 50, then 50r + 50r² = 750 gives r ≈ 3.4× per level. The wording "across the branch" may include other nodes, so this is **not** a reliable multiplier. It only suggests steep per-level growth on early nodes.
- Both games handle late-game cost escalation with **new currencies/tiers** (Nodebuster) or **new resource types and worlds** (KoM/KoMW), so early cheap nodes stay cheap while new sinks arrive. Reviewers still report the late game as a grind or abrupt, so the curve breaks down late, not early.
- KoM's "card raises rock HP" is a cost-of-power rule. Each power pick makes targets tankier, which keeps time-to-kill (and so event tempo) roughly in a band instead of letting it run away.

### Gaps
- No per-level cost multiplier or income-per-minute curve is published or derivable from reliable sources for KoM, KoMW or Nodebuster.
- Nodebuster cost tables likely exist in Steam guides or the spreadsheet (HTTP 429/403 during this session). A follow-up fetch could close this gap.

## 6. What did the developers say (devlogs, Steam announcements, interviews) about pacing, "satisfying" feel, or design intent?

### Takeaway
Almost nothing. Neither EagleEye Games nor Goblobin has a findable interview or devlog about pacing or feel. Official text is limited to store taglines ("short incremental", "experimental", "chaotic levels of destruction") and terse patch notes ("Did some game balance!"). Design intent therefore has to be read from the mechanics and from player and press reception.

### Cited Findings
- KoM store tagline: "a short incremental mining game". [official] — [Steam](https://store.steampowered.com/app/3769130/)
- KoMW keeps "the core gameplay loop" of KoM and adds "many more worlds, upgrades, artifacts, pickaxes". Mining reaches "chaotic levels of destruction". [official] — [Steam](https://store.steampowered.com/app/4286550/)
- KoM Patch #4 header: "Did some game balance!" (spawn and proc chance tweaks, see Q3/Q2). Later patches cover controller support (24 Nov 2026) and bug fixes. No pacing commentary. [official patch] — [SteamPeaks](https://steampeaks.com/app/3769130/keep-on-mining/patches)
- KoM developer reply on a bug thread (rocks becoming unbreakable a few seconds into a session): "I just put out a patch and I'm very confident that this bug is fixed." [unverified snippet] — [Steam discussion](https://steamcommunity.com/app/3769130/discussions/0/766311764554162823/)
- Nodebuster store tagline: "a short, experimental incremental game about busting nodes and destroying reality". [official] — [Steam](https://store.steampowered.com/app/3107330/Nodebuster/)
- An EverybodyWiki page claims the developer called it a merge of "classic arcade games with modern incremental mechanics". No primary source is cited, so this is weak. — [EverybodyWiki](https://en.everybodywiki.com/Nodebuster)
- Reception on feel:
  - Nodebuster "aimed at being a somewhat relaxing experience"; the sound design "keeps the game casual rather than adding needless pressure" ([Elliot C Smith](https://www.elliotcsmith.com/nodebuster/)).
  - Nodebuster "an active experience, not a passive idle one"; "undeniably addictive" ([Higher Plain](https://higherplaingames.com/pc/nodebuster-review/)).
  - Nodebuster "the constant feeling of getting stronger" is the core appeal ([Vaporlens](https://vaporlens.app/app/3107330/nodebuster.md)).
  - KoM "pretty lights and nice sounds" gave "the dopamine", but the ending is "extremely anticlimactic" ([incrementaldb](https://www.incrementaldb.com/community/review/5998)).
  - KoM negative view: "I didn't feel in control of anything; it just happened … Nothing changes from the first smash to the last" (5/10) ([Higher Plain KoM](https://higherplaingames.com/pc/keep-on-mining-review/)).
- Peers listed as "similar to Nodebuster": Idle Spiral, DEFRAG, Snakecremental, GLONK ([nodal.gg](https://nodal.gg/game/nodebuster-3107330)). Gamebrain suggests Keep on Mining!, Incredicer, Max Manos ([gamebrain.co](https://gamebrain.co/games-like/space-rock-breaker)). Pachincro: Prelude on itch.io describes itself as inspired by Nodebuster ([itch.io collection](https://itch.io/c/2544601/games)). Their mechanics were not verified.

### Inferences
- The genre's stated intent is brevity ("short") plus spectacle escalation ("chaotic destruction"), not depth. The feel players praise is visible constant growth with light/sound feedback.
- The main criticism of KoM (low agency, "it just happened") suggests that hover-auto-mining alone can feel passive. The early game holds up better than the mid/late game because the visible growth rate is highest there.

### Gaps
- No developer interview, devlog or GDC-style talk found for EagleEye Games or Goblobin. Steam announcement bodies were truncated on SteamPeaks, and the full KoM Patch #1/#6 text was not read.
- Peer games (Space Rock Breaker, GLONK, DEFRAG, Idle Spiral) were not researched in depth. Only Space Rock Breaker's store page was read, and it does not state hover vs. click.
