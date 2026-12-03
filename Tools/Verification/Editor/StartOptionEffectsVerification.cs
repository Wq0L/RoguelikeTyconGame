using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using MechanicsTestLab;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

// Batch (izole kopya): çiftçi / tırpan etkileri (Bölüm 3.9.3, 30 Kasım 2026). Çalıştırma:
//   Tools/run-isolated-verification.ps1 -Method StartOptionEffectsVerification.RunBatch -Full
// Editörde: kurulum aracı eski yedi "henüz yok" seçeneğe etkiyi bir kez yazar ve oynanabilir listeye taşır; görev kilidi kalır. İkinci
// çalıştırma hiçbir şeyi değiştirmez, Inspector'da yapılan değişikliği ezmez. Kart yazıları (tr / en) veriden.
// Oyunda (gerçek GameScene, Mechanics Test Lab oturumu, kayıt yalnız bellekte): her seçenek gerçek run başıyla (RoundManager.BeginRun)
// uygulanır ve etkisi oyunun okuduğu yoldan ölçülür: altın, kilit ve ağaç erişimi, saksı kapsamlı üretim, fiyat, tarla boyu, TP, gerçek
// hasatta kaynak, Sınama hedefi ve ödül teklifi (4 kart, panel ekrana sığar), yarıçap ve gerçek vuruşta hedef sayısı, doğrudan hasar,
// saldırı aralığı. Bahçıvan + Standart'a dönünce her şey nötr; aynı sahnede ikinci run başında etkiler katlanmaz; fiyat okuması bellek ayırmaz.
[InitializeOnLoad]
public static class StartOptionEffectsVerification
{
    const string Key = "StartOptionEffectsVerification", LogFile = "Logs/StartOptionEffectsVerification.txt";
    const string SelectionPath = "Assets/Resources/RunProfileSelection.asset";
    const string ProfilePath = "Assets/ScriptableObjects/RunProfiles/Run50_GecOyunV1.asset";
    const string CatalogPath = "Assets/Resources/StartCatalog.asset";
    const int C = 5;
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    static readonly string[] NewIds = { "elektrikci", "fidelerin_ustasi", "kasif", "alim", "gozu_kara", "genis_orak", "seri_orak" };
    static readonly string[] Sizes = { "1x1", "1x2", "1x3", "2x2", "2x3" };
    static readonly List<string> lines = new();
    static int phase, pass, fail;
    static double next, started;

    static StartOptionEffectsVerification() { EditorApplication.update += Tick; }

    public static void RunBatch()
    {
        if (!Application.dataPath.Contains("VerificationProject")) throw new Exception("isolated only");
        EditorUtility.audioMasterMute = true;
        var pipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
        GraphicsSettings.defaultRenderPipeline = pipeline; QualitySettings.renderPipeline = pipeline;
        var selection = AssetDatabase.LoadAssetAtPath<RunProfileSelectionSO>(SelectionPath);
        selection.active = AssetDatabase.LoadAssetAtPath<RunProfileSO>(ProfilePath);
        EditorUtility.SetDirty(selection); AssetDatabase.SaveAssets();
        try { EditorChecks(); }
        catch (Exception e) { Check(false, "editör adımı hata verdi", e.ToString()); }
        if (!TestSession.SceneExists) TestSceneBuilder.Build();
        EditorSceneManager.OpenScene(Lab.GameScenePath);
        SessionState.SetBool(Key, true);
        SessionState.SetString(Key + ".lines", string.Join("\n", lines));
        SessionState.SetInt(Key + ".pass", pass); SessionState.SetInt(Key + ".fail", fail);
        Scenario s = ScenarioPresets.New("Seçim etkileri", "", "", "", 3);
        s.autoAttack = false;
        Result r = TestSession.StartPlay(s);
        if (!r.Ok) { Check(false, "test oturumu açılamadı", r.Message); Finish(); }
    }

    // ---------------------------------------------------------------- editör: veri ve yazılar
    static string Strip(string t) => Regex.Replace(t ?? "", "<[^>]+>", "");
    static string Line(string report, string prefix) => report.Split('\n').FirstOrDefault(l => l.StartsWith(prefix)) ?? "(satır yok)";

    static void EditorChecks()
    {
        string first = TestQuestData.InstallFresh();
        lines.Add("INFO kurulum: " + Line(first, "etkiler") + " | " + Line(first, "görevler"));
        var catalog = AssetDatabase.LoadAssetAtPath<StartCatalogSO>(CatalogPath);
        var listed = catalog.farmers.Cast<StartOptionSO>().Concat(catalog.scythes).Where(o => o != null).ToList();
        StartOptionSO O(string id) => listed.First(x => x.id == id);
        Check(catalog.farmers.Count == 8 && catalog.scythes.Count == 4 && catalog.comingSoonFarmers.Count == 0 && catalog.comingSoonScythes.Count == 0 &&
              listed.All(o => !o.comingSoon) && NewIds.All(id => listed.Any(o => o.id == id)),
            "katalog: 8 çiftçi + 4 tırpan oynanabilir, 'henüz yok' listesi boş",
            $"{catalog.farmers.Count} çiftçi / {catalog.scythes.Count} tırpan · henüz yok {catalog.comingSoonFarmers.Count + catalog.comingSoonScythes.Count}");
        var unlinked = NewIds.Where(id => O(id).unlockQuest == null || !StartSelectionInstaller.Quests.Any(q => q.option == id && q.id == O(id).unlockQuest.id)).ToList();
        Check(unlinked.Count == 0, "yedisi de kendi göreviyle kilitli (görev bağlantısı korundu)", string.Join(", ", unlinked));
        var kasifData = O("kasif");
        Check(kasifData.startingNodes.Count == 1 && kasifData.startingNodes[0].node == GridNodeSource && kasifData.startingNodes[0].level == 1 &&
              kasifData.modifiers.All(m => m.statType != StatType.GridUnlockSize),
            "Kâşif verisi: ağaçta Tarla Genişlemesi I 1. kademe (eski +2 tarla modifier'ı yok)", Line(first, "etkiler"));

        GameText.Language = "tr";
        var tr = new (string id, string[] want)[]
        {
            ("elektrikci", new[] { "+ Elektrik kartları baştan açık", "− Başlangıç altını 60 (80 yerine)" }),
            ("fidelerin_ustasi", new[] { "+ Üretim aralığı ×0,80 (1×1, 1×2 saksılarda)", "− 2×3 saksı fiyatı +%50" }),
            ("kasif", new[] { "+ 5×5 tarla ile başlar", "− Saksı fiyatları +%20" }),
            ("alim", new[] { "+ TP kazancı ×1,30", "− Hasat kaynağı ×0,85" }),
            ("gozu_kara", new[] { "+ Sınama ödülünde +1 seçenek", "− Sınama hasadı hedefi ×1,20" }),
            ("genis_orak", new[] { "+ Vuruş yarıçapı ×1,20", "− Doğrudan vuruş hasarı ×0,80" }),
            ("seri_orak", new[] { "+ Saldırı aralığı ×0,80", "− Doğrudan vuruş hasarı ×0,80" }),
        };
        foreach (var (id, want) in tr)
        {
            string text = Strip(StartOptionText.CardText(O(id)));
            Check(text.Split('\n').SequenceEqual(want), $"kart yazısı (tr) {id}: {text.Replace("\n", " / ")}", "beklenen: " + string.Join(" / ", want));
        }
        GameText.Language = "en";
        var en = new (string id, string[] want)[]
        {
            ("elektrikci", new[] { "+ Electric cards unlocked from the start", "− Starting Gold 60 (instead of 80)" }),
            ("fidelerin_ustasi", new[] { "+ Spawn interval ×0.80 (on 1×1, 1×2 planters)", "− 2×3 planter price +50%" }),
            ("kasif", new[] { "+ Starts with a 5×5 field", "− Planter prices +20%" }),
            ("alim", new[] { "+ XP gain ×1.30", "− Harvest resources ×0.85" }),
            ("gozu_kara", new[] { "+ 1 extra choice on Trial rewards", "− Trial harvest target ×1.20" }),
            ("genis_orak", new[] { "+ Hit radius ×1.20", "− Direct hit damage ×0.80" }),
            ("seri_orak", new[] { "+ Attack interval ×0.80", "− Direct hit damage ×0.80" }),
        };
        foreach (var (id, want) in en)
        {
            string text = Strip(StartOptionText.CardText(O(id)));
            Check(text.Split('\n').SequenceEqual(want), $"kart yazısı (en) {id}: {text.Replace("\n", " / ")}", "beklenen: " + string.Join(" / ", want));
        }
        GameText.Language = "tr";
        // SEÇİMİN paneli açıklamaları: Gözü Kara'nın iki satırının altında kısa açıklama var.
        var rows = StartOptionText.Lines(O("gozu_kara"));
        Check(rows.Count == 2 && rows[0].detail == "yine yalnız birini alırsın" && rows[1].detail == "kota aynı kalır",
            "SEÇİMİN paneli açıklamaları (Gözü Kara): " + string.Join(" / ", rows.Select(r => r.head + " | " + r.detail)));

        // İkinci çalıştırma: etkilere ve listelere dokunmaz; Inspector'da değiştirilen değer korunur. Araç sahne açtığı için asset bellekten
        // yeniden yüklenebilir: değer kurulumdan sonra diskten okunur ve test değeri her durumda geri yazılır.
        const string KasifPath = "Assets/ScriptableObjects/StartOptions/Farmers/Kasif.asset";
        SetKasifPrice(KasifPath, 1.3f);
        string second;
        bool kept;
        try
        {
            second = StartSelectionInstaller.Install(false);
            var reloaded = AssetDatabase.LoadAssetAtPath<FarmerSO>(KasifPath);
            kept = reloaded != null && Mathf.Approximately(reloaded.planterPrices[0].multiplier, 1.3f) && !reloaded.comingSoon;
        }
        finally { SetKasifPrice(KasifPath, 1.2f); }
        Check(Line(second, "etkiler") == "etkiler: 0 seçeneğe etki yazıldı (henüz yok kapandı), 0 seçenek oynanabilir listeye taşındı" && kept,
            "kurulum aracı ikinci kez: etkilere ve listelere dokunmadı, Inspector değişikliği (Kâşif fiyatı ×1,3) korundu", Line(second, "etkiler"));
    }

    static void SetKasifPrice(string path, float multiplier)
    {
        var kasif = AssetDatabase.LoadAssetAtPath<FarmerSO>(path);
        var rule = kasif.planterPrices[0];
        rule.multiplier = multiplier;
        kasif.planterPrices[0] = rule;
        EditorUtility.SetDirty(kasif);
        AssetDatabase.SaveAssets();
    }

    // ---------------------------------------------------------------- oyun
    static RoundManager RM => RoundManager.Instance;
    static StatManager Stats => StatManager.Instance;
    static StartLoadoutManager Loadout => StartLoadoutManager.Instance;
    static StartCatalogSO Catalog => StartCatalogSO.Active;
    static StartOptionSO Opt(string id) => Catalog.farmers.Cast<StartOptionSO>().Concat(Catalog.scythes).First(o => o.id == id);
    static int Gold => ResourceManager.Instance.GetResourceAmount(ResourceType.Gold);
    static PlanterSO Planter(string size) => AssetDatabase.LoadAssetAtPath<PlanterSO>($"Assets/ScriptableObjects/Planters/GrassPlanter {size}.asset");
    static StatModifier Mod(StatType s, StatTarget t, ModifierOperation op, float v) => new StatModifier { statType = s, target = t, operation = op, value = v };
    static PlantSO Common => AssetDatabase.FindAssets("t:PlantSO").Select(g => AssetDatabase.LoadAssetAtPath<PlantSO>(AssetDatabase.GUIDToAssetPath(g)))
        .Where(p => p != null && p.rarity == PlantRarity.Common).OrderBy(p => p.name).First();
    static bool Near(float a, float b, float tolerance = 1e-4f) => Mathf.Abs(a - b) <= tolerance * Mathf.Max(1f, Mathf.Abs(b));
    static int Up(int value, decimal factor) => (int)Math.Ceiling(value * factor);

    static SkillNodeSO GridNodeSource => AssetDatabase.LoadAssetAtPath<SkillNodeSO>("Assets/ScriptableObjects/Skill Tree Upgrades/FinalSkillTree/Grid Genişleme I.asset");
    static bool removedElectric;
    static int damageSet;
    static PlanterBrain small;
    static int startGrid;

    // Seçimi kayda yazar (bellekte) ve gerçek run başını çalıştırır; ardından 1. turu başlatır (vuruş yalnız tur içinde atılır).
    static void Use(string farmer, string scythe)
    {
        MetaSave.SetSelection((FarmerSO)Opt(farmer), (ScytheSO)Opt(scythe));
        RM.BeginRun();
        if (Loadout == null || Loadout.Farmer == null || Loadout.Farmer.id != farmer || Loadout.Scythe.id != scythe)
            throw new Exception($"seçim uygulanmadı: {farmer} + {scythe} → {Loadout?.Farmer?.id} + {Loadout?.Scythe?.id}");
        RM.StartNextRound();
        if (GameManager.Instance.CurrentState != GameStates.Round || !RM.IsRoundActive) throw new Exception("tur başlamadı: " + GameManager.Instance.CurrentState);
    }

    static void Tick()
    {
        if (!SessionState.GetBool(Key, false) || !EditorApplication.isPlaying || EditorApplication.isCompiling) return;
        if (phase == 0 && lines.Count == 0)
        {
            lines.AddRange(SessionState.GetString(Key + ".lines", "").Split('\n').Where(l => l.Length > 0));
            pass = SessionState.GetInt(Key + ".pass", 0); fail = SessionState.GetInt(Key + ".fail", 0);
        }
        Application.runInBackground = true;
        EditorApplication.QueuePlayerLoopUpdate();
        double now = EditorApplication.timeSinceStartup;
        if (started == 0) { started = now; next = now + 2; return; }
        if (now - started > 240) { Check(false, "zaman aşımı, adım " + phase); Finish(); return; }
        if (now < next || !TestSession.Ready) return;
        try
        {
            TestAttack.RoundTimerFrozen = true;
            TestAttack.ProductionPaused = true;
            switch (phase)
            {
                case 0: Setup(); break;
                case 1: Elektrikci(); break;
                case 2: FidelerinUstasi(); break;
                case 3: Kasif(); break;
                case 4: Alim(); break;
                case 5: GozuKara(); break;
                case 6: Scythes(); break;
                case 7: Neutral(); Finish(); return;
            }
            phase++;
            next = now + .3;
        }
        catch (Exception e) { Check(false, "adım " + phase + " hata verdi", e.ToString()); Finish(); }
    }

    static void Setup()
    {
        Check(Loadout != null && MetaSave.EditorSessionMemoryOnly, "oturum: seçim yöneticisi var, kayıt yalnız bellekte");
        var all = Catalog.farmers.Cast<StartOptionSO>().Concat(Catalog.scythes).ToList();
        foreach (var o in all) if (o.unlockQuest != null) MetaSave.CompleteQuest(o.unlockQuest, new[] { o });
        Check(all.Count == 12 && all.All(MetaSave.IsUnlocked), $"12 seçeneğin hepsi bu oturumda (bellekte) açıldı ({all.Count(MetaSave.IsUnlocked)})");
        startGrid = GridUnlockManager.Instance.CurrentSize;
        Use("bahcivan", "standart");
        Check(startGrid == 3 && GridUnlockManager.Instance.CurrentSize == 3, "oturum 3×3 açık tarlayla başladı", startGrid.ToString());
        Check(Near(StartLoadoutManager.PriceMultiplier(Planter("2x3")), 1f) && StartLoadoutManager.TrialChoiceBonus == 0 &&
              Near(StartLoadoutManager.TrialTargetMultiplier, 1f) && !StartLoadoutManager.GrantsUnlock(UnlockType.TileBehavior_Electric) &&
              BossRewardManager.OfferSlots(RM.Profile.bossRewards) == RM.Profile.bossRewards.choices,
            $"Bahçıvan + Standart nötr: fiyat ×1, Sınama ödülü {RM.Profile.bossRewards.choices} kart, hedef ×1, kilit yok");
    }

    static SkillNodeSO ElectricNode() => AssetDatabase.FindAssets("t:SkillNodeSO").Select(g => AssetDatabase.LoadAssetAtPath<SkillNodeSO>(AssetDatabase.GUIDToAssetPath(g)))
        .First(n => n != null && n.unlockType == UnlockType.TileBehavior_Electric);

    static void Elektrikci()
    {
        // Güncel denge seti elektrik kartlarını herkese baştan açıyor (bilerek açık deneme). Elektrikçi'nin kendi kilidi ancak o kapalıyken
        // ayırt edilir: bu oturumda bellekte kapatılır, sonda geri açılır.
        var balance = RunBalanceSO.Active;
        removedElectric = balance.startingUnlocks.Remove(UnlockType.TileBehavior_Electric);
        lines.Add($"INFO denge seti elektriği baştan açıyordu: {(removedElectric ? "evet (bu testte geçici kapatıldı)" : "hayır")}");
        SkillNodeSO node = ElectricNode();
        Use("bahcivan", "standart");
        bool closedBefore = !UnlockManager.Instance.IsUnlocked(UnlockType.TileBehavior_Electric) && !SkillTreeManager.HasStartingAccess(node);
        TestStats.SetResource(ResourceType.Gold, 80);
        Use("elektrikci", "standart");
        Check(closedBefore && UnlockManager.Instance.IsUnlocked(UnlockType.TileBehavior_Electric) && SkillTreeManager.HasStartingAccess(node) &&
              StartLoadoutManager.GrantsUnlock(UnlockType.TileBehavior_Electric),
            $"Elektrikçi: elektrik kilidi run başında açık, ağaçta '{node.name}' başlangıçtan açık (Bahçıvan'da kapalıydı)");
        Check(Gold == 60, "Elektrikçi: başlangıç altını 80 → 60", Gold.ToString());
        Use("elektrikci", "standart");
        Check(Gold == 60, "aynı sahnede ikinci run başı: altın farkı katlanmaz", Gold.ToString());
        Use("bahcivan", "standart");
        Check(Gold == 80 && !UnlockManager.Instance.IsUnlocked(UnlockType.TileBehavior_Electric) && !SkillTreeManager.HasStartingAccess(node),
            "Bahçıvan'a dönüş: altın 80, elektrik kilidi kapalı", Gold.ToString());
        TestStats.SetResource(ResourceType.Gold, 5);
        Use("elektrikci", "standart");
        int low = Gold;
        Use("bahcivan", "standart");
        Check(low == 0 && Gold == 5, "elde 20'den az altın varsa yalnız eldeki harcanır (5 → 0), dönüşte 5 geri gelir", $"{low} → {Gold}");
        TestStats.SetResource(ResourceType.Gold, 80);
    }

    static void FidelerinUstasi()
    {
        TestField.ClearField();
        Result placed = TestField.PlacePlanter(Planter("1x1"), new GridPosition(C - 1, C - 1), 0, out small);
        Check(placed.Ok && small != null, "1x1 saksı yerleşti", placed.Message);
        Use("bahcivan", "standart");
        float s0 = small.GetRawSpawnInterval();
        var spawn0 = Sizes.ToDictionary(s => s, s => StatCalculator.ForPlanterRaw(Planter(s), StatType.PlantSpawnRate, Stats.GlobalModifiers, null));
        var price0 = Sizes.ToDictionary(s => s, s => Planter(s).Price);
        float player0 = Stats.GetFinalStat(StatType.PlantSpawnRate, StatTarget.Planter);
        Use("fidelerin_ustasi", "standart");
        float s1 = small.GetRawSpawnInterval();
        var spawn1 = Sizes.ToDictionary(s => s, s => StatCalculator.ForPlanterRaw(Planter(s), StatType.PlantSpawnRate, Stats.GlobalModifiers, null));
        var ratio = Sizes.ToDictionary(s => s, s => spawn1[s] / spawn0[s]);
        Check(Near(s1, s0 * .8f) && Near(ratio["1x1"], .8f) && Near(ratio["1x2"], .8f) && Near(ratio["1x3"], 1f) && Near(ratio["2x2"], 1f) && Near(ratio["2x3"], 1f),
            "Fidelerin Ustası: üretim aralığı 1x1 ve 1x2'de ×0,80, 1x3 / 2x2 / 2x3'te değişmez",
            $"yerleşik 1x1 {s0:0.###} → {s1:0.###} sn · " + string.Join(", ", Sizes.Select(s => $"{s} ×{ratio[s]:0.###}")));
        Check(Near(Stats.GetFinalStat(StatType.PlantSpawnRate, StatTarget.Planter), player0), "kapsamlı modifier saksısız hesaba (global saksı statı) girmez");
        var price1 = Sizes.ToDictionary(s => s, s => Planter(s).Price);
        Check(price1["2x3"] == Up(price0["2x3"], 1.5m) && Sizes.Where(s => s != "2x3").All(s => price1[s] == price0[s]),
            "Fidelerin Ustası: yalnız 2x3 fiyatı ×1,5 (yukarı yuvarlı)", string.Join(", ", Sizes.Select(s => $"{s} {price0[s]}→{price1[s]}")));
    }

    static void Kasif()
    {
        Use("bahcivan", "standart");
        var price0 = Sizes.ToDictionary(s => s, s => Planter(s).Price);
        SkillTreeManager tree = SkillTreeManager.Instance;
        SkillNodeSO node = tree.InTree(GridNodeSource);
        int level0 = node != null ? tree.GetCurrentLevel(node) : -1;
        float grid0 = Stats.GetFinalStat(StatType.GridUnlockSize, StatTarget.Grid);
        Use("kasif", "standart");
        float grid1 = Stats.GetFinalStat(StatType.GridUnlockSize, StatTarget.Grid);
        // 30 Kasım 2026 (kullanıcı): +2 tarla yerine ağaçtaki ilk tarla kademesi "bir level satın alınmış gibi" gelir.
        Check(node != null && level0 == 0 && tree.GetCurrentLevel(node) == 1 && Near(grid1, 5f) && GridUnlockManager.Instance.CurrentSize == 5 &&
              TestField.GridSize == 5 && Loadout.OwnedModifiers.All(m => m.statType != StatType.GridUnlockSize),
            "Kâşif: ağaçta Tarla Genişlemesi I 1. kademe alınmış geldi (bedelsiz), tarla 3×3 → 5×5; +2 modifier'ı yok",
            $"düğüm {node?.name} seviye {level0} → {(node != null ? tree.GetCurrentLevel(node) : -1)}, stat {grid0:0} → {grid1:0}, açık alan {GridUnlockManager.Instance.CurrentSize}");
        var price1 = Sizes.ToDictionary(s => s, s => Planter(s).Price);
        Check(Sizes.All(s => price1[s] == Up(price0[s], 1.2m)), "Kâşif: bütün saksı fiyatları ×1,2 (yukarı yuvarlı)",
            string.Join(", ", Sizes.Select(s => $"{s} {price0[s]}→{price1[s]}")));
        // Sonraki kademe normal satılır ve kendi boyunu verir (7×7, üstüne bir şey eklenmez); son kademe de boşa gitmez.
        SkillNodeTier next = node.tiers[1];
        int gold = ResourceManager.Instance.GetResourceAmount(next.costType);
        TestStats.SetResource(next.costType, gold + next.cost + 100);
        bool bought = tree.TryUpgrade(node);
        float grid2 = Stats.GetFinalStat(StatType.GridUnlockSize, StatTarget.Grid);
        Check(bought && tree.GetCurrentLevel(node) == 2 && Near(grid2, 7f) && GridUnlockManager.Instance.CurrentSize == 7 &&
              ResourceManager.Instance.GetResourceAmount(next.costType) == gold + 100,
            "sonraki kademe normal satıldı (bedeli ödendi): tarla 7×7, eski +2 gibi üst üste binmiyor", $"stat {grid2:0}, açık {GridUnlockManager.Instance.CurrentSize}");
        TestStats.SetResource(next.costType, gold);
        Use("bahcivan", "standart");
        Check(tree.GetCurrentLevel(node) == 0 && Near(Stats.GetFinalStat(StatType.GridUnlockSize, StatTarget.Grid), grid0),
            "Bahçıvan'la yeni run: ağaç sıfır, verilen kademe kalktı", $"seviye {tree.GetCurrentLevel(node)}");
        Use("kasif", "standart");
        PlanterSO probe = Planter("2x2");
        int sink = 0;
        for (int i = 0; i < 10; i++) sink += probe.Price;
        long bytes = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 1000; i++) sink += probe.Price;
        bytes = GC.GetAllocatedBytesForCurrentThread() - bytes;
        Check(bytes == 0 && sink > 0, "fiyat okuması bellek ayırmıyor (1.000 okuma, kurallı seçimle)", bytes + " bayt");
    }

    static int HarvestNineGold()
    {
        TestStats.Add(Mod(StatType.HarvestDamage, StatTarget.Player, ModifierOperation.Set, 1000000f));
        TestStats.Add(Mod(StatType.CritChance, StatTarget.Player, ModifierOperation.Set, 0f));
        TestStats.Add(Mod(StatType.AreaRadius, StatTarget.Player, ModifierOperation.Set, 2.2f));
        int filled = TestField.FillPlants(Common, 1, true);
        int gold = Gold;
        TestAttack.ResetCooldown();
        Result attack = TestAttack.AttackOnce(TestAttack.WorldOf(new GridPosition(C, C)));
        TestStats.Clear();
        if (!attack.Ok || filled != 9) throw new Exception($"hasat vuruşu: {attack.Message} · dolu {filled}");
        return Gold - gold;
    }

    static void Alim()
    {
        TestField.ClearField();
        for (int x = C - 1; x <= C + 1; x++)
            for (int z = C - 1; z <= C + 1; z++)
            {
                TestField.PlacePlanter(Planter("1x1"), new GridPosition(x, z), 0, out PlanterBrain b);
                if (x == C - 1 && z == C - 1) small = b;
            }
        Use("bahcivan", "standart");
        float xp0 = small.GetHarvestXP(), stat0 = Stats.GetFinalStat(StatType.XPGainMultiplier, StatTarget.Planter);
        int gold0 = HarvestNineGold();
        Use("alim", "standart");
        float xp1 = small.GetHarvestXP(), stat1 = Stats.GetFinalStat(StatType.XPGainMultiplier, StatTarget.Planter);
        int gold1 = HarvestNineGold();
        Check(Near(xp1, xp0 * 1.3f) && Near(stat1, stat0 * 1.3f), "Âlim: TP kazancı ×1,30 (saksının hasat TP'si ve global)", $"{xp0:0.###} → {xp1:0.###}");
        Check(Near(StartLoadoutManager.HarvestResourceMultiplier, .85f) && Math.Abs(gold1 - Mathf.RoundToInt(gold0 * .85f)) <= 1,
            "Âlim: gerçek hasatta kaynak ×0,85 (9 bitki)", $"altın {gold0} → {gold1}");
        TestStats.SetResource(ResourceType.Gold, 80);
    }

    static List<BossRewardSO> BuildOffer(int round)
    {
        var m = BossRewardManager.Instance;
        typeof(BossRewardManager).GetField("offerRound", Any).SetValue(m, round);
        typeof(BossRewardManager).GetMethod("BuildOffer", Any).Invoke(m, new object[] { RM.Profile.bossRewards, RM.Calendar.PeriodOf(round) });
        return ((List<BossRewardSO>)typeof(BossRewardManager).GetField("offer", Any).GetValue(m)).ToList();
    }

    static void GozuKara()
    {
        Use("bahcivan", "standart");
        var periods = Enumerable.Range(1, 40).Where(p => RM.Calendar.HasBoss(p)).ToList();
        var target0 = periods.Select(p => RM.BossTargetFor(p)).ToList();
        var quota0 = periods.Select(p => RM.Calendar.QuotaTarget(p)).ToList();
        Check(periods.Count > 0 && periods.Select((p, i) => target0[i] == RM.Profile.BossTargetFor(p)).All(x => x), $"Bahçıvan: Sınama hedefleri profil tablosundaki gibi ({periods.Count} Sınama)");
        Use("gozu_kara", "standart");
        var target1 = periods.Select(p => RM.BossTargetFor(p)).ToList();
        var quota1 = periods.Select(p => RM.Calendar.QuotaTarget(p)).ToList();
        bool scaled = periods.Select((p, i) => target1[i] == (long)Math.Ceiling(target0[i] * 1.2m)).All(x => x);
        Check(scaled && quota1.SequenceEqual(quota0), "Gözü Kara: Sınama hasadı hedefleri ×1,2 (yukarı yuvarlı), kotalar aynı",
            $"{target0[0]}→{target1[0]}, {target0[1]}→{target1[1]}, … {target0.Last()}→{target1.Last()}");
        int choices = RM.Profile.bossRewards.choices;
        Check(StartLoadoutManager.TrialChoiceBonus == 1 && BossRewardManager.OfferSlots(RM.Profile.bossRewards) == Mathf.Min(4, choices + 1),
            $"Gözü Kara: Sınama ödülünde {choices} → {Mathf.Min(4, choices + 1)} kart");
        // Aynı run (aynı tohum) içinde ek seçenekli ve ek seçeneksiz teklif: normal teklifin kartları 4'lüde de var.
        var field = typeof(StartLoadoutManager).GetField("trialChoices", Any);
        List<BossRewardSO> four = null, three = null;
        int round = 0;
        for (int r = 1; r <= RM.MaxRounds; r++)
        {
            if (!RM.IsBossRound(r)) continue;
            field.SetValue(Loadout, 0);
            var normal = BuildOffer(r);
            field.SetValue(Loadout, 1);
            var extra = BuildOffer(r);
            if (normal.Count < choices || extra.Count < choices + 1) continue;
            three = normal; four = extra; round = r;
            break;
        }
        Check(four != null && four.Count == choices + 1 && three.All(four.Contains) && four.Distinct().Count() == four.Count,
            $"R{round} Sınama ödülü: gerçek teklif {three?.Count} → {four?.Count} kart, normal teklifin kartları yine içinde, tekrar yok",
            four != null ? string.Join(", ", four.Select(x => x.name)) : "uygun Sınama bulunamadı");

        // Ödül paneli 4 kartı gösterir ve satır tuvale sığar.
        var panel = Object.FindAnyObjectByType<BossRewardPanelUI>(FindObjectsInactive.Include);
        if (panel == null)
        {
            Canvas canvas = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .First(c => c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay);
            panel = BossRewardPanelUI.Attach(canvas.transform);
        }
        panel.gameObject.SetActive(true);
        Canvas.ForceUpdateCanvases();
        var rootRect = (RectTransform)panel.transform;
        var row = (RectTransform)typeof(BossRewardPanelUI).GetField("row", Any).GetValue(panel);
        var cards = row.Cast<Transform>().Where(t => t.gameObject.activeSelf).Cast<RectTransform>().ToList();
        var outer = new Vector3[4]; rootRect.GetWorldCorners(outer);
        bool inside = cards.All(c => { var k = new Vector3[4]; c.GetWorldCorners(k); return k[0].x >= outer[0].x - .5f && k[2].x <= outer[2].x + .5f; });
        Check(panel.ShownCards == 4 && cards.Count == 4 && inside, "ödül paneli 4 kartı gösterir, kartlar ekranın içinde",
            $"tuval {rootRect.rect.width:0} px, satır ölçeği {row.localScale.x:0.00}");
        panel.gameObject.SetActive(false);
        ((List<BossRewardSO>)typeof(BossRewardManager).GetField("offer", Any).GetValue(BossRewardManager.Instance)).Clear();
    }

    // Tam canlı bitkilerle dolu 3×3'ün ortasına tek gerçek vuruş: hasar alan bitki sayısı ve ortadakinin aldığı hasar (bitki ölmez).
    // Hasarda ±%15 rastgele sapma var (PlayerController): her vuruştan önce aynı tohum, aynı hedef sayısında aynı sapma.
    static (int hits, int centerDamage) Swing()
    {
        TestField.FillPlants(Common, 0, true);
        TestAttack.ResetCooldown();
        UnityEngine.Random.InitState(20261130);
        Result attack = TestAttack.AttackOnce(TestAttack.WorldOf(new GridPosition(C, C)));
        if (!attack.Ok) throw new Exception("vuruş: " + attack.Message);
        int hits = 0;
        for (int x = C - 1; x <= C + 1; x++)
            for (int z = C - 1; z <= C + 1; z++)
            {
                PlantHealth p = TestField.PlantAt(new GridPosition(x, z));
                if (p != null && p.CurrentHealth < p.MaxHealth) hits++;
            }
        PlantHealth center = TestField.PlantAt(new GridPosition(C, C));
        return (hits, center != null ? center.MaxHealth - center.CurrentHealth : 0);
    }

    static void Scythes()
    {
        Use("bahcivan", "standart");
        // Hasar, bitkinin canının altında ve 5'in katı (×0,80 tam sayı çıksın): bitki ölmeden hasar ölçülür.
        TestField.FillPlants(Common, 0, true);
        int max = TestField.PlantAt(new GridPosition(C, C)).MaxHealth, damage = 5 * Mathf.Max(1, max / 2 / 5);
        damageSet = damage;
        if (damage >= max) throw new Exception($"bitki canı ({max}) hasar ölçümü için çok düşük");
        TestStats.Add(Mod(StatType.HarvestDamage, StatTarget.Player, ModifierOperation.Set, damage));
        TestStats.Add(Mod(StatType.CritChance, StatTarget.Player, ModifierOperation.Set, 0f));
        float radius0 = Stats.GetFinalStat(StatType.AreaRadius, StatTarget.Player), attack0 = Stats.GetFinalStat(StatType.AttackSpeed, StatTarget.Player);
        var standart = Swing();
        Use("bahcivan", "genis_orak");
        float radius1 = Stats.GetFinalStat(StatType.AreaRadius, StatTarget.Player);
        var genis = Swing();
        Check(Near(radius1, radius0 * 1.2f) && genis.hits > standart.hits, "Geniş Orak: vuruş yarıçapı ×1,20, gerçek vuruşta 3×3'te daha çok bitki",
            $"yarıçap {radius0:0.###} → {radius1:0.###}, hedef {standart.hits} → {genis.hits}");
        Check(Near(StartLoadoutManager.DirectDamageMultiplier, .8f), "Geniş Orak: doğrudan vuruş hasarı çarpanı ×0,80 (vuruş yolu Seri Orak'la aynı, aşağıda gerçek vuruşla)");
        Use("bahcivan", "seri_orak");
        float attack1 = Stats.GetFinalStat(StatType.AttackSpeed, StatTarget.Player);
        var seri = Swing();
        Check(Near(attack1, attack0 * .8f) && seri.hits == standart.hits && seri.centerDamage < standart.centerDamage &&
              Mathf.Abs(seri.centerDamage - standart.centerDamage * .8f) <= 1f,
            "Seri Orak: saldırı aralığı ×0,80, yarıçap aynı, gerçek vuruşta doğrudan hasar ×0,80 (aynı sapmayla)",
            $"aralık {attack0:0.###} → {attack1:0.###} sn, hasar {standart.centerDamage} → {seri.centerDamage} (hasar ayarı {damageSet})");
        TestStats.Clear();
    }

    static void Neutral()
    {
        Use("bahcivan", "standart");
        Check(Loadout.OwnedModifiers.Count == 0 && Near(StartLoadoutManager.DirectDamageMultiplier, 1f) && Near(StartLoadoutManager.HarvestResourceMultiplier, 1f) &&
              Near(StartLoadoutManager.PriceMultiplier(Planter("2x3")), 1f) && StartLoadoutManager.TrialChoiceBonus == 0 && Near(StartLoadoutManager.TrialTargetMultiplier, 1f) &&
              !StartLoadoutManager.GrantsUnlock(UnlockType.TileBehavior_Electric) && Gold == 80 &&
              Stats.GlobalModifiers.All(m => !(m.statType == StatType.GridUnlockSize && m.operation == ModifierOperation.Flat)),
            "Bahçıvan + Standart'a dönüş: sahiplenilen modifier yok, bütün çarpanlar ve kurallar nötr, altın 80", Gold.ToString());
    }

    static void Check(bool ok, string what, string detail = null)
    {
        if (ok) pass++; else fail++;
        lines.Add($"{(ok ? "PASS" : "FAIL")} {what}{(string.IsNullOrEmpty(detail) ? "" : " — " + detail)}");
    }

    static void Finish()
    {
        try { if (removedElectric) RunBalanceSO.Active?.startingUnlocks.Add(UnlockType.TileBehavior_Electric); removedElectric = false; }
        catch (Exception e) { lines.Add("FAIL geri alma: " + e.Message); fail++; }
        TestAttack.RoundTimerFrozen = false;
        TestAttack.ProductionPaused = false;
        SessionState.SetBool(Key, false);
        Directory.CreateDirectory("Logs");
        File.WriteAllLines(LogFile, new[] { $"{(fail > 0 ? "FAIL" : "PASS")} {pass}/{pass + fail}" }.Concat(lines));
        EditorApplication.Exit(fail > 0 ? 1 : 0);
    }
}
