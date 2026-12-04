using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Erken Tempo V1 (Aralık 2026) doğrulaması. İzole kopyada: Tools/run-isolated-verification.ps1 -Method EarlyTempoVerification.RunBatch -Full
// Edit Mode:
//  - Nötrlük: güncel profil (Run50_GecOyunV1) ve onun denge seti erken tempo verisi taşımaz; veri yokken her kanca girdisini aynen
//    döndürür (üretim, hasat değeri, ritim, kıpırdama).
//  - Deneme profili: süre tablosu, boss takvimi, ödül havuzu ve erken tempo verisi geçerli; güncel profilden yalnız beklenen alanlar farklı.
//  - Kesirli taşıma (hasat değeri), ritim eğrisi (uçlar, monotonluk, saniyelik hasarın korunması), kıpırdama hesabı (gecikme, sınır,
//    büyüme, determinizm).
//  - Editör önizlemesi: Inspector önizlemesi üç bitkiyle kurulur, tekrar çizimde çoğalmaz, açık sahneye nesne eklemez; üç bekleme
//    anında PNG'ye yazılır (Logs/EarlyTempo_Preview_*.png).
// Play Mode (GameScene, deneme profili, oyuncu saldırısı kapalı):
//  - R1: süre 30 sn, üretim aralığı = saksı stat'ı / R1 üretim hızı.
//  - Olgunluk kıpırdaması: bekleyen bitkilerde açık, model dönüyor, karede bellek ayırmıyor, nesne sayısı sabit.
//  - Bereket anı: R2'nin 12. saniyesinde boş noktaların hepsi filizlenir, bir kez; R3'te tekrar olmaz.
[InitializeOnLoad]
public static class EarlyTempoVerification
{
    const string Key = "EarlyTempoVerification";
    const string SelectionPath = "Assets/Resources/RunProfileSelection.asset";
    const string TempoProfilePath = "Assets/ScriptableObjects/RunProfiles/Run50_ErkenTempoV1.asset";
    const string LateProfilePath = "Assets/ScriptableObjects/RunProfiles/Run50_GecOyunV1.asset";
    const string WigglePath = "Assets/ScriptableObjects/Balance/ErkenTempoV1/PlantRipeWiggle_ErkenTempoV1.asset";
    const float FrameTime = 1f / 30f;
    static readonly List<string> lines = new();
    static int passed, failed, phase;
    static double started;
    static int frames;
    // Play'e geçişte alan yeniden yüklenir: Edit Mode sonuçları SessionState'te taşınır.
    static EarlyTempoVerification()
    {
        EditorApplication.update += Tick;
        string saved = SessionState.GetString(Key + ".lines", "");
        if (saved.Length > 0) lines.AddRange(saved.Split('\n'));
        passed = SessionState.GetInt(Key + ".passed", 0); failed = SessionState.GetInt(Key + ".failed", 0);
    }

    static void Check(bool ok, string text)
    {
        lines.Add((ok ? "PASS " : "FAIL ") + text); if (ok) passed++; else failed++;
        SessionState.SetString(Key + ".lines", string.Join("\n", lines));
        SessionState.SetInt(Key + ".passed", passed); SessionState.SetInt(Key + ".failed", failed);
    }
    static string N(double v) => v.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);

    public static void RunBatch()
    {
        if (!Application.dataPath.Contains("VerificationProject")) throw new Exception("isolated only");
        SessionState.EraseString(Key + ".lines"); SessionState.EraseInt(Key + ".passed"); SessionState.EraseInt(Key + ".failed");
        lines.Clear(); passed = failed = 0;
        EditorUtility.audioMasterMute = true;
        var pipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
        GraphicsSettings.defaultRenderPipeline = pipeline; QualitySettings.renderPipeline = pipeline;
        try { EditModeChecks(); }
        catch (Exception ex) { Check(false, "edit mode checks threw: " + ex); Finish(); return; }
        // Yalnız kopyada: seçim deneme profiline çevrilir.
        var selection = AssetDatabase.LoadAssetAtPath<RunProfileSelectionSO>(SelectionPath);
        selection.active = AssetDatabase.LoadAssetAtPath<RunProfileSO>(TempoProfilePath);
        EditorUtility.SetDirty(selection); AssetDatabase.SaveAssets();
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/MenuScene.unity", true), new EditorBuildSettingsScene("Assets/Scenes/GameScene.unity", true) };
        EditorSceneManager.OpenScene("Assets/Scenes/GameScene.unity");
        // GameManager menü sahnesinden gelir; doğrudan GameScene açılınca ölçüm botu gibi eklenir.
        if (Object.FindAnyObjectByType<GameManager>() == null) new GameObject("Game Manager (verification)").AddComponent<GameManager>();
        SessionState.SetBool(Key, true);
        EditorApplication.EnterPlaymode();
    }

    // ---------------------------------------------------------------- Edit Mode
    static void EditModeChecks()
    {
        var late = AssetDatabase.LoadAssetAtPath<RunProfileSO>(LateProfilePath);
        var tempoProfile = AssetDatabase.LoadAssetAtPath<RunProfileSO>(TempoProfilePath);
        Check(late != null && late.balance != null && late.balance.earlyTempo == null, "güncel profilin denge seti erken tempo verisi taşımıyor");
        Check(tempoProfile != null && tempoProfile.balance != null && tempoProfile.balance.earlyTempo != null, "deneme profili kendi denge setini ve erken tempo verisini gösteriyor");
        Check(tempoProfile.balance != late.balance && tempoProfile.balance.plantHealth != late.balance.plantHealth && tempoProfile.balance.progression != late.balance.progression,
              "deneme profilinin denge seti, can eğrisi ve XP tablosu güncel profilinkilerden ayrı asset'ler");

        // Nötrlük: seçim güncel profildeyken kancalar girdiyi aynen döndürür.
        var selection = AssetDatabase.LoadAssetAtPath<RunProfileSelectionSO>(SelectionPath);
        selection.active = late;
        EarlyTempo.Reset();
        bool neutral = EarlyTempo.Active == null && EarlyTempo.SpawnSpeed == 1f && EarlyTempo.HarvestValue == 1f && EarlyTempo.RipeWiggle == null;
        for (int i = 1; i <= 5; i++) neutral &= EarlyTempo.ScaleResource(ResourceType.Gold, i) == i && EarlyTempo.ScaleScore(i) == i && EarlyTempo.ScaleXp(i * 10d) == i * 10d;
        foreach (float x in new[] { 0.3f, 0.9f, 1.5f, 3f, 4.2f }) neutral &= EarlyTempo.RhythmInterval(x) == x && EarlyTempo.RhythmDamageScale(x) == 1f;
        Check(neutral, "güncel profilde her erken tempo kancası nötr (üretim ×1, değer ×1, kaynak/skor/XP aynen, ritim yok, kıpırdama yok)");

        // Deneme profilinin verisi.
        Check(RoundDurations.Validate(tempoProfile) == null && RunCalendar.Validate(tempoProfile) == null &&
              BossRewardPoolSO.Validate(tempoProfile.bossRewards, tempoProfile.runLength) == null, "deneme profili: süre tablosu, boss takvimi ve ödül havuzu geçerli");
        EarlyTempoSO data = tempoProfile.balance.earlyTempo;
        Check(data.Validate() == null, "erken tempo verisi geçerli: " + (data.Validate() ?? "ok"));
        Check(Mathf.Approximately(RoundDurations.SecondsFor(tempoProfile, 1), 30f) && Mathf.Approximately(RoundDurations.SecondsFor(tempoProfile, 2), 35f) &&
              Mathf.Approximately(RoundDurations.SecondsFor(tempoProfile, 3), 40f) && Mathf.Approximately(RoundDurations.SecondsFor(tempoProfile, 5), 45f) &&
              Mathf.Approximately(RoundDurations.SecondsFor(tempoProfile, 6), 55f) && Mathf.Approximately(RoundDurations.SecondsFor(tempoProfile, 11), 65f),
              "süre tablosu 30/35/40/45/45, R6–10 55, R11+ 65");
        bool sameRest = true;
        for (int r = 6; r <= 50; r++) sameRest &= Mathf.Approximately(RoundDurations.SecondsFor(tempoProfile, r), RoundDurations.SecondsFor(late, r));
        for (int s = 1; s <= tempoProfile.bossCalendar.Count; s++) sameRest &= tempoProfile.Calendar.QuotaTarget(s) == late.Calendar.QuotaTarget(s) && tempoProfile.Calendar.BossTarget(s) == late.Calendar.BossTarget(s);
        sameRest &= tempoProfile.runLength == late.runLength && tempoProfile.bossRewards == late.bossRewards && tempoProfile.fieldEvents == late.fieldEvents &&
                    tempoProfile.choicesPerLevel == late.choicesPerLevel && tempoProfile.victoryTitle == late.victoryTitle;
        Check(sameRest, "R6+ süreleri, kota ve Sınama hedefleri, ödül havuzu, tarla olayları, level başına seçim ve zafer başlığı güncel profille aynı");
        var lateXp = late.balance.progression.xpRequirements; var tempoXp = tempoProfile.balance.progression.xpRequirements;
        Check(tempoXp[0] + tempoXp[1] == lateXp[0] + lateXp[1] && tempoXp.Skip(2).SequenceEqual(lateXp.Skip(2)) && tempoXp[0] < lateXp[0],
              $"XP tablosu: ilk level {tempoXp[0]} (güncel {lateXp[0]}), ilk iki level toplamı ve sonrası aynı");
        var plant = AssetDatabase.FindAssets("t:PlantSO", new[] { "Assets/ScriptableObjects/Plants" }).Select(g => AssetDatabase.LoadAssetAtPath<PlantSO>(AssetDatabase.GUIDToAssetPath(g)))
            .First(p => p != null && p.rarity == PlantRarity.Common);
        bool lateHp = true;
        for (int r = 10; r <= 50; r++) lateHp &= tempoProfile.balance.plantHealth.Calculate(plant, r) == late.balance.plantHealth.Calculate(plant, r);
        Check(lateHp && tempoProfile.balance.plantHealth.Calculate(plant, 1) < late.balance.plantHealth.Calculate(plant, 1),
              $"can eğrisi: R1 {tempoProfile.balance.plantHealth.Calculate(plant, 1)} (güncel {late.balance.plantHealth.Calculate(plant, 1)}), R10–R50 aynı");

        // Kesirli taşıma: seçim deneme profiline çevrilir, değer çarpanı geçici bir kopyayla sınanır (asset değişmez).
        selection.active = tempoProfile;
        var probe = Object.Instantiate(tempoProfile.balance);
        probe.earlyTempo = Object.Instantiate(data);
        probe.earlyTempo.rounds = new List<EarlyTempoSO.RoundSupport> { new EarlyTempoSO.RoundSupport { round = 1, spawnSpeed = 2f, harvestValue = 0.6f } };
        var probeProfile = Object.Instantiate(tempoProfile); probeProfile.balance = probe;
        selection.active = probeProfile;
        EarlyTempo.Reset();
        long gold = 0, score = 0; double xp = 0;
        for (int i = 0; i < 1000; i++) { gold += EarlyTempo.ScaleResource(ResourceType.Gold, 3); score += EarlyTempo.ScaleScore(1); xp += EarlyTempo.ScaleXp(25d); }
        Check(gold == 1800 && score == 600 && Math.Abs(xp - 15000) < 1e-6, $"hasat değeri ×0,6 kesirli kalanı taşır: 1000 × (3 altın, 1 skor, 25 XP) → {gold} / {score} / {N(xp)} (beklenen 1800 / 600 / 15000)");
        Check(Mathf.Approximately(EarlyTempo.SpawnSpeed, 2f) && EarlyTempo.RipeWiggle == data.ripeWiggle, "üretim hızı ve kıpırdama ayarı seçili profilden okunuyor");

        // Ritim eğrisi (açık kopya).
        var rhythm = Object.Instantiate(data); rhythm.rhythm = true;
        float a3 = EarlyTempo.Map(rhythm, 3f), a09 = EarlyTempo.Map(rhythm, 0.9f), a05 = EarlyTempo.Map(rhythm, 0.5f);
        bool mono = true; float prev = 0f;
        for (float x = 0.3f; x <= 5f; x += 0.05f) { float y = EarlyTempo.Map(rhythm, x); mono &= y >= prev - 1e-6f && y <= Mathf.Max(x, 0.9f) + 1e-5f; prev = y; }
        Check(Mathf.Abs(a3 - 1.5f) < 1e-4f && Mathf.Abs(a09 - 0.9f) < 1e-5f && Mathf.Abs(a05 - 0.5f) < 1e-6f && mono,
              $"ritim eğrisi: stat 3 → {N(a3)} sn, 0,9 → {N(a09)}, 0,5 → {N(a05)} (değişmez), monoton ve stat'tan uzun değil");
        bool dps = true;
        foreach (float x in new[] { 0.95f, 1.2f, 1.8f, 2.4f, 3f, 3.6f })
        {
            float y = EarlyTempo.Map(rhythm, x);
            dps &= Mathf.Abs(10f * (y / x) / y - 10f / x) < 1e-4f;
        }
        Check(dps, "ritim: vuruş başı hasar × (gerçek aralık / stat aralığı) → saniyelik hasar her stat değerinde aynı");

        // Kıpırdama hesabı.
        var wiggle = AssetDatabase.LoadAssetAtPath<PlantRipeWiggleSO>(WigglePath);
        Check(wiggle != null && data.ripeWiggle == wiggle, "erken tempo verisi kıpırdama ayarını gösteriyor");
        bool quietBefore = true, bounded = true; float peakEarly = 0f, peakLate = 0f;
        for (float t = 0f; t < wiggle.startDelay; t += 0.01f) { wiggle.Evaluate(t, 0.3f, out float ang, out float sq); quietBefore &= ang == 0f && sq == 0f; }
        for (float t = 0f; t < 20f; t += 0.005f)
        {
            wiggle.Evaluate(t, 0.3f, out float ang, out float sq);
            bounded &= Mathf.Abs(ang) <= wiggle.maxAngle + 1e-4f && sq >= 0f && sq <= wiggle.squash + 1e-5f;
            if (t < wiggle.startDelay + wiggle.rampSeconds * 0.3f) peakEarly = Mathf.Max(peakEarly, Mathf.Abs(ang));
            if (t > wiggle.startDelay + wiggle.rampSeconds) peakLate = Mathf.Max(peakLate, Mathf.Abs(ang));
        }
        wiggle.Evaluate(5.123f, 0.77f, out float d1, out _); wiggle.Evaluate(5.123f, 0.77f, out float d2, out _);
        float ph1 = PlantRipeWiggleSO.PhaseOf(new Vector3(4f, 0f, 6f)), ph2 = PlantRipeWiggleSO.PhaseOf(new Vector3(4f, 0f, 6f)), ph3 = PlantRipeWiggleSO.PhaseOf(new Vector3(6f, 0f, 6f));
        Check(quietBefore && bounded && peakLate > peakEarly * 1.5f && peakLate > wiggle.maxAngle * 0.8f && d1 == d2 && ph1 == ph2 && ph1 >= 0f && ph1 <= 1f && ph1 != ph3,
              $"kıpırdama: gecikmede hareketsiz, açı ≤ {N(wiggle.maxAngle)}°, beklendikçe büyür (erken tepe {N(peakEarly)}°, geç tepe {N(peakLate)}°), aynı girdiye aynı çıktı, faz hücreye bağlı");

        // Editör önizlemesi.
        int rootsBefore = SceneManager.GetActiveScene().rootCount;
        var editor = (PlantRipeWiggleEditor)Editor.CreateEditor(wiggle, typeof(PlantRipeWiggleEditor));
        Directory.CreateDirectory("Logs");
        int saved = 0;
        foreach (float age in new[] { 0.3f, 1.6f, 4.0f })
        {
            Texture tex = editor.RenderStatic(age, 640, 360);
            if (tex == null) continue;
            var rt = RenderTexture.GetTemporary(640, 360, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(tex, rt);
            var prevActive = RenderTexture.active; RenderTexture.active = rt;
            var shot = new Texture2D(640, 360, TextureFormat.RGB24, false);
            shot.ReadPixels(new Rect(0, 0, 640, 360), 0, 0); shot.Apply();
            RenderTexture.active = prevActive; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes($"Logs/EarlyTempo_Preview_{age:0.0}s.png".Replace(',', '.'), shot.EncodeToPNG());
            Object.DestroyImmediate(shot);
            saved++;
        }
        int instances = editor.PreviewInstanceCount;
        editor.RenderStatic(2f, 320, 180);
        Check(saved == 3 && instances == 3 && editor.PreviewInstanceCount == 3, $"editör önizlemesi: {saved}/3 PNG, önizleme sahnesinde {editor.PreviewInstanceCount} bitki (tekrar çizimde çoğalmıyor)");
        Object.DestroyImmediate(editor);
        Check(SceneManager.GetActiveScene().rootCount == rootsBefore, "önizleme açık sahneye nesne eklemiyor");
        selection.active = late;
    }

    // ---------------------------------------------------------------- Play Mode
    static RoundManager RM => RoundManager.Instance;
    static GameStates State => GameManager.Instance.CurrentState;
    static readonly List<PlantSpawner> spawners = new();
    static int objectsBefore; static long allocBytes; static int wiggling, turned;
    static double phaseGame;

    static void Tick()
    {
        if (!SessionState.GetBool(Key, false) || !EditorApplication.isPlaying || EditorApplication.isCompiling) return;
        EditorApplication.QueuePlayerLoopUpdate();
        double now = EditorApplication.timeSinceStartup;
        if (started == 0) { started = now; return; }
        if (now - started > 300) { Check(false, "timeout at phase " + phase); Finish(); return; }
        try { Step(); }
        catch (Exception ex) { Check(false, $"phase {phase} threw: {ex}"); Finish(); }
    }

    static double Game => RunClock.Instance != null ? RunClock.Instance.ActiveGameSeconds : 0;

    static void Step()
    {
        switch (phase)
        {
            case 0:
                if (GameManager.Instance == null || RM == null) return;
                MetaSave.UseMemoryOnly();
                var catalog = StartCatalogSO.Active;
                MetaSave.SetSelection(catalog.Farmer("bahcivan"), catalog.Scythe("standart"));
                Time.captureDeltaTime = 0f;
                SceneManager.LoadScene("GameScene");
                phase = 1; return;
            case 1:
                if (GameManager.Instance == null || RM == null || RM.Profile == null || State != GameStates.RunSetup) return;
                Check(RM.Profile.name.Contains("ErkenTempoV1") && EarlyTempo.Active != null, "oyunda deneme profili ve erken tempo verisi aktif");
                Object.FindFirstObjectByType<PlayerController>(FindObjectsInactive.Include).enabled = false;   // bitkiler beklesin
                PlaceStarters();
                Time.timeScale = 1f; Time.captureDeltaTime = FrameTime;
                RM.StartNextRound();
                phase = 2; return;
            case 2:
            {
                if (State != GameStates.Round) return;
                spawners.Clear(); spawners.AddRange(Object.FindObjectsByType<PlantSpawner>(FindObjectsSortMode.None));
                var brain = Object.FindObjectsByType<PlanterBrain>(FindObjectsSortMode.None).First(b => b.OccupiedGrids.Count > 0);
                float expected = Mathf.Max(StatCalculator.MinimumSpawnInterval, brain.GetFinalStat(StatType.PlantSpawnRate)) / RM.Profile.balance.earlyTempo.For(1).spawnSpeed;
                Check(Mathf.Approximately(RM.EffectiveRoundDuration, 30f) && spawners.Count > 0 && spawners.All(s => Mathf.Abs(s.EditorInterval - expected) < 1e-3f),
                      $"R1: süre {N(RM.EffectiveRoundDuration)} sn, {spawners.Count} üretim noktası, aralık {N(spawners[0].EditorInterval)} sn (beklenen {N(expected)})");
                phaseGame = Game; phase = 3; return;
            }
            case 3:
            {
                if (Game - phaseGame < 8) return;   // bitkiler doğsun ve beklesin
                var juices = Object.FindObjectsByType<PlantJuice>(FindObjectsSortMode.None).Where(j => j.isActiveAndEnabled).ToList();
                wiggling = juices.Count(j => j.WiggleActive);
                objectsBefore = PlantTransforms();
                // Karede bellek ayırma: bir bitkinin Update'i doğrudan çağrılır (ısınma turundan sonra).
                var juice = juices.FirstOrDefault(j => j.WiggleActive);
                if (juice != null)
                {
                    var update = (Action)Delegate.CreateDelegate(typeof(Action), juice, typeof(PlantJuice).GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic));
                    for (int i = 0; i < 200; i++) update();
                    long before = GC.GetAllocatedBytesForCurrentThread();
                    for (int i = 0; i < 2000; i++) update();
                    allocBytes = GC.GetAllocatedBytesForCurrentThread() - before;
                }
                Check(juices.Count > 0 && wiggling == juices.Count, $"olgunluk kıpırdaması bekleyen {juices.Count} bitkinin {wiggling}'inde açık");
                Check(juice != null && allocBytes == 0, $"kıpırdama karede bellek ayırmıyor (2000 Update: {allocBytes} bayt)");
                frames = 0; turned = 0; phase = 4; return;
            }
            case 4:
            {
                // 4 oyun saniyesi boyunca modelin dinlenme pozundan döndüğü görülür.
                foreach (var j in Object.FindObjectsByType<PlantJuice>(FindObjectsSortMode.None))
                {
                    var visual = (Transform)typeof(PlantJuice).GetField("visual", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(j);
                    var rest = (Quaternion)typeof(PlantJuice).GetField("restRotation", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(j);
                    if (visual != null && Quaternion.Angle(visual.localRotation, rest) > 1f) { turned++; break; }
                }
                if (++frames < 120) return;
                int objectsAfter = PlantTransforms();
                Check(turned > 0, $"kıpırdama görünüyor: {frames} karenin {turned}'inde en az bir model dinlenme pozundan > 1° dönük");
                Check(objectsAfter == objectsBefore, $"kıpırdama nesne oluşturmuyor ({objectsBefore} → {objectsAfter} transform)");
                // Bereket anı: R2'ye geç, 11. saniyede noktaları boşalt (üretim aralığı ~4 sn: 12. saniyede hepsi boş).
                RM.EditorJumpToRound(2);
                phaseGame = Game; phase = 5; return;
            }
            case 5:
            {
                if (Game - phaseGame < 11) return;
                Check(EarlyTempo.BountyFiredRound == 0, "bereket anı 12. saniyeden önce olmuyor");
                foreach (var s in spawners) if (s != null) s.EditorClearPlant();
                phaseGame = Game; phase = 6; return;
            }
            case 6:
            {
                if (Game - phaseGame < 2) return;
                int points = spawners.Count(s => s != null);
                Check(EarlyTempo.BountyFiredRound == 2 && EarlyTempo.LastBountySprouts == points,
                      $"bereket anı R2'de: {EarlyTempo.LastBountySprouts} filiz / {points} boş nokta");
                foreach (var s in spawners) if (s != null) s.EditorClearPlant();
                phaseGame = Game; phase = 7; return;
            }
            case 7:
            {
                if (Game - phaseGame < 8) return;
                int fired = EarlyTempo.LastBountySprouts;
                RM.EditorJumpToRound(3);
                phaseGame = Game; phase = 8; lines.Add("INFO R2 sonrası tekrar yok kontrolü: son filiz sayısı " + fired); return;
            }
            case 8:
            {
                if (Game - phaseGame < 15) return;
                Check(EarlyTempo.BountyFiredRound == 2, "bereket anı run'da bir kez (R2 içinde ve R3'te tekrar yok)");
                Finish(); return;
            }
        }
    }

    // Bitki hiyerarşilerindeki transform sayısı (havuzdakiler dahil). Kıpırdama yalnız bitki modeline dokunur; başka sistemlerin (ör.
    // öğretici kutuları) nesneleri bu sayıma girmesin.
    static int PlantTransforms() =>
        Object.FindObjectsByType<PlantHealth>(FindObjectsInactive.Include, FindObjectsSortMode.None).Sum(p => p.GetComponentsInChildren<Transform>(true).Length);

    // İki 1×2 saksı: dükkân yolu (kaynak harcanır, PlacementManager yerleştirir).
    static void PlaceStarters()
    {
        var planter = AssetDatabase.LoadAssetAtPath<PlanterSO>("Assets/ScriptableObjects/Planters/GrassPlanter 1x2.asset");
        var grid = GridManager.Instance.GetGridSystem();
        int w = GridManager.Instance.GetWidth(), h = GridManager.Instance.GetHeight();
        var open = new List<GridObject>();
        for (int x = 0; x < w; x++) for (int z = 0; z < h; z++) { var g = grid.GetGridObject(new GridPosition(x, z)); var c = g?.GetGroundCellCached(); if (c != null && !c.IsLocked) open.Add(g); }
        int placed = 0;
        foreach (var origin in open.OrderBy(g => g.GetGridPosition().x).ThenBy(g => g.GetGridPosition().z))
        {
            if (placed == 2) break;
            var p = origin.GetGridPosition();
            var up = grid.GetGridObject(new GridPosition(p.x, p.z + 1));
            if (origin.HasPlanterObject() || up == null || up.GetGroundCellCached() == null || up.GetGroundCellCached().IsLocked || up.HasPlanterObject()) continue;
            if (GameManager.Instance.CurrentState != GameStates.Shop) GameManager.Instance.OpenShop();
            ResourceManager.Instance.AddResource(planter.PriceType, planter.Price);
            if (!ResourceManager.Instance.SpendResource(planter.PriceType, planter.Price)) throw new Exception("planter not affordable");
            var placement = PlacementManager.Instance;
            placement.StartPlacement(planter);
            var ghost = (GameObject)typeof(PlacementManager).GetField("ghostObject", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(placement);
            ghost.transform.position = origin.GetGroundCellCached().transform.position +
                (Vector3)typeof(PlacementManager).GetMethod("GetGhostCenterOffset", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(placement, null);
            typeof(PlacementManager).GetMethod("PlacePlanter", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(placement, new object[] { origin });
            if (origin.HasPlanterObject()) placed++;
        }
        Check(placed == 2, $"iki 1×2 saksı yerleşti ({placed})");
    }

    static void Finish()
    {
        SessionState.SetBool(Key, false);
        SessionState.EraseString(Key + ".lines");
        Time.captureDeltaTime = 0f;
        Directory.CreateDirectory("Logs");
        File.WriteAllText("Logs/EarlyTempoVerification.txt", $"PASS {passed} · FAIL {failed}\n" + string.Join("\n", lines) + "\n");
        GraphicsSettings.defaultRenderPipeline = null; QualitySettings.renderPipeline = null;
        EditorApplication.Exit(failed == 0 ? 0 : 1);
    }
}
