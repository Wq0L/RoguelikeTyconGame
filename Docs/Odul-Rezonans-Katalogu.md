# Sınama ödülleri ve rezonans kataloğu (5 Aralık 2026)

Amaç: Elimizdekileri tek yerde görmek, nelerin birleşince ne çıkardığını okumak ve "buna bunu ekleyelim" kararlarını vermek. Kararlar `Docs/Denge-Protokolu.md` yoluyla dengeye girer.

Kaynaklar:
- `Assets/ScriptableObjects/BossRewards/GecOyunV1/BossRewardPool_GecOyunV1.asset` (güncel havuz),
- ödül asset'leri ve oyundaki adları (`GameText.csv`),
- `Assets/Resources/ResonanceRules.asset`.

Ödül hasarı yüzdeleri (anten, hilal vb.) etki asset'lerinden okundu; ayrıntısı ödül kartındaki notta.

---

## 1. Özet

| | Sayı |
|---|---|
| Havuzdaki Sınama ödülü | **31**: Erken 7 (R1+), Orta 12 (R12+), Güçlü 12 (R22+) |
| Bugün bedelli olan | **3**: Bol Seçenek, Saksılara Güven, Dolunay |
| Aile zinciri (ön koşullu) | 2: Hilal → Büyüyen Ay → Dolunay · Elektrik Anteni → İletken Hat → Kapalı Devre |
| Dışlama grubu (birini alınca öbürü gelmez) | 2: Hasat Ritmi ⊕ Zincir Hasat · Bol Seçenek ⊕ Saksılara Güven |
| **Puanı doğrudan çarpan ödül** | **0** |
| Rezonans kuralı | **10**, puana dokunan **2**: Şöhret, Değerli Hasat |

**En önemli gözlem:** Bugün hiçbir Sınama ödülü puanı doğrudan çarpmıyor. Ödüller oyunu yalnız "daha çok ve daha hızlı hasatla" kırabiliyor:
- tempo, alan ve hasar,
- davranışlar,
- ödül hasarı,
- nadirlik.

Puan tarafında tek çarpan rezonans, o da ×3 ile sınırlı. Bu yüzden kırılmayı bugün seçimsiz düz büyüme taşıyor; ne rezonans ne ödüller.

---

## 2. Sınama ödülleri

Eksen kısaltmaları:
- **T:** tempo ve alan
- **H:** doğrudan hasar
- **D:** davranış (patlama, elektrik, kasırga, bumerang)
- **Ö:** ödül hasarı (vuruşu "senin vuruşun" sayılmaz, saksı bonusu almaz)
- **N:** nadirlik
- **X:** XP ve seçim
- **E:** ekonomi ve üretim

### Erken (R1'den itibaren, 7)

| Ödül | Ne yapar | Yığın | Ön koşul / grup | Eksen | Bedel |
|---|---|---|---|---|---|
| Keskin Bıçak | Doğrudan vuruş hasarı ×1,25 | 3 (×1,95) | — | H | — |
| Hızlı Bilek | Saldırı aralığı ×0,85 | 3 (×0,61) | — | T | — |
| Bereketli Toprak | Üretim aralığı ×0,85 (yalnız tarla boş kalıyorsa çıkar) | 3 | — | E, N (taşma nadirliğe döner) | — |
| Nadir Tohum | Nadirlik +10 puan | 3 (+30) | — | N | — |
| Tecrübe Tohumu | Hasattan gelen XP ×1,25 (R30'dan sonra çıkmaz) | 2 | — | X | — |
| Elektrik Anteni | Tarla kenarına anten: 2,5 sn'de bir baktığı 3 hücreye hasat hasarının %60'ı | 1 | anten ailesinin başı | Ö | — |
| Hilal | 6 doğrudan vuruşta bir imleç halkasından hilal fırlar (3 birim, hasat hasarının %80'i) | 1 | hilal ailesinin başı | Ö | — |

### Orta (R12'den itibaren, 12)

| Ödül | Ne yapar | Yığın | Ön koşul / grup | Eksen | Bedel |
|---|---|---|---|---|---|
| Kolay Tetik | Var olan davranış şansları ×1,35 | 3 (×2,46) | davranış saksısı | D | — |
| Ağır Darbe | Kritik çarpanı +0,75 | 2 | — | H | — |
| Kritik Göz | Kritik şansı +12 puan | 3 | — | H | — |
| Nadir Avcısı | Nadir ve üstü bitkiye doğrudan hasar ×1,5 | 2 (×2,25) | — | H | — |
| Güçlü Saksılar | Davranış hasarı ×1,3 | 3 (×2,2) | davranış saksısı | D | — |
| İletken Hat | Karşı kenara ikinci anten; aradaki hat %45 vurur | 1 | Elektrik Anteni | Ö | — |
| Büyüyen Ay | Hilal 4 birim gider, hasat ettikçe büyür ve güçlenir | 1 | Hilal | Ö | — |
| Sıçrayan Kritik | Kritik, vuruşun değmediği bir bitkiye sıçrar (%30) | 1 | — | Ö | — |
| Ayna Göktaşı | Kendi hasatların göktaşı düşürür (%50) | 1 | — | Ö | — |
| Taşan Hasar | Öldürdüğün bitkiden artan hasar komşuya taşar (%50) | 1 | — | Ö | — |
| Nadir Heyecanı | Nadir+ hasattan sonra 4 sn davranış şansları ×1,25 | 1 | davranış saksısı | D | — |
| Açgözlü Hasat | Bir saldırıda ≥ 3 doğrudan hasat → sonraki saldırı ×1,5 | 1 | — | H | — |

### Güçlü (R22'den itibaren, 12)

| Ödül | Ne yapar | Yığın | Ön koşul / grup | Eksen | Bedel |
|---|---|---|---|---|---|
| Geniş Savuruş | Vuruş yarıçapı ×1,32 | 2 (×1,74) | — | T | — |
| Dev Tırpan | Doğrudan vuruş hasarı ×1,6 | 1 | — | H | — |
| Çevik Bilek | Saldırı aralığı ×0,7 | 1 | — | T | — |
| Artçı Patlama | Patlamanın kenarından ikinci dalga | 1 | patlama saksısı | D | — |
| Çifte Akım | Her elektrikten sonra ikinci dalga | 1 | elektrik saksısı | D | — |
| Hasat Ritmi | 5 doğrudan hasatta bir: sıradaki vuruş ×1,5 hasar ve ×1,5 yarıçap | 1 | ⊕ Zincir Hasat | H, T | — |
| Zincir Hasat | Davranış öldürmesi yeni davranış tetikler (%75 / %50) | 1 | ⊕ Hasat Ritmi | D | — |
| Bol Seçenek | Seviye başına +1 seçim | 1 | ⊕ Saksılara Güven | X | **Doğrudan hasar ×0,8** |
| Saksılara Güven | Davranış hasarı ×1,5 | 1 | ⊕ Bol Seçenek | D | **Seviye başına −1 seçim** |
| Kapalı Devre | Hat davranışlı saksıya değince ek vuruş (%60) | 1 | İletken Hat | Ö | — |
| Dolunay | Her hilalle büyük bir ek hilal (%70) | 1 | Büyüyen Ay | Ö | **Saldırıların kısa duraklaması** |
| Çifte Tetik | Tetiklenen davranış bir kez daha çalışır (%50) | 1 | davranış saksısı | D | — |

---

## 3. Rezonans kuralları (10)

Sayım saksının **kendi altındaki** hücrelerden yapılır:
- 1×1 saksı hiç rezonans kuramaz.
- 4'lü basamak ancak 2×2 ve 2×3 saksıda mümkün.
- Stat başına yalnız en güçlüsü geçer; basamaklar ve saksılar birbirini çarpmaz.

| Kural | Gereken karolar | Etki (basamak basamak) | Eksen | Puana etkisi |
|---|---|---|---|---|
| **Şöhret** | 2 / 3 / 4 Enerji | Puan ×1,5 / ×2 / ×3 | Puan | **Doğrudan** |
| **Değerli Hasat** | 2 Enerji + 1 Kristal | Nadir+ bitkinin puanı ×3 | Puan | **Doğrudan** (Şöhret'le çarpılmaz, büyüğü geçer) |
| Kristal Bahçe | 2 / 3 / 4 Kristal | Nadirlik +10 / +20 / +35 | N | Dolaylı (nadir bitki daha çok puan) |
| Nadir Fidanlık | 2 Kristal + 1 Verimli | Nadirlik +25 ve üretim ×0,85 | N, E | Dolaylı |
| Odak | 2 / 3 / 4 Hasar | O saksının bitkilerine doğrudan hasar ×1,5 / ×2 / ×3 | H | Yok |
| Güçlendirilmiş Hasat | 1 / 2 Hasar + herhangi bir davranış karosu | Davranış hasarı ×1,5 / ×2 | D | Yok |
| Bilgelik | 2 / 3 / 4 Su | XP ×1,5 / ×2 / ×3 | X | Yok |
| Elektrik Bilgisi | 2 Su + 1 Elektrik | Elektrikle ölen bitkinin XP'si ×10 | X | Yok |
| Bolluk | 2 / 3 / 4 İkiz | Kaynak ×1,25 / ×1,5 / ×2 | E | Yok |
| Verimli Toprak | 2 İkiz + 1 Verimli | Kaynak ×2 | E | Yok |

---

## 4. Bugün neler birleşince ne çıkıyor (yollar)

| Yol | Karolar ve rezonans | Sınama ödülleri | Ne çıkıyor | Not |
|---|---|---|---|---|
| **Tempo / alan** | — | Hızlı Bilek ×3, Çevik Bilek, Geniş Savuruş ×2, Hasat Ritmi | Hasat/sn; oyunun hissi | Herkes alıyor; bugünkü seçimsiz kırılmanın bir ayağı. Denge için dokunulmaz |
| **Doğrudan hasar** | Hasar karoları + Odak | Keskin Bıçak ×3, Dev Tırpan, Nadir Avcısı, Kritik Göz, Ağır Darbe, Açgözlü Hasat | Nadir bitkileri tek vuruşta kesmek | Sıradan bitki R18'den sonra zaten tek vuruşta ölüyor; geç oyunda boşa gidiyor |
| **Patlama** | Patlama karoları + Güçlendirilmiş Hasat | Kolay Tetik, Güçlü Saksılar, Artçı Patlama, Zincir Hasat, Çifte Tetik, Nadir Heyecanı, Saksılara Güven | Davranış öldürmeleri (R25'te öldürmelerin ~%56'sı) | Puan başına değil, hasat sayısıyla büyüyor |
| **Elektrik** | Elektrik karoları + Güçlendirilmiş Hasat + Elektrik Bilgisi (XP) | Kolay Tetik, Güçlü Saksılar, Çifte Akım, anten ailesi, Kapalı Devre | Aynı + XP | Elektrikçi çiftçinin kazancı bugün boş (bilerek açık bırakılan deneme) |
| **Hilal** | — | Hilal → Büyüyen Ay → Dolunay, Sıçrayan Kritik, Taşan Hasar | İmleçten fırlayan ödül hasarı | Rezonansla hiç bağı yok (Hilal–rezonans kuralı Bölüm 3.8'den beri onay bekliyor) |
| **Nadirlik / puan** | Kristal + Kristal Bahçe / Nadir Fidanlık; Enerji + Şöhret; Enerji + Kristal → Değerli Hasat; büyük saksılar | Nadir Tohum ×3, Bereketli Toprak (taşma) | Hasat başına puan | Puana giden tek yol bu, ama tavanı ×3 ve bot bu yolu kovalamıyor |
| **Ekonomi / XP** | Su + Bilgelik; İkiz + Bolluk / Verimli Toprak | Tecrübe Tohumu, Bol Seçenek | Daha çok kart ve kaynak | Dolaylı |

---

## 5. Rezonansla ve Sınama ödülleriyle kırmak iyi olur mu?

**Evet, ama ikisinin rolü farklı olmalı.** Başarılı oyunlarda kırılma, oyuncunun kurduğu katmanlardan ve bir "sayı ekseninden" doğuyor (Balatro'da jokerler ve elde tutulan kartlar, CloverPit'te tılsımlar ve spin başına desen). Bizde bunun karşılığı:

| Parça | Rolü | Neden |
|---|---|---|
| **Rezonans** | Kırılmanın **yeri** | Tarlada, seçimle ve yerleşimle kurulur; imleci gezdirir. Sayı ekseni (altındaki her karo ayrı çarpar) buraya gelir |
| **Sınama ödülü** | Kırılmanın **anahtarı ve zamanı** | Aşamalar kırılmanın ne zaman mümkün olacağını zaten belirliyor: Erken R1+, Orta R12+, Güçlü R22+. Güçlü ve bedelli bir ödül, oyuncunun "şimdi kırmaya gidiyorum" dediği an olur |
| **Ağaç** | Taban güç | Herkese gelir; kırılma kaynağı olmamalı |

**"Ne zaman kırılacağını seçebilmek" tam olarak şu demek:**
- Güçlü ödüller rezonansı büyüten ve bir şey götüren ödüller olur.
- Oyuncu bedelli ödülü alırsa kırma yoluna girer; almazsa bedelsiz seçenekle güvenli oynar.
- Ödüller R22'den önce gelmediği için kırılma en erken R22'den sonra mümkün olur. Hedeflenen pencere R30–R40.

---

## 6. Bedel taslağı ("bir şey götürsün")

Değerler ölçümden sonra konacak. Kural şu: bedel, ödülün M katkısının kabaca yarısını götürür ve ödülden farklı bir ekseni vurur. Tablo yalnız eşleştirme önerisi. Her satıra senin "✓ / ✗ / değiştir" kararın gerekiyor.

İlkeler (`Docs/Kirilma-Tasarimi.md` 6.2):
- Erken havuz bedelsiz kalır.
- Orta havuzda yalnız aile devamları bedelli olur.
- Güçlü havuzun çoğu bedelli olur.
- Her teklifte en az bir bedelsiz seçenek bulunur.
- Hareket statları bedel olarak kullanılmaz.

| Ödül (aşama) | Verdiği | Önerilen bedel | Neden bu bedel | Karar |
|---|---|---|---|---|
| Dev Tırpan (G) | Doğrudan ×1,6 | **Sınama Ölçeri açılır** (Sınama hedefi gücünü izler, en çok +%50) | Büyük ham güç; karşılığında Sınama da ciddileşir | |
| Çevik Bilek (G) | Aralık ×0,7 | **Saksı fiyatları ×1,3** | Hızlı vuruş, yavaş yayılma; tempo hissi korunur | |
| Geniş Savuruş (G) | Yarıçap ×1,32 | **Sonraki 2 dönem seviye kartında 2 seçenek** (süreli) | Alan büyür, yapı kurma hızı kısa süre yavaşlar | |
| Artçı Patlama (G) | Patlamaya ikinci dalga | **Elektrik ailesi kart havuzundan çıkar** | Yolu seçtirir: patlamaya bağlanırsın | |
| Çifte Akım (G) | Elektriğe ikinci dalga | **Patlama ailesi kart havuzundan çıkar** | Aynı, tersi | |
| Zincir Hasat (G) | Davranış zinciri | **Sonraki Sınama hedefi ×1,25** | Kısa süreli baskı; zincir kurulana kadar risk | |
| Çifte Tetik (G) | Davranış tekrarı | **Sonraki Sınama ödülünde 2 seçenek** | Bir sonraki gücü kısar | |
| Kapalı Devre (G) | Hat ek vuruşu | **Kapris olayları bir dönem erken / sık** | Anten yolunun son halkası; tarla riskli olur | |
| Dolunay (G) | Büyük ek hilal | **Mevcut: saldırı duraklaması** (yeterli olabilir) | Zaten bedelli | |
| Bol Seçenek / Saksılara Güven (G) | Seçim takası | **Mevcut** | Zaten bedelli | |
| Hasat Ritmi (G) | Ritim | **Bedelsiz kalsın** | Güçlü havuzdaki bedelsiz seçenek | |
| Büyüyen Ay, İletken Hat (O) | Aile devamı | **Bedelsiz** (öneri) | Aileye girişi kolay tutar; bedeli ailenin son halkası taşır | |
| Diğer Orta ödüller | — | **Bedelsiz** | Orta aşama oyunu öğretir | |

---

## 7. Rezonansa ne eklesek? (puan yolları ve ödül bağları)

Bugün puana giden tek aile Enerji (ve Enerji + Kristal). Islanders ilkesi: aynı aileyi yığmak doyar, farklı aileleri birleştirmek ödüllenir. Her aileye puana giden bir yol önerisi (adlar ve sayılar taslak, içerik senin):

| Öneri | Gereken | Etki | Hangi yolu besler | Kova |
|---|---|---|---|---|
| Enerji sayı ekseni | Altındaki her Enerji karosu | Karo başına ayrı çarpan (ör. ×1,1–×1,5) | Enerji | Karo |
| Enerji + Su | 2 Enerji + 1 Su | Puan ve XP birlikte (ör. ×2) | Ekonomi → puan | Rezonans (tarif) |
| Kristal + İkiz | 2 Kristal + 1 İkiz | Nadir+ hasat bir kez daha sayılır | İkiz yolu | Karo / tekrar |
| Hasar + davranış → puan | Güçlendirilmiş Hasat'ın puan basamağı | Davranışla ölen bitkinin puanı ×1,5 | Patlama, elektrik | Rezonans |
| Verimli + Enerji | 2 Verimli + 1 Enerji | Taşan üretim puana döner | Üretim | Rezonans |
| Yükseltici karo (yeni aile) | Komşu saksı | Komşunun rezonans kovası ×2 ya da bir basamak yukarı | Hepsi | Yükseltici |

**Sınama ödülü ↔ rezonans bağları** ("buna bunu ekleyelim"):

| Öneri | Ne yapar | Aşama / bedel |
|---|---|---|
| Rezonans kovası ×1,5 | Bütün rezonansların puan kovası güçlenir | Güçlü · bedel: Sınama Ölçeri |
| Yükseltici garanti | Sonraki kart ekranında bir yükseltici karo garanti | Orta · bedelsiz |
| Rezonans seviyesi | Rezonansı olan bir ailenin katsayıları yükselir (×1,5 / 2 / 3 → ×1,75 / 2,5 / 4) | Güçlü · bedel: bir karo ailesi havuzdan çıkar |
| Hilal–rezonans | Hilal rezonanslı saksının üstünden geçince o saksının rezonansı bir kez tetiklenir | Orta · (Bölüm 3.8'den beri onay bekleyen fikir) |
| Anten–rezonans | Anten, rezonanslı saksılara vurduğunda ek puan | Orta |

---

## 8. Karar sırası (önerilen)

1. **Bedel eşleştirmesi (6. bölüm):** Her satıra ✓ / ✗ / değiştir yazarsın.
2. **Rezonans ekleri (7. bölüm):** Hangileri girsin, hangi sırayla. Her biri bir ekleme kartı olur.
3. **Taban ölçümü bitince:** Her ödülün gerçek M katkısı belli olur. Bedel büyüklüğü ona göre konur ve protokolle ölçülür.

Taban ölçümü bu kararları beklemiyor; sürüyor. Kararlar geldiğinde ilk deneme profili (Run50_GecOyunV1 kopyası) bunlarla kurulur.
