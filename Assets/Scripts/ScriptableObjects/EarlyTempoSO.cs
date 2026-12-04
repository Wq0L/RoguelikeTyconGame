using System;
using System.Collections.Generic;
using UnityEngine;

// Erken tempo denemesi (Erken Tempo V1, Aralık 2026). Denge seti (RunBalanceSO.earlyTempo) bu asset'i gösterirse oyun erken
// round'larda burada yazanı uygular; göstermezse (güncel profil ve eski profiller) hiçbir şey değişmez. Kodun tek okuma yolu
// EarlyTempo sınıfıdır. Sayılar Tools/Balance/ErkenTempoV1 üreticisinden gelir; Inspector'da değiştirilirse sonraki üretim durur.
[CreateAssetMenu(menuName = "ClickerGame/Early Tempo", fileName = "EarlyTempo")]
public sealed class EarlyTempoSO : ScriptableObject
{
    // Bir round'un desteği. Tabloda olmayan round ×1 / ×1'dir (destek yok).
    [Serializable]
    public struct RoundSupport
    {
        [Min(1)] public int round;
        [Tooltip("Bitki üretim hızı çarpanı: üretim aralığı bu sayıya bölünür (2 = iki kat sık bitki). 1: değişmez.")]
        [Min(0.05f)] public float spawnSpeed;
        [Tooltip("Hasat başına değer çarpanı: kaynak, Harvest Score ve XP bununla çarpılır, kesirli kalan taşınır (round geliri aynı " +
                 "kalsın diye daha çok bitkiye bölünür). 1: değişmez.")]
        [Min(0f)] public float harvestValue;
    }

    [Header("Kol 1 · Arz (güç nötr)")]
    [Tooltip("Round başına üretim hızı ve hasat değeri. Destek R10'a kadar azalır; R10'dan sonra satır yazılmaz.")]
    public List<RoundSupport> rounds = new();

    [Header("Kol 5 · Bereket anı (bir kez, deterministik)")]
    [Tooltip("Bu round'da (0: kapalı) round başından bu kadar oyun saniyesi sonra bütün BOŞ üretim noktaları normal doğuş yoluyla " +
             "aynı anda filizlenir. Yazı yok: yalnız bitkilerin doğuş hareketi ve tek bir ses.")]
    [Min(0)] public int bountyRound;
    [Min(0f)] public float bountySecond = 12f;

    [Header("Kol 4 · Vuruş ritmi (aynı saniyelik hasar, sık vuruş)")]
    [Tooltip("Açık: saldırı aralığı stat'ı aşağıdaki eğriyle kısaltılır ve vuruş başı doğrudan hasar aynı oranda küçülür (saniyelik " +
             "hasar her stat değerinde aynı kalır). Davranış hasarı değişmez.")]
    public bool rhythm;
    [Tooltip("Run başındaki saldırı aralığı stat'ı (sn). Bu değer 'başlangıç ritmi'ne eşlenir.")]
    [Min(0.1f)] public float rhythmStatInterval = 3f;
    [Tooltip("Run başında gerçekte kullanılan aralık (sn).")]
    [Min(0.1f)] public float rhythmStartInterval = 1.5f;
    [Tooltip("Bu aralık ve altında eğri etkisizdir (geç oyunun ritmi bugünküyle aynı kalır).")]
    [Min(0.1f)] public float rhythmLateInterval = 0.9f;

    [Header("Kol 6 · Olgunluk kıpırdaması (yalnız görsel)")]
    [Tooltip("Dolu ise biçilmeyi bekleyen bitki, beklediği süreyle büyüyen küçük bir kıpırdama yapar. Boş: kapalı.")]
    public PlantRipeWiggleSO ripeWiggle;

    // Round'un satırı (yoksa nötr satır).
    public RoundSupport For(int round)
    {
        if (rounds != null)
            for (int i = 0; i < rounds.Count; i++)
                if (rounds[i].round == round) return rounds[i];
        return new RoundSupport { round = round, spawnSpeed = 1f, harvestValue = 1f };
    }

    // null: geçerli. Geçersiz veri düzeltilmez; EarlyTempo uygulamaz ve hatayı bir kez yazar.
    public string Validate()
    {
        var seen = new HashSet<int>();
        if (rounds != null)
            foreach (RoundSupport row in rounds)
            {
                if (row.round < 1) return $"round {row.round}: 1 ya da büyük olmalı";
                if (!seen.Add(row.round)) return $"round {row.round} iki kez yazılmış";
                if (!(row.spawnSpeed >= 0.05f && row.spawnSpeed <= 20f)) return $"R{row.round} üretim hızı {row.spawnSpeed}: 0,05–20 arasında olmalı";
                if (!(row.harvestValue >= 0f && row.harvestValue <= 20f)) return $"R{row.round} hasat değeri {row.harvestValue}: 0–20 arasında olmalı";
            }
        if (rhythm)
        {
            if (!(rhythmLateInterval > 0f && rhythmStartInterval >= rhythmLateInterval && rhythmStatInterval > rhythmLateInterval))
                return "ritim eğrisi: geç aralık < başlangıç stat'ı ve geç aralık ≤ başlangıç aralığı olmalı";
        }
        if (bountyRound > 0 && !(bountySecond >= 0f && bountySecond < 120f)) return $"bereket anı saniyesi {bountySecond} geçersiz";
        return null;
    }
}
