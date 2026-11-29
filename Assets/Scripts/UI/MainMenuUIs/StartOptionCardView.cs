using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Seçim ekranının tek kartı: çiftçi kartı ya da tırpan plakası (29 Kasım 2026). Görünüş prefab'da
// (Assets/Resources/UI/StartSelection/, kurulum: Tools > Comic UI > Seçim Ekranı); yerleşim, font, sprite ve renkler orada düzenlenir.
// Kod yalnız veriyi yazar, duruma göre (açık / seçili / kilitli / henüz yok) renk, örtü, damga ve halkayı açar, seçilince küçük bir
// zıplama oynatır. Fareyle üstüne gelince nefes alma kökteki ComicHoverMotion'da (yalnız hover'da).
public sealed class StartOptionCardView : MonoBehaviour
{
    public enum State { Open, Selected, Locked, ComingSoon }

    // Alan adları testlerle ortak (StartLoadoutVerification): option, button, lockCover, effects, lockText, footer.
    [NonSerialized] public StartOptionSO option;
    public Button button;
    [Tooltip("Görsellerin kökü: seçim büyümesi ve zıplaması burada (kökteki hover hareketiyle çakışmaz).")]
    public RectTransform body;
    public Graphic paper, header;
    public Image icon;
    public TextMeshProUGUI title, style, effects, footer, lockText;
    public GameObject lockCover, stamp, ring;
    [Tooltip("Türkçe büyük harf (i → İ) uygulanacak Bungee yazıları. Ayar serileşmez; kart kopyalanınca da burada yeniden uygulanır.")]
    public TMP_Text[] capsTexts = new TMP_Text[0];
    [Tooltip("Etki yazısının alanı: açık kartta, kilitli kartta (kilit bandının üstünde biter) ve \"henüz yok\" kartında (damganın üstünde " +
             "biter). Görünmez işaret kutuları; prefab'da düzenlenir. Boşsa açık alan kullanılır.")]
    public RectTransform effectsOpenArea, effectsLockedArea, effectsComingSoonArea;

    private Action<StartOptionCardView> clicked;
    private Coroutine punch;
    private float restScale = 1f;

    public State Current { get; private set; }

    public void Bind(Action<StartOptionCardView> onClick)
    {
        clicked = onClick;
        if (button != null)
        {
            button.onClick.RemoveListener(Click);
            button.onClick.AddListener(Click);
        }
        ApplyCaps();
    }

    public void ApplyCaps()
    {
        foreach (TMP_Text text in capsTexts)
            if (text != null) text.textPreprocessor = ComicKit.TurkishCaps.Instance;
    }

    private void Click() => clicked?.Invoke(this);

    // Kartın bütün görünür durumu tek yerden: yazı, ikon, renkler, örtü / damga / halka, düğmenin açıklığı.
    public void Show(StartOptionSO data, State state, string effectsText, string lockLine, StartSelectionPanelUI.CardColors c)
    {
        option = data;
        Current = state;
        if (title != null) title.text = data != null ? data.DisplayName : "";
        if (style != null) style.text = data != null ? data.Playstyle : "";
        if (effects != null) effects.text = effectsText ?? "";
        if (icon != null)
        {
            icon.sprite = data != null ? data.icon : null;
            icon.enabled = icon.sprite != null;
        }
        bool pickable = state == State.Open || state == State.Selected;
        if (button != null) button.interactable = pickable;
        RectTransform area = state == State.Locked && effectsLockedArea != null ? effectsLockedArea
            : state == State.ComingSoon && effectsComingSoonArea != null ? effectsComingSoonArea : effectsOpenArea;
        if (effects != null && area != null)
        {
            RectTransform e = effects.rectTransform;
            e.anchorMin = area.anchorMin; e.anchorMax = area.anchorMax; e.pivot = area.pivot;
            e.anchoredPosition = area.anchoredPosition; e.sizeDelta = area.sizeDelta;
        }
        if (lockCover != null) lockCover.SetActive(state == State.Locked);
        if (lockText != null) lockText.text = state == State.Locked ? lockLine ?? "" : "";
        if (stamp != null) stamp.SetActive(state == State.ComingSoon);
        if (ring != null) ring.SetActive(state == State.Selected);
        if (paper != null)
            paper.color = state switch
            {
                State.Selected => c.selectedPaper,
                State.Locked => c.lockedPaper,
                State.ComingSoon => c.comingSoonPaper,
                _ => c.openPaper
            };
        if (header != null) header.color = state == State.Selected ? c.selectedHeader : c.openHeader;
        if (footer != null)
        {
            footer.text = state == State.Selected ? GameText.Get("ui.start.selected")
                : state == State.Open ? GameText.Get("ui.start.click_to_select") : "";
            footer.color = state == State.Selected ? c.selectedFooter : c.openFooter;
        }
        restScale = state == State.Selected ? c.selectedScale : 1f;
        if (punch == null && body != null) body.localScale = Vector3.one * restScale;
    }

    // Seçim anı: kart kısa bir an büyüyüp seçili boyuna oturur (ölçeksiz zaman; oyun dururken de).
    public void Punch(float peak, float duration)
    {
        if (body == null || !isActiveAndEnabled) return;
        if (punch != null) StopCoroutine(punch);
        punch = StartCoroutine(PunchRoutine(peak, Mathf.Max(.05f, duration)));
    }

    private IEnumerator PunchRoutine(float peak, float duration)
    {
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            float u = t / duration;
            body.localScale = Vector3.one * (Mathf.Lerp(1f, restScale, u) + peak * Mathf.Sin(Mathf.PI * u));
            yield return null;
        }
        body.localScale = Vector3.one * restScale;
        punch = null;
    }

    private void OnDisable()
    {
        if (punch != null) StopCoroutine(punch);
        punch = null;
        if (body != null) body.localScale = Vector3.one * restScale;
    }
}
