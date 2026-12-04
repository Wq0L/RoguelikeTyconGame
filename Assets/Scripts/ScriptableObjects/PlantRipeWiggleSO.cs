using UnityEngine;

// Olgunluk kıpırdaması (Erken Tempo V1, kol 6): biçilmeyi bekleyen bitki, beklediği süreyle büyüyen kısa sarsılma atakları yapar.
// Oyuncu bir sonraki hasadın nerede olduğunu görür ve imleci oraya taşır. Yalnız görsel: modelin dönüşü ve ölçeği; kök, collider,
// aura ve oynanış değişmez. Yeni nesne, yazı ya da süs yok. Random yok: atak zamanı hücreye bağlı sabit bir fazdan gelir.
// Hareketin TEK hesabı Evaluate'tir: oyun (PlantJuice) ve editör önizlemesi (Inspector) aynı fonksiyonu ve aynı asset'i kullanır.
[CreateAssetMenu(menuName = "ClickerGame/Plant Ripe Wiggle", fileName = "PlantRipeWiggle")]
public sealed class PlantRipeWiggleSO : ScriptableObject
{
    [Tooltip("Doğuştan ya da son vuruştan sonra kıpırdamanın başlayabileceği bekleme (sn).")]
    [Min(0f)] public float startDelay = 0.8f;
    [Tooltip("Kıpırdamanın sıfırdan tam güce çıkma süresi (sn). Uzun bekleyen bitki daha belirgin kıpırdar.")]
    [Min(0.01f)] public float rampSeconds = 2.5f;
    [Tooltip("Tam güçte en büyük yana yatma açısı (derece).")]
    [Range(0f, 30f)] public float maxAngle = 9f;
    [Tooltip("İki atak arası (sn).")]
    [Min(0.2f)] public float burstPeriod = 1.3f;
    [Tooltip("Bir atağın süresi (sn).")]
    [Min(0.05f)] public float burstDuration = 0.42f;
    [Tooltip("Atak içindeki salınım sayısı (sn başına).")]
    [Min(0.5f)] public float burstFrequency = 7f;
    [Tooltip("Atak sırasında dikey ezilme payı (0,05 = %5).")]
    [Range(0f, 0.2f)] public float squash = 0.045f;
    [Tooltip("Komşu bitkilerin ataklarını kaydırma oranı (0: hepsi aynı anda, 1: periyot boyunca dağılır).")]
    [Range(0f, 1f)] public float phaseSpread = 0.85f;

    // Serileştirme düzeni build'de de aynı kalsın diye #if içine alınmaz; oyun bu alanı okumaz.
    [Header("Yalnız editör önizlemesi (oyuna etkisi yok)")]
    [Tooltip("Inspector önizlemesinde gösterilecek bitki prefab'ı.")]
    public GameObject previewPlant;

    // age: doğuş / son vuruştan beri geçen oyun saniyesi. phase01: bitkiye özgü sabit faz (0–1).
    // angle: yana yatma (derece, işaretli). squashAmount: dikey ezilme (0 = yok).
    public void Evaluate(float age, float phase01, out float angle, out float squashAmount)
    {
        angle = 0f; squashAmount = 0f;
        float active = age - startDelay;
        if (active <= 0f || maxAngle <= 0f) return;
        float strength = Mathf.Clamp01(active / Mathf.Max(0.01f, rampSeconds));
        strength = strength * strength * (3f - 2f * strength);
        float period = Mathf.Max(0.2f, burstPeriod);
        float duration = Mathf.Min(Mathf.Max(0.05f, burstDuration), period);
        // Faz kaydırması yaşa eklenir: komşular sırayla kıpırdar, her bitkinin ilk atağı yine startDelay'den sonradır.
        float local = Mathf.Repeat(active + Mathf.Clamp01(phase01) * phaseSpread * period, period);
        if (local >= duration) return;
        float t = local / duration;
        float envelope = Mathf.Sin(t * Mathf.PI);
        float wave = Mathf.Sin(local * burstFrequency * Mathf.PI * 2f);
        angle = maxAngle * strength * envelope * wave;
        squashAmount = squash * strength * envelope * Mathf.Abs(wave);
    }

    // Hücreye bağlı sabit faz: aynı hücrede doğan bitki her run aynı fazı alır (Random yok).
    public static float PhaseOf(Vector3 position)
    {
        int x = Mathf.RoundToInt(position.x * 2f), z = Mathf.RoundToInt(position.z * 2f);
        uint h = (uint)(x * 73856093) ^ (uint)(z * 19349663);
        h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15;
        return (h & 0xFFFF) / 65535f;
    }
}
