# Kırılma ve güç çizgisi tasarımı (taslak v1.1)

Tarih: 5 Aralık 2026 (v1.1: saksı, karo önizlemesi ve bedelli ödül kararları işlendi). Dayanak: `reports/Roguelike güç ve zorluk eğrisi.md` ve `reports/Kotalı roguelike kırılma eşiği.md` (25 başarılı oyun, ERIGONE kol envanteri, bot ölçümü).

Etiketler:
- **[Karar]**: Geliştiricinin onayladığı yön.
- **[Öneri]**: Bu belgenin önerdiği ayrıntı ya da başlangıç sayısı. Botla ve Play testiyle ayarlanacak.
- **[Rafta]**: Şimdilik yapılmayacak.
- **[Bugün]**: Koddaki ya da ölçümdeki mevcut durum.

Bu belgede hiçbir şey henüz koda geçmedi.

---

## 0. Genel olay

Bir run, oyuncunun puan/sn'si ile kota arasındaki yarış.

**[Bugün]** Herkes aynı gücü aynı round'larda alıyor: ağaçtan açılan büyük saksılar, tempo ve yarıçap düğümleri, Sınama ödülleri. Bu yüzden oyun **herkes için R15–R30'da kırılıyor**. Bot R28'de kotayı 6 kat aşıyor, R35'ten sonra güç büyümesi duruyor. Kırılmayı oyuncu kurmuyor, kendiliğinden geliyor.

Başarılı kotalı oyunlarda (Balatro, CloverPit, Luck be a Landlord ve diğerleri) tablo tersine:
- Ortalama oyuncu kotanın biraz üstünde oynar; kota her zaman bir şey ister.
- Kırılma run'ın %60–80'inde, oyuncunun **kendi kurduğu** birbirini çarpan katmanlarla gelir.
- Bu katmanları üsse çeviren bir **sayı ekseni** vardır. Balatro'da elde tutulan kart sayısı, CloverPit'te spin başına desen sayısı.
- Kıranlar son hedefi ~10 kat aşar ve bunu anlatır. Kırınca da devam edecek bir hedef vardır: zorluk kademeleri, sonsuz mod.

ERIGONE için hedef **[Karar]**:

| | Kim | Ne zaman | Ne kadar |
|---|---|---|---|
| Ortalama oyuncu (P50) | Rezonansı az kullanan, sıradan yapı | Bütün run | Kotanın 1–2 katı; kota hep bir şey istiyor |
| İyi kuranlar (P90, oyuncuların ~%10'u) | Saksı + karo + rezonansı birlikte kuran | **R30–R40** | En az bir tam dönem boyunca kotanın ≥ 8 katı; R50'de 10–30 katı |
| Zayıf run'lar (P10) | Yanlış yön, kötü şans | R26–R45 arası | Bir kotada kaybedebilir |

Bunu kuran beş parça var:
1. Saksılar ödünleşime dönüşür: küçükler hızlı üretir, büyükler yavaş üretir ama altına daha çok karo alır.
2. Bir sayı ekseni gelir: saksının altındaki her puan karosu kendi çarpanını ayrı uygular.
3. Rezonans çarpan kovalarına bölünür ve 3–4 ayrı kırılma yolu doğar.
4. Seçimsiz büyüme geri alınır.
5. Kırınca devam: bedelli güçlü Sınama ödülleri (zorluk ödülün içinde), kırılma görevleri, sınırsız mod.

Hepsi tek bir ölçüyle izlenir.

### Ortak ölçü: M

**M = log2(ölçülen puan/sn ÷ kotanın gerektirdiği puan/sn)**

| Kota karşısında puan/sn | M |
|---|---|
| Kotanın tam karşılığı | 0 |
| 2 katı | +1 |
| 8 katı | +3 |

Bu ölçüde çarpanlar toplanabilir: ×2 = +1, ×1,5 ≈ +0,58. Böylece skill tree, karo, rezonans ve Sınama ödülleri aynı tabloya yazılır ve "bu kol bu fazda talebin ne kadarını ödedi" tek bir bölmeyle cevaplanır.

---

## 1. Saksılar: küçük hızlı, büyük yavaş ama çok yuvalı

**[Karar]** Büyük saksının üretim süresi uzar, küçükler hızlı üretir, büyükler altına daha çok buff alır.

**[Bugün]**
- Bütün saksılar 8 sn'de bir üretiyor. Saksının her hücresi ayrı bir üretim noktası.
- Büyük saksılar ayrıca daha iyi nadirlik tablosuna sahip. 1×2 saksıda hasat başına beklenen taban puan 1,72, 2×3 saksıda 9,75 (×5,7).
- Yani 2×3 her bakımdan üstün. 1×3 / 2×2 / 2×3 kilitleri ağaçta 30 / 80 / 200 altın.
- Bu, R10–R25'teki güç artışının ~%30'unu seçimsiz veriyor.
- Ayrıca 1×1'in tablosu (3,45) 1×2'den (1,72) iyi; ayrıca bakılmalı.

**[Karar, 5 Aralık]** Büyük saksı **nadirlik avantajını korur**, ama üretim süresi küçüklerden uzun olur. Küçükler hızlı ve sık üretir; büyükler yavaş, daha değerli bitki verir ve altına daha çok karo alır.

**[Öneri] Denge kuralı:** Altında hiç karo yokken büyük saksı hücre başına puan/sn'de küçüklerden **en çok ~1,5 kat** önde olsun. Bugün nadirlik farkı tek başına ~×5,7. Nadirlik avantajını uzun üretim süresi dengeler. Büyük saksının asıl üstünlüğü şunlardan gelsin:
- **Yuva sayısı:** altına giren karo sayısı, yani sayı ekseninin tavanı ve rezonans kapasitesi.
- **Daha değerli ama seyrek bitki:** imleç büyük saksıya daha seyrek uğrar, uğradığında daha çok alır.

| Saksı | Yuva (hücre) | Nadirlik tablosu | Üretim süresi (başlangıç önerisi) | Rol |
|---|---|---|---|---|
| 1×1 | 1 | Bugünkü | ~5 sn | Erken, sık uğranan, rezonans yok |
| 1×2 | 2 | Bugünkü | ~6 sn | İlk ×1,5 rezonans (öğretici an) |
| 1×3 | 3 | Bugünkü (iyi) | ~10 sn | Hat şeklinde 3'lü rezonans |
| 2×2 | 4 | Bugünkü | ~10 sn | 4'lü rezonans |
| 2×3 | 6 | Bugünkü (en iyi) | ~14 sn | Sayı ekseninin tavanı; kırılma saksısı |

Süreler, denge kuralını tutturacak şekilde botla ayarlanır. Ölçüt: saksı tipinin seçimsiz güç payı R11–R25'te en çok %10. 1×1 ile 1×2 tablolarının ters durması (1×1 daha iyi) ayrıca düzeltilecek.

**Yan etki (istenen):** Küçük saksılar sık uğranan, büyükler arada bir uğranan yerler olur. Tarlada bir imleç ritmi doğar; tek noktaya park etmek kazandırmaz.

---

## 2. Sayı ekseni: altındaki her puan karosu ayrı çarpar

**[Bugün]** Saksının puan çarpanı `1 + Hasat Rekoru + Σ Enerji` şeklinde **toplanıyor**. Rezonans tek basamak (×1,5 / ×2 / ×3, stat başına en güçlüsü). Çarpanı üsse çeviren bir sayı yok.

**[Karar]** Sayı ekseni kurulacak.

**[Öneri]** Saksının altındaki her puan karosu kendi çarpanını ayrı uygulasın.

| Enerji karosu | Karo başına çarpan (başlangıç önerisi) | 2×3 altında 6 tane |
|---|---|---|
| Sıradan | ×1,10 | ×1,77 |
| Nadir | ×1,15 | ×2,31 |
| Destansı | ×1,20 | ×2,99 |
| Efsanevi | ×1,30 | ×4,83 |
| Efsanevi, seviye 3 (bonus ×1,75) | ×1,53 | ×12,8 |

Neden bu:
- **Tavanı saksı boyu koyuyor.** En çok 6 yuva var, ayrıca sınır gerekmiyor.
- **Seçime bağlı.** Hangi kartı aldığın ve saksıyı nereye koyduğun belirliyor.
- **Okunur.** Her karo "×1,2" der; toplamı saksının üstünde tek sayı olarak görünür.
- **Senin saksı kararınla birebir uyuşuyor.** Büyük saksı yavaş ama 6 yuvalı, kırılmanın yeri o.

Aynı ilke diğer yollara da kendi biçimiyle uygulanır (aşağıda 3.2).

### 2.1 Kart teklifi: rastgele kalsın, ama görünür ve akıllı olsun

**[Bugün]** Kart seçilince karo uygun hücrelerden **rastgele** birine düşüyor (`ProgressionManager.cs` ~285). Oyuncu da bot da yeri bilmiyor. 6 eşleşen karoyu tek saksının altına toplamak bu yüzden neredeyse imkânsız.

**[Karar, 5 Aralık]** Kartın düşeceği yer **kartın üstüne gelince görünecek**. Rastgelelik kalır, ama yer önceden belli olur. Geliştiricinin ifadesiyle: "Build kurabilme açısından güzel geri bildirim hissi."

Bölüm 2.2 bunun hesabını ve gösterimini anlatıyor.

**[Öneri] Akıllı dağıtım:**
- **Üç tekliften en az biri var olan aynı aile karosunun yanına düşsün.** Böylece kümeler büyüyebilir ve ilk ×1,5 rezonans R3'e kadar kurulabilir.
- **En az biri saksıların dışında, boş bir bölgeye düşsün.** İmleci gezdirecek ve yeni saksı koyduracak bir neden olsun.
- **Faz kapıları:**
  - Efsanevi Enerji ve Kristal R20'den önce gelmesin.
  - Yükseltici karo (3.3) P4'ten önce gelmesin, ama P6 sonuna kadar en az bir kez teklif edilsin.

### 2.2 Karo düşüş önizlemesi

**[Bugün]**
- **Yükseltme kartı** hedef hücreyi teklif anında biliyor ve kartın alt satırında adını yazıyor ("C4 · …").
- **Yeni karo kartı** ise seçildikten sonra uygun hücrelerden rastgele birine düşüyor. Yer önceden yok.
- **Ekran düzeni:** Kart ekranı dünyanın önünde açılıyor, dünya arkada vinyetle kararıyor; kartlar tarlanın ortasını örtüyor.
- **Hazır harita:** ÖNİZLEME ekranında koordinatlı bir tarla haritası var (`RoundMapUI`). A, B, C… sütunlar, 1, 2, 3… satırlar; oyuncu bu dili tanıyor.

**Hesap [Öneri]:**
1. Yeni karo kartı oluşturulurken **hedef hücre de seçilir** ve teklifin içinde saklanır.
2. Seçilince karo **tam o hücreye** konur. Hücre arada uygunluğunu yitirdiyse eskisi gibi rastgele bir hücreye düşer (güvenlik ağı).
3. Aynı teklifteki üç kartın hücreleri farklı olur. Akıllı dağıtım kuralları bu seçimde uygulanır.
4. Önizleme yazısı, karonun o hücreye düşünce ne yapacağını **gerçek rezonans hesabıyla** söyler (`ResonanceManager.Evaluate`, botun `TileScore`'u da bunu kullanıyor). Örnekler:
   - "C4 · 2×3 saksının altında 3. Enerji → Şöhret ×1,5 → ×2"
   - "F7 · boş hücre · buraya saksı koyarsan Kristal ile Değerli Hasat kurulur"
   - "B2 · saksı yok, yanında 2 Enerji var"

**Gösterim [Öneri]:**

| Katman | Ne | Neden |
|---|---|---|
| 1. Kartın üstünde hücre adı | Yeni karo kartı da "C4 · …" yazar, yükseltme kartı gibi | En ucuz; iki kart türü aynı dili konuşur |
| 2. **Kartların yanında küçük tarla haritası** | ÖNİZLEME'deki haritanın küçük hâli. Saksı ayak izleri ve karolar renkli. Kartın üstüne gelince düşeceği hücre parlak bir konturla belirir, aynı aileden komşular hafifçe vurgulanır. Fare karttan çıkınca vurgu söner | Kartlar dünyadaki tarlayı örtüyor ve vinyet kenarları karartıyor; harita bütün tarlayı tek bakışta, oyuncunun tanıdığı koordinatlarla gösteriyor |
| 3. Bilgi kutusunda etki satırı | Hesabın 4. maddesindeki cümle | "Build kuruyorum" hissini veren asıl geri bildirim |
| (Sonra) Dünyada vurgu | Gerekirse tarladaki hücre de parlar | Kartlar örtmüyorsa; şimdilik gerek yok |

**Yerleşim:** Harita kartların yanında, bugünkü bilgi kutusunun yakınında durur. Kesin yer ekran görüntüsüne bakılarak birlikte seçilecek. Üç seçenek var:
- kartların sağında dikey,
- kartların üstünde yatay şerit,
- bilgi kutusuyla aynı panelde.

**Kurallar:**
- **Editör kuralı:** Harita, kart ekranının prefabına mevcut kurulum aracıyla eklenir ("Tools > Comic UI > Kart Seçimi…"). Editörde Play'e basmadan görülebilir ve düzenlenebilir; çalışma anında yalnız vurgu değişir.
- **Görsel dil:** Vurgu yalnız hareket: bir kez büyüyüp oturan kontur. Sürekli yanıp sönen nabız ya da tekrarlayan yazı yok. Renkler `Docs/UI-Dili.md` renk görevlerine uyar.
- **Performans ve sızıntı:** Harita ekran açılınca bir kez kurulur (en çok 121 hücre). Fareyle gezince yalnız bir hücrenin vurgusu değişir; her karede bellek ayrılmaz. Ekranı 50 kez açıp kapatınca nesne sayısının sabit kaldığı test edilir.
- **Yükseltme kartları da haritada** kendi hücrelerini gösterir.
- **Testler:**
  - Teklifteki hücre ile karonun düştüğü hücre aynı olmalı.
  - Üç kartın hücreleri farklı olmalı.
  - Akıllı dağıtım kuralları tutmalı.
  - Uygunluğu kalkan hücrede güvenlik ağı çalışmalı.
  - Önizleme yazısındaki rezonans, karo konduktan sonraki gerçek rezonansla aynı olmalı.
- **Bot:** Yol botları artık kartı düşeceği hücreye göre seçebilir; ölçüm aracı (7. bölüm) bundan faydalanır.

---

## 3. Rezonans: çarpan kovaları ve kırılma yolları

**[Karar]** Rezonans sayısı artırılacak ve oyunu kırmaya müsait hale gelecek.

### 3.1 Kovalar

**[Bugün]** 10 kural var, puana dokunan yalnız ikisi: Şöhret (Enerji 2/3/4) ve Değerli Hasat (2 Enerji + 1 Kristal, Rare+ ×3). Stat başına yalnız en güçlüsü geçiyor, bu yüzden tarlada en çok ×3 var.

**[Öneri]** Hasat başına puan üç görünür kovanın çarpımı olsun:

```
hasat başına puan = nadirlik tabanı
                  × KARO kovası      (sayı ekseni: altındaki puan karoları ayrı ayrı çarpar)
                  × REZONANS kovası  (aile ya da tarif rezonansından en güçlüsü)
                  × YÜKSELTİCİ kovası (nadir karo: rezonansı ×2 ya da bir basamak yukarı)
```

Kurallar:
- Kova **içinde** en güçlüsü geçer, kovalar **arasında** çarpılır.
- Bir hücre bir saksıda yalnız bir kovaya sayılır.
- **Aile doygunluğu:** Aynı ailenin rezonansı 4 karoda durur. 5. ve 6. aynı karo yalnız sayı eksenine katkı verir. Rezonansta daha yükseğe çıkmanın yolu **tarif**, yani iki farklı aileyi birleştirmek.

Dört kovadan fazlası tavsiye edilmiyor. Bağımsız çarpan sayısı arttıkça en iyi yapı ile ortalama yapı arasındaki fark kontrolden çıkıyor: 3 katmanda ~3,4 kat, 7 katmanda ~17 kat.

### 3.2 Kırılma yolları: her yolun kendi sayı ekseni ve kendi freni

Tekrar oynanışı veren şey bu tablo: aynı kotayı 3–4 farklı yoldan kırabilmek.

| Yol | Sayı ekseni (ne çoğalır) | Çarpan (ne çarpar) | Fren |
|---|---|---|---|
| **Enerji** | Altındaki her Enerji karosu ayrı çarpar (2. bölüm) | Şöhret aile rezonansı; Enerji içeren tarifler | Saksı boyu ≤ 6; aile doygunluğu; büyük tek aile kümesi kapris çeker (5.2) |
| **Kristal / nadirlik** | Nadir bitki oranı (Kristal, Nadir Fidanlık) | Değerli Hasat (Rare+ ×3) ve yeni nadirlik tarifleri | Nadirlik şansı ≤ 95; üretim taşmasının nadirliğe dönüşmesine tavan (4. bölüm) |
| **Davranış** | Zincir (bir öldürme yeni davranış tetikler) ve davranış karosu sayısı | Güçlendirilmiş Hasat, Yıkım Gücü | Zincir nesil sınırı (bugün var); şans ≤ 1 |
| **İkiz** (yeni, [Öneri]) | İkiz karosu hasadı bir kez daha **saydırır** | Diğer kovalar tekrarda yeniden uygulanır | Saksı başına en çok 2 tekrar |

**[Bugün]** İkiz karosu yalnız kaynağı ikiye katlıyor; puana ve XP'ye dokunmuyor.

Yeni tarif örnekleri **[Öneri]**. Adlar ve sayılar taslak, içerik geliştiriciye ait:
- Enerji + Su → puan ve XP birlikte.
- Kristal + İkiz → nadir hasat tekrar sayılır.
- Hasar + davranış karosu → davranış öldürmeleri puan alır.

Hedef, her ailenin puana giden en az bir tarifinin olması.

**Çiftçi bağı [Öneri]:** Her çiftçi bir yola hafifçe eğilimli olsun; örneğin başlangıçta o yolun bir karosu ya da o yolun kart teklif ağırlığı. Böylece tekrar oynanış şöyle çarpılır: çiftçi × tırpan × yol × bedel seçimleri.

### 3.3 Yükseltici karo

Kendisi stat vermez. Komşu saksının rezonans kovasını ×2 yapar ya da bir basamak yükseltir.
- Saksı başına en çok bir yükseltici.
- Kendi kendini yükseltmez.
- Faz kapısı 2.1'deki gibi.

---

## 4. Seçimsiz büyümeyi geri almak

**[Bugün]** R10→R25'te güç talebin önüne ~1,3 ikilenme (M) daha geçiyor; bunun büyük kısmı seçimsiz.

| Kaynak | Bugün | Öneri |
|---|---|---|
| Saksı tipi nadirliği | ~+2 ikilenme, seçimsiz | Boş saksı kuralı (1. bölüm) |
| Hasat Rekoru (+1,0, ağaç) | Her saksıya | Yalnız altında puan karosu ya da aktif rezonans olan saksılara |
| Üretim taşması → nadirlik | Tavansız (`70·ln`) | Tavan, ör. +30 |
| Hareket statları (aralık, yarıçap) | ~1,9 ikilenme | **Dokunulmaz**; oyunun hissi bunlarda |
| Hasar ↔ bitki canı | Common R18'den beri tek vuruşta ölüyor | Bayraklı, sonra: Common'ı kesen vuruş R35'e kadar 1,3–2,0 bandında kalsın. Talebe dokunduğu için ancak diğerleri yetmezse |

---

## 5. Geç oyun ve baskı

### 5.1 Geç oyun büyüme kanalı

**[Bugün]** R35'ten sonra statlar tavana dayanıyor. Seviye kartları önemsiz taban kartlarına dönüyor (kart başına %0,02–0,1).

**[Öneri]** P8'den sonra **rezonans seviyesi kartları** gelsin. Bu kart, oyuncunun zaten rezonansı olan bir ailenin katsayısını yükseltir (×1,5 / 2 / 3 → ×1,75 / 2,5 / 4 gibi). Tarla dolunca taban kartlarının yerini alsın.

### 5.2 Baskı (kotayı büyütmeden)

- **Önceden duyurulan Sınama kuralı.** Bir dönem önce ÖNİZLEME'de görünür. Bir yolu sınar ama yapıyı silmez. Örnekler:
  - "Bu Sınama'da Enerji karoları yarı güçte."
  - "Nadir bitkiler zırhlı."
  - "Zincir tek nesil."

  Uyarısız silen kural yok. Slay the Spire 2'deki Doormaker tepkisi tam bu yüzden geldi.
- **Küme bedeli.** R26'dan sonra altında 4+ aynı aile karosu olan saksının bölgesi var olan kapris olaylarını çekme şansını artırır. Olay görünür ve kaçınılabilir olur.

### 5.3 Gücü izleyen Sınama ("Sınama Ölçeri")

**[Karar, riskli]** Geliştirici, büyümeyi takip eden bir sistemin kotayı belirlemesini mantıklı buluyor.

**[Öneri] Güvenli biçim:**
- Ölçer, dönemin ilk round'larındaki puan/sn'yi beklenen ortalama eğriyle (P50 bandı) karşılaştırır: r = ölçülen ÷ beklenen.
- **Sınama hedefi = taban × sınırla(r^0,3; 1; 1,5).** Yalnız yukarı yönlü, en çok +%50.
  - Örnek: normal hedef 3 000. Ortalama oyuncu 3 000 görür. Ortalamanın 8 katı güçteki oyuncu 4 500 görür ve hâlâ ~5 kat üstte kalır. Kırılma silinmez.
- Yalnız Sınama hedefine uygulanır, normal kotaya değil. Yalnız R26'dan sonra.
- ÖNİZLEME'de açıkça yazar (ör. "Eri gücünü gördü: hedef +%32").
- **Varsayılan olarak kapalı.** Yalnız güçlü bir Sınama ödülünün **bedeli** olarak açılır (6.2). Riski seçen oyuncu alır.

Neden riskli: Kota oyuncuyu tamamen izlerse oyuncu güç kurmaktan kaçar (Nubby's Number Factory'de oyuncular puan getirmeyen eksene kaçıyor). Dorfromantik bunu yapıyor, ama görünür ve küçük bir payla.

---

## 6. Tekrar oynanış: kırınca ne olur

**[Karar]** Satış için en az 3–4 saatlik oynanış ve tekrar oynanabilir bir yapı gerekiyor; kırmak önemli.

**[Bugün]**
- Bir run ~50–60 dakika (aktif süre ~3 100 sn ve ekranlar), yani 3–4 saat = 3–4 run.
- Süre yetiyor; sorun çeşitlilik. Örneğin Nodebuster toplamda 3–6 saat sürüyor ve %97 olumlu.
- Bugünkü kalıcı ilerleme: 10 görev, 8 çiftçi, 4 tırpan.

### 6.1 Kırılma görevleri [Öneri]

Görev sistemine kırılmayı hedef yapan görevler eklensin. Ödülleri çiftçi, tırpan ya da yeni içerik açsın.
- "Bir dönemde kotayı 10 kat aş."
- "Tek saksıda ×20 puan çarpanına ulaş."
- Her yol için bir tane: "Enerji yoluyla kır", "İkiz yoluyla kır".

### 6.2 Zorluk, Sınama ödüllerinin bedelinde

**Zorluk kademesi nedir:** Başka oyunlarda run'ı kazanınca bir üst kademe açılır ve her kademe öncekilerin üstüne bir kural ekler. Örnekler: Balatro'nun Stake'leri, Hades'in Heat'i, Slay the Spire'ın Ascension'ı.

Başarılı oyunlarda bu kuralların çoğu (%33–71) hedefi büyütmüyor, oyuncunun **araçlarını** kısıyor: seçenek sayısı, para, bir katmanı kapatma.

**[Karar, 5 Aralık]** Ayrı bir kademe merdiveni yerine zorluk **Sınama ödüllerine gömülecek**. Güçlü ve üstü bir ödül, çiftçi ve tırpan gibi **bir şey verirken bir şey de götürür**.

Bu yaklaşımın başka oyunlarda karşılıkları var:
- Hades'in Chaos lütufları: önce birkaç oda süren bir lanet, sonra kalıcı güç.
- CloverPit'in Evil Deal'i.
- Thronefall'un oyuncunun seçtiği zorlaştırıcıları.

Hepsinde baskıyı **oyuncu kendi seçiyor**. Bizde de kırmak isteyen riski alır, istemeyen bedelsiz yoldan oynar. Bu, "%10 kırsın" hedefiyle birebir uyuşuyor.

**[Bugün]** Altyapı var:
- **Bedelli ödüller (Bölüm 3.7.4):** Bereketli Öğrenim: seviye başına +1 seçim, doğrudan hasar ×0,8. Davranışa Adanış: −1 seçim, davranış hasarı ×1,5.
- **Dışlama grupları** ve **atomik uygulama**.
- Aşamalı havuz: Erken / Orta / Güçlü.
- Çiftçi ve tırpan kartlarında "+ / −" etki satırları (`StartSelectionPanelUI`).

**Kurallar [Öneri]:**
1. **Erken havuz bedelsiz, Orta havuzda bazı ödüller bedelli, Güçlü havuzda çoğu bedelli.** İleride bir "Efsane" aşaması gelirse hepsi bedelli olur.
2. **Her Sınama teklifinde en az bir bedelsiz seçenek kalır.** Daha zayıf, ama riski olmayan bir seçenek.
3. **Bedel ödülden farklı bir ekseni vurur.** Böylece yön seçtirir: Enerji yolunu güçlendiren ödül, davranış ya da araç tarafından bir şey götürür. Hareket statlarına (aralık, yarıçap) bedel olarak dokunulmaz.
4. **Bedel görünür ve önceden okunur.** Kartta çiftçi kartlarıyla aynı dil kullanılır: yeşil "+" satırı, kırmızı "−" satırı.
5. **Bedelin büyüklüğü M ile ölçülür.** Ödül +ΔM veriyorsa bedel o kazancın kabaca yarısını götürür ([Öneri], botla ayarlanır). Net kazanç pozitif kalır; asıl değer oyuncunun bedeli kendi yapısına göre etkisiz bırakabilmesinde.
6. **İki tür bedel olur:**
   - **Süreli:** sonraki 1–2 dönem. Hades Chaos gibi, önce bedel, sonra saf güç.
   - **Kalıcı:** run sonuna kadar.

**Bedel havuzu (taslak).** Bunlar eski "kademe" kurallarının ödül içine taşınmış hâli:

| Bedel | Tür | Neyi zorlaştırır |
|---|---|---|
| Seviye kartında seçenek 3 → 2 (süreli ya da kalıcı) | Araç | Yapıyı kurma hızı |
| Sonraki Sınama ödülünde seçenek 3 → 2 | Araç | Sonraki güç |
| Kapris olayları daha erken ya da daha sık | Tehlike | Tarla güvenliği |
| Sonraki 1–2 Sınama hedefi ×1,25 | Hedef | Kısa süreli baskı |
| **Sınama Ölçeri açılır** (5.3): Sınama hedefi gücünü izler, en çok +%50 | Hedef (uyarlanabilir) | Kırılmayı daha zor tutmak |
| Hasat Rekoru kapalı ya da bir rezonans kovası yarı güçte | Araç | Bir katman |
| Saksı fiyatları ×1,3 | Ekonomi | Yayılma hızı |
| Bir karo ailesi kart havuzundan çıkar | Araç | Yol seçimi (bir yolu kapatıp diğerine iter) |

**Örnek ödüller** (ad ve sayılar taslak, içerik geliştiricinin):
- **Rezonans kovası ×1,5** · bedel: Sınama Ölçeri açılır.
- **Yükseltici karo garanti** · bedel: sonraki 2 dönem seviye kartında 2 seçenek.
- **Enerji karoları bir seviye yukarı** · bedel: Kristal ailesi kart havuzundan çıkar.

**Tekrar oynanış nereden gelir:**
- Çiftçi × tırpan × kırılma yolu × bedel seçimleri.
- Kırılma görevleri (6.1). Örneğin "3 bedelli ödülle kazan", "Sınama Ölçeri açıkken kotayı 10 kat aş".
- Sınırsız mod (6.3).

Ayrı bir meta kademe merdiveni rafa kalkar (10. bölüm). Bedelli ödüller yetmezse ileride yeniden düşünülür.

### 6.3 Sınırsız mod (planlı P10)

R50'den sonra isteğe bağlı devam. Dönem kotası her dönem bir öncekinden daha hızlı büyür; doğrusal değil, Balatro'nun endless'i gibi. Hedef: "Ne kadar uzağa gidebilirsin". Run sonu ekranında en uzak round ve en büyük aşım görünür.

---

## 7. Ölçüm aracı: "Kırılma Ölçer"

Yukarıdaki her adım bu araç olmadan tahmin kalır. Önceki rapordaki hata da bir ölçüm hatasıydı: adı belirsiz `directMult` sütunu bir hasar çarpanıydı, skor çarpanı sanıldı.

Araç, `Tools/Verification/Editor/BalanceRunMeasurement.cs` üstüne kurulur.

**Durum (5 Aralık, Adım 0 ilk sürüm).** Yazıldı ve kısa denemede çalıştı (`kirilmaSmoke`: 3 run, R6). Eklenenler:
- **Puan kaynağı sütunları** (round satırının sonunda; `RunBot.Header` açıklaması): dönem, dönem süresi, gereken puan/sn, M; nadirliğe, saksı boyuna ve öldüren kaynağa göre puan; saksı kovası ve puan rezonansı ortalaması; rezonanslı hasatların puanı; Hasat Rekoru payı; saksı altındaki Energy ve Kristal; rezonanslı saksı sayıları; boya göre saksı sayısı.
  - Puan, oyunun gerçek değerlerinden okunur: yalnız editörde çalışan `EditorNumericTrace.HarvestScore` gözlem noktasına puanı veren saksı eklendi. Oynanışa ve oyuncu build'ine etkisi yok.
- **İki politika:** "Rezonans arayan" ve "Rezonansı yok sayan". İkisi de Hasar-alan'ın ağacını ve ödül sırasını kullanır.
  - Sınır: bot kartın düşeceği hücreyi seçemiyor, saksı da taşımıyor. Karo önizlemesi (2.2) gelince arayan politika gerçek kümeler kurabilecek.
- **Kol kapatma** (`RunConfig.Off`, `KnockOut`). 11 aile: hareket, hasar, saksı tipi, Hasat Rekoru, nadirlik, Energy, üretim, davranış, rezonans yerleşimi, Bölüm 3.8 ödülleri, bütün Sınama ödülleri.
  - Yalnız politika düzeyinde çalışır; asset'lere dokunmaz. Kart ağırlığı ~0 olsa da üç teklifin hepsi aynı aileden gelirse biri yine alınır.
- **Güncel oyuna uyarlama (5 Aralık):** Bot önceki bölümlerden kalmıştı. Eskiyen parçalar düzeltildi:
  - Bölüm 3.8'in 12 geç oyun ödülü politikaların tercih sırasına girdi. Hilal ailesi Hasar-alan'da, anten ailesi Elektrik yolunda, Nadir Reaktör / Aşırı Yükleme / Hasat Yankısı davranış yollarında öne alınır; kalanlar sırada sonda. Eskiden bot bunları yalnız mecbur kalınca alıyordu.
  - Dolunay'ın doğrudan saldırı duraklaması bot run'larında da uygulanır. Eskiden atlanıyordu.
  - Elektrik Anteni: bot konumu kendisi seçer (erişiminde en çok saksı hücresi olan yer). Eskiden run duruyordu.
  - Eski karşılaştırma koşulu kaldırıldı: Patlama ve Elektrik yolları artık Zincir Hasat'ı alabiliyor. XP düğümleri bütün yollarda vadesinde.
  - Diğer 7 çiftçi ve 3 tırpan için seçim kolu eklendi. İnsana daha yakın "gezen imleç" kolu eklendi.
  - Kontrol edilip güncel bulunanlar: saksı fiyatı (çiftçi fiyat çarpanları dahil), ağaç ve kilitler (Kâşif dahil), kart teklifleri, Açgözlü Hasat / Hilal / Hasat Ritmi (oyuncunun saldırı kodundan tetikleniyor), kapris olayları.
- **Setler:**
  - `kirilmaTaban`: 120 run, gerçek hedefler.
    - Dört yön × 10 tohum (ışınlanan nişan) ve × 5 tohum (gezen imleç).
    - Arayan × 20, yok sayan × 20.
    - Seçim kolu 20 run.
  - `kirilmaKol`: 96 run, hedefsiz. 11 kol (Bölüm 3.8 ödülleri dahil) ve karşılaştırma kolu × 8 run.
- **Çözümleyici:** `Tools/Balance/KirilmaOlcer/analyze.py`. Çıktıları:
  - M'nin P10/P50/P90 yüzdelikleri;
  - dönem sonu aşımı;
  - faz faz puan kaynakları;
  - alarm tablosu;
  - kol payları.
- **Süre:** Bir R50 run'ı izole kopyada ~80–100 sn sürüyor (`wallSec`; özetteki "gerçek" sütunu oyunun sabit adımlı saatidir, duvar saati değil).
- **Henüz yok:** çift etkileşimi (seçili 7 çift), esneklik (±%10) ve teklif istatistiği. Bunlar taban sonuçlarından sonra eklenecek.

| # | Parça | Ne yapar | Bugün |
|---|---|---|---|
| 0 | Sütun adı | `directMult` → `directDamageMult` | Yanıltıcı |
| 1 | **Kaynağa göre puan kaydı** | Round başına: nadirliğe göre puan; saksı boyuna göre hasat ve puan; karo kovası, rezonans ve yükseltici çarpanlarının ortalaması; Hasat Rekoru payı; altındaki puan karosu sayısı; doğrudan / davranış / ödül öldürmelerinin puan payı | Yok |
| 2 | **M sütunu** | Dönemin gereken puan/sn'si ve M | Yok |
| 3 | **Yol botları** | Her kırılma yolu için bir bot: karoyu görünce saksıyı oraya koyar, kümesini büyüten kartı seçer. Ayrıca "rezonansı yok sayan" bot ve "her teklifte en çok M kazandıranı seçen" bot | Saksı yerleşimi rezonansa biraz bakıyor (`TileScore`), ama yer seçemiyor ve hiçbir politika kırılma yolu kovalamıyor |
| 4 | **Yüzdelik raporu** | Politika başına ≥ 40 tohum; her round M'nin P10/P50/P90'ı; ilk kaybın round dağılımı | 8 run medyanı |
| 5 | **Alarm tablosu** | Otomatik GEÇTİ / UYARI / KALDI listesi: P50 > +1 (R10 sonrası); P90 > +3 (R25 öncesi); tek kol ailesi > %40 / %50; R35→R50 büyümesi | Yok |
| 6 | **Kol kapatma** | Aynı tohumlarla her kol ailesini tek tek kapat, sonra seçili 7 çifti birlikte kapat. Her kolun faz payını ve beklenmedik birleşimleri bulur | Yok |
| 7 | Teklif istatistiği | Her kart ve ödül için alınma oranı ve alındığında kazanma farkı | Kısmen (`_nodes.csv`, `_rewards.csv`) |

**Yük:**
- Taban (3 politika × 40) → kol kapatma (10 × 20) → çiftler.
- Senin bilgisayarında, düşük öncelikte, 4 çekirdekle; uzun setler önceden duyurulur.

**Botun göremediği:** His, okunurluk ve bir çarpanın ekranda anlaşılması. Bunlar Play testiyle bakılır.

**Uyarı [Bugün]:** Çalışma kopyasında profil seçimi deneme profili Run50_ErkenTempoV1'de. Ölçümler Run50_GecOyunV1'de koşmalı.

---

## 8. Başka oyunların seviyesine yaklaşmak neyi güzelleştirir

| | Bugün | Hedef | Oyuncu ne hisseder |
|---|---|---|---|
| Kırılma zamanı | R15–R30, herkese | R30–R40, iyi kuranlara | Erken ve orta oyunda gerilim; kırınca "ben yaptım" |
| Kırılmanın sahibi | Seçimsiz (saksı tipi, ağaç) | Seçim (saksı + karo + rezonans yolu) | Her run farklı; tekrar oynama nedeni |
| Ortalama run | Kotanın 2–6 katı (sıkıcı) | 1–2 katı | Kota hep bir şey istiyor |
| Geç oyun (R35–R50) | Düz (×1,29) | Rezonans seviyeleri, yükseltici, yollar | Son 15 round'da yeni kararlar |
| Saksı seçimi | 2×3 her zaman en iyisi | Küçük hızlı ↔ büyük yuvalı | İmleç ritmi; tarlayı gezmek |
| Final | Kotanın 2,3 katı | %10'da 10–30 katı | Anlatılacak, kliplenecek run'lar (Steam ve sosyal medya için malzeme) |
| Tekrar oynanış | 8 çiftçi × 4 tırpan | × 3–4 yol × bedelli ödül seçimleri + kırılma görevleri + sınırsız mod | 3–4 saatin çok üstü |

---

## 9. Uygulama sırası

Her adım Run50_GecOyunV1'in **ayrı bir deneme kopyasında** yapılır (ör. Run50_KirilmaCizgisiV1). Önce ölçülür, sonra senin Play testin; onaydan sonra güncel profile geçer.

Her adımda proje kuralları geçerli:
- Arayüz parçaları editör kuralına uyar.
- Yeni yazılar çeviri tablosuna girer.
- Görsel geri bildirim yalnız hareket ve ses olur (kombo, hit-stop, vinyet nabzı ya da tekrarlayan yazı yok), sızıntı ve performans kontrolü yapılır.

| Adım | İş | Neyle ölçülür |
|---|---|---|
| 0 | Kırılma Ölçer (7. bölüm) + GecOyunV1 taban ölçümü | Bugünkü P10/P50/P90 çizgisi |
| 1 | Boş saksı kuralı (süreler, tablolar); Hasat Rekoru koşullu; üretim taşması tavanı | P50 bandına iniyor mu |
| 2 | Sayı ekseni (Enerji karo başına çarpım) + kartın düşeceği hücrenin gösterilmesi + akıllı teklif | Arayan − yok sayan farkı |
| 3 | Rezonans kovaları, aile doygunluğu, yeni tarifler, yükseltici karo, İkiz yolu | P90, yol payları, tek kol alarmı |
| 4 | Rezonans seviyesi kartları | R35→R50 büyümesi |
| 5 | Duyurulan Sınama kuralları, küme bedeli | Yol başına Sınama kaybı |
| 6 | Bedelli güçlü Sınama ödülleri (Sınama Ölçeri bir bedel olarak), kırılma görevleri | Bedelli ve bedelsiz seçenekleri alan run'ların kazanma oranı ve M farkı |
| 7 | Sınırsız mod | En uzak round dağılımı |

---

## 10. Rafta

- **İmleç geçince buffların aktifleşmesi** ("bakımlı saksı" sayısına göre tarla çarpanı). Fareyi doğrudan güce bağlıyor, ama "kombo yok" kuralına yakın. **[Karar, 5 Aralık]** Şimdilik rafta.
- **Ayrı zorluk kademesi merdiveni** (kazandıkça açılan kademeler). **[Karar, 5 Aralık]** Zorluk, Sınama ödüllerinin bedeline taşındı (6.2). Bedelli ödüller yetmezse ileride yeniden düşünülür.
- **Boş saksı kuralı** (bütün saksılar hücre başına eşit puan/sn). **[Karar, 5 Aralık]** Büyük saksı nadirlik avantajını korur; denge uzun üretim süresiyle kurulur (1. bölüm).
- Saksılar arası sınırsız çarpım. Önerilmiyor: tek aile zorunlu yapıya dönüşür.
- Kotayı tek başına büyütmek. Geliştirici istemiyor.
- Bedava ek başlangıç saksısı. Reddedildi; yayılma karo kartlarından doğar.

## 11. Kararlar ve açık sorular

5 Aralık'ta verilen kararlar:

| # | Soru | Karar |
|---|---|---|
| 1 | Büyük saksı | Nadirlik avantajı korunur; üretim süresi küçüklerden uzun olur |
| 2 | Kartın düşeceği hücre | Kartın üstüne gelince gösterilir; tarla haritası ile (2.2) |
| 3 | İkiz yolu | Önerildiği gibi kabul (geliştiricinin "kararları beğendim" sözünden okundu; yanlışsa düzeltilecek) |
| 4 | Taban kazanma oranı | Öneri kabul: yeni oyuncu ilk kazanmayı 2–4 run'da alsın; deneyimli oyuncu %70'in üstünde kazansın (aynı okuma) |
| 5 | Zorluk kademesi | Sınama ödüllerinin bedeline gömülür (6.2) |
| 6 | Hasar ↔ bitki canı | Bayraklı; yalnız diğer adımlar yetmezse (aynı okuma) |
| 7 | Gücü izleyen Sınama | Mantıklı ama riskli; yalnız bir ödülün bedeli olarak, en çok +%50 (5.3) |
| 8 | İmleç geçince buff | Rafta |

Açık kalanlar:
1. Tarla haritasının kart ekranındaki yeri (2.2). Ekran görüntüsüne bakarak birlikte seçilecek.
2. Bedelli ödül listesi ve adları (6.2 taslak).
3. Saksı süreleri ve bedel büyüklükleri: ölçüm aracıyla.
