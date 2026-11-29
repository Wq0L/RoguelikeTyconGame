using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

// Fare kartın üstüne gelince kart seçim ekranının bilgi kutusu bu kartı anlatır (24 Kasım 2026, test geri bildirimi:
// "kartın özelliği yazmalı"). Kutu CardSelectionUI'da; kart yalnız üstüne gelindiğini bildirir.
public class CardUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI rarityText; // yeni
    [SerializeField] private TextMeshProUGUI buffText;

    [SerializeField] private Button button;
    [Header("Rarity artwork")]
    [SerializeField] private Image cardImage;
    [SerializeField] private Sprite commonPlate;
    [SerializeField] private Sprite rarePlate;
    [SerializeField] private Sprite epicPlate;
    [SerializeField] private Sprite legendaryPlate;
    [SerializeField] private Material[] rarityMaterials;
    [SerializeField] private TextMeshProUGUI effectNameText;
    [SerializeField] private ComicCardSparkles sparkles;
    [SerializeField] private ComicTilePreview tilePreview;

    private TileCardOffer currentOffer;
    private Action<TileCardOffer> onSelected;
    private bool capsBound;
    private CardSelectionUI owner;

    public TileCardOffer Offer => currentOffer;
    // Yeni tile kartı, üretim tabanındaki saksılar yüzünden hız yerine nadirlik gösteriyor (bilgi kutusu da bunu söyler).
    public bool ShowsSpawnFloor { get; private set; }

    public void OnPointerEnter(PointerEventData eventData) => Owner?.CardHovered(this, true);
    public void OnPointerExit(PointerEventData eventData) => Owner?.CardHovered(this, false);
    private CardSelectionUI Owner => owner != null ? owner : owner = GetComponentInParent<CardSelectionUI>(true);

    public void Setup(TileCardOffer offer, Action<TileCardOffer> callback)
    {
        currentOffer = offer;
        ShowsSpawnFloor = false;
        TileModifierSO mod = offer.Tile;
        TileRarity rarityType = offer.Rarity;
        Color tint = mod != null ? mod.tileColor : new Color(1f, .82f, .32f);
        if(tilePreview)tilePreview.color=new Color(tint.r,tint.g,tint.b,1);
        onSelected = callback;
        EnsureBuffText();
        BindCaps();
        // Dilin kendi büyük harfiyle (24 Kasım: nadirlik adları Türkçe oldu; ToUpperInvariant "Nadir"i "NADIR" yapıyordu).
        string rarityName = TileBuffText.RarityName(rarityType).ToUpper(GameText.Culture);
        if (offer.IsUpgrade)
        {
            // Grid dolu: kart, üç rastgele adaydan birini seviye atlatır.
            GroundCell cell = offer.UpgradeTarget;
            nameText.text = mod.DisplayName;
            rarityText.text = GameText.Format("ui.card.level_gain", offer.LevelGain, rarityName);
            // Eski değer → yeni değer: oyuncu seviyenin neyi ne kadar artırdığını görür.
            var now = cell.RolledModifiers;
            var colors = TileBuffText.OnCard;
            string cellName = RoundMapUI.CellName(cell.GetGridPosition());
            // Saksı bu tile olmadan da üretim tabanındaysa tile'ın bütün hızı nadirliğe dönüşür: kart onu yazar.
            float factor = TileBuffText.SpawnFactor(now);
            bool floor = factor < 1f && cell.Planter != null &&
                cell.Planter.GetRawSpawnInterval() / factor <= StatCalculator.MinimumSpawnInterval + 1e-3f;
            string change = floor
                ? colors.Old(TileBuffText.Points(TileBuffText.SpawnRarityAtFloor(now))) + " → " + colors.New(TileBuffText.Points(TileBuffText.SpawnRarityAtFloor(offer.Modifiers)) + " " + GameText.Get("ui.card.rarity_word"))
                : offer.Modifiers.Count == 1 && now.Count == 1 ? TileBuffText.AmountChange(now[0], offer.Modifiers[0], colors) : TileBuffText.ModifierChanges(now, offer.Modifiers, colors);
            buffText.text = TileBuffText.LevelChange(cell.Level, cell.Level + offer.LevelGain, colors) + "\n" + change;
            if(effectNameText) effectNameText.text=$"{cellName} · " + (floor ? GameText.Get("ui.card.spawn_floor") : offer.Modifiers.Count>0?TileBuffText.Name(offer.Modifiers[0].statType):GameText.Get("ui.card.special_effect"));
        }
        else if (offer.IsBaseStat)
        {
            // Yükseltilecek tile kalmadı: kalıcı temel güç.
            nameText.text = GameText.Get("ui.card.base_power");
            rarityText.text = rarityName;
            buffText.text = offer.IsSummed ? SummedText(offer) : TileBuffText.Modifiers(offer.Modifiers);
            if(effectNameText) effectNameText.text=offer.BaseStatName;
        }
        else
        {
            nameText.text = mod.DisplayName;
            rarityText.text = rarityName;
            // Bütün saksılar üretim tabanındaysa Fertile kartı hız yerine nadirlik verir.
            float floorRarity = TileBuffText.SpawnRarityAtFloor(offer.Modifiers);
            if (floorRarity > 0f && ProgressionManager.Instance != null && ProgressionManager.Instance.AllPlantersAtSpawnFloor())
            {
                ShowsSpawnFloor = true;
                buffText.text = TileBuffText.Points(floorRarity) + " " + GameText.Get("ui.card.rarity_word");
                if(effectNameText) effectNameText.text=GameText.Get("ui.card.spawn_floor");
            }
            else
            {
                buffText.text = offer.Modifiers.Count == 1 ? TileBuffText.Amount(offer.Modifiers[0]) : TileBuffText.Modifiers(offer.Modifiers);
                if(effectNameText) effectNameText.text=offer.Modifiers.Count>0?TileBuffText.Name(offer.Modifiers[0].statType):GameText.Get("ui.card.special_effect");
            }
        }
        int rarity=(int)rarityType;
        if(rarityMaterials!=null && rarity<rarityMaterials.Length)cardImage.material=rarityMaterials[rarity];
        if(sparkles)sparkles.SetRarity(rarityType);
        cardImage.sprite = rarityType switch
        {
            TileRarity.Rare => rarePlate,
            TileRarity.Epic => epicPlate,
            TileRarity.Legendary => legendaryPlate,
            _ => commonPlate
        };
        rarityText.color = rarityType switch
        {
            TileRarity.Rare => new Color32(112, 225, 240, 255),
            TileRarity.Epic => new Color32(208, 167, 255, 255),
            TileRarity.Legendary => new Color32(255, 215, 125, 255),
            _ => new Color32(209, 225, 236, 255)
        };
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onSelected?.Invoke(currentOffer));
    }

    // Dil değişince kart aynı teklifi yeni dilde yeniden yazar (26 Kasım 2026: ad, nadirlik ve değerler eski dilde kalıyordu).
    // Teklif ve oyun durumu değişmez; yalnız yazılar.
    public void RefreshText()
    {
        if (currentOffer != null) Setup(currentOffer, onSelected);
    }

    // Birikim grubuna eklenen temel güç kartı (Bölüm 3.7.7): kartın değeri ve grubun toplamının nasıl değişeceği. Uygulama da
    // aynısını yapar (StatManager.AddToSummedGroup): değerler toplanır, gruptan tek çarpan çıkar.
    //   "XP kazancı +5%"
    //   "Toplanır: +10% → +15%"
    public static string SummedText(TileCardOffer offer)
    {
        var text = new System.Text.StringBuilder();
        var colors = TileBuffText.OnCard;
        foreach (StatModifier mod in offer.Modifiers)
        {
            if (text.Length > 0) text.AppendLine();
            float now = StatManager.Instance != null ? StatManager.Instance.SummedGroupTotal(mod.statType, mod.target) : 0f;
            var before = mod; before.value = now;
            var after = mod; after.value = now + mod.value;
            text.Append(TileBuffText.Modifier(mod)).AppendLine();
            text.Append(GameText.Format("ui.card.summed", TileBuffText.AmountChange(before, after, colors)));
        }
        return text.ToString();
    }

    // Kart yazıları Bungee (22 Kasım 2026, prefab: Tools > Comic UI > Kart Seçimi): Bungee küçük harfi de büyük çizer, Türkçede
    // "i" noktasız "I" çıkmasın (ComicKit.TurkishCaps). Bir kez.
    private void BindCaps()
    {
        if (capsBound) return;
        capsBound = true;
        ComicUITheme theme = FeelOverlay.Theme;
        if (theme == null || theme.displayFont == null) return;
        foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>(true))
            if (text.font == theme.displayFont) text.textPreprocessor = ComicKit.TurkishCaps.Instance;
    }

    private void EnsureBuffText()
    {
        if (buffText != null) return;
        buffText = Instantiate(rarityText, rarityText.transform.parent);
        buffText.name = "Buff Value";
        var rect = buffText.rectTransform;
        rect.anchorMin = new Vector2(.16f, .17f);
        rect.anchorMax = new Vector2(.84f, .24f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        buffText.fontSizeMin = 14f;
        buffText.fontSizeMax = 22f;
        buffText.enableAutoSizing = true;
        buffText.alignment = TextAlignmentOptions.Center;
        buffText.color = Color.white;
        buffText.raycastTarget = false;
    }
}
