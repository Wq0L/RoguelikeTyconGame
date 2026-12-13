# İmleçle / tıklayarak SABİT hedefe vurulan başarılı roguelite ve incremental oyunlar: tasarım + oyuncu hisleri

Kapsam: Nodebuster, Peglin, Cookie Clicker, (the) Gnorp Apologue, A Game About Feeding A Black Hole (yeni imleç oyunu, Aralık 2025).
Okuma kuralı: "Cited Findings" altındaki her madde kaynakta görüldü (kaynak linki yanında). "Inferences" altındakiler benim yorumum. ERIGONE'a dönük yorumlar "(ERIGONE)" diye işaretli.
Steam yorum sayfaları 2026-12-12'de "en faydalı" (toprated) sırayla okundu. Alıntılar kısa tutuldu, her yorumcudan en çok bir alıntı alındı. Saat = yorumcunun Steam'deki oynama süresi.
Not: vaporlens.app sayfaları yapay zekâyla üretilmiş yorum özetleridir (ikincil kaynak). Ağırlıklar (0–1) bir temanın yorumlarda ne sık geçtiğini gösterir, oran değildir.

## 0. Başarı doğrulaması ve oyun seçimi

### Takeaway
Beş oyunun beşi de Steam'de "Very Positive" veya üstünde. Satış sayıları yalnız üçüncü taraf tahminleri (Valve yayımlamıyor). Ama Nodebuster, Peglin ve Cookie Clicker yüz binlerin üstünde, Black Hole ise on binlerde. ERIGONE'a en yakın akrabalar Nodebuster ile Black Hole: imleç sabit hedeflerin üstünde gezer ve kendiliğinden hasar verir. Peglin sabit hedefe "nişan alma" ve kalıntı sinerjisi açısından en yakın roguelite.

### Cited Findings
- **Nodebuster** (Goblobin, 13 Ağu 2024, 2,99 €): imleç geometrik "node"ların üstüne gelince alan hasarı verir. — [Mancunion](https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/), [Laura Michet](https://blog.lauramichet.com/played-nodebuster/)
- Nodebuster Steam'de "Overwhelmingly Positive", yaklaşık 13,8 bin yorum. — [Discord oyun sayfası (13.872)](https://discord.com/game/nodebuster-1286114577439920150), [steambase](https://steambase.io/games/nodebuster/reviews)
- Nodebuster için yaklaşık 338,5 bin satış tahmini var. Bu bir toplayıcı sitenin "orta güven" tahmini, ayrıca doğrulanmadı. — [raijin.gg](https://raijin.gg/app/3107330/Nodebuster)
- **Peglin** (Red Nexus): Steam'de "Very Positive", yaklaşık 15,9 bin yorum, kabaca %84 olumlu. Bu sayılar arama özetinden alındı, mağaza sayfası doğrudan açılamadı. — [Steam mağaza](https://store.steampowered.com/app/1296610/)
- Peglin erken erişimin ilk haftasında 80.204 adet sattı (17,99 $). — [How To Market A Game](https://howtomarketagame.com/2022/05/04/how-peglin-made-1049413-in-1-week/.)
- SteamSpy Peglin için 500 bin–1 milyon sahip tahmini veriyor. Bu sayı ücretsiz verilen kopyaları da kapsıyor. — [SteamSpy](https://www.steamspy.com/dev/Red+Nexus+Games+Inc.)
- **Cookie Clicker** Steam'de "Overwhelmingly Positive". Ağustos 2026'da 92.708 yorumun 89.390'ı olumluydu. — [steambase](https://steambase.io/games/cookie-clicker/reviews)
- Cookie Clicker çıkıştan bir gün sonra bu puana ulaştı. — [PC Gamer](https://www.pcgamer.com/cookie-clicker-has-overwhelmingly-positive-reviews-on-steam-because-it-deserves-it)
- Cookie Clicker satış tahminleri birbirini tutmuyor: yaklaşık 2,5 milyon ([raijin.gg](https://raijin.gg/app/1454400/Cookie_Clicker)) ile yaklaşık 6,75 milyon ([vaporlens](https://vaporlens.app/app/1454400/cookie_clicker/stats/details)) arasında.
- **(the) Gnorp Apologue** (Myco, 14 Ara 2023, 7 $): "Overwhelmingly Positive", 7.027 İngilizce yorum. Bu sayı arama özetinden alındı, doğrudan açılmadı. — [Steam](https://store.steampowered.com/sub/518839), [vaporlens](https://vaporlens.app/app/1473350/the_gnorp_apologue.md)
- **A Game About Feeding A Black Hole** (15 Ara 2025) Steam'de "Very Positive". 15 Kas 2026'da 3.612 yorum vardı. Yorum başına 20–40 kopya varsayımıyla 72 bin–144 bin satış tahmini var (kaynak 2 kat sapabileceğini söylüyor). — [Steam Page Analyzer](https://www.steampageanalyzer.com/games/3694480), [vaporlens](https://vaporlens.app/app/3694480/a_game_about_feeding_a_black_hole.md)
- Black Hole yorumcuları oyunun tek girdisini fareyi tahtada gezdirmek olarak anlatıyor: "move the mouse in circles" (Efrenmanuel, önermiyor, 2,6 sa). — [Steam yorumları](https://steamcommunity.com/app/3694480/reviews/?browsefilter=toprated&l=english)
- Nodebuster'a benzeyen 2025 oyunu DEFRAG küçük kalmış: 563 yorumun %94'ü olumlu, bu yüzden listeye alınmadı. — [nodal.gg](https://nodal.gg/game/defrag-4028640)

### Inferences
- Cookie Clicker bir roguelite değil. "Ascension" sıfırlama döngüsü yüzünden alındı; buradan "run arası kalıcı güç" dersi çıkar.
- Gnorp Apologue'da hedef sabit bir kaya ve oyun sıfırlanan "run"larla ilerliyor. Ama imleç yok, oyuncu izleyen taraf. "Bedelli yükseltme" konusunda en öğretici örnek bu oyun.

### Gaps
- Ballionaire ve Ball x Pit da sabit hedefli, yerleştirme/komşuluk sinerjili başarılı roguelite'lar ama bütçe yüzünden araştırılmadı. Ballionaire'in tahtaya yerleştirilen tetikleyicileri ERIGONE'un rezonansına çok yakın; ayrıca bakılmalı.
- SteamDB ve Gamalytic otomatik erişime kapalı, resmî satış sayısı bulunamadı.

## 1. Sinerji / kombinasyon sistemleri

### Takeaway
Sinerji en derin Peglin'de: kalıntılar ve küreler birlikte çarpan zinciri kuruyor. İkinci derin örnek Gnorp: katmanlı birimler ve yetenekler birleşiyor. Nodebuster ve Black Hole'da sinerji neredeyse yok, ilerleme stat yığmaktan ibaret. Oyuncuların ana şikâyeti de tam bu sığlık.

### Cited Findings
- **Peglin:** Arketipler ve parçaları:
  - Kritik: Crit-i-cal, Matryoshka, Heavy Stone, Spinning Top.
  - Bomba: Bombast, Bomb-o-nomicon, Kaboom!.
  - İyileşme.
  - "Sonsuz tur": Spinning Top, Refresher, Pocketwatch, en az %50 kritik şansı öneriliyor.
  - Durum etkileri: Poison, Weak, Blind.
  - Kaynak: [ludo.guide](https://www.ludo.guide/guide/peglin/items-equipment/relic-list-synergies)
- **Peglin** (Adrian Hon): Bazı küreler diğerlerini çarpar. Bir kalıntının gücü elinde o küreden kaç tane olduğuna göre büyür, bazıları kürenin düştüğü yere göre hasarı değiştirir. En iyi build'ler düşmanı birkaç sekmede temizler. — [Adrian Hon](https://adrianhon.substack.com/p/peglin)
- **Peglin:** Oyuncular sinerji bulmayı en büyük keyiflerden biri olarak anlatıyor (ağırlık 0,14). — [vaporlens Peglin](https://vaporlens.app/app/1296610/peglin.md)
- **Peglin:** "Pek çok küre ve kalıntı yalnız belirli eşiyle işe yarıyor" şikâyeti var (0,05). — [vaporlens Peglin](https://vaporlens.app/app/1296610/peglin.md)
- Bir oyuncuya göre top–kalıntı etkileşimleri nişan almayı tamamen önemsiz kılıyor (GhD, öneriyor, 87 sa). — [Steam](https://steamcommunity.com/app/1296610/reviews/?browsefilter=toprated&l=english)
- **Gnorp (geliştiricinin niyeti):**
  - Her mekanik tek başına basit, derinlik katmanların etkileşiminden geliyor.
  - Her yükseltme kendi gnorp türünün davranışını değiştiriyor ve isteğe bağlı.
  - Her yetenek yeni bir şey açıp diğer yetenek/yükseltmelerle birleşmeli. Geliştirici bunu her yetenekte başaramadığını söylüyor.
  - Birimler durum etkileri, asimetrik ölçekleme ve menzil profilleriyle ayrışıyor.
  - Çarpan sahip olunan gnorp sayısına bağlı. Yükseltme sayısına bağlamak "her şeyi satın aldırdığı" için reddedilmiş.
  - Oyuncular bir açıkla 31 yetenek puanına çıktı.
  - Kaynak: [Game Developer röportajı](https://gamedeveloper.com/design/interview-the-gnorp-apologue)
- **Gnorp:** Oyuncular yetenek–yükseltme sinerjilerini öne çıkan özellik sayıyor. Ama birçok yetenek gölgede kalıyor ya da işe yaramıyor, asit ve roketler fazla güçlü. — [vaporlens Gnorp](https://vaporlens.app/app/1473350/the_gnorp_apologue.md)
- **Nodebuster:** Yarı oyuna kadar hasar veren tek şey imleç. Toplamda yalnız üç "yetenek" var. — [Laura Michet](https://blog.lauramichet.com/played-nodebuster/)
- **Nodebuster:** Birden çok para birimi var:
  - bits (kırmızı düşman),
  - nodes (mavi düşman),
  - cores (boss),
  - processor (sarı düşman),
  - netcoin (bit'ten düşük oranla çevriliyor).
  - Kaynak: [Mancunion](https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/)
- **Cookie Clicker:** Cennet ağacında Synergies Vol. I (222.222 çip), Vol. II (2,222 milyon) ve Chimera adlı sinerji düğümleri var. — [Cookie Clicker Wiki](https://cookieclicker.wiki.gg/wiki/Ascension)
- **Cookie Clicker:** Geç oyunda anlamlı ilerleme neredeyse tamamen Golden Cookie kombolarına bağlı: "meaningful progress becomes almost completely dependent on Golden Cookie combos." (Regulus Corneas, önermiyor, 256 sa) — [Steam olumsuz](https://steamcommunity.com/app/1454400/negativereviews/?browsefilter=toprated&l=english)
- **Black Hole:** Yükseltmeler elektrikli asteroidlere, kırıcılara, kütleye, aylara ve gezegenlere dokunuyor. Aylar geçici ve süreleri uzatılamıyor. — [Steam yorumları](https://steamcommunity.com/app/3694480/reviews/?browsefilter=toprated&l=english)

### Inferences
- Sinerjisi olmayan imleç oyunları (Nodebuster, Black Hole) çok iyi satsa da en sık eleştiri "karar yok" oluyor. Sinerjisi derin olan Peglin'de ise eleştiri "sinerji nişanı ve kararı önemsizleştiriyor"a kayıyor.
- (ERIGONE) Rezonans ile imleç konumu birbirine bağlı kalmalı. Rezonans gücü imlecin nerede durduğunu önemsiz kılarsa Peglin'deki "aiming irrelevant" şikâyeti bizde "imleç önemsiz" olarak tekrar eder.
- (ERIGONE) Gnorp'un "çarpanı yükseltme sayısına bağlama, her şeyi satın aldırır" dersi kalıcı ağaç düğümleri için de geçerli.

### Gaps
- Peglin'de tam olarak hangi kalıntıların komşuluk/konum tabanlı olduğu doğrulanmadı (wiki dizin sayfası etki metni vermiyor).

## 2. Etki ve ödül yapısı (ne seçiliyor, ne sıklıkla, kaç seçenek)

### Takeaway
Nodebuster, Black Hole ve Cookie Clicker'da seçim yok; tek bir ağaçta satın alma var. Peglin ve Gnorp'ta seçim var ama rastgele. Peglin'de her savaş sonrası küre, sandıkta ve minibossta kalıntı, bossta garanti güçlü kalıntı. Oyuncu hisleri: Nodebuster'da sürekli ilerleme "dopamin" diye övülüyor. Black Hole'da ağaç "zorunlu yol" diye eleştiriliyor.

### Cited Findings
- **Nodebuster:** "Breach" oturumlarında para toplanıp oturum arasında yükseltme ağacına harcanıyor. Level atlayınca yetenek puanı, bossta "core" geliyor. Sonradan milestone ve lab sekmeleri açılıyor. — [Mancunion](https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/)
- **Nodebuster:** Düzenli ilerleme hissi en çok övülen ikinci tema (0,49). — [vaporlens Nodebuster](https://vaporlens.app/app/3107330/nodebuster.md)
- Bir Nodebuster yorumu: "Continuous progression scratches that itch." (mrfrazier, öneriyor, 9,9 sa) — [Steam](https://steamcommunity.com/app/3107330/reviews/?browsefilter=toprated&l=english)
- **Nodebuster:** Yükseltmelerin çoğu (özellikle zırh ve düşman hasarı) görsel geri bildirim vermiyor, oyuncu ne yaptığını göremiyor. — [Laura Michet](https://blog.lauramichet.com/played-nodebuster/)
- **Peglin:** Kalıntı kaynakları:
  - Sıradan kalıntılar sandıklardan çıkıyor.
  - Nadir kalıntılar miniboss'tan, nadiren sandıktan.
  - Boss Relic ve "yalnız dükkân" kategorileri var.
  - Kaynak: [Peglin Wiki](https://peglin.wiki.gg/wiki/Relics)
- **Peglin:** Boss ödülü güçlü bir kalıntıyı garanti ediyor. Kalıntı dükkânda pahalı, olay düğümlerinde ve gizli odalarda da çıkıyor. — [ludo.guide](https://www.ludo.guide/guide/peglin/items-equipment/relic-list-synergies)
- **Peglin:** Bir oyuncuya göre çoğu savaş işe yarar küre vermiyor, bu da build kurmayı engelliyor (Ze_eT, önermiyor, 138,9 sa). — [Steam](https://steamcommunity.com/app/1296610/reviews/?browsefilter=toprated&l=english)
- **Gnorp:** Run'lar kıt kaynakla ve sıralama bulmacalarıyla oynanıyor. Doğru sırayı bulmak sayıların kendiliğinden büyümesinden daha belirleyici. — [IncrementalDB](https://www.incrementaldb.com/community/review/940)
- **Gnorp:** Prestij/sıfırlama döngüsünde maksimuma 17 puanlık bir yetenek ağacı var. — [vaporlens Gnorp](https://vaporlens.app/app/1473350/the_gnorp_apologue.md)
- **Cookie Clicker:** Ascension'da kurabiye, bina ve sıradan yükseltmeler sıfırlanıyor. Prestij seviyesi, cennet çipi, cennet yükseltmeleri ve kalıcı yükseltme yuvaları kalıyor. — [Cookie Clicker Wiki](https://cookieclicker.wiki.gg/wiki/Ascension)
- **Cookie Clicker:** İlk ascension için önerilen hedef 365 cennet çipi (Legacy, Heavenly cookies, Heralds, kalıcı yuva I). İkinci için 2.185 çip öneriliyor. — [Cookie Clicker Wiki](https://cookieclicker.wiki.gg/wiki/Ascension)
- **Black Hole:** Ağaç dallı görünüyor ama maliyetler sırayı zorunlu kılıyor, pratikte doğrusal. — [Steam yorumları](https://steamcommunity.com/app/3694480/reviews/?browsefilter=toprated&l=english)
- Black Hole için bir yorum: "The entire skill tree could have been replaced with a button" (VanishedBlade, önermiyor, 2,3 sa). — [Steam yorumları](https://steamcommunity.com/app/3694480/reviews/?browsefilter=toprated&l=english)
- **Black Hole:** Doğrusal yetenek/yükseltme ağacı ikinci büyük olumsuz tema (0,36). — [vaporlens Black Hole](https://vaporlens.app/app/3694480/a_game_about_feeding_a_black_hole.md)

### Inferences
- "Seçimsiz ağaç" kısa bir oyunda (Nodebuster) kabul görüyor. Oyun uzayınca ya da maliyetler sırayı dayatınca (Black Hole) "düğme olsa da olurdu" tepkisi geliyor.
- (ERIGONE) Bizim karo kartı + saksı + ağaç + boss ödülü yapımız bu oyunların hepsinden daha çok seçim içeriyor. Asıl risk seçimin anlamsız olması, yani bir yolun baskın çıkması (Black Hole ağacı, Gnorp'ta tek geçerli build).
- (ERIGONE) Her yükseltmenin etkisi tarlada görünür olmalı (Michet'in eleştirisi).

### Gaps
- Peglin'de savaş sonrası kaç küre seçeneği sunulduğu ve sandıkta kaç kalıntı seçeneği olduğu kaynaklarda doğrulanamadı. Bildiğim kadarıyla 3 seçenek, ama kaynak yok.

## 3. Büyük / boss ödüllerine bağlı bedeller (bir şey alıp götüren ödüller)

### Takeaway
Bedelli yükseltmeyi oyunun merkezine koyan tek oyun Gnorp. Olumsuz yorumcular bunu en büyük şikâyetleri yapıyor:
- her yükseltmenin bir bedeli var,
- seçimler geri alınamıyor,
- uzun sıfırlamalar deneme yapmayı cezalandırıyor,
- ve sonuç olarak run'lar boşa gidiyor.

Peglin'de bedeller isteğe bağlı zorluk katmanı (Cruciball) olarak duruyor. Nodebuster'da "prestij = daha güçlü düşman ama daha çok ödül" takası var.

### Cited Findings
- **Gnorp:** Yorumcuya göre her yükseltmenin bir bedeli ya da kancası var: "EVERY upgrade in the game comes 'at a cost' or 'with a catch'." Saf yükseltme neredeyse yok (Lord Sampigans, önermiyor, 3,0 sa). — [Steam olumsuz](https://steamcommunity.com/app/1473350/negativereviews/?browsefilter=toprated&l=english)
- **Gnorp:** "since almost all actions are irreversible" (Gaming Enthusiast, önermiyor, 5,5 sa). — [Steam olumsuz](https://steamcommunity.com/app/1473350/negativereviews/?browsefilter=toprated&l=english)
- **Gnorp:** "each reset being too long to make the risk of experimentation worthwhile" (Methuselah, önermiyor, 24,5 sa). Aynı yorumcu oyunun çok sayı gizlediğini söylüyor. — [Steam olumsuz](https://steamcommunity.com/app/1473350/negativereviews/?browsefilter=toprated&l=english)
- **Gnorp:** "Means you fully wasted 1 Hour for absolutely nothing" (Daromar, önermiyor, 4,1 sa). — [Steam olumsuz](https://steamcommunity.com/app/1473350/negativereviews/?browsefilter=toprated&l=english)
- **Gnorp:** "Game makes me depressed, can't recommend." (Fresky, önermiyor, 12,1 sa). — [Steam olumsuz](https://steamcommunity.com/app/1473350/negativereviews/?browsefilter=toprated&l=english)
- **Gnorp:** "Build seçimi run'ı bozabiliyor" ikinci büyük olumsuz tema (0,40). Ardından gelenler:
  - prestij sistemi cezalandırıcı (0,25),
  - tuzak yetenekler,
  - geri alma yok,
  - super-shatter gibi zararlı yükseltmeler.
  - Kaynak: [vaporlens Gnorp](https://vaporlens.app/app/1473350/the_gnorp_apologue.md)
- **Gnorp (karşı ses):** "A steady growth of mechanical depth, which leads to actual invested decision making" (The Freaky Blinder, öneriyor, 13 sa). — [Steam](https://steamcommunity.com/app/1473350/reviews/?browsefilter=toprated&l=english)
- **Peglin Cruciball** (isteğe bağlı 20 kademe, kalıcı ceza). Bazı kademeler:
  - Kademe 6: düşman ve miniboss canı artıyor.
  - Kademe 7: savaş sonrası iyileşme %15'e iniyor.
  - Kademe 8: başlangıç altını yok.
  - Kademe 13: boss sonrası yalnız %50 iyileşme.
  - Kademe 14: azami can %15 eksik başlıyor.
  - Kademe 16: Horriball ile başlanıyor.
  - Kademe 18: dükkân ve "blood shop" fiyatları artıyor.
  - Kademe 20: her bossa özel zorlaştırma.
  - Kaynak: [Peglin Wiki Cruciball](https://peglin.wiki.gg/wiki/Cruciball)
- **Peglin:** Oyunda oyuncuya kendi hasar veren "Rigged Bomb" var (Cruciball 9'da kendine hasar 5'e çıkıyor). — [Peglin Wiki Cruciball](https://peglin.wiki.gg/wiki/Cruciball)
- **Peglin:** Wiki'de "Self-Damage" ve "Health" kalıntı kategorileri ile Cursed Mask, Curse of the Peglin King, Ring of Pain, Glorious SuffeRing adlı kalıntılar var. Etki metinleri okunamadı. — [Peglin Wiki Relics](https://peglin.wiki.gg/wiki/Relics)
- **Peglin:** Bir rehber hiçbir kalıntı için açık dezavantaj listelemiyor. — [ludo.guide](https://www.ludo.guide/guide/peglin/items-equipment/relic-list-synergies)
- **Peglin:** Oyuncular yüksek Cruciball'ı neredeyse tamamen şansa bağlı buluyor, kayıt oynatma (save-scum) gerektiğini söylüyorlar. "Yüksek Cruciball keyfi azaltıyor" tekrarlayan bir tema. — [vaporlens Peglin](https://vaporlens.app/app/1296610/peglin.md)
- **Nodebuster:** Boss yenince prestij artıyor. Prestij düşman statlarını yükseltiyor ama kaynak kazancını da artırıyor. — [Mancunion](https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/)
- **Nodebuster:** Yeni seviye fazla zorsa prestij oyuncuyu eski seviyelerde kasmaya zorlayabiliyor. — [vaporlens Nodebuster](https://vaporlens.app/app/3107330/nodebuster.md)
- **Cookie Clicker:** Ascension'ın kendisi bir bedel: her şey sıfırlanıyor, karşılığında kalıcı güç geliyor. Ayrıca bir sonraki ascension'ı yeni oyun gibi başlatan isteğe bağlı Challenge Mode var. — [Cookie Clicker Wiki](https://cookieclicker.wiki.gg/wiki/Ascension)

### Inferences
- Gnorp'ta bedelin kendisi değil şu üç şeyin birleşimi kötü his yaratıyor:
  - her şeyin bedelli olması,
  - geri alınamaması,
  - sonucun ancak 1 saat sonra görülmesi.
- Bu üçü birleşince oyuncu "boşa harcadım" ve "depresif" diye tepki veriyor.
- Peglin'de bedel isteğe bağlı ve run başında seçiliyor. Oyuncular buna karşı çıkmıyor; yalnız tepede zorluk şansa dönünce şikâyet geliyor.
- (ERIGONE) Bedelli boss ödüllerimiz (Bedelli Ödüller, Davranışa Adanış vb.) için:
  - bedelsiz seçenek hep yanında olmalı,
  - bedel run'ı kalıcı olarak bozmamalı,
  - bedelin sonucu aynı periyotta (3–4 tur içinde) görünür olmalı.
- Bu üç koşul Gnorp şikâyetlerinin tam tersi.

### Gaps
- Peglin'deki "Curse"/"Pain" adlı kalıntıların gerçek bedeli doğrulanamadı.
- "Blood shop"ta HP ile ödeme yapıldığı adından çıkarım, kaynakla doğrulanmadı.

## 4. Hedef HP / gereksinim ölçeklemesi ve sayı büyümesi

### Takeaway
Bu türün en yaygın sorunu güç eğrisinin gereksinim eğrisini geçmesi:
- Nodebuster'da "yavaş başlangıç → aşırı güçlü → AFK".
- Peglin'de "çok güçlü kombinasyon meydan okumayı siliyor".
- Black Hole'da tersi: "hiç güç sıçraması yok".
- Gnorp'ta üstel büyüme olmadığı için "büyük sayı görmeyeceksin" şikâyeti var.

Cookie Clicker'da sayılar astronomik ama prestij küp köküyle büyüyor, bu yüzden azalan getirili.

### Cited Findings
- **Nodebuster:** En büyük olumsuz tema dengesiz ilerleme (0,58): yavaş başlangıç, sonra aşırı güç, geç oyunda AFK kasma. Geç bosslar çok hızlı ölüp önemini yitiriyor. — [vaporlens Nodebuster](https://vaporlens.app/app/3107330/nodebuster.md)
- Laura Michet oyunun son 5 seviyesinde hiç ölme riski yaşamadığını yazıyor. Son 45 dakikada çatışma angaryaya dönmüş, düşmanlara bakmadan para toplamış. — [Laura Michet](https://blog.lauramichet.com/played-nodebuster/)
- Nodebuster için başka yorumlar:
  - "Progression is very unbalanced." (Avatar of Frost, önermiyor, 3,4 sa)
  - Bir yorumcuya göre o noktadan sonraki ilerlemenin beceriyle ilgisi yok: "Further progression at that point has nothing to do with skill" (constantcompile, önermiyor, 7,3 sa)
  - Kaynak: [Steam olumsuz](https://steamcommunity.com/app/3107330/negativereviews/?browsefilter=toprated&l=english)
- **Nodebuster:** "Very chill with little challenge beyond the first hour." (peppage, öneriyor, 3,4 sa) — [Steam](https://steamcommunity.com/app/3107330/reviews/?browsefilter=toprated&l=english)
- **Peglin:** Cruciball düşman canını (kademe 6) ve boss canını (kademe 10) artırıyor. Wiki tam miktarı vermiyor. — [Peglin Wiki Cruciball](https://peglin.wiki.gg/wiki/Cruciball)
- **Peglin:** Dengesiz zorluk (0,18), "zorluk çok hızlı tırmanıyor" (0,10). — [vaporlens Peglin](https://vaporlens.app/app/1296610/peglin.md)
- **Peglin:** Adrian Hon'un tek galibiyeti, meydan okumayı silen aşırı güçlü bir kalıntı kombinasyonundan geldi. — [Adrian Hon](https://adrianhon.substack.com/p/peglin)
- Bir Peglin oyuncusu bunu olumlu gördü: "lots of room for funny power-creeping" (The Punasher, öneriyor, 57,7 sa). — [Steam](https://steamcommunity.com/app/1296610/reviews/?browsefilter=toprated&l=english)
- **Gnorp:** "No exponential or superexponential growth means that you will never see big numbers." (jagholin, önermiyor, 3,9 sa) — [Steam olumsuz](https://steamcommunity.com/app/1473350/negativereviews/?browsefilter=toprated&l=english)
- **Gnorp:** İlerleme çok hızlı yavaşlıyor (0,23), basit yükseltmeler saatlerce bekletiyor. Geç oyun sayı izlemeye dönüyor (0,17). — [vaporlens Gnorp](https://vaporlens.app/app/1473350/the_gnorp_apologue.md)
- **Gnorp:** Geliştirici binlerce gnorp ve on binlerce parçayı tek tek simüle ediyor. Ekran kalabalıklaşmasın diye büyümeyi yavaşlatmamış, incremental türünü doğru temsil etmek istemiş. — [Game Developer](https://gamedeveloper.com/design/interview-the-gnorp-apologue)
- **Cookie Clicker:** Kazanılan prestij = (tüm zamanlar pişen kurabiye ÷ 1 trilyon)^(1/3) − mevcut prestij. Her prestij seviyesi +%1 CpS veriyor. — [Cookie Clicker Wiki](https://cookieclicker.wiki.gg/wiki/Ascension)
- **Cookie Clicker:** Cennet yükseltmeleri 1 çipten 823.543 çipe kadar çıkıyor. Ağacın tamamı 74.938.145.064.647.592 çip. — [Cookie Clicker Wiki](https://cookieclicker.wiki.gg/wiki/Ascension)
- Cookie Clicker'da sayı büyümesinin hissi: "Number go up, brain give chemical." (Zepe15, öneriyor, 25.312 sa) — [Steam](https://steamcommunity.com/app/1454400/reviews/?browsefilter=toprated&l=english)
- **Black Hole:** "it never lets you feel like you got a nice power spike" (Kaa the Python, önermiyor, 1,1 sa). — [Steam](https://steamcommunity.com/app/3694480/reviews/?browsefilter=toprated&l=english)
- **Black Hole:** Bir yorumcuya göre delik büyüdükçe imleç/hasar büyümesi etkisini yitiriyor (Efrenmanuel, önermiyor, 2,6 sa). — [Steam](https://steamcommunity.com/app/3694480/reviews/?browsefilter=toprated&l=english)
- **Black Hole:** Karşıt bir görüş: "keeps up the pace of upgrading phenominally" (SUPAH_SCRUMPEH, öneriyor, 5,3 sa). — [Steam](https://steamcommunity.com/app/3694480/reviews/?browsefilter=toprated&l=english)

### Inferences
- Cookie Clicker'ın küp kök formülünde prestiji ikiye katlamak için 8 kat kurabiye gerekir (formülden matematiksel sonuç). Sayılar üstel büyürken kalıcı güç yavaş büyüyor; bu "sayı uçuyor ama ilerleme hissi dengeli" kalıbı.
- Oyuncular iki uçtan da şikâyet ediyor. Sıçrama yoksa sıkılıyorlar (Black Hole, Gnorp). Sıçrama gereksinimi ezerse ve risk sıfırlanırsa da sıkılıyorlar (Nodebuster son saat, Peglin aşırı kombinasyon).
- İstenen şey belirgin sıçramalar ve ardından yine yetişen bir gereksinim.
- (ERIGONE) Kota 10×1.45^n üstel ve Sınama boss'u periyodu kapatıyor. Bu, Nodebuster'ın "son 5 seviyede risk yok" sorununu önleyecek doğru yapı. Ama güçlü build'lerde kotanın baskı yaratmadığı daha önce ölçülmüştü; bu tam Nodebuster'ın düştüğü tuzak.

### Gaps
- Nodebuster ve Black Hole için gerçek HP sayıları ve büyüme oranları kaynaklarda yok.
- Peglin'de Cruciball can artışının yüzdesi wiki'de yazmıyor.

## 5. Build çeşitliliği nasıl yaratılıyor, oyuncular "aynı" mı "çeşitli" mi buluyor

### Takeaway
Hiçbir oyun build çeşitliliğinde tam övgü almıyor:
- Peglin arketiplerle çeşitlilik vaat ediyor ama oyuncular şunu söylüyor: RNG build kurmayı engelliyor, sınıflar aynı havuzu paylaşıyor, kalıntıların çoğu ancak özel build'de işe yarıyor.
- Gnorp'ta "yalnız birkaç build geçerli" (füze, roket, buz-ateş) en büyük olumsuz tema.
- Nodebuster'da "keşfedilecek build yok".

### Cited Findings
- **Peglin** arketipleri: kritik, bomba, iyileşme, sonsuz tur, durum etkileri. — [ludo.guide](https://www.ludo.guide/guide/peglin/items-equipment/relic-list-synergies)
- **Peglin:** Bir oyuncuya göre dört sınıf aynı küre/kalıntı havuzunu kullanıyor ve run'lar birbirine benziyor: "runs just feel the same" (GhD, öneriyor, 87 sa). — [Steam](https://steamcommunity.com/app/1296610/reviews/?browsefilter=toprated&l=english)
- **Peglin:** Ze_eT (önermiyor, 138,9 sa) şunları söylüyor:
  - nişan almak nadiren işe yarıyor,
  - kalıntıların çoğu ya işe yaramıyor ya da özel build istiyor,
  - yamalarla küre ve kalıntılar zayıflatılmış.
  - Kaynak: [Steam](https://steamcommunity.com/app/1296610/reviews/?browsefilter=toprated&l=english)
- **Peglin:** "Yetersiz çeşitlilik" teması (0,12) var: dört karakter ve üç bölge var, karakterlerin bir kısmı oynanabilir değil. — [vaporlens Peglin](https://vaporlens.app/app/1296610/peglin.md)
- Peglin'deki olumlu his: "I love seeing my crazy builds but I hate to see them end" (Ronald, öneriyor, 12,7 sa). — [Steam](https://steamcommunity.com/app/1296610/reviews/?browsefilter=toprated&l=english)
- **Peglin (eleştirmen):** Peg düzenlerinin çeşitliliği etkileyici değil, sürekli tekrar ediyor. — [GodIsAGeek](https://www.godisageek.com/reviews/peglin-review)
- **Gnorp:** Çok sınırlı geçerli build (0,41). Geçerli sayılanlar füze, roket ve buz-ateş. — [vaporlens Gnorp](https://vaporlens.app/app/1473350/the_gnorp_apologue.md)
- **Gnorp:** Aynı jagholin (önermiyor, 3,9 sa) gerçekten işe yarayan build'lerin az olduğunu söylüyor. — [Steam olumsuz](https://steamcommunity.com/app/1473350/negativereviews/?browsefilter=toprated&l=english)
- **Gnorp:** "progression feels non-linear and experimental." (IncrementalDB yorumcusu) — [IncrementalDB](https://www.incrementaldb.com/community/review/940)
- **Nodebuster:** "Very basic, no real decisions to make, no builds to explore" (Alebrelle, önermiyor, 3,4 sa). — [Steam olumsuz](https://steamcommunity.com/app/3107330/negativereviews/?browsefilter=toprated&l=english)
- **Nodebuster:** peppage (öneriyor, 3,4 sa) yükseltmeleri ilginç ama yeterince çılgın değil buluyor; daha aktif bir oyun da isterdi. — [Steam](https://steamcommunity.com/app/3107330/reviews/?browsefilter=toprated&l=english)
- **Nodebuster:** Sınırlı build çeşitliliği ve önemsiz stat maksimize etme şikâyeti (0,09). — [vaporlens Nodebuster](https://vaporlens.app/app/3107330/nodebuster.md)
- **Black Hole:** VanishedBlade (önermiyor) kendi oyun tarzını kuracak bir seçenek olmadığını söylüyor. Başka bir yorumcu yükseltme yolunu fiilen zorunlu buluyor: "The upgrade path is effectively forced" (aqulota, önermiyor, 3,9 sa). — [Steam](https://steamcommunity.com/app/3694480/reviews/?browsefilter=toprated&l=english)

### Inferences
- Bu türde çeşitliliği üç şey öldürüyor:
  - kalıntıların "yalnız eşiyle" işe yaraması (Peglin),
  - birkaç baskın yolun olması (Gnorp'ta roket/asit, ERIGONE ölçümlerinde de Hızlı Bilek ve hız+alan bulgusu),
  - ağaç maliyetlerinin sırayı dayatması (Black Hole).
- (ERIGONE) Karakter ya da başlangıç seçimi (çiftçi/tırpan) yalnız aynı havuza bir bonus eklerse Peglin'in "sınıflar boşa harcanmış potansiyel" eleştirisi tekrarlanır.

### Gaps
- Cookie Clicker'da build kavramı zayıf. Strateji farklılıkları (idle ile aktif kombo) için oyuncu hissi kaynağı bulunmadı.

## 6. Her run'ı yeni oyun gibi hissettiren ne (ya da neden hissettirmiyor)

### Takeaway
Bu oyunların çoğu "bir kez bitir" oyunu: Nodebuster 3–5 saat, Black Hole yaklaşık 2 saatlik ana hikâye, Gnorp yaklaşık 10–11 saat. Tekrar oynanabilirlik eksikliği övgüyle birlikte geliyor ("kısa ama tatlı"). Peglin gerçek roguelite olarak 20–50 dakikalık run'larla "bir run daha" hissi yaratıyor. Ama tekrarlanan peg düzenleri ve elitler yüzünden "run'lar aynı" eleştirisi de alıyor.

### Cited Findings
- **Nodebuster:** Süre ve oturum:
  - 2–7 saat, çoğu oyuncu tek oturumda %100'lüyor. — [vaporlens Nodebuster](https://vaporlens.app/app/3107330/nodebuster.md)
  - Eleştirmen 4 saatin biraz üstünde bitirdi. — [Mancunion](https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/)
- **Nodebuster:** Bir oyuncu tek oturumda bitirdi: "very addicting, finished the game in one sitting" (Patrick, öneriyor, 6,3 sa). — [Steam](https://steamcommunity.com/app/3107330/reviews/?browsefilter=toprated&l=english)
- **Nodebuster:** mrfrazier (öneriyor, 9,9 sa) hiçbir tekrar oynanabilirlik olmamasından yakınıyor; sonrası için daha çok içerik isteyen başka yorumlar da var. — [Steam](https://steamcommunity.com/app/3107330/reviews/?browsefilter=toprated&l=english)
- **Nodebuster:** Bir eleştiri, geç oyunda her seviyeye girip aynı yere konumlanmanın yettiği noktaya hızla gelindiğini söylüyor (Hudelf, önermiyor, 4,3 sa). — [Steam olumsuz](https://steamcommunity.com/app/3107330/negativereviews/?browsefilter=toprated&l=english)
- **Peglin:** Run'lar 20–50 dakika, başarılı bir run yaklaşık 1 saat. Kısa oturumlar daha keyifli bulunuyor. Anlamlı meta-ilerleme eksikliği sürtünme yaratıyor. — [vaporlens Peglin](https://vaporlens.app/app/1296610/peglin.md)
- **Peglin:** Bir oyuncu bırakamadığını söylüyor: "I can't stop playing this game." (Jxt09, öneriyor, 638,7 sa). — [Steam](https://steamcommunity.com/app/1296610/reviews/?browsefilter=toprated&l=english)
- **Peglin:** Aynı GhD yorumu (öneriyor, 87 sa) elit düşmanların durmadan tekrar ettiğini ve düşman/boss çeşitliliğinin az olduğunu söylüyor. — [Steam](https://steamcommunity.com/app/1296610/reviews/?browsefilter=toprated&l=english)
- **Peglin:** İçerik ince bulunuyor: "Content is pretty barebones." (Smoshi, öneriyor, 27,1 sa) — [Steam](https://steamcommunity.com/app/1296610/reviews/?browsefilter=toprated&l=english)
- **Peglin (eleştirmen):** Rahat bir run 30–40 dakika. Adrian Hon 6 saatte sistemlerin küçük bir kısmını anladı. — [Adrian Hon](https://adrianhon.substack.com/p/peglin)
- **Gnorp:** Ana hikâye yaklaşık 10 saat, %100 yaklaşık 35 saat. Kesin bir son var; bunu seven oyuncular da var (0,36). — [vaporlens Gnorp](https://vaporlens.app/app/1473350/the_gnorp_apologue.md)
- **Gnorp:** "some of your runs/resets will likely be useless" (spaceboyzoom, önermiyor, 35,4 sa). — [Steam olumsuz](https://steamcommunity.com/app/1473350/negativereviews/?browsefilter=toprated&l=english)
- **Cookie Clicker:** Her ascension yeni cennet yükseltmeleri açıyor (kalıcı yuvalar, başlangıç kiti vb.). Challenge Mode bir run'ı yeni oyun gibi başlatıyor. — [Cookie Clicker Wiki](https://cookieclicker.wiki.gg/wiki/Ascension)
- **Black Hole:** Ana kampanya yaklaşık 2 saat, %100 yaklaşık 5 saat, tipik oturum yaklaşık 30 dakika. Roguelike modu geliştiriliyor ya da vaat edilmiş. — [vaporlens Black Hole](https://vaporlens.app/app/3694480/a_game_about_feeding_a_black_hole.md)

### Inferences
- Bu türde başarı iki ayrı yoldan geliyor:
  - kısa ve sonu belli bir "tek seferlik dopamin" (Nodebuster, Black Hole, Gnorp),
  - kısa run'lu gerçek roguelite (Peglin).
- ERIGONE ikinci yolda: 50 tur, periyotlar, Sınama. Bu yüzden Peglin'in "aynı düzenler / aynı elitler" eleştirisi bizim için daha önemli.
- (ERIGONE) Tarla olayları (kaprisler), boss takvimi ve karo kartları run'ı yeni hissettirecek araçlar. Hedef bitkilerin ve tarlanın her run'da aynı görünmemesi gerekiyor.

### Gaps
- Reddit tartışmalarına (r/incremental_games, r/roguelikes) bütçe yüzünden doğrudan bakılmadı. His verisi Steam yorumları ve eleştirmenlerle sınırlı.

## 7. Oyuncular neyi sevdi, neyi sevmedi, neden: kendi sözleriyle

### Takeaway
- **Sevilen:** pürüzsüz ve sürekli ilerleme ("dopamin", "tatmin"), izlemesi ve dinlemesi keyifli görsel-işitsel geri bildirim, kısa ve dolgusuz süre, Peglin'de çılgın build'ler.
- **Sevilmeyen:**
  - Geç oyunun idle/AFK'ya dönmesi: imleci ortada bırakıp sekme değiştirmek (Nodebuster).
  - Karar ve build olmaması.
  - RNG'nin beceriyi ezmesi: "kumar makinesi" (Peglin).
  - Geri alınamaz bedeller ve uzun bekleme (Gnorp).
  - Güç sıçramasının olmaması (Black Hole).
  - Bağımlılık mizahı (Cookie Clicker).

### Cited Findings
**Nodebuster: sevilen**
- "The epitome of satisfaction." (Karmae, öneriyor, 4,7 sa) — [Steam](https://steamcommunity.com/app/3107330/reviews/?browsefilter=toprated&l=english)
- "pure dopamine machine beginning to end" (Mythrax, öneriyor, 6,4 sa) — [Steam](https://steamcommunity.com/app/3107330/reviews/?browsefilter=toprated&l=english)
- "Now I want more." (SenorPollo, öneriyor, 3,9 sa) — [Steam](https://steamcommunity.com/app/3107330/reviews/?browsefilter=toprated&l=english)
- "short but sweet." (Skarba, öneriyor, 3,6 sa) — [Steam](https://steamcommunity.com/app/3107330/reviews/?browsefilter=toprated&l=english)
- Eleştirmen: "It's pure dopamine until you reach the finish line." — [Mancunion](https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/)

**Nodebuster: sevilmeyen (geç oyun idle, kasma, beceri yok)**
- "You quite literally don't have to do ANYthing for the last hour" (The Razassin, önermiyor, 3,8 sa) — [Steam olumsuz](https://steamcommunity.com/app/3107330/negativereviews/?browsefilter=toprated&l=english)
- "I would tab in to start the nest round and tab back out." (NuggetMuncher, önermiyor, 4,1 sa) — [Steam olumsuz](https://steamcommunity.com/app/3107330/negativereviews/?browsefilter=toprated&l=english)
- "I'd recommend the first 50% of the game" (paralipsis, önermiyor, 5,0 sa) — [Steam olumsuz](https://steamcommunity.com/app/3107330/negativereviews/?browsefilter=toprated&l=english)
- "It's just too short, uneven, and - by the end - uninteresting" (Hudelf, önermiyor, 4,3 sa) — [Steam olumsuz](https://steamcommunity.com/app/3107330/negativereviews/?browsefilter=toprated&l=english)
- "not very visually rewarding even at the end" (northwashington, önermiyor, 4,3 sa) — [Steam olumsuz](https://steamcommunity.com/app/3107330/negativereviews/?browsefilter=toprated&l=english)
- "Getting 100,000 red and 8,000 blue enemies killed is a chore" (GMBigKev, öneriyor, 4,5 sa). Aynı yorumcu kaynakların bir noktada değersizleştiğini söylüyor. — [Steam](https://steamcommunity.com/app/3107330/reviews/?browsefilter=toprated&l=english)
- Bir yorumcu ışık/yanıp sönme kapatma seçeneğinin çalışmadığını, bunun tehlikeli olduğunu yazıyor (Pimpmaster Bob, önermiyor, 3,1 sa). — [Steam olumsuz](https://steamcommunity.com/app/3107330/negativereviews/?browsefilter=toprated&l=english)
- Ekran sarsıntısı ve flaşlar rahatsızlık veriyor (0,09). — [vaporlens Nodebuster](https://vaporlens.app/app/3107330/nodebuster.md)
- Eleştirmen yalnız sayılar arttığı için devam ettiğini söylüyor: "I kept going pretty much only because the numbers were going up". Oyunu "zorlantının bir gösterimi" gibi bulmuş. — [Laura Michet](https://blog.lauramichet.com/played-nodebuster/)

**Peglin: sevilen ve sevilmeyen**
- Sevilen: Bağımlılık yapan "bir run daha" döngüsü (0,18), tekrar oynanabilirlik (0,15). — [vaporlens Peglin](https://vaporlens.app/app/1296610/peglin.md)
- Sevilmeyen: RNG'nin oyuna hükmetmesi en büyük olumsuz tema (0,24). — [vaporlens Peglin](https://vaporlens.app/app/1296610/peglin.md)
- "it feels more like a slot machine than it did before" (Twirwilliger, önermiyor, 25,5 sa). Aynı yorumcu kontrolün giderek azaldığını hissediyor. — [Steam](https://steamcommunity.com/app/1296610/reviews/?browsefilter=toprated&l=english)
- "Aiming where your orbs go rarely helps" (Ze_eT, önermiyor, 138,9 sa). Aynı yorumcu şunları da söylüyor:
  - Cruciball 20'de şanssız kazanılmıyor,
  - oyun eğlence yerine sinir bozucu.
  - Kaynak: [Steam](https://steamcommunity.com/app/1296610/reviews/?browsefilter=toprated&l=english)
- Aynı Ronald (öneriyor, 12,7 sa) build'lerinin bitmesini istemediği için sonsuz mod istiyor. — [Steam](https://steamcommunity.com/app/1296610/reviews/?browsefilter=toprated&l=english)
- Eleştirmen: "what I found delightful at first is now merely exasperating." Topu izlemenin uyuşturucu derecede rahatlatıcı olduğunu ama karar yerine izlemeye zaman harcandığını söylüyor. — [Adrian Hon](https://adrianhon.substack.com/p/peglin)

**Gnorp: sevilen ve sevilmeyen**
- "watching a bunch of cute little guys do things is extremely fun" (Morp43, öneriyor, 19,3 sa) — [Steam](https://steamcommunity.com/app/1473350/reviews/?browsefilter=toprated&l=english)
- "ive been gnorping all over the place for 72 hours straight." (Grindelsire, öneriyor, 109,5 sa) — [Steam](https://steamcommunity.com/app/1473350/reviews/?browsefilter=toprated&l=english)
- "I'm having to spend hours and hours in complete Idle" (Hellfire933, önermiyor, 9,2 sa). Yorumcu ayrıca perk ağacının çok pahalı ama az etkili olduğunu söylüyor. — [Steam olumsuz](https://steamcommunity.com/app/1473350/negativereviews/?browsefilter=toprated&l=english)
- "the core of this game is good but there's not much here" (Credge, önermiyor, 47,2 sa) — [Steam olumsuz](https://steamcommunity.com/app/1473350/negativereviews/?browsefilter=toprated&l=english)
- IncrementalDB yorumcusu oyun sonunu ağır ilerleyen bir angarya olarak anlatıyor. Bir rebirth'ten sonra deneyin işe yarayıp yaramadığını görmek için 1 saat beklemeyi bezdirici buluyor. — [IncrementalDB](https://www.incrementaldb.com/community/review/940)
- Gerçek idle değil, aktivite ve açık PC istiyor (0,23). Mekanikler opak, rehber gerekiyor (0,24). — [vaporlens Gnorp](https://vaporlens.app/app/1473350/the_gnorp_apologue.md)

**Cookie Clicker: bağımlılık mizahı ve zaman kapıları**
- "After 1077 hours I have finally obtained every achievement and I am free." (Apophis, öneriyor, 1.081 sa) — [Steam](https://steamcommunity.com/app/1454400/reviews/?browsefilter=toprated&l=english)
- "I had recovered, I was out." (emlyn_dewar, öneriyor, 388 sa; Steam çıkışına şaka yollu tepki) — [Steam](https://steamcommunity.com/app/1454400/reviews/?browsefilter=toprated&l=english)
- "This game has taken my life." (Larkerz, önermiyor, 7.627 sa) — [Steam olumsuz](https://steamcommunity.com/app/1454400/negativereviews/?browsefilter=toprated&l=english)
- "Gets boring at around 15000 hours." (Commander Grog, önermiyor, 18.138 sa; şaka) — [Steam olumsuz](https://steamcommunity.com/app/1454400/negativereviews/?browsefilter=toprated&l=english)
- Regulus Corneas (önermiyor, 256 sa) günde yaklaşık bir Sugar Lump sınırını aşırı kısıtlayıcı buluyor. — [Steam olumsuz](https://steamcommunity.com/app/1454400/negativereviews/?browsefilter=toprated&l=english)
- Gerçek teknik şikâyetler: bellek sızıntısı ve çökme (Paintbrush Poltergeist, 293 sa). Ücretsiz tarayıcı sürümüne kıyasla "parayı boşa harcadım" (Mercutian, 63,7 sa). — [Steam olumsuz](https://steamcommunity.com/app/1454400/negativereviews/?browsefilter=toprated&l=english)

**Black Hole: sevilen ve sevilmeyen**
- "just satisfying to watch and listen to" (AutumnEldermore, öneriyor, 3,3 sa) — [Steam](https://steamcommunity.com/app/3694480/reviews/?browsefilter=toprated&l=english)
- "lacks the satisfaction that comes with incremental games" (Ethan Redbeard, önermiyor, 5,0 sa) — [Steam](https://steamcommunity.com/app/3694480/reviews/?browsefilter=toprated&l=english)
- "all upgrades just increase numbers" (Calneon, önermiyor, 0,3 sa) — [Steam](https://steamcommunity.com/app/3694480/reviews/?browsefilter=toprated&l=english)
- Bölüm sonlarındaki çapraz tanıtım reklamları "ücretli oyunda sinsi" bulunuyor (Pumba, önermiyor, 7,8 sa). — [Steam](https://steamcommunity.com/app/3694480/reviews/?browsefilter=toprated&l=english)
- Tekrarlayan ve sıkıcı oynanış en büyük olumsuz tema (0,58). Keyifli/tatmin edici oynanış en büyük olumlu tema (0,61). — [vaporlens Black Hole](https://vaporlens.app/app/3694480/a_game_about_feeding_a_black_hole.md)

### Inferences
- **Ortak his haritası:**
  - İmleçle otomatik vurma çekirdeği ilk saatlerde "büyüleyici, rahatlatıcı, dopamin" diye övülüyor.
  - Oyuncu güçlendikçe ve hedef sabit kaldıkça çekirdek "imleci ortada bırak, sekmeyi değiştir" haline geliyor.
  - Olumsuz yorumların neredeyse hepsi bu geçişte yazılıyor.
- Ne kadar oynadıkları (3–7 saat) dikkat çekici: olumsuz yorumcular bile oyunu bitirmiş. "Sevdim ama son yarısı boş" tipik his.
- (ERIGONE) Daha önceki notlarda oyun testçileri his çalışmasını sevmişti, en büyük sorun dengeydi. Bu araştırma şunu destekliyor: imleç türünde his kolay kazanılıyor, kaybedilen şey geç oyunda kararın ve riskin sürmesi.
- (ERIGONE) Somut önlemler:
  - Kota/Sınama geç oyunda da gerçek risk taşımalı.
  - İmleç konumu geç oyunda da karar olmalı, "ortada dur" yetmemeli.
  - Flaş ve sarsıntı ayarları gerçekten çalışmalı (Nodebuster'daki erişilebilirlik şikâyeti).
  - Güç sıçramaları hissedilir olmalı.

### Gaps
- Nodebuster ve Peglin için Reddit'teki "one more run" ve "idle fatigue" tartışmaları doğrudan okunmadı.
- PC Gamer'ın Gnorp yazısının metni çekilemedi; yalnız başlığı biliniyor: "My new favorite idler...".
- Steam "en faydalı" sıralaması zamanla değişiyor. Alıntılar 2026-12-12 anlık görüntüsü; olumlu sayfadaki örneklem 10 yorumla sınırlı.
