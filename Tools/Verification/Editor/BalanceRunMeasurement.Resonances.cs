using System;
using System.IO;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

public static partial class BalanceRunMeasurement
{
    public static void RunResonancePilot() => Begin("rezonansPilot");
    static System.Collections.Generic.IEnumerable<(int seed,string policy,string aim,string label)> SeriesSlots(int batch)
    {
        if (batch < 0 || batch >= 20) throw new ArgumentOutOfRangeException(nameof(batch));
        string[] policies = { "Hasar-alan", "Davranış yönü", "Patlama yolu", "Elektrik yolu", "Rezonans arayan" };
        var seeds = Enumerable.Range(10000, 1000).ToArray();
        var rng = new System.Random(71413);
        for (int last = seeds.Length - 1; last > 0; last--)
        {
            int chosen = rng.Next(last + 1);
            (seeds[chosen], seeds[last]) = (seeds[last], seeds[chosen]);
        }
        for (int j = 0; j < 50; j++)
        {
            int index = batch * 50 + j;
            // Her dilimde 5 politika × 2 imleç × 5 ayrı tohum. Sabit permütasyon, eşli sürüm karşılaştırması için.
            int seed = seeds[index];
            string label = batch < 16 ? "ayar" : "doğrulama";
            bool cursor = j % 10 >= 5;
            yield return (seed, policies[j % 5], cursor ? "gezen" : null, label);
        }
    }

    public static void RunResonanceBatch()
    {
        if (!int.TryParse(Environment.GetEnvironmentVariable("ERIGONE_BATCH"), out int n) || n < 0 || n >= 20)
            throw new ArgumentException("ERIGONE_BATCH must be 0..19");
        Begin($"rezonansSeri_{n:00}");
    }

    public static void CheckResonanceSeries()
    {
        var runs = Enumerable.Range(0,20).SelectMany(i => BuildSet($"rezonansSeri_{i:00}")).ToList();
        if (runs.Count != 1000 || runs.Select(c => c.Seed).Distinct().Count() != 1000 ||
            runs.Any(c => c.MaxRound != 50 || c.NoTargets || c.LabRounds != null) ||
            runs.GroupBy(c => (c.PolicyName, c.Aim)).Count(g => g.Count() == 100) != 10 ||
            runs.Count(c => c.Label.StartsWith("doğrulama", StringComparison.Ordinal)) != 200)
            throw new Exception("Invalid series");
        Debug.Log("ERIGONE 1000 unique starts / 20 batches verified");
        UnityEditor.EditorApplication.Exit(0);
    }

    static void RecordRecipes(int round)
    {
        var plants = Object.FindObjectsByType<PlanterBrain>(FindObjectsSortMode.None)
            .Where(p => p.OccupiedGrids.Count > 0).ToArray();
        string log = $"Logs/BalanceRuns_{setName}_recipes.csv";
        if (round == 1 && runIndex == 0) File.WriteAllText(log, "seed,round,id,planters,active,points\n");
        var lines = new System.Text.StringBuilder();
        foreach (var rule in ResonanceManager.DefaultRules.rules)
        {
            var matches = plants.Where(p => p.ActiveResonances.Any(a => a.id == rule.id)).ToArray();
            lines.AppendLine($"{config.Seed},{round},{rule.id},{plants.Length},{matches.Length},{matches.Sum(p => p.OccupiedGrids.Count)}");
        }
        File.AppendAllText(log, lines.ToString());
    }

    static int Position(GridObject g) => g.GetGridPosition().x * 1000 + g.GetGridPosition().z;

    // Aynı saksıda bir kez açık, bir kez kapalı. Rastgele hasat yapmadan doğuş
    // tablosundaki her türün gerçek ağırlığını PlantSpawner üzerinden al.
    static string ProbeValues(PlanterBrain p)
    {
        var spawner = PlantSpawner.Active.First(s => s.EditorPlanter == p);
        float bonus = p.GetFinalStat(StatType.RareSpawnChance);
        double sum = 0, rare = 0, score = 0;
        foreach (var entry in spawner.EditorData.spawnTable)
        {
            float weight = (float)Call(spawner, "GetAdjustedChance", entry, bonus);
            if (weight <= 0) continue;
            var rarity = entry.plant.rarity;
            sum += weight;
            if (rarity >= PlantRarity.Rare) rare += weight;
            score += weight * HarvestScoreManager.CalculateAward(rarity,
                Stats.GetFinalStat(StatType.HarvestScoreMultiplier, StatTarget.Player), p.GetHarvestScore(rarity));
        }
        if (sum <= 0) throw new Exception("Empty spawn table");
        double[] values = { p.GetFinalStat(StatType.PlanterDamageMultiplier), p.GetHarvestScore(PlantRarity.Common),
            p.GetHarvestScore(PlantRarity.Rare), p.GetFinalStat(StatType.GoldGainMultiplier), p.GetHarvestXP(),
            p.BehaviorDamageMultiplier(DamageType.Electric), ResonanceManager.ElectricXP(p.ActiveResonances),
            p.GetFinalStat(StatType.ElectricChance), rare/sum, spawner.EditorInterval, score/sum };
        return string.Join(",", values.Select(v => N(v,"0.########")));
    }

    // Bir gerçek anlık kayda kontrollü tarifler koy. Tekrarlar arasında konumu döndür.
    // Eşler içinde tüm karolar ve diğer tarifler aynıdır. Kaynak asset asla değiştirilmez.
    static string ProbeResonances()
    {
        var rules = ResonanceManager.DefaultRules.rules;
        var plots = Object.FindObjectsByType<PlanterBrain>(FindObjectsSortMode.None)
            .Where(p => p.OccupiedGrids.Count >= 3).OrderBy(p => p.OccupiedGrids.Min(Position)).ToArray();
        if (plots.Length < rules.Count) throw new Exception("Not enough three-cell plots");
        string arm = lab.Variant == -2 ? "all" : lab.Variant == -1 ? "copy" : rules[lab.Variant].id;
        var log = "Logs/BalanceRuns_rezonansPilot_layout.csv";
        if (lab.Repeat == 0 && lab.Variant == -2) File.WriteAllText(log, "repeat,id,position,size,tiles,coactive\n");
        for (int i = 0; i < rules.Count; i++)
        {
            var rule = rules[i];
            var p = plots[(i + lab.Repeat * 3) % plots.Length];
            var cells = p.OccupiedGrids.OrderBy(Position).ToArray();
            var types = Enumerable.Repeat(rule.tileType, rule.tiers.Min(t => t.requiredCount)).ToList();
            if (rule.requiresSecondary) types.AddRange(Enumerable.Repeat(rule.secondaryType, rule.secondaryCount));
            if (rule.requiresAnyBehavior) types.Add(TileModifierType.Electric);
            if (types.Count > cells.Length) throw new Exception("Recipe too large: " + rule.id);
            for (int j = 0; j < cells.Length; j++)
            {
                var ground = cells[j].GetGroundCellCached();
                if (j >= types.Count) { ground.ApplyModifier(null); continue; }
                var tile = TileAsset(types[j], TileRarity.Rare);
                ground.ApplyModifier(tile, tile.modifierRanges.Select(r => new StatModifier {
                    statType = r.statType, target = r.target, operation = r.operation, value = (r.minValue + r.maxValue) / 2f
                }).ToList());
            }
            p.RefreshTileBuffs();
            var others = p.ActiveResonances.Select(a => a.id).Where(id => id != rule.id).ToArray();
            if (!p.ActiveResonances.Any(a => a.id == rule.id)) throw new Exception("Missing: " + rule.id);
            if (lab.Variant == -2) File.AppendAllText(log, $"{lab.Repeat},{rule.id},{Position(cells[0])},{cells.Length},{string.Join(" ", types)},{string.Join(" ", others)}\n");
            if (lab.Variant != i) continue;
            string on = ProbeValues(p);
            var filtered = Object.Instantiate(p.Rules);
            if (filtered.rules.RemoveAll(r => r.id == rule.id) != 1) throw new Exception("Non-unique rule");
            SetF(p, "resonanceRules", filtered);
            p.RefreshTileBuffs();
            if (!others.SequenceEqual(p.ActiveResonances.Select(a => a.id))) throw new Exception("Incorrect knockout");
            var valuesPath = "Logs/BalanceRuns_rezonansPilot_values.csv";
            if (lab.Repeat == 0 && i == 0) File.WriteAllText(valuesPath,
                "repeat,id,enabled,damage,commonScore,rareScore,gold,xp,behavior,electricXP,electricChance,rareFraction,interval,expectedScore\n");
            File.AppendAllText(valuesPath, $"{lab.Repeat},{rule.id},1,{on}\n{lab.Repeat},{rule.id},0,{ProbeValues(p)}\n");
        }
        return $"LAB {lab.Repeat} {arm}";
    }
}
