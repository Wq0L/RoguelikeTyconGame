using UnityEngine;

// Steam demosu (16 Aralık 2026). Demonun çalışma anındaki TEK ayar kaynağı: Assets/Resources/DemoConfig.asset.
// Yalnız demoya ait, üretilmiş asset'leri gösterir (Assets/Demo/Data). Tam oyunun kaynak asset'lerine (profil, ödül havuzu,
// diyalog kataloğu, başlangıç kataloğu) bağlanmaz: demo build'ine giren her şey buradan zincirlenir.
// Bu dosyayı elle değil, Tools > Demo > Demo verilerini kur / güncelle aracı yazar (ayarlar Assets/Demo/DemoSetup.asset'te).
[CreateAssetMenu(menuName = "ClickerGame/Demo/Demo Config", fileName = "DemoConfig")]
public sealed class DemoConfigSO : ScriptableObject
{
    public const string ResourcePath = "DemoConfig";

    [Header("Demo içeriği (kurulum aracı yazar)")]
    public RunProfileSO profile;
    public StartCatalogSO startCatalog;
    public DialogueCatalogSO dialogueCatalog;

    [Header("Kilitli davranışlar (tam sürümde)")]
    public bool lockTornado = true;
    public bool lockBoomerang = true;

    [Header("Kayıt")]
    [Tooltip("Demo kendi kalıcı kaydını kullanır; tam oyunun kaydına dokunmaz.")]
    public string saveFileName = "meta_demo.json";
}
