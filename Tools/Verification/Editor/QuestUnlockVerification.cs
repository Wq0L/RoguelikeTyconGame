using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using MechanicsTestLab;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Batch (izole kopya): açılma koşulları (30 Kasım 2026). Çalıştırma:
//   Tools/run-isolated-verification.ps1 -Method QuestUnlockVerification.RunBatch -Full
// Editörde: kurulum aracı görevleri oluşturur ve bağlar (ikinci çalıştırma hiçbir şey değiştirmez), metinler tabloda.
// Oyunda (gerçek GameScene, Mechanics Test Lab oturumu, kayıt yalnız bellekte): her sayaç gerçek oyun olayıyla ilerler (vuruş, hasat,
// level, saksı yerleştirme, tur, zafer); birikimli toplam run'lar arasında korunur, en iyi deneme yeni run'da sıfırlanır; HENÜZ YOK
// seçeneğin görevi sayılmaz; tamamlanan görev seçeneği açar ve run sonu listesine girer; hasat olayı bellek ayırmaz.
[InitializeOnLoad]
public static class QuestUnlockVerification
{
    const string Key = "QuestUnlockVerification", LogFile = "Logs/QuestUnlockVerification.txt";
    static readonly List<string> lines = new();
    static int phase, pass, fail;
    static double next, started;
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

    static QuestUnlockVerification() { EditorApplication.update += Tick; }

    public static void RunBatch()
    {
        if (!Application.dataPath.Contains("VerificationProject")) throw new Exception("isolated only");
        EditorUtility.audioMasterMute = true;
        var pipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
        GraphicsSettings.defaultRenderPipeline = pipeline; QualitySettings.renderPipeline = pipeline;
        try { EditorChecks(); }
        catch (Exception e) { Check(false, "editör adımı hata verdi", e.ToString()); }
        if (!TestSession.SceneExists) TestSceneBuilder.Build();
        EditorSceneManager.OpenScene(Lab.GameScenePath);
        SessionState.SetBool(Key, true);
        SessionState.SetString(Key + ".lines", string.Join("\n", lines));
        SessionState.SetInt(Key + ".pass", pass); SessionState.SetInt(Key + ".fail", fail);
        Scenario s = ScenarioPresets.New("Görevler", "", "", "", 7);
        s.autoAttack = false;
        Result r = TestSession.StartPlay(s);
        if (!r.Ok) { Check(false, "test oturumu açılamadı", r.Message); Finish(); }
    }

    // ---------------------------------------------------------------- editör: veri
    static void EditorChecks()
    {
        string first = TestQuestData.InstallFresh();
        string second = StartSelectionInstaller.Install(false);
        lines.Add("INFO kurulum: " + first.Replace("\n", " | "));
        Check(second.Contains("görevler: 0 oluşturuldu, 0 seçeneğe bağlandı, 0 göreve liste yeri açıldı"), "kurulum aracı ikinci kez: görevlere dokunmadı",
            second.Split('\n').FirstOrDefault(l => l.StartsWith("görevler")));
        var catalog = AssetDatabase.LoadAssetAtPath<StartCatalogSO>("Assets/Resources/StartCatalog.asset");
        var options = catalog.farmers.Cast<StartOptionSO>().Concat(catalog.scythes).Concat(catalog.comingSoonFarmers).Concat(catalog.comingSoonScythes).ToList();
        var bad = new List<string>();
        foreach (var row in StartSelectionInstaller.Quests)
        {
            var quest = AssetDatabase.LoadAssetAtPath<QuestSO>($"{StartSelectionInstaller.QuestFolder}/{row.asset}.asset");
            var option = options.FirstOrDefault(o => o.id == row.option);
            if (quest == null || quest.id != row.id || quest.counter != row.counter || quest.target != row.target || !catalog.quests.Contains(quest) ||
                option == null || option.unlockQuest != quest)
                bad.Add(row.id);
        }
        Check(bad.Count == 0 && catalog.quests.Count == StartSelectionInstaller.Quests.Length,
            $"{StartSelectionInstaller.Quests.Length} görev kuruldu, hedef / tür doğru, katalogda ve seçeneğine bağlı", string.Join(", ", bad));
        var open = options.Where(o => o.unlockQuest == null).Select(o => o.id).ToList();
        Check(open.Count == 2 && open.Contains("bahcivan") && open.Contains("standart"), "baştan açık yalnız Bahçıvan ve Standart", string.Join(", ", open));
        Check(AssetDatabase.FindAssets("t:QuestSO").Select(g => AssetDatabase.LoadAssetAtPath<QuestSO>(AssetDatabase.GUIDToAssetPath(g))).All(q => q.id != "legendary_5_run"),
            "eski 'tek denemede 5 Efsanevi' görevi kaldırıldı (Seçici yeni görevine geçti)");
        GameText.Language = "tr";
        var texts = StartSelectionInstaller.Quests.Select(row => (row, quest: catalog.quests.First(q => q.id == row.id))).ToList();
        Check(texts.All(t => t.quest.Description == t.row.text), "görev metinleri çeviri tablosundan (Türkçe)",
            string.Join(" | ", texts.Where(t => t.quest.Description != t.row.text).Select(t => $"{t.row.id}: {t.quest.Description}")));
        GameText.Language = "en";
        Check(texts.All(t => t.quest.Description != t.row.text && !string.IsNullOrWhiteSpace(t.quest.Description)), "İngilizce görev metinleri var",
            string.Join(" | ", texts.Select(t => t.quest.Description)));
        GameText.Language = "tr";
    }

    // ---------------------------------------------------------------- oyun
    static QuestTracker Tracker => QuestTracker.Instance;
    static RoundManager RM => RoundManager.Instance;
    static StartCatalogSO Catalog => StartCatalogSO.Active;
    static QuestSO Q(string id) => Catalog.quests.First(q => q.id == id);
    static List<QuestSO> Active => (List<QuestSO>)typeof(QuestTracker).GetField("active", Any).GetValue(Tracker);
    static void ResetRun() => typeof(QuestTracker).GetMethod("ResetRun", Any).Invoke(Tracker, null);
    static void Flush() => typeof(QuestTracker).GetMethod("FlushSave", Any).Invoke(Tracker, null);
    static readonly List<(StartOptionSO option, bool soon)> moved = new();
    static int roundsBefore;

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
        if (now - started > 180) { Check(false, "zaman aşımı, adım " + phase); Finish(); return; }
        if (now < next || !TestSession.Ready) return;
        try
        {
            switch (phase)
            {
                case 0: Exclusion(); phase = 1; next = now + .3; return;
                case 1: Counters(); phase = 2; next = now + .5; return;
                case 2: LevelsAndRuns(); phase = 3; next = now + .5; return;
                case 3: RoundAndWin(); phase = 4; next = now + 2.5; return;
                case 4: ResolveFinal(); phase = 5; next = now + 2.0; return;
                case 5: AfterWin(); Finish(); return;
            }
        }
        catch (Exception e) { Check(false, "adım " + phase + " hata verdi", e.ToString()); Finish(); }
    }

    // 30 Kasım 2026 (Bölüm 3.9.3): yedi yeni seçenek de oyunda, bütün görevler sayılır. Kural (HENÜZ YOK seçeneğin görevi sayılmaz)
    // bir seçenek bu oturumda (bellekte) geçici olarak HENÜZ YOK işaretlenerek sınanır; sonda geri alınır.
    static void Exclusion()
    {
        Check(Tracker != null && MetaSave.EditorSessionMemoryOnly, "oturum: QuestTracker var, kayıt yalnız bellekte");
        ResetRun();
        Check(Active.Count == StartSelectionInstaller.Quests.Length && Catalog.comingSoonFarmers.Count == 0 && Catalog.comingSoonScythes.Count == 0,
            $"yedi yeni seçenek de oyunda: bütün görevler sayılır ({Active.Count})", string.Join(", ", Active.Select(q => q.id)));
        var elektrikci = Catalog.farmers.First(o => o.id == "elektrikci");
        moved.Add((elektrikci, elektrikci.comingSoon));
        elektrikci.comingSoon = true;
        ResetRun();
        var skipped = Active.Select(q => q.id).ToList();
        elektrikci.comingSoon = false;
        ResetRun();
        Check(!skipped.Contains("electric_total_600") && skipped.Count == StartSelectionInstaller.Quests.Length - 1 && Active.Count == StartSelectionInstaller.Quests.Length,
            "HENÜZ YOK işaretli seçeneğin görevi sayılmaz (Elektrikçi geçici işaretlendi); işaret kalkınca yine sayılır", $"{skipped.Count} → {Active.Count}");
    }

    static PlantSO Plant(PlantRarity rarity) => AssetDatabase.FindAssets("t:PlantSO").Select(g => AssetDatabase.LoadAssetAtPath<PlantSO>(AssetDatabase.GUIDToAssetPath(g)))
        .Where(p => p != null && p.rarity == rarity).OrderBy(p => p.name).First();

    // Bir vuruşta 9 Efsanevi (tek vuruş görevi), hasat / doğrudan / Efsanevi / vuruş toplamları, 1x1 saksı yerleştirme, elektrik hasadı.
    static void Counters()
    {
        PlanterSO small = AssetDatabase.LoadAssetAtPath<PlanterSO>("Assets/ScriptableObjects/Planters/GrassPlanter 1x1.asset");
        TestField.ClearField();
        int placed = 0;
        for (int x = 4; x <= 6; x++) for (int z = 4; z <= 6; z++) if (TestField.PlacePlanter(small, new GridPosition(x, z), 0, out _).Ok) placed++;
        int smallProgress = Tracker.Progress(Q("small_planters_30"));
        Check(placed == 9 && smallProgress == 9, "1x1 saksı yerleştirme sayılır (9 saksı → 9)", $"yerleşen {placed}, ilerleme {smallProgress}");

        TestStats.Add(new StatModifier { statType = StatType.HarvestDamage, target = StatTarget.Player, operation = ModifierOperation.Set, value = 1000000f });
        TestStats.Add(new StatModifier { statType = StatType.CritChance, target = StatTarget.Player, operation = ModifierOperation.Set, value = 0f });
        TestStats.Add(new StatModifier { statType = StatType.AreaRadius, target = StatTarget.Player, operation = ModifierOperation.Set, value = 2.2f });
        PlantSO grape = Plant(PlantRarity.Legendary);
        int filled = TestField.FillPlants(grape, 1, true);
        TestAttack.ResetCooldown();
        var before = (h: Tracker.Progress(Q("harvest_total_1000")), d: Tracker.Progress(Q("direct_total_2000")), l: Tracker.Progress(Q("legendary_total_150")),
                      a: Tracker.Progress(Q("attacks_total_2500")));
        Result attack = TestAttack.AttackOnce(TestAttack.WorldOf(new GridPosition(5, 5)));
        var after = (h: Tracker.Progress(Q("harvest_total_1000")), d: Tracker.Progress(Q("direct_total_2000")), l: Tracker.Progress(Q("legendary_total_150")),
                     a: Tracker.Progress(Q("attacks_total_2500")));
        Check(attack.Ok && filled == 9 && after.h - before.h == 9 && after.d - before.d == 9 && after.l - before.l == 9 && after.a - before.a == 1,
            "tek vuruşta 9 Efsanevi: hasat +9, tırpanla hasat +9, Efsanevi +9, vuruş +1",
            $"{attack.Message} · dolu {filled} · hasat {after.h - before.h}, doğrudan {after.d - before.d}, Efsanevi {after.l - before.l}, vuruş {after.a - before.a}");
        var genis = Catalog.scythes.First(o => o.id == "genis_orak");
        Check(MetaSave.IsQuestDone(Q("nine_in_one")) && MetaSave.IsUnlocked(genis) && Tracker.UnlockedThisRun.Contains(genis),
            "tek vuruşta 9 bitki: görev tamam, Geniş Orak açıldı ve bu run'ın açılış listesinde");

        // Elektrikle hasat: öldüren vuruş elektrik (sayaç ayrımı; elektrik mekaniği kendi testinde).
        TestField.FillPlants(grape, 1, true);
        int e0 = Tracker.Progress(Q("electric_total_600")), d0 = Tracker.Progress(Q("direct_total_2000")), h0 = Tracker.Progress(Q("harvest_total_1000"));
        PlantHealth plant = TestField.PlantAt(new GridPosition(4, 4));
        plant.TakeDamage(int.MaxValue, DamageType.Electric, false, 1f);
        Check(plant.IsDead && Tracker.Progress(Q("electric_total_600")) - e0 == 1 && Tracker.Progress(Q("direct_total_2000")) == d0 && Tracker.Progress(Q("harvest_total_1000")) - h0 == 1,
            "elektrikle hasat: elektrik +1 ve hasat +1, tırpanla hasat değişmedi");

        // Hasat olayı bellek ayırmaz (görev listesinde döngü, sözlükte sayı). Sıradan bitki: ölçüm sırasında hiçbir görev tamamlanmasın.
        TestField.FillPlants(Plant(PlantRarity.Common), 1, true);
        PlantHealth alive = TestField.PlantAt(new GridPosition(5, 5));
        var handler = (Action<PlantHealth>)Delegate.CreateDelegate(typeof(Action<PlantHealth>), Tracker, typeof(QuestTracker).GetMethod("HandleHarvest", Any));
        for (int i = 0; i < 10; i++) handler(alive);
        long bytes = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 200; i++) handler(alive);
        bytes = GC.GetAllocatedBytesForCurrentThread() - bytes;
        Check(bytes == 0, "hasat olayı başına sayım bellek ayırmıyor (200 olay)", bytes + " bayt");

        // Birikimli görev, kayıttaki toplamla tamamlanır: Tüccar (1.000 hasat).
        var harvestQuest = Q("harvest_total_1000");
        Flush();
        int saved = MetaSave.BestProgress(harvestQuest);
        Check(saved >= 200 && Tracker.Progress(harvestQuest) == saved, "tur sonu yazımı: bekleyen toplam kayda geçti", saved.ToString());
        MetaSave.ReportProgress(harvestQuest, 995);
        TestField.FillPlants(grape, 1, true);
        TestAttack.ResetCooldown();
        TestAttack.AttackOnce(TestAttack.WorldOf(new GridPosition(5, 5)));
        var tuccar = Catalog.farmers.First(o => o.id == "tuccar");
        Check(MetaSave.IsQuestDone(harvestQuest) && MetaSave.IsUnlocked(tuccar) && Tracker.UnlockedThisRun.Contains(tuccar),
            "önceki run'lardan 995 + bu vuruşun 9 hasadı → 1.000'i geçti: Tüccar açıldı", $"toplam {MetaSave.BestProgress(harvestQuest)}");
        TestStats.Clear();
    }

    static void LevelsAndRuns()
    {
        var levelQuest = Q("levels_total_150");
        int l0 = Tracker.Progress(levelQuest), lv0 = ProgressionManager.Instance.CurrentLevel;
        TestStats.GiveXP(2000);
        int gained = ProgressionManager.Instance.CurrentLevel - lv0;
        Check(gained > 0 && Tracker.Progress(levelQuest) - l0 == gained, $"level atlama sayılır ({gained} level → +{Tracker.Progress(levelQuest) - l0})");

        // Yeni run: birikimli toplam korunur, en iyi deneme sayacı (tek vuruş) sıfırlanır; kayıttaki en iyi değer kalır.
        var attackQuest = Q("attacks_total_2500");
        int attacks = Tracker.Progress(attackQuest);
        ResetRun();
        Check(Tracker.Progress(attackQuest) == attacks && MetaSave.BestProgress(attackQuest) == attacks && Tracker.UnlockedThisRun.Count == 0,
            "yeni run: birikimli toplam (vuruş) korunur, bu run'ın açılış listesi boşalır", $"vuruş {attacks}");
        var roundQuest = Q("reach_round_35");
        Check(Tracker.Progress(roundQuest) == 0, "yeni run: en iyi deneme sayacı (tur) bu run için 0'dan başlar");

        // Kilitli kart ilerleme satırı türüne göre.
        GameText.Language = "tr";
        MetaSave.ReportProgress(Q("legendary_total_150"), 87);
        MetaSave.ReportProgress(roundQuest, 22);
        string cumulative = StartSelectionPanelUI.QuestProgressLine(Q("legendary_total_150"), false);
        string round = StartSelectionPanelUI.QuestProgressLine(roundQuest, false);
        string swing = StartSelectionPanelUI.QuestProgressLine(Q("nine_in_one"), false);
        string win = StartSelectionPanelUI.QuestProgressLine(Q("win_run"), false);
        string thousand = StartSelectionPanelUI.QuestProgressLine(Q("direct_total_2000"), false);
        Check(cumulative.Contains("Toplam: 87 / 150") && round.Contains("En iyi deneme: 22 / 35") && swing.Contains("En iyi vuruş: 9 / 9") && win == "" && thousand.Contains("/ 2.000"),
            "kilitli kart satırı: birikimli 'Toplam', en iyi deneme, en iyi vuruş, hedefi 1 olanda satır yok, binlik ayırıcı",
            $"{cumulative.Trim()} | {round.Trim()} | {swing.Trim()} | '{win}' | {thousand.Trim()}");
    }

    static void RoundAndWin()
    {
        var kasif = Catalog.farmers.First(o => o.id == "kasif");
        bool jumped = RM.EditorJumpToRound(35);
        Check(jumped && RM.CurrentRound == 35 && MetaSave.IsQuestDone(Q("reach_round_35")) && MetaSave.IsUnlocked(kasif),
            "35. tura ulaşmak: görev tamam, Kâşif açıldı", $"tur {RM.CurrentRound}");
        roundsBefore = MetaSave.BestProgress(Q("win_run"));
        RM.EditorJumpToRound(RM.MaxRounds);
        Check(RM.EditorEndRound(false), "son tur bitirildi (zafer)");
    }

    // Son turun seçimleri (kart / boss ödülü) oyuncu gibi ilk seçenekle geçilir; run sonu bir sonraki adımda denetlenir.
    static void ResolveFinal()
    {
        int guard = 0;
        while (GameManager.Instance.CurrentState != GameStates.RunComplete && guard++ < 20)
        {
            if (GameManager.Instance.CurrentState == GameStates.CardSelection)
            {
                var cards = UnityEngine.Object.FindAnyObjectByType<CardSelectionUI>();
                var offers = (System.Collections.IList)typeof(CardSelectionUI).GetField("currentCards", Any).GetValue(cards);
                typeof(CardSelectionUI).GetMethod("OnCardSelected", Any).Invoke(cards, new[] { offers[0] });
            }
            else if (GameManager.Instance.CurrentState == GameStates.RoundChoice)
            {
                var boss = BossRewardManager.Instance;
                if (boss != null && boss.IsPending && boss.Offer.Count > 0 && !boss.Choose(boss.Offer[0])) { boss.EditorDiscardPendingOffer(); RM.ContinueAfterRoundChoice(); }
                else if (boss != null && boss.IsPending) { boss.EditorDiscardPendingOffer(); RM.ContinueAfterRoundChoice(); }
                else break;
            }
            else break;
        }
    }

    static void AfterWin()
    {
        var gozuKara = Catalog.farmers.First(o => o.id == "gozu_kara");
        Check(GameManager.Instance.CurrentState == GameStates.RunComplete && RM.Outcome == RunOutcome.Victory && MetaSave.IsQuestDone(Q("win_run")) &&
              MetaSave.IsUnlocked(gozuKara) && Tracker.UnlockedThisRun.Contains(gozuKara),
            "denemeyi kazanmak: görev tamam, Gözü Kara açıldı ve run sonu listesinde", $"durum {GameManager.Instance.CurrentState}, sonuç {RM.Outcome}");
        var screen = UnityEngine.Object.FindAnyObjectByType<RunCompleteUI>(FindObjectsInactive.Include);
        var names = screen != null ? screen.GetComponentsInChildren<TMPro.TMP_Text>(false).Select(t => t.text).ToList() : new List<string>();
        Check(names.Contains(gozuKara.DisplayName), "zaferle açılan seçenek run sonu ekranındaki kartta görünüyor (ekran açıldıktan sonra tamamlansa da)",
            string.Join(" | ", names.Where(n => n.Length < 40).Take(12)));
    }

    static void Restore()
    {
        foreach (var (option, soon) in moved) option.comingSoon = soon;
        moved.Clear();
    }

    static void Check(bool ok, string what, string detail = null)
    {
        if (ok) pass++; else fail++;
        lines.Add($"{(ok ? "PASS" : "FAIL")} {what}{(string.IsNullOrEmpty(detail) ? "" : " — " + detail)}");
    }

    static void Finish()
    {
        try { Restore(); } catch (Exception e) { lines.Add("FAIL geri alma: " + e.Message); fail++; }
        SessionState.SetBool(Key, false);
        Directory.CreateDirectory("Logs");
        File.WriteAllLines(LogFile, new[] { $"{(fail > 0 ? "FAIL" : "PASS")} {pass}/{pass + fail}" }.Concat(lines));
        EditorApplication.Exit(fail > 0 ? 1 : 0);
    }
}
