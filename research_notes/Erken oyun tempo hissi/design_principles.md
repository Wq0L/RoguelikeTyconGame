# Established design principles for a fast, satisfying early-game TEMPO feel (incremental/clicker + roguelite)

Research date: 2026-12-03. Verification legend used below:
- **[fetched]** = I read the page itself in this session.
- **[search-summary]** = seen only via search-result summary/snippet, page not opened; treat wording as approximate.
- **[unverified]** = from general knowledge, no source retrieved this session; do not cite as fact without checking.

---

## Q1. What concrete rules of thumb exist (upgrade cadence, time-to-first-reward, cost growth multipliers)?

### Takeaway
The only hard, well-sourced numbers are cost-growth bases from real games (AdVenture Capitalist 1.07; Derivative Clicker 1.1; Idle Idol ~1.1 early) and the structural rule "exponential cost vs. linear/polynomial production, punctuated by milestone multipliers" (Pecorella). I found **no authoritative published target** for "seconds to first purchase" or "upgrade every N seconds"; the strongest cadence guidance is behavioural (Hopson: fixed-ratio rewards create a pause after each reward that grows with the ratio; avoid sudden reward drops; always offer a parallel activity).

### Cited Findings
**Incremental economy math (Anthony Pecorella, Kongregate; 3-part series, expands his 2016 talk "Quest for Progress")**
- Core model: the price of the next unit = base cost × growth rate^(units owned); production grows linearly or polynomially with units owned × multipliers. Exponential cost eventually beats any polynomial production; balancing is about where that crossover lands. [fetched] — [Pecorella, "The Math of Idle Games, Part I", Game Developer, 2016-10-13](https://www.gamedeveloper.com/design/the-math-of-idle-games-part-i)
- Concrete AdVenture Capitalist (Lemonade Stand) values: cost growth **1.07**, base cost ≈4 (3.738 because the first one is free), base production 1.67/s; at 10 owned next costs ≈7.87 and output ≈16.7/s; **×2 multipliers at 25 and 50 owned**, stacking. [fetched] — [Part I](https://www.gamedeveloper.com/design/the-math-of-idle-games-part-i)
- Why it feels accelerating then stalls: early on income outruns the next price so the player keeps buying; when costs catch up, milestone multipliers push income ahead again; eventually the wait becomes prohibitively long, which is the designed signal to prestige. [fetched] — [Part I](https://www.gamedeveloper.com/design/the-math-of-idle-games-part-i)
- On a log scale the newest generator tends to dominate and older ones feel pointless; fix by tuning multipliers so different generators lead at different stages and by adding purchasable upgrades. [fetched] — [Part I](https://www.gamedeveloper.com/design/the-math-of-idle-games-part-i)
- "Cheap but small" options can be mathematically better yet *feel* unrewarding (example: 10/s for 5 vs 10,000/s for 7,500) — feel and math diverge. [fetched] — [Part I](https://www.gamedeveloper.com/design/the-math-of-idle-games-part-i)
- Bulk-buy and max-affordable formulas for simple exponential costs: cost of n units owning k = b·r^k(r^n−1)/(r−1); max affordable = floor(log_r(c(r−1)/(b·r^k)+1)). [fetched] — [Part I](https://www.gamedeveloper.com/design/the-math-of-idle-games-part-i)
- Generator chains (each tier produces the tier below, like successive derivatives): one tier above currency → parabolic growth; more tiers approach exponential but stay sub-exponential, so exponential costs can still outpace them. Author says chains feel like "several idle games running at once." Derivative Clicker cost formula **5 × 1.1^n**; each purchased tier-1 building also boosts all tier-1 output by 0.05% so manual buys stay meaningful. [fetched] — [Pecorella, "The Math of Idle Games, Part II", Game Developer, 2016-12-14](https://www.gamedeveloper.com/game-platforms/the-math-of-idle-games-part-ii)
- Part I and II explicitly give **no** rule of thumb for time between purchases. [fetched] — [Part I](https://www.gamedeveloper.com/design/the-math-of-idle-games-part-i); [Part II](https://www.gamedeveloper.com/game-platforms/the-math-of-idle-games-part-ii)
- Source history conflict: one summary says the series expands Pecorella's MIGS 2016 talk, another names the GDC Europe 2016 talk "Quest for Progress"; both are 2016 versions of the same material. [search-summary] — [GDC Vault 1023863](https://www.gdcvault.com/play/1023863); [SlideShare "Quest for Progress GDC Europe 2016"](https://www.slideshare.net/slideshow/quest-for-progress-gdc-europe-2016/65405507)

**Practitioner balancing (Idle Idol)**
- Early costs grew ~**1.1× per level** while rewards grew linearly; cost overtook reward around level 35. A change of ~0.01 in the multiplier produces a large difference by the 20th upgrade — exponential bases are extremely sensitive. [fetched] — [Gabriel Padinha, "Balancing Tips: How We Managed Math on Idle Idol", Game Developer, 2020-07-09](https://www.gamedeveloper.com/design/balancing-tips-how-we-managed-math-on-idle-idol)
- Hand-tuned cost tables felt good early but broke late; a formula based on exponent growth gave steadily slowing pacing. Mathematically balanced charts can still be dull; they accepted deliberate imbalance (e.g. shorter cooldowns for constantly-used skills). [fetched] — [Padinha 2020](https://www.gamedeveloper.com/design/balancing-tips-how-we-managed-math-on-idle-idol)
- **"Check the UI before the math"**: testers said progression felt slow, but the real cause was a hard-to-find, poorly explained passive-skills screen. [fetched] — [Padinha 2020](https://www.gamedeveloper.com/design/balancing-tips-how-we-managed-math-on-idle-idol)

**Reward scheduling (behavioural psychology applied to games)**
- Fixed ratio (reward after N actions): a pause after each reward, then a burst; **the pause grows as N grows**. Fixed interval: pause, then increasingly frequent checking near the deadline. Variable ratio: steady, high activity with little pausing (strongest for sustained play). Variable interval: steady but slower. [fetched] — [John Hopson, "Behavioral Game Design", Gamasutra/Game Developer, 2001-04-27](https://www.gamedeveloper.com/design/behavioral-game-design)
- To avoid post-reward slumps, give several activities at once so the player can shift when one becomes unrewarding; chain schedules (reaching a stage is itself the reward for the next) are a special case. Sudden drops in reward rate cause frustration and quitting, so reduce rewards gradually. [fetched] — [Hopson 2001](https://www.gamedeveloper.com/design/behavioral-game-design)

**Unverified numbers often quoted**
- Cookie Clicker building cost growth of **1.15** per owned building is widely known but I did not retrieve a source this session. [unverified]

### Inferences
- A practical band for cost growth in short-run games is roughly 1.07–1.15; lower bases (1.07) keep the "income outruns price" phase longer, i.e. more purchases per minute early. Because of Padinha's sensitivity finding, early tempo should be tuned with simulation, not by eye.
- Pecorella's milestone multipliers (×2 at 25/50) are a ready-made tool for "bursts" of rapid purchasing without raising the base power curve; Hopson's fixed-ratio pause explains why big, rare upgrades early create dead air while small, frequent ones do not.
- For a roguelite round structure (fixed reward per round = fixed-interval-like), Hopson's advice implies keeping a second, always-available reward stream inside the round so there is no "wait for the next round" slump.

### Gaps
- No authoritative published target found for "time to first reward" or "upgrade every N seconds" in idle/clicker or roguelite design. Only anecdotal itch.io player/dev comments surfaced (e.g. "the first upgrade takes too long to save for"; "let players build the first big thing quickly, slow down after they understand the loop"), and I could not attribute them to specific posts reliably — [itch.io search results, e.g.](https://itch.io/post/2338703) [search-summary, attribution uncertain].
- Pecorella's GDC 2016 "Idle Chatter" slides and Subpixel's "10 rules" (Patreon returned 403) were not read; they may hold cadence rules.
- Kongregate's original blog URL for the series returned 404.

---

## Q2. How do juice/feedback techniques change perceived speed without changing balance?

### Takeaway
Juice/polish is defined by its authors as "maximum output for minimum input": it amplifies the perceived importance and physicality of events while leaving the underlying rules intact (Swink, Jonasson & Purho, Nijman, Pichlmair & Johansen). Empirical evidence that juice improves experience is **mixed**, and no source I found measured "perceived speed" directly; there are explicit warnings that over-juicing can hurt immersion/competence.

### Cited Findings
- Steve Swink: game feel is the mostly subconscious tactile sensation of controlling a digital object, built from visuals, sound and near-instant response. Polish (particles, screen shake, view shifts, squash & stretch) conveys physical properties through motion; a simple squash-and-stretch can imply squishiness without a real simulation. Swink advises adding only as much polish as needed to prototype the intended feel (polish is a time sink). [fetched] — [Swink, "Game Feel: The Secret Ingredient", Gamasutra, 2007-11-23](https://www.gamedeveloper.com/design/game-feel-the-secret-ingredient)
- Swink's book definition: "real-time control of virtual objects in a simulated space, with interactions emphasized by polish"; his argument that removing polish leaves the game's functionality unchanged but makes it less perceptually convincing and less appealing. Note his strict definition excludes abstract/grid and turn-based interaction. [search-summary, quoted via secondary sources] — [Pichlmair & Johansen arXiv](https://arxiv.org/pdf/2011.09201); [Wikipedia: Game feel](https://www.wikipedia.org/wiki/Game_feel)
- Martin Jonasson & Petri Purho, "Juice It or Lose It", **GDC Europe 2012** (Independent Games Summit): live on stage they turned a dull Breakout clone into a satisfying one with small tweaks (tweening, stretch/squeeze, particles, reactions) and released the source. [fetched] — [GDC Vault session page](https://www.gdcvault.com/play/1016487/Juice-It-or-Lose)
- Jonasson: juicy things wobble, squirt, bounce and make cute little noises; juice is "maximum output for minimum input." Purho: a game can have simple graphics and still feel right, but without that interactivity it feels off. [fetched] — [Game Developer video write-up, 2013-08-23](https://www.gamedeveloper.com/design/video-is-your-game-juicy-enough-) (note: this article calls it GDC Europe 2013; GDC Vault says 2012 — Vault is the primary record)
- Jan Willem Nijman (Vlambeer), "The Art of Screenshake", INDIGO Classes at The Control Conference, Amsterdam, **Nov 2013**: starts from a dull side-scrolling shooter and applies **30 small tweaks**, each making it better; examples named in the article: screen shake opposite to the gunfire direction, enemies with a 33% chance to explode harmlessly on death. [fetched] — [Game Developer, 2014-01-02](https://www.gamedeveloper.com/design/vlambeer-co-founder-shares-advice-on-building-better-action-games)
- Talk topic list per a university lecture deck: basic animation & sound, **lower enemy HP, more shooting and more enemies**, bigger explosions, permanence (smoke/debris), meaning (game-over screen), slow motion. [search-summary] — [Uni Bayreuth "GxD 10 Game Feel" slides](https://medienwissenschaft.uni-bayreuth.de/wp-content/uploads/GxD-10-Game-Feel.pdf)
- A step-by-step recreation lists: muzzle flash, impact effect, enemy knockback, permanence, camera lerp, screenshake, player knockback, hit pause, weapon recoil. [search-summary] — [DK Liao recreation devlog](https://dkliao.itch.io/the-art-of-screenshake-recreation/devlog/451576/quick-breakdown-of-all-the-effects)
- Nuclear Throne pistol breakdown (camera kicked back 6 px opposite the aim, +4 added to a fast-decaying shake value) appears in secondary write-ups; original attribution not confirmed. [search-summary, attribution uncertain] — [dev.to "The Art of Screen Shake"](https://dev.to/selfish_dev/the-art-of-screen-shake-33bi)
- Survey of 200+ sources: game feel splits into **physicality** (tuning; cohesion/predictability), **amplification** (juicing; empowerment and clearer feedback by signalling how important an event is), and **support** (streamlining; respond to intended action, make actions easier). [fetched abstract] — [Pichlmair & Johansen, "Designing Game Feel: A Survey", arXiv 2011.09201, 2020 (later IEEE Transactions on Games)](https://arxiv.org/abs/2011.09201)
- Empirical record is mixed: Juul & Begy's preliminary tile-matching study ("Good Feedback for Bad Players?", 2016) found no significant difference between juicy and non-juicy versions (no standardized measures). Hicks et al. ("Juicy Game Design", CHI PLAY 2019) ran studies with 40 and 32 participants on two research games; I did not retrieve their effect sizes. [search-summary] — [core.ac.uk paper](https://core.ac.uk/download/492524999.pdf); [Hicks et al. 2019 DOI](https://unpaywall.org/10.1145%2F3311350.3347171)
- A later controlled study ("How does juicy game feedback motivate? Testing curiosity, competence, and effectance") argues that overloading amplified feedback likely interferes with competence. [search-summary, exact attribution of that sentence unverified] — [Imperial College Spiral](https://spiral.imperial.ac.uk/entities/publication/253c32f5-d124-4a23-88b5-9aaaf114608d)
- Counterpoint talk: Folmer Kelly, "Don't Juice It or Lose It" (GDC Europe 2014) — added polish can cost immersion. [search-summary] — [GDC Vault](https://gdcvault.com/play/1020861/Don-t-Juice-It-or)

### Inferences
- "Perceived speed without balance change" maps to Pichlmair & Johansen's *amplification* (make each event read as important) plus *support/streamlining* (remove friction between intent and result, e.g. faster menu/transition response). Swink's squash-and-stretch point generalizes: feedback can imply more energy than the simulation actually has.
- Nijman's list mixes pure feedback (shake, flash, permanence) with **density changes** (lower enemy HP, more enemies, more shots). The density items are the ones that most change tempo; they are balance changes in raw terms but can be done "power-neutral" (e.g. more, smaller events whose total output stays constant).
- Given the mixed evidence and the over-juice warning, tempo gains are more defensible from event density and responsiveness than from stacking more effects.
- Project-context note (from the user's own project memory, not from sources): this project has explicitly rejected hit-stop, combo, vignette pulses and "chrome" juice (decorative labels), wants motion/sound only, no Random in feel code, post-processing off, and no gameplay-timing changes in feel passes. Several canonical items above (hit pause, slow motion, random 33% explode) therefore conflict with prior user decisions and should not be recommended as-is.

### Gaps
- No source found that measures **perceived speed/tempo** as a dependent variable of juice; Hicks et al. results not retrieved.
- Swink's book response-time thresholds (often quoted ~100 ms / ~240 ms) were not found in the retrieved article; treat any such figure as [unverified].

---

## Q3. What do experts recommend for the first minute / first session and for demos?

### Takeaway
Demo guidance converges on: make the first impression polished and easy, put an early payoff (a satisfying synergy/strategy) within reach fast, teach contextually rather than up front, and size the demo so median play is ~30–90 min (15 min is too short). Pacing theory (Schell) says open with a hook, then rise with rests. I found no authoritative "first 60 seconds" checklist.

### Cited Findings
- Mark Brown (GMTK), demo lessons from Word Play: a free demo means players invested nothing; polish presentation (he waited for composed music because a silent game reads as low quality); choose easier over harder difficulty to avoid rage-quits; **build in an early payoff** (demo included two perks that combine well so players quickly hit a satisfying strategy); treat the demo as marketing, not a playtest build. [fetched] — [Mark Brown, "How to make a great Steam Next Fest demo", GMTK Substack, 2025-06-09](https://gmtk.substack.com/p/how-to-make-a-great-steam-next-fest)
- Same source: 15-minute demo (Mind Over Magnet) was too short to build excitement; aim for **~30–90 min median playtime** (check Steamworks "median time played"); Word Play ≈1 h with ~25 of 120 perks and one mode. Contextual tutorial that appears the first time the player does something invalid. Tease locked content ("available in full release"), link to store page. Launching the demo ~2 weeks before Next Fest gave ~25,000 wishlists pre-event. [fetched] — [Brown 2025](https://gmtk.substack.com/p/how-to-make-a-great-steam-next-fest)
- Other demo-length opinions: ~20–30 min. Unity's Next Fest tips stress a "bulletproof" (bug-free) demo; Valve recommends releasing the demo at least 30 minutes before Next Fest starts to verify it works. [search-summary] — [Unity blog "5 pro tips for succeeding at Steam Next Fest"](https://unity.com/blog/steam-next-fest-developer-tips-unity); [Steamworks Next Fest tips](https://partner.steamgames.com/doc/marketing/upcoming_events/nextfest/tips?l=english)
- Jesse Schell's interest curve lens: does the experience open with a **hook**, does interest rise gradually **punctuated by rests**, is there a **grand finale** bigger than everything before; interest curves are **fractal** (the shape repeats at session, level and moment scale). Tools to reshape: raise tension (time limits, rising difficulty), add downtime between peaks, add new mechanics / high-risk-high-reward choices. [search-summary; secondary notes on The Art of Game Design ch. "Interest Curves"] — [Lens of the Interest Curve (notes)](https://gamefroot-developer.gitbooks.io/jesse-schell-the-art-of-game-design-lenses-1-to-1/content/061.html); [Routledge book page](https://www.routledge.com/The-Art-of-Game-Design-A-Book-of-Lenses-Third-Edition/Schell/p/book/9781315208435)
- Mike Stout calls the same shape an "intensity ramp". [search-summary] — [Stout, "Trinity Part 6: Intensity Ramps", Game Developer](https://www.gamedeveloper.com/design/trinity-part-6-intensity-ramps)
- Padinha: perceived slow progression was caused by an undiscoverable UI screen, not the curve — check onboarding/UI before re-tuning numbers. [fetched] — [Padinha 2020](https://www.gamedeveloper.com/design/balancing-tips-how-we-managed-math-on-idle-idol)

### Inferences
- For a clicker-roguelite demo, Brown's "early payoff" = guarantee that a satisfying interaction (a visible synergy or chain reaction) is reachable in the first run, ideally the first few rounds; Schell's hook says the first minute should already contain a small peak rather than a pure tutorial.
- Brown's "easier difficulty" and Hopson's "avoid sudden reward drops" both argue against an early fail state or a slow opening grind in the demo slice.

### Gaps
- No primary GDC talk or Valve document retrieved that gives a concrete first-minute / first-five-minutes checklist with numbers; the Steamworks tips page was not opened (search summary only).
- No sourced data on the share of demo players lost in the first minutes.

---

## Q4. How to keep late-game power-fantasy contrast while making the start faster? (incl. speed from event frequency/density rather than raw power)

### Takeaway
Sources support a layered answer: (1) exponential/polynomial economies naturally create a sawtooth of fast bursts and slow walls, and resets/prestige restore a fast start while each loop reaches further (Pecorella); (2) the overall curve should rise with rests toward a finale bigger than everything before (Schell); (3) event density and frequency are the main tempo levers in action-feel talks (Nijman's more enemies / lower HP / more shots). No source directly prescribes "make the start faster without flattening the late-game explosion"; that synthesis is inference.

### Cited Findings
- Milestone multipliers cause bursts of rapid purchasing; a player who just hit a big milestone tends to keep playing because that section moves quickly. Designers should vary reset points so runs are uneven, with slow and fast stretches. [fetched] — [Pecorella, "The Math of Idle Games, Part III", Game Developer, 2017-02-01](https://www.gamedeveloper.com/design/the-math-of-idle-games-part-iii)
- Prestige formulas use fractional exponents rather than true logs: AdVenture Capitalist p = 150·√(lifetime/10^15) (doubling needs ~3–4× previous run); Cookie Clicker cube root (~8×); Egg, Inc. ~1/7 exponent (~128×, rewards resetting at the same point); Realm Grinder quadratic-style on max earnings (~4×); Clicker Heroes based on upgrades purchased (log-like). [fetched] — [Part III](https://www.gamedeveloper.com/design/the-math-of-idle-games-part-iii)
- Prestige creates a "ladder-climbing" loop (reset for a big boost, which feels like power), likened to "launch" games, and brings numbers back to a manageable scale. [fetched] — [Part III](https://www.gamedeveloper.com/design/the-math-of-idle-games-part-iii)
- Exponential costs vs polynomial production: progress feels fast while income outruns price, then a wall signals the reset; on a log scale the newest tier dominates. [fetched] — [Part I](https://www.gamedeveloper.com/design/the-math-of-idle-games-part-i)
- Generator chains make lower tiers grow huge and feel like several games at once while staying sub-exponential — "a good balance" per the author. [fetched] — [Part II](https://www.gamedeveloper.com/game-platforms/the-math-of-idle-games-part-ii)
- Schell: grand finale should exceed everything before; rises punctuated by rests; fractal at every scale. [search-summary] — [Interest Curve notes](https://gamefroot-developer.gitbooks.io/jesse-schell-the-art-of-game-design-lenses-1-to-1/content/061.html)
- Hopson: variable-ratio rewards give steady high activity; sudden reward drops cause quitting. [fetched] — [Hopson 2001](https://www.gamedeveloper.com/design/behavioral-game-design)
- Nijman's tweak list includes lower enemy HP, more shooting and more enemies, bigger explosions, permanence, slow motion. [search-summary] — [Uni Bayreuth slides](https://medienwissenschaft.uni-bayreuth.de/wp-content/uploads/GxD-10-Game-Feel.pdf)
- Pichlmair & Johansen: amplification signals how important an event is. [fetched abstract] — [arXiv 2011.09201](https://arxiv.org/abs/2011.09201)

### Inferences
- **Frequency over magnitude early, magnitude + frequency late:** to speed the opening without inflating the late game, raise the *number of rewarding events per second* early (more, smaller events; cheaper first purchases; a lower early cost base such as ~1.07) while keeping total early output roughly the same; reserve *magnitude* jumps (milestone multipliers, big numbers, screen-filling effects) for later peaks so contrast survives. This combines Nijman's density levers, Hopson's fixed-ratio pause, and Pecorella's milestone bursts.
- **Scale feedback with importance, not uniformly:** amplification should be proportional to event importance (Pichlmair & Johansen), so early small events get short, light feedback and late chain reactions get the heaviest — otherwise the early game "uses up" the visual vocabulary of the explosion.
- **Log-scale thinking:** players perceive exponential growth as steady multiplicative steps (Pecorella's log-scale view); a late-game "explosion" reads as such only if digit counts / multiplier steps visibly jump compared to the early game.
- **Fast restart loop:** prestige/reset math (fractional-exponent currency) is the standard way to make each new run start faster than the last while still ending far beyond the previous peak — the roguelite meta-progression analogue.
- **Tension/release:** Schell's "rest periods" and Pecorella's "uneven runs with slow and fast stretches" both say a constant maximum tempo is not the goal; the start should be fast relative to a deliberate mid-game breather, not uniformly fast.

### Gaps
- No primary source found that explicitly prescribes "make speed come from event frequency/density rather than raw power"; this is synthesis from Nijman, Hopson and Pecorella.
- No developer-sourced pacing data for Vampire Survivors-style level-up frequency (search found only general interviews; a critic described level-ups as dopamine moments, not developer guidance) — [Epic Games Store article on Vampire Crawlers](https://store.epicgames.com/news/how-vampires-crawlers-does-and-doesn-t-reinvent-the-deckbuilder-wheel?lang=en-US) [search-summary].
- Pecorella's "Idle Chatter" (GDC 2016) and "Quest for Progress" slides were not opened; they may contain explicit early-vs-late pacing curves.
