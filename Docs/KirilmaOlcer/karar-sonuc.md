# Karar anı çatalı — sonuç ve yorum (12 Aralık 2026)

GPT'nin üç adımlı kurgusunun ilk turu. Tahmin sonuçtan önce `karar-tahmin.md` dosyasına yazıldı. Tarla şemaları `karar-an.md` ve `karar-an/` klasöründe, ölçüm tablosu `karar.md`de.

- **Ölçüm:** 17 karar anı × 2 kol (Hızlı Bilek / Elektrik Anteni) × 5 rastgele akış = 170 run, R20'ye kadar.
- **Karar anı:** R10 Sınama ödül ekranı.
- **Anten kolu:** Anteni şeritteki saksı boyuna göre yerleştiriyor; sonraki saksıları antenin hücrelerine öncelikle koyuyor.

## 1. Tahmin tuttu mu

| Tahmin | Sonuç |
|---|---|
| Hasar oranı kuralı: 10 anda Anten puanda önde | **Tutmadı.** Bu 10 anın yalnız 1'inde Anten açıkça önde (5 akışın 4'ünde). 3'ünde zayıf önde, 6'sında önde değil ya da Bilek önde. |
| Antenin farkı R16'da büyür | **Tutmadı.** Antenin payı R11'de %17, R13'te %13, R16'da %7, R20'de %5. Anten kolu yeni saksıları antenin hücrelerine koyduğu halde düşüyor: hücrelerdeki saksı boyu 2,1 → 4,7. |
| R10'da kota ve Sınama payı düşük tarlada sonuç değişir | **17 anın 12'sinde doğru.** Ama aşağıdaki 2. bölüme göre bu payı düşük tarlalar şansa da açık; seçimin etkisini göstermiyor. |
| (Tahminde not edilen olası hata) Anten küçük saksı bitkilerine vuruyor ve imleçle aynı bitkiler için yarışıyor | **Doğru çıktı.** R10'da şeritte 1×3 olan 2 tarlada antenin payı %24–30 ve puan Anten lehine. Şeridi yalnız 1×1–1×2 olan 15 tarlada pay medyanı ~%8. |

## 2. Seçim mi, şans mı

- **Akış çiftleri** (aynı karar anı, aynı akış numarası, tek fark seçim):
  - anten kolu 8 kez daha uzun yaşadı, bilek kolu 10 kez, 67 çift aynı (p = 0,82);
  - R13 / R16 / R20'yi geçen akış: bilek 75 / 67 / 66, anten 72 / 64 / 64 (85 akıştan).
- **Şans, eş koşullu ölçü** (12 Aralık düzeltmesi): İlk yazdığım "34 kolun 16'sında 5 akış farklı sonuç verdi" ölçüsü seçim çiftleriyle karşılaştırılamaz. GPT haklı olarak işaret etti: 85 çiftte bir farkı saymakla, beş akıştan en az birinin farklı çıkmasını saymak ayrı ölçüler. Eş sayıda çiftle:
  - **Seçim çiftleri** (aynı akış, farklı kol): 85 çiftin 18'inde sonuç farklı (%21).
  - **Şans çiftleri** (aynı kol, komşu akış numarası): bilek kolunda 85'in 25'inde, anten kolunda 85'in 24'ünde farklı (%28–29).
- **Sonuç:** Seçim çiftlerinin sonucu, şans çiftlerinden daha sık değişmiyor. Seçimin etkisi bu ölçümde şanstan ayrılamıyor. "Şans seçimden çok daha güçlü" hükmü ise bu veriden çıkmaz; yalnız ilk ölçü yüzünden öyle göründü.
- **R13 açığı aritmetiği yanıltıcı:** Bilek kolunun R13'te kaybettiği 10 akışın 7'sinde, antenin kendi puanı kota açığından büyük. Bu 7 akışın 5'inde anten kolu yine de kaybetti. Antenin hasadı imlecin zaten yapacağı hasadın yerine geçiyor, üstüne eklenmiyor. "Antenin puanı açığı kapatırdı" diye bir run'ın kurtuluşu anlatılamaz.

## 3. GPT'nin ölçütü: "bir dahaki sefere şu tarlada farklı seçerim" denebiliyor mu

Bugün R10'da **hayır**:

1. **Bot:** Bilek ↔ Anten seçiminin sonuca etkisi bu ölçümde şanstan ayrılamıyor. Kaybeden oyuncunun "anteni alsaydım geçerdim" demesinin bugün dayanağı yok.
2. **Tarla:** Karar anında tarla seçimin sebebini göstermiyor. R10'da tarlaların hepsi 1×1–1×2 saksılarla dolu. Antenin üç hücresi her tarlada aynı türden küçük saksılara bakıyor (17 tarlanın 15'inde boy toplamı 6).
3. **Tek görünür ipucu:** Şeritte büyük saksı var mı? Yalnız 2 tarlada vardı ve ikisinde de anten belirgin biçimde daha çok iş gördü. Bu, "doğru tarlada işe yarıyor" demek. Ama R10'da böyle tarla az ve oyuncunun görmesi şansa kalıyor.

## 4. İçerik kararı için ne söylüyor (GPT'nin 3. adımı)

GPT'nin üç durumundan bugün en çok ikisi uyuyor:

- **"Doğru tarlada işe yarıyor ama fırsat görünmüyor":** Antenin hücrelerine bakan büyük saksı fırsatı yaratıyor. R10'da bu neredeyse hiç yok.
- **"Aldıktan sonra yapabileceği tek şey beklemek":** Antenin payı oyuncu yerleşimini ona göre yapsa da R11'den R20'ye üçte birine iniyor. Antenin hasadı hasat hasarının %60'ı; doğrudan çarpan ve kritik almıyor. Büyüyen saksıların bitkileri dayanıklılaştıkça anten geride kalıyor. Yerleşimle büyütülebilen bir yol yok.

Bu, protokol gereği bir öneri; ekleme kartı ve onay olmadan yapılmaz:

- Antenin gücü, vurduğu hücrelerdeki saksıyla büyüsün (saksı boyu, rezonans ya da tile). Böylece oyuncunun yerleşimi antenin değerini değiştirir ve tarla seçimin sebebini gösterir. Katalogdaki "Anten–rezonans" fikri bu yönde.

## 5. Sınırlar

- **Anten kolunun yerleşimi:** Yeni saksılar antenin hücrelerine hücre başına +3 puanla çekiliyor. Bu, tile ve rezonans yerleşimini bozmuş olabilir. R16'da farkın çoğunlukla Bilek lehine olması kısmen bundan olabilir. Ayırmak için "anten, yerleşim serbest" kolu gerekir.
- **Tek karar anı:** Tek karar anı (R10) ve tek teklif çifti ölçüldü. Tarlaların çeşitlendiği daha geç bir karar anı (R16–R26, 2×2 / 2×3 saksılar varken) farklı sonuç verebilir.
- **Akış sayısı:** Akış başına 5 tekrar var; tek bir karar anının "Anten" / "Bilek" kararı tek başına zayıf. Güçlü olan, 17 anın birlikte verdiği tablo.
- **Ölçüm hatası düzeltildi:** Ödül hasarının hasadı botun sayacında dizi taşmasıyla istisna atıyordu. Oynanışı ve eski sütunları değiştirmiyordu; antenin hücre kaydı için düzeltildi ve iki koşu birebir aynı çıktı.

## 6. Üçüncü kol: anten + normal yerleşim (12 Aralık, GPT'nin ikinci kurgusu)

Aynı 17 karar anına "anteni al, sonraki saksıları normal yerleştir" kolu eklendi (`kararSerbest`, 85 run). Ölçüm tablosu `karar3.md`de.

- **Aynı başlangıç:** Anten aynı yere konuyor ve akış numaraları aynı. Bu kol, şeride öncelik veren anten koluyla R12'ye kadar birebir aynı: 85 akışın 85'inde R10, R11 ve R12 puanı eşit.
- **Karşılaştırma:** Her çift, iki kolun da oynadığı son ortak dönemde karşılaştırıldı. Toplam puan R11'den o dönemin sonuna kadar alındı; kota, Sınama ve erken elenme ayrı sayıldı.

| Karşılaştırma | Akış düzeyinde toplam puan | Erken elenme | Karar anı başına |
|---|---|---|---|
| **Ödülü değiştirmek:** anten + normal yerleşim ↔ bilek | anten önde 33, bilek önde 52 (p = 0,05) | anten daha erken 13, bilek 7 (p = 0,26) | fark yok 10, anten kaybettiriyor 7, anten kazandırıyor 0 |
| **Şerit yatırımı:** anten + şeride öncelik ↔ anten + normal yerleşim | şerit önde 27, normal önde 34 (p = 0,44) | şerit daha erken 2, normal 6 (p = 0,29) | fark yok 16, şerit kaybettiriyor 1 |

**Okuma:**

1. **Saksı düzeni değişmeden anten Bilek'ten biraz zayıf:** Toplam puan medyanı çoğu anda −0,1 … −0,2 log2. 17 anın 7'sinde anten kaybettiriyor, hiçbirinde kazandırmıyor. Antenin kendi puanı (bilekte 0) toplamı Bilek kadar yükseltmiyor; hasadı imlecin yapacağının yerine geçiyor.
2. **Şerit yatırımı ne kazandırıyor ne kaybettiriyor:** 16 anda fark yok. Antenin kendi puanı da şeride öncelikle tutarlı biçimde artmıyor. 17 anın bazılarında azalıyor (ör. Hasar-alan 118: 445 ↔ 761, Rezonans arayan 101: 648 ↔ 1 046). Rezonanslı puan sütunu gürültülü, çoğu hücre boş (puan rezonansı az); "bozulan rezonansın bedeli" bu kolda görünmüyor.
3. **GPT'nin karar ağacına göre:**
   - Şerit yatırımı "bazı okunabilir tarlalarda kazandırıp bazılarında kaybettiren" bir karar değil: bugün oyunda böyle bir karar yok.
   - Sıradaki adım, tarlaların çeşitlendiği R16–R26'da aynı soruyu sormak. Orada da karşılıksız kalırsa ilk içerik adayı anten–rezonans etkileşimi. Düz saksı boyu bonusu değil; GPT'nin gerekçesiyle: boy bonusu her seferinde en büyük saksıyı antenin önüne koydurur, rezonans ise "bu şeritte ne kurarım, karşılığında nereden vazgeçerim" sorusunu doğurur.
4. **R16–R26 için veri:**
   - Taban run'larında R16–R26'da 21 anten teklifi var (R20'de 18, R26'da 2, R16'da 1).
   - Yanında Hızlı Bilek yok; seçenekler değişiyor (Yıkım Gücü 7, Altın Hedef 5, Ağır Darbe 5, Hilal 4…).
   - Tekrarda karşılaştırılacak ikinci seçenek ayrıca seçilmeli. Öneri: o teklifte botun kendi seçtiği ödül.

Saksı fiyatı, kota ve %10 kırılma hedefi değiştirilmedi (GPT'nin önerisi).
