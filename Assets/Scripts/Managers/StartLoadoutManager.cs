using System.Collections.Generic;
using UnityEngine;

// Run başı seçimin (çiftçi + tırpan) etkilerinin tek sahibi. RoundManager kurar (SpecializationManager gibi).
// - Yeni run'da (OnRunStarted) kayıttaki seçim çözülür: bilinmeyen, silinmiş ya da kilitli id → Bahçıvan + Standart.
//   Seçim o anda sabitlenir; run sürerken kayıt ya da menü değişse de aktif build değişmez.
// - Stat etkileri StatManager global modifier olarak eklenir; yalnız bu sistemin eklediği kaldırılır.
//   StatManager listeyi toptan temizlerse (ana menü) sahip olunan kayıtlar unutulur, başka sistemin modifier'ı silinmez.
// - Katsayılar tek noktada, bir kez: doğrudan vuruş (PlayerController), hasat kaynağı (SpecializationManager.ScaleHarvestResource
//   uzmanlaşmayla tek oran), hasat skoru (HarvestScoreManager). Kaynak ve skorda kesirli kalan taşınır.
// - Temizlik yolu tek: yeni run başı, ana menü, yok edilme (yeniden başlatma ve sahne değişimi).
// - Run başı ve kurallar (30 Kasım 2026): başlangıç altını farkı (bir kez; aynı sahnede yeni run'da önceki fark geri alınır), başlangıç
//   kilitleri, saksı fiyatı çarpanı (kapsamlı), Sınama ödülüne ek seçenek, Sınama hedefi çarpanı. Okuyanlar statik giriş üstünden okur;
//   seçim yokken (menü, araçlar) hepsi nötrdür.
[DisallowMultipleComponent]
public sealed class StartLoadoutManager : MonoBehaviour
{
    public static StartLoadoutManager Instance { get; private set; }

    public FarmerSO Farmer { get; private set; }
    public ScytheSO Scythe { get; private set; }
    // Kayıttaki id geçersiz ya da kilitli olduğu için varsayılana dönüldü.
    public bool UsedFallback { get; private set; }
    public int Version { get; private set; }
    public IReadOnlyList<StatModifier> OwnedModifiers => owned;

    public static float DirectDamageMultiplier => Instance != null ? Instance.direct : 1f;
    public static float HarvestResourceMultiplier => Instance != null ? Instance.resource : 1f;
    public static float HarvestScoreMultiplier => Instance != null ? Instance.scoreMultiplier : 1f;

    // Yalnız hasat skoru (HarvestScoreManager.AddScore) çağırır.
    public static int ScaleScore(int award) => Instance != null ? Instance.score.Apply(award, Instance.scoreMultiplier) : award;

    public static int TrialChoiceBonus => Instance != null ? Instance.trialChoices : 0;
    public static float TrialTargetMultiplier => Instance != null ? Instance.trialTarget : 1f;
    public static bool GrantsUnlock(UnlockType type) => Instance != null && type != UnlockType.None && Instance.unlocks.Contains(type);

    // Saksının fiyat çarpanı: seçimin kapsamı eşleşen bütün kuralları çarpılır (eşleşen yoksa 1). Dükkân sık okur: bellek ayırmaz.
    public static float PriceMultiplier(PlanterSO planter)
    {
        if (Instance == null || planter == null) return 1f;
        PlanterScope subject = PlanterScopes.Of(planter);
        return Rules(Instance.Farmer, subject) * Rules(Instance.Scythe, subject);
    }

    private static float Rules(StartOptionSO option, PlanterScope subject)
    {
        if (option == null || option.planterPrices == null) return 1f;
        float result = 1f;
        for (int i = 0; i < option.planterPrices.Count; i++)
        {
            StartOptionSO.PlanterPriceRule rule = option.planterPrices[i];
            if (rule.multiplier > 0f && PlanterScopes.Applies(rule.planters, subject)) result *= rule.multiplier;
        }
        return result;
    }

    private RoundManager rounds;
    private GameManager game;
    private StatManager stats;
    private readonly List<StatModifier> owned = new();
    private readonly FractionalScale score = new();
    private float direct = 1f, resource = 1f, scoreMultiplier = 1f, trialTarget = 1f;
    private int trialChoices, goldApplied;
    private readonly List<UnlockType> unlocks = new();

    private void Awake()
    {
        Instance = this;
        rounds = GetComponent<RoundManager>();
    }

    private void OnEnable()
    {
        if (rounds != null) rounds.OnRunStarted += Apply;
    }

    private void OnDisable()
    {
        if (rounds != null) rounds.OnRunStarted -= Apply;
        if (game != null) game.OnGameStateChanged -= HandleStateChanged;
        game = null;
    }

    private void OnDestroy()
    {
        Clear();
        if (Instance == this) Instance = null;
    }

    private void LateUpdate()
    {
        if (game != null || GameManager.Instance == null) return;
        game = GameManager.Instance;
        game.OnGameStateChanged += HandleStateChanged;
    }

    private void HandleStateChanged(GameStates state)
    {
        if (state == GameStates.MainMenu) Clear();
    }

    // Kayıttaki seçim → geçerli içerik. Katalog varsayılanları her zaman açık ve nötrdür.
    public static (FarmerSO farmer, ScytheSO scythe, bool fallback) Resolve(StartCatalogSO catalog)
    {
        if (DemoSceneSettings.IsDemo && DemoSceneSettings.Instance.defaultLoadoutOnly)
            return (catalog.defaultFarmer, catalog.defaultScythe, false);
        MetaSaveData save = MetaSave.Data;
        FarmerSO farmer = catalog.Farmer(save.farmer);
        ScytheSO scythe = catalog.Scythe(save.scythe);
        bool fallback = false;
        if (farmer == null || !MetaSave.IsUnlocked(farmer)) { fallback |= !string.IsNullOrEmpty(save.farmer); farmer = catalog.defaultFarmer; }
        if (scythe == null || !MetaSave.IsUnlocked(scythe)) { fallback |= !string.IsNullOrEmpty(save.scythe); scythe = catalog.defaultScythe; }
        return (farmer, scythe, fallback);
    }

    public void Apply()
    {
        Clear();
        StartCatalogSO catalog = StartCatalogSO.Active;
        if (catalog == null) return;
        (Farmer, Scythe, UsedFallback) = Resolve(catalog);
        stats = StatManager.Instance;
        if (stats != null) stats.OnGlobalModifiersCleared += Forget;
        foreach (StartOptionSO option in new StartOptionSO[] { Farmer, Scythe })
        {
            if (option == null) continue;
            foreach (StatModifier modifier in option.modifiers)
            {
                if (stats == null) break;
                stats.AddGlobalModifier(modifier);
                owned.Add(modifier);
            }
            direct *= option.directDamageMultiplier;
            resource *= option.harvestResourceMultiplier;
            scoreMultiplier *= option.harvestScoreMultiplier;
            trialTarget *= option.trialTargetMultiplier > 0f ? option.trialTargetMultiplier : 1f;
            trialChoices += Mathf.Max(0, option.trialChoiceBonus);
            goldApplied += option.startingGoldDelta;
            if (option.startingUnlocks != null)
                foreach (UnlockType unlock in option.startingUnlocks)
                    if (unlock != UnlockType.None && !unlocks.Contains(unlock)) unlocks.Add(unlock);
        }
        // Kilitler: RoundManager kilitleri sıfırlayıp denge setininkileri açtıktan sonra (OnRunStarted) açılır.
        if (UnlockManager.Instance != null) foreach (UnlockType unlock in unlocks) UnlockManager.Instance.Unlock(unlock);
        // Baştan alınmış ağaç kademeleri: RoundManager ağacı sıfırladıktan sonra (yeni run'da ResetTree ile kalkar).
        SkillTreeManager tree = SkillTreeManager.Instance;
        if (tree != null)
            foreach (StartOptionSO option in new StartOptionSO[] { Farmer, Scythe })
                if (option != null && option.startingNodes != null)
                    foreach (StartOptionSO.SkillNodeLevel granted in option.startingNodes)
                        tree.GrantLevel(granted.node, granted.level);
        ApplyGold(goldApplied);
        Version++;
    }

    // Başlangıç altını farkı: eksi fark harcanır (eldeki altından fazlası değil), artı fark eklenir. Uygulanan miktar tutulur: aynı sahnede
    // yeni run başlarsa (Clear) geri alınır, fark bir kez kalır.
    private void ApplyGold(int delta)
    {
        ResourceManager bank = ResourceManager.Instance;
        if (bank == null || delta == 0) { goldApplied = 0; return; }
        if (delta > 0) bank.AddResource(ResourceType.Gold, delta);
        else
        {
            int take = Mathf.Min(-delta, bank.GetResourceAmount(ResourceType.Gold));
            if (take > 0) bank.SpendResource(ResourceType.Gold, take);
            goldApplied = -take;
        }
    }

    public void Clear()
    {
        // StatModifier değer tipidir: aynı değerde başka bir modifier varsa biri silinir, hesap aynı kalır (çoklu küme).
        // Sahip olunmayan bir kopya asla silinmez: toptan temizlikten sonra owned boşaltılır.
        if (stats != null)
            foreach (StatModifier modifier in owned)
                if (Contains(stats.GlobalModifiers, modifier)) stats.RemoveGlobalModifier(modifier);
        owned.Clear();
        Unwatch();
        direct = resource = scoreMultiplier = trialTarget = 1f;
        trialChoices = 0;
        // Bu sahnede uygulanmış altın farkı geri alınır (ana menüye dönüşte sahne zaten yenilenir).
        ResourceManager bank = ResourceManager.Instance;
        if (bank != null && goldApplied != 0)
        {
            if (goldApplied < 0) bank.AddResource(ResourceType.Gold, -goldApplied);
            else bank.SpendResource(ResourceType.Gold, Mathf.Min(goldApplied, bank.GetResourceAmount(ResourceType.Gold)));
        }
        goldApplied = 0;
        unlocks.Clear();
        score.Clear();
        Farmer = null;
        Scythe = null;
        UsedFallback = false;
        Version++;
    }

    private void Unwatch()
    {
        if (stats != null) stats.OnGlobalModifiersCleared -= Forget;
        stats = null;
    }

    private void Forget() => owned.Clear();

    private static bool Contains(IReadOnlyList<StatModifier> list, StatModifier modifier)
    {
        for (int i = 0; i < list.Count; i++) if (list[i].Equals(modifier)) return true;
        return false;
    }
}

// Tek kanallı kesirli çarpan (HarvestResourceScale ile aynı yaklaşım): ödenen toplam = round(ham toplam × oran), kalan taşınır.
// Küçük değerlerde (Common skoru 1 × 0,9) tek tek yuvarlama bedeli ya da bonusu yok etmesin.
public sealed class FractionalScale
{
    private const long Scale = 10000;
    private const long Limit = long.MaxValue / (Scale * 4);
    private long raw, paid, rate = Scale;

    public int Apply(int value, float multiplier)
    {
        if (value <= 0) return value;
        long r = (long)System.Math.Round(multiplier * (double)Scale);
        if (r == Scale) return value;
        if (r != rate || raw > Limit) { Clear(); rate = r; }
        raw += value;
        long due = (raw * rate + Scale / 2) / Scale;
        int give = NumericSafety.ToInt((double)(due - paid), 0, NumericSite.Score);
        paid = due;
        return give;
    }

    public void Clear()
    {
        raw = paid = 0;
        rate = Scale;
    }
}
