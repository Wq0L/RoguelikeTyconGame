# Kristal Bahçe × Nadir Reaktör

12 Aralık 2026 · Run50_GecOyunV1 · Tohum 110 · Bahçıvan · Standart tırpan · Rezonans arayan

**Karar önerisi** — Bu R30 tarlasında Kristal Bahçe, Nadir Reaktör’ü daha uzun süre açık tutamadı. Reaktör tek başına 65 saniyenin 61,60–63,13 saniyesi boyunca açıktı. Önce daha az nadir bitki üreten tarlalarda karşılaştırmayı tekrarlayalım. İki değeri de sabit tutalım.

## Deney nasıl kuruldu?

İlk 30 turun puan, hasat, XP, altın, demir ve taş kayıtları önceki pilotla birebir eşleşti. R29’da doğrudan hasadı en çok ve en az olan iki 2×3 saksı seçildi. 37 ve 1 hasat aldılar. R30 başlangıcı yeniden kuruldu. İki saksıya da aynı değerde ikişer nadir Kristal kondu ve kalan yuvaları boş bırakıldı. Diğer saksıların doğal rezonansları korundu. Bütün karşılaştırmalar bu kontrollü tarlaya ait.

Beş şans akışının her birinde yedi tekrar yapıldı. İki saksıda da Kristal Bahçe kapalı kontrol, özdeş kopyası, yalnız Reaktör, yalnız yoğun saksı, yoğun saksı ve Reaktör, yalnız seyrek saksı, seyrek saksı ve Reaktör. İki saksının bonusu aynı anda açılmadı. Beş özdeş kontrol çifti oyun sonuçlarında eşleşti. Aynı başlangıç tohumu, bir değişiklikten sonra rastgele sayıların aynı sırayla kullanılmasını garanti etmez.

## Sonuçlar

| Ölçü · beş eşin medyanı | Yoğun saksı | Seyrek saksı |
|---|---:|---:|
| Yalnız Kristal Bahçe ile puan farkı | %0 | %0 |
| Yalnız Nadir Reaktör ile puan farkı | +%10,71 | +%10,71 |
| Birlikte, kontrole göre puan farkı | +%10,80 | +%10,77 |
| Reaktör varken Kristal Bahçe açılınca puan farkı | %0 | +%0,06 |
| Aynı farkın gözlenen aralığı | −%1,50 … +%13,66 | %0 … +%13,09 |
| Reaktör açık kalma payındaki eşli fark | 0 yüzde puan | 0 yüzde puan |
| Ek doğrudan nadir ve üzeri hasat | 0 | 0 |
| Ek başlatılan davranış | 0 | 0 |
| Sinerji katsayısı | 1,013× | 1,001× |

Her eşte önce fark hesaplandı, sonra medyan alındı. Sinerji katsayısı birlikte puan/sn × kontrol puan/sn ÷ yalnız Kristal Bahçe puan/sn ÷ yalnız Reaktör puan/sn. Eşlerin başlangıç koşulları aynı. İki konum aynı beş kontrol ve Reaktör koşusunu paylaşıyor. Bir turun puanı tam dönem kotasının yerine geçmez. Bu tablo R50 kazanma veya R30–40 kırılma oranını tahmin etmiyor.

Nadir Reaktör ilk etkinleşmeden sonra zaten sık sık yenileniyor. Ek bir doğrudan nadir hasat süreyi yenileyebilir, ancak mevcut bonusu katlamaz. Bu tarlada iki konum arasında güvenilir seçim farkı göremedik. Tekil +%13 gözlemlerini kalıcı bir katsayı olarak kullanmayalım.

**Sıradaki sınama** — Reaktör’ün tek başına aktif olduğu süreyi ölçüp düşük ve yüksek kullanım gösteren bağımsız tarlalarda aynı deneyleri karşılaştır. Düşük kullanımda da konum farkı çıkmazsa, yeni etkileşim adayı olarak yalnız Kristal Bahçe’den gelen doğrudan nadir hasadın komşu bir davranış saksısına fayda sağlamasını laboratuvarda dene. Bu öneri uygulanmadı.

[Ham tur kayıtları](olcum/BalanceRuns_kristalReaktor.csv) · [Reaktör sayaçları](olcum/BalanceRuns_kristalReaktor_effect.csv) · [Eşli karşılaştırma](olcum/kristal-esler.csv) · [Çalışma özeti](olcum/BalanceRuns_kristalReaktor.txt)

## Ayrı çalışan 1.000 başlangıç

Seri, deneyden önce sabitlenen `Library/Resonance1000` kopyasında çalışıyor. [İlerleme kaydı](../../Library/Resonance1000/Logs/Durum.txt) yaklaşık 15 saniyede bir yenilenir. 20 dilimin her birinde 50 başlangıç var. Başarıyla tamamlanan dilimler 50 geçerli sonuca ve seride benzersiz tohumlara göre denetlenir. Geçerli dilimlerin yanına `.ok` yazılır. Başlatıcı hata verirse önce durum kaydını kontrol et. Kopya korunuyorsa aynı başlatıcı tamamlanmış dilimleri atlar ve yarım dilimi baştan oynar. Unity veya bilgisayar kapanırsa otomatik yeniden başlama ayarlanmadı.

Yerel özet için `python -B Tools/Balance/KirilmaOlcer/seri.py` tamamlanan ayar başlangıçlarını okur. Ayrı tutulan son 200 başlangıç yalnız `--validation` ile raporlanır. Tam seri tek başına hangi kurulumların yaygın olduğunu gösterir. Etkiyi ayırmak için aynı karar anından eşli deney gerekir.
