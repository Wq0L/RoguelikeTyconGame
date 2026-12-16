using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Diyalog yöneticisi (25 Ekim 2026, plan: Docs/DiyalogPlani, Faz 1). Tutorial ve hikâye aynı yoldan geçer:
// oyunun zaten yaydığı olaylar → tetik → katalogdan uygun konuşma → kutu → kayıt (DialogueProgress).
// Kurallar (planla aynı):
// - Her adım bir olaya bağlıdır, run sayısına değil: görülmemiş konuşma ilgili olayla ilk uygun karşılaşmada çıkar.
// - Öncelik: ilk karşılaşmanın gerekli öğretimi (Guide) > hikâye > adlandırma > tepki. Aynı anda tek kutu, en çok bir bekleyen.
//   Öğretimle çakışan hikâye kaybolmaz, sonraki sakin ana ertelenir (kalıcı). Bekleyen konuşma gösterilmeden önce hâlâ geçerli mi
//   diye bakılır; geçersizse gösterilmez ve "görülmedi" kalır.
// - Konuşma gösterildiği anda "görüldü" sayılır (atlansa da). Büyük kutu round dışında, küçük kutu round içinde açılır; durum
//   değişince kendi durumuna ait olmayan kutu kapanır.
// - Saat: menü ekranlarında (timeScale 0) akar; Paused ya da pencere arka plandayken durur.
// - Mechanics Test Lab'de kendiliğinden çalışmaz: test sahnesinde ve lab oturumunda (GameScene'i lab yükler; TestSession bayrağı
//   açar). Lab'in 'I · Diyalog' sekmesi LabEnabled ile açar (Faz 6). Otomatik testlerde (batch) yalnız test açarsa (BatchEnabled) kurulur.
// - Olay tabanlı: her karede kontrol yok; kutular kapalıyken güncelleme çalışmaz.
// - Faz 2 tetikleri: round başında Sınama round'u ve "Adak dönemin son round'unda hâlâ dolmadı"; round sonu ekranında "Adak tuttu".
//   Sınama öğretimi tarla önizlemesine (Tab) bağlı değildir; Sınama bilgisi soldaki Adak panelinde hep görünür.
// - Açılış duyurusu (30 Kasım 2026): bir çiftçi / tırpan kalıcı olarak açılınca Eri küçük kutuda söyler, kutunun üstünde açılış kartı
//   belirir (UnlockToastUI); kurallar aşağıda "açılış duyurusu" bölümünde.
[DefaultExecutionOrder(1200)]
public sealed class DialogueDirector : MonoBehaviour
{
    public const string LabScene = "MechanicsTestScene";
    public static DialogueDirector Instance { get; private set; }
    // Oyuncu duraklatması (ileride pause menüsü bağlanır). Menü ekranlarının "zaman durmuş" hâli bu değildir.
    public static bool Paused;
    public static bool BatchEnabled;
    // Mechanics Test Lab: oturum GameScene'i yükleyerek çalışır; lab oturumu bu bayrağı açar (TestSession), diyalog susar.
    // LabEnabled: lab'in 'I · Diyalog' sekmesi açar (Faz 6); o zaman lab oturumunda da oyundaki gibi çalışır.
    public static bool LabSession;
    public static bool LabEnabled;

    // Konuşma saati: ölçeksiz zaman (menüde de akar), duraklatma ya da pencere arka plandayken 0. Uzun kare sıçramaları kırpılır.
    public static float ClockDelta =>
        Paused || (!Application.isFocused && !Application.isBatchMode) ? 0f : Mathf.Min(Time.unscaledDeltaTime, .1f);

    public DialogueBox BigBox { get; private set; }
    public DialogueBox SmallBox { get; private set; }
    public DialogueEntry Current => current;
    public DialogueEntry Queued => queued;
    public int DroppedStale { get; private set; }

    private DialogueCatalogSO catalog;
    private readonly Dictionary<string, DialogueEntry> byId = new();
    private readonly Dictionary<string, float> lastShown = new();
    private DialogueEntry current, queued;
    private DialogueTrigger queuedTrigger;
    private GameStates state = GameStates.MainMenu, bigState;
    private RunOutcome outcome;
    private int periodClosedRound;
    private bool setupPending;
    private GameManager boundGame;
    private RoundManager boundRounds;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() { Instance = null; Paused = false; BatchEnabled = false; LabSession = false; LabEnabled = false; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Boot()
    {
        if (Application.isBatchMode && !BatchEnabled) return;
        Ensure();
    }

    public static DialogueDirector Ensure()
    {
        if (Instance != null) return Instance;
        var go = new GameObject("Dialogue Director");
        DontDestroyOnLoad(go);
        return go.AddComponent<DialogueDirector>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        // Steam demosu: yalnız tutorial ve tepki konuşmaları (hikâye taşları ve konuşmaları demo kataloğunda yok).
        UseCatalog(DemoMode.DialogueCatalog != null ? DemoMode.DialogueCatalog : Resources.Load<DialogueCatalogSO>(DialogueCatalogSO.ResourcePath));
        BigBox = DialogueBox.Create(transform, true, 60);
        SmallBox = DialogueBox.Create(transform, false, 59);
        BigBox.Finished += OnFinished;
        SmallBox.Finished += OnFinished;
        farmerEntry = UnlockEntry("unlock.farmer", UnlockFarmerKey);
        scytheEntry = UnlockEntry("unlock.scythe", UnlockScytheKey);
        announceName = () => announcing != null ? announcing.DisplayName : "";
        QuestTracker.OptionUnlocked += AnnounceUnlock;
        EnsureToast();   // açılış kartı baştan bir kez kurulur: ilk açılış anında (round ortasında) nesne oluşmaz
        SceneManager.sceneLoaded += OnSceneLoaded;
        StartSelectionPanelUI.Opened += OnSelectionOpened;
        RoundPreviewUI.Opened += OnPreviewOpened;
        FieldEventDirector.Cued += OnFieldCue;
        Bind();
    }

    private void OnDestroy()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        StartSelectionPanelUI.Opened -= OnSelectionOpened;
        RoundPreviewUI.Opened -= OnPreviewOpened;
        FieldEventDirector.Cued -= OnFieldCue;
        QuestTracker.OptionUnlocked -= AnnounceUnlock;
        Unbind();
        GreenhouseMascot.Talking = false;
        Instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => Bind();

    // GameManager sahneler arası yaşar; RoundManager yalnız oyun sahnesinde: her sahne yüklenince yeniden bağlanılır.
    private void Bind()
    {
        if (boundGame != GameManager.Instance)
        {
            if (boundGame != null) boundGame.OnGameStateChanged -= OnState;
            boundGame = GameManager.Instance;
            if (boundGame != null) { boundGame.OnGameStateChanged += OnState; state = boundGame.CurrentState; }
        }
        if (boundRounds != RoundManager.Instance)
        {
            if (boundRounds != null) boundRounds.OnRunStarted -= OnRunStarted;
            boundRounds = RoundManager.Instance;
            if (boundRounds != null) boundRounds.OnRunStarted += OnRunStarted;
        }
    }

    private void Unbind()
    {
        if (boundGame != null) boundGame.OnGameStateChanged -= OnState;
        if (boundRounds != null) boundRounds.OnRunStarted -= OnRunStarted;
        boundGame = null;
        boundRounds = null;
    }

    public static bool Suspended => !LabEnabled && (LabSession || SceneManager.GetActiveScene().name == LabScene);

    // ---- olaylar → tetikler ----
    // Hazırlık ekranı tetiği yalnız oyun sahnesinde, run kurulunca: menü "Başla"da durumu RunSetup'a menü sahnesindeyken çevirir,
    // oyun sahnesinde aynı durum yeniden yayınlanmaz (GameManager aynı duruma geçişi yok sayar). Bu yüzden run başı bekletilir:
    // durum zaten RunSetup ise hemen, değilse RunSetup'a geçişte tetiklenir.
    private void OnRunStarted()
    {
        periodClosedRound = 0;
        ClearAnnouncements();
        if (Suspended) return;
        DialogueProgress.RunStarted();
        setupPending = true;
        if (state == GameStates.RunSetup) RaiseSetup();
    }

    // Run kuruldu (hazırlık ekranı). Oyunun ilk run'ında durum menü sahnesinde RunSetup'a geçtiği için oyun sahnesinde durum
    // haberi gelmez: hikâye taşı (zaferden sonraki ilk run başı) burada da yoklanır.
    private void RaiseSetup()
    {
        setupPending = false;
        Raise(DialogueTrigger.RunSetupOpened);
        CheckStoryBeats();
        TryStory();
    }
    private void OnSelectionOpened() => Raise(DialogueTrigger.SelectionOpened);
    private void OnPreviewOpened() => Raise(DialogueTrigger.FieldPreview);
    private void OnFieldCue(FieldEventCue cue) { if (cue.Kind == FieldEventCueKind.Prepared) Raise(DialogueTrigger.FieldEventPrepared); }

    private void OnState(GameStates next)
    {
        GameStates previous = state;
        state = next;
        // Kendi durumuna ait olmayan kutu kapanır (görüldü sayılır). Açılış duyurusu daha okunmadan kesildiyse sonraki round'da yinelenir.
        if (SmallBox.IsOpen && next != GameStates.Round)
        {
            if (announcing != null && (SmallBox.Typing || SmallBox.IdleSeconds < UnlockMinRead)) announceInterrupted = true;
            SmallBox.Close();
        }
        if (BigBox.IsOpen && next != bigState) BigBox.Close();
        if (Suspended) return;
        switch (next)
        {
            case GameStates.RunSetup: if (setupPending) RaiseSetup(); break;
            case GameStates.Placing: Raise(DialogueTrigger.PlacingEntered); break;
            case GameStates.Round: if (previous != GameStates.Round) RoundBegan(); break;
            case GameStates.RoundEnd: PeriodEnded(); break;
            case GameStates.CardSelection: Raise(DialogueTrigger.LevelUp); break;
            case GameStates.MainMenu: ClearAnnouncements(); break;
            case GameStates.RunComplete:
                ClearAnnouncements();   // run sonu ekranı bu run'ın açılışlarını kartla gösterir
                outcome = RoundManager.Instance != null ? RoundManager.Instance.Outcome : RunOutcome.None;
                DialogueProgress.RunFinished();
                Raise(DialogueTrigger.RunEnded);
                break;
        }
        if (Calm(next))
        {
            CheckStoryBeats();
            TryStory();
            TryDeferredStory();
        }
    }

    // ---- hikâye taşları (Faz 3, kesin plan v3) ----
    // Taşlar sakin anlarda (hazırlık, round sonu, run sonu) oyunun durumundan okunur: ayrı olay dinleyicisi yok, karede iş yok.
    private void CheckStoryBeats()
    {
        RoundManager rounds = RoundManager.Instance;
        if (rounds == null) return;
        if (state == GameStates.RoundEnd && !rounds.RunFailed)
        {
            // Sınama round'u bitti ve run sürüyor: Sınama geçildi (ödül paneli RoundChoice'ta, bu ana ondan sonra gelinir).
            if (rounds.IsBossRound(rounds.CurrentRound)) DialogueProgress.AddMilestone(DialogueProgress.TrialPassed);
            // Round taşı: sıradaki round'un hazırlık ekranı (R10 taşı = R10'dan önceki ekran).
            int next = rounds.CurrentRound + 1;
            if (rounds.CurrentRound < rounds.MaxRounds)
                foreach ((string id, int round) in DialogueProgress.RoundBeats)
                    if (next >= round) DialogueProgress.AddMilestone(id);
        }
        BossRewardManager rewards = BossRewardManager.Instance;
        if (rewards != null && rewards.Taken.Count > 0) DialogueProgress.AddMilestone(DialogueProgress.FirstReward);
        // Tam oyunun zaferi (demo zaferi saymaz).
        if (state == GameStates.RunComplete && outcome == RunOutcome.Victory && !DemoSceneSettings.IsDemo && !DemoMode.IsActive)
            DialogueProgress.AddMilestone(DialogueProgress.Victory);
        // Zaferden sonraki ilk run başı.
        if (state == GameStates.RunSetup && DialogueProgress.Seen(DialogueProgress.Victory))
            DialogueProgress.AddMilestone(DialogueProgress.AfterVictory);
    }

    // Bir sakin anda en çok bir hikâye konuşması: aynı ana iki taş düşerse ikincisi sonraki hazırlık ekranına kayar (dükkândan
    // dönüş aynı an sayılır). Anahtar: run sayısı + round + ekran.
    private int storyVisitShown = -1;
    private int StoryVisit()
    {
        int round = RoundManager.Instance != null ? RoundManager.Instance.CurrentRound : 0;
        int screen = state == GameStates.RunSetup ? 0 : state == GameStates.RoundEnd ? 1 : 2;
        return DialogueProgress.RunsStarted * 1000 + round * 3 + screen;
    }

    // Sıradaki hikâye konuşması (DialogueProgress.NextStory): kutular boşken, sakin anda. Run sonu ekranında yalnız zaferde;
    // zafer sonrası konuşması yalnız run başında. R25 konuşması açılırken Eri griye döner (aşama 2).
    private void TryStory()
    {
        if (catalog == null || Suspended || !Calm(state) || BigBox.IsOpen || SmallBox.IsOpen || queued != null) return;
        // Yalnız oyun sahnesinde: menüde "Başla"ya basınca durum oyun sahnesi yüklenmeden RunSetup'a geçer, o anda kutu açılmaz.
        if (RoundManager.Instance == null) return;
        int visit = StoryVisit();
        if (visit == storyVisitShown) return;
        string id = DialogueProgress.NextStory();
        if (id == null || !byId.TryGetValue(id, out DialogueEntry e) || e.lines == null || e.lines.Length == 0) return;
        if (state == GameStates.RunComplete && outcome != RunOutcome.Victory) return;
        if (id == DialogueProgress.AfterVictory && state != GameStates.RunSetup) return;
        storyVisitShown = visit;
        if (id == DialogueProgress.TrialPassed) DialogueProgress.AdvanceStage(1);
        if (id == DialogueProgress.SadBeat) DialogueProgress.AdvanceStage(DialogueProgress.Sad);
        Show(e);
    }

    // Round başı: genel round satırı, sonra Sınama round'u ve geride kalan Adak (aynı anda uygunsa biri bekler, sırayla çıkar).
    private void RoundBegan()
    {
        Raise(DialogueTrigger.RoundStarted);
        RoundManager rounds = RoundManager.Instance;
        if (rounds == null || !rounds.QuotaEnabled) return;
        if (rounds.IsBossRound(rounds.CurrentRound)) Raise(DialogueTrigger.BossRound);
        if (QuotaBehind(rounds)) Raise(DialogueTrigger.PeriodLastRound);
        TryAnnounce();   // round dışında açılan seçenekler (kutu doluysa o bitince)
    }

    // Dönemin son round'u başlarken Adak'ın dolmamış olması (tek round'luk dönemde de geçerlidir).
    public static bool QuotaBehind(RoundManager rounds) =>
        rounds.IsQuotaSegmentEnd(rounds.CurrentRound) && rounds.QuotaProgress < rounds.QuotaTarget;

    // Round sonu ekranı: bu round bir dönemi kapattıysa ve run sürüyorsa (Adak tuttu). Dükkândan dönüşte aynı round için tekrar etmez.
    private void PeriodEnded()
    {
        RoundManager rounds = RoundManager.Instance;
        if (!PeriodJustClosed(rounds) || periodClosedRound == rounds.CurrentRound) return;
        periodClosedRound = rounds.CurrentRound;
        Raise(DialogueTrigger.PeriodClosed);
    }

    public static bool PeriodJustClosed(RoundManager rounds) =>
        rounds != null && rounds.QuotaEnabled && rounds.LastQuotaRound > 0 && rounds.LastQuotaRound == rounds.CurrentRound && !rounds.RunFailed;

    private static bool Calm(GameStates s) => s == GameStates.RunSetup || s == GameStates.RoundEnd || s == GameStates.RunComplete;

    // ---- seçim ----
    public void Raise(DialogueTrigger trigger)
    {
        if (catalog == null || Suspended) return;
        DialogueEntry best = null;
        foreach (DialogueEntry e in catalog.entries)
            if (e != null && e.trigger == trigger && Eligible(e) && (best == null || Rank(e) > Rank(best))) best = e;
        if (best == null) return;
        // Aynı anda uygun olup seçilmeyen hikâye konuşmaları kaybolmaz: sonraki sakin ana ertelenir.
        foreach (DialogueEntry e in catalog.entries)
            if (e != null && e != best && e.category == DialogueCategory.Story && e.trigger == trigger && Eligible(e)) DialogueProgress.DeferStory(e.id);
        Offer(best, trigger);
    }

    private static int Rank(DialogueEntry e) => (int)e.category * 1000 + e.priority;

    private bool Eligible(DialogueEntry e)
    {
        if (e.lines == null || e.lines.Length == 0 || string.IsNullOrEmpty(e.id)) return false;
        int stage = DialogueProgress.Stage;
        if (stage < e.minStage || stage > e.maxStage) return false;
        if (e.frequency == DialogueFrequency.Once && DialogueProgress.Seen(e.id)) return false;
        if (e.frequency == DialogueFrequency.Repeat && lastShown.TryGetValue(e.id, out float at) && Time.unscaledTime - at < e.cooldownSeconds) return false;
        if (!string.IsNullOrEmpty(e.requiresSeen) && !DialogueProgress.Seen(e.requiresSeen)) return false;
        if (e.trigger == DialogueTrigger.RunEnded && e.outcome != RunOutcome.None && e.outcome != outcome) return false;
        if (!SizeFits(e)) return false;
        return e != current && e != queued;
    }

    private bool SizeFits(DialogueEntry e) => e.size switch
    {
        DialogueSize.Small => state == GameStates.Round,
        DialogueSize.Big => state != GameStates.Round,
        _ => true,
    };

    private void Offer(DialogueEntry e, DialogueTrigger trigger)
    {
        if (e.size == DialogueSize.Planet)
        {
            GreenhouseMascot.React(GameText.Get(e.lines[0].textKey));
            MarkShown(e);
            return;
        }
        if (!BigBox.IsOpen && !SmallBox.IsOpen) { Show(e); return; }
        // Açılış duyurusu öğretime / hikâyeye / adlandırmaya yol verir (30 Kasım 2026, kullanıcı: "diyalog varken problem çıkmamalı"):
        // o konuşmanın anı kaçmasın diye duyuru kapanır, konuşma hemen açılır; duyuru okunmadıysa sıranın başına döner ve konuşma
        // bitince yeniden gelir. Round içi tepkiler (Reaction) duyuruyu kesmez, arkasında bekler.
        if (announcing != null && SmallBox.IsOpen && queued == null && e.size == DialogueSize.Small && e.category != DialogueCategory.Reaction)
        {
            if (SmallBox.Typing || SmallBox.IdleSeconds < UnlockMinRead) announceInterrupted = true;
            queued = e;
            queuedTrigger = trigger;
            SmallBox.Close();   // OnFinished: duyuru sıraya döner, bekleyen konuşma açılır
            return;
        }
        if (queued == null || Rank(e) > Rank(queued))
        {
            if (queued != null && queued.category == DialogueCategory.Story) DialogueProgress.DeferStory(queued.id);
            queued = e;
            queuedTrigger = trigger;
        }
        else if (e.category == DialogueCategory.Story) DialogueProgress.DeferStory(e.id);
    }

    private void Show(DialogueEntry e)
    {
        current = e;
        MarkShown(e);
        DialogueBox box = e.size == DialogueSize.Small ? SmallBox : BigBox;
        if (box.Big) bigState = state;
        GreenhouseMascot.Talking = true;
        box.Show(e);
    }

    private void MarkShown(DialogueEntry e)
    {
        if (e.frequency == DialogueFrequency.Once) DialogueProgress.MarkSeen(e.id);
        lastShown[e.id] = Time.unscaledTime;
    }

    private void OnFinished()
    {
        if (announcing != null) FinishAnnouncement();
        current = null;
        GreenhouseMascot.Talking = false;
#if UNITY_EDITOR
        if (editorClosing) return;   // lab kapatıyor: sıradaki konuşma kendiliğinden açılmaz
#endif
        if (queued != null)
        {
            DialogueEntry next = queued;
            DialogueTrigger trigger = queuedTrigger;
            queued = null;
            if (StillValid(next, trigger)) { Show(next); return; }
            DroppedStale++;   // gösterilmedi: "görülmedi" kalır, bir sonraki karşılaşmada yeniden aday
            if (next.category == DialogueCategory.Story) DialogueProgress.DeferStory(next.id);
        }
        if (Suspended) return;
        if (state == GameStates.Round)
        {
            TryAnnounce();
            if (announcing == null) Raise(DialogueTrigger.RoundIdle);
        }
        else if (Calm(state)) { TryStory(); TryDeferredStory(); }
    }

    // ---- açılış duyurusu (30 Kasım 2026) ----
    // Kullanıcı: "Oyun içinde görev açılınca Eri söyler: artık bunu yeni denemelerinde kullanabilirsin. Kartlar sıra sıra gelir; run
    // sonunda da gösteririz." Kurallar:
    // - Kaynak: QuestTracker.OptionUnlocked (seçenek kayda yazıldıktan sonra, seçenek başına bir kez).
    // - Round içindeysek ve kutular boşsa hemen: küçük kutuda Eri'nin satırı (unlock.farmer.0 / unlock.scythe.0, {0} = seçeneğin adı)
    //   ve kutunun üstünde açılış kartı. Kart konuşma bitince çıkar; sıradaki açılış ondan sonra kendi satırı ve kartıyla gelir.
    // - Kutu doluysa (öğretim, hikâye, tepki) o bitince; bekleyen öğretim satırı duyurudan önce gelir, round içi tepkiler sonra.
    // - Duyuru sürerken öğretim / hikâye / adlandırma gelirse duyuru ona yol verir (Offer): konuşma hemen açılır, okunmamış duyuru
    //   konuşmadan sonra yinelenir. Tepkiler duyuruyu kesmez.
    // - Büyük kutu (round dışı konuşmalar) ile çakışmaz: duyuru yalnız round içinde; kart round dışına çıkınca kapanır.
    // - Round dışında açılan (yerleştirme, kart seçimi, dükkân, round sonu) bir sonraki round başında söylenir. Bir ekran duyuruyu
    //   okunmadan keserse (kart seçimi açıldı) duyuru sıranın başına döner. Run bitince ve ana menüde sıra boşalır: run sonu ekranı bu
    //   run'ın açılışlarını kartla gösterir. Yeni run başında da boşalır.
    // - Diyalog kataloğuna ve "görüldü" kaydına bağlı değildir (her açılış bir kez olur). Lab oturumunda ve testlerde diyalog susarsa
    //   duyuru da susar.
    public const string UnlockFarmerKey = "unlock.farmer.0", UnlockScytheKey = "unlock.scythe.0";
    // Bu kadar saniye okunmadan kesilen duyuru yinelenir.
    public const float UnlockMinRead = 1.5f;
    private readonly List<StartOptionSO> unlockQueue = new();
    private StartOptionSO announcing;
    private bool announceInterrupted;
    private DialogueEntry farmerEntry, scytheEntry;
    private Func<string> announceName;
    private UnlockToastUI toast;

    public StartOptionSO Announcing => announcing;
    public IReadOnlyList<StartOptionSO> UnlockQueue => unlockQueue;
    public UnlockToastUI Toast => toast;

    private static DialogueEntry UnlockEntry(string id, string key) => new DialogueEntry
    {
        id = id, category = DialogueCategory.Reaction, trigger = DialogueTrigger.None, size = DialogueSize.Small,
        frequency = DialogueFrequency.Repeat, lines = new[] { new DialogueLine { textKey = key } },
    };

    public void AnnounceUnlock(StartOptionSO option)
    {
        if (option == null || Suspended || option == announcing || unlockQueue.Contains(option)) return;
        unlockQueue.Add(option);
        TryAnnounce();
    }

    private void TryAnnounce()
    {
        if (announcing != null || unlockQueue.Count == 0 || Suspended || state != GameStates.Round || SmallBox.IsOpen || BigBox.IsOpen) return;
        RoundManager rounds = RoundManager.Instance;
        if (rounds == null || !rounds.IsRoundActive) return;
        announcing = unlockQueue[0];
        unlockQueue.RemoveAt(0);
        announceInterrupted = false;
        current = announcing is ScytheSO ? scytheEntry : farmerEntry;
        GreenhouseMascot.Talking = true;
        SmallBox.Show(current, announceName);
        UnlockToastUI card = EnsureToast();
        if (card != null) card.Show(announcing);
    }

    private void FinishAnnouncement()
    {
        if (toast != null) toast.Hide();
        if (announceInterrupted) unlockQueue.Insert(0, announcing);
        announcing = null;
        announceInterrupted = false;
    }

    private void ClearAnnouncements()
    {
        unlockQueue.Clear();
        announceInterrupted = false;
        if (announcing == null && toast != null && (toast.IsShowing || toast.Exiting)) toast.HideNow();
    }

    // Kart prefab'ı (Tools > Comic UI > Açılış Kartı ile kurulur). Yoksa Eri yine söyler, kart çıkmaz. Awake'te bir kez kurulur.
    private UnlockToastUI EnsureToast()
    {
        if (toast != null) return toast;
        var prefab = Resources.Load<UnlockToastUI>(UnlockToastUI.ResourcePath);
        if (prefab == null) return null;
        toast = Instantiate(prefab, transform, false);
        toast.name = prefab.name;
        toast.HideNow();
        return toast;
    }

    // Bekleyen konuşma hâlâ yerinde mi: tetiğin anı geçtiyse gösterilmez ("şimdi şu köke vur" olay bitince denmez).
    private bool StillValid(DialogueEntry e, DialogueTrigger trigger)
    {
        if (!SizeFits(e) || (e.frequency == DialogueFrequency.Once && DialogueProgress.Seen(e.id))) return false;
        switch (trigger)
        {
            case DialogueTrigger.RoundStarted:
            case DialogueTrigger.RoundIdle:
            case DialogueTrigger.BossRound:
                return state == GameStates.Round && RoundManager.Instance != null && RoundManager.Instance.IsRoundActive;
            case DialogueTrigger.PeriodLastRound:
                return state == GameStates.Round && RoundManager.Instance != null && RoundManager.Instance.IsRoundActive && QuotaBehind(RoundManager.Instance);
            case DialogueTrigger.PeriodClosed: return state == GameStates.RoundEnd && PeriodJustClosed(RoundManager.Instance);
            case DialogueTrigger.FieldEventPrepared:
            {
                FieldEvent fieldEvent = FieldEventDirector.Instance != null ? FieldEventDirector.Instance.Current : null;
                return fieldEvent != null && (fieldEvent.Phase == FieldEventPhase.Preparing || fieldEvent.Phase == FieldEventPhase.Emerging || fieldEvent.Phase == FieldEventPhase.Active);
            }
            case DialogueTrigger.FieldPreview: return RoundPreviewUI.IsOpen;
            case DialogueTrigger.LevelUp: return state == GameStates.CardSelection;
            case DialogueTrigger.PlacingEntered: return state == GameStates.Placing;
            case DialogueTrigger.RunSetupOpened: return state == GameStates.RunSetup;
            case DialogueTrigger.SelectionOpened: return state == GameStates.MainMenu;
            case DialogueTrigger.RunEnded: return state == GameStates.RunComplete;
            default: return true;
        }
    }

    // Ertelenmiş hikâye: sakin anda (round dışı ekran), kutular boşken, sırayla en çok bir konuşma.
    private void TryDeferredStory()
    {
        if (BigBox.IsOpen || SmallBox.IsOpen || queued != null) return;
        IReadOnlyList<string> pending = DialogueProgress.PendingStory;
        for (int i = 0; i < pending.Count; i++)
        {
            if (!byId.TryGetValue(pending[i], out DialogueEntry e) || e.size != DialogueSize.Big) continue;
            int stage = DialogueProgress.Stage;
            if (stage < e.minStage || stage > e.maxStage || DialogueProgress.Seen(e.id)) continue;
            Show(e);
            return;
        }
    }

    // Katalog değiştirme (ilk kurulum, testler ve ileride Mechanics Test Lab araçları).
    public void UseCatalog(DialogueCatalogSO source)
    {
        catalog = source;
        byId.Clear();
        current = queued = null;
        if (catalog == null) return;
        foreach (DialogueEntry e in catalog.entries)
            if (e != null && !string.IsNullOrEmpty(e.id) && !byId.ContainsKey(e.id)) byId.Add(e.id, e);
    }

    // Test / araç: durum bilgisi ve durum değişimini olay yoluyla taklit etme.
    public GameStates State => state;
    public void ForceStoryCheck() { CheckStoryBeats(); TryStory(); }
    // Test aracı (Tools > Diyalog): "bu sakin anda hikâye gösterildi" işaretini sıfırlar.
    public void ResetStoryMoment() => storyVisitShown = -1;
    public void ForceState(GameStates s) => OnState(s);
    public void ForceRunStarted() => OnRunStarted();

#if UNITY_EDITOR
    // ---- Mechanics Test Lab (Faz 6, 5 Kasım 2026): yalnız editörde ----
    public IReadOnlyList<DialogueEntry> EditorEntries => catalog != null ? catalog.entries : System.Array.Empty<DialogueEntry>();
    public bool EditorTryGet(string id, out DialogueEntry e) => byId.TryGetValue(id ?? "", out e);
    private bool editorClosing;

    // Konuşmayı koşullara bakmadan kendi kutusunda (Big / Small / Planet) gösterir. markSeen false: "görüldü" yazılmaz.
    // Açık kutular ve bekleyen konuşma kapanır; kapanış zincir başlatmaz (sıradaki konuşma kendiliğinden açılmaz).
    public void EditorPlay(DialogueEntry e, bool markSeen)
    {
        if (e == null || e.lines == null || e.lines.Length == 0) return;
        EditorCloseAll();
        if (markSeen) MarkShown(e);
        if (e.size == DialogueSize.Planet)
        {
            GreenhouseMascot.React(GameText.Get(e.lines[0].textKey));
            return;
        }
        current = e;
        DialogueBox box = e.size == DialogueSize.Small ? SmallBox : BigBox;
        if (box.Big) bigState = state;
        GreenhouseMascot.Talking = true;
        box.Show(e);
    }

    public void EditorCloseAll()
    {
        queued = null;
        editorClosing = true;
        try { BigBox.Close(); SmallBox.Close(); }
        finally { editorClosing = false; }
        current = null;
        GreenhouseMascot.Talking = false;
    }

#endif
}
