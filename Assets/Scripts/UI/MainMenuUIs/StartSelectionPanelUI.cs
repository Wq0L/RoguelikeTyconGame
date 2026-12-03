using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Yeni deneme başlangıç ekranı (ana menü → Oyna): çiftçi ve tırpan seçilir, avantaj ve bedeller kartta ve SEÇİMİN panelinde görünür,
// deneme başlatılır. Yalnız gösterir ve seçimi kaydeder: kilit kuralı MetaSave'de, etkiler StartLoadoutManager'da.
//
// 29 Kasım 2026, editörde düzenleme kuralı (AGENTS.md): görünüşün tamamı prefab'da — Assets/Resources/UI/StartSelection/
// (StartSelectionPanel, StartFarmerCard, StartScytheCard). Kurulum ve önizleme: Tools > Comic UI > Seçim Ekranı (StartSelectionInstaller);
// MenuScene'de panelin örneği kayıtlı, kartlar katalogdan önizlenmiş hâlde. Bu sınıf görünüşü kurmaz: kartları katalogla eşler
// (prefab'dan çoğaltır, fazlasını kapatır), Inspector'daki ızgara ölçüleriyle dizer, veriyi yazar, seçimi ve hareketi yönetir.
// Önizleme ile oyun aynı yolu kullanır (SyncCards + Refresh); önizleme kayıt dosyasını okumaz, ilerlemeye dokunmaz.
public sealed class StartSelectionPanelUI : MonoBehaviour
{
    public const string ResourcePath = "UI/StartSelection/StartSelectionPanel";

    [Serializable]
    public sealed class GridSpec
    {
        [Min(1)] public int columns = 4;
        public Vector2 cell = new(290f, 206f);
        public Vector2 spacing = new(14f, 14f);
    }

    [Serializable]
    public sealed class EffectRow
    {
        public GameObject root;
        public TextMeshProUGUI head, detail;
    }

    // Renk görevleri (Docs/UI-Dili §2): krem = içerik, yeşil = seçili, gri = kilitli; etki satırı yeşil kazanç / kırmızı bedel.
    [Serializable]
    public sealed class CardColors
    {
        public Color openPaper = Color.white, selectedPaper = new(.86f, 1f, .82f), lockedPaper = new(.8f, .78f, .8f), comingSoonPaper = new(.93f, .9f, .86f);
        public Color openHeader = Color.white, selectedHeader = new Color32(150, 214, 120, 255);
        public Color openFooter = new Color32(110, 96, 110, 255), selectedFooter = new Color32(46, 125, 50, 255);
        public Color gain = new Color32(46, 125, 50, 255), cost = new Color32(180, 35, 24, 255), neutral = new Color32(110, 96, 110, 255);
        [Tooltip("Seçili kartın boyu (1 = normal).")] public float selectedScale = 1.04f;
        [Tooltip("Seçim anındaki zıplamanın tepe payı ve süresi (sn, ölçeksiz).")] public float punchPeak = .07f, punchSeconds = .24f;
    }

    [Header("Kartlar (görünüş prefab'larda)")]
    [SerializeField] private StartOptionCardView farmerCardPrefab;
    [SerializeField] private StartOptionCardView scytheCardPrefab;
    [SerializeField] private RectTransform farmerGrid;
    [SerializeField] private RectTransform scytheGrid;
    [SerializeField] private GridSpec farmerLayout = new();
    [SerializeField] private GridSpec scytheLayout = new() { columns = 2, cell = new Vector2(583f, 120f), spacing = new Vector2(14f, 14f) };
    [SerializeField] private List<StartOptionCardView> farmerCards = new();
    [SerializeField] private List<StartOptionCardView> scytheCards = new();

    [Header("SEÇİMİN paneli")]
    [SerializeField] private Image pickFarmerIcon;
    [SerializeField] private Image pickScytheIcon;
    [SerializeField] private TextMeshProUGUI pickFarmerName;
    [SerializeField] private TextMeshProUGUI pickScytheName;
    [SerializeField] private List<EffectRow> effectRows = new();

    [Header("Düğmeler ve görünüş")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button backButton;
    [SerializeField] private CardColors colors = new();
    [Tooltip("Türkçe büyük harf (i → İ) uygulanacak panel yazıları (Bungee). Ayar serileşmez, açılışta uygulanır.")]
    [SerializeField] private TMP_Text[] capsTexts = new TMP_Text[0];

    public event Action StartRequested;
    public event Action BackRequested;

    // Seçim ekranı açıldı (diyalog: Eri'nin ilk konuşması burada başlar).
    public static event Action Opened;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOpened() => Opened = null;

    public FarmerSO SelectedFarmer { get; private set; }
    public ScytheSO SelectedScythe { get; private set; }
    public bool HasCatalog => StartCatalogSO.Active != null && StartCatalogSO.Active.defaultFarmer != null && StartCatalogSO.Active.defaultScythe != null;
    public bool UsesComicKit => true;
    public IReadOnlyList<StartOptionCardView> FarmerCards => farmerCards;
    public IReadOnlyList<StartOptionCardView> ScytheCards => scytheCards;

    private bool starting, wired, preview;

    // Sahnede kayıtlı panel varsa onu kullanır (MenuScene). Yoksa (test sahneleri, eski sahneler) aynı prefab'ı tuvalin altına koyar.
    public static StartSelectionPanelUI Attach(Transform canvasRoot)
    {
        if (canvasRoot == null) return null;
        var existing = canvasRoot.GetComponentInChildren<StartSelectionPanelUI>(true);
        if (existing != null) return existing;
        var prefab = Resources.Load<StartSelectionPanelUI>(ResourcePath);
        if (prefab == null) return null;
        var panel = Instantiate(prefab, canvasRoot, false);
        panel.name = prefab.name;
        panel.gameObject.SetActive(false);
        return panel;
    }

    private void Wire()
    {
        if (wired) return;
        wired = true;
        if (startButton != null) startButton.onClick.AddListener(RequestStart);
        if (backButton != null) backButton.onClick.AddListener(() => BackRequested?.Invoke());
        foreach (TMP_Text text in capsTexts)
            if (text != null) text.textPreprocessor = ComicKit.TurkishCaps.Instance;
    }

    // Açılışta kayıttaki seçim (geçersizse varsayılan) işaretlenir.
    public void Open()
    {
        StartCatalogSO catalog = StartCatalogSO.Active;
        if (catalog == null) return;
        Wire();
        preview = false;
        (FarmerSO farmer, ScytheSO scythe, bool _) = StartLoadoutManager.Resolve(catalog);
        SelectedFarmer = farmer;
        SelectedScythe = scythe;
        starting = false;
        gameObject.SetActive(true);
        SyncCards(catalog, (prefab, parent) => Instantiate(prefab, parent, false), true);
        Refresh();
        Opened?.Invoke();
    }

    public void Close() => gameObject.SetActive(false);

    private void OnEnable() => GameText.Changed += Refresh;
    private void OnDisable() => GameText.Changed -= Refresh;

    // Editör önizlemesi (StartSelectionInstaller): oyunla aynı eşleme, yerleşim ve doldurma; kayıt dosyası okunmaz (görevle kilitli
    // içerik kilitli, ilerleme 0), olay dinleyicisi bağlanmaz. spawn: editörde iç içe prefab örneği kurar.
    public void PreviewInEditor(StartCatalogSO catalog, Func<StartOptionCardView, Transform, StartOptionCardView> spawn)
    {
        if (catalog == null) return;
        preview = true;
        SelectedFarmer = catalog.defaultFarmer;
        SelectedScythe = catalog.defaultScythe;
        SyncCards(catalog, spawn, false);
        Refresh();
    }

    // Kartları katalogla eşler: var olanları sırayla kullanır, eksikse prefab'dan çoğaltır, fazlasını kapatır; ızgaraya dizer.
    public void SyncCards(StartCatalogSO catalog, Func<StartOptionCardView, Transform, StartOptionCardView> spawn, bool bind)
    {
        Sync(farmerCards, farmerCardPrefab, farmerGrid, catalog.ShownFarmers(), farmerLayout, spawn, bind);
        Sync(scytheCards, scytheCardPrefab, scytheGrid, catalog.ShownScythes(), scytheLayout, spawn, bind);
    }

    private void Sync(List<StartOptionCardView> cards, StartOptionCardView prefab, RectTransform grid, List<StartOptionSO> options, GridSpec spec,
        Func<StartOptionCardView, Transform, StartOptionCardView> spawn, bool bind)
    {
        cards.RemoveAll(c => c == null);
        while (cards.Count < options.Count && prefab != null && grid != null)
        {
            StartOptionCardView card = spawn(prefab, grid);
            if (card == null) break;
            card.name = prefab.name + " " + cards.Count;
            cards.Add(card);
        }
        int shown = Mathf.Min(cards.Count, options.Count);
        for (int i = 0; i < cards.Count; i++)
        {
            bool active = i < shown;
            if (cards[i].gameObject.activeSelf != active) cards[i].gameObject.SetActive(active);
            if (!active) continue;
            cards[i].option = options[i];
            if (bind) cards[i].Bind(OnCardClicked);
            else cards[i].ApplyCaps();
        }
        LayoutGrid(cards, shown, spec);
    }

    // Izgara: satır satır ortalanır (son satır eksikse o da ortada). Kart boyu ve aralık Inspector'dan (GridSpec).
    public static void LayoutGrid(IReadOnlyList<StartOptionCardView> cards, int count, GridSpec spec)
    {
        int columns = Mathf.Max(1, spec.columns);
        int rows = Mathf.CeilToInt(count / (float)columns);
        for (int i = 0; i < count; i++)
        {
            var rect = (RectTransform)cards[i].transform;
            int row = i / columns, col = i % columns;
            int inRow = Mathf.Min(columns, count - row * columns);
            float total = inRow * spec.cell.x + (inRow - 1) * spec.spacing.x;
            float y = (rows - 1) * (spec.cell.y + spec.spacing.y) * .5f - row * (spec.cell.y + spec.spacing.y);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.sizeDelta = spec.cell;
            rect.anchoredPosition = new Vector2(-total * .5f + spec.cell.x * .5f + col * (spec.cell.x + spec.spacing.x), y);
        }
    }

    private void OnCardClicked(StartOptionCardView card) => Select(card.option);

    // Kilitli, henüz oyunda olmayan ya da katalogda olmayan içerik seçilemez.
    public bool Select(StartOptionSO option)
    {
        if (option == null || !IsOpen(option)) return false;
        if (option is FarmerSO farmer) SelectedFarmer = farmer;
        else if (option is ScytheSO scythe) SelectedScythe = scythe;
        else return false;
        Refresh();
        StartOptionCardView card = Find(option);
        if (card != null) card.Punch(colors.punchPeak, colors.punchSeconds);
        return true;
    }

    public void RequestStart()
    {
        if (starting || SelectedFarmer == null || SelectedScythe == null) return;
        starting = true;
        MetaSave.SetSelection(SelectedFarmer, SelectedScythe);
        StartRequested?.Invoke();
    }

    private bool IsOpen(StartOptionSO option) => preview ? option.OpenAtStart && !option.comingSoon : MetaSave.IsUnlocked(option);

    private StartOptionCardView Find(StartOptionSO option)
    {
        foreach (StartOptionCardView c in farmerCards) if (c != null && c.gameObject.activeSelf && c.option == option) return c;
        foreach (StartOptionCardView c in scytheCards) if (c != null && c.gameObject.activeSelf && c.option == option) return c;
        return null;
    }

    // Yazılar ve durumlar (dil değişince de): kartlar, SEÇİMİN paneli, etki satırları.
    public void Refresh()
    {
        foreach (StartOptionCardView card in farmerCards) Show(card);
        foreach (StartOptionCardView card in scytheCards) Show(card);
        if (pickFarmerName != null) pickFarmerName.text = SelectedFarmer != null ? SelectedFarmer.DisplayName : "";
        if (pickScytheName != null) pickScytheName.text = SelectedScythe != null ? SelectedScythe.DisplayName : "";
        SetIcon(pickFarmerIcon, SelectedFarmer);
        SetIcon(pickScytheIcon, SelectedScythe);
        FillEffectRows();
    }

    private static void SetIcon(Image image, StartOptionSO option)
    {
        if (image == null) return;
        image.sprite = option != null ? option.icon : null;
        image.enabled = image.sprite != null;
    }

    private void Show(StartOptionCardView card)
    {
        if (card == null || !card.gameObject.activeSelf || card.option == null) return;
        StartOptionSO option = card.option;
        bool open = IsOpen(option);
        bool selected = option == SelectedFarmer || option == SelectedScythe;
        var state = option.comingSoon ? StartOptionCardView.State.ComingSoon
            : !open ? StartOptionCardView.State.Locked
            : selected ? StartOptionCardView.State.Selected : StartOptionCardView.State.Open;
        string lockLine = null;
        if (state == StartOptionCardView.State.Locked)
        {
            QuestSO quest = option.unlockQuest;
            lockLine = quest != null
                ? $"{GameText.Get("ui.start.locked_quest")}\n{quest.Description}{QuestProgressLine(quest, preview)}"
                : GameText.Get("ui.start.locked");
        }
        card.Show(option, state, StartOptionText.CardText(option), lockLine, colors);
    }

    // Kilitli kartın ilerleme satırı (30 Kasım 2026): birikimli görevde "Toplam: 87 / 150", en iyi denemede "En iyi deneme: 22 / 35",
    // tek vuruş görevinde "En iyi vuruş: 6 / 9". Hedefi 1 olan görevde (ör. bir denemeyi kazan) satır yok. Önizlemede (editör) kayıt okunmaz.
    public static string QuestProgressLine(QuestSO quest, bool preview)
    {
        if (quest == null || quest.target <= 1) return "";
        int value = preview ? 0 : MetaSave.BestProgress(quest);
        string key = quest.Cumulative ? "ui.start.total_progress"
            : quest.counter == QuestCounter.HarvestsInOneAttack ? "ui.start.best_attack" : "ui.start.best_run";
        return $"\n<color=#F7C05D>{GameText.Format(key, GameText.Number(Mathf.Min(value, quest.target), "#,0"), GameText.Number(quest.target, "#,0"))}</color>";
    }

    // SEÇİMİN panelinin etki satırları: her etki = Exo 2 satır (yeşil kazanç / kırmızı bedel) + altında gövde fontunda açıklama.
    // Nötr seçim yalnız ikisi de nötrse yazılır. Satırlar prefab'da hazır; fazlası kapanır.
    private void FillEffectRows()
    {
        var lines = new List<StartOptionText.Line>();
        bool farmerNeutral = SelectedFarmer == null || SelectedFarmer.IsNeutral, scytheNeutral = SelectedScythe == null || SelectedScythe.IsNeutral;
        if (SelectedFarmer != null && (!farmerNeutral || scytheNeutral)) lines.AddRange(StartOptionText.Lines(SelectedFarmer));
        if (SelectedScythe != null && !scytheNeutral) lines.AddRange(StartOptionText.Lines(SelectedScythe));
        for (int i = 0; i < effectRows.Count; i++)
        {
            EffectRow row = effectRows[i];
            if (row == null || row.root == null) continue;
            bool on = i < lines.Count;
            if (row.root.activeSelf != on) row.root.SetActive(on);
            if (!on) continue;
            StartOptionText.Line line = lines[i];
            Color colour = line.neutral ? colors.neutral : line.gain ? colors.gain : colors.cost;
            if (row.head != null) { row.head.text = line.neutral ? line.head : (line.gain ? "+ " : "− ") + line.head; row.head.color = colour; }
            if (row.detail != null)
            {
                bool hasDetail = !string.IsNullOrEmpty(line.detail);
                if (row.detail.gameObject.activeSelf != hasDetail) row.detail.gameObject.SetActive(hasDetail);
                row.detail.text = hasDetail ? line.detail : "";
                row.detail.color = colour;
            }
        }
    }
}

// Başlangıç içeriği etki metni: yalnız asset'teki etkiler, kazanç (yeşil) ve bedel (kırmızı) ayrı.
// Yüzde bonusu "×", yüzde puanı "puan" diye yazılır. Yazılar çeviri tablosundan (ui.start.effect.*); ondalık ayırıcı etkin dile göre
// (tr "1,25", en "1.25"). Renk ve boyut etiketleri kodda kalır: çevirmen yalnız cümleyi görür.
// Henüz oyunda olmayan içerik (comingSoon): satırlar data.start.<id>.preview_plus / preview_minus anahtarlarından.
// Bölüm 3.9.3: run başı ve kural etkileri (başlangıç altını, başlangıç kilidi, saksı fiyatı, Sınama ödülü ve hedefi) ve saksı kapsamlı
// modifier'lar da veriden yazılır; sayılar asset'ten, taban değerler (başlangıç altını, tarla boyu) etkin profilden okunur.
public static class StartOptionText
{
    private const string Plus = "#2E7D32", Minus = "#B42318", Muted = "#6E606E";

    public readonly struct Line
    {
        public readonly string head, detail;
        public readonly bool gain, neutral;
        public Line(string head, string detail, bool gain, bool neutral) { this.head = head; this.detail = detail; this.gain = gain; this.neutral = neutral; }
    }

    // Etki satırları: önce kazançlar, sonra bedeller. Nötr içerik tek "artısı da eksisi de yok" satırı.
    public static List<Line> Lines(StartOptionSO option)
    {
        var result = new List<Line>();
        if (option == null) return result;
        if (option.comingSoon)
        {
            string plus = GameText.Data(option.PreviewPlusKey, null), minus = GameText.Data(option.PreviewMinusKey, null);
            if (!string.IsNullOrEmpty(plus)) result.Add(new Line(plus, null, true, false));
            if (!string.IsNullOrEmpty(minus)) result.Add(new Line(minus, null, false, false));
            return result;
        }
        if (option.IsNeutral)
        {
            result.Add(new Line(GameText.Get("ui.start.neutral"), GameText.Get("ui.start.neutral.detail"), true, true));
            return result;
        }
        var gains = new List<Line>();
        var costs = new List<Line>();
        Add(option.directDamageMultiplier, true, "ui.start.effect.direct_damage", gains, costs);
        Add(option.harvestResourceMultiplier, true, "ui.start.effect.harvest_resources", gains, costs);
        Add(option.harvestScoreMultiplier, true, "ui.start.effect.harvest_score", gains, costs);
        foreach (StatModifier m in option.modifiers)
        {
            (string head, string detailKey, bool better) = Describe(m);
            if (m.planters != PlanterScope.All) head = GameText.Format("ui.start.effect.scoped", head, ScopeLabel(m.planters));
            (better ? gains : costs).Add(new Line(head, detailKey != null ? GameText.Get(detailKey) : null, better, false));
        }
        AddRules(option, gains, costs);
        result.AddRange(gains);
        result.AddRange(costs);
        return result;
    }

    // Eski biçim (renkli satır + küçük açıklama satırı); çeviri testi ve eski yazı kullanır.
    public static string Effects(StartOptionSO option)
    {
        var text = new List<string>();
        foreach (Line line in Lines(option))
        {
            string detail = string.IsNullOrEmpty(line.detail) ? "" : $"\n<size={(line.neutral ? 80 : 78)}%>{line.detail}</size>";
            text.Add(line.neutral ? $"<color={Muted}>{line.head}{detail}</color>" : $"<color={(line.gain ? Plus : Minus)}>{(line.gain ? "+" : "−")} {line.head}{detail}</color>");
        }
        return string.Join("\n", text);
    }

    // Kartın kısa hâli: yalnız etki satırları (açıklamalar SEÇİMİN panelinde).
    public static string CardText(StartOptionSO option)
    {
        var text = new List<string>();
        foreach (Line line in Lines(option))
            text.Add(line.neutral ? $"<color={Muted}>{line.head}</color>" : $"<color={(line.gain ? Plus : Minus)}>{(line.gain ? "+" : "−")} {line.head}</color>");
        return string.Join("\n", text);
    }

    // Run başı ve kural etkileri (Bölüm 3.9.3). Sıra: altın, kilit, saksı fiyatı, Sınama ödülü, Sınama hedefi.
    private static void AddRules(StartOptionSO option, List<Line> gains, List<Line> costs)
    {
        if (option.startingGoldDelta != 0)
        {
            int normal = BaseStartingGold, gold = Mathf.Max(0, normal + option.startingGoldDelta);
            bool more = option.startingGoldDelta > 0;
            (more ? gains : costs).Add(new Line(GameText.Format("ui.start.effect.starting_gold", gold, normal), null, more, false));
        }
        if (option.startingUnlocks != null)
            foreach (UnlockType unlock in option.startingUnlocks)
                if (unlock != UnlockType.None) gains.Add(new Line(GameText.Get(UnlockKey(unlock)), null, true, false));
        if (option.planterPrices != null)
            foreach (StartOptionSO.PlanterPriceRule rule in option.planterPrices)
            {
                if (rule.multiplier <= 0f || Mathf.Approximately(rule.multiplier, 1f)) continue;
                bool cheaper = rule.multiplier < 1f;
                string change = SignedPercent(rule.multiplier - 1f);
                string head = rule.planters == PlanterScope.All ? GameText.Format("ui.start.effect.planter_price_all", change)
                    : GameText.Format("ui.start.effect.planter_price", ScopeLabel(rule.planters), change);
                (cheaper ? gains : costs).Add(new Line(head, null, cheaper, false));
            }
        if (option.startingNodes != null)
            foreach (StartOptionSO.SkillNodeLevel granted in option.startingNodes)
            {
                SkillNodeSO node = ActiveNode(granted.node);
                if (node == null || node.tiers == null || node.tiers.Count == 0) continue;
                int level = Mathf.Clamp(granted.level, 1, node.tiers.Count);
                string name = node.DisplayName, detail = GameText.Format("ui.start.effect.starting_node.detail", name);
                // Tarla kademesi: "5×5 tarla ile başlar"; başka düğüm: adıyla.
                float size = 0f;
                foreach (StatModifier effect in node.tiers[level - 1].effects)
                    if (effect.statType == StatType.GridUnlockSize && effect.operation == ModifierOperation.Set) size = effect.value;
                gains.Add(size > 0f
                    ? new Line(GameText.Format("ui.start.effect.field_size", GridUnlockManager.NormalizeSize(size)), detail, true, false)
                    : new Line(GameText.Format("ui.start.effect.starting_node", name), null, true, false));
            }
        if (option.trialChoiceBonus > 0)
            gains.Add(new Line(GameText.Format("ui.start.effect.trial_choices", option.trialChoiceBonus),
                GameText.Get("ui.start.effect.trial_choices.detail"), true, false));
        Add(option.trialTargetMultiplier, false, "ui.start.effect.trial_target", gains, costs);
    }

    // Ortak ağaç düğümü → etkin denge setinin o yuvadaki düğümü (yoksa kendisi): kartta oyundaki kademe yazılır.
    private static SkillNodeSO ActiveNode(SkillNodeSO node)
    {
        if (node == null) return null;
        RunBalanceSO balance = RunBalanceSO.Active;
        SkillNodeSO mapped = balance != null && balance.skillTree != null ? balance.skillTree.NodeFor(node) : null;
        return mapped != null ? mapped : node;
    }

    // Kilidin kart yazısı: ui.start.effect.unlock.<tür> (ör. ui.start.effect.unlock.tilebehavior_electric).
    public static string UnlockKey(UnlockType unlock) => "ui.start.effect.unlock." + unlock.ToString().ToLowerInvariant();

    // "1x1, 1x2" → "1×1, 1×2" (oyundaki saksı boyu yazımı).
    public static string ScopeLabel(PlanterScope scope) => PlanterScopes.Label(scope).Replace('x', '×');

    // "+%20" (tr) / "+20%" (en).
    private static string SignedPercent(float change) => (change >= 0f ? "+" : "−") +
        GameText.Format("ui.format.percent", Mathf.Abs(change * 100f).ToString("0.#", GameText.Culture));

    // Normal başlangıç altını: etkin run profilinden (ResourceManager aynı değeri verir); profil yoksa sahnenin varsayılanı.
    public static int BaseStartingGold
    {
        get { RunProfileSO profile = RunProfileSelectionSO.Active; return profile != null ? profile.startingGold : 80; }
    }

    // Taban stat: oyunda StatManager'dan, menüde / editörde etkin denge setinden.
    private static float BaseStat(StatType stat)
    {
        if (StatManager.Instance != null) return StatManager.Instance.GetBaseStat(stat);
        RunBalanceSO balance = RunBalanceSO.Active;
        return balance != null && balance.coreStats != null ? balance.coreStats.GetBaseStat(stat) : StatDefaults.GetDefaultBase(stat);
    }

    // key: "… ×{0}" (çarpan); key + ".detail": küçük açıklama.
    private static void Add(float multiplier, bool higherIsBetter, string key, List<Line> gains, List<Line> costs)
    {
        if (Mathf.Approximately(multiplier, 1f)) return;
        bool better = higherIsBetter ? multiplier > 1f : multiplier < 1f;
        (better ? gains : costs).Add(new Line(GameText.Format(key, Number(multiplier)), GameText.Get(key + ".detail"), better, false));
    }

    public static (string head, string detailKey, bool better) Describe(StatModifier m)
    {
        switch (m.statType)
        {
            case StatType.AreaRadius when m.operation == ModifierOperation.MorePercent:
                return (GameText.Format("ui.start.effect.radius", Number(1f + m.value)),
                    m.value < 0 ? "ui.start.effect.radius.smaller" : "ui.start.effect.radius.larger", m.value > 0f);
            case StatType.RareSpawnChance when m.operation == ModifierOperation.Flat:
                return (GameText.Format("ui.start.effect.rarity", Signed(m.value)),
                    m.value > 0 ? "ui.start.effect.rarity.more" : "ui.start.effect.rarity.less", m.value > 0f);
            case StatType.PlantSpawnRate when m.operation == ModifierOperation.MorePercent:
                return (GameText.Format("ui.start.effect.spawn_interval", Number(1f + m.value)),
                    m.value > 0 ? "ui.start.effect.spawn_interval.slower" : "ui.start.effect.spawn_interval.faster", m.value < 0f);
            case StatType.AttackSpeed when m.operation == ModifierOperation.MorePercent:
                return (GameText.Format("ui.start.effect.attack_interval", Number(1f + m.value)), null, m.value < 0f);
            case StatType.GridUnlockSize when m.operation == ModifierOperation.Flat:
                return (GameText.Format("ui.start.effect.field_size", GridUnlockManager.NormalizeSize(BaseStat(StatType.GridUnlockSize) + m.value)),
                    null, m.value > 0f);
            default:
                string value = m.operation switch
                {
                    ModifierOperation.MorePercent => "×" + Number(1f + m.value),
                    ModifierOperation.AddPercent => (m.value >= 0 ? "+" : "−") +
                        GameText.Format("ui.format.percent", Mathf.Abs(m.value * 100f).ToString("0.#", GameText.Culture)),
                    ModifierOperation.Set => "= " + Number(m.value),
                    _ => Signed(m.value)
                };
                bool lowerIsBetter = m.statType == StatType.AttackSpeed || m.statType == StatType.PlantSpawnRate;
                bool increases = m.operation == ModifierOperation.Set || m.value > 0f;
                return ($"{TileBuffText.Name(m.statType)} {value}", null, lowerIsBetter ? !increases : increases);
        }
    }

    public static string Number(float value) => value.ToString("0.00", GameText.Culture);
    private static string Signed(float value) => (value >= 0 ? "+" : "−") + Mathf.Abs(value).ToString("0.##", GameText.Culture);
}
