# Costly rewards in roguelikes: sizing, psychology, cost types, exclusion, readability and measurement (ERIGONE Sınama rewards)

Research date: 2026-12-05. Scope: design theory and player psychology of drawbacks, trade-offs, "deals" and risk/reward choices, turned into rules for sizing and presenting costs on ERIGONE's 31 boss ("Sınama") rewards: early (free), mid (R12+, only family continuations carry a cost), strong (R22+, most carry a cost), 3 choices per offer, at least one free option per offer.

Overlap note: `research_notes/Kotalı roguelike kırılma eşiği/power_budget_theory.md` already covers Schreiber's four-step cost-curve method and Magic 2011 numbers, the Hearthstone "vanilla test" (≈ 2 × mana + 1 stats), Schreiber's choice rule (an offer is worth its best option), Mega Crit's telemetry (pick rate, presence in winning decks, "what it was picked over"), and Riot's win-rate / ban-rate thresholds. Those are referenced here, not repeated. This note adds only material on **costs and drawbacks**.

Source-type tags: **[VP]** verified page (fetched and read), **[SS]** search-result snippet only (page not read), **[TS]** talk summary / secondary write-up of a talk, **[BL]** blog, forum, guide or community wiki, **[AC]** academic. Confidence: **H** / **M** / **L**.

Notation used in the Inferences: G = gross gain of the costly reward in M (doublings above quota), C = average cost in M, r = C / G, F = ΔM of a typical free reward of the same stage, λ = loss-aversion coefficient. Every ERIGONE number in the Inferences is my proposal derived from the cited material, not published practice.

---

## 1. Cost-to-gain sizing: how do designers price drawbacks, and how much stronger is a card with a drawback?

### Takeaway
Card-game cost curves price a drawback at (close to) the **full** value of the extra power it buys, so a drawback card is "on curve" (net neutral) on average and net positive only in decks that dodge the drawback. Nobody publishes a "cost = half the gain" rule. The developer's half rule coincides with on-curve pricing in one specific case: when the costly reward's gross gain is about 2× a free reward of the same stage (then cost = the extra above the free option = half the gross).

### Cited Findings
- Schreiber counts any drawback or limitation as a cost, treats a negative benefit as identical to a cost, and requires costs and benefits to be numerically equal on the curve. — [Game Balance Concepts, Level 3](https://gamebalanceconcepts.wordpress.com/2010/07/21/level-3-transitive-mechanics-and-cost-curves/) **[VP, H]**
- Schreiber's drawback prices in his Magic example: Defender (can't attack) is an extra cost of 1 (not a benefit of −1); "enters play tapped" is a cost of 1; a "can only block flyers" limitation is first priced at +2 and then questioned as too high (a commenter argues a partial blocking limit should be low-cost). Against his curve a 4-mana 4/3 has a total budget of 8, so a 1-point drawback buys about one extra stat point (≈ 12 % of the budget). — [same page](https://gamebalanceconcepts.wordpress.com/2010/07/21/level-3-transitive-mechanics-and-cost-curves/) **[VP, H]**
- Situational benefits: a conditional bonus (extra damage vs dragons) is both a benefit and a limitation on that benefit; Reach should give roughly half the benefit of Flying; whether an effect that works half the time is worth half is explicitly left open; a restricted benefit is never a cost (its value stays slightly above zero). — [same page](https://gamebalanceconcepts.wordpress.com/2010/07/21/level-3-transitive-mechanics-and-cost-curves/) **[VP, H]**
- Rosewater (Design 103, 2006): making a drawback card cheap does not fix a drawback players do not want to perform; drawbacks can be fun only if the player sees ways to navigate around them and is willing to do so; drawbacks forced on the player almost always produce an unpleasant experience. — [Making Magic: Design 103](https://magic.wizards.com/en/news/making-magic/design-103-2006-11-06) **[VP, H]**
- Kinstler (Game Developer blog, 2018) uses a "Heartlink Demon" (5 mana 8/8, you lose the game when it dies) as an example of an aggressively costed drawback card players still would not want to use; his revised 6-mana 11/11 becomes decent but too binary. Against the community vanilla budget (5 mana ≈ 11 stats) the 8/8 carries ≈ +5 stats, ≈ +2.5 mana of value, for a catastrophic drawback. — [Card Games: No Gain from Pain, Part 1](https://www.gamedeveloper.com/design/card-games-no-gain-from-pain-part-1) **[VP/BL, M]** (the card appears to be the author's illustrative design, not a printed card)
- Hearthstone Overload: community analysis describes Overload as splitting a card's true cost over two turns, a cost you cannot avoid even with spare mana; one forum poster values Overload at about 1–1.25 mana per point; the cost is lighter when the opponent contests the board with minions rather than spells; no official Blizzard exchange rate exists, and community threads say it is set case by case. Flamewreathed Faceless (4 mana 7/7, Overload 2) is the standard example of a body far above curve paid for with Overload. — [outof.games: Is overload a good keyword?](https://outof.games/realms/hearthstone/3um/is-overload-a-good-keyword/); [There Will Be Games: why Overload is the worst mechanic](https://www.therewillbe.games/articles-electronic-games/5444-why-overload-is-the-worst-mechanic-in-hearthstone); [Blizzard forum thread](https://us.forums.blizzard.com/en/hearthstone/t/shaman-legendary-inzah/104409/1) **[SS/BL, L-M]** (attribution of the 1–1.25 estimate to that exact thread is from the search summary)
- Slay the Spire's energy boss relics pair +1 Energy per turn with different drawbacks: Ectoplasm (no more Gold), Sozu (no more Potions), Runic Dome (enemy intents hidden). Guides disagree on their value: one rates Runic Dome A–S because at high skill the downside becomes trivial; a beginner guide says Ectoplasm often causes trouble unless the deck fits and avoids Runic Dome, while calling Sozu the easiest energy relic to take. — [Slay the Spire Wiki: Runic Dome](https://slaythespire.wiki.gg/wiki/Runic_Dome); [dood.gg relic guide](https://dood.gg/en/slay-the-spire/guides/relic-guide) **[SS/BL, M]**
- Risk of Rain 2 lunar items: guides describe every lunar item as a powerful effect paired with a meaningful drawback, advise building around the drawback rather than the upside, and say lunar items are not meant to be the best items; some players call parts of the set punishing and useless. No Hopoo Games statement of intent was found. — [SegmentNext: lunar items](https://segmentnext.com/risk-of-rain-2/lunar-items); [RogueRanker: lunar items](https://rogueranker.com/risk-of-rain-2-lunar-items/); [Steam discussion](https://steamcommunity.com/app/632360/discussions/0/1812044473332808629) **[SS/BL, L-M]**
- Binding of Isaac devil deals cost heart containers while Angel Room items are free; players debate whether devil items still justify the health cost (some ask why pay health when angel items are as good and free; others say the damage makes up for it); one player notes devil deals stopped being a no-brainer once they got riskier. — [Isaac wiki: Devil Room](https://bindingofisaacrebirth.wiki.gg/wiki/Devil_Room); [Steam discussion](https://steamcommunity.com/app/250900/discussions/0/3082130597031475958) **[SS/BL, L-M]**

### Inferences
- **Two published pricing regimes, neither is "half":**
  - *CCG on-curve regime* (Schreiber, Hearthstone): the drawback is priced at ≈ 80–100 % of the extra stats it buys. Arithmetic on Flamewreathed Faceless with the vanilla rule: 7/7 = 14 stats ≈ 6.5 mana; paid 4 + 2 locked = 6 → Overload refunds ≈ 2 of the ≈ 2.5 extra mana (r ≈ 0.8), or 0.8–1.0 using the forum's 1–1.25 mana per point. The residual edge comes from *timing* (front-loaded power, deferred cost), not from a cheap drawback.
  - *Catastrophic regime* (lose the game, Heartlink Demon): no stat discount makes it attractive. Rosewater and Kinstler agree. For ERIGONE: never price a cost that can end the run on its own.
- **Reconciling with the "half" assumption.** In an offer, the costly reward competes with the free reward F (Schreiber's choice rule: the offer is worth its best option). On-curve pricing means: average C ≈ G − F (net ≈ the free option). Hence r = (G − F)/G:
  - G = 1.5F → r ≈ 0.33; G = 2F → r = 0.50; G = 2.5F → r = 0.60; G = 3F → r ≈ 0.67.

  So "cost ≈ half the gain" is exactly on curve when the strong costly reward is about 2× a same-stage free reward. **State the rule relative to F, not as a fixed fraction of G.**
- **Proposed sizing rule (objective, bot-measured):** average C ≈ G − (1.0 to 1.2)·F, so the costly option nets slightly above the free option on average (the 1.2 compensates for perception; see section 2). Its spread across builds must straddle F: the matching build clearly above (net ≥ 1.5F), mismatched builds below (net ≤ 0.8F). Illustration in M: F = +0.4 (×1.32); costly G = +1.0 (×2); average C = 0.5 → net +0.5 (×1.41); matching build C = 0.1 → +0.9; mismatched C = 0.8 → +0.2.
- Schreiber's "err toward underpowered" pulls the other way from the 1.2 factor. My resolution: err toward underpowered on **G** (the ceiling, which drives breaks; see prior note), and toward generous on **C** (lighter costs), because over-costing produces dead rewards while a lighter cost on a capped G does not create runaway power.

### Gaps
- No roguelike studio (Mega Crit, Supergiant, Edmund McMillen, Hopoo, LocalThunk) publishes a numeric cost-to-gain ratio for drawback items. The Isaac and RoR2 material is player and guide opinion.
- No official Blizzard or Wizards exchange rate for Overload or for MTG drawbacks was found; the 1–1.25 figure is one forum poster.
- No original Slay the Spire 1 pick-rate or win-rate data for the energy boss relics was found.

---

## 2. Psychology: loss aversion, framing, endowment, "feels bad"

### Takeaway
Losses weigh roughly 1.3–2.25× as much as equal gains (best broad estimate ≈ 2), and owned things are valued about 2–2.5× more than unowned equivalents. A cost shown as a loss of something the player already has can therefore cancel a gain twice its size in the player's mind. The same net value feels very different depending on whether the cost reads as a *loss* or as a *condition / opportunity*, and designers (Blizzard's rest XP, Rosewater's Omen) have repeatedly changed the frame rather than the numbers.

### Cited Findings
- Loss aversion size: Brown, Imai, Vieider & Camerer (JEL 2024) pool 607 estimates from 150 articles; mean λ between 1.8 and 2.1 (point ≈ 1.955). Walasek, Mullett & Stewart (2024), restricted to choices over risky gambles, find λ ≈ 1.31 (95 % CI 1.10–1.53). Tversky & Kahneman's 1992 λ = 2.25 remains the classic benchmark. The gap is attributed to different literatures, tasks and models. — [Brown et al., JEL 2024](https://www.aeaweb.org/doi/10.1257/jel.20221698); [Walasek et al. (Warwick repository)](https://wrap.warwick.ac.uk/185745) **[AC, SS, M-H]** (link-to-paper attribution for Walasek from the search summary)
- Endowment effect: in Kahneman, Knetsch & Thaler (1990) mug markets, sellers' median asking price was more than twice buyers' median offer (one report: $5.75 vs $2.25, ≈ 2.5×; a summary gives ≈ $7 vs $3). Coursey, Hovis & Schultze (1987) reported the WTA/WTP gap shrinks with market experience. — [Kahneman, Knetsch & Thaler 1990 (PDF)](https://web.mit.edu/curhan/www/docs/Articles/15341_Readings/Behavioral_Decision_Theory/Kahneman_et_al_1990_Experimental_tests.pdf); [Wikipedia: Endowment effect](https://en.wikipedia.org/wiki/Endowment_effect) **[AC, SS, M]**
- Hedonic framing (Thaler 1985): to make mixed outcomes feel best, segregate gains, integrate losses, integrate a small loss into a larger gain (cancellation), and segregate a small gain from a larger loss ("silver lining"). Thaler & Johnson (1990) revised this ("quasi-hedonic editing": after a prior loss, people do not integrate a new loss as easily). — [Kamleitner & Hölzl 2009 (restating Thaler 1985)](https://social-econ-psych.univie.ac.at/fileadmin/user_upload/p_wp_psy/files/Downloads_EK/Kamleitner_Hoelzl_2009_Cost_Benefit_Associations_and_Financial_Behavior_APIR.pdf); [Thaler 1999, Mental Accounting Matters (PDF)](https://people.bath.ac.uk/mnsrf/Teaching%202011/Thaler-99.pdf) **[AC, SS, M]**
- Framing does not always change *behaviour*: de Quidt et al. found real-effort performance statistically indistinguishable under equivalent bonus vs penalty contracts, while an earlier study (Hannan et al.) found more effort under penalty framing. — [de Quidt et al., Bonus versus penalty (PMC)](https://www.ncbi.nlm.nih.gov/pmc/articles/PMC6956932/) **[AC, SS, M]**
- WoW rest system: the early XP system reduced XP the longer you played; players hated it. Blizzard doubled XP requirements so players start at 200 % and decay to 100 % — mathematically the same outcome, now framed as a bonus. Madigan calls it the magic of framing (quoting Chris Remo's account; Rob Pardo's role is reported second-hand). Beta-era tiers are reported loosely as 50 % ("fatigued") and 25 % ("exhausted"); sources conflict. The penalty was removed in beta patch 0.8. — [Psychology of Games: Framing and WoW's Rest System (2010)](https://www.psychologyofgames.com/2010/03/framing-and-world-of-warcrafts-rest-system/) **[VP/BL, M-H]**; [Engadget: History of WoW, part I](https://www.engadget.com/2007/10/21/the-history-of-the-world-of-warcraft-part-i/) **[SS, M]**
- Rosewater, "Psychological Reactions" (Making Magic, 24 Nov 2025): decisions are guided by emotion more than intellect; focus tests found having your best creature milled felt as bad as having it destroyed, though strategically milling barely matters, so Wizards cut one-shot mill; life gain feels good but is a poor strategic investment that inexperienced players over-pick; poison feels dreadful because nothing removes it; Omen cards were changed from going to the graveyard to shuffling back into the library, which barely matters strategically but kept the hope of casting the Dragon alive, and players used the mode freely. — [Making Magic: Psychological Reactions](https://magic.wizards.com/en/news/making-magic/psychological-reactions) **[VP, H]**
- Rosewater, Design 103: players want to feel in charge of their destiny; the work asked must match what players get out of it; and "One real negative experience will wipe out lots of positive ones." — [Making Magic: Design 103](https://magic.wizards.com/en/news/making-magic/design-103-2006-11-06) **[VP, H]**
- Rosewater, Twenty Years Twenty Lessons: Lesson 1 — change the game to match players, not the reverse (suspend creatures given haste); Lesson 5 — in Odyssey, discarding cards for value went against players who wanted to play their cards; Lesson 13 — make the fun part the correct strategy, because players will optimize the fun out. — [Twenty Years, Twenty Lessons—Part 1 (2016)](https://magic.wizards.com/en/news/making-magic/twenty-years-twenty-lessons-part-1-2016-05-30) **[VP, H]**; [talk notes (hamatti)](https://notes.hamatti.org/sources/talks/'magic-the-gathering'-20-years,-20-lessons-learned-by-mark-rosewater) **[TS, M]**
- Sid Meier (GDC 2010): Civilization Revolution testers accepted losing at 2:1 odds but were upset losing at 20:10, which they read as a sure win because the numbers were big; testers were as happy winning at 1:3 as at 3:1; the team concluded the system cannot be purely math-based. A planned near-collapse-then-recovery mechanic made players reload saves. — [Game Informer: Sid Meier, gamers aren't logical](https://gameinformer.com/b/news/archive/2010/03/12/sid-meier-gamers-arent-logical) **[VP/TS, M-H]**
- Riot (official dev post): counterplay (an action, choice or strategy that mitigates a threat) is a core value; stronger effects should come with more counterplay; counterplay helps players see what they could have done instead of feeling cheated; too much tactical counterplay makes a kit clunky. — [League of Legends: Quick Gameplay Thoughts, May 14](https://www.leagueoflegends.com/en-us/news/dev/quick-gameplay-thoughts-may-14/) **[SS, M]**
- Kinstler: players are averse to losing and self-harm; mechanics they dislike make them quit rather than tolerate; he suggests reframing so players think "avoid losing" rather than "I lose". — [Card Games: No Gain from Pain, Part 1](https://www.gamedeveloper.com/design/card-games-no-gain-from-pain-part-1) **[VP/BL, M]**

### Inferences
- **Perceived net ≈ G − λ·C** when the cost reads as a separate loss. Perceived net as a share of G at cost ratio r:

  | r = C/G | objective net | perceived (λ = 1.3) | perceived (λ = 2.0) |
  |---|---|---|---|
  | 0.25 | 0.75 G | 0.68 G | 0.50 G |
  | 0.33 | 0.67 G | 0.57 G | 0.33 G |
  | 0.50 | 0.50 G | 0.35 G | ≈ 0 |

  With G = 2F and r = 0.5 (the working assumption), objective net = F (on par with the free option) but perceived net ≈ 0 at λ = 2. A loss-averse player will see the costly option as clearly worse than the free one, so it will be under-picked even when it is correctly priced.
- **Pricing to perception instead:** perceived net = F requires C = (G − F)/λ; with G = 2F and λ = 2 → r ≈ 0.25. **Framing is therefore worth about 0.25 G** — the difference between r ≈ 0.5 (bot-correct) and r ≈ 0.25 (feels-correct). Recommendation: price to the objective value (r ≈ 0.5 when G ≈ 2F) and spend presentation effort to push λ toward 1, because (a) the endowment gap shrinks with experience (Coursey et al.) and skilled players discount avoidable costs (Runic Dome), so perception converges on objective value over time, and (b) pricing to perception makes the reward an auto-pick for experienced players.
- **Where λ is smallest (cost not coded as a loss):** costs on options the player does not own yet (future choices, unchosen sizes), costs stated as a condition of the gain ("works while…", "requires…"), costs the player can avoid by building, and costs bundled into the same card as a larger gain (Thaler's cancellation). **Where λ is largest:** removing something already owned (endowment ≈ 2–2.5×), irreversible losses with no answer (poison dread), and costs that can cost the run (Heartlink Demon).
- The ERIGONE "movement stats are never costs" principle fits Rosewater's Lesson 1 and Riot's clunkiness warning: costs should never touch the input / feel layer, which players experience every second.
- "Lose a card choice" resembles Odyssey's discard lesson: players like picking cards. Expect it to feel worse than its numeric value, unless it reads as a trade ("this reward replaces your next card pick").

### Gaps
- The link between Mark Rosewater and the WoW rest-XP example could not be verified; the verified source is Madigan quoting Chris Remo. Neither Twenty Years Part 1 nor the talk notes mention it.
- No Riot article specifically titled or structured around "feels-bad mechanics" was found; only the counterplay framework.
- No controlled study measuring λ for in-game rewards (as opposed to money gambles) was read; a DiGRA paper ([Playing to win or playing not to lose](https://dl.digra.org/index.php/dl/article/view/2439), n = 100, positive vs negative feedback framing) was found but its results were not accessible. A search snippet mentioned a study where players avoided losses of virtual gold, but the paper could not be identified.
- No game-specific study of regret after irreversible choices (e.g., permanent locks) was found.

---

## 3. Cost types and timing: temporary vs permanent, future-option locks vs current-state penalties, avoidable vs unavoidable

### Takeaway
The best-loved costly rewards in the genre have costs that are either **time-boxed** (Hades Chaos: a curse for a counted number of encounters, then a permanent blessing) or **build-avoidable** (Slay the Spire energy relics, RoR2 lunars: "build around the drawback"). Unavoidable, permanent, current-state costs are the ones players call punishing. Costs that close off future options are psychologically cheaper than taking away owned power, but their value varies strongly by build, which is exactly what makes them build-defining.

### Cited Findings
- Hades Chaos: each Chaos boon is a curse for a fixed number of encounters followed by a permanent blessing that turns on by itself. Durations are reported as about 2–4 rooms in Hades 1 and 2–5 encounters in Hades 2; an "encounter" counts reward rooms only. Guides recommend taking Chaos early, when there are easy encounters left to pay the curse; one player complains that a timed curse during a 3-encounter window is a tight deadline and that harmful curses landing on a boss make many boons not worth it. — [Prima Games: Hades Chaos](https://primagames.com/gaming/hades-chaos-realm-chaos-blessings); [GameSpot: Hades 2 Chaos Boons Guide](https://www.GameSpot.com/articles/hades-2-chaos-boons-guide/1100-6523316/); [RogueRanker: Hades 2 Chaos](https://rogueranker.com/chaos-hades-2/); [Switchblade Gaming: Chaos gates](https://www.switchbladegaming.com/hades-2/chaos-gates-guide/) **[SS/BL, M]** (values vary across sources and patches)
- Slay the Spire energy relics put the cost on a resource or information channel (Gold, Potions, intents) rather than on the core stat; experts say the Runic Dome cost becomes trivial with knowledge of boss patterns and reliable block. — [Slay the Spire Wiki: Runic Dome](https://slaythespire.wiki.gg/wiki/Runic_Dome); [dood.gg relic guide](https://dood.gg/en/slay-the-spire/guides/relic-guide) **[SS/BL, M]**
- Hearthstone Overload is an unavoidable, one-turn deferred cost whose real price is lost tempo on the next turn and depends on the opponent's board. — [outof.games](https://outof.games/realms/hearthstone/3um/is-overload-a-good-keyword/); [There Will Be Games](https://www.therewillbe.games/articles-electronic-games/5444-why-overload-is-the-worst-mechanic-in-hearthstone) **[SS/BL, L-M]**
- RoR2 lunar guides advise building around the drawback; guides note some drawbacks shrink with enough other items, and one (Glowing Meteorite) also harms the player and allies. — [SegmentNext](https://segmentnext.com/risk-of-rain-2/lunar-items); [RogueRanker](https://rogueranker.com/risk-of-rain-2-lunar-items/) **[SS/BL, L-M]**
- Rosewater: drawbacks must be navigable and willingly accepted; forced drawbacks are unpleasant; irreversible threats with no answer (poison) create dread; keeping a sliver of recovery (Omen shuffled back, not discarded) changes the emotional read. — [Design 103](https://magic.wizards.com/en/news/making-magic/design-103-2006-11-06); [Psychological Reactions](https://magic.wizards.com/en/news/making-magic/psychological-reactions) **[VP, H]**
- Riot: stronger effects should come with more counterplay. — [Quick Gameplay Thoughts, May 14](https://www.leagueoflegends.com/en-us/news/dev/quick-gameplay-thoughts-may-14/) **[SS, M]**

### Inferences
- **Cost-type ladder for ERIGONE (best to worst in feel, my proposal):**
  1. *Build-defining condition* (the gain works only with / scales with X, or the cost hits a resource the target build does not use). Players feel clever. Average r can be 0.5–0.8 because the target build pays little. Must have a visible way around it (Rosewater).
  2. *Future-option lock* (planter size fixed at 2×3, a family closed, an upgrade path removed). Not coded as an owned loss, so low λ, but creates build identity because value depends on plan. r ≈ 0.4–0.6 on average. Risk: zero cost for builds that never wanted the locked option. Measure per archetype (section 6).
  3. *Time-boxed cost* (Hades Chaos pattern: −X for N rounds, then permanent +Y). Feels like an investment. Price on run-integrated ΔM, not on the size of the temporary dip. In ERIGONE the strong stage starts at R22+, when quota pressure is high, so a temporary dip during a quota period is more dangerous than in Hades' early rooms: keep N short (1–3 rounds) and never let it span a boss/Sınama round.
  4. *Choice tax* ("lose a card choice"). See the arithmetic below; mild if it means fewer options per offer, severe if it means one fewer pick.
  5. *Unavoidable current-state penalty* (−% to an owned stat for the rest of the run). Largest λ (endowment + loss). Keep r ≤ 0.3, and prefer turning it into type 1 or 3.
  6. *Catastrophic or run-ending cost*: never.
- **Pricing "lose a card choice" (order-statistics arithmetic, not sourced practice):** if options are i.i.d. uniform in value, the expected best of n is n/(n+1): 3 options → 0.75, 2 → 0.667 (−11 % per offer); with normally distributed values the best-of-3 vs best-of-2 drop is ≈ 0.28σ. For a synergy hunter needing one specific card that appears with probability p = 0.10 per slot, the chance to see it per offer falls from 27.1 % (n = 3) to 19.0 % (n = 2), a 30 % relative drop. So the cost is roughly 3× larger for narrow builds than for generalists. "One fewer pick" instead costs 100 % of a pick's E[max ΔM]. Decide which of the two the reward means, and price it accordingly.
- **Pricing a planter lock:** C = expected ΔM of the best foregone planter path for the remaining rounds minus the 2×3 path. It is near 0 for builds already committed to 2×3 and large for builds planning a larger planter. If the bot shows the matching archetype paying ≈ 0, the reward is effectively free for it, so G must be modest or the lock must bite every build a little (e.g., also removes one planter upgrade offer).
- **Temporary vs permanent cost conversion (illustrative):** a −0.5 M dip for 2 rounds is a run-integrated cost of ≈ 1 M·round, while a permanent −0.1 M over the remaining ~25 rounds of a strong-stage pick is ≈ 2.5 M·round. Same headline, very different price; the bot should report both.

### Gaps
- No designer source states a rule for the ideal curse duration or for temporary vs permanent cost ratios; Hades durations come from guides, not Supergiant.
- No published measurement of how strongly locks vs stat penalties differ in perceived cost; the ladder above is inferred from loss-aversion and endowment research.

---

## 4. Exclusion design: pick-one-of-N, mutually exclusive groups, pacts

### Takeaway
Exclusion is a structural cost: it removes a future stacking option instead of taking power away, so it is cheap in feel and powerful for identity (Isaac's devil vs angel path). In pricing terms, mutually exclusive rewards should not be discounted for the exclusion (Schreiber: a choice is worth its best option); exclusion's job is to cap multiplicative stacking and to force a run identity. Soft exclusion (lowered chance) exists as a gentler variant.

### Cited Findings
- Isaac: taking a devil deal sharply reduces Angel Room chances for the rest of the run, so players must pass on devil deals to reliably see angel rooms. The exclusion is soft: a Sacrifice Room can still spawn an angel room, and devil items taken without paying health (e.g., via a Credit Card) do not block angel rooms. — [Isaac wiki: Devil Room](https://bindingofisaacrebirth.wiki.gg/wiki/Devil_Room); [Steam discussions](https://steamcommunity.com/app/250900/discussions/0/3082130597031475958) **[SS/BL, M]**
- Schreiber's choice rule: a choice between benefits must cost at least as much as the more expensive option, because players will take that one. — [Game Balance Concepts, Level 3](https://gamebalanceconcepts.wordpress.com/2010/07/21/level-3-transitive-mechanics-and-cost-curves/) **[VP, H]**
- Rosewater Lesson 18 (restrictions breed creativity) and Lesson 13 (players optimize the fun out, so the fun path must be the correct one). — [talk notes (hamatti)](https://notes.hamatti.org/sources/talks/'magic-the-gathering'-20-years,-20-lessons-learned-by-mark-rosewater) **[TS, M]**
- Prior note: the best/median gap grows as (m_max/m_med)^k with k free multiplicative layers. — `power_budget_theory.md` section 2 (inference there, arithmetic)

### Inferences
- **Use exclusion where two strong rewards multiply each other.** Every pair whose bot interaction term I_AB is large (prior note, section 4) is a candidate exclusive pair. Removing one free multiplicative stack lowers the P90 ceiling without touching P50.
- **Group design:** 2–3 exclusive "paths" among strong rewards (e.g., a "planter-lock" path vs a "card-tax" path), each internally coherent, so that the first strong pick tells the run what it is (Isaac devil/angel). Keep the groups small: an exclusion that blocks most of the remaining pool turns into a hidden tax.
- **Hard vs soft:** hard exclusion for pairs that break the quota curve together; soft (reduced appearance weight) for pairs that are merely strong together, as Isaac does. Soft exclusion is easier to accept because the door is not fully closed (compare Rosewater's Omen change).
- **Do not discount exclusive rewards for their exclusion.** By the choice rule, a player holding A is not paying for losing B; B was never owned. Exclusion is only a cost if B is clearly better later in the same run. If the bot shows "took A, later offered B, B would have been better" often, the pair is mis-tiered.
- **Every-offer-has-a-free-option** plus exclusion: when an offer shows a costly reward and its excluded partner together, the free third option protects players who want neither path. That satisfies Rosewater's "willingly accepted" test.

### Gaps
- No studio postmortem with numbers on how exclusive groups affect replayability or pick diversity was found.
- Hades boon slot exclusivity (one god per attack/special/cast/dash slot) and Monster Train pact shards were not verified in this pass, so they are not cited.

---

## 5. Readability: how to show costs, previews, confirmation, avoiding hidden costs

### Takeaway
Players forgive costs they saw coming and could plan around; they resent costs they discover afterwards. Rules from the sources: put the cost on the same card as the gain, in the same unit, with an exact preview of what will be locked and a counter for timed costs; make wording unambiguous; reserve confirmation steps for truly irreversible choices, because routine confirmations get clicked away.

### Cited Findings
- Kinstler: wording must be unambiguous; a misread card is the designer's failure to communicate. — [Card Games: No Gain from Pain, Part 1](https://www.gamedeveloper.com/design/card-games-no-gain-from-pain-part-1) **[VP/BL, M]**
- Rosewater: players trust designers to lead them safely, and breaking that trust, even unintentionally, upsets them; players must be able to see ways around a drawback. — [Design 103](https://magic.wizards.com/en/news/making-magic/design-103-2006-11-06) **[VP, H]**
- Sid Meier: the same odds shown as bigger numbers (20:10 vs 2:1) changed how players felt about losing; presentation of numbers is part of the design. — [Game Informer](https://gameinformer.com/b/news/archive/2010/03/12/sid-meier-gamers-arent-logical) **[VP/TS, M-H]**
- Riot: counterplay should let players see what they could have done differently instead of feeling cheated. — [Quick Gameplay Thoughts, May 14](https://www.leagueoflegends.com/en-us/news/dev/quick-gameplay-thoughts-may-14/) **[SS, M]**
- Hades Chaos shows the curse with an explicit encounter count and switches to the blessing automatically. — [GameSpot: Hades 2 Chaos Boons Guide](https://www.GameSpot.com/articles/hades-2-chaos-boons-guide/1100-6523316/); [RogueRanker](https://rogueranker.com/chaos-hades-2/) **[SS/BL, M]**
- NN/g: use confirmation dialogs for serious consequences, especially irreversible ones, not for routine actions, or people stop reading them; undo is presented as better still. A Blender HIG notes frequent dialogs get clicked away by habit and should not be the only protection against data loss. — [NN/g: Confirmation dialogs](https://www.nngroup.com/articles/confirmation-dialog/); [Blender HIG: Dialogs](https://developer.blender.org/docs/features/interface/human_interface_guidelines/dialogs/) **[SS, M]**
- Thaler's hedonic framing: integrating a small loss into a larger gain softens it. — [Kamleitner & Hölzl 2009](https://social-econ-psych.univie.ac.at/fileadmin/user_upload/p_wp_psy/files/Downloads_EK/Kamleitner_Hoelzl_2009_Cost_Benefit_Associations_and_Financial_Behavior_APIR.pdf) **[AC, SS, M]**

### Inferences (presentation rules for ERIGONE)
1. **One card, gain first, cost as a condition line directly under it.** Same unit as the gain ("×1.6 skor/sn" then "Saksı boyutu 2×3'te sabitlenir"), never a separate pop-up after picking (Thaler integration; no hidden costs).
2. **Phrase as a condition, not a punishment**, where honest: "requires / works while / replaces your next card pick" rather than "you lose" (WoW reframing, Kinstler). Never disguise the size: the condition line must still state the exact amount.
3. **Exact preview of what is locked.** Hovering the costly option highlights the affected things in place: the planter shown at 2×3 with the blocked sizes greyed; the next level-up shown as 2 slots instead of 3; excluded partner rewards named ("closes: X"). Riot's "see what you could have done" applies before the pick too.
4. **Timed costs get a counter** on the HUD ("2 tur kaldı"), and the switch to the permanent gain gets a small positive beat (Hades Chaos).
5. **Colour by role, not alarm.** A consistent "condition / cost" colour role for cost lines (fits the project's colour-roles rule in `Docs/UI-Dili.md` §2); reserve the strongest warning colour for permanent or irreversible costs only, so it keeps its meaning.
6. **Confirmation only for permanent locks or exclusions.** Mouse-only fits a press-and-hold or a second click on the same card, not a modal dialog on every costly pick. Undo is allowed until the reward screen closes, as long as the offer is not re-rolled (prevents scumming).
7. **Afterwards, show what the cost did.** Run-end summary lists each costly reward with gain and cost actually realised (in % or ×), so players learn the true value and λ shrinks with experience (Coursey et al.).
8. **Do not put a big raw cost number next to a small % gain** (Meier's 20:10 effect): express both in the same scale.

### Gaps
- No primary design document from Supergiant or Mega Crit on how cost text is laid out was found; the Hades description comes from guides.
- No study comparing cost-line colours or wording in games was found; rules 1–8 are inferred.

---

## 6. Measurement: telling a "trap" from an "auto-pick"

### Takeaway
Studios read costly items through pick rate together with outcome lift: win rate (or margin) when picked versus when offered and not picked. Human pick data is biased by perception and by deck/run quality, so it measures *perceived* value; a bot with common random numbers measures *objective* value. The gap between the two is a direct measure of how much a cost's framing is hurting it.

### Cited Findings
- Mega Crit tracked pick rate, presence in winning decks and what a card was picked over (prior note, section 4/6). — [Game Developer: How Slay the Spire's devs use data](https://www.gamedeveloper.com/design/how-i-slay-the-spire-i-s-devs-use-data-to-balance-their-roguelike-deck-builder) **[VP, H]** (already in prior note)
- MTG Limited practice (17lands): compare how early a card is picked (ALSA / ATA) with games-in-hand win rate (GIH WR). Channelfireball plotted pick order against observed win rate and scored cards by "wins over replacement", (observed WR − predicted WR) × games played, to flag over- and underrated cards. — [Channelfireball: over/underrated commons, Dominaria United](https://strategy.channelfireball.com/home/top-10-over-and-underrated-mtg-commons-in-dominaria-united-limited) **[SS/BL, M]**
- Selection bias and drift: a Kaldheim rare with a low GIH WR rose to 57.3 % when filtered to top players, suggesting its weak numbers came from the decks it landed in; an under-picked common (Seed of Hope) saw its pick rate rise and its win rate fall to 56 % after content creators promoted it. A Baldur's Gate Alchemy card was picked relatively early despite a 45 % GIH WR (a trap). — [Threadreader thread](https://threadreaderapp.com/thread/1655730154814029824.html); [MTG Arena Zone](https://mtgazone.com/alchemy-horizons-baldurs-gate-limited-archetypes-overview/) **[SS/BL, L-M]**
- Small-sample illusion: a Slay the Spire 2 stats page listed Ectoplasm at a 0.4 % pick rate with a 100 % win rate. — [MetaBot StS2 relic pick rate](https://metabot.gg/vi_VN/slay-the-spire-2/relics/pick-rate) **[SS/BL, L]**
- Rosewater's life-gain case: emotionally attractive, strategically weak, over-picked by inexperienced players, raising their loss rate; mill is the reverse (emotionally severe, strategically mild). — [Psychological Reactions](https://magic.wizards.com/en/news/making-magic/psychological-reactions) **[VP, H]**

### Inferences (proposed measurement protocol)
- **Per costly reward, per stage, per archetype:**
  1. *Gross gain G:* same seed, reward taken with its cost disabled vs reward not taken (common random numbers). Measure ΔM over the remaining rounds and at +3 / +5 rounds.
  2. *Cost C:* same seed, reward with cost vs with cost disabled. Report r = C/G per archetype.
  3. *Net vs free option:* same seed, costly reward vs the free option in the same offer. This is the decision-relevant number.
- **Health criteria (proposals):** average net within 0.9–1.3 F; matching-archetype net ≥ 1.5 F; at least one archetype with net < F (otherwise the cost is fake); no archetype where C > G (otherwise it is a trap for that archetype unless clearly signposted).
- **Pick-rate × lift quadrants (human or playtest data):**

  | | positive lift | negative or zero lift |
  |---|---|---|
  | **high pick rate** | auto-pick → raise C, add exclusion, or cap G | trap (life-gain type: feels good, is weak) → raise G or rewrite |
  | **low pick rate** | underrated (loss-aversion signature) → fix framing and preview first, numbers last | dead (mill type) → redesign the cost type |

  "Lift" = win rate (or round reached, or margin) when picked minus when offered but not picked (Mega Crit "picked over", Channelfireball OWR − PWR).
- **Perception gap metric:** bot pick rate (greedy on true ΔM) minus human pick rate for the same offers. A large positive gap on a costly reward means players under-value it: a presentation problem, not a balance problem. Re-test after reframing before touching numbers.
- **Minimum samples:** do not judge a costly reward on fewer than a few dozen offers per stage; prefer bot counterfactuals for rare strong-stage offers (Riot's tier-widening and the StS2 0.4 %/100 % example show why).
- Track **regret signals** in playtests: rewards often taken and then followed by a run end within 1–2 periods, or players commenting they would not take it again. These matter because one bad experience outweighs many good ones (Rosewater).

### Gaps
- No public Mega Crit, Supergiant or Edmund McMillen numbers for drawback items specifically (pick or win lift) were found.
- No published numeric threshold for "trap" or "auto-pick" in roguelikes; the criteria above are proposals.

---

## 7. Key questions: is "half the gain" supported, which costs feel clever vs punishing, and which presentation rules reduce "feels bad"?

### Takeaway
(1) "Cost removes about half the gain" is not a published rule, but it equals CCG on-curve pricing when the strong reward's gross gain is about 2× a same-stage free reward. CCGs price drawbacks at ≈ 80–100 % of the *extra* power they buy. Loss aversion (λ ≈ 2) means a half-cost shown as a loss feels like a break-even deal, so the half rule is safe only for conditions, locks and avoidable costs, not for unavoidable stat penalties (keep those ≤ ~0.3). (2) Players feel clever with costs they can build around, time-boxed costs and future-option locks; they feel punished by unavoidable, permanent losses of owned power, irreversible costs with no answer, and anything that can lose the run. (3) Show the cost on the same card in the same unit, frame it as a condition, preview exactly what is locked, count down timed costs, confirm only permanent locks, and show realised gain and cost afterwards.

### Cited Findings
- Drawbacks are costs priced equal to benefits on the curve. — [Schreiber, Level 3](https://gamebalanceconcepts.wordpress.com/2010/07/21/level-3-transitive-mechanics-and-cost-curves/) **[VP, H]**
- Overload priced at about 1–1.25 mana per point by a community estimate; Flamewreathed Faceless as the stats-for-overload example. — [outof.games](https://outof.games/realms/hearthstone/3um/is-overload-a-good-keyword/); [Blizzard forum](https://us.forums.blizzard.com/en/hearthstone/t/shaman-legendary-inzah/104409/1) **[SS/BL, L-M]**
- λ ≈ 1.8–2.1 (broad meta-analysis), 1.31 (risky gambles), 2.25 (classic); WTA/WTP ≈ 2–2.5 in mug markets. — [Brown et al. 2024](https://www.aeaweb.org/doi/10.1257/jel.20221698); [Walasek et al.](https://wrap.warwick.ac.uk/185745); [Kahneman, Knetsch & Thaler 1990](https://web.mit.edu/curhan/www/docs/Articles/15341_Readings/Behavioral_Decision_Theory/Kahneman_et_al_1990_Experimental_tests.pdf) **[AC, SS, M-H]**
- Navigable and willingly accepted drawbacks are fun; forced ones are not; cheapness does not fix an unwanted drawback. — [Rosewater, Design 103](https://magic.wizards.com/en/news/making-magic/design-103-2006-11-06) **[VP, H]**
- Same outcome, opposite feel under a bonus frame (WoW rest XP). — [Psychology of Games](https://www.psychologyofgames.com/2010/03/framing-and-world-of-warcrafts-rest-system/) **[VP/BL, M-H]**

### Inferences: proposed rule set for ERIGONE strong-stage costly rewards
1. **Size the gross gain first:** G ≈ 2–2.5 × F (F = typical free reward of the same stage, in M). Keep G inside the prior note's P90 break budget for R22+.
2. **Size the average cost against F, not G:** C_avg ≈ G − (1.0–1.2)·F. With G = 2F that gives r ≈ 0.4–0.5 — the half rule holds. With G = 2.5F it gives r ≈ 0.52–0.6.
3. **Cap by cost type:** unavoidable current-state stat penalties r ≤ 0.3; locks / conditions / avoidable costs r ≈ 0.4–0.6 average; timed costs priced on run-integrated ΔM, duration 1–3 rounds, never across a Sınama round; run-ending costs never.
4. **Require spread:** matching archetype net ≥ 1.5 F, at least one archetype net < F. If every archetype pays ≈ 0, the cost is fake; if every archetype pays more than G, it is a trap.
5. **"Lose a card choice":** decide between "fewer options per offer" (≈ −11 % of each later pick's expected best for generalists, ≈ −30 % relative hit chance for synergy hunters) and "one fewer pick" (−100 % of a pick). The first is a mild generalist-friendly cost; the second is a large flat tax.
6. **Exclusive groups:** use them for strong pairs that multiply each other; do not discount exclusive rewards; prefer soft exclusion unless the pair breaks the quota curve.
7. **Presentation (section 5):** one card, gain first, cost as a condition line in the same unit; exact lock preview on hover; countdown for timed costs; confirmation only for permanent locks; run-end realised gain/cost summary.
8. **Validate in two passes:** bot counterfactuals for objective net (r per archetype), then playtest pick rate vs bot pick rate. If humans under-pick a reward the bot likes, fix framing before numbers.

### Gaps
- The ratio G ≈ 2–2.5 F for strong costly rewards is my proposal; no roguelike source publishes it.
- Whether λ ≈ 2 applies to bundled in-game reward costs (as opposed to monetary gambles) is unmeasured; the table in section 2 is an upper-bound estimate for costs shown as separate losses.
