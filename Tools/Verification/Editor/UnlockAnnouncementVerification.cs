using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using MechanicsTestLab;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Batch (izole kopya): oyun içi açılış duyurusu (30 Kasım 2026). Çalıştırma:
//   Tools/run-isolated-verification.ps1 -Method UnlockAnnouncementVerification.RunBatch -Full
// Editörde: kurulum aracı açılış kartı prefab'ını kurar (ikinci çalıştırma düzene dokunmaz), önizleme dolu; Eri'nin satırları tabloda.
// Oyunda (gerçek GameScene, Mechanics Test Lab oturumu, kayıt yalnız bellekte; diyalog kataloğu boş: yalnız duyuru konuşur): gerçek
// görev tamamlanınca (tek vuruşta 9 Efsanevi → Tüccar + Geniş Orak) Eri küçük kutuda söyler, kart belirir, ikinci açılış birincisi
// bitince gelir; kart tek örnek, Eri kutusunun üstünde, ekranın içinde; kart karede bellek ayırmaz; okunmadan kesilen duyuru sonraki
// round'da yinelenir, okunmuş olan yinelenmez; round dışında açılan sonraki round'da söylenir; ana menü ve yeni run sırayı boşaltır;
// dil değişince satır ve kart çevrilir; en uzun adlar kutuya ve karta sığar. Diyalogla çakışma (kullanıcı: "diyalog varken problem
// çıkmamalı"): duyuru sürerken öğretim gelirse duyuru yol verir ve sonra yinelenir, tepki gelirse duyuru kesilmez; run sonunda Eri'nin
// büyük konuşması açıkken açılış kartları gizli bekler, konuşma kapanınca zıplar.
[InitializeOnLoad]
public static class UnlockAnnouncementVerification
{
    const string Key = "UnlockAnnouncementVerification", LogFile = "Logs/UnlockAnnouncementVerification.txt";
    const int C = 5;
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    static readonly List<string> lines = new();
    static int phase, pass, fail;
    static double next, started;

    static UnlockAnnouncementVerification() { EditorApplication.update += Tick; }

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
        Scenario s = ScenarioPresets.New("Açılış duyurusu", "", "", "", 3);
        s.autoAttack = false;
        Result r = TestSession.StartPlay(s);
        if (!r.Ok) { Check(false, "test oturumu açılamadı", r.Message); Finish(); }
    }

    static void EditorChecks()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(UnlockToastInstaller.PrefabPath) != null) AssetDatabase.DeleteAsset(UnlockToastInstaller.PrefabPath);
        string first = UnlockToastInstaller.Install(false);
        string second = UnlockToastInstaller.Install(false);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(UnlockToastInstaller.PrefabPath);
        var toast = prefab != null ? prefab.GetComponent<UnlockToastUI>() : null;
        Check(first.Contains("prefab kuruldu") && second.Contains("prefab var (düzenine dokunulmadı)") && toast != null && toast.Card != null &&
              toast.Header != null && toast.NameText != null && toast.Icon != null && prefab.GetComponent<GraphicRaycaster>() == null,
            "kurulum aracı kartı kurdu, ikinci çalıştırma düzene dokunmadı; kart tıklama almaz", first + " | " + second);
        Check(toast != null && !string.IsNullOrEmpty(toast.NameText.text) && toast.Icon.sprite != null && !string.IsNullOrEmpty(toast.Header.text),
            "prefab önizlemesi dolu (editörde açınca örnek seçenekle görünür)", toast != null ? $"{toast.Header.text} · {toast.NameText.text}" : "");
        TestQuestData.InstallFresh();
        // Run sonu ekranı güncel kurulumla (4 kart yeri); yalnız izole kopyanın sahnesi değişir.
        EditorSceneManager.OpenScene(Lab.GameScenePath);
        string runEnd = RunEndScreenInstaller.InstallInOpenScene();
        Check(runEnd == null, "run sonu ekranı kuruldu (4 açılış kartı yeri)", runEnd);
        EditorSceneManager.SaveOpenScenes();
        GameText.Language = "tr";
        Check(GameText.Has(DialogueDirector.UnlockFarmerKey) && GameText.Has(DialogueDirector.UnlockScytheKey) &&
              GameText.Format(DialogueDirector.UnlockFarmerKey, "Kâşif").Contains("Kâşif"), "Eri'nin açılış satırları tabloda ({0} = ad)",
            GameText.Format(DialogueDirector.UnlockFarmerKey, "Kâşif") + " | " + GameText.Format(DialogueDirector.UnlockScytheKey, "Seri Orak"));
    }

    // ---------------------------------------------------------------- oyun
    static DialogueDirector D => DialogueDirector.Instance;
    static DialogueBox Box => D.SmallBox;
    static UnlockToastUI Toast => D.Toast;
    static StartCatalogSO Catalog => StartCatalogSO.Active;
    static StartOptionSO Opt(string id) => Catalog.farmers.Cast<StartOptionSO>().Concat(Catalog.scythes).First(o => o.id == id);
    static QuestSO Q(string id) => Catalog.quests.First(q => q != null && q.id == id);
    static StatModifier Mod(StatType s, ModifierOperation op, float v) => new StatModifier { statType = s, target = StatTarget.Player, operation = op, value = v };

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
            TestAttack.RoundTimerFrozen = true;
            switch (phase)
            {
                case 0: Setup(); break;
                case 1: RealUnlocks(); break;
                case 2: Sequence(); break;
                case 3: Interrupted(); break;
                case 4: OutsideRound(); break;
                case 5: Clearing(); break;
                case 6: Language(); break;
                case 7: Yield(); break;
                case 8: RunEndHold(); break;
                case 9: RunEndRelease(); break;
                case 10: RunEndPopped(); break;
                case 11: Fit(); Finish(); return;
            }
            phase++;
            next = now + (phase == 10 ? .9 : .2);   // run sonu kartının zıplaması (DOTween, ölçeksiz) bitsin
        }
        catch (Exception e) { Check(false, "adım " + phase + " hata verdi", e.ToString()); Finish(); }
    }

    static void Setup()
    {
        DialogueDirector.LabEnabled = true;
        DialogueDirector director = DialogueDirector.Ensure();
        director.UseCatalog(ScriptableObject.CreateInstance<DialogueCatalogSO>());   // yalnız duyuru konuşur
        director.EditorCloseAll();
        Check(director.State == GameStates.Round && RoundManager.Instance != null && RoundManager.Instance.IsRoundActive && MetaSave.EditorSessionMemoryOnly,
            "oturum: round içinde, Eri yöneticisi açık (katalog boş), kayıt yalnız bellekte", director.State.ToString());
    }

    // Gerçek görev tamamlanması: önceki run'lardan 995 hasat + tek vuruşta 9 Efsanevi → Tüccar (1.000 hasat) ve Geniş Orak (tek vuruşta 9).
    static void RealUnlocks()
    {
        PlanterSO small = AssetDatabase.LoadAssetAtPath<PlanterSO>("Assets/ScriptableObjects/Planters/GrassPlanter 1x1.asset");
        TestField.ClearField();
        for (int x = C - 1; x <= C + 1; x++) for (int z = C - 1; z <= C + 1; z++) TestField.PlacePlanter(small, new GridPosition(x, z), 0, out _);
        TestStats.Add(Mod(StatType.HarvestDamage, ModifierOperation.Set, 1000000f));
        TestStats.Add(Mod(StatType.CritChance, ModifierOperation.Set, 0f));
        TestStats.Add(Mod(StatType.AreaRadius, ModifierOperation.Set, 2.2f));
        PlantSO grape = AssetDatabase.FindAssets("t:PlantSO").Select(g => AssetDatabase.LoadAssetAtPath<PlantSO>(AssetDatabase.GUIDToAssetPath(g)))
            .Where(p => p != null && p.rarity == PlantRarity.Legendary).OrderBy(p => p.name).First();
        int filled = TestField.FillPlants(grape, 1, true);
        MetaSave.ReportProgress(Q("harvest_total_1000"), 995);
        TestAttack.ResetCooldown();
        Result attack = TestAttack.AttackOnce(TestAttack.WorldOf(new GridPosition(C, C)));
        TestStats.Clear();
        StartOptionSO tuccar = Opt("tuccar"), genis = Opt("genis_orak");
        Check(attack.Ok && filled == 9 && MetaSave.IsUnlocked(tuccar) && MetaSave.IsUnlocked(genis), "tek vuruş: Tüccar ve Geniş Orak açıldı (gerçek görevler)", attack.Message);
        string shown = Box.ShownText;
        Check(D.Announcing == tuccar && Box.IsOpen && shown.Contains(tuccar.DisplayName) && shown.Contains("artık seninle") && D.UnlockQueue.SequenceEqual(new[] { genis }),
            "Eri hemen söyler (küçük kutu): ilk açılış Tüccar; Geniş Orak sırada bekliyor", shown);
        Check(Toast != null && Toast.IsShowing && Toast.Option == tuccar && Toast.NameText.text == tuccar.DisplayName && Toast.Icon.sprite == tuccar.icon &&
              tuccar.icon != null && Toast.Header.text == GameText.Get(UnlockToastUI.FarmerHeaderKey),
            "kart belirdi: YENİ ÇİFTÇİ! · Tüccar · portre", Toast != null ? $"{Toast.Header.text} · {Toast.NameText.text}" : "kart yok");
        // Kart sıfır bellekle hareket eder (giriş sürerken 300 adım).
        long bytes = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 300; i++) Toast.Step(.0002f);
        bytes = GC.GetAllocatedBytesForCurrentThread() - bytes;
        Check(bytes == 0, "kartın hareketi karede bellek ayırmıyor (300 adım)", bytes + " bayt");
        Toast.Step(1f);   // giriş bitti: dinlenme hâli
        Box.Settle();     // kutunun soldan giriş hareketi de bitsin
        Canvas.ForceUpdateCanvases();
        Rect card = ScreenRect(Toast.Card), panel = ScreenRect(Box.Panel);
        bool inside = card.xMin >= 0f && card.yMin >= 0f && card.xMax <= Screen.width && card.yMax <= Screen.height;
        Check(inside && card.yMin >= panel.yMax - 2f && Mathf.Abs(card.xMin - panel.xMin) < panel.width,
            "kart ekranın içinde, Eri'nin kutusunun üstünde", $"kart {card.xMin:0}–{card.xMax:0} × {card.yMin:0}–{card.yMax:0}, kutu üstü {panel.yMax:0} (ekran {Screen.width}×{Screen.height})");
    }

    // Yazı noktalamada durakladığı için küçük adımlarla sonuna kadar (kutu yazı bitince 6 sn sonra kapanır: o süre burada geçmez).
    static void TypeAll() { for (int i = 0; i < 600 && Box.Typing; i++) Box.Step(.25f); }

    static Rect ScreenRect(RectTransform rect)
    {
        var corners = new Vector3[4];
        rect.GetWorldCorners(corners);
        float xMin = corners.Min(c => c.x), xMax = corners.Max(c => c.x), yMin = corners.Min(c => c.y), yMax = corners.Max(c => c.y);
        return Rect.MinMaxRect(xMin, yMin, xMax, yMax);
    }

    // Kutu kapanınca (Boşluk ya da süre) sıradaki açılış kendi satırı ve kartıyla gelir; kart tek örnektir.
    static void Sequence()
    {
        StartOptionSO genis = Opt("genis_orak");
        UnlockToastUI first = Toast;
        Box.Skip();
        string shown = Box.ShownText;
        Check(D.Announcing == genis && Box.IsOpen && shown.Contains(genis.DisplayName) && shown.Contains("artık senin") && D.UnlockQueue.Count == 0,
            "birinci bitince ikinci: Geniş Orak, tırpan satırıyla", shown);
        Check(Toast == first && Toast.Option == genis && Toast.Header.text == GameText.Get(UnlockToastUI.ScytheHeaderKey) &&
              Object.FindObjectsByType<UnlockToastUI>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length == 1,
            "kart aynı örnek, şimdi YENİ TIRPAN! · Geniş Orak", $"{Toast.Header.text} · {Toast.NameText.text}");
        Box.Skip();
        Toast.Step(1f);
        Check(D.Announcing == null && !Box.IsOpen && !Toast.gameObject.activeSelf, "sıra bitti: kutu ve kart kapandı");
    }

    // Kart seçimi gibi bir ekran duyuruyu okunmadan keserse sonraki round'da yinelenir; okunmuşsa yinelenmez.
    static void Interrupted()
    {
        StartOptionSO kasif = Opt("kasif");
        D.AnnounceUnlock(kasif);
        bool shownNow = D.Announcing == kasif && Box.Typing;
        D.ForceState(GameStates.CardSelection);
        bool requeued = D.Announcing == null && D.UnlockQueue.SequenceEqual(new[] { kasif });
        D.ForceState(GameStates.Round);
        Check(shownNow && requeued && D.Announcing == kasif && Box.IsOpen, "okunmadan kesilen duyuru sıranın başına döndü, sonraki round başında yinelendi");
        TypeAll(); Box.Step(2f);   // yazı bitti, 2 sn okundu
        D.ForceState(GameStates.CardSelection);
        bool dropped = D.Announcing == null && D.UnlockQueue.Count == 0;
        D.ForceState(GameStates.Round);
        Check(dropped && D.Announcing == null && !Box.IsOpen, "okunmuş duyuru ekran değişince yinelenmez");
        Toast.Step(1f);
    }

    // Round dışında (dükkân) açılan seçenek sonraki round başında söylenir.
    static void OutsideRound()
    {
        StartOptionSO alim = Opt("alim");
        D.ForceState(GameStates.Shop);
        D.AnnounceUnlock(alim);
        bool waiting = D.Announcing == null && !Box.IsOpen && D.UnlockQueue.SequenceEqual(new[] { alim });
        D.ForceState(GameStates.Round);
        Check(waiting && D.Announcing == alim && Box.IsOpen && Toast.IsShowing, "dükkânda açılan: beklendi, round başında söylendi");
        Box.Skip();
        Toast.Step(1f);
    }

    // Ana menü ve yeni run sırayı boşaltır (run sonu ekranı açılışları kartla gösterir).
    static void Clearing()
    {
        StartOptionSO seri = Opt("seri_orak"), fide = Opt("fidelerin_ustasi"), elektrik = Opt("elektrikci");
        D.AnnounceUnlock(seri);
        D.AnnounceUnlock(fide);
        bool queued = D.Announcing == seri && D.UnlockQueue.SequenceEqual(new[] { fide });
        D.ForceRunStarted();
        bool clearedOnRun = D.UnlockQueue.Count == 0;
        Box.Skip();
        bool nothingNext = D.Announcing == null && !Box.IsOpen;
        D.AnnounceUnlock(elektrik);
        D.ForceState(GameStates.MainMenu);
        bool clearedOnMenu = D.Announcing == null && D.UnlockQueue.Count == 0;
        D.ForceState(GameStates.Round);
        Toast.Step(1f);
        Check(queued && clearedOnRun && nothingNext && clearedOnMenu && D.Announcing == null && !Toast.gameObject.activeSelf,
            "yeni run ve ana menü bekleyen duyuruları boşaltır");
    }

    // Dil değişince açık satır ve kart çevrilir (ad da).
    static void Language()
    {
        StartOptionSO secici = Opt("secici_yetistirici");
        D.AnnounceUnlock(secici);
        GameText.Language = "en";
        string en = Box.ShownText, enName = secici.DisplayName, enHeader = Toast.Header.text, enExpected = GameText.Get(UnlockToastUI.FarmerHeaderKey);
        GameText.Language = "tr";
        string tr = Box.ShownText;
        Check(en.Contains(enName) && en.Contains("is with you now") && Toast.NameText.text == secici.DisplayName && enHeader == enExpected &&
              tr.Contains(secici.DisplayName) && tr.Contains("artık seninle"), "dil değişince satır ve kart çevrildi", $"{en} | {enHeader} | {tr}");
        Box.Skip();
        Toast.Step(1f);
    }

    static DialogueEntry TestEntry(string id, DialogueCategory category, DialogueTrigger trigger, DialogueSize size) => new DialogueEntry
    {
        id = id, category = category, trigger = trigger, size = size, frequency = DialogueFrequency.Repeat, cooldownSeconds = 0f,
        lines = new[] { new DialogueLine { textKey = "tut.hit.0" } },
    };

    // Duyuru sürerken öğretim gelirse duyuru yol verir (konuşma hemen açılır, duyuru sonra yinelenir); tepki gelirse duyuru kesilmez.
    static void Yield()
    {
        var catalog = ScriptableObject.CreateInstance<DialogueCatalogSO>();
        catalog.entries = new[]
        {
            TestEntry("test.guide", DialogueCategory.Guide, DialogueTrigger.RoundStarted, DialogueSize.Small),
            TestEntry("test.react", DialogueCategory.Reaction, DialogueTrigger.BossRound, DialogueSize.Small),
        };
        D.UseCatalog(catalog);
        StartOptionSO dar = Opt("dar_kesim");
        D.AnnounceUnlock(dar);
        bool announcing = D.Announcing == dar && Box.Typing;
        D.Raise(DialogueTrigger.RoundStarted);
        bool guideNow = D.Current != null && D.Current.id == "test.guide" && Box.IsOpen && D.Announcing == null && D.UnlockQueue.SequenceEqual(new[] { dar });
        Box.Skip();
        bool resumed = D.Announcing == dar && Box.IsOpen && Box.ShownText.Contains(dar.DisplayName) && Toast.IsShowing;
        Check(announcing && guideNow && resumed, "duyuru sürerken öğretim geldi: öğretim hemen açıldı, duyuru bitince yeniden geldi (kart da)");
        D.Raise(DialogueTrigger.BossRound);
        bool kept = D.Announcing == dar && Box.ShownText.Contains(dar.DisplayName) && D.Queued != null && D.Queued.id == "test.react";
        Box.Skip();
        bool reactionAfter = D.Current != null && D.Current.id == "test.react" && D.Announcing == null && D.UnlockQueue.Count == 0;
        Box.Skip();
        Toast.Step(1f);
        Check(kept && reactionAfter && !Box.IsOpen && !Toast.gameObject.activeSelf, "tepki duyuruyu kesmedi, duyurudan sonra geldi");
        D.UseCatalog(ScriptableObject.CreateInstance<DialogueCatalogSO>());
    }

    // Run sonu: Eri'nin büyük konuşması açıkken açılış kartları perdenin arkasında zıplamaz; konuşma kapanınca gelir.
    static GameObject runEndPanel;
    static RunEndVignette runEndVignette;
    static RectTransform runEndCard;

    static void RunEndHold()
    {
        var list = (List<StartOptionSO>)typeof(QuestTracker).GetField("unlockedThisRun", Any).GetValue(QuestTracker.Instance);
        list.Clear();
        list.Add(Opt("kasif"));
        D.EditorPlay(TestEntry("test.big", DialogueCategory.Story, DialogueTrigger.None, DialogueSize.Big), false);
        var ui = Object.FindFirstObjectByType<UIManager>(FindObjectsInactive.Include);
        runEndPanel = (GameObject)typeof(UIManager).GetField("runCompletePanel", Any).GetValue(ui);
        runEndVignette = runEndPanel.GetComponentInChildren<RunEndVignette>(true);
        runEndPanel.SetActive(true);
        runEndCard = runEndPanel.GetComponentsInChildren<RectTransform>(true).First(t => t.name == "Unlock Card 0");
        Check(D.BigBox.IsOpen && runEndVignette != null && runEndCard.gameObject.activeInHierarchy, "run sonu açıldı, Eri'nin büyük konuşması açık, açılış kartı (Kâşif) dolu");
    }

    static void RunEndRelease()
    {
        for (int i = 0; i < 10; i++) runEndVignette.StepLate(1f);   // 10 sn konuşma sürdü
        bool held = runEndVignette.LatePending && runEndCard.localScale.x < .01f;
        D.EditorCloseAll();
        runEndVignette.StepLate(.1f);
        bool gap = runEndVignette.LatePending;
        runEndVignette.StepLate(.5f);
        Check(held && gap && !runEndVignette.LatePending, "konuşma açıkken kart gizli bekledi (10 sn), konuşma kapanınca kısa aradan sonra zıpladı",
            $"bekleme ölçeği {runEndCard.localScale.x:0.00}");
    }

    static void RunEndPopped()
    {
        Check(Mathf.Abs(runEndCard.localScale.x - 1f) < .02f, "zıplama bitti: kart tam boy", runEndCard.localScale.x.ToString("0.00"));
        runEndPanel.SetActive(false);
        ((List<StartOptionSO>)typeof(QuestTracker).GetField("unlockedThisRun", Any).GetValue(QuestTracker.Instance)).Clear();
    }

    // En uzun adlar Eri'nin kutusuna ve karta sığar (tr / en).
    static void Fit()
    {
        var problems = new List<string>();
        var text = (TMP_Text)typeof(DialogueBox).GetField("text", Any).GetValue(Box);
        foreach (string language in new[] { "tr", "en" })
        {
            GameText.Language = language;
            foreach (StartOptionSO option in Catalog.farmers.Cast<StartOptionSO>().Concat(Catalog.scythes).Where(o => o.unlockQuest != null))
            {
                D.AnnounceUnlock(option);
                Box.Settle();
                TypeAll();
                Toast.Step(1f);
                Canvas.ForceUpdateCanvases();
                text.ForceMeshUpdate();
                Toast.NameText.ForceMeshUpdate();
                Toast.Header.ForceMeshUpdate();
                bool boxFits = !text.isTextOverflowing && text.textBounds.size.y <= text.rectTransform.rect.height + 1f;
                bool nameFits = !Toast.NameText.isTextOverflowing && Toast.NameText.textBounds.size.x <= Toast.NameText.rectTransform.rect.width + 1f;
                bool headerFits = Toast.Header.textBounds.size.x <= Toast.Header.rectTransform.rect.width + 1f;
                if (!boxFits || !nameFits || !headerFits)
                    problems.Add($"{language} {option.id}: kutu {boxFits}, ad {nameFits} ({Toast.NameText.fontSize:0} pt), etiket {headerFits}");
                Box.Skip();
            }
        }
        GameText.Language = "tr";
        Check(problems.Count == 0, "10 açılışın satırı Eri'nin kutusuna, adı ve etiketi karta sığıyor (tr / en)", string.Join(" | ", problems));
    }

    static void Check(bool ok, string what, string detail = null)
    {
        if (ok) pass++; else fail++;
        lines.Add($"{(ok ? "PASS" : "FAIL")} {what}{(string.IsNullOrEmpty(detail) ? "" : " — " + detail)}");
    }

    static void Finish()
    {
        DialogueDirector.LabEnabled = false;
        TestAttack.RoundTimerFrozen = false;
        SessionState.SetBool(Key, false);
        Directory.CreateDirectory("Logs");
        File.WriteAllLines(LogFile, new[] { $"{(fail > 0 ? "FAIL" : "PASS")} {pass}/{pass + fail}" }.Concat(lines));
        EditorApplication.Exit(fail > 0 ? 1 : 0);
    }
}
