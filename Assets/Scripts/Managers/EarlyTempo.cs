using System.Collections.Generic;
using UnityEngine;

// Erken tempo denemesinin (EarlyTempoSO) TEK okuma yolu. Denge setinde erken tempo verisi yoksa her fonksiyon girdisini aynen
// döndürür: güncel profil ve eski profiller birebir eski davranıştadır. Oynanış kancaları:
//   - PlantSpawner: üretim aralığı / SpawnSpeed (round'a göre, kol 1)
//   - PlantResource, HarvestScoreManager: hasat başına kaynak, XP ve skor × HarvestValue, kesirli kalan taşınır (kol 1)
//   - RoundManager.TickRound: bereket anı (kol 5)
//   - PlayerController: saldırı aralığı ve vuruş başı doğrudan hasar (kol 4, ritim)
//   - PlantJuice: olgunluk kıpırdaması (kol 6, yalnız görsel)
// Kesirli kalanlar run başında sıfırlanır (RunPower.Reset).
public static class EarlyTempo
{
    private static EarlyTempoSO validated;
    private static string validationError;
    private static readonly double[] resourceCarry = new double[3];
    private static double scoreCarry, xpCarry;
    private static int bountyFiredRound;
    private static readonly List<PlantSpawner> spawnerBuffer = new();

    // Ölçüm ve test: son bereket anında filizlenen bitki sayısı ve anın round'u (0: bu run'da olmadı).
    public static int LastBountySprouts { get; private set; }
    public static int BountyFiredRound => bountyFiredRound;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        System.Array.Clear(resourceCarry, 0, resourceCarry.Length);
        scoreCarry = xpCarry = 0d;
        bountyFiredRound = 0;
        LastBountySprouts = 0;
    }

    // Aktif run'ın erken tempo verisi (yoksa ya da geçersizse null).
    public static EarlyTempoSO Active
    {
        get
        {
            RunBalanceSO balance = RunBalanceSO.Active;
            EarlyTempoSO data = balance != null ? balance.earlyTempo : null;
            if (data == null) return null;
            if (data != validated)
            {
                validated = data;
                validationError = data.Validate();
                if (validationError != null) Debug.LogError($"Erken tempo verisi '{data.name}' geçersiz, uygulanmıyor: {validationError}", data);
            }
            return validationError == null ? data : null;
        }
    }

    private static int Round => RoundManager.Instance != null ? Mathf.Max(1, RoundManager.Instance.CurrentRound) : 1;

    // ---------------------------------------------------------------- kol 1: arz
    public static float SpawnSpeed
    {
        get { EarlyTempoSO data = Active; return data != null ? Mathf.Max(0.05f, data.For(Round).spawnSpeed) : 1f; }
    }

    public static float HarvestValue
    {
        get { EarlyTempoSO data = Active; return data != null ? Mathf.Max(0f, data.For(Round).harvestValue) : 1f; }
    }

    // Kesirli kalan kanal başına taşınır: Common'ın 1 altını × 0,6 da round toplamında 0,6 olarak ödenir.
    private static int Carry(ref double carry, int amount, float value)
    {
        carry += amount * (double)value;
        double whole = System.Math.Floor(carry + 1e-9);
        if (whole > int.MaxValue) whole = int.MaxValue;
        carry -= whole;
        return (int)whole;
    }

    public static int ScaleResource(ResourceType type, int amount)
    {
        if (amount <= 0) return amount;
        float value = HarvestValue;
        if (value == 1f) return amount;
        int index = (int)type;
        if (index < 0 || index >= resourceCarry.Length) return amount;
        return Carry(ref resourceCarry[index], amount, value);
    }

    public static int ScaleScore(int award)
    {
        if (award <= 0) return award;
        float value = HarvestValue;
        return value == 1f ? award : Carry(ref scoreCarry, award, value);
    }

    public static double ScaleXp(double xp)
    {
        if (!(xp > 0d)) return xp;
        float value = HarvestValue;
        if (value == 1f) return xp;
        xpCarry += xp * value;
        double whole = System.Math.Floor(xpCarry + 1e-9);
        xpCarry -= whole;
        return whole;
    }

    // ---------------------------------------------------------------- kol 4: ritim
    // Stat aralığı → gerçek aralık. Geç aralık ve altı aynen kalır; üstü üstel bir eğriyle sıkıştırılır:
    // stat = başlangıç stat'ı → başlangıç aralığı; stat = geç aralık → geç aralık (sürekli, monoton).
    public static float RhythmInterval(float statInterval)
    {
        EarlyTempoSO data = Active;
        return data != null && data.rhythm ? Map(data, statInterval) : statInterval;
    }

    // Vuruş başı doğrudan hasar çarpanı: saniyelik hasar stat'ın verdiğiyle aynı kalsın (gerçek aralık / stat aralığı).
    public static float RhythmDamageScale(float statInterval)
    {
        EarlyTempoSO data = Active;
        if (data == null || !data.rhythm || !(statInterval > 0f)) return 1f;
        return Map(data, statInterval) / statInterval;
    }

    public static float Map(EarlyTempoSO data, float statInterval)
    {
        float late = data.rhythmLateInterval;
        if (!(statInterval > late)) return statInterval;
        float power = Mathf.Log(data.rhythmStartInterval / late) / Mathf.Log(data.rhythmStatInterval / late);
        return late * Mathf.Pow(statInterval / late, power);
    }

    // ---------------------------------------------------------------- kol 5: bereket anı
    // RoundManager her round karesinde çağırır (round başından geçen oyun saniyesi, bu karenin öncesi ve sonrası).
    public static void TickRound(int round, float elapsedBefore, float elapsedAfter)
    {
        if (bountyFiredRound != 0) return;
        EarlyTempoSO data = Active;
        if (data == null || data.bountyRound <= 0 || round != data.bountyRound) return;
        if (elapsedAfter < data.bountySecond || elapsedBefore > data.bountySecond) return;
        bountyFiredRound = round;
        spawnerBuffer.Clear();
        foreach (PlantSpawner spawner in PlantSpawner.Active) spawnerBuffer.Add(spawner);
        int sprouts = 0;
        for (int i = 0; i < spawnerBuffer.Count; i++)
            if (spawnerBuffer[i] != null && spawnerBuffer[i].TryReviveNow()) sprouts++;
        spawnerBuffer.Clear();
        LastBountySprouts = sprouts;
        if (sprouts > 0) FeelAudio.Play(FeelSound.Shimmer, 0.8f);
    }

    // ---------------------------------------------------------------- kol 6: olgunluk kıpırdaması
    public static PlantRipeWiggleSO RipeWiggle
    {
        get { EarlyTempoSO data = Active; return data != null ? data.ripeWiggle : null; }
    }
}
