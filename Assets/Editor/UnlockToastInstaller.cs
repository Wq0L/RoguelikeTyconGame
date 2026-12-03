using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Oyun içi açılış kartı kurulum ve önizleme aracı (30 Kasım 2026; AGENTS.md editörde düzenleme kuralı).
//   Tools > Comic UI > Açılış Kartı: Kur - Güncelle          prefab yoksa kurar; varsa düzenine dokunmaz, yalnız önizlemeyi yeniler
//   Tools > Comic UI > Açılış Kartı: Prefab'ı Sıfırdan Kur    (onay ister) prefab'ı bu dosyadaki ilk tasarımla yeniden yazar
// Prefab: Assets/Resources/UI/Unlock/UnlockToast.prefab (UnlockToastUI). Kendi ekran kaplaması (1920×1080 referans, Eri'nin konuşma
// kutusuyla aynı ölçek); kart sol altta, Eri'nin küçük kutusunun üstünde. Görünüş run sonundaki açılış kartının dili: krem kart,
// altın kare yuvada portre, üst kenardan taşan altın etiket ("YENİ ÇİFTÇİ!"), ad. Prefab açılınca örnek bir seçenekle dolu görünür
// (önizleme oyunla aynı doldurma yolunu kullanır: UnlockToastUI.PreviewInEditor); oyunda DialogueDirector tek örnek kurar ve doldurur.
// Toplu: Unity -batchmode -projectPath <kök> -executeMethod UnlockToastInstaller.InstallBatch
public static class UnlockToastInstaller
{
    public const string Folder = "Assets/Resources/UI/Unlock";
    public const string PrefabPath = Folder + "/UnlockToast.prefab";
    const string Pack = "Assets/Resources/ComicPack/", Hud = "Assets/Resources/HudKit/";
    const string CatalogPath = "Assets/Resources/StartCatalog.asset";
    const float CardCorners = 2.2f;   // run sonu açılış kartıyla aynı 9-dilim çarpanı
    // Kart (1920×1080 referans): sol alt köşeye yaslı, Eri'nin küçük kutusunun (alt 40 px, Eri'nin kubbesi ~180 px) üstünde.
    static readonly Vector2 CardSize = new(440f, 112f), CardCenter = new(36f + 220f, 214f + 56f);
    static readonly Color Ink = new Color32(54, 39, 54, 255);
    static ComicUITheme theme;

    [MenuItem("Tools/Comic UI/Açılış Kartı: Kur - Güncelle")]
    public static void FromMenu() => Debug.Log(Install(false));

    [MenuItem("Tools/Comic UI/Açılış Kartı: Prefab'ı Sıfırdan Kur")]
    public static void RebuildMenu()
    {
        if (!EditorUtility.DisplayDialog("Açılış kartı", "Prefab bu aracın ilk tasarımıyla yeniden yazılacak; prefab'da elle yapılmış " +
                "düzenlemeler kaybolur. Devam?", "Sıfırdan kur", "Vazgeç")) return;
        Debug.Log(Install(true));
    }

    public static void InstallBatch()
    {
        int code = 0;
        try { Debug.Log("UNLOCK_TOAST_INSTALL\n" + Install(false)); }
        catch (Exception e) { Debug.LogException(e); code = 1; }
        EditorApplication.Exit(code);
    }

    public static string Install(bool rebuild)
    {
        theme = AssetDatabase.LoadAssetAtPath<ComicUITheme>("Assets/Resources/ComicUITheme.asset");
        if (theme == null || theme.displayFont == null) throw new Exception("ComicUITheme / Bungee fontu yok");
        bool exists = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) != null;
        string built = "prefab var (düzenine dokunulmadı)";
        if (!exists || rebuild)
        {
            Build();
            built = exists ? "prefab sıfırdan kuruldu" : "prefab kuruldu";
        }
        return $"açılış kartı: {built}; {Preview()}";
    }

    // Prefab'ı örnek bir seçenekle doldurur (görevle açılan ilk çiftçi): editörde açınca oyundaki gibi görünür.
    static string Preview()
    {
        var catalog = AssetDatabase.LoadAssetAtPath<StartCatalogSO>(CatalogPath);
        StartOptionSO sample = catalog != null
            ? catalog.farmers.Cast<StartOptionSO>().Where(o => o != null && !o.OpenAtStart).OrderBy(o => o.sortOrder).FirstOrDefault()
            : null;
        if (sample == null) return "önizleme yok (katalogda görevli seçenek yok)";
        GameObject contents = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            var toast = contents.GetComponent<UnlockToastUI>();
            if (toast == null) return "önizleme yok (UnlockToastUI yok)";
            toast.PreviewInEditor(sample);
            PrefabUtility.SaveAsPrefabAsset(contents, PrefabPath);
        }
        finally { PrefabUtility.UnloadPrefabContents(contents); }
        return "önizleme: " + sample.id;
    }

    static void Build()
    {
        Directory.CreateDirectory(Folder);
        var root = new GameObject("UnlockToast", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler)) { layer = 5 };
        try
        {
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 58;   // Eri'nin küçük kutusunun (59) hemen altında
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = .5f;

            // Kart: krem içerik kartı (run sonu açılış kartının dili), hafif eğik.
            var card = Sliced("Card", root.transform, Pack + "panel_cream.png", CardSize, CardCorners);
            RectTransform cardRect = card.rectTransform;
            cardRect.anchorMin = cardRect.anchorMax = Vector2.zero;
            cardRect.pivot = new Vector2(.5f, .5f);
            cardRect.anchoredPosition = CardCenter;
            cardRect.localRotation = Quaternion.Euler(0f, 0f, -1.5f);
            var group = card.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = group.interactable = false;

            // Sol: altın kare yuvada portre.
            var slot = Sliced("Slot", cardRect, Pack + "slot_gold.png", new Vector2(88f, 88f), 0f);
            RectTransform slotRect = slot.rectTransform;
            slotRect.anchorMin = slotRect.anchorMax = slotRect.pivot = new Vector2(0f, .5f);
            slotRect.anchoredPosition = new Vector2(14f, 0f);
            var icon = Rect("Icon", slotRect, Vector2.zero).gameObject.AddComponent<Image>();
            Inset(icon.rectTransform, 10f, 10f, 10f, 10f);
            icon.preserveAspect = true;
            icon.raycastTarget = false;

            // Üst kenardan taşan altın etiket (ödül rengi): "YENİ ÇİFTÇİ!" / "YENİ TIRPAN!".
            var tag = Sliced("Tag", cardRect, Hud + "hud_panel_yellow.png", new Vector2(270f, 46f), 0f);
            RectTransform tagRect = tag.rectTransform;
            tagRect.anchorMin = tagRect.anchorMax = tagRect.pivot = new Vector2(0f, 1f);
            tagRect.anchoredPosition = new Vector2(112f, 22f);
            tagRect.localRotation = Quaternion.Euler(0f, 0f, 2f);
            var header = Label("Header", tag.transform, 24f, 12f, true, Color.white, TextAlignmentOptions.Center);
            Inset(header.rectTransform, 18f, 20f, 7f, 5f);

            var name = Label("Name", cardRect, 34f, 14f, false, Ink, TextAlignmentOptions.MidlineLeft);
            Inset(name.rectTransform, 116f, 26f, 12f, 30f);

            var toast = root.AddComponent<UnlockToastUI>();
            var so = new SerializedObject(toast);
            so.FindProperty("card").objectReferenceValue = cardRect;
            so.FindProperty("group").objectReferenceValue = group;
            so.FindProperty("header").objectReferenceValue = header;
            so.FindProperty("nameText").objectReferenceValue = name;
            so.FindProperty("icon").objectReferenceValue = icon;
            so.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }
        finally { Object.DestroyImmediate(root); }
    }

    static RectTransform Rect(string name, Transform parent, Vector2 size)
    {
        var rect = new GameObject(name, typeof(RectTransform)) { layer = 5 }.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.sizeDelta = size;
        return rect;
    }

    // 9-dilim; multiplier 0: dikeyde 1:1 (sprite yüksekliği / hedef yükseklik).
    static Image Sliced(string name, Transform parent, string spritePath, Vector2 size, float multiplier)
    {
        var image = Rect(name, parent, size).gameObject.AddComponent<Image>();
        image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        if (image.sprite == null) throw new Exception("sprite yok: " + spritePath);
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = multiplier > 0f ? multiplier : image.sprite.rect.height / size.y;
        image.raycastTarget = false;
        return image;
    }

    // Bungee (kitin başlık / ad fontu), kutuya göre küçülür, kesilmez.
    static TMP_Text Label(string name, Transform parent, float max, float min, bool outlined, Color color, TextAlignmentOptions alignment)
    {
        var text = Rect(name, parent, Vector2.zero).gameObject.AddComponent<TextMeshProUGUI>();
        text.font = theme.displayFont;
        text.fontSharedMaterial = outlined && theme.displayOutline != null ? theme.displayOutline : theme.displayFont.material;
        text.fontStyle = FontStyles.Normal;
        text.color = color;
        text.fontSize = max;
        text.enableAutoSizing = true;
        text.fontSizeMax = max;
        text.fontSizeMin = min;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Overflow;
        text.extraPadding = true;
        text.raycastTarget = false;
        text.alignment = alignment;
        return text;
    }

    static void Inset(RectTransform rect, float left, float right, float bottom, float top)
    {
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.pivot = new Vector2(.5f, .5f);
        rect.offsetMin = new Vector2(left, bottom); rect.offsetMax = new Vector2(-right, -top);
    }
}
