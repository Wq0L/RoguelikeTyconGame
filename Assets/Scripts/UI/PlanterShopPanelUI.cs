using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// All visual objects are saved in GameScene and can be edited in the hierarchy.
// Animations use unscaled time because the shop pauses gameplay.
public class PlanterShopPanelUI : MonoBehaviour
{
    [Serializable]
    public class Card
    {
        public PlanterSO data;
        public RectTransform rect;
        public CanvasGroup group;
        public Button button;
        public Image background;
        public TMP_Text price;
        public Image preview;
        public GameObject lockedOverlay;
    }

    [SerializeField] private List<Card> cards = new List<Card>();
    [SerializeField] private Sprite normalCard;
    [SerializeField] private Sprite selectedCard;
    [SerializeField] private Sprite pressedCard;
    [SerializeField] private CanvasGroup details;
    [SerializeField] private TMP_Text heading;
    [SerializeField] private TMP_Text summary;
    [SerializeField] private TMP_Text description;
    [SerializeField] private TMP_Text status;
    [SerializeField] private TMP_Text buyLabel;
    [SerializeField] private Button buyButton;
    [SerializeField] private Button backButton;
    [SerializeField] private float transitionDuration = 0.4f;
    [SerializeField] private Image detailPreview;
    [SerializeField] private TMP_Text detailTitle;
    [SerializeField] private TMP_Text plotsLabel;
    [SerializeField] private TMP_Text sizeLabel;
    [SerializeField] private TMP_Text timeLabel;
    [SerializeField] private Image buyResourceIcon;
    [SerializeField] private ComicUITheme theme;
    private Vector2 detailsHome;

    private Vector2[] homePositions;
    private int selectedIndex = -1;
    private Coroutine transition;
    private bool animating;
    private ResourceManager resources;
    private StatManager statManager;
    private UnlockManager unlocks;

    private void Awake()
    {
        detailsHome = ((RectTransform)details.transform).anchoredPosition;
        homePositions = new Vector2[cards.Count];
        for (int i = 0; i < cards.Count; i++)
        {
            int index = i;
            Card card = cards[i];
            homePositions[i] = card.rect.anchoredPosition;
            card.button.onClick.AddListener(() => SelectCard(index));
            card.button.transition = Selectable.Transition.SpriteSwap;
            // Seçili kartı kod gösterir (arka plan altın kâğıt). Düğmenin kendi "seçili" görünüşü yok: fareyle tıklanan kart Unity'de
            // seçili kalıyor, dükkân yeniden açılınca ikinci bir altın kart çıkıyor ve üstüne gelince tepki vermiyordu (12 Kasım 2026).
            card.button.spriteState = new SpriteState
            {
                highlightedSprite = selectedCard,
                pressedSprite = pressedCard
            };
            // Kilit yazısı sahnede kurucunun yazdığı "LOCKED": çeviri tablosuna buradan bağlanır (sahneye dokunmadan).
            if (card.lockedOverlay != null)
                foreach (TMP_Text label in card.lockedOverlay.GetComponentsInChildren<TMP_Text>(true))
                    LocalizedText.Bind(label, "ui.shop.locked_badge");
        }
        buyButton.onClick.AddListener(Buy);
        backButton.onClick.AddListener(ShowList);
    }

    // Comic kağıt kiti (6 Kasım 2026, kullanıcı: "shop'u da"; Docs/UI-Dili.md). UIManager.Start bir kez çağırır (panel daha
    // açılmadan da olur; Awake kart hâllerini bu sprite'larla kurar). Sahnedeki nesneler yerinde kalır, yalnız görünüş değişir:
    // pencere lacivert, başlıklar lacivert şerit, kartlar krem (seçili: altın kâğıt), detay kâğıdı krem, istatistikler bilgi
    // kutusu, Satın al yeşil, Temizle mor; başlık / buton / sayı yazıları Bungee. Kit yoksa hiçbir şey değişmez.
    private bool comicKit;
    public bool UsesComicKit => comicKit;

    public void UseComicKit()
    {
        Sprite normal = ComicKit.Get("card_portrait_cream");
        if (comicKit || !ComicKit.Ready || normal == null) return;
        comicKit = true;
        normalCard = normal;
        selectedCard = ComicKit.Get("card_portrait_cream_selected") ?? normal;
        pressedCard = ComicKit.Get("card_portrait_cream_pressed") ?? normal;
        foreach (Card card in cards)
        {
            if (card.background != null) Kit(card.background, normalCard, ComicKit.Multiplier(normalCard, card.background.rectTransform, 2.5f));
            if (card.button != null)
                card.button.spriteState = new SpriteState { highlightedSprite = selectedCard, pressedSprite = pressedCard };
            foreach (TMP_Text text in card.rect.GetComponentsInChildren<TMP_Text>(true))
                ComicKit.Display(text, card.lockedOverlay != null && text.transform.IsChildOf(card.lockedOverlay.transform));
        }
        Kit(GetComponent<Image>(), ComicKit.Get("window_navy"), 1.2f);
        foreach (Image image in GetComponentsInChildren<Image>(true))
        {
            switch (image.name)
            {
                case "Catalogue Header":
                case "Detail Header": Kit(image, ComicKit.Get("header_navy"), ComicKit.Multiplier(ComicKit.Get("header_navy"), image.rectTransform, 1.5f)); break;
                case "Paper": Kit(image, ComicKit.Get("panel_cream"), 1.4f); break;
                case "PLOTS":
                case "SIZE":
                case "GROW TIME":
                    Kit(image, ComicKit.Get("info_cream"), ComicKit.Multiplier(ComicKit.Get("info_cream"), image.rectTransform, 3f));
                    // Bungee geniş: başlık ("BÜYÜME SÜRESİ") kutunun iç çizgisine dayanmasın, sığmazsa küçülür.
                    foreach (TMP_Text text in image.GetComponentsInChildren<TMP_Text>(true))
                    {
                        if (!ComicKit.Display(text, false)) continue;
                        text.fontSizeMax = text.fontSize * (text.name == "Caption" ? .82f : 1f);
                        text.fontSizeMin = 12f;
                        text.enableAutoSizing = true;
                        text.margin = new Vector4(10f, 0f, 12f, 0f);
                    }
                    break;
            }
        }
        ComicKit.Display(heading, true);
        ComicKit.Display(detailTitle, true);
        ComicKit.StyleButton(buyButton, ComicKit.Green);
        ComicKit.StyleButton(backButton, ComicKit.Purple);
    }

    private static void Kit(Image image, Sprite sprite, float multiplier)
    {
        if (image == null || sprite == null) return;
        image.sprite = sprite;
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = multiplier;
        image.material = null;
        image.color = Color.white;
    }

    private void OnEnable()
    {
        resources = ResourceManager.Instance;
        statManager = StatManager.Instance;
        unlocks = UnlockManager.Instance;
        if (unlocks != null) unlocks.OnChanged += Refresh;
        if (resources != null) resources.OnResourceAmountChanged += OnResourceChanged;
        if (statManager != null) statManager.OnStatChanged += OnStatChanged;
        GameText.Changed -= OnLanguageChanged;
        GameText.Changed += OnLanguageChanged;
        // Önceki açılıştan kalan düğme seçimi taşınmasın.
        var events = UnityEngine.EventSystems.EventSystem.current;
        if (events != null && events.currentSelectedGameObject != null && events.currentSelectedGameObject.transform.IsChildOf(transform)) events.SetSelectedGameObject(null);
        ResetView();
        if (cards.Count > 0) SelectCard(0);
    }

    private void OnDisable()
    {
        if (resources != null) resources.OnResourceAmountChanged -= OnResourceChanged;
        if (statManager != null) statManager.OnStatChanged -= OnStatChanged;
        if (unlocks != null) unlocks.OnChanged -= Refresh;
        GameText.Changed -= OnLanguageChanged;
        StopTransition();
        // Always reopen on the catalogue, including after buying/cancelling placement.
        ResetView();
    }

    // Dil değişince (6 Kasım 2026, ComicKitVerification dil turu): başlıklar ve seçili saksının bütün yazıları yeni dilde (açık dükkân kapanıp açılmadan).
    private void OnLanguageChanged()
    {
        heading.text = GameText.Get("ui.shop.heading");
        summary.text = GameText.Get("ui.shop.tagline");
        if (selectedIndex < 0 && detailTitle != null) detailTitle.text = GameText.Get("ui.shop.choose");
        Refresh();
    }

    private void OnResourceChanged(ResourceType type, int amount) => Refresh();
    private void OnStatChanged(StatType type, float value) => Refresh();

    private void StopTransition()
    {
        if (transition != null) StopCoroutine(transition);
        transition = null;
        animating = false;
    }

    private void ResetView()
    {
        if (homePositions == null) return;
        selectedIndex = -1;
        details.alpha = 1f;
        ((RectTransform)details.transform).anchoredPosition = detailsHome;
        details.interactable = details.blocksRaycasts = false;
        backButton.gameObject.SetActive(false);
        heading.text = GameText.Get("ui.shop.heading");
        if (detailTitle != null) detailTitle.text = GameText.Get("ui.shop.choose");
        summary.text = GameText.Get("ui.shop.tagline");
        for (int i = 0; i < cards.Count; i++)
        {
            cards[i].rect.anchoredPosition = homePositions[i];
            cards[i].rect.localScale = Vector3.one;
            cards[i].group.alpha = 1f;
            cards[i].group.interactable = cards[i].group.blocksRaycasts = true;
            cards[i].background.sprite = normalCard;
        }
        Refresh();
    }

    public void SelectCard(int index)
    {
        if (animating || index < 0 || index >= cards.Count || cards[index].data == null || !cards[index].data.IsUnlocked) return;
        selectedIndex = index;
        // Yalnız seçilen kart altın: açılışta kendiliğinden seçilen 1x1 başka karta geçince normale döner
        // (26 Kasım 2026, kullanıcı: 1x2'ye tıklayınca iki altın kart).
        for (int i = 0; i < cards.Count; i++)
            cards[i].background.sprite = i == index ? selectedCard : normalCard;
        heading.text = GameText.Get("ui.shop.heading");
        summary.text = GameText.Get("ui.shop.tagline");
        backButton.gameObject.SetActive(true);
        Refresh();
        transition = StartCoroutine(Animate(true));
    }

    public void ShowList()
    {
        if (animating || selectedIndex < 0) return;
        transition = StartCoroutine(Animate(false));
    }

    private IEnumerator Animate(bool opening)
    {
        animating = true;
        buyButton.interactable = false;
        backButton.interactable = false;
        details.blocksRaycasts = details.interactable = false;
        RectTransform detailRect = (RectTransform)details.transform;
        float duration = Mathf.Max(0.05f, transitionDuration);
        for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            float t = Mathf.Clamp01(elapsed / duration);
            float ease = 1 - Mathf.Pow(1 - t, 3);
            detailRect.anchoredPosition = detailsHome + Vector2.right * (1 - ease) * 40;
            details.alpha = opening ? ease : 1 - ease;
            for (int i = 0; i < cards.Count; i++)
                cards[i].rect.localScale = Vector3.one * (1 + (opening && i == selectedIndex ? 0.025f * ease : 0));
            yield return null;
        }
        detailRect.anchoredPosition = detailsHome;
        animating = false;
        transition = null;
        backButton.interactable = true;
        if (!opening) ResetView();
        else
        {
            details.alpha = 1;
            details.blocksRaycasts = details.interactable = true;
            Refresh();
        }
    }

    private float EffectiveStat(PlanterSO data, StatType type)
    {
        // Oyunun saksı hesabı (kapsam dahil): saksıya özel etki dükkân kartında da yalnız o saksıda görünür.
        return StatCalculator.ForPlanter(data, type, statManager != null ? statManager.GlobalModifiers : null, null);
    }

    private void Refresh()
    {
        foreach (Card card in cards)
        {
            bool configured = card.data != null && card.data.prefab != null;
            card.button.interactable = configured && card.data.IsUnlocked;
            card.price.text = configured ? card.data.IsUnlocked ? $"{card.data.Price} {TileBuffText.ResourceName(card.data.PriceType)}"
                : GameText.Get("ui.shop.skill_tree") : GameText.Get("ui.shop.unavailable");
            if (card.lockedOverlay != null) card.lockedOverlay.SetActive(!card.button.interactable);
            if (card.preview != null) card.preview.color = card.button.interactable ? Color.white : new Color(.45f,.47f,.46f);
            card.background.color = card.button.interactable ? Color.white : new Color(.6f,.62f,.61f);
        }
        if (selectedIndex < 0)
        {
            buyButton.interactable = false;
            if (detailPreview != null) detailPreview.enabled = false;
            if (plotsLabel != null) plotsLabel.text = "-";
            if (sizeLabel != null) sizeLabel.text = "-";
            if (timeLabel != null) timeLabel.text = "-";
            description.text = GameText.Get("ui.shop.choose_hint");
            status.text = "";
            buyLabel.text = GameText.Get("ui.shop.buy");
            if (buyResourceIcon != null) buyResourceIcon.enabled = false;
            return;
        }
        PlanterSO data = cards[selectedIndex].data;
        if (data == null) return;
        int cells = data.sizeX * data.sizeZ;
        if (detailTitle != null) detailTitle.text = GameText.Format("ui.shop.planter_title", data.sizeX, data.sizeZ);
        if (detailPreview != null && cards[selectedIndex].preview != null)
        {
            detailPreview.enabled = true;
            detailPreview.sprite = cards[selectedIndex].preview.sprite;
        }
        if (plotsLabel != null) plotsLabel.text = cells.ToString();
        if (sizeLabel != null) sizeLabel.text = $"{data.sizeX}x{data.sizeZ}";
        if (timeLabel != null) timeLabel.text = GameText.Format("ui.shop.seconds", GameText.Number(EffectiveStat(data, StatType.PlantSpawnRate), "0.#"));

        StringBuilder plants = new StringBuilder();
        if (data.spawnTable != null)
            foreach (PlantSpawnEntry entry in data.spawnTable)
                if (entry != null && entry.plant != null && entry.baseChance > 0f)
                {
                    if (plants.Length > 0) plants.Append(", ");
                    plants.Append(entry.plant.DisplayName);
                }
        description.text = GameText.Format("ui.shop.description", cells, plants.Length > 0 ? plants.ToString() : GameText.Get("ui.shop.next_crop")) +
                           "\n" + GameText.Format("ui.shop.description2", cells);
        int balance = resources != null ? resources.GetResourceAmount(data.PriceType) : 0;
        bool valid = data.prefab != null && data.sizeX > 0 && data.sizeZ > 0 && data.Price >= 0
            && data.prefab.GetComponent<PlanterBrain>() != null;
        bool affordable = resources != null && balance >= data.Price;
        buyButton.interactable = valid && data.IsUnlocked && affordable && !animating;
        buyLabel.text = GameText.Format("ui.shop.buy_price", data.Price);
        if (buyResourceIcon != null && theme != null)
        {
            buyResourceIcon.sprite = theme.ResourceIcon(data.PriceType);
            buyResourceIcon.enabled = buyResourceIcon.sprite != null;
        }
        string resource = TileBuffText.ResourceName(data.PriceType);
        status.text = !valid ? GameText.Get("ui.shop.incomplete")
            : !data.IsUnlocked ? GameText.Get("ui.shop.locked")
            : affordable ? GameText.Format("ui.shop.available", balance, resource)
            : GameText.Format("ui.shop.need", data.Price - balance, resource, balance);
        status.color = valid && affordable ? new Color(0.05f, 0.33f, 0.25f) : new Color(0.7f, 0.12f, 0.08f);
    }

    private void Buy()
    {
        if (animating || selectedIndex < 0 || GameManager.Instance == null
            || GameManager.Instance.CurrentState != GameStates.Shop || PlacementManager.Instance == null) return;
        Refresh();
        if (!buyButton.interactable) return;
        PlanterSO data = cards[selectedIndex].data;
        // Resource events can refresh this view synchronously. Keep this operation guarded.
        animating = true;
        buyButton.interactable = false;
        if (data.Price > 0 && !resources.SpendResource(data.PriceType, data.Price))
        {
            animating = false;
            Refresh();
            return;
        }
        PlacementManager.Instance.StartPlacement(data);
        // Existing PlacementManager owns placement/cancel and its existing refund policy.
        animating = false;
    }
}
