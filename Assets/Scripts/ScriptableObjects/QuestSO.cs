using UnityEngine;

// Kalıcı içerik açan görev. Sayaç türü QuestTracker'da hangi olayın sayılacağını belirler.
// İki tür (30 Kasım 2026, kullanıcı: "tek run'da hepsini açmasın; 3–4 run, bazıları 5 run; birkaçı kolay, kalanı zor"):
// - Birikimli: ilerleme run'lar boyunca toplanır; kayıtta toplam tutulur (QuestRecord.best = toplam). Kaybetmek ya da menüye dönmek
//   geri almaz. Seçim ekranında "Toplam: x / hedef".
// - En iyi deneme: değer tek run içinde ölçülür (run'da toplam ya da run'ın en yükseği); kayıtta en iyi run tutulur.
[CreateAssetMenu(menuName = "ClickerGame/Start/Quest", fileName = "Quest")]
public sealed class QuestSO : ScriptableObject
{
    [Tooltip("Kayıttaki sabit kimlik. Yayınlandıktan sonra değiştirme.")]
    public string id;
    [Tooltip("Seçim ekranında görünen görev metni (çeviri tablosunda yoksa).")]
    public string description;
    public QuestCounter counter;
    [Min(1)] public int target = 1;

    // Oyuncuya görünen görev metni: çeviri tablosundan (data.quest.<id>); anahtar yoksa asset'teki yazı.
    public string Description => GameText.Data(DescriptionKey, description);
    public string DescriptionKey => string.IsNullOrEmpty(id) ? null : "data.quest." + id;
    public bool Cumulative => QuestCounters.IsCumulative(counter);
}

// Sayılar kayıtta ve asset'lerde sayı olarak durur: yeni tür yalnız sona eklenir.
public enum QuestCounter
{
    // En iyi deneme: tek run'da hasat edilen Legendary bitki (doğrudan + davranış; bitki başına bir, çifte ödül ayrı hasat değildir).
    LegendaryHarvestInRun = 0,
    // Birikimli: bütün hasatlar (doğrudan + davranış).
    TotalHarvests = 1,
    // Birikimli: doğrudan vuruşla (tırpanla) hasat edilen bitki.
    TotalDirectHarvests = 2,
    // Birikimli: Legendary bitki hasadı.
    TotalLegendaryHarvests = 3,
    // Birikimli: elektrikle hasat edilen bitki (öldüren vuruş elektrik).
    TotalElectricHarvests = 4,
    // Birikimli: atlanan seviye.
    TotalLevelsGained = 5,
    // Birikimli: tarlaya yerleştirilen 1 ya da 2 hücreli saksı.
    TotalSmallPlantersPlaced = 6,
    // Birikimli: doğrudan saldırı (tırpan savuruşu) sayısı.
    TotalAttacks = 7,
    // En iyi deneme: ulaşılan tur.
    RoundReachedInRun = 8,
    // En iyi deneme: tek saldırıda doğrudan hasat edilen bitki.
    HarvestsInOneAttack = 9,
    // Birikimli: kazanılan deneme.
    RunsWon = 10,
}

public static class QuestCounters
{
    public static bool IsCumulative(QuestCounter counter) =>
        counter != QuestCounter.LegendaryHarvestInRun && counter != QuestCounter.RoundReachedInRun && counter != QuestCounter.HarvestsInOneAttack;

    // En iyi deneme türlerinden "run'ın en yükseği" olanlar (toplanmaz, en büyük değer tutulur).
    public static bool IsPeak(QuestCounter counter) => counter == QuestCounter.RoundReachedInRun || counter == QuestCounter.HarvestsInOneAttack;
}
