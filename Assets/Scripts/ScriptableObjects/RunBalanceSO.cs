using System;
using System.Collections.Generic;
using UnityEngine;

// Profil bazlı denge verisi (Bölüm 3.5). Run profili bir denge seti gösterirse oyun aynı mantıkla, bu setteki veriyle çalışır;
// göstermezse (eski profiller) ortak asset'ler aynen kullanılır. Oyun kodu kopyalanmaz: yalnız "hangi veri" sorusu buradan cevaplanır.
// Boş bırakılan her alan ortak veriyi kullanır, yani set yalnız değiştirdiği şeyi taşır.
[CreateAssetMenu(menuName = "ClickerGame/Run Balance", fileName = "RunBalance")]
public sealed class RunBalanceSO : ScriptableObject
{
    [Tooltip("Temel statlar (hasar, saldırı aralığı, yarıçap, kritik…). Boş: sahnedeki StatManager'ın CoreStat'ı.")]
    public CoreStatsSO coreStats;
    [Tooltip("Bitki can eğrisi ve nadirlik can çarpanları. Boş: Resources/PlantHealthScaling.")]
    public PlantHealthScalingSO plantHealth;
    [Tooltip("Level başına XP gereksinimi. Boş: sahnedeki ProgressionManager'ın verisi.")]
    public ProgressionSO progression;
    [Tooltip("Skill tree düğümleri. Boş: sahnedeki SkillTreeManager listesi.")]
    public SkillTreeSetSO skillTree;

    [Header("Bitki ödülleri")]
    [Tooltip("Bitkinin XP'si × bu çarpan (Common, Uncommon, Rare, Epic, Legendary). Eksik ya da boş: ×1.")]
    public float[] rarityXpMultipliers = { 1f, 1f, 1f, 1f, 1f };

    [Header("Saksı taban statları")]
    [Tooltip("Bütün saksıların taban stat'ı (ör. PlantSpawnRate = üretim aralığı, sn). Listede olmayan stat saksının kendi asset değerini kullanır.")]
    public List<StatEntry> planterBaseStats = new();
    [Tooltip("Tek bir saksının kendi taban stat'ı (Bölüm 3.9). Yukarıdaki 'bütün saksılar' değerinden önce gelir. Listede olmayan saksı / stat " +
             "için önce bütün saksılar değeri, o da yoksa saksının kendi asset değeri kullanılır. Boş: eski davranış.")]
    public List<PlanterBaseStat> planterOwnBaseStats = new();

    [Serializable]
    public struct PlanterBaseStat
    {
        public PlanterSO planter;
        public StatType statType;
        public float value;
    }

    [Header("Erken davranış erişimi (Bölüm 3.6)")]
    [Tooltip("Run başında açık gelen kilitler (ör. patlama ve elektrik kartları). Yalnız bu kilidi açan ağaç düğümü bu run'da satılmaz " +
             "ve ön koşul olarak karşılanmış sayılır. Kart yine normal level seçiminden alınır; tile bedava verilmez.")]
    public List<UnlockType> startingUnlocks = new();
    [Tooltip("Dolu ise: bu türlerden bir kart alınana kadar, tarlada saksı varken, her kart seçiminde üç adaydan biri (rastgele bir slot) " +
             "bu türlerden gelir. Alınmazsa zorlanmaz; sonraki seçimde yine sunulur. Biri alınınca normal dağılıma dönülür.")]
    public List<TileModifierType> firstBehaviorOffer = new();

    [Header("Temel güç kartları (Bölüm 3.7.7) — kapalıyken eski davranış")]
    [Tooltip("Açık: tile ve yükseltmeler tükendikten sonra gelen 'XP kazancı' temel güç kartları KENDİ ARALARINDA TOPLANIR ve bu kart " +
             "grubundan tek bir çarpan çıkar (iki +%5 kart ×1,10 verir). Kapalı (eski profiller): her kart ayrı çarpandır (×1,05 × 1,05). " +
             "Diğer temel güç kartları ve diğer XP kaynakları (ağaç, tile, rezonans, çiftçi, boss ödülü) etkilenmez.")]
    public bool additiveBaseXpCards;
    [Tooltip("Açık: saldırı aralığı oyunun alt sınırına indiğinde (kart artık hiçbir şey değiştirmez) 'Atak aralığı' temel güç kartı " +
             "sunulmaz. Kapalı (eski profiller): yine sunulur.")]
    public bool hideFlooredBaseStats;

    [Tooltip("Tam oyun temel güç kartlarının pozitif statları kendi aralarında toplanır. Demo ve eski profiller etkilenmez.")]
    public bool smallBasePowerCards;
    [Tooltip("Common, Rare, Epic, Legendary; oran olarak (0.001 = %0.1).")]
    public float[] basePowerAmounts = { .0002f, .0004f, .0007f, .001f };
    [Tooltip("Kasırga ve bumerang için ayrı ayrı aktif sınır. 0: sahnenin eski sınırını kullan.")]
    [Min(0)] public int movingBehaviorLimit;

    [Header("Saksı fiyatları")]
    [Tooltip("Listede olmayan saksı kendi asset fiyatını kullanır.")]
    public List<PlanterPrice> planterPrices = new();

    [Header("Erken tempo denemesi (Erken Tempo V1) — boş bırakılırsa eski davranış")]
    [Tooltip("Erken round'larda üretim hızı / hasat değeri, bereket anı, vuruş ritmi ve olgunluk kıpırdaması. Tek okuma yolu: EarlyTempo.")]
    public EarlyTempoSO earlyTempo;

    [Serializable]
    public struct PlanterPrice
    {
        public PlanterSO planter;
        public ResourceType costType;
        [Min(0)] public int cost;
    }

    // Aktif run profilinin denge seti (yoksa null). Profil sahne ömrü boyunca değişmez; RoundManager da aynı seçimi okur.
    public static RunBalanceSO Active
    {
        get
        {
            RunProfileSO profile = RoundManager.Instance != null ? RoundManager.Instance.Profile : RunProfileSelectionSO.Active;
            return profile != null ? profile.balance : null;
        }
    }

    public float XpMultiplier(PlantRarity rarity)
    {
        int index = (int)rarity;
        return rarityXpMultipliers != null && index >= 0 && index < rarityXpMultipliers.Length && rarityXpMultipliers[index] > 0f
            ? rarityXpMultipliers[index] : 1f;
    }

    public static float ActiveXpMultiplier(PlantRarity rarity)
    {
        RunBalanceSO balance = Active;
        return balance != null ? balance.XpMultiplier(rarity) : 1f;
    }

    public static bool IsStartingUnlock(UnlockType type)
    {
        RunBalanceSO balance = Active;
        return type != UnlockType.None && balance != null && balance.startingUnlocks != null && balance.startingUnlocks.Contains(type);
    }

    public static bool AdditiveBaseXpCards
    {
        get { RunBalanceSO balance = Active; return balance != null && balance.additiveBaseXpCards; }
    }

    public static bool HideFlooredBaseStats
    {
        get { RunBalanceSO balance = Active; return balance != null && balance.hideFlooredBaseStats; }
    }

    public static bool IsFirstBehaviorType(TileModifierType type)
    {
        RunBalanceSO balance = Active;
        return balance != null && balance.firstBehaviorOffer != null && balance.firstBehaviorOffer.Contains(type);
    }

    // Saksının taban stat'ı (Bölüm 3.9): önce bu saksıya özel değer, sonra bütün saksılar değeri; ikisi de yoksa false (asset değeri).
    public static bool TryPlanterBaseStat(PlanterSO planter, StatType statType, out float value)
    {
        if (TryOwnPlanterBase(planter, statType, out value)) return true;
        return TryPlanterBaseStat(statType, out value);
    }

    // Lab / denetim için kaynak ayrımı: değer bu saksıya özel listeden mi geliyor.
    public static bool HasOwnPlanterBase(PlanterSO planter, StatType statType) => TryOwnPlanterBase(planter, statType, out _);

    private static bool TryOwnPlanterBase(PlanterSO planter, StatType statType, out float value)
    {
        value = 0f;
        RunBalanceSO balance = Active;
        if (balance == null || planter == null || balance.planterOwnBaseStats == null) return false;
        foreach (PlanterBaseStat entry in balance.planterOwnBaseStats)
            if (entry.planter == planter && entry.statType == statType) { value = entry.value; return true; }
        return false;
    }

    // Saksı taban stat'ı: denge setinde varsa o değer (bütün saksılar için), yoksa false.
    public static bool TryPlanterBaseStat(StatType statType, out float value)
    {
        value = 0f;
        RunBalanceSO balance = Active;
        if (balance == null || balance.planterBaseStats == null) return false;
        foreach (StatEntry entry in balance.planterBaseStats)
            if (entry != null && entry.statType == statType) { value = entry.value; return true; }
        return false;
    }

    // Saksının bu run'daki fiyatı: denge setinde varsa oradan, yoksa asset'ten. Run başı seçimin saksı fiyatı çarpanı (Bölüm 3.9.3:
    // Kâşif, Fidelerin Ustası) en son uygulanır ve yukarı yuvarlanır; dükkân, geri satış ve fiyat gösterimi aynı fiyatı okur.
    // Seçim yokken (menü, araçlar, botlar) çarpan 1'dir.
    public static void PriceOf(PlanterSO planter, out ResourceType costType, out int cost)
    {
        costType = planter != null ? planter.costType : ResourceType.Gold;
        cost = planter != null ? planter.cost : 0;
        RunBalanceSO balance = Active;
        if (balance != null && planter != null && balance.planterPrices != null)
            foreach (PlanterPrice price in balance.planterPrices)
                if (price.planter == planter) { costType = price.costType; cost = price.cost; break; }
        cost = StartPrice(cost, StartLoadoutManager.PriceMultiplier(planter));
    }

    // 80 × 1,2 = 96. Çarpan önce on binde bire yuvarlanıp ondalık (decimal) hesaplanır: kayan noktada 1,2f biraz büyüktür ve büyük
    // sayılarda yukarı yuvarlama bir fazla verir (13.000 × 1,2 = 15.601).
    public static int StartPrice(int cost, float multiplier)
    {
        if (cost <= 0 || multiplier <= 0f || Mathf.Approximately(multiplier, 1f)) return cost;
        decimal value = System.Math.Ceiling(cost * ExactFactor(multiplier));
        return value >= int.MaxValue ? int.MaxValue : (int)value;
    }

    public static decimal ExactFactor(float multiplier) => (decimal)System.Math.Round((double)multiplier, 4);
}
