# Kolları tek çizgiye diz, kırılmayı R30'a ertele

Başarılı kotalı roguelike'larda talep dik başlayıp yavaşlıyor. Oyuncu gücü ise en az üç çarpan katmanıyla ve bu çarpanları üsse çeviren bir "sayı ekseniyle" talebin önüne geçiyor. Kırılma run'ın **%60–80'inde**, oyuncunun kurduğu bir birleşimle geliyor ve son hedef tipik olarak **~10 kat** aşılıyor: Balatro oyuncularının %47,7'si tek elde son White boss hedefinin 10 katını atmış, Luck be a Landlord topluluğu run'ın 12 kirasının 9.'sundan sonrasını kazanılmış sayıyor. Çok kollu oyunlar bu eşiği sayılara tavan koyarak değil üç yolla tutuyor. Güçlü katmanları zamana yayıyorlar (nadirlik, fiyat, yuva sınırı). Tek kümeyi ve tek ekseni frenliyorlar (aynı tür cezası, en büyük kümeyi izleyen talep, kümeden doğan tehdit). Zorluk merdivenlerinin çoğunu da hedefe değil oyuncunun araçlarına vergi olarak harcıyorlar. ERIGONE'nin bot eğrisi bu kalıbın tersi: kırılma **R15–R30'da (run'ın %30–60'ı)** ve seçimsiz geliyor, R28'de kotanın 6,1 katıyla tepe yapıyor, R50'de 2,1 kata iniyor. Önceki raporu da bir noktada düzeltmek gerekiyor. "×1,95'lik doğrudan skor çarpanı" aslında bir **hasar** çarpanıydı. Bu profilde oyuncu skor çarpanı hep 1,0. Kolları ortak bir para birimine, yani "kotanın üstündeki ikilenme"ye (M = log2(puan/sn ÷ gereken puan/sn)) çevirince tablo netleşiyor: R10→R25'teki 6,7 ikilenmelik güç artışının **~2 ikilenmesi (~%30) seçimsiz saksı tipi nadirliğinden** geliyor, yani ağaçta 30–200 altına açılan 1×3/2×3 saksılardan. Geri çekilecek asıl şey bu. Hareket statları ve bir hasar çarpanı değil. Önerimiz bu seçimsiz büyümeden ~1,4 ikilenmeyi geri almak, bir kısmını Kristal karolarına ve çarpan kovalarına bölünmüş rezonansa taşımak ve kırılmayı R30–R40'ta, P90 run'larının en az iki seçimli kovayı üst üste koyarak +3 ikilenmeye (×8) çıktığı bir eşik olarak tanımlamak. Bütün hedef sayılar öneri. Önce puanın kaynağa göre kaydı eklenmeli, sonra hepsi botla, iki politikayla ve P10/P50/P90 yüzdelikleriyle kalibre edilmeli.

**Okuma notu (etiketler).** **[doğrulandı]**: kaynak sayfa (wiki, mağaza, yama notu, röportaj) okundu; wiki sayıları sürüme bağlı. **[özet]**: yalnız arama özeti görüldü, sayfa açılamadı. **[hayran]**: hayran wikisi ya da rehberi. **[topluluk]**: Steam forumu ya da Reddit, yani tek tek oyuncu sözü. **[izlenim]**: Vaporlens'in Steam yorumlarından makineyle çıkardığı tema; ağırlık bir oyunun içindeki göreli bahsedilme sıklığı, oyunlar arasında karşılaştırılamaz. **[hesap]**: bizim aritmetiğimiz. **[çıkarım]**: kanıttan türettiğimiz yorum, hiçbir oyunda ölçülmedi. **[proje]**: ERIGONE kodu, verisi ya da bot ölçümü (Run50_GecOyunV1, profil A, 4 bot politikası × 2 tohum, R13'ten sonra n = 6, medyan). **[öneri]**: bu raporun önerdiği hedef ya da değişiklik; kaynağı yok, botla ve Play testiyle sınanmalı. Mağaza sayfaları yalnız İngilizce yorum sayısını gösterdiği için yorum sayısından yapılan satış tahminleri (Boxleiter: İngilizce yorum × 30–60) alt sınırdır. Geliştirici ve oyuncu sözleri alıntılanmadı, Türkçe özetlendi. Araştırma tarihi 4 Aralık 2026.

## Önce düzeltme: "×1,95 skor çarpanı" bir hasar çarpanıydı

Önceki rapor ("Roguelike güç ve zorluk eğrisi") R10→R25 arasında hasat başına puandaki ×8,65 artışın "yalnız ×1,95'inin doğrudan skor çarpanından geldiğini" yazdı ve "doğrudan skor çarpanının" geri çekilmesini önerdi. **Bu yanlıştı.** Bot CSV'sindeki `directMult` sütunu bir skor çarpanı değil, doğrudan **hasar** çarpanı: `SpecializationManager.DirectMultiplier × StartLoadoutManager.DirectDamageMultiplier × BossRewardManager.DirectDamageMultiplier` (`Tools/Verification/Editor/BalanceRunMeasurement.cs:1810`) **[proje]**. CSV'de bu sütun R25'te 6 run'ın 4'ünde 1,953. Bu, Keskin Bıçak Sınama ödülünün üç yığınının (1,25³) değeri, yani bıçağın hasarı **[proje + hesap]**. Bu profilde oyuncu düzeyindeki skor çarpanı her zaman **1,0**: çekirdek değer 1 ve hiçbir aktif ağaç düğümü, karo, Sınama ödülü ya da başlangıç seçeneği Player hedefli bir HarvestScoreMultiplier eklemiyor **[proje]**. Hasat başına puan üç çarpandan oluşuyor: nadirlik tabanı (Common/Uncommon/Rare/Epic/Legendary için 1/3/10/30/100) × saksı çarpanı (1 + Hasat Rekoru + saksının altındaki Energy karoları, hepsi **toplanarak**) × tek bir rezonans çarpanı (Şöhret ya da Değerli Hasat'tan en büyüğü, en çok ×3) (`Assets/Scripts/Managers/HarvestScoreManager.cs:21-42`, `Assets/Scripts/Planters/PlanterBrain.cs:232-233`, `Assets/Scripts/Managers/ResonanceManager.cs:101-112`) **[proje]**.

Bu formülle yeniden ayrıştırınca R10→R25 büyümesi kabaca iki parçaya bölünüyor: **×4,38 nadirlik karışımı** ve **×1,69 çarpan artığı** (run başına oranların medyanı; hasat başına puan ×8,27) **[proje + hesap]**. Nadirlik karışımındaki artışın büyük kısmı ağaçla açılan büyük saksı tiplerine geçişten geliyor. 1×1/1×2 saksıların doğma tabloları hasat başına 1,7–3,5 beklenen taban verirken R8–R15'te açılan 1×3 ve 2×3 tabloları 9,5–9,8 veriyor. R25'teki öldürme karışımı (%38 Common, %26 Uncommon, %20 Rare, %12 Epic, %3,9 Legendary) neredeyse 2×3 tablosunun kendisi **[proje]**. Kristal karoları, Nadir Filizler, Nadir Tohum ve doğma taşmasından gelen nadirlik şansı ise R25'te yalnız ~×1,1 açıklıyor **[çıkarım]**. Bu ayrışma CSV'deki nadirliğe göre öldürme sütunlarından **çıkarıldı, kaynak başına ölçülmedi**. Medyanlar tam çarpılmıyor (4,38 × 1,69 = 7,40, oysa 8,27), artık da Hasat Rekoru, Energy, rezonans ve yuvarlama olarak ayrışmıyor.

Aynı mantıkla toplam güç artışı da kaynaklara bölünebiliyor. Tablo, puan/sn'yi (saldırı temposu × saldırı başına vuruş × öldürme kesinliği × davranış ek hasadı × hasat başına puan) bağımsız çarpanlar sayan yaklaşık bir ayrıştırma. Birimi ikilenme (log2), yani çarpanlar toplanabiliyor.

| R10 → R25 güç kaynağı | Değişim | Çarpan | İkilenme | Pay | Seçime bağlı mı? |
|---|---|---|---|---|---|
| Saldırı temposu | aralık 2,29 → 1,11 sn | ×2,06 | +1,04 | %15 | Az: ağaç düğümlerini her run alıyor |
| Saldırı başına vuruş | 3,3 → 6,0 (yarıçap + saksı 12 → 20) | ×1,82 | +0,86 | %13 | Az |
| Öldürme kesinliği | Common'ı kesen vuruş 1,59 → 1,0 | ×1,59 | +0,67 | %10 | Hayır: hasar bitki canını aşıyor |
| Davranış ek hasadı | doğrudan olmayan öldürme payı %12,5 → %55,8 | ×1,98 | +0,99 | %15 | Evet: davranış karoları ve ödüller |
| **Saksı tipi nadirliği** | 1×3 / 2×3 doğma tabloları | **~×4,0** | **~+2,0** | **~%30** | **Hayır: 30–200 altınlık ağaç düğümü** |
| Nadirlik şansı (RSC) | Kristal, Nadir Filizler, Nadir Tohum, taşma | ~×1,1 | ~+0,14 | %2 | Kısmen |
| Çarpan artığı | Hasat Rekoru + Energy + rezonans + yuvarlama | ×1,69 | +0,76 | %11 | Karışık |
| Açıklanmayan | medyanların uyumsuzluğu | — | +0,27 | %4 | — |
| **Toplam güç (puan/sn)** | 1,93 → 204,4 | ×105,9 | **+6,73** | %100 | |
| **Talep (gereken puan/sn)** | 0,86 → 36,4 | ×42,1 | **+5,40** | | |
| **Marj (M) değişimi** | +1,16 → +2,49 | | **+1,33** | | |

Kaynak: bot ölçümü ve önceki rapordaki tablolar **[proje]**; ayrıştırma **[hesap]**. Öldürme kesinliği Common bitkiye göre, davranış payı toplam ÷ doğrudan öldürme oranından, saksı tipi ile nadirlik şansı ayrımı örtük RSC'den hesaplandı **[çıkarım]**.

Düzeltme, "neyi geri çekmeli" sorusunun cevabını değiştiriyor. Birincisi, **"doğrudan skor çarpanı" diye bir kol yok**, geri çekilecek bir şey de yok. İkincisi, ×1,95 bir hasar ödülü ve hasar R18'den sonra Common bitkiye karşı ölü bir stat. Keskin Bıçak'ı ya da diğer hasar ödüllerini kısmak R18 sonrasında puana neredeyse dokunmaz, yalnız R18 öncesindeki öldürme kesinliğini (en çok +0,67 ikilenme) etkiler **[çıkarım]**. Üçüncüsü, en büyük seçimsiz kaynak **saksı tipi nadirliği**. ~2 ikilenme, yani tek başına ~×4. Seçim maliyeti yok denecek kadar az ve botun dört politikası da onu R8–R15'te alıyor **[proje]**. Dördüncüsü, artığın içindeki Hasat Rekoru da seçimsiz bir ağaç düğümü. Ama en fazla ×2 (+1 ikilenme) ediyor ve Energy ile aynı kovada toplandığı için seyreliyor. Onu kesmek yerine koşula bağlamak daha doğru (öneri 4). Beşincisi, hareketi besleyen tempo ve yarıçap (birlikte ~1,9 ikilenme) **korunmalı**. Test edenler hissi sevdi ve bu iki stat imleci yürüten büyüme **[proje]**.

| Önceki raporun önerisi | Düzeltilmiş öneri | Neden |
|---|---|---|
| "Doğrudan skor çarpanını geri çek" | **Saksı tipi nadirlik farkını daralt.** Değerin bir kısmını Kristal karolarına ve rezonansa taşı | Asıl seçimsiz puan büyümesi saksı tablosunda (~+2 ikilenme); oyuncu skor çarpanı zaten 1,0 |
| "×1,95'lik kısmı kıs" | Sınama hasar ödüllerine puan gerekçesiyle **dokunma** | `directMult` hasar; R18'den sonra hasar fazlası boşa gidiyor |
| "Hasat başına puanın seçimsiz büyümesini kıs" | Hasat Rekoru'nu **koşullu** yap (rezonanslı ya da Energy karolu saksılarda) | ≤1 ikilenme; seçimsiz ama küçük ve seyreliyor |
| — | Bitki canını hasara bağla (**bayrak: talep değişikliği**) | Öldürme kesinliği +0,67 ikilenme seçimsiz; hasar kartları ölü stat olmasın |
| Hareket statlarını koru | Değişmedi | ~1,9 ikilenme; oyunun hissi |

Önceki raporun aritmetik iddiası, yani ~×3'lük bir geri çekilmenin rezonansı yok sayan oyuncunun R20 tempo oranını 4,28'den ~1,4'e indireceği, sayı olarak hâlâ doğru (4,28 ÷ 3 = 1,43) **[hesap]**. Ama ×3'ün kaynağı artık başka: var olmayan bir skor çarpanı değil, saksı tipi nadirliği, Hasat Rekoru'nun koşulsuz kısmı ve öldürme kesinliği.

## Yirmi beş başarılı oyun aynı kalıbı çiziyor: talep yavaşlıyor, güç çarpanla kaçıyor

### Başarı çıtasını geçen oyunlar: önce kota ve skor hedefi

Çıta en az ~10 000 satış ve Steam'de "Çok Olumlu" ya da daha iyi bir puan. İncelenen adaylardan **25'i** bu çıtayı geçiyor. Bunların **altısı doğrudan kota ya da skor hedefi** (kart, slot, plinko) oyunu, **altısı yerleşim oyunu** ve puan eşiği, görev ya da sayaçla çalışıyor. On üçü hedefsiz (can yarışı, hayatta kalma, aksiyon, imleç artımlı). Bunlar yalnız güç katmanı ve meta karşılaştırması için tabloda.

| # | Oyun | Steam puanı (İngilizce, 4 Ara 2026) | Yorum | Satış | Tür grubu |
|---|---|---|---|---|---|
| 1 | Balatro | Son Derece Olumlu, %98 | 106 247 | **Yayımlanmış**: 5 milyon+ (Oca 2025) | Kota/skor: kart, ante hedefi |
| 2 | CloverPit | Çok Olumlu, %90 | 13 094 | **Yayımlanmış**: 1 milyon+ (Kas 2025) | Kota/skor: slot, 3 round'luk borç kotası |
| 3 | Luck be a Landlord | Çok Olumlu, %94 | 5 363 | Tahmin: 161–322 bin (yalnız PC); geliştirici açıklamıyor | Kota/skor: slot, kira |
| 4 | Nubby's Number Factory | Son Derece Olumlu, %97 | 17 254 | Tahmin: 518 bin–1,04 milyon; üçüncü taraf 479–530 bin | Kota/skor: plinko, round kotası |
| 5 | Ballionaire | Çok Olumlu, %85 | 1 867 | Tahmin: 56–112 bin | Kota/skor: pinball, haraç |
| 6 | Aotenjo: Infinite Hands (Erken Erişim) | Çok Olumlu, %87 | 971 | Tahmin: 29–58 bin (çıtanın en zayıfı) | Kota/skor: mahjong, yükselen puan |
| 7 | Islanders | Son Derece Olumlu, %95 | 10 233 | **Yayımlanmış**: 1 milyon+ (Mayıs 2022) | Yerleşim: puan eşiği |
| 8 | Islanders: New Shores | Son Derece Olumlu, %96 | 1 279 | Tahmin: 38–77 bin | Yerleşim: puan eşiği |
| 9 | Dorfromantik | Son Derece Olumlu, %96 | 15 870 | Tahmin: 476–952 bin; üçüncü taraf 1,3–2 milyon | Yerleşim: görev + karo yığını |
| 10 | Against the Storm | Son Derece Olumlu, %95 | 19 476 | **Yayımlanmış**: 2 milyon (Ağu 2026) | Yerleşim: itibar hedefi + sabır saati |
| 11 | Thronefall | Son Derece Olumlu, %95 | 11 270 | **Yayımlanmış**: 1 milyon+ | Yerleşim/savunma: gece skoru |
| 12 | Loop Hero | Çok Olumlu, %91 | 16 158 | **Yayımlanmış**: 1 milyon (PC, Ara 2021) | Yerleşim: yerleştirmeyle dolan boss sayacı |
| 13 | Super Fantasy Kingdom (Erken Erişim) | Çok Olumlu, %87 | 3 217 | Tahmin: 97–193 bin | Şehir + savunma |
| 14 | BALL x PIT | Son Derece Olumlu, %95 | 16 231 | **Yayımlanmış**: 2 milyon (Ağu 2026) | Aksiyon + üs metası |
| 15 | Slots & Daggers | Çok Olumlu, %93 | 4 713 | **Yayımlanmış**: 10 günde 100 bin | Slot, can yarışı |
| 16 | Dungeon Clawler | Çok Olumlu, %92 | 2 540 | Tahmin: 76–152 bin | Pençe makinesi, can yarışı |
| 17 | Nodebuster | Son Derece Olumlu, %97 | 10 756 | Tahmin: 323–645 bin; üçüncü taraf ~339 bin | İmleç artımlı |
| 18 | Keep on Mining! | Çok Olumlu, %91 | 3 140 | Tahmin: 94–188 bin | İmleç artımlı |
| 19 | Deep Rock Galactic: Survivor | Çok Olumlu, %87 | 24 363 | **Yayımlanmış**: 1 milyon (EA'nın 1. ayı) | Hayatta kalma |
| 20 | Halls of Torment | Son Derece Olumlu, %95 | 21 523 | **Yayımlanmış**: 1 milyon+ (Eki 2024) | Hayatta kalma |
| 21 | Hades | Son Derece Olumlu, %98 | 143 670 | **Yayımlanmış**: 1 milyon (Eyl 2020) | Aksiyon |
| 22 | Dead Cells | Son Derece Olumlu, %96 | 44 976 | **Yayımlanmış**: 10 milyon+ | Aksiyon |
| 23 | Brotato | Son Derece Olumlu, %96 | 33 805 | **Yayımlanmış**: 1 milyon+ (EA, Eyl 2022) | Arena hayatta kalma |
| 24 | Risk of Rain 2 | Son Derece Olumlu, %95 | 166 008 | Tahmin: ~5–10 milyon | Aksiyon |
| 25 | Monster Train | Son Derece Olumlu, %96 | 12 285 | Tahmin: 369–737 bin | Kart |

Kaynaklar: Steam mağaza sayfaları ([Balatro](https://store.steampowered.com/app/2379780/Balatro/), [CloverPit](https://store.steampowered.com/app/3314790/CloverPit/), [LBAL](https://store.steampowered.com/app/1404850/Luck_be_a_Landlord/), [Nubby's](https://store.steampowered.com/app/3191030/Nubbys_Number_Factory/), [Ballionaire](https://store.steampowered.com/app/2667120/Ballionaire/), [Aotenjo](https://store.steampowered.com/app/3066570/Aotenjo_Infinite_Hands/), [Islanders](https://store.steampowered.com/app/1046030/ISLANDERS/), [New Shores](https://store.steampowered.com/app/2368930/ISLANDERS_New_Shores/), [Dorfromantik](https://store.steampowered.com/app/1455840/Dorfromantik/), [Against the Storm](https://store.steampowered.com/app/1336490/Against_the_Storm/), [Thronefall](https://store.steampowered.com/app/2239150/Thronefall/), [Loop Hero](https://store.steampowered.com/app/1282730/Loop_Hero/), [Super Fantasy Kingdom](https://store.steampowered.com/app/2289750/Super_Fantasy_Kingdom/), [BALL x PIT](https://store.steampowered.com/app/2062430/BALL_x_PIT/), [Slots & Daggers](https://store.steampowered.com/app/3631290/Slots__Daggers/), [Dungeon Clawler](https://store.steampowered.com/app/2356780/Dungeon_Clawler/), [Nodebuster](https://store.steampowered.com/app/3107330/Nodebuster/), [Keep on Mining!](https://store.steampowered.com/app/3769130/Keep_on_Mining/), [DRG: Survivor](https://store.steampowered.com/app/2321470/Deep_Rock_Galactic_Survivor/), [Halls of Torment](https://store.steampowered.com/app/2218750/Halls_of_Torment/), [Hades](https://store.steampowered.com/app/1145360/Hades/), [Dead Cells](https://store.steampowered.com/app/588650/Dead_Cells/), [Brotato](https://store.steampowered.com/app/1942280/Brotato/), [Risk of Rain 2](https://store.steampowered.com/app/632360/Risk_of_Rain_2/), [Monster Train](https://store.steampowered.com/app/1102190/Monster_Train/)) **[doğrulandı]**. Satış haberleri **[özet]**: [Gematsu: Balatro 5 milyon](https://gematsu.com/2025/01/balatro-sales-top-five-million), [PC Gamer: CloverPit 1 milyon](https://www.pcgamer.com/games/roguelike/slot-machine-roguelike-cloverpit-sells-1-million-copies-and-its-developer-celebrates-the-payout-by-adding-its-most-requested-feature-yet), [GamesRadar: Slots & Daggers](https://www.gamesradar.com/games/roguelike/another-roguelike-success-story-has-hit-steam-d-and-d-flavored-slot-machine-slots-and-daggers-sells-100-000-copies-in-10-days-a-surreal-number-for-a-solo-dev-like-me), [Coatsink: Islanders](https://coatsink.com/?p=15312), [Worthplaying: Against the Storm 2 milyon](https://worthplaying.com/article/2026/8/12/news/150690-against-the-storm-surpasses-2-million-copies-sold-across-all-platforms/), [gamesmarket: Thronefall](https://www.gamesmarket.global/indie-hit-thronefall-sells-over-one-million-copies-588b03986d04328e71544cbcb1d1b454/), [TechRaptor: Loop Hero](https://techraptor.net/gaming/news/loop-hero-sales-hits-1-million-copies-on-steam), [VGChartz: BALL x PIT 2 milyon](https://www.vgchartz.com/article/468682/ball-x-pit-sales-top-2-million-units-free-update-out-now/), [PC Gamer: DRG Survivor](https://pcgamer.com/games/roguelike/deep-rock-galactic-survivor-sails-past-a-million-sold-as-developers-salute-players-ravenous-appetite-for-space-dwarf-content), [TweakTown: Halls of Torment](https://www.tweaktown.com/news/107495/vampire-survivors-like-halls-of-torment-breaks-1-million-sales-coming-to-playstation-and-xbox/index.html), [GameSpot: Hades](https://gamespot.com/articles/hades-has-sold-1-million-copies-nearly-one-third-sold-in-last-few-days/1100-6482388/), [PC Gamer: Dead Cells](https://www.pcgamer.com/dead-cells-sells-over-10-million), [Brotato 1.0 basın bülteni](https://www.gamespress.com/Brotato-10-Release); üçüncü taraf tahminler [Raijin: Nubby's](https://raijin.gg/app/3191030/Nubbys_Number_Factory), [Raijin: Nodebuster](https://raijin.gg/app/3107330/Nodebuster). LBAL geliştiricisinin satış açıklamama kararı: [TrampolineTales](https://blog.trampolinetales.com/whats-next-for-luck-be-a-landlord/) **[doğrulandı]**. Boxleiter aralıkları **[hesap]**.

Çıtayı geçenler arasında belirgin bir alt grup var: **ucuz ve kısa run'lı** kota oyunları. Nubby's 2,99 $, LBAL ve CloverPit 5,79 $, Nodebuster 1,99 $ ve dördü de çıtayı rahat aşıyor **[doğrulandı]**. Ballionaire en düşük puanlı (%85). Topluluk şikâyetleri zorluktan çok rastgele ve üst üste binen karşı kurallarda toplanıyor (aşağıda). Jokers of Neon'un Steam sayfası bulunamadığı için listeden çıktı. Bad North çıtayı geçiyor ama skor hedefi yok. Lethal Company bir kota oyunu ama bu turda çıtası kontrol edilmedi.

### Talep eğrisi: hiçbir oyun sabit oran kullanmıyor

| Oyun | Talep birimi | Eğri şekli | Adım oranı (erken → geç) | Boss / özel adım | Run sonrası | Kanıt |
|---|---|---|---|---|---|---|
| Balatro (White) | Ante tabanı | Elle ayarlanmış üstel, oranı düşen | 2,7× → 1,4× / ante; blind başına ~1,3× | Boss 2×, The Wall 4×, Violet Vessel 6× | Endless süper-üstel; ante 39'da sayı taşıyor | [doğrulandı] + [hesap] |
| CloverPit | Borç / deadline (3 round) | Düzensiz üstel: büyük sıçrama + nefes | Ort. 3,28× / deadline ≈ **1,49× / round**; D4→D5 5,6×, D6→D7 2× | Boss yok; D3'ten itibaren çekiş başına %1,5 "666", borca +%5 | D10+ formül: 6× → 24× → 96× → ~1 450× | [hayran] + [hesap] |
| Luck be a Landlord | Kira (12 ödeme) | Dik başlayıp düzleşen | ~1,37× / ödeme; spin başına gelir 5 → 77,7 | Landlord final | Endless doğrusal (+500) | [özet] |
| Lethal Company | Kâr kotası | Kübik, oranı düşen | 1,82× → 1,27× / kota | — | Tavan yok | [özet] + [hesap] |
| Nubby's Number Factory | Round kotası | **Lastik bant**: oyuncunun pin değerlerini izliyor | Formül bilinmiyor | Özel round'lar, Nubby Trials | Endless | [doğrulandı] + [topluluk] |
| Ballionaire | Haraç (masa başına 9) | Yükselen | Bir eleştirmene göre 500 → 2 500 → 150 000 (düşük güven) | 3 Elder kural (tribulation) ekliyor | — | [doğrulandı] + [özet] |
| Islanders | Birikimli puan eşiği | Her pakette yükselen | Tablo yok | — | Ada sayısı | [doğrulandı] |
| Dorfromantik | Görev hedefi + karo yığını | **Görev ≈ en büyük açık grup + taban** | — | Fazlası başarısız sayılan sayı sınırlı görevler | — | [topluluk] + [hayran] |
| Against the Storm | İtibar hedefi + sabır saati | Sabit hedef (12/14/18) + doğrusal saat (0,255 puan/dk, ~55 dk) | — | Düşmanlık yıllarla ve genişlemeyle artıyor | 20 Prestige | [özet] + [hesap] |
| Loop Hero | Döngü başına düşman statı | Doğrusal (oran düşüyor: ×2,02 → ×1,51) | — | Boss sayacını yalnız karo yerleştirmek dolduruyor | — | [hayran] + [özet] |
| Thronefall | Gece savunması | Sabit kampanya | — | — | Çarpanları **çarpılan** isteğe bağlı mutatörler | [hayran] |
| Keep on Mining! | Kaya canı | Her kart kaya canını da artırıyor | — | — | — | [doğrulandı] |
| **ERIGONE (bot)** | Dönem kotası (15 dönem) | Ön yüklü, oranı düşen | 1,67–2,97× (P1–P6) → 1,30× → 1,06× (P15) | Sınama hedefi round payının 0,75–1,07 katı | Sınırsız mod planlı | [proje] + [hesap] |

Kaynaklar: [Balatro Wiki: Blinds and Antes](https://balatrowiki.org/w/Blinds_and_Antes), [CloverPit Wiki: Deadline](https://cloverpit.wiki.gg/wiki/Deadline), [CloverPit Wiki: Slot Machine](https://cloverpit.wiki.gg/wiki/Slot_Machine), [Lethal Company Fandom: Profit Quota](https://lethal-company.fandom.com/wiki/Profit_Quota), [Wikipedia: Nubby's Number Factory](https://en.wikipedia.org/wiki/Nubby%27s_Number_Factory), [Steam: Nubby's kota tartışması](https://steamcommunity.com/app/3191030/discussions/0/506199789077103896), [GameGrin: Ballionaire](https://gamegrin.com/reviews/ballionaire-review), [Wikipedia: Islanders](https://en.wikipedia.org/wiki/Islanders_(video_game)), [Steam: Dorfromantik görev boyu](https://steamcommunity.com/app/1455840/discussions/0/4840897142196780305/), [itemlevel: Dorfromantik görevleri](https://itemlevel.net/dorfromantik-all-about-quests-guide/), [ATS resmi wiki: Queen's Impatience](https://wiki.hoodedhorse.com/Against_the_Storm/Queen%27s_Impatience), [walk-through.games: ATS](https://walk-through.games/against-the-storm-guide-how-reputation-impatience-and-hostility-work/), [SteamAH: Loop Hero mekanikleri](https://steamah.com/loop-hero-wiki-guide-manual-mechanics-and-sheets/), [Thronefall skor](https://throne-fall.github.io/about/score.html), [Steam: Keep on Mining!](https://store.steampowered.com/app/3769130/Keep_on_Mining/); ERIGONE satırı önceki rapordan.

Üç kalıp tekrar ediyor. **Sonlu kısım elle ayarlanmış, endless formül.** Balatro da CloverPit de eski kazanma noktasında adım oranının kendisi büyüyen süper-üstel bir formüle geçiyor. Endless böylece "kaç katman yığabilirsin" sınavı oluyor ve her run bir yerde bitiyor **[çıkarım]**. **Round başına adım küçük.** Balatro'da blind başına ~1,3×, CloverPit'te round başına ~1,49×, LBAL'da ödeme başına ~1,37× **[hesap]**. ERIGONE'nin 3–4 round'luk dönem başına 1,45× büyüyen kotası round başına bunların hepsinden yumuşak. Yalnız dönemi tek bir aşama sayınca onlarla aynı ölçeğe geliyor. **Yerleşim oyunları talebi oyuncuya bağlıyor.** Dorfromantik görevin boyunu en büyük gruba göre ayarlıyor, Against the Storm düşmanlığı oyuncunun genişlemesiyle artırıyor, Loop Hero boss'u yerleştirmeyle çağırıyor. Nubby's ise tam lastik bandın riskini gösteriyor. Kota pin değerlerini izleyince oyuncular puan getirmeyen eksene, yani tahtayı temizlemeye kayıyor ve bunu her kotayı karşılayan yol olarak anlatıyor **[topluluk]**.

### Güç eksenleri: toplanan kovalar, çarpılan katmanlar, üsse çeviren sayı ekseni

| Oyun | Ödeme / güç formülü | Çarpan katmanı | Sayı ekseni (çarpanı üsse çeviren) | Tavan türü | Kanıt |
|---|---|---|---|---|---|
| Balatro | (Σ Chips) × (Σ +Mult) × Π(×Mult); kart kart, joker joker soldan sağa | 3 + açık uçlu ×Mult; kanonik kırılmada 4–5 | Elde tutulan/oynanan kart sayısı × yeniden tetikleme; joker yuvası; el boyu | Yuva sayısı, nadirlik, fiyat; ×Mult'a sayısal tavan yok | [doğrulandı] + [hesap] |
| CloverPit | Sembol değeri × Sembol çarpanı × Desen değeri × Desen çarpanı | Formülde 4 + Evil Deal ×2 + şansla Jackpot ×10 + yeniden tetikleme | Spin başına desen × round başına 3–7 spin | 33 tılsım sınırı, yer vergisi; çarpan tavanı yok | [hayran] + [doğrulandı] |
| Ballionaire | Top sayısı × tetikleyici değeri × mult × yığılan tetikleyiciler | ~3 | Doğan top sayısı (tavuk 12 yumurta topu) | Belgelenmiş tavan yok | [doğrulandı] + [hayran] |
| Nubby's | 2'nin kuvveti pin değerleri × ikiye katlayan eşyalar × yenileme | 2–3 | Yenileme ve ikiye katlama | Bulunamadı | [doğrulandı] + [topluluk] |
| Luck be a Landlord | Etkileşimli semboller | Doğrulanamadı | Görünen sembol (en çok 20) | 20 sembol sınırı | [doğrulandı] |
| Islanders | Taban + komşu bonusu/cezası, **hepsi toplanıyor** | 0 | Yarıçaptaki bina sayısı (toplamsal) | Aynı tür cezası | [hayran] |
| Dorfromantik | Yerleşim ve görev puanı; karo iadesi | 0 | Yok | Sayı sınırlı görev | [hayran] |
| Thronefall (skor) | Gece skoru × mutatör çarpımı × 1,1 | Mutatörler çarpılıyor (7 tanesi ×4,53) | — | 5 perk yuvası | [hayran] |
| DRG: Survivor | Toplanan kartlar × overclock × artifact | 2–3 | Yığılan artifact'lar (100–500 yığın tavanı) | Yığın tavanı | [doğrulandı] |
| Hades | Toplanan boon yüzdeleri (yama 022'den beri) × kritik | ~2 | — | Pom artışı azalan | [doğrulandı] |
| Dead Cells | Hasar = taban × 1,15^(stat − 1) | 1 üstel | Parşömen sayısı (sabit arz) | Stat başına can tavanı | [doğrulandı] |
| Brotato | Kategoriler arası çarpım | Birkaç | — | Kaçınma %60, saniyede 12 saldırı, kritik %100 | [doğrulandı] |
| Nodebuster | Büyüklük mertebesi atlayan düz kademeler; can → zırh/hasar dönüşümü | Dönüşüm düğümü | — | Yok | [hayran] |
| **ERIGONE** | Puan/sn ≈ tempo × hedef/saldırı × öldürme × (1 + davranış) × nadirlik tabanı × (1 + HR + ΣEnergy) × rezonans | Puan tarafında 3, hız tarafında 4 | Hedef/saldırı (yarıçap bandı 4 → 16 hücre) ve davranış ek hasadı; **hiçbiri bir çarpanı üsse çevirmiyor** | Rezonans ×3 ve "en güçlüsü"; RSC 95; şans ≤ 1; karo seviyesi 3; çoğu tavan sonlu arzdan | [proje] |

Kaynaklar: [Balatro Wiki: Card Modifiers](https://balatrowiki.org/w/Card_Modifiers), [Balatro Wiki: Shop](https://balatrowiki.org/w/Shop), [CloverPit Wiki: Slot Machine](https://cloverpit.wiki.gg/wiki/Slot_Machine), [CloverPit Wiki: Patterns](https://cloverpit.wiki.gg/wiki/Patterns), [CloverPit Wiki: Lucky Charms](https://cloverpit.wiki.gg/wiki/Lucky_Charms), [PCGamesN: CloverPit 1.1](https://www.pcgamesn.com/cloverpit/update-1-1-patch-notes), [Ballionaire Wiki: Tribulations](https://ballionaire.wiki.gg/wiki/Tribulations), [Wikipedia: Luck Be a Landlord](https://en.wikipedia.org/wiki/Luck_Be_a_Landlord), [SteamAH: Islanders rehberi](https://steamah.com/islanders-complete-guide/), [thronefall.app: mutatörler](https://thronefall.app/mutators/), [DRG:S Wiki: Mid-dive Upgrades](https://deeprockgalactic.wiki.gg/wiki/Survivor:Mid-dive_Upgrades), [DRG:S Wiki: Artifacts](https://deeprockgalactic.wiki.gg/wiki/Survivor:Artifacts), [Supergiant: Hades yama 022](https://www.supergiantgames.com/blog/hades-the-high-speed-update-patch-notes/), [Dead Cells Wiki: Stats](https://deadcells.wiki.gg/wiki/Stats), [Brotato Wiki: Stats](https://brotato.wiki.spellsandguns.com/Stats), [Mejoress: Nodebuster](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/).

Ortak kalıp **"katman içinde topla, katmanlar arası çarp"**. CloverPit'in tılsımları çoğunlukla bir çarpan katmanına +1/+2 ekliyor, Balatro'nun +Mult'u Mult havuzuna toplanıyor. Böylece tek parça okunur kalıyor ("+2"), toplam güç ise bileşik büyüyor **[çıkarım]**. Hades bonusları 2019'da açıkça çarpımdan toplamaya çevirdi, DRG: Survivor seviye kartlarını toplanır yaptı ve çarpımı birkaç adlı, bedelli kaynağa bıraktı. Overclock'lar bunun örneği: +%175 hasar −%40 ömürle geliyor ([Supergiant](https://www.supergiantgames.com/blog/hades-the-high-speed-update-patch-notes/), [DRG:S Wiki: Overclocks](https://deeprockgalactic.wiki.gg/wiki/Survivor:Overclocks)) **[doğrulandı]**. Kırılmayı asıl üreten şey ise **sayı ekseni**. Birim başına bir ×çarpan bir sayıyla buluşunca (elde tutulan Kral sayısı, spin başına desen, doğan top) skor (çarpan)^(sayı × tetikleme) diye büyüyor. Elle ayarlanmış 2–3× / aşama bir hedef buna yetişemiyor **[çıkarım]**. ERIGONE'de böyle bir eksen yok. Hedef/saldırı ve davranış ek hasadı hasat sayısını artırıyor ama her hasat yine tek bir saksı çarpanıyla puanlanıyor. Rezonans da "en güçlüsü" kuralıyla tek bir yuvaya kilitli **[proje]**. Bu, ERIGONE'nin kırılmasının neden çarpımsal değil basamaklı (saksı tipi, tavana dayanan statlar) olduğunu açıklıyor **[çıkarım]**.

### Kırılma run'ın %60–80'inde geliyor, kazanan son hedefi ~10 kat aşıyor

| Oyun | Kırılma noktası | Run içindeki yeri | Tipik aşım | Hangi birleşimle | Kanıt |
|---|---|---|---|---|---|
| Balatro | Kazananların çoğu son anteden önce son hedefi geçecek ele ulaşıyor | ~%75–100 (ante 6–8 / 8) | Oyuncuların %71,4'ü kazanmış, **%47,7'si tek elde 1 milyon** (son White boss hedefinin 10 katı), %22,4'ü 100 milyon (1 000 katı) | Steel × Baron × kopya joker × iki yeniden tetikleme × elde tutulan Kral sayısı (4–5 katman + sayı) | [doğrulandı] başarımlar + [hesap] |
| Luck be a Landlord | 12 kiranın 9.'su | **%75** | Floor 20'de gerçekçi kazanma %70–80 | Tek başına taşıyan semboller (Frying Pan), Thief + Wanted Poster | [topluluk] |
| Nubby's | Endless öncesi her kota karşılanıyor | — | Bir eleştirmene göre ~10¹² kat (milyar hedefe sekstilyon) | Pin ikiye katlayan eşyalar | [özet], tek kaynak |
| CloverPit | Kırılma tasarımın amacı | D10+ formül tavanı | Veri yok | Çarpan tılsımları + Evil Deal + şans | [doğrulandı] geliştirici |
| Dungeon Clawler | 10. kattan sonra güçlü yapılar otomatik pilotta | Bilinmiyor | — | — | [topluluk] |
| Ballionaire | En zor zorlukta bile optimize stratejiler tutarlı kazanıyor | — | — | — | [topluluk] |
| Islanders | Aşım birikimli puana akıyor; çözülmüş hal yok | — | 20. adada ~100 bin puan | Yerel yerleşim kuralı ustalığı | [topluluk] |
| Dorfromantik | Oyuncular Classic'i çözünce Hard Mode eklendi | — | — | Mükemmel yerleşim | [özet] |
| Against the Storm | Deneyimliler taban zorluğu rahat geçiyor; "aşım" erken kazanmak demek | — | — | İtibar motoru + meta saat indirimi | [topluluk] |
| Loop Hero | 13 283 döngü raporu | Sonsuz | — | Karo kombinasyonu + geri çekilme ekonomisi | [özet] başlık |
| Nodebuster | Can → zırh/hasar dönüşüm düğümünden sonra | Oyunun son kısmı | Prestijler hızla geçiliyor | Çaprazlama stat dönüşümü | [hayran] |
| Halls of Torment | İki baskın yetenek her şeyi önemsizleştiriyor | — | — | Tek baskın seçim | [izlenim] 0,16 |
| **ERIGONE (bot)** | **R15–R30** | **%30–60** | Tepe aşım P9'da 6,03×, final 2,32× | **Seçimsiz**: saksı tipi + tempo + davranış | [proje] |

Kaynaklar: [Steam başarımları: Balatro](https://steamcommunity.com/stats/2379780/achievements), [games.gg: Baron–Mime yapısı](https://games.gg/balatro/guides/baron-mime-balatro-build/), [Steam: LBAL Floor 20 tartışması](https://steamcommunity.com/app/1404850/discussions/0/3821921399621042119), [GamingOnLinux: Nubby's](https://www.gamingonlinux.com/2025/03/help-ive-discovered-nubbys-number-factory-a-plinko-style-roguelike-where-you-stop-the-sun-exploding/page=1/), [GamePressure: CloverPit geliştiricileri](https://www.gamepressure.com/newsroom/many-aaa-titles-have-been-exploiting-players-cloverpit-developers/ze89e8), [Steam: Dungeon Clawler Debt](https://steamcommunity.com/app/2356780/discussions/0/591764020514535067), [Steam: Ballionaire tartışması](https://steamcommunity.com/app/2667120/discussions/0/604143843941601313), [Steam: Islanders 20. ada](https://steamcommunity.com/app/1046030/discussions/0/3570700856102807765), [GOG: Dorfromantik yama notları](https://www.gog.com/forum/dorfromantik/master_branch_patch_notes), [Steam: ATS P20 tartışması](https://steamcommunity.com/app/1336490/discussions/0/4288061352815620461), [PC Gamer: Loop Hero sonsuz döngü](https://pcgamer.com/loop-hero-infinite-loop), [Vaporlens: Halls of Torment](https://vaporlens.app/app/2218750/halls_of_torment.md).

Balatro'da kanonik kırık yapının aritmetiği katman sayısının etkisini gösteriyor. Elde tutulan Steel kart ×1,5, Baron her Kral için ×1,5 veriyor. Mime ve Red Seal ile kart başına üç tetikleme olunca tek kart (1,5 × 1,5)³ ≈ ×11,4, dört Kral ≈ ×16 800 ediyor. Mütevazı bir 500'lük taban elle bu, son White boss hedefinin ~84 katı. Hepsi bir joker çifti, bir geliştirme, bir mühür ve dört karttan geliyor **[hesap]**. Değiştirilmemiş bir el ise (~340 puan) son hedefe ~300 kat uzak. Yani son hedefin ~%99,7'sini yapı karşılıyor **[hesap]**. Bu oyunlarda **10 katlık aşım bir hata değil, ödül**. Tasarımcılar kırılmayı engellemeye çalışmıyor, **zamanını ve sıklığını** yönetiyor. Yamaladıkları başarısızlık türü, run'ı tek başına ve erken kıran tek bir parça. LocalThunk çevresindeki stratejileri yutan jokeri değiştiriyor, CloverPit ekibi Cigarettes ve CloverPot'u fazla oyun kırıcı bulup kıstı. Geç gelen çok katmanlı birleşimler ise bırakılıyor, hatta kutlanıyor: CloverPit'in 1.1 yamasındaki en çok istenen özellik, büyük kombolarda makinenin hızlanmasıydı, yani kırılmayı daha fazla güçle değil hisle ödüllendirmek ([Rogueliker: LocalThunk](https://rogueliker.com/balatro-interview/), [PCGamesN: CloverPit 1.1](https://www.pcgamesn.com/cloverpit/update-1-1-patch-notes)) **[doğrulandı]**.

### Meta küçük tutuluyor; büyük olduğu yerde "yavaş başla, önemsiz bitir" şikâyeti geliyor

| Oyun | Meta türü | Meta'nın güç payı (tahmin) | Oyuncu tepkisi | Kanıt |
|---|---|---|---|---|
| Balatro | Kural değiştiren desteler; güç yok | ~0 | — | [özet] analist |
| Islanders / Dorfromantik | Yok / yeni karo türleri | ~0 | Yüksek skor tamamen run içi | [doğrulandı] |
| Brotato / Risk of Rain 2 / Monster Train | Yatay kilitler, zorluk merdiveni | 0 dikey | Yan değişim olarak anılıyor | [topluluk] + [doğrulandı] |
| DRG: Survivor | %2'lik adımlarla en çok +%24 hasar | Son bonusun ~%7'si (+%24'e karşı kartlardan +%300) | Meta yavaş ve az getirili (0,19) | [doğrulandı] + [hesap] + [izlenim] |
| Hades | Mirror: koşullu (sırttan +%50, lanetli düşmana +%40) ya da savunma | Koşullar tutunca hasar çarpanının ~%0–22'si | — | [doğrulandı] + [hesap] |
| Dead Cells | Şişe şarjı (4 × %60 can) | Hasarda ~0, hayatta kalmada büyük | — | [doğrulandı] |
| Against the Storm | Sabır saatini −%40 (ateş bekçisiyle −%65) yavaşlatan yükseltmeler | Çıktıya değil **saate**: 1,67–2,86 kat zaman | Meta bazı Prestige kademelerini boşa çıkarıyor | [özet] + [hesap] + [topluluk] |
| Halls of Torment | Run başına bir eşya yukarı gönderiliyor | Küçük, hız sınırlı | — | [hayran] |
| BALL x PIT | 70+ bina, stat binaları | Gücün çoğu | Zorluk beceriye değil metaya bağlı (0,11), yavaş başlangıç (0,12) | [doğrulandı] + [izlenim] |
| Nodebuster | Bütün güç ağaçta | Neredeyse hepsi | Yavaş başlayıp çabuk aşırı güçleniyor (0,58) | [hayran] + [izlenim] |
| **ERIGONE** | Ağaç **run içi** (her run sıfırlanıyor); meta yalnız görevle açılan başlangıç seçimleri | Yan değişim: ×0,75–×1,4, her biri bir bedelle | — | [proje] |

Kaynaklar: [DRG:S Wiki: Meta Upgrades](https://deeprockgalactic.wiki.gg/wiki/Survivor:Meta_Upgrades), [Vaporlens: DRG Survivor](https://vaporlens.app/app/2321470/deep_rock_galactic_survivor.md), [Fextralife: Mirror of Night](https://hades.wiki.fextralife.com/Mirror+of+the+Night), [Dead Cells Wiki: Health Flask](https://deadcells.wiki.gg/wiki/Health_Flask), [ATS resmi wiki: Queen's Impatience](https://wiki.hoodedhorse.com/Against_the_Storm/Queen%27s_Impatience), [The Nerd Stash: Halls of Torment eşyaları](https://thenerdstash.com/how-to-get-items-in-halls-of-torment), [Game File: Kenny Sun](https://www.gamefile.news/p/ball-x-pit-x-interview), [Vaporlens: BALL x PIT](https://vaporlens.app/app/2062430/ball_x_pit.md), [Vaporlens: Nodebuster](https://vaporlens.app/app/3107330/nodebuster.md), [Steam: Brotato yatay ilerleme](https://steamcommunity.com/app/1942280/discussions/0/3493130356494276052), [RoR2 Wiki: Eclipse](https://riskofrain2.wiki.gg/wiki/Eclipse).

Hiçbir oyun meta ile run içi arasındaki gerçek payı yayımlamıyor. Tablodaki paylar wiki büyüklüklerinden yaptığımız kaba hesaplar. Yine de yön tutarlı: en iyi puanlı yerleşim oyunları metayı sıfıra yakın tutuyor, meta baskın tasarımlar ise "yavaş başla, önemsiz bitir" şikâyetini topluyor **[çıkarım]**. Against the Storm ilginç bir ara yol gösteriyor: metanın bir kısmı çıktıyı değil **talep saatini** hedefliyor. Böylece kazanma yine run içi motordan geliyor, meta yalnız zaman veriyor **[çıkarım]**. ERIGONE bu açıdan zaten sağlıklı. Ağaç bir meta katmanı değil, başlangıç seçimleri de bedelli yan değişimler **[proje]**.

### Zorluk merdivenleri: kademelerin çoğu hedefi değil araçları vuruyor

| Merdiven | Kademe | Hedef / düşman sayısı | Araç, seçim ve ekonomi vergisi | Tehlike / saat | Bir katmanı kapatan kademe | Kanıt |
|---|---|---|---|---|---|---|
| Balatro Stake | 7 | 2 (%29) | 5 (%71) | 0 | Bozulan ve kiralık jokerler | [doğrulandı] |
| Against the Storm Prestige | 20 | 4 (%20) | 9 (%45) | 7 (%35) | P12/P13: plan ve köşe taşı seçimi 4 → 2 | [özet] + [hesap] |
| Thronefall mutatör | 15 | 8 (%53) | 5 (%33) | 2 (%13) | Kulesiz, birimsiz, duvarsız | [hayran] + [hesap] |
| Hades Heat | 15 koşul | 8 (%53) | 5 (%33) | 2 (%13) | Routine Inspection Mirror'ı kapatıyor; Approval Process −1 seçim | [doğrulandı] + [hesap] |
| Risk of Rain 2 Eclipse | 8 | 2 (%25) | 3 (%38) | 3 (%38) | İyileşme −%50 | [doğrulandı] + [hesap] |
| Slay the Spire Ascension | 20 | ~8 (%40) | ~9 (%45) | ~3 | — | önceki notlar |
| Dead Cells Boss Cell | 5 | Düşman davranışı | Şişe ve çeşmeyi (meta iyileşmesini) kaldırıyor; **eşya seviyesi artıyor** | — | Meta iyileşme katmanı | [doğrulandı] |
| CloverPit | Hard Mode | Borç ×2 (yalnız hedef) | — | Run içi borç enflasyonu (+%5 / 666) | — | [özet] + [hayran] |

Kaynaklar: [Balatro Wiki: Stakes](https://balatrowiki.org/w/Stakes), [ATS Fandom: Difficulty](https://against-the-storm.fandom.com/wiki/Difficulty), [thronefall.app: mutatörler](https://thronefall.app/mutators/), [RPG Site: Hades Heat](https://www.rpgsite.net/feature/10287-hades-pact-of-punishment-heat-modifiers-and-how-to-maximize-your-rewards), [RoR2 Wiki: Eclipse](https://riskofrain2.wiki.gg/wiki/Eclipse), [Dead Cells Wiki: Boss Stem Cells](https://deadcells.wiki.gg/wiki/Boss_Stem_Cells), [CloverPit Wiki: Deadline](https://cloverpit.wiki.gg/wiki/Deadline), [GameBusiness.jp: CloverPit Hard Mode](https://www.gamebusiness.jp/article/2025/11/14/25501.html). Sınıflandırmalar bizim **[hesap]**.

Belgelenmiş merdivenlerde hedefi ya da düşman sayısını büyüten kademeler **%20–53**, araçları, seçimleri ve ekonomiyi vergilendirenler **%33–71**. Sayıyı büyüten kademeler de genellikle **geç aşamayı** vuruyor: Balatro'da Purple, ante 2'de White'ın 1,25 katı, ante 8'de 4 katı **[hesap]**. Tek düğmeli merdivenler (CloverPit'in ×2 borcu, Dungeon Clawler'ın erken Debt kademeleri) güçlü oyunculardan "fazla kolay, fazla yavaş" geri bildirimi alıyor **[topluluk]** ([Steam: Dungeon Clawler](https://steamcommunity.com/app/2356780/discussions/0/591764020514535067)). Çarpımsal yapılarda ×2 bir hedef, tek bir ek katmandan küçük. Bir atma hakkını almak, jokerleri bozmak ya da seçimleri 4'ten 2'ye indirmek ise katman kurma **hızını** vuruyor ve bu etki bileşik büyüyor **[çıkarım]**. Hades ve Dead Cells bir adım daha atıyor ve metanın verdiği katmanı doğrudan kapatıyor.

### Tek kümeye ve tek eksene karşı on iki fren

| Fren | Oyun ve sayı | Hangi ekseni hedefliyor | Oyuncu tepkisi | ERIGONE'deki karşılık |
|---|---|---|---|---|
| Aynı tür cezası, farklı tür ödülü | Islanders: City Centre her diğer City Centre için −40, Seaweed Farm −24, Fountain −15; Lumberjack ↔ Sawmill +5 / +7 | Tek tip blok kötü puanlıyor, karışık bölge iyi | Yerleşime dayalı puan en çok övülen tema (0,35) | Aile içi doygunluk + karışık tarif kovası (öneri 2) |
| Talep en büyük kümeyi izliyor | Dorfromantik: yeni görev ≈ taban + en büyük açık grup; grubu kapatınca sıfırlanıyor | Dev küme kendi hedefini büyütüyor | Rastgelelik en büyük şikâyet (0,36) | Sınama hedefinin küçük bir payı en büyük saksı çarpanını izlesin (öneri 7) |
| Fazlası başarısız | Dorfromantik: sayı sınırlı görev, fazla yapınca düşüyor | Aşırı yatırım | — | Sınama kuralı olarak (öneri 7) |
| Küme tehdit doğuruyor | Loop Hero: fazla köy haydut, 10 kaya/dağ Goblin Kampı; çevrilen Treasury canavar | Sinerjinin kendisi bedel | — | Büyük tek aile kümesi kapris çeksin (öneri 8) |
| Genişleme düşmanlık getiriyor | Against the Storm: oduncular, açılan açıklıklar ve nüfus düşmanlığı artırıyor | Büyüme hızı | — | — |
| Hedefe bağlı maliyet | CloverPit: dükkân yenileme borcun ~%2,4–6,3'ü; Balatro: her yenileme +1 $ | Geç oyunda bedava yenileme | Ballionaire'de geç yenileme "neredeyse sınırsız", havuz şişkin | Vazgeçiş ve yenileme bedeli kotaya bağlansın |
| Eksene özel sayaç | CloverPit 666: çekiş başına %1,5, round kazancını ya da bütün parayı siliyor; Balatro boss'ları rengi ya da yüz kartlarını kısıyor | Tek motor evrenselleşmesin | Önceden görünen sayaç kabul görüyor; Ballionaire'de 2–3 kuralın üst üste binmesi "anında yeniden başla" diye anılıyor | Önceden görünen Sınama kuralı (öneri 7) |
| Yuva / yığın tavanı | Balatro joker yuvası; CloverPit 33 tılsım; Thronefall 5 perk; DRG:S 100–500 yığın; ATS en çok 3 Stormforged | Katman sayısı | — | Saksı başına tek yükseltici; bir hücre tek kova |
| Seçim sayısını azaltma | ATS P12/P13 4 → 2; Hades Approval Process | Kırılmayı kurma hızı | — | Merdiven: kart seçimi 3 → 2 (öneri 10) |
| Katmanı kapatma | Hades Routine Inspection Mirror yeteneklerini kapatıyor; Dead Cells Boss Cell şişeleri kaldırıyor | Metanın verdiği katman | — | Merdiven kademesi bir kovayı ya da Hasat Rekoru'nu kapatsın |
| Bağlı ölçekleme | Keep on Mining!: her kart kaya canını da artırıyor | Kart katmanı | Yalnız tek katman bağlı, oyun "meydan okuması yok" diye anılıyor | Tek katmanı bağlamak yetmiyor |
| Tek baskın parçayı yamalamak | Balatro: çevresini yutan joker; CloverPit: Cigarettes, CloverPot | Erken ve tek başına kıran parça | — | Kol çıkarma ölçümüyle bulunsun (ölçüm planı) |

Kaynaklar: [SteamAH: Islanders](https://steamah.com/islanders-complete-guide/), [Vaporlens: Islanders](https://vaporlens.app/app/1046030/islanders.md), [Steam: Dorfromantik görev boyu](https://steamcommunity.com/app/1455840/discussions/0/4840897142196780305/), [itemlevel: Dorfromantik](https://itemlevel.net/dorfromantik-all-about-quests-guide/), [Vaporlens: Dorfromantik](https://vaporlens.app/app/1455840/dorfromantik.md), [Game Developer: Loop Hero postmortem](https://www.gamedeveloper.com/design/postmortem-loop-hero), [SteamAH: Loop Hero](https://steamah.com/loop-hero-wiki-guide-manual-mechanics-and-sheets/), [walk-through.games: ATS](https://walk-through.games/against-the-storm-guide-how-reputation-impatience-and-hostility-work/), [CloverPit Wiki: Deadline](https://cloverpit.wiki.gg/wiki/Deadline), [CloverPit Wiki: Slot Machine](https://cloverpit.wiki.gg/wiki/Slot_Machine), [Balatro Wiki: Shop](https://balatrowiki.org/w/Shop), [Steam: Ballionaire](https://steamcommunity.com/app/2667120/discussions/0/604143843941601313), [PCGamesN: CloverPit 1.1](https://www.pcgamesn.com/cloverpit/update-1-1-patch-notes), [DRG:S Wiki: Artifacts](https://deeprockgalactic.wiki.gg/wiki/Survivor:Artifacts), [ATS resmi wiki: Stormforged](https://wiki.hoodedhorse.com/Against_the_Storm/Stormforged_Cornerstones), [RPG Site: Hades Heat](https://www.rpgsite.net/feature/10287-hades-pact-of-punishment-heat-modifiers-and-how-to-maximize-your-rewards), [Steam: Keep on Mining!](https://store.steampowered.com/app/3769130/Keep_on_Mining/), [Vaporlens: Keep on Mining!](https://vaporlens.app/app/3769130/keep_on_mining.md), [Rogueliker: LocalThunk](https://rogueliker.com/balatro-interview/).

Frenlerin en iyi karşılananı, **bir motoru vurup diğerlerini açık bırakan ve önceden görünen** kurallar. Balatro boss blind'ı oynamadan önce gösteriyor, Ballionaire'in yasak listesi oyuncuya söz veriyor. Ballionaire'in rastgele ve üst üste binen karşı kuralları ise eşya havuzunun büyük kısmını işe yaramaz bıraktığı için şikâyet topluyor **[topluluk]**. Against the Storm'un tasarımcısı oyuncuların itibarı her kaynağın en kolay kısmından toplama eğiliminde olduğunu ve ikincil kaynakların değerini bilerek düşürdüklerini anlatıyor ([Game Developer](https://www.gamedeveloper.com/business/how-against-the-storm-managed-to-mix-city-building-and-roguelite-play)) **[doğrulandı]**. Yani tek eksen baskınlığına karşı ilk savunma, kaynaklar arasındaki **değer dengesi**. Islanders'ın üretici–tüketici çiftleri (oduncu ↔ kereste atölyesi) yerleşim bulmacasını "bloğum ne kadar büyük" sorusundan "hangi çift nereye" sorusuna çeviriyor. Bu, saksı (tüketici) ve karo (üretici) ikilisine doğrudan uyan bir ilke **[çıkarım]**.

## ERIGONE'nin kolları tek çizgide: sekiz kanal, üç puan çarpanı, bir para birimi

### Kol envanteri

Aşağıdaki tablo Run50_GecOyunV1'in bütün güç kollarını aynı sütunlarla listeliyor. Kaynak kod ve veri yolları `research_notes/Kotalı roguelike kırılma eşiği/erigone_power_levers.md` içinde satır satır var. Bütün satırlar **[proje]**, "en çok" değerleri **[hesap]**.

| Kol ailesi | Etkilediği eksen | Büyüklük (en çok) | Zamanlama (tasarım / bot) | Yığılma | Tavan / taban | Meta mı? | Puan formülündeki yeri |
|---|---|---|---|---|---|---|---|
| Ağaç: Hızlı Eller + Akıcı Kesim | Saldırı aralığı | ×0,720 × ×0,750 = ×0,54 (tempo ×1,85, +0,89 ikilenme) | R1–32 / bitiş R29 | Düğüm başına çarpım | Oyun tabanı 0,1 sn hiç ulaşılmıyor; pratikte 0,82 sn (R35) | Run içi | Tempo |
| Ağaç: Geniş Süpürüş + Tarama | Yarıçap | +%85 (0,9 → 1,67) | R8–36 / R35 | Toplama | Tavan yok; pratikte 2,90 | Run içi | Hedef/saldırı (4/6/9/12/16 hücre basamakları) |
| Ağaç: hasar aileleri + kritik | Hasar, kritik | (10 + 56) × 2,4 = 158; kritik 0,45, ×3 | R1–48 / R42 | Düz + yüzde toplama | **Bitki canı**: Common R18'den beri tek vuruş | Run içi | Öldürme kesinliği |
| Ağaç: Düzenli + Verimli Üretim | Doğma aralığı | ×0,64 (8 → 5,12 sn) | R3–40 | Çarpım | 0,5 sn; altı nadirliğe dönüşüyor (70 · ln) | Run içi | Üretim tavanı |
| **Ağaç: 1×3 / 2×2 / 2×3 saksı kilidi** | **Doğma tablosu (nadirlik)** | **Beklenen taban 1×2'de 1,72 → 2×3'te 9,75 (×5,7, +2,5 ikilenme)** | R4–22 / bot R8, R12, R15 | Saksı değişimi | RSC 95'te tabloya göre ×1,5–1,6 | Run içi | Nadirlik tabanı |
| Ağaç: Nadir Filizler | RSC | +12 | R20–42 / R18–38 | Toplama | 95 | Run içi | Nadirlik tabanı |
| Ağaç: Hasat Rekoru | Saksı puan çarpanı | +1,0 (tek başına ×2) | R15–40 / R16,5–36,5 | Energy ile **aynı kovada toplanıyor** | Yok | Run içi | Saksı puan kovası |
| Ağaç: Grid Genişleme | Hücre | 9 → 121 | R2–45 / II bitiş R41 | Set | 121 | Run içi | Yoğunluk |
| Karo: Energy | Saksı puan çarpanı | Hücre başına +0,20…+1,50; L3 ×1,75 | Seviye başına 3 seçim, **rastgele hücre** | Toplama, **tavansız** | Saksı ayak izi (≤ 6 hücre) | Run içi | Saksı puan kovası |
| Karo: Crystal | RSC | Hücre başına +10…+70; L3 ×1,75 | Aynı | Toplama | 95 (tek efsanevi L3 karo tavana vuruyor) | Run içi | Nadirlik tabanı |
| Karo: Fertile | Doğma aralığı | Hücre başına −%10…−%55 | Aynı | Çarpım | 0,5 sn → nadirlik taşması | Run içi | Üretim, nadirlik |
| Karo: Damage | Saksı hasar çarpanı | +%5…+%30 | Aynı | Toplama | — | Run içi | Öldürme kesinliği |
| Karo: davranış (Explosive, Electric, Tornado, Boomerang) | Davranış şansı | +0,10…+1,0 | Explosive/Electric baştan açık | Toplama | ≤ 1; hareketlilerde 12 aktif | Run içi | Ek hasat |
| Karo: Water, Duplicate | XP, kaynak | — | — | — | — | Run içi | **Puana yok** |
| Rezonans | Stat başına çarpan | Şöhret ×1,5/×2/×3; Değerli Hasat ×3 (Rare+); Odak ×3 hasar; Kristal Bahçe +10/20/35 | Saksı altında 2/3/4 hücre | **Stat başına en güçlüsü** | ×3 | Run içi | Puanda tek çarpan |
| Sınama: hasar (Keskin Bıçak ×1,953, Canavar Kesimi ×1,6, Altın Hedef ×2,25 Rare+, Ağır Darbe, Kritik Göz) | Doğrudan hasar | Birlikte ×4'ün üstü | 15 Sınama; Erken / Orta / Güçlü havuz | Yığınlar çarpılıyor | Bitki canı | Run içi | Öldürme kesinliği (**puan değil**) |
| Sınama: tempo / yarıçap (Hızlı Bilek ×0,614, Fırtına Bileği ×0,7, Geniş Savuruş ×1,742) | Aralık, yarıçap | +0,70 / +0,51 / basamak | Erken / Güçlü | Çarpım | — | Run içi | Tempo, hedef/saldırı |
| Sınama: davranış ve ödül hasarı (Kıvılcım ×2,46 şans, Yıkım Gücü ×2,197, Artçı, Çifte Akım, Zincir, Hilal…) | Ek hasat | Davranış hasarı tavanı ×6,59 | Orta / Güçlü | Çarpım | Şans ≤ 1 | Run içi | Ek hasat |
| Sınama: Nadir Tohum | RSC | +10 × 3 | Erken | Toplama | 95 | Run içi | Nadirlik tabanı |
| Sınama: seçim takası | Seviye başına seçim | ±1 (1–5) | Güçlü | Dışlayıcı | 1–5 | Run içi | Dolaylı |
| — | **Sınama havuzunda puan çarpanı ödülü yok** | | | | | | |
| Başlangıç seçimi (çiftçi + tırpan) | Yan değişimler | Dar Kesim yarıçap ×0,75 / hasar ×1,4; Seri Orak aralık ×0,8 / hasar ×0,8; Tüccar kaynak ×1,25 / puan ×0,9; Seçici Yetiştirici RSC +15 / doğma ×1,15 … | Run başı | Statik çarpan | — | **Görevle açılıyor**, etkisi run içi | Çeşitli |
| Davranışlar (sonuç) | Ek hasat | Doğrudan olmayan öldürme payı %12,5 (R10) → %55,8 (R25) → %64,1 (R50) | — | — | — | Run içi | Hasat/sn (hasat başına puan değil) |
| Taban güç kartları | Hasar, tempo, doğma, kaynak, XP | Kart başına %0,02–0,1; toplam ~+%8,9 | Tarla dolduktan sonra | Hasar/XP/kaynak tek grupta toplanıyor | — | Run içi | Önemsiz |
| Tarla olayları (kapris) | Üretim | Bölgenin %40 / %60'ı kapalı, doğma ×1,6 | R26+ | — | — | Run içi | Talep tarafı |

Tablo iki ders taşıyor. Birincisi, **neredeyse her kol run içi**. Tek meta katman görevle açılan başlangıç seçimleri ve onlar da bedelli yan değişimler. Bu, başarılı örneklerin "meta küçük" kalıbıyla zaten uyumlu **[çıkarım]**. İkincisi, R35'ten sonraki düzlük kod tavanlarından değil **sonlu arzdan** geliyor. 221 kademelik ağaç, yığın sınırlı ödüller ve 121 hücrelik grid tükeniyor. Saldırı aralığı R35'te 0,82 sn, yarıçap R38'de 2,90 oluyor, hasar zaten R18'den beri Common'a karşı fazla **[proje]**.

### Puan formülünde neyin neyi çarptığı ve tavanlar

Puan/sn'nin uygulanmış biçimi şu (`Assets/Scripts/Managers/HarvestScoreManager.cs`, `PlanterBrain.cs`, `PlayerController.cs`, `PlantSpawner.cs`) **[proje]**:

```
puan/sn ≈ (saldırı/sn × canlı hedef/saldırı × P(öldürme) + davranış ve ödül öldürmeleri)
          × E[nadirlik tabanı | saksı tablosu, RSC]
          × (1 + Hasat Rekoru + Σ Energy)          ← toplanan tek kova
          × max(1, Şöhret, Değerli Hasat)          ← en çok ×3
          × başlangıç puan katsayısı (Tüccar 0,9; diğerleri 1)
oyuncu skor çarpanı P = 1,0 (sabit)
```

Gerçekten çarpılan puan ortakları yalnız üç: **nadirlik** (saksı tablosu × RSC), **toplanan saksı kovası** ve **tek bir rezonans çarpanı**. Hız tarafında tempo, hedef/saldırı, öldürme kesinliği ve davranış ek hasadı çarpılıyor ama üretim tavanıyla sınırlı: hücre başına en çok bir bitki, hasattan sonra en az 0,5 sn doğma **[proje]**.

| Tavan / taban | Değer | Kodda mı? | Pratikte kim, ne zaman |
|---|---|---|---|
| Oyuncu skor çarpanı | Sabit 1,0 | Profil verisi | Hiçbir aktif kol eklemiyor |
| Saldırı aralığı | ≥ 0,1 sn | Evet | Sonlu kaynaklarla 0,82 sn (R35); 3 Hızlı Bilek + Seri Orak ile 0,56 sn |
| Yarıçap | Yok | — | 2,90 (R38); Geniş Orak ile 3,48 |
| Hasar | Yok | — | **Bitki canı** etkili tavan; Common R18'den beri tek vuruş |
| Doğma aralığı | ≥ 0,5 sn | Evet | Altı RSC'ye dönüşüyor (70 · ln(0,5/ham)), yani bir **stat dönüşümü** |
| RSC | ≤ 95 | Evet | Tek efsanevi L3 Kristal karo tek başına tavana vuruyor |
| Davranış şansı | ≤ 1 | Evet | Tek efsanevi L3 Explosive karo tavana vuruyor |
| Rezonans | ×3, stat başına en güçlüsü | Evet | 4 aynı hücre ister; 1×1 saksı hiç rezonans kuramıyor |
| **Energy kovası** | **Tavan yok** | — | 2×3 saksı + 6 efsanevi L3 Energy: 1 + 1 + 6 × 2,625 = 17,75; Şöhret ×3 ile **×53** **[hesap]**; rastgele hücre yüzünden nadir |
| Karo seviyesi | ≤ 3 (×1,75) | Evet | 121 karo × L3 sonrası seçimler taban kartına dönüyor |
| Grid | 121 hücre | Veri | Saksı R15–R40 arası 20, R41'den sonra ~28,5 |

ERIGONE'nin tek tavansız ve kurulabilir puan kolu **Energy yoğunluğu**. 2×3 bir saksının altına toplanan Energy karoları Şöhret ile birlikte tek saksıda ×53'e çıkabiliyor. Bu bugün kâğıt üstünde bir kırılma yolu. Karolar rastgele hücreye düştüğü ve bot Energy kovalamadığı için ölçümde görünmüyor **[çıkarım]**. Hem bir fırsat (onaylı geç kırılmanın doğal adresi) hem bir risk (erken gelirse tek başına kıran parça).

### Ortak para birimi: kotanın üstündeki ikilenme

Schreiber'in maliyet eğrisi yöntemi her etkiyi tek bir para birimine çevirip maliyetle faydanın eşit olmasını istiyor ([Game Balance Concepts, Level 3](https://gamebalanceconcepts.wordpress.com/2010/07/21/level-3-transitive-mechanics-and-cost-curves/)) **[doğrulandı]**. Tek hedefi kotaya karşı puan/sn olan bir oyunda doğal birim, kotaya göre puan/sn'nin logaritması **[çıkarım]**:

**M(r) = log2( ölçülen puan/sn(r) ÷ kotanın gerektirdiği puan/sn(r) )**

M = 0 kotada tam başa baş demek, +1 kotanın 2 katı, −0,5 kotanın %71'i. Logaritmada her çarpan toplanabilir bir bütçe kalemine dönüşüyor. Kol değerleri doğrudan toplanıp karşılaştırılabiliyor ve "bu kol fazın talebinin yüzde kaçını ödedi" sorusu tek bir bölmeyle cevaplanıyor **[öneri]**.

| Çarpan | ×1,1 | ×1,25 | ×1,5 | ×2 | ×3 | ×5,7 | ×8 | ×53 |
|---|---|---|---|---|---|---|---|---|
| İkilenme (ΔM) | +0,14 | +0,32 | +0,58 | +1,00 | +1,58 | +2,51 | +3,00 | +5,73 |

Bu birimin iki iyi yan etkisi var **[çıkarım]**. Düz bonuslar kendiliğinden değer kaybediyor: B tabanına +X, log2(1 + X/B) ikilenme ediyor ve taban büyüdükçe küçülüyor. Bu, botta düz büyümenin ortada kırıp sonra sönmesini açıklıyor. Ayrıca "seç birini" teklifinin değeri, havuzun ortalama ΔM'i değil **teklif edilen en iyi seçeneğin ΔM'i**. Schreiber'in seçim kuralı da bu: oyuncu hep en pahalısını alır ([Level 3](https://gamebalanceconcepts.wordpress.com/2010/07/21/level-3-transitive-mechanics-and-cost-curves/)) **[doğrulandı]**.

### Bugünkü çizgi, round round

| Round | Dönem | Gereken puan/sn | Ölçülen puan/sn (bot medyanı) | Tempo oranı | **M** | Önerilen P50 bandı | Bandın üstündeki fazla |
|---|---|---|---|---|---|---|---|
| R1 | P1 | 0,30 | 0,46 | 1,55 | +0,63 | +0,4…+0,7 | — |
| R5 | P2 | 0,52 | 1,18 | 2,28 | +1,19 | +0,4…+0,7 | +0,49 |
| R10 | P3 | 0,86 | 1,93 | 2,23 | +1,16 | +0,4…+0,7 | +0,46 |
| R13 | P4 | 2,56 | 4,88 | 1,90 | +0,93 | +0,3…+0,6 | +0,33 |
| R15 | P5 | 6,15 | 15,9 | 2,58 | +1,37 | +0,3…+0,6 | +0,77 |
| R20 | P6 | 15,0 | 64,2 | 4,28 | +2,10 | +0,3…+0,6 | +1,50 |
| R25 | P8 | 36,4 | 204,4 | 5,61 | +2,49 | +0,3…+0,6 | +1,89 |
| R28 | P9 | 50,0 | 306,5 | 6,13 | **+2,62** | 0…+0,3 | **+2,32** |
| R30 | P9 | 50,0 | 292,5 | 5,85 | +2,55 | 0…+0,3 | +2,25 |
| R35 | P11 | 112,8 | 422,1 | 3,74 | +1,90 | 0…+0,3 | +1,60 |
| R40 | P12 | 146,2 | 415,7 | 2,84 | +1,51 | 0…+0,3 | +1,21 |
| R45 | P14 | 246,2 | 659,6 | 2,68 | +1,42 | −0,3…+0,3 | +1,12 |
| R50 | P15 | 261,5 | 543,3 | 2,08 | +1,06 | −0,3…+0,3 | +0,76 |

Kaynak: önceki rapordaki dönem tablosu **[proje]**; M **[hesap]**; bant **[öneri]**. Tempo oranı tek bir round'un puan/sn'sinin dönem ortalaması gereken puan/sn'ye oranı. Bot medyanı dört yapı politikasının karışımı, tanımlı bir politikanın P50'si değil. Hiçbir politika rezonans aramadığı için bu eğri "rezonansı yok sayan" oyuncuya daha yakın.

Logaritmik çizgi kırılmanın şeklini açık gösteriyor. M, R13'teki dar boğazdan (+0,93) **R28'e kadar ~1,7 ikilenme** tırmanıyor, R28'de tepe yapıyor ve run'ın son 22 round'unda 1,56 ikilenme geri veriyor. Önerilen P50 bandına göre bot, R15'ten R45'e kadar **her round'da bandın 0,8–2,3 ikilenme üstünde**. Bu, "par kırık" demek: kırılma yalnız güçlü yapılara değil herkese geliyor **[çıkarım]**.

### Faz bütçesi: her fazın talebi ve kim ödemeli

İlk tablo fazın talebini, bugünkü bot gücünü ve önerilen yüzdelik hedeflerini aynı birimde veriyor. İkinci tablo P50 güç büyümesinin hangi kol ailesinden gelmesi gerektiğini öneriyor. Hepsi **[öneri]** ve bot kalibrasyonu için başlangıç değeri.

| Faz | Talep büyümesi (ikilenme) | Bugün: bot güç büyümesi / faz sonu M | P10 M (faz sonu) | **P50 M** | **P90 M** | P50 için gereken güç büyümesi | Fark (bugüne göre) | Kırılma durumu |
|---|---|---|---|---|---|---|---|---|
| R1–10 | +1,52 | +2,07 / +1,16 | ≥ 0 | +0,4…+0,7 | ≤ +1,5 | ~+1,6 | −0,5 | Kırılma yok; ilk rezonans öğretici an |
| R11–25 | +5,40 | +6,73 / +2,49 | Kota kontrollerinde 0'ın altına inebilir | +0,3…+0,6 | ≤ +2,0 | ~+5,3 | **−1,4** | Üst ondalık ilk tadı alır |
| R26–40 | +2,01 | +1,02 / +1,51 | < 0 (bu run'lar kaybeder) | 0…+0,3 | **≥ +3 (R35–R40)** | ~+1,7 | **+0,7** | Onaylı kırılma penceresi |
| R41–50 | +0,84 | +0,39 / +1,06 | — | −0,3…+0,3 | Sınırsız (+4…+6) | ~+0,7 | +0,3 | Zafer turu; final bir kural Sınaması |
| Toplam | +9,77 | +10,21 | | | | ~+9,3 | | |

Kaynak: bot ölçümü **[proje]**; talep ve güç ikilenmeleri **[hesap]**; hedefler **[öneri]**. P10/P50/P90 bantları Schreiber'in testere dişi modelinden türedi: talep her yeni bölgede sıçrar, oyuncu gücü sonra yetişir, son oyunda herkes hızlanan bir eğridedir ([Game Balance Concepts, Level 7](https://gamebalanceconcepts.wordpress.com/2010/08/18/level-7-advancement-progression-and-pacing/)) **[doğrulandı]**.

| Kol ailesi | Bugün R10→R25 (ayrıştırma) | R1–10 | R11–25 | R26–40 | R41–50 | P90 farkını kim açar? |
|---|---|---|---|---|---|---|
| Hareket + yoğunluk (tempo, yarıçap, saksı sayısı; ağaç, Sınama, tırpan) | %28 | %55 | %35 | %15 | %25 (grid) | Hayır; his için korunur |
| Saksı tipi nadirliği | **~%30** | %0 | **%8** | %5 | %0 | Hayır |
| Öldürme kesinliği (hasar ↔ can) | %10 | %15 | %10 | %10 | %5 | Hayır |
| Davranışlar ve ödül hasarı | %15 | %5 | %15 | %15 | %10 | Biraz |
| Nadirlik şansı (Kristal, Nadir Filizler, Nadir Tohum) | %2 | %5 | %10 | %10 | %5 | Orta |
| Saksı puan kovası (Hasat Rekoru + Energy) | %11 (rezonansla birlikte, artık) | %10 | %12 | %20 | %20 | **Ana** |
| Rezonans | (artığın içinde) | %10 | %10 | %25 | %35 | **Ana** |
| Başlangıç seçimi (meta) | ~0 | Yan değişim, net ≤ ±0,5 ikilenme | ← | ← | ← | Hayır |
| Taban güç kartları | ~0 | ~0 | ~0 | ~0 | ~0 | Hayır |
| Açıklanmayan | %4 | | | | | |
| **P50 güç büyümesi (ikilenme)** | **+6,73** | **~+1,6** | **~+5,3** | **~+1,7** | **~+0,7** | |

R11–R25 satırları bütçenin ne yaptığını gösteriyor **[hesap]**. Hareket ve yoğunluk %35 × 5,3 ≈ 1,86 ikilenme ediyor, bugünkü 1,90 ile aynı. Yani **hareket statlarına dokunulmuyor**. Saksı tipi nadirliği ~2,0'dan ~0,4 ikilenmeye iniyor (−1,6). Bunun ~0,4'ü Kristal/RSC'ye, ~0,4'ü saksı kovası ve rezonansa taşınıyor, ~0,8'i tamamen geri alınıyor. Öldürme kesinliği ve davranışta ~0,35'lik küçük kırpmalar ekleniyor. Net sonuç **~1,4 ikilenme seçimsiz büyümenin geri alınması** ve P50'nin R25'te +2,49'dan ~+0,45'e inmesi. R26–R40'ta ise tersine **+0,7 ikilenme yeni büyüme** gerekiyor, çünkü bugün güç bu fazda talebin yarısı kadar büyüyor. Bu büyümenin çoğu saksı kovası ve rezonanstan gelmeli. P90'ın P50'den ~2,7–3 ikilenme (×7–8) uzaklaşması da yine seçime bağlı bu iki kovadan doğmalı. Önceki rapordaki "çarpılan kovalar tarla çıktısını ×6,1 yapar" örneği (+2,6 ikilenme) bu farkın büyüklüğünde **[hesap]**.

## Kırılma R30–R40'ta ve en az iki seçimli kovayla gelmeli

**Eşik önerisi [öneri].** ERIGONE'de kırılma, **P90 run'larının en az bir tam dönem boyunca M ≥ +3 (kotanın ≥ 8 katı) tuttuğu an** olarak tanımlansın. Pencere **R30'da (P9 sonu, run'ın %60'ı) açılsın, R40'ta (P12 sonu, %80) tam açık olsun**. Bu sürede P50 hiçbir dönemde M = +1'i (kotanın 2 katını) geçmesin. **Hangi birleşimle:** kırılma en az **iki seçime bağlı çarpan kovasının aynı saksılarda üst üste binmesini** (ör. aile rezonansı × tarif ya da yükseltici kovası) ve bir **sayı eksenini** (2×3 saksıların altında toplanan Energy/Kristal karoları ya da rezonanslı ayrık küme sayısı) gerektirsin. Tek bir kolu çıkarmak P90'ın kırılmasından en çok ~1,5 ikilenme götürsün. **Ne büyüklükte:** dönem sonu aşımı P90'da R35–R40'ta ×8–×16 (M +3…+4), R50'de ×10–×30. Bu Balatro'nun tipik kazananının son hedefi ~10 kat aşmasıyla aynı mertebe. P50 dönem sonunda ×1,0–×1,4'te kalsın, P10 R26–R45 arasında bir kotada kaybetsin.

| Ölçüt | LBAL | Balatro | Dungeon Clawler | Nodebuster | ERIGONE bugün | ERIGONE öneri |
|---|---|---|---|---|---|---|
| Kırılma yeri | 9. / 12 kira | Son anteden önce | 10. kattan sonra | Dönüşüm düğümünden sonra, oyun kısa sürede bitiyor | R15–R30 | R30–R40 (P90) |
| Run yüzdesi | %75 | ~%75–100 | bilinmiyor | oyunun sonu | **%30–60** | **%60–80** |
| Kırılmanın sahibi | Sembol seçimi | Joker sırası ve katmanları | Yapı | Ağaç düğümü | Seçimsiz düz büyüme | İki seçimli kova + sayı ekseni |
| Final aşımı | Floor 20'de %70–80 kazanma | Kazananların çoğu ~10× | — | — | ×2,3 | P90 ×10–×30, P50 ×1,0–×1,4 |

Kaynak: yukarıdaki kırılma tablosu; ERIGONE satırları **[proje]** ve **[öneri]**.

Bu eşiğin altında iki alarm var. Sayılar bizim önerimiz. Hiçbir roguelike yayımlanmış bir "baskınlık" ya da "erken kırılma" eşiği vermiyor. Yayımlanmış tek sayısal eşikler PvP'den geliyor (Riot ortalama oyuncu için ~%54 kazanma oranını aşırı güçlü sayıyor ve eşikleri beceri kademesine göre ayırıyor) ([Riot: Champion Balance Framework](https://www.leagueoflegends.com/en-us/news/dev/dev-champion-balance-framework/)) **[özet]**. Biz oradan yalnız yöntemi alıyoruz: eşikleri yüzdelik ve kademeye göre ayırmak.

| Alarm | Eşik **[öneri]** | Bugün (bot medyanı) | Durum |
|---|---|---|---|
| **Erken kırılma (üst uç)** | P90 M > +3, R25'ten önce | P90 ölçülmüyor; medyan R25'te +2,49 | Üst run'larda büyük olasılıkla aşılıyor |
| **Par kırık** | P50 M > +1, R10'dan sonraki herhangi bir dönemde | R15 +1,37 · R20 +2,10 · R28 +2,62 · R40 +1,51 · R50 +1,06 | **R15–R50 boyunca aşılıyor** |
| Dönem sonu aşımı (P50) | P3'ten sonra > ×2 | P6 3,59 · P9 6,03 · P12 3,49 · P15 2,32 | Aşılıyor |
| **Tek kol baskın** | Bir kol ailesi bir fazda P50 ΔM'nin > %50'si (uyarı > %40) | Saksı tipi R10–R25'te ~%30 (en büyük ve seçimsiz) | Eşiğin altında ama seçimsiz |
| Kırılma sürücüsü | Kolu çıkarmak P90'ı > 2, P50'yi < 0,5 ikilenme düşürüyor | Ölçülmüyor | R30'dan önce görülürse sorun, sonra kabul |
| Etkileşim aykırısı | Çift etkileşimi I_AB > +1 ikilenme | Ölçülmüyor | Nadirlik ya da fazla kapıla, silme |
| Seçimsiz pay | M(yok sayan) ÷ M(arayan); R25'ten sonra ≤ 0,5 | Ölçülmüyor | — |
| Geç büyüme (P90) | R35→R50 güç büyümesi ≥ talep büyümesi (+1,21) | +0,37 | Aşılıyor (geç büyüme yok) |
| Sayısal taşma | Herhangi bir NumericSafety sınırı ya da int doygunluğu | Bilinmiyor | Par yapılarda asla |

"Tek kol baskın" eşiği Slay the Spire ekibinin mantığına dayanıyor. Ekip kazanan destelerdeki varlığı fazla yüksek kartı aşırı güçlü sayıyor ve sonsuz komboları imkânsız değil **çok nadir** tutmayı hedefliyor ([Game Developer: Slay the Spire verileri](https://www.gamedeveloper.com/design/how-i-slay-the-spire-i-s-devs-use-data-to-balance-their-roguelike-deck-builder)) **[doğrulandı]**. Bir kırık birleşim üç koşulu sağlıyorsa korunmalı: iki ya da daha fazla belirli seçim gerektiriyor, bot run'larının yaklaşık %10'undan azında görünüyor ve R30 penceresinden sonra geliyor. Par yapılarda, R25'ten önce ya da diğer yolları yutarak görünüyorsa değiştirilmeli. Yöntem de sayıyı ezmek değil, nadirlikle ve faz kapısıyla geciktirmek **[öneri]**.

## Sıralı öneriler: önce bedava nadirliği geri al, sonra kovaları aç

Öneriler başka oyunların içeriğinden değil ilkelerinden türedi. Kısıtlar korunuyor: bedava ek başlangıç saksısı yok, erken yayılma saksı isteyen rastgele seviye karo kartlarından doğuyor. Kota artışı tek başına hedef değil. Kombo sistemi, hit-stop, vinyet nabzı ve tekrarlayan yazı yok, his yalnız hareket ve ses. Hareket statları (aralık, yarıçap) korunuyor. Her öneri ölçüm planındaki kaynak başına puan kaydından sonra, Run50_GecOyunV1'in ayrı bir test kopyasında denenmeli. Beklenen etkiler **[öneri]**, sıralama **[çıkarım]**.

| Sıra | Öneri | Dayandığı ilke (kanıt) | ERIGONE'de nasıl | Beklenen etki (ikilenme) | Risk |
|---|---|---|---|---|---|
| 1 | **Saksı tipi nadirlik farkını daralt, değeri yerleşime taşı** | Başarılı oyunlarda kırılma seçimle kurulan katmandan doğuyor (Balatro, CloverPit) **[doğrulandı]**; Schreiber: seçimsiz fayda maliyet eğrisinin dışında kalır | 1×3 / 2×3 tablolarının beklenen tabanını küçük saksıların ×5,7'sinden ~×1,5–2'sine indir; farkı Kristal karolarına ve Değerli Hasat / Kristal Bahçe rezonansına taşı | P50 R25: −1,0…−1,5; arayan oyuncuya +0,4…+0,8 geri döner | Büyük saksıyı alma nedeni azalır; saksı başına hücre ve rezonans kapasitesi ana neden olarak kalmalı |
| 2 | **Rezonans kovaları çarpsın, aile içinde doygunluk, çeşitliliğe ödül** | Islanders aynı tür cezası ve üretici–tüketici çiftleri **[hayran]**; önceki raporun kova önerisi (aile × tarif × yükseltici); Balatro'da katman içi toplama, katmanlar arası çarpım **[doğrulandı]** | Aile kovası bugünkü 2/3/4 basamağı ve "en güçlüsü" kuralı (doygunluk); tarif kovası karışık aileler (Energy + Kristal gibi); yükseltici kovası nadir karo. Kovalar çarpılır, bir hücre tek kovaya sayılır | P90 R30+: +1,5…+2,6 (tarla ×3–×6); P50: +0,3 | Okunurluk; önizleme editör kuralına uymalı; rezonans yalnız oluştuğu anda bir kez hareket ve sesle duyurulsun |
| 3 | **Dönüşüm tavanları ve faz kapıları** | Nodebuster'da kırılma bir stat dönüşüm düğümünden geliyor **[hayran]**; DRG:S dönüşen artifact'lara yığın tavanı koyuyor **[doğrulandı]**; Backpack Battles nadirliği round'a bağlıyor (önceki rapor) | Doğma taşmasının RSC'ye dönüşümüne tavan (ör. +30); efsanevi Energy ve Kristal karoları R20 öncesinde teklif edilmesin; Energy kovası yerinde kalsın ama tek saksıda ×17'lik birikim P9'dan önce mümkün olmasın | Tek başına kıran parçayı R30'a iter; P50 etkisi ~0 | Ucuz önlem; tavanın ani bitiş yaratmaması için yumuşak (toplama ya da hiperbolik) olsun |
| 4 | **Hasat Rekoru'nu koşula bağla** | Against the Storm ikincil itibar kaynaklarının değerini düşürüyor **[doğrulandı]**; Hades ve DRG:S düz bonusları tek kovada topluyor **[doğrulandı]** | +1,0 yalnız rezonansı ya da en az bir Energy/Kristal karosu olan saksılara uygulansın | Yok sayan oyuncuda P50: −0,3…−0,5; arayanda ~0 | Ağaç düğümü pasif hissedebilir; açıklaması net olmalı |
| 5 | **Geç oyuna büyüme kanalı: rezonans seviyesi** | Balatro el seviyeleri ve ölçeklenen jokerler **[doğrulandı]**; "geç oyunda yeni bir şey yok" şikâyeti (Keep on Mining! 0,52, Nodebuster 0,58) **[izlenim]** | P8'den sonra, oyuncunun zaten rezonansı olan bir ailesinin katsayısını yükselten kart (×1,5/2/3 → ×1,75/2,5/4 gibi); tarla dolunca taban kartları yerine teklif edilsin | P50 R26–40: +0,5…+0,7; P90: +1 | Kart havuzunun sulanması |
| 6 | **Kazanılan bir sayı ekseni: ayrık rezonanslı küme sayısı** | CloverPit (spin × desen) ve Balatro (kart × tetikleme) kırılmayı sayı ekseniyle üretiyor **[doğrulandı]**; RoR2'nin üstel eşyası kendini sınırlıyor (önceki rapor) | R26'dan sonra tarladaki her ayrı rezonanslı küme küçük bir tarla çarpanı eklesin; eklemeler kendi kovasında **toplansın**, diğer kovalarla çarpılsın; saksı başına üstel çarpım yok | P90 R30+: +0,5…+1; tek dev küme yerine dağılmayı ödüllendirir | "Tarlayı doldur" okuması; R26 öncesi açılmasın |
| 7 | **Sınama: önceden görünen motor kuralı + en büyük kümeyi izleyen talep** | Balatro boss'u önceden gösteriyor; Dorfromantik görevi en büyük gruba bağlıyor **[topluluk]**; Ballionaire'in üst üste binen rastgele kuralları şikâyet topluyor **[topluluk]** | Sınama kuralı bir dönem önce ÖNİZLEME'de duyurulsun (ör. "en büyük ailenin rezonansı bir basamak düşer"). Sınama hedefinin küçük bir payı oyuncunun en büyük tek saksı çarpanını izlesin (ör. ×3'ün üstündeki her basamak için +%15). Bugün Sınama hedefi round payının 0,75–1,07 katı, yani bu bütçe boş | P90: Sınama'da −0,2…−0,4; P50: ~0 | **Bayrak: hedefli bir talep değişikliği**; genel kota artışı değil. Uyarısız silen kural StS2 Doormaker tepkisi riski taşır (önceki rapor) |
| 8 | **Küme bedeli: büyük tek aile kümesi kapris çeksin** | Loop Hero'da fazla köy haydut, 10 kaya Goblin Kampı doğuruyor **[doğrulandı]**; ATS'de genişleme düşmanlık getiriyor **[hayran]** | R26'dan sonra altında 4+ aynı aile hücresi olan saksının bölgesi, var olan tarla olaylarından birini (Diken Kuşatması ≤ %40) çekme şansını artırsın; olay görünür ve kaçınılabilir olsun | P90: yerel −0,2…−0,5; imlece hareket nedeni verir | Kurduğu yapı cezalandırılıyor hissi; bedel önceden okunmalı |
| 9 | **Bitki canını hasara bağla** | Keep on Mining!: kart kaya canını da artırıyor **[doğrulandı]**; RoR2 seviye büyümesi düşmanla eşit (önceki rapor) | Common'ı kesen vuruş R35'e kadar 1,3–2,0 bandında kalsın | P50 R18–R30: −0,3…−0,5; hasar kartları ölü stat olmaktan çıkar | **Bayrak: talep değişikliği**; yalnız 1–8 yetmezse |
| 10 | **Zorluk merdiveni (ana denge sonrası)** | Balatro 2/7, ATS 4/20 kademe hedefe dokunuyor; Hades ve Dead Cells katman kapatıyor **[doğrulandı]**; CloverPit yenileme bedelini borca bağlıyor **[hayran]** | ~1/3 kademe yalnız P9–P15 kota oranını dikleştirsin; ~2/3 araç vergisi olsun: kart seçimi 3 → 2, Sınama seçimi 3 → 2, vazgeçiş bedeli kotaya bağlı, bir rezonans kovası ya da Hasat Rekoru kapalı. Sınırsız modda dönem oranı büyüsün (süper-üstel), doğrusal olmasın | Üst kademede P90'ı kırpar, tabana dokunmaz | Kapsam |
| 11 | **Meta küçük kalsın** | Islanders, Dorfromantik ve Balatro'da güç metası yok; BALL x PIT ve Nodebuster'da meta baskın ve şikâyet alıyor **[izlenim]**; ATS metası saate yöneliyor **[özet]** | Başlangıç seçimleri bedelli yan değişim kalsın (net ≤ ±0,5 ikilenme); meta puan çarpanı eklenmesin; ileride meta gelirse saate ya da güvenliğe yönelsin (Hades God Mode gibi tavanlı ve isteğe bağlı) | P10'u erken kaldırır, P90'a dokunmaz | — |

Kaynaklar: [CloverPit Wiki: Slot Machine](https://cloverpit.wiki.gg/wiki/Slot_Machine), [Balatro Wiki: Card Modifiers](https://balatrowiki.org/w/Card_Modifiers), [Game Balance Concepts, Level 3](https://gamebalanceconcepts.wordpress.com/2010/07/21/level-3-transitive-mechanics-and-cost-curves/), [SteamAH: Islanders](https://steamah.com/islanders-complete-guide/), [Mejoress: Nodebuster](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/), [DRG:S Wiki: Artifacts](https://deeprockgalactic.wiki.gg/wiki/Survivor:Artifacts), [Game Developer: Against the Storm](https://www.gamedeveloper.com/business/how-against-the-storm-managed-to-mix-city-building-and-roguelite-play), [Supergiant: Hades yama 022](https://www.supergiantgames.com/blog/hades-the-high-speed-update-patch-notes/), [Vaporlens: Keep on Mining!](https://vaporlens.app/app/3769130/keep_on_mining.md), [Vaporlens: Nodebuster](https://vaporlens.app/app/3107330/nodebuster.md), [Steam: Dorfromantik görev boyu](https://steamcommunity.com/app/1455840/discussions/0/4840897142196780305/), [Steam: Ballionaire](https://steamcommunity.com/app/2667120/discussions/0/604143843941601313), [Game Developer: Loop Hero postmortem](https://www.gamedeveloper.com/design/postmortem-loop-hero), [walk-through.games: ATS](https://walk-through.games/against-the-storm-guide-how-reputation-impatience-and-hostility-work/), [Steam: Keep on Mining!](https://store.steampowered.com/app/3769130/Keep_on_Mining/), [Balatro Wiki: Stakes](https://balatrowiki.org/w/Stakes), [RPG Site: Hades Heat](https://www.rpgsite.net/feature/10287-hades-pact-of-punishment-heat-modifiers-and-how-to-maximize-your-rewards), [Dead Cells Wiki: Boss Stem Cells](https://deadcells.wiki.gg/wiki/Boss_Stem_Cells), [CloverPit Wiki: Deadline](https://cloverpit.wiki.gg/wiki/Deadline), [Inverse: Hades God Mode](https://inverse.com/gaming/hades-god-mode-interview).

Sıralamanın mantığı şöyle. 1. öneri kök nedeni, yani seçimsiz ~2 ikilenmeyi ele alıyor. 2. öneri o gücün gideceği adresi açıyor. 3. öneri ucuz bir sigorta: Energy kovası ve stat dönüşümleri bugün kâğıt üstünde tek başına kırabilen tek yerler. 4 ve 5 seçimsiz kalan küçük parçayı ve geç oyundaki boşluğu kapatıyor. 6–8 kırılmayı tek dev kümeden uzaklaştıran frenler. 9–11 ise ya talep bayraklı ya da ana dengeden sonra gelecek işler. Islanders'tan alınan ilke rezonansı silmiyor, **doyuruyor**: aynı ailenin beşinci hücresi bir şey katmıyor, farklı aileyle kurulan tarif katıyor. Dorfromantik'ten alınan ilke kotayı büyütmüyor, **en büyük kümenin kendi Sınama'sını biraz ağırlaştırıyor**. Loop Hero'dan alınan ilke güç vermiyor, **kümenin yanına görünür bir tehdit koyuyor**. Üçü birlikte "tarlanın bir köşesini tek aileyle doldur, imleci oraya park et" çözümünü kapatıyor. Bu, önceki "Fareyle oynanan roguelike tempo" raporunun değeri tarlaya yayma hedefiyle de uyumlu **[çıkarım]**. CloverPit'in 1.1 dersi de his tarafına giriyor: kırılmayı daha fazla güçle değil hızlanan bir makineyle ödüllendirmek. ERIGONE'de bunun karşılığı, büyük bir rezonans kurulduğunda tek seferlik hareket ve ses. Yazı ya da nabız değil. Proje kuralı gereği bu da sızıntı ve performans açısından kontrol edilmeli **[öneri]**.

| Yapma | Neden |
|---|---|
| Hasar ödüllerini "puan çarpanı" diye kısmak | `directMult` hasar; R18'den sonra puana neredeyse etkisi yok |
| Bedava ek başlangıç saksısı vermek | Geliştirici kararı; yayılma karo kartından doğmalı |
| Kotayı tek başına büyütmek | Geliştirici kararı; önce seçimsiz güç geri alınmalı |
| Saksılar arası sınırsız çarpım ya da saksı başına üstel sayı ekseni | Tek ailenin zorunlu yapıya dönüşmesi; Balatro'yu durdurmak süper-üstel endless istiyor |
| Kota tamamen oyuncuyu izlesin (lastik bant) | Nubby's'te oyuncular puan getirmeyen eksene kaçıyor |
| Rastgele ve üst üste binen, önceden görünmeyen karşı kurallar | Ballionaire ve StS2 tepkileri |
| Hareket statlarını kısmak | Test edenler hissi sevdi; bütçe tablosu onlara dokunmuyor |
| Kombo, hit-stop, vinyet nabzı, tekrarlayan yazı | Geliştirici kuralı |

## Ölçüm planı: kaynağa göre puan, kol çıkarma, iki politika, yüzdelikler

Bu raporun düzelttiği hata bir ölçüm hatasıydı. Adı belirsiz bir sütun yanlış kolu işaret etti. Bu yüzden ilk adım tasarım değil kayıt. Machinations ile yapılmış akademik bir çalışmada yalnız bot politikasını değiştirmek kazanma oranını %40'tan %66–81'e taşıdı ([Journal on Interactive Systems](https://journals-sol.sbc.org.br/index.php/jis/article/download/4186/2682)) **[özet]**. Slay the Spire ekibi de kararlarını teklif düzeyindeki (alınma oranı, kazanan destede varlık) ve run düzeyindeki panoları birlikte okuyarak veriyor ([Game Developer](https://www.gamedeveloper.com/design/how-i-slay-the-spire-i-s-devs-use-data-to-balance-their-roguelike-deck-builder)) **[doğrulandı]**. Tek tek öğelerin ve öğe çiftlerinin etkisini istatistikle ayırmak da akademide denenmiş bir yöntem ([arXiv 2006.04419](https://arxiv.org/pdf/2006.04419v1.pdf)) **[özet]**. Aşağıdaki boru hattı bunlardan türetilmiş bir **[öneri]**. Hiçbir stüdyonun bu adlarla yayımladığı bir süreç değil.

| Adım | Ne | Nasıl (kod yeri) | Çıktı |
|---|---|---|---|
| 0 | Sütun adını düzelt | `directMult` → `directDamageMult` (`Tools/Verification/Editor/BalanceRunMeasurement.cs:1457, 1810`) | Aynı hatanın tekrarı önlenir |
| 1 | **Kaynağa göre puan kaydı** (bugün eksik) | `HarvestScoreManager.AddScore` çağrı yerinde bütün girdiler var; ya `EditorNumericTrace.HarvestScore`'a abone ol (bugün yalnız Mechanics Test Lab dinliyor) ya da round sütunu ekle | Round başına: nadirliğe göre puan; saksı boyuna göre hasat ve puan; ortalama saksı çarpanı ve içinden Hasat Rekoru ile Energy payları; puan yolundaki ortalama rezonans çarpanı ve rezonanslı saksılardan gelen puan payı; hasat edilen saksıların ortalama RSC'si; saksı altındaki Energy ve Kristal karo sayısı; kural başına aktif rezonans; doğrudan, davranış ve ödül hasarı öldürmelerinin puan payı; **M** |
| 2 | Politikalar | Bugünkü 4 politika (Davranış yönü, Elektrik yolu, Hasar-alan, Patlama yolu) yapı yönü seçiyor, hiçbiri rezonans aramıyor. Ekle: **rezonans arayan** (saksıyı aynı aile/tarif hücrelerinin üstüne koyar, kümeyi büyüten kartı seçer), **rezonansı yok sayan** (stat açgözlü), **ΔM açgözlü** (her teklifte en büyük ΔM) | Arayan − yok sayan farkı = kazanılmış kırılma |
| 3 | Yüzdelikler | Politika başına ≥ 40 run (8 run'dan P10/P90 çıkmaz); her round'da M'nin P10/P50/P75/P90'ı; dönem sonu aşımı; ilk kota kaybının round dağılımı; ortalama asla (birkaç kırık run medyanın zorluğunu gizler) | Faz bütçesi tablosunun ölçülmüş hali |
| 4 | **Kol çıkarma** (knock-out) | Aynı tohumlarla (ortak rastgele sayılar) her aileyi nötrle: hareket ağacı; Sınama tempo/yarıçap ödülleri; hasar (ağaç + ödül); saksı tipi (bütün saksılar tek tablo); Hasat Rekoru; Energy; Kristal/RSC; rezonans; davranışlar; başlangıç seçimi | Faz başına kol payı = (M_hepsi − M_kolsuz) ÷ Σ; P90'ı P50'den çok oynatan kol kırılma sürücüsü, P10'u oynatan güvenlik ağı |
| 5 | **Çift etkileşimi** | I_AB = ΔM(A ve B kapalı) − ΔM(A kapalı) − ΔM(B kapalı); öncelikli çiftler: rezonans × Energy, rezonans × saksı tipi, Energy × saksı tipi, Kristal × Değerli Hasat, davranış × yarıçap, tempo × yarıçap, Hasat Rekoru × Energy | I_AB > +1 ikilenme: planlanmamış kırılma adayı |
| 6 | Esneklik | Aday düğmeleri ±%10 oynat (saksı tabloları, Energy aralıkları, rezonans basamakları, bitki canı) | dP50 ve dP90; P90'ı oynatıp P50'yi oynatmayan düğme kırılma eşiğinin düğmesi |
| 7 | Teklif düzeyi | Her kart ve ödül için alınma oranı ve "alındığında − teklif edilip alınmadığında" kazanma farkı | Tek başına kıran parça; hiç alınmayan "yok hükmünde" kart |

Bütün varyantlar ve çiftler politika başına 40 tohumla koşulursa iş binlerce run eder. Bu yüzden aşamalı gitmek gerekiyor: önce taban (3 politika × 40), sonra ortak tohumlu kol çıkarma (10 × 20), en son seçili 7 çift. Geliştirici aynı bilgisayarda çalıştığı için uzun setler yük sınırıyla ve önceden duyurularak koşmalı.

| Başarı ölçütü **[öneri]** | Rezonansı yok sayan | Rezonans arayan |
|---|---|---|
| M P50, R10 | +0,4…+0,7 | +0,5…+0,9 |
| M P50, R25 | +0,3…+0,6 | +0,8…+1,5 |
| M P90, R25 | ≤ +2,0 | ≤ +2,0 |
| M P50, R40 | 0…+0,3 | +1…+2 |
| M P90, R35–R40 | — | ≥ +3 |
| Tempo zirvesinin yeri | — | R40–R50 (bugün R28) |
| Kota tutturma oranı (taban) | %60–80 | ≥ %95 |
| P10'un ilk kaybı | R26–R45 | — |
| Saksı tipi nadirliğinin P50 ΔM payı, R11–25 | ≤ %10 | ≤ %10 |
| Tek kol ailesi payı (her faz) | ≤ %40 | ≤ %40 |
| Rezonanslı saksılardan gelen puan payı | — | P6'da ≥ %40, P9'dan sonra ≥ %60 |
| En yüksek tek saksı çarpanı | ≤ ×3 | ×10–×20, nadir |
| R35 → R50 güç büyümesi (P90) | — | ≥ +1,2 ikilenme |
| Gezen ÷ sabit imleç hasadı | Düşmesin | Düşmesin |

## Açık sorular ve boşluklar

Mekanik verisi en ince oyunlar Ballionaire (hedef tablosu yok, iki eleştirmenin ölçeği çelişiyor), Aotenjo (hiç sayı yok, Erken Erişim, çıtanın en zayıf satış tahmini), Nubby's (kota formülü yok; ~10¹² aşım tek bir eleştirmenin arama özetinden), Luck be a Landlord (bütün wikiler otomatik erişimi reddetti; ödeme başına spin sayısı ve çarpan kuralları doğrulanamadı), Slots & Daggers ve Dungeon Clawler (can tabloları yok; ikisi de kota değil can yarışı) ve Super Fantasy Kingdom (tek bir hayran rehberi). Against the Storm'un resmi wikisi erişimi reddetti, Prestige listesi bir Fandom özetinden ve bazı kademeler eski rehberlerde farklı. Köşe taşı bonuslarının toplanıp toplanmadığı da bilinmiyor. Islanders'ın eşik tablosu, Loop Hero'nun karo başına boss sayacı miktarı, Monster Train'in Covenant etkileri, DRG: Survivor'ın Hazard çarpanları ve Halls of Torment'in Agony formülü yok. BALL x PIT'in hız kademesi çarpanları hayran rehberlerinde çelişiyor. Lethal Company'nin başarı çıtası bu turda kontrol edilmedi.

Daha temel boşluk şu: **hiçbir oyun aşama başına tipik oyuncu gücünü yayımlamıyor**. Kırılma noktaları başarım yüzdelerinden (Balatro), topluluk sözlerinden (LBAL, Dungeon Clawler, Ballionaire) ve rehberlerden (Nodebuster) geliyor. Meta payları wiki büyüklüklerinden yaptığımız hesaplar. Hiçbir tasarımcı "tek kol gücün %X'ini geçmesin" diye bir kural ya da taban zorlukta bir hedef kazanma oranı yayımlamıyor. Bu raporun %40/%50, +3 ikilenme ve %60–80 kota tutturma eşikleri bizim önerimiz ve birer tasarım kararı olarak alınmalı. Vaporlens ağırlıkları makineyle çıkarılmış temalar ve oyunlar arasında karşılaştırılamıyor.

ERIGONE tarafında bütün sayılar 8 bot run'ından (R13'ten sonra 6) ve dört yapı politikasının medyanından geliyor. Yüzdelik yok, rezonans arayan politika yok, insan Play verisi yok. Çarpan artığı (×1,69) Hasat Rekoru, Energy, rezonans ve yuvarlama olarak ayrışmıyor. Saksı tipi ile RSC ayrımı örtük bir RSC tahmininden, hasat/sn ayrıştırması ise çarpanları bağımsız sayan ve öldürme kesinliğini yalnız Common bitkiye göre hesaplayan bir yaklaşımdan geliyor. Medyanların uyumsuzluğundan kalan 0,27 ikilenme açıklanmadı. Sınama boss kuralları ve R26 sonrası tarla olaylarının tempo üzerindeki etkisi envantere girmedi. Bir de çalışma ağacı uyarısı var: kaydedilmemiş `Assets/Resources/RunProfileSelection.asset` şu anda Run50_ErkenTempoV1'i seçiyor. Ölçümler Run50_GecOyunV1 içindi ve yeni ölçümler doğru profilde koşmalı. Son olarak geliştiricinin karar vermesi gereken üç soru açık: taban zorlukta hedef kazanma oranı ne olmalı; Sınama hedefinin en büyük kümeyi izlemesi (öneri 7) bir "kota artışı" sayılır mı; saksı tipi farkı daraltıldığında büyük saksının seçilme nedeni yalnız rezonans kapasitesi olarak yeterli mi.

## Sonuç

Bu çalışmanın asıl yeni bulgusu, ERIGONE'nin kırılmasının bir çarpan sorunu olmadığı. Kırılma, puan çarpanı kılığına girmiş **seçimsiz bir yapısal basamaktan** geliyor: ağaçta ucuza açılan büyük saksıların nadirlik tablosu tek başına ~×4 veriyor ve bunu her run aynı round'larda alıyor. Başarılı kota oyunlarını ayıran şey ise tersi: seçimle kurulan, birbirini çarpan katmanlar ve onları üsse çeviren bir sayı ekseni. ERIGONE'de bu ikisi yok, onların yerinde bir basamak ve tavana dayanan statlar var. Bu yüzden düzeltme kotayı büyütmek değil, gücü **adres değiştirmek**. Saksı tablosundaki ~1,5 ikilenme rezonans kovalarına ve Kristal'e taşınınca kırılma "herkese R15'te"den "üst ondalığa R30–R40'ta" kayar. Hareket statları da yerinde kalır. Kotanın üstündeki ikilenme birimi bunu tek bir çizgide görünür ve hesaplanabilir yapıyor: her kol, her fazda talebin ne kadarını ödediğiyle ölçülüyor.

İkinci ders yöntemle ilgili. Önceki rapordaki hata, adı belirsiz tek bir sütundan doğdu ve yanlış kolu kesmeyi önerdi. Çok kollu bir oyunda kırılma eşiği ancak üç yüzdelik ayrı ayrı ayarlanınca kontrol edilebilir: P50 seçimsiz büyümeyle, P90 seçime bağlı kovalarla, P10 erken güvenlikle (küçük meta, öğretici ilk rezonans). Bunların hepsi puanın kaynağa göre kaydını ve rezonans arayan bir bot politikasını gerektiriyor. Bu iki ölçüm eklenmeden atılacak her sayısal adım yine bir tahmin olur.

## Kaynaklar

**Kota, skor hedefi ve slot oyunları**
- [Balatro Wiki: Blinds and Antes](https://balatrowiki.org/w/Blinds_and_Antes) · [Card Modifiers](https://balatrowiki.org/w/Card_Modifiers) · [Shop](https://balatrowiki.org/w/Shop) · [Stakes](https://balatrowiki.org/w/Stakes) · [Steam başarımları](https://steamcommunity.com/stats/2379780/achievements) · [Rogueliker: LocalThunk](https://rogueliker.com/balatro-interview/) · [games.gg: Baron–Mime](https://games.gg/balatro/guides/baron-mime-balatro-build/) · [Gematsu: 5 milyon](https://gematsu.com/2025/01/balatro-sales-top-five-million)
- [CloverPit Wiki: Deadline](https://cloverpit.wiki.gg/wiki/Deadline) · [Slot Machine](https://cloverpit.wiki.gg/wiki/Slot_Machine) · [Patterns](https://cloverpit.wiki.gg/wiki/Patterns) · [Lucky Charms](https://cloverpit.wiki.gg/wiki/Lucky_Charms) · [PCGamesN: 1.1](https://www.pcgamesn.com/cloverpit/update-1-1-patch-notes) · [GamePressure: geliştiriciler](https://www.gamepressure.com/newsroom/many-aaa-titles-have-been-exploiting-players-cloverpit-developers/ze89e8) · [PC Gamer: 1 milyon](https://www.pcgamer.com/games/roguelike/slot-machine-roguelike-cloverpit-sells-1-million-copies-and-its-developer-celebrates-the-payout-by-adding-its-most-requested-feature-yet) · [GameBusiness.jp](https://www.gamebusiness.jp/article/2025/11/14/25501.html)
- [TrampolineTales: LBAL](https://blog.trampolinetales.com/whats-next-for-luck-be-a-landlord/) · [Wikipedia: Luck Be a Landlord](https://en.wikipedia.org/wiki/Luck_Be_a_Landlord) · [Steam: LBAL Floor 20](https://steamcommunity.com/app/1404850/discussions/0/3821921399621042119)
- [Wikipedia: Nubby's Number Factory](https://en.wikipedia.org/wiki/Nubby%27s_Number_Factory) · [Steam: Nubby's kota](https://steamcommunity.com/app/3191030/discussions/0/506199789077103896) · [GamingOnLinux: Nubby's](https://www.gamingonlinux.com/2025/03/help-ive-discovered-nubbys-number-factory-a-plinko-style-roguelike-where-you-stop-the-sun-exploding/page=1/) · [Raijin: Nubby's](https://raijin.gg/app/3191030/Nubbys_Number_Factory)
- [GameGrin: Ballionaire](https://gamegrin.com/reviews/ballionaire-review) · [Ballionaire Wiki: Tribulations](https://ballionaire.wiki.gg/wiki/Tribulations) · [Steam: Ballionaire](https://steamcommunity.com/app/2667120/discussions/0/604143843941601313)
- [GamesRadar: Slots & Daggers](https://www.gamesradar.com/games/roguelike/another-roguelike-success-story-has-hit-steam-d-and-d-flavored-slot-machine-slots-and-daggers-sells-100-000-copies-in-10-days-a-surreal-number-for-a-solo-dev-like-me) · [Steam: Dungeon Clawler Debt](https://steamcommunity.com/app/2356780/discussions/0/591764020514535067) · [Lethal Company Fandom: Profit Quota](https://lethal-company.fandom.com/wiki/Profit_Quota)

**Yerleşim oyunları**
- [ATS resmi wiki: Queen's Impatience](https://wiki.hoodedhorse.com/Against_the_Storm/Queen%27s_Impatience) · [Stormforged Cornerstones](https://wiki.hoodedhorse.com/Against_the_Storm/Stormforged_Cornerstones) · [ATS Fandom: Difficulty](https://against-the-storm.fandom.com/wiki/Difficulty) · [walk-through.games](https://walk-through.games/against-the-storm-guide-how-reputation-impatience-and-hostility-work/) · [Game Developer: ATS](https://www.gamedeveloper.com/business/how-against-the-storm-managed-to-mix-city-building-and-roguelite-play) · [Steam: ATS P20](https://steamcommunity.com/app/1336490/discussions/0/4288061352815620461) · [Worthplaying: 2 milyon](https://worthplaying.com/article/2026/8/12/news/150690-against-the-storm-surpasses-2-million-copies-sold-across-all-platforms/)
- [SteamAH: Islanders](https://steamah.com/islanders-complete-guide/) · [Wikipedia: Islanders](https://en.wikipedia.org/wiki/Islanders_(video_game)) · [Coatsink](https://coatsink.com/?p=15312) · [Steam: Islanders 20. ada](https://steamcommunity.com/app/1046030/discussions/0/3570700856102807765) · [Vaporlens: Islanders](https://vaporlens.app/app/1046030/islanders.md)
- [Steam: Dorfromantik görev boyu](https://steamcommunity.com/app/1455840/discussions/0/4840897142196780305/) · [itemlevel: görevler](https://itemlevel.net/dorfromantik-all-about-quests-guide/) · [GOG: yama notları](https://www.gog.com/forum/dorfromantik/master_branch_patch_notes) · [Vaporlens: Dorfromantik](https://vaporlens.app/app/1455840/dorfromantik.md)
- [Game Developer: Loop Hero postmortem](https://www.gamedeveloper.com/design/postmortem-loop-hero) · [SteamAH: Loop Hero](https://steamah.com/loop-hero-wiki-guide-manual-mechanics-and-sheets/) · [PC Gamer: sonsuz döngü](https://pcgamer.com/loop-hero-infinite-loop) · [TechRaptor: 1 milyon](https://techraptor.net/gaming/news/loop-hero-sales-hits-1-million-copies-on-steam)
- [Thronefall skor](https://throne-fall.github.io/about/score.html) · [thronefall.app: mutatörler](https://thronefall.app/mutators/) · [gamesmarket: 1 milyon](https://www.gamesmarket.global/indie-hit-thronefall-sells-over-one-million-copies-588b03986d04328e71544cbcb1d1b454/)
- [Game File: Kenny Sun](https://www.gamefile.news/p/ball-x-pit-x-interview) · [Vaporlens: BALL x PIT](https://vaporlens.app/app/2062430/ball_x_pit.md) · [VGChartz: 2 milyon](https://www.vgchartz.com/article/468682/ball-x-pit-sales-top-2-million-units-free-update-out-now/)

**Çok katmanlı ve imleç oyunları**
- [Mejoress: Nodebuster](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/) · [Vaporlens: Nodebuster](https://vaporlens.app/app/3107330/nodebuster.md) · [Raijin: Nodebuster](https://raijin.gg/app/3107330/Nodebuster) · [Vaporlens: Keep on Mining!](https://vaporlens.app/app/3769130/keep_on_mining.md)
- [DRG:S Wiki: Meta Upgrades](https://deeprockgalactic.wiki.gg/wiki/Survivor:Meta_Upgrades) · [Mid-dive Upgrades](https://deeprockgalactic.wiki.gg/wiki/Survivor:Mid-dive_Upgrades) · [Overclocks](https://deeprockgalactic.wiki.gg/wiki/Survivor:Overclocks) · [Artifacts](https://deeprockgalactic.wiki.gg/wiki/Survivor:Artifacts) · [Vaporlens: DRG Survivor](https://vaporlens.app/app/2321470/deep_rock_galactic_survivor.md)
- [Vaporlens: Halls of Torment](https://vaporlens.app/app/2218750/halls_of_torment.md) · [The Nerd Stash: eşyalar](https://thenerdstash.com/how-to-get-items-in-halls-of-torment)
- [Supergiant: Hades yama 022](https://www.supergiantgames.com/blog/hades-the-high-speed-update-patch-notes/) · [Fextralife: Mirror of Night](https://hades.wiki.fextralife.com/Mirror+of+the+Night) · [RPG Site: Heat](https://www.rpgsite.net/feature/10287-hades-pact-of-punishment-heat-modifiers-and-how-to-maximize-your-rewards) · [Inverse: God Mode](https://inverse.com/gaming/hades-god-mode-interview)
- [Dead Cells Wiki: Stats](https://deadcells.wiki.gg/wiki/Stats) · [Health Flask](https://deadcells.wiki.gg/wiki/Health_Flask) · [Boss Stem Cells](https://deadcells.wiki.gg/wiki/Boss_Stem_Cells) · [Brotato Wiki: Stats](https://brotato.wiki.spellsandguns.com/Stats) · [Steam: Brotato yatay ilerleme](https://steamcommunity.com/app/1942280/discussions/0/3493130356494276052) · [RoR2 Wiki: Eclipse](https://riskofrain2.wiki.gg/wiki/Eclipse)

**Denge kuramı ve yöntem**
- [Game Balance Concepts, Level 3: maliyet eğrileri](https://gamebalanceconcepts.wordpress.com/2010/07/21/level-3-transitive-mechanics-and-cost-curves/) · [Level 7: ilerleme ve tempo](https://gamebalanceconcepts.wordpress.com/2010/08/18/level-7-advancement-progression-and-pacing/)
- [Game Developer: Slay the Spire verileri](https://www.gamedeveloper.com/design/how-i-slay-the-spire-i-s-devs-use-data-to-balance-their-roguelike-deck-builder) · [Riot: Champion Balance Framework](https://www.leagueoflegends.com/en-us/news/dev/dev-champion-balance-framework/)
- [Journal on Interactive Systems: Machinations simülasyonu](https://journals-sol.sbc.org.br/index.php/jis/article/download/4186/2682) · [arXiv 2006.04419: Dominion kredi ataması](https://arxiv.org/pdf/2006.04419v1.pdf)

**Proje verisi ve önceki çalışma**
- Bot ölçümü: `Docs/ErkenTempoV1/olcum/BalanceRuns_erkenUzunA.csv` (+ `.txt`, `_nodes.csv`); ölçüm kodu `Tools/Verification/Editor/BalanceRunMeasurement.cs`
- Profil ve veri: `Assets/ScriptableObjects/RunProfiles/Run50_GecOyunV1.asset`, `Assets/ScriptableObjects/Balance/AlphaDengeV1/`, `Assets/Resources/ResonanceRules.asset`, `Assets/ScriptableObjects/BossRewards/GecOyunV1/BossRewardPool_GecOyunV1.asset`
- Kol envanteri notu: `research_notes/Kotalı roguelike kırılma eşiği/erigone_power_levers.md`
- Önceki rapor: `reports/Roguelike güç ve zorluk eğrisi.md` (bu rapor onun "×1,95 skor çarpanı" bulgusunu düzeltiyor)
