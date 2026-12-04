# Score-target / quota roguelikes (card, slot, luck): player power vs. target and the "break threshold"

Research date: 2026-12-04. Scope: Balatro, CloverPit, Luck be a Landlord (LBAL), Ballionaire, Nubby's Number Factory, plus adjacent games Dungeon Clawler, Slots & Daggers and Aotenjo. Lethal Company is summarised only from the earlier file. Balatro's ante table, LBAL's rent and Lethal Company's quota were NOT re-fetched; they are summarised from `research_notes/Roguelike güç ve zorluk eğrisi/score_target_curves.md` (marked **[P]**).

**Confidence tags on every number:**
- **[V]**: verified by fetching the page.
- **[S]**: search-result snippet only; the page was not opened or was blocked.
- **[F]**: fan wiki or fan guide (fetched).
- **[C]**: community anecdote (Steam or forum post).
- **[K]**: my own calculation from cited numbers.
- **[P]**: taken from the earlier notes file.

**Fetch notes:**
- Pages that refused automated fetches: LBAL wikis (Fandom via BreezeWiki gives a bot wall; wiki.gg gives 401), Gamezebo (403), Digital Chumps (403), VGC (403), the PC Gamer article bodies (truncated) and casualgameguides (429). Numbers from those sites are snippet-only.
- Steam review counts were read from the English store page (`?l=english`). Steam shows the **English-language** count there, so all-language totals are higher. That makes the Boxleiter estimates below lower bounds.

## Q0. Which games pass the success bar (≥ ~10,000 sold and "Very Positive" or better)?

### Takeaway
Seven of the eight checked games clearly pass. Balatro (5M sold) and CloverPit (1M sold) have published sales figures. Nubby's Number Factory, LBAL, Slots & Daggers, Dungeon Clawler and Ballionaire pass on review-based estimates, and Slots & Daggers also published 100k copies in 10 days. Aotenjo passes only on a Boxleiter estimate (~29k–58k) and is in Early Access. **Jokers of Neon was dropped:** I found no Steam store page for it, only a Web3/Ethereum app listing.

### Cited Findings

| Game | Steam rating (English store page, 2026-12-04) | Recent (30 days) | Published sales | Boxleiter estimate [K] (30–60 × English reviews) |
|---|---|---|---|---|
| Balatro (LocalThunk / Playstack, 20 Feb 2024) | Overwhelmingly Positive, 98% of 106,247 [V] | 96% of 1,304 [V] | **5M+ units, all platforms, Jan 2025** [S] | 3.2M–6.4M (matches the published figure) |
| CloverPit (Panik Arcade / Future Friends, 26 Sep 2025) | Very Positive, 90% of 13,094 [V] | 83% of 350 (Very Positive) [V] | **1M+ by Nov 2025**; 100k on day 1, 300k in 4 days, 500k in 8 days, 750k in about 2 weeks [S] | 393k–786k (an undercount: 1M / ~25k all-language reviews ≈ 40 per review [K]) |
| Nubby's Number Factory (MogDogBlog, 7 Mar 2025) | Overwhelmingly Positive, 97% of 17,254 [V] | 95% of 212 [V] | Not published. Third-party estimates: 478.5k (Raijin) and 530k (SteamData.ai) [S] | 518k–1.04M |
| Luck be a Landlord (TrampolineTales; 1.0 on 6 Jan 2023, Early Access from Jan 2021) | Very Positive, 94% of 5,363 [V] | 88% of 25 [V] | Developer: "I'm not going to disclose exact amounts". Launch week sold ~30× the first week of Oct 2022 [V] | 161k–322k (PC only; console and mobile versions exist) |
| Slots & Daggers (Friedemann / Future Friends, 24 Oct 2025) | Very Positive, 93% of 4,713 [V] | 88% of 163 [V] | **100,000 copies in 10 days** [S] | 141k–283k |
| Dungeon Clawler (Stray Fawn; 1.0 on 30 Apr 2026, Early Access from 21 Nov 2024) | Very Positive, 92% of 2,540 [V] | Overwhelmingly Positive, 99% of 263 [V] | Not found | 76k–152k |
| Ballionaire (newobject / Raw Fury, 10 Dec 2024) | Very Positive, 85% of 1,867 [V]. SteamDB: ~85.4% of ~2,100 [S] | 85% of 14 [V] | Not found | 56k–112k |
| Aotenjo: Infinite Hands (XO Cat; Early Access since 19/20 Jan 2025) | Very Positive, 87% of 971 [V] | — | Not found | 29k–58k |
| Jokers of Neon | Not found on Steam; only a Web3 app listing found [S] | — | — | **Dropped** |

Sources:
- Steam store pages: [Balatro](https://store.steampowered.com/app/2379780/Balatro/), [CloverPit](https://store.steampowered.com/app/3314790/CloverPit/), [Nubby's](https://store.steampowered.com/app/3191030/Nubbys_Number_Factory/), [LBAL](https://store.steampowered.com/app/1404850/Luck_be_a_Landlord/), [Slots & Daggers](https://store.steampowered.com/app/3631290/Slots__Daggers/), [Dungeon Clawler](https://store.steampowered.com/app/2356780/Dungeon_Clawler/), [Ballionaire](https://store.steampowered.com/app/2667120/Ballionaire/), [Aotenjo](https://store.steampowered.com/app/3066570/Aotenjo_Infinite_Hands/)
- Balatro sales: [Gematsu](https://gematsu.com/2025/01/balatro-sales-top-five-million), [VGChartz](https://www.vgchartz.com/article/463727/balatro-sales-top-5-million-units/)
- CloverPit sales:
  - 1M: [PC Gamer](https://www.pcgamer.com/games/roguelike/slot-machine-roguelike-cloverpit-sells-1-million-copies-and-its-developer-celebrates-the-payout-by-adding-its-most-requested-feature-yet) (headline [V]), [GameBusiness.jp](https://www.gamebusiness.jp/article/2025/11/14/25501.html)
  - Earlier milestones: [GamingOnLinux 500k](https://www.gamingonlinux.com/2025/10/cloverpit-hits-the-jackpot-on-steam-grabbing-500000-sales), [GameDiscoverCo 750k](https://newsletter.gamediscover.co/p/real-data-how-cloverpit-hit-750k), [Automaton 300k in 4 days](https://automaton-media.com/articles/newsjp/cloverpit-20251001-359939/)
  - Review count: [Steambase](https://steambase.io/games/cloverpit/reviews), 25,013 total reviews as of Jul 2026 [S]
- Nubby's estimates: [Raijin](https://raijin.gg/app/3191030/Nubbys_Number_Factory), [SteamData.ai](https://steamdata.ai/game/3191030)
- LBAL: [TrampolineTales blog, 22 Jan 2023](https://blog.trampolinetales.com/whats-next-for-luck-be-a-landlord/)
- Slots & Daggers: [GamesRadar](https://www.gamesradar.com/games/roguelike/another-roguelike-success-story-has-hit-steam-d-and-d-flavored-slot-machine-slots-and-daggers-sells-100-000-copies-in-10-days-a-surreal-number-for-a-solo-dev-like-me)
- Ballionaire SteamDB: [SteamDB](https://steamdb.info/app/2667120)
- Jokers of Neon: [ethereum.org listing](https://ethereum.org/apps/jokers-of-neon/)

### Inferences
- The "success bar" set is dominated by **cheap ($3–8), short-run** games: Nubby's costs $2.99, LBAL $5.79 and CloverPit $5.79 [V].
- Ballionaire has the weakest rating (85%), and its community complaints centre on tribulation randomness and a bloated item pool (see Q4). Unfair-feeling counters seem to cost more goodwill than difficulty does.

### Gaps
- No all-language review totals were read for most games (Steam's appreviews JSON redirected to the store homepage).
- No published sales figures for LBAL, Ballionaire, Dungeon Clawler, Nubby's or Aotenjo.

## Q1. Demand curve: quota / rent / debt / target per stage, step ratios, and how bosses differ

### Takeaway
Three curve families appear:
1. **Hand-tuned exponential with a falling ratio, then a separate super-exponential endless.** Balatro: ~2.1×/ante on White, then 2.2×→5×→13×→42×… in endless. CloverPit: ~3.3× per 3-round deadline for D1–D9, then a formula that explodes (6×, 24×, 96×, ~1,450×…).
2. **Steep-then-flat finite schedule with a linear endless.** LBAL: ~1.37×/payment, endless +500 each.
3. **Rubber-band quota that follows the player's own board.** Nubby's Number Factory.

Bosses multiply the stage target (Balatro 2×, The Wall 4×, Violet Vessel 6×) or add rule counters (Ballionaire's Elders and tribulations; LBAL's landlord). They do not get their own curve. **Per round, CloverPit's debt grows ≈1.49× (3.28^(1/3)) [K]**, almost the same as ERIGONE's 1.45× per quota period. CloverPit, however, puts that growth on every 3-round block.

### Cited Findings

**Balatro (summary of [P]; not re-fetched)**
- Ante bases on White: 300 / 800 / 2,000 / 5,000 / 11,000 / 20,000 / 35,000 / 50,000 [P].
- Green ends at 100,000 and Purple at 200,000 at ante 8 [P].
- Geometric mean per ante: White ≈2.08×, Green ≈2.29×, Purple ≈2.53×. The step ratio falls from ~2.7–3.3× (antes 1–3) to ~1.4–1.8× (ante 8) [P/K].
- Blind multipliers: Small 1×, Big 1.5×, Boss 2×. Exceptions: The Wall 4×, Violet Vessel 6× and The Needle 1× [P].
  - Within an ante the per-blind ratio is ~1.33–1.5×. From the boss to the next small blind it is base(n+1)/(2·base(n)), e.g. 800/600 = 1.33 [K].
  - So the felt step is ~1.3× per blind, about 24 blinds to a win [K].
- Endless (ante 9+) is super-exponential, with step ratios 2.2×, 5.1×, 12.9×, 41.7×, 157×… It overflows to "naneinf" at ante 39 [P].
- Version: 1.0.1 raised an ante-8 requirement from **180,000 to 200,000**. This is probably the Purple scaling, since Purple ante 8 is 200,000; the stake was not named in the snippet [S] ([Shacknews 1.0.1c notes](https://shacknews.com/article/139415/balatro-update-101c-patch-notes); [ComicBook patch notes](https://comicbook.com/gaming/news/balatro-patch-notes-update-steam-switch-xbox-ps5)).
- Balatro 1.1 had not shipped as of the latest coverage found (Sep 2026), so current numbers are 1.0.1-era [S] ([PC Gamer, delay to 2026](https://www.pcgamer.com/games/card-games/balatros-big-1-1-update-is-delayed-to-2026-for-a-very-good-reason-im-slow); [GodisaGeek, Sep 2026](https://godisageek.com/2026/09/balatro-1-1-update-new-jokers-lunker/)).

**CloverPit: debt per deadline (3 rounds per deadline; 3–7 spins per round)** — [CloverPit wiki, Deadline](https://cloverpit.wiki.gg/wiki/Deadline) [F]

| Deadline | Debt [F] | Step vs prev. [K] | Lever cost/spin [F] | Restock cost [F] | Restock ÷ debt [K] |
|---|---|---|---|---|---|
| 1 | 75 | — | 7 | 3 | 4.0% |
| 2 | 200 | 2.67× | 14 | 6 | 3.0% |
| 3 | 666 | 3.33× | 28 | 20 | 3.0% |
| 4 | 2,222 | 3.34× | 42 | 69 | 3.1% |
| 5 | 12,500 | 5.63× | 56 | 300 | 2.4% |
| 6 | 33,333 | 2.67× | 140 | 1,000 | 3.0% |
| 7 | 66,666 | 2.00× | 168 | 2,000 | 3.0% |
| 8 | 200,000 | 3.00× | 196 | 7,000 | 3.5% |
| 9 | 1,000,000 | 5.00× | 224 | 43,000 | 4.3% |
| 10 | 6,000,000 | 6.0× | 756 | 375,000 | 6.25% |
| 11 | 144,000,000 | 24× | 1,260 | 9,000,000 | 6.25% |
| 12 | 13,800,000,000 | 95.8× | 1,386 | 864,000,000 | 6.26% |
| 13 | 2E+13 (formula gives 2.12e13 [K]) | ~1,450–1,540× | 1,500 | 1.3E+12 | ~6.3% |
| 14 | 2E+17 | ~10,000× | 546 | 1.27E+16 | ~6.4% |
| 15 | 2E+22 | ~100,000× | 588 | 5.41E+20 | ~2.7% |
| 16 | 2.96E+27 | ~148,000× | 840 | (blank) | — |

- Deadlines 1–9 are fixed values. From deadline 10 the wiki gives this formula [F]:
  - `OverLimit = Deadline − 9`
  - `ScaleFactor = OverLimit^max(0, OverLimit−3)`
  - `Base Debt = 1e6 × ((6 × 2^(OverLimit−1))^OverLimit) × ScaleFactor`
  - Since v1.2, if OverLimit > 7, then OverLimit += OverLimit − 7.
  - Final Debt = Base Debt × (1 + 0.05 × Cadaver Pieces) × (Delusions of Grandeur 2 / Normal 1).
  - Check [K]: D11 = 1e6 × 12² = 1.44e8 ✓; D12 = 1e6 × 24³ = 1.38e10 ✓.
- Geometric mean D1→D9 = (1,000,000/75)^(1/8) ≈ **3.28× per deadline**, or ≈**1.49× per round** [K].
- Debt-to-lever-cost ratio: 10.7 at D1, 223 at D5, 4,464 at D9 [K]. The required coins per spin grow ~417× relative to the spin price. The spin price itself grows only 32× from D1 to D9 [K].
- The restock (shop reroll) cost tracks the debt at a near-constant **~2.4–6.3% of debt** [K]. The shop tax scales with the target, but the per-spin cost does not.
- First deadline: debt 75, of which the game pre-deposits 30 coins; the deadline is always 3 rounds [S] (game-site review snippets: [PushSquare](https://www.pushsquare.com/games/ps5/cloverpit), [AdventureGamers](https://adventuregamers.com/?p=422208)).
- Deadline bonus for finishing early: coins equal to 3 spins of the next deadline, plus 4 Tickets per skipped round [F].
- Interest is 7% of the deposit per round at base [F].
- No classic boss round exists. Instead, from D3 there is a **1.5% chance per lever pull of 666** (capped at 30%) [F] ([wiki, Slot Machine](https://cloverpit.wiki.gg/wiki/Slot_Machine)):
  - At D3–6 it removes all money earned that round.
  - From D7 it removes all money held.
  - Each 666 also adds a Cadaver Piece, which raises the debt by 5% [F].
- Hard Mode, added with the 1M-sales update (Nov 2025), "doubles the deadline's amount" [S] ([GameBusiness.jp](https://www.gamebusiness.jp/article/2025/11/14/25501.html)). That it is the wiki's ×2 "Delusions of Grandeur" multiplier is my inference.
- Win condition: one snippet says you must repay 12,500 total debt (deadline 5) to unlock the key [S]. The run continues into an Endless Mode "for pushing your score higher" [V store page].

**Luck be a Landlord (summary of [P])**
- 12 payments. Rent rises from 25 coins in 5 spins to 777 coins in 10 spins, ≈1.37× per payment; required coins per spin rise 5 → 77.7 (15.5×) [P/K].
- Intermediate rents are approximately 25, 50, 100, 150, 225, 300, 350, 425, ~600, ~625–675, …, 777 (version-dependent) [P].
- Endless rent starts at 1,000 and rises +500 per payment (linear) [P].
- The landlord is the final "boss"; in community advice it also blocks seed growth [C] ([Steam thread](https://steamcommunity.com/app/1404850/discussions/0/3821921399621042119)).
- Community "pain points" on Floor 20 are **rent 6 (300 coins)**, "the biggest run killer", and the 225/300/600 payments [C] (same thread, Aug–Oct 2023).

**Ballionaire**
- Each round has **5 ball drops**. On the first table the reviewer faced **nine tributes, each higher than the last** [V] ([GameGrin review](https://gamegrin.com/reviews/ballionaire-review)).
- Example targets: one run ended at $100,000, and another failed a **$60,000** target [V] (GameGrin).
- Another reviewer: the target "starts at 500, rises to 2,500, then climbs steeply", reaching a **150,000** goal around round 4–5 [S] ([Digital Chumps](https://digitalchumps.com/ballionaire-review-pc), fetch 403).
  - Implied steps [K, low confidence]: 5×, then ~60× over the next 2–3 rounds.
  - This conflicts in scale with GameGrin's $60k example; the table or difficulty may differ.
- "Each run, you pay tribute to three ELDERS, who add TRIBULATIONS"; missing a tribute ends the run [V] ([Steam page](https://store.steampowered.com/app/2667120/Ballionaire/)).
- 5 tables × 5 difficulties, plus a sandbox [V] (GameGrin).
- Prototype devlog: the developer "simplified the computation of weekly money goals, and made it slightly less mean". This is a prototype; final numbers may differ [S] ([itch devlog](https://newobject.itch.io/ballionaire/devlog)).
- No per-round goal table or formula was found.

**Nubby's Number Factory**
- "Each round has a point quota". Earning **multiples of the quota restores lives and restocks the board, which raises peg values**. Pegs are valued in "increasing multiples of two" and halve when hit [V] ([Wikipedia](https://en.wikipedia.org/wiki/Nubby%27s_Number_Factory)).
- Shops appear between sets of rounds. "Special rounds" exist. Update 1.4 added "Nubby Trials" at certain round thresholds [V] (Wikipedia).
- Players report that the quota **"rubber-bands based on how high the pegs get and what multipliers they have"**, and that more restocks and doubling raise it [C] ([Steam thread, Apr 2025](https://steamcommunity.com/app/3191030/discussions/0/506199789077103896)). No formula found.

**Aotenjo**: PC Gamer describes "building hands against an ever-rising point total" with "intermittent bosses that can disable certain suits" [S] ([PC Gamer](https://www.pcgamer.com/games/roguelike/of-all-the-balatro-likes-on-steam-i-think-im-enjoying-this-mahjong-version-best)). No numbers found.

**Lethal Company (summary of [P])**: the first quota is 130. Each increase is 100 × (1 + n²/16) × random ±50%, so the quota grows cubically with no maximum. Expected step ratios run 1.82× → 1.27× by quota 10 [P].

**Dungeon Clawler / Slots & Daggers**: these are HP-race combat games, not quotas. Players say enemy stats scale by percent while the player's scale flatly [C] ([Steam thread, Nov 2024](https://steamcommunity.com/app/2356780/discussions/0/4635988522932680277)). No HP tables were found.

### Inferences
- **No game uses a single constant ratio for its whole run.**
  - Balatro and LBAL front-load steep early steps, then flatten. Scaling builds "pull ahead" late, so breaking happens around 60–80% of the way through the finite run (see Q3).
  - CloverPit's D1–D9 table is irregular. It alternates big jumps (D4→D5 5.6×, D8→D9 5×) with breathers (D6→D7 2×), which makes "landmark" deadlines like 666 and 12,500.
- **The finite part is hand-tuned; the endless part is a formula.** Balatro and CloverPit both switch at the old win point to a super-exponential formula whose step ratio itself grows. Endless is therefore a "how many layers can you stack" exam that always ends.
- **Per-round step sizes** [K]:

  | Game | Step |
  |---|---|
  | Balatro White | ~1.3× per blind |
  | CloverPit | ~1.49× per round |
  | LBAL | ~1.37× per payment (5–10 spins) |
  | Lethal Company | 1.3–1.8× per quota |
  | ERIGONE (for comparison) | 1.45× per period |

  ERIGONE's 1.45× per **3–4-round period** is gentler per round than all of these. It is close to their per-stage ratios only if a period is counted as one stage.
- **Shop/reroll costs that scale with the target** (CloverPit's restock ≈ 3–6% of debt) stop late-game rerolling from becoming free. Ballionaire players say its late-game rerolls are "effectively unlimited" (see Q4); this is the opposite design.

### Gaps
- No per-round target table or formula for Ballionaire, Nubby's or Aotenjo.
- CloverPit's exact win and ending condition was confirmed only via snippet.
- How CloverPit's 666 chance scales past 1.5% was not retrieved. The wiki mentions a 14.4% example total and a 30% cap.
- LBAL per-payment spin counts and per-floor rent charts are still missing (wikis blocked).

## Q2. Player power axes: what stacks additively, multiplicatively, by retrigger or exponentially, and what is capped?

### Takeaway
Every successful game in the set has **at least three independent multiplicative layers** in its payout formula, plus a **count** axis that turns per-item multipliers into exponents:
- Balatro: cards held or played × retriggers.
- CloverPit: patterns per spin × spins.
- Ballionaire: balls spawned.
- Nubby's: restocks / doubling.

Breaking happens when per-unit ×-multipliers meet a count axis. The score then grows as (factor)^(count × triggers), which no hand-tuned 2–3×/stage target can match.

### Cited Findings

**Balatro: Score = (Σ Chips) × (Σ +Mult) × Π(×Mult), evaluated card by card and joker by joker, left to right**

| Axis | Examples (exact values) | Stacking |
|---|---|---|
| Hand type + planet level | Flush 35 chips / 4 mult, +15 / +2 per level; Straight Flush 100 / 8, +40 / +4 [P] | Additive per level |
| Card chips and enhancements | Bonus card +30 Chips; Stone +50 Chips; Foil +50 Chips [V] | Additive into Chips |
| +Mult | Mult card +4 Mult; Holographic +10 Mult; Joker "+4 Mult" [V/P] | Additive into Mult |
| ×Mult (cards) | Glass X2 Mult (1 in 4 chance to destroy); Steel X1.5 Mult while held in hand [V] | Multiplicative |
| ×Mult (editions/vouchers) | Polychrome X1.5 Mult (jokers or cards); Observatory: each Planet held gives X1.5 Mult for its hand [V] | Multiplicative |
| ×Mult (jokers) | Cavendish X3; Baron X1.5 per King held; Hologram +X0.25 per card added; Obelisk +X0.2 per streak; Joker Stencil X1 per empty slot [P] | Multiplicative; some scale over the run |
| Retriggers | Red Seal "Retrigger this card 1 time" [V]; Mime retriggers held-in-hand effects [S] | Re-applies the per-card ×Mult, so it raises it to a power |
| Copying | Blueprint / Brainstorm copy a joker [S] | Duplicates a ×Mult layer |
| Slots | Antimatter "+1 Joker Slot"; Negative edition "+1 Joker or Consumable slot" [V] | Capped count of joker layers |
| Hand size / hands / discards | Paint Brush / Palette +1 hand size each; Grabber / Nacho Tong +1 hand; Wasteful / Recyclomancy +1 discard [V] | More held cards = more held ×Mult triggers |
| Target reduction | Hieroglyph / Petroglyph "-1 Ante" (at a cost of −1 hand or −1 discard) [V]; "about 12.5%" more game per voucher [V] ([SUPERJUMP, May 2026](https://www.superjumpmagazine.com/all-in-advanced-strategies-for-earning-c-in-balatro/)) | Lowers the target instead of raising power |
| Economy | Interest cap raised to $10 (Seed Money) / $20 (Money Tree); rerolls $5 +$1 each [V] | Feeds every other axis |

Sources: [balatrowiki Card Modifiers](https://balatrowiki.org/w/Card_Modifiers), [Vouchers](https://balatrowiki.org/w/Vouchers), [Shop](https://balatrowiki.org/w/Shop).

- **Count:** 2 additive pools (Chips, Mult) plus an open-ended number of ×Mult factors from 4 sources (jokers, enhancements, editions, Observatory). Add 2 retrigger sources (seals, jokers), copying, and 3 count axes (joker slots, hand size, hands) [K].

**CloverPit: Coins = Symbol Value × Symbols Multiplier × Pattern Value × Patterns Multiplier** — [wiki, Slot Machine](https://cloverpit.wiki.gg/wiki/Slot_Machine) [F]. That is four multiplicative factors in the payout formula itself.

| Axis | Examples | Stacking |
|---|---|---|
| Symbol value | Base 2 (Lemon, Cherry) to 7 (Seven), inversely related to frequency (19.4% … 7.5%). The Golden modifier adds the symbol's base value "permanently" each time it scores [F] ([Symbols](https://cloverpit.wiki.gg/wiki/Symbols)) | Additive growth per score, compounding over spins |
| Pattern value | HOR/VER/DIAG ×1, HOR-L ×2, HOR-XL ×3, ZIG/ZAG ×4, ABOVE/BELOW ×7, EYE ×8, **JACKPOT ×10**. A smaller pattern inside a larger one is not scored (Jackpot excepted). The Chain modifier adds the pattern's base value permanently [F] ([Patterns](https://cloverpit.wiki.gg/wiki/Patterns)) | Multiplicative; grows additively |
| Symbols Multiplier | Charms such as Pentacle (+1, grows with 5+ patterns), Ring Bell (+1 per Red Button trigger), CloverPet (+1 per 5 Tickets), Shopping Cart (+2 per free restock), Dark Lotus (+X = resale value of all charms). DLC Rising: +1 until end of deadline [F] ([Lucky Charms](https://cloverpit.wiki.gg/wiki/Lucky_Charms)) | Additive inside the layer; the layer itself multiplies |
| Patterns Multiplier | Necronomicon +2, Lost Wallet +1 per 15 Tickets, The Collector +1 per charm with a trait, Cross grows +1 each time it turns up [F] | Additive inside the layer; the layer itself multiplies |
| Global doubler | **Evil Deal: doubles both the Symbols and Patterns Multipliers** (and Interest and Tickets), price 50 Tickets [F] | Multiplicative on two layers |
| Retrigger | Repetition modifier: "Retriggers Patterns containing this Symbol" [F] | Re-applies the payout |
| Luck (probability) | +7 Luck guarantees seven of the rolled symbol; **≥15 Luck guarantees a Jackpot unless 6s appear** [F] | Converts randomness into the ×10 pattern |
| Interest | 7% of deposit per round; DLC Investor +1% per trigger up to 100% [F] | Compounding economy |
| Spins / rounds | 3–7 spins per round, 3 rounds per deadline, modified by charms [F] | Count axis |

**Luck be a Landlord**
- Up to **20 symbols shown** on the reels; you add a symbol after each spin. Symbols interact for bonus money (cats and milk, bees and flowers), and some symbols destroy others [V] ([Wikipedia](https://en.wikipedia.org/wiki/Luck_Be_a_Landlord)).
- Items sit beside the machine [V]. Store page: "Each symbol has different effects and interactions"; items are "different every time" [V].
- Community: Frying Pan "can win on its own if you find it early"; Thief "can be absurdly good" with Wanted Poster; crabs, cultists and card shark are named win conditions [C] ([Steam thread](https://steamcommunity.com/app/1404850/discussions/0/3821921399621042119)).

**Ballionaire** — [GameGrin](https://gamegrin.com/reviews/ballionaire-review) [V]; [Steam page](https://store.steampowered.com/app/2667120/Ballionaire/) [V]; [wiki Tribulations](https://ballionaire.wiki.gg/wiki/Tribulations) [F]
- Every pin pays $2. Triggers pay flat amounts: a cactus pays $400 "unless it's hit"; a tree pays $200 if struck from beneath [V].
- **Spawners multiply the ball count**: a chicken makes 12 egg balls, a campfire 3 fire balls. Balls convert and chain: fire becomes water at a radiator; fireworks create more balls [V].
- A **multiplier layer exists**: the Abatement tribulation applies "x0.5 mult" [F].
- There are "Stackable" triggers that gain stacks [F].
- Boons are "rule-bending" ("Break the game with rule-bending boons"), 145+ triggers [V].
- Axes [K]: per-hit value (additive) × ball count (multiplicative with every trigger) × mult × stacking triggers × rule-changing boons.

**Nubby's Number Factory** — [Wikipedia](https://en.wikipedia.org/wiki/Nubby%27s_Number_Factory) [V]
- Peg values are powers of two and halve when hit. Restocks (earned by multiples of the quota) raise peg values.
- Items pop pegs, double pegs or increase score. There are 3 extra item slots, a "corrupted" black market and perks.
- Players describe peg-doubling items (kazoo, Jake the Snake) as the scaling engine [C] ([Steam thread](https://steamcommunity.com/app/3191030/discussions/0/506199789077103896)).

**Aotenjo**: 144 Artifacts, 100 Patterns (Yaku), 21 tile upgrades in 3 sets [V] ([Steam](https://store.steampowered.com/app/3066570/Aotenjo_Infinite_Hands/)). Stacking rules were not retrieved.

### Inferences
- **Which axes multiply each other** [K, from the formulas above]:
  - Balatro: Chips × Mult × each ×Mult × (per-card ×Mult)^(triggers) × (number of held/played cards).
  - CloverPit: value × symbols mult × pattern × patterns mult × number of patterns per spin × retriggers × spins; luck raises the expected pattern multiplier toward ×10.
  - Ballionaire: ball count × trigger value × mult.
  - In all three, a count axis is what makes the run exponential.
- **Additive "within a layer, multiplicative between layers"** is the common pattern. CloverPit's charms mostly add +1/+2 to a multiplier layer, and Balatro's +Mult adds into Mult. This keeps single items readable ("+2") while total power still compounds.
- **Golden / Chain / Hologram / Obelisk-style permanent growth** is a fourth stacking type: additive per trigger, but it keeps growing over the run. Payoff comes after investment, which is why guides say to take scaling jokers early ("I wouldn't take them past ante 4 or 5") [V] ([SUPERJUMP](https://www.superjumpmagazine.com/all-in-advanced-strategies-for-earning-c-in-balatro/)).

### Gaps
- LBAL's exact multiplier rules (adjacency "×2 more coin" effects and whether they multiply), rarity odds per payment, and token economy could not be verified; all LBAL wikis refused fetches.
- Balatro's base joker-slot count (commonly 5), default hand size (commonly 8) and default interest cap (commonly $5) were not verified in this pass.
- No numeric stacking rules were found for Ballionaire's mult, Nubby's perks or Aotenjo's artifacts.

## Q3. The break threshold: when do winning players overshoot the target by 2×, 10× or 100×, and with which combination?

### Takeaway
- **Balatro:** typical winning builds overshoot the final White boss (100k) by ~10× (1M in one hand: 47.7% of all players vs 71.4% who won). A third of players reach 1,000× (100M: 22.4%). The canonical "broken" combination uses **4–5 independent multiplicative layers plus a count axis**: Steel × Baron × copy joker × two retrigger sources × number of held Kings.
- **LBAL:** the community break point is about **payment 9 of 12** ("past rent 9 is generally gonna win").
- **Nubby's:** one reviewer reports scores ~**10¹²× the quota** (sextillions vs billions), even though the quota rubber-bands.
- **Ballionaire:** optimised strategies have a "fairly consistent win rate" on its hardest listed difficulty.
- **CloverPit:** the developers state that *breaking the machine* is the point. The super-exponential deadlines from D10 on are the designed ceiling. No per-deadline community score data was found.

### Cited Findings
- **Balatro achievement rates** (snapshot 2026-12-04) [P] ([Steam global achievements](https://steamcommunity.com/stats/2379780/achievements)):

  | Achievement | Rate |
  |---|---|
  | Reach Ante 4 | 89.7% |
  | 10K in one hand | 84.3% |
  | Reach Ante 8 | 74.4% |
  | Win a run | 71.4% |
  | 1M in one hand | 47.7% |
  | Win on Red Stake | 43.6% |
  | Win on Black Stake | 30.2% |
  | 100M in one hand | 22.4% |
  | Win in ≤12 rounds | 20.1% |
  | Win on Gold Stake | 12.2% |

- **Overshoot ratios** [K]: 1M is 10× the White ante-8 boss and 2.5× the Purple one (400k); 100M is 1,000× White. Endless (from [P]) is where 100M stops working: it clears White ante 11 (7.2M) but not ante 12 (300M).
- **Canonical broken build:** Baron (X1.5 per King held) + Mime (retrigger held effects) + Steel Kings (X1.5 held) with Red Seals (retrigger), plus Blueprint/Brainstorm copies. It is described as pushing scores past the numeric limit ("naneinf") [S] ([games.gg guide](https://games.gg/balatro/guides/baron-mime-balatro-build/); [Steam thread](https://steamcommunity.com/app/2379780/discussions/0/604151507985670756)).
  - A TAS reached the numeric limit with "every Red Seal Steel King held in hand" triggering many times [S] ([TAS video listing](https://www.letsplayindex.com/video/tas-balatro-maximum-score-in-5m-4823s-masterjun3-JvWCmxUkKRk)).
  - The build is fragile against **The Plant**, which debuffs face cards [S].
- **Worked example** [K], using Steel X1.5 held and Red Seal retrigger [V] and Baron X1.5 per King held [P], and assuming Mime + Red Seal gives 3 triggers per held card:

  | Build | Per held Steel Red-Seal King | 4 held Kings | 7 held (if hand size 8) |
  |---|---|---|---|
  | Baron + Mime | (1.5 × 1.5)³ ≈ **11.4×** | 11.4⁴ ≈ **16,800×** | ≈ 2.5e7 |
  | + Blueprint copying Baron | (1.5³)³ ≈ **38.4×** | ≈ **2.2M×** | ≈ 1.2e11 |

  A modest 50 chips × 10 mult base (500) × 16,800 ≈ 8.4M, or **~84× the White ante-8 boss**, from one joker pair, one enhancement, one seal and four cards [K].
- **Unmodified baseline** [K]: a level-1 Flush with average cards is roughly (35 + ~50) × 4 ≈ 340. The ante-1 boss is 600 and the ante-8 White boss is 100,000, so **~300×** of the final requirement must come from the build.
- **LBAL Floor 20** [C] ([Steam thread, Aug–Oct 2023](https://steamcommunity.com/app/1404850/discussions/0/3821921399621042119)):
  - "past rent 9 is generally gonna win" (Groove Wizard).
  - Realistic win rate "70-80%", perfect play "around 80-90%" (johan4623).
  - A cited player record of "80 wins / 140 games" (~57% [K]).
  - Win streaks of 10, 13 and 17.
  - Losing to the landlord "less than 5% of the time".
- **Nubby's:** "consistently scoring in the sextillions while the target was only in the billions" [S]. This came from one of the reviews in the search results ([Mancunion](https://mancunion.com/2025/03/28/nubbys-number-factory-review-a-chaotic-twist/) / [GamingOnLinux](https://www.gamingonlinux.com/2025/03/help-ive-discovered-nubbys-number-factory-a-plinko-style-roguelike-where-you-stop-the-sun-exploding/page=1/) / [PC Gamer](https://www.pcgamer.com/games/roguelike/nubbys-number-factory-is-like-balatro-if-it-were-a-plinko-roguelike-and-instead-of-jokers-had-items-like-squirmy-pedro-and-a-ton-of-feathers)); exact source not confirmed. That is ~10¹² overshoot [K].
  - Players report reaching round 95, a crash at round 467, and totals "in the googol range" [C] ([Steam thread](https://steamcommunity.com/app/3191030/discussions/0/506199789077103896)).
  - Players say clearing the board "meets any quota until Endless" [C].
- **Ballionaire** [C] ([Steam thread, Dec 2024–Jan 2025](https://steamcommunity.com/app/2667120/discussions/0/604143843941601313)):
  - "++ has a fairly consistent win rate" for optimised strategies; the game is "too short"; players ask for ascension and endless modes.
  - In the prototype, a balance change moved one player from dying at about round 35 to about round 70 [S/C] ([itch post](https://itch.io/post/7757093)).
- **CloverPit:** "our strong point is making players immediately understand what the game is about: breaking a Slot Machine" (Panik Arcade, 23 Nov 2025) [V] ([GamePressure](https://www.gamepressure.com/newsroom/many-aaa-titles-have-been-exploiting-players-cloverpit-developers/ze89e8)). The store page offers Endless Mode "for pushing your score higher" [V].
- **Dungeon Clawler:** "stronger builds" go on "autopilot" above floor 10; Debt 10 runs were finished "with very little difficulty" [C] ([Steam thread, 22 Feb 2025, testing build](https://steamcommunity.com/app/2356780/discussions/0/591764020514535067)).

### Inferences
- **Typical break point ≈ 60–80% through the finite run** [K]: LBAL payment 9 of 12 (75%); Balatro, where most winners have hands worth 10× the ante-8 boss (so the break happens before ante 8 ends); Dungeon Clawler above floor 10. The last 20–40% of the finite run is a victory lap for strong builds. Difficulty ladders and endless then supply the pressure.
- **Overshoot magnitudes:**
  - ~10× is normal for a winning Balatro run.
  - 100–1,000× is common among engaged players.
  - 10¹²× happens in Nubby's despite rubber-banding.
  - None of these games treats a 10× overshoot as a bug. It is the reward.
- **Typical layer count for a break: 3–5 multiplicative layers plus one count axis** [K]. In Balatro: enhancement ×, joker ×, copy ×, retrigger ×2, card count. In CloverPit: symbols mult, patterns mult, Evil Deal ×2, luck → ×10 jackpot, retriggers, interest. A single multiplicative layer with flat targets does not break a ×2+/stage curve. It takes at least three that multiply, with at least one scaling with a count.

### Gaps
- There is no per-ante distribution of Balatro scores (median hand at ante 5 or 8); the achievements are lifetime bests.
- No CloverPit data on typical deadline reached in Endless or typical coins at D9–D12.
- No Ballionaire or Aotenjo score data.
- The Nubby's "sextillions vs billions" claim is snippet-only, from one reviewer.

## Q4. How each game keeps breaking earned rather than automatic, and whether it stops one axis from carrying the run

### Takeaway
The levers fall into five families:
1. **Rarity and price gates on the strongest layers.** Balatro Rare jokers appear 5% of the time; Polychrome and Negative 0.3%; Legendaries are not in the shop. CloverPit Evil Deal costs 50 Tickets versus 1–7 for most charms.
2. **Slot and space caps.** Balatro's joker slots, with +1 only from Antimatter or Negative. CloverPit's hard cap of 33 charms, and charms that cost −1 space.
3. **Costs that scale with the target.** CloverPit's restock cost is ~3–6% of debt; Balatro's reroll adds $1 per reroll.
4. **Counters that punish a specific axis.** Balatro bosses that debuff suits or face cards, and The Wall at 4×. CloverPit's 666 hits the spin-count and banking axis. Ballionaire tribulations each hit one trigger family. Nubby's quota follows peg values.
5. **Post-launch nerfs of single dominant items.** CloverPit's Cigarettes and CloverPot ("too game-breaking"). Balatro's policy of nerfing jokers that "cannibalise all the adjacent strategies".

LBAL is the counter-example: no balance patches after 1.0.

### Cited Findings
- **Balatro shop gates** [V] ([balatrowiki Shop](https://balatrowiki.org/w/Shop)):
  - Joker rarity Common 70%, Uncommon 25%, Rare 5%. Legendary jokers "can't be found in the shop".
  - Prices: Common $1–6, Uncommon $4–8, Rare $7–10, Legendary $20.
  - Rerolls start at $5 and rise $1 each time. 2 card slots + 2 packs + 1 voucher per shop; the voucher restocks only after the boss.
- **Balatro edition and sticker odds on jokers** [V] ([Card Modifiers](https://balatrowiki.org/w/Card_Modifiers)): Negative 0.3%, Polychrome 0.3%, Holographic 1.4%, Foil 2%. Hone and Glow Up raise this 2× or 4×. Eternal, Perishable and Rental stickers each appear 30% of the time (on the stakes that enable them).
- **Balatro risk taxes inside the strongest layers:** Glass X2 carries a 1-in-4 chance to destroy the card; Lucky +20 Mult only 1 in 5 [V].
- **Balatro 1.0.1 nerfs and taxes** [S] ([Shacknews](https://shacknews.com/article/139415/balatro-update-101c-patch-notes)):
  - Added Perishable stickers (30% of jokers, disabled after 5 rounds) and Rental stickers ($1 up front, $3 per round).
  - Invisible Joker changed (2 rounds / $8, was 3 rounds / $10).
  - Madness limited to small and big blinds.
  - Gold Stake lost its −1 hand size.
- **Balatro designer stance:** a joker that is "just too good and cannibalises all the adjacent strategies around it" gets changed. "Almost all balance changes can be made by changing a number" [V] ([Rogueliker, 7 Mar 2024](https://rogueliker.com/balatro-interview/)).
- **CloverPit gates** [F] ([Lucky Charms](https://cloverpit.wiki.gg/wiki/Lucky_Charms)):
  - Rarities: Common / Uncommon / Rare / Legendary. Prices 1–50 Tickets; most cost 1–7; Evil Deal costs 50.
  - Cigarettes rises +1 Ticket each time it is bought within a deadline.
  - Space taxes: Megaphone, Nuclear Button and Hourglass take "−1 to Charms' space"; Property Certificate gives +2 space, Cardboard House +1.
- **CloverPit charm cap:** patch 1.1 (1 Oct 2025) set a **hard limit of 33 equippable charms** [V] ([PCGamesN](https://www.pcgamesn.com/cloverpit/update-1-1-patch-notes)).
- **CloverPit nerfs:** the 1M-copies update (Nov 2025) nerfed Cigarettes and CloverPot as "too game-breaking" and reworked Hourglass [S] (PC Gamer article; body not fetched).
- **CloverPit's 666 counter** [F] ([Slot Machine](https://cloverpit.wiki.gg/wiki/Slot_Machine)):
  - 1.5% per pull from D3. It wipes the round's earnings (D3–6) or all money held (D7+).
  - It adds a Cadaver Piece, which raises the debt by 5%.
  - The Revenge modifier (DLC) refunds 5% of coins lost to 666 [F].
  - This directly punishes the "spin a lot / bank a lot / ride interest" axis, and raises the target itself.
- **Ballionaire tribulations as per-axis counters** [F] ([wiki](https://ballionaire.wiki.gg/wiki/Tribulations)):

  | Tribulation | Effect | Axis hit |
  |---|---|---|
  | Abatement | Triggers adjacent to a Mover get ×0.5 mult | Mover placement |
  | Abeyance | Cooldowns last 50% / 100% / 200% longer | Cooldown triggers |
  | Attrition | Each reroll removes 1 stack from Stackable triggers | Stacking engines |
  | Avarice | Feed the Burden 10 / 25 / 50 balls or lose all money | Side quota |
  | Befuddlement | 25% / 50% / 75% chance a Teleporter sends the ball to a random one | Teleporter routing |

  21 tribulations are listed in total; 16 have no effect text on the wiki.
- **Ballionaire community** [C] ([Steam thread](https://steamcommunity.com/app/2667120/discussions/0/604143843941601313)):
  - Combinations of 2–3 tribulations "make a large chunk of the item pool nearly useless".
  - Diminution is "an instant restart regardless of build".
  - One tribulation requiring 500 damage was unbeatable even with many spawners.
  - Late-game rerolls are "effectively unlimited".
  - The publisher added item **ban/unban** to the experimental branch on 8 Jan 2025 (Raw Fury staff reply).
- **LBAL:**
  - Developer: "the game's balance isn't perfect" and "I don't foresee myself making any balance changes … now that the game's out of Early Access" (22 Jan 2023) [V] ([TrampolineTales blog](https://blog.trampolinetales.com/whats-next-for-luck-be-a-landlord/)).
  - The 20-symbol display cap is a natural anti-bloat limit [V] ([Wikipedia](https://en.wikipedia.org/wiki/Luck_Be_a_Landlord)). A guide's top tip is to keep the deck small [S] ([KosGames](https://kosgames.com/luck-be-a-landlord-general-tips-for-winning-38824/)).
  - Single-item carries are acknowledged by players (Frying Pan) [C].
- **Nubby's:** the quota follows peg values, multipliers and restocks, so "adding points early … makes goal numbers climb quickly". The non-scoring axis (board clearing) then carries [C] ([Steam thread](https://steamcommunity.com/app/3191030/discussions/0/506199789077103896)). Reviews criticise "balancing … and challenge difficulty" [V] ([Wikipedia](https://en.wikipedia.org/wiki/Nubby%27s_Number_Factory)).
- **Dungeon Clawler:** testers say a flat-player / percent-enemy mismatch makes late survival hard "regardless of build" [C] ([Steam thread](https://steamcommunity.com/app/2356780/discussions/0/4635988522932680277)).

### Inferences
- **Do they stop one axis carrying the run?** Balatro and CloverPit try, but only through *counters and nerfs*, not by capping multipliers. Neither caps ×Mult or the Symbols/Patterns multipliers numerically. They cap the *number of slots* (joker slots; 33 charms) and price or gate the rarest layers. Ballionaire tries through tribulations, which players experience as unfair when 2–3 stack. LBAL does not try after 1.0. Nubby's rubber-band quota accidentally rewards the one axis that does not feed the quota.
- The best-received pattern is: **counters that hit one engine but leave others open, telegraphed in advance.** Balatro shows the boss blind before you play; Balatro's Director's Cut lets you reroll a boss for $10 [V]; Ballionaire's ban list gives player agency. Random, stacked counters with no answer (Ballionaire's Diminution) draw complaints.
- **Make costs scale with the target, not with time.** CloverPit's restock ≈3–6% of debt is a clean way to keep the shop relevant at 10⁹ coins. Ballionaire's late-game free rerolls are cited as a reason the item pool feels bloated.

### Gaps
- The exact CloverPit 1.x balance numbers for the Cigarettes and CloverPot nerfs were not retrieved.
- No Balatro boss-blind list with exact debuff rules was fetched in this pass.
- The number of Ballionaire tribulations per run and their timing (which Elder, which round) was not found.

## Q5. Difficulty ladders: what each level changes, and what share raise the target vs. tax the player's tools

### Takeaway
Where the ladder is documented, **most levels tax tools, not targets.** Balatro spends **2 of 7** added stake modifiers (29%) on the score curve and **5 of 7** (71%) on economy, joker reliability and actions. Its target-raising stakes still matter most late: Purple is 1.25× White at ante 2 but 4× at ante 8 [P]. CloverPit's only ladder is a **pure target multiplier** (Hard Mode, debt ×2), plus in-run debt inflation (+5% per Cadaver Piece). LBAL's 20 floors mix extra rent, extra rent payments, duds and fewer tokens. Ballionaire scales individual tribulations Easy/Normal/Hard, almost all of which tax tools.

### Cited Findings
- **Balatro stakes (cumulative)** [P]:

  | Stake | Change | Type |
  |---|---|---|
  | Red | No Small Blind money | Economy |
  | Green | Faster score scaling | Target |
  | Black | Eternal jokers | Reliability |
  | Blue | −1 discard | Actions |
  | Purple | Faster score scaling | Target |
  | Orange | Perishable jokers (debuffed after 5 rounds) | Reliability |
  | Gold | Rental jokers ($3 per round) | Economy |

  Win funnel: any 71.4% → Red 43.6% → Black 30.2% → Gold 12.2% [P].
- **Target growth by stake** [P/K]: White → Green → Purple at ante 8 is 50k → 100k → 200k base. The Purple÷White ratio rises from 1.25 (ante 2) to 4.0 (ante 8).
- **CloverPit:** Final Debt × (Delusions of Grandeur 2 / Normal 1) × (1 + 0.05 × Cadaver Pieces) [F] ([Deadline](https://cloverpit.wiki.gg/wiki/Deadline)). Hard Mode "doubles the deadline's amount" [S] ([GameBusiness.jp](https://www.gamebusiness.jp/article/2025/11/14/25501.html)). The store page lists "unlockable run modifiers" [V].
- **LBAL:** 20 floors, unlocked by winning the previous one; each floor's effect stacks with earlier ones.
  - Effects named: more money on certain rent payments, more duds, "more times you have to pay extra rent", and (Floor 20) fewer tokens from emails [S] ([Twinfinite](https://twinfinite.net/guides/how-many-floors-are-in-luck-be-a-landlord/)).
  - Floor 20 realistic win rate is 70–80% (community) [C].
- **Ballionaire:** 5 tables × 5 difficulties [V] (GameGrin). The hardest difficulties players name are "Ballionaire+" and "Ballionaire++" [C]. Tribulation strength is Easy/Normal/Hard (cooldown +50/100/200%; Avarice 10/25/50 balls; Befuddlement 25/50/75%) [F]. Players requested an ascension ladder and endless mode (Dec 2024–Jan 2025) [C].
- **Dungeon Clawler:** "Multiple difficulty levels and unlockable lucky paws" [V] (Steam). In the Feb 2025 testing build, "Debt" levels replaced the old Nightmare difficulty. A player said Debt 10 "still feels a bit easy" and the ramp is "a bit too gradual", and asked for "more dramatic, possibly randomized challenges" above floor 10 instead of stacking enemy buffs from turn 1 [C] ([Steam](https://steamcommunity.com/app/2356780/discussions/0/591764020514535067)).
- **Nubby's:** "Tonys" are variant rulesets "like decks in Balatro", unlocked by stars. Update 1.4 added "Nubby Trials" at round thresholds [V] ([Wikipedia](https://en.wikipedia.org/wiki/Nubby%27s_Number_Factory)).
- **Aotenjo:** "8 progression levels" [V] (Steam). Contents not retrieved.
- **Slay the Spire (comparison, [P]):**
  - About 8 of 20 Ascension levels raise enemy power: damage at A2–4, HP/Block at A7–9, movesets at A17–19, double boss at A20.
  - About 9 levels tax the player: A5, A6, A10–A16.
  - The HP bumps are only +4–7%.

### Inferences
- **The ratio is roughly 30% target / 70% tool taxes** where it is documented (Balatro 2:5; StS about 8:9 when enemy damage and movesets are counted as "target"). The target-raising levels are back-loaded: they grow the late-game multiplier, exactly where builds would otherwise run away.
- Single-knob ladders (CloverPit Hard ×2, Dungeon Clawler's early Debt) draw "too gradual" or "easy" feedback from strong players [C]. With multiplicative builds, a ×2 target is less than one extra layer (one Evil Deal, one Polychrome). Tool taxes such as removing a discard, perishable jokers, fewer tokens or more duds hit the *rate* of building layers, and that compounds.
- For ERIGONE [K/inference]: the analogue would be a short ladder where about 1 in 3 levels raises the quota curve's *late* ratio, like Green and Purple. The other levels would tax tools: fewer reward choices, skill points or shop rerolls costing more, dud tiles, perishable boss rewards, less money from early rounds.

### Gaps
- The full per-floor list for LBAL and the per-difficulty list for Ballionaire's 5 difficulties were not retrieved.
- The contents of Dungeon Clawler's Debt levels (number of levels and per-level modifiers at 1.0) were not found.
- The contents of Aotenjo's 8 levels were not found.

## Q6. Designer statements on tuning the target against player power, and on nerfing or keeping broken combos

### Takeaway
The designers who spoke treat breaking as **the intended fantasy**: "breaking a Slot Machine" (CloverPit); "Break the game with rule-bending boons" (Ballionaire's store page). They tune **by feel and by numbers**, and nerf only items that *crowd out other strategies* or are "too game-breaking". Nobody published a target-vs-power formula. LBAL's designer froze balance at 1.0 and accepted imperfection. Balatro's LocalThunk calls randomness "possibly too much" and frames mastery as building something "that can't be easily countered".

### Cited Findings
- **LocalThunk (Rogueliker, 7 Mar 2024)** [V] ([source](https://rogueliker.com/balatro-interview/)):
  - "I wouldn't describe Balatro as a 'hard' game to balance – it's just an ongoing process."
  - "it's better to just do it by feel."
  - "if the testers or community notice something is clearly wrong, it gets a patch, then we reassess."
  - "almost all balance changes can be made by changing a number."
  - On cutting or nerfing: "it's just too good and cannibalises all the adjacent strategies around it"; "sometimes effects are scrapped entirely, sometimes they're tweaked."
  - "There is a lot of randomness, possibly too much."
  - "the metastrategy for Balatro is around mitigating risk and having a build that can't be easily countered."
- **Balatro 1.1:** LocalThunk expects to release 1.1.0, then a 1.1.1 "a few months later with bug fixes and balance tweaks"; no 1.2 is planned. Still unreleased as of the Sep 2026 coverage [S] ([PC Gamer](https://www.pcgamer.com/games/card-games/balatros-big-1-1-update-is-delayed-to-2026-for-a-very-good-reason-im-slow); [GodisaGeek](https://godisageek.com/2026/09/balatro-1-1-update-new-jokers-lunker/)).
- **Panik Arcade, CloverPit (GamePressure, 23 Nov 2025)** [V] ([source](https://www.gamepressure.com/newsroom/many-aaa-titles-have-been-exploiting-players-cloverpit-developers/ze89e8)):
  - "our strong point is making players immediately understand what the game is about: breaking a Slot Machine".
  - Players have "the desire to completely cheat and destroy it for a bunch of extra cash".
  - "we are definitely rebalancing and fixing stuff."
- **CloverPit patch 1.1 (1 Oct 2025)** [V] ([PCGamesN](https://www.pcgamesn.com/cloverpit/update-1-1-patch-notes)):
  - Charm cap fixed at 33; exploits fixed (giant mushroom in a drawer; Dung Beetle counting discards twice).
  - The fan-requested feature was a machine *speed-up on big combos*: rewarding the break with feel rather than more power.
- **CloverPit 1M update (Nov 2025):** nerfed Cigarettes and CloverPot as "too game-breaking"; reworked Hourglass, called "the most useless thing ever seen in the entire universe" [S] (PC Gamer, body not fetched). Added Hard Mode with doubled debt [S].
- **Daniel DiIorio, LBAL (22 Jan 2023)** [V] ([TrampolineTales blog](https://blog.trampolinetales.com/whats-next-for-luck-be-a-landlord/)):
  - "the game's balance isn't perfect".
  - "I don't foresee myself making any balance changes to Luck be a Landlord now that the game's out of Early Access".
  - The game has "never dipped below 100 concurrent players on Steam since endless mode was added."
- **newobject, Ballionaire:**
  - Store page: "Break the game with rule-bending boons" [V].
  - Prototype devlog: money-goal computation "simplified" and made "slightly less mean" [S] ([itch devlog](https://newobject.itch.io/ballionaire/devlog)).
  - The publisher added an item ban list in response to pool-bloat and tribulation complaints (8 Jan 2025) [C].

### Inferences
- **None of these designers try to prevent breaking.** They manage *when* and *how often* it happens:
  - Rarity and prices delay the strongest layers.
  - Counters stop one engine from being universal.
  - Nerfs remove items that make every other path pointless.
  - Endless or super-exponential formulas give broken builds a place to go.
- The failure mode they patch is **a single item that breaks the run alone and early.** CloverPit's Cigarettes/CloverPot and Balatro's "cannibalises adjacent strategies" are examples. Multi-layer combinations that break late are left alone or even celebrated, as with the speed-up feature and the naneinf culture.

### Gaps
- No GDC talk or devlog with an explicit target-curve derivation was found for any of these games.
- No Nubby's developer statement on the rubber-band quota was found.
- No Dungeon Clawler developer statement on Debt tuning was found.
- The full text of the PC Gamer CloverPit 1M-update article (exact nerf numbers and quotes) could not be fetched; only its headline and search summaries were available.
