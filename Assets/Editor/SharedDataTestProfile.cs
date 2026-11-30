using UnityEngine;

// Denge seti OLMAYAN sade test profili: ortak ağaç, ortak bitki canı, ortak XP; davranış kilitleri kapalı başlar.
// 29 Kasım 2026'da eski denge profilleri silinince, onları "ortak veri" aracı olarak kullanan testler için bellekte kurulur.
// Alanlar silinen UzunRun130.asset'in kayıtlı değerleriyle birebir aynıdır; kayıtta olmayan alanlar sınıfın varsayılanıdır
// (Unity asset'i yüklerken de eksik alana sınıf varsayılanını verir). Diske yazılmaz, proje seçim dosyasına dokunmaz.
// Etki alanı yeniden yüklenince (Play'e giriş) yeni bir örnek kurulur; aynı oturumda hep aynı örnek döner.
public static class SharedDataTestProfile
{
    private static RunProfileSO instance;

    public static RunProfileSO Get()
    {
        if (instance != null) return instance;
        instance = ScriptableObject.CreateInstance<RunProfileSO>();
        instance.name = "OrtakVeri130 (test)";
        instance.hideFlags = HideFlags.HideAndDontSave;
        instance.displayName = "Uzun run · 130 round";
        instance.runLength = 130;
        instance.segmentRounds = 5;
        instance.quotaStart = 10f;
        instance.quotaGrowth = 1.45f;
        instance.startingGold = 80;
        instance.victoryTitle = "RUN TAMAMLANDI";
        return instance;
    }
}
