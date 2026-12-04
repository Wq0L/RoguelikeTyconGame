# Early-game tempo in Brotato, Vampire Survivors and other bullet-heaven / arena roguelites (first 1-5 minutes)

Research date: 2026-12-03. Wiki numbers reflect each wiki's current page, which may change with patches. Labels used below: **[verified]** = stated on a primary or wiki source I read. **[snippet]** = seen only in a search-result summary, full page not read. **[estimate]** = my own arithmetic or inference from verified numbers. Nothing labelled [estimate] was measured in-game.

## 1. Concrete early timings (first wave/round length, first level-up, first shop) and how they ramp

### Takeaway
Brotato's numbers check out exactly. Wave 1 is 20 s, each wave adds 5 s up to 60 s at wave 9, waves 10-19 are 60 s, and wave 20 (the boss wave) is 90 s. A shop follows every wave, so the player makes about 5 shop decisions within the first ~2.5 minutes of combat. Vampire Survivors has no rounds. Its tempo comes from a very cheap first level (5 XP, so 3 blue gems) on a curve that rises by a fixed step: +10 XP per level up to level 20, then +13, then +16. Brotato's curve is also gentle: (level+3)², so 16 XP for the first level.

### Cited Findings
**Brotato: wave lengths [verified]**
- "The first wave only last 20 seconds, but the duration increases with 5 seconds for each wave until the duration has reached 60 seconds." Waves 1-9 are 20/25/30/35/40/45/50/55/60 s, waves 10-19 are 60 s each, and wave 20 is 90 s. A run is 20 waves. — [Brotato Wiki: Waves](https://brotato.wiki.spellsandguns.com/Waves)
- The Chinese wiki has the same table: 20, 25, 30 … 60 s, then wave 20 at 90 s. It says that in Endless mode wave 20 and every later wave last 60 s. — [Biligame Brotato wiki: Enemies](https://wiki.biligame.com/brotato/Enemies)
- Conflict note: a third-party guide says Endless wave 20 is 60 s while its own table lists 90 s. The 90 s figure is for normal (non-endless) runs. — search summary of [SimpleGameGuide](https://simplegameguideorg.pages.dev/how-many-waves-brotato-have) [snippet]
- Endless mode continues past wave 20 "until you die". You can toggle it in the Danger menu or in the shop after wave 19. — [Brotato Wiki: Waves](https://brotato.wiki.spellsandguns.com/Waves)
- A reviewer's description: "The wave ends instantly: 20s for wave 1, increasing to 60s by wave 9." — [Adrian Hon, mssv.net](https://mssv.net/2023/08/29/brotato/)

**Brotato: shop and level-up cadence [verified]**
- At the end of each wave, all remaining Materials are bagged, and all Consumables and Loot Crates are picked up. A shop follows every wave, and the next wave starts from it. — [Brotato Wiki: Waves](https://brotato.wiki.spellsandguns.com/Waves)
- XP formula: "XP Required = (Level + 3)*(Level + 3)". The first level-up costs 16 XP, the next 25 XP. Cumulative totals are 16 (L1), 41 (L2), 805 (L10), 4,310 (L20) and 7,700 (L25). — [Brotato Wiki: Experience](https://brotato.wiki.spellsandguns.com/Experience)
- "Whenever you Level Up, you gain +1 Max HP and an Upgrade at the end of the wave." The level-up gives instant HP, but the upgrade choice waits until the wave ends. The main XP source is the green material that enemies drop. Harvesting gives XP and shop money "in equal amounts". — [Brotato Wiki: Experience](https://brotato.wiki.spellsandguns.com/Experience)
- In the shop "You buy as many weapons or items as you like"; re-rolling "costs increasing gold each time." — [Adrian Hon, mssv.net](https://mssv.net/2023/08/29/brotato/)
- After each round you pick a stat bonus if you levelled up, then spend money on weapons and items. A run is 20 rounds "lasting from 20 to 90 seconds". — [SUPERJUMP](https://superjumpmagazine.com/brotato-is-a-tasty-roguelike-snack)

**Vampire Survivors: XP curve and first level-up [verified]**
- Level 1→2 costs 5 XP. Each level costs 10 XP more than the last up to level 20 (2→3 = 15, 3→4 = 25), then +13 per level for 21-40 and +16 per level from 41. Levels 20 and 40 add a one-time extra 600 and 2,400 XP, offset by +100% Growth until the next level. — [Vampire Survivors Wiki: Level up](https://vampire.survivors.wiki/w/Level_up)
- Cumulative XP: L2 = 5, L3 = 20, L4 = 45, L5 = 80, L6 = 125, L10 = 405, L15 = 980, L20 = 1,805, L21 = 2,600, L30 = 5,466.5, L40 = 9,886.5. The wiki notes that its chart values after level 20 don't exactly match its stated rule (for example 266.5 vs 208 for 21→22). — [Vampire Survivors Wiki: Level up](https://vampire.survivors.wiki/w/Level_up)
- A level-up pauses the game and offers "3 or 4 unique options" (weapons and passives). The 4th option's chance scales with Luck. The player gets brief invulnerability after choosing. — [Vampire Survivors Wiki: Level up](https://vampire.survivors.wiki/w/Level_up)
- Blue gems "grant up to 2 XP" and green gems up to 9 XP. Red gems hold anything above that. — [Vampire Survivors Wiki: Experience Gem](https://vampire.survivors.wiki/w/Experience_Gem)
- An unofficial claim that XP per level is "8n²" contradicts the wiki's linear-increment rule. Treat it as wrong or unverified. — [itch.io comment](https://itch.io/post/10422513) [snippet]

**Vampire Survivors: run length and the minute clock [verified]**
- Mad Forest (the first stage) has a 30:00 time limit. From 30:00 the Reaper appears and clears the screen, and "For every minute past 30, another Reaper spawns." — [Vampire Survivors Wiki: Mad Forest](https://vampire.survivors.wiki/w/Mad_Forest)
- Enemies normally arrive in waves, "one wave every minute". — [Vampire Survivors Fandom: Enemies](https://vampire-survivors.fandom.com/wiki/Enemies) [snippet; fandom pages returned HTTP 402 when fetched]

**Other games [mixed confidence]**
- 20 Minutes Till Dawn: you survive 20 minutes against ever-increasing enemies. The solo developer (flanne) aimed for a game that is quick to play and short, but "not casual" (translated from Japanese). — [GameBusiness.jp developer interview, 2022-06-15](https://www.gamebusiness.jp/article/2022/06/15/20252.html)
- Halls of Torment: one guide says the Haunted Caverns final boss (Lord of Pain) spawns at the end of a 30-minute timer and clears the remaining monsters. Another guide puts the Imp Chieftain at the 24-minute mark, while a third says he appears "a few minutes" in. These sources conflict. — [PCInvasion guide](https://www.pcinvasion.com/?p=373851), [GamePressure](https://www.gamepressure.com/newsroom/halls-of-torment-how-to-beat-lord-of-pain-first-final-boss-explai/zc5acc) [snippet]
- Deep Rock Galactic: Survivor: each level ends with a boss. Levelling up offers a choice of upgrades from XP gems, and ore, artifacts and overclocks upgrade the build. Early access opened 2024-02-14, and the full PC release was 2025-09-17. — [Wikipedia: DRG: Survivor](https://en.wikipedia.org/wiki/Deep_Rock_Galactic:_Survivor)
- DRG: Survivor adds upgrades both by levelling up and from a shop after each stage. — [Video Games on SI, early-access impression](https://videogames.si.com/features/deep-rock-galactic-survivor-early-access-impression) [snippet]
- Preview description of DRG: Survivor: mine minerals, hit a kill quota, and reach the drop pod within a 30-second extraction timer. — [Video Games on SI, first look](https://videogames.si.com/features/deep-rock-galactic-survivor-first-look) [snippet]
- Up to four guns, plus overclocks unlocked by taking a weapon to level 12. — [PC Gamer review](https://www.pcgamer.com/games/roguelike/deep-rock-galactic-survivor-review) [snippet]

### Inferences
- [estimate] Brotato's total combat time for waves 1-20 is (20+25+…+60) + 10×60 + 90 = 360 + 600 + 90 = **1,050 s ≈ 17.5 min**, plus shop time. Waves 1-5 add up to 150 s, so the player sees **5 shop screens in the first 2.5 minutes of combat**, about one meaningful decision every 20-40 s.
- [estimate] Brotato's (L+3)² curve means the first level costs 16 XP. Wave-1 enemies drop 1 material (Baby Alien) or 3 (Tree), and materials double as XP. That points to roughly one level in wave 1 and about 1 level per wave early on. I did not measure this. Because the curve grows quadratically with level, later waves keep about the same level-per-wave rhythm even though they last longer and spawn more enemies.
- [estimate] In Vampire Survivors the first level-up needs only 5 XP (three blue gems at ≤2 XP each). Combined with a minimum of 15 enemies on screen from 0:00 (see section 2), the first level-up probably arrives within the first ~10-20 s. Level 5 needs 80 XP and level 10 needs 405 XP. Each step only costs 10 XP more than the previous one, so early level-ups come in a near-constant stream instead of slowing sharply.
- The two genres split up "decisions" differently. Brotato **delays** the level-up choice to the end-of-wave shop, which keeps combat uninterrupted. Vampire Survivors **pauses** combat for every level-up, so the player gets very frequent micro-decisions.

### Gaps
- No primary source gives a measured "time to first level-up" for either game. The figures above are arithmetic estimates.
- I found no patch note showing that Brotato's early waves were ever lengthened or shortened, so the 20 s → 60 s ramp appears unchanged since early access. Patch 1.1.2.0 "Tweaked some waves" with no details. — [SteamDB / Brotato wiki patch pages](https://brotato.wiki.spellsandguns.com/Patch_1.1.*.*) [snippet]
- Stage length in DRG: Survivor is unverified. One page claiming 5-7 minutes per stage is hosted on an unrelated mirror domain, so I treated it as unreliable.
- Halls of Torment's XP curve and level-up frequency: not found.

## 2. Enemy/target density and spawn speed in the first minute

### Takeaway
Vampire Survivors scripts density per minute: on Mad Forest at least 15 enemies with a 1.0 s spawn interval at 0:00, 30 at 1:00, 50 at a 0.5 s interval at 2:00 plus a guaranteed bat swarm, and up to 80-100 by minutes 7-8. Brotato deliberately starts sparse. Reviewers note that in early waves "you're chasing them down", and only 2-3 enemy types (Baby Alien, Tree, rare Looter) appear in wave 1. Both games give the starting weapon an attack every ~1.2-1.35 s.

### Cited Findings
**Vampire Survivors: Mad Forest spawn table [verified]**
- 0:00: Pipeestrello bats, **minimum 15 enemies, interval 1.0 s**. — [VS Wiki: Mad Forest](https://vampire.survivors.wiki/w/Mad_Forest)
- 1:00: Zombie + Little Pipeestrello, minimum 30, interval 1.0 s, plus a Glowing Bat carrying a level-1 chest that can evolve a weapon. — [VS Wiki: Mad Forest](https://vampire.survivors.wiki/w/Mad_Forest)
- 2:00: bats, minimum 50, interval **0.5 s**, and a **Bat Swarm at 2:05 with 100% chance** (×3, up to 2 repeats). — [VS Wiki: Mad Forest](https://vampire.survivors.wiki/w/Mad_Forest)
- 3:00: Skeletons, minimum 40, interval 0.25 s, plus a Glowing Bat chest. 4:00: Skeleton + Ghost, minimum 30. 5:00: Green Mudman, minimum 10, a Mantichana boss with chest, and a Flower Wall event (30 s). — [VS Wiki: Mad Forest](https://vampire.survivors.wiki/w/Mad_Forest)
- 7:00: minimum 80 (interval 0.5 s) and a bat swarm with 80% chance. 8:00: Zombies, minimum 100. 10:00: Giant Mantichana boss with an evolution chest and a 60 s Flower Wall. — [VS Wiki: Mad Forest](https://vampire.survivors.wiki/w/Mad_Forest)
- Stage modifiers on Mad Forest: enemy speed ×1.1, player speed ×1.1, enemy health ×1, enemy minimum ×1, XP ×1. — [VS Wiki: Mad Forest](https://vampire.survivors.wiki/w/Mad_Forest)
- Hard cap: if more than 400 gems are on the ground, further XP goes into a single red gem. — [VS Wiki: Experience Gem](https://vampire.survivors.wiki/w/Experience_Gem)

**Vampire Survivors: starting-weapon cadence [verified]**
- Whip: 10 damage, 100% area, amount 1, **cooldown 1.35 s**. Its level-ups add +1 projectile at level 2 and then damage/area, but the cooldown stays the same. — [VS Wiki: Whip](https://vampire.survivors.wiki/w/Whip)
- Magic Wand: 10 damage, **cooldown 1.2 s**, amount 1, pierce 1. — [VS Wiki: Magic Wand](https://vampire.survivors.wiki/w/Magic_Wand)

**Brotato: early density [verified / review]**
- Enemies that first appear in wave 1: Tree, Baby Alien, and Looter (a 10% chance spawn). Chaser first appears in wave 2. Material drops: Baby Alien 1, Chaser 1, Tree 3, Looter 8. Elites drop 10. — [Biligame Brotato wiki](https://wiki.biligame.com/brotato/Enemies)
- The Looter's spawn rule is a 10% chance 25 s into a wave, then every 15 s. The same page also mentions a 100-enemy cap per wave. — [Biligame Brotato wiki](https://wiki.biligame.com/brotato/Enemies)
- "In early waves there are so few enemies that you're chasing them down." Later, "When the enemies get tougher, faster, and start shooting things, it's harder." — [Adrian Hon, mssv.net](https://mssv.net/2023/08/29/brotato/)
- On the first two difficulty levels Brotato is "not quite getting to the level of screen-filling chaos of Vampire Survivors". — [SUPERJUMP](https://superjumpmagazine.com/brotato-is-a-tasty-roguelike-snack)
- Brotato starting Pistol (tier 1): 12 damage, **1.2 s** attack speed, range 400, pierces 1 enemy (−50% damage to the second). At tier 4 it reaches 0.87 s. — [Brotato Wiki: Pistol](https://brotato.wiki.spellsandguns.com/Pistol)
- "Aiming and attacking is automatic, so all you do is move." Brotato "has much shorter waves and a much smaller map" than Vampire Survivors. — [Adrian Hon, mssv.net](https://mssv.net/2023/08/29/brotato/)

### Inferences
- [estimate] The genre's shared starting tempo is **one automatic attack every ~1.2-1.35 s**, about 45-50 attacks in the first minute, aimed at a small, readable number of weak targets. Density scales up long before attack cadence does.
- Vampire Survivors uses a **minimum on-screen count** plus a spawn interval, not a fixed wave size. The screen is never empty, and killing faster just makes the game spawn more to refill the minimum. That keeps the XP flow tied to the player's kill speed. The 2:05 guaranteed bat swarm acts as a scripted "first spike" inside the first minutes. [interpretation of the wiki table]
- Brotato instead keeps early arenas sparse and solves "boredom" with **very short waves (20-30 s) and an immediate shop**. The waiting is short because the wave ends, not because many enemies are present.

### Gaps
- Brotato per-wave spawn group sizes and spawn intervals for waves 1-5 are not published on either wiki page I read. They live in the game data files.
- I found no Vampire Survivors source giving XP per early enemy (Pipeestrello). Only the gem caps of ≤2 and ≤9 XP are documented.
- Early spawn density for 20 Minutes Till Dawn, Halls of Torment and DRG: Survivor: not found.

## 3. What developers said about pacing, feel and the start; pacing changes in patches

### Takeaway
Direct developer statements on early-game pacing are scarce. None of the developers explained "why the start feels good" in numbers. What exists: Galante says roguelikes beat RPGs that "end" just as combat gets good, his gambling-industry background only shaped the chest openings, and he "didn't have a vision" and cares little for balance. flanne aimed for short, stress-relieving, "dopamine" play. Gervraud's stated goal was to combine survivor-likes with auto-chess shops. One concrete tempo patch exists: Vampire Survivors added Hurry mode (a 2× clock). A secondary source says it later received an XP bonus.

### Cited Findings
**Luca Galante / poncle (Vampire Survivors)**
- Galante: "I felt like playing 30 hours of story mode was actually the tutorial". He argues that many RPGs/JRPGs end just as their combat gets good, and that the roguelike formula fixes this. — [GamesRadar+](https://www.gamesradar.com/games/roguelike/i-felt-like-playing-30-hours-of-story-mode-was-actually-the-tutorial-too-many-rpgs-and-jrpgs-end-after-their-combat-really-gets-good-vampire-survivors-creator-says-which-is-where-the-roguelike-formula-is-so-great) [headline only; body truncated in fetch]
- A Game Informer interview (summarized by Game Developer) says Galante's gambling-app programming background shaped only the treasure-chest openings, not the overall design. He described his design approach as "mercenary": taking individual assets from a sprite pack and coding attack patterns on the spot. — [Game Developer](https://www.gamedeveloper.com/design/vampire-survivors-development-sounds-like-an-open-source-fueled-fever-dream) [snippet]
- Galante "didn't have a vision" when he started. Search summaries of the same PC Gamer piece say he spent "quite a lot of time testing with just two or three weapons" and doesn't care for game balance "that much". — [PC Gamer](https://www.pcgamer.com/vampire-survivors-creator-didnt-have-a-vision-when-he-started-making-the-game-that-allowed-him-to-quit-his-job/) [snippet; article body not retrievable]
- Galante told IGN he has "no idea" why the game became so successful. — [PCGamesN](https://www.pcgamesn.com/vampire-survivors/creator-roguelike-successful) [snippet]
- A Noclip documentary covers the design history. Per 80.lv's summary, the team later deliberately made some visuals "crappier" to replicate the original look. — [80.lv](https://80.lv/articles/vampire-survivors-developer-on-its-design-sudden-success)
- Galante uses a "movie ticket comparison" for fun-per-price, and the article headline says "short games rule". — [GamesRadar+](https://www.gamesradar.com/games/roguelike/on-steam-alone-i-probably-have-3-000-hours-nobody-loves-vampire-survivors-more-than-its-creator-who-once-thought-nobody-would-play-it-for-more-than-two-hours-and-ironically-says-short-games-rule) [snippet]
- Academic commentary (not the developer): the 30-minute mark works as a "successful" run, which makes shorter runs feel like near misses. The piece links this to "just-one-more-go" gambling psychology. — [University of Portsmouth blog](https://corporate-governance.docstore.port.ac.uk/news-events-and-blogs/blogs/popular-culture/vampire-survivors-how-developers-used-gambling-psychology-to-create-a-bafta-winning-game) [snippet]

**Tempo-related patch: Hurry mode (Vampire Survivors)**
- Patch 0.4.2 (April 2022, early access) added a mode that doubles the in-game timer, so waves arrive every 30 s instead of every minute. — [Game*Spark (JP)](https://www.gamespark.jp/article/2022/04/06/117529.html) [snippet]
- Patch 0.7.3 reportedly gives Hurry mode a 25% XP bonus. — [Gamepur patch summary](https://gamepur.com/?p=367551) [snippet; secondary source]. A Steam player argued that Hurry doubles spawn speed without matching XP; this probably predates the bonus. — [Steam discussion](https://steamcommunity.com/app/1794680/discussions/0/3275813740944636542) [snippet]
- The 1.0 notes say that in Hurry mode, Twitch chat can trigger events every 30 s instead of every minute. — [GameSpot 1.0 patch notes](https://gamespot.com/articles/vampire-survivors-1-0-patch-notes-new-stage-and-modes/1100-6508498/) [snippet]

**Thomas Gervraud / Blobfish (Brotato)**
- Brotato is by French solo developer Thomas Gervraud (Blobfish), made in Godot. Early access began 2022-09-27 and full release was 2023-06-23. — [Wikipedia: Brotato](https://en.wikipedia.org/wiki/Brotato) [snippet]
- Gervraud's stated goal, from a press quote: to appeal to "a very specific niche" by combining survivor-likes with autochess-style shops. — [DEV Community article quoting press material](https://dev.to/wlz/why-brotato-bet-on-godot-and-gdscript-the-free-2d-engine-behind-a-1-million-copy-potato-4ip7) [snippet; secondary]
- The same article speculates (the author's view, not the developer's) that 20-90 s waves followed by a full-stop shop give the runtime a natural breathing point to clean up bullets and pickups. — [DEV Community](https://dev.to/wlz/why-brotato-bet-on-godot-and-gdscript-the-free-2d-engine-behind-a-1-million-copy-potato-4ip7) [snippet; speculation]
- Development was handed to Evil Empire in September 2025, with Blobfish overseeing. — [Worthplaying](https://worthplaying.com/article/2025/9/29/news/147770-brotato-development-taken-over-by-rogue-prince-of-persia-dev-evil-empire-new-content-coming-in-october) [snippet]
- Reviewer view: short waves give Brotato a pacing that "doesn't feel quite as relentless" as Vampire Survivors. — [Digital Trends via search](https://digitaltrends.com/?p=3377739) [snippet]
- Reviewer view: "Whenever it feels too easy, the wave ends and things get harder." — [Adrian Hon, mssv.net](https://mssv.net/2023/08/29/brotato/)

**flanne (20 Minutes Till Dawn)**
- flanne said Vampire Survivors and Nova Drift showed a shortage of "games that relieve stress while purely releasing dopamine" and named them as the main influences. The game was meant to let players live out many "power fantasies" (ninja with a magic dagger, mage with a submachine gun). — [GameBusiness.jp interview](https://www.gamebusiness.jp/article/2022/06/15/20252.html) (translated)
- Unlike Vampire Survivors, the player controls aim and shooting as well as movement. — [Wikipedia: 20 Minutes Till Dawn](https://en.wikipedia.org/wiki/20_Minutes_Till_Dawn) [snippet]

**Funday Games / Ghost Ship (DRG: Survivor)**
- The developer interview I could read gives no pacing details. It only calls the game "inspired by bullet heaven roguelikes like Vampire Survivors". — [Rogueliker interview](https://rogueliker.com/deep-rock-galactic-survivor-interview/)
- A review says DRG: Survivor's runs "are a lot more time-limited than many of its competitors", which keeps sessions bite-sized. — search summary of [Yahoo/Gamespot coverage](https://malaysia.news.yahoo.com/deep-rock-galactic-survivor-adds-180320659.html) [snippet]

### Inferences
- The clearest developer-side pacing principle is Galante's: **get to the good part of combat immediately and end the run before it wears out**. The roguelike loop compresses the RPG power curve into minutes. This is my reading of his RPG remark, not a direct quote about early timing.
- Hurry mode shows that poncle treated **clock speed as the tempo knob**: halving the time per scripted wave, then compensating with XP. The early-game spawn schedule itself was not reworked.

### Gaps
- I found no GDC talk or postmortem by poncle, Blobfish, flanne or Chasing Carrots on early-game pacing.
- The Game Informer interview with Galante was never published online, and the Noclip documentary transcript was not available to me.
- A quoted DRG: Survivor developer line about avoiding an "endless 30-minute chore" run surfaced only in a search summary. I could not verify its source, so do not use it as a quote.
- A Galante remark about earlier mobile clones forcing "very short rounds" followed by ads surfaced only in a search summary. I could not tie it to a specific outlet.
- I found no Brotato developer statement explaining why wave 1 is 20 s.

## 4. Keeping the late-game chaos/power-fantasy contrast while starting fast

### Takeaway
Both games start with **one weak weapon at ~1.2-1.35 s cadence against few targets**, then scale *quantity* (enemy minimums, projectile amount, weapon slots, evolutions) much faster than they scale the starting cadence. The contrast is built in through scripted density ramps (VS: 15 → 50 → 100 minimum enemies by 8:00), hard caps that keep performance stable (VS 400-gem cap, a reported 100-enemy cap in Brotato), late difficulty spikes (Brotato elite/horde waves at 11-18, boss at 20; VS Reaper at 30:00), and a fixed end point (30 min / 20 waves / 20 min).

### Cited Findings
- VS density ramp on Mad Forest: minimum 15 at 0:00 → 30 at 1:00 → 50 at 2:00 → 80 at 7:00 → 100 at 8:00, with spawn intervals down to 0.25-0.5 s. Boss/chest carriers arrive at 1:00, 3:00, 5:00, 7:00, 9:00 and 10:00, some with evolution-capable chests. — [VS Wiki: Mad Forest](https://vampire.survivors.wiki/w/Mad_Forest)
- VS weapons grow by *amount* and damage, not cooldown: Whip level 2 is "Fires 1 more projectile"; at max level Whip has damage 40 (+30), area 120% and amount 2. — [VS Wiki: Whip](https://vampire.survivors.wiki/w/Whip)
- VS XP curve plateaus: the per-level cost rises by only +10/+13/+16, with one-off 600/2,400 XP walls at L20/L40 softened by +100% Growth. — [VS Wiki: Level up](https://vampire.survivors.wiki/w/Level_up)
- VS hard cap: 400 gems on the ground, then XP merges into a red gem. — [VS Wiki: Experience Gem](https://vampire.survivors.wiki/w/Experience_Gem)
- VS end condition: the Reaper at 30:00 clears the screen, and one more spawns each minute after that. — [VS Wiki: Mad Forest](https://vampire.survivors.wiki/w/Mad_Forest)
- Brotato late spikes depend on Danger level. Danger 0-1 has no challenge waves. Danger 2-3 has one, and Danger 4-5 has three, at waves 11/12, 14/15 and 17/18 (the third always Elite; otherwise 40% Horde / 60% Elite). Wave 20 has one or two bosses. — [Brotato Wiki: Waves](https://brotato.wiki.spellsandguns.com/Waves)
- Brotato's Pistol improves from 1.2 s to 0.87 s and from 12 to 50 damage across four tiers. Power mostly comes from carrying up to six weapons and from items. — [Brotato Wiki: Pistol](https://brotato.wiki.spellsandguns.com/Pistol) (the six-weapon slot count is general knowledge and not verified in this session)
- Brotato's late game is harder because enemies get "tougher, faster, and start shooting things". — [Adrian Hon, mssv.net](https://mssv.net/2023/08/29/brotato/)
- Players and reviews describe Vampire Survivors runs as "screen-filling chaos", which Brotato does not reach on low difficulty. — [SUPERJUMP](https://superjumpmagazine.com/brotato-is-a-tasty-roguelike-snack)
- 20 Minutes Till Dawn frames the payoff explicitly as "power fantasy" through build combinations. — [GameBusiness.jp](https://www.gamebusiness.jp/article/2022/06/15/20252.html)

### Inferences
- **Start fast, but small.** Both games make the first decision come almost immediately (VS: 5 XP; Brotato: shop at 0:20). The first minute stays visually calm, though: a single weapon and 15 bats in VS, or a sparse arena in Brotato. The early speed comes from **decision frequency and short loops**, not from early chaos.
- **Power scales by multiplication, not tempo.** Starting cadence barely changes, and the late spectacle comes from more projectiles, more weapons, evolutions and much denser enemies. That keeps the early game readable and makes the late game feel earned.
- **Short early segments, longer later.** Brotato's 20 → 60 s ramp front-loads shops: 5 shops in 150 s versus 1 shop per 60 s later. VS achieves the same effect with a cheap early XP curve and spawn minimums that refill as fast as the player kills.
- **Fixed endpoint.** A hard timer (30:00 Reaper, wave 20, 20:00 dawn) caps the run before the power fantasy goes stale. Galante's "end before it gets boring" view of RPGs fits this pattern, though that is my interpretation.

### Gaps
- No primary source quantifies how often the player levels up in minutes 1-5 of a real VS or Brotato run. Gameplay telemetry or frame-counted videos would be needed.
- The Brotato enemy cap (100) comes from the Chinese wiki and was not cross-checked against the English wiki or game data.
- I found no developer commentary specifically on "contrast" design for Halls of Torment or DRG: Survivor.
