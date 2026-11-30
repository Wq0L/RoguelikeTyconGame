# Bölüm 3.9.2 · Çiftçi ve tırpan açılma koşulları

30 Kasım 2026. Kullanıcı isteği: tek run'da her şey açılmasın. Açılışlar 3–4 run, bazıları 5 run sürsün; birkaçı kolay, kalanı zor
olsun. Tablo kullanıcı onayıyla kuruldu. Sayılar bot ölçümüne göre yer tutucudur; Play testinden sonra ayarlanacak.

## Koşullar

| Zorluk | Seçenek | Koşul | Tür |
|---|---|---|---|
| Baştan açık | Bahçıvan, Standart | — | — |
| Kolay | Tüccar | Toplam 1.000 bitki hasat et | birikimli |
| Kolay | Dar Kesim | Tırpanla toplam 2.000 bitki hasat et | birikimli |
| Orta | Seçici Yetiştirici | Toplam 150 Efsanevi bitki hasat et | birikimli |
| Orta | Elektrikçi | Elektrikle toplam 600 bitki hasat et | birikimli |
| Orta | Âlim | Toplam 150 seviye atla | birikimli |
| Orta | Fidelerin Ustası | Toplam 30 tane 1 ya da 2 hücreli saksı yerleştir | birikimli |
| Orta | Seri Orak | Tırpanını toplam 2.500 kez savur | birikimli |
| Zor | Kâşif | Tek denemede 35. tura ulaş | en iyi deneme |
| Zor | Geniş Orak | Tek vuruşta 9 bitki hasat et | en iyi deneme |
| Zor | Gözü Kara | Bir denemeyi kazan | birikimli (hedef 1) |

Kalibrasyon: bot ölçümünde bir run R20'ye geldiğinde ortalama 1.400 tırpanla hasat, 210 elektrikli hasat, 47 Efsanevi ve level 45
oluyor. Eski görev ("tek denemede 5 Efsanevi") R20'den önce kendiliğinden bitiyordu.

## Nasıl çalışır

- **Birikimli:** İlerleme run'lar boyunca toplanır; kayıtta toplam tutulur. Sık olaylar (her hasat, her vuruş) bellekte toplanır ve şu anlarda
  kayda yazılır: tur sonu, ana menü, run sonu, yeni run başı ve uygulama kapanışı. Kayıt dosyası her hasatta yazılmaz. Hedef aşılınca görev hemen
  tamamlanır.
- **En iyi deneme:** Değer tek run içinde ölçülür (ulaşılan tur, tek vuruşta hasat); kayıtta en iyi run tutulur.
- **Açılış kuralı:** Görev tamamlanınca seçenek açık sayılır (`MetaSave.IsUnlocked`). Görev bittiğinde seçenek henüz yapılmamışsa (HENÜZ YOK),
  oyuna girdiği gün açık gelir. HENÜZ YOK seçeneğin görevi, seçenek oynanabilir olana kadar sayılmaz; böylece "açıldı" denip oynanamayan bir
  şey çıkmaz.
- **Önceden açılanlar:** Seçici Yetiştirici'yi eski görevle açmış kayıtta açık kalır (açılışlar seçenek kimliğiyle saklanır). Tüccar ve Dar
  Kesim artık görevle açılır: kayıtta seçili olan seçenek kilitliyse oyun Bahçıvan + Standart ile başlar.
- **Demo:** Demo görev ilerletmez (`DemoVerification` 65/65).
- **Olaylar:** hasat (`PlantHealth.Harvested`, öldüren vuruşun türü `KilledBy`), level (`ProgressionManager.OnLevelUp`), saksı yerleştirme
  (`PlacementManager.PlanterPlaced`, yeni), tırpan savuruşu (`PlayerController.DirectAttackFinished`, yeni), tur (`RoundManager.OnRoundChanged`),
  zafer (run sonu, `RunOutcome.Victory`). İki yeni olay da yalnız sayaç içindir; oynanış onlara bağlı değildir.
- **Performans:** Olay başına en çok ~11 görevlik bir listede döngü yapılır. Hasat başına bellek ayırma 0 bayt (200 olayda ölçüldü).

## Görünüm

- **Kilitli kart:** Bant iki yazıya ayrıldı.
  - Üstte Bungee ile "KİLİTLİ · GÖREV".
  - Altında gövde fontuyla görev ve ilerleme, en az 14 pt. Eskiden %72 boyla 9–10 pt'ye iniyordu.
  - İlerleme türe göre yazılır: "Toplam: 87 / 150", "En iyi deneme: 22 / 35" ya da "En iyi vuruş: 6 / 9". Hedefi 1 olan görevde ilerleme satırı yok.
- **Kilitli çiftçi kartı:** Oyun tarzı cümlesi gizlenir, etkiler onun yerine çıkar, bant altta durur.
- **Kilitli tırpan plakası (120 px):** Oyun tarzı ve etkiler gizlenir, bant ad şeridinin altındaki bütün alanı kullanır. Bu plakada etki, görev
  ve ilerleme birlikte okunur boyda sığmıyor; etkiler, tırpan açılınca görünür.
- **Run sonu:** Zaferle biten görev (Gözü Kara) de açılış kartında görünür. Ekran kayıt değişikliğini dinler; açılış listesi kayıttan önce dolar.

## Kurulum

`Tools > Comic UI > Seçim Ekranı: Kur - Güncelle` şunları yapar:
- 10 görevi oluşturup seçeneklere bağlar.
- Eski "tek denemede 5 Efsanevi" görevini Seçici'nin yeni görevine geçirip siler.
- Kart prefab'larında yalnız kilit bandını yeniler.
- Araç ikinci kez çalışınca hiçbir şeyi değiştirmez. Görev hedefleri ve bağlantılar Inspector'dan değiştirilebilir; araç bu değişiklikleri ezmez.

Yeni çeviri metinleri, editör `GameText.csv` dosyasını yeniden içe aktarınca tabloya geçer.

## Doğrulama (izole kopya)

| Test | Sonuç |
|---|---|
| `QuestUnlockVerification` (yeni) | 24 / 24. Kapsadıkları: kurulum ve ikinci çalıştırma, görev metinleri (tr / en), HENÜZ YOK görevlerinin sayılmaması, her sayaç gerçek oyun olayıyla (tek vuruşta 9 Efsanevi, elektrikle hasat, 1x1 saksı, level, tur 35, zafer), birikimli toplamın run'lar arasında korunması, ilerleme satırı biçimleri, hasat başına 0 bayt, zaferde açılış kartı |
| `StartLoadoutVerification` | 102 / 102. Tüccar ve Dar Kesim görevle açılıyor; Seçici kayıttaki 145'ten gerçek hasatla 150'ye ulaşıp açılıyor; kilitli kartta "Toplam: 0 / 150" yazıyor |
| `StartSelectionVerification` | 36 / 36. Kilitli çiftçi ve kilitli tırpan yazıları tr / en / qps'de sığıyor ve birbirine binmiyor |
| `LocalizationVerification` | 89 / 89 |
| `DemoVerification` | 65 / 65 |
| `DialogueFlowVerification` | 86 |
| `IntroVideoVerification` | 45 |
| `TextFitTourVerification` | 10 / 10 |
| `RunEndScreenVerification` | 40 / 40 |

Bot ölçümü tekrarlanmadı. Değişiklikler oyun durumunu değiştirmiyor: yalnız sayaç ve kayıt; botlar ölçümden önce bütün seçenekleri açıyor.
