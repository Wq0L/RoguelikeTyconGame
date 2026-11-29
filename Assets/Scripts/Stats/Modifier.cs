public enum ModifierOperation
{
    Flat,        // Direkt ekler: +5 damage, +0.10 rare chance
    AddPercent,  // Yüzde bonusları toplar: +%10 = 0.10f
    MorePercent, // Ayrı çarpan: +%10 = x1.10
    Set          // Direkt değeri setler
}

public enum StatTarget
{
    All,
    Player,
    Planter,
    Round,
    Grid,
    Mutation
}

[System.Serializable]
public struct StatModifier
{
    public StatType statType;
    public StatTarget target;
    public ModifierOperation operation;
    public float value;
    // Bölüm 3.9: yalnız saksı hesabında anlamlı. Boş ("Bütün saksılar"): eski davranış, bütün saksılara. İşaretliyse yalnız o boyuttaki
    // saksılara uygulanır; oyuncu statına hiç uygulanmaz. Kural tek yerde: PlanterScopes.Applies (StatCalculator).
    [UnityEngine.Tooltip("Hangi saksılara uygulanır. Boş (Bütün saksılar): eski davranış. Yalnız saksı statlarında anlamlıdır; oyuncu statına uygulanmaz.")]
    public PlanterScope planters;
}