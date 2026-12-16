using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// Steam demosu (16 Aralık 2026) işlev testi: kurulum aracının yazdığı demo verisi, demo modunun oyuna bağlanması ve skor verilerek
// sürülen 25 round'luk akış. Denge ya da oyun hissi testi değildir. İzole kopyada çalışır:
//   Tools/run-isolated-verification.ps1 -Method SteamDemoVerification.RunBatch -Full
[InitializeOnLoad]
public static class SteamDemoVerification
{
    const string Key = "SteamDemoVerification.Running";
    const string PreNotes = "Logs/SteamDemoVerification.pre.txt";
    static int phase, round = 1, errors, eventsSeen;
    static double next;
    static readonly List<string> notes = new();
    static List<BossRewardSO> hidden = new();

    static SteamDemoVerification() { EditorApplication.update += Tick; }

    static void Check(bool ok, string message)
    {
        if (!ok) throw new Exception(message);
        notes.Add("PASS " + message);
    }

    static string Snapshot(DemoSetupSO setup) =>
        JsonUtility.ToJson(setup.sourceProfile) + JsonUtility.ToJson(setup.sourceProfile.bossRewards) + JsonUtility.ToJson(setup.sourceProfile.fieldEvents) +
        JsonUtility.ToJson(setup.sourceStartCatalog) + JsonUtility.ToJson(setup.sourceDialogueCatalog);

    public static void RunBatch()
    {
        try
        {
            // ---- Veri (Play dışında) ----
            DemoSetupSO setup = DemoSetupTool.LoadOrCreateSetup();
            string before = Snapshot(setup);
            // Kullanıcının 16–17 Aralık kararları (aracın varsayılanı): 16 ödül gizli, 15'i kalır.
            hidden = new List<BossRewardSO>(setup.hiddenRewards);
            Check(hidden.Count == 16 && hidden.Select(r => r.id).OrderBy(x => x).SequenceEqual(DemoSetupTool.DefaultHiddenRewards.OrderBy(x => x)),
                "Gizli ödül listesi kararla aynı (16): " + string.Join(", ", hidden.Select(r => r.id)));
            SessionState.SetString(Key + ".hidden", string.Join("|", hidden.Select(AssetDatabase.GetAssetPath)));
            string error = DemoSetupTool.Setup();
            Check(error == null, "Kurulum aracı demo verisini hatasız yazdı" + (error != null ? ": " + error : ""));
            string again = DemoSetupTool.Setup();
            Check(again == null && AssetDatabase.FindAssets("t:RunProfileSO", new[] { DemoSetupTool.DataFolder }).Length == 1,
                "Aracı yeniden çalıştırmak asset çoğaltmıyor");
            Check(Snapshot(setup) == before, "Tam oyunun kaynak asset'leri değişmedi");

            var config = AssetDatabase.LoadAssetAtPath<DemoConfigSO>(DemoSetupTool.ConfigPath);
            var profile = config.profile;
            Check(profile != null && profile != setup.sourceProfile && AssetDatabase.GetAssetPath(profile).StartsWith(DemoSetupTool.DataFolder),
                "Demo profili ayrı bir asset");
            Check(profile.runLength == 25, "Demo 25 round");
            Check(string.Join(",", profile.bossCalendar.Select(d => d.round)) == "3,6,10,13,16,20,23,25" && profile.bossCalendar.Last().final,
                "Sınama takvimi 3…23 + R25 final");
            long sourceLast = setup.sourceProfile.TargetFor(setup.sourceProfile.Calendar.PeriodOf(25));
            Check(profile.segmentTargets.Last() == (long)Math.Ceiling(sourceLast * 2.0 / 3.0),
                $"Kısalan son dönemin kotası 2/3 ({profile.segmentTargets.Last()} ↔ kaynak {sourceLast})");
            Check(profile.segmentTargets.Take(7).SequenceEqual(Enumerable.Range(1, 7).Select(p => setup.sourceProfile.TargetFor(p))),
                "İlk 7 dönemin kotası tam oyunla aynı (çarpan 1)");
            Check(profile.roundDurations.All(b => b.fromRound <= 25), "Süre bantları 25 round içinde");
            Check(profile.bossRewards != setup.sourceProfile.bossRewards && profile.fieldEvents != setup.sourceProfile.fieldEvents,
                "Ödül havuzu ve kapris planı demoya ait");
            var kept = profile.bossRewards.stages.SelectMany(st => st.rewards).Select(e => e.reward).ToList();
            Check(!kept.Any(hidden.Contains) && !profile.bossRewards.rewards.Any(hidden.Contains), "Gizlenen 16 ödülün hiçbiri demo havuzunda yok");
            Check(string.Join(",", kept.Select(r => r.id).OrderBy(x => x)) ==
                  "acgozlu_hasat,agir_darbe,altin_hedef,artci_patlama,bereketli_toprak,bilgi_filizi,canavar_kesimi,genis_savurus,hizli_bilek,keskin_bicak,kivilcim,kritik_goz,nadir_reaktor,nadir_tohum,yikim_gucu",
                  "Demoda kalan 15 ödül: " + string.Join(", ", kept.Select(r => r.id)));
            Check(setup.sourceProfile.bossRewards.stages.SelectMany(st => st.rewards).Count() == 31, "Tam oyun havuzu 31 ödülle duruyor");
            Check(profile.bossRewards.stages[2].firstRound == 20 && setup.sourceProfile.bossRewards.stages[2].firstRound == 22,
                "Güçlü aşama demoda R20, tam oyunda R22");
            Check(!profile.Calendar.FinalRoundHasChoices && setup.sourceProfile.Calendar.FinalRoundHasChoices,
                "Final Sınamasında demoda seçim yok, tam oyunda var");

            var plan = profile.fieldEvents;
            Check(plan.firstRound == 20 && plan.bossRounds.All(w => w.kind == FieldEventKind.ThornSiege) && plan.bossRounds.Count == 1 &&
                  plan.normalRounds.Count == 0, "Kapris planı: yalnız Diken Kuşatması, R20'den itibaren");
            var picks = new List<string>();
            for (int r = 1; r <= 25; r++)
            {
                bool boss = profile.bossCalendar.Any(d => d.round == r);
                if (plan.TryPick(r, boss, new System.Random(r), null, out FieldEventKind kind)) picks.Add($"R{r}:{kind}");
            }
            Check(string.Join(" ", picks) == "R20:ThornSiege R23:ThornSiege R25:ThornSiege", "Kapris round'ları: " + string.Join(" ", picks));

            var catalog = config.startCatalog;
            Check(string.Join(",", catalog.farmers.Select(f => f.id)) == "bahcivan,tuccar" &&
                  string.Join(",", catalog.scythes.Select(s => s.id)) == "standart,genis_orak", "Başlangıç kataloğu: 2 çiftçi, 2 tırpan");
            Check(catalog.quests.Count == 0 && !catalog.showComingSoon, "Demo kataloğunda görev ve 'henüz yok' yok");

            var dialogue = config.dialogueCatalog;
            int guides = setup.sourceDialogueCatalog.entries.Count(e => e.category == DialogueCategory.Guide);
            Check(dialogue.entries.All(DemoSetupTool.IsDemoDialogue) && dialogue.entries.Length > 0, "Demo diyalog kataloğunda hikâye konuşması yok");
            Check(dialogue.entries.Count(e => e.category == DialogueCategory.Guide) == guides, $"Tutorial konuşmalarının hepsi duruyor ({guides})");
            Check(setup.sourceDialogueCatalog.entries.Any(e => e.category == DialogueCategory.Story), "Tam oyun kataloğunda hikâye duruyor");

            // ---- Demo modu (Play dışında) ----
            DemoMode.ForceForTests(true);
            Check(DemoMode.IsActive && RunProfileSelectionSO.Active == profile && StartCatalogSO.Active == catalog, "Demo modu profili ve kataloğu değiştiriyor");
            Check(MetaSave.ActiveFileName == "meta_demo.json", "Demo kendi kayıt dosyasını kullanıyor");
            Check(MetaSave.IsUnlocked(catalog.farmers[1]) && MetaSave.IsUnlocked(catalog.scythes[1]), "Tüccar ve Geniş Orak demoda açık");
            var kasif = setup.sourceStartCatalog.farmers.FirstOrDefault(f => f.id == "kasif");
            Check(kasif != null && !MetaSave.IsUnlocked(kasif), "Demo dışı çiftçi demoda açılmıyor");
            Check(DemoSceneSettings.Blocks(UnlockType.TileBehavior_Tornado) && DemoSceneSettings.Blocks(UnlockType.TileBehavior_Boomerang),
                "Kasırga ve bumerang demoda kilitli");
            Check(!DemoSceneSettings.Blocks(UnlockType.TileBehavior_Explosive) && !DemoSceneSettings.Blocks(UnlockType.TileBehavior_Electric),
                "Patlama ve elektrik demoda açık");
            var powerSky = typeof(SpaceBackground).GetProperty("PowerSkyOn", BindingFlags.Static | BindingFlags.NonPublic);
            bool savedSky = GameSettings.PowerSky; GameSettings.PowerSky = true;
            Check(!(bool)powerSky.GetValue(null), "Demoda gökyüzü güce göre renk değiştirmiyor");
            DemoMode.ForceForTests(false);
            Check((bool)powerSky.GetValue(null), "Tam oyunda 'güce göre' gökyüzü çalışıyor");
            GameSettings.PowerSky = savedSky;
            DemoMode.ForceForTests(true);
            DemoMode.ForceForTests(false);
            Check(RunProfileSelectionSO.Active != profile && MetaSave.ActiveFileName == MetaSave.FileName && !DemoSceneSettings.Blocks(UnlockType.TileBehavior_Tornado),
                "Demo modu kapalıyken tam oyun");

            // ---- Akış (Play) ----
            DemoMode.ForceForTests(true);
            SessionState.SetBool(Key, true);
            Directory.CreateDirectory("Logs");
            File.WriteAllLines(PreNotes, notes);   // Play'e girişte kod yeniden yüklenir: Play öncesi kayıtlar dosyada kalır
            var pipeline = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.RenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
            UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline = pipeline; QualitySettings.renderPipeline = pipeline;
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/MenuScene.unity", true), new EditorBuildSettingsScene("Assets/Scenes/GameScene.unity", true) };
            EditorSceneManager.OpenScene("Assets/Scenes/GameScene.unity");
            if (Object.FindAnyObjectByType<GameManager>() == null) new GameObject("Game Manager (verification)").AddComponent<GameManager>();
            EditorApplication.EnterPlaymode();
        }
        catch (Exception e) { Finish(e.ToString()); }
    }

    static void Log(string message, string trace, LogType type)
    {
        if (trace.Contains("UnityEditor.Search.SearchDatabase") && !trace.Contains("Assets/Scripts/"))
        {
            notes.Add("EDITOR ALTYAPISI (oyun değil): " + message);
            return;
        }
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) { errors++; notes.Add("HATA " + message); }
    }

    static object Get(object obj, string field) =>
        obj.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)?.GetValue(obj);

    static void Tick()
    {
        if (!SessionState.GetBool(Key, false) || !EditorApplication.isPlaying || EditorApplication.isCompiling) return;
        if (EditorApplication.timeSinceStartup < next) return;
        try
        {
            if (phase == 0)
            {
                Application.logMessageReceived += Log;
                next = EditorApplication.timeSinceStartup + 3;
                phase++; return;
            }
            var rm = RoundManager.Instance;
            var config = DemoMode.Config;
            if (phase == 1)
            {
                hidden = SessionState.GetString(Key + ".hidden", "").Split('|').Select(AssetDatabase.LoadAssetAtPath<BossRewardSO>).Where(r => r != null).ToList();
                Check(hidden.Count == 16, "Gizli ödüller Play'de de biliniyor (16)");
                Check(rm.Profile == config.profile && rm.MaxRounds == 25, "Oyun sahnesi demo profiliyle açıldı (25 round)");
                // Batch modunda Eri kendiliğinden kurulmaz: kontrol için kurulur, sonra kaldırılır (akışa karışmasın).
                bool created = DialogueDirector.Instance == null;
                var director = DialogueDirector.Ensure();
                var used = director.GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
                    .Where(f => f.FieldType == typeof(DialogueCatalogSO)).Select(f => f.GetValue(director)).FirstOrDefault();
                Check(used == (object)config.dialogueCatalog, "Eri demo kataloğunu kullanıyor");
                if (created) Object.Destroy(director.gameObject);
                Check(!(bool)Get(QuestTracker.Instance, "counting"), "Demo kalıcı görev ilerletmiyor");
                MetaSave.UseMemoryOnly();
                MetaSave.Data.farmer = "tuccar"; MetaSave.Data.scythe = "genis_orak";
                StartLoadoutManager.Instance.Apply();
                Check(StartLoadoutManager.Instance.Farmer.id == "tuccar" && StartLoadoutManager.Instance.Scythe.id == "genis_orak", "Tüccar + Geniş Orak seçilebiliyor");
                MetaSave.Data.farmer = "kasif"; MetaSave.Data.scythe = "dar_kesim";
                StartLoadoutManager.Instance.Apply();
                Check(StartLoadoutManager.Instance.Farmer.id == "bahcivan" && StartLoadoutManager.Instance.Scythe.id == "standart",
                    "Demo dışı kayıtlı seçim varsayılana düşüyor");
                UnlockManager.Instance.Unlock(UnlockType.TileBehavior_Tornado);
                Check(!UnlockManager.Instance.IsUnlocked(UnlockType.TileBehavior_Tornado), "Kasırga açılamıyor");
                Check(rm.CalendarError == null && rm.DurationError == null && rm.RewardPoolError == null, "Takvim, süre ve ödül doğrulaması");
                phase++; next = EditorApplication.timeSinceStartup + 1; return;
            }
            if (phase == 2)
            {
                if (round == 1) rm.StartRound(); else rm.StartNextRound();
                Check(rm.CurrentRound == round && rm.IsRoundActive, "Round " + round + " başladı");
                var director = FieldEventDirector.Instance;
                if (director != null && director.Current != null) eventsSeen++;
                typeof(HarvestScoreManager).GetField("totalScore", BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(HarvestScoreManager.Instance, HarvestScoreManager.Instance.TotalScore + 10_000_000L);
                rm.GetType().GetMethod("EndRound", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).Invoke(rm, null);
                if (round == 25) Check(!BossRewardManager.Instance.IsPending, "Final Sınamasında ödül seçimi açılmadı");
                if (BossRewardManager.Instance.IsPending)
                {
                    var offer = BossRewardManager.Instance.Offer.ToArray();
                    Check(offer.Length > 0 && !offer.Any(hidden.Contains), "R" + round + " ödül teklifi (gizli ödül yok): " + string.Join(", ", offer.Select(r => r.id)));
                    var pick = offer.FirstOrDefault(r => !BossRewardManager.Instance.NeedsPlacement(r)) ?? offer[0];
                    int placement = RunEffectSO.NoPlacement;
                    if (BossRewardManager.Instance.NeedsPlacement(pick))
                    {
                        var slots = new List<int>(); pick.effect.CollectPlacements(RunEffects.Instance, slots); placement = slots[0];
                    }
                    Check(BossRewardManager.Instance.Choose(pick, placement), "R" + round + " ödülü alındı: " + pick.id);
                }
                if (round++ < 25) { next = EditorApplication.timeSinceStartup + .1; return; }
                Check(rm.Outcome == RunOutcome.Victory && GameManager.Instance.CurrentState == GameStates.RunComplete, "R25 sonunda demo zaferi");
                Check(rm.Profile.VictoryTitle.Length > 0, "Zafer başlığı: " + rm.Profile.VictoryTitle);
                rm.StartNextRound();
                Check(rm.CurrentRound == 25 && !rm.IsRoundActive, "Zaferden sonra R26 yok");
                Check(errors == 0, "Çalışma anında hata yok");
                Finish(null);
            }
        }
        catch (Exception e) { Finish(e.ToString()); }
    }

    static void Finish(string error)
    {
        SessionState.SetBool(Key, false);
        DemoMode.ForceForTests(null);
        if (error != null) notes.Add("FAIL " + error);
        Directory.CreateDirectory("Logs");
        var all = new List<string>();
        if (File.Exists(PreNotes)) { all.AddRange(File.ReadAllLines(PreNotes)); File.Delete(PreNotes); }
        all.AddRange(notes);
        File.WriteAllLines("Logs/SteamDemoVerification.txt", all);
        EditorApplication.Exit(error == null ? 0 : 1);
    }
}
