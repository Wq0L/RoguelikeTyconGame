using System.Collections.Generic;
using UnityEngine;

// Run başında seçilen başlangıç içeriği (çiftçi ya da tırpan). Etkiler run boyunca geçerlidir; StartLoadoutManager yeni run'da uygular,
// run bitince / ana menüde kaldırır. Sabit id kayıtta tutulur: id'yi değiştirmek eski kayıttaki seçimi ve kilidi geçersiz kılar.
// Etki yolları:
//   modifiers                 → StatManager global modifier (mevcut ve sonradan alınan saksılar dahil; yalnız bu sistemin eklediği kaldırılır)
//   directDamageMultiplier    → yalnız oyuncunun doğrudan vuruşu (PlayerController), davranış hasarına geçmez
//   harvestResourceMultiplier → yalnız hasat kaynağı (PlantResource), kesirli kalan taşınır
//   harvestScoreMultiplier    → yalnız hasat skoru (HarvestScoreManager), kesirli kalan taşınır
//   startingGoldDelta         → run başında altın farkı (ResourceManager; ör. −20: 80 → 60)
//   startingUnlocks           → run başında açık gelen kilitler (UnlockManager; ağaçta "Başlangıçtan açık")
//   planterPrices             → saksı fiyatı çarpanı, saksı kapsamıyla (RunBalanceSO.PriceOf; dükkân, geri satış, botlar aynı fiyat)
//   trialChoiceBonus          → Sınama ödülünde ek seçenek (BossRewardManager teklifi)
//   trialTargetMultiplier     → Sınama hasadı hedefi çarpanı (RoundManager.BossTargetFor)
//   startingNodes             → run başında alınmış sayılan ağaç kademeleri (SkillTreeManager.GrantLevel; Kâşif: Tarla Genişlemesi I)
public abstract class StartOptionSO : ScriptableObject
{
    [Tooltip("Kayıttaki sabit kimlik. Yayınlandıktan sonra değiştirme.")]
    public string id;
    public string displayName;
    [Tooltip("Kısa oyun tarzı cümlesi (seçim kartında).")]
    [TextArea] public string playstyle;
    [Tooltip("Boşsa başlangıçta açık. Doluysa bu görev tamamlanınca kalıcı olarak açılır.")]
    public QuestSO unlockQuest;
    public int sortOrder;

    [Header("Seçim ekranı")]
    [Tooltip("Kartta ve SEÇİMİN panelinde görünen ikon (Assets/Art/StartIcons).")]
    public Sprite icon;
    [Tooltip("Henüz oyunda yok: kart \"HENÜZ YOK\" damgalı, seçilemez. Etki satırları data.start.<id>.preview_plus / preview_minus " +
             "anahtarlarından okunur (mekanik yazılınca asset değerleri yazılır ve bu kutu kapatılır).")]
    public bool comingSoon;

    [Header("Etkiler")]
    public List<StatModifier> modifiers = new();
    [Min(0.01f)] public float directDamageMultiplier = 1f;
    [Min(0.01f)] public float harvestResourceMultiplier = 1f;
    [Min(0.01f)] public float harvestScoreMultiplier = 1f;

    [Header("Etkiler · run başı ve kurallar (30 Kasım 2026)")]
    [Tooltip("Run başında altın farkı (ör. −20: 80 yerine 60).")]
    public int startingGoldDelta;
    [Tooltip("Run başında açık gelen kilitler (ör. elektrik kartları). Ağaçta o kilidi açan düğüm 'Başlangıçtan açık' görünür.")]
    public List<UnlockType> startingUnlocks = new();
    [Tooltip("Saksı fiyatı çarpanları. Kapsam boşsa bütün saksılar; birden çok kural çarpılır. Fiyat yukarı yuvarlanır.")]
    public List<PlanterPriceRule> planterPrices = new();
    [Tooltip("Sınama ödülünde ek seçenek (en çok 4 kart).")]
    [Range(0, 1)] public int trialChoiceBonus;
    [Tooltip("Sınama hasadı hedefi çarpanı (ör. 1,2: hedefler %20 yüksek).")]
    [Min(0.01f)] public float trialTargetMultiplier = 1f;
    [Tooltip("Run başında alınmış sayılan ağaç kademeleri (30 Kasım 2026, kullanıcı: Kâşif'te ilk tarla kademesi \"bir level satın alınmış " +
             "gibi\"). Bedeli ödenmez; ağaçta o seviyede görünür, sonraki kademe normal satılır. Düğüm ortak ağaçtaki düğümdür; run'da denge " +
             "setinin o yuvadaki düğümü verilir.")]
    public List<SkillNodeLevel> startingNodes = new();

    [System.Serializable]
    public struct SkillNodeLevel
    {
        public SkillNodeSO node;
        [Min(1)] public int level;
    }

    [System.Serializable]
    public struct PlanterPriceRule
    {
        public PlanterScope planters;
        [Min(0.01f)] public float multiplier;
    }

    // Oyuncuya görünen ad ve oyun tarzı: çeviri tablosundan (data.start.<id>.name / .style); anahtar yoksa asset'teki yazı.
    public string DisplayName => GameText.Data(NameKey, displayName);
    public string Playstyle => GameText.Data(StyleKey, playstyle);
    public string NameKey => DataKey("name");
    public string StyleKey => DataKey("style");
    public string PreviewPlusKey => DataKey("preview_plus");
    public string PreviewMinusKey => DataKey("preview_minus");
    private string DataKey(string field) => string.IsNullOrEmpty(id) ? null : "data.start." + id + "." + field;

    public bool OpenAtStart => unlockQuest == null;
    public bool IsNeutral => modifiers.Count == 0 && Mathf.Approximately(directDamageMultiplier, 1f) &&
                             Mathf.Approximately(harvestResourceMultiplier, 1f) && Mathf.Approximately(harvestScoreMultiplier, 1f) &&
                             startingGoldDelta == 0 && (startingUnlocks == null || startingUnlocks.Count == 0) &&
                             (planterPrices == null || planterPrices.Count == 0) && trialChoiceBonus == 0 && Mathf.Approximately(trialTargetMultiplier, 1f) &&
                             (startingNodes == null || startingNodes.Count == 0);
}
