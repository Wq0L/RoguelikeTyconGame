using UnityEngine;

// Steam demosu (16 Aralık 2026): demo modu açık mı ve demonun içeriği. Ana oyunun gerçek akışı (menü, açılış, seçim ekranı,
// tutorial) aynen çalışır; yalnız içerik DemoConfig'in gösterdiği demo asset'lerinden gelir.
// - Demo build'i: DEMO_BUILD derleme sembolüyle her zaman açık.
// - Editör: Tools > Demo > Play'de demo modu (projeye özel ayar; başka projeye ve izole test kopyasına taşınmaz).
// - Testler: ForceForTests ile oturum boyunca açılır / kapanır.
// Eski tek sahneli DemoScene (DemoSceneSettings) ayrı bir sistemdir ve bundan etkilenmez.
public static class DemoMode
{
#if UNITY_EDITOR
    public const string EditorPreviewKey = "ClickerGame.DemoPreview";
#endif
    private static DemoConfigSO config;
    private static bool attempted;
#if UNITY_EDITOR
    // Test zorlaması Play'e girişteki kod yeniden yüklemesinden sağ çıkmalı: editör oturumunda tutulur (0 yok, 1 açık, 2 kapalı).
    private const string ForcedKey = "ClickerGame.DemoForced";
    private static bool? forced
    {
        get { int v = UnityEditor.SessionState.GetInt(ForcedKey, 0); return v == 0 ? (bool?)null : v == 1; }
        set => UnityEditor.SessionState.SetInt(ForcedKey, value == null ? 0 : value.Value ? 1 : 2);
    }
#else
    private static bool? forced;
#endif

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        config = null;
        attempted = false;
    }

    public static bool IsActive
    {
        get
        {
            if (forced.HasValue) return forced.Value && Config != null;
#if DEMO_BUILD
            return true;
#elif UNITY_EDITOR
            return UnityEditor.EditorUserSettings.GetConfigValue(EditorPreviewKey) == "1" && Config != null;
#else
            return false;
#endif
        }
    }

    public static DemoConfigSO Config
    {
        get
        {
            if (!attempted)
            {
                config = Resources.Load<DemoConfigSO>(DemoConfigSO.ResourcePath);
                attempted = true;
            }
            return config;
        }
    }

    // Testler: Play'e girmeden önce kurulur, iş bitince null ile kaldırılır.
    public static void ForceForTests(bool? active)
    {
        forced = active;
        attempted = false;
    }

    public static RunProfileSO Profile => IsActive ? Config.profile : null;
    public static StartCatalogSO StartCatalog => IsActive ? Config.startCatalog : null;
    public static DialogueCatalogSO DialogueCatalog => IsActive ? Config.dialogueCatalog : null;

    public static bool LocksTornado => IsActive && Config.lockTornado;
    public static bool LocksBoomerang => IsActive && Config.lockBoomerang;
}
