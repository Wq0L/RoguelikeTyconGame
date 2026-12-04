# Player sentiment on tempo and pacing: Keep on Mining!, Nodebuster, Brotato, Vampire Survivors and similar games

Method and reliability notes (read first):
- I could not read raw Steam review text. Steam's review JSON endpoint redirected, and retrying with cookies was blocked in this environment. Review-theme data therefore comes from **Vaporlens**, an automated (LLM-based) Steam review summarizer. Its "weight" values are relative mention frequencies, not verified counts, and its theme labels are machine-written summaries, not player quotes. Treat them as **impressions**.
- **Verified facts** are developer patch notes (read through the Steam News API), fetched editorial reviews, and one fetched Steam discussion thread. Items marked "(search snippet)" were not fetched in full. Their wording comes from search-result summaries, so they are weaker.
- Review counts differ between snapshots and sites. The figures below are approximate as of 2025–2026.
- No Reddit threads were retrieved. The searches returned Steam, itch.io and editorial pages instead.

## Q1 — What do positive reviews repeatedly credit for the "satisfying/addictive" feel?

### Takeaway
Across both sub-genres, praise centers on a few things: constant visible progress ("numbers go up"), a steady upgrade cadence where each purchase changes something, short sessions or runs that "never overstay their welcome", and late-game spectacle (lasers, hordes melting). Bullet heavens add power fantasy and build synergies. Cursor incrementals add the satisfaction of finishing 100% of the game in one or two sittings.

### Cited Findings
**Keep on Mining! (cursor/mining incremental, released 2025-07-30)**
- The rating is Very Positive. Counts vary by snapshot: about 3,043 English reviews on one store snapshot, and about 8,073 total on Steambase — [Steam store](https://store.steampowered.com/app/3769130/Keep_on_Mining!/), [Steambase](https://steambase.io/games/keep-on-mining/reviews)
- In August 2025 the developer reported 100K+ copies sold and 93% positive reviews (verified dev post) — [Steam news, 2025-08-16](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/1808061939401719)
- Vaporlens positive themes (impression): "Highly enjoyable and relaxing"; an addictive mining/idle loop where players enjoy watching efficiency climb and "numbers go up" (weight 0.21); "Satisfying skill tree progression" with a steady upgrade pace (0.15); reaching 100% is quick, with little grind; each unlock gives consistent progress that suits short sessions (0.09); late-game spectacle such as lasers and plasma balls (0.03) — [Vaporlens: Keep on Mining!](https://vaporlens.app/app/3769130/keep_on_mining)
- An editorial review says the game is short enough not to overstay its welcome (search snippet) — [TrendingNow review](https://discover.trendingnow.games/reviews/keep-on-mining-review)

**Nodebuster (cursor incremental, 2024)**
- About 97% positive of about 13,910 reviews (Overwhelmingly Positive), and about 10,112 English reviews on a store snapshot. These are aggregator figures that vary by date — [Steambase](https://steambase.io/games/nodebuster/reviews), [Steam store](https://store.steampowered.com/app/3107330?l=english)
- Vaporlens top positive theme (weight 1.0): "excellent pacing that ensures it never overstays its welcome". Also "Rewarding Progression & Skill Tree" (0.49), a steady sense of getting stronger with meaningful upgrades introduced at a good pace; "Immersive Audio-Visual Design" (0.21), covering particles and sound; "Satisfying 'Numbers Go Up' Mechanic" (0.03); "Evolving idle/active gameplay" (0.13), which starts active (aiming) and becomes semi- or fully idle later — [Vaporlens: Nodebuster](https://vaporlens.app/app/3107330/nodebuster)
- The Mancunion review calls it "all-killer-no-filler" in a genre where grindy monotony is common. The reviewer finished in just over four hours and wrote: "It's pure dopamine until you reach the finish line." Breach sessions need active input early and become idle-friendly near the end — [The Mancunion, 2025-05-08](https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/)

**Brotato (bullet heaven / arena roguelite)**
- Vaporlens: "Addictive and enjoyable gameplay" (0.44), including "easy to pick up"; time-to-fun is "Fun immediately" (0h). The store advertises "Fast runs (under 30 minutes)", waves last 20–90 s, and measured session length is about 0.3 h. "Short run length" and "Rewarding progression system" are listed as what keeps players engaged — [Vaporlens: Brotato](https://vaporlens.app/app/1942280/brotato)
- A blog reviewer notes very short waves (20 s for wave 1, rising to 60 s by wave 9), so a stat can be boosted massively within minutes. They say it got them into a flow state faster than any other game that year, call it "narcotic", and describe it self-correcting: too easy and the wave ends and things get harder; too hard and you die fast and restart easy — [mssv.net, 2023-08-29](https://mssv.net/2023/08/29/brotato/)

**Vampire Survivors (bullet heaven)**
- Vaporlens: "Addictive and engaging gameplay" (0.87, the strongest theme overall); "Extensive unlockable content" (0.5); "Short and engaging sessions" (0.19) and "Quick runs" (0.1), at about 30 min per run; "Fun weapon combos and synergies" (0.18); "Bullet hell mechanics" (0.13); "Destroying hordes of enemies" (0.1). Time-to-fun anchors at "Unlocking new items and upgrades", about 15 min in — [Vaporlens: Vampire Survivors](https://vaporlens.app/app/1794680/vampire_survivors)
- TechRadar (Julian Benson, 2022-05-28) credits "The numbers on the screen are going up". Gold buys permanent boosts that give sessions "a sense of grander purpose", and spells incinerate clumps of enemies at random — [TechRadar](https://www.techradar.com/features/vampire-survivors-is-everything-i-resent-in-a-game-and-i-cant-stop-playing-it)
- The Conversation (Peter Howell, University of Portsmouth) credits several elements. One is the near-miss effect: failed runs still feel "close to reaching the next level" or to another chest. Others are multilayered rewards (gold between runs, achievements), pacing that alternates dominance with rising tension, and minimal controls (auto-attack plus movement only) — [The Conversation](https://theconversation.com/vampire-survivors-how-developers-used-gambling-psychology-to-create-a-bafta-winning-game-203613)
- NME describes a distinctive power fantasy where runs snowball into clearing hundreds of enemies (search snippet) — [NME](https://www.nme.com/features/vampire-survivors-is-this-weeks-must-play-indie-hit-3150513)

**Genre framing**
- Wikipedia's description of incremental games: the rapid growth of cost, power and rewards is what makes them fun and satisfying (search snippet) — [Wikipedia: Incremental game](https://en.wikipedia.org/wiki/Incremental_game)

### Inferences
- Mapping to the requested design elements:
  - **Visible power growth and "numbers go up"** is credited in all four games.
  - **Frequent, impactful upgrades** are credited mainly in the cursor incrementals' skill trees and in the bullet heavens' level-up and synergy choices.
  - **Short runs or sessions** are credited explicitly in all four.
  - **Constant breaking or killing with screen chaos** is credited mostly in the bullet heavens and in late-game spectacle in Keep on Mining!.
  - **Numbers popping** as a visual effect is not named separately in the data I found. It is folded into "numbers go up" and audio-visual praise.
- "Never overstays its welcome" is the cursor-incremental version of "satisfying". Players reward these games for ending before the loop wears out.
- In Brotato, short wave and round lengths act as an anti-boredom mechanism: they give a decision point and a visible stat jump every 20–90 s.

### Gaps
- No verbatim Steam player quotes for Keep on Mining! or Nodebuster. The theme labels are Vaporlens summaries.
- No separate evidence on damage-number popups or hit feedback as a named praise driver.

## Q2 — What do negative or mixed reviews say about pacing (slow start, grind, run length)?

### Takeaway
In the cursor incrementals the dominant complaint is the opposite of a slow start: the games are "short, repetitive" and the late game turns into an AFK or unsatisfying grind. Weak idle components are also criticized (Keep on Mining!'s mine, Nodebuster's misleading "idle" tag). In the bullet heavens the dominant complaint is repetition. Vampire Survivors also has a sizeable "slow start" theme, nearly as large as its "well-paced" praise. Screen chaos cuts both ways: it is praised, but readability, flashes and performance are criticized.

### Cited Findings
**Keep on Mining!** (Vaporlens, impression) — [Vaporlens](https://vaporlens.app/app/3769130/keep_on_mining)
- The top negative is "Short, Repetitive, Grindy Gameplay" (0.52), especially in the late game.
- Disappointment with the short length, weak ending and unimpactful upgrades (0.13).
- The idle mine is called "Useless", and passive gains are seen as too small next to active play (0.14).
- Late-game upgrades feel "Unsatisfying", with little visual impact or strategic choice (0.13). The talent system is "Unbalanced" (0.11).
- On pacing, progression is either too fast (it ends quickly) or too slow (monotonous) (0.05). An early-game complaint, "Boring Early Mining", is small (0.02).
- Desire for more content such as more ores and prestige systems (0.20).
- An editorial review calls the game repetitive, with nothing changing in gameplay (search snippet) — [TrendingNow review](https://discover.trendingnow.games/reviews/keep-on-mining-review)

**Nodebuster** (Vaporlens, impression) — [Vaporlens](https://vaporlens.app/app/3107330/nodebuster)
- "Unbalanced Progression & Difficulty" (0.58): early progress can be slow and grindy, while later challenges become trivial and the late game becomes an AFK grind.
- "Short, Repetitive, Lacks Content" (0.55), finished in 3–5 h. "Short Experience, Demands More Content" (0.35).
- "Tedious Milestones & Achievements" (0.02), grinding beyond a normal playthrough. "Misleading 'Idle Game' Tag" (0.02): it demands active input.
- "Intense Visual Effects & Performance Issues" (0.09): screen shake, bright flashes, eye strain, frame drops.

**Brotato**
- Vaporlens: "Repetitive gameplay loop" (0.37, top complaint); "Character and balance issues" (0.29); "Frustration with luck dependence" (0.08); "Difficulty spikes" mainly after wave 20 (0.05); late-game performance problems when the screen gets crowded (0.08). Vaporlens found no explicit early-game complaint, only a weak "Worth playing despite initial impressions" (0.03) — [Vaporlens: Brotato](https://vaporlens.app/app/1942280/brotato)
- The blog reviewer says early waves are so sparse that you spend time chasing enemies. They find the turret build the most boring (you sit still), and say the game felt relaxing for about 20 minutes and then produced only regret, a compulsion complaint rather than a boredom one — [mssv.net](https://mssv.net/2023/08/29/brotato/)

**Vampire Survivors**
- Vaporlens:
  - "Slow start" (0.24), roughly equal to "Well-paced progression system" (0.23). Its time-to-fun stance is "Fun then drops", with friction from "Shallow gameplay".
  - "Repetitive gameplay mechanics" (0.29), "Mindless gameplay" (0.11), "Lack of enemy diversity" (0.11).
  - Grind cited under Frustration (0.07).
  - "Overwhelming visual effects" and "Readability issues" (0.03); performance issues (0.26) and drops during long sessions (0.09).
  - "The inevitability of death at 30 minutes" (0.02).
  - Source: [Vaporlens: Vampire Survivors](https://vaporlens.app/app/1794680/vampire_survivors)
- TechRadar: the game "didn't look like an idle clicker for the first ten hours". The author resents that the run boils down to picking up gems and choosing level-ups — [TechRadar](https://www.techradar.com/features/vampire-survivors-is-everything-i-resent-in-a-game-and-i-cant-stop-playing-it)
- A forum poster notes that levels last 30 minutes while they had not yet survived past 15, so run length is a barrier for new players (search snippet) — [Straight Dope forum](https://boards.straightdope.com/t/vampire-survivors-fun-indie-rogue-lite-game-with-72-000-overwhelmingly-positive-reviews-on-steam-costs-3)

**General incremental "slow start" debate**
- One incremental reviewer argues that some of the best incremental/idle games were "bad" or "slow" at first before they opened up. This defends a slow start (search snippet) — [IncrementalDB review](https://www.incrementaldb.com/community/review/6171)

### Inferences
- In short cursor incrementals, the "slow start" complaint is minor (Keep on Mining! 0.02). Nodebuster's "early progress slow" sits inside a broader "unbalanced progression" theme. The bigger pacing risks are a late game that collapses into AFK grind and upgrades that stop changing anything visible.
- In bullet heavens, the slow-start complaint is strongest in Vampire Survivors, where a run is a fixed 30 minutes and the first minutes have a weak starting kit. Brotato's waves are 20–60 s, so the sparse opening is short-lived, and Vaporlens shows almost no early complaint.
- Idle or passive systems that are weaker than active play are named as "useless" (Keep on Mining!'s mine). Players notice when an idle layer doesn't pull its weight.
- Visual intensity carries real risk. Nodebuster's flash and screen-shake complaints led to accessibility patches (see Q3).

### Gaps
- Several itch.io comments about slow starts in other incrementals appeared only as search snippets, and their exact post URLs were not verified. Examples: about an hour spent clearing rocks in the middle; losing interest after not being able to do anything in the first couple of minutes; waiting for energy to recharge; a developer conceding the early game was probably too slow. They are excluded as unverified.
- A reviewer's description of Vampire Survivors' "slow, rough opening" with an underpowered first character appeared in a search snippet without a confirmed URL.
- No Reddit sentiment was captured.

## Q3 — Are there examples of devs changing early pacing after feedback, and what changed?

### Takeaway
The clearest documented pacing response in this set is Vampire Survivors' Hurry mode (patch 0.4.2, April 2022), which halves real run time. Players found it underwhelming because the timer ran faster but XP and power did not keep up. The two cursor incrementals responded with smaller generosity and QoL tweaks rather than early-pacing overhauls: affordable-upgrade markers, auto-equip, higher drop and chest rates, auto-collect, and toggles for flashing effects. Keep on Mining!'s developer explicitly chose to keep the game short. One itch.io incremental shows a direct early-game speed-up recipe.

### Cited Findings
**Vampire Survivors: Hurry mode**
- Added in patch 0.4.2 (April 2022). The in-game timer runs at double speed, so the 30-minute mark arrives after about 15 real minutes. It is unlocked via the Sorceress' Tears relic in the 4th stage and then applies to all stages — [Game*Spark (JP), 2022-04-06](https://www.gamespark.jp/article/2022/04/06/117529.html), [Prima Games](https://primagames.com/tips/how-to-unlock-hurry-mode-in-vampire-survivors), [GamesEar](https://www.gamesear.com/indie-games/vampire-survivors-newly-added-hurry-mode-lets-you-finish-a-run-in-half-the-time)
- Player reaction in a 28-comment Steam thread (April 2022):
  - The original poster said it feels like "50% less exp" mode, because enemies come faster but kill speed doesn't.
  - Another player said "in it's current state it's largely useless" and wanted true double game speed instead.
  - Others used it niche-wise for gold farming or for reaching late bosses faster.
  - Source: [Steam discussion](https://steamcommunity.com/app/1794680/discussions/0/3275813740944636542)
- Reward figures conflict. One guide claims +25% XP, while the community says the mode effectively gives less XP. I found no official numbers — [Prima Games](https://primagames.com/tips/how-to-unlock-hurry-mode-in-vampire-survivors), [Steam discussion](https://steamcommunity.com/app/1794680/discussions/0/3275813740944636542)

**Keep on Mining!** (all from verified Steam news posts)
- Pre-launch day-one QoL: affordable skill-tree upgrades are marked with a plus icon. The dev: "Now there is no need to hover over every single upgrade" — [Steam news, 2025-07-24](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/1806064758605965)
- Patch #1: better newly crafted pickaxes auto-equip, and a tooltip explains Ore Value. The dev said they may "perhaps tweak the balance a bit" — [Steam news, 2025-07-31](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/1806698490686704)
- Patch #4, the main balance patch (no rationale given): Midas Touch chance 15%→20%, Gilded Treasure ore spawns 40→50, chest chance 0.5%→0.6%, Energy Drinker trigger 6%→7%, plus skill-tree price adjustments — [Steam news, 2025-08-05](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/1807332909538026)
- "Endless Upgrades" update: eight repeatable upgrades with rising prices after the skill tree is complete. It extends the late game rather than changing the early game — [Steam news, 2025-08-10](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/1807332909706332)
- The dev declined large content updates to keep "a short and sweet experience", citing "a lot of good suggestions & feedback from players" and a possible sequel — [Steam news, 2025-08-16](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/1808061939401719)
- Sequel "Keep on Mining! - Worlds" announced in February 2026 with a larger skill tree, pickaxe crafting and upgrades, and artifact rarities — [Steam news, 2026-02-04](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/1823825466493443)

**Nodebuster** (verified Steam news posts, August–September 2024)
- Added an upgrade with a chance to auto-collect enemy drops (less manual collecting), a CRT-effect toggle, and a hidden cursor in battle — [Steam news, 2024-09-03](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/6240387642473407362)
- Added an option to disable flashing effects and an alternate colour palette for the upgrade tree — [Steam news, 2024-08-23](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/5875595438692820441)
- Added an option to darken the screen transition, and fixed a bug that let players go past prestige 25 — [Steam news, 2024-08-17](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/6909171012603850203)

**Brotato** (wave tuning, search snippets from wiki patch pages)
- 0.5.9: slightly fewer enemies in waves 14–17. 0.5.10: slightly fewer enemies in waves 8 and 11. 0.6.0.7: "tweaked most waves". 1.1.2.0: "tweaked some waves". None mentions wave duration — [Brotato Wiki 0.5.9](https://brotato.wiki.spellsandguns.com/Patch_0.5.9), [0.5.10](https://brotato.wiki.spellsandguns.com/Patch_0.5.10), [0.6.0.7](https://brotato.wiki.spellsandguns.com/Patch_0.6.0.7), [1.1.x](https://brotato.wiki.spellsandguns.com/Patch_1.1.*.*)
- The May 2026 "All Pain No Gain" update buffed weapons that felt non-viable "especially in early waves", and added fog in waves 5–7, 10–12 and 16–18 (search snippet) — [Nintendo Everything](https://nintendoeverything.com/brotato-all-pain-no-gain-update-announced-patch-notes-nightmare-difficulty-new-character-weapon-more/)

**Smaller incremental example: Dwarf Eats Mountain (itch.io)**
- The devlog "Another patch making early game faster" makes these changes:
  - The player now starts with 5 free housings and 6 free miners.
  - Early unit and upgrade costs, scaling and requirements are lowered further.
  - The forge and laboratory are gated behind 7 miners and 4 runners, to make the early game "slightly less overwhelming and punishing".
  - Anti-rock turrets no longer need T2 prestige, because they "feel too crucial and fun to use".
  - The post states the dev's own goal and does not cite specific player feedback. The post is about a year old; the build is dated 2026-03-01.
  - Source: [itch.io devlog](https://greenwizardgames.itch.io/dwarf-eats-mountain/devlog/1102041/another-patch-making-early-game-faster)

### Inferences
- The response patterns cluster as follows:
  - **Compress time**: Vampire Survivors' Hurry mode.
  - **Be more generous early**: Dwarf Eats Mountain's free starting units and cheaper early costs; Keep on Mining!'s higher drop and chest rates.
  - **Gate complexity until it is useful**: Dwarf Eats Mountain's forge and lab gating.
  - **Remove friction**: plus icon, auto-equip, auto-collect.
  - **Pull fun features earlier**: Dwarf Eats Mountain's turrets moved out of prestige.
- The Hurry mode reaction is a useful warning: speeding up the clock without scaling player power felt like a penalty. Players asked for faster game speed, not a faster timer.
- Brotato's tuning mostly reduced enemy counts in mid and late waves, which suggests difficulty spikes there rather than a slow start drew the feedback.

### Gaps
- No Nodebuster patch explicitly about early-game speed was found.
- No Brotato wave-duration change was verified. The wiki pages appeared only as search snippets.
- I found no developer statement directly linking a pacing patch to "slow start" complaints in these four games.

## Q4 — Any differences between "cursor incrementals" and "bullet heaven" sentiment?

### Takeaway
Cursor incrementals are judged as complete, finite experiences of a few hours. Praise means "tight, never overstays", and the main complaint is "too short, repetitive late game, AFK grind, weak idle layer". Bullet heavens are judged as replayable loops of short runs over tens to hundreds of hours. Praise means "addictive, quick runs, synergies, power fantasy", and the main complaints are repetition and mindlessness, a slow start in Vampire Survivors, and visual clutter or performance at peak chaos.

### Cited Findings
- **Length expectations differ sharply.** Nodebuster takes 2–7 h (Vaporlens), and The Mancunion finished in about 4 h. Brotato completion is about 50 h, endgame about 300 h, with sessions of about 0.3 h. Vampire Survivors completion is about 60 h, with sessions of about 0.5 h — [Vaporlens: Nodebuster](https://vaporlens.app/app/3107330/nodebuster), [The Mancunion](https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/), [Vaporlens: Brotato](https://vaporlens.app/app/1942280/brotato), [Vaporlens: Vampire Survivors](https://vaporlens.app/app/1794680/vampire_survivors)
- **Top praise differs.** The cursor incrementals' top theme is pacing and value ("never overstays its welcome", weight 1.0 for Nodebuster). The bullet heavens' top theme is addictiveness (0.87 for Vampire Survivors, 0.44 for Brotato) — same Vaporlens sources as above.
- **Top complaint differs.** Cursor incrementals: "Short, Repetitive…" (Keep on Mining! 0.52, Nodebuster 0.55). Bullet heavens: "Repetitive gameplay" (Brotato 0.37, Vampire Survivors 0.29), with Vampire Survivors adding "Slow start" (0.24) — [Vaporlens: Keep on Mining!](https://vaporlens.app/app/3769130/keep_on_mining), [Vaporlens: Nodebuster](https://vaporlens.app/app/3107330/nodebuster), [Vaporlens: Brotato](https://vaporlens.app/app/1942280/brotato), [Vaporlens: Vampire Survivors](https://vaporlens.app/app/1794680/vampire_survivors)
- **The idle layer matters only in cursor incrementals.** Nodebuster is praised for evolving from active to idle, but also criticized for a misleading idle tag. Keep on Mining!'s idle mine is called useless — [Vaporlens: Nodebuster](https://vaporlens.app/app/3107330/nodebuster), [Vaporlens: Keep on Mining!](https://vaporlens.app/app/3769130/keep_on_mining)
- **Critics compare the genres directly.** TechRadar frames Vampire Survivors as an idle clicker in disguise, which suggests the two genres share the "numbers go up" core — [TechRadar](https://www.techradar.com/features/vampire-survivors-is-everything-i-resent-in-a-game-and-i-cant-stop-playing-it)
- **The cursor-incremental wave is visible.** itch.io has a "nodebuster" tag for Nodebuster-likes. Community comments are split between "clone craze" fatigue and "made incrementals fun again" (comments as search snippets) — [itch.io nodebuster tag](https://itch.io/games/tag-idle/tag-nodebuster)

### Inferences
- In a cursor incremental, the risk shifts from "slow start" to "the end comes too soon, or the middle and late game becomes waiting". In a bullet heaven, the risk is the first minutes of each run, repeated many times, and the 30-minute commitment.
- A hybrid (roguelite runs with cursor or incremental upgrades) can borrow from both. From cursor incrementals: finite length and a visible skill-tree payoff every few minutes. From bullet heavens: short runs, early power spikes, chests, and near-miss "one more run". It should avoid both failure modes: a long, sparse opening of each run, and a late game that turns AFK or stops showing visible change.
- Keep on Mining!'s developer kept the game short and moved expansion into a sequel. That indicates the short format is deliberate and commercially viable (100K+ copies, 93% positive by the dev's own report).

### Gaps
- No quantitative comparison exists across many games in each sub-genre. This compares four games plus anecdotes.
- Reception of newer cursor incrementals (for example the same developer's Orbital Madness, released October 2026) was not researched.
