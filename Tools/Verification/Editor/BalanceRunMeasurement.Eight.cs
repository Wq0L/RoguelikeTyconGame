using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

public static partial class BalanceRunMeasurement
{
    const string EightSet = "kiranSekiz";
    const string CursorSet = "kiranGezen";
    static bool IsEight => setName == EightSet || setName == CursorSet;
    static string EightLog => $"Logs/BalanceRuns_{setName}_effect.csv";
    public static void RunEightBreaks() => Begin(EightSet);
    public static void RunEightCursor() => Begin(CursorSet);
    static bool EchoCase(int seed) => seed == 10168 || seed == 10652 || seed == 10736;
    static int affected, explosionSources, spentBefore;

    // Same opening and same inventory. Suppress only the payout of a selected recipe,
    // leaving its tiles, coexisting recipes and the bot's placement heuristic intact.
    // Both target effects are read from ActiveResonance.effects on every hit.
    static void PrepareEight(int round)
    {
        int fork = config.Seed == 10652 ? 34 : 27;
        if (round == 1 && runIndex == 0)
            File.WriteAllText(EightLog,"seed,arm,round,fork,recipe,active,explosive,recipeOn,bossOn,greedySpent\n");
        if (round < fork) return;
        bool echo = EchoCase(config.Seed);
        bool recipeOn = config.Label == "both" || config.Label == "recipe";
        bool bossOn = config.Label == "both" || config.Label == "reward";
        string id = echo ? "empowered-harvest" : "precious-harvest";
        affected = explosionSources = 0;
        foreach (var p in Object.FindObjectsByType<PlanterBrain>(FindObjectsSortMode.None))
        {
            if (p.OccupiedGrids.Count == 0) continue;
            var a = p.ActiveResonances.FirstOrDefault(r => r.id == id);
            if (a == null) continue;
            affected++;
            if ((a.behaviorMask & (1 << (int)DamageType.Explosion)) != 0) explosionSources++;
            if (!recipeOn) a.effects = new List<ResonanceEffect>();
        }
        if (round == fork && affected == 0) throw new Exception("Missing recipe at fork " + id);
        if (echo)
        {
            if (round == fork && !BossRewardManager.TryGetEcho(DamageType.Explosion, out _))
                throw new Exception("Missing explosion echo");
            if (!bossOn) SetF(BossRewardManager.Instance, "hasExplosionEcho", false);
            if (BossRewardManager.TryGetEcho(DamageType.Explosion, out _) != bossOn)
                throw new Exception("Unexpected echo state");
        }
        else
        {
            var effect = RunEffects.Instance.Find<GreedyHarvestEffect>();
            if (effect == null) throw new Exception("Missing greedy harvest");
            if (!bossOn && round == fork)
            {
                var copy = Object.Instantiate((GreedyHarvestEffectSO)effect.Data);
                copy.damageMultiplier = 1f;
                typeof(RunEffect).GetProperty("Data").SetValue(effect, copy);
            }
            if ((((GreedyHarvestEffectSO)effect.Data).damageMultiplier > 1f) != bossOn)
                throw new Exception("Unexpected greedy harvest multiplier");
            spentBefore = effect.Spent;
        }
    }

    static void RecordEight(int round)
    {
        int fork = config.Seed == 10652 ? 34 : 27;
        if (round < fork) return;
        bool echo = EchoCase(config.Seed);
        int spent = echo ? 0 : RunEffects.Instance.Find<GreedyHarvestEffect>().Spent - spentBefore;
        string id = echo ? "empowered-harvest" : "precious-harvest";
        int recipeOn = config.Label == "both" || config.Label == "recipe" ? 1 : 0;
        int bossOn = config.Label == "both" || config.Label == "reward" ? 1 : 0;
        File.AppendAllText(EightLog,$"{config.Seed},{config.Label},{round},{fork},{id},{affected},{explosionSources},{recipeOn},{bossOn},{spent}\n");
    }
}
