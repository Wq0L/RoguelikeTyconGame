using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

public static partial class BalanceRunMeasurement
{
    public static void RunCrystalReactor() => Begin("kristalReaktor");
    static readonly string[] ReactorArms = { "none", "copy", "boss", "high", "highBoss", "low", "lowBoss" };
    const string ReactorLog = "Logs/BalanceRuns_kristalReaktor_effect.csv";
    static readonly Dictionary<int,int> priorDirect = new();
    static RareReactorEffect reactorProbe;
    static int highPos, lowPos, highDirect, lowDirect, highRare, lowRare, directRare, startTriggers;
    static double activeTime, sampleTime;
    static int OriginKey(PlanterBrain p) => p.OccupiedGrids.Min(Position);
    static int StartedBehaviors()
    {
        int count = 0;
        for (int i = (int)DamageType.Explosion; i <= (int)DamageType.Electric; i++)
            count += HarvestBehaviorStats.Triggered((DamageType)i) - HarvestBehaviorStats.Skipped((DamageType)i);
        return count;
    }

    static void ReactorHarvest(PlanterBrain p, PlantRarity rarity, int round)
    {
        if (p == null || p.OccupiedGrids.Count == 0) return;
        int pos = OriginKey(p);
        if (lab == null)
        {
            if (round == 29) priorDirect[pos] = priorDirect.GetValueOrDefault(pos) + 1;
            return;
        }
        bool rare = rarity >= PlantRarity.Rare;
        if (rare) directRare++;
        if (pos == highPos) { highDirect++; if (rare) highRare++; }
        if (pos == lowPos) { lowDirect++; if (rare) lowRare++; }
    }

    // Two equal footprints chosen on the preceding round only. Leave all other planters alone.
    static string SetupReactor()
    {
        var arm = ReactorArms[lab.Variant];
        bool withBoss = arm == "boss" || arm.EndsWith("Boss", StringComparison.Ordinal);
        var plots = Object.FindObjectsByType<PlanterBrain>(FindObjectsSortMode.None)
            .Where(p => p.OccupiedGrids.Count == 6)
            .OrderByDescending(p => priorDirect.GetValueOrDefault(OriginKey(p))).ThenBy(OriginKey).ToArray();
        if (plots.Length < 2 || priorDirect.Count == 0) throw new Exception("Missing R29 history");
        highPos = OriginKey(plots.First()); lowPos = OriginKey(plots.Last());
        var tile = TileAsset(TileModifierType.Crystal, TileRarity.Rare);
        var rolls = tile.modifierRanges.Select(r => new StatModifier { statType = r.statType, target = r.target,
            operation = r.operation, value = (r.minValue + r.maxValue) / 2f }).ToList();
        foreach (var p in new[] { plots.First(), plots.Last() })
        {
            bool on = arm.StartsWith(OriginKey(p) == highPos ? "high" : "low", StringComparison.Ordinal);
            int j = 0;
            foreach (var g in p.OccupiedGrids.OrderBy(Position))
            {
                var ground = g.GetGroundCellCached();
                if (j++ < 2) ground.ApplyModifier(tile, rolls);
                else ground.ApplyModifier(null);
            }
            var rules = Object.Instantiate(p.Rules);
            if (!on) rules.rules.RemoveAll(r => r.id == "crystal-garden");
            SetF(p, "resonanceRules", rules);
            p.RefreshTileBuffs();
            if (p.ActiveResonances.Any(a => a.id == "crystal-garden") != on) throw new Exception("Crystal setup");
        }
        var reward = FindReward(runProfile.bossRewards, "nadir_reaktor");
        if (reward == null || BossRewardManager.Instance.Stacks(reward) > 0 || (withBoss && !Grant(reward)))
            throw new Exception("Reactor unavailable or already owned");
        reactorProbe = RunEffects.Instance.Find<RareReactorEffect>();
        if (withBoss != (reactorProbe != null)) throw new Exception("Reactor setup");
        sampleTime = activeTime = 0;
        highDirect = lowDirect = highRare = lowRare = directRare = 0;
        startTriggers = StartedBehaviors();
        if (lab.Repeat == 0 && lab.Variant == 0)
            File.WriteAllText(ReactorLog, "repeat,arm,highPos,lowPos,prevHigh,prevLow,highDirect,lowDirect,highRare,lowRare,directRare,started,activations,refreshes,activeSec,sampleSec\n");
        return $"LAB {lab.Repeat} {arm}";
    }

    static void SampleReactor()
    {
        sampleTime += Time.deltaTime;
        if (reactorProbe != null && reactorProbe.IsActive) activeTime += Time.deltaTime;
    }

    static void SaveReactor()
    {
        File.AppendAllText(ReactorLog, $"{lab.Repeat},{ReactorArms[lab.Variant]},{highPos},{lowPos}," +
            $"{priorDirect.GetValueOrDefault(highPos)},{priorDirect.GetValueOrDefault(lowPos)},{highDirect},{lowDirect}," +
            $"{highRare},{lowRare},{directRare},{StartedBehaviors()-startTriggers},{reactorProbe?.Activations ?? 0}," +
            $"{reactorProbe?.Refreshes ?? 0},{N(activeTime)},{N(sampleTime)}\n");
    }
}
