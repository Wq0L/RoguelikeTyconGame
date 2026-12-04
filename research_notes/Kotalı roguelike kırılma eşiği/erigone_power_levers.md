# ERIGONE power levers in Run50_GecOyunV1: internal inventory from code and data

Scope and method. Read-only study of the Unity project (code, ScriptableObject assets, docs and existing CSV output). Nothing was run, measured or changed. "Sources" are repository paths with line numbers, all relative to the project root `C:/Users/User/Desktop/Games/Github/ClickerGame`. Where a number comes from an existing bot CSV, I only re-aggregated rows that were already on disk. I label those **[existing CSV, re-aggregated]**. Arithmetic of my own is labelled **[calc]**, and design reading that no code or data states directly is labelled **[inference]**.

Provenance warnings that apply to everything below:
- The current profile is `Run50_GecOyunV1` ([Run50_GecOyunV1.asset](Assets/ScriptableObjects/RunProfiles/Run50_GecOyunV1.asset)). It uses the balance set `RunBalance_AlphaDengeV1` (guid at :75 resolves to [RunBalance_AlphaDengeV1.asset](Assets/ScriptableObjects/Balance/AlphaDengeV1/RunBalance_AlphaDengeV1.asset)). That balance set uses `CoreStat_DengeV1`, `PlantHealth_AlphaDengeV1`, `Progression_XPV1` and `SkillTreeSet_DengeV1` (:13-16 of that asset; guids resolved by `.meta` lookup).
- Working-tree caveat: the uncommitted `Assets/Resources/RunProfileSelection.asset` currently selects `Run50_ErkenTempoV1` (guid 4ac8be6e…). The committed HEAD selects `Run50_GecOyunV1` (guid 8d3d1185…) (`git diff`). The uncommitted EarlyTempo hooks in HarvestScoreManager, PlayerController and PlantSpawner have no effect in GecOyunV1, because `RunBalance_AlphaDengeV1` has no `earlyTempo` field. `EarlyTempo.ScaleScore` returns the award unchanged when the value is 1 ([EarlyTempo.cs:85-90](Assets/Scripts/Managers/EarlyTempo.cs)). `RhythmInterval` returns its input when there is no data (:106-110). `SpawnSpeed` is 1 when there is no data (:55-57).
- Bot data used here: [BalanceRuns_erkenUzunA.csv](Docs/ErkenTempoV1/olcum/BalanceRuns_erkenUzunA.csv) with its `.txt` summary. It holds 8 runs of `Run50_GecOyunV1`, label "A", farmer Bahçıvan plus Standart scythe, 4 bot policies × 2 seeds ([BalanceRuns_erkenUzunA.txt](Docs/ErkenTempoV1/olcum/BalanceRuns_erkenUzunA.txt) lines 3-10). Two runs fail the quota at R13, so n = 6 from R15 on. These rows reproduce the figures in [reports/Roguelike güç ve zorluk eğrisi.md:111-131](reports/Roguelike%20güç%20ve%20zorluk%20eğrisi.md): score per harvest R1 1.71, R10 2.34, R20 13.59, R25 20.75; attack interval 0.82; radius 2.90. So that report's "[proje]" data is this file.

---

## Q0. Which power levers exist in the current profile, and how does each one combine?

### Takeaway
Almost every lever is in-run only. The skill tree resets every run, and boss rewards, tiles, levels and planters are all in-run. The only persistent (meta) layer is quest-gated unlocking of 6 farmers and 3 scythes. Inside a run, levers fall into three code buckets:
- **Additive buckets**: AddPct and Flat modifiers summed per stat. Examples are Hasat Rekoru plus Energy tiles on score, the damage tree, radius AddPct and Crystal/RareSpawnChance flats.
- **Multiplicative chains**: each MorePct modifier is its own factor, and the static multipliers in `RunPower` (boss direct ×, scythe ×, Tüccar ×) multiply each other.
- **"Strongest wins" resonance**: maximum ×3 per stat.

Hard clamps are few: attack interval ≥ 0.1 s, spawn interval ≥ 0.5 s, RareSpawnChance ≤ 95, chances ≤ 1. Most plateaus in practice come from **finite lever supply**: a 221-tier tree, stack-limited boss rewards and a 121-cell grid. The plateaus do not come from clamps.

### Cited Findings

#### 0.1 How stats are computed (the rule every lever obeys)
- Generic stat formula: `value = (Set ? setValue : base) + ΣFlat`, then `× (1 + ΣAddPct)`, then `× Π(1 + MorePct_i)`. Flats and AddPcts add up inside their bucket. Every MorePct is a separate factor — [StatCalculator.cs:85-89, 124-142](Assets/Scripts/Stats/StatCalculator.cs).
- Player stats are computed from the core base plus all global modifiers — [StatManager.cs:59-74](Assets/Scripts/Managers/StatManager.cs).
- Planter stats take the planter base (the balance set can override it) plus globals plus that planter's own tile modifiers (`localModifiers`), filtered by planter-size scope — [StatCalculator.cs:32-40](Assets/Scripts/Stats/StatCalculator.cs), [PlanterScope.cs:37-40](Assets/Scripts/Stats/PlanterScope.cs), [StatCalculator.cs:17-40, 121](Assets/Scripts/Stats/StatCalculator.cs). A second pass then applies the planter's resonance modifiers — [PlanterBrain.cs:188-213](Assets/Scripts/Planters/PlanterBrain.cs).
- Clamps live in [StatCalculator.ClampStat:151-217](Assets/Scripts/Stats/StatCalculator.cs):
  - AttackSpeed (the interval) ≥ 0.05 at stat level, and the game uses its own floor of 0.1 s;
  - CritChance in [0, 1];
  - CritMultiplier ≥ 1;
  - PlantSpawnRate ≥ 0.5 s (`MinimumSpawnInterval`, :7);
  - RareSpawnChance in [0, 95];
  - Explosion, Tornado, Boomerang, Electric and Duplicate chances in [0, 1];
  - score, XP and resource multipliers ≥ 0.
- Integer conversions saturate at int.MaxValue and use `Math.Round`, which rounds half to even — [NumericSafety.cs:39-55](Assets/Scripts/Stats/NumericSafety.cs). Score total is a `long` — [HarvestScoreManager.cs:8](Assets/Scripts/Managers/HarvestScoreManager.cs).
- Profile base values:
  - Core stats ([CoreStat_DengeV1.asset:16-43](Assets/ScriptableObjects/Balance/CoreStat_DengeV1.asset)): HarvestDamage 10, AreaRadius 0.9, AttackSpeed (interval) 3.0 s, CritChance 0.30, CritMultiplier 2, HarvestScoreMultiplier 1, GridUnlockSize 3.
  - All planters' PlantSpawnRate is overridden to 8 s — [RunBalance_AlphaDengeV1.asset:25-27](Assets/ScriptableObjects/Balance/AlphaDengeV1/RunBalance_AlphaDengeV1.asset), read by [PlanterSO.cs:40-53](Assets/Scripts/ScriptableObjects/PlanterSO.cs).
  - Grid cell size is 2 world units — [GridManager.cs:9](Assets/Scripts/Managers/GridManager.cs).
  - Run length is 50. Round lengths are 45 s for R1-5, 55 s for R6-10 and 65 s from R11 — [Run50_GecOyunV1.asset:88-94](Assets/ScriptableObjects/RunProfiles/Run50_GecOyunV1.asset). With a duration table, `TempoMultiplier` is 1, so round length does not convert to speed — [RoundManager.cs:73](Assets/Scripts/Managers/RoundManager.cs).

#### 0.2 Skill tree: in-run, reset each run
- The tree is **not meta**. `ResetTree` removes all node effects and runs at run start — [SkillTreeManager.cs:55-65](Assets/Scripts/Managers/SkillTreeManager.cs), called from [RoundManager.cs:318](Assets/Scripts/Managers/RoundManager.cs).
- Purchases use in-run gold, iron or stone — [SkillTreeManager.cs:133-157](Assets/Scripts/Managers/SkillTreeManager.cs).
- Buying a new tier **replaces** the previous tier's modifiers, so the last tier is the node total — [SkillTreeManager.cs:160-171](Assets/Scripts/Managers/SkillTreeManager.cs).
- The node set comes from `SkillTreeSetSO` via the balance set — [SkillTreeManager.cs:51-52](Assets/Scripts/Managers/SkillTreeManager.cs). It has 104 nodes and 221 tiers, all in `Assets/ScriptableObjects/Skill Tree Upgrades/DengeV1/`.
- Total price: Gold 68,495, Iron 21,260 and Stone 5,885 **[calc]** (sum over [SkillTreeSet_DengeV1.asset](Assets/ScriptableObjects/Balance/SkillTreeSet_DengeV1.asset) nodes). The bot reaches 213-219/221 tiers by R50 ([BalanceRuns_erkenUzunA.txt](Docs/ErkenTempoV1/olcum/BalanceRuns_erkenUzunA.txt)).
- `targetRounds` on each node is a design hint. Availability in play is set by prerequisites (neighbour or explicit) plus affordability — [SkillTreeManager.cs:79-96, 133-144](Assets/Scripts/Managers/SkillTreeManager.cs). I found no gameplay read of `targetRounds` in SkillTreeManager.
- The kart-unlock nodes Patlayıcı Kartlar and Çapraz Elektrik Kartları are granted at start by the profile (`startingUnlocks` = Explosive, Electric, [RunBalance_AlphaDengeV1.asset:28-30](Assets/ScriptableObjects/Balance/AlphaDengeV1/RunBalance_AlphaDengeV1.asset)). They are not sold — [SkillTreeManager.cs:107-118](Assets/Scripts/Managers/SkillTreeManager.cs).

Per-family table. Values are the summed last tiers of each node in the family. "Max" applies the code rule: AddPct and Flat add within the bucket; MorePct multiplies per node. "Bot first / done" gives the median round of the first and last tier purchase in the erkenUzunA nodes CSV, re-aggregated.

| Family (nodes × tiers) | Stat · target · op | Max effect | Cost (sum) | Design rounds | Bot first / done |
|---|---|---|---|---|---|
| Keskin Başlangıç (4 × 9) | HarvestDamage · Player · Flat | +6 | 101 G | R1-10 | – |
| Güçlü Kesim (4 × 9) | HarvestDamage · Player · Flat | +20 | 2,405 G | R15-32 | – |
| Ağır Kesim (4 × 9) | HarvestDamage · Player · Flat | +30 | 24,000 G | R30-48 | – / R42 |
| Kesim Tekniği (4 × 9) | HarvestDamage · Player · AddPct | +0.60 | 505 G | R8-22 | – |
| Kesim Ustalığı (4 × 9) | HarvestDamage · Player · AddPct | +0.80 | 11,070 Fe | R25-45 | – / R39 |
| Hızlı Eller (4 × 9) | AttackSpeed · Player · MorePct | 4 factors: 0.8963 × 0.9296³ = ×0.720 **[calc]** | 129 G | R1-12 | – |
| Akıcı Kesim (4 × 9) | AttackSpeed · Player · MorePct | 0.9086 × 0.9381³ = ×0.750 **[calc]** | 3,200 G | R15-32 | – / R29 |
| Geniş Süpürüş (4 × 9) | AreaRadius · Player · AddPct | +0.35 | 419 G | R8-22 | – |
| Geniş Tarama (4 × 9) | AreaRadius · Player · AddPct | +0.50 | 3,200 G | R20-36 | – / R35 |
| Kritik Odak (4 × 9) | CritChance · Player · Flat | +0.15 | 2,995 G | R18-35 | – |
| Kritik Güç (4 × 9) | CritMultiplier · Player · Flat | +1.0 | 2,995 St | R32-48 | – |
| Düzenli Üretim (4 × 9) | PlantSpawnRate · Planter · MorePct | 0.9283 × 0.9516³ = ×0.80 **[calc]** | 121 G | R3-18 | – |
| Verimli Üretim (4 × 9) | PlantSpawnRate · Planter · MorePct | ×0.80 | 4,000 Fe | R22-40 | – |
| Nadir Filizler (4 × 9) | RareSpawnChance · Planter · Flat | +12 | 4,500 Fe | R20-42 | R18 / R38 |
| **Hasat Rekoru** (4 × 9) | **HarvestScoreMultiplier · Planter · AddPct** | **+1.0 (→ ×2.0)** | 3,600 G | R15-40 | R16.5 / R36.5 |
| Hasat Deneyimi I / II (8 × 18) | XPGainMultiplier · Planter · AddPct | +0.6 / +0.6 | 125 G / 8,930 G | R3-16 / R25-42 | – |
| Altın Hasat I / II, Demir Hasat, Taş Hasat, Zengin Cevher | Gold, Iron, Stone gain · Planter · AddPct | Gold +1.5; Iron +2.0; Stone +2.0 | see [csv](Docs/ErkenTempoV1/olcum/BalanceRuns_erkenUzunA_nodes.csv) | R1-45 | – |
| Kart Sezgisi (4 × 9) | MutationLuck · Flat | +0.2 (card rarity table rows; see 0.3) | 14,030 G | R25-45 | R26.5 / R31 |
| Grid Genişleme I / II (2 × 4) | GridUnlockSize · Set | 3 → 5 → 7 → 9 → 11 (121 cells) | 30 G + 30 Fe / 100 + 1,800 St | R2-15 / R22-45 | GG II first R18, done R41 |
| 1×3 / 2×2 / 2×3 Saksı | unlock planter sizes | – | 30 / 80 / 200 G | R4-8 / R8-14 / R14-22 | R8 / R12 / R15 |
| Tornado Kartları, Bumerang Orak Kartları, Çifte Hasat Kartları | unlock tile types into the card pool | – | 30 / 40 / 25 Fe | R10-28 | – |
| İlk / İkinci Vazgeçiş | CardSkip · Flat | +1 each | 150 G / 800 Fe | R10-40 | – |

Sources: node assets in `Assets/ScriptableObjects/Skill Tree Upgrades/DengeV1/*.asset` (fields `tiers[].cost/costType/effects`). For example, Hasat Rekoru - 1 has tiers 180/240/290 G with +0.111/+0.222/+0.333 AddPct. The parse covers all 104 slots of [SkillTreeSet_DengeV1.asset](Assets/ScriptableObjects/Balance/SkillTreeSet_DengeV1.asset). Bot timing comes from [BalanceRuns_erkenUzunA_nodes.csv](Docs/ErkenTempoV1/olcum/BalanceRuns_erkenUzunA_nodes.csv) **[existing CSV, re-aggregated]**.

Unused asset: `Assets/ScriptableObjects/Skill Tree Upgrades/Harvest Prestige.asset` is a HarvestScoreMultiplier modifier with **Player** target. It is not in `SkillTreeSet_DengeV1`, so it is unused in the current profile.

#### 0.3 Level-up cards: tile cards, tile upgrades and base-power cards
- **Picks per level.** `choicesPerLevel` 3 ([Run50_GecOyunV1.asset:76](Assets/ScriptableObjects/RunProfiles/Run50_GecOyunV1.asset)) gives 3 card picks per level. Each pick is a 3-card offer from `cardSlots`. Boss rewards can shift the pick count, kept within 1-5 — [RunPower.cs:35-37](Assets/Scripts/Managers/RunPower.cs), [RoundManager.cs:48-51](Assets/Scripts/Managers/RoundManager.cs). Bot: "132 level · 396 seçim hakkı" ([BalanceRuns_erkenUzunA.txt](Docs/ErkenTempoV1/olcum/BalanceRuns_erkenUzunA.txt) line 3).
- **Offer order:**
  1. a new tile while an open empty cell exists;
  2. otherwise an upgrade of an existing tile, with tiles under planters first;
  3. otherwise a base-power card.

  Source: [CardSelectionUI.cs:80-104](Assets/Scripts/UI/CardUI/CardSelectionUI.cs), [ProgressionManager.cs:134-161](Assets/Scripts/Managers/ProgressionManager.cs).
- **Tile placement is random.** A new tile lands on a **random** eligible cell — [ProgressionManager.cs:285-286](Assets/Scripts/Managers/ProgressionManager.cs). The player controls tile adjacency only indirectly, through where planters go.
- **Tile type weights:** Fertile 25, Water 20, Crystal 20, Energy 15, Damage 15, Explosive 12, Tornado 10, Boomerang 10, Electric 10, Duplicate 8. Types that are still locked are skipped — [CardSelectionUI.cs:31-43, 53-66, 233-250](Assets/Scripts/UI/CardUI/CardSelectionUI.cs).
- **Early behaviour slot.** Until the first Explosive or Electric card is taken, one of the three slots is forced to come from those types ([RunBalance_AlphaDengeV1.asset:31-33](Assets/ScriptableObjects/Balance/AlphaDengeV1/RunBalance_AlphaDengeV1.asset), [CardSelectionUI.cs:203-221](Assets/Scripts/UI/CardUI/CardSelectionUI.cs)).
- **Tile rarity table.** Common/Rare/Epic/Legendary starts at 60/25/12/3. Each MutationLuck tier of 0.0333 moves one row; the last row is 3/7/42/48 — [CardSelectionUI.cs:264-298](Assets/Scripts/UI/CardUI/CardSelectionUI.cs). Kart Sezgisi's +0.2 reaches row 6 (10/18/42/30) **[calc]**.
- **Tile upgrades.** Tile level goes up to 3, and each level adds +25 % to the rolled value. Level 3 is ×1.75 of the roll — [GroundCell.cs:69-99](Assets/Scripts/Plants/GroundCell.cs). An upgrade card adds 1 level (Common/Rare), 2 (Epic) or 3 (Legendary) (:75).
- **Base-power cards.** These are global MorePct cards on HarvestDamage, attack interval (negative), spawn time (negative), all resources or XP. Size is 0.02 / 0.04 / 0.07 / 0.10 % (Common/Rare/Epic/Legendary) — [CardSelectionUI.cs:301-334](Assets/Scripts/UI/CardUI/CardSelectionUI.cs), [RunBalance_AlphaDengeV1.asset:37-42](Assets/ScriptableObjects/Balance/AlphaDengeV1/RunBalance_AlphaDengeV1.asset), [BasePowerCardRules.cs:6-16](Assets/Scripts/Stats/BasePowerCardRules.cs).
  - Damage, XP and resource cards are **summed into one MorePct group** — [BasePowerCardRules.cs:18-24](Assets/Scripts/Stats/BasePowerCardRules.cs), [StatManager.cs:102-121](Assets/Scripts/Managers/StatManager.cs).
  - Interval and spawn cards stay multiplicative per card (BasePowerCardRules.cs:26-27).
  - The interval card is hidden once the interval stat is ≤ 0.1 s ([CardSelectionUI.cs:316-317](Assets/Scripts/UI/CardUI/CardSelectionUI.cs)).
  - Bot runs take 29-89 base cards per completed run ([.txt](Docs/ErkenTempoV1/olcum/BalanceRuns_erkenUzunA.txt) lines 3-9). 89 legendary cards would give at most about +8.9 % **[calc]**.
- **Skip reward.** Skipping gives resources: base 2/4/7/10 × (1 + 0.1 × round) — [CardSelectionUI.cs:45-51, 481-495](Assets/Scripts/UI/CardUI/CardSelectionUI.cs).

Tile card table. Ranges are the rolls per card; level 3 multiplies by 1.75. All tiles are **local** to the planter that stands on them: their modifiers enter that planter's `localModifiers` — [PlanterBrain.cs:128-150](Assets/Scripts/Planters/PlanterBrain.cs).

| Tile type | Stat · op | Common / Rare / Epic / Legendary roll | Combine rule | Unlock |
|---|---|---|---|---|
| Fertile | PlantSpawnRate · MorePct | −0.10..−0.15 / −0.18..−0.25 / −0.28..−0.38 / −0.40..−0.55 | ×(1+v) per cell. The part below the 0.5 s floor turns into rarity (see 0.6). | open |
| Water | XPGain · AddPct | +0.15..0.25 / 0.30..0.45 / 0.50..0.70 / 0.80..1.20 | additive with tree XP | open |
| Crystal | RareSpawnChance · Flat | +10..15 / 18..28 / 30..45 / 50..70 | additive; total clamped to 95 | open |
| **Energy** | **HarvestScoreMultiplier · AddPct** | **+0.20..0.30 / 0.40..0.55 / 0.65..0.85 / 1.00..1.50** | **additive with Hasat Rekoru, no cap** | open |
| Damage | PlanterDamageMultiplier · AddPct | +0.05..0.10 / 0.10..0.15 / 0.15..0.20 / 0.20..0.30 | direct hits on this planter's plants only | open |
| Explosive | ExplosionChance · Flat | 0.20..0.29 / 0.30..0.44 / 0.45..0.60 / 0.70..0.90 | additive, ≤ 1 | start-granted |
| Electric | ElectricChance · Flat | 0.12..0.18 / 0.20..0.28 / 0.30..0.40 / 0.45..0.60 | additive, ≤ 1 | start-granted |
| Tornado | TornadoChance · Flat | 0.10..0.29 / 0.30..0.59 / 0.60..0.84 / 0.85..1.0 | additive, ≤ 1 | tree 30 Fe |
| Boomerang | BoomerangChance · Flat | 0.12..0.18 / 0.20..0.28 / 0.30..0.40 / 0.45..0.60 | additive, ≤ 1 | tree 40 Fe |
| Duplicate | DuplicateChance · Flat | 0.15..0.25 / 0.30..0.40 / 0.45..0.60 / 0.70..0.90 | doubles **resources only**, not score or XP ([PlantResource.cs:49-60](Assets/Scripts/Plants/PlantResource.cs)) | tree 25 Fe |

Source: `Assets/ScriptableObjects/GridModifiers/<Type>/<Type>-<Rarity>.asset`, `modifierRanges`. For example [Energy-Legendary.asset:24-25](Assets/ScriptableObjects/GridModifiers/Energy/Energy-Legendary.asset) is 1..1.5, [Crystal-Legendary.asset:24-25](Assets/ScriptableObjects/GridModifiers/Crystal/Crystal-Legendary.asset) is 50..70 and [Fertile-Legendary.asset:24-25](Assets/ScriptableObjects/GridModifiers/Fertile/Fertile-Legendary.asset) is −0.40..−0.55. Bot completed runs place 121 tile cards plus 177-192 upgrades ([.txt](Docs/ErkenTempoV1/olcum/BalanceRuns_erkenUzunA.txt) lines 3-9). That means the full 11×11 grid is tiled and most tiles are upgraded.

#### 0.4 Resonance: in-run, per planter
- Counts are per planter. The tile types under that planter's own cells are counted, so a 2×3 planter can reach 4+ of one type and a 1×1 planter can never reach 2 — [PlanterBrain.cs:128-150](Assets/Scripts/Planters/PlanterBrain.cs).
- Only the highest met tier of each rule is used — [ResonanceManager.cs:49-55](Assets/Scripts/Managers/ResonanceManager.cs).
- In the modifier path, rules that hit the same stat and operation merge with **max**, or with **min** for spawn: "strongest wins" — [ResonanceManager.cs:88-99](Assets/Scripts/Managers/ResonanceManager.cs).
- In the score path, `Multiplier` takes the max over Şöhret and Değerli Hasat (the latter for Rare and above) — [ResonanceManager.cs:101-112](Assets/Scripts/Managers/ResonanceManager.cs).
- In the behaviour path, `BehaviorMultiplier` takes a max — [ResonanceManager.cs:123-131](Assets/Scripts/Managers/ResonanceManager.cs).
- [Docs/SimpleResonance.md:24](Docs/SimpleResonance.md) states the same rule: Şöhret ×2 plus Değerli ×3 gives ×3, not ×6.

| Rule (ResonanceRules.asset line) | Needs | Effect by tier | Stat path |
|---|---|---|---|
| Odak (:16) | 2 / 3 / 4 Damage | PlanterDamageMultiplier ×1.5 / ×2 / ×3 (MorePct) | direct hits on that planter |
| Şöhret (:46) | 2 / 3 / 4 Energy | HarvestScoreMultiplier ×1.5 / ×2 / ×3 | score (max) |
| Değerli Hasat (:189) | 2 Energy + 1 Crystal | Rare+ score ×3 | score (max with Şöhret) |
| Kristal Bahçe (:136) | 2 / 3 / 4 Crystal | RareSpawnChance +10 / +20 / +35 (Flat) | rarity (max with Nadir Fidanlık) |
| Nadir Fidanlık (:237) | 2 Crystal + 1 Fertile | RareSpawnChance +25 and spawn ×0.85 | rarity / production |
| Bilgelik (:106) | 2 / 3 / 4 Water | XP ×1.5 / ×2 / ×3 | XP (max) |
| Elektrik Bilgisi (:221) | 2 Water + 1 Electric | electric-kill XP ×10 | XP |
| Bolluk (:76) / Verimli Toprak (:205) | 2-4 Duplicate (+ Fertile) | resources ×1.25 / ×1.5 / ×2 · ×2 | resources |
| Güçlendirilmiş Hasat (:166) | 1 / 2 Damage + any behaviour tile | behaviour damage ×1.5 / ×2 | behaviour (max) |

Source: [Assets/Resources/ResonanceRules.asset](Assets/Resources/ResonanceRules.asset) (tiers and effects under each rule).

#### 0.5 Boss ("Sınama") rewards: in-run, one per Sınama, staged pool
- **Calendar.** There are 15 Sınama rounds: R3, 6, 10, 13, 16, 20, 23, 26, 30, 33, 36, 40, 43, 46, 50 — [Run50_GecOyunV1.asset:29-73](Assets/ScriptableObjects/RunProfiles/Run50_GecOyunV1.asset). Each offers 3 choices.
- **Stages.** Erken from R1, Orta from R12 (first offered R13), Güçlü from R22 (first offered R23). Stage distance weights are 1 / 0.6 / 0.35, with a reserved current-stage slot — [BossRewardPool_GecOyunV1.asset:17-91](Assets/ScriptableObjects/BossRewards/GecOyunV1/BossRewardPool_GecOyunV1.asset).
- **Reward round fields are ignored.** In a staged pool, a reward's own `minRound` / `maxRound` are **not read** — [BossRewardPoolSO.cs:8-9](Assets/Scripts/ScriptableObjects/BossRewardPoolSO.cs), [BossRewardManager.cs:270](Assets/Scripts/Managers/BossRewardManager.cs).
- **Stacking.** Stat modifiers are re-added per stack. Since each is MorePct, stacks multiply. `direct`, `behavior` and `rareDirect` multiply per stack — [BossRewardManager.cs:561, 587-592](Assets/Scripts/Managers/BossRewardManager.cs).
- **Scope.** Rewards are cleared on new run or menu. They are never written to meta save (comment at [BossRewardManager.cs:23](Assets/Scripts/Managers/BossRewardManager.cs)).

| Reward (stage) | Effect per stack | Max stacks → max | Combine rule | Source |
|---|---|---|---|---|
| Keskin Bıçak (E) | direct damage ×1.25 | 3 → ×1.953 | multiplies `RunPower.DirectDamage` | [KeskinBicak_V1.asset:21,25](Assets/ScriptableObjects/BossRewards/DengeV1/KeskinBicak_V1.asset) |
| Hızlı Bilek (E) | attack interval ×0.85 (MorePct −0.15) | 3 → ×0.614 | multiplicative | [HizliBilek_V1.asset:24,29](Assets/ScriptableObjects/BossRewards/DengeV1/HizliBilek_V1.asset) |
| Bereketli Toprak (E) | spawn interval ×0.85 | 3 → ×0.614; offered only if field fill < threshold (cond 3) | multiplicative | BereketliToprak_V1.asset |
| Nadir Tohum (E) | RareSpawnChance +10 (Flat, Planter) | 3 → +30 | additive into rarity, ≤ 95 | [NadirTohum_V1.asset:24,29](Assets/ScriptableObjects/BossRewards/DengeV1/NadirTohum_V1.asset) |
| Bilgi Filizi (E) | XP ×1.25 | 2 → ×1.5625 | multiplicative | BilgiFilizi_V1.asset |
| Elektrik Anteni (E) | placed antenna: reach 3, every 2.5 s, 0.6 × harvest damage | 1 | Reward damage type | [ElektrikAnteniEffect_G1.asset](Assets/ScriptableObjects/RunEffects/GecOyunV1/ElektrikAnteniEffect_G1.asset) |
| Hilal Darbesi (E) | crescent every 6 attacks, 4 steps, 0.8 × harvest damage | 1 | Reward damage | [HilalDarbesiEffect_G1.asset](Assets/ScriptableObjects/RunEffects/GecOyunV1/HilalDarbesiEffect_G1.asset) |
| Kıvılcım (O) | all 4 behaviour chances ×1.35 | 3 → ×2.46 | MorePct, then clamped ≤ 1 | [Kivilcim_V1.asset:24-41](Assets/ScriptableObjects/BossRewards/DengeV1/Kivilcim_V1.asset) |
| Ağır Darbe (O) | CritMultiplier +0.75 | 2 → +1.5 | flat | [AgirDarbe_V1.asset:24,29](Assets/ScriptableObjects/BossRewards/DengeV1/AgirDarbe_V1.asset) |
| Kritik Göz (O) | CritChance +0.12 | 3 → +0.36 | flat, ≤ 1 | [KritikGoz_V1.asset:24,29](Assets/ScriptableObjects/BossRewards/DengeV1/KritikGoz_V1.asset) |
| Altın Hedef (O) | direct damage ×1.5 vs Rare+ plants | 2 → ×2.25 | per-rarity factor in DirectDamage | [AltinHedef_V1.asset:22,25](Assets/ScriptableObjects/BossRewards/DengeV1/AltinHedef_V1.asset) |
| Yıkım Gücü (O) | behaviour damage ×1.3 | 3 → ×2.197 | `RunPower.Behavior` | [YikimGucu_V1.asset:24-25](Assets/ScriptableObjects/BossRewards/DengeV1/YikimGucu_V1.asset) |
| İletken Hat, Büyüyen Ay, Kritik Ark, Hasat Yankısı, Taşan Hasar (O) | reward-damage mechanics: 0.45 / +0.25 per growth / 0.3 / 0.5 / 0.5 of base or overkill | 1 each | Reward damage type: no planter bonus, no behaviour trigger ([DamageType.cs:9-12](Assets/Scripts/Enums/DamageType.cs)) | `Assets/ScriptableObjects/RunEffects/GecOyunV1/*.asset` |
| Nadir Reaktör (O) | after a Rare+ direct harvest, behaviour chances ×1.25 for 4 s | 1 | temporary MorePct | [NadirReaktorEffect_G1.asset](Assets/ScriptableObjects/RunEffects/GecOyunV1/NadirReaktorEffect_G1.asset), [RareReactorEffectSO.cs:5-13](Assets/Scripts/RunEffects/Effects/RareReactorEffectSO.cs) |
| Açgözlü Hasat (O) | ≥ 3 direct harvests in one attack → next attack direct ×1.5 if it touches ≥ 2 live plants (a single-target hit loses the charge) | 1 | multiplies the attack multiplier | [AcgozluHasatEffect_G1.asset](Assets/ScriptableObjects/RunEffects/GecOyunV1/AcgozluHasatEffect_G1.asset), [GreedyHarvestEffectSO.cs:4-13](Assets/Scripts/RunEffects/Effects/GreedyHarvestEffectSO.cs) |
| Geniş Savuruş (G) | radius ×1.32 | 2 → ×1.742 | MorePct | [GenisSavurus_V1.asset:24,29](Assets/ScriptableObjects/BossRewards/DengeV1/GenisSavurus_V1.asset) |
| Canavar Kesimi (G) | direct ×1.6 | 1 | multiplicative | [CanavarKesimi_V1.asset:21,25](Assets/ScriptableObjects/BossRewards/DengeV1/CanavarKesimi_V1.asset) |
| Fırtına Bileği (G) | attack interval ×0.7 | 1 | multiplicative | [FirtinaBilegi_V1.asset:24,29](Assets/ScriptableObjects/BossRewards/DengeV1/FirtinaBilegi_V1.asset) |
| Artçı Patlama / Çifte Akım (G) | 2nd explosion / electric wave at 1.0 × first-hit damage | 1 | echo | ArtciPatlama_E1 / CifteAkim_E1.asset |
| Hasat Ritmi (G) ⊕ Zincir Hasat (G) | every 5 direct harvests: next attack ×1.5 damage and ×1.5 radius ⊕ behaviour chain (chance 0.75/0.5, damage 0.75/0.5) | 1, mutually exclusive (`harvest_playstyle`) | per-attack factor ⊕ chain | HasatRitmi_A1, ZincirHasat_A1.asset |
| Bereketli Öğrenim ⊕ Davranışa Adanış (G) | +1 pick per level and direct ×0.8 ⊕ −1 pick and behaviour ×1.5 | 1, exclusive (`secim_hakki_takasi`) | picks and multipliers | BereketliOgrenim_B1, DavranisaAdanis_B1.asset |
| Kapalı Devre, Dolunay, Aşırı Yükleme (G) | reward-damage add-ons (0.6 / 0.7 return / 0.5) | 1 | Reward damage | RunEffects/GecOyunV1 |

The pool has **no score-multiplier reward**. `KritikPatlama_G1.asset` exists but is not listed in the GecOyunV1 pool, so it appears unused.

#### 0.6 Planters (shop), production and rarity tables: in-run
- **Prices** ([GrassPlanter *.asset](Assets/ScriptableObjects/Planters), lines 49-50): 1×1 20 G; 1×2 40 G; 1×3 70 G (after its unlock); 2×2 25 Fe; 2×3 20 St. The balance set's `planterPrices` is empty ([RunBalance_AlphaDengeV1.asset:36](Assets/ScriptableObjects/Balance/AlphaDengeV1/RunBalance_AlphaDengeV1.asset)), so asset prices apply, times the start-option price factor — [RunBalanceSO.cs:158-176](Assets/Scripts/ScriptableObjects/RunBalanceSO.cs). Selling refunds 50 % — [PlanterBrain.cs:250](Assets/Scripts/Planters/PlanterBrain.cs). Starting gold is 80 ([Run50_GecOyunV1.asset:77](Assets/ScriptableObjects/RunProfiles/Run50_GecOyunV1.asset)).
- **One spawner per cell.** Each planter cell is a spawner that holds at most one plant. Its timer restarts on harvest — [PlantSpawner.cs:92-117, 188-196](Assets/Scripts/Planters/PlantSpawner.cs).
- **Spawn interval** = `max(0.5, PlantSpawnRate_final) / tempo × eventMult × fieldMult / bountySpeed` — [PlantSpawner.cs:119-136](Assets/Scripts/Planters/PlantSpawner.cs). The base is 8 s; tree (×0.8 × ×0.8) gives 5.12 s **[calc]**; Fertile tiles, Bereketli Toprak and Nadir Fidanlık reduce it further.
- **Spawn overflow becomes rarity.** When the raw interval is below 0.5 s, `RareSpawnChance += 70 · ln(0.5 / raw)` — [StatCalculator.cs:9-15](Assets/Scripts/Stats/StatCalculator.cs), [PlanterBrain.cs:207-209, 216-222](Assets/Scripts/Planters/PlanterBrain.cs).
- **Rarity roll.** Non-Common weights scale by `1 + RSC/100 × {1, 1.5, 2, 3}` for Uncommon / Rare / Epic / Legendary — [PlantSpawner.cs:198-238](Assets/Scripts/Planters/PlantSpawner.cs).
- **Spawn tables (Common/Uncommon/Rare/Epic/Legendary weights)** and the expected base score at RSC = 0 → RSC = 95 **[calc]** with values 1/3/10/30/100:

| Planter | Spawn table weights | Expected base score at RSC 0 → 95 |
|---|---|---|
| 1×1 | 60/25/12/3/0 | 3.45 → 5.17 |
| 1×2 | 78/18/4/0/0 | 1.72 → 2.28 |
| 1×3 | 35/30/22/10/3 | 9.45 → 14.78 |
| 2×2 | 55/27/13/4/1 | 4.86 → 8.16 |
| 2×3 | 40/25/20/12/3 | 9.75 → 15.63 |

Spawn tables: `spawnTable` in each [GrassPlanter asset](Assets/ScriptableObjects/Planters).
- **Planter scope.** Modifiers can be scoped to planter sizes (1x1 … 2x3). Unscoped modifiers apply to all planters, and scoped modifiers never reach player stats — [PlanterScope.cs:19-40](Assets/Scripts/Stats/PlanterScope.cs), [StatCalculator.cs:17-40, 121](Assets/Scripts/Stats/StatCalculator.cs). In GecOyunV1 the only scoped data is Fidelerin Ustası's spawn bonus (1x1 + 1x2) and its 2x3 price factor (see 0.7).
- **Plant HP.** Common HP follows anchors: R1 20, R10 31, R25 99, R50 627, interpolated. Rarity multiplies HP by 1/1.5/2/2.5/3 — [PlantHealth_AlphaDengeV1.asset:16-44](Assets/ScriptableObjects/Balance/AlphaDengeV1/PlantHealth_AlphaDengeV1.asset).

#### 0.7 Start loadout: the only meta-gated levers
- **Meta scope.** The start loadout is persistent only in the sense that options unlock through quests stored in MetaSave ([StartOptionSO.cs:24-25, 80](Assets/Scripts/ScriptableObjects/StartOptionSO.cs), [MetaSave.cs](Assets/Scripts/Managers/MetaSave.cs)). The effects themselves are in-run.
- **How the effects combine.** `direct`, `resource` and `score` are run-wide static factors — [StartLoadoutManager.cs:27-36](Assets/Scripts/Managers/StartLoadoutManager.cs). The score factor is applied last with fractional carry — [HarvestScoreManager.cs:26-30](Assets/Scripts/Managers/HarvestScoreManager.cs).

| Option (quest) | Effect | Source |
|---|---|---|
| Bahçıvan / Standart (open) | neutral | Farmers/Bahcivan.asset, Scythes/Standart.asset |
| Tüccar (HarvestTotal1000) | resources ×1.25, **score ×0.9** | Farmers/Tuccar.asset |
| Seçici Yetiştirici (LegendaryTotal150) | RareSpawnChance +15 (Planter Flat), spawn interval ×1.15 | Farmers/SeciciYetistirici.asset |
| Âlim (LevelsTotal150) | XP ×1.3, resources ×0.85 | Farmers/Alim.asset |
| Elektrikçi (ElectricTotal600) | gold −20, Electric unlocked (already granted by the profile) | Farmers/Elektrikci.asset |
| Fidelerin Ustası (SmallPlanters30) | spawn ×0.8 on 1×1 and 1×2; 2×3 price ×1.5 | Farmers/FidelerinUstasi.asset |
| Kâşif (ReachRound35) | planter price ×1.2; Grid Genişleme I tier 1 free | Farmers/Kasif.asset |
| Gözü Kara (WinRun) | +1 Sınama choice; Sınama target ×1.2 | Farmers/GozuKara.asset |
| Dar Kesim (DirectTotal2000) | radius ×0.75; direct ×1.4 | Scythes/DarKesim.asset |
| Geniş Orak (NineInOne) | radius ×1.2; direct ×0.8 | Scythes/GenisOrak.asset |
| Seri Orak (AttacksTotal2500) | attack interval ×0.8; direct ×0.8 | Scythes/SeriOrak.asset |

All option assets live in [Assets/ScriptableObjects/StartOptions/](Assets/ScriptableObjects/StartOptions). The specialization system is off: `specializationAfterSegment: 0` ([Run50_GecOyunV1.asset:22](Assets/ScriptableObjects/RunProfiles/Run50_GecOyunV1.asset)) gives multipliers of 1 ([SpecializationManager.cs:28-30, 86](Assets/Scripts/Managers/SpecializationManager.cs)).

#### 0.8 Behaviours (Davranış) and the behaviour multiplier
- **Triggers.** Behaviours roll only on a **direct** harvest; behaviour kills do not re-trigger unless Zincir Hasat is taken — [DamageType.cs:27-30](Assets/Scripts/Enums/DamageType.cs), [PlanterBrain.cs:413-455](Assets/Scripts/Planters/PlanterBrain.cs).
- **Explosion** hits the 4-neighbours of the planter footprint once — [PlanterBrain.cs:372-408](Assets/Scripts/Planters/PlanterBrain.cs).
- **Moving behaviours.** Tornado and boomerang are each capped at 12 active ([RunBalance_AlphaDengeV1.asset:43](Assets/ScriptableObjects/Balance/AlphaDengeV1/RunBalance_AlphaDengeV1.asset), [MovingBehaviorLimits.cs:12-13](Assets/Scripts/Behaviors/MovingBehaviorLimits.cs)).
- **Behaviour damage** = `round(HarvestDamage_stat × resonanceBehaviour(max ×2) × Specialization(1) × Yıkım Gücü(≤ ×2.197) × Davranışa Adanış(×1.5))` — [RunPower.cs:27](Assets/Scripts/Managers/RunPower.cs), [PlanterBrain.cs:237-241, 345-346](Assets/Scripts/Planters/PlanterBrain.cs). The cap is ×6.59 **[calc]**.
- **Behaviour chance** = Σ tile flats × Kıvılcım 1.35^k × Nadir Reaktör ×1.25 (temporary), clamped ≤ 1.
- **Score effect.** Behaviour harvests score **exactly like direct harvests**. Every plant death calls `GiveReward → AddScore(rarity, planter)` — [PlantResource.cs:28-92](Assets/Scripts/Plants/PlantResource.cs). So behaviours raise harvest/s, never score per harvest.
- **Share of kills.** Non-direct kills are 12.5 % of kills at R10, 55.8 % at R25 and 64.1 % at R50 (median of runs, **[existing CSV, re-aggregated]** from columns `kills`/`direct`).

#### 0.9 XP and level system: in-run, unlimited levels
- **Level costs.** There are 140 authored costs (390 … 150,000), then a linear tail of +5 % of the last cost per level, that is +7,500 XP per level — [Progression_XPV1.asset:18-159](Assets/ScriptableObjects/Balance/XPV1/Progression_XPV1.asset), [ProgressionSO.cs:47-53](Assets/Scripts/ScriptableObjects/ProgressionSO.cs). Bot runs end at level 111-133 ([.txt](Docs/ErkenTempoV1/olcum/BalanceRuns_erkenUzunA.txt)), so they never reach the tail.
- **XP per harvest** = `plant.xpAmount (20 for every plant) × planterXP × max(resonance XP, electric source) × rarityXp (1 / 1.5 / 2 / 2.5 / 3)` — [PlantResource.cs:38-41](Assets/Scripts/Plants/PlantResource.cs), [PlanterBrain.cs:229-230](Assets/Scripts/Planters/PlanterBrain.cs), [RunBalance_AlphaDengeV1.asset:19-24](Assets/ScriptableObjects/Balance/AlphaDengeV1/RunBalance_AlphaDengeV1.asset). Plant xpAmount is in `Assets/ScriptableObjects/Plants/*.asset`.
- **Level value.** Levels themselves add no stat. Each level is 3 card picks, and once the grid is full and all tiles are at level 3, the picks only produce 0.02-0.1 % base-power cards.

#### 0.10 Field events (kapris)
- From **R26**: every Sınama draws Diken Kuşatması, İstilacı Filiz or Aşılı Kabuk. Normal rounds have a 50 % chance of Gezgin Bereket — [FieldEventPlan_GecOyunV1.asset:15-24](Assets/ScriptableObjects/FieldEvents/GecOyunV1/FieldEventPlan_GecOyunV1.asset).
- **Power effects:**
  - Diken Kuşatması blocks spawn in a zone (≤ 40 % of production, :37);
  - Aşılı Kabuk blocks a zone (≤ 60 %, :59);
  - İstilacı Filiz multiplies spawn interval by 1.6 (:50);
  - Gezgin Bereket doubles spawn speed in its zone ([WanderingBountyEvent.cs:20](Assets/Scripts/FieldEvents/WanderingBountyEvent.cs)) and doubles resources and XP there, **not score** ([PlantResource.cs:72-78](Assets/Scripts/Plants/PlantResource.cs)).
- The segment-event list of the profile is empty (`events: []`, [Run50_GecOyunV1.asset:21](Assets/ScriptableObjects/RunProfiles/Run50_GecOyunV1.asset)).

### Inferences
- **[inference]** For a "single power line", the natural axes are:
  1. attack cadence (1/interval);
  2. targets per attack, set by radius geometry and planter density;
  3. kill certainty (damage ÷ HP);
  4. production (cells ÷ spawn interval);
  5. score per harvest = rarity mix × planter score multiplier × resonance.

  Every lever above maps to exactly one of these, except behaviours and reward effects. Those add harvests on axes 2 and 3 through extra damage events.
- **[inference]** Planter choice is a hidden score lever. Swapping a 1×2 (1.72 expected base) for a 2×3 (9.75) is ×5.7 per harvest before any multiplier, and the planter-unlock nodes cost only 30-200 G.

### Gaps
- `targetRounds` on tree nodes: I found no gameplay reader in SkillTreeManager. The bot policy may use it; I did not trace all of BalanceRunMeasurement.
- Exact per-hit formulas of each reward effect (Büyüyen Ay, Kritik Ark, İletken Hat, Kapalı Devre, Dolunay, Aşırı Yükleme) were read only from asset numbers and header comments, not traced line by line.
- The Sınama boss rules (Don, Sert Kabuk, Sis in `BossPool_DengeV1`) are difficulty, not power, levers. I did not inventory them.

---

## Q1. Which levers multiply each other in the actual score formula? (formula chain as implemented)

### Takeaway
Score per harvest is: rarity base value × player score multiplier × planter score multiplier × max-resonance × start-loadout factor. Integer rounding happens before the start-loadout factor.
- The player multiplier is **constant 1.0** in GecOyunV1.
- The planter multiplier is a single **additive** bucket: 1 + Hasat Rekoru + Σ Energy tiles.
- So the only true multiplicative partners of score per harvest are rarity (planter table × RareSpawnChance), the additive planter bucket, and one resonance factor (≤ ×3).
- Harvest/s multiplies with all of that, and is itself the product of cadence × targets × kill rate, limited by production.

### Cited Findings
**Score per harvest** (one plant death):
1. Every death, of any damage type, calls `HarvestScoreManager.AddScore(rarity, planter)` — [PlantResource.cs:92](Assets/Scripts/Plants/PlantResource.cs).
2. `base_r` = 1 / 3 / 10 / 30 / 100 for Common / Uncommon / Rare / Epic / Legendary — [HarvestScoreManager.cs:44-55](Assets/Scripts/Managers/HarvestScoreManager.cs).
3. `P` = `StatManager.GetFinalStat(HarvestScoreMultiplier, Player)` — [HarvestScoreManager.cs:21-24](Assets/Scripts/Managers/HarvestScoreManager.cs). In GecOyunV1 this is **1.0**. The core base is 1 ([CoreStat_DengeV1.asset:38-39](Assets/ScriptableObjects/Balance/CoreStat_DengeV1.asset)), and no active tree node, tile, boss reward or start option adds a Player- or All-target HarvestScoreMultiplier modifier (asset grep; the only Player-target one is the unused `Harvest Prestige.asset`).
4. `Q` = `planter.GetHarvestScore(rarity)` = `ForPlanter(HarvestScoreMultiplier, globals without All-target, tiles) × ResonanceManager.Multiplier(score, rarity)` — [PlanterBrain.cs:232-233](Assets/Scripts/Planters/PlanterBrain.cs). The planter base is the default 1 ([StatDefaults.cs:45-46](Assets/Scripts/Stats/StatDefaults.cs)), so `ForPlanter` = `1 × (1 + Hasat Rekoru AddPct (≤ 1.0) + Σ Energy AddPct of this planter's cells)` ([StatCalculator.cs:85-89](Assets/Scripts/Stats/StatCalculator.cs)). The resonance factor is `max(1, Şöhret 1.5/2/3, Değerli Hasat 3 if rarity ≥ Rare)` ([ResonanceManager.cs:101-112](Assets/Scripts/Managers/ResonanceManager.cs)).
5. `award = round_half_even(base_r × P × Q)` with a minimum of 0 — [HarvestScoreManager.cs:41-42](Assets/Scripts/Managers/HarvestScoreManager.cs), [NumericSafety.cs:48-55](Assets/Scripts/Stats/NumericSafety.cs).
6. `final = StartLoadout.ScaleScore(award)` (Tüccar ×0.9 with carry), then `EarlyTempo.ScaleScore` (×1 in this profile) — [HarvestScoreManager.cs:30](Assets/Scripts/Managers/HarvestScoreManager.cs) (working tree), [StartLoadoutManager.cs:32](Assets/Scripts/Managers/StartLoadoutManager.cs).

Plant rarity, which drives the dominant term `E[base_r]`, is rolled by `PlantSpawner.RollPlant`. The inputs are the planter spawn table and the planter's RareSpawnChance: Crystal tile flats, Nadir Filizler (+12), Nadir Tohum (+10/stack), Seçici Yetiştirici (+15), Kristal Bahçe or Nadir Fidanlık (max one), and spawn overflow. The total is clamped to 95 — [PlantSpawner.cs:198-238](Assets/Scripts/Planters/PlantSpawner.cs), [PlanterBrain.cs:203-209](Assets/Scripts/Planters/PlanterBrain.cs), [StatCalculator.cs:173-174](Assets/Scripts/Stats/StatCalculator.cs).

**Harvest per second** (as implemented):
- **Attack cadence** = `1 / (max(stat AttackSpeed, 0.1) / tempo)`, with tempo = 1 here — [PlayerController.cs:75, 88-100](Assets/Scripts/Player/PlayerController.cs), [RoundManager.cs:73](Assets/Scripts/Managers/RoundManager.cs).
  - The interval stat is `3.0 × Π(1 + MorePct_i)`.
  - Sources: Hızlı Eller ×0.720, Akıcı Kesim ×0.750, Hızlı Bilek 0.85^k (k ≤ 3), Fırtına Bileği ×0.7, Seri Orak ×0.8 and base-power cards ×0.999.. each.
- **Targets per attack.** These are cells whose square touches the circle of radius `AreaRadius × rhythmRadius` — [PlayerController.cs:175-205](Assets/Scripts/Player/PlayerController.cs), [GridSystem.cs:79-90](Assets/Scripts/Grid/GridSystem.cs), [HarvestArea.cs:17-21](Assets/Scripts/Grid/HarvestArea.cs).
  - Radius = `0.9 × (1 + 0.35 + 0.50) × 1.32^k (k ≤ 2) × scythe (0.75 / 1.2)`.
  - Best-aim cell counts at cell size 2, using HarvestArea.BestCells **[calc]** (BestCells samples only 3 aim points: centre, edge midpoint, corner, so it is a lower bound, not an exhaustive optimum: [HarvestArea.cs:5, 23-40](Assets/Scripts/Grid/HarvestArea.cs)): radius < 1.0 → 4; 1.0-1.41 → 6; 1.42-1.99 → 9; 2.0-2.82 → 12; 2.83-3.16 → 16; 3.17-3.99 → 21.
- **Kill per hit.** A plant dies if the damage reaches its HP. Direct damage per target is:
  - `round(HarvestDamage_stat × U(0.85, 1.15) × Spec(1) × scythe direct × boss direct × rareDirect(rarity) × (rhythm × Açgözlü))` — [RunPower.cs:23-25](Assets/Scripts/Managers/RunPower.cs), [PlayerController.cs:212, 234](Assets/Scripts/Player/PlayerController.cs);
  - then × CritMultiplier on a crit — [PlayerController.cs:239-244](Assets/Scripts/Player/PlayerController.cs);
  - then × the planter's PlanterDamageMultiplier (Damage tiles AddPct × Odak max ×3) — [PlantHealth.cs:149-155](Assets/Scripts/Plants/PlantHealth.cs).
  - HarvestDamage_stat = `(10 + Flat ≤ 56) × (1 + AddPct ≤ 1.4) × base-power group`.
- **Production ceiling.** At most one plant per cell. A new plant appears after the spawn interval (≥ 0.5 s) following each harvest — [PlantSpawner.cs:97-117, 119-136, 188-196](Assets/Scripts/Planters/PlantSpawner.cs). Planter count is limited by grid size (9 → 121 cells) and by currency.
- **Extra harvests** come from behaviours (chance per direct harvest), chains, echoes and Reward-damage effects. They multiply harvests, not value.

**Multiplicative partners overall:** score/s ≈ (attacks/s × live targets per attack × P(kill) + behaviour and reward kills) × E[base_r | planter mix, RSC] × (1 + HR + ΣEnergy) × resonance × loadout. Inside each factor, sources add (AddPct/Flat) or multiply (MorePct and static multipliers) as listed in Q0.

### Inferences
- **[inference]** Because `P` = 1 and the planter bucket is additive, the "direct score multiplier" axis is weak per pick. Hasat Rekoru's +1.0 dilutes with Energy tiles; it does not compound with them.
  - The only compounding score factor is resonance, ×1.5 to ×3, but only one per planter and only for planters with ≥ 2 Energy cells (or Energy + Crystal).
  - A single 2×3 planter with 6 legendary L3 Energy tiles would reach 1 + 1.0 + 6 × 2.625 = 17.75, × 3 resonance = ×53 **[calc]**. Energy is the uncapped, buildable score lever, and the bot does not chase it (see Q4).
- **[inference]** Rounding half to even quantizes low-value harvests. A Common (base 1) gains nothing from a planter multiplier below 1.5; at 1.5 it rounds to 2; at 2.5 it also rounds to 2. Multipliers matter mostly for Rare and above.

### Gaps
- Time-weighted harvest/s cannot be written in closed form. It is a queue between cursor-swept targets and per-cell respawn timers, and depends on the player's aim and movement. The bot CSV `fill`, `hitsPerAttack` and `capacity` columns measure it empirically.

---

## Q2. Where are the hard caps and floors, and which levers hit them first?

### Takeaway
Code clamps exist only for the attack interval (0.1 s), spawn interval (0.5 s), RareSpawnChance (95), crit and behaviour chances (1.0), tile level (3) and picks per level (1-5). The plateaus seen in bot data are reached earlier and come from the **exhaustion of finite sources**:
- attack interval 0.82 s by R33;
- radius 2.90 by R38;
- damage 159.9 by R43;
- Commons one-shot from R18;
- planters 20 from R15 until grid 11 at about R41.

None of these is a code floor.

### Cited Findings

| Cap / floor | Value | Code / data | Practical limit and who hits it |
|---|---|---|---|
| Attack interval (game) | ≥ 0.1 s | [PlayerController.cs:75, 99](Assets/Scripts/Player/PlayerController.cs); Hızlı Bilek not offered at the floor ([BossRewardManager.cs:29, 413](Assets/Scripts/Managers/BossRewardManager.cs)) | Finite sources: 3 × 0.540 (tree) × 0.85² × 0.7 = **0.819 s** **[calc]**, matching the bot plateau of 0.8165 from R35 on (R33 per the report). With 3 Hızlı Bilek stacks: 0.696 s; plus Seri Orak: 0.557 s **[calc]**. Reaching 0.1 s with 0.1 % interval cards would need ~1,700 legendary cards **[calc]**, so in practice 0.1 s is never hit. |
| Attack interval (stat clamp) | ≥ 0.05 | [StatCalculator.cs:160-161](Assets/Scripts/Stats/StatCalculator.cs) | irrelevant (the game floor of 0.1 s is above it) |
| Radius | no max (≥ 0) | [StatCalculator.cs:157-158](Assets/Scripts/Stats/StatCalculator.cs) | Finite sources: 0.9 × 1.85 × 1.32² = **2.901** (bot plateau from R38); ×1.2 with Geniş Orak = 3.48 **[calc]**. Targets step 4 → 6 → 9 → 12 → 16 at radius 1.0 / 1.42 / 2.0 / 2.83 **[calc]**. Bot hits per attack: 6.0 at R20-R25 (radius 1.2-1.37 sits in the 6-cell band), 10.7-11.8 at R45-50 because of field fill. |
| Area "6-target cap" (older docs) | geometric band, not code | [HarvestArea.cs:26-40](Assets/Scripts/Grid/HarvestArea.cs) | Radius 1.0-1.41 gives at most 6 cells at best aim. No code caps the target count. |
| Damage | none (int saturation only) | [StatCalculator.cs:156-158](Assets/Scripts/Stats/StatCalculator.cs), [NumericSafety.cs:39-55](Assets/Scripts/Stats/NumericSafety.cs) | Stat max (10 + 56) × 2.4 = **158.4** **[calc]**; bot 159.9 from R43. **Effective cap is the plant's HP**: excess damage is wasted except through Taşan Hasar. Bot: Commons need 1 hit from R18 (report table, :128-131). |
| Crit chance | ≤ 1.0 | [StatCalculator.cs:163-164](Assets/Scripts/Stats/StatCalculator.cs) | 0.30 + 0.15 + 0.36 = 0.81 max **[calc]**, so it never hits the clamp. |
| Crit multiplier | ≥ 1, no max | [StatCalculator.cs:166-167](Assets/Scripts/Stats/StatCalculator.cs) | 2 + 1.0 + 1.5 = 4.5 max **[calc]** |
| Spawn interval | ≥ 0.5 s | [StatCalculator.cs:7, 170-171](Assets/Scripts/Stats/StatCalculator.cs) | The excess turns into RareSpawnChance via 70·ln (soft overflow). Hit by planters with several L3 Fertile tiles. |
| RareSpawnChance | ≤ 95 | [StatCalculator.cs:173-174](Assets/Scripts/Stats/StatCalculator.cs) | Crystal L3 legendary alone gives 87.5-122.5 per cell **[calc]**, so one tile can hit the cap. The cap bounds the rarity lever at ×1.5-1.6 over each planter's base table (Q0.6 table). |
| Behaviour chances | ≤ 1.0 | [StatCalculator.cs:205-212](Assets/Scripts/Stats/StatCalculator.cs) | Legendary L3 Explosive = 1.2-1.6, so a single tile caps it. |
| Resonance | ×3 max per stat, strongest wins | [ResonanceManager.cs:88-112](Assets/Scripts/Managers/ResonanceManager.cs) | Needs 4 same-type tiles under one planter (2×2, 1×3 counts 3 at most, 2×3 can reach 4+). |
| Tile level | ≤ 3 (×1.75) | [GroundCell.cs:69-75](Assets/Scripts/Plants/GroundCell.cs) | All 121 tiles × 3 levels caps the tile-upgrade lever. Afterwards picks become base-power cards. |
| Grid | 11 × 11 = 121 cells | Grid Genişleme II tier 2 `Set 11` (node asset) | Bot planters stay at 20 from R15 to R40, then 28.5 from R45 (GG II done at median R41) [existing CSV, re-aggregated]. |
| Moving behaviours | 12 active each (+ reward bonus) | [RunBalance_AlphaDengeV1.asset:43](Assets/ScriptableObjects/Balance/AlphaDengeV1/RunBalance_AlphaDengeV1.asset) | – |
| Picks per level | 1-5 | [RunPower.cs:35-37](Assets/Scripts/Managers/RunPower.cs) | base 3; Bereketli Öğrenim gives 4 |
| Boss reward stacks | maxStacks 1-3 per reward | reward assets | 15 Sınama in total, so at most 15 rewards per run |

### Inferences
- **[inference]** Order of exhaustion in the bot data:
  1. Common HP versus damage (R18);
  2. attack cadence (R33);
  3. radius (R38);
  4. damage tree (R43, already useless against Commons);
  5. grid (R41, which lifts planters to 28.5 and is the last structural jump).

  Score per harvest flattens from R35 (Q3). So the "every axis capped by R35-R43" picture comes from tree and reward supply running out, not from clamps.

### Gaps
- The interval plateau being "R33" in the earlier report could not be checked row by row (n = 6 medians at 5-round steps only). My re-aggregation shows 0.995 at R30 and 0.819 at R35.

---

## Q3. Which levers have no cap, and which can still grow after R35?

### Takeaway
Uncapped in code: Energy-tile score AddPct (bounded only by cells under planters), HarvestDamage, crit multiplier, radius, levels and XP, and base-power cards. In practice, after R35 only these keep adding power:
- the last ~10 % of the tree (Ağır Kesim, Kesim Ustalığı, Kart Sezgisi, Hasat Rekoru 4, Nadir Filizler 4, Grid Genişleme II tier 2);
- tile upgrades until all tiles are L3;
- the R41 grid expansion (20 → ~28 planters);
- levels, which after the tiles only buy 0.02-0.1 % cards.

Bot score per harvest grows ×1.09 from R35 to R50 **[existing CSV, re-aggregated]**.

### Cited Findings
- **No upper clamp in code:**
  - HarvestScoreMultiplier (≥ 0 only), HarvestDamage, AreaRadius, CritMultiplier — [StatCalculator.cs:151-217](Assets/Scripts/Stats/StatCalculator.cs);
  - levels (authored table plus a linear tail, no maximum) — [ProgressionSO.cs:47-53](Assets/Scripts/ScriptableObjects/ProgressionSO.cs);
  - base-power cards (offered without limit once tiles are exhausted) — [CardSelectionUI.cs:98-100, 321-334](Assets/Scripts/UI/CardUI/CardSelectionUI.cs).
- **Energy tiles.** They are additive per cell with no cap — PlanterBrain.cs:232, StatCalculator.cs:85-89. The bound is the number of Energy tiles that end up under planters. Tiles land on random cells (ProgressionManager.cs:285), and the planter footprint is at most 6 cells (2×3).
- **Late tree tiers** (bot median completion): Hasat Rekoru-4 R36.5, Nadir Filizler-4 R38, Kesim Ustalığı-4 R39, Grid Genişleme II R41, Ağır Kesim-4 R42 **[existing CSV, re-aggregated, nodes.csv]**.
- **Bot medians R35 → R50:** score per harvest 27.47 → 29.82; rarity-mix base 11.75 → 12.28; residual multiplier 2.24 → 2.45; planters 20 → 28.5; hits per attack 9.44 → 10.7 **[existing CSV, re-aggregated]**.
- **Boss rewards after R35** are still offered at R36, 40, 43, 46 and 50, but the Güçlü stage has no score reward. Most picks are reward-damage add-ons or caps already reached ([BossRewardPool_GecOyunV1.asset:61-91](Assets/ScriptableObjects/BossRewards/GecOyunV1/BossRewardPool_GecOyunV1.asset)).
- **Field events from R26** mostly *reduce* production (block zones, spawn ×1.6). Gezgin Bereket adds production in one zone — Q0.10.

### Inferences
- **[inference]** The only levers that could carry growth past R35 without a redesign are Energy-tile density and resonance under large planters, plus the grid jump. Both depend on random tile placement and planter re-placement, which the bot's policy does not optimize.
- **[inference]** Everything that scales "for free" with level count (picks) turns into near-zero base-power cards once 121 tiles × L3 are reached. That is why level keeps growing (87 → 119) while power is flat.

### Gaps
- No data on how many Energy tiles sit under planters in bot runs. The CSV has `behaviorTiles` but no score-tile column.

---

## Q4. What explains ×8.65 score-per-harvest growth from R10 to R25, when the direct score multiplier explains only ×1.95?

### Takeaway
The existing bot CSV records kills by plant rarity per round. Splitting it shows that **rarity mix explains about ×4.4 and the multiplier part about ×1.7** of the R10 → R25 growth. Medians of per-run ratios: score per harvest ×8.27, rarity-mix base value ×4.38, multiplier residual ×1.69 **[existing CSV, re-aggregated]**.
- The rarity-mix growth comes mostly from the **planter-type shift**. 1×1/1×2 tables give 1.7-3.5 expected base; the 1×3/2×3 tables unlocked at R8-R15 give 9.5-9.8.
- A smaller part comes from RareSpawnChance: Crystal tiles, Nadir Filizler from R18, Nadir Tohum and spawn overflow.
- The "×1.95 direct score multiplier" could not be traced to any CSV column. It may be a mix-up with Keskin Bıçak's ×1.953 *damage* multiplier.

This is inferred from code plus existing data; nothing was measured.

### Cited Findings
**Re-aggregation of [BalanceRuns_erkenUzunA.csv](Docs/ErkenTempoV1/olcum/BalanceRuns_erkenUzunA.csv)** (profile Run50_GecOyunV1, n = 8 to R13, then 6) **[existing CSV, re-aggregated]**:
- Score per harvest = `score / kills`.
- Rarity-mix base = `Σ k_r · {1, 3, 10, 30, 100} / Σ k_r`, using columns `kCommon`…`kLegendary` (written at [BalanceRunMeasurement.cs:1806](Tools/Verification/Editor/BalanceRunMeasurement.cs)).
- Residual = score per harvest ÷ base. The residual contains P × Q × resonance × rounding.

| Round | Score / harvest | Rarity-mix base | Residual | C / U / R / E / L kill share | Planters |
|---|---|---|---|---|---|
| R1 | 1.71 | 1.71 | 1.00 | 79 / 17 / 4 / 0 / 0 % | 2 |
| R10 | 2.34 | 2.34 | 1.03 | 72 / 23 / 8.5 / 0 / 0 % | 12 |
| R15 | 5.84 | 5.42 | 1.09 | 56 / 26 / 12 / 6 / 1.5 % | 20.5 |
| R20 | 13.59 | 9.52 | 1.38 | 41 / 25 / 19 / 12 / 3.1 % | 19.5 |
| R25 | 20.75 | 10.57 | 1.72 | 38 / 26 / 20 / 12 / 3.9 % | 20 |
| R35 | 27.47 | 11.75 | 2.24 | 32 / 26 / 23 / 15 / 3.9 % | 20 |
| R50 | 29.82 | 12.28 | 2.45 | 30 / 28 / 23 / 15 / 4.4 % | 28.5 |

Per-run ratios R10 → R25 (n = 6, medians): score per harvest ×8.27; base ×4.38; residual ×1.69. Run-by-run base ratios are ×3.83-6.94 and residuals ×1.52-2.18. Sub-steps (medians): R10 → R20 base ×3.84, residual ×1.35; R20 → R25 base ×1.18, residual ×1.30. The report's ×8.65 (or ×8.87 as a ratio of medians) is the same quantity, computed differently.

**Code paths and their round-dependent values:**
- **Planter type** (largest contributor) **[inference from data match]**:
  - Expected base per harvest: 1×1 3.45, 1×2 1.72, 2×2 4.86, 1×3 9.45, 2×3 9.75 (Q0.6 table; spawn tables in [GrassPlanter *.asset](Assets/ScriptableObjects/Planters)).
  - Unlock nodes cost 30 / 80 / 200 G ([1×3 Saksı.asset](Assets/ScriptableObjects/Skill%20Tree%20Upgrades/DengeV1)); bot buys them at median R8 / R12 / R15 [nodes.csv].
  - The R10 kill mix (no Epic/Legendary) matches 1×1/1×2. The R25 mix (38/26/20/12/3.9) almost equals the 2×3 table (40/25/20/12/3) and the 1×3 table (35/30/22/10/3).
- **RareSpawnChance** (second contributor):
  - Sources: Crystal tiles +10..70 per cell, ×1.75 at L3 ([Crystal-*.asset](Assets/ScriptableObjects/GridModifiers/Crystal)); Kristal Bahçe +10/20/35 or Nadir Fidanlık +25 (max one); Nadir Filizler up to +12 (bot from R18); Nadir Tohum +10/stack (an Erken-stage reward, taken in all 8 runs per the [.txt](Docs/ErkenTempoV1/olcum/BalanceRuns_erkenUzunA.txt)); spawn overflow 70·ln(0.5/raw) — paths at [PlantSpawner.cs:222-238](Assets/Scripts/Planters/PlantSpawner.cs) and [StatCalculator.cs:14-15](Assets/Scripts/Stats/StatCalculator.cs).
  - Implied effective RSC: an equal 1×3/2×3 mix gives base 9.6 at RSC 0, 10.6 at RSC 10, 12.2 at RSC 30 **[calc]**. The observed 10.57 at R25 and 12.28 at R50 imply an effective RSC of about 10 (R25) and 30 (R50) **[inference]**, so the rarity bonus explains only about ×1.1 (R25) to ×1.25 (R50) of the base. The rest of the ×4.4 is the planter shift.
- **Plant value per round: none.** Base values are fixed (1/3/10/30/100) and plant `rewardAmount`/`xpAmount` do not scale with round ([HarvestScoreManager.cs:44-55](Assets/Scripts/Managers/HarvestScoreManager.cs); plant assets). Round only scales HP ([PlantHealth_AlphaDengeV1.asset:16-44](Assets/ScriptableObjects/Balance/AlphaDengeV1/PlantHealth_AlphaDengeV1.asset)).
- **Residual ×1.03 → ×1.72 (R10 → R25):**
  - Hasat Rekoru: bot starts at R16.5, node 1 done by R20, node 4 by R36.5 [nodes.csv]. Planter AddPct from +0.11 up to +1.0.
  - Energy tiles: local AddPct.
  - Şöhret / Değerli Hasat resonance: max ×1.5-3 on planters with ≥ 2 Energy.
  - Integer rounding. The player term P is 1.0 throughout (Q1).
  - The CSV has no column that separates these.
- **Behaviour multiplier: no effect on score per harvest.** Behaviour kills award the same score as direct kills (PlantResource.cs:92). Behaviours raise kills, and the non-direct kill share rises from 12.5 % (R10) to 55.8 % (R25).
- **Rarity XP weights** (1-3, [RunBalance_AlphaDengeV1.asset:19-24](Assets/ScriptableObjects/Balance/AlphaDengeV1/RunBalance_AlphaDengeV1.asset)) affect XP only, not score.

### Inferences
- **[inference]** The "unexplained ×4.4" in the earlier report is almost all **planter-table rarity**, a structural free lever. A player who buys the 30-200 G planter unlocks and swaps small planters for 1×3/2×3 gets ~×4-5 score per harvest with no card choice involved. Crystal/RSC and resonance add a further ~×1.1-1.3 and ~×1.2-1.7.
- **[inference]** "Pulling back free growth" (the earlier report's proposal) therefore means flattening the planter spawn tables, or moving their rarity into Crystal/resonance. Trimming Hasat Rekoru would not do it.
- **[inference]** The ×1.95 figure may conflate Keskin Bıçak ×1.25³ = ×1.953 (a direct *damage* multiplier, [KeskinBicak_V1.asset:21,25](Assets/ScriptableObjects/BossRewards/DengeV1/KeskinBicak_V1.asset); also listed as "×1,95" in [Docs/Bolum3-5-Run50-DengeV1.md:158](Docs/Bolum3-5-Run50-DengeV1.md)) with a score multiplier. Hasat Rekoru's full tree value is ×2.0 (1 + 1.0). Either could be the source; the residual in the CSV is ×1.69.

### Gaps
- The kill-by-rarity split cannot separate planter-type mix from RareSpawnChance, because the per-round CSV records planter count, not planter types or RSC.
- The residual cannot be split into Hasat Rekoru vs Energy vs resonance vs rounding with existing data.
- Medians of ratios do not multiply exactly: 4.38 × 1.69 = 7.40 vs 8.27.

---

## Q5. Is there existing per-source score logging?

### Takeaway
Partly. The bot CSV already logs per-round **kills by rarity** and **kills by damage type**, plus damage and behaviour multipliers, so rarity mix and behaviour share can be split from existing files. There is **no per-source log of the score multiplier**: no HarvestScoreMultiplier, RareSpawnChance, Energy, resonance or planter-type column. The only per-harvest score trace (`EditorNumericTrace.HarvestScore`) is editor-only, used by Mechanics Test Lab, and reports P and Q as aggregates. `RunPower` logs nothing.

### Cited Findings
- **Per-round CSV header** — [BalanceRunMeasurement.cs:1455-1489](Tools/Verification/Editor/BalanceRunMeasurement.cs):
  - kills by source (`direct, explosion, tornado, boomerang, electric`);
  - kills by rarity (`kCommon…kLegendary`);
  - `score`, `segScore`, `segTarget`, `bossScore`, `bossTarget`;
  - resources, `xp`, `level`, `cards`;
  - `damage`;
  - `directMult` (= Specialization × StartLoadout × boss direct, a *damage* product, :1810) and `behaviorMult` (boss behaviour multiplier);
  - `interval`, `radius`, `reachCells`, `crit`, `critMult`, `attacks`, `hitsPerAttack`;
  - hits-to-kill / one-shot / time-to-kill by rarity;
  - `planters`, `points`, `fill`, `spawnInterval`, `capacity`;
  - tree tiers, `rewards`, `scorePerSec`, `killsPerSec`, chain and echo counters;
  - `xpGlobal`, `levelCost`;
  - EarlyTempo columns `spawnSpeed, harvestValue, statInterval`.

  Row assembly is at [BalanceRunMeasurement.cs:1788-1845](Tools/Verification/Editor/BalanceRunMeasurement.cs).
- **Companion files:** `_nodes.csv` has each tree purchase with round, cost and category; `_rewards.csv` has each Sınama offer and pick; `_final.csv` has per-run totals including card counts by type (`cardTiles, cardUpgrades, cardBase, cardWater, cardXpBase`) — [BalanceRunMeasurement.cs:21, 862-865, 1490-1497](Tools/Verification/Editor/BalanceRunMeasurement.cs).
- **Not recorded anywhere** in the CSV: player or planter HarvestScoreMultiplier; per-planter RareSpawnChance; Energy or Crystal tile counts under planters; active resonances; planter types; score split by rarity or by planter. (Grep of the header; only `xpGlobal` exists as a multiplier snapshot — :1469-1472.)
- **Editor per-harvest trace.** `EditorNumericTrace.HarvestScore(rarity, PlayerMultiplier, PlanterMultiplier, Award, Final, TotalAfter)` is reported from [HarvestScoreManager.cs:32-36](Assets/Scripts/Managers/HarvestScoreManager.cs) and defined at [EditorNumericTrace.cs:79-87](Assets/Scripts/Managers/EditorNumericTrace.cs).
  - PlanterMultiplier is the combined `ForPlanter × resonance`, with no split.
  - It is editor-only and listener-gated (file header :1-5). The only listener found is [MechanicsNumericVerification.cs](Tools/Verification/Editor/MechanicsNumericVerification.cs) (Mechanics Test Lab). BalanceRunMeasurement does not subscribe.
- **RunPower** ([RunPower.cs](Assets/Scripts/Managers/RunPower.cs)) only composes multipliers. Its only counters are Hasat Ritmi `Charges` / `EmpoweredAttacks` (:74-79), which the CSV logs as `rhythmCharges, rhythmAttacks`.

### Inferences
- **[inference]** The smallest change that would close the Q4 gaps: in BalanceRunMeasurement, subscribe to `EditorNumericTrace` or add round columns for
  - mean Q (planter score multiplier) per harvest;
  - mean resonance factor;
  - score by rarity;
  - harvests by planter size;
  - mean RareSpawnChance of harvested plants' planters.

  All inputs already exist at the AddScore call site. Not done here (read-only task).

### Gaps
- I did not check whether `Logs/` holds other CSV sets of GecOyunV1 with extra columns. The `Logs/` directory listing returned no BalanceRuns files.
