using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Steam demosu (16 Aralık 2026). Demonun kalıcı verisini DemoSetup ayarlarından gerçek asset olarak yazar: demo build'i yalnız
// bunları içerir, tam oyunun kaynak asset'lerine bağlanmaz. Yeniden çalıştırmak aynı asset'leri günceller (kimlikleri korunur,
// kopya çoğalmaz). Kaynak asset'ler hiç değişmez.
//   Assets/Demo/Data/Demo_RunProfile      kaynak profilin kopyası: round sayısı, takvim, kota / Sınama hedefleri, süreler
//   Assets/Demo/Data/Demo_RewardPool      kaynak ödül havuzu, gizli ödüller çıkarılmış
//   Assets/Demo/Data/Demo_FieldEvents     kaynak kapris planı: yalnız seçilen kapris, seçilen round'dan itibaren
//   Assets/Demo/Data/Demo_StartCatalog    yalnız demonun çiftçi ve tırpanları, görev ve "henüz yok" yok
//   Assets/Demo/Data/Demo_DialogueCatalog tutorial ve tepki konuşmaları; hikâye taşları ve konuşmaları yok
//   Assets/Resources/DemoConfig           yukarıdakileri gösteren çalışma anı ayarı
public static class DemoSetupTool
{
    public const string DataFolder = "Assets/Demo/Data";
    public const string ConfigPath = "Assets/Resources/DemoConfig.asset";
    public const string ProfilePath = DataFolder + "/Demo_RunProfile.asset";
    public const string PoolPath = DataFolder + "/Demo_RewardPool.asset";
    public const string FieldEventsPath = DataFolder + "/Demo_FieldEvents.asset";
    public const string StartCatalogPath = DataFolder + "/Demo_StartCatalog.asset";
    public const string DialogueCatalogPath = DataFolder + "/Demo_DialogueCatalog.asset";
    public const string BalancePath = DataFolder + "/Demo_Balance.asset";
    public const string PlantHealthPath = DataFolder + "/Demo_PlantHealth.asset";
    private const string PreviewMenu = "Tools/Demo/Play'de demo modu";

    [MenuItem("Tools/Demo/Demo verilerini kur - güncelle", priority = 0)]
    public static void SetupMenu()
    {
        string error = Setup();
        if (error != null) EditorUtility.DisplayDialog("Demo verileri", "Kurulamadı:\n" + error, "Tamam");
        else EditorUtility.DisplayDialog("Demo verileri", "Demo verileri yazıldı (" + DataFolder + ").\n\n" + Summary(), "Tamam");
    }

    [MenuItem("Tools/Demo/Demo ayarlarını seç", priority = 1)]
    public static void SelectSetup() => Selection.activeObject = LoadOrCreateSetup();

    [MenuItem(PreviewMenu, priority = 20)]
    public static void TogglePreview()
    {
        bool on = EditorUserSettings.GetConfigValue(DemoMode.EditorPreviewKey) == "1";
        if (!on && AssetDatabase.LoadAssetAtPath<DemoConfigSO>(ConfigPath) == null)
        {
            EditorUtility.DisplayDialog("Demo modu", "Önce Tools > Demo > Demo verilerini kur - güncelle çalıştırılmalı.", "Tamam");
            return;
        }
        EditorUserSettings.SetConfigValue(DemoMode.EditorPreviewKey, on ? "0" : "1");
        Debug.Log(on ? "Demo modu kapandı: Play tam oyunu açar." : "Demo modu açık: Play demoyu açar (menü, seçim ekranı, oyun).");
    }

    [MenuItem(PreviewMenu, true)]
    private static bool TogglePreviewCheck()
    {
        Menu.SetChecked(PreviewMenu, EditorUserSettings.GetConfigValue(DemoMode.EditorPreviewKey) == "1");
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    // Ayar dosyası yoksa kullanıcının 16 Aralık kararlarıyla kurulur.
    public static DemoSetupSO LoadOrCreateSetup()
    {
        var setup = AssetDatabase.LoadAssetAtPath<DemoSetupSO>(DemoSetupSO.AssetPath);
        if (setup != null) return setup;
        EnsureFolder("Assets/Demo");
        setup = ScriptableObject.CreateInstance<DemoSetupSO>();
        setup.sourceProfile = AssetDatabase.LoadAssetAtPath<RunProfileSO>("Assets/ScriptableObjects/RunProfiles/Run50_GecOyunV1.asset");
        setup.sourceStartCatalog = Resources.Load<StartCatalogSO>(StartCatalogSO.ResourcePath);
        setup.sourceDialogueCatalog = Resources.Load<DialogueCatalogSO>(DialogueCatalogSO.ResourcePath);
        FarmerSO Farmer(string name) => AssetDatabase.LoadAssetAtPath<FarmerSO>($"Assets/ScriptableObjects/StartOptions/Farmers/{name}.asset");
        ScytheSO Scythe(string name) => AssetDatabase.LoadAssetAtPath<ScytheSO>($"Assets/ScriptableObjects/StartOptions/Scythes/{name}.asset");
        setup.farmers = new List<FarmerSO> { Farmer("Bahcivan"), Farmer("Tuccar") };
        setup.scythes = new List<ScytheSO> { Scythe("Standart"), Scythe("GenisOrak") };
        setup.defaultFarmer = setup.farmers[0];
        setup.defaultScythe = setup.scythes[0];
        // 16–17 Aralık kullanıcı kararları: hilal ve anten aileleri, davranış ödüllerinden yalnız patlamanınki (Artçı Patlama),
        // güçlüden az sayıda; önerilen ek gizlemeler (Sıçrayan Kritik, Ayna Göktaşı, Taşan Hasar) onaylandı. 31 ödülden 15'i kalır.
        setup.hiddenRewards = Rewards(DefaultHiddenRewards);
        AssetDatabase.CreateAsset(setup, DemoSetupSO.AssetPath);
        AssetDatabase.SaveAssets();
        return setup;
    }

    public static readonly string[] DefaultHiddenRewards =
    {
        "hilal_darbesi", "buyuyen_ay", "dolunay",                       // hilal ailesi
        "elektrik_anteni", "iletken_hat", "kapali_devre",               // anten ailesi ("elektrik makinesi")
        "kritik_ark", "hasat_yankisi", "tasan_hasar",                   // ayrı efektli orta ödüller (tam sürümün sürprizi)
        "cifte_akim", "firtina_bilegi", "hasat_ritmi", "zincir_hasat",  // güçlüden az sayıda
        "bereketli_ogrenim", "davranisa_adanis", "asiri_yukleme",       // bedelliler tam sürümde
    };

    public static List<BossRewardSO> Rewards(IEnumerable<string> ids)
    {
        var all = AssetDatabase.FindAssets("t:BossRewardSO").Select(g => AssetDatabase.LoadAssetAtPath<BossRewardSO>(AssetDatabase.GUIDToAssetPath(g)))
            .Where(r => r != null).ToList();
        return ids.Select(id => all.FirstOrDefault(r => r.id == id)).Where(r => r != null).ToList();
    }

    // Hata metni ya da null.
    public static string Setup()
    {
        DemoSetupSO setup = LoadOrCreateSetup();
        string missing = setup.sourceProfile == null ? "kaynak profil" : setup.sourceStartCatalog == null ? "kaynak başlangıç kataloğu"
            : setup.sourceDialogueCatalog == null ? "kaynak diyalog kataloğu" : setup.sourceProfile.bossRewards == null ? "kaynak ödül havuzu"
            : setup.sourceProfile.fieldEvents == null ? "kaynak kapris planı" : setup.farmers.Count == 0 || setup.farmers.Any(f => f == null) ? "çiftçi listesi"
            : setup.scythes.Count == 0 || setup.scythes.Any(s => s == null) ? "tırpan listesi" : null;
        if (missing != null) return "DemoSetup'ta eksik: " + missing;
        EnsureFolder(DataFolder);

        RunProfileSO source = setup.sourceProfile;
        var pool = Write<BossRewardPoolSO>(PoolPath, source.bossRewards, p => BuildPool(p, setup));
        var events = Write<FieldEventPlanSO>(FieldEventsPath, source.fieldEvents, plan => BuildFieldEvents(plan, setup));
        RunBalanceSO balance = source.balance;
        if (!Mathf.Approximately(setup.plantHealthMultiplier, 1f) && source.balance != null && source.balance.plantHealth != null)
        {
            var health = Write<PlantHealthScalingSO>(PlantHealthPath, source.balance.plantHealth, h =>
            {
                foreach (PlantHealthAnchor anchor in h.anchors) anchor.commonHealth = Mathf.Max(1f, anchor.commonHealth * setup.plantHealthMultiplier);
            });
            balance = Write<RunBalanceSO>(BalancePath, source.balance, b => b.plantHealth = health);
        }
        else
        {
            AssetDatabase.DeleteAsset(BalancePath);
            AssetDatabase.DeleteAsset(PlantHealthPath);
        }
        var profile = Write<RunProfileSO>(ProfilePath, source, p => BuildProfile(p, setup, pool, events, balance));
        var catalog = Write<StartCatalogSO>(StartCatalogPath, setup.sourceStartCatalog, c =>
        {
            c.farmers = new List<FarmerSO>(setup.farmers);
            c.scythes = new List<ScytheSO>(setup.scythes);
            c.quests = new List<QuestSO>();
            c.defaultFarmer = setup.defaultFarmer != null ? setup.defaultFarmer : setup.farmers[0];
            c.defaultScythe = setup.defaultScythe != null ? setup.defaultScythe : setup.scythes[0];
            c.showComingSoon = false;
            c.comingSoonFarmers = new List<FarmerSO>();
            c.comingSoonScythes = new List<ScytheSO>();
        });
        var dialogue = Write<DialogueCatalogSO>(DialogueCatalogPath, setup.sourceDialogueCatalog,
            d => d.entries = d.entries.Where(IsDemoDialogue).ToArray());

        var config = AssetDatabase.LoadAssetAtPath<DemoConfigSO>(ConfigPath);
        if (config == null)
        {
            config = ScriptableObject.CreateInstance<DemoConfigSO>();
            AssetDatabase.CreateAsset(config, ConfigPath);
        }
        config.profile = profile;
        config.startCatalog = catalog;
        config.dialogueCatalog = dialogue;
        config.lockTornado = setup.lockTornado;
        config.lockBoomerang = setup.lockBoomerang;
        EditorUtility.SetDirty(config);
        AssetDatabase.SaveAssets();

        return RunCalendar.Validate(profile) ?? RoundDurations.Validate(profile) ?? BossRewardPoolSO.Validate(pool, profile.runLength)
               ?? FieldEventPlanSO.Validate(events);
    }

    // Tutorial (Guide), adlandırma ve tepki konuşmaları demoda; hikâye taşları ve hikâye konuşmaları yok.
    public static bool IsDemoDialogue(DialogueEntry entry) =>
        entry != null && entry.category != DialogueCategory.Story && entry.trigger != DialogueTrigger.StoryBeat &&
        !(entry.id ?? "").StartsWith("story.", StringComparison.Ordinal);

    private static void BuildPool(BossRewardPoolSO pool, DemoSetupSO setup)
    {
        bool Hidden(BossRewardSO reward) => reward == null || setup.hiddenRewards.Contains(reward);
        pool.rewards.RemoveAll(Hidden);
        pool.breakthroughs.RemoveAll(Hidden);
        foreach (BossRewardStage stage in pool.stages) stage.rewards.RemoveAll(entry => Hidden(entry.reward));
        if (setup.strongStageFirstRound > 0 && pool.stages.Count >= 3) pool.stages[2].firstRound = setup.strongStageFirstRound;
        if (pool.endlessStage != null) pool.endlessStage.rewards.Clear();   // demoda sınırsız mod yok
    }

    private static void BuildFieldEvents(FieldEventPlanSO plan, DemoSetupSO setup)
    {
        plan.firstRound = setup.fieldEventFirstRound;
        plan.bossRounds.RemoveAll(w => w.kind != setup.fieldEvent);
        plan.normalRounds.RemoveAll(w => w.kind != setup.fieldEvent);
        plan.pinned.RemoveAll(p => p.kind != setup.fieldEvent);
    }

    private static void BuildProfile(RunProfileSO profile, DemoSetupSO setup, BossRewardPoolSO pool, FieldEventPlanSO events, RunBalanceSO balance)
    {
        RunProfileSO source = setup.sourceProfile;
        int rounds = setup.roundCount;
        profile.displayName = setup.displayName;
        profile.victoryTitle = setup.victoryTitle;
        profile.runLength = rounds;
        profile.debugBudget = false;
        profile.finalRoundChoices = setup.finalRoundChoices;
        profile.bossRewards = pool;
        profile.fieldEvents = events;
        profile.balance = balance;
        profile.bossCalendar = new List<BossDate>();
        profile.segmentTargets = new List<long>();
        profile.bossTargets = new List<long>();
        int previousEnd = 0;
        foreach (BossDate date in source.bossCalendar)
        {
            if (date.round >= rounds) break;
            AddDate(date.round, false, date.boss, previousEnd, date.round);
            previousEnd = date.round;
        }
        // Son dönem: kaynak takvimde bu round'u kapsayan dönemin sonu (kota kısalan dönemin round sayısı oranında küçülür).
        int sourceEnd = source.bossCalendar.Select(d => d.round).Where(r => r >= rounds).DefaultIfEmpty(rounds).Min();
        AddDate(rounds, true, null, previousEnd, sourceEnd);
        profile.roundDurations.RemoveAll(band => band.fromRound > rounds);

        void AddDate(int round, bool final, SegmentEventSO boss, int start, int sourcePeriodEnd)
        {
            int period = source.Calendar.PeriodOf(round);
            double share = Math.Min(1.0, (round - start) / (double)Math.Max(1, sourcePeriodEnd - start));
            profile.bossCalendar.Add(new BossDate { round = round, final = final, boss = boss });
            profile.segmentTargets.Add(Math.Max(5L, (long)Math.Ceiling(source.TargetFor(period) * setup.quotaMultiplier * share)));
            profile.bossTargets.Add(Math.Max(1L, (long)Math.Ceiling(source.BossTargetFor(period) * setup.trialTargetMultiplier)));
        }
    }

    // Kaynağı hedef asset'e kopyalar (ilk kez: yeni asset; sonra: aynı asset, aynı kimlik) ve ayarı uygular.
    private static T Write<T>(string path, T source, Action<T> apply) where T : ScriptableObject
    {
        var target = AssetDatabase.LoadAssetAtPath<T>(path);
        bool created = target == null;
        if (created) target = ScriptableObject.CreateInstance<T>();
        EditorUtility.CopySerialized(source, target);
        target.name = Path.GetFileNameWithoutExtension(path);
        apply(target);
        if (created) AssetDatabase.CreateAsset(target, path);
        EditorUtility.SetDirty(target);
        return target;
    }

    public static string Summary()
    {
        var setup = LoadOrCreateSetup();
        return $"{setup.roundCount} round · çiftçi: {string.Join(", ", setup.farmers.Where(f => f != null).Select(f => f.displayName))} · " +
               $"tırpan: {string.Join(", ", setup.scythes.Where(s => s != null).Select(s => s.displayName))} · kapris: {setup.fieldEvent} R{setup.fieldEventFirstRound}+ · " +
               $"gizli ödül: {setup.hiddenRewards.Count} · kota ×{setup.quotaMultiplier:0.##} · Sınama ×{setup.trialTargetMultiplier:0.##} · can ×{setup.plantHealthMultiplier:0.##}";
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }
}
