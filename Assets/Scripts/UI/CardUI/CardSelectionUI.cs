using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardSelectionUI : MonoBehaviour
{
    [SerializeField] private List<TileModifierSO> allModifiers; // tüm SO'lar buraya
    [SerializeField] private List<CardUI> cardSlots;            // 3 kart slotu
    [SerializeField] private Button skipButton;
    // Kalan atlama hakkı rozeti (22 Kasım 2026, comic kit: mor ATLA butonu + köşede altın kare rozet). Kurulum: Tools > Comic UI >
    // Kart Seçimi: ATLA Butonu (sahneye kaydeder). Boşsa eski yol: hak sayısı düğme yazısında ("Kartları Geç (2)").
    [SerializeField] private TMP_Text skipCount;
    // Kalan seçim plakasının yazısı (sahnede: krem kit şeridi + Bungee; aynı kurucu). Boşsa eski yol: plaka çalışma anında kurulur.
    [SerializeField] private TextMeshProUGUI remainingLabel;
    // Kartların üstündeki bilgi kutusu (24 Kasım 2026, test geri bildirimi: "mouse kartın üstüne gelince kartın özelliği yazmalı").
    // Sahnede kurulur: Tools > Comic UI > Kart Seçimi (CardSkipButtonInstaller). Fare bir kartın üstündeyse o kartı anlatır;
    // değilse ekranın ne yaptığını. Yalnız yeni tile kartlarında görünür: yükseltme ve Temel güç kartlarında kutu kapalı ve eski
    // "GRİD DOLU" şeridi de kurulmaz (kullanıcı, 24 Kasım: "onlarda üstteki şey çıkmasın").
    // Boşsa eski yol: tarla dolu şeridi çalışma anında kurulur, açıklama gösterilmez.
    [SerializeField] private TMP_Text infoTitle;
    [SerializeField] private TMP_Text infoBody;
    private enum InfoMode { NewTile, GridFull, AllMax }
    private InfoMode infoMode;
    private CardUI hoveredCard;
    private bool infoCapsBound;
    private TMP_Text skipLabel;
    private bool skipCapsBound;

    // Tip ağırlıkları — sabit
    private Dictionary<TileModifierType, float> typeWeights = new()
    {
        { TileModifierType.Fertile,   25f },
        { TileModifierType.Water,     20f },
        { TileModifierType.Crystal,   20f },
        { TileModifierType.Energy,    15f },
        { TileModifierType.Explosive, 12f },
        { TileModifierType.Duplicate,  8f },
        { TileModifierType.Damage,    15f },
        { TileModifierType.Tornado,   10f },
        { TileModifierType.Boomerang, 10f },
        { TileModifierType.Electric,  10f }
    };

    private Dictionary<TileRarity, int> skipBaseRewards = new()
    {
        { TileRarity.Common,    2 },
        { TileRarity.Rare,      4 },
        { TileRarity.Epic,      7 },
        { TileRarity.Legendary, 10 }
    };
    private List<TileCardOffer> currentCards = new();
    private readonly List<TileModifierSO> availableModifiers = new();
    private readonly List<TileModifierSO> behaviorPool = new();
    // Son teklifte erken davranış slotu olarak dağıtılan kart (yoksa null). Test ve ölçüm için.
    public TileCardOffer GuaranteedBehaviorOffer { get; private set; }
    

    public void RefreshCards()
    {
        CardSelectionVignette.Attach((RectTransform)transform);
        currentCards.Clear();
        availableModifiers.Clear();
        foreach (var modifier in allModifiers)
            if (modifier != null && modifier.IsAvailableInCardPool &&
                !availableModifiers.Contains(modifier)) availableModifiers.Add(modifier);

        // Never fall back to locked cards or trap the player in an empty selection.
        if (availableModifiers.Count == 0)
        {
            foreach (var slot in cardSlots)
                if (slot != null) slot.gameObject.SetActive(false);
            if (skipButton != null) skipButton.gameObject.SetActive(false);
            Debug.LogWarning("Kart havuzunda açık kart yok. Kart seçimleri ödülsüz geçiliyor.", this);
            if (GameManager.Instance.CurrentState == GameStates.CardSelection)
                while (RoundManager.Instance.OnCardSelectionComplete()) { }
            return;
        }

        // Grid'de açık boş hücre yoksa kartlar yeni tile yerine mevcut tile'ları yükseltir;
        // yükseltilecek tile da kalmadıysa Temel güç verir. Nadirlik aynı şansla atılır.
        ProgressionManager progression = ProgressionManager.Instance;
        bool gridFull = progression != null && !progression.HasEligibleCell();
        List<GroundCell> upgrades = gridFull ? progression.GetUpgradeCandidates(cardSlots.Count) : null;
        infoMode = !gridFull ? InfoMode.NewTile : upgrades.Count > 0 ? InfoMode.GridFull : InfoMode.AllMax;
        SetBanner(!gridFull ? null : upgrades.Count > 0
            ? GameText.Get("ui.card.grid_full")
            : GameText.Get("ui.card.all_max"));
        SetRemaining(RoundManager.Instance != null ? RoundManager.Instance.PendingCardSelections : 0);
        int upgradeIndex = 0;
        // Erken davranış teklifi (Bölüm 3.6): bir slot davranış adaylarından gelir; hangi slot olduğu ve kartın kendisi rastgeledir.
        int behaviorSlot = gridFull ? -1 : FirstBehaviorSlot();
        GuaranteedBehaviorOffer = null;
        for (int i = 0; i < cardSlots.Count; i++)
        {
            if (cardSlots[i] == null) continue;
            cardSlots[i].gameObject.SetActive(true);
            TileCardOffer offer = !gridFull ? new TileCardOffer(i == behaviorSlot ? RollRarity(behaviorPool) : RollCard())
                : upgradeIndex < upgrades.Count ? TileCardOffer.Upgrade(upgrades[upgradeIndex++], RollRarityTier())
                : RollBaseStat();
            if (i == behaviorSlot) GuaranteedBehaviorOffer = offer;
            currentCards.Add(offer);
            cardSlots[i].Setup(offer, OnCardSelected);
        }
        // Fare yeni dağıtılan kartlardan birinin üstünde kalmış olabilir (giriş olayı yeniden gelmez): kutu o kartın yeni teklifini yazar.
        ShowInfo();

        if(skipButton != null)
        {
            int skipsLeft = RoundManager.Instance.SkipUsesRemaining;
            bool canSkip = skipsLeft > 0;
            skipButton.gameObject.SetActive(canSkip);
            skipButton.onClick.RemoveAllListeners();
            skipButton.onClick.AddListener(OnSkipPressed);
            // Kalan hak düğmede (12 Kasım 2026, kullanıcı: "kalan hak sayısı gözüksün"): "Kartları Geç (2)". Hak bitince düğme kapanır.
            if (canSkip)
            {
                BindSkipCaps();
                if (skipCount != null) skipCount.text = skipsLeft.ToString();   // yalnız teklif yenilenince (karede değil)
                else
                {
                    if (skipLabel == null) skipLabel = skipButton.GetComponentInChildren<TMP_Text>(true);
                    LocalizedText.Bind(skipLabel, "ui.game.skip_cards_count", skipsLeft);
                }
            }
        }

        FitSkipButton();
        DealCards();
    }

    // Alçak tuvalde ATLA kartlara binmesin (26 Kasım 2026: 21:9'da tuval ~935 birim boyunda, ATLA ortadaki kartın alt şeridine
    // ~20 birim biniyordu). Sahnedeki yer esas: kartlarla arası yetiyorsa düğme orada kalır. Yetmiyorsa kalan seçim plakasının
    // sağına, aynı hizaya geçer. Ölçüler sahnedeki rect'lerden okunur (kartın dinlenme hâli: dağıtım ölçeği / dönüşü sayılmaz).
    private const float SkipGap = 16f;
    private Vector2 skipHome;
    private bool skipHomeSaved;

    private void OnRectTransformDimensionsChange()
    {
        if (isActiveAndEnabled && skipButton != null && skipButton.gameObject.activeInHierarchy) FitSkipButton();
    }

    private void FitSkipButton()
    {
        if (skipButton == null) return;
        var skip = (RectTransform)skipButton.transform;
        var parent = skip.parent as RectTransform;
        if (parent == null) return;
        if (!skipHomeSaved) { skipHome = skip.anchoredPosition; skipHomeSaved = true; }
        Rect area = parent.rect;
        Vector2 anchorRef = new Vector2(area.xMin + skip.anchorMin.x * area.width, area.yMin + skip.anchorMin.y * area.height);
        float cardBottom = float.MaxValue;
        foreach (CardUI slot in cardSlots)
        {
            if (slot == null || !slot.gameObject.activeSelf) continue;
            var card = (RectTransform)slot.transform;
            float centre = parent.InverseTransformPoint(card.parent.TransformPoint(card.localPosition)).y;
            cardBottom = Mathf.Min(cardBottom, centre + card.rect.yMin);
        }
        float homeTop = anchorRef.y + skipHome.y + skip.rect.height * (1f - skip.pivot.y);
        RectTransform plate = remainingLabel != null ? remainingLabel.transform.parent as RectTransform : null;
        if (cardBottom == float.MaxValue || plate == null || cardBottom - SkipGap >= homeTop)
        {
            skip.anchoredPosition = skipHome;
            return;
        }
        Rect p = plate.rect;
        Vector3 right = parent.InverseTransformPoint(plate.TransformPoint(new Vector3(p.xMax, p.center.y, 0f)));
        Vector2 pivotAt = new Vector2(right.x + SkipGap + skip.rect.width * skip.pivot.x, right.y - skip.rect.height * (.5f - skip.pivot.y));
        skip.anchoredPosition = pivotAt - anchorRef;
    }

    // Bungee küçük harfi de büyük çizer: Türkçede "i" noktasız "I" çıkmasın (ComicKit.TurkishCaps). Bir kez.
    private void BindSkipCaps()
    {
        if (skipCapsBound || skipButton == null) return;
        skipCapsBound = true;
        ComicUITheme theme = FeelOverlay.Theme;
        if (theme == null || theme.displayFont == null) return;
        foreach (TMP_Text text in skipButton.GetComponentsInChildren<TMP_Text>(true))
            if (text.font == theme.displayFont) text.textPreprocessor = ComicKit.TurkishCaps.Instance;
    }

    // Kartlar sırayla, hafif dönerek masaya "dağıtılır". Pop'un ilk yarısında tıklama kapalı:
    // arka arkaya seçimlerde yeni gelen karta yanlışlıkla basılmaz.
    private void DealCards()
    {
        int dealt = 0;
        for (int i = 0; i < cardSlots.Count; i++)
        {
            if (cardSlots[i] == null || !cardSlots[i].gameObject.activeInHierarchy) continue;
            float angle = dealt % 2 == 0 ? -8f : 8f;
            UIPop.For(cardSlots[i]).Play(0.06f + dealt * 0.08f, 0.34f, angle, lockInput: true);
            dealt++;
        }
        if (skipButton != null && skipButton.gameObject.activeInHierarchy)
            UIPop.For(skipButton).Play(0.1f + dealt * 0.08f);
    }

    // Erken davranış slotunun dizini; koşullar sağlanmıyorsa -1 (normal dağılım). Koşullar: profil bu teklifi tanımlıyor, o türlerden
    // kart henüz alınmamış, tarlada kartı kullanabilecek en az bir saksı var ve havuzda o türlerden açık kart var.
    private int FirstBehaviorSlot()
    {
        behaviorPool.Clear();
        ProgressionManager progression = ProgressionManager.Instance;
        if (progression == null || progression.FirstBehaviorCardRound != 0 || PlantSpawner.Active.Count == 0) return -1;
        foreach (TileModifierSO modifier in availableModifiers)
            if (RunBalanceSO.IsFirstBehaviorType(modifier.modifierType)) behaviorPool.Add(modifier);
        if (behaviorPool.Count == 0) return -1;
        int slots = 0;
        foreach (CardUI slot in cardSlots) if (slot != null) slots++;
        if (slots == 0) return -1;
        int pick = Random.Range(0, slots);
        for (int i = 0; i < cardSlots.Count; i++)
        {
            if (cardSlots[i] == null) continue;
            if (pick-- == 0) return i;
        }
        return -1;
    }

    private TileModifierSO RollCard()
    {
        TileModifierType selectedType = RollType();

        List<TileModifierSO> filtered = availableModifiers.FindAll(m => m.modifierType == selectedType);
        if (filtered.Count == 0) return availableModifiers[Random.Range(0, availableModifiers.Count)];

        return RollRarity(filtered);
    }

    private TileModifierType RollType()
    {
        float total = 0f;
        foreach (var w in typeWeights)
            if (availableModifiers.Exists(m => m.modifierType == w.Key)) total += w.Value;

        float roll = Random.Range(0f, total);
        float cumulative = 0f;

        foreach (var w in typeWeights)
        {
            if (!availableModifiers.Exists(m => m.modifierType == w.Key)) continue;
            cumulative += w.Value;
            if (roll <= cumulative) return w.Key;
        }

        return TileModifierType.Fertile;
    }

    private TileModifierSO RollRarity(List<TileModifierSO> filtered)
    {
        TileRarity selectedRarity = RollRarityTier();
        List<TileModifierSO> rarityFiltered = filtered.FindAll(m => m.rarity == selectedRarity);
        if (rarityFiltered.Count == 0) rarityFiltered = filtered;

        return rarityFiltered[Random.Range(0, rarityFiltered.Count)];
    }

    // Kart nadirliği kademeleri (Common, Rare, Epic, Legendary; her satır toplam 100).
    // Kart Sezgisi'nin her kademesi (+0.0333 şans) bir satır ilerletir; ağaç tamken (9 kademe)
    // kartlar çoğunlukla Epic ve Legendary, Common ve Rare nadir. Ara şans değerleri iki satır arasında yumuşar.
    public const float LuckPerTier = 0.1f / 3f;
    private static readonly float[,] RarityTiers =
    {
        { 60, 25, 12,  3 },
        { 49, 28, 18,  5 },
        { 38, 30, 23,  9 },
        { 30, 29, 29, 12 },
        { 22, 27, 34, 17 },
        { 15, 23, 39, 23 },
        { 10, 18, 42, 30 },
        {  7, 14, 43, 36 },
        {  4, 10, 43, 43 },
        {  3,  7, 42, 48 },
    };

    // Bu nadirliğin tek kartta çıkma yüzdesi (skill tooltip'i de buradan okur).
    public static float RarityWeight(float luck, TileRarity rarity)
    {
        int last = RarityTiers.GetLength(0) - 1;
        float tier = Mathf.Clamp(luck / LuckPerTier, 0f, last);
        int low = Mathf.Min(Mathf.FloorToInt(tier), last), high = Mathf.Min(low + 1, last);
        return Mathf.Lerp(RarityTiers[low, (int)rarity], RarityTiers[high, (int)rarity], tier - low);
    }

    private TileRarity RollRarityTier()
    {
        float luck = StatManager.Instance.GetFinalStat(StatType.MutationLuck, StatTarget.Mutation);
        float roll = Random.Range(0f, 100f), cumulative = 0f;
        for (int i = 0; i <= (int)TileRarity.Legendary; i++)
        {
            cumulative += RarityWeight(luck, (TileRarity)i);
            if (roll <= cumulative) return (TileRarity)i;
        }
        return TileRarity.Legendary;
    }

    // Yükseltilecek tile kalmadığında: kalıcı, küçük global güç. Nadirlik miktarı büyütür. Ad çeviri anahtarıdır (kartta yazı).
    private static readonly (string nameKey, StatType[] stats, StatTarget target, float sign)[] BaseStats =
    {
        ("ui.card.base.harvest_damage", new[] { StatType.HarvestDamage }, StatTarget.Player, 1f),
        ("ui.card.base.attack_interval", new[] { StatType.AttackSpeed }, StatTarget.Player, -1f),
        ("ui.card.base.spawn_time", new[] { StatType.PlantSpawnRate }, StatTarget.Planter, -1f),
        ("ui.card.base.all_resources", new[] { StatType.GoldGainMultiplier, StatType.IronGainMultiplier, StatType.StoneGainMultiplier }, StatTarget.Planter, 1f),
        ("ui.card.base.xp_gain", new[] { StatType.XPGainMultiplier }, StatTarget.Planter, 1f),
    };

    // Temel güç "XP kazancı" kartı: profil istiyorsa (RunBalanceSO.additiveBaseXpCards) birikim grubuna eklenir (toplanır).
    public static bool IsSummedBaseStat(StatType stat) => DemoSceneSettings.IsDemo
        ? stat == StatType.XPGainMultiplier && RunBalanceSO.AdditiveBaseXpCards
        : BasePowerCardRules.IsSummed(stat, BasePowerCardRules.Current);

    // Kart artık hiçbir şey değiştirmiyor mu: saldırı aralığı oyunun alt sınırında (yalnız profil isterse süzülür).
    private static bool IsFloored(StatType stat) => stat == StatType.AttackSpeed && RunBalanceSO.HideFlooredBaseStats &&
        StatManager.Instance.GetFinalStat(StatType.AttackSpeed, StatTarget.Player) <= PlayerController.MinAttackInterval;

    private readonly List<int> baseStatPool = new();

    private TileCardOffer RollBaseStat()
    {
        TileRarity rarity = RollRarityTier();
        float amount = BasePowerCardRules.Amount(rarity, BasePowerCardRules.Current);
        // İşlevsiz seçenek süzülmüyorsa havuz bütün listedir: zar eskisiyle aynıdır.
        baseStatPool.Clear();
        for (int i = 0; i < BaseStats.Length; i++)
            if (!IsFloored(BaseStats[i].stats[0])) baseStatPool.Add(i);
        var pick = BaseStats[baseStatPool[Random.Range(0, baseStatPool.Count)]];
        var modifiers = new List<StatModifier>();
        foreach (StatType stat in pick.stats)
            modifiers.Add(new StatModifier { statType = stat, target = pick.target, operation = ModifierOperation.MorePercent, value = amount * pick.sign });
        return TileCardOffer.BaseStat(GameText.Get(pick.nameKey), rarity, modifiers, IsSummedBaseStat(pick.stats[0]));
    }

    private TextMeshProUGUI banner;

    // Kart ekranının üstünde, grid dolduğunda kartların ne yaptığını söyleyen şerit. Kart dizilimine girmez.
    private void SetBanner(string text)
    {
        // Bilgi kutusu kuruluysa tarla dolu / en üst seviye durumunu o söyler (aynı yerde iki kutu olmasın).
        if (infoTitle != null && infoBody != null) text = null;
        if (string.IsNullOrEmpty(text))
        {
            if (banner != null) banner.transform.parent.gameObject.SetActive(false);
            return;
        }
        if (banner == null)
        {
            var plate = new GameObject("Grid Full Banner", typeof(RectTransform), typeof(LayoutElement));
            plate.layer = gameObject.layer;
            plate.GetComponent<LayoutElement>().ignoreLayout = true;
            var rect = (RectTransform)plate.transform;
            rect.SetParent(transform, false);
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, 1f);
            rect.pivot = new Vector2(.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -118f);
            rect.sizeDelta = new Vector2(760f, 64f);
            AddPlate(rect, "Ink", new Color32(54, 39, 54, 255), 0f);
            AddPlate(rect, "Face", FreshTileRing.GlowColor, 3f);
            var label = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            label.gameObject.layer = gameObject.layer;
            label.rectTransform.SetParent(rect, false);
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.offsetMin = new Vector2(16f, 4f);
            label.rectTransform.offsetMax = new Vector2(-16f, -4f);
            FeelOverlay.Theme?.StylePopupText(label);
            label.alignment = TextAlignmentOptions.Center;
            label.enableAutoSizing = true;
            label.fontSizeMin = 16f;
            label.fontSizeMax = 30f;
            label.raycastTarget = false;
            banner = label;
        }
        banner.text = text;
        banner.transform.parent.gameObject.SetActive(true);
        banner.transform.parent.SetAsLastSibling();
    }

    private TextMeshProUGUI remaining;
    // Son gösterilen kalan seçim hakkı (ekrandaki dahil). Test ve ölçüm için.
    public int ShownRemaining { get; private set; }
    public string RemainingText => remaining != null && remaining.transform.parent.gameObject.activeSelf ? remaining.text : null;

    // Kart ekranının altında (atlama düğmesinin altında) kalan seçim hakkı: ekrandaki seçim dahil, bu round sonunda kaç seçim daha
    // yapılacak. Kart dizilimine girmez; her seçimden sonra yenilenir (panel kapanıp açılmaz).
    private void SetRemaining(int count)
    {
        ShownRemaining = count;
        if (count <= 0)
        {
            if (remaining != null) remaining.transform.parent.gameObject.SetActive(false);
            return;
        }
        if (remaining == null && remainingLabel != null)
        {
            remaining = remainingLabel;
            ComicUITheme theme = FeelOverlay.Theme;
            if (theme != null && remaining.font == theme.displayFont) remaining.textPreprocessor = ComicKit.TurkishCaps.Instance;
        }
        if (remaining == null)
        {
            var plate = new GameObject("Remaining Choices", typeof(RectTransform), typeof(LayoutElement));
            plate.layer = gameObject.layer;
            plate.GetComponent<LayoutElement>().ignoreLayout = true;
            var rect = (RectTransform)plate.transform;
            rect.SetParent(transform, false);
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, 0f);
            rect.pivot = new Vector2(.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 26f);
            rect.sizeDelta = new Vector2(460f, 50f);
            AddPlate(rect, "Ink", new Color32(54, 39, 54, 255), 0f);
            AddPlate(rect, "Face", new Color32(255, 244, 214, 255), 3f);
            var label = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            label.gameObject.layer = gameObject.layer;
            label.rectTransform.SetParent(rect, false);
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.offsetMin = new Vector2(16f, 4f);
            label.rectTransform.offsetMax = new Vector2(-16f, -4f);
            FeelOverlay.Theme?.StylePopupText(label);
            label.alignment = TextAlignmentOptions.Center;
            label.enableAutoSizing = true;
            label.fontSizeMin = 16f;
            label.fontSizeMax = 28f;
            label.raycastTarget = false;
            remaining = label;
        }
        remaining.text = count == 1 ? GameText.Get("ui.card.last_choice") : GameText.Format("ui.card.choices_left", count);
        remaining.transform.parent.gameObject.SetActive(true);
        remaining.transform.parent.SetAsLastSibling();
    }

    private static void AddPlate(RectTransform parent, string name, Color color, float inset)
    {
        var rect = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer)).GetComponent<RectTransform>();
        rect.gameObject.layer = parent.gameObject.layer;
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.one * inset;
        rect.offsetMax = -Vector2.one * inset;
        var plate = rect.gameObject.AddComponent<ComicPopupPlate>();
        plate.color = color;
        plate.raycastTarget = false;
    }

    private void OnCardSelected(TileCardOffer offer)
    {
        if (offer == null || !currentCards.Contains(offer)) return;
        TileModifierSO modifier = offer.Tile;
        // Sadece CardSelection state'inde çalış
        if (GameManager.Instance.CurrentState != GameStates.CardSelection)
            return;

        bool applied = true;
        if (offer.IsUpgrade)
            applied = ProgressionManager.Instance.ApplyUpgrade(offer.UpgradeTarget, offer.Rarity);
        else if (offer.IsBaseStat)
            BasePowerCardRules.Apply(offer, StatManager.Instance);
        else
        {
            if (!modifier.IsAvailableInCardPool)
            {
                RefreshCards();
                return;
            }
            applied = ProgressionManager.Instance.ApplyRandomEligibleCell(modifier, offer.Modifiers);
        }
        // Alınan kart sayacı: seçim hakkından ve ekrandaki aday sayısından ayrı tutulur (atlanan seçim sayılmaz).
        if (applied) RoundManager.Instance.RecordCardTaken();
        currentCards.Clear(); // The displayed offer cannot be consumed twice.

        bool hasMore = RoundManager.Instance.OnCardSelectionComplete();

        if (hasMore)
            RefreshCards();
    }

    private void OnSkipPressed()
    {
        // Atlama yalnız ekrandaki teklifi tüketir: seçim bittikten sonraki ikinci basış yeni hak harcamaz ve durum değiştirmez.
        if (GameManager.Instance.CurrentState != GameStates.CardSelection || currentCards.Count == 0) return;
        if (!RoundManager.Instance.TryUseSkip()) return;

        // 3 karttan en rare olanı bul
        TileRarity highest = TileRarity.Common;
        foreach (var card in currentCards)
            if (card.Rarity > highest) highest = card.Rarity;

        // Ödül = base × (1 + round × 0.1)
        int round = RoundManager.Instance.CurrentRound;
        int baseReward = skipBaseRewards[highest];
        int reward = Mathf.RoundToInt(baseReward * (1f + round * 0.1f));

        // Random resource seç
        ResourceType[] resources = { ResourceType.Gold, ResourceType.Iron, ResourceType.Stone };
        ResourceType chosen = resources[Random.Range(0, resources.Length)];

        ResourceManager.Instance.AddResource(chosen, reward);
        // Debug.Log($"Skip! {highest} → {chosen} x{reward}");

        // Level takas — seçimi tüket
        currentCards.Clear(); // The skipped offer cannot be consumed twice.
        bool hasMore = RoundManager.Instance.OnCardSelectionComplete();
        if (hasMore)
            RefreshCards();
    }


    // Dil değişince kalan seçim yazısı hemen yeni dilde (22 Kasım 2026: önceden yalnız seçim yapılınca yazılıyordu; Türkçe kalıyordu).
    // ATLA yazısı LocalizedText ile, rozetteki sayı dilden bağımsız.
    private void OnEnable() => GameText.Changed += OnLanguageChanged;

    private void OnLanguageChanged()
    {
        if (ShownRemaining > 0 && remaining != null) SetRemaining(ShownRemaining);
        // Kartların kendi yazıları da (26 Kasım 2026; önceden yalnız kutu yenileniyordu).
        if (cardSlots != null)
            foreach (CardUI slot in cardSlots)
                if (slot != null && slot.gameObject.activeInHierarchy) slot.RefreshText();
        ShowInfo();
    }

    // Kart, farenin üstüne girdiğini / çıktığını bildirir. Kutu, fare kartlar arasındaki boşluktan geçerken boşa dönüp
    // titremesin diye son kartı yazmaya devam eder; yalnız yeni dağıtımda (fare kartta değilse) ekranın açıklamasına döner.
    public void CardHovered(CardUI card, bool inside)
    {
        if (inside) { hoveredCard = card; ShowInfo(card); }
        else if (hoveredCard == card) hoveredCard = null;
    }

    public string InfoTitleText => infoTitle != null ? infoTitle.text : null;
    public string InfoBodyText => infoBody != null ? infoBody.text : null;
    public bool HasInfoBox => infoTitle != null && infoBody != null;
    // Kutunun kendi açık / kapalı hâli (panel kapalıyken de doğru sonucu verir).
    public bool InfoBoxShown => HasInfoBox && infoBody.transform.parent.gameObject.activeSelf;

    private void ShowInfo(CardUI card = null)
    {
        if (infoTitle == null || infoBody == null) return;
        // Kutu yalnız yeni tile kartlarında (yükseltme / Temel güç kartlarında kapalı). Gövdenin ebeveyni kutunun kendisi.
        GameObject box = infoBody.transform.parent.gameObject;
        bool show = infoMode == InfoMode.NewTile;
        if (box.activeSelf != show) box.SetActive(show);
        if (!show) return;
        if (!infoCapsBound)
        {
            infoCapsBound = true;
            ComicUITheme theme = FeelOverlay.Theme;
            if (theme != null && infoTitle.font == theme.displayFont) infoTitle.textPreprocessor = ComicKit.TurkishCaps.Instance;
        }
        if (card == null && hoveredCard != null && hoveredCard.isActiveAndEnabled) card = hoveredCard;
        string title = "", body = "";
        if (card == null || !Describe(card.Offer, card.ShowsSpawnFloor, out title, out body))
        {
            title = GameText.Get("ui.card.info.idle_title");
            body = GameText.Get("ui.card.info.idle");
        }
        infoTitle.text = title;
        infoBody.text = body;
    }

    // Bilgi kutusunun yazısı (yalnız yeni tile kartı): başlık kartın adı, gövde tile'ın ne yaptığı (sade cümle). Sayılar kartın
    // kendisinde kalır. Yükseltme / Temel güç kartı ya da boş teklif: false (kutu onlarda gösterilmez).
    public static bool Describe(TileCardOffer offer, bool spawnFloor, out string title, out string body)
    {
        title = body = "";
        if (offer == null || offer.IsUpgrade || offer.IsBaseStat || offer.Tile == null) return false;
        title = offer.Tile.DisplayName;
        body = spawnFloor ? GameText.Get("ui.card.desc.spawn_floor")
            : GameText.Get("ui.card.desc." + offer.Tile.modifierType.ToString().ToLowerInvariant());
        return true;
    }

    private void OnDisable()
    {
        GameText.Changed -= OnLanguageChanged;
        hoveredCard = null;
        if (skipButton != null)
            skipButton.gameObject.SetActive(false);
    }
}
