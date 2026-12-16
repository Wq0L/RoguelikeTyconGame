using System.Collections.Generic;
using UnityEngine;

// Steam demosunun tasarım ayarları (16 Aralık 2026, kullanıcı kararları). Yalnız editörde okunur: Tools > Demo > Demo verilerini
// kur / güncelle bu ayarlardan Assets/Demo/Data altındaki demo asset'lerini ve Resources/DemoConfig'i yazar.
// Bu dosya tam oyunun kaynak asset'lerini gösterir ama build'e girmez (Resources dışında, hiçbir sahne bağlanmaz).
public sealed class DemoSetupSO : ScriptableObject
{
    public const string AssetPath = "Assets/Demo/DemoSetup.asset";

    [Header("Kaynak (tam oyun)")]
    public RunProfileSO sourceProfile;
    public StartCatalogSO sourceStartCatalog;
    public DialogueCatalogSO sourceDialogueCatalog;

    [Header("Uzunluk ve zorluk")]
    [Range(3, 50)] public int roundCount = 25;
    [Tooltip("Dönem kotalarının çarpanı (1: tam oyunla aynı). Son dönem demoda kısalırsa kota round sayısı oranında küçülür.")]
    [Range(0.1f, 2f)] public float quotaMultiplier = 1f;
    [Tooltip("Sınama hedeflerinin çarpanı (1: tam oyunla aynı).")]
    [Range(0.1f, 2f)] public float trialTargetMultiplier = 1f;
    [Tooltip("Bitki can eğrisinin çarpanı (1: tam oyunla aynı; 1 değilse denge ve can verisi demoya kopyalanır).")]
    [Range(0.1f, 2f)] public float plantHealthMultiplier = 1f;
    public string victoryTitle = "DEMO TAMAMLANDI!";
    [Tooltip("Son Sınama geçilince kart ve ödül seçimi açılmadan doğrudan zafer (biten demoda seçim anlamsız).")]
    public bool finalRoundChoices = false;
    public string displayName = "Demo";

    [Header("Başlangıç seçimi")]
    public List<FarmerSO> farmers = new();
    public List<ScytheSO> scythes = new();
    public FarmerSO defaultFarmer;
    public ScytheSO defaultScythe;

    [Header("Kapris")]
    public FieldEventKind fieldEvent = FieldEventKind.ThornSiege;
    [Min(1)] public int fieldEventFirstRound = 20;

    [Header("Sınama ödülleri")]
    [Tooltip("Güçlü aşamanın demodaki ilk round'u (0: kaynaktaki gibi). 20: güçlü ödüller R20 ve R23 Sınamalarında gelir.")]
    [Min(0)] public int strongStageFirstRound = 20;
    [Tooltip("Demoda hiçbir teklife gelmeyen ödüller (tam sürüm).")]
    public List<BossRewardSO> hiddenRewards = new();

    [Header("Kilitli davranışlar (tam sürümde)")]
    public bool lockTornado = true;
    public bool lockBoomerang = true;
}
