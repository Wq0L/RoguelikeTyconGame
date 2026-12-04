using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Olgunluk kıpırdaması (Erken Tempo V1, kol 6) için editör önizlemesi: asset seçilince Inspector'ın altındaki önizleme panosunda
// üç komşu hücrede bekleyen bitki gösterilir; oyun gibi bekleyiş sıfırdan başlar, kıpırdama gecikir, sonra büyür. Play gerekmez.
// - Hareket oyunla AYNI hesaptır: PlantRipeWiggleSO.Evaluate + PlantJuice.WigglePose + PlantJuice.FindVisualRoot / FindUpAxis.
// - Önizleme ayrı bir önizleme sahnesinde kurulur (PreviewRenderUtility): açık sahneye, prefab'a ya da oyun yöneticilerine
//   dokunmaz, kayıt yapmaz. Inspector kapanınca temizlenir; yeniden açmak nesne çoğaltmaz (önceki kurulum silinir).
// - Ayarlar Inspector'dan düzenlenir; önizleme değişikliği anında gösterir.
[CustomEditor(typeof(PlantRipeWiggleSO))]
public sealed class PlantRipeWiggleEditor : Editor
{
    private const int Count = 3;
    private const float CellSize = 2f;

    private PreviewRenderUtility preview;
    private GameObject builtFrom;
    private readonly List<Item> items = new();
    private Bounds bounds;
    private bool playing = true;
    private float scrubAge = 3f;
    private double loopStart;

    private sealed class Item
    {
        public Transform root, visual;
        public Quaternion restRotation;
        public Vector3 restScale;
        public int upAxis;
        public float phase;
    }

    // Test aracı (EarlyTempoVerification): önizleme sahnesindeki bitki sayısı.
    public int PreviewInstanceCount => items.Count;

    private void OnEnable() => loopStart = EditorApplication.timeSinceStartup;

    private void OnDisable() => Cleanup();

    private void Cleanup()
    {
        items.Clear();
        builtFrom = null;
        if (preview != null) { preview.Cleanup(); preview = null; }
    }

    public override bool HasPreviewGUI() => true;
    public override GUIContent GetPreviewTitle() => new GUIContent("Olgunluk kıpırdaması");
    public override bool RequiresConstantRepaint() => playing;

    public override void OnPreviewSettings()
    {
        playing = GUILayout.Toggle(playing, playing ? "Durdur" : "Oynat", EditorStyles.toolbarButton);
        if (!playing) scrubAge = GUILayout.HorizontalSlider(scrubAge, 0f, LoopSeconds, GUILayout.Width(90f));
    }

    private PlantRipeWiggleSO Data => (PlantRipeWiggleSO)target;

    // Bekleyişin bir turu: gecikme + büyüme + üç atak; sonra bitki "yeniden doğar" ve bekleyiş sıfırlanır.
    private float LoopSeconds => Data.startDelay + Data.rampSeconds + Data.burstPeriod * 3f;

    // Önizlenecek bitki: asset'teki önizleme prefab'ı, yoksa ilk Common bitkinin prefab'ı.
    public static GameObject DefaultPlant(PlantRipeWiggleSO data)
    {
        if (data != null && data.previewPlant != null) return data.previewPlant;
        foreach (string guid in AssetDatabase.FindAssets("t:PlantSO", new[] { "Assets/ScriptableObjects/Plants" }))
        {
            var plant = AssetDatabase.LoadAssetAtPath<PlantSO>(AssetDatabase.GUIDToAssetPath(guid));
            if (plant != null && plant.prefab != null && plant.rarity == PlantRarity.Common) return plant.prefab;
        }
        return null;
    }

    private bool Build()
    {
        GameObject source = DefaultPlant(Data);
        if (source == null) return false;
        if (preview != null && builtFrom == source && items.Count == Count) return true;
        Cleanup();
        preview = new PreviewRenderUtility();
        preview.camera.fieldOfView = 30f;
        preview.camera.nearClipPlane = 0.05f;
        preview.camera.farClipPlane = 200f;
        preview.camera.clearFlags = CameraClearFlags.SolidColor;
        preview.camera.backgroundColor = new Color(0.16f, 0.18f, 0.22f, 1f);
        preview.lights[0].intensity = 1.2f;
        preview.lights[0].transform.rotation = Quaternion.Euler(45f, 35f, 0f);
        preview.ambientColor = new Color(0.45f, 0.45f, 0.5f);
        bool any = false;
        for (int i = 0; i < Count; i++)
        {
            GameObject go = preview.InstantiatePrefabInScene(source);
            go.transform.position = new Vector3((i - 1) * CellSize, 0f, 0f);
            Transform visual = PlantJuice.FindVisualRoot(go.transform);
            items.Add(new Item
            {
                root = go.transform, visual = visual, restRotation = visual.localRotation, restScale = visual.localScale,
                upAxis = PlantJuice.FindUpAxis(visual), phase = PlantRipeWiggleSO.PhaseOf(go.transform.position),
            });
            foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true))
            {
                if (r.name == "Rarity Aura") { r.enabled = false; continue; }
                if (!any) { bounds = r.bounds; any = true; } else bounds.Encapsulate(r.bounds);
            }
        }
        builtFrom = source;
        if (!any) bounds = new Bounds(Vector3.zero, Vector3.one * 2f);
        return true;
    }

    // Verilen bekleme süresinde üç bitkinin pozunu kurar (oyunun hesabı). Test aracı da bunu kullanır.
    public void Pose(float age)
    {
        foreach (Item item in items)
        {
            Data.Evaluate(age, item.phase, out float angle, out float squash);
            PlantJuice.WigglePose(item.root, item.visual, item.restRotation, item.restScale, item.upAxis, angle, squash);
        }
    }

    public float CurrentAge => playing ? (float)((EditorApplication.timeSinceStartup - loopStart) % LoopSeconds) : scrubAge;

    public override void OnInteractivePreviewGUI(Rect rect, GUIStyle background)
    {
        if (Event.current.type != EventType.Repaint) return;
        if (!Build())
        {
            EditorGUI.DropShadowLabel(rect, "Önizleme için bir bitki prefab'ı seçin (Önizleme Bitkisi).");
            return;
        }
        float age = CurrentAge;
        Pose(age);
        Render(rect, background);
        var label = new Rect(rect.x + 6f, rect.yMax - 22f, rect.width - 12f, 18f);
        EditorGUI.DropShadowLabel(label, $"bekleme {age:0.0} sn  ·  kıpırdama {(age < Data.startDelay ? "başlamadı" : "açık")}");
    }

    private void Render(Rect rect, GUIStyle background)
    {
        preview.BeginPreview(rect, background);
        Camera cam = preview.camera;
        float size = Mathf.Max(bounds.extents.magnitude, 0.5f);
        Vector3 center = bounds.center;
        cam.transform.position = center + new Vector3(0f, size * 0.9f, -size * 3.2f);
        cam.transform.LookAt(center);
        cam.Render();
        preview.EndAndDrawPreview(rect);
    }

    // Test aracı: önizlemeyi verilen boyutta bir doku olarak çizer (batch doğrulamada PNG'ye yazılır).
    public Texture RenderStatic(float age, int width, int height)
    {
        if (!Build()) return null;
        Pose(age);
        var rect = new Rect(0f, 0f, width, height);
        preview.BeginStaticPreview(rect);
        Camera cam = preview.camera;
        float size = Mathf.Max(bounds.extents.magnitude, 0.5f);
        cam.transform.position = bounds.center + new Vector3(0f, size * 0.9f, -size * 3.2f);
        cam.transform.LookAt(bounds.center);
        cam.Render();
        return preview.EndStaticPreview();
    }
}
