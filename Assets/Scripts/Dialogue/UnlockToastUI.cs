using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Oyun içi açılış kartı (30 Kasım 2026, kullanıcı: "görev açılınca Eri söyler, artık bunu yeni denemelerinde kullanabilirsin; kartlar
// sıra sıra gelir"). Bir çiftçi / tırpan kalıcı olarak açılınca Eri'nin küçük konuşma kutusunun üstünde, run sonundaki açılış kartıyla
// aynı dilde bir kart belirir: altın etiket ("YENİ ÇİFTÇİ!" / "YENİ TIRPAN!"), altın kare yuvada portre, ad. Eri konuşurken durur,
// konuşma bitince çıkar. Birden çok açılışı DialogueDirector sırayla gösterir (her biri kendi Eri satırıyla).
// Görünüş prefab'da: Assets/Resources/UI/Unlock/UnlockToast.prefab (kurulum ve önizleme: Tools > Comic UI > Açılış Kartı,
// UnlockToastInstaller). Bu sınıf yalnız veriyi yazar ve hareketi verir; saat Eri kutusununki (DialogueDirector.ClockDelta: menüde
// akar, duraklatmada durur). Tek örnek, yeniden kullanılır; karede bellek ayırmaz; giriş bitince ve kapalıyken Update çalışmaz.
// Tıklama almaz (kökte GraphicRaycaster yok): oyuncunun vuruşunu engellemez.
public sealed class UnlockToastUI : MonoBehaviour
{
    public const string ResourcePath = "UI/Unlock/UnlockToast";
    public const string FarmerHeaderKey = "ui.runend.new_farmer", ScytheHeaderKey = "ui.runend.new_scythe";

    [SerializeField] private RectTransform card;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private TMP_Text header, nameText;
    [SerializeField] private Image icon;
    [Header("Hareket (sn, ölçeksiz)")]
    [SerializeField] private float enterSeconds = .34f, exitSeconds = .2f;
    [Tooltip("Girişte kartın taştığı boy (1: taşmaz).")]
    [SerializeField] private float overshoot = 1.08f;
    [Tooltip("Girişte kartın aşağıdan geldiği mesafe (px) ve başlangıç açısı (derece).")]
    [SerializeField] private float rise = 56f, startAngle = -9f;

    private Vector2 rest;
    private float restAngle, time;
    private bool showing, exiting, captured;

    public StartOptionSO Option { get; private set; }
    public bool IsShowing => showing;
    public bool Exiting => exiting;
    public RectTransform Card => card;
    public TMP_Text Header => header;
    public TMP_Text NameText => nameText;
    public Image Icon => icon;
    public float EnterSeconds => enterSeconds;
    public float ExitSeconds => exitSeconds;

    private void Awake()
    {
        Capture();
        // Bungee'nin küçük harfi yok: "i" → "İ" (Türkçe büyük harf).
        if (header != null) header.textPreprocessor = ComicKit.TurkishCaps.Instance;
        if (nameText != null) nameText.textPreprocessor = ComicKit.TurkishCaps.Instance;
        GameText.Changed += Refill;
    }

    private void OnDestroy() => GameText.Changed -= Refill;

    // Prefab'daki yer ve açı dinlenme hâlidir (editörde düzenlenir); hareket bunun çevresinde oynar.
    private void Capture()
    {
        if (captured || card == null) return;
        captured = true;
        rest = card.anchoredPosition;
        restAngle = Mathf.DeltaAngle(0f, card.localEulerAngles.z);
    }

    public void Show(StartOptionSO option)
    {
        if (option == null || card == null) return;
        Capture();
        Option = option;
        Fill(option);
        gameObject.SetActive(true);
        enabled = true;
        showing = true;
        exiting = false;
        time = 0f;
        Animate();
    }

    // Konuşma bitti: kısa çıkış hareketi, sonra kapanır.
    public void Hide()
    {
        if (!showing) return;
        showing = false;
        exiting = true;
        time = 0f;
        enabled = true;
    }

    public void HideNow()
    {
        Capture();
        showing = exiting = false;
        Option = null;
        if (card != null) { card.anchoredPosition = rest; card.localRotation = Quaternion.Euler(0f, 0f, restAngle); card.localScale = Vector3.one; }
        if (group != null) group.alpha = 1f;
        gameObject.SetActive(false);
    }

    // Editör önizlemesi (UnlockToastInstaller): oyundaki doldurmanın aynısı, hareketsiz.
    public void PreviewInEditor(StartOptionSO option) => Fill(option);

    private void Fill(StartOptionSO option)
    {
        if (header != null) header.text = GameText.Get(option is ScytheSO ? ScytheHeaderKey : FarmerHeaderKey);
        if (nameText != null) nameText.text = option.DisplayName;
        if (icon != null)
        {
            icon.sprite = option.icon;
            icon.enabled = icon.sprite != null;
        }
    }

    private void Refill()
    {
        if ((showing || exiting) && Option != null) Fill(Option);
    }

    private void Update() => Step(DialogueDirector.ClockDelta);

    // Test / araç: saati elle ilerletir (Update ile aynı yol).
    public void Step(float delta)
    {
        if (!showing && !exiting) { enabled = false; return; }
        time += delta;
        Animate();
        if (exiting && time >= exitSeconds) { HideNow(); return; }
        if (showing && time >= enterSeconds) enabled = false;   // dinlenme hâli: konuşma bitene kadar kare işi yok
    }

    private void Animate()
    {
        if (card == null) return;
        if (showing)
        {
            float t = enterSeconds > 0f ? Mathf.Clamp01(time / enterSeconds) : 1f;
            float ease = 1f - (1f - t) * (1f - t) * (1f - t);
            // Taşan boy: %70'te en büyük, sonra yerine oturur.
            float scale = t < .7f ? Mathf.Lerp(.55f, overshoot, t / .7f) : Mathf.Lerp(overshoot, 1f, (t - .7f) / .3f);
            card.anchoredPosition = rest + new Vector2(0f, -rise * (1f - ease));
            card.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(startAngle, restAngle, ease));
            card.localScale = new Vector3(scale, scale, 1f);
            if (group != null) group.alpha = Mathf.Clamp01(t * 4f);
        }
        else if (exiting)
        {
            float e = exitSeconds > 0f ? Mathf.Clamp01(time / exitSeconds) : 1f;
            card.anchoredPosition = rest + new Vector2(0f, -rise * .6f * e);
            float scale = 1f - .08f * e;
            card.localScale = new Vector3(scale, scale, 1f);
            if (group != null) group.alpha = 1f - e;
        }
    }
}
