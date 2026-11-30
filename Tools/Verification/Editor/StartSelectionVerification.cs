using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Kalıcı seçim ekranı (çiftçi / tırpan; 29 Kasım 2026) — AGENTS.md editörde düzenleme kuralının iki tarafı ayrı ayrı:
//  EDİTÖR: kurulum aracı aynı oturumda iki kez → hiçbir şey çoğalmaz (asset, prefab düğümü, sahne örneği, katalog listesi);
//          önizleme kayıt dosyasına dokunmaz; panel prefab'ındaki kartlar katalogla eşleşir (ikon, ad, kilit, "henüz yok").
//  OYUN:   MenuScene → Oyna → panel; tr / en / qps (sahte, ~%35 uzun) her yazı kutusuna sığar, ortalı yazı ortada, damga / kilit bandı /
//          ikon / ikon kutusu hiçbir yazının üstüne binmez, Türkçede Bungee yazıları noktalı İ ayarını taşır; 9 ekran boyutunda pencere,
//          başlık ve düğmeler ekranın içinde; hover'da nefes (yalnız fare üstündeyken; "henüz yok" kartında yok); seçimde zıplama, sonra
//          seçili boy + yeşil halka; aç / kapa ×5 çoğalmaz, düğmelerin dinleyicisi tek; hover nefesi karede 0 bayt.
// Görüntüler: Logs/StartSelection/*.png. Kayıt: MetaSave yalnız bellekte. Çalıştırma: Tools/run-isolated-verification.ps1 -Method
// StartSelectionVerification.RunBatch -Full
[InitializeOnLoad]
public static class StartSelectionVerification
{
    const string Key = "StartSelectionVerification";
    static readonly List<string> lines = new();
    static int passed, failed, phase, langIndex, resIndex;
    static double next, started;
    static RenderTexture target;
    static int W = 1920, H = 1080;
    static readonly string[] Langs = { "tr", "en", GameText.PseudoLanguage };
    static readonly Vector2Int[] Resolutions =
    {
        new(1280, 720), new(1366, 768), new(1920, 1080), new(2560, 1440), new(1920, 1200), new(1680, 1050),
        new(1440, 1080), new(1280, 1024), new(2560, 1080), new(3440, 1440),
    };
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

    static StartSelectionVerification() { EditorApplication.update += Tick; }

    static void Check(bool ok, string what, string detail = null)
    {
        lines.Add($"{(ok ? "PASS" : "FAIL")} {what}{(string.IsNullOrEmpty(detail) ? "" : " — " + detail)}");
        if (ok) passed++; else failed++;
    }

    // ================================================================== EDİTÖR
    public static void RunBatch()
    {
        if (!Application.dataPath.Contains("VerificationProject")) throw new Exception("isolated only");
        EditorUtility.audioMasterMute = true;
        var pipeline = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.RenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
        UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline = pipeline; QualitySettings.renderPipeline = pipeline;
        try
        {
            string save = MetaSave.FilePath;
            bool saveExisted = File.Exists(save);
            DateTime saveTime = saveExisted ? File.GetLastWriteTimeUtc(save) : default;
            string first = TestQuestData.InstallFresh();   // izole kopyada görev verisi ilk kurulum gibi (TestQuestData)
            string snapA = Snapshot();
            string second = StartSelectionInstaller.Install(false);
            string snapB = Snapshot();
            SessionState.SetString(Key + ".install", first.Replace("\n", " | "));
            Edit(snapA == snapB, "kurulum aracı aynı oturumda ikinci kez: hiçbir şey çoğalmadı", snapA == snapB ? snapA : $"önce {snapA} / sonra {snapB}");
            Edit(second.Contains("0 yer tutucu oluşturuldu") && second.Contains("0 kataloğa eklendi") && second.Contains("0 ikon bağlandı") && second.Contains("0 bağlantı dolduruldu"),
                "ikinci çalıştırma yalnız denetledi (yeni asset, liste, ikon, bağlantı yok)", second.Replace("\n", " | "));
            Edit(File.Exists(save) == saveExisted && (!saveExisted || File.GetLastWriteTimeUtc(save) == saveTime), "kurulum ve önizleme oyuncunun kayıt dosyasına dokunmadı");
            EditModeChecks();
        }
        catch (Exception e) { Edit(false, "editör adımı hata verdi", e.ToString()); }
        EditorSceneManager.OpenScene(StartSelectionInstaller.MenuScenePath);
        if (UnityEngine.Object.FindAnyObjectByType<GameManager>() == null) new GameObject("Game Manager (verification)").AddComponent<GameManager>();
        SessionState.SetBool(Key, true);
        EditorApplication.EnterPlaymode();
    }

    // Editör sonuçları oyun moduna geçişte kaybolmasın diye SessionState'te biriktirilir.
    static void Edit(bool ok, string what, string detail = null)
    {
        string line = $"{(ok ? "PASS" : "FAIL")} [editör] {what}{(string.IsNullOrEmpty(detail) ? "" : " — " + detail)}";
        SessionState.SetString(Key + ".edit", SessionState.GetString(Key + ".edit", "") + line + "\n");
    }

    static string Snapshot()
    {
        var catalog = AssetDatabase.LoadAssetAtPath<StartCatalogSO>("Assets/Resources/StartCatalog.asset");
        int options = AssetDatabase.FindAssets("t:StartOptionSO", new[] { "Assets/ScriptableObjects/StartOptions" }).Length;
        var panel = AssetDatabase.LoadAssetAtPath<GameObject>(StartSelectionInstaller.PanelPath);
        int nodes = panel != null ? panel.GetComponentsInChildren<Transform>(true).Length : -1;
        int farmerNodes = AssetDatabase.LoadAssetAtPath<GameObject>(StartSelectionInstaller.FarmerCardPath)?.GetComponentsInChildren<Transform>(true).Length ?? -1;
        int scytheNodes = AssetDatabase.LoadAssetAtPath<GameObject>(StartSelectionInstaller.ScytheCardPath)?.GetComponentsInChildren<Transform>(true).Length ?? -1;
        var scene = EditorSceneManager.OpenScene(StartSelectionInstaller.MenuScenePath);
        int instances = scene.GetRootGameObjects().Sum(g => g.GetComponentsInChildren<StartSelectionPanelUI>(true).Length);
        int materials = AssetDatabase.FindAssets("StartVignette t:Material").Length;
        return $"seçenek asset {options}, katalog {catalog.farmers.Count}+{catalog.scythes.Count} / henüz yok {catalog.comingSoonFarmers.Count}+{catalog.comingSoonScythes.Count}, " +
               $"panel düğüm {nodes}, kart düğüm {farmerNodes}/{scytheNodes}, sahne örneği {instances}, malzeme {materials}";
    }

    static void EditModeChecks()
    {
        var catalog = AssetDatabase.LoadAssetAtPath<StartCatalogSO>("Assets/Resources/StartCatalog.asset");
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(StartSelectionInstaller.PanelPath).GetComponent<StartSelectionPanelUI>();
        var farmers = prefab.FarmerCards.Where(c => c != null && c.gameObject.activeSelf).ToList();
        var scythes = prefab.ScytheCards.Where(c => c != null && c.gameObject.activeSelf).ToList();
        var shownF = catalog.ShownFarmers(); var shownS = catalog.ShownScythes();
        Edit(farmers.Count == shownF.Count && scythes.Count == shownS.Count,
            $"panel prefab'ında kartlar katalogla eşleşiyor ({farmers.Count} çiftçi, {scythes.Count} tırpan; katalog {shownF.Count} + {shownS.Count})");
        var issues = new List<string>();
        for (int i = 0; i < farmers.Count && i < shownF.Count; i++) CardIssues(farmers[i], shownF[i], issues);
        for (int i = 0; i < scythes.Count && i < shownS.Count; i++) CardIssues(scythes[i], shownS[i], issues);
        Edit(issues.Count == 0, "editör önizlemesi: her kartta ad, ikon ve doğru durum (görevle kilitli = kilit, henüz yok = damga, varsayılan = seçili)",
            issues.Count == 0 ? string.Join(", ", shownF.Concat(shownS).Select(o => o.id)) : string.Join(" | ", issues));
        var scene = EditorSceneManager.OpenScene(StartSelectionInstaller.MenuScenePath);
        var instances = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<StartSelectionPanelUI>(true)).ToList();
        Edit(instances.Count == 1 && PrefabUtility.IsPartOfPrefabInstance(instances[0]) && !instances[0].gameObject.activeSelf,
            "MenuScene'de tek panel örneği (prefab örneği, kapalı)", $"{instances.Count} örnek");
    }

    static void CardIssues(StartOptionCardView card, StartOptionSO option, List<string> issues)
    {
        string id = option.id;
        // Kartın kendi ad yazısı serileştirilmiş metin (önizlemenin yazdığı); oyun açılışta yeniden yazar.
        if (string.IsNullOrWhiteSpace(card.title.text)) issues.Add(id + ": ad boş");
        if (card.icon.sprite == null || card.icon.sprite != option.icon) issues.Add(id + ": ikon yok / yanlış");
        bool soon = option.comingSoon, locked = !soon && !option.OpenAtStart;
        if (card.stamp.activeSelf != soon) issues.Add(id + ": damga " + card.stamp.activeSelf);
        if (card.lockCover.activeSelf != locked) issues.Add(id + ": kilit " + card.lockCover.activeSelf);
        var catalog = StartCatalogSO.Active;
        bool selected = option == catalog.defaultFarmer || option == catalog.defaultScythe;
        if (card.ring.activeSelf != selected) issues.Add(id + ": halka " + card.ring.activeSelf);
    }

    // ================================================================== OYUN
    static StartSelectionPanelUI panel;
    static Camera cam;

    static void Tick()
    {
        if (!SessionState.GetBool(Key, false) || !EditorApplication.isPlaying || EditorApplication.isCompiling) return;
        Application.runInBackground = true;
        EditorApplication.QueuePlayerLoopUpdate();
        double now = EditorApplication.timeSinceStartup;
        if (started == 0)
        {
            started = now; next = now + 2.5;
            foreach (string l in SessionState.GetString(Key + ".edit", "").Split('\n').Where(l => l.Length > 0))
            { lines.Add(l); if (l.StartsWith("PASS")) passed++; else failed++; }
            lines.Add("INFO kurulum: " + SessionState.GetString(Key + ".install", ""));
            return;
        }
        if (now - started > 300) { Check(false, "zaman aşımı, adım " + phase); Finish(); return; }
        if (now < next) return;
        try
        {
            switch (phase)
            {
                case 0:
                {
                    MetaSave.UseMemoryOnly();
                    DialogueProgress.MarkIntroSeen();
                    // 30 Kasım 2026: Tüccar görevle açılır. Seçim etkileşimi için ikinci açık çiftçi (Tüccar) bellekteki kayıtta görevi bitirilerek
                    // açılır; Seçici ve Dar Kesim kilitli kalır (kilitli çiftçi ve kilitli tırpan kartı ölçülür).
                    var tuccar = StartCatalogSO.Active.farmers.FirstOrDefault(f => f != null && f.id == "tuccar");
                    if (tuccar != null && tuccar.unlockQuest != null) MetaSave.CompleteQuest(tuccar.unlockQuest, new StartOptionSO[] { tuccar });
                    GameText.Language = "tr";
                    cam = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).FirstOrDefault(c => c.name == MenuDioramaBuilder.CameraName)
                          ?? Camera.main ?? UnityEngine.Object.FindFirstObjectByType<Camera>();
                    SetResolution(1920, 1080);
                    var menu = UnityEngine.Object.FindAnyObjectByType<MainMenuUI>();
                    typeof(MainMenuUI).GetMethod("OnPlayClicked", Any).Invoke(menu, null);
                    phase = 1; next = now + 1.5; return;
                }
                case 1:
                {
                    panel = UnityEngine.Object.FindAnyObjectByType<StartSelectionPanelUI>(FindObjectsInactive.Include);
                    Check(panel != null && panel.gameObject.activeInHierarchy, "Oyna seçim ekranını açtı (sahnedeki panel)", panel != null ? panel.name : "panel yok");
                    var all = UnityEngine.Object.FindObjectsByType<StartSelectionPanelUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                    Check(all.Length == 1, "sahnede tek seçim paneli (çalışma anında ikinci kopya kurulmadı)", all.Length + " panel");
                    HideDialogue();
                    phase = 2; next = now + .3; return;
                }
                case 2:
                    GameText.Language = Langs[langIndex];
                    phase = 3; next = now + .7; return;
                case 3:
                {
                    HideDialogue();
                    string lang = Langs[langIndex];
                    FitChecks(lang);
                    Capture($"{lang}_1920x1080.png");
                    langIndex++;
                    if (langIndex < Langs.Length) { phase = 2; next = now + .2; return; }
                    GameText.Language = "tr";
                    phase = 4; next = now + .6; return;
                }
                case 4:
                    SetResolution(Resolutions[resIndex].x, Resolutions[resIndex].y);
                    phase = 5; next = now + .5; return;
                case 5:
                {
                    ScreenChecks();
                    if (Resolutions[resIndex].x == 2560 && Resolutions[resIndex].y == 1080 || Resolutions[resIndex].x == 1440) Capture($"tr_{W}x{H}.png");
                    resIndex++;
                    if (resIndex < Resolutions.Length) { phase = 4; next = now + .1; return; }
                    SetResolution(1920, 1080);
                    phase = 6; next = now + .6; return;
                }
                case 6: Interaction(now); return;
                case 7: InteractionHoverSample(now); return;
                case 8: InteractionHoverExit(now); return;
                case 9: InteractionSelect(now); return;
                case 10: InteractionSelectDone(now); return;
                case 11: OpenClose(now); return;
                default: Finish(); return;
            }
        }
        catch (Exception e) { Check(false, $"adım {phase} hata verdi", e.ToString()); Finish(); }
    }

    static void HideDialogue()
    {
        foreach (var box in UnityEngine.Object.FindObjectsByType<DialogueBox>(FindObjectsSortMode.None)) box.gameObject.SetActive(false);
    }

    // ---------------- yazılar: sığma, ortalama, örtme, font, Türkçe büyük harf ----------------
    static void FitChecks(string lang)
    {
        Canvas.ForceUpdateCanvases();
        var display = FeelOverlay.Theme.displayFont;
        int n = 0; float smallest = 999f; string smallestName = "";
        var bad = new List<string>();
        var fonts = new Dictionary<string, int>();
        foreach (var t in panel.GetComponentsInChildren<TMP_Text>(false))
        {
            if (!t.isActiveAndEnabled || string.IsNullOrWhiteSpace(t.text)) continue;
            t.ForceMeshUpdate();
            n++;
            Rect r = t.rectTransform.rect; Bounds b = t.textBounds;
            bool inside = b.size.x > 0 && b.min.x >= r.xMin - 2f && b.max.x <= r.xMax + 2f && b.min.y >= r.yMin - 4f && b.max.y <= r.yMax + 4f;
            bool centred = t.horizontalAlignment != HorizontalAlignmentOptions.Center || Mathf.Abs(b.center.x - r.center.x) <= 4f;
            fonts[t.font.name] = fonts.TryGetValue(t.font.name, out int k) ? k + 1 : 1;
            if (t.fontSize < smallest) { smallest = t.fontSize; smallestName = PathOf(t.transform); }
            if (t.isTextOverflowing || !inside || !centred)
                bad.Add($"{PathOf(t.transform)} {(t.isTextOverflowing ? "taşıyor " : "")}{(!inside ? "kutu dışında " : "")}{(!centred ? "ortada değil " : "")}'{Short(t.text)}'");
            if (lang == "tr" && t.font == display && Plain(t.text).Contains("i") && t.textPreprocessor == null)
                bad.Add($"{PathOf(t.transform)} Türkçe büyük harf ayarı yok ('{Short(t.text)}')");
        }
        Check(bad.Count == 0, $"[{lang}] {n} yazı kutusuna sığıyor, ortalı olan ortada, Türkçede İ noktalı",
            bad.Count == 0 ? $"en küçük {smallest:0.#} pt ({smallestName}); fontlar {string.Join(", ", fonts.Select(p => p.Key + " ×" + p.Value))}" : string.Join(" | ", bad.Take(8)));
        Check(fonts.Keys.All(f => f.StartsWith("Bungee") || f.StartsWith("LilitaOne") || f.StartsWith("Exo2")), $"[{lang}] yalnız oyunun fontları (Bungee, LilitaOne, Exo 2)", string.Join(", ", fonts.Keys));

        // Örtme: kartın / panelin yazıları aynı yerdeki damga, kilit bandı, ikon ya da ikon kutusunun altında kalmamalı (panel düzleminde).
        string[] covers = { "Stamp", "Lock banner", "Icon", "Lock icon", "Slot", "Farmer Icon", "Scythe Icon", "Farmer Slot", "Scythe Slot" };
        var hits = new List<string>();
        foreach (var t in panel.GetComponentsInChildren<TMP_Text>(false))
        {
            if (!t.isActiveAndEnabled || string.IsNullOrWhiteSpace(t.text)) continue;
            Transform owner = t.transform.parent;
            while (owner != null && owner != panel.transform && owner.GetComponent<StartOptionCardView>() == null && owner.name != "Pick Panel") owner = owner.parent;
            if (owner == null || owner == panel.transform) continue;
            Rect tb = PanelRect(t.rectTransform, t.textBounds);
            foreach (var c in owner.GetComponentsInChildren<RectTransform>(false).Where(x => covers.Contains(x.name)))
            {
                if (t.transform.IsChildOf(c)) continue;
                var image = c.GetComponent<Image>(); if (image != null && !image.enabled) continue;
                if (tb.Overlaps(PanelRect(c))) hits.Add($"{PathOf(t.transform)} ← {c.name} ('{Short(t.text)}')");
            }
        }
        Check(hits.Count == 0, $"[{lang}] damga, kilit bandı, ikon ve ikon kutuları hiçbir yazının üstüne binmiyor", string.Join(" | ", hits.Take(6)));

        // Sprite'ı kaybolmuş görsel beyaz kutu olarak çizilir (29 Kasım: yanlış GUID'le bağlanan pencere ve GERİ düğmesi beyazdı).
        // Bilerek sprite'sız olanlar: görünmez tıklama alanı (saydam), düz renkli çizgi (Bar), kararma zemini (kök, malzemeli).
        if (lang == "tr")
        {
            var blank = panel.GetComponentsInChildren<Image>(false)
                .Where(i => i.isActiveAndEnabled && i.sprite == null && i.color.a > .01f && i.name != "Bar" && i.transform != panel.transform)
                .Select(i => PathOf(i.transform)).ToList();
            Check(blank.Count == 0, "her görünür görselin sprite'ı yerinde (beyaz kutu yok)", string.Join(" | ", blank.Take(8)));
        }
    }

    // ---------------- ekran boyutları ----------------
    static void ScreenChecks()
    {
        Canvas.ForceUpdateCanvases();
        Rect screen = new(0, 0, W, H);
        var content = panel.transform.Find("Content") as RectTransform;
        var outside = new List<string>();
        foreach (string path in new[] { "Window", "Title Plate", "Farmer Section", "Pick Panel", "Start", "Back", "Farmer Box", "Scythe Box" })
        {
            var rt = content.Find(path) as RectTransform;
            if (rt == null) { outside.Add(path + " yok"); continue; }
            Rect r = ScreenRect(rt);
            if (r.xMin < -1 || r.yMin < -1 || r.xMax > W + 1 || r.yMax > H + 1) outside.Add($"{path} {r.xMin:0}–{r.xMax:0} × {r.yMin:0}–{r.yMax:0}");
        }
        var fit = panel.GetComponent<UIFitScale>();
        Check(outside.Count == 0, $"[{W}×{H}] pencere, başlık, bölümler, SEÇİMİN paneli ve düğmeler ekranın içinde",
            outside.Count == 0 ? $"içerik ölçeği {fit.CurrentScale:0.00}" : string.Join(" | ", outside));
    }

    // ---------------- etkileşim ----------------
    static StartOptionCardView hoverCard, soonCard;
    static float hoverA;

    static void Interaction(double now)
    {
        var farmers = panel.FarmerCards.Where(c => c.gameObject.activeSelf).ToList();
        hoverCard = farmers.First(c => c.option == StartCatalogSO.Active.defaultFarmer);
        soonCard = farmers.FirstOrDefault(c => c.option.comingSoon);
        Pointer(hoverCard.gameObject, ExecuteEvents.pointerEnterHandler);
        if (soonCard != null) Pointer(soonCard.gameObject, ExecuteEvents.pointerEnterHandler);
        phase = 7; next = now + .7;
    }

    static void InteractionHoverSample(double now)
    {
        var hover = hoverCard.GetComponent<ComicHoverMotion>();
        hoverA = hoverCard.transform.localScale.x;
        // Nefes karede 0 bayt: hover'daki kartın Update'i 600 kez.
        var update = (Action)Delegate.CreateDelegate(typeof(Action), hover, typeof(ComicHoverMotion).GetMethod("Update", Any));
        for (int i = 0; i < 20; i++) update();
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 600; i++) update();
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Check(allocated == 0, "hover nefesi karede bellek ayırmıyor (600 kare)", allocated + " bayt");
        phase = 8; next = now + .35;
    }

    static void InteractionHoverExit(double now)
    {
        var hover = hoverCard.GetComponent<ComicHoverMotion>();
        float b = hoverCard.transform.localScale.x, rest = hover.RestScale.x;
        Check(hoverA > rest * 1.005f && Mathf.Abs(b - hoverA) > 1e-4f, "fare kartın üstündeyken kart büyür ve nefes alır", $"dinlenme {rest:0.000}, ölçek {hoverA:0.0000} → {b:0.0000}");
        if (soonCard != null)
        {
            var soonHover = soonCard.GetComponent<ComicHoverMotion>();
            Check(Mathf.Abs(soonCard.transform.localScale.x - soonHover.RestScale.x) < 1e-4f, "\"henüz yok\" kartı fare üstündeyken büyümez, nefes almaz", soonCard.option.id);
            Pointer(soonCard.gameObject, ExecuteEvents.pointerExitHandler);
        }
        Pointer(hoverCard.gameObject, ExecuteEvents.pointerExitHandler);
        phase = 9; next = now + .6;
    }

    static StartOptionCardView selectCard, previousCard;
    static float punchSample;

    static void InteractionSelect(double now)
    {
        var hover = hoverCard.GetComponent<ComicHoverMotion>();
        Check(Mathf.Abs(hoverCard.transform.localScale.x - hover.RestScale.x) < .002f, "fare gidince kart dinlenme boyuna döner", hoverCard.transform.localScale.x.ToString("0.0000"));
        var farmers = panel.FarmerCards.Where(c => c.gameObject.activeSelf).ToList();
        previousCard = farmers.First(c => c.option == panel.SelectedFarmer);
        selectCard = farmers.First(c => c != previousCard && !c.option.comingSoon && MetaSave.IsUnlocked(c.option));
        selectCard.button.onClick.Invoke();
        phase = 10; next = now + .09;
    }

    static void InteractionSelectDone(double now)
    {
        if (punchSample == 0f) { punchSample = selectCard.body.localScale.x; next = now + .5; return; }
        var colors = (StartSelectionPanelUI.CardColors)typeof(StartSelectionPanelUI).GetField("colors", Any).GetValue(panel);
        float rest = selectCard.body.localScale.x;
        Check(panel.SelectedFarmer == selectCard.option && punchSample > colors.selectedScale + .01f && Mathf.Abs(rest - colors.selectedScale) < 1e-3f,
            "seçince kart zıplar, sonra seçili boyda kalır", $"zıplama anı {punchSample:0.000}, sonra {rest:0.000} (seçili boy {colors.selectedScale})");
        Check(selectCard.ring.activeSelf && !previousCard.ring.activeSelf && selectCard.header.color == colors.selectedHeader && previousCard.body.localScale.x < 1.001f,
            "yeşil halka ve şerit yeni seçilene geçti, eskisi normal boyda");
        string pick = Plain(((TextMeshProUGUI)typeof(StartSelectionPanelUI).GetField("pickFarmerName", Any).GetValue(panel)).text);
        Check(pick == selectCard.option.DisplayName, "SEÇİMİN paneli yeni çiftçiyi yazıyor", pick);
        phase = 11; next = now + .2;
    }

    static void OpenClose(double now)
    {
        int nodes = panel.GetComponentsInChildren<Transform>(true).Length;
        int cards = panel.FarmerCards.Count + panel.ScytheCards.Count;
        for (int i = 0; i < 5; i++) { panel.Close(); panel.Open(); }
        Canvas.ForceUpdateCanvases();
        int nodesAfter = panel.GetComponentsInChildren<Transform>(true).Length, cardsAfter = panel.FarmerCards.Count + panel.ScytheCards.Count;
        var start = (Button)typeof(StartSelectionPanelUI).GetField("startButton", Any).GetValue(panel);
        int startCalls = RuntimeCalls(start.onClick), cardCalls = panel.FarmerCards.Concat(panel.ScytheCards).Max(c => RuntimeCalls(c.button.onClick));
        Check(nodes == nodesAfter && cards == cardsAfter && startCalls == 1 && cardCalls == 1, "aç / kapa ×5: düğüm, kart ve dinleyici çoğalmadı",
            $"düğüm {nodes} → {nodesAfter}, kart {cards} → {cardsAfter}, BAŞLAT dinleyicisi {startCalls}, kart dinleyicisi en çok {cardCalls}");
        HideDialogue();
        Capture("tr_secim_sonrasi.png");
        phase = 12; next = now + .1;
    }

    static int RuntimeCalls(UnityEventBase evt)
    {
        object calls = typeof(UnityEventBase).GetField("m_Calls", Any).GetValue(evt);
        var runtime = (IList)calls.GetType().GetField("m_RuntimeCalls", Any).GetValue(calls);
        return runtime.Count;
    }

    static void Pointer<T>(GameObject go, ExecuteEvents.EventFunction<T> handler) where T : IEventSystemHandler =>
        ExecuteEvents.Execute(go, new PointerEventData(EventSystem.current), handler);

    // ---------------- yardımcılar ----------------
    static void SetResolution(int width, int height)
    {
        cam.targetTexture = null;
        if (target != null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        W = width; H = height;
        target = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32); target.Create();
        cam.targetTexture = target;
        foreach (var canvas in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(c => c.isRootCanvas))
            if (canvas.renderMode == RenderMode.ScreenSpaceOverlay || canvas.renderMode == RenderMode.ScreenSpaceCamera && canvas.worldCamera == null)
            { canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = cam; canvas.planeDistance = 1f; }
        Canvas.ForceUpdateCanvases();
    }

    static void Capture(string name)
    {
        cam.Render();
        Directory.CreateDirectory("Logs/StartSelection");
        RenderTexture old = RenderTexture.active; RenderTexture.active = target;
        var image = new Texture2D(W, H, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0, 0, W, H), 0, 0); image.Apply();
        File.WriteAllBytes("Logs/StartSelection/" + name, image.EncodeToPNG());
        RenderTexture.active = old; UnityEngine.Object.DestroyImmediate(image);
    }

    static Rect ScreenRect(RectTransform rect)
    {
        var corners = new Vector3[4]; rect.GetWorldCorners(corners);
        Vector2 min = new(float.MaxValue, float.MaxValue), max = new(float.MinValue, float.MinValue);
        foreach (Vector3 c in corners) { Vector2 p = RectTransformUtility.WorldToScreenPoint(cam, c); min = Vector2.Min(min, p); max = Vector2.Max(max, p); }
        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }

    static Rect PanelRect(RectTransform rt, Bounds local)
    {
        var pts = new[] { new Vector3(local.min.x, local.min.y), new Vector3(local.max.x, local.min.y), new Vector3(local.min.x, local.max.y), new Vector3(local.max.x, local.max.y) }
            .Select(p => panel.transform.InverseTransformPoint(rt.TransformPoint(p))).ToArray();
        return Rect.MinMaxRect(pts.Min(v => v.x), pts.Min(v => v.y), pts.Max(v => v.x), pts.Max(v => v.y));
    }

    static Rect PanelRect(RectTransform rt)
    {
        var c = new Vector3[4]; rt.GetWorldCorners(c);
        var pts = c.Select(p => panel.transform.InverseTransformPoint(p)).ToArray();
        return Rect.MinMaxRect(pts.Min(v => v.x), pts.Min(v => v.y), pts.Max(v => v.x), pts.Max(v => v.y));
    }

    static string PathOf(Transform t)
    {
        var parts = new List<string>();
        for (var x = t; x != null && x != panel.transform; x = x.parent) parts.Add(x.name);
        parts.Reverse();
        return string.Join("/", parts);
    }

    static string Plain(string s) => System.Text.RegularExpressions.Regex.Replace(s ?? "", "<.*?>", "");
    static string Short(string s) { s = Plain(s).Replace("\n", " / "); return s.Length > 50 ? s.Substring(0, 50) + "…" : s; }

    static void Finish()
    {
        SessionState.SetBool(Key, false);
        SessionState.EraseString(Key + ".edit");
        Directory.CreateDirectory("Logs");
        File.WriteAllLines("Logs/StartSelectionVerification.txt", new[] { $"{(failed == 0 ? "PASS" : "FAIL")} {passed} geçti, {failed} düştü" }.Concat(lines));
        EditorApplication.Exit(failed == 0 ? 0 : 1);
    }
}
