using UnityEngine;

// Tasarım ölçüsünde kurulmuş bir arayüz bloğunu (target), bu nesnenin alanı küçükse orantılı küçülterek sığdırır (29 Kasım 2026,
// seçim ekranı: MenuScene tuvali genişliğe göre ölçekli; 21:9'da tuval yalnız ~810 birim yüksek, 1080'lik tasarım taşıyordu).
// Bu bileşen alanı tuvalle birlikte değişen nesnede durur (ör. tam ekran panel kökü); hedef ortalanmış sabit boyutlu içerik kutusudur.
// Büyütmez (alan büyükse 1). Yalnız boyut değişince çalışır (karede değil); editörde de aynı sonucu gösterir.
// Tasarım ölçüsü ve kenar payı Inspector'dan.
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public sealed class UIFitScale : MonoBehaviour
{
    [Tooltip("Ölçeklenen içerik kutusu (ortalanmış, tasarım ölçüsünde).")]
    public RectTransform target;
    [Tooltip("İçeriğin tasarlandığı ölçü (birim).")]
    public Vector2 designSize = new(1920f, 1080f);
    [Tooltip("Kenarlarda bırakılacak pay (birim).")]
    public Vector2 margin = Vector2.zero;

    public float CurrentScale { get; private set; } = 1f;

    private void OnEnable() => Apply();
    private void OnRectTransformDimensionsChange() => Apply();
#if UNITY_EDITOR
    private void OnValidate() => Apply();
#endif

    public void Apply()
    {
        if (target == null || designSize.x <= 0f || designSize.y <= 0f) return;
        Vector2 room = ((RectTransform)transform).rect.size - margin * 2f;
        if (room.x <= 0f || room.y <= 0f) return;
        float scale = Mathf.Min(1f, room.x / designSize.x, room.y / designSize.y);
        CurrentScale = scale;
        if (!Mathf.Approximately(target.localScale.x, scale) || !Mathf.Approximately(target.localScale.y, scale))
            target.localScale = new Vector3(scale, scale, 1f);
    }
}
