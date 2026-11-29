using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// Bölüm 3.9 — saksıya özel stat altyapısı (izole kopyada: Tools/run-isolated-verification.ps1 -Method PlanterScopeVerification.RunBatch -Full).
// Doğrular:
//  1) Eski veri "bütün saksılar" okunur, hesap eskisiyle birebir aynıdır: taban kuralı, eski formül (bit düzeyinde), asset ve
//     prefab'lardaki bütün modifier'lar kapsamsız.
//  2) Kapsamlı modifier yalnız eşleşen boyuttaki saksıya uygulanır; karo modifier'ı, rezonans, üretim alt sınırı / nadirliğe taşma,
//     XP, skor ve davranış şansı yollarıyla doğru birleşir; listeden silme ve saksının önbelleği doğru; oyuncu statına sızmaz;
//     toplanan temel güç kartı grubuna karışmaz.
//  3) Saksıya özel taban: saksının kendi değeri > bütün saksılar değeri > saksının asset değeri.
//  4) Yardımcı hesaplar (lab, ekonomi analizörü, simülatör, dükkân) oyunun yolundan hesaplar; lab'in bağımsız aritmetiği aynı sonucu verir.
// Boş sahnede, Play modunda, sentetik grid hücreleriyle çalışır (GameScene gerekmez). Proje seçim dosyasına yazmaz; kendi geçici
// profilini yalnız oturum için kurar ve her çıkış yolunda kaldırır.
[InitializeOnLoad]
public static class PlanterScopeVerification
{
    const string Key = "PlanterScopeVerification";
    const string LogFile = "Logs/PlanterScopeVerification.txt";
    const string SelectionPath = "Assets/Resources/RunProfileSelection.asset";
    // Gerçek karo türleri sırayla dizilir (Su, Kristal, Su, ...): büyük saksılarda XP (bilgelik) ve nadirlik (kristal bahçe) rezonansı açılır.
    // Zar değeri sabittir (üretim −%10, her hücre): beklenen değer hücre sayısından hesaplanır.
    static readonly string[] TilePaths = { "Assets/ScriptableObjects/GridModifiers/Water/Water-Common.asset", "Assets/ScriptableObjects/GridModifiers/Crystal/Crystal-Common.asset" };
    static readonly string[] Sizes = { "1x1", "1x2", "1x3", "2x2", "2x3" };
    static readonly PlanterScope[] Flags = { PlanterScope.Size1x1, PlanterScope.Size1x2, PlanterScope.Size1x3, PlanterScope.Size2x2, PlanterScope.Size2x3 };
    static readonly List<Object> temporary = new();
    static readonly List<string> notes = new();
    static int checks;

    static PlanterScopeVerification() { EditorApplication.update += Tick; }

    public static void RunBatch()
    {
        if (!Application.isBatchMode) throw new Exception("Use the isolated test project for batch verification.");
        SessionState.SetBool(Key, true);
        SessionState.SetString(Key + "Selection", FileHash(SelectionPath));
        EditorApplication.isPaused = false;
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        EditorApplication.EnterPlaymode();
    }

    static void Tick()
    {
        if (!SessionState.GetBool(Key, false) || !EditorApplication.isPlaying || EditorApplication.isCompiling) return;
        SessionState.SetBool(Key, false);
        try
        {
            Run();
            string leak = Cleanup();
            Require(leak == null, "Temizlik: oturum profili kaldırıldı, seçim dosyası değişmedi" + (leak != null ? " — " + leak : ""));
            Write("PASS: " + checks + " kontrol");
            EditorApplication.Exit(0);
        }
        catch (Exception ex)
        {
            string leak = Cleanup();
            Write("FAIL: " + ex.Message + "\n" + ex.StackTrace + "\ntemizlik: " + (leak ?? "tamam"));
            Debug.LogException(ex);
            EditorApplication.Exit(1);
        }
    }

    static void Write(string head)
    {
        Directory.CreateDirectory("Logs");
        File.WriteAllLines(LogFile, new[] { head }.Concat(notes), new UTF8Encoding(false));
    }

    static string Cleanup()
    {
        RunProfileSelectionSO.ClearSessionOverride();
        if (StatManager.Instance != null) StatManager.Instance.ClearGlobalModifiers();
        foreach (Object item in temporary.AsEnumerable().Reverse()) if (item != null) Object.DestroyImmediate(item);
        temporary.Clear();
        var selection = AssetDatabase.LoadAssetAtPath<RunProfileSelectionSO>(SelectionPath);
        string before = SessionState.GetString(Key + "Selection", "");
        if (selection != null && EditorUtility.IsDirty(selection)) return "seçim asset'i bellekte değişti";
        if (before.Length > 0 && before != FileHash(SelectionPath)) return "seçim dosyası diskte değişti";
        return null;
    }

    // ------------------------------------------------------------------ yardımcılar
    static void Require(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
        checks++;
        notes.Add("OK  " + message);
    }
    static void Note(string message) => notes.Add("    " + message);
    static void Near(double actual, double expected, string message) =>
        Require(Math.Abs(actual - expected) <= 1e-4 * Math.Max(1d, Math.Abs(expected)), $"{message}: {actual:0.######} (beklenen {expected:0.######})");
    static void Same(float actual, float expected, string message) =>
        Require(actual == expected || (float.IsNaN(actual) && float.IsNaN(expected)), $"{message}: {actual:R} = {expected:R}");
    static string FileHash(string path)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path)));
    }
    static T Data<T>() where T : ScriptableObject { var value = ScriptableObject.CreateInstance<T>(); temporary.Add(value); return value; }
    static GameObject Go(string name) { var go = new GameObject(name); temporary.Add(go); return go; }
    static void Set(object target, string field, object value) =>
        target.GetType().GetField(field, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(target, value);
    static StatModifier Mod(StatType stat, StatTarget target, ModifierOperation op, float value, PlanterScope planters = PlanterScope.All) =>
        new() { statType = stat, target = target, operation = op, value = value, planters = planters };
    static PlanterSO Asset(string size) => AssetDatabase.LoadAssetAtPath<PlanterSO>($"Assets/ScriptableObjects/Planters/GrassPlanter {size}.asset");

    // Eski taban kuralı (Bölüm 3.5–3.8), burada ayrıca yazılı: denge setinin "bütün saksılar" değeri, yoksa asset, yoksa varsayılan.
    static float OldBase(PlanterSO planter, StatType stat)
    {
        RunBalanceSO balance = RunBalanceSO.Active;
        if (balance != null && balance.planterBaseStats != null)
            foreach (StatEntry entry in balance.planterBaseStats) if (entry != null && entry.statType == stat) return entry.value;
        foreach (StatEntry entry in planter.baseStats) if (entry.statType == stat) return entry.value;
        return StatDefaults.GetDefaultBase(stat);
    }

    static readonly StatType[] PlanterStats =
    {
        StatType.PlantSpawnRate, StatType.RareSpawnChance, StatType.GoldGainMultiplier, StatType.IronGainMultiplier, StatType.StoneGainMultiplier,
        StatType.XPGainMultiplier, StatType.HarvestScoreMultiplier, StatType.ExplosionChance, StatType.DuplicateChance, StatType.PlanterDamageMultiplier,
        StatType.TornadoChance, StatType.BoomerangChance, StatType.ElectricChance,
    };

    // ------------------------------------------------------------------ test
    static void Run()
    {
        PlanterSO[] planters = Sizes.Select(Asset).ToArray();
        Require(planters.All(p => p != null), "Beş saksı asset'i yüklendi (1x1, 1x2, 1x3, 2x2, 2x3)");

        // 1 — Boyut eşlemesi ve kural
        for (int i = 0; i < planters.Length; i++)
            Require(PlanterScopes.Of(planters[i]) == Flags[i], $"{Sizes[i]} saksının kapsamı {Flags[i]}");
        var rotated = Data<PlanterSO>(); rotated.sizeX = 2; rotated.sizeZ = 1;
        Require(PlanterScopes.Of(rotated) == PlanterScope.Size1x2, "Yön önemsiz: 2x1 saksı 1x2 sayılır");
        var odd = Data<PlanterSO>(); odd.sizeX = 3; odd.sizeZ = 3;
        Require(PlanterScopes.Of(odd) == PlanterScope.All && PlanterScopes.Of(null) == PlanterScope.All,
            "Bilinmeyen boyut (3x3) ve saksısız hesap: bayrak yok (yalnız kapsamsız modifier'lar uygulanır)");
        Require(PlanterScopes.Applies(PlanterScope.All, PlanterScope.All) && PlanterScopes.Applies(PlanterScope.All, PlanterScope.Size2x3),
            "Kapsamsız modifier her hesaba uygulanır (saksılı ya da saksısız)");
        Require(!PlanterScopes.Applies(PlanterScope.Size1x1, PlanterScope.All), "Kapsamlı modifier saksısız hesaba (oyuncu statı, saksı belirtmeyen önizleme) uygulanmaz");
        Require(PlanterScopes.Applies(PlanterScope.Size1x1 | PlanterScope.Size1x2, PlanterScope.Size1x2) &&
                !PlanterScopes.Applies(PlanterScope.Size1x1 | PlanterScope.Size1x2, PlanterScope.Size1x3), "Birden çok boyut: yalnız işaretli boyutlar");
        Require(PlanterScopes.Label(PlanterScope.All) == "" && PlanterScopes.Label(PlanterScope.Size1x1 | PlanterScope.Size1x2) == "1x1, 1x2",
            "Lab etiketi: kapsamsız boş, kapsamlı \"1x1, 1x2\"");
        var a = Mod(StatType.PlantSpawnRate, StatTarget.Planter, ModifierOperation.MorePercent, -.2f, PlanterScope.Size1x1);
        var b = Mod(StatType.PlantSpawnRate, StatTarget.Planter, ModifierOperation.MorePercent, -.2f, PlanterScope.Size2x2);
        Require(!a.Equals(b) && a.Equals(Mod(StatType.PlantSpawnRate, StatTarget.Planter, ModifierOperation.MorePercent, -.2f, PlanterScope.Size1x1)),
            "Değer eşitliği kapsamı da karşılaştırır (listeden silme doğru modifier'ı bulur)");

        // 2 — Eski veri ve eski hesap: birebir
        Note("Seçili profil: " + (RunProfileSelectionSO.Active != null ? RunProfileSelectionSO.Active.name : "yok") +
             " · denge seti: " + (RunBalanceSO.Active != null ? RunBalanceSO.Active.name : "yok"));
        int baseChecked = 0;
        foreach (PlanterSO planter in planters)
            foreach (StatType stat in Enum.GetValues(typeof(StatType)))
            {
                float now = planter.GetBaseStat(stat), old = OldBase(planter, stat);
                if (now != old) throw new Exception($"{planter.name} {stat} tabanı değişti: {now:R} ≠ eski kural {old:R}");
                baseChecked++;
            }
        Require(baseChecked == planters.Length * Enum.GetValues(typeof(StatType)).Length,
            $"Seçili profilde taban eski kuralla aynı: {planters.Length} saksı × {Enum.GetValues(typeof(StatType)).Length} stat = {baseChecked} değer");
        foreach (string path in AssetDatabase.FindAssets("t:RunBalanceSO").Select(AssetDatabase.GUIDToAssetPath))
        {
            var balance = AssetDatabase.LoadAssetAtPath<RunBalanceSO>(path);
            Require(balance.planterOwnBaseStats == null || balance.planterOwnBaseStats.Count == 0,
                $"{balance.name}: saksıya özel taban listesi boş (veri değişmedi)");
        }

        // Eski formül ile yeni yol: kapsamsız modifier'larla bit düzeyinde aynı (her saksı × her saksı statı × karışık modifier seti).
        var random = new System.Random(39);
        var global = new List<StatModifier>(); var local = new List<StatModifier>();
        int formulaChecked = 0;
        for (int round = 0; round < 40; round++)
        {
            global.Clear(); local.Clear();
            int count = random.Next(1, 9);
            for (int i = 0; i < count; i++)
            {
                var op = (ModifierOperation)random.Next(0, 3);
                var target = new[] { StatTarget.All, StatTarget.Planter, StatTarget.Player }[random.Next(0, 3)];
                var stat = PlanterStats[random.Next(PlanterStats.Length)];
                float value = (float)(random.NextDouble() * .6 - .3);
                (random.Next(2) == 0 ? global : local).Add(Mod(stat, target, op, value));
            }
            foreach (PlanterSO planter in planters)
                foreach (StatType stat in PlanterStats)
                    foreach (bool includeAll in new[] { true, false })
                    {
                        float old = StatCalculator.Calculate(planter.GetBaseStat(stat), stat, StatTarget.Planter, global, local, includeAll);
                        float now = StatCalculator.ForPlanter(planter, stat, global, local, includeAll);
                        float oldRaw = StatCalculator.CalculateRaw(planter.GetBaseStat(stat), stat, StatTarget.Planter, global, local, includeAll);
                        float nowRaw = StatCalculator.ForPlanterRaw(planter, stat, global, local, includeAll);
                        if (old != now || oldRaw != nowRaw) throw new Exception($"Eski formülden ayrıldı: {planter.name} {stat} {old:R} ≠ {now:R}");
                        formulaChecked++;
                    }
        }
        Require(formulaChecked == 40 * planters.Length * PlanterStats.Length * 2,
            $"Kapsamsız modifier'larla yeni hesap eski formülle bit düzeyinde aynı: {formulaChecked} hesap (40 rastgele set)");

        ScanSerializedModifiers();
        ScanSources();

        // 3 — Saksıya özel taban önceliği (geçici profil, yalnız bu oturum)
        RunProfileSO selected = RunProfileSelectionSO.Active;
        var profile = Data<RunProfileSO>();
        if (selected != null) EditorUtility.CopySerialized(selected, profile);
        var testBalance = Data<RunBalanceSO>();
        testBalance.planterBaseStats = new List<StatEntry> { new() { statType = StatType.PlantSpawnRate, value = 8f } };
        testBalance.planterOwnBaseStats = new List<RunBalanceSO.PlanterBaseStat>
        {
            new() { planter = planters[0], statType = StatType.PlantSpawnRate, value = 6f },
            new() { planter = planters[4], statType = StatType.RareSpawnChance, value = 12f },
        };
        profile.balance = testBalance;
        RunProfileSelectionSO.OverrideForSession(profile);
        Require(RunBalanceSO.Active == testBalance, "Geçici denge seti yalnız oturum için kuruldu");
        Same(planters[0].GetBaseStat(StatType.PlantSpawnRate), 6f, "1x1'in kendi üretim tabanı (6) bütün saksılar değerinden (8) önce gelir");
        Same(planters[1].GetBaseStat(StatType.PlantSpawnRate), 8f, "1x2'nin kendi değeri yok: bütün saksılar değeri (8)");
        Same(planters[4].GetBaseStat(StatType.RareSpawnChance), 12f, "2x3'ün kendi nadirlik tabanı (12) asset değerinden önce gelir");
        Same(planters[3].GetBaseStat(StatType.RareSpawnChance), OldBase(planters[3], StatType.RareSpawnChance), "2x2'nin nadirliği listede yok: asset değeri");
        Require(RunBalanceSO.HasOwnPlanterBase(planters[0], StatType.PlantSpawnRate) && !RunBalanceSO.HasOwnPlanterBase(planters[1], StatType.PlantSpawnRate),
            "Lab için kaynak ayrımı: saksıya özel / bütün saksılar");
        Same(StatCalculator.ForPlanter(planters[0], StatType.PlantSpawnRate, null, null), 6f, "Ortak hesap saksının kendi tabanını kullanır");
        RunProfileSelectionSO.ClearSessionOverride();
        Require(!RunProfileSelectionSO.HasSessionOverride && planters[0].GetBaseStat(StatType.PlantSpawnRate) == OldBase(planters[0], StatType.PlantSpawnRate),
            "Geçici profil kaldırıldı: taban yine seçili profilin değeri");

        // 4 — Gerçek PlanterBrain: karo + rezonans + kapsam
        PlayModeChecks(planters);
        LabChecks();
    }

    // Asset ve prefab'lardaki bütün StatModifier'lar kapsamsız okunur (alan eski dosyalarda yok → 0 = bütün saksılar).
    static void ScanSerializedModifiers()
    {
        int files = 0, modifiers = 0;
        var scoped = new List<string>();
        var paths = AssetDatabase.FindAssets("t:ScriptableObject", new[] { "Assets/ScriptableObjects", "Assets/Resources" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Concat(AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs", "Assets/Resources" }).Select(AssetDatabase.GUIDToAssetPath))
            .Distinct();
        foreach (string path in paths)
        {
            foreach (Object item in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                if (item == null) continue;
                IEnumerable<Object> owners = item is GameObject go ? go.GetComponentsInChildren<Component>(true).Where(c => c != null).Cast<Object>() : new[] { item };
                foreach (Object owner in owners)
                {
                    if (owner is Transform) continue;
                    var so = new SerializedObject(owner);
                    SerializedProperty property = so.GetIterator();
                    bool any = false;
                    while (property.Next(true))
                    {
                        // Liste özelliğinin kendisi de öğe türünün adını taşıyabilir: yalnız tek öğeler sayılır.
                        if (property.propertyType != SerializedPropertyType.Generic || property.isArray || property.type != "StatModifier") continue;
                        any = true; modifiers++;
                        SerializedProperty scope = property.FindPropertyRelative("planters");
                        if (scope == null) throw new Exception($"StatModifier'da 'planters' alanı serileşmiyor: {path} · {property.propertyPath}");
                        if (scope.intValue != 0) scoped.Add(path + " · " + property.propertyPath);
                    }
                    if (any) files++;
                }
            }
        }
        Require(modifiers > 0 && scoped.Count == 0,
            $"Asset ve prefab'lardaki {modifiers} StatModifier ({files} nesne) kapsamsız okunuyor: bütün saksılar, eski davranış" +
            (scoped.Count > 0 ? " — kapsamlı: " + string.Join("; ", scoped.Take(5)) : ""));
    }

    // Saksı statını hesaplayan her kod saksısını söyler: StatTarget.Planter ile yapılan her StatCalculator / lab aritmetiği çağrısı kapsamı
    // (PlanterScopes.Of) geçirir ya da ortak yolu (StatCalculator.ForPlanter) kullanır. Kapsamı atlayan çağrı kapsamlı modifier'ı
    // sessizce kaçırırdı (oyun doğru, araç yanlış).
    static void ScanSources()
    {
        var roots = new[] { "Assets/Scripts", "Assets/Editor/EconomyAnalyzer", "Assets/Editor/MechanicsTestLab" };
        var files = roots.Where(Directory.Exists).SelectMany(r => Directory.GetFiles(r, "*.cs", SearchOption.AllDirectories)).ToList();
        if (File.Exists("Assets/Editor/RunSimulator.cs")) files.Add("Assets/Editor/RunSimulator.cs");
        var call = new Regex(@"(StatCalculator\.Calculate(Raw)?|Arith\.Resolve)\((?:(?!;).)*?;", RegexOptions.Singleline);
        var found = new List<string>();
        int planterCalls = 0;
        foreach (string file in files)
        {
            string unix = file.Replace('\\', '/');
            if (unix.EndsWith("Stats/StatCalculator.cs")) continue;   // ortak yolun kendisi
            if (unix.EndsWith("Verification.cs")) continue;          // testler formülü saksısız (bilerek) sınar; araç / oyun hesabı değil
            string text = File.ReadAllText(file);
            foreach (Match match in call.Matches(text))
            {
                if (!match.Value.Contains("StatTarget.Planter")) continue;
                planterCalls++;
                if (!match.Value.Contains("PlanterScopes.Of(")) found.Add($"{file}:{text.Take(match.Index).Count(c => c == '\n') + 1}");
            }
        }
        int shared = files.Sum(f => Regex.Matches(File.ReadAllText(f), @"StatCalculator\.ForPlanter(Raw)?\(").Count);
        Require(found.Count == 0, $"Kaynak taraması ({files.Count} dosya): saksı hesabının {shared} çağrısı ortak yoldan, {planterCalls} doğrudan çağrının hepsi kapsamı geçiriyor" +
            (found.Count > 0 ? " — kapsamsız: " + string.Join("; ", found) : ""));
    }

    // ------------------------------------------------------------------ oyun içi
    static PlanterBrain Planter(PlanterSO data, TileModifierSO[] tiles, float tileSpawn)
    {
        var grids = new List<GridObject>();
        int cells = data.sizeX * data.sizeZ;
        for (int i = 0; i < cells; i++)
        {
            var cell = Go(data.name + " hücre " + i).AddComponent<GroundCell>();
            var grid = new GridObject(null, new GridPosition(i % data.sizeX, i / data.sizeX));
            grid.SetGroundObject(cell.gameObject); cell.SetGridObject(grid);
            cell.ApplyModifier(tiles[i % tiles.Length], new[] { Mod(StatType.PlantSpawnRate, StatTarget.Planter, ModifierOperation.MorePercent, tileSpawn) });
            grids.Add(grid);
        }
        var brain = Go(data.name).AddComponent<PlanterBrain>();
        brain.Initialize(data, grids);
        foreach (GridObject grid in grids) grid.SetPlanterBrain(brain);
        foreach (PlantSpawner spawner in brain.GetComponentsInChildren<PlantSpawner>()) spawner.enabled = false;
        return brain;
    }

    static StatManager stats;
    static PlanterBrain[] brains;

    struct Snapshot
    {
        public float[] Ordinary, Final; public float Raw, Overflow, Xp, Score;
        public string Resonance;
    }

    static Snapshot Snap(PlanterBrain brain) => new()
    {
        Ordinary = PlanterStats.Select(brain.GetOrdinaryStat).ToArray(),
        Final = PlanterStats.Select(brain.GetFinalStat).ToArray(),
        Raw = brain.GetRawSpawnInterval(), Overflow = brain.GetSpawnOverflowRarity(),
        Xp = brain.GetHarvestXP(), Score = brain.GetHarvestScore(PlantRarity.Common),
        Resonance = string.Join(",", brain.ActiveResonances.Select(r => r.id + "@" + r.requiredCount)),
    };

    static bool Equal(Snapshot x, Snapshot y) =>
        x.Ordinary.SequenceEqual(y.Ordinary) && x.Final.SequenceEqual(y.Final) && x.Raw == y.Raw && x.Overflow == y.Overflow &&
        x.Xp == y.Xp && x.Score == y.Score && x.Resonance == y.Resonance;

    static int Index(StatType stat) => Array.IndexOf(PlanterStats, stat);

    static void PlayModeChecks(PlanterSO[] planters)
    {
        stats = Go("Test stats").AddComponent<StatManager>();
        Set(stats, "coreStatsSO", Data<CoreStatsSO>());
        TileModifierSO[] tiles = TilePaths.Select(AssetDatabase.LoadAssetAtPath<TileModifierSO>).ToArray();
        Require(tiles.All(t => t != null) && tiles[0].modifierType == TileModifierType.Water && tiles[1].modifierType == TileModifierType.Crystal,
            "Gerçek karo türleri: Su ve Kristal (zar: üretim −%10)");
        brains = planters.Select(p => Planter(p, tiles, -.1f)).ToArray();

        Snapshot[] before = brains.Select(Snap).ToArray();
        for (int i = 0; i < brains.Length; i++)
        {
            int cells = planters[i].sizeX * planters[i].sizeZ;
            Near(before[i].Ordinary[Index(StatType.PlantSpawnRate)], planters[i].GetBaseStat(StatType.PlantSpawnRate) * Math.Pow(.9, cells),
                $"{Sizes[i]}: karo modifier'ı saksıya ulaşıyor ({cells} karo hücresi, taban × 0,9^{cells})");
        }
        Note("Rezonans (Su / Kristal karoları): " + string.Join(" | ", brains.Select((x, i) => Sizes[i] + ": " + (before[i].Resonance.Length > 0 ? before[i].Resonance : "yok"))));
        Require(brains[3].ActiveResonances.Count >= 2 && brains[4].ActiveResonances.Count >= 2 && brains[0].ActiveResonances.Count == 0,
            "Rezonans: 2x2 ve 2x3'te XP ve nadirlik rezonansı aktif, 1x1'de yok");

        // a) 1–2 hücreli saksılara üretim ×0,80
        var small = Mod(StatType.PlantSpawnRate, StatTarget.Planter, ModifierOperation.MorePercent, -.2f, PlanterScope.Size1x1 | PlanterScope.Size1x2);
        stats.AddGlobalModifier(small);
        for (int i = 0; i < brains.Length; i++)
        {
            Snapshot now = Snap(brains[i]);
            bool inScope = i <= 1;
            Require(now.Resonance == before[i].Resonance, $"{Sizes[i]}: rezonans kapsamlı modifier'dan etkilenmedi");
            if (inScope)
            {
                Near(now.Ordinary[Index(StatType.PlantSpawnRate)], before[i].Ordinary[Index(StatType.PlantSpawnRate)] * .8, $"{Sizes[i]} kapsamda: üretim × 0,80 (karonun üstüne)");
                Same(now.Final[Index(StatType.PlantSpawnRate)],
                    StatCalculator.Calculate(now.Ordinary[Index(StatType.PlantSpawnRate)], StatType.PlantSpawnRate, StatTarget.Planter, null, brains[i].EditorResonanceModifiers),
                    $"{Sizes[i]}: rezonans kapsamdan sonra, aynı sırayla uygulanıyor");
                for (int s = 0; s < PlanterStats.Length; s++)
                    if (PlanterStats[s] != StatType.PlantSpawnRate && PlanterStats[s] != StatType.RareSpawnChance && now.Final[s] != before[i].Final[s])
                        throw new Exception($"{Sizes[i]} {PlanterStats[s]} değişti; yalnız üretim değişmeliydi");
            }
            else Require(Equal(now, before[i]), $"{Sizes[i]} kapsam dışında: bütün değerler bit düzeyinde aynı");
        }

        // b) Kapsamsız + kapsamlı aynı stat'ta birleşir
        var everyone = Mod(StatType.PlantSpawnRate, StatTarget.Planter, ModifierOperation.MorePercent, -.1f);
        stats.AddGlobalModifier(everyone);
        Near(brains[0].GetOrdinaryStat(StatType.PlantSpawnRate), before[0].Ordinary[Index(StatType.PlantSpawnRate)] * .8 * .9, "1x1: kapsamlı ×0,80 ve herkese ×0,90 birlikte (×0,72)");
        Near(brains[3].GetOrdinaryStat(StatType.PlantSpawnRate), before[3].Ordinary[Index(StatType.PlantSpawnRate)] * .9, "2x2: yalnız herkese ×0,90");
        stats.RemoveGlobalModifier(everyone);

        // c) Toplanan yüzdeler aynı havuzda: kapsamlı +%50 XP (2x2) + herkese +%25 XP
        var xpScoped = Mod(StatType.XPGainMultiplier, StatTarget.Planter, ModifierOperation.AddPercent, .5f, PlanterScope.Size2x2);
        var xpAll = Mod(StatType.XPGainMultiplier, StatTarget.Planter, ModifierOperation.AddPercent, .25f);
        stats.AddGlobalModifier(xpScoped); stats.AddGlobalModifier(xpAll);
        double xpBase(int i) => planters[i].GetBaseStat(StatType.XPGainMultiplier);
        Near(brains[3].GetOrdinaryStat(StatType.XPGainMultiplier), xpBase(3) * 1.75, "2x2: kapsamlı ve kapsamsız yüzdeler toplanır (1 + 0,50 + 0,25)");
        Near(brains[0].GetOrdinaryStat(StatType.XPGainMultiplier), xpBase(0) * 1.25, "1x1: yalnız kapsamsız yüzde");
        Near(brains[3].GetHarvestXP() / before[3].Xp, 1.75, "2x2 hasat XP'si gerçekten ×1,75");
        Same(brains[3].GetFinalStat(StatType.XPGainMultiplier), StatCalculator.Calculate(brains[3].GetOrdinaryStat(StatType.XPGainMultiplier), StatType.XPGainMultiplier,
            StatTarget.Planter, null, brains[3].EditorResonanceModifiers), "2x2: XP rezonansı kapsamlı katkının üstüne, aynı sırayla uygulanıyor");
        stats.RemoveGlobalModifier(xpScoped); stats.RemoveGlobalModifier(xpAll);

        // d) Hasat skoru yolu (All hedefini almayan saksı hesabı) ve davranış şansı
        var scoreScoped = Mod(StatType.HarvestScoreMultiplier, StatTarget.Planter, ModifierOperation.MorePercent, 1f, PlanterScope.Size2x3);
        stats.AddGlobalModifier(scoreScoped);
        Near(brains[4].GetHarvestScore(PlantRarity.Common) / before[4].Score, 2, "2x3: hasat skoru ×2");
        Same(brains[2].GetHarvestScore(PlantRarity.Common), before[2].Score, "1x3: hasat skoru aynı");
        stats.RemoveGlobalModifier(scoreScoped);
        var explosion = Mod(StatType.ExplosionChance, StatTarget.Planter, ModifierOperation.Flat, .3f, PlanterScope.Size1x3);
        stats.AddGlobalModifier(explosion);
        Near(brains[2].GetFinalStat(StatType.ExplosionChance) - before[2].Final[Index(StatType.ExplosionChance)], .3, "1x3: patlama şansı +0,30");
        Same(brains[1].GetFinalStat(StatType.ExplosionChance), before[1].Final[Index(StatType.ExplosionChance)], "1x2: patlama şansı aynı");
        stats.RemoveGlobalModifier(explosion);

        // e) Alt sınır ve nadirliğe taşma
        stats.RemoveGlobalModifier(small);
        var fast = Mod(StatType.PlantSpawnRate, StatTarget.Planter, ModifierOperation.MorePercent, -.95f, PlanterScope.Size1x1);
        stats.AddGlobalModifier(fast);
        float raw = brains[0].GetRawSpawnInterval();
        Require(raw < StatCalculator.MinimumSpawnInterval, $"1x1 ham üretim aralığı tabanın altında: {raw:0.###} sn");
        Same(brains[0].GetFinalStat(StatType.PlantSpawnRate), StatCalculator.MinimumSpawnInterval, "1x1: üretim alt sınırda (0,5 sn)");
        Near(brains[0].GetFinalStat(StatType.RareSpawnChance) - before[0].Final[Index(StatType.RareSpawnChance)], StatCalculator.SpawnOverflowRarity(raw),
            "1x1: tabandan taşan hız nadirliğe dönüştü");
        Require(Equal(Snap(brains[3]), before[3]), "2x2: alt sınır / taşma hesabı etkilenmedi");
        stats.RemoveGlobalModifier(fast);

        // f) Listeden silme ve önbellek: yalnız kapsamı farklı iki modifier
        var only1x1 = Mod(StatType.GoldGainMultiplier, StatTarget.Planter, ModifierOperation.MorePercent, .5f, PlanterScope.Size1x1);
        var only2x2 = Mod(StatType.GoldGainMultiplier, StatTarget.Planter, ModifierOperation.MorePercent, .5f, PlanterScope.Size2x2);
        stats.AddGlobalModifier(only1x1); stats.AddGlobalModifier(only2x2);
        int countBefore = stats.GlobalModifiers.Count;
        stats.RemoveGlobalModifier(only1x1);
        Require(stats.GlobalModifiers.Count == countBefore - 1 && stats.GlobalModifiers.Contains(only2x2) && !stats.GlobalModifiers.Contains(only1x1),
            "Silme kapsamıyla eşleşen modifier'ı çıkardı (yalnız kapsamı farklı eşi kaldı)");
        Same(brains[0].GetFinalStat(StatType.GoldGainMultiplier), before[0].Final[Index(StatType.GoldGainMultiplier)], "1x1: altın çarpanı geri döndü (önbellek yenilendi)");
        Near(brains[3].GetFinalStat(StatType.GoldGainMultiplier) / before[3].Final[Index(StatType.GoldGainMultiplier)], 1.5, "2x2: altın ×1,5 sürüyor");
        stats.RemoveGlobalModifier(only2x2);

        // g) Oyuncu statına sızmaz
        stats.ClearGlobalModifiers();
        float crit = stats.GetFinalStat(StatType.CritChance, StatTarget.Player);
        var scopedAll = Mod(StatType.CritChance, StatTarget.All, ModifierOperation.Flat, .2f, PlanterScope.Size1x1);
        stats.AddGlobalModifier(scopedAll);
        Same(stats.GetFinalStat(StatType.CritChance, StatTarget.Player), crit, "Kapsamlı (All hedefli) modifier oyuncu statına uygulanmadı");
        stats.RemoveGlobalModifier(scopedAll);
        var plainAll = Mod(StatType.CritChance, StatTarget.All, ModifierOperation.Flat, .2f);
        stats.AddGlobalModifier(plainAll);
        Near(stats.GetFinalStat(StatType.CritChance, StatTarget.Player), StatCalculator.ClampStat(StatType.CritChance, crit + .2f), "Kapsamsız All modifier oyuncuya eskisi gibi uygulanıyor");
        stats.RemoveGlobalModifier(plainAll);

        // h) Toplanan temel güç kartı grubuna karışmaz
        var grouped = Mod(StatType.PlantSpawnRate, StatTarget.Planter, ModifierOperation.MorePercent, -.1f, PlanterScope.Size1x2);
        stats.AddToSummedGroup(grouped);
        Require(stats.SummedGroupTotal(StatType.PlantSpawnRate, StatTarget.Planter) == 0f && stats.GlobalModifiers.Contains(grouped),
            "Kapsamlı modifier toplanan gruba girmez, normal modifier olarak eklenir");
        Near(brains[1].GetOrdinaryStat(StatType.PlantSpawnRate), before[1].Ordinary[Index(StatType.PlantSpawnRate)] * .9, "...ve yalnız 1x2'ye uygulanır");
        Same(brains[0].GetOrdinaryStat(StatType.PlantSpawnRate), before[0].Ordinary[Index(StatType.PlantSpawnRate)], "...1x1 aynı");

        // i) Hepsi kalkınca saksılar başlangıç değerlerine bit düzeyinde döner
        stats.ClearGlobalModifiers();
        for (int i = 0; i < brains.Length; i++) Require(Equal(Snap(brains[i]), before[i]), $"{Sizes[i]}: modifier'lar kalkınca bütün değerler başlangıçla aynı");
    }

    // Lab: kaynak dökümü ve inceleme metni kapsamı gösteriyor; bağımsız aritmetik oyunla aynı.
    static void LabChecks()
    {
        var scoped = Mod(StatType.PlantSpawnRate, StatTarget.Planter, ModifierOperation.MorePercent, -.2f, PlanterScope.Size1x1 | PlanterScope.Size1x2);
        stats.AddGlobalModifier(scoped);
        var sources = new List<MechanicsTestLab.StatSource>();
        int Scoped(PlanterBrain brain)
        {
            MechanicsTestLab.StatSources.Collect(StatType.PlantSpawnRate, StatTarget.Planter, brain, sources);
            return sources.Count(x => x.Kind != MechanicsTestLab.SourceKind.Tile && x.Kind != MechanicsTestLab.SourceKind.Base &&
                                      x.Operation == ModifierOperation.MorePercent && Math.Abs(x.Value + .2f) < 1e-6f);
        }
        int small = Scoped(brains[0]), large = Scoped(brains[3]);
        Require(small == 1 && large == 0, $"Lab kaynak dökümü: kapsamlı katkı 1x1'de var, 2x2'de yok ({small} / {large})");
        var text = new StringBuilder();
        MechanicsTestLab.TestInspector.ExplainStat(StatType.PlantSpawnRate, StatTarget.Planter, brains[0], text);
        Require(text.ToString().Contains("yalnız 1x1, 1x2"), "Lab inceleme metni kapsamı yazıyor (\"yalnız 1x1, 1x2\")");
        text.Clear();
        MechanicsTestLab.TestInspector.ExplainStat(StatType.PlantSpawnRate, StatTarget.Planter, brains[3], text);
        Require(!text.ToString().Contains("yalnız 1x1, 1x2"), "2x2'nin inceleme metninde kapsamlı katkı yok");

        for (int i = 0; i < brains.Length; i++)
        {
            var locals = new List<StatModifier>(brains[i].LocalModifiers);
            double arith = MechanicsTestLab.Arith.Resolve(brains[i].EditorData.GetBaseStat(StatType.PlantSpawnRate), StatType.PlantSpawnRate, StatTarget.Planter,
                stats.GlobalModifiers, locals, true, PlanterScopes.Of(brains[i].EditorData));
            Near(arith, brains[i].GetOrdinaryStat(StatType.PlantSpawnRate), $"{Sizes[i]}: lab'in bağımsız aritmetiği oyunla aynı");
        }
        stats.RemoveGlobalModifier(scoped);
    }
}
