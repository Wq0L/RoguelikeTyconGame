# Karar anı — sonuçtan önce yazılan tahmin

Yazıldı: 12 Aralık 2026. `kararCatal` henüz koşturulmadı. Bu dosya sonuç geldikten sonra değiştirilmez; karşılaştırma `karar.md`de.

**Kaynak:** `karar-an.md`. 17 karar anının R10 tarlası ve göstergeleri var. Teklifte Elektrik Anteni ve Hızlı Bilek yan yana.

**Açıklama:** Bu 17 andan 6'sının taban sonucunu (botun kendi seçimiyle) daha önce `fiyat2.md` tablosunda gördüm. Bunlar Davranış 116 / 117, Patlama 116 / 117, Elektrik 117 ve Hasar-alan 118. İki kolun sonucunu hiçbir anda bilmiyorum.

## 1. Tarlada görünen

- **Tarla:** R10'da hiçbir tarlada 2×2 ya da 2×3 saksı yok. 17 tarlanın 15'i yalnız 1×1 ve 1×2'den oluşuyor, 2'sinde birer 1×3 var.
- **Anten şeritleri:** Antenin en iyi şeridi her tarlada 3 saksı hücresine bakıyor. Boy toplamı 15 tarlada 6, 2 tarlada 9.
- **Sonuç:** Antenin vuracağı üç hücreye bakınca tarladan tarlaya belirgin bir fark görünmüyor. Oyuncu açısından seçimi ayıran görünür ipucu iki şey:
  1. tarlanın ne kadar kalabalık olduğu (doluluk: %47–77);
  2. kotanın ne kadar rahat olduğu (R10 kotası 1,5–2,9×, Sınama 1,6–5,6×).
- **Gizli bilgi:** Şeridin R10'da imleçle verdiği puanın tarla puanındaki payı %8 ile %32 arasında değişiyor. Oyuncu bunu doğrudan göremez.

## 2. Kural

İki seçeneğin ekleyeceği hasarı karşılaştırıyorum:

- **Anten:** 3 hücreye 2,5 sn'de bir, hasat hasarının %60'ı. Kritik ve doğrudan çarpan yok. Hücrede bitki varken işe yarar, bu yüzden doluluk ile çarpılır:
  `anten = 3 × 0,6 × hasar ÷ 2,5 × doluluk`
- **Hızlı Bilek:** Saldırı aralığı ×0,85, yani doğrudan hasar akışı +%17,6:
  `bilek = 0,176 × vuruş × hasar × doğrudan çarpan × (1 + kritik × (kritik çarpanı − 1)) ÷ aralık`
- **R = anten ÷ bilek**

| R | Beklenen |
|---|---|
| ≥ 1,20 | Anten R13 dönem puanında önde |
| ≤ 0,90 | Bilek önde |
| Arada | Belirsiz |

**Sonucun değişmesi:**
- **Sonuç değişebilir:** Yalnız R13 duvarına yakın tarlalarda. Ölçüt: R10 kotası < 1,8× ve R10 Sınaması < 2,3×.
- **Sonuç değişmez:** Diğerlerinde iki kol da R13'ü geçer, sonuç farkı beklenmez.

**R16:** Anten kolu sonraki saksıları (ilk 1×3, sonra 2×2) antenin hücrelerine koyuyor. Bu yüzden antenin farkı R16'da R13'tekinden büyük olmalı. Bilek'in katkısı sabit.

## 3. Karar anı başına tahmin

| # | Yön | Tohum | R | Puan tahmini | Sonuç değişebilir mi |
|---|---|---|---|---|---|
| 1 | Davranış yönü | 104 | 1,35 | Anten | evet (1,79× / 2,15×) |
| 2 | Davranış yönü | 116 | 1,39 | Anten | hayır |
| 3 | Davranış yönü | 117 | 1,42 | Anten | evet (1,67× / 2,27×) |
| 4 | Elektrik yolu | 104 | 1,23 | Anten | hayır |
| 5 | Elektrik yolu | 117 | 1,36 | Anten | evet (1,65× / 1,60×) |
| 6 | Hasar-alan | 101 | 1,12 | belirsiz | hayır |
| 7 | Hasar-alan | 104 | 1,00 | belirsiz | hayır |
| 8 | Hasar-alan | 118 | 1,36 | Anten | evet (1,63× / 2,17×) |
| 9 | Patlama yolu | 104 | 1,21 | Anten | hayır |
| 10 | Patlama yolu | 116 | 1,44 | Anten | evet (1,76× / 2,25×) |
| 11 | Patlama yolu | 117 | 1,31 | Anten | evet (1,67× / 2,20×) |
| 12 | Rezonans arayan | 101 | 1,18 | belirsiz | hayır |
| 13 | Rezonans arayan | 104 | 0,98 | belirsiz | hayır |
| 14 | Rezonans arayan | 118 | 1,16 | belirsiz | hayır |
| 15 | Rezonansı yok sayan | 101 | 1,16 | belirsiz | evet (1,51× / 1,98×) |
| 16 | Rezonansı yok sayan | 104 | 1,01 | belirsiz | hayır |
| 17 | Rezonansı yok sayan | 118 | 1,44 | Anten | hayır |

**Özet tahmin:**
- **Puan:** 10 anda Anten önde, 7 anda belirsiz, hiçbir anda Bilek önde değil.
- **Sonuç:** Sonuç 7 anda değişebilir, 10 anda değişmez.
- **Sınırı:** Kural yalnız ham hasar akışına bakıyor. Antenin küçük saksı bitkilerine vurduğunu ve imleçle aynı bitkiler için yarıştığını ayrıca hesaba katmıyor (doluluk bunu kabaca karşılıyor). Kural tutmazsa en olası neden bu.

## 4. Oyuncu sınaması için

`karar-an/` klasöründeki şemalarda yalnız oyuncunun karar anında görebileceği bilgiler var:
- tarla ve saksılar;
- tile'lar;
- antenin yeri ve vurduğu 3 hücre;
- doluluk, kota, Sınama ve saldırı aralığı.

**Önerilen sınama:**
- **Tarlalar:** Bir oyuncuya iki tarla gösterilir. Biri tahminde "Anten" ve sonucun değişebildiği bir an, diğeri "belirsiz" ve sonucun değişmediği bir an olur.
- **Soru:** "Hangisini alırdın, neden?"
- **Karşılaştırma:** Oyuncunun gerekçesi bu dosyadaki kuralla ve `karar.md`deki bot sonucuyla karşılaştırılır.
