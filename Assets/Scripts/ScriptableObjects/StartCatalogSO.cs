using System.Collections.Generic;
using UnityEngine;

// Başlangıç içeriği kataloğu (Resources/StartCatalog). Seçim ekranı ve StartLoadoutManager buradan okur.
// Listede olmayan içerik seçilemez. Varsayılanlar nötrdür (Bahçıvan + Standart) ve her zaman açıktır.
[CreateAssetMenu(menuName = "ClickerGame/Start/Catalog", fileName = "StartCatalog")]
public sealed class StartCatalogSO : ScriptableObject
{
    public const string ResourcePath = "StartCatalog";

    public List<FarmerSO> farmers = new();
    public List<ScytheSO> scythes = new();
    public List<QuestSO> quests = new();
    public FarmerSO defaultFarmer;
    public ScytheSO defaultScythe;

    // Henüz oyunda olmayan içerik (29 Kasım 2026, kullanıcı: "görünsün"): yalnız seçim ekranında, "HENÜZ YOK" damgalı ve seçilemez.
    // Oyunun öbür sistemleri (yükleme, test laboratuvarı, ölçümler) yalnız yukarıdaki listeleri okur; bu listeler onlara hiç girmez.
    [Header("Henüz oyunda yok (seçim ekranında damgalı, seçilemez)")]
    [Tooltip("Açıkken aşağıdaki çiftçi ve tırpanlar seçim ekranında \"HENÜZ YOK\" damgasıyla görünür.")]
    public bool showComingSoon = true;
    public List<FarmerSO> comingSoonFarmers = new();
    public List<ScytheSO> comingSoonScythes = new();

    // Seçim ekranında görünen sıra: oynanabilir içerik (sortOrder), ardından açıksa yer tutucular (sortOrder).
    public List<StartOptionSO> ShownFarmers() => Shown(farmers, comingSoonFarmers);
    public List<StartOptionSO> ShownScythes() => Shown(scythes, comingSoonScythes);

    private List<StartOptionSO> Shown<T>(List<T> playable, List<T> soon) where T : StartOptionSO
    {
        var result = new List<StartOptionSO>();
        foreach (T item in playable) if (item != null) result.Add(item);
        result.Sort((a, b) => a.sortOrder.CompareTo(b.sortOrder));
        if (!showComingSoon) return result;
        var later = new List<StartOptionSO>();
        foreach (T item in soon) if (item != null && !result.Contains(item)) later.Add(item);
        later.Sort((a, b) => a.sortOrder.CompareTo(b.sortOrder));
        result.AddRange(later);
        return result;
    }

    private static StartCatalogSO loaded;
    private static bool attempted;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        loaded = null;
        attempted = false;
    }

    public static StartCatalogSO Active
    {
        get
        {
            // Steam demosu: yalnız demonun çiftçi ve tırpanları, görev yok.
            if (DemoMode.IsActive && DemoMode.StartCatalog != null) return DemoMode.StartCatalog;
            if (!attempted)
            {
                loaded = Resources.Load<StartCatalogSO>(ResourcePath);
                attempted = true;
            }
            return loaded;
        }
    }

    public FarmerSO Farmer(string id) => Find(farmers, id);
    public ScytheSO Scythe(string id) => Find(scythes, id);
    public QuestSO Quest(string id) => Find(quests, id);

    private static T Find<T>(List<T> list, string id) where T : ScriptableObject
    {
        if (string.IsNullOrEmpty(id)) return null;
        foreach (T item in list)
            if (item != null && Id(item) == id) return item;
        return null;
    }

    private static string Id(ScriptableObject item) => item is StartOptionSO o ? o.id : item is QuestSO q ? q.id : null;

    // Bu görevi tamamlayınca açılan içerikler.
    public IEnumerable<StartOptionSO> UnlockedBy(QuestSO quest)
    {
        foreach (FarmerSO f in farmers) if (f != null && f.unlockQuest == quest) yield return f;
        foreach (ScytheSO s in scythes) if (s != null && s.unlockQuest == quest) yield return s;
    }
}
