# Bedeli bedelsiz seçenekle biç, yalnız geleceği kilitle

Başarılı roguelike'lar güçlü bir ödülün bedelini kazancın yanına değil, **başka bir eksene** koyuyor ve oyuncuya "bu bedeli benim yapım taşıyabilir mi?" diye sorduruyor. Slay the Spire'ın bedelli boss emanetlerinin çoğu aynı kazancı (+1 Enerji) veriyor, yalnız bedelleri farklı. Sevilen bedeller oyuncunun **henüz sahip olmadığı** bir şeye (gelecek alımlar, kullanılmayan bir servis, bir sonraki teklif) ya da süresi belli bir pencereye dokunuyor. Nefret edilenler ise sahip olunanı siliyor, bilgi saklıyor ya da oyuncuya dayatılıyor. "Bedel kazancın yarısını götürsün" diye yayımlanmış bir kural yok. Kart oyunlarının maliyet eğrisi bedeli, **bedelsiz seçeneğe göre fazladan alınan gücün neredeyse tamamı** kadar fiyatlıyor. ERIGONE için doğru kural bu yüzden şu: ortalama bedel C ≈ G − (1,0–1,2)·F. Burada G ödülün brüt kazancı, F aynı aşamadaki tipik bedelsiz ödülün kazancıdır, ikisi de M birimindedir. "Yarı" kuralı yalnız güçlü ödül bedelsizin iki katıyken tutuyor. Bugünkü ölçümün bu kural için iki sonucu var. Birincisi, Bölüm 3.8'in mekanik ödülleri bedelsiz rakiplerinden zaten biraz zayıf (kol kapatmada −0,09 … −0,27 M); bunlar önce güçlendirilmeli, bedel almamalı. İkincisi, asıl gücü taşıyan üç stat ödülü (Dev Tırpan, Çevik Bilek, Geniş Savuruş) erken bedelsiz kardeşlerinin yaklaşık iki katı; bedeli en iyi bunlar taşır. Önerilen bedeller Slay the Spire şablonuyla üç farklı eksende: davranış hasarı ×0,85, gelecekteki 2×3 alımlarının kilidi ve iki dönem boyunca seviye başına bir eksik seçim. 2×3 kilidi bedava değil: büyük saksılar R11'den sonra puanın %68–93'ünü veriyor, kol kapatmada ortada ×3,6, geç oyunda ×13–15 değerinde. Kilit yalnız gelecek alımlara uygulanır ve R22–R40'ta sunulursa bedeli çoğunlukla R42'deki tarla genişlemesinden sonra ödenir; bu yüzden kart bunu açıkça göstermeli. Dışlamada ikili etiketler yerine üç parça öneriliyor: "bir run'da en çok 3 bedelli anlaşma" tavanı, bedel aklamayı engelleyen otomatik dışlamalar ve yalnız iki gerçek çatal. İlk altyapı adımı dört bedel türü (süreli seçim kaybı, gelecek saksı kilidi, karşı eksen hasarı, Sınama hedefi), teklif garantisi, tavan ve botun "bedeli kabul et / reddet" kollarıdır. Bot bugün var olan iki bedelli ödülü hiç seçmiyor (193 ve 168 teklifte 0); yani bedeller şu an ölçülemiyor. ERIGONE için verilen bütün sayılar öneridir ve botla kalibre edilmelidir.

**Okuma notu (etiketler).**
- **Dış kaynakların güvenilirliği:**
  - **[doğrulandı]**: Birincil sayfa (yama notu, geliştirici yazısı, makale) açılıp okundu.
  - **[hayran]**: Hayran wikisi ya da rehberi açılıp okundu; sayılar sürüme bağlı.
  - **[özet]**: Yalnız arama özeti görüldü, sayfa açılamadı.
  - **[topluluk]**: Steam forumu ya da rehber yorumu, yani tek tek oyuncu sözü.
  - **[akademik]**: Hakemli makale ya da meta-analiz; çoğu özet düzeyinde okundu.
- **Bizim ürettiklerimiz:**
  - **[hesap]**: Kaynak sayılarından yaptığımız aritmetik.
  - **[çıkarım]**: Kanıttan türetilen yorum; hiçbir oyunda ölçülmedi.
  - **[proje]**: ERIGONE kodu, verisi ya da bot ölçümü. Kaynaklar: `Docs/KirilmaOlcer/taban.md` (Run50_GecOyunV1, 120 run), `Docs/KirilmaOlcer/kol.md` (kol kapatma, kol başına 8 run) ve teklif kayıtları `BalanceRuns_kirilmaTaban_rewards.csv`.
  - **[öneri]**: Bu raporun önerisi; botla ve Play testiyle sınanacak.

Oyuncu ve geliştirici sözleri alıntılanmadı, Türkçe özetlendi. Reddit arama aracına kapalıydı; topluluk kanıtı Steam başlıklarından ve rehberlerden geliyor ve örneklem küçük. Hiçbir başarılı oyun, bedelli ödüllerinin alınma ya da kazanma oranlarını yayımlamamış. "Sevilen / nefret edilen" hükümleri nitel.

## Yirmi oyun bedeli kazancın değil, başka bir eksenin üstüne koyuyor

Taranan oyunların hepsi güce bir bedel bağlıyor, ama her oyun yalnız iki üç bedel türüne yaslanıyor. Ortak çizgi şu: **seçilen bir bedel neredeyse her zaman kazançtan farklı bir eksene düşüyor**. Aynı eksende "şimdi +X, sonra −Y" biçimi yalnız ucuz, süreli kartlarda görülüyor; Balatro'nun yiyecek jokerleri buna örnek. Bu bölüm kanıtı yedi tabloda topluyor.

### Bedel türleri: her oyun iki üç türe yaslanıyor

| Oyun | Baskın bedel türleri | Somut örnek (kazanç → bedel) | Kaynak |
|---|---|---|---|
| Slay the Spire (boss emanetleri) | Servis kilidi, seçim azaltma, hedef yükseltme, bilgi kaldırma, eylem tavanı, desteyi kirletme; hepsi kalıcı | +1 Enerji → artık dinlenemezsin (Coffee Dripper), yükseltemezsin (Fusion Hammer), iksir alamazsın (Sozu), altın kazanamazsın (Ectoplasm); kart ödülünde 2 seçenek eksik (Busted Crown); bütün düşmanlar +1 Güçle başlar (Philosopher's Stone) | ([Relics List](https://slaythespire.wiki.gg/wiki/Relics_List)) [hayran] |
| Slay the Spire (Neow, run başı) | Tek seferlik kaynak vergisi | 4 yuvadan yalnız 3. yuva bedelli; bedelli ödül bedelsizin büyük sürümü (2 kart çıkar, +16 can, 250 altın, nadir emanet) ↔ can kaybı, mevcut canın ~%30'u, lanet ya da bütün altın | ([Neow](https://slaythespire.wiki.gg/wiki/Neow)) [hayran] |
| Slay the Spire 2 (Ancients) | Yol kilidi, süreli kazanç, çıkarılamaz kart | Tezcatara'nın üç lütfu üç ayrı bedel türü taşıyor: haritayı tek yola çevirmek, 3 savaşta bir eriyen emanetler, çıkarılamayan Strike'lar | ([PCGamesN](https://www.pcgamesn.com/slay-the-spire-2/ancients)) [doğrulandı] |
| Hades (Chaos, Heat) | Kapıda can vergisi + süreli lanet, sonra kalıcı lütuf; Heat'te seçim azaltma | Hades II: 4 karşılaşma boyunca +%21 alınan hasar, sonra +%26 saldırı hasarı; Heat'in Approval Process kuralı her kademede lütuf seçeneklerini 1 azaltıyor | ([GameSpot](https://www.GameSpot.com/articles/hades-2-chaos-boons-guide/1100-6523316/)) [özet], ([RPG Site](https://www.rpgsite.net/feature/10287-hades-pact-of-punishment-heat-modifiers-and-how-to-maximize-your-rewards)) [doğrulandı] |
| The Binding of Isaac | Kalıcı can kaybı + yol kilidi | Şeytan eşyası 1–2 kalp kabı; herhangi bir şeytan anlaşması run boyunca melek odalarını kapatıyor | ([Devil Room](https://bindingofisaacrebirth.wiki.gg/wiki/Devil_Room)) [hayran] |
| Risk of Rain 2 (Lunar) | Çift stat takası (±%50–100), kontrol kaybı, risk | Shaped Glass: temel hasar +%100, en yüksek can −%50 | ([Items](https://riskofrain2.wiki.gg/wiki/Items)) [hayran] |
| Brotato | Neredeyse her eşyada negatif stat; hedef yükseltme | İlk ~50 eşyanın ~üçte ikisinde eksi stat; Celery Tea: sonraki dalga +%50 XP ↔ düşman canı +%100 | ([Items](https://brotato.wiki.spellsandguns.com/Items)) [hayran] |
| Deep Rock Galactic: Survivor | Çift stat takası, diğer yatırımlara vergi | Kararsız (Unstable) aşırı hızlandırmalar yalnız silah seviyesi 18'de: +%175 hasar ↔ −%40 süre; The Favourite diğer silahlara −%20 | ([Overclocks](https://deeprockgalactic.wiki.gg/wiki/Survivor:Overclocks)) [hayran] |
| Balatro | Kendini yok etme / zamanlayıcı, sahip olunanı yok etme, tırmanan stat cezası, kaynak silme | Gros Michel +15 Mult, her round 1/6 yok olma; Hex tek jokere Polychrome, diğerlerini siler; Ectoplasm +1 joker yuvası, el boyu −1, −2, −3…; Wraith nadir joker ↔ para $0 | ([Spectral Cards](https://balatrowiki.org/w/Spectral_Cards)), ([Ectoplasm](https://balatrowiki.org/w/Ectoplasm)) [hayran] |
| CloverPit | Risk artışı, hedef (borç) artışı, para silme, içerik kilidi, oyuncunun seçtiği yasak | Evil Deal: desen başına ×4 ödeme ↔ 666 şansı ×2; kırmızı telefon çağrısı Sacred Mode'u run boyunca kapatıyor; yasak tılsımları oyuncu kendi seçiyor | ([Evil Deal](https://cloverpit.wiki.gg/wiki/Evil_Deal)), ([Phone](https://cloverpit.wiki.gg/wiki/Phone)), ([Lucky Charms](https://cloverpit.wiki.gg/wiki/Lucky_Charms)) [hayran] |
| Luck be a Landlord | Seçim kaybı | Shattered Mirror spin başına ~2,3 para ↔ bir sembol seçimi; Lucky Capsule bir turu atlar ama nadir sembol garanti eder | ([Gamepretty rehberi](https://gamepretty.com/luck-be-a-landlord-symbol-item-guide/)) [hayran] |
| Against the Storm | Tek seferlik stok silme, köylü canı, sistem kilidi, tutma tavanı | Back to Nature: verimli topraktaki binalar +%100 ↔ seçerken bütün yiyecek stoğu silinir; Stormforged köşe taşı 40 meta + 2 köylü (sahip olduğun sürümü yükseltiyorsan 0 köylü); Deserted Caravans ticareti kapatır | ([Cornerstones](https://wiki.hoodedhorse.com/Against_the_Storm/Cornerstones,_Perks_and_Effects)), ([Stormforged](https://wiki.hoodedhorse.com/Against_the_Storm/Stormforged_Cornerstones)) [özet] |
| Thronefall | Çift stat takası, içerik kapatan pakt | Glass Cannon +%100 hasar ↔ −%80 can; No Walls +%10, No Towers / No Units +%20 puan | ([Leveling](https://throne-fall.github.io/about/leveling.html)) [hayran] |
| Loop Hero | Gücün kendisi tehlike doğuruyor | Her 2 köy bir haydut kampı; Blood Grove 12 öldürmede bir Flesh Golem; Vampire Mansion köyü 3 tur bozar, sonra kalıcı Count's Lands olur | ([MagicGameWorld](https://www.magicgameworld.com/loop-hero-tile-combinations-resources-guide/)) [hayran] |

Dört oyun bu tabloya kanıt vermiyor. Ballionaire'in bedeli oyuncunun seçtiği bir ödül değil, dayatılan bir zorluk (tribulations) ([Tribulations](https://ballionaire.wiki.gg/wiki/Tribulations)) [hayran]. Dorfromantik'te bedelli ödül yok; aşılan sayı görevi yalnız kaybedilen fırsat ([itemlevel](https://itemlevel.net/dorfromantik-all-about-quests-guide/)) [hayran]. Nubby's Number Factory, Slots & Daggers ve Dungeon Clawler için hiç veri bulunamadı.

**[çıkarım]** Geliştiricinin iki örneği kanıtlanmış türlere birebir oturuyor. "Bir kart seçimini götürsün" Busted Crown'ın ve Hades'in Approval Process kuralının karşılığı. "2×3'ü bu run'da satın alınamaz yapsın" ise Coffee Dripper, Sozu ve Fusion Hammer'ın servis kilidinin karşılığı. ERIGONE'nin henüz kullanmadığı ama başka oyunlarda kanıtlanmış bir eksen daha var: **hedefi yükseltmek** (Philosopher's Stone, Celery Tea, CloverPit borcu). Bizdeki karşılığı Sınama hedefi.

### Büyüklükler: bedelli ödül bedelsizin 2–2,5 katı

| Örnek | Kazanç | Bedel | Oran ve not |
|---|---|---|---|
| Slay the Spire Neow, 3. yuva | Bedelsiz ödülün büyük sürümü | Can kaybı, mevcut canın ~%30'u, lanet ya da bütün altın | Bedelli ödül bedelsizin **2–2,5 katı** [hesap] ([Neow](https://slaythespire.wiki.gg/wiki/Neow)) |
| Slay the Spire boss emanetleri | +1 Enerji (3 → 4, +%33) | Bir servis ya da içerik kalıcı kapalı | Kazanç sabit, bedel değişiyor; 19 ortak emanetin 11'i bedelli (%58) [hesap] ([Relics List](https://slaythespire.wiki.gg/wiki/Relics_List)) |
| Busted Crown | +1 Enerji | Kart ödülünde seçenek 3 → 1 (−%67) | Sert uç; bir Steam modu bunu −1'e indiriyor ([mod](https://steamcommunity.com/sharedfiles/filedetails/changelog/2382014418)) [özet] |
| Isaac şeytan anlaşması | Bir eşya | 1–2 kalp kabı; 6 kapta %17–33 | Fiyat kabaca güce göre [hesap] ([Devil Room](https://bindingofisaacrebirth.wiki.gg/wiki/Devil_Room)) |
| Risk of Rain 2 Shaped Glass | Hasar ×2 | Can ×0,5 | Çarpım 1,0; değer vurulmadan öldürmekten geliyor [hesap] ([Items](https://riskofrain2.wiki.gg/wiki/Items)) |
| DRG:S Overcharged Fuelcells | Hasar +%175 | Süre −%40 | Net ~×1,65 [hesap] ([Overclocks](https://deeprockgalactic.wiki.gg/wiki/Survivor:Overclocks)) |
| Thronefall pakt | Puan ×1,1–1,2 | Bir içerik kategorisi kapalı | Üç pakt birlikte ×1,58 [hesap] ([Leveling](https://throne-fall.github.io/about/leveling.html)) |
| Balatro Hieroglyph | −1 ante (~%12,5 daha fazla oyun) | Her round −1 el (4 elde −%25) | Oyuncular "run'a göre seçim" diyor ([Steam](https://steamcommunity.com/app/2379780/discussions/0/604149771486109542)) [topluluk] |
| Balatro Ectoplasm | +1 joker yuvası | El boyu −1, sonra −2, sonra −3 (3 kullanımda toplam −6) | Tekrarda tırmanan bedel ([Ectoplasm](https://balatrowiki.org/w/Ectoplasm)) [hayran] |
| CloverPit Evil Deal | Desen başına ×4 (+ faiz ve bilet ×2) | 666 şansı ×2 (%1,5 → %3) | Fiyatı normal tılsımın 7–50 katı ve kilidi açmak için 666 şansını önce %7'ye çıkarmak gerekiyor [hesap] ([Evil Deal](https://cloverpit.wiki.gg/wiki/Evil_Deal)) |
| CloverPit borç tılsımları | Kafatası: bedava tılsım; Limbo: bir dönem +%10 faiz | +%5 borç; Limbo'da kalıcı +%100–500 borç | Hafif bedel çok yığılıyor, ağır bedel yalnız kırık yapılara [hayran] ([Lucky Charms](https://cloverpit.wiki.gg/wiki/Lucky_Charms)) |
| LBAL Shattered Mirror | Spin başına ~2,3 para | Bir sembol seçimi | Gereken para spin başına 5'ten 77,7'ye çıkıyor: kazanç erken ihtiyacın %46'sı, geç ihtiyacın %3'ü, kayıp seçimler ise birikiyor [hesap] ([Gamepretty](https://gamepretty.com/luck-be-a-landlord-symbol-item-guide/)) |
| Against the Storm Back to Nature | Verimli toprak verimi +%100 | Bütün yiyecek stoğu bir kez silinir | Oyuncular 5 üzerinden 2–4 veriyor ([Steam](https://steamcommunity.com/app/1336490/discussions/0/3711559379112561572)) [topluluk] |

Kart oyunu teorisi aynı yere varıyor. Ian Schreiber'in maliyet eğrisinde bir dezavantaj, aldırdığı ek güçle sayısal olarak eşit bir maliyet sayılıyor ([Game Balance Concepts](https://gamebalanceconcepts.wordpress.com/2010/07/21/level-3-transitive-mechanics-and-cost-curves/)) [doğrulandı]. Hearthstone topluluğu Overload'u Overload puanı başına ~1–1,25 mana sayıyor; bu, fazladan alınan statların ~%80–100'ü demek ([outof.games](https://outof.games/realms/hearthstone/3um/is-overload-a-good-keyword/)) [özet] [hesap]. Oyunu kaybettiren bir bedeli ise hiçbir indirim kurtarmıyor ([Kinstler](https://www.gamedeveloper.com/design/card-games-no-gain-from-pain-part-1)) [doğrulandı]. **[çıkarım]** Güçlü bedelli ödülün tipik biçimi yeni bir **çarpan katmanı** (×1,5 … ×4) ya da bedelsiz sürümün 2–2,5 katı. Bedel üç biçimden birinde geliyor: var olan genişliğin bir payı (2–4 eşya ya da bir para biriminin tamamı), çekirdek olmayan bir bütçede kalıcı %12–25'lik kesinti, ya da fazladan alınan gücün ~%80–100'ü.

### Karışım: bedelli ve bedelsiz yan yana, ama hep bir çıkış var

| Model | Oyun | Nasıl çalışıyor | Bedelsiz seçenek garantisi |
|---|---|---|---|
| Aynı yuvada karışık | Slay the Spire boss emanetleri; Brotato dükkânı | Bedelli ve bedelsiz yan yana; Slay the Spire'da 3'lü teklifin hepsinin bedelli gelme olasılığı ~%17 [hesap] | Yok |
| Tek bedelli yuva | Neow | 4 yuva: 2 bedelsiz küçük ödül, 1 bedelli büyük ödül, 1 kumar | Var (yapısal) |
| Ayrı kapı | Isaac şeytan/melek odası; Hades Chaos kapısı (Hades II'de iki kapı arası en az 13 oda); Dead Cells lanetli sandık (%5, lanetli biyomda %15) | Ana ödül bedelsiz kalıyor, bedelli olan isteğe bağlı bir sapma | Var (ana yol) |
| Ayrı kategori ve takvim | CloverPit telefonu | Normal çağrılar hep olumlu; kırmızı çağrılar daha güçlü ama yan etkili ve Deadline 3 ve 7'de garanti | Ayrı kategori |
| Geç aşamada yoğunlaşan | DRG:S (Unstable yalnız seviye 18); Slay the Spire 2 (Act 2–3 Ancients daha sert) | Bedel oyuncu yapısını okuyabildiğinde geliyor | — |
| Her zaman geçilebilir | Balatro paketleri, LBAL, ATS sunağında "hepsini reddet" | Atlamak her zaman serbest | Atlama |

Kaynaklar: ([Relics](https://slaythespire.wiki.gg/wiki/Relics)), ([Neow](https://slaythespire.wiki.gg/wiki/Neow)), ([Sportskeeda](https://www.sportskeeda.com/esports/what-chaos-gates-hades-2)) [özet], ([Curse](https://deadcells.wiki.gg/wiki/Curse)), ([Phone](https://cloverpit.wiki.gg/wiki/Phone)), ([Forsaken Altar](https://wiki.hoodedhorse.com/Against_the_Storm/Forsaken_Altar)) [özet].

Mega Crit Slay the Spire 2 olaylarında "hiçbir şey yapmadan geç" seçeneğini bilerek azaltıyor ([PCGamesN](https://www.pcgamesn.com/slay-the-spire-2/events-redesign)) [doğrulandı]. Yani en büyük örnek bile her teklifte bedelsiz seçenek garanti etmiyor. **[çıkarım]** ERIGONE'nin "her teklifte en az bir bedelsiz seçenek" kuralı, Slay the Spire'dan sıkı, Neow'a yakın ve savunulabilir. 50 round'luk bir run'da ~15 teklif var; bedelsiz seçeneği olmayan bir teklif zorunlu vergi gibi hissettirir.

**[proje]** ERIGONE'de bu kuralın ne kadar çalışacağı ölçülebilir. Hayatta kalan bir run, R23–R50 arasında 9 güçlü aşama teklifi görüyor (R23, 26, 30, 33, 36, 40, 43, 46, 50). Bu tekliflerin %24'ünde 1, %56'sında 2, %20'sinde 3 Güçlü ödül var. Kalan yuvalar alt havuzlardan dolduğu için zaten bedelsiz. Garanti yalnız "üçü de Güçlü" tekliflerde devreye girer (4. bölüm).

### Süre: kalıcı ödüle yapısal bedel, kısa bedele sert bedel

| Biçim | Örnek | Süre neyle ölçülüyor | Ne için kullanılıyor |
|---|---|---|---|
| Kalıcı bedel, kalıcı kazanç | Slay the Spire boss emanetleri, RoR2 lunar, DRG:S Unstable, Isaac'in melek kilidi | Run sonuna kadar | Yapıyı tanımlayan büyük güç |
| Süreli bedel, kalıcı kazanç | Hades Chaos | Karşılaşma sayısı (Hades II'de 2–5) | "Önce öde, sonra saf güç"; rehberler kolay odalar kalmışken almayı öneriyor |
| Süreli bedel, anlık kazanç | Dead Cells lanetli sandık (10 öldürme boyunca tek vuruşta ölüm); Brotato Celery Tea (yalnız sonraki dalga) | Oyuncu eylemi | Sert ama sınırlı risk |
| Süreli kazanç | Slay the Spire 2 Wax Relics (3 savaşta bir eriyor); Balatro Gros Michel (~6 round), Ice Cream (20 el) | Savaş, round, el | Ucuz, erken güç |
| Tek seferlik vergi | Neow; ATS stok silme; Balatro Wraith | Bir kez | Hazırlanabilen anlaşma |
| Tekrarda tırmanan | Balatro Ectoplasm (1, 2, 3…); CloverPit Exotic Matter (her tetikte borç ×2) | Kullanım sayısı | Aynı anlaşmayı yığmayı frenlemek |
| Ertelenmiş kazanç | Loop Hero Vampire Mansion: 3 tur bozuk köy, sonra kalıcı Count's Lands | Tur | "Şimdi pahalı, sonra güçlü"; bir kez oluşunca geri dönmüyor |

Kaynaklar: ([GameSpot](https://www.GameSpot.com/articles/hades-2-chaos-boons-guide/1100-6523316/)) [özet], ([Switchblade](https://www.switchbladegaming.com/hades-2/chaos-gates-guide/)) [özet], ([Curse](https://deadcells.wiki.gg/wiki/Curse)), ([Items](https://brotato.wiki.spellsandguns.com/Items)), ([PCGamesN](https://www.pcgamesn.com/slay-the-spire-2/ancients)), ([Gros Michel](https://balatrowiki.org/w/Gros_Michel)), ([Ice Cream](https://balatrowiki.org/w/Ice_Cream)), ([Lucky Charms](https://cloverpit.wiki.gg/wiki/Lucky_Charms)), ([MagicGameWorld](https://www.magicgameworld.com/loop-hero-tile-combinations-resources-guide/)).

**[çıkarım]** Süreli bedeller kalıcılardan **daha sert** olabiliyor, çünkü süre onları sınırlıyor. Hades'te lanet +%20–50, Dead Cells'te tek vuruşta ölüm. Süre hep **oyunun kendi biriminde** (karşılaşma, öldürme, dönem) sayılıyor, saniyeyle değil. Böylece süreyi oyuncunun oyunu kısaltıyor. Kalıcı bir bedelin ağırlığı ise alındığı ana bağlı. **[proje] [hesap]** ERIGONE'de R23'te alınan kalıcı bir bedel sonraki 8 güçlü teklifi etkiliyor; R43'te alınan yalnız 2'sini.

### Dışlama: ikili etiket neredeyse hiç yok

| Yapı | Oyun ve sayı | Ne yapıyor | Risk ve tepki |
|---|---|---|---|
| N'den 1 seç | Slay the Spire 3'ten 1 boss emaneti; Neow 4'ten 1; ATS 4'ten 1 köşe taşı (Prestige 13'te 2'den 1); Stormforged 3'ten 1; Islanders 2'den 1 paket | Seçilmeyen o adımda gider; sahip olunana dokunmaz | Iki seçenek de tahtaya uymazsa "işe yaramaz paket" şikâyeti |
| Tutma tavanı | ATS yerleşim başına en çok 3 Stormforged; Silent Dominion'da en çok 3 yıllık köşe taşı (fazlasında oyuncu hangisini sileceğini seçiyor); Thronefall 1 → 2 → 3 perk yuvası | Kaç güçlü parçanın yan yana durabileceğini sınırlıyor | Ayrı bir tepki verisi yok |
| Şeytan/melek yol kilidi | Isaac: canla ödenen anlaşma melek odalarını run boyunca kapatıyor; Repentance'ta ilk şeytan odasını geçen bir sonrakinde melek odası garanti alıyor | İlk seçim run'ın kimliğini söylüyor | Oyuncular melek odasını "bedelsiz seçenek" diye anıyor |
| Kategori kilidi | CloverPit: kırmızı çağrı Sacred Mode'u kapatıyor | Görünür bir yol seçimi, renkle işaretli | — |
| Karşıt değiştiriciler | Thronefall Commander Mode (ordu ×1,45, kahraman ×0,4) ↔ Warrior Mode (kahraman ×2,6'ya kadar, ordu ×0,6); ikisini birden almak yasak değil | Bedel yalnız bir yapı ekseninde ucuz, kimlik oradan doğuyor | Glass Cannon bir haritada çok iyi, başka modda işe yaramaz |
| Başka yatırıma vergi | DRG:S The Favourite (diğer silahlar −%20) | Tek silaha yatırıma itiyor | — |
| Kit takası | BALL x PIT Ballbearer ↔ Hoary Hoarder | Run başında bir yuva türünden vazgeçmek | Run'dan önce seçildiği için kabul görüyor |
| Kendini iptal eden çift yasağı | Neow: "2 kart çıkar" hiç "lanet al"la, "250 altın" hiç "bütün altını kaybet"le eşleşmez | Kazanç kendi zıt bedeliyle eşleşmiyor | — |

Kaynaklar: ([Relics](https://slaythespire.wiki.gg/wiki/Relics)), ([Neow](https://slaythespire.wiki.gg/wiki/Neow)), ([Stormforged](https://wiki.hoodedhorse.com/Against_the_Storm/Stormforged_Cornerstones)) [özet], ([World Map modifiers](https://wiki.hoodedhorse.com/Against_the_Storm/World_Map_modifiers)) [özet], ([Fandom Difficulty](https://against-the-storm.fandom.com/wiki/Difficulty)) [özet], ([Islanders](https://en.wikipedia.org/wiki/Islanders_(video_game))) [doğrulandı], ([Devil Room](https://bindingofisaacrebirth.wiki.gg/wiki/Devil_Room)), ([Phone](https://cloverpit.wiki.gg/wiki/Phone)), ([Leveling](https://throne-fall.github.io/about/leveling.html)), ([Overclocks](https://deeprockgalactic.wiki.gg/wiki/Survivor:Overclocks)), ([Dexerto](https://www.dexerto.com/wikis/ball-x-pit/best-the-ballbearer-build/)) [özet].

**[çıkarım]** Yerleşim oyunlarının hiçbiri ödüller arasında açık "A, B'yi kapatır" etiketlerine dayanmıyor. Dışlama üç yoldan geliyor: N'den 1 seçim, tutma tavanı ve **karşıt eksenler**. Yani her bedel yalnız bir yapı ekseninde ucuz olunca dışlama kendiliğinden doğuyor. Islanders: New Shores'taki bir uyarı da önemli: seçeneklerden biri herkes için açıkça daha iyiyse ("Level Up") dışlama kimlik yaratmıyor, yalnız seçeneği siliyor ([Turn Based Lovers](https://turnbasedlovers.com/review/islanders-new-shores-impressions/)) [doğrulandı].

### Sunum: aynı cümle, kesin fiil, sayaç

| Kural | Oyunlarda | Kaynak |
|---|---|---|
| Bedel kazançla aynı kartta, aynı cümlede | Slay the Spire emanet metinleri; Neow'da "kaybet X, kazan Y" tek satır; Balatro Spectral metinleri; ATS köşe taşı açıklaması | ([Relics List](https://slaythespire.wiki.gg/wiki/Relics_List)), ([Spectral Cards](https://balatrowiki.org/w/Spectral_Cards)) |
| Kısa, kesin fiil | "artık", "hiç", "bütün"; oyuncular bunu harfiyen okuyor | ([Relics List](https://slaythespire.wiki.gg/wiki/Relics_List)) |
| Renk ya da işaret kanalı | Brotato: kazanç yeşil, bedel kırmızı, nötr beyaz; DRG:S "−" satırları ve Unstable ikonu; RoR2 lunar çerçevesi | ([Curse](https://brotato.wiki.spellsandguns.com/Curse)), ([Overclocks](https://deeprockgalactic.wiki.gg/wiki/Survivor:Overclocks)), ([Items](https://riskofrain2.wiki.gg/wiki/Items)) |
| Bedelli kategori ayrı işaretli | CloverPit kırmızı çağrı; Slay the Spire 2 Ancient'ı lezzet metniyle | ([Phone](https://cloverpit.wiki.gg/wiki/Phone)), ([PCGamesN](https://www.pcgamesn.com/slay-the-spire-2/ancients)) |
| Süreli bedelde sayaç | Balatro Perishable'da kalan round; Hades Chaos'ta karşılaşma sayısı; Dead Cells'te lanet puanı; Monster Train'de "sonraki savaş ne kadar tehlikeli" göstergesi | ([Stickers](https://balatrowiki.org/w/Stickers)), ([Curse](https://deadcells.wiki.gg/wiki/Curse)), ([Sprites & Dice](https://spritesanddice.com/reviews/monster-train-last-divinity-dlc-review/)) [özet] |
| Duruma göre değişen metin | Balatro Ankh'ın ek koşul cümlesi yalnız ilgili joker varsa görünüyor | ([Ankh](https://balatrowiki.org/w/Ankh)) |
| Bütün etkilerin özeti | ATS 1.7'de "Global Effects" sekmesi | ([GOG changelog](https://gog.com/forum/against_the_storm/updates_and_changelogs/page1)) [özet] |
| Geri alma yok, hafifletme aracı var | Balatro Eternal jokerler Madness'tan etkilenmiyor; CloverPit Holy Bible 666'yı bir kez durduruyor | ([Madness](https://balatrowiki.org/w/Madness)), ([Lucky Charms](https://cloverpit.wiki.gg/wiki/Lucky_Charms)) |

Teori de aynı yönde. Rosewater'a göre bir dezavantaj ancak oyuncu onu aşmanın yolunu görüp isteyerek kabul ederse eğlenceli; dayatılan dezavantaj neredeyse her zaman kötü bir deneyim ([Design 103](https://magic.wizards.com/en/news/making-magic/design-103-2006-11-06)) [doğrulandı]. Nielsen Norman Group onay diyaloglarını yalnız ciddi ve geri alınamaz sonuçlara ayırmayı öneriyor; sık diyalog alışkanlıkla geçiliyor ([NN/g](https://www.nngroup.com/articles/confirmation-dialog/)) [özet]. Sid Meier'in testçileri aynı oranı (2:1 ile 20:10) büyük sayılarla görünce kaybı haksızlık saydı ([Game Informer](https://gameinformer.com/b/news/archive/2010/03/12/sid-meier-gamers-arent-logical)) [doğrulandı]. **[çıkarım]** Bunun dersi: kazanç ve bedel aynı ölçekte yazılmalı.

### Sevilen ve nefret edilen: bedeli kim kontrol ediyor

| | Örnekler | Ortak neden |
|---|---|---|
| **Sevilen ya da saygı gören** | Gros Michel ve Ice Cream erken oyunda neredeyse zorunlu; Hieroglyph "run'a göre seçim"; Hex/Ankh tek joker run'ı taşıyorsa; Sozu en kolay enerji emaneti; Coffee Dripper güçlü destede; Busted Crown deste hazır olunca; Shaped Glass; LBAL Lucky Capsule ve Void Stone; ATS stok silen köşe taşları (5'te 2–4); Monster Train Pact Shards ("düşman güçleniyor ama ben de"); Deserted Caravans bazı oyuncuların en tatmin edici zaferi | Bedelin büyüklüğünü oyuncunun kontrol ettiği bir durum belirliyor (elindeki para, sahip olunan jokerler, yapının bir ekseni kullanıp kullanmadığı). Oyuncu bedeli küçültmek için hazırlanabiliyor. Bedel yapının kullanmadığı bir eksene düşüyor. Süreli bedelin sonu görünüyor |
| **Nefret edilen ya da tartışmalı** | Balatro Rental/Perishable çıkartmaları ("daha zor değil, daha sinir bozucu"); Runic Dome (düşman niyetleri gizli) ve Ectoplasm (altın) "en kötü boss emanetleri" arasında; Shattered Mirror ve Hex of Emptiness (düz kazanç için seçim kaybı); ATS vatandaş kaybettiren köşe taşları (5'te 1); Monster Train 2 Corruption "haksız"; Ballionaire'de üst üste binen zorluklar "anında yeniden başla"; Brotato Curse azaltılamıyor; Holy Bible (küçük kazanç + kendini atma) | Bedel dayatılıyor ya da rastgele bir eşyaya biniyor. Her yapının ihtiyaç duyduğu bir kaynağı vuruyor (altın, bilgi, seçim). Karşı hamlesi görünmüyor. Her round düz miktarda kesiliyor ve bu miktar ekonomi büyüyünce anlamını yitiriyor (geç oyunda $5 hiçbir şey değiştirmiyor) |

Kaynaklar: ([Gros Michel](https://balatrowiki.org/w/Gros_Michel)), ([Ice Cream](https://balatrowiki.org/w/Ice_Cream)), ([Steam: Hieroglyph](https://steamcommunity.com/app/2379780/discussions/0/604149771486109542)) [topluluk], ([games.gg](https://games.gg/balatro/guides/balatro-spectral-cards-guide/)) [hayran], ([Steam: StS emanetleri 1](https://steamcommunity.com/app/646570/discussions/0/1743356517522351525)), ([Steam: StS emanetleri 2](https://steamcommunity.com/app/646570/discussions/0/1640913421075645135)) [topluluk, özet], ([Fandom: Busted Crown](https://slay-the-spire.fandom.com/wiki/Busted_Crown)) [özet], ([Gamepretty](https://gamepretty.com/luck-be-a-landlord-symbol-item-guide/)), ([Steam: ATS köşe taşları](https://steamcommunity.com/app/1336490/discussions/0/3711559379112561572)) [topluluk], ([Steam: Pact Shards](https://steamcommunity.com/app/1102190/discussions/0/595139065567850760)) [topluluk, özet], ([Steam: Balatro stake'leri](https://steamcommunity.com/app/2379780/discussions/0/4334231676647966765)) [topluluk], ([Steam: çıkartmalar](https://steamcommunity.com/app/2379780/discussions/0/4345491945914345779)) [topluluk], ([GamerBlurb](https://gamerblurb.com/articles/monster-train-2-corruption-explained)) [doğrulandı].

Tasarımcıların davranışı da aynı çizgide. Balatro 1.0.1 yamasında üç değişiklik yaptı. Gold Stake'in **dayatılan** −1 el boyu cezasını kaldırdı, ama seçilen Spectral kartlarındaki el boyu bedellerini korudu. Gros Michel'in ömrünü 1/4'ten 1/6'ya uzattı. Madness'ı boss blind'lardan muaf tuttu ([Shacknews](https://shacknews.com/article/139415/balatro-update-101c-patch-notes)) [doğrulandı]. Ectoplasm'ın bedeli ise kullanım başına tırmanacak biçimde değiştirildi ([Ectoplasm](https://balatrowiki.org/w/Ectoplasm)) [hayran]. TrampolineTales, LBAL'da kendini yok eden sembollere "saklamak için bir neden" ekledi ([blog](https://blog.trampolinetales.com/the-big-buffs-update-preview/)) [doğrulandı]. Thronefall'un tasarımcısı oyuncuların ellerinden bir şey alınmasını sevmediğini açıkça söylüyor ([Game Developer](https://gamedeveloper.com/design/mastering-minimalism-and-layering-complexity-with-strategy-game-thronefall)) [doğrulandı]. Rosewater'ın odak testlerinde de oyuncular, stratejik olarak neredeyse önemsiz bir kayıpta bile kartları elden gidince yok edilmiş gibi kötü hissetti ([Psychological Reactions](https://magic.wizards.com/en/news/making-magic/psychological-reactions)) [doğrulandı]. **[çıkarım]** Ortak kural: **seçilen bedel kalıyor, dayatılan bedel gidiyor. Fazla sert zamanlayıcı yumuşatılıyor. Tekrarlanan anlaşma pahalanıyor.**

## Bedeli yarıya göre değil, bedelsiz seçeneğe göre biç

### Kural: teklif en iyi seçeneği kadar değerlidir

Schreiber'in seçim kuralına göre bir teklif, içindeki en iyi seçenek kadar değerlidir; oyuncu onu alır ([Game Balance Concepts](https://gamebalanceconcepts.wordpress.com/2010/07/21/level-3-transitive-mechanics-and-cost-curves/)) [doğrulandı]. Bedelli ödül havada değil, aynı teklifteki bedelsiz seçenekle yarışır. Maliyet eğrisine uygun fiyat bu yüzden şudur: bedel, bedelsiz seçeneğin **üstünde kalan** kazancı götürür. Neow'un 2–2,5 kat kuralı ve Overload'un ~%80–100'lük fiyatı aynı şeyi söylüyor. **[öneri]** ERIGONE için kural:

> **Ortalama bedel C ≈ G − k·F, k = 1,0–1,2**
> G: bedelli ödülün brüt kazancı (bedel kapalıyken), F: aynı aşamadaki tipik bedelsiz ödülün kazancı; ikisi de M biriminde.
> Bedelin kazanca oranı: r = C ÷ G = 1 − k·F ÷ G.

k = 1,2 seçilirse bedelli ödülün neti bedelsizinkinden biraz yüksek kalır. Bu pay, aşağıda anlatılan kayıptan kaçınmanın bir kısmını karşılar.

| G ÷ F | r (k = 1,0) | r (k = 1,2) | Anlamı |
|---|---|---|---|
| 1,0 | 0 | < 0 | **Bedel konmaz.** Ödül bedelsizden güçlü değil; önce güçlendirilmeli |
| 1,5 | 0,33 | 0,20 | Hafif bedel |
| 2,0 | 0,50 | 0,40 | "Yarı" kuralı yalnız burada tutuyor |
| 2,5 | 0,60 | 0,52 | Ağır bedel |
| 3,0 | 0,67 | 0,60 | Çok ağır; çoğu zaman G'yi küçültmek daha iyi |

Kaynak: [hesap]. Ortalama yetmez; bedel yapıya göre **yayılmalı** [öneri]. Bedeli ucuz ödeyen "uyan yapı" net ≥ 1,5·F almalı. En az bir yapının neti F'nin altında kalmalı; yoksa bedel sahtedir. Hiçbir yapıda C > G olmamalı; olursa kart bunu açıkça göstermeli, yoksa ödül o yapı için tuzaktır. Hopoo'nun lunar eşyalar için "duruma ve oyun tarzına bağlı" sözü bu yayılımın tasarımcı tarafındaki karşılığı ([PC Gamer](https://www.pcgamer.com/we-finally-get-our-first-look-at-risk-of-rain-2)) [özet].

### ERIGONE'nin F'si ve G'si: stat ödülleri iki kat, 3.8 ödülleri bir kattan az

**[proje]** Kol kapatma ölçümü (hedefsiz, kol başına 8 run, aynı tohumlar) ödüllerin bugünkü ağırlığını veriyor. Değerler M birimindedir, yani her şey açıkken kol kapalıya göre kaç ikilenme kazanıldığını gösterir.

| Kol | R1–10 | R11–25 | R26–40 | R41–50 | Okuma |
|---|---|---|---|---|---|
| Bütün Sınama ödülleri | 0,20 | 2,24 | 4,55 | 6,67 | Ortada ×5, geçte ×23, sonda ×100: ödüller büyük bir güç kaynağı |
| Bölüm 3.8 geç ödülleri | 0,00 | −0,09 | −0,27 | −0,10 | Bot bunların yerine stat ödülü aldığında daha güçlü: bu ödüller bugün **zayıf** |
| Hasar ailesi | 0,59 | 3,48 | 6,29 | 6,98 | Bitki canı büyüdüğü için "olmazsa olmaz" kol; payı abartılı görünür |
| Hareket (hız + alan) | 0,12 | 2,32 | 4,16 | 4,69 | Denge için dokunulmaz |
| Saksı boyu kilitleri (1×3/2×2/2×3 yok) | −0,02 | 1,84 | 3,73 | 3,91 | Büyük saksılar ortada ×3,6, geçte ×13–15 |
| Küçük kollar | | | | | Enerji 0,23–0,36; Hasat Rekoru en çok 0,79; rezonans yerleşimi 0,21–0,24; davranış 0,43–0,51 (orta / geç); nadirlik ≤ 0,33; üretim en çok 0,84 |

Kaynak: `Docs/KirilmaOlcer/kol.md`. Kol payları toplanmaz (çarpımsal etkileşim) ve kol başına yalnız 8 run var.

**[hesap]** R25'e kadar 7, R40'a kadar 12, R50'ye kadar 15 ödül alınıyor. Ödül başına ortalama değer bu yüzden kabaca 0,32 / 0,38 / 0,44 M. Bu bir **üst sınır**: olmazsa olmaz kollar ve çarpımsal etkileşim kapatma değerini şişiriyor. Güçlü aşamada tipik bir bedelsiz ödül için **F ≈ 0,2–0,4 M** iyi bir başlangıç varsayımı. Stat ödüllerinin teorik üst sınırları da hesaplanabilir. Bunlar puan stata tam orantılı büyürse geçerli. Gerçekte daha küçükler; örneğin sıradan bitki R18'den sonra zaten tek vuruşta ölüyor [proje].

| Güçlü ödül | Etki | G üst sınırı (M) | Erken bedelsiz kardeşi | Kardeşin üst sınırı (M) | G ÷ F |
|---|---|---|---|---|---|
| Dev Tırpan | Doğrudan hasar ×1,6 | 0,68 | Keskin Bıçak ×1,25 | 0,32 | ~2,1 |
| Çevik Bilek | Saldırı aralığı ×0,7, yani vuruş ×1,43 | 0,51 | Hızlı Bilek ×0,85, yani vuruş ×1,18 | 0,23 | ~2,2 |
| Geniş Savuruş | Yarıçap ×1,32, yani alan ×1,74 | 0,80 (yığın başına) | Yok (yarıçap yalnız ağaçta) | — | ~2–2,5 (F = 0,3–0,4 varsayımıyla) |
| Bölüm 3.8 mekanik ödülleri | Çeşitli | Toplam katkı bugün negatif | Stat ödülleri | — | ≤ 1 |

**[çıkarım]** ERIGONE'de "yarı" kuralının doğru olduğu yer zaten var: üç stat ödülü, Neow'daki gibi **bedelsiz kardeşlerinin yaklaşık iki katı**. Bedeli bunlar taşımalı. Bölüm 3.8 ödüllerinde ise G ≤ F. Kural bu durumda bedeli sıfır çıkarıyor. Onlara bedel eklemek "hiç alınmayan ödül" üretir; önce güçlendirilmeleri gerekir.

### Çalışılmış örnek: Dev Tırpan, karşı eksen bedeliyle

Varsayımlar [hesap] [öneri]: R26 teklifi, aynı teklifteki bedelsiz seçenek F = 0,25 M (Keskin Bıçak'ın 0,32'lik üst sınırının altında, çünkü bazı öldürmeler zaten tek vuruşta). Bedel ilk denemede "davranış hasarı ×0,8", yani davranışın bütün puanı taşıdığı yapıda en çok log2(1/0,8) = 0,32 M. G ve C değerleri ölçüm değil, kuralın nasıl uygulanacağını gösteren tahminler.

| Yapı | G (bedel kapalı) | C (davranış ×0,8) | Net | Net ÷ F | Ölçüt |
|---|---|---|---|---|---|
| Doğrudan (Hasar-alan, Hasat Ritmi) | 0,55 | 0,05 | 0,50 | 2,0 | Uyan yapı ≥ 1,5·F: geçti |
| Karışık | 0,45 | 0,16 | 0,29 | 1,16 | Ortada: geçti |
| Davranış (patlama, elektrik) | 0,30 | 0,32 | −0,02 | < 0 | **C > G: tuzak** |
| Ortalama | 0,43 | 0,18 | 0,26 | 1,04 | Kural C ≈ 0,43 − (0,25…0,30) = 0,13–0,18: sınırda |

Ölçüt tuzağı yakalıyor. Bedel ×0,85'e inince davranış yapısının bedeli ~0,23, karışığın ~0,12, doğrudanın ~0,04 olur. Ortalama C ≈ 0,13, ortalama net ≈ 0,30 ≈ 1,2·F. Davranış yapısının neti +0,07: F'nin altında ama negatif değil. **Yayılım istenen biçime gelir:** doğrudan yapı için cazip, davranış yapısı için kötü ama tuzak değil. "Yarı" kuralı aynı örnekte C ≈ 0,22 verirdi. Ortalama net 0,21 ile bedelsiz seçeneğin altında kalırdı ve bot ödülü hemen hiç almazdı.

### Kayıptan kaçınma: aynı bedel iki kat ağır görünür

Kayıplar eşit kazançlardan ağır basıyor. 150 makaledeki 607 tahminin meta-analizinde ortalama λ 1,8–2,1 ([Brown ve ark., JEL 2024](https://www.aeaweb.org/doi/10.1257/jel.20221698)) [akademik]. Riskli kumar seçimlerinde bu değer ~1,31 ([Walasek ve ark.](https://wrap.warwick.ac.uk/185745)) [akademik, özet]. Sahip olunan şey, sahip olunmayan eşdeğerinden ~2–2,5 kat değerli bulunuyor (kupa deneyi) ([Kahneman, Knetsch ve Thaler 1990](https://web.mit.edu/curhan/www/docs/Articles/15341_Readings/Behavioral_Decision_Theory/Kahneman_et_al_1990_Experimental_tests.pdf)) [akademik]. Bu fark piyasa deneyimiyle küçülüyor ([Wikipedia: Endowment effect](https://en.wikipedia.org/wiki/Endowment_effect)) [özet]. Çerçeve sonucu değiştiriyor. World of Warcraft'ın erken dinlenme sisteminde uzun oynayana XP cezası veriliyordu ve oyuncular bundan nefret etti. Matematiği aynı bırakıp "bonus" diye yeniden çerçevelemek sorunu çözdü ([Psychology of Games](https://www.psychologyofgames.com/2010/03/framing-and-world-of-warcrafts-rest-system/)) [doğrulandı].

**[hesap]** Bedel ayrı bir kayıp gibi okunursa algılanan net ≈ G − λ·C olur.

| r = C ÷ G | Nesnel net | Algılanan (λ = 1,3) | Algılanan (λ = 2,0) |
|---|---|---|---|
| 0,25 | 0,75 G | 0,68 G | 0,50 G |
| 0,33 | 0,67 G | 0,57 G | 0,33 G |
| 0,50 | 0,50 G | 0,35 G | ≈ 0 |

G = 2F ve r = 0,5 iken nesnel net tam F'ye eşit, ama λ = 2 olan bir oyuncu bunu sıfır görür. Çalışılmış örnekteki karışık yapı (×0,85) λ = 2'de 0,45 − 0,24 = 0,21 algılar, yani F'nin altında. λ = 1,3'te ise 0,29 algılar, F'nin üstünde. **[öneri]** Fiyatı algıya göre değil, botun ölçtüğü nesnel değere göre koy. Algıya göre fiyatlanan ödül deneyimli oyuncu için her zaman alınan ödüle dönüşür. Bunun yerine **sunumla λ'yı 1'e yaklaştır** (6. bölüm). Bunun yolları: bedeli sahip olunmayan şeye koymak, koşul diliyle yazmak, kazançla aynı kartta göstermek ve run sonunda gerçekleşen bedeli göstermek. Bot ile insan alınma oranı arasındaki fark, sunumun ne kadar zarar verdiğini doğrudan ölçer (7. bölüm).

### Tavanlar ve zaman ağırlığı

| Bedel türü | Ortalama r | Büyüklük sınırı | Dayanak |
|---|---|---|---|
| Sahip olunan statta kaçınılmaz ceza | ≤ 0,3 | Statın en çok %20–30'u (×0,85 tercih, ×0,7 alt sınır) | Neow'un hasar bedeli canın ~%30'u; Isaac'te 2 kalp %33; Hieroglyph −%25; λ en yüksek burada ([Neow](https://slaythespire.wiki.gg/wiki/Neow), [Devil Room](https://bindingofisaacrebirth.wiki.gg/wiki/Devil_Room)) |
| Gelecek kilidi, koşul, kaçınılabilir bedel | 0,4–0,6 | Yalnız gelecek alımlar; yapıya göre yayılım şart | Slay the Spire servis kilitleri; Schreiber'in eğrisi |
| Süreli bedel | Run boyu toplam ΔM ile | 1–2 dönem; aynı tür üst üste binmez, süre yenilenir | Hades Chaos 2–5 karşılaşma; Busted Crown'ın −2'si en çok tartışılan uç ([Fandom](https://slay-the-spire.fandom.com/wiki/Busted_Crown)) [özet] |
| Hedef (Sınama) | Ölçülür | Tek Sınama ×1,25 (0,32 M); Sınama Ölçeri en çok +%50 (0,58 M); **normal kotaya asla** | Philosopher's Stone, Celery Tea; protokolün "kota tek başına büyütülmez" kuralı (`Docs/Denge-Protokolu.md`) |
| Seçim | Ölçülür | Süreli −1 (3 → 2) en fazla; 3 → 1 yok | Busted Crown −%67, mod onu −1'e indiriyor |
| **Asla** | — | Hareket statları (saldırı aralığı, yarıçap, saldırı duraklaması); sahip olunan saksı ya da karo; bilgi saklama; tek başına run'ı bitiren bedel | Runic Dome, Heartlink Demon, ATS'de vatandaş kaybı ([Kinstler](https://www.gamedeveloper.com/design/card-games-no-gain-from-pain-part-1)) |

**[hesap]** Kalıcı ve süreli bedel aynı sayıyla karşılaştırılamaz. 2 round süren −0,5 M'lik bir düşüş toplamda ~1 M·round eder. Kalan ~25 round boyunca kalıcı −0,1 M ise ~2,5 M·round eder. Bot ikisini de raporlamalı. Kalıcı bir bedelin ağırlığı alındığı round'a da bağlı. Bunu değerle ölçeklemek yerine **teklif penceresiyle** çözmek daha basit [öneri]. Örneğin kart seçimi bedeli taşıyan ödül yalnız R22–R36'da, saksı kilidi taşıyan ödül yalnız R22–R40'ta sunulur.

**[proje] [çıkarım] Önemli uyarı:** Bugünkü eğride hayatta kalanlar R18'den sonra kotanın 2–4 katında oynuyor (M ≈ 1–2). Bu payla tek seferlik ×1,25'lik bir Sınama hedefi (0,32 M) güçlü yapılara neredeyse hiç dokunmaz. Geç oyunda seviye kartları da kart başına %0,02–0,1 değerinde (`Docs/Kirilma-Tasarimi.md` 5.1). Yani **bugün** hedef ve kart bedelleri güçlü yapılar için bedava sayılır. Tasarım belgesindeki ilk adım (seçimsiz büyümeyi geri almak) uygulanınca P50 payı 0…+0,3'e iner. O zaman aynı ×1,25 payın tamamını yiyebilir. Bu yüzden **altyapı şimdi kurulmalı, bedel büyüklükleri ise eğri düzeltildikten sonra ölçülerek konmalı.**

## On bedel türü: akıllıca hissettirenden ceza gibi gelene

Sıralama bizim çıkarımımız [çıkarım]. Dayanağı şu üç kanıt: 1. bölümdeki tepki kanıtı (bedeli kim kontrol ediyor), kayıptan kaçınma (sahip olunana dokunan bedel en ağır görünür) ve yerleşim oyunlarında her kilidin yalnız geleceğe uygulanması. Islanders'ta yerleşen bina sökülmüyor, Loop Hero'da Count's Lands geri dönmüyor, Dorfromantik'te başarısız görev parçası kullanılmaya devam ediyor, ATS'nin seçim kesintileri yalnız teklifleri küçültüyor ([Islanders](https://en.wikipedia.org/wiki/Islanders_(video_game)), [MagicGameWorld](https://www.magicgameworld.com/loop-hero-tile-combinations-resources-guide/), [itemlevel](https://itemlevel.net/dorfromantik-all-about-quests-guide/), [Fandom Difficulty](https://against-the-storm.fandom.com/wiki/Difficulty)).

| Sıra | Bedel türü | Örnek oyun | Kalıcı / süreli | Ne zaman kullanılır | Risk | Yalnız gelecek mi |
|---|---|---|---|---|---|---|
| 1 | Bir karo ailesi kart havuzundan çıkar | CloverPit yasak tılsımları, Isaac yol kilidi, Thronefall pakt | Kalıcı | Yol bildiren davranış ödüllerinde | Saf yol yapısı için bedel sıfır, hatta havuz incelip **güçlenebilir**. CloverPit'te yasaklar fayda gibi kullanılıyor, düşük değerli sembolleri yarılamak da bedel kılığında bir fayda | Evet: sahip olunan karolar kalır |
| 2 | Gelecek saksı boyu kilidi (2×3) | Coffee Dripper, Sozu, Fusion Hammer; ATS Deserted Caravans; Thronefall pakt | Kalıcı | Büyük stat kazancında, R22–R40 | Büyük saksıya sahip olmadan alınırsa tuzak, genişlemeden sonra alınırsa bedava | **Zorunlu** |
| 3 | Süreli seviye seçimi −1 (1–2 dönem) | Hades Chaos + Approval Process; LBAL Lucky Capsule | Süreli | Anlık büyük kazançta, R22–R36 | Geç oyunda kart değeri düşük, bedel sahteleşir; Bol Seçenek'le aklanır | Gelecek seviyeler |
| 4 | Sonraki Sınama hedefi ×1,25 (tek Sınama) | Philosopher's Stone, Celery Tea, CloverPit +%5 borç | Süreli | Kurulması zaman alan yapıda | Bugünkü eğride güçlülere bedava (yalnız kazananı daha da kazandırır); kıl payı yapıda run'ı bitirebilir | Gelecek hedef |
| 5 | Sonraki Sınama ödülünde 3 → 2 seçenek | Busted Crown'ın hafif sürümü, ATS P13 | Tek seferlik | G'si F'ye yakın ödülde | Çok hafif: beklenen en iyi seçenek −%11, belirli parça arayanın görme şansı −%30 | Gelecek teklif |
| 6 | Saksı fiyatı ×1,3 | Hades Convenience Fee (+%40), RoR2 Longstanding Solitude (+%50), CloverPit Fraud | Kalıcı | Yayılmaya dayalı yapılarda (yedek) | Tüccar çiftçisiyle etkileşir; her alımda "vergi" hissi | Gelecek alımlar |
| 7 | Kapris olayları daha erken ya da sık | Loop Hero (tehlikeyi sen yerleştirirsin), Monster Train Pact Shards | Kalıcı ya da süreli | Yedek | En zayıf anda vurur (ATS oyuncuları); rastgele sayaçlar sevilmiyor (Ballionaire) | Gelecek olaylar |
| 8 | Karşı eksende hasar ×0,85 (doğrudan ↔ davranış) | RoR2 lunar, Thronefall Commander/Warrior, DRG:S The Favourite, bugünkü Bol Seçenek | Kalıcı | Yön bildiren stat ödülünde | Sahiplik + kayıp: λ en yüksek; ≤ %20–30 | Hayır (sahip olunan stat), bu yüzden tavanlı |
| 9 | Kalıcı seviye seçimi −1 (bugünkü Saksılara Güven) | LBAL Shattered Mirror ("ağır bedel"), Busted Crown erken | Kalıcı | Yalnız büyük **nitelik** kazancında | En sert değerlendirilen seçilen bedel; Rosewater'ın Odyssey dersi: oyuncu kart seçmeyi sever ([Twenty Lessons](https://magic.wizards.com/en/news/making-magic/twenty-years-twenty-lessons-part-1-2016-05-30)) | Gelecek seviyeler |
| 10 | Sınama Ölçeri (uyarlanabilir hedef, en çok +%50) | Monster Train Pact Shards (görünür gösterge), Brotato Curse ("azaltılamıyor" şikâyeti) | Kalıcı, R26+ | En fazla bir ödülde, eğri düzeltmesinden sonra | Güç kurmayı cezalandırır. Nubby's Number Factory'nin kotası pin değerlerini izliyor ([Steam](https://steamcommunity.com/app/3191030/discussions/0/506199789077103896)) [topluluk]; tasarım belgesi bunun oyuncuyu puan getirmeyen eksene ittiğini not ediyor | Gelecek hedef |

Kaynaklar (tablo): ([Lucky Charms](https://cloverpit.wiki.gg/wiki/Lucky_Charms)), ([Phone](https://cloverpit.wiki.gg/wiki/Phone)), ([Relics List](https://slaythespire.wiki.gg/wiki/Relics_List)), ([RPG Site](https://www.rpgsite.net/feature/10287-hades-pact-of-punishment-heat-modifiers-and-how-to-maximize-your-rewards)), ([Items](https://riskofrain2.wiki.gg/wiki/Items)), ([Gamepretty](https://gamepretty.com/luck-be-a-landlord-symbol-item-guide/)), ([Brotato Curse](https://brotato.wiki.spellsandguns.com/Curse)), ([Steam: Brotato](https://steamcommunity.com/app/1942280/discussions/0/4631483212915316142)) [topluluk, özet], ([Tribulations](https://ballionaire.wiki.gg/wiki/Tribulations)).

**Asla bedel olmayacaklar [Karar + öneri]:** hareket statları (saldırı aralığı, yarıçap ve saldırıyı duraklatan her şey), sahip olunan saksı ve karolar, bilgi saklama (karo düşüş önizlemesi, ÖNİZLEME ekranı, Sınama hedefi), tek başına run'ı bitiren bedel ve oyuncunun seçmediği rastgele bedel. Hareket kuralı başka oyunlarda evrensel değil: RoR2 (Stone Flux −%50 hareket hızı) ve Hades (Halting, atılma menzili) hareketi vergilendiriyor. Ama Runic Dome ve Velvet Choker'a gelen tepki, çekirdek kontrol kanalına dokunan bedelin en çok tartışılan bedel olduğunu gösteriyor. Riot da karşı hamle fazlası kitin hantal hissettirdiğini söylüyor ([Riot](https://www.leagueoflegends.com/en-us/news/dev/quick-gameplay-thoughts-may-14/)) [özet]. ERIGONE'nin kararı bu kanıtla tutarlı.

### "Kart seçimi götürmek" ERIGONE'de üç ayrı sayıya dokunabilir

**[proje]** ERIGONE'de "seçim" üç farklı sayıdır:
- **Seviye başına seçim hakkı:** bugün 3; Bol Seçenek +1, Saksılara Güven −1 (`RunPower.LevelChoices`, geçerli aralık 1–5).
- **Ekrandaki aday sayısı:** 3; seçim hakkından ayrı bir sayı.
- **Sınama teklifindeki kart sayısı:** 3; Gözü Kara çiftçisi +1, en çok 4 (`BossRewardManager`).

Bot run'ı ~109 seviye ve 327 kartla bitiriyor (`_final.csv`). Yani "seviye başına −1 seçim hakkı", o pencerede kartların üçte birini götürür. "3 → 2 aday" ise çok daha hafiftir. Değerler eşit dağılımlıysa beklenen en iyi seçenek 0,75'ten 0,667'ye iner (−%11). Belirli bir kartı arayan için (yuva başına %10 şans) görme olasılığı %27,1'den %19'a iner (−%30) [hesap].

Bedelin ağırlığı zamana da bağlı. **[proje]** Tarla R26 civarında doluyor. R35'ten sonra seviye kartları kart başına %0,02–0,1'lik taban kartlarına dönüyor (`Docs/Kirilma-Tasarimi.md` 5.1). Bölüm 3.7.7 ölçümünde XP yatırımı R50'ye kadar kendini geri ödemedi. Bot da bugün Bol Seçenek'i (193 teklif) ve Saksılara Güven'i (168 teklif) **hiç** seçmiyor. Botun seçimi değeri değil politikanın sabit tercih sırasını izliyor, ama sonuç aynı: bu iki bedel bugün ölçülmemiş. Busted Crown'ın deste hazır olunca bedava hâle gelmesi de aynı kalıbı gösteriyor ([Fandom](https://slay-the-spire.fandom.com/wiki/Busted_Crown)) [özet].

**[öneri]** Kart bedelleri **süreli** olmalı ve R22–R36'da sunulmalı. Kalıcı seçim kaybı yalnız büyük bir **nitelik** kazancına bağlanmalı. LBAL'da düz para için seçim kaybı "kaçınılır", nadir sembol garantisi için seçim kaybı "çoğu zaman doğru" sayılıyor ([Gamepretty](https://gamepretty.com/luck-be-a-landlord-symbol-item-guide/)) [hayran]. Hangi "seçim"in kastedildiği geliştiricinin kararı (8. bölüm, karar 1).

### 2×3 kilidi bedava değil: adil bir yapı seçimine çevirmek

**[proje]** 2×3 saksılar karışık nüfusta puanın R11–25'te %68'ini, R26–40'ta %79'unu, R41–50'de %83'ünü veriyor; rezonans arayanlarda %76 / %90 / %93. İlk 2×3 R15–R19'da alınıyor. R50'ye ulaşan 69 run'da medyan 2×3 sayısı R22–R41 arasında 8'de sabit (tarla dolu), R42'deki genişlemeyle 14'e çıkıyor. Aynı anda 1×3 sayısı 4'ten 6'ya çıkıyor, 2×2 ise 2'de kalıyor. Hayatta kalanlar R22'den sonra 2–12 tane daha 2×3 alıyor (medyan ~6–7), bunların çoğunu genişlemeden sonra. Saksı boyu kilitlerini kapatmak geç oyunda ×13–15 götürüyor.

**[hesap, kaba]** R23–R40'ta alınan bir "gelecek 2×3" kilidi R26–R41 arasında neredeyse hiçbir şey götürmez, çünkü tarla zaten dolu. Bedel R42'de gelir: ~6 yeni 2×3 yerine 1×3 ya da 2×2 konur. Bu 6 saksı 2×3 çıktısının ~6/14'ü, yani puanın ~%36'sı (X). Yerine konanlar bir 2×3'ün %30–50'si kadar puan verirse (y), R42–R50'deki kayıp −log2(1 − X·(1 − y)) ≈ **0,29–0,42 M** olur. Bu, R26–R50 ortalamasında ~0,10–0,15 M eder. Yani bugünkü eğride 2×3 kilidi "şimdi güç, bedeli sonra" türünde bir bedel. Hearthstone'un Overload'unda olduğu gibi, avantaj ucuz bir bedelden değil zamanlamadan doğuyor ([outof.games](https://outof.games/realms/hearthstone/3um/is-overload-a-good-keyword/)) [özet]. Saksı düzenlemesi gelince (büyük saksı yavaş, küçük hızlı; `Docs/Kirilma-Tasarimi.md` 1. bölüm) y yükselir. Kilit, rezonans kurmayan yapılar için hafifler ama Enerji sayı eksenini kuran yapılar için ağır kalır, çünkü 2×3 "sayı ekseninin tavanı". Kilit o zaman gerçek bir yapı çatalına döner.

| Seçenek | Kanıt | Bugünkü veride sonucu | Hüküm [öneri] |
|---|---|---|---|
| (a) Yalnız gelecek alımlar kilitlenir | Bulunan her kilit geleceğe uygulanıyor (Islanders, Loop Hero, Dorfromantik, ATS) | Sahip olunan 7–8 saksı kalır; bedel R42'den sonra | **Zorunlu** |
| (b) Oyuncu hangi boyu kilitleyeceğini seçer (CloverPit yasakları) | Oyuncunun seçtiği yasaklar fayda gibi kullanılıyor | Oyuncu almadığı boyu seçer (2×2), bedel ≈ 0 | Kazanç kilitlenen boya göre büyümezse sahte. Thronefall paktları büyük kategoriye daha çok ödüyor (+%10 / +%20). İlk adımda yok |
| (c) Yapının kullanmadığı boy kilitlenir | CloverPit'te düşük değerli sembolleri yarılamak "bedel kılığında fayda" | 2×2: R22'den sonra alım yok, puanın %2–9'u → sahte. 1×3: puanın %11–16'sı, genişlemede 4 → 6 → hafif ama gerçek | 2×2 kilidi **düşer**; 1×3 kilidi küçük G'li bir ödül için yedek |
| (d) Süreli kilit | Hades Chaos | R26–R40'ta zaten alım yok, süreli kilit bedava | **Düşer** |
| (e) Küçük saksıyı güçlendiren bir kazançla eşlenir | Thronefall Commander ↔ Warrior | Bugün küçük saksılar zayıf; saksı düzenlemesinden sonra gerçek çatal | **Hedef biçim**: kilidi hızlı vuruş veren Çevik Bilek'e bağla |
| (f) Teklif kapısı: yalnız R22–R40'ta ve oyuncu en az 4 tane 2×3'e sahipse | Busted Crown geç bedava; ATS'de devam eden çizgiye indirim | Genişlemeden sonra alınan kilit sahte, saksıya sahip olmadan alınan kilit tuzak olurdu | **Ekle** |

Kaynaklar: ([Lucky Charms](https://cloverpit.wiki.gg/wiki/Lucky_Charms)), ([Phone](https://cloverpit.wiki.gg/wiki/Phone)), ([Leveling](https://throne-fall.github.io/about/leveling.html)), ([Stormforged](https://wiki.hoodedhorse.com/Against_the_Storm/Stormforged_Cornerstones)) [özet], ([Steam: ATS köşe taşları](https://steamcommunity.com/app/1336490/discussions/0/3711559379112561572)) [topluluk].

ATS'nin Deserted Caravans'ı bu türün en yakın örneği. Bir oyuncu ona 0 verdi, bir başkası en tatmin edici zaferlerinin bu köşe taşıyla geldiğini söyledi ([Steam](https://steamcommunity.com/app/1336490/discussions/0/3711559379112561572)) [topluluk]. **[çıkarım]** Kilit, kilitlenen şeye ihtiyacı olmayan yapıya sunulduğunda kimlik yaratıyor, ihtiyacı olan yapıya sunulduğunda ceza oluyor. Kartın oyuncuya "neye ihtiyacın var" sorusunu sayıyla göstermesi bu yüzden şart (6. bölüm).

### Üç şablon: aynı kazanç farklı bedel, Neow'un tek bedelli yuvası, Hades'in süreli laneti

| Şablon | Oyunda | ERIGONE'de [öneri] |
|---|---|---|
| **Aynı kazanç, farklı bedel** | Slay the Spire'da 9 boss emaneti aynı +1 Enerji'yi veriyor; oyuncu "hangi bedeli yapım taşıyabilir" diye seçiyor ([Relics List](https://slaythespire.wiki.gg/wiki/Relics_List)) | Üç stat ödülü yaklaşık aynı büyüklükte birer ham adım (bedelsiz kardeşin ~2 katı) verir ve üç farklı eksende bedel taşır (tablo aşağıda) |
| **Neow: 4'ten 1, tek bedelli yuva** | Bedelli ödül bedelsiz sürümün 2–2,5 katı; saçma eşleşmeler (kazanç ↔ kendi zıddı) dışlanıyor ([Neow](https://slaythespire.wiki.gg/wiki/Neow)) | Neow çiftleri ERIGONE'de zaten var: Keskin Bıçak ↔ Dev Tırpan (0,32 ↔ 0,68), Hızlı Bilek ↔ Çevik Bilek (0,23 ↔ 0,51). Teklif garantisi devreye girdiğinde araya konan bedelsiz seçenek mümkünse bedelli ödülün küçük kardeşi olsun; karşılaştırma kendiliğinden okunur |
| **Hades Chaos: süreli lanet, sonra kalıcı lütuf** | 2–5 karşılaşma lanet, sonra lütuf kendiliğinden açılıyor; rehberler kolay odalar kalmışken almayı öneriyor ([RogueRanker](https://rogueranker.com/chaos-hades-2/)) [özet] | Geniş Savuruş: 2 dönem seçim kaybı, sonra saf alan. Zincir Hasat: tek Sınama ×1,25, sonra saf zincir. HUD'da sayaç, bitişte tek bir hareket ve ses |

| Stat ödülü | Kazanç | Bedelsiz kardeşi | Bedel [öneri] | Bedeli ucuz ödeyen | Bedeli pahalı ödeyen |
|---|---|---|---|---|---|
| Dev Tırpan | Doğrudan hasar ×1,6 | Keskin Bıçak ×1,25 | Davranış hasarı ×0,85 (kalıcı) | Doğrudan vuruşa dayalı yapı | Patlama ve elektrik yapıları |
| Çevik Bilek | Saldırı aralığı ×0,7 | Hızlı Bilek ×0,85 | Gelecek 2×3 alımı kilitli (kalıcı, yalnız gelecek) | Genişlemede küçük saksıyla yayılacak yapı | Enerji sayı eksenini 2×3 altında kuran yapı |
| Geniş Savuruş | Yarıçap ×1,32 | (ağaç düğümleri) | Sonraki 2 dönem seviye başına 3 → 2 seçim (süreli) | Karo yerleşimi bitmiş yapı | Hâlâ rezonans kuran yapı |

**[çıkarım]** Bu üçlü, bedel sisteminin asıl sınavı. Bot bugün bu üç ödülü en çok alınanlar arasında seçiyor: Geniş Savuruş %83, Dev Tırpan %70, Çevik Bilek %57. Hayatta kalan 69 run'ın 30'u üçünü birden, 34'ü ikisini alıyor [proje]. Kol kapatmaya göre de gücün büyük kısmı hasar ve hareket kollarından geliyor. Bedel bu ödüllerde anlam taşır; 3.8 ödüllerinde taşımaz.

## Yeni eşleme: Güçlü havuzun 12 ödülünden 8'i bedelli, 3.8 ödülleri önce güçlenir

Eşlemenin dört kuralı var. Her bedel kazançtan farklı bir ekseni vurur. Hareket statları bedel olmaz. Sahip olunan saksı ve karolara dokunulmaz. G'si F'yi geçmeyen ödüle bedel konmaz. Bütün sayılar öneridir [öneri]. Alınma oranları bot politikalarının sabit tercih sırasını yansıtır, değeri değil [proje].

| Ödül (aşama) | Verdiği (eksen) | Önerilen bedel | Örnek oyun | Neden | Risk | Önceki taslak |
|---|---|---|---|---|---|---|
| **Dev Tırpan** (G) | Doğrudan hasar ×1,6 (H) | Davranış hasarı ×0,85, kalıcı | Thronefall Commander/Warrior; DRG:S The Favourite; RoR2 lunar | Doğrudan ↔ davranış ekseninde yön bildirir; Keskin Bıçak'ın ~2 katı (Neow çifti) | Sahip olunan stat, λ yüksek: ×0,85'te tut. Saksılara Güven'in ×1,5'i bedeli kısmen aklar; ikisi de tavana sayılır | **Değişti**: 2×3 kilidi Çevik Bilek'e geçti |
| **Çevik Bilek** (G) | Saldırı aralığı ×0,7 (T) | Gelecek 2×3 alımları kilitli. Teklif yalnız R22–R40'ta ve oyuncu en az 4 tane 2×3'e sahipse | Coffee Dripper / Sozu; ATS Deserted Caravans; Thronefall pakt | Hızlı vuruş + sık uğranan küçük saksılar kimliği; bedel ağırlıkla R42 genişlemesinden sonra | Büyük saksı kolu geçte ×13–15: yanlış zamanda tuzak. Kart genişlemeyi açıkça yazmalı | **Değişti**: 2×2 kilidi düştü (sahte bedel) |
| **Geniş Savuruş** (G, 2 yığın) | Yarıçap ×1,32 (T) | Sonraki 2 dönem seviye başına 3 → 2 seçim. İkinci alış süreyi yeniler, seçimi 1'e indirmez. Teklif R22–R36 | Hades Chaos; Approval Process; Lucky Capsule | Anlık büyük alan, kısa süreli yapı yavaşlaması | Geç oyunda kart değeri düşük, bedel sahteleşir. Bol Seçenek aklar: otomatik dışlama | **Kalıyor** (pencere ve yenileme kuralı eklendi) |
| **Hasat Ritmi** (G) | 5 doğrudan hasatta bir: sıradaki vuruş ×1,5 hasar ve ×1,5 yarıçap (H, T) | **Bedelsiz** | — | Güçlü havuzun bedelsiz seçeneği | — | **Kalıyor** |
| **Zincir Hasat** (G) | Davranış zinciri (D) | Sonraki Sınama hedefi ×1,25 (tek Sınama) | Philosopher's Stone; Celery Tea; CloverPit borcu | Zincir kurulana kadar kısa, görünür baskı | Bugünkü eğride güçlülere bedava, kıl payı yapıya ölümcül. Önce G ölçülmeli (Zincir V1'de etkisi küçüktü); G < 1,5·F ise bedelsiz kalır | **Kalıyor** (değer eğri düzeltmesinden sonra) |
| **Artçı Patlama** (G) | Patlamaya ikinci dalga (D) | Elektrik karo ailesi kart havuzundan çıkar (sahip olunan karolar kalır) | CloverPit yasakları; Isaac yol kilidi | Patlama yoluna bağlanma bildirimi; Çifte Akım dışlaması buradan türer | Saf patlama yapısında havuz incelir, bedel negatif olabilir. Arketip başına ölçülmeli; sahte çıkarsa "kimlik koşulu" sayılır ama tavana yine sayılır | **Kalıyor** (uyarıyla) |
| **Çifte Akım** (G) | Elektriğe ikinci dalga (D) | Patlama karo ailesi kart havuzundan çıkar | Aynı | Ayna simetri | Elektrik yolu en zayıf yol: bot 10'da 3, gezen imleç 5'te 1; Elektrikçi R16'da kaybediyor; Bölüm 3.7.5'te hedef tutmadı. Bedel yolu daha da zayıflatabilir; yol düzelene kadar bedelsiz bırakmak bir seçenek | **Kalıyor, koşullu** |
| **Çifte Tetik** (G, 3.8) | Tetiklenen davranış bir kez daha (D) | Şimdilik **bedelsiz**. Güçlendikten sonra: sonraki Sınama ödülünde 3 → 2 seçenek | ATS'de devam eden çizgide bedelin düşmesi | 3.8 ödülleri bugün bedelsiz rakiplerinden zayıf | Bedel eklenirse hiç alınmaz | **Ertelendi** |
| **Kapalı Devre** (G, 3.8; anten 3. halka) | Hat ek vuruşu (Ö) | **Bedelsiz**, önce güçlendir | ATS Stormforged indirimi | 120 run'da yalnız 2 kez teklif edildi; bugün ölçülemiyor bile | Kapris bedeli eklenirse ölü ödül | **Düştü** (kapris bedeli) |
| **Dolunay** (G, 3.8; hilal 3. halka) | Her hilalle büyük ek hilal (Ö) | Saldırı duraklaması **bedel sayılmasın**. Duraklama vuruşu durdurduğu için hareket kuralına aykırı: kaldırılır ya da etkinin kısa bir görsel parçası olarak kısaltılır. Güçlenene kadar bedelsiz | Runic Dome / Velvet Choker tepkisi; Balatro'nun dayatılan −1 el boyunu kaldırması | Çekirdek fiile dokunan bedel en çok tartışılan bedel | Karar geliştiricinin (8. bölüm) | **Değişti** |
| **Bol Seçenek** (G) | Seviye başına +1 seçim (X) | Mevcut bedel kalır: doğrudan ×0,8 | LBAL Lucky Capsule'ün tersi | Sayılar geliştiricinin ilk test değerleri; değiştirmeden önce ölçülmeli | Bot 193 teklifte hiç almadı. Bölüm 3.7.4 laboratuvarında hasatı %18 düşürdü, 1 kart eksik bıraktı: G < F olabilir | **Kalıyor** (ölç) |
| **Saksılara Güven** (G) | Davranış hasarı ×1,5 (D) | Mevcut bedel kalır: seviye başına −1 seçim, kalıcı | LBAL Shattered Mirror | Aynı | Bot 168 teklifte hiç almadı; kalıcı seçim kaybı en sert seçilen bedel. Ölçüm kötü çıkarsa süreli (2–3 dönem) sürüme çevirmek bir seçenek | **Kalıyor** (ölç) |
| **Büyüyen Ay** (O, hilal 2. halka) | Hilal 4 birim gider, büyür (Ö) | **Bedelsiz**, önce güçlendir | ATS: sahip olunan çizgiyi sürdürmenin köylü bedeli 0; Slay the Spire'ın başlangıç emaneti yükseltmeleri | Aileye girişi kolay tut | — | **Düştü** (sohbetteki "1 dönem −1 seçim") |
| **İletken Hat** (O, anten 2. halka) | İkinci anten (Ö) | **Bedelsiz**, önce güçlendir | Aynı | Anten ailesine giriş zaten nadir: Elektrik Anteni 201 teklifte 13 kez alındı | — | **Düştü** (fiyat ×1,15) |

Kaynaklar: oyun örnekleri 1. bölümdeki tablolarda. ERIGONE sayıları [proje]: `taban.md`, `kol.md`, `_rewards.csv`, Bölüm 3.7.4 ve 3.7.5 notları.

**[hesap]** Güçlü havuzda bedelli oranı 8/12 = %67. Slay the Spire'ın ortak boss emanetlerindeki %58'e yakın ve "Güçlü havuzun çoğu bedelli" kararına uyuyor. Orta havuzdaki "yalnız aile devamları bedelli olabilir" kuralı bir **üst sınır** olarak okunmalı. Kanıt bu konuda bölünmüş. ATS devam eden çizginin bedelini kaldırıyor ([Stormforged](https://wiki.hoodedhorse.com/Against_the_Storm/Stormforged_Cornerstones)) [özet]. CloverPit ise Evil Deal'i aynı ailede önceden ilerlemiş olmaya bağlıyor ve pahalı tutuyor ([Evil Deal](https://cloverpit.wiki.gg/wiki/Evil_Deal)) [hayran]. 3.8 aileleri bugün zayıf olduğu için ATS yolu seçildi: bedel şimdilik 0.

**Yedekler [öneri].** Kullanılmayan bedel türleri rafta bekler:
- **Saksı fiyatı ×1,3:** Katalogdaki ilk taslakta Çevik Bilek'in bedeliydi. 2×3 kilidi reddedilirse onun yerine geçer.
- **1×3 kilidi:** Puanın %11–16'sı; G'si küçük bir ödül için hafif ama gerçek bir kilit.
- **Sınama Ölçeri:** İleride gelecek, tavansız çarpan veren bir ödül için (örneğin ertelenen "Rezonans kovası ×1,5"), eğri düzeltildikten sonra ve en fazla bir ödülde.
- **Kapris sıklığı:** Tehlike ekseninde yedek.

### Önceki taslağın hükümleri

| Önceki öneri | Hüküm | Neden |
|---|---|---|
| Dev Tırpan → 2×3 kilidi | Değişti | Kazanç (nadir bitkiyi kesmek) ile bedel (nadir bitki veren 2×3'ü kısmak) aynı kaynağa bağlı. Neow'un "kazanç kendi zıddıyla eşleşmez" kuralı. Kilit Çevik Bilek'e geçti |
| Çevik Bilek → 2×2 kilidi | Düştü | 2×2 R22'den sonra hiç alınmıyor (medyan 2'de sabit), puanın %2–9'u: CloverPit'teki "bedel kılığında fayda" |
| Geniş Savuruş → 2 dönem −1 seçim | Kalıyor | Pencere (R22–R36), yenileme kuralı ve Bol Seçenek dışlaması eklendi |
| Artçı Patlama → elektrik ailesi dışarı | Kalıyor | "Havuz incelip güçlendirebilir" ölçümüyle |
| Çifte Akım → patlama ailesi dışarı | Kalıyor, koşullu | Elektrik yolu en zayıf yol |
| Zincir Hasat → sonraki Sınama ×1,25 | Kalıyor | Değeri eğri düzeltmesinden sonra; önce G |
| Çifte Tetik → sonraki Sınama ödülünde 2 seçenek | Ertelendi | 3.8 ödülü; önce güçlendir |
| Kapalı Devre → kapris erken | Düştü | 3.8 ödülü; 120 run'da 2 teklif |
| İletken Hat → fiyat ×1,15 | Düştü | 3.8 ailesi; devam bedelsiz |
| Büyüyen Ay → 1 dönem −1 seçim | Düştü | 3.8 ailesi; devam bedelsiz |
| Dolunay → mevcut duraklama | Değişti | Duraklama hareket kuralına aykırı |
| Bol Seçenek, Saksılara Güven → mevcut | Kalıyor | Önce kabul eden bot koluyla ölç |
| Hasat Ritmi → bedelsiz | Kalıyor | — |
| Katalog 6. bölüm: Dev Tırpan → Sınama Ölçeri | Rafta | Bugünkü payla güçlülere dokunmuyor; uyarlanabilir hedef güç kurmayı cezalandırır |
| Katalog 6. bölüm: Çevik Bilek → saksı fiyatı ×1,3 | Yedek | 2×3 kilidi reddedilirse |
| Dışlama: Dev Tırpan ⊕ Çevik Bilek | Düştü | Yerine tavan (5. bölüm) |
| Dışlama: Artçı Patlama ⊕ Çifte Akım | Değişti | Etiket yerine aile çıkarmadan türeyen dışlama |
| Dışlama: Dolunay ⊕ Kapalı Devre | Düştü | İkisi de zayıf ve aileleri zaten kapılı; birlikte görülmeleri çok nadir |
| Dışlama: Hasat Ritmi ⊕ Zincir Hasat | Kalıyor | Doğrudan ↔ davranış tetiği çatalı |
| Dışlama: Bol Seçenek ⊕ Saksılara Güven | Kalıyor ve genelleşiyor | +1 ve −1 seçim birbirini aklar; kural bütün "−seçim" bedellerine yayılır |

## Dışlama: üç bedelli anlaşma tavanı ve yalnız iki gerçek çatal

Kanıtın önerisi açık: ikili etiketler yerine **tutma tavanı** ve **karşıt eksenler**. İkili etiket yalnız birlikte kıran çiftlere ayrılmalı. Tasarım tarafında bir neden daha var. Çarpımsal yapılarda en iyi run ile medyan arasındaki fark, serbest çarpan katmanı sayısıyla üstel büyüyor (önceki raporun hesabı). Her bedel tek başına adil olsa bile, hepsi aynı yapıya ucuz geliyorsa yığın bedavaya döner. Tavan bunu tek bir sayıyla keser.

| Katman | Kural [öneri] | Örnek oyun | Neden |
|---|---|---|---|
| 1. Tutma tavanı | Bir run'da en çok **K = 3 bedelli ödül** (mevcut üç bedelli dahil). Tavan dolunca bedelli ödüller havuzdan çekilir. Ödül ekranında "Anlaşma 2/3" yazar | ATS'de yerleşim başına en çok 3 Stormforged; Silent Dominion'da 3 köşe taşı; Thronefall 3 perk yuvası | Kaç çarpan katmanının üst üste binebileceğini tek sayıyla sınırlar; "hangi üç anlaşmayı yapıyorum" kimliği doğar |
| 2. Aklama dışlaması (otomatik) | Kazancı bir bedel türünü tersine çeviren ödül, o türden bedel taşıyan ödülle birlikte alınamaz. Bol Seçenek, Geniş Savuruş ve Saksılara Güven'le dışlanır | Neow'un "kazanç ↔ kendi zıddı" yasağı | Bedeli bedava yapan çiftleri tek tek yazmadan engeller |
| 3. Türeyen dışlama (otomatik) | Bir aileyi havuzdan çıkaran bedel, o aileyi koşul olarak isteyen ödülleri de tekliften çeker. Artçı Patlama alınınca Çifte Akım gelmez | Thronefall karşıt modları; Isaac yol kilidi | Ölü seçenek göstermez (Islanders'ın "işe yaramaz paket" şikâyeti) |
| 4. Gerçek çatal (elle, en çok 2) | Hasat Ritmi ⊕ Zincir Hasat kalır. İkinci çatal yalnız bot çift etkileşimi iki ödülün birlikte R25'ten önce P90'ı +2'nin üstüne çıkardığını ya da kırılma penceresini tek başına açtığını gösterirse eklenir | Isaac şeytan ↔ melek; CloverPit kırmızı ↔ Sacred | Kapıyı tamamen kapatmak yalnız gerçekten kıran çiftlere |
| 5. Yumuşak dışlama (yedek) | Güçlü ama kırmayan çiftte ikinci ödülün teklif ağırlığı ×0,5 | Isaac: şeytan odası görülünce sonraki şans ×0,5 / ×0,25 | Kapı tamamen kapanmaz |

Kaynaklar: ([Stormforged](https://wiki.hoodedhorse.com/Against_the_Storm/Stormforged_Cornerstones)) [özet], ([World Map modifiers](https://wiki.hoodedhorse.com/Against_the_Storm/World_Map_modifiers)) [özet], ([Leveling](https://throne-fall.github.io/about/leveling.html)), ([Neow](https://slaythespire.wiki.gg/wiki/Neow)), ([Devil Room](https://bindingofisaacrebirth.wiki.gg/wiki/Devil_Room)), ([Phone](https://cloverpit.wiki.gg/wiki/Phone)), ([Turn Based Lovers](https://turnbasedlovers.com/review/islanders-new-shores-impressions/)) [doğrulandı].

**[proje]** Tavanın ne kadar bağlayacağı ölçülebilir. R50'ye ulaşan 69 run R23–R46 arasında medyan **4** Güçlü ödül alıyor. Dağılım: 2 ödül 1 run, 3 ödül 15, 4 ödül 22, 5 ödül 13, 6 ödül 15, 7 ödül 3. Yani run'ların %77'si dört ya da daha fazla alıyor. 30 run üç stat ödülünü birden alıyor. **[çıkarım]** K = 3 ile "üç stat ödülü + üç bedel" yolu hâlâ mümkün, ama başka bedelli ödüle yer kalmaz. K = 2 stat üçlüsünün içinde de seçim yaptırır. Başlangıç önerisi K = 3; K = 2 aynı tohumlarla karşılaştırılmalı.

**[hesap] Teklif garantisi ne sıklıkla devreye girer.** Güçlü aşama tekliflerinin %20'sinde üç kart da Güçlü havuzdan geliyor. Önerilen eşlemede 12 Güçlü ödülün 8'i bedelli. Eşit ağırlık varsayımıyla üçünün de bedelli gelme olasılığı C(8,3)/C(12,3) = 56/220 ≈ %25. Bu, güçlü aşama tekliflerinin ~%5'i eder. Dolunay'ın duraklaması bedel olarak kalırsa (9 bedelli) oran %38'e, tekliflerin ~%8'ine çıkar. Kalan tekliflerde alt havuzdan gelen kart zaten bedelsiz. Garanti nadiren çalışır, ama çalıştığında oyuncuyu zorunlu vergiden korur.

Dışlama oyuncuya önceden gösterilmeli. Isaac'in melek kilidi teklif ekranında değil, wikide anlatılıyor ve oyuncular bunu topluluktan öğreniyor ([Devil Room](https://bindingofisaacrebirth.wiki.gg/wiki/Devil_Room)) [hayran]. Slay the Spire 2 rehberleri Act 2 lütfunu Act 3'ü düşünerek seçmeyi öğütlüyor ([Mobalytics](https://mobalytics.gg/slay-the-spire-2/guides/ancients)) [özet]. **[öneri]** ERIGONE'de kart "Kapatır:" satırında neyi kapattığını adıyla yazar.

## Kart bedeli koşul olarak söyler, kilitleneni önceden gösterir

ERIGONE yalnız fareyle oynanıyor. Kart üstüne gelme (hover), tıklama ve basılı tutma, kullanılabilecek bütün araçlar. Kurallar 1. bölümdeki kanıttan ve kayıptan kaçınma hesabından türüyor [öneri].

| # | Kural | Fareyle nasıl | Dayanak |
|---|---|---|---|
| 1 | Tek kart: ad üstte, önce kazanç satırı, hemen altında bedel satırı; aynı ölçek | Çiftçi kartlarının "+ / −" dili (`StartSelectionPanelUI`). "−" satırı `Docs/UI-Dili.md` §2'de tanımlı bir **bedel** renk rolüyle; yeni renk uydurulmaz | Slay the Spire / Neow tek cümle; Brotato yeşil / kırmızı; Thaler: küçük kayıp büyük kazanca katılınca yumuşar ([Kamleitner ve Hölzl](https://social-econ-psych.univie.ac.at/fileadmin/user_upload/p_wp_psy/files/Downloads_EK/Kamleitner_Hoelzl_2009_Cost_Benefit_Associations_and_Financial_Behavior_APIR.pdf)) [akademik, özet] |
| 2 | Koşul dili, ama sayı saklanmaz | "Bundan sonra 2×3 saksı satın alamazsın. Elindeki 8 saksı kalır." Kesin fiil, tam cümle, geliştirici dili yok | WoW'un çerçeve dersi; Kinstler: yanlış okunan kart tasarımcının hatası |
| 3 | Aynı ölçek | ×1,6 kazanç ↔ ×0,85 bedel; "3 → 2 seçim". Büyük ham sayı küçük yüzdenin yanına konmaz | Sid Meier'in 20:10 etkisi ([Game Informer](https://gameinformer.com/b/news/archive/2010/03/12/sid-meier-gamers-arent-logical)) |
| 4 | Kilitlenenin kesin önizlemesi | Üstüne gelince bedelin değdiği yer olduğu yerde gösterilir (aşağıdaki tablo) | Riot: oyuncu ne yapabileceğini görünce kendini aldatılmış hissetmiyor; Rosewater: bedeli aşmanın yolu görünmeli |
| 5 | Süreli bedelde sayaç | HUD'da sabit, sessiz bir rozet: "Seçim 2 · 2 dönem kaldı". Oyunun biriminde (dönem, Sınama), saniyeyle değil. Bitince tek bir hareket ve ses | Hades Chaos karşılaşma sayısı; Balatro Perishable |
| 6 | Basılı tut onayı yalnız kalıcı bedelde | Kalıcı kilit ya da kalıcı ceza taşıyan kartta basılı tutunca dolan halka (~0,6–0,8 sn); süreli bedel ve bedelsiz ödül tek tıkla. Modal diyalog yok | NN/g: onay yalnız geri alınamaz sonuçta, sık diyalog alışkanlıkla geçilir ([NN/g](https://www.nngroup.com/articles/confirmation-dialog/)) [özet] |
| 7 | Tavan ve dışlama görünür | Ekran başlığının yanında "Anlaşma 1/3"; kartta "Kapatır:" satırı; tavan dolunca bedelli kart hiç gelmez, soluk kart gösterilmez | Isaac'in görünmeyen kilidi topluluktan öğreniliyor |
| 8 | Run sonunda gerçekleşen bedel | Her bedelli ödül için ne zaman alındığı ve oyunun bildiği gerçekler: kaybedilen seçim sayısı ("12 kart seçimi"), Sınama'yı hangi payla geçtiğin ("6 500 hedefte 7 100; bedelsiz hedef 5 200 olurdu"). Karşı-olgusal tahmin yok | Deneyimle sahiplik farkı küçülüyor; oyuncu gerçek değeri öğrenir |
| 9 | Kayıp anı için yazı yok | Balatro'nun "Extinct!" türü açılır yazısı yerine yalnız hareket ve ses; tekrar eden yazı yok | Proje kuralı |

**[öneri] Örnek kart metinleri.** İçerik geliştiricinindir, Eri ve arayüz üslup kurallarına (tam cümle, geliştirici dili yok) göre yeniden yazılabilir. Round sayıları örnek.

| Kart | Kazanç satırı | Bedel satırı (koşul) | Üstüne gelince | Onay |
|---|---|---|---|---|
| Dev Tırpan | Doğrudan vuruş hasarın ×1,6 olur. | Davranış hasarın bu run boyunca ×0,85 olur. | "Son 3 round'da puanının %41'i davranış öldürmelerinden geldi." | Basılı tut |
| Çevik Bilek | Saldırıların arası ×0,7 kısalır. | Bundan sonra 2×3 saksı satın alamazsın. Elindeki 8 saksı kalır. | Dükkânda 2×3 yuvası kilit işaretiyle; "R42'de tarla büyüyünce yeni alana da 2×3 koyamazsın." | Basılı tut |
| Geniş Savuruş | Vuruş yarıçapın ×1,32 olur. | Sonraki 2 dönem (R26–R33) her seviyede 3 yerine 2 kart seçersin. | Sonraki seviye ekranının 2 seçimle küçük önizlemesi | Tek tık |
| Zincir Hasat | Davranışla ölen bitki yeni bir davranış tetikler. | Sonraki Sınama'nın hedefi ×1,25 olur: 5 200 yerine 6 500. | ÖNİZLEME'deki hedefin önce / sonra hâli | Tek tık |
| Artçı Patlama | Patlamanın kenarından ikinci bir dalga çıkar. | Bundan sonra elektrik karoları kart tekliflerine gelmez. Elindeki elektrik karoları kalır. Kapatır: Çifte Akım. | Elektrik ailesinin ikonu üstü çizili | Basılı tut |

**Proje kurallarıyla uyum.** His yalnız hareket ve sesle verilir. Örnekler: kilit alınınca dükkândaki 2×3 yuvasına küçük bir mühür hareketi ve sesi, basılı tutma halkasının dolması, sayaç bitiş sesi. Kombo, hit-stop, vinyet nabzı ya da tekrar eden yazı yok. Fiyat etiketi, ek başlık, yıldız gibi süs de eklenmez (11 Kasım "juice = hareket" kararı). Bedel satırı, ödül kartı prefabının içinde kalıcı bir satır olur, runtime'da yaratılmaz. HUD rozeti ve run sonu satırı da prefab'da durur. Bir editör önizleme aracı her bedel türünü örnek veriyle, oyunun kullandığı yerleşim koduyla gösterir. Bu araç run ilerlemesini değiştirmez ve tekrar çalıştırıldığında nesne çoğaltmaz (AGENTS.md editör kuralı). Bütün yazılar yer tutuculu anahtarlarla çeviri tablosuna girer ve taşma testinden geçer. Her görsel parça için sızıntı ve performans kontrolü yapılır: havuzlama, sabit sayı testi, kare başına ayırma yok.

## Önce dört bedel türü, bir tavan ve botun bedel kolları

Hedef: yeni bir bedel eklemek **bir veri satırı** kadar kolay olsun, her bedel türü kodda **tek bir yerde** uygulansın ve bot her bedeli açıp kapatarak ölçebilsin. Bugünkü altyapı iyi bir başlangıç [proje]:
- Bölüm 3.7.4'ten kalanlar: `levelChoiceDelta`, `exclusiveGroup`, atomik uygulama (`BossRewardManager.BlockOf` sırası: yığın → dışlama → ön koşul → aralık → koşul; `TryApply` geri alma), "bedelli mi" bilgisinin veriden türetilmesi ve ad ya da kimlik kontrolü yapılmaması.
- Bölüm 3.9.3'ten kalan başlangıç seçimi kancaları: Sınama hedefi çarpanı (`TrialTargetMultiplier`), saksı fiyatı (`PriceMultiplier` + `PlanterScope`) ve Sınama kart sayısı (`TrialChoiceBonus`).

### Veri: ödülde bedel satırları

| Alan (öneri) | Tür | Anlamı |
|---|---|---|
| `costs` | Liste (`RewardCost`) | Bir ödülün bedel satırları; ilk adımda ödül başına bir satır |
| `RewardCost.kind` | Sabit liste | SeviyeSecimi, SaksiKilidi, KarsiEksenHasar, SinamaHedefi; sonra KaroAilesi, SinamaSecenek; yedekte SaksiFiyati, KaprisSikligi, SinamaOlceri |
| `RewardCost.value` | Sayı | −1; ×0,85; ×1,25 |
| `RewardCost.periods` | Tam sayı | 0 = kalıcı; 1–2 dönem; Sınama türünde "sonraki N Sınama" |
| `RewardCost.target` | Boy / aile / eksen | `PlanterScope` (2×3), karo ailesi, hasar ekseni (doğrudan / davranış) |
| `offerWindow` | Round aralığı | Örnek: R22–R40; dışında teklif edilmez |
| `biteRule` | Koşul | Örnek: "en az 4 tane 2×3'e sahip"; bedelin ısırmayacağı durumda teklif edilmez |
| `exclusiveGroups` | Liste | Tek grup yerine çoklu grup |

Eski alanlar okunmaya devam eder. `levelChoiceDelta` ve 1'in altındaki hasar çarpanı, Bol Seçenek ve Saksılara Güven için geçerli kalır. "Bedelli mi" türetmesi yeni listeyi de kapsar. Run50_GecOyunV1'in teklif dağılımı, bedel eklenmemiş hâliyle birebir aynı kalmalı (altın test).

**Tek uygulama noktası.** `RunCosts` adında tek bir hizmet:
- `Apply(cost)`: bedeli işler.
- `OnPeriodEnded()`: süreli bedellerin sayaçlarını yürütür.
- `ClearAll()`: run başında ve sonunda her şeyi sıfırlar.
- Tür başına bir sorgu: `LevelChoiceDelta()`, `IsPlanterLocked(boy)`, `IsFamilyBlocked(aile)`, `TrialTargetMult()`.
- Kayıt: run sonu özeti ve bot için.

Oyun sistemleri yalnız bu sorguları okur; ödül başına `if` yazılmaz.

| Tür | Değer, süre, hedef | Okunduğu tek yer | Bugün var mı | Kart satırı anahtarı | Tür testi |
|---|---|---|---|---|---|
| **SeviyeSecimi** | −1; kalıcı ya da 1–2 dönem | `RunPower.LevelChoices` (süreli kayıtlar da toplanır) | Kalıcı hâli var (`levelChoiceDelta`) | `data.cost.level_choice` {value} {periods} | Süre doğru dönem sonunda biter; 1–5 aralığı korunur; Bol Seçenek dışlaması çalışır |
| **SaksiKilidi** | Boy; kalıcı; yalnız gelecek | Saksı satın alma doğrulaması (dükkân panelinin çağırdığı alım kontrolü) ve dükkân görünümü | Yok; `PlanterScope` deseni var | `data.cost.planter_lock` {size} {owned} | Sahip olunan saksı sayısı değişmez; kilitli boy alınamaz; tarla genişlemesinde de alınamaz |
| **KarsiEksenHasar** | ×0,85; eksen | `RunPower` hasar yolu | Var (Bol Seçenek'in doğrudan ×0,8'i) | `data.cost.axis_damage` {axis} {value} | Yalnız hedef eksen değişir |
| **SinamaHedefi** | ×1,25; sonraki N Sınama | `RoundManager.BossTargetFor` (`TrialTargetMultiplier`'ın yanına) | Başlangıç seçiminde var | `data.cost.trial_target` {value} {count} | ÖNİZLEME'deki hedef, kontrol edilen hedefle aynı; N Sınama sonra 1,0'a döner; normal kota değişmez |
| KaroAilesi (2. adım) | Aile; kalıcı | Kart teklifi üretimi | Yok | `data.cost.tile_family` {family} | Aile hiç teklif edilmez; sahip olunan karolar kalır; o aileyi isteyen ödüller tekliften çekilir |
| SinamaSecenek (2. adım) | −1; tek Sınama | `BossRewardManager` teklif sayısı (`TrialChoiceBonus`'ın yanına) | Başlangıçta +1 hâli var | `data.cost.trial_choices` | Sonraki teklif 2 kart; garanti yine en az bir bedelsiz kart bırakır |

**Ortak parçalar [öneri].**
- `BlockOf`'a yeni nedenler: `CostCap` (tavan), `Laundering` (aklama), `FamilyRemoved` (türeyen dışlama), `OfferWindow`, `NoBite`.
- **Teklif garantisi** (`BuildOffer`): kartların hepsi bedelliyse en düşük ağırlıklı bedelli kart, aynı aşamadan (yoksa alt aşamadan) uygun bir bedelsiz kartla değiştirilir. Mümkünse yerine bedelli ödülün küçük kardeşi gelir. Aynı tohumla tekrarlanabilir olmalı.
- **Yazı veriden üretilir:** `BossRewardText` türü anahtara, değeri yer tutucuya çevirir. HUD rozeti ve run sonu satırı aynı kaynaktan beslenir. Elle yazılmış bedel cümlesi olmaz.

| Ortak test | Ne doğrular |
|---|---|
| Teklif garantisi | 10 000 tohumlu teklif üretiminde hiçbir teklif tamamen bedelli değil |
| Tavan | K'dan fazla bedelli ödül alınamaz; tavan dolunca teklifte bedelli kart yok |
| Sahip olunana dokunmama | Her kilitten ve aile çıkarmadan sonra saksı ve karo sayıları aynı |
| Temizlik | `ClearAll` sonrası bütün sorgular nötr; iki run arka arkaya koşunca sızıntı yok (sabit sayı testi) |
| Atomiklik | Bir dinleyici hata atarsa bedel de geri alınır |
| Yazı | Her tür için Türkçe ve İngilizce satır üretilir; 4 ekran oranında taşma yok |
| Altın test | Run50_GecOyunV1 teklif dağılımı bedel eklenmeden birebir aynı |

### Bot: bedeli kabul eden kol, reddeden kol, bedelsiz kol

**[proje]** Bot bugün ödülü her politikanın sabit tercih sırasıyla seçiyor ve var olan iki bedelli ödülü hiç almıyor. Bedel ölçümü için üç kol ve bir karşı-olgu gerekiyor [öneri]:

| Kol | Ne yapar | Neyi ölçer |
|---|---|---|
| **Bedel kabul** | Her yön politikasında bedelli ödül, bedelsiz kardeşinin hemen önüne yerleştirilir; teklif edilince alınır | Bedelli yolun sonucu |
| **Bedel ret** | Bedelli ödüller hiç alınmaz; en iyi bedelsiz alınır | Bedelsiz yolun sonucu |
| **Bedel kapalı** (kol kapatma: "bedel") | Ödül alınır ama bütün `RewardCost` satırları etkisiz | G'yi C'den ayırır |
| **Zorla teklif** (karşı-olgu) | Aynı tohumla R23 / R26 / R33 teklifine bedelli ödül konur; bir kol onu, öbürü aynı teklifteki bedelsizi alır | **Bedelsiz seçeneğe karşı net**: karar için asıl sayı |

Kayıtlar:
- `_rewards.csv` satırına: `costKind`, `costValue`, `costPeriods`, `costlyCount`, `guaranteeFired`, `blockedBy`.
- Round satırına: o anki seçim hakkı, kilitli boylar, çıkarılan aileler, Sınama çarpanı, alınan bedelli ödül sayısı.
- Run sonu satırına: alınan bedellerin listesi.

`analyze.py` bunlardan ödül × arketip tablosu (G, C, r, net ÷ F), alınma × fark kadranı ve alarmlar üretir. "Her teklifte en çok M kazandıranı seçen" bot daha sonraki bir adım (`Docs/Kirilma-Tasarimi.md` 7. bölüm).

| Ölçüt | Nasıl ölçülür | Hedef [öneri] |
|---|---|---|
| G | Bedel kapalı alındı − alınmadı (aynı tohum) | Kalan round'lar boyunca ve 3 / 5 round sonra |
| C | Bedel açık − bedel kapalı | Arketip başına (doğrudan, karışık, patlama, elektrik, rezonans arayan) |
| Net ÷ F | Bedelli − aynı teklifteki bedelsiz (zorla teklif) | Ortalama 0,9–1,3; uyan yapı ≥ 1,5; en az bir yapı < 1; hiçbir yapıda C > G |
| Kırılma etkisi | Kabul kolu − ret kolu, P90 M | R25 öncesi P90 ≤ +2 korunur; R30–R40'ta ≥ +3'e katkı |
| Güvenlik | Kabul kolunun kayıp oranı − ret kolununki | ≤ +10 puan |
| Pişmanlık | Bedelli ödülden sonraki 1–2 dönemde biten run oranı | Düşük; yüksekse bedel türü değişir |
| Algı farkı | Bot alınma oranı − Play testindeki insan alınma oranı (aynı teklif türü) | > 20 puan ise önce sunum düzeltilir, sayılara sonra bakılır |

| | Fark pozitif | Fark sıfır ya da negatif |
|---|---|---|
| **Çok alınıyor** | Her zaman alınan: bedeli artır, tavana koy ya da G'yi kıs | Tuzak (cazip ama zayıf; Rosewater'ın can kazanma örneği): G'yi artır ya da yeniden yaz |
| **Az alınıyor** | Değeri düşük görülen (kayıptan kaçınma izi): önce sunum ve önizleme, sayılar en son | Ölü (değirmen örneği: duygusal olarak ağır, stratejik olarak hafif): bedel türünü değiştir |

"Fark", alındığında ile teklif edilip alınmadığında arasındaki sonuç farkıdır (kazanma, ulaşılan round ya da M). Mega Crit "neyin yerine seçildiğini" izliyor ([Game Developer](https://www.gamedeveloper.com/design/how-i-slay-the-spire-i-s-devs-use-data-to-balance-their-roguelike-deck-builder)) [doğrulandı]. MTG Limited analizleri seçilme sırasını kazanma oranıyla karşılaştırıp abartılan ve küçümsenen kartları buluyor ([Channelfireball](https://strategy.channelfireball.com/home/top-10-over-and-underrated-mtg-commons-in-dominaria-united-limited)) [özet]. Rosewater'ın can kazanma ve değirmen örnekleri iki köşeyi tanımlıyor ([Psychological Reactions](https://magic.wizards.com/en/news/making-magic/psychological-reactions)) [doğrulandı]. Küçük örneklem yanıltır: bir Slay the Spire 2 istatistik sayfası Ectoplasm'ı %0,4 seçilme ve %100 kazanma oranıyla gösteriyor ([MetaBot](https://metabot.gg/vi_VN/slay-the-spire-2/relics/pick-rate)) [özet]. Güçlü ödüller run başına az teklif edildiği için zorla teklif şart.

**Yük [öneri].**
- Standart set: 4 yön × 5 tohum × 3 kol (kabul, ret, bedel kapalı) = 60 run, ~1,5 saat (run başına ~90 sn).
- Zorla teklif: ödül başına 4 yön × 5 tohum × 2 kol = 40 run, ~1 saat. İlk adımın dört ödülü için ~4 saat.

Ölçümler Unity düşük öncelikte ve 4 çekirdekte çalışırken yapılır; uzun setler önceden duyurulur. Her şey Run50_GecOyunV1'in bir kopyasında (örneğin Run50_BedelV1) koşar. Güncel profil onaydan önce değişmez. Kod yazılmadan önce ekleme kartı ve geri yazma adımları uygulanır (`Docs/Denge-Protokolu.md`).

### İlk adım: dört tür ve neden bu dördü

| Sıra | Tür | Ödül | Neden önce |
|---|---|---|---|
| 1 | SeviyeSecimi (süreli) | Geniş Savuruş | Var olan alanın genişletilmesi; geliştiricinin "kart seçimi" örneği; Hades şablonunu sınar |
| 2 | SaksiKilidi (yalnız gelecek) | Çevik Bilek | Geliştiricinin "2×3 kilidi" örneği; en büyük puan kaynağına dokunduğu için en çok ölçülmesi gereken tür |
| 3 | KarsiEksenHasar | Dev Tırpan | Kod yolu var; yön bildiren karşıt eksen kalıbını (Commander / Warrior) sınar |
| 4 | SinamaHedefi (tek Sınama) | Zincir Hasat | Kanca başlangıç seçiminde var; Sınama Ölçeri'nin temeli; ÖNİZLEME'de tek satır |

Bu dördü dört ayrı ekseni kapsıyor: yapı hızı, yapı şekli, hasar ekseni ve hedef. Üçünün kancası kodda zaten var, yani risk düşük. Üç stat ödülüyle Slay the Spire'ın "aynı kazanç, farklı bedel" şablonu doğrudan sınanabilir. Her biri botla açık / kapalı ölçülebilir. KaroAilesi ikinci adıma kalıyor. Teknik olarak basit, ama G'si bilinmeyen davranış ödüllerine bağlı ve "havuzu inceltip güçlendirme" riski önce ölçülmeli.

**İş sırası [öneri]:**
1. Veri, `RunCosts`, dört tür ve tür testleri.
2. Tavan, teklif garantisi, çoklu ve otomatik dışlama, ortak testler.
3. Kart satırı, önizleme, HUD rozeti, basılı tutma ve editör önizleme aracı.
4. Bot kolları, kayıt ve `analyze.py` tabloları.
5. İlk ölçüm. Değerler geçici; amaç mekaniğin doğruluğu.
6. Seçimsiz büyüme geri alındıktan sonra değerlerin kalibrasyonu.
7. Play testi: protokolün üç sorusu ve "bedeli fark ettim mi, adil miydi?".
8. İkinci adım: KaroAilesi, SinamaSecenek ve 3.8 ödüllerinin güçlendirilmesi.

## Geliştiricinin vereceği on karar

| # | Soru | Seçenekler | Öneri |
|---|---|---|---|
| 1 | "Kart seçimi kaybı" ne demek? | (a) Seviye başına seçim hakkı 3 → 2: o pencerede kartların üçte biri gider. (b) Ekrandaki aday 3 → 2: genelcide −%11, belirli kart arayanda −%30. (c) Sonraki Sınama ödülünde 3 → 2 seçenek | Süreli bedelde (a); hafif tek seferlik bedelde (c). (b) şimdilik yok |
| 2 | Dolunay'ın saldırı duraklaması | Bedel olarak kalır / kaldırılır / etkinin kısa görsel parçası sayılıp kısaltılır | Bedel sayılmasın: hareket kuralına aykırı. Dolunay güçlenene kadar bedelsiz |
| 3 | Tavan K | 2 ya da 3 | 3 ile başla, 2'yi aynı tohumlarla ölç |
| 4 | 2×3 kilidi | Çevik Bilek'e bağlı, yalnız gelecek, R22–R40, en az 4 tane 2×3 / reddet ve saksı fiyatı ×1,3 kullan | Kilit; kart R42 genişlemesini açıkça yazar |
| 5 | Dev Tırpan'ın bedeli | Davranış hasarı ×0,85 / Sınama Ölçeri / 2×3 kilidi | ×0,85 (karşı eksen); Sınama Ölçeri rafta |
| 6 | 3.8 ödülleri | Önce güçlendir, sonra bedel / şimdi bedel | Önce güçlendir (kol kapatma −0,09 … −0,27) |
| 7 | Değerlerin zamanı | Şimdi / seçimsiz büyüme geri alındıktan sonra | Altyapı şimdi; değerler eğri düzeltmesinden sonra |
| 8 | Bol Seçenek ve Saksılara Güven | Dokunma / ölç ve gerekirse yeniden konuş | Önce kabul koluyla ölç; değerler senin ilk test değerlerin, sorulmadan değişmez |
| 9 | Kart dili | "+ / −" satırları / koşul cümlesi | İkisi birlikte: "−" satırı koşul cümlesiyle ve kesin sayıyla |
| 10 | Basılı tut ve geri alma | Yalnız kalıcı bedelde basılı tut / ödül ekranı kapanana kadar geri alma da olsun | Yalnız kalıcıda basılı tut; geri alma yok (tekrar tekrar deneyip kötüye kullanmayı önler) |

Ek açık noktalar: Çifte Akım'ın bedeli elektrik yolu güçlenene kadar ertelensin mi? Aile çıkaran bedel o aileyi isteyen ödülleri otomatik çeksin mi (öneri: evet)?

## Sonuç

Bu çalışmanın en önemli bulgusu, bedelin büyüklüğünü kazancın değil **bedelsiz seçeneğin** belirlemesi. Bu bakış ERIGONE'nin ödül havuzunu iki gruba ayırıyor. Üç stat ödülü, erken bedelsiz kardeşlerinin iki katı güçte. Neow'un yapısı bizde kendiliğinden oluşmuş, ve "yarı" kuralının doğru çıktığı tek yer burası. Bölüm 3.8'in mekanik ödülleri ise bugün bedelsiz rakiplerinden zayıf; onlar için doğru bedel sıfır. İkinci ders zamanla ilgili. Bugünkü eğride hayatta kalanlar kotanın 2–4 katında oynuyor ve geç seviye kartları neredeyse değersiz. Bu yüzden hedef ve kart bedelleri bugün güçlü yapılar için bedava. Gerçekten ısıran bedeller yapıya (2×3) ve hasar eksenine dokunanlar. Bedel büyüklükleri ancak seçimsiz büyüme geri alınıp P50 payı daraldığında anlam kazanacak. Altyapıyı şimdi, sayıları sonra koymak bu yüzden doğru sıra.

Üçüncü ders, dışlamanın elle yazılan çiftlerden değil **bedellerin kendisinden** doğabilmesi. Aile çıkaran bir bedel karşı yolu kapatıyor. +1 ve −1 seçim birbirini aklayamıyor. Bir tavan da çarpan katmanlarını sınırlıyor. Bu yapı veriyle yönetilir, bakımı az ister ve her yeni ödül tek bir satırla katılır. Kanıtın en net çizgisi de değişmiyor: oyuncu bedeli kendisi seçtiğinde, önceden gördüğünde ve sahip olduğu şeye dokunulmadığında, aynı bedel ceza değil **anlaşma** gibi hissettiriyor.

## Kaynaklar

**Kota ve kart yuvası oyunları**
- Balatro: [Gros Michel](https://balatrowiki.org/w/Gros_Michel) · [Ice Cream](https://balatrowiki.org/w/Ice_Cream) · [Madness](https://balatrowiki.org/w/Madness) · [Spectral Cards](https://balatrowiki.org/w/Spectral_Cards) · [Ectoplasm](https://balatrowiki.org/w/Ectoplasm) · [Ankh](https://balatrowiki.org/w/Ankh) · [Vouchers](https://balatrowiki.org/w/Vouchers) · [Stickers](https://balatrowiki.org/w/Stickers) · [Shacknews: 1.0.1c yama notları](https://shacknews.com/article/139415/balatro-update-101c-patch-notes) · [games.gg: Spectral rehberi](https://games.gg/balatro/guides/balatro-spectral-cards-guide/) · [Steam: Hieroglyph](https://steamcommunity.com/app/2379780/discussions/0/604149771486109542) · [Steam: stake'ler](https://steamcommunity.com/app/2379780/discussions/0/4334231676647966765) · [Steam: çıkartmalar](https://steamcommunity.com/app/2379780/discussions/0/4345491945914345779)
- CloverPit: [Evil Deal](https://cloverpit.wiki.gg/wiki/Evil_Deal) · [Lucky Charms](https://cloverpit.wiki.gg/wiki/Lucky_Charms) · [Phone](https://cloverpit.wiki.gg/wiki/Phone) · [Traits](https://cloverpit.wiki.gg/wiki/Traits)
- Luck be a Landlord: [Gamepretty rehberi](https://gamepretty.com/luck-be-a-landlord-symbol-item-guide/) · [TrampolineTales: Big Buffs Update](https://blog.trampolinetales.com/the-big-buffs-update-preview/)
- Ballionaire: [Tribulations](https://ballionaire.wiki.gg/wiki/Tribulations) · Nubby's Number Factory: [Steam: kota](https://steamcommunity.com/app/3191030/discussions/0/506199789077103896)

**Aksiyon roguelite ve deste kurma oyunları**
- Slay the Spire: [Relics List](https://slaythespire.wiki.gg/wiki/Relics_List) · [Relics](https://slaythespire.wiki.gg/wiki/Relics) · [Neow](https://slaythespire.wiki.gg/wiki/Neow) · [Fandom: Busted Crown](https://slay-the-spire.fandom.com/wiki/Busted_Crown) · [Bossed Relics modu](https://steamcommunity.com/sharedfiles/filedetails/changelog/2382014418) · [Steam: enerji emanetleri 1](https://steamcommunity.com/app/646570/discussions/0/1743356517522351525) · [Steam: enerji emanetleri 2](https://steamcommunity.com/app/646570/discussions/0/1640913421075645135) · [PCGamesN: Ancients](https://www.pcgamesn.com/slay-the-spire-2/ancients) · [PCGamesN: olaylar](https://www.pcgamesn.com/slay-the-spire-2/events-redesign) · [Mobalytics: Ancients](https://mobalytics.gg/slay-the-spire-2/guides/ancients) · [MetaBot](https://metabot.gg/vi_VN/slay-the-spire-2/relics/pick-rate) · [Game Developer: Mega Crit verisi](https://www.gamedeveloper.com/design/how-i-slay-the-spire-i-s-devs-use-data-to-balance-their-roguelike-deck-builder)
- Hades: [Fextralife: Chaos](https://hades.wiki.fextralife.com/Chaos) · [GameSpot: Hades 2 Chaos](https://www.GameSpot.com/articles/hades-2-chaos-boons-guide/1100-6523316/) · [Switchblade](https://www.switchbladegaming.com/hades-2/chaos-gates-guide/) · [RogueRanker](https://rogueranker.com/chaos-hades-2/) · [Sportskeeda](https://www.sportskeeda.com/esports/what-chaos-gates-hades-2) · [RPG Site: Heat](https://www.rpgsite.net/feature/10287-hades-pact-of-punishment-heat-modifiers-and-how-to-maximize-your-rewards)
- [Isaac: Devil Room](https://bindingofisaacrebirth.wiki.gg/wiki/Devil_Room) · [Risk of Rain 2: Items](https://riskofrain2.wiki.gg/wiki/Items) · [PC Gamer: RoR2 ilk bakış](https://www.pcgamer.com/we-finally-get-our-first-look-at-risk-of-rain-2) · [Brotato: Items](https://brotato.wiki.spellsandguns.com/Items) · [Brotato: Curse](https://brotato.wiki.spellsandguns.com/Curse) · [Steam: Brotato Curse](https://steamcommunity.com/app/1942280/discussions/0/4631483212915316142) · [DRG:S: Overclocks](https://deeprockgalactic.wiki.gg/wiki/Survivor:Overclocks) · [Dead Cells: Curse](https://deadcells.wiki.gg/wiki/Curse) · [Sprites & Dice: Monster Train DLC](https://spritesanddice.com/reviews/monster-train-last-divinity-dlc-review/) · [Steam: Pact Shards](https://steamcommunity.com/app/1102190/discussions/0/595139065567850760) · [GamerBlurb: MT2 Corruption](https://gamerblurb.com/articles/monster-train-2-corruption-explained)

**Yerleşim oyunları**
- Against the Storm: [Cornerstones](https://wiki.hoodedhorse.com/Against_the_Storm/Cornerstones,_Perks_and_Effects) · [Stormforged](https://wiki.hoodedhorse.com/Against_the_Storm/Stormforged_Cornerstones) · [Forsaken Altar](https://wiki.hoodedhorse.com/Against_the_Storm/Forsaken_Altar) · [World Map modifiers](https://wiki.hoodedhorse.com/Against_the_Storm/World_Map_modifiers) · [Fandom: Difficulty](https://against-the-storm.fandom.com/wiki/Difficulty) · [GOG: değişiklik kaydı](https://gog.com/forum/against_the_storm/updates_and_changelogs/page1) · [Steam: köşe taşı listesi](https://steamcommunity.com/app/1336490/discussions/0/3711559379112561572) · [Game Developer: Eremite](https://www.gamedeveloper.com/business/how-against-the-storm-managed-to-mix-city-building-and-roguelite-play)
- Thronefall: [Leveling](https://throne-fall.github.io/about/leveling.html) · [Game Developer: Tyroller](https://gamedeveloper.com/design/mastering-minimalism-and-layering-complexity-with-strategy-game-thronefall)
- [Loop Hero: MagicGameWorld](https://www.magicgameworld.com/loop-hero-tile-combinations-resources-guide/) · [Loop Hero postmortem](https://www.gamedeveloper.com/design/postmortem-loop-hero) · [Islanders: Wikipedia](https://en.wikipedia.org/wiki/Islanders_(video_game)) · [Turn Based Lovers: New Shores](https://turnbasedlovers.com/review/islanders-new-shores-impressions/) · [Dorfromantik: itemlevel](https://itemlevel.net/dorfromantik-all-about-quests-guide/) · [Dexerto: BALL x PIT](https://www.dexerto.com/wikis/ball-x-pit/best-the-ballbearer-build/)

**Tasarım teorisi ve psikoloji**
- [Schreiber: Game Balance Concepts, Level 3](https://gamebalanceconcepts.wordpress.com/2010/07/21/level-3-transitive-mechanics-and-cost-curves/) · [Rosewater: Design 103](https://magic.wizards.com/en/news/making-magic/design-103-2006-11-06) · [Rosewater: Psychological Reactions](https://magic.wizards.com/en/news/making-magic/psychological-reactions) · [Rosewater: Twenty Years, Twenty Lessons](https://magic.wizards.com/en/news/making-magic/twenty-years-twenty-lessons-part-1-2016-05-30) · [Kinstler: No Gain from Pain](https://www.gamedeveloper.com/design/card-games-no-gain-from-pain-part-1) · [outof.games: Overload](https://outof.games/realms/hearthstone/3um/is-overload-a-good-keyword/)
- [Brown ve ark., JEL 2024](https://www.aeaweb.org/doi/10.1257/jel.20221698) · [Walasek ve ark.](https://wrap.warwick.ac.uk/185745) · [Kahneman, Knetsch ve Thaler 1990](https://web.mit.edu/curhan/www/docs/Articles/15341_Readings/Behavioral_Decision_Theory/Kahneman_et_al_1990_Experimental_tests.pdf) · [Wikipedia: Endowment effect](https://en.wikipedia.org/wiki/Endowment_effect) · [Kamleitner ve Hölzl 2009](https://social-econ-psych.univie.ac.at/fileadmin/user_upload/p_wp_psy/files/Downloads_EK/Kamleitner_Hoelzl_2009_Cost_Benefit_Associations_and_Financial_Behavior_APIR.pdf) · [Psychology of Games: WoW dinlenme sistemi](https://www.psychologyofgames.com/2010/03/framing-and-world-of-warcrafts-rest-system/) · [Game Informer: Sid Meier](https://gameinformer.com/b/news/archive/2010/03/12/sid-meier-gamers-arent-logical) · [Riot: counterplay](https://www.leagueoflegends.com/en-us/news/dev/quick-gameplay-thoughts-may-14/) · [NN/g: onay diyalogları](https://www.nngroup.com/articles/confirmation-dialog/) · [Channelfireball](https://strategy.channelfireball.com/home/top-10-over-and-underrated-mtg-commons-in-dominaria-united-limited)

**ERIGONE [proje]**
- `Docs/Odul-Rezonans-Katalogu.md` · `Docs/KirilmaOlcer/taban.md` · `Docs/KirilmaOlcer/kol.md` · `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaTaban_rewards.csv` ve `_final.csv` · `Docs/Denge-Protokolu.md` · `Docs/Kirilma-Tasarimi.md` (1, 5.1, 5.3, 6.2) · `Assets/Scripts/Managers/BossRewardManager.cs` · `Assets/Scripts/Managers/StartLoadoutManager.cs` · `Assets/Scripts/Managers/RoundManager.cs`

