# Player power vs. game demands in score/quota-target roguelikes (Balatro, Luck be a Landlord, Slay the Spire, Lethal Company, Dungeon Clawler)

Research date: 2026-12-04. All numbers are quoted from the cited page unless marked **[computed]** (my arithmetic on cited numbers), **[approx./version-dependent]** or **[unverified]**. Fetch notes: the Luck be a Landlord wikis (fandom, wiki.gg) and two LBAL guides refused automated fetches (HTTP 401/402/403/404), so LBAL numbers come from search-result snippets of those pages and are weaker than the Balatro and Slay the Spire numbers. Those came from full page fetches.

## Q1. What are the exact requirement numbers per stage, and how fast do they grow per stage?

### Takeaway
Balatro's 8-ante requirement grows on average about **2.1× per ante on White, 2.3× on Green and 2.5× on Purple**. The growth is front-loaded: the step ratio falls from about 2.7–3.3× in early antes to about 1.4–1.8× by ante 8. Endless (ante 9+) then switches to a **super-exponential** formula in which the ratio between antes itself explodes (2.2× → 5× → 13× → 42× → 157×…). Luck be a Landlord's rent also rises steeply at first and flattens late: 25 coins at payment 1 to 777 at payment 12, about 31× over 11 steps or ~1.37× per payment. Its endless rent is then only **linear** (+500 per payment). Slay the Spire boss HP grows only about **1.5–1.6× per act**, and Ascension adds just **~4–7% HP**. StS raises pressure through damage, movesets and caps rather than HP walls. Lethal Company's profit quota grows **cubically**: the quota increase is quadratic in the number of quotas met, so the per-quota ratio slowly falls (1.8× → 1.3×) but never stops growing.

### Cited Findings

**Balatro: base chip requirement per ante ("Base" = White/Red; columns apply from that stake upward)** — [Balatro Wiki, Blinds and Antes](https://balatrowiki.org/w/Blinds_and_Antes)

| Ante | White (base) | Green+ | Purple+ |
|---|---|---|---|
| 0 and lower | 100 | 100 | 100 |
| 1 | 300 | 300 | 300 |
| 2 | 800 | 900 | 1,000 |
| 3 | 2,000 | 2,600 | 3,200 |
| 4 | 5,000 | 8,000 | 9,000 |
| 5 | 11,000 | 20,000 | 25,000 |
| 6 | 20,000 | 36,000 | 60,000 |
| 7 | 35,000 | 60,000 | 110,000 |
| 8 (Showdown) | 50,000 | 100,000 | 200,000 |

- Blind multipliers on the ante base: Small Blind 1×, Big Blind 1.5×, regular Boss Blinds 2×. Exceptions: **The Wall 4×**, **Violet Vessel 6×** (showdown) and **The Needle 1×**. The other showdown blinds (Amber Acorn, Verdant Leaf, Crimson Heart, Cerulean Bell) are 2× — [Balatro Wiki, Blinds and Antes](https://balatrowiki.org/w/Blinds_and_Antes)
- Cash per blind: Small $3 (none on Red Stake or higher), Big $4, Boss $5, Showdown $8 — [Balatro Wiki, Blinds and Antes](https://balatrowiki.org/w/Blinds_and_Antes)
- Stakes stack in this order: White (base) → Red (Small Blind gives no money) → **Green ("Required score scales faster for each Ante")** → Black (Eternal jokers) → Blue (−1 discard) → **Purple ("Required score scales faster for each Ante")** → Orange (Perishable jokers, "debuffed after 5 rounds") → Gold (Rental jokers, "$3 per round"). "Each new stake modifier is added onto the previous ones" — [Balatro Wiki, Stakes](https://balatrowiki.org/w/Stakes)
  - Conflict/caveat: the fetched Stakes summary also gave Blue Stake "Balance Chips and Mult" and "X2 base Blind size". From prior knowledge, those are the **Plasma Deck's** effects, not Blue Stake's. This looks like an extraction error, so treat it as unverified.

**Balatro: derived blind sizes and growth ratios [computed from the table above]**

| Ante | White Big (×1.5) | White Boss (×2) | Green Boss | Purple Boss | Ratio to prev. ante, White / Green / Purple | Green÷White | Purple÷White |
|---|---|---|---|---|---|---|---|
| 1 | 450 | 600 | 600 | 600 | — | 1.00 | 1.00 |
| 2 | 1,200 | 1,600 | 1,800 | 2,000 | 2.67 / 3.00 / 3.33 | 1.13 | 1.25 |
| 3 | 3,000 | 4,000 | 5,200 | 6,400 | 2.50 / 2.89 / 3.20 | 1.30 | 1.60 |
| 4 | 7,500 | 10,000 | 16,000 | 18,000 | 2.50 / 3.08 / 2.81 | 1.60 | 1.80 |
| 5 | 16,500 | 22,000 | 40,000 | 50,000 | 2.20 / 2.50 / 2.78 | 1.82 | 2.27 |
| 6 | 30,000 | 40,000 | 72,000 | 120,000 | 1.82 / 1.80 / 2.40 | 1.80 | 3.00 |
| 7 | 52,500 | 70,000 | 120,000 | 220,000 | 1.75 / 1.67 / 1.83 | 1.71 | 3.14 |
| 8 | 75,000 | 100,000 | 200,000 | 400,000 | 1.43 / 1.67 / 1.82 | 2.00 | 4.00 |

- Over ante 1→8 the total growth is White 167×, Green 333× and Purple 667×. Geometric mean per ante: **White ≈2.08×, Green ≈2.29×, Purple ≈2.53×** [computed].
- A Violet Vessel showdown at ante 8 is 300,000 on White, 600,000 on Green and **1,200,000 on Purple+** [computed: 6× base]. A Steam thread cited "1.2M" as a top-ante target, which matches this value (see Q2 caveat).

**Balatro: Endless Mode (ante 9+) requirements, White / Green / Purple** — [Balatro Wiki, Blinds and Antes](https://balatrowiki.org/w/Blinds_and_Antes)

| Ante | White | Green | Purple | White ratio vs prev. ante [computed] |
|---|---|---|---|---|
| 9 | 110,000 | 230,000 | 460,000 | 2.2× |
| 10 | 560,000 | 1,100,000 | 2,200,000 | 5.1× |
| 11 | 7,200,000 | 14,000,000 | 29,000,000 | 12.9× |
| 12 | 300,000,000 | 600,000,000 | 1,200,000,000 | 41.7× |
| 13 | 47,000,000,000 | 94,000,000,000 | 1.8e11 | 157× |
| 14 | 2.9e13 | 5.8e13 | 1.1e14 | 617× |
| 15 | 7.7e16 | 1.5e17 | 3.0e17 | 2,655× |
| 16 (Showdown) | 8.6e20 | 1.7e21 | 3.4e21 | 11,169× |
| 20 | 4.3e43 | 8.6e43 | 1.7e44 | — |
| 24 (Showdown) | 1.6e77 | 3.3e77 | 6.6e77 | — |
| 32 (Showdown) | 2.7e179 | 5.4e179 | 1.0e180 | — |
| 38 | 4.5e288 | 9.0e288 | 1.8e289 | — |
| 39 | 4.8e309 → overflows to "naneinf" | 9.6e309 | 1.9e310 | — |

- The wiki says ante 39 overflows the double-precision limit (~1.8e308). Scoring "naneinf" there counts as completing Endless Mode — [Balatro Wiki, Blinds and Antes](https://balatrowiki.org/w/Blinds_and_Antes)
- Endless formula: the wiki's formula text came through garbled. The form that reproduces the wiki's values is **Req(ante) = 50,000 × (1.6 + (0.75·c)^(1 + 0.2·c))^c, with c = ante − 8, rounded down to 2 significant digits** (×2 on Green, ×4 on Purple, because the ante-8 base doubles/quadruples). [computed check: c=1 gives 115,400 → 110,000 ✓; c=4 gives 3.03e8 → 300,000,000 ✓; c=8 gives ≈8.7e20 → 8.6e20 ✓]. Both the base and the exponent grow with the ante, so the curve is super-exponential, not merely exponential.

**Balatro: baseline player output (hand base values; Score = Chips × Mult)** — [Balatro Wiki, Poker Hands](https://balatrowiki.org/w/Poker_Hands)

| Hand | Base Chips | Base Mult | +Chips/level | +Mult/level |
|---|---|---|---|---|
| High Card | 5 | 1 | +10 | +1 |
| Pair | 10 | 2 | +15 | +1 |
| Two Pair | 20 | 2 | +20 | +1 |
| Three of a Kind | 30 | 3 | +20 | +2 |
| Straight | 30 | 4 | +30 | +3 |
| Flush | 35 | 4 | +15 | +2 |
| Full House | 40 | 4 | +25 | +2 |
| Four of a Kind | 60 | 7 | +30 | +3 |
| Straight Flush | 100 | 8 | +40 | +4 |
| Five of a Kind | 120 | 12 | +35 | +3 |
| Flush House | 140 | 14 | +40 | +4 |
| Flush Five | 160 | 16 | +50 | +3 |

- Joker effect types on the wiki: **+Chips** (e.g., Blue Joker), **additive +Mult** (e.g., Joker "+4 Mult", $2), **multiplicative ×Mult** (e.g., Cavendish "X3 Mult", $4; Baron, each King held in hand "X1.5 Mult"), chips+mult, retrigger, effect and economy. Scaling ×Mult examples: **Hologram** gains X0.25 Mult per card added to the deck; **Obelisk** gains X0.2 per consecutive hand that isn't your most-played hand; **Joker Stencil** gives X1 Mult per empty joker slot. There are 150 jokers: 61 Common, 64 Uncommon, 20 Rare, 5 Legendary — [Balatro Wiki, Jokers](https://balatrowiki.org/w/Jokers)

**Luck be a Landlord: rent schedule (base floor)**
- Rent starts at **25 coins due in 5 spins** — [Pocket Gamer review](https://www.pocketgamer.com/luck-be-a-landlord/review/) (via search snippet); [LBAL Fandom wiki, Rent](https://luck-be-a-landlord.fandom.com/wiki/Rent) (via search snippet; direct fetch blocked)
- The 12th and final payment is **777 coins with 10 spins**. Paying it wins the run — [LBAL Fandom wiki, Rent](https://luck-be-a-landlord.fandom.com/wiki/Rent) (snippet); [Steam discussion "Ending"](https://steamcommunity.com/app/1404850/discussions/0/4809273833188893528/) (snippet)
- Spins per payment rise from **5 in the first payments to 10 from payment 11 on**. Each spin costs **1 coin** — [LBAL Fandom wiki, Rent / main page](https://luck-be-a-landlord.fandom.com/wiki/Luck_be_a_Landlord) (snippet)
- Intermediate payments **[approx./version-dependent]**: a SteamSolo guide table, seen only through a search summary, gives roughly **25, 50, 100, 150, 225, 300, 350 (alt. 375), 425 (alt. 450), 600, 625 (alt. 650) … 777**. The parenthetical values are alternates. The Fandom Rent page also keeps a per-version history of rent changes — [SteamSolo guide](https://steamsolo.com/guide/a-general-guide-to-luck-be-a-landlord-luck-be-a-landlord/) (snippet; direct fetch 404). From prior memory, a commonly quoted schedule is 25/50/100/150/225/300/350/425/575/625/675/777 **[unverified; conflicts slightly with SteamSolo for payments 7–11]**.
- **Endless Mode**: after the 777 payment, rent starts at **1,000 coins and rises by 500 per payment**, with 10 spins each — [LBAL Fandom wiki, Landlord](https://luck-be-a-landlord.fandom.com/wiki/Landlord) (snippet)
- The game has **20 Floors** (ascension-like levels). Winning (12 payments) unlocks the next Floor. Floors add "more money to certain rent payments", "more duds" in the machine, and on later floors "more times you have to pay extra rent" — [Twinfinite](https://twinfinite.net/guides/how-many-floors-are-in-luck-be-a-landlord/) (snippet; direct fetch 403). A Floor 20 guide on the Fandom wiki has its own rent chart (not retrieved) — [LBAL Fandom, Floor 20 Guide](https://luck-be-a-landlord.fandom.com/wiki/Floor_20_Guide)
- Required coins per spin [computed from confirmed endpoints]: payment 1 = 25/5 = **5 coins/spin**; payment 12 = 777/10 = **77.7 coins/spin** (≈15.5× in required per-spin income); endless payment 1 = 100 coins/spin, then +50 coins/spin per payment.

**Slay the Spire: boss HP by act (base → Ascension 9+)**

| Act | Boss | Base HP | A9+ HP | Notes | Source |
|---|---|---|---|---|---|
| 1 | Slime Boss | 140 | 150 | At ≤50% HP splits into Acid Slime (L) + Spike Slime (L), each with the boss's current HP | [wiki.gg](https://slaythespire.wiki.gg/wiki/Slime_Boss) |
| 1 | The Guardian | 240 | 250 | Mode Shift threshold 30 (A9: 35, A19: 40), +10 per shift | [wiki.gg](https://slaythespire.wiki.gg/wiki/The_Guardian) |
| 1 | Hexaghost | 250 | 264 | Divider = (N+1)×6 with N = player HP ÷ 12 (scales with player HP) | [wiki.gg](https://slaythespire.wiki.gg/wiki/Hexaghost) |
| 2 | Bronze Automaton | 300 | 320 | Bronze Orbs 52–58 (A8+: 54–60) | [wiki.gg](https://slaythespire.wiki.gg/wiki/Bronze_Automaton) |
| 2 | The Champ | 420 | 440 | — | [wiki.gg](https://slaythespire.wiki.gg/wiki/The_Champ) |
| 2 | The Collector | 282 | 300 | Torch Heads 38–40 (A8+: 40–45) | [wiki.gg](https://slaythespire.wiki.gg/wiki/The_Collector) |
| 3 | Awakened One | 300 | 320 | Rebirth "heals to full HP" for phase 2; Curiosity: +1 Strength per Power played (2 at A19, ascension label unclear on page) | [wiki.gg](https://slaythespire.wiki.gg/wiki/Awakened_One) |
| 3 | Time Eater | 456 | 480 | Time Warp: after a set number of cards played, ends your turn and gains Strength (page gives no card count) | [wiki.gg](https://slaythespire.wiki.gg/wiki/Time_Eater) |
| 3 | Donu and Deca | 250 each | 265 each | Two-enemy fight | [wiki.gg](https://slaythespire.wiki.gg/wiki/Donu_and_Deca) |
| 4 | Corrupt Heart | 750 | 800 | **Invincible: can lose at most 300 HP per turn (200 at A19+)**; Beat of Death 1 dmg per card played (2 at A19+) | [wiki.gg](https://slaythespire.wiki.gg/wiki/Corrupt_Heart) |

- Ascension effects on enemies: A2/A3/A4 raise damage for normal enemies, elites and bosses. A7/A8/A9 give them "more health and sometimes … more Block". A17/A18/A19 give "more challenging movesets and abilities". A20 adds a double boss at the end of Act 3. Other levels tax the player: A5 heals only 75% after bosses, A6 starts at −10% HP, A10 adds the Ascender's Bane curse, A11 removes a potion slot, A12 halves upgraded-card frequency in Acts 2–3, A13 cuts boss gold by 25%, A14 lowers max HP, A15 makes events worse, A16 makes shops 10% dearer — [Slay the Spire wiki.gg, Ascension](https://slaythespire.wiki.gg/wiki/Ascension)
- A9 HP increase per boss [computed]: Slime +7.1%, Guardian +4.2%, Hexaghost +5.6%, Automaton +6.7%, Champ +4.8%, Collector +6.4%, Awakened +6.7%, Time Eater +5.3%, Donu/Deca +6.0%, Heart +6.7%.
- Average boss HP per act, base [computed]: Act 1 ≈ 210; Act 2 ≈ 334; Act 3 ≈ 519 (counting Awakened One as ~600 effective because phase 2 heals to full, and Donu+Deca as 500 combined; this effective-HP treatment is my inference); Heart 750. Act-to-act growth is about **1.6× → 1.55× → 1.45×**.

**Lethal Company: profit quota (a money quota, the closest "quota" analogue)**
- The first quota is **130**. The increase after each quota is **100 × (1 + timesFulfilled²/16) × (random factor; random term in [−0.5, 0.5])**. The increase is quadratic in the number of quotas fulfilled, so the quota value grows cubically and the total money required grows quartically — [Lethal Company Fandom wiki, Profit Quota](https://lethal-company.fandom.com/wiki/Profit_Quota) (via search snippet); [ambco-iscte probability analysis](https://ambco-iscte.github.io/posts/Using-Probability-Theory-to-Benefit-the-Company) (snippet)
- A mod's documentation lists average increases of ~106, 125, 156 and 200, giving cumulative quotas of ~236, 361, 517 and 717 from 130. The default "curve sharpness" is 16 — [Thunderstore, Configurable Quota 1.4.4](https://thunderstore.io/c/lethal-company/p/seechela/Configurable_Quota/v/1.4.4/)
- The game has no maximum quota — [Dot Esports](https://dotesports.com/general/news/what-is-the-highest-quota-in-lethal-company-answered)
- Expected quota sequence [computed from the formula with the random factor at its mean]: Q1 130 → Q2 236 → Q3 361 → Q4 517 → Q5 717 → Q6 973 → Q7 1,298 → Q8 1,704 → Q9 2,204 → Q10 2,810. Step ratios: 1.82, 1.53, 1.43, 1.39, 1.36, 1.33, 1.31, 1.29, 1.27 (growth slows but each increase gets bigger).

### Inferences
- **Curve shapes compared:**
  - Balatro (antes 1–8): exponential with a falling ratio. Endless: super-exponential.
  - LBAL: steep early (2×, 2×, 1.5×, 1.5×…), flatter late (~1.1×). Endless is linear (+500).
  - StS: roughly linear HP growth (~1.5× per act) plus mechanical counters.
  - Lethal Company: polynomial (cubic).
  - None of these games uses one constant growth factor across the whole run. Balatro and LBAL both front-load the multiplier, so early stages feel tight, then let it decay so scaling builds can "pull ahead" late.
- For comparison with our harvest quota (10 × 1.45^n per 5-round period, per project memory): 1.45× per period is a constant ratio. It is close to Balatro's late-ante ratios (1.4–1.8×) and Lethal Company's mid ratios (~1.3–1.4×), but much below Balatro's early ratios (2.5–3.3×). Unlike Balatro and LBAL, a constant 1.45× never decelerates, so it will out-scale additive-only builds eventually but cannot "break" multiplicative builds unless a separate escalation layer exists.
- Stake/Ascension changes in Balatro hit **mid/late antes hardest**: Purple is only 1.25× White at ante 2 but 3–4× from ante 6 on. That is where scaling builds would otherwise run away.

### Gaps
- The exact per-payment LBAL rent table (payments 2–11) and spin counts for each payment could not be fetched; the wiki and guide sites refused automated access. The values above are approximate and conflict slightly between sources and game versions.
- I did not retrieve LBAL's per-floor rent charts (the Floor 20 Guide has one).
- Balatro's exact Green/Purple scaling mechanism is only given as tables; there is no published formula beyond them.
- Number of spins per Lethal Company quota cycle (commonly 3 days) was not verified in this pass **[unverified]**.
- No data for Ballionaire: searches turned up no source on its round-target scaling. Cobalt Core is not score/quota-based, so it was not researched.

## Q2. How fast do strong builds' outputs grow relative to requirements? When does a run typically "break" the game?

### Takeaway
In Balatro, a large share of players ends up scoring **10× to 1,000× the final White boss requirement (100,000)** in a single hand. 47.7% of Steam players have scored 1,000,000 in one hand and 22.4% have scored 100,000,000, against 71.4% who have won any run. So builds typically break the base curve by ante 8 through multiplicative (×Mult) scaling. Endless then catches almost everyone by about **ante 11–13**, where requirements reach 7.2M → 300M → 47B. In StS the designers cap output directly (the Heart can lose only 300 HP per turn, 200 on A19+) rather than inflating HP. That suggests strong decks routinely exceed the Heart's HP budget per turn. Dungeon Clawler's endless shows the classic failure mode: flat player growth against percentage enemy growth.

### Cited Findings
- **Balatro Steam global achievement rates (snapshot fetched 2026-12-04)** — [Steam Global Achievement Stats, Balatro](https://steamcommunity.com/stats/2379780/achievements):

| Achievement | Requirement | % of players |
|---|---|---|
| Ante Up! | Reach Ante 4 | 89.7% |
| 10K | Score 10,000 chips in a single hand | 84.3% |
| Ante Upper! | Reach Ante 8 | 74.4% |
| Heads Up | Win a run | 71.4% |
| Retrograde | Get any poker hand to level 10 | 64.7% |
| 1,000K | Score 1,000,000 chips in a single hand | 47.7% |
| Low Stakes | Win on at least Red Stake | 43.6% |
| Mid Stakes | Win on at least Black Stake | 30.2% |
| 100,000K | Score 100,000,000 chips in a single hand | 22.4% |
| Speedrunner | Win a run in 12 or fewer rounds | 20.1% |
| High Stakes | Win on at least Gold Stake | 12.2% |

- An earlier search snapshot showed 48.9% for 1,000K and 21.0% for 100,000K, so these percentages drift over time — [Steam Global Achievement Stats](https://steamcommunity.com/stats/2379780/achievements) (search snippet vs. fetch)
- Anecdotal Balatro endless data from Steam forums (search snippets only; the specific threads were not individually opened, so treat as **low confidence**):
  - A player averaging ~3 million per hand could not beat ante 12, whose small blind is 300 million.
  - A player needed ~10,800,000 on ante 11 and lost with ~10.2 million.
  - Candidate threads: [Steam thread A](https://steamcommunity.com/app/2379780/discussions/0/4308327178402968357), [Steam thread B](https://steamcommunity.com/app/2379780/discussions/0/596266515199698431)
- A strategy guide says linear-scoring builds fall behind by about ante 5 on Green Stake. This is opinion, and the source's quality is unclear — [Switchblade Gaming, Balatro advanced strategy](https://www.switchbladegaming.com/balatro/advanced-strategy-guide-2/) (snippet)
- Balatro multiplicative joker values: Cavendish X3, Baron X1.5 per King held, and Hologram +X0.25 per card added (a scaling multiplier) — [Balatro Wiki, Jokers](https://balatrowiki.org/w/Jokers)
- StS Corrupt Heart: Invincible means it "Can only lose X more HP this turn", with X = 300 (base) and 200 (A19+), on a pool of 750/800 HP — [Slay the Spire wiki.gg, Corrupt Heart](https://slaythespire.wiki.gg/wiki/Corrupt_Heart)
- StS anti-scaling boss mechanics:
  - Awakened One gains Strength for every Power the player plays — [wiki.gg, Awakened One](https://slaythespire.wiki.gg/wiki/Awakened_One)
  - Time Eater ends your turn after a number of cards played — [wiki.gg, Time Eater](https://slaythespire.wiki.gg/wiki/Time_Eater)
  - Guardian's Mode Shift threshold rises by 10 per shift — [wiki.gg, The Guardian](https://slaythespire.wiki.gg/wiki/The_Guardian)
- Dungeon Clawler (Steam discussion, late 2024; user statements from a testing period):
  - Players complain that they get only flat increases while enemies gain percentage increases, and "a flat increase cannot keep up with enemy percent scaling".
  - Scaling was reportedly "incremental based" before testers recommended % scaling.
  - Shop prices "ramp up way too quickly" to be usable in endless runs.
  - Sources: [Steam discussion 1](https://steamcommunity.com/app/2356780/discussions/0/4635988522932680277); [Steam discussion 2](https://steamcommunity.com/app/2356780/discussions/0/591764020514535067). The search summary did not say which quote came from which thread.

### Inferences
- **Balatro "break point" [computed + inference]:** the 1,000K achievement means 1M in a single hand. That is 10× the White ante-8 boss (100k) and 2.5× the Purple ante-8 boss (400k). About two-thirds of players who ever won (47.7 / 71.4) have reached it. Not all of those hands happened by ante 8 (some were in endless), but it suggests a typical winning build overshoots the ante-8 requirement by about an order of magnitude.
- 100M in a single hand is 1,000× the White ante-8 boss. More players have reached it (22.4%) than have won on Gold Stake (12.2%), which suggests many players reach that output while pushing endless. On White, 100M only clears through endless ante 11; ante 12 (300M) stops it [computed from the table].
- Scaling asymmetry: requirements in antes 1–8 grow by a decelerating ratio, while ×Mult jokers compound (for example, five Kings held with Baron give 1.5^5 ≈ 7.6× [computed]). So player power accelerates while the requirement curve flattens. Endless reverses this: the requirement ratio per ante grows from 2.2× to 41.7× by ante 12 and to more than 10,000× by ante 16. No realistic build keeps pace, which makes ante 11–13 the practical wall for most builds, with only exotic builds reaching the ante 39 naneinf ceiling.
- **StS** keeps boss HP modest (≤800) and instead caps damage per turn (the Heart) and punishes specific scaling engines (Powers → Strength for Awakened One; card count → Time Warp). This "counter the engine, not the number" approach is the main alternative to numeric inflation.
- **LBAL:** required coins/spin rises about 15.5× over a full run (5 → 77.7) [computed]. Endless only adds a linear +500 per payment, so any build with compounding income will eventually outrun the curve. That puts LBAL's real long-term pressure in Floors, not endless.
- **Dungeon Clawler** shows the inverse risk. If player gains are additive and enemy scaling is percentage-based, the player inevitably falls behind, and players perceive it as unfair rather than challenging.

### Gaps
- No published dataset of "typical Balatro score by ante" (median hand score at ante 3/5/8) was found. The achievement percentages are the best available proxy, but they are lifetime-best values, not per-ante distributions.
- No source quantified typical StS deck damage per turn or per fight by act. The Heart's 300/turn cap implies that such damage was expected, but no figure was found.
- No LBAL data on typical income per spin at each payment.
- No developer interviews quantifying how fast builds are intended to outscale (e.g., LocalThunk's stated design intent) were retrieved in this pass.

## Q3. How do these games keep pressure after builds break the curve?

### Takeaway
There are four distinct levers:
1. **Steeper meta-difficulty tables.** Balatro's Green and Purple stakes double and then quadruple the late-ante targets; LBAL's 20 Floors add rent and duds; StS's 20 Ascensions raise damage, HP and movesets.
2. **Resource and economy taxes.** Red Stake removes the Small Blind money; Eternal, Perishable and Rental jokers; StS's heal/gold/potion/max-HP cuts.
3. **Super-exponential or unbounded endless curves.** Balatro endless up to a numeric-overflow ceiling; Lethal Company's cubic quota with no maximum. LBAL's linear endless is the weak counter-example.
4. **Mechanical counters and caps on specific engines.** Balatro's The Wall (4×) and Violet Vessel (6×); StS's Heart damage cap, Awakened One, Time Eater.

### Cited Findings
- Balatro stakes stack. Two of the eight stakes (Green, Purple) change the score curve; the others hit economy or joker reliability: Red (no Small Blind money), Black (Eternal jokers, "Can't be sold or destroyed"), Blue (−1 discard), Orange (Perishable jokers "Debuffed after 5 Rounds"), Gold (Rental jokers "$3 per round") — [Balatro Wiki, Stakes](https://balatrowiki.org/w/Stakes)
- Score-curve stakes: by ante 8 the requirement is 50,000 (White), 100,000 (Green) or 200,000 (Purple) — [Balatro Wiki, Blinds and Antes](https://balatrowiki.org/w/Blinds_and_Antes)
- Boss-specific spikes: The Wall is 4× base and Violet Vessel is 6× base, versus the usual 2× — [Balatro Wiki, Blinds and Antes](https://balatrowiki.org/w/Blinds_and_Antes)
- Endless: the super-exponential curve ends in a hard numeric ceiling. Ante 39 overflows to naneinf, and scoring naneinf there counts as completing Endless Mode — [Balatro Wiki, Blinds and Antes](https://balatrowiki.org/w/Blinds_and_Antes)
- Win-rate funnel across stakes: any win 71.4% → Red+ 43.6% → Black+ 30.2% → Gold 12.2% — [Steam Global Achievement Stats](https://steamcommunity.com/stats/2379780/achievements)
- LBAL: 20 Floors. Each win unlocks the next. Floors add money to certain rent payments, add duds, and on later floors add extra rent payments. Endless rent is 1,000 +500 per payment — [Twinfinite](https://twinfinite.net/guides/how-many-floors-are-in-luck-be-a-landlord/) (snippet); [LBAL Fandom, Landlord](https://luck-be-a-landlord.fandom.com/wiki/Landlord) (snippet)
- StS Ascension 1–20:
  - Enemy damage rises at A2–4 and HP/Block at A7–9.
  - Movesets get harder at A17–19, and A20 adds a double boss.
  - Player taxes come at A5, A6, A10–A16.
  - Source: [Slay the Spire wiki.gg, Ascension](https://slaythespire.wiki.gg/wiki/Ascension)
  - The HP bumps are small (+4–7%, [computed] from the boss pages above).
- StS boss mechanics that target runaway engines:
  - Heart: Invincible 300 → 200 per turn, Beat of Death 1 → 2 — [Corrupt Heart](https://slaythespire.wiki.gg/wiki/Corrupt_Heart)
  - Awakened One: Curiosity — [Awakened One](https://slaythespire.wiki.gg/wiki/Awakened_One)
  - Time Eater: Time Warp — [Time Eater](https://slaythespire.wiki.gg/wiki/Time_Eater)
  - Hexaghost: Divider scales with the player's current HP — [Hexaghost](https://slaythespire.wiki.gg/wiki/Hexaghost)
- Lethal Company: the quota increase grows quadratically and there is no maximum quota. The randomizer adds ±50% noise to each increase — [Lethal Company Fandom, Profit Quota](https://lethal-company.fandom.com/wiki/Profit_Quota) (snippet); [Dot Esports](https://dotesports.com/general/news/what-is-the-highest-quota-in-lethal-company-answered)
- Dungeon Clawler moved its endless/difficulty scaling to percentage-based and was testing "Debt" difficulty levels. One tester found Debt 10 "still feels a bit easy" and the step between levels "perhaps a bit too gradual" — [Steam discussion 1](https://steamcommunity.com/app/2356780/discussions/0/4635988522932680277); [Steam discussion 2](https://steamcommunity.com/app/2356780/discussions/0/591764020514535067) (snippets; user opinions from a testing build)

### Inferences
- **Two philosophies of post-break pressure:**
  - **(a) Number inflation**: Balatro endless and Lethal Company. Simple, and it guarantees an end, but at extreme values it can feel arbitrary. Balatro embraces this with an explicit overflow "finish line".
  - **(b) Engine-specific counters and caps**: StS. These keep numbers readable and force deck variety rather than raw scaling.
  - Balatro mixes both: stakes inflate targets, while boss blinds such as The Wall/Violet Vessel (and debuff bosses) counter specific builds.
- Balatro's stake ladder spends only 2 of 7 added modifiers on raw targets. The rest tax economy (Red), joker reliability (Black/Orange/Gold) and actions (Blue). This suggests pressure on the *means* of scaling (money, slots, durability) is as important as pressure on the target.
- For a harvest-score quota with periodic Trial (boss) rounds, two analogues are closest: (1) Balatro's per-ante base × blind multiplier (1×/1.5×/2×, with special 4×/6× bosses), which maps to period quota × Trial multiplier; (2) LBAL's "amount due within N spins" rent, which maps to quota within N rounds. Both games keep early steps steep (≥2×) and let later steps relax, then add a separate meta-difficulty table (stakes/floors) instead of making the base curve itself harsher.
- A linear endless (LBAL) is the weakest at restoring pressure. The super-exponential Balatro endless guarantees an end but turns into a "find the overflow build" game. Lethal Company's cubic curve sits between the two.

### Gaps
- I could not find exact per-floor modifier lists for LBAL (which floor adds which rent or duds).
- I found no developer statements (e.g., LocalThunk on Balatro, Mega Crit on StS) explaining why these specific curves or numbers were chosen.
- I could not obtain Ballionaire's difficulty/target system or the specifics of Dungeon Clawler's live (post-testing) difficulty levels.
