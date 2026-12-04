using UnityEngine;

// Bitkinin görsel esnekliği: topraktan esneyerek fırlama (spawn) ve her vuruşta ezilip yaylanarak geri gelme.
// Sadece görsel modelin ölçeğine (ve olgunluk kıpırdamasında dönüşüne) dokunur; root, collider ve aura değişmez. Oyun zamanıyla
// çalışır (dünya donunca durur). Boştayken Update kapalıdır: yüzlerce bitkide maliyet yok.
// Erken tempo denemesi (kol 6): profilin erken tempo verisi bir olgunluk kıpırdaması gösteriyorsa, biçilmeyi bekleyen bitki
// beklediği süreyle büyüyen kısa sarsılma atakları yapar (hesap PlantRipeWiggleSO.Evaluate'te; editör önizlemesiyle aynı).
// Bu durumda Update bitki yaşadıkça açık kalır; karede bellek ayırmaz, nesne oluşturmaz.
[DisallowMultipleComponent]
public sealed class PlantJuice : MonoBehaviour
{
    private const float SpawnDuration = 0.42f;
    private const float HitDuration = 0.32f;

    private Transform visual;
    private Vector3 rest;
    private Quaternion restRotation;
    private int upAxis = 1;
    private PlantHealth health;
    private float spawnStart, hitStart, hitStrength;
    private bool spawning, hitting;
    // Olgunluk kıpırdaması: ayar (yoksa kapalı), bekleyişin başladığı an (doğuş ya da son vuruş), hücreye bağlı sabit faz.
    private PlantRipeWiggleSO wiggle;
    private float waitStart, wigglePhase;
    private bool posed;
    private static readonly Vector3 WiggleAxis = Vector3.forward;

    // Test ve ölçüm: bu bitkide kıpırdama açık mı.
    public bool WiggleActive => wiggle != null;

    // Bitki aktif edildikten sonra, aura eklenmeden önce çağrılmalı (görsel model doğru bulunsun).
    public static PlantJuice Attach(GameObject plant)
    {
        if (!plant.TryGetComponent(out PlantJuice juice)) juice = plant.AddComponent<PlantJuice>();
        return juice;
    }

    private void Awake()
    {
        visual = FindVisualRoot(transform);
        rest = visual.localScale;
        restRotation = visual.localRotation;
        upAxis = FindUpAxis(visual);
        if (TryGetComponent(out health)) health.OnDamaged += Hit;
        enabled = false;
    }

    private void OnDestroy()
    {
        if (health != null) health.OnDamaged -= Hit;
    }

    // Model renderer'ını içeren en üst çocuk: çok parçalı modellerde hepsi birlikte esner.
    // Editör önizlemesi de aynı modeli bulur (PlantRipeWiggleEditor).
    public static Transform FindVisualRoot(Transform root)
    {
        foreach (Renderer candidate in root.GetComponentsInChildren<Renderer>(true))
        {
            Transform node = candidate.transform;
            if (node.name == "Rarity Aura") continue;
            if (node == root) return root;
            while (node.parent != root) node = node.parent;
            return node;
        }
        return root;
    }

    // Modelin hangi yerel ekseni dünyada yukarı bakıyor (FBX'ler çoğu zaman döndürülmüş gelir).
    public static int FindUpAxis(Transform node)
    {
        float x = Mathf.Abs(Vector3.Dot(node.right, Vector3.up));
        float y = Mathf.Abs(Vector3.Dot(node.up, Vector3.up));
        float z = Mathf.Abs(Vector3.Dot(node.forward, Vector3.up));
        return y >= x && y >= z ? 1 : x >= z ? 0 : 2;
    }

    public void PlaySpawn()
    {
        spawning = true;
        spawnStart = Time.time;
        // Kıpırdama ayarı doğuşta bir kez okunur (karede profil araması yok); faz hücreye bağlıdır (Random yok).
        wiggle = EarlyTempo.RipeWiggle;
        waitStart = Time.time;
        wigglePhase = wiggle != null ? PlantRipeWiggleSO.PhaseOf(transform.position) : 0f;
        Apply(0.05f, 0.05f); // ilk karede tam boy görünmesin
        enabled = true;
    }

    private void Hit(bool crit)
    {
        hitting = true;
        hitStart = Time.time;
        waitStart = Time.time;   // vurulan bitkinin bekleyişi yeniden başlar
        hitStrength = crit ? 1.45f : 1f;
        enabled = true;
    }

    // Görsel şok (ör. yakına düşen meteor): hasar yok. 'delay' sonra aynı sönümlü yayla ezilir; uzaktakiler geç ve az esner,
    // böylece halka çizmeden yayılan bir dalga okunur. Devam eden daha güçlü bir esnemeyi bastırmaz.
    public void Shock(float strength, float delay)
    {
        if (strength <= 0f || (hitting && hitStrength >= strength && Time.time >= hitStart)) return;
        hitting = true;
        hitStart = Time.time + Mathf.Max(0f, delay);
        hitStrength = strength;
        enabled = true;
    }

    private void Update()
    {
        float vertical = 1f, horizontal = 1f;
        if (spawning)
        {
            float t = (Time.time - spawnStart) / SpawnDuration;
            if (t >= 1f) spawning = false;
            else
            {
                // Hızla büyür, önce uzar sonra ezilir, yerine oturur.
                float grow = OutBack(t);
                float wobble = Mathf.Sin(t * Mathf.PI * 2.4f) * (1f - t) * 0.22f;
                vertical *= grow * (1f + wobble);
                horizontal *= grow * (1f - wobble * 0.55f);
            }
        }
        if (hitting)
        {
            float t = (Time.time - hitStart) / HitDuration;
            if (t < 0f) { }   // gecikmeli şok henüz başlamadı
            else if (t >= 1f) hitting = false;
            else
            {
                // Sönümlü yay: ezilir (alçalıp genişler), sonra hafifçe uzayarak durulur.
                float spring = Mathf.Exp(-t * 6f) * Mathf.Cos(t * 21f) * hitStrength;
                vertical *= 1f - 0.2f * spring;
                horizontal *= 1f + 0.12f * spring;
            }
        }

        if (wiggle == null)
        {
            // Eski yol (kıpırdama kapalı): aynen.
            Apply(vertical, horizontal);
            if (!spawning && !hitting)
            {
                visual.localScale = rest;
                enabled = false;
            }
            return;
        }

        // Olgunluk kıpırdaması: yalnız doğuş ve vuruş hareketi bitmişken. Atak arası nötr pozda transform'a yazılmaz.
        if (spawning || hitting)
        {
            if (posed) visual.localRotation = restRotation;
            Apply(vertical, horizontal);
            posed = true;
            return;
        }
        wiggle.Evaluate(Time.time - waitStart, wigglePhase, out float angle, out float squash);
        bool moving = angle != 0f || squash != 0f;
        if (moving || posed) WigglePose(transform, visual, restRotation, rest, upAxis, angle, squash);
        posed = moving;
    }

    // Kıpırdama pozu (dönüş + dikey ezilme). Oyun ve editör önizlemesi (PlantRipeWiggleEditor) aynı hesabı kullanır.
    public static void WigglePose(Transform root, Transform visual, Quaternion restRotation, Vector3 restScale, int upAxis, float angle, float squash)
    {
        visual.localRotation = angle != 0f ? Quaternion.AngleAxis(angle, root.InverseTransformDirection(WiggleAxis)) * restRotation : restRotation;
        Vector3 scale = restScale * (1f + squash * 0.5f);
        scale[upAxis] = restScale[upAxis] * (1f - squash);
        visual.localScale = scale;
    }

    private void Apply(float vertical, float horizontal)
    {
        Vector3 scale = rest * horizontal;
        scale[upAxis] = rest[upAxis] * vertical;
        visual.localScale = scale;
    }

    private static float OutBack(float k)
    {
        const float c1 = 1.9f, c3 = c1 + 1f;
        float x = k - 1f;
        return 1f + c3 * x * x * x + c1 * x * x;
    }

    // Havuza dönerken veya bileşen kapanırken daima dinlenme ölçeğine döner.
    private void OnDisable()
    {
        spawning = hitting = false;
        wiggle = null;
        posed = false;
        if (visual != null)
        {
            visual.localScale = rest;
            visual.localRotation = restRotation;
        }
    }
}
