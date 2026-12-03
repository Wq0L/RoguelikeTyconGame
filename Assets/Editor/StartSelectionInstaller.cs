using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Seçim ekranı (çiftçi / tırpan) kurulum, güncelleme ve önizleme aracı (29 Kasım 2026; AGENTS.md editörde düzenleme kuralı).
//   Tools > Comic UI > Seçim Ekranı: Kur - Güncelle        eksik olanı kurar, önizlemeyi yeniler; mevcut prefab düzenlerine dokunmaz
//   Tools > Comic UI > Seçim Ekranı: Önizlemeyi Yenile      yalnız kartları katalogdan yeniden doldurur
//   Tools > Comic UI > Seçim Ekranı: Prefab'ları Sıfırdan Kur  (onay ister) prefab'ları bu dosyadaki ilk tasarımla yeniden yazar
// Kurduğu / yönettiği öğeler:
//   - Veri: başlangıç ikonları (Assets/Art/StartIcons, Sprite olarak) her içeriğin icon alanına (boşsa); eskiden "henüz yok" olan 5 çiftçi
//     ve 2 tırpanın asset'leri, etkileri (Bölüm 3.9.3, OptionEffects) ve katalogdaki oynanabilir listeye taşınmaları.
//   - Assets/Materials/UI/StartVignette.mat (kenarlardan lacivert tram, HalftoneVignette).
//   - Assets/Resources/UI/StartSelection/: StartFarmerCard, StartScytheCard, StartSelectionPanel prefab'ları.
//   - Panel prefab'ında kartlar katalogdan önizlenmiş (iç içe kart prefab'ları; oyun aynı kartları kullanır ve doldurur).
//   - MenuScene: panelin prefab örneği ana menü panelinin yanında (kapalı).
// Önizleme oyunla aynı yolu kullanır (StartSelectionPanelUI.PreviewInEditor → SyncCards + Refresh); kayıt dosyasını okumaz, yazmaz.
// Tekrar çalışınca çoğaltmaz: kartlar sırayla yeniden kullanılır, sahnedeki örnek ve asset'ler adıyla bulunur.
// Toplu: Unity -batchmode -projectPath <kök> -executeMethod StartSelectionInstaller.InstallBatch
public static class StartSelectionInstaller
{
    public const string Folder = "Assets/Resources/UI/StartSelection";
    public const string PanelPath = Folder + "/StartSelectionPanel.prefab";
    public const string FarmerCardPath = Folder + "/StartFarmerCard.prefab";
    public const string ScytheCardPath = Folder + "/StartScytheCard.prefab";
    public const string MenuScenePath = "Assets/Scenes/MenuScene.unity";
    public const string VignettePath = "Assets/Materials/UI/StartVignette.mat";
    public const string IconFolder = "Assets/Art/StartIcons";
    const string Pack = "Assets/Resources/ComicPack/", Hud = "Assets/Resources/HudKit/";
    const string ExoPath = "Assets/Art/UI/ComicToon/Fonts/Exo2-BlackItalic SDF.asset";
    const string CatalogPath = "Assets/Resources/StartCatalog.asset";

    static readonly Color Ink = new Color32(54, 39, 54, 255), Muted = new Color32(110, 96, 110, 255), LockCream = new Color32(255, 236, 196, 255);
    // Palet (Docs/UI-Dili §2 + seçim ekranı kararı 29 Kasım): lacivert pencere, bölüm tonları lacivertten renk döndürülerek (aynı
    // doygunluk ve açıklık), krem içerik, yeşil seçili.
    static readonly Color FarmerTone = HSL(190f, .45f, .25f), ScytheTone = HSL(255f, .45f, .25f), Chosen = new Color32(62, 154, 75, 255);
    static readonly Color VignetteInk = new Color32(12, 16, 34, 255);

    // Henüz oyunda olmayan içerik (Docs/Bolum3-1 §3.4–3.5): asset adı, kimlik, sıra; ad / tarz / etki satırları çeviri tablosunda.
    static readonly (string asset, string id, string name, string style)[] SoonFarmers =
    {
        ("Elektrikci", "elektrikci", "Elektrikçi", "Elektrik kartlarıyla erkenden güçlenirsin."),
        ("FidelerinUstasi", "fidelerin_ustasi", "Fidelerin Ustası", "Küçük saksılarla çok sayıda rezonans kurarsın."),
        ("Kasif", "kasif", "Kâşif", "Daha geniş bir tarlayla başlarsın."),
        ("Alim", "alim", "Âlim", "Yavaş başlarsın, seviye atladıkça güçlenirsin."),
        ("GozuKara", "gozu_kara", "Gözü Kara", "Daha zor Sınamalara girer, daha çok ödül arasından seçersin."),
    };
    static readonly (string asset, string id, string name, string style)[] SoonScythes =
    {
        ("GenisOrak", "genis_orak", "Geniş Orak", "Geniş bir alana vurur, yumuşak bitkileri topluca biçersin."),
        ("SeriOrak", "seri_orak", "Seri Orak", "Sık vurur, hedeften hedefe hızla geçersin."),
    };

    // ------------------------------------------------------------------ menü
    [MenuItem("Tools/Comic UI/Seçim Ekranı: Kur - Güncelle")]
    public static void FromMenu()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Debug.Log(Install(false));
    }

    [MenuItem("Tools/Comic UI/Seçim Ekranı: Önizlemeyi Yenile")]
    public static void RefreshPreviewMenu() => Debug.Log(BakePreview());

    [MenuItem("Tools/Comic UI/Seçim Ekranı: Prefab'ları Sıfırdan Kur")]
    public static void RebuildMenu()
    {
        if (!EditorUtility.DisplayDialog("Seçim ekranı", "Kart ve panel prefab'ları bu aracın ilk tasarımıyla yeniden yazılacak. " +
                "Prefab'larda elle yapılmış düzenlemeler kaybolur (sahnedeki örnek ve asset bağlantıları korunur). Devam?", "Sıfırdan kur", "Vazgeç")) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Debug.Log(Install(true));
    }

    public static void InstallBatch()
    {
        int code = 0;
        try { Debug.Log("START_SELECTION_INSTALL\n" + Install(false)); }
        catch (Exception e) { Debug.LogException(e); code = 1; }
        EditorApplication.Exit(code);
    }

    public static string Install(bool rebuild)
    {
        var report = new List<string>();
        report.Add(EnsureData());
        report.Add(EnsureVignette());
        report.Add(EnsureCard(false, rebuild));
        report.Add(EnsureCard(true, rebuild));
        report.Add(EnsurePanel(rebuild));
        report.Add(BakePreview());
        report.Add(EnsureSceneInstance());
        return string.Join("\n", report);
    }

    // ------------------------------------------------------------------ veri
    static string EnsureData()
    {
        int icons = 0, created = 0, listed = 0;
        foreach (string path in Directory.GetFiles(IconFolder, "*.png").Select(p => p.Replace('\\', '/')))
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null || importer.textureType == TextureImporterType.Sprite && importer.maxTextureSize == 256 && importer.alphaIsTransparency) continue;
            importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true; importer.sRGBTexture = true; importer.mipmapEnabled = true;
            importer.maxTextureSize = 256; importer.textureCompression = TextureImporterCompression.Compressed;
            importer.wrapMode = TextureWrapMode.Clamp; importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }
        var catalog = AssetDatabase.LoadAssetAtPath<StartCatalogSO>(CatalogPath);
        if (catalog == null) throw new Exception("StartCatalog yok: " + CatalogPath);
        bool firstPlaceholders = catalog.comingSoonFarmers.Count == 0 && catalog.comingSoonScythes.Count == 0;
        created += Placeholders<FarmerSO>(SoonFarmers, "Farmers", catalog.comingSoonFarmers, 100, ref listed);
        created += Placeholders<ScytheSO>(SoonScythes, "Scythes", catalog.comingSoonScythes, 100, ref listed);
        if (firstPlaceholders && listed > 0) catalog.showComingSoon = true;   // kullanıcı kararı: görünsün (sonra Inspector'dan)
        string effects = EnsureOptionEffects(catalog);
        EditorUtility.SetDirty(catalog);
        foreach (StartOptionSO option in catalog.farmers.Cast<StartOptionSO>().Concat(catalog.scythes).Concat(catalog.comingSoonFarmers).Concat(catalog.comingSoonScythes))
        {
            if (option == null || option.icon != null) continue;   // elle seçilmiş ikona dokunma
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconFolder}/{option.id}.png");
            if (sprite == null) continue;
            option.icon = sprite;
            EditorUtility.SetDirty(option);
            icons++;
        }
        string quests = EnsureQuests(catalog);
        AssetDatabase.SaveAssets();
        return $"veri: {icons} ikon bağlandı, {created} yer tutucu oluşturuldu, {listed} kataloğa eklendi (henüz yok listesi görünür: {catalog.showComingSoon})\n{effects}\n{quests}";
    }

    // ------------------------------------------------------------------ açılma koşulları
    // 30 Kasım 2026, kullanıcı onayı: tek run'da her şey açılmasın; 3–4 run, bazıları 5 run; birkaçı kolay, kalanı zor. Birikimli görevlerde
    // ilerleme run'lar boyunca toplanır; en iyi deneme görevlerinde tek run'ın değeri sayılır. Bahçıvan ve Standart baştan açık (listede yok).
    // Görev asset'i ilk kurulumda bu tabloyla oluşturulur ve o anda seçeneğe bağlanır; sonra değerler (hedef, metin) ve bağlantılar
    // Inspector'dan değiştirilebilir, araç tekrar çalışınca onları ezmez. Sayılar ölçüme göre yer tutucudur (Play testinden sonra ayarlanır).
    public const string QuestFolder = "Assets/ScriptableObjects/StartOptions/Quests";
    const string LegacyQuestId = "legendary_5_run";   // eski "tek denemede 5 Efsanevi": Seçici'nin yeni görevi yerine geçer
    public static readonly (string asset, string id, QuestCounter counter, int target, string text, string option)[] Quests =
    {
        ("HarvestTotal1000", "harvest_total_1000", QuestCounter.TotalHarvests, 1000, "Toplam 1.000 bitki hasat et", "tuccar"),
        ("DirectTotal2000", "direct_total_2000", QuestCounter.TotalDirectHarvests, 2000, "Tırpanla toplam 2.000 bitki hasat et", "dar_kesim"),
        ("LegendaryTotal150", "legendary_total_150", QuestCounter.TotalLegendaryHarvests, 150, "Toplam 150 Efsanevi bitki hasat et", "secici_yetistirici"),
        ("ElectricTotal600", "electric_total_600", QuestCounter.TotalElectricHarvests, 600, "Elektrikle toplam 600 bitki hasat et", "elektrikci"),
        ("LevelsTotal150", "levels_total_150", QuestCounter.TotalLevelsGained, 150, "Toplam 150 seviye atla", "alim"),
        ("SmallPlanters30", "small_planters_30", QuestCounter.TotalSmallPlantersPlaced, 30, "Toplam 30 tane 1 ya da 2 hücreli saksı yerleştir", "fidelerin_ustasi"),
        ("AttacksTotal2500", "attacks_total_2500", QuestCounter.TotalAttacks, 2500, "Tırpanını toplam 2.500 kez savur", "seri_orak"),
        ("ReachRound35", "reach_round_35", QuestCounter.RoundReachedInRun, 35, "Tek denemede 35. tura ulaş", "kasif"),
        ("NineInOne", "nine_in_one", QuestCounter.HarvestsInOneAttack, 9, "Tek vuruşta 9 bitki hasat et", "genis_orak"),
        ("WinRun", "win_run", QuestCounter.RunsWon, 1, "Bir denemeyi kazan", "gozu_kara"),
    };

    static string EnsureQuests(StartCatalogSO catalog)
    {
        int created = 0, linked = 0, listed = 0;
        // Silinmiş görev asset'i katalogda boş referans bırakır (oyun boş görevi atlar ama liste kirlenir): temizlenir.
        int missing = catalog.quests.RemoveAll(q => q == null);
        var options = catalog.farmers.Cast<StartOptionSO>().Concat(catalog.scythes).Concat(catalog.comingSoonFarmers).Concat(catalog.comingSoonScythes)
            .Where(o => o != null).ToList();
        var existing = AssetDatabase.FindAssets("t:QuestSO", new[] { QuestFolder }).Select(g => AssetDatabase.LoadAssetAtPath<QuestSO>(AssetDatabase.GUIDToAssetPath(g)))
            .Where(q => q != null).ToList();
        QuestSO legacy = existing.FirstOrDefault(q => q.id == LegacyQuestId);
        foreach (var row in Quests)
        {
            QuestSO quest = existing.FirstOrDefault(q => q.id == row.id);
            bool fresh = quest == null;
            if (fresh)
            {
                quest = ScriptableObject.CreateInstance<QuestSO>();
                quest.id = row.id; quest.counter = row.counter; quest.target = row.target; quest.description = row.text;
                AssetDatabase.CreateAsset(quest, $"{QuestFolder}/{row.asset}.asset");
                created++;
            }
            if (!catalog.quests.Contains(quest)) { catalog.quests.Add(quest); listed++; }
            StartOptionSO option = options.FirstOrDefault(o => o.id == row.option);
            // Yalnız görev ilk kez kurulurken (ya da seçenek hâlâ eski görevi gösteriyorsa) bağlanır: sonradan elle açık bırakılan seçenek kilitlenmez.
            if (option != null && option.unlockQuest != quest && (fresh && option.unlockQuest == null || legacy != null && option.unlockQuest == legacy))
            {
                option.unlockQuest = quest;
                EditorUtility.SetDirty(option);
                linked++;
            }
        }
        string old = "eski görev yok";
        if (legacy != null)
        {
            bool unlisted = catalog.quests.Remove(legacy);
            bool used = options.Any(o => o.unlockQuest == legacy);
            if (!used) AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(legacy));
            old = $"eski görev ({LegacyQuestId}) {(unlisted ? "listeden çıktı" : "listede değildi")}, {(used ? "hâlâ bağlı: silinmedi" : "silindi")}";
        }
        EditorUtility.SetDirty(catalog);
        return $"görevler: {created} oluşturuldu, {linked} seçeneğe bağlandı, {listed} göreve liste yeri açıldı, {old}" +
               (missing > 0 ? $", {missing} boş görev referansı listeden çıktı" : "");
    }

    static int Placeholders<T>((string asset, string id, string name, string style)[] items, string sub, List<T> list, int order, ref int listed) where T : StartOptionSO
    {
        int created = 0;
        string folder = "Assets/ScriptableObjects/StartOptions/" + sub;
        for (int i = 0; i < items.Length; i++)
        {
            string path = $"{folder}/{items[i].asset}.asset";
            var so = AssetDatabase.LoadAssetAtPath<T>(path);
            if (so == null)
            {
                so = ScriptableObject.CreateInstance<T>();
                so.id = items[i].id; so.displayName = items[i].name; so.playstyle = items[i].style;
                so.sortOrder = order + i; so.comingSoon = true;
                AssetDatabase.CreateAsset(so, path);
                created++;
            }
            if (so.comingSoon && !list.Contains(so)) { list.Add(so); listed++; }
        }
        return created;
    }

    // ------------------------------------------------------------------ etkiler (Bölüm 3.9.3)
    // 30 Kasım 2026, kullanıcı: "henüz yok" kalkacak, yedisi de görevli kilitle gelecek. Değerler Bölüm 3.1 planındaki önizleme
    // satırlarından (kullanıcının gördüğü kart yazıları); dengelenmiş değil, Play testinden sonra ayarlanır.
    // Araç bir seçeneğe veriyi yalnız o seçenek hâlâ "henüz yok" iken bir kez yazar, sonra kutuyu kapatır: Inspector'da yapılan sonraki
    // değişiklikler ezilmez. Kutusu kapalı seçenek her çalışmada oynanabilir listeye alınır ve henüz yok listesinden çıkar.
    static StatModifier Mod(StatType stat, StatTarget target, ModifierOperation operation, float value, PlanterScope planters = PlanterScope.All) =>
        new StatModifier { statType = stat, target = target, operation = operation, value = value, planters = planters };

    static void OptionEffects(StartOptionSO o)
    {
        switch (o.id)
        {
            case "elektrikci":
                o.startingUnlocks = new List<UnlockType> { UnlockType.TileBehavior_Electric };
                o.startingGoldDelta = -20;
                break;
            case "fidelerin_ustasi":
                o.modifiers = new List<StatModifier> { Mod(StatType.PlantSpawnRate, StatTarget.Planter, ModifierOperation.MorePercent, -.20f, PlanterScope.Size1x1 | PlanterScope.Size1x2) };
                o.planterPrices = new List<StartOptionSO.PlanterPriceRule> { new() { planters = PlanterScope.Size2x3, multiplier = 1.5f } };
                break;
            case "kasif":
                // 30 Kasım 2026 (kullanıcı): +2 tarla yerine ağaçtaki ilk tarla kademesi alınmış gelir ("bir level satın alınmış gibi").
                o.startingNodes = KasifNodes();
                o.planterPrices = new List<StartOptionSO.PlanterPriceRule> { new() { planters = PlanterScope.All, multiplier = 1.2f } };
                break;
            case "alim":
                o.modifiers = new List<StatModifier> { Mod(StatType.XPGainMultiplier, StatTarget.Planter, ModifierOperation.MorePercent, .30f) };
                o.harvestResourceMultiplier = .85f;
                break;
            case "gozu_kara":
                o.trialChoiceBonus = 1;
                o.trialTargetMultiplier = 1.2f;
                break;
            case "genis_orak":
                o.modifiers = new List<StatModifier> { Mod(StatType.AreaRadius, StatTarget.Player, ModifierOperation.MorePercent, .20f) };
                o.directDamageMultiplier = .8f;
                break;
            case "seri_orak":
                o.modifiers = new List<StatModifier> { Mod(StatType.AttackSpeed, StatTarget.Player, ModifierOperation.MorePercent, -.20f) };
                o.directDamageMultiplier = .8f;
                break;
        }
    }

    const string GridNodePath = "Assets/ScriptableObjects/Skill Tree Upgrades/FinalSkillTree/Grid Genişleme I.asset";

    static List<StartOptionSO.SkillNodeLevel> KasifNodes()
    {
        var node = AssetDatabase.LoadAssetAtPath<SkillNodeSO>(GridNodePath);
        if (node == null) throw new Exception("tarla düğümü yok: " + GridNodePath);
        return new List<StartOptionSO.SkillNodeLevel> { new() { node = node, level = 1 } };
    }

    static string EnsureOptionEffects(StartCatalogSO catalog)
    {
        int written = 0, moved = 0;
        written += Convert(SoonFarmers, "Farmers", catalog.farmers, catalog.comingSoonFarmers, ref moved);
        written += Convert(SoonScythes, "Scythes", catalog.scythes, catalog.comingSoonScythes, ref moved);
        return $"etkiler: {written} seçeneğe etki yazıldı (henüz yok kapandı), {moved} seçenek oynanabilir listeye taşındı" + MigrateKasif();
    }

    // Göç (30 Kasım 2026): ilk sürümde Kâşif'e "+2 tarla" modifier'ı yazılmıştı; tam o değer duruyorsa ağaç kademesine çevrilir.
    // Elle değiştirilmiş veri (başka değer, ya da kademe zaten varsa) olduğu gibi kalır.
    static string MigrateKasif()
    {
        var kasif = AssetDatabase.LoadAssetAtPath<FarmerSO>("Assets/ScriptableObjects/StartOptions/Farmers/Kasif.asset");
        if (kasif == null || kasif.comingSoon || (kasif.startingNodes != null && kasif.startingNodes.Count > 0)) return "";
        int old = kasif.modifiers.FindIndex(m => m.statType == StatType.GridUnlockSize && m.target == StatTarget.Grid &&
                                                 m.operation == ModifierOperation.Flat && Mathf.Approximately(m.value, 2f));
        if (old < 0) return "";
        kasif.modifiers.RemoveAt(old);
        kasif.startingNodes = KasifNodes();
        EditorUtility.SetDirty(kasif);
        return ", Kâşif +2 tarla yerine Tarla Genişlemesi I kademesine geçti";
    }

    static int Convert<T>((string asset, string id, string name, string style)[] items, string sub, List<T> playable, List<T> soon, ref int moved) where T : StartOptionSO
    {
        int written = 0;
        foreach (var item in items)
        {
            var so = AssetDatabase.LoadAssetAtPath<T>($"Assets/ScriptableObjects/StartOptions/{sub}/{item.asset}.asset");
            if (so == null) continue;
            if (so.comingSoon)
            {
                OptionEffects(so);
                so.comingSoon = false;
                EditorUtility.SetDirty(so);
                written++;
            }
            bool changed = soon.Remove(so);
            if (!playable.Contains(so)) { playable.Add(so); changed = true; }
            if (changed) moved++;
        }
        return written;
    }

    static string EnsureVignette()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(VignettePath);
        if (mat != null) return "malzeme: StartVignette var (dokunulmadı)";
        var shader = Shader.Find("UI/HalftoneVignette");
        if (shader == null) throw new Exception("UI/HalftoneVignette shader'ı yok");
        mat = new Material(shader) { name = "StartVignette" };
        mat.SetFloat("_Progress", 1f); mat.SetFloat("_BaseDim", .86f); mat.SetFloat("_Reach", .8f); mat.SetColor("_Color", Color.white);
        AssetDatabase.CreateAsset(mat, VignettePath);
        return "malzeme: StartVignette oluşturuldu";
    }

    // ------------------------------------------------------------------ kart prefab'ları
    // Çiftçi kartında "henüz yok" etki alanı: damganın (sağ alt köşe) üstünde biter. Tırpan plakasında damga ad şeridinde: açık alan yeter.
    static void AddSoonArea(StartOptionCardView view, RectTransform body)
    {
        const float H = 206f, top = H * .5f, W = 290f;
        float upper = top - 112f, bottom = -top + 48f;
        view.effectsComingSoonArea = Marker("Effects Area (henüz yok)", body, new Vector2(0f, (upper + bottom) * .5f), new Vector2(W - 28f, upper - bottom));
    }

    static string EnsureCard(bool scythe, bool rebuild)
    {
        string path = scythe ? ScytheCardPath : FarmerCardPath;
        if (!rebuild && AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
        {
            // Var olan prefab'a dokunulmaz; yalnız sonradan eklenen yönetilen parça eksikse eklenir / eski hâli yenilenir (elle düzenlemeler korunur).
            GameObject contents = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var view = contents.GetComponent<StartOptionCardView>();
                if (view == null || view.body == null) return $"kart: {Path.GetFileName(path)} var (dokunulmadı)";
                var changes = new List<string>();
                if (!scythe && view.effectsComingSoonArea == null) { AddSoonArea(view, view.body); changes.Add("\"henüz yok\" etki alanı eklendi"); }
                if (UpgradeLock(view, scythe)) changes.Add("kilit bandı yenilendi (başlık + görev yazısı)");
                if (changes.Count == 0) return $"kart: {Path.GetFileName(path)} var (dokunulmadı)";
                PrefabUtility.SaveAsPrefabAsset(contents, path);
                return $"kart: {Path.GetFileName(path)} var, {string.Join(", ", changes)}";
            }
            finally { PrefabUtility.UnloadPrefabContents(contents); }
        }
        if (!AssetDatabase.IsValidFolder("Assets/Resources/UI")) AssetDatabase.CreateFolder("Assets/Resources", "UI");
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/Resources/UI", "StartSelection");
        GameObject root = scythe ? BuildScytheCard() : BuildFarmerCard();
        PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return $"kart: {Path.GetFileName(path)} {(rebuild ? "yeniden yazıldı" : "oluşturuldu")}";
    }

    static GameObject CardRoot(string name, Vector2 size, out StartOptionCardView view, out RectTransform body)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(ComicHoverMotion), typeof(StartOptionCardView));
        var rect = (RectTransform)go.transform;
        rect.sizeDelta = size;
        var hit = go.GetComponent<Image>();
        hit.color = new Color(1f, 1f, 1f, 0f);   // tıklama alanı
        var button = go.GetComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        var hover = go.GetComponent<ComicHoverMotion>();
        hover.hoverScale = 1.03f; hover.breathe = .012f; hover.breathePeriod = 1.6f; hover.breatheOnlyOnHover = true;
        view = go.GetComponent<StartOptionCardView>();
        view.button = button;
        body = Stretch(Rect("Body", rect, Vector2.zero, Vector2.zero));
        view.body = body;
        var ring = Sliced("Ring", body, Pack + "slot_white.png", Vector2.zero, Vector2.zero, 1f);
        Offsets(Stretch(ring.rectTransform), new Vector2(-12f, -14f), new Vector2(14f, 12f));
        ring.color = Chosen;
        ring.gameObject.SetActive(false);
        view.ring = ring.gameObject;
        var paper = Sliced("Paper", body, Pack + "panel_cream.png", Vector2.zero, Vector2.zero, 1.9f);
        Offsets(Stretch(paper.rectTransform), new Vector2(-6f, -8f), new Vector2(8f, 6f));
        view.paper = paper;
        return go;
    }

    static GameObject BuildFarmerCard()
    {
        const float W = 290f, H = 206f, top = H * .5f;
        GameObject go = CardRoot("StartFarmerCard", new Vector2(W, H), out var view, out var body);
        var header = Sliced("Header", body, Pack + "label_cream.png", Vector2.zero, Vector2.zero, 2.6f);
        var hr = header.rectTransform; hr.anchorMin = new Vector2(0f, 1f); hr.anchorMax = Vector2.one; hr.pivot = new Vector2(.5f, 1f);
        hr.offsetMin = new Vector2(10f, -62f); hr.offsetMax = new Vector2(-6f, -6f);
        view.header = header;
        view.icon = Picture("Icon", body, new Vector2(-W * .5f + 40f, top - 34f), 54f, -6f);
        view.title = Label("Name", body, new Vector2(22f, top - 34f), new Vector2(W - 104f, 38f), Font.Display, 24f, 11f, Ink, TextAlignmentOptions.Center, true);
        view.title.lineSpacing = -18f;   // uzun ad iki satıra iner (UI-Dili §5)
        view.style = Label("Playstyle", body, new Vector2(0f, top - 88f), new Vector2(W - 30f, 42f), Font.Body, 17f, 11f, Muted, TextAlignmentOptions.Center, true);
        Vector2 fxPos = new(0f, (top - 112f + (-top + 36f)) * .5f), fxSize = new(W - 28f, H - 148f);
        view.effectsOpenArea = Marker("Effects Area (açık)", body, fxPos, fxSize);
        // Kilitli: etkiler oyun tarzının yerine çıkar (oyun tarzı gizlenir), bant altta (30 Kasım 2026).
        view.effectsLockedArea = Marker("Effects Area (kilitli)", body, FarmerLockedFxPos, FarmerLockedFxSize);
        AddSoonArea(view, body);
        view.effects = Label("Effects", body, fxPos, fxSize, Font.Exo, 19f, 9f, Ink, TextAlignmentOptions.Center, true);
        view.footer = Label("Footer", body, new Vector2(0f, -top + 20f), new Vector2(W - 34f, 26f), Font.Body, 16f, 10f, Muted, TextAlignmentOptions.Center, false);
        LockParts(view, body, FarmerBandMin, FarmerBandMax);
        Stamp(view, body, new Vector2(W * .5f - 86f, -top + 12f), new Vector2(168f, 36f), -5f);
        view.capsTexts = new TMP_Text[] { view.title, view.lockText, view.stamp.GetComponentInChildren<TMP_Text>(true) };
        return go;
    }

    static GameObject BuildScytheCard()
    {
        const float W = 583f, H = 120f, top = H * .5f, slotSize = 104f, slotEdge = 124f;
        float slotX = -W * .5f + 62f, contentLeft = -W * .5f + slotEdge;
        GameObject go = CardRoot("StartScytheCard", new Vector2(W, H), out var view, out var body);
        // Kare ikon kutusu (kullanıcı, 29 Kasım): bölümün mor tonu; büyük tırpan ikonu üstünde.
        var slot = Sliced("Slot", body, Pack + "slot_white.png", new Vector2(slotX, 0f), new Vector2(slotSize, slotSize), 1f);
        slot.color = ScytheTone;
        var header = Sliced("Header", body, Pack + "label_cream.png", Vector2.zero, Vector2.zero, 2.6f);
        var hr = header.rectTransform; hr.anchorMin = new Vector2(0f, 1f); hr.anchorMax = Vector2.one; hr.pivot = new Vector2(.5f, 1f);
        hr.offsetMin = new Vector2(slotEdge, -48f); hr.offsetMax = new Vector2(-6f, -6f);
        view.header = header;
        view.icon = Picture("Icon", body, new Vector2(slotX, 2f), slotSize - 2f, -8f);
        view.title = Label("Name", body, new Vector2(contentLeft + 142f, top - 27f), new Vector2(260f, 32f), Font.Display, 22f, 12f, Ink, TextAlignmentOptions.Left, false);
        view.footer = Label("Footer", body, new Vector2(W * .5f - 116f, top - 27f), new Vector2(150f, 28f), Font.Body, 15f, 9f, Muted, TextAlignmentOptions.Right, false);
        view.style = Label("Playstyle", body, new Vector2(contentLeft + 92f, -top + 40f), new Vector2(166f, 62f), Font.Body, 17f, 11f, Muted, TextAlignmentOptions.Left, true);
        Vector2 fxPos = new(W * .5f - 142f, -top + 35f), fxSize = new(264f, 56f);
        view.effectsOpenArea = Marker("Effects Area (açık)", body, fxPos, fxSize);
        view.effectsLockedArea = Marker("Effects Area (kilitli)", body, ScytheLockedFxPos, ScytheLockedFxSize);   // kilitli: ad şeridinin sağ yarısı
        view.effects = Label("Effects", body, fxPos, fxSize, Font.Exo, 19f, 10f, Ink, TextAlignmentOptions.Center, false);
        LockParts(view, body, ScytheBandMin, ScytheBandMax);
        view.hideEffectsWhenLocked = true;
        Stamp(view, body, new Vector2(W * .5f - 96f, top - 27f), new Vector2(160f, 36f), -3f);
        view.capsTexts = new TMP_Text[] { view.title, view.lockText, view.stamp.GetComponentInChildren<TMP_Text>(true) };
        return go;
    }

    // Kilitli kart: panelin silüetinde yarı saydam örtü + lacivert görev bandı (kilit ikonu solda). 30 Kasım 2026: bant iki yazı:
    // üstte başlık (Bungee, "KİLİTLİ · GÖREV"), altında görev ve ilerleme (gövde fontu, en az ~14 pt; eskiden tek yazıda %72 boyla
    // 9–10 pt'ye iniyordu). Kilitli kartta oyun tarzı cümlesi gizlenir (StartOptionCardView), bant onun yerini de kullanır.
    // Çiftçi kartı: bant alt kısımda, etkiler oyun tarzının yerine çıkar. Tırpan plakası (120 px): bant ad şeridinin altındaki bütün alanda,
    // kilitliyken oyun tarzı ve etkiler gizli (açılınca görünür). Kilit ikonu başlık satırında: görev metni bandın tam genişliğini kullanır.
    static readonly Vector2 FarmerBandMin = new(14f, 10f), FarmerBandMax = new(-18f, 92f);
    static readonly Vector2 FarmerLockedFxPos = new(0f, 103f - 92f), FarmerLockedFxSize = new(290f - 28f, 40f);
    static Vector2 ScytheBandMin => new(ScytheSlotEdge + 4f, 3f);
    static readonly Vector2 ScytheBandMax = new(-12f, 70f);
    static readonly Vector2 ScytheLockedFxPos = new(144f, 60f - 27f), ScytheLockedFxSize = new(272f, 40f);
    const float ScytheW = 583f, ScytheSlotEdge = 124f;

    static void LockParts(StartOptionCardView view, RectTransform body, Vector2 bandMin, Vector2 bandMax)
    {
        var cover = Sliced("Lock cover", body, Pack + "panel_cream.png", Vector2.zero, Vector2.zero, 1.9f);
        Offsets(Stretch(cover.rectTransform), new Vector2(-6f, -8f), new Vector2(8f, 6f));
        cover.color = new Color(.16f, .11f, .17f, .38f);
        var band = Sliced("Lock banner", cover.rectTransform, Pack + "window_navy.png", Vector2.zero, Vector2.zero, 3.2f);
        var br = band.rectTransform; br.anchorMin = Vector2.zero; br.anchorMax = new Vector2(1f, 0f); br.pivot = new Vector2(.5f, 0f);
        br.offsetMin = bandMin; br.offsetMax = bandMax;
        var lockIcon = Picture("Lock icon", br, Vector2.zero, 24f, -6f);
        var li = lockIcon.rectTransform; li.anchorMin = li.anchorMax = new Vector2(0f, 1f); li.anchoredPosition = new Vector2(22f, -15f);
        lockIcon.sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconFolder}/kilit.png");
        lockIcon.enabled = lockIcon.sprite != null;
        var text = Label("Lock", br, Vector2.zero, Vector2.zero, Font.Display, 16f, 12f, LockCream, TextAlignmentOptions.Center, false);
        var tr = text.rectTransform; tr.anchorMin = new Vector2(0f, 1f); tr.anchorMax = Vector2.one; tr.pivot = new Vector2(.5f, 1f);
        tr.offsetMin = new Vector2(40f, -28f); tr.offsetMax = new Vector2(-12f, -4f);
        var detail = Label("Lock detail", br, Vector2.zero, Vector2.zero, Font.Body, 16f, 14f, LockCream, TextAlignmentOptions.Center, true);
        Offsets(Stretch(detail.rectTransform), new Vector2(10f, 3f), new Vector2(-10f, -29f));
        detail.lineSpacing = -6f;
        view.lockCover = cover.gameObject;
        view.lockText = text;
        view.lockDetail = detail;
        cover.gameObject.SetActive(false);
    }

    // Var olan kart prefab'ında eski tek yazılı kilit bandı varsa yeni bantla değişir; kilitli etki alanı yeni yerine taşınır.
    // Başka parçaya dokunulmaz (elle düzenlemeler korunur). Değişiklik yoksa false.
    static bool UpgradeLock(StartOptionCardView view, bool scythe)
    {
        if (view.lockDetail != null || view.body == null) return false;
        Transform old = view.body.Find("Lock cover");
        if (old != null) Object.DestroyImmediate(old.gameObject);
        LockParts(view, view.body, scythe ? ScytheBandMin : FarmerBandMin, scythe ? ScytheBandMax : FarmerBandMax);
        view.hideEffectsWhenLocked = scythe;
        Transform cover = view.body.Find("Lock cover");
        // Örtü, damganın ve halkanın altında kalsın (eski bantla aynı sıra: etkilerden sonra, damgadan önce).
        if (cover != null && view.stamp != null && view.stamp.transform.parent == view.body) cover.SetSiblingIndex(view.stamp.transform.GetSiblingIndex());
        if (view.effectsLockedArea != null)
        {
            view.effectsLockedArea.anchoredPosition = scythe ? ScytheLockedFxPos : FarmerLockedFxPos;
            view.effectsLockedArea.sizeDelta = scythe ? ScytheLockedFxSize : FarmerLockedFxSize;
        }
        if (view.capsTexts != null)
            for (int i = 0; i < view.capsTexts.Length; i++)
                if (view.capsTexts[i] == null) view.capsTexts[i] = view.lockText;
        return true;
    }

    // "Henüz yok" damgası: kırmızı plaka (uyarı), eğik; yazı tablodan (ui.start.not_ready).
    static void Stamp(StartOptionCardView view, RectTransform body, Vector2 pos, Vector2 size, float angle)
    {
        var plate = Sliced("Stamp", body, Hud + "hud_plate_red.png", pos, size, 0f);
        plate.rectTransform.localEulerAngles = new Vector3(0f, 0f, angle);
        var text = Label("Text", plate.rectTransform, new Vector2(0f, 2f), size - new Vector2(22f, 10f), Font.DisplayOutline, 18f, 9f, Color.white, TextAlignmentOptions.Center, false);
        LocalizedText.Bind(text, "ui.start.not_ready");
        view.stamp = plate.gameObject;
        plate.gameObject.SetActive(false);
    }

    // ------------------------------------------------------------------ panel prefab'ı
    static string EnsurePanel(bool rebuild)
    {
        bool exists = AssetDatabase.LoadAssetAtPath<GameObject>(PanelPath) != null;
        if (!exists || rebuild)
        {
            GameObject root = BuildPanel();
            PrefabUtility.SaveAsPrefabAsset(root, PanelPath);
            Object.DestroyImmediate(root);
        }
        // Bağlantılar: boş olanlar doldurulur (elle değiştirilmiş bağlantıya dokunulmaz).
        GameObject contents = PrefabUtility.LoadPrefabContents(PanelPath);
        try
        {
            int linked = Link(contents);
            PrefabUtility.SaveAsPrefabAsset(contents, PanelPath);
            return $"panel: StartSelectionPanel {(rebuild ? "yeniden yazıldı" : exists ? "var" : "oluşturuldu")}, {linked} bağlantı dolduruldu";
        }
        finally { PrefabUtility.UnloadPrefabContents(contents); }
    }

    static GameObject BuildPanel()
    {
        var go = new GameObject("StartSelectionPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(StartSelectionPanelUI));
        var root = Stretch((RectTransform)go.transform);
        var dim = go.GetComponent<Image>();
        dim.material = AssetDatabase.LoadAssetAtPath<Material>(VignettePath);
        dim.color = VignetteInk;
        dim.raycastTarget = true;
        // İçerik 1920×1080 tasarım kutusunda; tuval küçükse (21:9) UIFitScale orantılı küçültür (yalnız boyut değişince).
        var content = Rect("Content", root, Vector2.zero, new Vector2(1920f, 1080f));
        var fit = go.AddComponent<UIFitScale>();
        fit.target = content; fit.designSize = new Vector2(1920f, 1080f);
        const float leftX = -215f, panelX = 640f;

        Sliced("Window", content, Pack + "window_navy.png", new Vector2(0f, -30f), new Vector2(1800f, 950f), 1.15f);
        Sliced("Farmer Box", content, Pack + "slot_white.png", new Vector2(leftX, 118f), new Vector2(1236f, 488f), 1f).color = FarmerTone;
        Sliced("Scythe Box", content, Pack + "slot_white.png", new Vector2(leftX, -318f), new Vector2(1236f, 318f), 1f).color = ScytheTone;

        // Başlık plakası: krem; başlık (Bungee, mürekkep) ve altında açıklama cümlesi (gövde fontu).
        var plate = Sliced("Title Plate", content, Hud + "hud_panel_cream.png", new Vector2(0f, 458f), new Vector2(820f, 132f), 0f);
        LocalizedText.Bind(Label("Title", plate.rectTransform, new Vector2(0f, 24f), new Vector2(620f, 58f), Font.Display, 44f, 20f, Ink, TextAlignmentOptions.Center, false), "ui.start.title");
        LocalizedText.Bind(Label("Subtitle", plate.rectTransform, new Vector2(0f, -22f), new Vector2(700f, 30f), Font.Body, 22f, 13f, Ink, TextAlignmentOptions.Center, false), "ui.start.subtitle");

        Section(content, "Farmer Section", "ui.start.farmer_head", "ui.start.farmer_note", 362f);
        Section(content, "Scythe Section", "ui.start.scythe_head", "ui.start.scythe_note", -159f);
        Rect("Farmers", content, new Vector2(leftX, 112f), new Vector2(1202f, 440f));
        Rect("Scythes", content, new Vector2(leftX, -330f), new Vector2(1180f, 254f));

        // SEÇİMİN paneli: başlık şeridi, bölüm etiketleri (bölüm tonunda), kare zeminde ikon + ad, çizgi, etki satırları.
        var pick = Sliced("Pick Panel", content, Pack + "panel_cream.png", new Vector2(panelX, 50f), new Vector2(400f, 690f), 1.9f).rectTransform;
        var head = Sliced("Head", pick, Pack + "header_navy.png", new Vector2(0f, 296f), new Vector2(350f, 64f), 144f / 64f).rectTransform;
        LocalizedText.Bind(Label("Text", head, new Vector2(0f, 3f), new Vector2(300f, 44f), Font.DisplayOutline, 30f, 16f, Color.white, TextAlignmentOptions.Center, false), "ui.start.pick_title");
        Chip(pick, "Farmer Chip", "ui.start.farmer_head", FarmerTone, new Vector2(0f, 240f));
        Sliced("Farmer Slot", pick, Pack + "slot_white.png", new Vector2(-118f, 180f), new Vector2(80f, 80f), 1f).color = FarmerTone;
        Picture("Farmer Icon", pick, new Vector2(-118f, 181f), 74f, -6f);
        Label("Farmer Name", pick, new Vector2(56f, 180f), new Vector2(232f, 44f), Font.Display, 30f, 14f, Ink, TextAlignmentOptions.Center, false);
        Chip(pick, "Scythe Chip", "ui.start.scythe_head", ScytheTone, new Vector2(0f, 114f));
        Sliced("Scythe Slot", pick, Pack + "slot_white.png", new Vector2(-118f, 56f), new Vector2(80f, 80f), 1f).color = ScytheTone;
        Picture("Scythe Icon", pick, new Vector2(-118f, 57f), 74f, -8f);
        Label("Scythe Name", pick, new Vector2(56f, 56f), new Vector2(232f, 44f), Font.Display, 30f, 14f, Ink, TextAlignmentOptions.Center, false);
        Sliced("Line", pick, Pack + "line_cream.png", new Vector2(0f, 4f), new Vector2(330f, 10f), 1f).color = new Color(.85f, .78f, .66f);
        var stack = Rect("Effects", pick, new Vector2(0f, -150f), new Vector2(350f, 290f));
        var layout = stack.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.UpperCenter; layout.spacing = 8f;
        layout.childControlWidth = layout.childControlHeight = true; layout.childForceExpandWidth = true; layout.childForceExpandHeight = false;
        for (int i = 0; i < 6; i++)
        {
            var row = Rect("Row " + i, stack, Vector2.zero, new Vector2(350f, 52f));
            var rowLayout = row.gameObject.AddComponent<VerticalLayoutGroup>();
            rowLayout.childControlWidth = rowLayout.childControlHeight = true; rowLayout.childForceExpandWidth = true; rowLayout.childForceExpandHeight = false;
            var h = Label("Head", row, Vector2.zero, new Vector2(350f, 30f), Font.Exo, 25f, 14f, Ink, TextAlignmentOptions.Center, false);
            h.gameObject.AddComponent<LayoutElement>().preferredHeight = 30f;
            var d = Label("Detail", row, Vector2.zero, new Vector2(350f, 22f), Font.Body, 17f, 11f, Ink, TextAlignmentOptions.Center, false);
            d.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;
        }

        // Düğmeler: DENEMEYİ BAŞLAT mavi (ana akış, ekrandaki tek mavi), GERİ kırmızı (run sonundaki ANA MENÜ ile aynı).
        CreateButton(content, "Start", "ui.start.begin", ComicKit.Blue, new Vector2(panelX, -366f), new Vector2(380f, 88f));
        CreateButton(content, "Back", "ui.start.back", ComicKit.Red, new Vector2(panelX, -458f), new Vector2(240f, 66f));
        go.SetActive(false);
        return go;
    }

    // Bölüm plakası: tek krem plaka — solda numaralı başlık (Bungee), eğik mürekkep çizgi, sağda açıklama (gövde fontu).
    static void Section(RectTransform root, string name, string headKey, string noteKey, float y)
    {
        const float left = -810f, width = 760f;
        var plate = Sliced(name, root, Pack + "label_cream.png", new Vector2(left + width * .5f, y), new Vector2(width, 52f), 0f).rectTransform;
        float cx = left + width * .5f;
        LocalizedText.Bind(Label("Head", plate, new Vector2(left + 138f - cx, 2f), new Vector2(236f, 38f), Font.Display, 28f, 14f, Ink, TextAlignmentOptions.Center, false), headKey);
        var bar = new GameObject("Bar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)).GetComponent<Image>();
        bar.transform.SetParent(plate, false); bar.color = Ink; bar.raycastTarget = false;
        Place(bar.rectTransform, new Vector2(left + 274f - cx, 1f), new Vector2(4f, 30f));
        bar.rectTransform.localEulerAngles = new Vector3(0f, 0f, -8f);
        LocalizedText.Bind(Label("Note", plate, new Vector2(left + 510f - cx, 1f), new Vector2(440f, 32f), Font.Body, 22f, 13f, Ink, TextAlignmentOptions.Left, false), noteKey);
    }

    static void Chip(RectTransform parent, string name, string key, Color tone, Vector2 pos)
    {
        var chip = Sliced(name, parent, Pack + "slot_white.png", pos, new Vector2(210f, 38f), 1f);
        chip.color = tone;
        LocalizedText.Bind(Label("Text", chip.rectTransform, new Vector2(0f, 1f), new Vector2(190f, 30f), Font.DisplayOutline, 20f, 11f, Color.white, TextAlignmentOptions.Center, false), key);
    }

    static void CreateButton(RectTransform parent, string name, string key, string colour, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(ComicHoverMotion));
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        Place(rect, pos, size);
        var button = go.GetComponent<Button>();
        button.targetGraphic = go.GetComponent<Image>();
        var label = Label("Label", rect, Vector2.zero, Vector2.zero, Font.DisplayOutline, size.y * .42f, 12f, Color.white, TextAlignmentOptions.Center, false);
        Offsets(Stretch(label.rectTransform), new Vector2(18f, 8f), new Vector2(-18f, -8f));
        LocalizedText.Bind(label, key);
        ComicKit.StyleButton(button, colour);
    }

    // Panelin serileştirilmiş bağlantıları adla bulunur; yalnız boş olanlar doldurulur.
    static int Link(GameObject root)
    {
        var panel = root.GetComponent<StartSelectionPanelUI>();
        var so = new SerializedObject(panel);
        int n = 0;
        void Set(string prop, Object value) { var p = so.FindProperty(prop); if (p != null && p.objectReferenceValue == null && value != null) { p.objectReferenceValue = value; n++; } }
        T Find<T>(string path) where T : Component { var t = root.transform.Find(path); return t != null ? t.GetComponent<T>() : null; }
        Set("farmerCardPrefab", AssetDatabase.LoadAssetAtPath<StartOptionCardView>(FarmerCardPath));
        Set("scytheCardPrefab", AssetDatabase.LoadAssetAtPath<StartOptionCardView>(ScytheCardPath));
        Set("farmerGrid", Find<RectTransform>("Content/Farmers"));
        Set("scytheGrid", Find<RectTransform>("Content/Scythes"));
        Set("pickFarmerIcon", Find<Image>("Content/Pick Panel/Farmer Icon"));
        Set("pickScytheIcon", Find<Image>("Content/Pick Panel/Scythe Icon"));
        Set("pickFarmerName", Find<TextMeshProUGUI>("Content/Pick Panel/Farmer Name"));
        Set("pickScytheName", Find<TextMeshProUGUI>("Content/Pick Panel/Scythe Name"));
        Set("startButton", Find<Button>("Content/Start"));
        Set("backButton", Find<Button>("Content/Back"));
        var rows = so.FindProperty("effectRows");
        if (rows.arraySize == 0)
        {
            var stack = root.transform.Find("Content/Pick Panel/Effects");
            int count = stack != null ? stack.childCount : 0;
            rows.arraySize = count;
            for (int i = 0; i < count; i++)
            {
                var row = stack.GetChild(i);
                var element = rows.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("root").objectReferenceValue = row.gameObject;
                element.FindPropertyRelative("head").objectReferenceValue = row.Find("Head")?.GetComponent<TextMeshProUGUI>();
                element.FindPropertyRelative("detail").objectReferenceValue = row.Find("Detail")?.GetComponent<TextMeshProUGUI>();
            }
            n += count;
        }
        var caps = so.FindProperty("capsTexts");
        if (caps.arraySize == 0)
        {
            var display = FeelOverlay.Theme != null ? FeelOverlay.Theme.displayFont : null;
            var texts = root.GetComponentsInChildren<TMP_Text>(true)
                .Where(t => t.font == display && t.GetComponentInParent<StartOptionCardView>(true) == null).ToArray();
            caps.arraySize = texts.Length;
            for (int i = 0; i < texts.Length; i++) caps.GetArrayElementAtIndex(i).objectReferenceValue = texts[i];
            n += texts.Length;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        return n;
    }

    // ------------------------------------------------------------------ önizleme
    // Panel prefab'ındaki kartlar katalogdan doldurulur (oyunla aynı SyncCards + Refresh; iç içe kart prefab'ı örnekleri).
    public static string BakePreview()
    {
        var catalog = AssetDatabase.LoadAssetAtPath<StartCatalogSO>(CatalogPath);
        GameObject contents = PrefabUtility.LoadPrefabContents(PanelPath);
        try
        {
            var panel = contents.GetComponent<StartSelectionPanelUI>();
            panel.PreviewInEditor(catalog, (prefab, parent) =>
            {
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab.gameObject, parent);
                return instance.GetComponent<StartOptionCardView>();
            });
            PrefabUtility.SaveAsPrefabAsset(contents, PanelPath);
            int farmers = panel.FarmerCards.Count(c => c != null && c.gameObject.activeSelf), scythes = panel.ScytheCards.Count(c => c != null && c.gameObject.activeSelf);
            return $"önizleme: {farmers} çiftçi, {scythes} tırpan kartı (prefab'da toplam {panel.FarmerCards.Count} + {panel.ScytheCards.Count})";
        }
        finally { PrefabUtility.UnloadPrefabContents(contents); }
    }

    // ------------------------------------------------------------------ sahne
    static string EnsureSceneInstance()
    {
        var scene = EditorSceneManager.OpenScene(MenuScenePath, OpenSceneMode.Single);
        var menu = Object.FindFirstObjectByType<MainMenuUI>(FindObjectsInactive.Include);
        if (menu == null) throw new Exception("MenuScene'de MainMenuUI yok");
        var mainPanel = new SerializedObject(menu).FindProperty("mainMenuPanel").objectReferenceValue as GameObject;
        if (mainPanel == null) throw new Exception("MainMenuUI.mainMenuPanel bağlı değil");
        Transform parent = mainPanel.transform.parent;
        var existing = parent.GetComponentInChildren<StartSelectionPanelUI>(true);
        string result;
        if (existing != null) result = "sahne: MenuScene'de panel örneği var (dokunulmadı)";
        else
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PanelPath);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            Undo.RegisterCreatedObjectUndo(instance, "Seçim ekranı");
            instance.SetActive(false);
            instance.transform.SetAsLastSibling();
            EditorSceneManager.MarkSceneDirty(scene);
            result = "sahne: MenuScene'e panel örneği eklendi";
        }
        EditorSceneManager.SaveScene(scene);
        return result;
    }

    // ------------------------------------------------------------------ yardımcılar
    enum Font { Display, DisplayOutline, Body, Exo }

    static (TMP_FontAsset font, Material material) Resolve(Font kind)
    {
        var theme = FeelOverlay.Theme;
        if (theme == null || theme.displayFont == null || theme.headingFont == null) throw new Exception("ComicUITheme / fontlar yok");
        switch (kind)
        {
            case Font.Display: return (theme.displayFont, theme.displayFont.material);
            case Font.DisplayOutline: return (theme.displayFont, theme.displayOutline != null ? theme.displayOutline : theme.displayFont.material);
            case Font.Exo:
                var exo = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(ExoPath);
                if (exo == null) throw new Exception("Exo 2 font varlığı yok: " + ExoPath);
                return (exo, exo.material);
            default: return (theme.headingFont, theme.headingFont.material);
        }
    }

    static TextMeshProUGUI Label(string name, RectTransform parent, Vector2 pos, Vector2 size, Font kind, float max, float min, Color color, TextAlignmentOptions align, bool wrap)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        Place(rect, pos, size);
        var text = go.GetComponent<TextMeshProUGUI>();
        (TMP_FontAsset font, Material material) = Resolve(kind);
        text.font = font; text.fontSharedMaterial = material;
        text.fontSize = text.fontSizeMax = max; text.fontSizeMin = min; text.enableAutoSizing = true;
        text.overflowMode = TextOverflowModes.Overflow;
        text.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
        text.alignment = align; text.color = color; text.raycastTarget = false;
        text.fontStyle = FontStyles.Normal;
        return text;
    }

    static Image Picture(string name, RectTransform parent, Vector2 pos, float size, float angle)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        Place(rect, pos, new Vector2(size, size));
        rect.localEulerAngles = new Vector3(0f, 0f, angle);
        var image = go.GetComponent<Image>();
        image.preserveAspect = true; image.raycastTarget = false;
        return image;
    }

    static RectTransform Marker(string name, RectTransform parent, Vector2 pos, Vector2 size)
    {
        var rect = Rect(name, parent, pos, size);
        return rect;
    }

    static Image Sliced(string name, RectTransform parent, string spritePath, Vector2 pos, Vector2 size, float multiplier)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        Place(rect, pos, size);
        var image = go.GetComponent<Image>();
        image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        if (image.sprite == null) throw new Exception("sprite yok: " + spritePath);
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = multiplier > 0f ? multiplier : image.sprite.rect.height / Mathf.Max(1f, size.y);
        image.raycastTarget = false;
        return image;
    }

    static RectTransform Rect(string name, Transform parent, Vector2 pos, Vector2 size)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        Place(rect, pos, size);
        return rect;
    }

    static void Place(RectTransform rect, Vector2 pos, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = pos; rect.sizeDelta = size;
    }

    static RectTransform Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.pivot = new Vector2(.5f, .5f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }

    static void Offsets(RectTransform rect, Vector2 min, Vector2 max) { rect.offsetMin = min; rect.offsetMax = max; }

    static Color HSL(float h, float s, float l)
    {
        float c = (1f - Mathf.Abs(2f * l - 1f)) * s, x = c * (1f - Mathf.Abs(h / 60f % 2f - 1f)), m = l - c / 2f;
        Vector3 rgb = h < 60 ? new(c, x, 0) : h < 120 ? new(x, c, 0) : h < 180 ? new(0, c, x) : h < 240 ? new(0, x, c) : h < 300 ? new(x, 0, c) : new(c, 0, x);
        return new Color(rgb.x + m, rgb.y + m, rgb.z + m, 1f);
    }
}
