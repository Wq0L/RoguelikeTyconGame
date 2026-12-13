# Sekiz oyun kotanın sekiz katına nasıl çıktı?

13 Aralık 2026 · Run50_GecOyunV1 · Bahçıvan ve standart tırpan · [1.000 oyunluk taban](Seri-1000.md)

**Beş oyunda değerli bitkilerden yüksek puan alma, üçünde patlamalarla çok sayıda bitki toplama öne çıktı.** İki yolun kesiştiği 10736, yerleşim ile boss ödülünün birbirini güçlendirmesi açısından özellikle ilginç. Aynı tarladan çıkan dört kolda R34–36 kotası, iki etki açıkken 8,98×, ikisi kapalıyken 5,93× oldu.

Kırılma için R31–33, R34–36 veya R37–40 dönemlerinden en az birinde toplam puan / kota ≥ 8 aradık. R30 sütunu R27–30 dönemini gösterir. Eşiğin ne zaman aşıldığını anlamaya yarar ve kırılma sayısına girmez. Ödüller belirtilen turun **sonunda** seçildi. Örneğin R30 ödülü R30 puanını açıklayamaz.

## Sekiz tarlanın gelişimi

Sayılar R30 başında tarifin çalıştığı saksı adedi. Bir saksıda birden fazla tarif çalışabilir. Ödül sütununda yolun belli başlı adımları var. [Her turdaki on tarif ve o turun ardından seçilen ödül](olcum/sekiz-kurulum.csv) tam sırayı verir.

| Tohum | R30’da öne çıkan rezonanslar | Boss ödüllerinin geliş sırası | R26 → R30 | R33 / R36 / R40 |
|---|---|---|---:|---:|
| 10021 | 4 Değerli Hasat, 7 Şöhret, 6 Kristal Bahçe | İlk üçü Hızlı Bilek, R13 Ağır Darbe, R16 Kritik Göz, R20 Açgözlü Hasat, R23 Geniş Savuruş, R26 Dev Tırpan | 9,87 → 14,88 | 10,84 / 8,44 / 8,15 |
| 10264 | 7 Değerli Hasat, 7 Şöhret, 3 Kristal Bahçe | İlk üçü Hızlı Bilek, R13 Kritik Göz, R20 Açgözlü Hasat, R23 Ağır Darbe, R26 Çevik Bilek, R30 Ağır Darbe, R33 Geniş Savuruş | 7,79 → 11,32 | 8,16 / 8,65 / 8,004 |
| 10291 | 5 Değerli Hasat, 7 Şöhret, 2 Kristal Bahçe | R13 Sıçrayan Kritik, R16 Açgözlü Hasat, R20 Kritik Göz, R23 Geniş Savuruş, R26 Hasat Ritmi, R30 Geniş Savuruş, R33 Çevik Bilek | 6,48 → 9,17 | 8,98 / 9,46 / 8,76 |
| 10608 | 7 Değerli Hasat, 9 Şöhret, 6 Kristal Bahçe | R13 Kritik Göz, R16 Açgözlü Hasat, R20 Sıçrayan Kritik, R23 Çevik Bilek, R26 Dev Tırpan, R30 Kritik Göz, R33 Hasat Ritmi | 4,29 → 8,82 | 8,40 / 9,07 / 8,82 |
| 10717 | 4 Değerli Hasat, 5 Şöhret, 7 Kristal Bahçe | R13 Kritik Göz, R16 Açgözlü Hasat, R20 Sıçrayan Kritik, R23 Hasat Ritmi, R26 Dev Tırpan, R30 Geniş Savuruş, R33 Taşan Hasar | 7,23 → 9,73 | 8,18 / 8,87 / 9,35 |
| 10736 | 4 Güçlendirilmiş Hasat, 4 Kristal Bahçe, 1 Değerli Hasat | R13 Sıçrayan Kritik, R20 Taşan Hasar, R23 Artçı Patlama, R26 Hasat Ritmi, R30 Nadir Avcısı, R33 Geniş Savuruş | 6,09 → 9,65 | 8,47 / 8,98 / 6,97 |
| 10652 | 6 Güçlendirilmiş Hasat, 2 Değerli Hasat, 4 Şöhret | İlk üçü Hızlı Bilek, R13 Güçlü Saksılar, R16 Kolay Tetik, R23 Çevik Bilek, R26 Kolay Tetik, R30 Nadir Heyecanı, R33 Artçı Patlama | 7,43 → 8,06 | 5,40 / 9,60 / 8,30 |
| 10168 | 7 Güçlendirilmiş Hasat, 1 Kristal Bahçe, 0 Değerli Hasat | R13 Güçlü Saksılar, R16 Kolay Tetik, R20 Kritik Göz, R23 Çevik Bilek, R26 Artçı Patlama, R30 Nadir Heyecanı | 3,35 → 12,60 | 8,35 / 6,76 / 5,01 |

Nadir Heyecanı’nın veri kimliği `nadir_reaktor`. Eski raporlardaki Nadir Reaktör ile aynı ödül.

## İki parçayı ayırarak ölçme

Her tohumda Unity aynı başlangıcı dört kez oynadı. İlk beşinde **Değerli Hasat ve Açgözlü Hasat**, son üçünde **Güçlendirilmiş Hasat ve Artçı Patlama** sınandı. İlk çiftte bir etki uygun bitkinin puanını, diğeri koşulu sağlayan doğrudan saldırının hasarını büyütür. İkinci çiftte bir etki saksının uygun davranış hasarını artırır, diğeri patlamanın çevresinde ikinci bir dalga oluşturur.

R27 başında, 10652’de ödül geç geldiği için R34 başında müdahale edildi. Müdahaleden önce birikmiş altın, seviye ve yerleşim korundu. Saksıları sökmeden seçilen tarifin etkisi kapatıldı. Ödül için Açgözlü Hasat çarpanı test kopyasında 1’e indirildi veya Artçı Patlama dalgası kapatıldı. Diğer tarifler, ödüller ve botun kararları çalışmaya devam etti. Örneğin Değerli Hasat kapanınca Şöhret hâlâ puan verebilir. Güçlendirilmiş Hasat kapanınca patlama dışındaki eşleşen davranış bonusları da kapanır.

## Hangi parça eksilince eşik kayboldu?

Her hücre o kolda incelenen tam dönemlerin **en yüksek** kota oranı. Sütunlardaki zirveler farklı dönemlere denk gelebilir. “Yalnız ödül” seçili rezonansın kapalı olduğunu, “yalnız tarif” seçili boss etkisinin kapalı olduğunu anlatır. Diğer tüm güç kaynakları bu tabloya dahildir.

| Tohum | İkisi açık | Yalnız ödül | Yalnız tarif | İkisi kapalı | 8× için görülen durum |
|---|---:|---:|---:|---:|---|
| 10021 | 10,84 | 8,13 | 9,68 | 7,17 | İki parçadan herhangi biri yetti |
| 10264 | 8,65 | 5,56 | 8,41 | 5,60 | Değerli Hasat gerekli, tek başına R36’da yetti |
| 10291 | 9,46 | 6,13 | 8,011 | 5,20 | Değerli Hasat tek başına R40’ta kıl payı geçti |
| 10608 | 9,07 | 6,05 | 7,82 | 5,30 | İkisi de gerekli |
| 10717 | 9,35 | 6,41 | 9,17 | 6,23 | Değerli Hasat tek başına R40’ta yetti |
| 10736 | 8,98 | 7,13 | 6,13 | 5,93 | İkisi de gerekli |
| 10652 | 9,60 | 9,56 | 4,26 | 4,75 | Artçı Patlama tek başına yetti, R34–40 |
| 10168 | 8,35 | — | — | — | Yalnız orijinal gözlem, karşılaştırma geçersiz |

**Devamlılık ayrı bir sonuç veriyor.** Beş Değerli Hasat oyununda üçer dönemin 15/15’i iki etkiyle 8× üstünde. Açgözlü Hasat çarpanı kalkınca 5/15, Değerli Hasat kalkınca 1/15, iki etki kalkınca 0/15. Açgözlü Hasat’ın değeri özellikle oyuncunun birkaç dönem üst üste güçlü kalmasında görülüyor. Bu 15 dönem aynı beş oyuna ait.

## İki parçanın birlikte fazladan getirdiği güç

Aynı dönemde iki etkinin birbirinden bağımsız çarpıldığı varsayımının öngörüsü `yalnız ödül × yalnız tarif / ikisi kapalı`. Gözlenen sonucun bu öngörüye oranı `S = ikisi açık × ikisi kapalı / (yalnız ödül × yalnız tarif)`. S ≈ 1 olduğunda iki güçlü etki beklendiği gibi çarpılabilir. S > 1 olduğunda birlikte beklenenden fazla kazanç var. Her satırda orijinal zirvenin **aynı dönemi** seçildi. Yüzdeler diğer etki açıkken ilgili parçayı eklemenin sonucudur.

| Tohum | Dönem | İkisi açık | Yalnız ödül | Yalnız tarif | İkisi kapalı | Tarif katkısı | Ödül katkısı | S |
|---|---|---:|---:|---:|---:|---:|---:|---:|
| 10021 | R31–33 | 10,84 | 8,13 | 9,68 | 7,17 | +%33 | +%12 | 0,987 |
| 10264 | R34–36 | 8,65 | 5,56 | 8,41 | 5,60 | +%56 | +%3 | 1,036 |
| 10291 | R34–36 | 9,46 | 6,13 | 7,70 | 5,01 | +%54 | +%23 | 1,005 |
| 10608 | R34–36 | 9,07 | 6,05 | 7,52 | 5,03 | +%50 | +%21 | 1,003 |
| 10717 | R37–40 | 9,35 | 6,41 | 9,17 | 6,23 | +%46 | +%2 | 0,992 |
| 10736 | R34–36 | 8,98 | 6,63 | 5,99 | 5,93 | +%35 | +%50 | 1,340 |
| 10652 | R34–36 | 9,60 | 9,56 | 4,26 | 4,75 | +%0,4 | +%125 | 1,120 |

### Neden bu ayrım önemli?

- **10736’da birlikte çalışma görülüyor.** Dört Güçlendirilmiş Hasat saksısından üçü patlamayı güçlendiriyordu. R34–36’da Artçı Patlama yokken tarif 5,93×’ı 5,99×’a taşıdı. Artçı Patlama varken aynı tarif 6,63×’ı 8,98×’a taşıdı. Saniyede 12,82 hasat 13,49’a, hasat başına 58,38 puan 75,09’a çıktı. Bağımsız çarpım 6,70× öngörüyordu. S değeri R33’te 1,112, R36’da 1,340, R40’ta 0,956. Etkileşim bu tarlada bile dönemle değişiyor.
- **10608’de iki parça da eşiği geçmek için gerekli ve S ≈ 1.** R34–36’da Açgözlü Hasat açıkken Değerli Hasat eklemek hasat hızını 9,35/sn’de tuttu, puan/hasadı 72,98’den 109,39’a çıkardı. Tarif açıkken boss etkisini eklemek hızı 8,72’den 9,35’e, puan/hasadı 97,25’ten 109,39’a çıkardı. İki kazanç çarpılınca kota aşıldı.
- **10652’de ikinci yükselişi Artçı Patlama taşıyor.** R30’da 8,06× görülürken henüz bu ödül alınmamıştı. R33’te 5,40×’a geriledi. Ardından Artçı Patlama geldi. R34–36’da altı saksı patlamayı güçlendirdiği hâlde tarifin ek getirisi %0,4. Ödül açıkken 22,55, kapalıyken 11,34 hasat/sn var. Açık kolda 4.397 hasadın 2.838’i doğrudan artçı dalgadan. Bu sayıyı net ek hasat kabul edemeyiz, bazılarını başka vuruşlar da toplayabilirdi.
- **10021’de ilk yükseliş çok erken.** R20’de tek Değerli Hasat saksısı, 11 adet 2×3 saksı ve 8,82× kota vardı. Açgözlü Hasat o turun sonunda alındı. R27’den itibaren iki etki kapansa da R30’da 10,15× görüldü. Erken birikimin kaynağını ayırmak için R20 öncesi kararları sınamak gerekiyor.

## Aynı parçalar neden her zaman yetmiyor?

R30 başında en az dört Değerli Hasat ve Açgözlü Hasat olan 34 oyunun beşi kırıldı. Dört saksı sınırı sonuçlara bakılarak seçildi. 34’ünün de botu rezonans arıyordu. Kırılan beş oyunda Kritik Göz de vardı. Aynı üç koşulu sağlayan diğer on oyun 8× görmedi. Kritik Göz’ün katkısı ayrı ölçülmedi.

İmleç farkını azaltmak için bu 34 oyun içinden anlık imleç kullanan 29’una baktık. Her sütun ayrı hesaplanan ortancaları gösteriyor.

| Grup | R30 Değerli Hasat | R26 kota | R27–30 hasat/sn | R27–30 puan/hasat | R30 kota |
|---|---:|---:|---:|---:|---:|
| Kıran 5 | 5 | 7,23× | 5,54 | 82,76 | 9,73× |
| Kırmayan 24 | 5 | 3,48× | 3,67 | 58,68 | 4,56× |

[İki örneğin R27–30 kayıtlarında](olcum/sekiz-karsilastirma.csv) 10291 ve 10656’nın ikisinde de R30’da sekiz 2×3 saksı, beş Değerli Hasat, Kritik Göz ve Açgözlü Hasat vardı.

| Tohum | Nadir ve üstü hasat | Bu hasatların puanı | Nadir ve üstü başına puan | R31–40 zirvesi |
|---|---:|---:|---:|---:|
| 10291 | 544 | 112.260 | 206,36 | 9,46× |
| 10656 | 767 | 81.694 | 106,51 | 7,93× |

10656 daha fazla değerli bitki toplamış. 10291’de ise her biri ortalama 1,94 kat puan getirmiş. Nadir, Destansı ve Efsanevi hasatlar birlikte sayıldı. Tohumlar, ödüller ve karolar farklı. Hangi hücrenin bu farkı yarattığını bu tablodan saptayamıyoruz.

**Sonraki ölçüm önerisi** 10291 ve 10656’da saksı başına Nadir+ hasat sayısını, temel puanı ve gerçekten uygulanan puan çarpanını kaydetmek. Ardından her tarlada sırayla tek saksının Değerli Hasat etkisini kapatıp aynı dönemin toplam puan farkını ölçmek. Böylece beş saksının da katkı yapıp yapmadığını ve oyuncunun yerleşimi değiştirerek nerede fark yaratabileceğini görebiliriz.

## 10168 için güven sınırı

Orijinal gezen imleç R26’da Sınama’yı 6.545 / 2.300 ile geçti, Artçı Patlama’yı aldı ve bir sonraki dönem 3,35×’tan 12,60×’a çıktı. R27–30’da 5.926 hasadın 4.223’ü (%71,3), R31–33’te 4.235 hasadın 2.969’u (%70,1) artçı dalga kaydı taşıyor. Nadir Heyecanı ilk sıçramadan sonra geldi. Ödül kaldırılırsa toplam puanın ne kadar azalacağı açık kaldı.

İlk dört tekrar orijinalden sırasıyla R2, R4, R3 ve R3’te ayrıldı. İki etki açıkken bu kez zirve 4,97× oldu. Gezen imleç eşit uzaklıktaki bitkileri Unity’nin verdiği sırayla seçebiliyordu. Ayrı kontrol grubunda bu eşitliği hücre koordinatıyla çözdük. [Dört yeni tekrar](olcum/gezen-donem.csv) kendi aralarında aynı ilerledi, orijinalden R2’de ayrıldı ve R26’da Sınama’yı 2.143 / 2.300 ile kaybetti. R27 müdahalesine hiçbiri ulaşmadı. Orijinal kayıt kare kare imleç yolunu içermiyor. Bu tohuma etki katsayısı vermiyoruz.

## Doğrulama ve kapsam

- 32 ana tekrar ve 4 imleç kontrolü ayrı Unity kopyasında seri çalıştı. Yedi oyunda iki etki açıkken R1–40 boyunca her turun 24 alanı [taban kaydıyla](olcum/sekiz-taban.csv) eşleşti. Diğer kolların müdahale öncesi geçmişleri de eşleşti. 28 geçerli tekrarda 26 karşılaştırılabilir dönem var. Bunların altısı R27–30 hazırlık dönemi. Müdahale sonrası karşılaştırılan dönem sonlarında boss ödülü listeleri aynı kaldı.
- [Dönem ayrıntıları](olcum/sekiz-donem.csv) hasat hızı, puan/hasat ve kaynakları içerir. [Dört kolun etkileri](olcum/sekiz-etki.csv) aynı dönemleri karşılaştırır. [Etki anahtarları](olcum/BalanceRuns_kiranSekiz_effect.csv) kapatma zamanını gösterir. `greedySpent` kullanım sayısıdır, çarpan kapalıyken de ilerler.
- Önceden kırıldığı bilinen tarlalarda kol başına tek akış sınandı. Müdahale sonrası hasatlar, XP, kartlar ve rastgele sayı tüketimi ayrışabilir. S o akıştaki toplam sonucu ölçer. Kalıcı bir oyun katsayısı ya da insan oyuncuların kırılma olasılığı olarak kullanılamaz. Testler yalnız iki çiftin geç dönem katkısını ayırdı. Oyun dengesi değişmedi.
- [Çözümleyici](../../Tools/Balance/KirilmaOlcer/sekiz.py) proje kökünde `python -B Tools/Balance/KirilmaOlcer/sekiz.py --logs Docs/KirilmaOlcer/olcum --archived` ile arşivi denetler. Gezen imleç için sonuna `--cursor` eklenir. [Unity ölçümünde](../../Tools/Verification/Editor/BalanceRunMeasurement.Eight.cs) iki ayrı giriş var, `RunEightBreaks` ve `RunEightCursor`.

