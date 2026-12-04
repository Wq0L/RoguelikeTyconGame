# Erken Tempo V1 · hızlı açılış denemesi

3 Aralık 2026. Kaynak: `reports/Erken oyun tempo hissi.md` ("Bizim oyuna uygulama" ve "Ölçüm ve A/B planı"). Kullanıcı 1–6. kolları
denemeyi onayladı; kararlar ana oturuma bırakıldı.

**Durum:** Kod ve deneme profili yazıldı. Bot ölçümü yapıldı. Kullanıcı Play testi YAPILMADI. Hiçbir şey commit'lenmedi. Güncel profil
(`Run50_GecOyunV1`) ve denge seti (`RunBalance_AlphaDengeV1`) değişmedi.

## Kısa sonuç

- **Önerilen varyant: C** (kol 1 + 2 + 3 + 5 + 6; ritim kapalı). Menüdeki `Run50_ErkenTempoV1` bu varyant.
  - R1 hasat hızı 0,27 → 0,55/sn.
  - İlk kart 90. sn → 30. sn, ilk level 61. sn → 15. sn, ilk alım 45. sn → 30. sn.
  - Round geliri (altın, XP) R1–R10'da tabana göre ±%15; R10 hasat hızı tabanla aynı (0,80 / 0,81).
- **D (ritim) güç nötr DEĞİL:** saniyelik hasar aynı olduğu hâlde hasat R2–R15'te %6–26, gelir %4–36 yüksek, R15'te +2,5 level.
  Daha sık vuruş artık hasarı azaltır ve yeni doğan bitkiye daha erken dokunur. Profilde kapalı; açılacaksa ayrıca dengelenmeli.
- **İmleç:** R1–R2'de imleci oynatmanın getirisi YOK (taban ve C'de aynı): R1'deki dört üretim noktası tek tırpan alanına sığıyor.
  R3'ten sonra getiri büyük: R1–R10 toplam hasatta gezen imleç sabite göre tabanda +%50, C'de +%28.
  Kıpırdama bu durumu değiştiremez (bot görseli görmez); R1'e neden vermek için önerilere bakın.
- **Kota:** R13 kotasında tabanda 2/8 run elendi; B, C ve D'de 0/8. Fark aynı iki seed'de (101, patlama ve elektrik yolu) ve
  eşik kıl payı (469 / 500, 429 / 500). 8 run'la gürültüden ayrılamıyor. C'de skor geliri tabanın biraz üstünde (aşağıda).
- **Tam run (A ve C, 8 run, R50):**
  - Kazanma A 6/8, C 8/8. A'nın iki kaybı da R13 kotası; C bu iki seed'de de kazandı.
  - Aynı 6 run'da hasat hızı C/A oranı: R15 0,83 · R20 0,90 · R25 0,89 · R30 0,89 · R40 0,92 · R50 0,91.
  - C geç oyunda **%9–11 düşük**; level R25'te 56,8 / 61,5, R50'de 118,0 / 120,2.
  - Run'lar arası yayılım büyük (aynı seed'de bile bazı run'larda C yüksek). Yine de 6 run'ın 4'ünde R50'de C düşük ya da eşit.
  - Olası neden (ölçülmedi): ilk 3 kart R1 sonunda, tarla daha 4 hücreyken seçiliyor. B'nin (ilk level tabandaki gibi) R15 değeri
    tabana C'den yakın (2,45 / 2,08 / taban 2,50).

## Açık sorulara cevaplar (bugünkü profil, bot, 8 run)

| Soru | Cevap |
|---|---|
| R1'de bir bitki kaç vuruşta ölüyor? | Common ortalama **2,06–2,26 doğrudan vuruş** (tek vuruşta ölen %0–8). Tırpan 3 sn'de bir: bitki tarlada ortalama 5,3 sn bekliyor. R1'de kapasite 22 bitki, hasat 12: R1'i yalnız arz değil, iki vuruşluk ölüm süresi sınırlıyor |
| İlk level kartı ve ilk alım kaçıncı aktif saniyede? | İlk level 60–63. sn (R2 içinde), ilk kart ekranı **90. sn** (R2 sonu). İlk alım **45. sn** (R1 sonrası dükkân): bot 1×1 saksı + Keskin Başlangıç (gizli hasar yüzdesi) alıyor |
| Tur geçişinde kaç saniye etkileşimsiz geçiyor? | Kod sabitlerinden (Play'de ölçülmedi): son 0,3 oyun sn yavaşlama (~0,4 sn gerçek; oyuncu hâlâ vurur), round biter bitmez kart ekranı; kartlar ~0,41 sn kilitli (UIPop). Hazırlık ekranında kilit yok. Toplam ~0,4–0,8 sn: darboğaz değil |
| Bot imleci nasıl hareket ediyor? | Her vuruşta, hücre merkezleri ve dört hücre ortaları arasından en çok canlı bitkiye değen noktaya **ışınlanıyor** (insan değil; üst sınır). Bu iş için iki politika eklendi: `sabit` (round başında en çok üretim noktasını kapsayan yerde durur) ve `gezen` (5 hücre/sn hızla en yakın canlı bitkiye yürür) |

## Kol 1 yol seçimi (keşif, 4 run, R1–R8, hasat değeri ×1)

| Aday | R1 | R2 | R3 (Sınama) | R4 | R5 | R1 gelir / taban |
|---|---|---|---|---|---|---|
| Taban (45 sn) | 0,27 | 0,33 | 0,28 | 0,46 | 0,53 | 1,00 |
| K0: yalnız kısa süre | 0,27 | 0,33 | 0,25 | 0,37 | 0,47 | **0,73** (Hurry tuzağı) |
| K1: üretim ×2,5 | 0,43 | 0,39 | 0,36 | 0,46 | 0,58 | 1,03 |
| K2: üretim ×3 | 0,55 | 0,59 | 0,49 | 0,69 | 0,71 | 1,33 |
| K3: üretim ×1,6 + erken can | 0,53 | 0,74 | 0,60 | 0,98 | 0,95 | 1,42 |
| K4: üretim ×2,2 + erken can | 0,55 | 0,76 | 0,71 | 1,12 | 1,07 | 1,48 |

Yalnız üretimi hızlandırmak bitkinin iki vuruş istemesine takılıyor; erken can düşünce bitki tek vuruşta ölüyor ve hasat iki katına çıkıyor.
K4'ün desteği orta round'larda fazla geldi (değer ×1 iken kartopu). Son hâlde destek R9'a kadar azalır ve hasat değeri iki geçişte
kalibre edildi.

**Son veri** (`erken_tempo_v1_params.py`):

| Round | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|---|---|---|---|---|---|---|---|---|---|---|
| Süre (sn) | 30 | 35 | 40 | 45 | 45 | 55 | 55 | 55 | 55 | 55 |
| Üretim hızı | ×2,2 | ×2,0 | ×1,8 | ×1,6 | ×1,45 | ×1,3 | ×1,2 | ×1,1 | ×1,05 | ×1 |
| Hasat değeri | ×0,70 | ×0,64 | ×0,55 | ×0,63 | ×0,76 | ×0,90 | ×0,88 | ×0,95 | ×0,97 | ×1 |
| Common canı (taban) | 9 (20) | 10 (22) | 13 (23) | 17 (24) | 21 (25) | 23 (27) | 25 (28) | 27 (29) | 29 (30) | 31 (31) |

## Varyantlar (8 run: dört yön × seed 100–101, bahçıvan + standart, gerçek hedefler; `erkenKisa`)

Hücre: hasat/sn · vuruş/sn · boş üretim noktası payı · gelir / taban (altın + 3×demir + 6×taş) · XP / taban.
Vuruş/sn botun yaptığı vuruştur (ışınlanan bot hedef yoksa vurmaz).

| R | A (taban) | B (kol 1+2) | C (B + 3 + 5) | D (C + ritim) |
|---|---|---|---|---|
| 1 | 0,27 · 0,30 · 0,61 | 0,55 · 0,27 · 0,56 · 0,98 · 0,98 | 0,55 · 0,27 · 0,56 · 0,98 · 0,98 | 0,65 · 0,60 · 0,63 · 1,08 · 1,11 |
| 2 | 0,33 · 0,31 · 0,55 | 0,64 · 0,31 · 0,52 · 1,04 · 0,96 | 0,68 · 0,31 · 0,53 · 1,13 · 1,03 | 0,80 · 0,63 · 0,62 · 1,36 · 1,23 |
| 3 S | 0,29 · 0,31 · 0,55 | 0,55 · 0,33 · 0,58 · 1,04 · 0,98 | 0,48 · 0,33 · 0,45 · 0,93 · 0,85 | 0,60 · 0,65 · 0,54 · 1,17 · 1,06 |
| 4 | 0,47 · 0,35 · 0,48 | 0,66 · 0,34 · 0,46 · 1,09 · 0,89 | 0,66 · 0,35 · 0,47 · 1,01 · 0,92 | 0,71 · 0,68 · 0,44 · 1,04 · 0,96 |
| 5 | 0,53 · 0,36 · 0,46 | 0,70 · 0,36 · 0,43 · 0,97 · 1,00 | 0,67 · 0,36 · 0,41 · 0,86 · 0,98 | 0,81 · 0,68 · 0,45 · 1,10 · 1,15 |
| 6 S | 0,43 · 0,37 · 0,50 | 0,55 · 0,37 · 0,50 · 1,02 · 1,09 | 0,56 · 0,37 · 0,48 · 0,88 · 1,14 | 0,64 · 0,69 · 0,48 · 1,14 · 1,28 |
| 7 | 0,62 · 0,41 · 0,42 | 0,81 · 0,41 · 0,46 · 1,13 · 1,08 | 0,78 · 0,41 · 0,46 · 1,03 · 1,12 | 0,86 · 0,72 · 0,43 · 1,14 · 1,23 |
| 8 | 0,73 · 0,42 · 0,40 | 0,84 · 0,41 · 0,41 · 1,00 · 1,04 | 0,79 · 0,41 · 0,43 · 1,00 · 1,06 | 0,87 · 0,73 · 0,37 · 1,04 · 1,10 |
| 9 | 0,80 · 0,42 · 0,37 | 0,84 · 0,42 · 0,33 · 1,00 · 1,00 | 0,82 · 0,42 · 0,34 · 1,06 · 1,02 | 0,97 · 0,74 · 0,36 · 1,19 · 1,18 |
| 10 S | 0,81 · 0,43 · 0,42 | 0,80 · 0,43 · 0,36 · 0,95 · 0,94 | 0,80 · 0,44 · 0,40 · 0,91 · 0,96 | 0,90 · 0,75 · 0,42 · 1,16 · 1,12 |

S: Sınama round'u. Tabanda da Sınama round'larında hasat hızı düşüyor (R3, R6, R10); varyantlarda düşüş yalnız bu round'larda.

Diğer ölçülenler:
- Bitkinin biçilmeyi bekleme süresi R1'de 5,3 → 2,7 sn (C), 2,2 sn (D). Common bitki R1'de 1,0 vuruşta ölüyor (D'de 1,7).
- **Tarla daha dolu görünmüyor:** boş üretim noktası payı R1'de 0,61 → 0,56. Bitki daha sık doğuyor ama hemen biçiliyor; artan şey olay sayısı.
- Bereket anı C ve D'de 16 run'ın 16'sında R2'de bir kez oldu: 2–4 filiz (o anda boş olan noktalar).
- Level: R10'da A 13,6 · B 13,8 · C 13,9 · D 14,9. R15'te (R13 kotasını geçen aynı 6 run) A 27,5 · B 27,5 · C 25,8 · D 30,0.
- R15 hasat hızı (aynı 6 run): A 2,50 · B 2,45 · C 2,08 · D 3,15. Run'lar arası yayılım büyük (C'de 1,2–2,3, A'da 1,1–3,8).
- İlk 5 dakikadaki seçim sayısı değişmedi: kart 15–18, alım 14–19 (bütün varyantlar).
- Skor geliri C'de round'a göre tabanın −%18 ile +%40 arasında, ortalama ~+%10 (R1–R13; nadir bitkiye bağlı, gürültülü). Neden: düşük canla nadir bitkiler de
  biçiliyor (nadirlik can çarpanı 1,5–3). Altın ve XP nötr; skor ayrı ölçeklenmiyor.

## Kabul ölçütleri (rapordan ÖNERİ; kullanıcı onaylamadı) · C'nin durumu

| Ölçüt | C | Not |
|---|---|---|
| R1 hasat/sn ≥ 0,5 | **0,55** · tuttu | |
| İlk karar ≤ 30 sn | **30 sn** (kart), level 15. sn · tuttu | |
| İlk alım ya da kart ilk 60 sn içinde | **30 sn** · tuttu | İlk alım 1×1 saksı (tarlada görünür) |
| R1–R10 hasat/sn bir öncekinin altına düşmüyor | Sınama dışında tuttu; Sınama round'larında (R3, R6, R10) düşüyor | Tabanda da aynı |
| R10 hasat/sn tabanın altında değil | 0,80 / 0,81 · sınırda (−%1) | |
| R25 / R50 hasat/sn tabanın ±%10'u | R25 −%11 (tutmadı, sınırda) · R50 −%9 (tuttu) | Aynı 6 run; R15 −%17 |
| Kazanma ve kota oranı ±5 puan | Kazanma 8/8, taban 6/8 (+25 puan) · **tutmadı** | n = 8; tabanın iki elemesi R13'te kıl payı (469 / 500, 429 / 500) |

## İmleç (8 run, R1–R10; `erkenImlec` + `erkenKisa`)

| Politika | A R1 | A R2 | A R5 | A R10 | A R1–10 hasat | C R1 | C R2 | C R5 | C R10 | C R1–10 hasat |
|---|---|---|---|---|---|---|---|---|---|---|
| Işınlanan (üst sınır) | 0,27 | 0,33 | 0,53 | 0,81 | 271 | 0,55 | 0,68 | 0,67 | 0,80 | 325 |
| Gezen (5 hücre/sn) | 0,27 | 0,36 | 0,55 | 0,67 | 251 | 0,55 | 0,64 | 0,57 | 0,59 | 272 |
| Sabit | 0,27 | 0,32 | 0,38 | 0,32 | 167 | 0,55 | 0,63 | 0,53 | 0,35 | 213 |

Öneri (yapılmadı): R1'e de imleç nedeni vermek için açılıştaki üretim noktaları tek tırpan alanını aşmalı. En az müdahaleli yollar:
başlangıç altını 120 (üç 1×2 saksı, 3×3 tarlada 6 nokta), ya da R1'de tarla 3×3 kalırken ilk alımı daha geniş alana yönlendirmek.
İkisi de bütün run'a taşınır; ayrıca ölçülmeli.

## Play'de karşılaştırma

1. Tools > Run Profili > **Run50 Erken Tempo V1 · 50 round (deneme: hızlı açılış)** seç, Play. İlk 10 round'u oyna.
2. Tools > Run Profili > **Run50 Geç Oyun V1 · 50 round (güncel profil)** seç, aynı çiftçi ve tırpanla ilk 10 round'u oyna.
3. Sırayı bir sonraki denemede değiştir. Beklediğin anları not et: yavaşlık R1'de mi, R5–R10 düzlüğünde mi?

Kıpırdamanın ayarı: `Assets/ScriptableObjects/Balance/ErkenTempoV1/PlantRipeWiggle_ErkenTempoV1.asset`. Asset seçilince Inspector'ın
altındaki önizleme panosunda üç komşu hücrede bekleyen bitki oynar (Play gerekmez; Oynat / Durdur ve bekleme süresi kaydırıcısı).

## Kollar ve kararlar

| Kol | Ne yapıldı | Nerede |
|---|---|---|
| 1 · Arz (güç nötr) | R1–R7 üretim hızı artar, R1–R9 bitki canı düşük (R1–R2'de çoğu bitki tek vuruşta ölür); hasat başına değer (kaynak, skor, XP) aynı round'larda düşer, kesirli kalan taşınır | `EarlyTempo` · `EarlyTempo_ErkenTempoV1` · `PlantHealth_ErkenTempoV1` |
| 2 · Kısa açılış | R1–R5 30/35/40/45/45 sn; R6+ aynı. 30 sn alt sınırı kaldı. Kısalan 30 sn sonraki round'lara EKLENMEDİ (R6+ birebir aynı kalsın, R25/R50 karşılaştırması temiz olsun) | profil `roundDurations` |
| 3 · Erken karar | İlk level 150 XP (güncel 390), ikinci 650 (güncel 410): ilk iki level toplamı ve sonraki bütün level'lar aynı. İlk kart R1 sonunda. İlk alım: R1 geliri 1×1 saksıya yetiyor (görünür alım); ağaç fiyatlarına dokunulmadı | `Progression_ErkenTempoV1` |
| 4 · Ritim | Saldırı aralığı stat'ı bir eğriyle kısalır (3 → 1,5 sn; 0,9 ve altı aynen), vuruş başı doğrudan hasar aynı oranda küçülür: saniyelik hasar her stat değerinde aynı. Davranış hasarı değişmez. Profilde KAPALI; D varyantında açılarak ölçüldü | `EarlyTempo.RhythmInterval` / `RhythmDamageScale` |
| 5 · Kanca | R2'nin 12. saniyesinde bütün boş üretim noktaları normal doğuş yoluyla aynı anda filizlenir; bir kez, Random yok. Yazı yok: doğuş hareketi + tek ses (FeelAudio Shimmer) | `EarlyTempo.TickRound` |
| 6 · İmlece neden | Biçilmeyi bekleyen bitki, beklediği süreyle büyüyen kısa sarsılma atakları yapar (0,8 sn gecikme, 2,5 sn'de tam güç, en çok 9°). Mevcut model, yalnız hareket; faz hücreye bağlı | `PlantJuice` · `PlantRipeWiggleSO` · `PlantRipeWiggleEditor` |

Kol 1'in yolu ölçümle seçildi: R1'i yalnız arz değil, bitkinin iki vuruş istemesi (3 sn aralıkla) sınırlıyor. Yalnız üretimi hızlandırmak az
kazandırıyor; erken can düşürülünce hasat hızı iki katına çıkıyor (bkz. keşif tablosu). "3 saksıyla başlama" ve "tarla eşiğin altına
düşünce hızlanan üretim" seçilmedi: ilki bütün run'a taşınır ve öğretici adımlarını etkiler; ikincisi geç oyunda tarla hızla boşaldığı
için kendiliğinden devreden çıkmaz (geç oyunda doluluk düşük).

## Kod

- Veri: `EarlyTempoSO` (round tablosu, bereket anı, ritim eğrisi, kıpırdama bağlantısı), `PlantRipeWiggleSO`; `RunBalanceSO.earlyTempo`.
  Denge setinde bu veri yoksa (güncel profil) her kanca girdisini aynen döndürür.
- Tek okuma yolu `EarlyTempo`. Kancalar: `PlantSpawner` (üretim aralığı), `PlantResource` (kaynak, XP), `HarvestScoreManager` (skor),
  `RoundManager.TickRound` (bereket anı), `PlayerController` (ritim), `PlantJuice` (kıpırdama), `RunPower.Reset` (kalanların sıfırlanması).
- Editör: `PlantRipeWiggleEditor` (önizleme, `PreviewRenderUtility`: açık sahneye ve prefab'a dokunmaz, tekrar açılınca çoğalmaz);
  `RunProfileMenu` yeni giriş.
- Veri üreticisi: `Tools/Balance/ErkenTempoV1/` (`erken_tempo_v1_params.py` tek düzenleme kaynağı, `make_erken_tempo_v1.py`, manifest).
  Kopyalar: profil `Run50_GecOyunV1`'den (o asset kendi üreticisinin manifest'inden bu işten önce ayrılmıştı; güncel hâli kopyalandı),
  denge seti ve can eğrisi Alpha Denge V1'den, XP tablosu XPV1'den.
- Ölçüm: `BalanceRunMeasurement` (varyant B/C/D, aday kolları, imleç politikaları `sabit` / `gezen`, ilk olay saniyeleri, `wallSec`);
  çözümleyici `Tools/Balance/ErkenTempoV1/analyze_erken.py`.
- Test: `EarlyTempoVerification` 28 PASS / 0 FAIL. `GecOyunV1Verification` ve `MoonVerification` yeni profili G1 kopyası sayacak
  şekilde güncellendi.
  - GecOyunV1Verification: 100 / 100 PASS.
  - MoonVerification: profil kontrolleri geçti, hilal tam satır kontrolü düştü ("full row hits mismatch").
    **3 Aralık'ta çözüldü: erken tempoyla ilgisi yok.** MoonVerification, 9 Ekim'deki tam satır kuralının tarihsel testiydi; 3 Aralık'ta kullanıcı onayıyla silindi. O kural
    10 ve 24 Ekim'de fare rotasıyla değişti (`Docs/CrescentFamily/CursorRoute.md`); test güncel kural için koşulmamalı. Güncel
    hilal testleri: `MoonPolishVerification` 244 / 244, `MoonCursorVerification` 110 / 110 (3 Aralık'ta güncel kurala bağlandı).

## Performans ve sızıntı

- Kıpırdama nesne, materyal, yazı oluşturmaz; yalnız bitki modelinin dönüş ve ölçeğine yazar. Atak arası nötr pozda transform'a yazmaz.
- Kıpırdama açıkken bitkinin `Update`'i bitki yaşadıkça açık kalır (eskiden boşta kapanıyordu). Maliyet: bitki başına birkaç sinüs.
  Kıpırdama yalnız erken tempo verisi olan profilde açılır; güncel profilde eski yol birebir aynı.
- Havuza dönüşte poz sıfırlanır (`OnDisable`). Pause'da oyun zamanı durduğu için hareket de durur.
- Bereket anı bir kez çalışır; sabit bir tampon liste kullanır.

## Bilinen eksikler ve riskler

- **Play testi yok.** Bot dengeyi ölçer, hissi ölçmez. Kıpırdamanın okunurluğu ve bereket anının fark edilip edilmediği Play'de görülmeli.
- **Öğretici:** İlk level artık R1 içinde gelir; "Seviye atladın" konuşması R1 sonunda çıkar. Öğretici adımlarıyla çakışma Play'de görülmedi.
- **Ritim (D):** Kritikle tetiklenen ve saldırı sayan geç oyun ödülleri (Kritik Yayı, Kritik Patlaması, Açgözlü Hasat, Hilal / Ay dolumları)
  yeniden ölçeklenmedi. Kritik vuruşun beklenen hasarı eğriyle korunur; elektrik ve patlama hasatla tetiklendiği için etkilenmez. Geç
  aralıkta eğri ~1 olduğundan etki küçüktür. Oyun içindeki saldırı aralığı yazısı stat'ı gösterir (ritim eğrisini göstermez).
- **Hasat değeri:** Değer < 1 olan round'larda bazı hasatlar 0 altın verir (kesirli kalan taşınır, round toplamı korunur); "+1" uçan yazıları
  seyrekleşir.
- Bot imleci insan değildir: "gezen" politikası 5 hücre/sn hızla en yakın canlı bitkiye gider (varsayım).
- Round geçişindeki etkileşimsiz süre kod sabitlerinden hesaplandı, Play'de ölçülmedi.

## Ölçüm dosyaları (`Docs/ErkenTempoV1/olcum/`)

| Set | İçerik |
|---|---|
| `erkenKesif` | Kol 1 adayları K0–K5 ve bugünkü profilde imleç (4 run, R1–R8) |
| `erkenKalibre1`, `erkenKalibre2` | Hasat değeri kalibrasyonu: A ve B, 8 run, R1–R10 (2. geçiş son veri) |
| `erkenNotr` + `notrluk_karsilastirma.md` | Güncel profil değişmedi: 30 Kasım k39taban'ın ilk iki run'ıyla R1–R12 satırları birebir aynı (yalnız kare süresi sütunları farklı) |
| `erkenKisa` | A / B / C / D, 8 run, R1–R15 |
| `erkenImlec` | A ve C'de sabit / gezen imleç, 8 run, R1–R10 |
| `erkenUzunA`, `erkenUzunC` | Tam run, 8 run, R50 |

Çözümleme: `python Tools/Balance/ErkenTempoV1/analyze_erken.py rounds|runs|ratio <csv>`. Doğrulama çıktısı:
`Docs/ErkenTempoV1/EarlyTempoVerification.txt` (28 PASS / 0 FAIL), önizleme görüntüleri `Docs/ErkenTempoV1/onizleme/`.

## Sonraki adım önerileri (karar kullanıcıda)

1. Play'de A ile C'yi ilk 10 round karşılaştır (yukarıdaki adımlar). Kıpırdamayı ve bereket anını gözle değerlendir.
2. C'nin geç oyundaki %9–11 düşüşü için iki aday: ilk level'ı yine R1'e ama kartı R2 sonuna bırakmak (B gibi), ya da R7–R9 hasat
   değerini 1'e yakın tutmak. Ölçmeden seçilmemeli.
3. R1'e imleç nedeni: başlangıç altını 120 (3 saksı) ile ölçüm.
4. Ritim (D) istenirse önce güç nötrlüğü: sık vuruşun getirdiği %6–26 hasat fazlası ayrıca dengelenmeli.
