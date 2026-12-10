# Costs and drawbacks on power rewards in score-target / quota roguelikes (Balatro, CloverPit, Luck be a Landlord, Ballionaire, others)

Research date: 2026-12-05. Scope: only rewards that **give power and take something back** (drawbacks, self-destruction, cursed or "evil" options, deals, imposed stickers) and how players react to them. Demand curves, success-bar data and break thresholds are in `research_notes/Kotalı roguelike kırılma eşiği/card_slot_quota_games.md` and are not repeated here. A few facts are cited from that file and tagged **[P]**.

**Confidence tags on every claim:**
- **[V]**: verified by fetching a primary page (developer blog, patch notes, official store page).
- **[F]**: fan wiki or fan guide, fetched (balatrowiki.org, cloverpit.wiki.gg, ballionaire.wiki.gg, guide sites).
- **[S]**: search-result snippet only. The page was not opened or was blocked.
- **[C]**: community anecdote (Steam discussion thread, fetched).
- **[K]**: my own calculation from cited numbers.
- **[P]**: taken from the earlier notes file.

**Fetch notes:**
- Reddit is not reachable by the search tool (400 error). All "community" evidence is from Steam discussions and guide sites, not r/balatro.
- The LBAL wikis (Fandom: 402; wiki.gg: 401 in earlier research), Gamezebo (403) and Twinfinite (403) refused fetches. LBAL item texts below come from a fan strategy guide that paraphrases them.
- I found no data on costs or drawbacks for **Nubby's Number Factory, Slots & Daggers or Dungeon Clawler**. Targeted searches returned only store pages and unrelated games. See Gaps.

## Q1. What cost types does each game use? (classified)

### Takeaway
All seven cost classes appear, but each game leans on two or three:
- **Balatro** uses mostly **self-destruction/timers** (food jokers), **destroying other owned items** (Madness, Ceremonial Dagger, Ankh, Hex), **permanent stat penalties** (−hand size, −1 hand), **resource wipes** (Wraith) and, on high stakes only, **imposed per-item taxes** (Eternal, Perishable, Rental stickers).
- **CloverPit** uses mostly **risk/chance costs** (raising the 666 chance), **target increases** (permanent +% debt), **currency wipes** ("set your Tickets to 0"), **content locks** (Sacred Mode lockout, symbols halved or zeroed) and **decay/self-discard timers**.
- **Luck be a Landlord** uses **choice/slot reduction** (Hex of Emptiness, Shattered Mirror, Lucky Capsule), **self-destruction**, **per-turn coin drains** (Magpie) and **removal as a paid resource** (Removal Tokens).
- **Ballionaire** imposes costs as difficulty (tribulations). I found **no player-chosen drawback items** on its wiki.

### Cited Findings

**Balatro**

| Item | Gain | Cost | Cost class | Source |
|---|---|---|---|---|
| Gros Michel (Common, $5) | +15 Mult | "1 in 6 chance this card is destroyed at end of round" | Self-destruction (chance) | [F] [Gros Michel](https://balatrowiki.org/w/Gros_Michel) |
| Cavendish (Common) | ×3 Mult | 1 in 1000 destroy chance; appears only after Gros Michel goes extinct naturally | Self-destruction (chance); locked until a cost is paid | [F] same page |
| Ice Cream (Common, $5) | +100 Chips | −5 Chips per hand played; "Melted!" at 0 | Timer/decay | [F] [Ice Cream](https://balatrowiki.org/w/Ice_Cream) |
| Popcorn / Turtle Bean / Seltzer / Ramen | +20 Mult / +5 hand size / retrigger all played cards / ×2 Mult | −4 Mult per round / −1 hand size per round / lasts 10 hands / −×0.01 per card discarded | Timer/decay | [F] same page ("Food Jokers") |
| Madness (Uncommon, $7) | +×0.5 Mult when a Small or Big Blind is selected | "destroy a random Joker" each time | Destroys other owned items | [F] [Madness](https://balatrowiki.org/w/Madness) |
| Ceremonial Dagger (Uncommon, $6) | Permanently adds double the destroyed Joker's sell value as Mult | "destroy Joker to the right" when a Blind is selected | Destroys other owned items | [F] [Ceremonial Dagger](https://balatrowiki.org/w/Ceremonial_Dagger) |
| Ankh (Spectral) | "Create a copy of a random Joker" (keeps scaling, edition and stickers; removes Negative) | "destroy all other Jokers"; unusable with full slots ("No Space!") | Destroys other owned items | [F] [Ankh](https://balatrowiki.org/w/Ankh), [Spectral Cards](https://balatrowiki.org/w/Spectral_Cards) |
| Hex (Spectral) | Polychrome (×1.5) on a random Joker | "destroy all other Jokers" | Destroys other owned items | [F] [Spectral Cards](https://balatrowiki.org/w/Spectral_Cards) |
| Wraith (Spectral) | "Creates a random Rare Joker" | "sets money to $0" | Resource wipe | [F] same |
| Ectoplasm (Spectral) | Negative edition on a random Joker (+1 Joker slot) | −X hand size, where X = 1 + previous uses this run (1, then 2, then 3…) | Permanent stat penalty, escalating | [F] [Ectoplasm](https://balatrowiki.org/w/Ectoplasm) |
| Ouija (Spectral) | All cards in hand become one random rank | −1 hand size | Permanent stat penalty | [F] [Spectral Cards](https://balatrowiki.org/w/Spectral_Cards) |
| Familiar / Grim / Incantation (Spectral) | Add 3 / 2 / 4 Enhanced cards | Destroy 1 random card in hand | Destroys owned content (net positive count) | [F] same |
| Immolate (Spectral) | +$20 | Destroys 5 random cards in hand | Destroys owned content | [F] same |
| Hieroglyph / Petroglyph (Vouchers, $10) | "−1 Ante" (repeat an ante: more shops and time to scale) | "−1 hand each round" / "−1 discard each round" | Permanent action penalty traded for a lower target | [F] [Vouchers](https://balatrowiki.org/w/Vouchers) |
| Clearance Sale / Liquidation (Vouchers) | Shop discounts | Lower Joker sell values (hurts Ceremonial Dagger) | Hidden resource tax | [F] [Vouchers](https://balatrowiki.org/w/Vouchers), [Ceremonial Dagger](https://balatrowiki.org/w/Ceremonial_Dagger) |
| Eternal sticker (Black Stake+) | none (imposed) | "Can't be sold or destroyed" | Locking content (lost flexibility) | [F] [Stickers](https://balatrowiki.org/w/Stickers) |
| Perishable sticker (Orange Stake+) | none (imposed) | "Debuffed after 5 rounds" | Timer | [F] same |
| Rental sticker (Gold Stake) | Buy price set to $1 | "Lose $3 at end of round" | Recurring resource tax | [F] same |
| Glass card | ×2 Mult | 1 in 4 chance to destroy the card | Risk/chance | [P] |

- Of the 18 Spectral cards, **9 carry a cost**: Familiar, Grim, Incantation, Wraith, Ouija, Ectoplasm, Immolate, Ankh and Hex. The other 9 have none [K from [F] [Spectral Cards](https://balatrowiki.org/w/Spectral_Cards)].
- Of the 32 vouchers, **2 have an explicit cost** (Hieroglyph and Petroglyph) [K from [F] [Vouchers](https://balatrowiki.org/w/Vouchers)].
- Boss Blinds act as per-blind counters, for example debuffing face cards. The Needle reduces you to 1 hand [C] ([Steam thread](https://steamcommunity.com/app/2379780/discussions/0/604149771486109542)). They are imposed, not chosen, and are covered in [P] Q4.

**CloverPit**

| Item | Gain | Cost | Cost class | Source |
|---|---|---|---|---|
| Evil Deal (Rare charm, **50 Tickets**) | Doubles Symbols Multiplier, Patterns Multiplier, Interest and end-of-round/deadline Tickets; +2 free Restocks per Deadline | "Double the chance of seeing a 666" | Risk/chance | [F] [Evil Deal](https://cloverpit.wiki.gg/wiki/Evil_Deal), [Lucky Charms](https://cloverpit.wiki.gg/wiki/Lucky_Charms) |
| Necronomicon (3 T) / Book of Shadows (2 T) / Cross (4 T) | Patterns Multiplier +2 / other effects | "+3%" / "+1.5%" / "+3% while down" chance of 666 | Risk/chance | [F] [Lucky Charms](https://cloverpit.wiki.gg/wiki/Lucky_Charms); Necronomicon +2 from [P] |
| Red phone calls, money swaps ("Give me back my money!", "I like cryptic values!", "I don't care about the price!") | Double Coins / double Tickets / 2 store charms free | Tickets set to 0 / Coins set to 0 / Tickets set to 0 | Resource wipe (currency exchange) | [F] [Phone](https://cloverpit.wiki.gg/wiki/Phone) |
| Red phone calls, symbol nerfs ("Wait, what day is it?", "I've already bet it all!", "There's nothing to eat but mould.") | Calls are "more powerful" than Normal ones | Base chance of Clovers+Bells, Diamonds+Treasures+Sevens, or Lemons+Cherries **permanently halved**; some also add Devious to a charm | Permanent stat penalty / content lock | [F] same |
| Any Red call | — | "permanently locks you out of Sacred Mode for the run" | Locking content (mutual exclusion of two run paths) | [F] same |
| Devious trait (on a charm) | Charm costs −1 Ticket | "+0.6% chance of seeing a 666" | Risk/chance | [F] [Traits](https://cloverpit.wiki.gg/wiki/Traits) |
| Megaphone (7 T), Nuclear Button (4 T), Hourglass (3 T) | Their own effects | "−1 to Charms' space" | Slot reduction | [F] [Lucky Charms](https://cloverpit.wiki.gg/wiki/Lucky_Charms) |
| Skull (1 T), Corpse pieces (0 T) | Skull spawns a free charm per Corpse piece each Deadline | "+5% Debt"; "Cannot discard" | Target increase; locked slot | [F] same |
| Limbo (DLC, 0 T) | "+10% to your Interest until the end of the deadline" | "Debt rises a random amount between 100% and 500% permanently" | Target increase (random size) | [F] same |
| Exotic Matter (surgery charm) | Red Button charms recharge fully before each spin | "double the Debt permanently" per Red Button trigger | Target increase, escalating | [F] same |
| Fraud (DLC, 0 T) | Restocking cheaper | "Cost of charms in the store is doubled" | Resource tax | [F] same |
| Expired Meds (1 T) / Depression (1 T) | Their own effects | Most valuable symbol kept at 0% / spontaneous Luck flattened to 0 | Locking content / stat penalty | [F] same |
| Grandma's Purse (2 T), Personal Trainer, Electrician, Fortune Teller | +15% interest / chance-based modifiers | Decays 3% (or 5%, 1%) per round; discarded at 0 | Timer/decay | [F] same |
| Red Pepper, Green Pepper, Fruit Basket, Ancient Coin, Golden Horseshoe, Weird Clock, Holy Bible | Various | Discard after 12 / 9 activations, after 10 rounds, by chance, or after overuse; Holy Bible blocks a 666 then has a 50% chance to discard | Self-destruction | [F] same |
| Abyssu / Vorago / Barathrum | — | Ban a "doesn't take space" charm / a discarded charm / a chosen phone ability, one at a time | Locking content, used by the player as pool-thinning | [F] same |
| 666 itself (not chosen) | — | From D3: 1.5% per pull. D3–6 lose the round's earnings; D7+ lose all money held; +5% debt per Cadaver Piece | Imposed risk + target increase | [P] |

**Luck be a Landlord** (effects are the guide author's paraphrases, not in-game text) — [F] [Gamepretty symbol & item guide](https://gamepretty.com/luck-be-a-landlord-symbol-item-guide/)

| Item / symbol | Gain | Cost | Cost class |
|---|---|---|---|
| Hex of Emptiness (Uncommon symbol) | Gives 3 coins | You miss "one third of your picks" | Choice reduction (chance) |
| Hex of Thievery (Uncommon) | Pays "just under 3" on average | Can roll −3; "can randomly end a run if it comes up −3 three times in a row" | Risk/chance |
| Hex of Tedium (Uncommon) | Enables Crab/Cultist builds | Makes Uncommon/Rare/Very Rare symbols rarer; a patch set this to "1.3x less likely" [S] ([search: LBAL patch notes via SteamDB](https://steamdb.info/patchnotes/6482566)) | Locking content (rarity tax) |
| Hex of Destruction (Uncommon) | Removes bad symbols | "can also backfire as the run goes longer" | Destroys owned content |
| Shattered Mirror (Uncommon item) | ~2.3 coins per spin | You "give up a symbol pick" | Choice reduction |
| Lucky Capsule (Uncommon) | Guaranteed rare symbol pick | "you are skipping a turn to do it" | Choice reduction traded for quality |
| Hustling Capsule (Uncommon) | Helps "a lot over time" | "will hinder you in the short term" | Delayed payoff |
| Magpie (Common) | ~1.2 coins/turn on average | "−1 per turn" between payouts | Recurring resource tax |
| Coin on a String (Common item) | A few coins | Randomly destroys itself | Self-destruction |
| Spirit (Rare), Void Stone (Uncommon) | 4 coins / pays per empty space or 8 coins on self-destruct | Self-destructs | Self-destruction as the payout |
| Removal Capsule, Jellyfish; several essences (Symbol Bombs, Cardboard Box, Sunglasses) | Give Removal Tokens | Must be removed or destroyed to pay out | Self-destruction as a currency source [S] ([search: Twinfinite guide](https://twinfinite.net/guides/how-remove-symbols-luck-be-a-landlord/)) |

- Removal Tokens delete a chosen symbol and leave an Empty. Every other cycle an email offers 2 Reroll, 2 Essence and 2 Removal Tokens, and **this gift is halved on Floor 4 and above** [S] (same Twinfinite snippet). The ladder taxes the "thinning" tool.

**Ballionaire**
- Boons: the wiki lists no explicitly drawback or cursed boons. The only limits are usage caps, such as Eject Button "Limited to as many balls as you have rerolls" [F] ([Boons](https://ballionaire.wiki.gg/wiki/Boons)).
- Tribulations are the cost layer and are imposed. Examples [F] ([Tribulations](https://ballionaire.wiki.gg/wiki/Tribulations)):
  - Abatement: ×0.5 mult next to Movers.
  - Abeyance: cooldowns +50/100/200%.
  - Attrition: each reroll removes 1 stack.
  - Avarice: feed 10/25/50 balls or lose all money.
  - Befuddlement: 25/50/75% chance a teleporter misroutes.
- 21 tribulations are listed; 14 have no effect text.

### Inferences
- In these games a **chosen** cost almost always falls on a **different axis** than the gain:
  - Ectoplasm: slots for hand size.
  - Hieroglyph: target for actions.
  - Evil Deal: payout for 666 risk.
  - Wraith: rarity for money.
  - Shattered Mirror: coins for picks.

  Same-axis costs (e.g. "+X Mult now, −Y Mult later") appear only as **timers** on cheap Common items (food jokers).
- "Destroy your other items" is Balatro's signature cost. Nearly every such card has a **player-side mitigation built into the system**: sell first, Eternal protection, reordering, or a boss-blind exception. That is the main difference from imposed costs.
- CloverPit is the closest analogue to "locking content" and "mutually exclusive rewards":
  - A Red call permanently closes Sacred Mode.
  - Three red calls permanently halve the chances of named symbol families.
  - Ban charms (Barathrum etc.) let the player choose what is locked, and are used as a benefit.

### Gaps
- Exact in-game LBAL texts and rarities (wikis blocked). The essence system's costs were not verified.
- No drawback items found for Nubby's Number Factory, Slots & Daggers or Dungeon Clawler. This may be an absence of data rather than of mechanics.
- Of Ballionaire's tribulations, 14 of 21 have no effect text on the wiki.

## Q2. Typical magnitudes: how big is the cost relative to the gain?

### Takeaway
The successful games do not use one ratio. Instead:
- **Cheap Common timers** pay a large early bonus for a short life (about 5–6 rounds).
- **"Destroy others" spectrals** trade 2–4 items for one ×1.5 layer or one copy.
- **Escalating stat costs** get worse with each use (Ectoplasm's triangular penalty).
- **Risk deals** trade about **×4 payout for ×2 risk** (Evil Deal), behind a steep price (50 Tickets vs 1–7) and an unlock prerequisite.
- **Choice-reduction costs** (LBAL) are judged "a heavy price" unless the gain is a quality upgrade.
- **Debt/target costs** in CloverPit range from +5% (cheap, many stacks) to +100–500% (only for broken builds).

### Cited Findings and calculations
**Balatro timers**
- **Gros Michel:** destroy chance per round p = 1/6, so expected use is **6 rounds ≈ 2 antes** [K from [F] [Gros Michel](https://balatrowiki.org/w/Gros_Michel)]. Patch 1.0.1 changed it "1 in 6 … instead of 1 in 4", lengthening expected life from 4 to 6 rounds (+50%) [V] ([Shacknews 1.0.1c notes](https://shacknews.com/article/139415/balatro-update-101c-patch-notes)) / [K].
- **Ice Cream:** 100 + 95 + … + 5 = **1,050 chip-hands over 20 hands**, average 52.5 Chips per hand [K from [F] [Ice Cream](https://balatrowiki.org/w/Ice_Cream)]. The wiki says its value "drops sharply after Ante 2 or 3", and that selling at +5 beats melting ($0) [F].
- **Popcorn:** 20+16+12+8+4 = **60 Mult-rounds over 5 rounds**. **Turtle Bean:** +5…+1 = **15 extra card-rounds over 5 rounds** [K from [F] Ice Cream page].
- **Perishable:** debuffed after **5 rounds ≈ 1⅔ antes** [K from [F] [Stickers](https://balatrowiki.org/w/Stickers)].

**Balatro "destroy others"**
- **Madness:** +×0.5 per Small/Big Blind = **+×1.0 per ante for up to 2 destroyed Jokers per ante**. Bought at ante 1 it can reach ×9 by the end of ante 8 if it triggers 16 times [K from [F] [Madness](https://balatrowiki.org/w/Madness)].
- **Ceremonial Dagger:** gain = 2 × sell value. For example, destroying Gros Michel (sell $2) gives +4 Mult, and destroying Madness (sell $3) gives +6 Mult [K from [F] pages above].
- **Hex:** one ×1.5 (Polychrome) for all other Jokers. **Ankh:** one copy for all other Jokers. With a full row of 5 Jokers (5 slots is commonly cited, not verified here), Hex costs 4 Jokers for ×1.5, and Ankh turns 5 Jokers into 2 [K].

**Balatro resource and stat costs**
- **Wraith:** a Rare Joker (shop price $7–10; Rare is 5% of shop Jokers [P]) for all your money. It is roughly break-even at ≤$7–10 held and expensive above that. It also buys *access* to a 5%-rarity item [K].
- **Ectoplasm:** use n costs n hand size, for a cumulative 1, 3, 6, 10 after 1–4 uses. **The third extra slot costs 3 hand size by itself.** "Using Ectoplasm 3 times … decreases hand size by a total of 6" [F] ([Ectoplasm](https://balatrowiki.org/w/Ectoplasm)) / [K]. Against the commonly cited base hand size of 8 (not verified here), that is −75% after three uses [K].
- **Hieroglyph:** −1 Ante is "about 12.5%" more game [P]. The cost is −1 hand every round (−25% if base hands are 4; base not verified here) [K].

**Balatro imposed taxes**
- **Rental:** $1 up front, then $3 per round [F] ([Stickers](https://balatrowiki.org/w/Stickers)); [V] ([Shacknews](https://shacknews.com/article/139415/balatro-update-101c-patch-notes)). Against a normal Rare price of $7–10 [P], a Rental Rare is cheaper only for the first ~2–3 rounds. Kept for 20 rounds it costs ~$61 [K]. One player "never had one that cost me less than $4 if I kept it for a full blind" [C] ([Steam thread, 22 Jun 2024](https://steamcommunity.com/app/2379780/discussions/0/4345491945914345779)).
- **Gold Stake share:** with each sticker rolled at 30%, the wiki's example gives only a **28% chance a Joker has no in-run sticker** [F] ([Stickers](https://balatrowiki.org/w/Stickers)).

**CloverPit**
- **Evil Deal:**
  - Payout is Symbol Value × Symbols Multiplier × Pattern Value × Patterns Multiplier [P]. Doubling two factors is **×4 per pattern**, plus ×2 interest and ×2 Tickets, for **×2 666 chance** (base 1.5% → 3%; cap 30% [P]) [K from [F] [Evil Deal](https://cloverpit.wiki.gg/wiki/Evil_Deal)].
  - Price is 50 Tickets vs 1–7 for most charms [P], i.e. **7–50× a normal charm** [K].
  - Unlock requires having already raised the 666 chance to ≥7% [F].
- **Debt costs:**
  - Skull / Corpse pieces: +5% debt each for 0–1 Ticket [F].
  - Limbo: +10% interest *for one deadline* (base interest is 7% [P], so roughly 2.4× interest) for **+100–500% debt permanently** [K from [F] [Lucky Charms](https://cloverpit.wiki.gg/wiki/Lucky_Charms)].
  - Exotic Matter: **×2 debt per Red Button trigger** [F].
- **Red-call currency swaps:** "Double your Coins. Set your Tickets to 0" and the reverse [F] ([Phone](https://cloverpit.wiki.gg/wiki/Phone)). The ratio depends entirely on what you hold, so it is a timing puzzle, not a fixed ratio [K].
- **Red-call symbol halving:** "There's nothing to eat but mould" halves Lemons and Cherries, the lowest-value symbols (base value 2 [P]). That is arguably a *buff disguised as a cost*. "I've already bet it all!" halves Diamonds, Treasures and Sevens, the high-value ones, which is a real cost [K from [F] + [P]].
- **Devious:** −1 Ticket of price for +0.6% 666 chance [F] ([Traits](https://cloverpit.wiki.gg/wiki/Traits)).
- **Space taxes:** −1 of a hard 33-charm cap [P] per Megaphone, Nuclear Button or Hourglass [F].
- **Grandma's Purse:** 15+12+9+6+3 = 45 interest-%-rounds over 5 rounds [K from [F]].

**Luck be a Landlord**
- **Shattered Mirror:** ~2.3 coins per spin for losing a symbol pick, "usually best avoided" [F] ([Gamepretty guide](https://gamepretty.com/luck-be-a-landlord-symbol-item-guide/)). The required coins per spin rise from 5 to 77.7 over the run [P]. So 2.3 coins is ~46% of the early per-spin need but ~3% of the late need, while the lost picks compound [K].
- **Hex of Emptiness:** 3 coins for losing ~1/3 of picks [F].
- **Magpie:** −1 per turn for a ~1.2 average net [F].

### Inferences
- **Heavy costs are paired with gates.**
  - Evil Deal: price ×7–50, plus an unlock prerequisite.
  - Ectoplasm and Ankh/Hex: rarity (Spectral access).
  - Petroglyph: unlocked by reaching ante 12 [F].
  - Light costs ride on Commons: Gros Michel, Ice Cream, Magpie.
- **Typical gain/cost shape for a "strong" costly reward** [K]: the gain is a new **multiplicative layer** (×1.5 Polychrome, ×4 Evil Deal, +1 slot, a Rare Joker). The cost is either **a share of existing breadth** (2–4 items, all money) or **a permanent 12–25% cut to an action budget** (−1 of ~8 cards, −1 of ~4 hands).
- **Escalation** (Ectoplasm 1→2→3; Exotic Matter ×2 per use) makes the *first* purchase attractive and repeats increasingly bad. It is a built-in brake on stacking the same deal.

### Gaps
- Base joker slots (5), hand size (8) and hands per round (4) are commonly cited but were not verified in this pass. The percentages that depend on them are [K] with that caveat.
- No CloverPit data on how often 666 actually fires with Evil Deal in real runs.
- LBAL exact coin values (Shattered Mirror "2.3" is the guide author's average).

## Q3. When do costs appear in a run, and how are costly and free options mixed in an offer?

### Takeaway
- **Costs are not stage-gated by time in Balatro.** Spectral costs and food-joker timers can appear from ante 1, and community advice says many are *best early*, when the cost is cheapest.
- **CloverPit stages costs explicitly:**
  - 666 from Deadline 3.
  - Red calls guaranteed on Deadlines 3 and 7.
  - Red calls also triggered by 666 at the end of a deadline.
  - Evil Deal behind an unlock.
- **In every game the universal "free option" is skipping.** CloverPit calls can be left unanswered, Balatro packs can be skipped, and LBAL picks can be skipped. Within an offer, costly and free items are mixed by the normal rarity rolls, not by a rule that guarantees one free item. The exception is CloverPit, where Normal calls are "always positive" and Red calls are a separate, scheduled category.

### Cited Findings
- **CloverPit phone:**
  - It "rings at the start of every Deadline after the first" and offers **three** abilities [F] ([Phone](https://cloverpit.wiki.gg/wiki/Phone)).
  - Reroll costs "Current Deadline − 1 (min. 1)" Tickets, +1 per use [F].
  - "be right back" pauses a call; if nothing is picked before the deadline ends, the call is skipped [F].
  - Normal calls: "Less powerful, but always positive." Red calls: "More powerful, but often carry negative side effects", guaranteed on Deadlines #3 and #7, or when three Sixes appear in the last round of a deadline [F].
  - The wiki does not say whether a red call can contain a cost-free option [F].
- **CloverPit 666** starts at Deadline 3 [P].
- **CloverPit Evil Deal** is "Unlockable by increasing 666 chances to at least 7%" [F] ([Evil Deal](https://cloverpit.wiki.gg/wiki/Evil_Deal)). This is an in-run prerequisite on the same family (666), similar to a "family continuation".
- **Balatro Spectral cards:**
  - Sources: Spectral Packs, the Ethereal Tag (skip a blind), Séance, Sixth Sense, the Ghost Deck, and Omen Globe for Arcana packs [F] ([Spectral Cards](https://balatrowiki.org/w/Spectral_Cards)).
  - Costly and free Spectrals share one pool with equal odds, except The Soul and Black Hole, which are rarer [F]. About half of any Spectral offer is costly [K].
- **Balatro timing advice (fan guide, Mar 2026)** [F] ([games.gg Spectral guide](https://games.gg/balatro/guides/balatro-spectral-cards-guide/)):
  - Ectoplasm is "excellent early in a run when you have room to absorb the hand size penalty".
  - Immolate is "a strong play" in "a bloated 52-card starting deck early in a run".
  - Wraith: early "the cost is minimal", late it is "a much harder sell".
- **Balatro stickers:** each appears on 30% of Jokers, on the stake that enables it [F] ([Stickers](https://balatrowiki.org/w/Stickers)). Patch 1.0.1 extended Eternal to Jokers in Buffoon packs [V] ([Shacknews](https://shacknews.com/article/139415/balatro-update-101c-patch-notes)). Stickers ride on otherwise normal shop offers, so a sticker joker sits next to clean ones and the player chooses.
- **Balatro Madness** was changed so it "now only applies on small/big blinds, not on boss blind selection" [V] ([Shacknews](https://shacknews.com/article/139415/balatro-update-101c-patch-notes)). The wiki notes you can "buy a spare Joker for a boss and sell it afterward" [F] ([Madness](https://balatrowiki.org/w/Madness)).
- **LocalThunk on skipping** (Game Maker's Notebook podcast, third-party transcript) [V, transcript] ([sozai.app transcript](https://sozai.app/transcript/balatro-creator-localthunk-inspirations-jokers/index.md)):
  - Early skip rewards: "the value proposition is terrible on this".
  - Later: "the value proposition changes throughout the run and it changes depending on the context".
- **LBAL ladder:** the token email gift is "cut in half playing on floor 4 and above" [S] ([Twinfinite](https://twinfinite.net/guides/how-remove-symbols-luck-be-a-landlord/)).

### Inferences
- The reference games put **cheap and timed costs early** (Common food jokers, Wraith with little money) and **gate heavy costs by price, rarity or unlock**, not by round number. CloverPit is the exception: it schedules its "evil" offers on fixed deadlines (3 and 7) and makes them a recognisable category.
- None of the games enforces "at least one free option in every offer" as a rule. They rely on (a) skip always being allowed, (b) rarity making costly items a minority in shops, or (c) a separate offer category (CloverPit Red vs Normal calls).

### Gaps
- Balatro Spectral pack sizes (cards shown / picks) were not verified.
- Whether CloverPit red calls always show three costly options, or can mix in a Normal one, is not documented on the wiki.
- No data on when Ballionaire tribulations are assigned (which Elder, which round).

## Q4. How are costs shown, and can they be undone?

### Takeaway
- **Balatro writes the cost in the same plain sentence as the gain** ("Create a copy of a random Joker, destroy all other Jokers"; "Creates a random Rare Joker, sets money to $0").
- **Stickers are visible badges** with a live counter for Perishable ("(5 remaining)").
- Events get **named pop-ups**: "Extinct!", "Melted!", "No Space!".
- **CloverPit colour-codes the whole offer**: red text marks a Red call, a distinct category with a known side effect, the Sacred Mode lockout.
- Costs in all three games are **mostly permanent**. Players avoid them by *not* taking them, by mitigating beforehand (sell first, Eternal, Holy Bible), or by selling before a timer runs out.

### Cited Findings
- **Balatro effect texts** are listed verbatim with the cost inline: Wraith "Creates a random Rare Joker, sets money to $0"; Ectoplasm "Add Negative to a random Joker, -1 hand size"; Hex "Add Polychrome to a random Joker, destroy all other Jokers" [F] ([Spectral Cards](https://balatrowiki.org/w/Spectral_Cards)).
- **Ankh:** the conditional clause "(Removes Negative from copy)" is shown only if you already own a Negative Joker [F] ([Ankh](https://balatrowiki.org/w/Ankh)). The cost text adapts to the player's state.
- A Steam player on wording: "the game uses literal language the way MtG does. All other jokers means exactly what it says" [S] (search snippet; the thread was not opened. Probably [this Steam thread](https://steamcommunity.com/app/2379780/discussions/0/4346607305578664459), not confirmed).
- **Stickers:** Perishable shows "(5 remaining)" [F]. "Editions and Stickers are permanent and cannot be changed or overwritten" [F] ([Stickers](https://balatrowiki.org/w/Stickers)).
  - A Steam suggestion to pay $5 to remove or reset stickers drew the reply "$5 late game changes nothing. $5 early game change everything" (malogoss) [C] ([Steam thread, 22 Jun 2024](https://steamcommunity.com/app/2379780/discussions/0/4345491945914345779)).
  - No removal was added as of the sources found.
- **Event messages:** Gros Michel "Extinct!"; Ice Cream "Melted!"; Ankh "No Space!" [F] ([Gros Michel](https://balatrowiki.org/w/Gros_Michel), [Ice Cream](https://balatrowiki.org/w/Ice_Cream), [Ankh](https://balatrowiki.org/w/Ankh)).
- **Ectoplasm is irreversible.** If hand size reaches 0, "the run ends at the next Blind". The wiki calls the penalty "a run killer if not used carefully" [F] ([Ectoplasm](https://balatrowiki.org/w/Ectoplasm)).
- **Balatro mitigations:**
  - Eternal Jokers cannot be destroyed by Madness, which "remove[s] most of its downside" [F] ([Madness](https://balatrowiki.org/w/Madness)).
  - Selling unwanted Jokers first steers Ankh/Hex [F] ([Ankh](https://balatrowiki.org/w/Ankh)). Players say "sell all of your others to guarantee your choice is picked when using Hex" [S] (search snippet from Steam discussions; the exact thread was not identified, possibly [this one](https://steamcommunity.com/app/2379780/discussions/0/7434949789835831475)).
  - Reordering Jokers controls Ceremonial Dagger [F] ([Ceremonial Dagger](https://balatrowiki.org/w/Ceremonial_Dagger)).
- **CloverPit red calls:** "the text in the top left is in a red font colour" [S] (guide snippet via search; the [Destructoid endings guide](https://www.destructoid.com/all-cloverpit-endings-and-how-to-get-them/) and similar). The wiki itself does not describe colours [F] ([Phone](https://cloverpit.wiki.gg/wiki/Phone)).
  - The Sacred Mode lockout is permanent for the run [F].
  - Guides say ignoring red calls is part of the "true ending" route [S] (same search).
- **CloverPit "Cannot discard":** Skull and Corpse pieces cannot be discarded [F] ([Lucky Charms](https://cloverpit.wiki.gg/wiki/Lucky_Charms)). The cost is locked onto the board.
- **CloverPit mitigation:** Holy Bible turns a 666 into normal symbols, then has a 50% chance to discard itself [F]. The DLC Revenge modifier refunds 5% of coins lost to 666 [P].

### Inferences
- **"Visible, literal, permanent" is the norm.** Balatro and CloverPit rarely hide or delay a chosen cost. The hidden-information debate around Balatro concerns score previews, not costs ([GMTK, Apr 2024](https://gmtk.substack.com/p/balatros-cursed-design-problem) [V] says nothing about costs).
- **Category colouring (CloverPit red) suits a game whose costly offers form a distinct path.** Balatro mixes costly and free cards and relies on the text.
- **Undo is replaced by mitigation tools the player can acquire** (Eternal, Holy Bible, Revenge, Riff-Raff). Requests for a paid "undo" were pushed back on by other players because flat-price undos scale badly.

### Gaps
- Balatro's exact text colours for cost clauses were not verified (the localisation file was not found).
- No primary source on CloverPit's UI beyond guide snippets.
- No data on how LBAL displays costs.

## Q5. Player reception: which costly items are loved and which are hated, and why? (Which costs feel smart, and which feel like punishment?)

### Takeaway
Community evidence splits along one line: **who controls the cost.**
- **Loved or respected** are costs the player chooses and can *time or steer*:
  - Early-game timers: Gros Michel is "essentially a must take in the early Antes"; Ice Cream is "one of the best early-game Jokers".
  - Situational trades: Hieroglyph is "often (but not always) worth the −1 hand".
  - Sacrifices: Hex/Ankh when one Joker carries the run.
  - Self-destruction that *is* the payout: Void Stone "almost always a great pick".
- **Disliked** are costs imposed on items by the difficulty, with no choice in size or timing: Rental and Perishable are "more annoying" not harder, "more RNG", "tedious". Rental is "much worse than eternal and perishable". Also stacked random tribulations ([P]).
- **Choice-reduction costs** (LBAL) are judged harsh unless they buy quality.

### Cited Findings
**Balatro: loved or respected costly items**
- Gros Michel: "essentially a must take in the early Antes" [F] ([Gros Michel](https://balatrowiki.org/w/Gros_Michel)).
- Ice Cream: "one of the best early-game Jokers" [F] ([Ice Cream](https://balatrowiki.org/w/Ice_Cream)).
- Hieroglyph: thread "Hieroglyph and its Upgrade", 4 Mar 2025 [C] ([Steam](https://steamcommunity.com/app/2379780/discussions/0/604149771486109542)):
  - "very worth it if you can afford to trigger it but it's a per-run choice" (UNBREAKABLE).
  - "Would never recommend taking these vouchers if you don't need the extra time" (RazzberryMocha).
  - "3 more shops, 3 more interests, 3 more rounds to scale jokers/cards … It is often worth it yes" (kaibarnard).
  - "there's significant caveats attached, but it's still very strong" (HeraldOfOpera).
  - Elsewhere: Insider Gaming says take it only if "you're obliterating every Blind with a single hand"; dood.gg rates it Tier A for economy builds [S] ([Insider Gaming](https://insider-gaming.com/what-does-1-ante-1-hand-each-round-mean-in-balatro-hieroglyph-voucher-explained/), [dood.gg](https://dood.gg/en/balatro/vouchers/hieroglyph)).
- Hex/Ankh [F] ([games.gg, Mar 2026](https://games.gg/balatro/guides/balatro-spectral-cards-guide/)):
  - Hex "can be a run-winning play if your best Joker already scales well".
  - Ankh "is only worth using when you have a single Joker that carries your entire run".
  - A Steam user said Ankh is something you only take "if you get it extremely early on AND happened to get a strong joker you want to dupe" [S] (search snippet).
- Eternal is tolerated because it *combos with* destroy-costs: "you can play cards like Hex without trashing your joker collection" (sbszine); "Eternal jokers can stay" (malogoss) [C] ([Steam, 22 Jun 2024](https://steamcommunity.com/app/2379780/discussions/0/4345491945914345779)).
- Tier lists put Gros Michel and Madness mid-pack: The Escapist has both in C tier; Dot Esports has Gros Michel upper-middle [S] ([Dot Esports](https://dotesports.com/indies/news/balatro-tier-list-best-jokers-ranked); Escapist via search). Costly jokers are neither top-tier nor trash. They are situational.

**Balatro: hated costly items**
- Thread "MY OPINION: change orange and gold stake to how it used to be", Jun 2024 [C] ([Steam](https://steamcommunity.com/app/2379780/discussions/0/4334231676647966765)):
  - "this perishable and rental doesn't actually add any real difficulty" (Hulana).
  - "New orange and gold stakes don't really make the game tougher, they only make it more annoying" (malogoss).
  - "More RNG elements to make the game more tedious to deal with" (Ravenous Roxy).
  - The defence: "Rentals in general add a unique level of risk/reward" (cct). "You cannot support more than one rental on base economy" (Draco18s).
- "rental is much worse than eternal and perishable" (malogoss). Another poster argued that "keeping those debuffs in the game, even with ways to remove them is a bad idea" [C] ([Steam, 22 Jun 2024](https://steamcommunity.com/app/2379780/discussions/0/4345491945914345779)).

**CloverPit**
- Reviewers call the imposed 666 brutal: "you lose all money earned that round, which in later rounds can really destroy you" [S] (search summary of review coverage, e.g. [HCS review](https://hcs.la/entertainment/video-games/story/2025-10-17/cloverpit-review-a-descent-into-the-illusion-of-luck/)). One review frames it as intended: the frustration "isn't poor design, it's empathy through discomfort" [S].
- Holy Bible, the 666 counter that may discard itself, is ranked near the bottom by at least one tier-list guide ("worthless in most runs") [S] (search summary of [CloverPit tier lists](https://powerupgaming.co.uk/2025/09/30/cloverpit-tier-list-best-charms-ranked/)).
- I found **no community threads on Evil Deal or Red calls specifically** (see Gaps).

**Luck be a Landlord** (one fan guide, version unknown) [F] ([Gamepretty](https://gamepretty.com/luck-be-a-landlord-symbol-item-guide/)):
- Shattered Mirror: "Giving up a symbol choice is a heavy price to pay for 2.3 gold every spin"; usually avoided.
- Hex of Emptiness: "missing on one third of your picks can really be a big deal over a full run … Pick with caution!"
- Lucky Capsule: usually correct, even though "you are skipping a turn to do it". Losing a pick to *guarantee a rare* is accepted.
- Void Stone: "Almost always a great pick". Spirit: auto-pick despite self-destruction.
- Coin on a String: "Better than a skip, but not by much".

**Ballionaire** (from [P]): stacked tribulations make "a large chunk of the item pool nearly useless", and Diminution is "an instant restart regardless of build" [C]. The publisher added an item ban list in response [C].

### Inferences
**Feel smart**
- (a) The size of the cost depends on a state the player controls: money held (Wraith), other Jokers owned (Hex/Ankh), current hand size (Ectoplasm), whether the build already one-shots (Hieroglyph).
- (b) The player can *prepare* to shrink the cost: sell first, Eternal, reorder, buy a spare for the boss.
- (c) The cost hits an axis the current build does not use. Hieroglyph's −1 hand is "nothing" for a one-shot build.
- (d) The timer's end is visible, so the player can cash out (sell Ice Cream before it melts; Gros Michel's expiry unlocks Cavendish).

**Feel like punishment**
- (a) Costs attached by the difficulty to random items rather than chosen (Rental/Perishable).
- (b) Recurring flat money drains that compete with the economy every round (Rental).
- (c) Random counters stacked with no answer (Ballionaire).
- (d) Costs with no meaningful scale: "$5 late game changes nothing".

**Choice reduction is the harshest-rated chosen cost** in LBAL, unless the lost pick buys a better pick (Lucky Capsule).

### Gaps
- No Reddit data (domain blocked for the search tool). Reception is drawn from a handful of Steam threads and guides, which is a small sample.
- No CloverPit community discussion of Evil Deal, Red calls or debt charms was found.
- The LBAL guide's version is unknown. A reader comment says some symbols were later buffed.

## Q6. What have the designers said about costs and drawbacks?

### Takeaway
No designer in the set published a philosophy of drawbacks specifically. Their **actions** are telling:
- Balatro **lengthened** Gros Michel's life, **exempted** boss blinds from Madness, and **replaced an imposed hand-size penalty** (Gold Stake −1 hand size) with Rental, while keeping hand-size costs on *chosen* Spectrals.
- TrampolineTales reworked self-destructing items so players "may choose not to destroy them".
- CloverPit frames the whole game as a deal with the devil that the player should ultimately beat.

### Cited Findings
- **Balatro 1.0.1 patch notes** [V] ([Shacknews](https://shacknews.com/article/139415/balatro-update-101c-patch-notes)):
  - Gros Michel: "Now has a 1 in 6 chance to go extinct instead of 1 in 4".
  - Madness: "now only applies on small/big blinds, not on boss blind selection".
  - Invisible Joker: "Now requires 2 rounds and costs $8, was 3 rounds and $10". A delayed-payoff item made cheaper and faster.
  - Gold Stake: "Scrapped -1 hand size", replaced by Rental. Orange Stake: "Scrapped increasing pack cost", replaced by Perishable.
  - No rationale was given in the notes for the stake changes.
- **Earlier Balatro change:** Ectoplasm's penalty was changed in 0.9.3L to "increases handsize downside by 1 per Ectoplasm used in the run" [F] ([Ectoplasm](https://balatrowiki.org/w/Ectoplasm)). The cost was made to escalate.
- **LocalThunk** (Game Maker's Notebook podcast; third-party transcript, which may contain transcription errors) [V, transcript] ([sozai.app](https://sozai.app/transcript/balatro-creator-localthunk-inspirations-jokers/index.md)):
  - "the mechanics of the game are just based around normal risk reward".
  - "there's a lot of mechanics in this game that are like that where you can just kind of ignore what you're seeing".
  - Of skip rewards: "the value proposition changes throughout the run and it changes depending on the context".
  - Earlier interview [P]: "the metastrategy for Balatro is around mitigating risk and having a build that can't be easily countered"; nerfs target jokers that "cannibalise all the adjacent strategies".
- **TrampolineTales (LBAL), "The Big Buffs Update" preview, 10 Aug 2023** [V] ([blog](https://blog.trampolinetales.com/the-big-buffs-update-preview/)):
  - Red Suits / Black Suits (destroyable after 7 spins): "I reworked them into potential build-enablers", so players may choose not to destroy them late.
  - Flush: previously "only useful if players were already heavily committed to Suits", reworked as an "eject button" for a failed build.
  - This post-1.0 buff patch contradicts the developer's Jan 2023 statement that he did not foresee balance changes [P]. The later action supersedes it.
  - A patch also tuned Hex of Tedium to "1.3x less likely" [S] (SteamDB patch-note snippet).
- **Panik Arcade (CloverPit):**
  - "Our slot machine is designed to be broken and ultimately overcome, and will never ask you for real money!" [S] (store-page text via search).
  - Earlier quote [P]: the game's point is "breaking a Slot Machine". The 1M-sales update nerfed Cigarettes and CloverPot as "too game-breaking" [P].
- **Ballionaire:** no designer statement on costs found. The publisher's response to pool and tribulation complaints was an item ban list [P].

### Inferences
- The designers' revealed preference:
  - **Chosen costs stay; imposed action-stat penalties go.** Gold Stake's −1 hand size was removed, while Ectoplasm, Ouija and Hieroglyph keep hand and hand-size costs.
  - **Too-harsh timers get softened** (Gros Michel, Invisible Joker).
  - **Self-destruct items get a reason to keep them** (LBAL Suits).
  - **Repeatable costs escalate** (Ectoplasm).

### Gaps
- No interview in which LocalThunk, Panik Arcade or TrampolineTales discuss drawback design directly was found.
- The rest of the LocalThunk podcast transcript (51k characters) was not read.
- No developer rationale for replacing Gold Stake's hand-size penalty with Rental.

## Q7. How do they stop a costly option from being an obvious always-take or never-take?

### Takeaway
Six recurring mechanisms:
1. **State-dependent cost size.** The same card is cheap or ruinous depending on money, owned items, deck or hand size, so the right answer changes per run.
2. **Prepare-to-mitigate tools** (Eternal, selling first, Holy Bible) reward planning.
3. **Escalation on repeats** (Ectoplasm, Exotic Matter).
4. **Gates on the strongest deals** (50-Ticket price plus unlock for Evil Deal; Spectral rarity).
5. **Patch-tuning of timers** toward "situational" (Gros Michel 1/4 → 1/6; Madness off boss blinds).
6. **Skip is always legal**, so the costly option competes against "nothing", not against a forced bad choice.

The aim is the "per-run choice" status players give Hieroglyph and Hex. Tier lists place costly jokers mid-pack (C tier), neither top nor bottom.

### Cited Findings
- **State dependence:**
  - Wraith: cost "minimal" early, "a much harder sell" late.
  - Ectoplasm: good "when you have room to absorb".
  - Immolate: good "in a bloated 52-card starting deck" [F] ([games.gg](https://games.gg/balatro/guides/balatro-spectral-cards-guide/)).
  - Hieroglyph: worth it if one-shotting, "a per-run choice" [C] ([Steam](https://steamcommunity.com/app/2379780/discussions/0/604149771486109542)).
- **Mitigation tools:**
  - Eternal blocks Madness and Ankh/Hex destruction [F] ([Madness](https://balatrowiki.org/w/Madness), [Ankh](https://balatrowiki.org/w/Ankh)).
  - Spare-joker trick before a boss [F].
  - Holy Bible against 666 [F] ([Lucky Charms](https://cloverpit.wiki.gg/wiki/Lucky_Charms)).
  - Ban charms (Barathrum and others) let the player remove a phone ability or charm from the pool [F].
- **Escalation:** Ectoplasm costs 1, 2, 3 … [F] ([Ectoplasm](https://balatrowiki.org/w/Ectoplasm)). Exotic Matter doubles debt per trigger [F].
- **Gates:** Evil Deal costs 50 Tickets and unlocks at ≥7% 666 chance [F] ([Evil Deal](https://cloverpit.wiki.gg/wiki/Evil_Deal)). Petroglyph unlocks after reaching ante 12 [F] ([Vouchers](https://balatrowiki.org/w/Vouchers)).
- **Patches:** Gros Michel 1/4 → 1/6; Madness off boss blinds; Invisible Joker cheaper and faster [V] ([Shacknews](https://shacknews.com/article/139415/balatro-update-101c-patch-notes)). LBAL Hex of Tedium tuned [S].
- **Counter-examples (never-take):**
  - Shattered Mirror "usually best avoided" [F] ([Gamepretty](https://gamepretty.com/luck-be-a-landlord-symbol-item-guide/)).
  - Holy Bible "worthless in most runs" [S].
  - Both are items whose cost or self-discard outweighs a small or narrow gain.
- **Counter-examples (always-take):**
  - Gros Michel "essentially a must take in the early Antes" [F]. Its cost is that it might disappear, and it is cheap early.
  - Void Stone "almost always a great pick" [F]. The self-destruction *is* the payout.

### Inferences
- **A cost that is identical in every run tends toward always or never.** Shattered Mirror, a flat coin gain for a flat pick loss, is "usually avoided". A cost whose size the player's run state sets lands as "situational", which is the desired outcome.
- **A small gain with a self-discarding cost reads as never-take** (Holy Bible). **A big early gain with a self-destruct cost reads as always-take early** (Gros Michel). The tuning target is a gain that is large *for one family of builds* and modest for others.
- **Letting the player pick the target of a lock or destroy** (sell-first for Hex, Barathrum's chosen ban) converts a random cost into a skill check. Fully random targets (Madness's random Joker) are tolerated mainly because Eternal or selling provide a workaround.

### Gaps
- No pick-rate statistics exist for any costly item in these games. "Always" and "never" here are community and guide judgements, not data.

## Q8. What the evidence implies for ERIGONE's approved cost principles (inference only, no copying)

### Takeaway
The approved principles are **consistent with the reference games' revealed practice**:
- Heavy costs ride on strong, gated rewards.
- Skip or free is always available.
- Imposed action-stat penalties were removed in Balatro, which keeps hand-size costs only on chosen cards.

Two of the developer's example costs map to evidence:
1. **"Take away a card choice"** = choice reduction. LBAL players call this "a heavy price" unless it buys quality.
2. **"Lock a planter size for the rest of the run"** = content lock. CloverPit uses permanent symbol halving, Sacred Mode lockout and player-chosen bans. A lock is only a real cost if the build wants the locked thing, so it is state-dependent: good against always-take, but it risks being free for builds that never use that size.

### Cited Findings (mapping; each source already cited above)
- "Every offer has at least one free option": CloverPit's Normal calls are "always positive" and any call can be skipped [F] ([Phone](https://cloverpit.wiki.gg/wiki/Phone)). Balatro and LBAL allow skipping picks [F]. No reference game guarantees a free item *inside* each three-item offer; ERIGONE's rule is stricter.
- "Early rewards stay free": Balatro allows costly items from ante 1, and players rate several as best early (Gros Michel, Ice Cream, Ectoplasm, Wraith) [F]. Its heavy deals are instead gated by rarity or price, and CloverPit's by deadline 3 and 7 and unlocks [F]. ERIGONE's choice keeps costs out of the learning phase. That is not contradicted, but it is stricter than the references.
- "Mid pool: only family continuations costly": the closest analogue is Evil Deal's unlock prerequisite, which requires already having pushed the 666 family to ≥7% [F].
- "Movement stats never used as costs": Balatro removed the imposed Gold Stake −1 hand size [V] but keeps chosen hand-size and hand costs (Ectoplasm, Ouija, Hieroglyph) [F], and players accept Hieroglyph as "a per-run choice" [C]. No evidence covers costs on a real-time movement verb such as ERIGONE's attack interval or radius.
- "Strong rewards lock each other": the only clear analogue is CloverPit's Red call → Sacred Mode lockout [F]. Balatro has only sticker-level exclusions (Eternal and Perishable cannot co-occur) [F].

### Inferences
1. **Card-choice costs:**
   - LBAL evidence says "fewer picks for a flat bonus" reads as never-take (Shattered Mirror). "Skip one pick for a guaranteed better pick" reads as usually-take (Lucky Capsule).
   - If ERIGONE removes a card choice, the gain likely needs to be a *quality* or *multiplier* gain, not a flat stat.
   - A *one-time* choice loss (like Lucky Capsule's skip) is safer than a permanent "−1 choice per level" (like Hex of Emptiness's recurring 1/3).
2. **Planter-size locks:**
   - In CloverPit, locks that hit the player's main symbols are real costs ("I've already bet it all!" halves the high-value symbols). Locks on symbols the build ignores are near-free or even buffs (halving Lemons and Cherries).
   - To keep a planter lock meaningful, it should target a size the current build plausibly uses. One option is to lock the size the player owns most of, or let the player pick which size to lock, the way Barathrum lets the player pick the ban. Otherwise most runs will treat it as free.
3. **Mutual exclusion:** CloverPit makes exclusion a *visible path choice* (red vs sacred) with a colour code. Telegraphing which strong rewards close which others, at offer time, matches the "visible, literal, permanent" norm from Q4.
4. **Magnitude anchors from the references:**
   - Strong costly rewards add one *new multiplicative layer* (about ×1.5 to ×4).
   - They cost either a share of existing breadth (2–4 items or all of a currency) or a 12–25% permanent cut to a non-core budget.
   - Repeat purchases of the same deal escalate.
5. **Avoid imposed recurring flat taxes** (Rental-style per-round gold drains on random rewards). They are the most-disliked cost in the community evidence, and flat amounts lose meaning as the economy scales ("$5 late game changes nothing").

### Gaps
- None of the reference games is a real-time mouse-action game. There is no direct evidence on costs tied to cursor speed or reach, or on players' tolerance for costs on the core verb.
- No pick-rate or win-rate data for costly vs free options exists for any reference game; all "loved/hated" evidence is qualitative.
