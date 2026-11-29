using System.Collections.Generic;
using UnityEngine;

public static class StatCalculator
{
    // PlantSpawnRate is a duration: smaller is faster. This floor also applies after resonance.
    public const float MinimumSpawnInterval = 0.5f;

    // Tabanın altına inemeyen üretim hızı boşa gitmez, nadir bitki şansına dönüşür (60 sn → tempo kuralı gibi).
    // Logaritmik: her tile'ın tabanı aşan payı ayrı ayrı sayılır. Tabandaki saksıda Legendary Fertile (−%47,5) ≈ +45,
    // Crystal-Legendary (+60) hep daha güçlü kalır.
    public const float OverflowRarityPerLog = 70f;

    public static float SpawnOverflowRarity(float rawInterval) => rawInterval >= MinimumSpawnInterval ? 0f :
        OverflowRarityPerLog * Mathf.Log(MinimumSpawnInterval / Mathf.Max(1e-4f, rawInterval));

    // subject: hesabın saksısı (Bölüm 3.9, PlanterScope). Varsayılan (saksısız) kapsamlı modifier'ları almaz; kapsamsız her modifier
    // eskisi gibi uygulanır. Saksı statı için ForPlanter kullanılır: taban ve kapsam saksıdan okunur.
    public static float Calculate(
        float baseValue,
        StatType statType,
        StatTarget contextTarget,
        IReadOnlyList<StatModifier> globalModifiers,
        IReadOnlyList<StatModifier> localModifiers,
        bool includeGlobalAll = true,
        PlanterScope subject = PlanterScope.All
    ) => ClampStat(statType, CalculateRaw(baseValue, statType, contextTarget, globalModifiers, localModifiers, includeGlobalAll, subject));

    // Saksı statının tek hesabı (Bölüm 3.9): saksının tabanı (denge setindeki saksıya özel / bütün saksılar değeri dahil) + global +
    // yerel (karo) katkılar, saksının kapsamıyla. Oyun (PlanterBrain), dükkân, simülatör, ekonomi analizörü ve lab bu yoldan hesaplar;
    // böylece kapsam kuralı hiçbir yardımcı hesapta atlanmaz. Rezonans aşaması ayrıdır (çağıran, aynı kapsamla ikinci kez uygular).
    public static float ForPlanter(PlanterSO planter, StatType statType, IReadOnlyList<StatModifier> globalModifiers,
        IReadOnlyList<StatModifier> localModifiers, bool includeGlobalAll = true) =>
        Calculate(planter != null ? planter.GetBaseStat(statType) : StatDefaults.GetDefaultBase(statType), statType, StatTarget.Planter,
            globalModifiers, localModifiers, includeGlobalAll, PlanterScopes.Of(planter));

    public static float ForPlanterRaw(PlanterSO planter, StatType statType, IReadOnlyList<StatModifier> globalModifiers,
        IReadOnlyList<StatModifier> localModifiers, bool includeGlobalAll = true) =>
        CalculateRaw(planter != null ? planter.GetBaseStat(statType) : StatDefaults.GetDefaultBase(statType), statType, StatTarget.Planter,
            globalModifiers, localModifiers, includeGlobalAll, PlanterScopes.Of(planter));

    // Aynı kurallar, sınır uygulanmadan (tabanı aşan üretim hızını ölçmek için).
    public static float CalculateRaw(
        float baseValue,
        StatType statType,
        StatTarget contextTarget,
        IReadOnlyList<StatModifier> globalModifiers,
        IReadOnlyList<StatModifier> localModifiers,
        bool includeGlobalAll = true,
        PlanterScope subject = PlanterScope.All
    )
    {
        float flatBonus = 0f;
        float addPercentBonus = 0f;
        float moreMultiplier = 1f;

        bool hasSetValue = false;
        float setValue = baseValue;

        ApplyModifiers(
            globalModifiers,
            statType,
            contextTarget,
            ref flatBonus,
            ref addPercentBonus,
            ref moreMultiplier,
            ref hasSetValue,
            ref setValue,
            subject,
            includeGlobalAll
        );

        ApplyModifiers(
            localModifiers,
            statType,
            contextTarget,
            ref flatBonus,
            ref addPercentBonus,
            ref moreMultiplier,
            ref hasSetValue,
            ref setValue,
            subject
        );

        float finalValue = hasSetValue ? setValue : baseValue;

        finalValue += flatBonus;
        finalValue *= 1f + addPercentBonus;
        finalValue *= moreMultiplier;

        return finalValue;
    }

    private static void ApplyModifiers(
        IReadOnlyList<StatModifier> modifiers,
        StatType statType,
        StatTarget contextTarget,
        ref float flatBonus,
        ref float addPercentBonus,
        ref float moreMultiplier,
        ref bool hasSetValue,
        ref float setValue,
        PlanterScope subject,
        bool includeAll = true
    )
    {
        if (modifiers == null)
            return;

        for (int i = 0; i < modifiers.Count; i++)
        {
            StatModifier modifier = modifiers[i];
            if (!includeAll && modifier.target == StatTarget.All) continue;

            if (modifier.statType != statType)
                continue;

            if (!TargetMatches(modifier.target, contextTarget))
                continue;

            if (!PlanterScopes.Applies(modifier.planters, subject))
                continue;

            switch (modifier.operation)
            {
                case ModifierOperation.Flat:
                    flatBonus += modifier.value;
                    break;

                case ModifierOperation.AddPercent:
                    addPercentBonus += modifier.value;
                    break;

                case ModifierOperation.MorePercent:
                    moreMultiplier *= 1f + modifier.value;
                    break;

                case ModifierOperation.Set:
                    hasSetValue = true;
                    setValue = modifier.value;
                    break;
            }
        }
    }

    private static bool TargetMatches(StatTarget modifierTarget, StatTarget contextTarget)
    {
        return modifierTarget == StatTarget.All || modifierTarget == contextTarget;
    }

    public static float ClampStat(StatType statType, float value)
    {
        switch (statType)
        {
            // === HASAT ===
            case StatType.HarvestDamage:
            case StatType.AreaRadius:
                return Mathf.Max(0f, value);

            case StatType.AttackSpeed:
                return Mathf.Max(0.05f, value);

            case StatType.CritChance:
                return Mathf.Clamp(value, 0f, 1f);

            case StatType.CritMultiplier:
                return Mathf.Max(1f, value);

            // === ÜRETİM ===
            case StatType.PlantSpawnRate:
                return Mathf.Max(MinimumSpawnInterval, value);

            case StatType.RareSpawnChance:
                return Mathf.Clamp(value, 0f, 95f);

            // === EKONOMİ ===
            case StatType.GoldGainMultiplier:
            case StatType.PlanterDamageMultiplier:
            case StatType.IronGainMultiplier:
            case StatType.StoneGainMultiplier:
            case StatType.XPGainMultiplier:
            case StatType.HarvestScoreMultiplier:
                return Mathf.Max(0f, value);

            // === META ===
            case StatType.MutationLuck:
                return Mathf.Max(0f, value);

            case StatType.GridUnlockSize:
                return Mathf.Max(1f, value);

            case StatType.RoundDuration:
                return Mathf.Max(1f, value);

            case StatType.StartingGoldBonus:
            case StatType.StartingPlanterCount:
                return Mathf.Max(0f, value);

            // === KART AJANSI ===
            case StatType.ExtraCardChoice:
            case StatType.RerollCard:
            case StatType.CardSkip:
                return Mathf.Max(0f, value);

            case StatType.ExplosionChance:
                return Mathf.Clamp(value, 0f, 1f);
            case StatType.DuplicateChance:
                return Mathf.Clamp(value, 0f, 1f);
            case StatType.TornadoChance:
            case StatType.BoomerangChance:
            case StatType.ElectricChance:
                return Mathf.Clamp(value, 0f, 1f);

            default:
                return value;
        }
    }
}
