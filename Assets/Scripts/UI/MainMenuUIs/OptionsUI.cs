using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Kategorili ayarlar paneli (Görüntü / Ses / Oynanış / Kontroller). Görseller sahnede durur;
// kurmak/yenilemek için: Tools > Comic UI > Build Options Menu. Değerler GameSettings'te tutulur:
// her değişiklik anında uygulanır, panel kapanınca diske yazılır.
// Comic kiti (20 Kasım 2026): seçili sekme altın kâğıt (tab_gold), ötekiler kâğıt sekme (tab_blue); hâller SpriteSwap.
// Sprite'ları kurucu yazar (SetKitSprites); boşsa eski palet görünümü (ComicButtonVisual) kullanılır.
public class OptionsUI : MonoBehaviour
{
    [Serializable]
    public class Tab
    {
        public Button button;
        public GameObject page;
    }

    [SerializeField] private ComicUITheme theme;
    [SerializeField] private List<Tab> tabs = new List<Tab>();
    [SerializeField] private TMP_Text description;
    // Çeviri anahtarı (eski sahnelerde düz yazı da olabilir: GameText.Resolve).
    [SerializeField, TextArea] private string defaultDescription = "ui.options.hint";
    [SerializeField] private Button resetButton;
    [Header("Kit görünümü (kurucu yazar)")]
    [SerializeField] private Sprite tabSprite;
    [SerializeField] private Sprite activeTabSprite;
    [SerializeField] private SpriteState tabStates;
    [SerializeField] private SpriteState activeTabStates;

#if UNITY_EDITOR
    // Kurucu (OptionsMenuBuilder) için: sekmenin normal ve seçili hâlleri.
    public void SetKitSprites(Sprite tab, SpriteState states, Sprite active, SpriteState activeStates)
    {
        tabSprite = tab; tabStates = states; activeTabSprite = active; activeTabStates = activeStates;
    }
#endif

    [Header("Dil")]
    [SerializeField] private OptionStepper language;

    [Header("Görüntü")]
    [SerializeField] private OptionStepper resolution;
    [SerializeField] private OptionStepper windowMode;
    [SerializeField] private OptionToggle vSync;
    [SerializeField] private OptionStepper fpsLimit;
    [SerializeField] private OptionStepper quality;
    [SerializeField] private OptionStepper backgroundEffects;   // Kapalı / Sabit / Güce göre

    [Header("Ses")]
    [SerializeField] private OptionToggle sound;   // Tüm Sesler (AÇIK = ses açık; hazırlık ekranındaki ses karesiyle aynı ayar)
    [SerializeField] private OptionSlider masterVolume;
    [SerializeField] private OptionSlider musicVolume;
    [SerializeField] private OptionSlider effectsVolume;
    [SerializeField] private OptionToggle muteInBackground;

    [Header("Oynanış")]
    [SerializeField] private OptionSlider screenShake;
    [SerializeField] private OptionToggle cameraMotion;
    [SerializeField] private OptionToggle damageNumbers;
    [SerializeField] private OptionToggle gridCoordinates;
    [SerializeField] private OptionToggle rarityAuras;
    [SerializeField] private OptionToggle roundEndSlowMotion;
    [SerializeField] private OptionToggle screenFlashes;

    private static readonly FullScreenMode[] WindowModes =
        { FullScreenMode.ExclusiveFullScreen, FullScreenMode.FullScreenWindow, FullScreenMode.Windowed };
    // Arka plan seçenekleri: 0 kapalı (düz renk), 1 sabit mor toon gökyüzü, 2 güce göre renk değiştiren gökyüzü.
    private static readonly string[] BackgroundKeys = { "ui.options.background_effects.off", "ui.options.background_effects.fixed", "ui.options.background_effects.power" };
    private static readonly string[] WindowModeKeys = { "ui.options.window_mode.fullscreen", "ui.options.window_mode.borderless", "ui.options.window_mode.windowed" };

    private List<Vector2Int> resolutions = new List<Vector2Int>();
    private readonly List<string> languageCodes = new List<string>();
    private int selectedTab;

    private void Awake()
    {
#if UNITY_EDITOR
        if (tabs.Count == 0)
            Debug.LogWarning("Ayarlar menüsü sahneye henüz kurulmamış: Unity menüsünden Tools > Comic UI > Build Options Menu'yü çalıştır.", this);
#endif
        for (int i = 0; i < tabs.Count; i++)
        {
            int index = i;
            if (tabs[i].button != null) tabs[i].button.onClick.AddListener(() => SelectTab(index));
        }
        if (resetButton != null) resetButton.onClick.AddListener(ResetToDefaults);
        foreach (OptionRow row in GetComponentsInChildren<OptionRow>(true)) row.HoverChanged = ShowDescription;
        // Bungee küçük harfi de büyük çizer: Türkçede "i" noktasız "I" çıkmasın (ComicKit.TurkishCaps). Bir kez, kurulumda.
        if (theme != null && theme.displayFont != null)
            foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>(true))
                if (text.font == theme.displayFont) text.textPreprocessor = ComicKit.TurkishCaps.Instance;
        Bind();
    }

    private void OnEnable()
    {
        GameText.Changed += OnTextChanged;
        Refresh();
        SelectTab(selectedTab);
        ShowDescription(null);
    }

    // Menüden çıkarken kalıcı hale getir.
    private void OnDisable()
    {
        GameText.Changed -= OnTextChanged;
        GameSettings.Save();
    }

    // Dil değişti (bu panelden de değişebilir): değerler (ekran modu, FPS, kalite, açık / kapalı) ve açıklama hemen yeni dilde.
    // Satır başlıkları ve sekmeler LocalizedText ile kendiliğinden yenilenir.
    private void OnTextChanged()
    {
        Refresh();
        ShowDescription(null);
    }

    private void Bind()
    {
        // Dil: seçilen dil hemen uygulanır (bütün bağlı yazılar ve açık konuşmalar yenilenir), panel kapanınca kaydedilir.
        if (language != null) language.Changed = i =>
        {
            if (i < 0 || i >= languageCodes.Count) return;
            GameSettings.Language = languageCodes[i];
            GameText.Language = languageCodes[i];
            GameSettings.Commit();
        };
        if (resolution != null) resolution.Changed = i =>
        {
            if (i < 0 || i >= resolutions.Count) return;
            GameSettings.ResolutionWidth = resolutions[i].x;
            GameSettings.ResolutionHeight = resolutions[i].y;
            GameSettings.Commit();
        };
        Step(windowMode, i => GameSettings.WindowMode = WindowModes[Mathf.Clamp(i, 0, WindowModes.Length - 1)]);
        Toggle(vSync, on => GameSettings.VSync = on);
        Step(fpsLimit, i => GameSettings.FpsLimit = GameSettings.FpsOptions[Mathf.Clamp(i, 0, GameSettings.FpsOptions.Length - 1)]);
        Step(quality, i => GameSettings.QualityLevel = i);
        Step(backgroundEffects, i =>
        {
            GameSettings.BackgroundEffects = i > 0;
            if (i > 0 && !DemoMode.IsActive) GameSettings.PowerSky = i == 2;   // demoda "güce göre" seçeneği yok
        });

        Toggle(sound, on => GameSettings.SoundMuted = !on);
        Slide(masterVolume, v => GameSettings.MasterVolume = v);
        Slide(musicVolume, v => GameSettings.MusicVolume = v);
        Slide(effectsVolume, v => GameSettings.EffectsVolume = v);
        Toggle(muteInBackground, on => GameSettings.MuteInBackground = on);

        Slide(screenShake, v => GameSettings.ScreenShake = v);
        Toggle(cameraMotion, on => GameSettings.CameraMotion = on);
        Toggle(damageNumbers, on => GameSettings.DamageNumbers = on);
        Toggle(gridCoordinates, on => GameSettings.GridCoordinates = on);
        Toggle(rarityAuras, on => GameSettings.RarityAuras = on);
        Toggle(roundEndSlowMotion, on => GameSettings.RoundEndSlowMotion = on);
        Toggle(screenFlashes, on => GameSettings.ScreenFlashes = on);
    }

    private static void Step(OptionStepper row, Action<int> set)
    {
        if (row != null) row.Changed = i => { set(i); GameSettings.Commit(); };
    }

    private static void Toggle(OptionToggle row, Action<bool> set)
    {
        if (row != null) row.Changed = on => { set(on); GameSettings.Commit(); };
    }

    private static void Slide(OptionSlider row, Action<float> set)
    {
        if (row != null) row.Changed = v => { set(v); GameSettings.Commit(); };
    }

    // Satırları GameSettings'teki güncel değerlerle doldurur.
    private void Refresh()
    {
        if (language != null)
        {
            languageCodes.Clear();
            languageCodes.AddRange(GameText.Languages);
            var names = new string[languageCodes.Count];
            for (int i = 0; i < names.Length; i++) names[i] = GameText.NativeName(languageCodes[i]);
            // Tabloda olmayan bir dil seçiliyse (ör. bilgisayarın dili) yazılar İngilizceden gelir: İngilizce gösterilir.
            int current = languageCodes.IndexOf(GameText.Language);
            if (current < 0) current = Mathf.Max(0, languageCodes.IndexOf(GameText.SourceLanguage));
            language.Setup(names, current);
        }
        if (resolution != null)
        {
            resolutions = GameSettings.ResolutionOptions();
            int width = GameSettings.ResolutionWidth > 0 ? GameSettings.ResolutionWidth : Screen.width;
            int height = GameSettings.ResolutionHeight > 0 ? GameSettings.ResolutionHeight : Screen.height;
            var names = new string[resolutions.Count];
            int current = resolutions.Count - 1;
            for (int i = 0; i < resolutions.Count; i++)
            {
                names[i] = resolutions[i].x + " x " + resolutions[i].y;
                if (resolutions[i].x == width && resolutions[i].y == height) current = i;
            }
            resolution.Setup(names, current);
        }
        windowMode?.Setup(Array.ConvertAll(WindowModeKeys, GameText.Get), Mathf.Max(0, Array.IndexOf(WindowModes, GameSettings.WindowMode)));
        vSync?.Setup(GameSettings.VSync);
        if (fpsLimit != null)
        {
            var names = new string[GameSettings.FpsOptions.Length];
            for (int i = 0; i < names.Length; i++)
                names[i] = GameSettings.FpsOptions[i] > 0 ? GameText.Format("ui.options.fps_value", GameSettings.FpsOptions[i]) : GameText.Get("ui.options.fps_unlimited");
            fpsLimit.Setup(names, Mathf.Max(0, Array.IndexOf(GameSettings.FpsOptions, GameSettings.FpsLimit)));
        }
        if (quality != null)
        {
            string[] names = QualitySettings.names;
            var shown = new string[names.Length];
            for (int i = 0; i < names.Length; i++) shown[i] = QualityName(names[i]);
            quality.Setup(shown, GameSettings.QualityLevel);
        }
        // Steam demosu: yalnız "kapalı / sabit" (gökyüzü güce göre renk değiştirmez).
        string[] backgroundKeys = DemoMode.IsActive ? new[] { BackgroundKeys[0], BackgroundKeys[1] } : BackgroundKeys;
        backgroundEffects?.Setup(Array.ConvertAll(backgroundKeys, GameText.Get),
            !GameSettings.BackgroundEffects ? 0 : GameSettings.PowerSky && !DemoMode.IsActive ? 2 : 1);

        sound?.Setup(!GameSettings.SoundMuted);
        masterVolume?.Setup(GameSettings.MasterVolume);
        musicVolume?.Setup(GameSettings.MusicVolume);
        effectsVolume?.Setup(GameSettings.EffectsVolume);
        muteInBackground?.Setup(GameSettings.MuteInBackground);

        screenShake?.Setup(GameSettings.ScreenShake);
        cameraMotion?.Setup(GameSettings.CameraMotion);
        damageNumbers?.Setup(GameSettings.DamageNumbers);
        gridCoordinates?.Setup(GameSettings.GridCoordinates);
        rarityAuras?.Setup(GameSettings.RarityAuras);
        roundEndSlowMotion?.Setup(GameSettings.RoundEndSlowMotion);
        screenFlashes?.Setup(GameSettings.ScreenFlashes);
    }

    private static string QualityName(string level) => level switch
    {
        "Mobile" => GameText.Get("ui.options.quality.low"),
        "PC" => GameText.Get("ui.options.quality.high"),
        _ => level
    };

    private void SelectTab(int index)
    {
        if (tabs.Count == 0) return;
        selectedTab = Mathf.Clamp(index, 0, tabs.Count - 1);
        for (int i = 0; i < tabs.Count; i++)
        {
            if (tabs[i].page != null) tabs[i].page.SetActive(i == selectedTab);
            if (tabSprite != null && activeTabSprite != null) SetTabLook(tabs[i].button, i == selectedTab);
            else if (theme != null) SetPalette(tabs[i].button, i == selectedTab ? theme.green : theme.blue);
        }
        ShowDescription(null);
    }

    private void SetTabLook(Button button, bool active)
    {
        if (button == null || button.targetGraphic is not Image image) return;
        image.sprite = active ? activeTabSprite : tabSprite;
        button.spriteState = active ? activeTabStates : tabStates;
        RefreshState(button);
    }

    // SpriteSwap'ın gösterdiği hâli yeni sprite'larla yeniler (üzerindeyken / basılıyken değişen sekme eski hâlde kalmasın).
    public static void RefreshState(Selectable selectable)
    {
        if (!selectable.interactable || !selectable.isActiveAndEnabled) return;
        selectable.interactable = false;
        selectable.interactable = true;
    }

    private static void SetPalette(Button button, Material[] palette)
    {
        if (button == null || palette == null || palette.Length < 4 || !button.TryGetComponent(out ComicButtonVisual visual)) return;
        visual.normal = palette[0];
        visual.hover = palette[1];
        visual.pressed = palette[2];
        visual.disabled = palette[3];
    }

    // Dil seçimi varsayılanlara dönmez (oyuncu kendi dilini kaybetmesin).
    private void ResetToDefaults()
    {
        string keepLanguage = GameSettings.Language;
        GameSettings.SetDefaults();
        GameSettings.Language = keepLanguage;
        GameSettings.Commit();
        Refresh();
    }

    private void ShowDescription(string text)
    {
        if (description != null) description.text = string.IsNullOrEmpty(text) ? GameText.Resolve(defaultDescription) : text;
    }
}
