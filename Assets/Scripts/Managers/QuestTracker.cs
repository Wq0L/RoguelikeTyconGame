using System.Collections.Generic;
using UnityEngine;

// Kalıcı görevlerin sayacı. RoundManager kurar.
// Kaynak olaylar (hepsi oynanış olayı; ölçüm için olanlar değil):
//  - PlantHealth.Harvested: Die içinde bitki başına bir kez (ölü bitki yeniden ölemez); doğrudan ve davranış öldürmelerini kapsar, çifte
//    ödül ayrı hasat değildir. Öldüren vuruşun türü PlantHealth.KilledBy'dan (doğrudan / elektrik …).
//  - ProgressionManager.OnLevelUp (seviye başına bir), PlacementManager.PlanterPlaced, PlayerController.DirectAttackFinished,
//    RoundManager.OnRoundChanged, run sonu (GameStates.RunComplete + RunOutcome.Victory).
// Görev türleri (QuestSO, 30 Kasım 2026):
//  - En iyi deneme: değer bu run'da ölçülür (yeni run'da sıfırlanır); kayıtta en iyi run tutulur, yalnız artınca yazılır.
//  - Birikimli: değer run'lar boyunca toplanır. Sık olaylar (her hasat, her vuruş) bellekte toplanır ve tur sonunda, ana menüde,
//    yeni run başında ve uygulama kapanırken kayda yazılır (kayıt dosyası her hasatta yazılmaz). Hedef aşılınca hemen tamamlanır.
// - Sayılan görevler run başında seçilir: tamamlanmamış ve açtığı seçeneklerden en az biri oynanabilir (HENÜZ YOK olanın görevi o
//   seçenek oyuna girene kadar sayılmaz: oynanamayan bir şey "açıldı" denmesin).
// - Olaya yalnız etkin tracker (Instance) tepki verir: sahne değişirken iki kopya aynı olayı iki kez sayamaz. Demo görev ilerletmez.
// - Tamamlanınca MetaSave'e hemen yazılır (kalıcı; kaybetmek ya da menüye dönmek geri almaz). Tamamlanmış görev yeniden sayılmaz.
// Olay başına iş: en çok ~11 görevlik bir listede döngü; bellek ayırmaz.
[DisallowMultipleComponent]
public sealed class QuestTracker : MonoBehaviour
{
    public static QuestTracker Instance { get; private set; }

    // Bir seçenek bu an kalıcı olarak açıldı (30 Kasım 2026, kullanıcı: "görev açılınca Eri söyler"). Kayda yazıldıktan sonra, açılan
    // seçenek başına bir kez. Dinleyen: DialogueDirector (oyun içi duyuru). Oynanış buna bağlı değildir.
    public static event System.Action<StartOptionSO> OptionUnlocked;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetEvents() => OptionUnlocked = null;

    // En iyi deneme: bu run'ın değeri. Birikimli: bu oturumda kayda henüz yazılmamış artış.
    private readonly Dictionary<QuestSO, int> counts = new();
    private readonly List<QuestSO> active = new();
    private readonly List<StartOptionSO> unlockedThisRun = new();
    private RoundManager rounds;
    private GameManager game;
    private ProgressionManager progression;
    private bool counting;

    public IReadOnlyList<StartOptionSO> UnlockedThisRun => unlockedThisRun;

    // En iyi deneme: bu run'ın değeri. Birikimli: kayıttaki toplam + henüz yazılmamış artış.
    public int Progress(QuestSO quest)
    {
        if (quest == null) return 0;
        counts.TryGetValue(quest, out int n);
        return quest.Cumulative ? MetaSave.BestProgress(quest) + n : n;
    }

    private void Awake()
    {
        Instance = this;
        rounds = GetComponent<RoundManager>();
    }

    private void OnEnable()
    {
        PlantHealth.Harvested += HandleHarvest;
        PlacementManager.PlanterPlaced += HandlePlanterPlaced;
        PlayerController.DirectAttackFinished += HandleAttack;
        if (rounds != null)
        {
            rounds.OnRunStarted += ResetRun;
            rounds.OnRoundEnded += FlushSave;
            rounds.OnRoundChanged += HandleRound;
        }
    }

    private void OnDisable()
    {
        PlantHealth.Harvested -= HandleHarvest;
        PlacementManager.PlanterPlaced -= HandlePlanterPlaced;
        PlayerController.DirectAttackFinished -= HandleAttack;
        if (rounds != null)
        {
            rounds.OnRunStarted -= ResetRun;
            rounds.OnRoundEnded -= FlushSave;
            rounds.OnRoundChanged -= HandleRound;
        }
        FlushSave();
        if (game != null) game.OnGameStateChanged -= HandleStateChanged;
        if (progression != null) progression.OnLevelUp -= HandleLevelUp;
        game = null;
        progression = null;
        counting = false;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void LateUpdate()
    {
        MetaSave.RetryPending();
        if (game == null && GameManager.Instance != null)
        {
            game = GameManager.Instance;
            game.OnGameStateChanged += HandleStateChanged;
        }
        if (progression == null && ProgressionManager.Instance != null)
        {
            progression = ProgressionManager.Instance;
            progression.OnLevelUp += HandleLevelUp;
        }
    }

    private void HandleStateChanged(GameStates state)
    {
        if (state == GameStates.RunComplete && rounds != null && rounds.Outcome == RunOutcome.Victory) Add(QuestCounter.RunsWon, 1);
        if (state == GameStates.RunComplete || state == GameStates.MainMenu) FlushSave();
        if (state == GameStates.MainMenu) counting = false;
    }

    // Birikimli artışlar kayda yazılır (toplam yalnız artar), sonra dosya bekleyen değişiklikle birlikte yazılır.
    private void FlushSave()
    {
        for (int i = 0; i < active.Count; i++)
        {
            QuestSO quest = active[i];
            if (!quest.Cumulative || !counts.TryGetValue(quest, out int pending) || pending <= 0) continue;
            MetaSave.ReportProgress(quest, MetaSave.BestProgress(quest) + pending);
            counts[quest] = 0;
        }
        MetaSave.FlushPending();
    }

    private void OnApplicationQuit() => FlushSave();
    private void OnApplicationPause(bool paused) { if (paused) FlushSave(); }

    private void ResetRun()
    {
        FlushSave();
        counts.Clear();
        unlockedThisRun.Clear();
        active.Clear();
        counting = !DemoSceneSettings.IsDemo && !DemoMode.IsActive;   // demolar kalıcı içerik açmaz
        StartCatalogSO catalog = StartCatalogSO.Active;
        if (catalog == null) return;
        foreach (QuestSO quest in catalog.quests)
        {
            if (quest == null || active.Contains(quest) || MetaSave.IsQuestDone(quest)) continue;
            bool playable = false;
            foreach (StartOptionSO option in catalog.UnlockedBy(quest)) { playable = option != null && !option.comingSoon; if (playable) break; }
            if (playable) active.Add(quest);
        }
    }

    // ---------------------------------------------------------------- olaylar
    private void HandleHarvest(PlantHealth plant)
    {
        if (!Live || plant == null || plant.Data == null) return;
        Add(QuestCounter.TotalHarvests, 1);
        if (plant.KilledBy == DamageType.Direct) Add(QuestCounter.TotalDirectHarvests, 1);
        else if (plant.KilledBy == DamageType.Electric) Add(QuestCounter.TotalElectricHarvests, 1);
        if (plant.Data.rarity == PlantRarity.Legendary)
        {
            Add(QuestCounter.TotalLegendaryHarvests, 1);
            Add(QuestCounter.LegendaryHarvestInRun, 1);
        }
    }

    private void HandleLevelUp(int level) { if (Live) Add(QuestCounter.TotalLevelsGained, 1); }

    private void HandlePlanterPlaced(PlanterSO planter)
    {
        if (Live && planter != null && planter.sizeX * planter.sizeZ <= 2) Add(QuestCounter.TotalSmallPlantersPlaced, 1);
    }

    private void HandleAttack(int directHarvests)
    {
        if (!Live) return;
        Add(QuestCounter.TotalAttacks, 1);
        Peak(QuestCounter.HarvestsInOneAttack, directHarvests);
    }

    private void HandleRound(int round) { if (Live) Peak(QuestCounter.RoundReachedInRun, round); }

    private bool Live => Instance == this && counting;

    // ---------------------------------------------------------------- sayım
    // Toplanan sayaçlar: birikimli (kayıttaki toplam + bekleyen) ya da run'da toplanan en iyi deneme.
    private void Add(QuestCounter counter, int amount)
    {
        if (amount <= 0) return;
        for (int i = active.Count - 1; i >= 0; i--)
        {
            QuestSO quest = active[i];
            if (quest.counter != counter) continue;
            counts.TryGetValue(quest, out int value);
            value += amount;
            counts[quest] = value;
            int total = quest.Cumulative ? MetaSave.BestProgress(quest) + value : value;
            if (total >= quest.target) Complete(i);
            else if (!quest.Cumulative) MetaSave.ReportProgress(quest, value);
        }
    }

    // Run'ın en yükseği (ulaşılan tur, tek vuruşta hasat): yalnız artınca yazılır.
    private void Peak(QuestCounter counter, int value)
    {
        for (int i = active.Count - 1; i >= 0; i--)
        {
            QuestSO quest = active[i];
            if (quest.counter != counter) continue;
            counts.TryGetValue(quest, out int best);
            if (value <= best) continue;
            counts[quest] = value;
            if (value >= quest.target) Complete(i);
            else MetaSave.ReportProgress(quest, value);
        }
    }

    private void Complete(int index)
    {
        QuestSO quest = active[index];
        active.RemoveAt(index);
        // Birikimli: bekleyen artış kayda geçer (tamamlanınca toplam en az hedeftir); en iyi deneme: bu run'ın değeri kalır (Progress).
        if (quest.Cumulative) counts.Remove(quest);
        StartCatalogSO catalog = StartCatalogSO.Active;
        if (catalog == null || MetaSave.IsQuestDone(quest)) return;
        // Önce bu run'ın listesine, sonra kayda: kayıt "değişti" olayında run sonu ekranı (açıksa) listeyi okur (zaferle biten görev).
        int first = unlockedThisRun.Count;
        foreach (StartOptionSO option in catalog.UnlockedBy(quest))
            if (option != null && !option.comingSoon && !unlockedThisRun.Contains(option)) unlockedThisRun.Add(option);
        MetaSave.CompleteQuest(quest, catalog.UnlockedBy(quest));
        for (int i = first; i < unlockedThisRun.Count; i++) OptionUnlocked?.Invoke(unlockedThisRun[i]);
    }
}
