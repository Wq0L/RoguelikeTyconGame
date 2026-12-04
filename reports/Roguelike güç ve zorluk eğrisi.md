# Kırılmayı düz büyümeden alıp rezonansa ver

Başarılı roguelike'larda sistemin isteği önce dik, sonra giderek yavaşlayan bir oranla büyüyor. Oyuncu ise kendi kurduğu çarpan katmanlarıyla bu eğrinin önüne geçiyor, oyunu kırma anı da run'ın sonuna doğru, kazanılmış bir ödül olarak geliyor. Balatro'da hedef sekiz antede 167 kat artıyor ve ante başına oran 2,7×'ten 1,4×'e iniyor. Buna karşın Steam oyuncularının %47,7'si tek elde son White boss hedefinin 10 katını atmış. Ardından stake'ler ve süper-üstel endless baskıyı geri getiriyor. ERIGONE'nin talebi bundan da dik: dönem kotasının gerektirdiği puan/sn P1'den P15'e **883 kat** artıyor ve bot bunun da önünde kalıyor (puan/sn **×1 181**). Sorun miktarda değil, yayın şeklinde ve kırılmanın kime ait olduğunda. Botun tempo oranı (ölçülen ÷ gereken puan/sn) R1'de 1,55'ten R25–R30'da ~6'ya tırmanıyor, sonra R50'de 2,1'e iniyor. Yani oyun ortada, hiçbir sinerji seçimi olmadan, düz stat büyümesiyle kırılıyor. R35'ten sonra saldırı aralığı, hasar, yarıçap ve hasat başına puan tavana dayandığı için son 15 round ne yeni güç ne tehdit getiriyor. Rezonans bu tabloda tek bir ×3 tavanla kilitli ve hiçbir yerleşim onu aşamıyor. Önerimiz kotayı yükseltmek değil, gücün adresini değiştirmek. R10–R25 arasındaki seçimsiz puan büyümesinin bir kısmı geri çekilip rezonansa taşınmalı. Rezonans birbirini çarpan ayrı kovalara bölünmeli, nadir bir yükseltici karo ve tamamlanmış desen ikramiyesi eklenmeli, geç oyuna rezonans seviyesi açılmalı. Baskı bedava gücün geri çekilmesinden, önceden görünen Sınama kurallarından ve büyük kümelere bağlanan bedelden gelmeli. Erken yayılma da bedava saksıdan değil, saksı isteyen rastgele karo kartlarından doğmalı. Hepsi iki bot politikasıyla (rezonans arayan ve yok sayan) ve dönem başına tek bir tempo oranıyla ölçülebilir.

**Okuma notu (güven etiketleri).** **[doğrulandı]**: wiki, mağaza, yama notu ya da röportaj sayfası okundu. Wiki sayıları sürüme bağlı. **[özet]**: yalnız arama sonucu özeti görüldü, sayfa açılamadı. **[hayran]**: yöntemini belirtmeyen rehber ya da hayran sitesi. **[inceleme]**: basın ya da oyuncu görüşü, yani tek kişinin değerlendirmesi. **[izlenim]**: Vaporlens'in Steam yorumlarından makineyle çıkardığı tema. Ağırlıklar bir oyunun içindeki göreli bahsedilme sıklığı, oyuncu yüzdesi değil ve oyunlar arasında karşılaştırılamaz. **[hesap]**: bizim aritmetiğimiz. **[çıkarım]**: kanıttan bizim türettiğimiz tasarım yorumu, hiçbir oyunda ölçülmedi. **[proje]**: ERIGONE bot ölçümü (profil A, 8 run medyanı) ya da Run50_GecOyunV1 profil verisi. Araştırma bulgusu değil, uygulama bölümünün girdisi. **[öneri]**: bu raporun önerdiği hedef değer. Hiçbir kaynaktan gelmiyor, bot ve Play testiyle sınanmalı. Oyuncu ve geliştirici sözleri doğrudan alıntılanmadı, Türkçe özetlendi. Araştırma tarihi 4 Aralık 2026.

## Başarılı oyunlarda hedef dik başlıyor, oyuncu çarpanla öne geçiyor

Karşılaştırmanın iki tarafı eşit belgelenmiş değil. Talep tarafında puan ve kota oyunları (Balatro, Luck be a Landlord, Lethal Company) kesin tablolar, aksiyon oyunları (Brotato, Risk of Rain 2, Vampire Survivors) formüller yayımlıyor. İmleç artımlıları (Keep on Mining!, Nodebuster) neredeyse hiç sayı vermiyor. Oyuncu gücü tarafında ise **hiçbir oyun ante, dalga ya da dakika başına tipik oyuncu gücünü yayımlamıyor**. Elimizde yalnız yapılar (çarpan türleri, evrim koşulları), birkaç vekil ölçü (Balatro'nun Steam başarımları) ve bizim hesaplarımız var. Aşağıdaki tablolarda "veri yok" yazan her hücre gerçekten boş.

### Talep tarafı: on oyunda sistemin isteği nasıl büyüyor

| Oyun | Sistemin isteği | Standart run: başlangıç → son | Toplam kat | Adım oranı (erken → geç) | Eğri | Run sonrası / üst zorluk |
|---|---|---|---|---|---|---|
| Balatro (White) | Ante taban puanı; Small 1×, Big 1,5×, Boss 2× | 300 → 50 000 (ante 1→8) **[doğrulandı]** | 167× | 2,67× → 1,43× / ante (geometrik ort. 2,08×) **[hesap]** | Üstel, oranı düşen | Green 333×, Purple 667×; endless'te ante başına oran 2,2× → 11 169×; ante 39'da sayı taşıyor |
| Luck be a Landlord | Kira | 25 sikke / 5 spin → 777 sikke / 10 spin, 12 ödeme **[özet]** | 31× (spin başına 15,5×) **[hesap]** | Ödeme başına ort. ~1,37×; erken dik, geç düz | Dik başlayıp düzleşen | Endless 1 000'den başlayıp ödeme başına +500 (doğrusal); 20 Floor |
| Slay the Spire | Boss canı | Perde 1 ort. ~210 → Perde 3 ~519 → Heart 750 **[doğrulandı, ort. hesap]** | 3,6× | 1,6× → 1,55× → 1,45× / perde | Yaklaşık doğrusal | Ascension 9+ boss canını yalnız %4–7 artırıyor; asıl baskı hasar, hamle ve sınırlar |
| Lethal Company | Kâr kotası | 130 → ~2 810 (10. kota, ortalama) **[özet + hesap]** | 21,6× | 1,82× → 1,27× / kota | Kübik (artış karesel) | Üst sınır yok |
| Brotato | Düşman canı (dalga başına sabit ekleme) | Dalga 1→20: Chaser 1→20, Bruiser 20→229, Pursuer 10→466 **[doğrulandı + hesap]** | 11,5–47× | Sabit ekleme, oran kendiliğinden düşüyor | Doğrusal | Danger +%12/26/40; Endless karesel çarpan, dalga 50'de can +%5 231 |
| Risk of Rain 2 (Monsoon) | Düşman seviyesi → can ve hasar | 0 → 30 dk, 6 bölüm: can ×11,8, hasar ×8,2 **[hesap, 5 dk/bölüm varsayımı]** | 11,8× | Zamanla doğrusal, her bölüm ×1,15 | Doğrusal × üstel; 99. seviyede tavan | Tavandan sonra kredi 6× ve 36× pahalı elitlere gidiyor |
| Vampire Survivors (Mad Forest) | Dakika başına en az düşman; bazı düşmanlarda can × oyuncu seviyesi | 15 → 300 (11. dakikadan sonra) **[doğrulandı]** | ~20× yoğunluk | Betikli; 5:00 ve 10:00'da 10–20'ye inen nefes dakikaları | El yazımı, inişli çıkışlı | 30:00'da Reaper: 655 350 can × oyuncu seviyesi; ekranda en çok 500 düşman |
| 20 Minutes Till Dawn | Darkness kademeleri (birikimli) | Sabit 20 dk **[doğrulandı]** | veri yok | veri yok | Kademe tablosu | D10: son 5 dakikada küçük düşman hasarı 2× |
| Keep on Mining! | Kaya canı | Her yetenek kartı kaya canını da artırıyor **[doğrulandı]** | veri yok | veri yok | Oyuncunun seçimine bağlı | veri yok |
| Nodebuster | Düşman canı ve hasarı | Zamanla artıyor, sayı yok **[hayran]** | veri yok | veri yok | veri yok | Prestij düşmanı ve ödülü birlikte artırıyor |
| **ERIGONE (bot)** | Dönem kotasının gerektirdiği puan/sn | 0,30 → 261,5 puan/sn (P1→P15) **[proje + hesap]** | **883×** (ham kota 1 700×) | 1,67–2,97× (P1–P6) → 1,30–1,78× (P7–P14) → 1,06× (P15) | Ön yüklü, oranı düşen | Sınama hedefi 10 → 13 000; son iki Sınama eşit |

Kaynaklar: Balatro ([Balatro Wiki: Blinds and Antes](https://balatrowiki.org/w/Blinds_and_Antes)); Luck be a Landlord ([LBAL Fandom: Rent](https://luck-be-a-landlord.fandom.com/wiki/Rent), [Pocket Gamer](https://www.pocketgamer.com/luck-be-a-landlord/review/), [LBAL Fandom: Landlord](https://luck-be-a-landlord.fandom.com/wiki/Landlord)); Slay the Spire ([Slay the Spire wiki.gg: Corrupt Heart](https://slaythespire.wiki.gg/wiki/Corrupt_Heart), [Ascension](https://slaythespire.wiki.gg/wiki/Ascension)); Lethal Company ([Lethal Company Fandom: Profit Quota](https://lethal-company.fandom.com/wiki/Profit_Quota), [Dot Esports](https://dotesports.com/general/news/what-is-the-highest-quota-in-lethal-company-answered)); Brotato ([Brotato Wiki: Enemies](https://brotato.wiki.spellsandguns.com/Enemies), [Dangers](https://brotato.wiki.spellsandguns.com/Dangers), [Endless Mode](https://brotato.wiki.spellsandguns.com/Endless_Mode)); Risk of Rain 2 ([RoR2 Wiki: Difficulty](https://riskofrain2.wiki.gg/wiki/Difficulty)); Vampire Survivors ([VS Wiki: Mad Forest](https://vampire.survivors.wiki/w/Mad_Forest), [The Reaper](https://vampire.survivors.wiki/w/The_Reaper), [Enemies](https://vampire.survivors.wiki/w/Enemies)); 20 Minutes Till Dawn ([20MTD Wiki: Darkness](https://20minutestilldawn.wiki.gg/wiki/Darkness)); Keep on Mining! ([Steam](https://store.steampowered.com/app/3769130/Keep_on_Mining/)); Nodebuster ([Mejoress rehberi](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/)).

Tablodan üç kalıp çıkıyor. Birincisi, **sabit oranlı bir talep eğrisi kullanan oyun yok**. Balatro ve Luck be a Landlord çarpanı başa yığıyor ve sonra gevşetiyor. Lethal Company'nin kotası kübik büyüyor ama adım oranı 1,82×'ten 1,27×'e iniyor **[hesap]**. İkincisi, aksiyon oyunlarında düşman statları run içinde doğrusal büyüyor: Brotato dalga başına sabit can ekliyor, RoR2 seviye başına taban canın %30'unu ekliyor, Vampire Survivors ise canı zamana değil oyuncunun seviyesine bağlıyor ([VS Wiki: Enemies](https://vampire.survivors.wiki/w/Enemies)). Üçüncüsü, **hiçbir oyun geç oyunu taban eğriye bırakmıyor**. Her birinde ya sert bir son (Reaper, 20. dalga, 20 dakika), ya hızlanan bir endless, ya da isteğe bağlı bir zorluk merdiveni (Stake, Ascension, Danger, Darkness, Curse, Floor) var. Slay the Spire bu grupta aykırı: boss canı perde başına yalnız ~1,5× büyüyor ve baskıyı sayı yerine kurallar taşıyor.

### Balatro'nun tablosu: ilk adım 2,7×, son adım 1,4×, endless'te patlama

ERIGONE'ye yapı olarak en yakın oyun Balatro. Bir ante üç blind'dan oluşuyor ve boss blind'la kapanıyor. ERIGONE'nin kota dönemi de 3–4 round sürüyor ve bir Sınama round'uyla kapanıyor. Bu yüzden "ante başına oran" ile "dönem başına oran" doğrudan karşılaştırılabilir.

| Ante | White | Green+ | Purple+ | Bir önceki anteye oran: White / Green / Purple **[hesap]** | Purple ÷ White |
|---|---|---|---|---|---|
| 1 | 300 | 300 | 300 | — | 1,00 |
| 2 | 800 | 900 | 1 000 | 2,67 / 3,00 / 3,33 | 1,25 |
| 3 | 2 000 | 2 600 | 3 200 | 2,50 / 2,89 / 3,20 | 1,60 |
| 4 | 5 000 | 8 000 | 9 000 | 2,50 / 3,08 / 2,81 | 1,80 |
| 5 | 11 000 | 20 000 | 25 000 | 2,20 / 2,50 / 2,78 | 2,27 |
| 6 | 20 000 | 36 000 | 60 000 | 1,82 / 1,80 / 2,40 | 3,00 |
| 7 | 35 000 | 60 000 | 110 000 | 1,75 / 1,67 / 1,83 | 3,14 |
| 8 (son) | 50 000 | 100 000 | 200 000 | 1,43 / 1,67 / 1,82 | 4,00 |
| 9 (endless) | 110 000 | 230 000 | 460 000 | 2,2 (White) | — |
| 10 | 560 000 | 1 100 000 | 2 200 000 | 5,1 | — |
| 11 | 7 200 000 | 14 000 000 | 29 000 000 | 12,9 | — |
| 12 | 300 000 000 | 600 000 000 | 1 200 000 000 | 41,7 | — |
| 13 | 4,7 × 10¹⁰ | 9,4 × 10¹⁰ | 1,8 × 10¹¹ | 157 | — |

Kaynak: [Balatro Wiki: Blinds and Antes](https://balatrowiki.org/w/Blinds_and_Antes) **[doğrulandı]**. Oranlar ve son sütun **[hesap]**.

Tablo iki ders taşıyor. İlki, **zorluk kademeleri en çok orta ve geç anteleri vuruyor**. Purple ante 2'de White'ın yalnız 1,25 katı, ante 8'de 4 katı. Yani kademeler erken oyunu neredeyse olduğu gibi bırakıp ölçeklenen yapıların kaçmaya başladığı yeri sıkıştırıyor **[hesap]**. Boss hedefleri de bir kol: sıradan boss tabanın 2 katı, The Wall 4 katı, son antede çıkabilen Violet Vessel 6 katı ([Balatro Wiki](https://balatrowiki.org/w/Blinds_and_Antes)). İkincisi, endless'te oranın kendisi büyüyor. Wiki değerlerini yeniden üreten formülde hem taban hem üs anteyle artıyor, yani eğri süper-üstel **[hesap]**. Ante 39'da sayı çift duyarlıklı sınırı aşıyor ve oyun "naneinf" yazıyor. Bu skoru atmak Endless'i tamamlamak sayılıyor ([Balatro Wiki](https://balatrowiki.org/w/Blinds_and_Antes)). Topluluk bunu oyunun resmi olmayan gerçek sonu sayıyor ve basın Tetris'in "kill screen"ine benzetiyor **[özet]** ([PC Gamer](https://www.pcgamer.com/games/roguelike/turns-out-that-balatro-like-tetris-before-it-can-only-be-finished-by-scoring-so-high-it-crashes-the-game)).

Lethal Company aynı yapının kota sürümü. İlk kota 130, her kotadan sonraki artış 100 × (1 + karşılanan kota sayısı² / 16) × rastgele bir çarpan **[özet]** ([Lethal Company Fandom](https://lethal-company.fandom.com/wiki/Profit_Quota)). Rastgele çarpanı ortalamada tutunca dizi 130 → 236 → 361 → 517 → 717 → 973 → 1 298 → 1 704 → 2 204 → 2 810 çıkıyor. Adım oranı düşüyor ama her artış bir öncekinden büyük **[hesap]**. Luck be a Landlord'da gereken gelir spin başına 5 sikkeden 77,7 sikkeye çıkıyor (~15,5×). Endless kirası ise yalnız doğrusal artıyor (+500), yani bileşik gelirli her yapı onu sonunda geçiyor **[hesap]**. Gerçek uzun vadeli baskı orada Floor'larda.

### Oyuncu gücü tarafı: sayı az, yapı açık

| Oyun | Güç nasıl büyüyor | Bilinen sayılar | Kırılma ne zaman, neyle | Veri yok |
|---|---|---|---|---|
| Balatro | Puan = Chips × Mult. +Mult toplanıyor, ×Mult çarpıyor, sırayı oyuncu seçiyor | Cavendish ×3; Baron elde tutulan her Kral için ×1,5 (5 Kral ≈ ×7,6 **[hesap]**); Hologram desteye eklenen her kart için +×0,25. Tek elde 1 milyon: oyuncuların %47,7'si; 100 milyon: %22,4; herhangi bir galibiyet: %71,4 | Ante 8 civarı ve endless; oyuncunun kurduğu ×Mult | Ante başına tipik el puanı |
| Slay the Spire | Deste ve relic sinerjisi, sonsuz enerji kombinasyonları | veri yok | Heart'ın tur başına 300 can sınırı, güçlü destelerin bu bütçeyi aştığını düşündürüyor **[çıkarım]** | Perde başına tipik hasar |
| Risk of Rain 2 | Eşya yığma: doğrusal, hiperbolik ya da üstel. Seviye artışı düşmanınkine eşit | Syringe yığın başına +%15 saldırı hızı; Shaped Glass 2 yığında son hasar ×4; Commando seviye başına +%30 can ve +%20 hasar, düşman da +%30 / +%20 | İlk döngüden sonra, eşya kategorileri çarpışınca **[çıkarım]** | Bölüm başına tipik DPS |
| Vampire Survivors | Silah evrimi: tam seviye silah + pasif + çoğu haritada 10:00'dan sonraki boss sandığı | Bir sandık 3, bazen 5 silahı evrimleştirebiliyor | Oyuncular eğlencenin ~20. dakikada başladığını söylüyor **[izlenim]** | Dakika başına tipik DPS ve seviye |
| Brotato | Kategoriler arası çarpılan statlar | 20 fiyatlı bir eşya dalga 1→20 arasında ×3,5 pahalanıyor; aynı aralıkta Pursuer canı ×46,6 **[hesap]** | Dalga 12–18 **[çıkarım]** | Dalga başına tipik stat toplamı |
| Luck be a Landlord | Komşuluk çarpanları | Bounty Hunter komşu sikkeye 3×, Midas Bomb komşusunu yok edip 7×, Snail 2× (Erken Erişim değerleri) **[hayran]** | veri yok | Ödeme başına tipik gelir |
| Nodebuster | Büyüklük mertebesi atlayan kademeli yükseltmeler | Can +4 → +80 → +300 → +4 000 → +50 000 → +100 000; hasar +1 → +100 **[hayran]** | veri yok | Düşman eğrisi |
| Keep on Mining! | Yetenek kartı, ağaç, kazma | Her kart kaya canını da artırıyor | veri yok | Hiç sayı yok |
| **ERIGONE (bot)** | Düz statlar (saksı, aralık, yarıçap, hasar, skor çarpanı) + ×3 tavanlı rezonans | Puan/sn ×1 181, hasat/sn ×65, hasat başına puan ×18 (R1→R50); R35'ten sonra yalnız ×1,29 **[proje + hesap]** | R15–R30, seçimsiz | — |

Kaynaklar: [Balatro Wiki: Jokers](https://balatrowiki.org/w/Jokers), [Steam başarım istatistikleri: Balatro](https://steamcommunity.com/stats/2379780/achievements) (4 Aralık 2026 anlık görüntüsü), [RoR2 Wiki: Item Stacking](https://riskofrain2.wiki.gg/wiki/Item_Stacking), [VS Wiki: Evolution](https://vampire.survivors.wiki/w/Evolution), [Vaporlens: Vampire Survivors](https://vaporlens.app/app/1794680/vampire_survivors.md), [Brotato Wiki: Shop](https://brotato.wiki.spellsandguns.com/Shop), [Gamepretty LBAL listesi](https://gamepretty.com/?p=28557), [Mejoress Nodebuster rehberi](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/), [Steam: Keep on Mining!](https://store.steampowered.com/app/3769130/Keep_on_Mining/), [Slay the Spire wiki.gg: Corrupt Heart](https://slaythespire.wiki.gg/wiki/Corrupt_Heart).

Oyuncu tarafındaki ortak yapı şu: **düşman ya da hedef doğrusal veya oranı düşen bir eğriyle büyürken oyuncu gücü bağımsız kategorilerin çarpımıyla büyüyor**. RoR2 bunu en açık gösteren örnek. Oyuncunun seviye başına büyümesi düşmanınkiyle birebir aynı, yani seviye yarışı berabere bitiyor ve kimin önde olduğunu eşyalar belirliyor ([RoR2 Wiki: Item Stacking](https://riskofrain2.wiki.gg/wiki/Item_Stacking)) **[hesap]**. Brotato'da fiyat ×3,5, düşman canı ×11–47 büyüdüğü için aynı şeyi tekrar tekrar almak yetmiyor, kategorilerin birbirini çarpması gerekiyor **[çıkarım]**. Balatro'daki tek vekil ölçü başarımlar. Oyuncuların %71,4'ü en az bir run kazanmış, %47,7'si tek elde 1 milyon atmış ([Steam](https://steamcommunity.com/stats/2379780/achievements)). 1 milyon, son White boss hedefinin (100 000) 10 katı. Bu, tipik kazanan yapının son hedefi bir büyüklük mertebesi aştığını düşündürüyor **[çıkarım]**. Bu sayıların bir kısmı endless'te atılmış olabilir, çünkü başarımlar ömür boyu en iyi değeri sayıyor. Aynı kaynakta 100 milyon atanların oranı (%22,4) Gold Stake kazananlarından (%12,2) yüksek. Yani bir oyuncu kitlesi kazanmanın gerektirdiğinden çok daha fazlasını kuruyor ve bunu bir hedef olarak kovalıyor.

## ERIGONE'nin talebi Balatro'dan dik, kırılma ise R15'te kendiliğinden geliyor

Önce bir düzeltme. Güncel profilde kota "her 5 round" değil. Run50_GecOyunV1'de **15 kota dönemi** var. Her dönem 3 ya da 4 round sürüyor ve bir Sınama round'uyla kapanıyor (R3, 6, 10, 13, 16, 20, 23, 26, 30, 33, 36, 40, 43, 46, 50). Round süresi R1–R5'te 45 sn, R6–R10'da 55 sn, R11'den sonra 65 sn **[proje]**. Ölçülen 8 run'ın kota ve Sınama hedefleri profildeki değerlerle birebir örtüşüyor. Aşağıdaki "gereken puan/sn", dönem kotasının dönemin toplam saniyesine bölümü. **Tempo oranı** bunun ölçülen puan/sn'ye oranı: 1'in altı kotanın tutmadığı, 1'in çok üstü kotanın baskı kurmadığı anlamına geliyor **[hesap]**.

### Dönem dönem talep, tempo ve aşım

| Dönem | Round'lar | Süre (sn) | Kota | Gereken puan/sn | Adım | Ölçülen puan/sn | Tempo oranı | Dönem sonu aşım (dönem puanı ÷ kota) | Sınama hedefi | Sınama aşımı |
|---|---|---|---|---|---|---|---|---|---|---|
| P1 | R1–3 | 135 | 40 | 0,30 | — | R1 0,46 · R3 0,54 | 1,55 · 1,82 | 1,68 | 10 | 2,45 |
| P2 | R4–6 | 145 | 75 | 0,52 | 1,75 | R5 1,18 | 2,28 | 2 round'da 1,25 | 25 | ölçülmedi |
| P3 | R7–10 | 220 | 190 | 0,86 | 1,67 | R8 1,57 · R10 1,93 | 1,82 · 2,23 | 1,98 | 40 | 2,65 |
| P4 | R11–13 | 195 | 500 | 2,56 | **2,97** | R13 4,88 | 1,90 | **1,49** | 150 | 2,12 |
| P5 | R14–16 | 195 | 1 200 | 6,15 | 2,40 | R15 15,9 | 2,58 | 2 round'da 1,38 | 430 | ölçülmedi |
| P6 | R17–20 | 260 | 3 900 | 15,0 | 2,44 | R18 53,7 · R20 64,2 | 3,58 · 4,28 | 3,59 | 1 000 | 4,17 |
| P7 | R21–23 | 195 | 5 200 | 26,7 | 1,78 | R23 95,3 | 3,57 | 3,37 | 1 700 | 3,65 |
| P8 | R24–26 | 195 | 7 100 | 36,4 | 1,37 | R25 204,4 | 5,61 | 2 round'da 3,58 | 2 300 | ölçülmedi |
| P9 | R27–30 | 260 | 13 000 | 50,0 | 1,37 | R28 306,5 · R30 292,5 | **6,13** · 5,85 | **6,03** | 3 000 | **6,34** |
| P10 | R31–33 | 195 | 16 000 | 82,1 | 1,64 | R33 320,3 | 3,90 | 4,23 | 4 300 | 4,84 |
| P11 | R34–36 | 195 | 22 000 | 112,8 | 1,37 | R35 422,1 | 3,74 | 2 round'da 2,61 | 6 500 | ölçülmedi |
| P12 | R37–40 | 260 | 38 000 | 146,2 | 1,30 | R38 531,9 · R40 415,7 | 3,64 · 2,84 | 3,49 | 8 400 | 3,22 |
| P13 | R41–43 | 195 | 37 000 | 189,7 | 1,30 | R43 578,9 | 3,05 | 3,04 | 11 000 | 3,42 |
| P14 | R44–46 | 195 | 48 000 | 246,2 | 1,30 | R45 659,6 | 2,68 | 2 round'da 1,81 | 13 000 | ölçülmedi |
| P15 | R47–50 | 260 | 68 000 | 261,5 | **1,06** | R48 620,7 · R50 543,3 | 2,37 · **2,08** | 2,32 | 13 000 | 2,72 |

Kaynak: bot ölçümü ve profil **[proje]**; bütün oranlar **[hesap]**. "Ölçülmedi" yazan Sınama round'ları ölçüm tablosunda yok.

Tablonun ilk mesajı, **en sıkı dönemlerin P1 (1,68) ve P4 (1,49) olduğu**. R1 tek başına dönem payının 1,54 katını topluyor, yani bot açılış kotasını rahat geçiyor. Asıl dar boğaz, talebin en dik adımı olan P4'te (×2,97). İkinci mesaj, tempo oranının bir dağ çizdiği: 1,55'ten başlıyor, R28'de 6,13 ile zirveye çıkıyor, R50'de 2,08'e iniyor. Üçüncüsü Sınama'yla ilgili. Sınama hedefi bütün run boyunca **dönemin round başına düşen kota payının 0,75–1,07 katı** **[hesap]**. Balatro'da boss blind Small'un 2, Big'in 1,33 katı. ERIGONE'de Sınama sayısal bir sıçrama taşımıyor ve son iki Sınama hedefi eşit (13 000 → 13 000). P13 kotası da mutlak sayıda P12'den düşük görünüyor (37 000 < 38 000), oysa round başına pay 9 500'den 12 333'e çıkıyor **[hesap]**. Ekranda düşen bir sayı oyuncuya rahatlama gibi okunabilir.

### Güç ile talep beşer round'da nasıl yarışıyor

| Aralık | Puan/sn büyümesi | Gereken puan/sn büyümesi | Güç ÷ talep | Hasat/sn büyümesi | Hasat başına puan büyümesi |
|---|---|---|---|---|---|
| R1 → R5 | 2,57× | 1,75× | 1,47 | 1,96× | 1,31× |
| R5 → R10 | 1,64× | 1,67× | 0,98 | 1,57× | 1,04× |
| R10 → R15 | **8,24×** | 7,12× | 1,16 | 2,99× | 2,76× |
| R15 → R20 | 4,04× | 2,44× | **1,66** | 1,91× | 2,11× |
| R20 → R25 | 3,18× | 2,43× | 1,31 | 2,14× | 1,49× |
| R25 → R30 | 1,43× | 1,37× | 1,04 | 1,09× | 1,31× |
| R30 → R35 | 1,44× | 2,26× | **0,64** | 1,31× | 1,10× |
| R35 → R40 | 0,98× | 1,30× | 0,75 | 0,95× | 1,04× |
| R40 → R45 | 1,59× | 1,68× | 0,95 | 1,59× | 1,00× |
| R45 → R50 | 0,82× | 1,06× | 0,77 | 0,81× | 1,02× |
| **R10 → R25** | **105,9×** | 42,1× | 2,51 | 12,2× | **8,65×** |
| **R30 → R50** | **1,86×** | 5,23× | 0,36 | 1,60× | 1,16× |

Kaynak: **[proje]** verisinden **[hesap]**. Puan/sn = hasat/sn × hasat başına puan.

Bu tablo kırılmanın nereden geldiğini gösteriyor. R10–R25 arasında güç 106 kat, talep 42 kat büyüyor. Güç artışının iki ayağı var: hasat/sn ×12 (saksı 12 → 20, aralık 2,29 → 1,11 sn, saldırı başına vuruş 3,3 → 6,0) ve hasat başına puan ×8,65. İkinci ayağın yalnız ×1,95'i doğrudan skor çarpanından geliyor **[proje]**. Kalan ~×4,4'ün kaynağı (bitki değeri, nadirlik, rezonansın ×3 tavanı) bu tabloda ayrışmıyor ve ölçülmesi gereken ilk şey bu. R30'dan sonra yön tersine dönüyor: talep 5,2 kat büyürken güç yalnız 1,9 kat büyüyor. Kota oyuncuyu yavaşça yakalıyor ama R50'de hâlâ 2,3 kat geride kalıyor. Sonuç **ne büyüme ne tehdit hissi veren bir son çeyrek**. Talep eğrisinin kendisi Balatro'ya benziyor: başa yığılmış ve oranı düşen bir eğri. Ama oyuncu eğrisi Balatro'nun tersi. Balatro'da ölçeklenen jokerler geç antelerde hızlanırken hedef yavaşlıyor. ERIGONE'de ise oyuncu ortada hızlanıyor, sonda duruyor.

### R35'ten sonra her stat bir tavana dayanıyor

| Stat | R1 | R10 | R20 | R30 | R35 | R50 | Tavan |
|---|---|---|---|---|---|---|---|
| Saldırı aralığı (sn) | 3,00 | 2,29 | 1,42 | 0,99 | 0,82 | 0,82 | R33'ten beri 0,82 |
| Hasar | 10 | 15,6 | 45,8 | 94,0 | 117,2 | 159,9 | R43'ten beri sabit |
| Common bitkiyi kesen vuruş sayısı | 2,26 | 1,59 | 1,00 | 1,05 | 1,02 | 1,04 | R18'den beri tek vuruş |
| Tırpan yarıçapı | 0,90 | 0,90 | 1,20 | 2,00 | 2,81 | 2,90 | R38'den beri 2,90 (alan ×10,4) |
| Saldırı başına vuruş | 2,15 | 3,29 | 6,00 | 8,45 | 9,44 | 10,70 | En çok 12,61 (R48); saksı yoğunluğuna bağlı |
| Saksı | 2 | 12 | 19,5 | 20 | 20 | 28,5 | R15–R40 arası 15–20, R43'ten sonra 28,5 |
| Hasat başına puan **[hesap]** | 1,70 | 2,33 | 13,54 | 26,4 | 29,1 | 30,7 | R35'ten beri ~30 |
| Seviye | 1 | 14 | 45 | 73 | 87 | 119 | Büyüyor, ama yukarıdakiler büyümediği için kartlar etkisizleşiyor **[çıkarım]** |

Kaynak: **[proje]**.

Burada iki ayrı sorun üst üste biniyor. Birincisi **hasar R18'den sonra Common bitkiye karşı ölü bir stat**. Hasar R18'den R50'ye 4,3 kat daha büyüyor, ama bitki zaten tek vuruşta ölüyor. İncelenen oyunlar dayanıklılığı oyuncunun gücüne bağlı tutmak için açık kurallar kullanıyor. Slay the Spire boss canını perde başına ~1,5 kat artırıyor, RoR2 düşman canını oyuncunun seviye büyümesiyle eşit tutuyor, Vampire Survivors bazı düşmanların canını oyuncu seviyesiyle çarpıyor ([VS Wiki: Enemies](https://vampire.survivors.wiki/w/Enemies)). İkincisi, R35'ten sonra **büyüyen tek şey seviye**, yani seçilen kartlar tavana dayanmış statlara gidiyor **[çıkarım]**. Bu, Keep on Mining! ve Vampire Survivors oyuncularının en çok şikâyet ettiği "geç oyunda yeni bir şey olmuyor" tablosunun ta kendisi (aşağıda).

### Yan yana: nerede benziyoruz, nerede ayrılıyoruz

| Ölçüt | Balatro | Diğer başarılı örnekler | ERIGONE (bot) | Sonuç |
|---|---|---|---|---|
| Talep eğrisinin şekli | Ante başına 2,67× → 1,43× | LBAL dik → düz; Lethal 1,82× → 1,27× | 1,75–2,97× → 1,30× → 1,06× | **Benzer** |
| Toplam talep artışı | White 167×, Purple 667× (8 ante) | Lethal 21,6× (10 kota); StS 3,6× | 883× (15 dönem); dönem başına ort. 1,62× | Daha uzun ve toplamda daha dik |
| Segment yapısı | 3 blind, boss kapatır | — | 3–4 round, Sınama kapatır | **Benzer** |
| Boss hedefi ÷ sıradan hedef | Boss 2× taban; The Wall 4×; Violet Vessel 6× | StS boss canı perdeyle büyüyor | Sınama, round kota payının 0,75–1,07 katı | **Farklı**: Sınama sayısal sıçrama değil |
| Kırılma anı | Ante 8 civarı ve endless | VS ~10–20. dakika; RoR2 ilk döngüden sonra | R15–R30 (run'ın %30–60'ı) | **Farklı**: erken |
| Kırılmanın kaynağı | Oyuncunun seçip sıraladığı ×Mult | Evrim, eşya çarpımı | Seçimsiz düz büyüme | **Farklı** |
| Final aşım katı | Tipik kazanan son hedefin ~10 katı **[çıkarım]** | veri yok | Kota 2,32×, Sınama 2,72× | ERIGONE'nin sonu daha az kırık |
| Zirve aşımın yeri | Run sonu ve endless | — | P9'da 6,03×, sonra iniyor | **Ters yay** |
| Geç oyun büyümesi | Ölçeklenen jokerler (Hologram, Obelisk) büyümeye devam ediyor | RoR2 sınırsız eşya | R35 → R50 ×1,29 | **Farklı**: düz |
| Düşman dayanıklılığı ↔ hasar | — | RoR2 seviyede eşit; StS boss ×1,5/perde | Common R18'den sonra tek vuruş | **Farklı**: hasar ölü stat |
| Kırılmadan sonra baskı | 8 Stake, süper-üstel endless | Ascension 20, Danger 5, Darkness 15, Reaper | Yok (sınırsız mod planlı) | Eksik |
| Erken sıkılık | Oyuncuların %89,7'si ante 4'e, %74,4'ü ante 8'e varmış | — | P1 1,68×, P4 1,49× en sıkı dönemler | Benzer yön |

Kaynaklar: yukarıdaki tablolar; [Balatro Wiki: Jokers](https://balatrowiki.org/w/Jokers); [Steam başarımları](https://steamcommunity.com/stats/2379780/achievements).

Bu karşılaştırmanın şaşırtıcı sonucu şu: **ERIGONE'nin sonu oran olarak Balatro'nun sıradan bir galibiyetinden daha az kırık**. Botun R50'deki aşımı 2,3×, Balatro'da tipik kazanan son hedefi ~10 kat aşıyor. Demek ki "oyun çok kolay" teşhisi sayının büyüklüğünden değil, üç başka şeyden geliyor. Kırılma çok erken ve herkese aynı geliyor. Kırılmayı oyuncu kurmuyor. Kırılmadan sonra hiçbir şey değişmiyor. Balatro'nun oyuncusu ante 8'de 100 000 hedefi 1 milyonla geçtiğinde bunu kendi joker sırasına borçlu. ERIGONE'nin botu R30'da kotayı 6 kat geçtiğinde bunu R10–R25'te herkese gelen stat artışına borçlu.

## Kırılma çarpan katmanlarından doğuyor, baskı araçlara konan bedelle dönüyor

### Oyunu kıran yapılar ve onları otomatik olmaktan çıkaran kapılar

| Yapı | Örnek ve sayı | Otomatik olmasın diye konan kapı | ERIGONE'deki karşılığı |
|---|---|---|---|
| Katmanlı çarpım: önce topla, sonra çarp | Balatro: Joker +4 Mult, Jolly +8, Half Joker +20; Polychrome ×1,5, Glass ×2, Cavendish ×3. Jokerler soldan sağa tetikleniyor; +Mult'u ×Mult'un soluna koymak öneriliyor **[doğrulandı / hayran]** | Nadirlik, dükkân, sınırlı joker yuvası | Bugün yok: rezonans her stat için tek bir "en güçlü" yuva |
| Kovalar: kova içinde topla, kovalar arası çarp | Diablo IV oyuncu analizi: aynı kovadaki bonuslar toplanıyor, kovalar çarpılıyor **[inceleme]** | Tek kovayı yığmak az, kovalara dağılmak çok kazandırıyor | Aile, tarif ve yükseltici için ayrı kovalar |
| Komşu sayısıyla büyüme | Loop Hero: Rock +%1 can, her komşu Rock/Mountain için +%1; Mountain komşu başına +%2; 3×3'lük tam Peak +%48 **[doğrulandı, ikincil kaynak]** | Peak haritada tek; 10 kaya/dağda yola Goblin Kampı doğuyor; Peak 2 günde bir Harpy çıkarıyor | Tamamlanmış desen ikramiyesi + küme bedeli |
| İkiye katlayıcı karo | Loop Hero River komşu karoların etkisini ikiye katlıyor; LBAL Bounty Hunter 3×, Midas Bomb 7×, Snail 2× **[doğrulandı / hayran]** | River harita kenarından başlamak zorunda; semboller nadir | Nadir yükseltici karo ailesi |
| Çok koşullu evrim | VS: tam seviye silah + eşleşen pasif + 10:00'dan sonraki boss sandığı **[doğrulandı]** | Üç koşul ve zaman kapısı | Geç oyunda rezonans seviyesi |
| Yığma türleri | RoR2: doğrusal (Syringe +%15), hiperbolik (Tougher Times: %13 → 20 yığında %75, %100'e hiç varmıyor), üstel (Shaped Glass 2ⁿ) **[doğrulandı]** | Hiperbolik eğri savunma ve şans statlarına; Shaped Glass 25. kopyada oyuncuyu öldürüyor | Savunma ya da şans statları rezonansta hiperbolik kalsın |
| Bir komşu tek yuva | Backpack Battles: bir eşya başka bir eşyanın yalnız bir yıldızını ve bir elmasını doldurabiliyor **[doğrulandı]** | Tek komşunun birden çok bonusu tetiklemesi engelleniyor | Aynı hücre aynı saksıda iki kovaya sayılmasın |
| Round'a bağlı nadirlik | Backpack Battles: R1 %90 Common / %10 Rare; R6 %10 Legendary, %1 Godly; R12–18 her kademe %20 **[doğrulandı]** | Güçlü parça erken gelemiyor | Karo kartı nadirliği round'a bağlı |
| Önce basit parça | LBAL: ilk spinlerde yalnız Common sembol; zorlanan tek strateji bilerek daha az çalışıyor **[doğrulandı]** | Karmaşıklık kademeli geliyor | İlk karo kartları 2–3 basit aileden |

Kaynaklar: [Balatro Wiki: Mult](https://balatrowiki.org/w/Mult), [Destructoid: Joker sırası](https://www.destructoid.com/how-to-order-jokers-in-balatro/), [Blizzard forumları: Diablo IV hasar kovaları](https://us.forums.blizzard.com/en/d4/t/this-is-why-your-damage-sucks%E2%80%94a-psa-on-damage-modifiers/58203), [Game Rant: Loop Hero karoları](https://gamerant.com/loop-hero-landscape-tiles/), [Gamepretty LBAL listesi](https://gamepretty.com/?p=28557), [VS Wiki: Evolution](https://vampire.survivors.wiki/w/Evolution), [Risk of Rain Wiki: Tougher Times](https://riskofrain.wiki.gg/wiki/Tougher_Times), [RoR2 Wiki: Item Stacking](https://riskofrain2.wiki.gg/wiki/Item_Stacking), [Backpack Battles Wiki: Game Mechanics](https://backpackbattles.wiki.gg/wiki/Game_Mechanics), [TrampolineTales blogu](https://blog.trampolinetales.com/questions-and-danswers/).

Kırılmayı yalnız birbirinden bağımsız katmanların çarpımı üretiyor. İki +%50 bonus toplanınca %200, çarpılınca %225 ediyor. Bonusların hepsi toplansaydı hasar doğrusal büyür ve ağır hissettirirdi ([ARPG hasar matematiği](https://bitesizebyte.blogspot.com/2026/02/the-mathematics-of-damage-calculation.html)) **[inceleme]**. Taban Mult 2 iken "+4 sonra ×3" 18, "×3 sonra +4" 10 ediyor. İki ayrı ×3 kaynağı ise ×9 ediyor **[hesap]**. Balatro'nun heyecanı oyuncunun bu katmanları kendisinin kurup sıralaması **[çıkarım]**. ERIGONE'nin bugünkü kuralı (stat başına en güçlü rezonans, basamaklar ve saksılar yığılmıyor) yapısal olarak bir "en büyüğü al" kuralı, bu yüzden tasarım gereği sıçrama üretemiyor **[çıkarım]**.

Komşuluk oyunlarında kırılmanın asıl kaynağı **ikiye katlayıcılar**. Loop Hero'nun River'ı ve LBAL'ın çarpan sembolleri zaten ölçeklenmiş komşuların üzerine çarpıyor. Kapılar da tekrar ediyor: güçlü parçaları round'a bağlayan nadirlik takvimi, birden çok koşul isteyen evrim, tek komşunun tek yuvayı doldurması, kümenin kendisinin tehdit doğurması. Hepsi aynı amaca hizmet ediyor: kırılma **erişilebilir olsun ama kendiliğinden gelmesin**. Bu oyunlar gücü çoğunlukla kırpmıyor, zamana yayıyor. Backpack Battles nadirliği round'a, LBAL karmaşık sembolleri ilk spinlerin sonrasına bağlıyor, yani etkinin büyüklüğü yerine parçanın ne zaman geldiği ayarlanıyor. Dengeyi hedef eğrisi (kira, blind, kota) kuruyor **[çıkarım]**.

İşaretleme de kapının bir parçası. LocalThunk demoda Four Fingers jokerini oyuncuların Balatro'nun kancasını ilk kavradığı "öğretici an" olarak anlatıyor ([Game Developer](https://www.gamedeveloper.com/design/balatro-creator-unveils-a-few-slick-signposting-strategies)). Backpack Battles dükkânda üzerine gelinen eşyadan birleşebileceği eşyalara mavi çizgiler çekiyor **[hayran]** ([Casual Game Guides](https://casualgameguides.com/walkthroughs/backpack-battles/backpack-layout-item-positioning)). Dorfromantik görevleri tahtada sayılabilir taleplere çevirmiş, çünkü başka ölçütler sezgisel ve anlatılabilir değilmiş. Ekip küçük animasyon ve seslerin oyuncu eylemine ağırlık kattığını da söylüyor ([Game Developer: Dorfromantik](https://www.gamedeveloper.com/disciplines/sparking-joy-through-tile-placement-in-idyllic-village-builder-i-dorfromantik-i-)).

### Kırılmadan sonra baskıyı geri getiren kollar

| Kol | Örnek | Nasıl çalışıyor | Neyi hedefliyor |
|---|---|---|---|
| Hedef eğrisini dikleştiren kademe | Balatro Green ve Purple: ante 8 hedefi 50 000 → 100 000 → 200 000 | Yalnız orta-geç antelerde sert; Purple ante 2'de 1,25×, ante 8'de 4× | Sayı |
| Araçlara vergi | Balatro: Red (Small Blind para vermiyor), Blue (−1 atma hakkı), Black/Orange/Gold (satılamayan, 5 round sonra bozulan, round başına $3 kira isteyen jokerler). StS: A5 iyileşme %75, A11 −1 iksir yuvası, A13 boss altını −%25, A16 dükkân +%10 | Kırılmanın araçlarını pahalılaştırıyor, hedefe dokunmuyor | Ekonomi ve esneklik |
| Motoru hedef alan boss | StS Heart tur başına en çok 300 can kaybediyor (A19: 200); Awakened One oynanan her Power'da güçleniyor; Time Eater belli kart sayısından sonra turu bitiriyor. Balatro The Wall 4× hedef | Belirli bir motoru sınıyor, sayıyı şişirmiyor | Motor |
| Küme bedeli | Loop Hero: 10 kaya/dağ Goblin Kampı, her 10 orman bir köy doğuruyor | Sinerjinin kendisi tehdit üretiyor | Aşırı yatırım |
| Bağlı ölçekleme | Keep on Mining! her kartta kaya canını artırıyor; VS canı oyuncu seviyesiyle çarpıyor; Nodebuster prestiji düşman ve ödülü birlikte artırıyor | Güç alırken dünya da güçleniyor | Kaçak büyüme |
| Sert son | VS 30:00 Reaper; Brotato 20. dalga; 20MTD 20 dakika | Run, güç anlamsızlaşmadan bitiyor | Süre |
| Hızlanan endless | Brotato karesel; Lethal kübik; Balatro süper-üstel. LBAL doğrusal (zayıf örnek) | Sonsuz modda kesin bir son | Sınırsız mod |
| Ekonomiyi sıkmak | Brotato Endless: malzeme düşme şansı dalga başına −%1,5 (taban %50), garanti Legendary sandık yok, fiyat ve yenileme Endless çarpanıyla artıyor | Oyuncunun büyüme hızını kesiyor | Büyüme hızı |

Kaynaklar: [Balatro Wiki: Stakes](https://balatrowiki.org/w/Stakes), [Balatro Wiki: Blinds and Antes](https://balatrowiki.org/w/Blinds_and_Antes), [Slay the Spire wiki.gg: Ascension](https://slaythespire.wiki.gg/wiki/Ascension), [Corrupt Heart](https://slaythespire.wiki.gg/wiki/Corrupt_Heart), [Awakened One](https://slaythespire.wiki.gg/wiki/Awakened_One), [Time Eater](https://slaythespire.wiki.gg/wiki/Time_Eater), [Game Rant: Loop Hero](https://gamerant.com/loop-hero-landscape-tiles/), [Steam: Keep on Mining!](https://store.steampowered.com/app/3769130/Keep_on_Mining/), [VS Wiki: The Reaper](https://vampire.survivors.wiki/w/The_Reaper), [Brotato Wiki: Endless Mode](https://brotato.wiki.spellsandguns.com/Endless_Mode), [Brotato Wiki: Shop](https://brotato.wiki.spellsandguns.com/Shop).

Balatro'da taban White dışındaki yedi stake'ten yalnız ikisi (Green, Purple) hedef eğrisine dokunuyor. Diğer beşi parayı, atma hakkını ve jokerlerin güvenilirliğini vergilendiriyor. Bu, **kırılmanın araçlarına yapılan baskının hedefe yapılan baskı kadar önemli olduğunu** gösteriyor **[çıkarım]**. Slay the Spire ise sayıyı küçük tutup belirli motorları sınıyor: Heart'ın tur sınırı, Awakened One'ın Power cezası, Time Eater'ın kart sayacı. Loop Hero bedeli sinerjinin içine gömüyor. Hiçbiri kırılmayı yasaklamıyor. Mega Crit güçlü kombo ve sinerjilere izin vermeyi tasarımının alametifarikası sayıyor ve tek oyunculu bir oyunda bunun rakibi kötü hissettirme gibi bir bedeli olmadığını söylüyor ([Game Developer: Road to the IGF](https://www.gamedeveloper.com/disciplines/road-to-the-igf-mega-crit-games-i-slay-the-spire-i-)). LocalThunk yamalarını çevresindeki stratejileri yutan ya da alınması için hiçbir neden bırakmayan kartlara yöneltiyor ve oyuncuların kendisinin asla atamayacağı skorlara ulaşmasından söz ediyor ([Rogueliker röportajı](https://rogueliker.com/balatro-interview/)). Edmund McMillen, Repentance dengesini hem daha az kırık hem daha az kötü run verecek şekilde ayarladıklarını anlatıyor ([GameGrin](https://gamegrin.com/articles/edmund-mcmillen-interview)). Bu, tek tek parçalardan çok sonuç dağılımını ayarlamak demek. Dan DiIorio Luck be a Landlord'da run'ların aynı anda birden çok strateji kullanan oyuncuyu ödüllendirecek şekilde tasarlandığını, zorlanan tek stratejinin bilerek daha az çalıştığını yazıyor ([TrampolineTales](https://blog.trampolinetales.com/questions-and-danswers/)). Akademik tarafta Kritz ve Gaina, diğer bütün sinerjileri gölgede bırakan aşırı güçlü sinerjilerin oyunu bayatlattığını ve tasarımcının bunları işaretlemesi gerektiğini söylüyor ([arXiv 2502.10304](https://arxiv.org/html/2502.10304v1)).

## Oyuncular kazanılmış kırılmayı seviyor, bedavasını ve silinenini değil

| Tema | Oyun ve ağırlık **[izlenim]** | ERIGONE için ders |
|---|---|---|
| Sürekli ve görünür büyüme övülüyor | Nodebuster: iyi tempoda gelen etkili yükseltmeler 0,49; Keep on Mining!: sayıların büyüdüğünü görmek 0,21 | Büyüme durmamalı; R35 sonrası düz bölge risk |
| Sinerji keşfi övülüyor | LBAL: sinerjiler ve onları çalıştırmak 0,61; Balatro: koşullu çarpanlı jokerler 0,41, çarpanların kazanılmış bir çağlayanla patlaması 0,13; Backpack Battles birleştirme 0,24 | Kırılma oyuncunun kurduğu bir şey olmalı |
| Güç fantezisi ve evrim övülüyor | VS: evrim sistemi 0,24, güç fantezisi 0,10 | Görünür bir "kırılma anı" gerekli |
| Yavaş başlangıç | VS: erken oyun angaryası 0,30; Nodebuster: dengesiz ilerleme 0,58 (yavaş başlayıp önemsizleşiyor) | Açılış zaten ayrı bir raporun konusu |
| Önemsiz geç oyun | VS: kilitler açılınca çok kolay 0,25, run'lar kendi kendine oynanıyor 0,16; Keep on Mining!: kısa, tekrarlı, yeni mekaniği olmayan geç oyun 0,52; LBAL 12–20. kattan sonra sıkılma | Bizim R35–R50 bölgemiz bu riskte |
| Zorunlu yapı | Balatro yüksek stake'lerde yalnız birkaç yapı geçerli 0,37; Brotato 0,10; Backpack Battles 0,07; Loop Hero 0,07 | Tek bir rezonans ailesi her run'ın cevabı olmamalı |
| Şans sinerjinin önünü kesiyor | Balatro: şans baskın 0,48, kilit açıldıkça joker havuzu sulanıyor 0,23; LBAL: fazla şansa bağlı 0,52; Backpack Battles 0,14 | Yükseltici karo yalnız şansa kalmamalı |
| Karşı hamlesi olmayan boss | Balatro: boss blind'ların karşı hamlesi yok 0,37, desteyi doğrudan sayıyor 0,31 | Sınama kuralı önceden görünmeli |
| Run'lar birbirine benziyor | Loop Hero 0,7 (en büyük şikâyet); Brotato 0,37; Balatro 0,31 | Rezonans çeşitliliği tekrar hissine karşı |
| Güç okunurluğu bozuyor | VS: geç oyundaki görsel kalabalık 0,25 | Rezonans geri bildirimi az ve yerinde olmalı |

Kaynaklar: Vaporlens sayfaları: [Nodebuster](https://vaporlens.app/app/3107330/nodebuster.md), [Keep on Mining!](https://vaporlens.app/app/3769130/keep_on_mining.md), [Luck be a Landlord](https://vaporlens.app/app/1404850/luck_be_a_landlord.md), [Balatro](https://vaporlens.app/app/2379780/balatro.md), [Backpack Battles](https://vaporlens.app/app/2427700/backpack_battles.md), [Vampire Survivors](https://vaporlens.app/app/1794680/vampire_survivors.md), [Brotato](https://vaporlens.app/app/1942280/brotato.md), [Loop Hero](https://vaporlens.app/app/1282730/loop_hero.md).

Övgüler tek bir kalıbı izliyor: **görünür büyüme, oyuncunun kazandığı bir "aha" sinerjisi ve isteyene kazanma koşulunun ötesine geçebilen bir run**. Uç kırılmalar (naneinf, sonsuz kombolar) nadir oldukları ve yapı becerisi istedikleri için seviliyor. Varsayılan bitiş biçimi olmaları istenmiyor **[çıkarım]**. Artımlı oyunlarda büyümenin aşırı angarya olmadan iyi bir tempoda gelmesi, sayıların mutlak büyüklüğünden daha çok övülüyor. Şikâyetler ise iki uçta toplanıyor. En sık şekil **"yavaş başlangıç, önemsiz son"** ve ortası ince kalıyor. Vaporlens'in Vampire Survivors özeti iki uç arasında neredeyse orta yol olmadığını not ediyor. Önemsiz son şikâyetleri, gücün büyümeye devam ettiği ama yeni kararların ya da tehditlerin gelmediği oyunlarda yoğunlaşıyor. Oyuncular orada daha büyük sayı değil, yeni mekanik, bir final boss'u ya da kendi koydukları zorluk istiyor. Duvar şikâyetleri ise zorluktan çok **ajansla** ilgili. Slay the Spire'ın zorluğu zorlayıcı ama adil diye övülüyor (0,7) ve 20 Ascension kademesi ayrıca değer görüyor (0,11) ([Vaporlens: Slay the Spire](https://vaporlens.app/app/646570/slay_the_spire.md)) **[izlenim]**. Oyuncuların kızdığı, kurdukları yapıyı cevapsız silen boss'lar.

Nerf tepkisinin en net örneği Slay the Spire 2. Mart 2026'daki isteğe bağlı beta yaması (v0.100.0) birçok sonsuz kombo kaynağını kısıp final boss'u Doormaker'ı güçlendirdi. Doormaker artık çekilen her onuncu kartı kalıcı olarak siliyor ve güç kazanıyordu. Steam puanı bir gecede %97'den %83'e düştü ve ~60 000 yorumun ~11 000'i olumsuz geldi ([Kotaku](https://kotaku.com/slay-the-spire-2-steam-review-bomb-balance-patch-prepared-doormaker-2000680603)) **[doğrulandı]**. PC Gamer sayıyı 9 000'in üstü diye veriyor **[özet]**. Mega Crit'in açıklanan amacı sonsuz kombolara ulaşmayı zorlaştırmaktı, onları kaldırmak değil ([PCGamesN](https://www.pcgamesn.com/slay-the-spire-2/patch-notes-infinites-nerfed)) **[doğrulandı]**. Ekip bunun birçok denge geçişinin ilki olduğunu ve hiçbir değişikliğin kesin olmadığını söyledi **[özet]** ([PC Gamer](https://www.pcgamer.com/games/card-games/mega-crit-responds-to-the-panic-over-slay-the-spire-2s-1st-balance-pass-saying-these-changes-are-the-first-of-many-no-change-is-necessarily-permanent)). Sonraki beta en tartışmalı değişiklikleri geri aldı **[özet]** ([Notebookcheck](https://www.notebookcheck.net/Slay-the-Spire-2-reverses-course-New-patch-rolls-back-criticized-changes.1261320.0.html)). Oyunu kolaylaştıran bir sonraki yama ise memnun bir şaşkınlıkla karşılandı **[özet]** ([GamesRadar](https://www.gamesradar.com/games/roguelike/slay-the-spire-2-players-surprised-by-patch-that-actually-makes-the-game-easier-with-big-ironclad-buffs-and-nerfs-to-infuriating-enemies-f-that-guy/)). Tepkiyi büyüten üç şey var gibi görünüyor: sevilen bir oynanış kaynağının kısılması, aynı yamada oyuncunun ajansını alan bir boss güçlendirmesi ve sevilen bir çıkışın ardından gelen ilk büyük yama **[çıkarım]**. Balatro'nun 1.0.1 yaması ise eğriyi kaydırmak yerine yeniden biçimlendirdi. White'ta ante 3 hedefi 2 800'den 2 000'e, ante 4 hedefi 6 000'den 5 000'e indi. Green ve Purple'da erken anteler düştü, geç anteler yükseldi ve Purple ante 8 200 000 oldu ([Press Start](https://press-start.com.au/news/2024/04/08/the-latest-balatro-update-has-some-massive-changes-that-should-make-winning-easier/)) **[doğrulandı]**. Yamada gerekçe yok. "Oyuncuların takıldığı erken-orta duvarı alçalt, tavanı yüksek kademelerde koru" okuması gazetecinin ve bizim yorumumuz.

## Bizim oyuna uygulama: gücü rezonansa taşı, baskıyı kuraldan kur

Aşağıdaki öneriler başka oyunların içeriğinden değil, ilkelerinden türetildi. Hepsi üç harekete dayanıyor. Birincisi, gücün bir kısmını seçimsiz düz büyümeden alıp oyuncunun kurduğu rezonansa taşımak. İkincisi, rezonansın tavanını çarpan katmanlarıyla açmak. Üçüncüsü, kırılmadan sonra baskıyı kotayı büyüterek değil, araçlara, motorlara ve kümelere konan bedelle kurmak. Kısıtlar korunuyor: kombo sistemi, hit-stop, vinyet nabzı ve tekrarlayan yazı yok. Rezonans geri bildirimi yalnız hareket ve ses. Bedava başlangıç saksısı yok. Kota artışı tek başına bir hedef değil. Bütün sayısal hedefler **[öneri]**, hiçbiri ölçülmedi.

### a) Rezonansı kırılma kaynağına çevirmek

Bugün bir saksının altındaki ve çevresindeki 2/3/4 hücre aynı aileden olunca bir stat ×1,5/×2/×3 alıyor. Stat başına yalnız en güçlü rezonans geçerli, basamaklar ve saksılar birbirini çarpmıyor **[proje]**. Pratikte bu, bütün tarlada **stat başına tek ve ×3 tavanlı bir yuva** demek. Kırılmanın matematiği bu yuvayı açmayı gerektiriyor. Yalnız açmanın yolu önemli: tek aileyi yığmayı değil çeşitliliği ödüllendirmeli, imleci tek bir noktaya park ettirmemeli ve şansa tamamen bağlı kalmamalı.

| Seçenek | Dayandığı ilke (kanıt) | Ne kazandırır | Risk | Karar |
|---|---|---|---|---|
| A. Ayrı çarpan kovaları (aile × tarif × yükseltici); kova içinde en güçlüsü | Balatro +Mult / ×Mult katmanları **[doğrulandı]**; Diablo IV kovaları **[inceleme]** | ×3 tavanını tek saksıda ×18'e açar, çeşitliliği ödüllendirir | Sayı patlaması; okunurluk | **1. sıra** |
| B. Nadir yükseltici karo (komşu rezonansı ×2 ya da bir basamak yukarı) | Loop Hero River, LBAL çarpan sembolleri **[doğrulandı / hayran]**; Backpack Battles nadirlik takvimi **[doğrulandı]** | Görünür bir "kırılma anı" | Şansa bağlılık (Balatro 0,48, LBAL 0,52 şikâyeti); baskın tek yapı | **2. sıra** |
| C. Tamamlanmış desen ikramiyesi (saksının çevresi tamamen tek aile → ×3'ün üstünde bir basamak) | Loop Hero Peak +%48 (komşu başına +%1–2'ye karşı) **[doğrulandı]**; Dorfromantik sayılabilir talepler **[doğrulandı]** | Hedef ve plan; ×3'ün üstünde bir basamak | Rastgele kartlarla erişilemezlik; dev tek küme imleci park ettirir | **3. sıra** |
| D. Geç oyunda rezonans seviyesi (bir ailenin katsayılarını yükselten kart) | Balatro'da el seviyeleri ve ölçeklenen jokerler **[doğrulandı]**; KoM / VS "geç oyunda yeni bir şey yok" şikâyeti **[izlenim]** | R35 platosuna büyüme kanalı | Kart havuzunun sulanması (Balatro 0,23) | **4. sıra** |
| E. Ayrık küme sayısına bağlı küçük tarla çarpanı | Önceki rapor: değeri tarlaya dağıt; LBAL'da çok stratejili run ödülü **[doğrulandı]** | Yayılmayı ödüllendirir, imleci yürütür | Tarlayı doldurma baskısı | **5. sıra (deneme)** |
| F. Saksılar arası sınırsız çarpım | RoR2 Shaped Glass üstel ve kendini 25. kopyada öldürüyor **[doğrulandı]**; Balatro'yu durdurmak süper-üstel endless gerektiriyor | Sınırsız tavan | Kaçak büyüme, tek ailenin zorunlu hale gelmesi | **Önerilmez** |
| G. 2/3/4 basamakları yerine komşu başına sürekli yüzde | Loop Hero Rock/Mountain **[doğrulandı]** | Pürüzsüz büyüme | Küçük artışlar his vermiyor, okuması zor | Yalnız C'nin içinde |

Aradaki farkı bir örnek gösteriyor **[hesap]**. Aynı saksıda 4 hücreli bir aile rezonansı (×3), bir tarif rezonansı (×3) ve bir yükseltici (×2) aynı statı hedeflesin. Bugünkü kural ×3 verir. Kovalar toplansa (1 + 2 + 2 + 1) ×6 eder. Kovalar çarpılırsa ×18 eder. Tarla düzeyinde de fark büyük. Saksıların %30'u böyle bir dizilimde olsun ve bütün saksılar aynı taban değeri üretsin. Bugünkü kural tarla çıktısını 0,7 + 0,3 × 3 = **×1,6** yapar, çarpılan kovalar 0,7 + 0,3 × 18 = **×6,1** yapar. İkinci sayı bugünkü kırılmanın (R30'da tempo 5,85) büyüklüğünde. Yani kovalar bugün seçimsiz gelen kırılmanın yerini doldurabilecek kadar güçlü.

#### 1. Kovalar çarpsın, kova içinde en güçlüsü kalsın

Rezonansı üç kovaya ayırmayı öneriyoruz **[çıkarım]**. Aile kovası bugünkü 2/3/4 basamakları, tarif kovası karışık tarifler (2 Enerji + 1 Kristal gibi), yükseltici kovası da B'deki karo. Her kovanın içinde bugünkü "en güçlü olan geçerli" kuralı kalır, böylece aynı ailenin spam'i ödüllendirilmez. Kovalar birbiriyle çarpılır, böylece farklı aileleri ve tarifleri aynı saksıda buluşturmak ödüllendirilir. Bu, Diablo IV'te oyuncu analizinin anlattığı yapının ve Balatro'nun toplama-çarpma katmanlarının sadeleştirilmiş hali. Backpack Battles'taki kural da korunmalı: bir hücre aynı saksıda yalnız bir kovaya sayılsın. Risk okunurluk. Oyuncu bir saksının neden ×18 olduğunu görmeli. Çözüm, yerleştirme sırasında hangi hücrelerin hangi kovaya girdiğini gösteren bir önizleme ve rezonans oluştuğu anda bir kez hareket ve ses. Sürekli tekrarlanan yazı kullanılmamalı. Bu önizleme bir arayüz parçası olduğu için projedeki editörde düzenleme ve önizleme kuralına uymalı.

#### 2. Nadir yükseltici karo, ama yalnız şansa bırakılmadan

Kendisi stat vermeyen, ama komşu saksıların rezonansını ikiye katlayan ya da bir basamak yükselten bir karo ailesi kırılmanın görünür anını yaratır **[çıkarım]**. Loop Hero'nun River'ı ve LBAL'ın çarpan sembolleri bu rolü oynuyor. Gelişini Backpack Battles gibi round'a bağlamak gerekiyor. R1–R10'da hiç ya da çok az gelsin, P4–P6'dan sonra açılsın **[öneri]**. Oyuncuların en sert şikâyetlerinden biri şansın sinerjinin önünü kesmesi. Bu yüzden yükseltici bir koruma penceresiyle gelmeli. Örneğin P6'nın sonuna kadar en az bir kez teklif edilmeli **[öneri]**. Baskın yapı riskine karşı iki fren önerilir: yükseltici yalnız komşu kovayı yükseltsin, kendi kendini yükseltmesin; bir saksı en çok bir yükselticiden yararlansın.

#### 3. Tamamlanmış desen ikramiyesi

Bir saksının çevresindeki bütün hücreler tek aileden olunca ×3'ün üstünde bir basamak ya da tek seferlik bir ödül gelir. Bu, Loop Hero'daki 3×3 Peak'in komşu başına küçük artışlara karşı +%48 vermesinin ilkesi **[çıkarım]**. Kısmi ilerleme sayılabilir bir talep olarak görünmeli: "7/8 hücre". Bu Dorfromantik'in yaklaşımı. İki risk var. Rastgele karo kartlarıyla deseni tamamlamak çok nadir olabilir. Buna karşı kart teklifi, var olan bir kümeyi büyüten bir konum içermeli (aşağıda c). Daha önemli risk, tek bir dev kümenin imleci yine tek noktaya park ettirmesi. "Fareyle oynanan roguelike tempo" raporu bunun tam tersini, yani değerin tarlaya dağılmasını öneriyordu. Bu yüzden desen saksı başına küçük bir ayak izinde tanımlanmalı. Tarlanın bir köşesini kaplayan tek bir küme değil, birkaç ayrı tamamlanmış desen ödüllendirilmeli.

#### 4. Geç oyunda rezonans seviyesi

R35'ten sonra statlar tavana dayandığı için seviye kartlarının büyük kısmı boşa gidiyor (yukarıdaki tablo). Bir ailenin rezonans katsayılarını yükselten kartlar (×1,5/2/3 → ×1,75/2,5/4 gibi) geç oyuna bir büyüme kanalı açar **[çıkarım]**. Balatro'da el seviyeleri ve ölçeklenen jokerler aynı işi görüyor. Havuzu sulamamak için bu kartlar yalnız oyuncunun zaten rezonansı olan bir ailesi varsa ve yalnız P8'den sonra teklif edilmeli **[öneri]**. Bu seçenek ayrıca "geç oyunda yeni karar yok" şikâyetine doğrudan cevap veriyor.

#### 5. Deneme: ayrık küme sayısı

Tarlada birbirinden ayrı her rezonanslı küme küçük bir tarla çarpanı eklesin. Eklemeler kendi kovası içinde toplanır, diğer kovalarla çarpılır **[çıkarım]**. Amaç, rezonansın imleci tek noktaya kilitlemesini önlemek ve değeri tarlaya yaymak. Risk, oyuncunun bunu "tarlayı doldur" diye okuması. Bu yüzden yalnız A–C'den sonra ve yalnız gezen/sabit imleç farkı düşerse denenmeli.

**Önerilmeyenler.** Saksılar arası sınırsız çarpım (F), en hızlı kırılmayı ama en kötü dağılımı verir. Tek aileyi spam'lemek her run'ın cevabı olur. Bu Balatro'nun yüksek stake'lerinde ve Backpack Battles'ta en çok şikâyet edilen "zorunlu yapı" tablosu. RoR2 bile tek üstel eşyasını oyuncuyu öldüren bir kopya sınırıyla durduruyor. Komşu başına sürekli yüzde (G) ise his açısından zayıf. +%1'lik adımlar fark edilmiyor, basamaklar ise fark ediliyor **[çıkarım]**.

### b) Talep ve baskı: kotayı büyütmeden kırılmayı kazanılmış kılmak

Merkezdeki hamle **bedava gücü geri çekmek**. Bugün R10–R25 arasında hasat başına puan seçimsiz olarak ×8,65 büyüyor, bunun ×1,95'i doğrudan skor çarpanı. Bu büyümenin bir kısmı geri çekilip rezonans kovalarına taşınırsa kota aynı kaldığı halde iki şey birden olur **[hesap]**. Geri çekilen pay ~×3 olursa rezonansı yok sayan oyuncunun tempo oranı R20'de 4,28'den ~1,3–1,6'ya iner. Rezonans kuran oyuncu ise kovalarla (yukarıdaki ×6,1 örneği) bugünkü seviyeye ya da üstüne çıkar. Talep eğrisi tek bir sayı değişmeden "seçimsiz kırılma"dan "kazanılmış kırılma"ya döner. Bu, kullanıcının "kota artışı tek başına hedef olmasın" kararıyla uyumlu. Neyin geri çekileceği de önemli. Oyuncular oyunun hissini sevdiği için **hareketi besleyen büyüme (saldırı aralığı, yarıçap, saldırı başına vuruş) korunmalı**. Kesinti puanı çarpan düz kaynaklardan, yani doğrudan skor çarpanından ve hasat başına puanın seçimsiz büyümesinden gelmeli **[çıkarım]**. Dungeon Clawler oyuncularının şikâyeti de bir uyarı: düz oyuncu artışı yüzdesel düşman artışına yetişemiyor ve bu haksızlık gibi algılanıyor **[özet]** ([Steam tartışması](https://steamcommunity.com/app/2356780/discussions/0/4635988522932680277)). Geri çekilen güç rezonansa çarpan olarak, yani talebin büyüdüğü biçimde dönmeli.

| Sıra | Kol | Dayanak | ERIGONE'de nasıl | Risk |
|---|---|---|---|---|
| 1 | Bedava gücü geri çek, rezonansa taşı | Brotato, RoR2 ve Balatro'da hedef düz büyümeyi geçiyor, çarpan katmanları gerekiyor **[çıkarım]** | Doğrudan skor çarpanı ve hasat başına puanın seçimsiz büyümesi kısılır, kovalar açılır; kota aynı kalır | Rezonanssız oyuncu için his kaybı; hareket statları korunmalı |
| 2 | Geç oyuna yeni büyüme ve yeni karar | KoM 0,52, VS 0,25 / 0,16, Nodebuster 0,58 şikâyetleri **[izlenim]** | Rezonans seviyesi (a-4); yükseltici karo sıklığı geç round'larda artsın | Havuz sulanması |
| 3 | Sınama'yı motora karşı kural yap, önceden göster | StS Heart / Awakened One / Time Eater; Balatro The Wall **[doğrulandı]**. Ajans şikâyetleri (Balatro 0,37 / 0,31) ve StS2 Doormaker tepkisi | Örnek: "Bu Sınama'da en büyük ailenin rezonansı bir basamak düşer" kuralı ÖNİZLEME ekranında bir dönem önceden duyurulur. Bugün Sınama hedefi round payının 0,75–1,07 katı, yani sayısal baskı bütçesi boş | Yapıyı uyarısız silerse StS2 benzeri tepki |
| 4 | Küme bedeli | Loop Hero: 10 kaya → Goblin Kampı, Peak → Harpy **[doğrulandı]** | Tek aileden çok büyük bir küme, o bölgeye bir tarla olayı (kapris) çeker; olay görünür ve kaçınılabilir | Oyuncunun kurduğu yapıyı cezalandırma hissi |
| 5 | Bitki canını hasara bağla | KoM: kart = kaya canı; VS: can × oyuncu seviyesi **[doğrulandı]** | Common bitkiyi kesen vuruş sayısı R35'e kadar 1,3–2,0 bandında kalsın, hasar kartı ölü stat olmasın | **Bayrak:** bu da bir talep artışı; kota yerine bitki canı |
| 6 | İsteğe bağlı zorluk merdiveni ve sınırsız mod | Balatro stake'lerinin 7'sinden yalnız 2'si hedefe dokunuyor; StS Ascension, Brotato Danger, 20MTD Darkness **[doğrulandı]** | Kademeler araçları vergilendirsin: kart seçimi 3 → 2, bozulan karo bonusu, saksı kirası, bonussuz "boş" karolar. Sınırsız modda dönem oranı büyüsün (karesel ya da süper-üstel), doğrusal olmasın | Kapsam; ana run dengesinden sonra |

Kota eğrisinin şekline dair üç not var. Üçü de **bayraklı**, yani kota artışı değil, biçim önerisi. Birincisi, **final düz**. P15'in adımı ×1,06 ve son iki Sınama hedefi eşit (13 000). Balatro'nun son antesi ise özel boss'larla (6×'e kadar) bir hesaplaşma. Sayıları büyütmeden finali bir kural Sınaması'na (3. kol) çevirmek, sonu düzlükten çıkarır **[çıkarım]**. İkincisi, P13 kotası mutlak sayıda P12'den düşük. Round başı kota ya da tekdüze artan bir sayı göstermek bu yanlış okumayı önler **[öneri]**. Üçüncüsü, Balatro 1.0.1 dersi. Taban zorlukta eğriye dokunmamak, gelecekte eklenecek bir zorluk merdiveninde ise yalnız P9–P15'i dikleştirmek doğru ölçek. Purple'ın ante 2'de 1,25×, ante 8'de 4× olması bunun örneği **[çıkarım]**.

### c) Erken yayılma: değeri karo kartı, bedeli saksı belirlesin

Kullanıcının çerçevesi doğru ve veriler de onu destekliyor. 3 bedava saksı tarlayı doğrudan doldurur ve yayılmayı seçim olmaktan çıkarır. Yayılma ise zaten seviye kartlarıyla aynı hızda ilerliyor.

| Aralık | Seviye artışı | Saksı artışı | Talebin adım oranı |
|---|---|---|---|
| R1 → R5 | +4,5 | +4 | P1 → P2: 1,75× |
| R5 → R10 | +8,5 | +6 | P2 → P3: 1,67× |
| R10 → R15 | +14,5 | +8,5 | P3 → P5: 2,97× ve 2,40× |

Kaynak: **[proje]**; oranlar **[hesap]**.

Bugün R1–R10 arasında seviye 13, saksı 10 artıyor. Yani saksı başına bir karo kartı düşen bir düzen sayısal olarak zaten mümkün **[hesap]**. Kartın konumu değerin nerede olduğunu, saksı ise onu almanın bedelini belirler. Rezonans da bu sahiplenmeleri gruplamanın ödülü olur. Böylece yayılma rastgele kartlardan doğar ve imleç bir halkanın içinde kalamaz. Bu, önceki raporun "rastgele karo değeri saksıları ayırsın" önerisinin doğal uzantısı.

Başarılı örneklerden dört ilke uyuyor **[çıkarım]**. LBAL ilk spinlerde yalnız basit semboller veriyor. ERIGONE'de de ilk karo kartları 2–3 basit aileden gelmeli ki iki aynı aile hücresinin yan yana düşme şansı olsun. Balatro'nun Four Fingers anı ilk sinerjinin erken ve açık gelmesi gerektiğini gösteriyor. İkinci karttan itibaren üç konum seçeneğinden en az biri var olan bir aile hücresine komşu olmalı, böylece ilk ×1,5 rezonans R3'e kadar kurulabilsin **[öneri]**. Aynı teklifte en az bir konum mevcut tırpan alanının dışında olmalı ki hareket nedeni sürsün **[öneri]**. Backpack Battles nadirliği round'a bağlıyor. Yükseltici karolar P4'ten önce gelmemeli, desen ikramiyesi P5 civarında erişilebilir hale gelmeli **[öneri]**.

Bu düzen talep eğrisine iyi oturuyor. Saksıların üçte biri tek bir ×1,5 rezonans alsa tarla çıktısı yalnız ~%17 büyür (0,67 + 0,33 × 1,5) **[hesap]**. Yani açılışta güç kaynağı değil, bir **öğretici an**. Rezonansın ana motor olması gereken yer, talebin en dik adımlarının geldiği P4–P6 (×2,97, ×2,40, ×2,44). Bugün bu dik adımları seçimsiz stat büyümesi karşılıyor. Önerilen düzende onları oyuncunun ilk ciddi rezonans kümeleri karşılar ve kazanılmış kırılma P6–P9'da gelir. "Erken oyun tempo hissi" raporundaki açılış önerileri (arz, kısa round, erken karar) bu düzenle çelişmiyor. Onlar R1–R3'ün yoğunluğunu, bu öneri ise R3–R10'un yönünü ayarlıyor.

### Ölçüm planı: iki bot, dönem başına bir oran

En önemli tek değişiklik bir ölçüm değişikliği. Bot iki politikayla koşmalı: rezonansı **arayan** (karo kartlarını ve saksıları kümeleri büyütecek şekilde seçen) ve rezonansı **yok sayan** (rastgele ya da yalnız stata göre seçen). Kırılmanın kazanılmış olup olmadığını ancak bu ikisinin farkı söyler.

| Ölçüt | Bugün (bot medyanı) | Hedef: rezonansı yok sayan **[öneri]** | Hedef: rezonansı arayan **[öneri]** | Neden |
|---|---|---|---|---|
| Dönem sonu aşım, P1–P3 | 1,68 / — / 1,98 | 1,2–1,6 | 1,3–1,8 | Erken sıkı ama kazanılabilir |
| Dönem sonu aşım, P4–P8 | 1,49–3,59 | 1,2–1,8 | 2–4 | Talebin dik bölgesinde fark doğsun |
| Dönem sonu aşım, P9–P15 | 6,03 → 2,32 | 1,1–1,5 | 3–10 | Kırılma ödül olsun, zorunlu değil |
| Tempo oranı zirvesinin yeri | R28 (6,13) | — | P12–P15 | Yay ters dönsün, en büyük aşım sonda gelsin |
| Puan/sn büyümesi R35 → R50 | ×1,29 | ≥ ×1,3 | ≥ ×2,5 (talep ×2,3 büyüyor) | Geç oyunda büyüme sürsün |
| Rezonanslı hasatların puan payı | ölçülmüyor | — | P6'da ≥ %40, P9'dan sonra ≥ %60 | Gücün adresi gerçekten değişti mi |
| En yüksek tek saksı çarpanı | ≤ ×3 | ≤ ×3 | ×10–×20, nadir | Görünür kırılma anı |
| Common bitkiyi kesen vuruş | R18'den beri 1,0 | 1,3–2,0 (R35'e kadar) | — | Hasar kartı ölü stat olmasın (bayrak: talep) |
| İlk rezonansın round'u | ölçülmüyor | — | Run'ların ≥ %80'inde R3'e kadar | Öğretici an erken gelsin |
| Karo kartı hücrelerindeki saksı payı | ölçülmüyor | — | R10'da ≥ %70 | Yayılma kartla oluyor mu |
| Gezen ÷ sabit imleç hasadı | önceki raporun ölçütü | Düşmesin | Düşmesin | Kümeler imleci park ettirmesin |
| Kota tutturma oranı (taban zorluk) | ölçülmüyor | %60–80 | ≥ %95 | Yok sayan oyuncu kaybedebilsin ama ezilmesin |
| Run sonuçlarının dağılımı | 8 run medyanı | Uç run'lar raporlansın | Uç run'lar raporlansın | McMillen: hem kırık hem ölü run azalsın |

Ayrıca hasat başına puanın kaynakları (taban, nadirlik, doğrudan çarpan, rezonans, davranış çarpanı) her round ayrı kaydedilmeli. R10–R25'teki ×8,65'in ×4,4'lük açıklanmayan kısmı ölçülmeden neyin geri çekileceğine karar verilemez. Her değişiklik, Run50_GecOyunV1'in ayrı bir test kopyasında ve proje kuralı gereği sızıntı ve performans kontrolüyle denenmeli.

### Yapılmayacaklar

| Yapma | Neden |
|---|---|
| Bedava başlangıç saksısı vermek | Kullanıcı kararı; yayılma karo kartından doğmalı |
| Kotayı tek başına hedef olarak büyütmek | Kullanıcı kararı; önce bedava güç geri çekilmeli |
| Kombo, hit-stop, vinyet nabzı, tekrarlayan yazı eklemek | Kullanıcı kuralı; rezonans yalnız oluştuğu anda hareket ve sesle duyurulur |
| Saksılar arası sınırsız çarpım | Kaçak büyüme, tek ailenin zorunlu yapıya dönüşmesi |
| Yapıyı uyarısız silen Sınama kuralı | Ajans şikâyetleri ve StS2 Doormaker tepkisi |
| Sevilen bir rezonans yolunu silerek dengelemek | StS2 dersi: ulaşmayı zorlaştır, yok etme |
| Hareket statlarını (aralık, yarıçap) kısmak | Test edenler hissi sevdi; kesinti puan çarpanlarından gelmeli |
| Başka bir oyunun içeriğini taşımak | Yalnız ilke alınıyor |

## Açık sorular ve boşluklar

ERIGONE tarafında en büyük boşluk, botun rezonansı bilerek kurup kurmadığını bilmememiz. Bugünkü 8 run'ın medyanı ne rezonansın katkısını ne de run'lar arası yayılmayı gösteriyor. McMillen'in "hem kırık hem kötü run azalsın" hedefi dağılım ister, medyan yetmez. Hasat başına puandaki ×18 büyümenin kaynakları ayrışmıyor ve bütün sayılar bot ölçümü, insan Play verisi yok. "Common bitkiyi kesen vuruş" yalnız tek bitki türü için. Daha nadir bitkilerin canı hasarı daha uzun süre anlamlı tutuyor olabilir. Sınama round'larının kural etkileri (boss atmosferleri) bu tabloda görünmüyor. Bu yüzden "Sınama sayısal baskı taşımıyor" bulgusu yalnız hedef sayıları için geçerli.

Kaynak tarafında hiçbir oyun aşama başına tipik oyuncu gücünü yayımlamıyor. Karşılaştırmanın oyuncu tarafı bu yüzden yapısal ve Balatro'da ömür boyu başarım yüzdelerine dayanıyor. Luck be a Landlord'un ara kira değerleri ve Floor kuralları yalnız arama özetlerinden geldi ve sürümler arasında çelişiyor. Loop Hero sayıları ikincil bir kaynaktan ve sürüme göre değişmiş olabilir. Diablo IV kova yapısı bir oyuncu analizi, geliştirici açıklaması değil. RoR2 tablosundaki dakika/bölüm eşleşmesi bizim varsayımımız (bölüm başına 5 dk). Vampire Survivors Endless ve Halls of Torment Agony sayıları doğrulanamadı, bu yüzden rapora girmedi. Brotato, Vampire Survivors, Luck be a Landlord ve Loop Hero geliştiricilerinin kırılmayı bilerek bıraktıklarına dair birincil bir söz bulunamadı.

## Sonuç

Bu çalışmanın asıl bulgusu, ERIGONE'nin sorununun bir kolaylık sorunu değil, bir **sahiplik ve yay** sorunu olması. Talep eğrisi başarılı örneklere benziyor, hatta toplamda onlardan dik. Run sonundaki aşım da Balatro'nun sıradan bir galibiyetinden küçük. Oyunu bayatlatan, kırılmanın run'ın ortasında herkese aynı ve seçimsiz gelmesi, sonra büyümenin durması. Bu yüzden çözüm talebi büyütmek değil, gücün yerini değiştirmek. Rezonans bunun için doğal adres, çünkü ERIGONE'de yerleşimin seçime, seçimin de imleç hareketine dönüştüğü tek sistem o. Kovalar çarpılınca ×3'lük tavan tek saksıda ×18'e, tarlada yaklaşık ×6'ya açılıyor. Bu, bugün seçimsiz gelen kırılmanın yerini tam dolduracak büyüklükte.

İkinci bulgu, Sınama'nın sayısal baskı bütçesinin bugün neredeyse boş olması. Hedefler bir round'un kota payını aşmıyor ve final düz. Bu bir eksik gibi görünse de aslında bir fırsat. Kota artışı istenmediği için baskının taşıyıcısı tam da burası olabilir: önceden duyurulan, belirli bir rezonans motorunu sınayan ve yapıyı silmeden yön değiştirmeye zorlayan Sınama kuralları. Bir sonraki adım bir tasarım değil, bir ölçüm. Bot rezonansı arayan ve yok sayan iki politikayla koşturulmalı, hasat başına puanın kaynakları ayrıştırılmalı. Bu iki ölçüm olmadan hangi gücün geri çekileceğine dair her karar tahmin olarak kalır.

## Kaynaklar

**Wiki ve oyun verisi**
- [Balatro Wiki: Blinds and Antes](https://balatrowiki.org/w/Blinds_and_Antes) · [Stakes](https://balatrowiki.org/w/Stakes) · [Mult](https://balatrowiki.org/w/Mult) · [Jokers](https://balatrowiki.org/w/Jokers) · [Poker Hands](https://balatrowiki.org/w/Poker_Hands)
- [Steam başarım istatistikleri: Balatro](https://steamcommunity.com/stats/2379780/achievements)
- [Slay the Spire wiki.gg: Ascension](https://slaythespire.wiki.gg/wiki/Ascension) · [Corrupt Heart](https://slaythespire.wiki.gg/wiki/Corrupt_Heart) · [Awakened One](https://slaythespire.wiki.gg/wiki/Awakened_One) · [Time Eater](https://slaythespire.wiki.gg/wiki/Time_Eater)
- [LBAL Fandom: Rent](https://luck-be-a-landlord.fandom.com/wiki/Rent) · [Landlord](https://luck-be-a-landlord.fandom.com/wiki/Landlord) (yalnız özet)
- [Lethal Company Fandom: Profit Quota](https://lethal-company.fandom.com/wiki/Profit_Quota) (yalnız özet)
- [Brotato Wiki: Enemies](https://brotato.wiki.spellsandguns.com/Enemies) · [Waves](https://brotato.wiki.spellsandguns.com/Waves) · [Dangers](https://brotato.wiki.spellsandguns.com/Dangers) · [Endless Mode](https://brotato.wiki.spellsandguns.com/Endless_Mode) · [Shop](https://brotato.wiki.spellsandguns.com/Shop)
- [Risk of Rain 2 Wiki: Difficulty](https://riskofrain2.wiki.gg/wiki/Difficulty) · [Item Stacking](https://riskofrain2.wiki.gg/wiki/Item_Stacking) · [Risk of Rain Wiki: Tougher Times](https://riskofrain.wiki.gg/wiki/Tougher_Times)
- [VS Wiki: Mad Forest](https://vampire.survivors.wiki/w/Mad_Forest) · [Enemies](https://vampire.survivors.wiki/w/Enemies) · [Evolution](https://vampire.survivors.wiki/w/Evolution) · [The Reaper](https://vampire.survivors.wiki/w/The_Reaper) · [Curse](https://vampire.survivors.wiki/w/Curse)
- [20 Minutes Till Dawn Wiki: Darkness](https://20minutestilldawn.wiki.gg/wiki/Darkness)
- [Backpack Battles Wiki: Game Mechanics](https://backpackbattles.wiki.gg/wiki/Game_Mechanics)
- [Steam: Keep on Mining!](https://store.steampowered.com/app/3769130/Keep_on_Mining/)

**Geliştirici sözleri ve yamalar**
- [Game Developer: Road to the IGF – Slay the Spire](https://www.gamedeveloper.com/disciplines/road-to-the-igf-mega-crit-games-i-slay-the-spire-i-)
- [Rogueliker: Balatro röportajı](https://rogueliker.com/balatro-interview/) · [Game Developer: Balatro işaretleme stratejileri](https://www.gamedeveloper.com/design/balatro-creator-unveils-a-few-slick-signposting-strategies)
- [GameGrin: Edmund McMillen röportajı](https://gamegrin.com/articles/edmund-mcmillen-interview)
- [TrampolineTales blogu (Luck be a Landlord)](https://blog.trampolinetales.com/questions-and-danswers/)
- [Game Developer: Dorfromantik](https://www.gamedeveloper.com/disciplines/sparking-joy-through-tile-placement-in-idyllic-village-builder-i-dorfromantik-i-)
- [Press Start: Balatro 1.0.1](https://press-start.com.au/news/2024/04/08/the-latest-balatro-update-has-some-massive-changes-that-should-make-winning-easier/)
- [PCGamesN: StS2 sonsuz kombo nerfi](https://www.pcgamesn.com/slay-the-spire-2/patch-notes-infinites-nerfed) · [Kotaku: StS2 yorum bombası](https://kotaku.com/slay-the-spire-2-steam-review-bomb-balance-patch-prepared-doormaker-2000680603) · [PC Gamer: Mega Crit'in yanıtı](https://www.pcgamer.com/games/card-games/mega-crit-responds-to-the-panic-over-slay-the-spire-2s-1st-balance-pass-saying-these-changes-are-the-first-of-many-no-change-is-necessarily-permanent) · [Notebookcheck: geri alma](https://www.notebookcheck.net/Slay-the-Spire-2-reverses-course-New-patch-rolls-back-criticized-changes.1261320.0.html) · [GamesRadar: kolaylaştıran yama](https://www.gamesradar.com/games/roguelike/slay-the-spire-2-players-surprised-by-patch-that-actually-makes-the-game-easier-with-big-ironclad-buffs-and-nerfs-to-infuriating-enemies-f-that-guy/)

**Rehber, basın ve analiz**
- [Game Rant: Loop Hero karoları](https://gamerant.com/loop-hero-landscape-tiles/)
- [Gamepretty: LBAL listesi](https://gamepretty.com/?p=28557) · [Destructoid: Balatro joker sırası](https://www.destructoid.com/how-to-order-jokers-in-balatro/) · [Casual Game Guides: Backpack Battles](https://casualgameguides.com/walkthroughs/backpack-battles/backpack-layout-item-positioning) · [Mejoress: Nodebuster](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/)
- [Blizzard forumları: Diablo IV hasar kovaları](https://us.forums.blizzard.com/en/d4/t/this-is-why-your-damage-sucks%E2%80%94a-psa-on-damage-modifiers/58203) · [ARPG hasar matematiği](https://bitesizebyte.blogspot.com/2026/02/the-mathematics-of-damage-calculation.html)
- [PC Gamer: Balatro naneinf](https://www.pcgamer.com/games/roguelike/turns-out-that-balatro-like-tetris-before-it-can-only-be-finished-by-scoring-so-high-it-crashes-the-game)
- [Kritz & Gaina, "When 1+1 does not equal 2: Synergy in games"](https://arxiv.org/html/2502.10304v1)
- [Steam tartışması: Dungeon Clawler ölçeklemesi](https://steamcommunity.com/app/2356780/discussions/0/4635988522932680277) (yalnız özet)
- [Dot Esports: Lethal Company kota sınırı](https://dotesports.com/general/news/what-is-the-highest-quota-in-lethal-company-answered) · [Pocket Gamer: Luck be a Landlord](https://www.pocketgamer.com/luck-be-a-landlord/review/)

**Oyuncu izlenimi (Vaporlens)**
- [Balatro](https://vaporlens.app/app/2379780/balatro.md) · [Luck be a Landlord](https://vaporlens.app/app/1404850/luck_be_a_landlord.md) · [Slay the Spire](https://vaporlens.app/app/646570/slay_the_spire.md) · [Brotato](https://vaporlens.app/app/1942280/brotato.md) · [Vampire Survivors](https://vaporlens.app/app/1794680/vampire_survivors.md) · [Risk of Rain 2](https://vaporlens.app/app/632360/risk_of_rain_2.md) · [Backpack Battles](https://vaporlens.app/app/2427700/backpack_battles.md) · [Loop Hero](https://vaporlens.app/app/1282730/loop_hero.md) · [Nodebuster](https://vaporlens.app/app/3107330/nodebuster.md) · [Keep on Mining!](https://vaporlens.app/app/3769130/keep_on_mining.md)

**Proje verisi**
- ERIGONE bot ölçümü (profil A, 8 run medyanı) ve `Assets/ScriptableObjects/RunProfiles/Run50_GecOyunV1.asset` (Sınama takvimi, dönem kotaları, Sınama hedefleri, round süreleri)
- Önceki raporlar: `reports/Erken oyun tempo hissi.md`, `reports/Fareyle oynanan roguelike tempo.md`
