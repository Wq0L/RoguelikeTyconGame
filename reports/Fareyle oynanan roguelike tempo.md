# Fareyi yürütmek için değeri tarlaya dağıt

Yalnız fareyle oynanan başarılı oyunlar imleci tehditle değil, değeri dağıtarak yürütüyor. Bu oyunlarda etki yalnız imlecin altında doğuyor, hedeflerin yerini oyun seçiyor, düşen kaynağa imleçle dokunmak gerekiyor ve bir run saati (can, yakıt ya da sayaç) durmayı pahalı kılıyor. Açılışı tek ve tıklamasız bir fiil, 15–60 saniyelik koşular ve hemen gelen bir ağaç alımı dolduruyor. Oyuncular en çok zayıf imlecin ekranı temizleyen bir güce dönüşmesini ve oyunun kısalığını övüyor. En sert eleştiri geç oyunun kendi kendine oynaması, yani imlecin ekranın ortasına park edilmesi. Bunun tersi olan zorunlu daire çizme ve toplama angaryası da cezalandırılıyor. ERIGONE'yi bu oyunlardan ayıran şey, hedeflerin yerini oyuncunun saksıyla seçmesi: ilk round'larda en iyi plan bütün üretim noktalarını tek tırpan alanının altına toplamak. Bot ölçümü bunu doğruluyor. R1'de gezen imleç sabit imleçten hiç fazla toplamıyor, R10'da ise iki katından fazla topluyor. ErkenTempoV1 denemesi R1 hasadını ikiye katladı ama R5'teki hareket getirisini +%45'ten +%8'e indirdi, çünkü kazancın çoğu duran oyuncuya gitti. Bu yüzden ERIGONE'nin yeni bir ceza sistemine ihtiyacı yok. İhtiyacı olan, R10'da zaten çalışan uzamsal baskıyı R1'e çekmek: aynı arzı tek alana sığmayan daha çok noktaya dağıtmak, rastgele karoların saksıları ayırmasına izin vermek, açılışa oyunun yerleştirdiği küçük hedefler koymak ve olgunluk kıpırdamasını gerçek bir değere bağlamak. Hız-hasar bağı, durana can kaybı ve tıklama gibi el becerisi araçları 52 dakikalık, dinlendirici bir run'da yorgunluk ve ton riski taşıyor. Bundan sonra her tempo değişikliği hem hasat/sn hem gezen/sabit farkıyla ölçülmeli.

**Okuma notu (güven etiketleri).** **[doğrulandı]**: mağaza sayfası, yama notu, wiki ya da geliştirici sitesi okundu. **[inceleme]**: basın ya da oyuncu incelemesi, yani tek kişinin görüşü. **[özet]**: yalnız arama sonucu özeti görüldü, sayfa açılamadı. **[hayran]**: yöntemini belirtmeyen hayran rehberi. **[izlenim]**: Vaporlens'in Steam yorumlarından makineyle çıkardığı tema; sayılar göreli bahsedilme sıklığı, sayım değil. **[tahmin]**: üçüncü taraf satış ya da hasılat tahmini; Valve satış rakamı yayımlamıyor. **[hesap]**: bizim aritmetiğimiz ya da çıkarımımız. **[proje]**: ERIGONE bot ölçümü, kodu ve kullanıcı kararları; araştırma bulgusu değil, uygulama bölümünün girdisi. **[öneri]**: bu raporun önerdiği hedef değer; hiçbir kaynaktan gelmiyor ve kullanıcı onayı bekliyor. Steam puanları 3 Aralık 2026'da mağaza sayfalarından okunan anlık değerler ve aksi belirtilmedikçe yalnız İngilizce yorumları sayıyor. Oyuncu yorumları doğrudan alıntılanmadı, Türkçe özetlendi.

## Tıklamasız hover oyunları, el becerisi isteyen imleç oyunlarından büyük

Fareyle oynanan oyunların ticari kanıtı iki aileye ayrılıyor. Birincisi, imleci hedeflerin üstünde gezdirerek (hover) hasat ettiren kısa artımlı oyunlar. Ailenin başını Nodebuster çekiyor. 13 Ağustos 2024'te çıkan oyun 10 756 İngilizce yorumun **%97**'sinden olumlu puan alıyor **[doğrulandı]** ([Steam: Nodebuster](https://store.steampowered.com/app/3107330/Nodebuster/)). Üçüncü taraf bir izleyici bütün dillerde 14 031 yorum ve **~338 bin kopya** tahmin ediyor **[tahmin, orta güven]** ([Raijin](https://raijin.gg/app/3107330/Nodebuster)). Benzer oyun listeleri Keep on Mining!, Forage Wizard ve Void Miner'ı onunla aynı grupta topluyor ([gg.deals](https://gg.deals/game/nodebuster/similar-games/)). Topluluğun bu türe "Nodebuster-like" dediğini ise yalnız bir hayran rehberi söylüyor **[hayran]** ([Mejoress](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/)). Keep on Mining! (bundan sonra KoM) 3 139 İngilizce yorumun **%91**'inden olumlu puan alıyor ([Steam: KoM](https://store.steampowered.com/app/3769130/Keep_on_Mining/)). Geliştiricisi Ağustos 2025'te 100 binden fazla satış bildirdi **[doğrulandı]** ([KoM duyurusu, 2025-08-16](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/1808061939401719)). İkinci aile, imlecin kahramanın kendisi olduğu aksiyon roguelite'ları. Desktop Survivors 98 (DS98) 1 356 yorumun **%94**'ünden, Cursorblade 1 014 yorumun **%85**'inden olumlu puan alıyor **[doğrulandı]** ([Steam: DS98](https://store.steampowered.com/app/3339780/Desktop_Survivors_98/); [Steam: Cursorblade](https://store.steampowered.com/app/2449040/Cursorblade/)). DS98 için tahmin ~60 bin kopya **[tahmin]** ([SteamData.ai](https://steamdata.ai/game/3339780)). Yorum sayısıyla ölçülünce hover ailesinin büyükleri imleç-kahraman oyunlarının 3–10 katı **[hesap]**.

Listede yanıltıcı olabilecek üç oyun var. Space Rock Breaker 2 795 İngilizce yorumun %96'sından olumlu puan alıyor; bir izleyici bütün dillerde 4 884 yorum sayıyor ([Steam: Space Rock Breaker](https://store.steampowered.com/app/4035270/Space_Rock_Breaker/); [Raijin: SRB](https://raijin.gg/app/4035270/Space_Rock_Breaker)). Ama bir incelemeye göre oyuncu gemiyi yönetiyor ve fare isteğe bağlı **[inceleme, tek kaynak]** ([Missi the Achievement Huntress: SRB](https://www.missitheachievementhuntress.com/space-rock-breaker-review/)). Bu yüzden imleç örneği sayılmamalı, yalnız süreli koşu yapısı için kullanılabilir. Leaf Blower Revolution 22 681 yorumla listenin en büyüğü, ama üfleyicinin fareyi izleyip izlemediği doğrulanamadı ([Steam: Leaf Blower Revolution](https://store.steampowered.com/app/1468260/Leaf_Blower_Revolution__Idle_Game/)). (the) Gnorp Apologue (7 463 yorum, %95) ise bir karşıtlık. Oyuncu taşa vuruyor, parçaları gnorp'lar topluyor ve mağaza sayfası hiçbir imleç hareketinden söz etmiyor ([Steam: Gnorp Apologue](https://store.steampowered.com/app/1473350/)). Steam dışındaki iki dev örnek, hareket eden ve toplayarak büyüyen bir alanın kitlesel çekiciliğini gösteriyor. Agar.io Aralık 2016'ya kadar **113 milyon** mobil indirmeye ulaştı ([Wikipedia: Agar.io](https://en.wikipedia.org/wiki/Agar.io)). Hole.io'nun App Store puanı ~2 milyon değerlendirmeden 4,6 ([App Store: Hole.io](https://apps.apple.com/app/hole-io/id1389111413)). İkisi de beceri ve rekabet odaklı, ağaçlı artımlı oyunlar değil.

Başarılı hover oyunlarının ortak profili belirgin: fiyat 5 doların altında, toplam süre 2–5 saat, mağazada kendini kısa artımlı oyun diye tanıtma, pasif ve tıklamasız tek bir fiil ve derinliğin el becerisinde değil ağaçta durması **[hesap]**. Bu örneklemde 50 dakikalık tek bir run'ı olan imleç oyunu yok. Mouselash bile koşularının 30 dakikanın altında kaldığını söylüyor (geliştirici iddiası) ([Steam: Mouselash](https://store.steampowered.com/app/3210870/Mouselash/)). ERIGONE'nin run uzunluğunun bu türde doğrudan bir emsali bulunmuyor.

| Oyun | Çıkış | Steam (3 Ara 2026) | İmlecin işi | Hareketi ne zorluyor | Yapı |
|---|---|---|---|---|---|
| Keep on Mining! | 30 Tem 2025 | %91 / 3 139 | Kazı alanı imleci izler, tıklama yok; alandaki kaya yardımcı kazma doğurur | Kayalar tarlaya yayılı; her yetenek kartı kaya canını artırır | Sayaçlı kısa oturum (ilk 15 sn, tek inceleme), ağaç, sonra boşta çalışan Maden |
| Nodebuster | 13 Ağu 2024 | %97 / 10 756 | Nişangâh alanı düzenli aralıkla vurur | Düşmanlar istila eder, can azalır, düşen kaynak toplanmalı | Can bitene ya da boss ölene dek; ağaç; geç oyun yarı boşta |
| Chop Chains | 2026 | küçük (bir anlık görüntüde 33 yorum) | Ağacın üstünde gezdirerek keser | Ağaçlar dağınık doğar; hedef seçimi sonradan açılan bir kilit | Artımlı |
| Timber Rush | 17 Mar 2026 | %85 / 1 882 | Büyük ağaca vurur (girdi türü belirtilmemiş) | Ekranı mıknatıslayan kütük, dağınık ödüle işaret ediyor | Artımlı roguelite, ağaç |
| Desktop Survivors 98 | 20 May 2025 | %94 / 1 356 | İmleç kahramandır, mermilerden kaçar | İmlece yönelen tehdit | Rastgele odalarda kısa run'lar |
| Cursorblade | 6 Kas 2023 | %85 / 1 014 | İmleç kılıçtır, her temas hasar verir | Hız hasar demek; düşman saldırıları | Her dalga sonunda 3 silahtan biri |
| I Only Moved My Mouse | 6 Kas 2026 | %75 / 29 (çok yeni) | Bıçağın kenarı keser | Fare bırakılınca bıçak kendi döner, %60 güçle | 100 aşama; her 5'te elit, her 10'da boss |
| Agar.io | 2015 | 113 M mobil indirme (Ara 2016) | Hücre imlece doğru gider | Yem dağınık, kütle erir, büyüyen hücre yavaşlar | Tek can, tek run |
| Hole.io | 2018 | App Store 4,6 (~2 M puan) | Sürüklenen delik nesneleri yutar | Nesneler şehre dağınık, maç süreli | Süreli maç |

Tablo kaynakları: ilgili Steam mağaza sayfaları ([Chop Chains](https://store.steampowered.com/app/4139720/Chop_Chains); [Timber Rush](https://store.steampowered.com/app/4298880/Timber_Rush/); [I Only Moved My Mouse](https://store.steampowered.com/app/5242350/I_Only_Moved_My_Mouse/)), geliştirici sitesi ([Missroot](https://missroot.com/i-only-moved-my-mouse/)), KoM sayacı için tek inceleme ([Missi: KoM](https://www.missitheachievementhuntress.com/keep-on-mining-review/)), Cursorblade ayrıntıları için [AUTOMATON](https://automaton-media.com/articles/newsjp/20231109-271413/), Nodebuster için [Laura Michet](https://blog.lauramichet.com/played-nodebuster/) ve [The Mancunion](https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/).

## İmleci dört şey yürütüyor: yerel etki, dağınık hedef, dokunulacak ödül, işleyen saat

### Aralıklı alan saldırısı konumu bir taahhüde çeviriyor

Türün temel grameri iki oyunda açıkça görülüyor. Nodebuster'da nişangâhın çevresinde kare bir alan var ve düzenli aralıkla gelen darbe anında alanla örtüşen her şey vuruluyor. Bir hedefi seçip darbeden hemen önce uzaklaşırsan onu ıskalıyorsun. Hareketin bir bedeli var ve ne zaman yerleşeceğine karar vermek gerekiyor **[inceleme]** ([The Stack](https://www.wurb.com/stack/archives/7797)). Oyunun yarısına kadar tek hasar kaynağı bu hover vuruşu **[inceleme]** ([Michet](https://blog.lauramichet.com/played-nodebuster/)). Bir eleştirmen oyunu ara sıra kendiliğinden hasar veren bir kare diye özetliyor: savaş pasif, kararları hareket taşıyor **[inceleme]** ([IncrementalDB: Nodebuster](https://www.incrementaldb.com/community/review/5808)). KoM'da imleç kayaların üstünde gezince kazı kendiliğinden oluyor. Alanın içindeki kayalar ayrıca kendi kendine kazan kazmalar doğuruyor **[doğrulandı]** ([Steam: KoM](https://store.steampowered.com/app/3769130/Keep_on_Mining/)). Bu yüzden taze kayaların üstünde olmak verimi katlıyor.

Cursorblade ikinci bir fiil kullanıyor. İmleç bir kılıç ve her temas hasar verdiği için hızlı hareket kısa sürede daha çok hasar demek. Bazı silahlar çizilen yol boyunca ateş ya da bomba bırakıyor **[inceleme]** ([AUTOMATON](https://automaton-media.com/articles/newsjp/20231109-271413/)). Cosmic Cursor da imleçle kaçıp ancak geminin silahı dolduğunda saldırmaya dayanıyor ([Steam: Cosmic Cursor](https://store.steampowered.com/app/2611750/Cosmic_Cursor/)). İki fiil iki farklı beceri istiyor. Aralıklı alan saldırısı oyuncuya "darbe geldiğinde nerede olacağım" kararını verdiriyor; buna **sıçrama** diyelim. Temas hasarı ise hızı ve rotayı beceriye çeviriyor; buna **süpürme** diyelim **[hesap]**. Darbesi olmayan ve alanın dışında değer bırakmayan bir hover ikisini de vermiyor. Park etme hatası tam olarak bu. ERIGONE'nin tırpanı sıçrama fiiline sahip: imlecin çevresindeki alana belli aralıkla otomatik vuruyor **[proje]**.

### Hedefin yerini oyun seçiyor ve değer tarlaya yayılıyor

Hareketi en güvenilir biçimde değerli kılan şey tehdit değil, dağınık ve süreli değer. KoM'da kayalar tarlaya yayılı ve her yetenek kartı kayaların canını artırıyor. Her güç kazanımı hedefleri biraz sertleştiriyor **[doğrulandı]** ([Steam: KoM](https://store.steampowered.com/app/3769130/Keep_on_Mining/)). Yükseltmeler kazı alanını büyütüyor ve cevher doğma sıklığını artırıyor **[izlenim]** ([Vaporlens: KoM](https://vaporlens.app/app/3769130/keep_on_mining)). Chop Chains'te ağaçlar gezdirerek kesiliyor ve tam sürümde istenen ağacı hedeflemeye yarayan bir Spawn Control kilidi var **[doğrulandı]** ([Steam: Chop Chains demo](https://store.steampowered.com/app/4170580)). Bu kilit, oyunun başında ağaçların oyuncunun seçmediği yerlerde doğduğunu gösteriyor **[hesap]**. Agar.io'da yem haritaya rastgele dağılıyor, hücreler zamanla kütle kaybediyor ve büyüdükçe yavaşlıyor. Durmak küçülmek demek ([Wikipedia: Agar.io](https://en.wikipedia.org/wiki/Agar.io)). Hole.io'da nesneler şehre dağınık ve maç süreli ([App Store: Hole.io](https://apps.apple.com/app/hole-io/id1389111413)).

Bütün örneklerde ERIGONE için kritik bir ortak nokta var: **hedefin nerede doğacağına oyun karar veriyor**. Oyuncuya bu kontrol ya hiç verilmiyor ya da Chop Chains'teki gibi sonradan satın alınan bir rahatlık olarak veriliyor **[hesap]**.

### Dokunulacak ödül ve işleyen saat durmayı pahalı kılıyor

İkinci araç, imlecin fiziksel olarak dokunması gereken ödül. Nodebuster'da yok edilen düşmanların bıraktığı kaynak nişangâhla süpürülüyor, sonraki yükseltmeler belli bir yarıçapta otomatik topluyor **[inceleme]** ([The Stack](https://www.wurb.com/stack/archives/7797)). Geliştirici çıkıştan üç hafta sonra otomatik toplama şansı veren bir yükseltme ekledi **[doğrulandı]** ([Nodebuster duyurusu, 2024-09-03](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/6240387642473407362)). Bir hayran rehberine göre toplanmayan kaynak tur bitince kayboluyor **[hayran]** ([Mejoress](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/)). Timber Rush'taki ekranı mıknatıslayan özel kütük, ödülün normalde dağınık durduğunu düşündürüyor **[doğrulandı / hesap]** ([Steam: Timber Rush](https://store.steampowered.com/app/4298880/Timber_Rush/)). Brotato aynı aracı affedici kuruyor: dalga bitince yerde kalan malzeme torbaya giriyor **[doğrulandı]** ([Brotato Wiki: Waves](https://brotato.wiki.spellsandguns.com/Waves)). Vampire Survivors'ta toplama yarıçapı bir yapı tercihine dönüşüyor. Mıknatıs eşyası yarıçapı genişletiyor ve aynı eşya bir silah evriminin parçası **[doğrulandı]** ([VS Wiki: Experience Gem](https://vampire-survivors.fandom.com/wiki/Experience_Gem)).

Üçüncü araç, işleyen bir run saati. Nodebuster'da can süre gibi azalıyor, ama kaynaklar canı neyin azalttığı konusunda anlaşamıyor. Biri temas diyor, biri öldürülemeyen düşmanın verdiği hasar, üçüncüsü ölümlerin nedenini anlayamadığını yazıyor ([The Stack](https://www.wurb.com/stack/archives/7797); [IncrementalDB: Nodebuster](https://www.incrementaldb.com/community/review/5808); [Michet](https://blog.lauramichet.com/played-nodebuster/)). Bu anlaşmazlık okunurluk sorununun kendisi **[hesap]**. Space Rock Breaker süreli koşu ve yakıt kullanıyor **[inceleme]** ([IncrementalDB: SRB](https://www.incrementaldb.com/community/review/8138)). I Only Moved My Mouse durmanın bedelini örneklemdeki tek sayıyla veriyor. Oyuncu fareyi bırakınca bıçak halkada kendiliğinden dönüyor ama **%60 güçle** **[doğrulandı]** ([Missroot](https://missroot.com/i-only-moved-my-mouse/)). Yani etkin oyun ~1,67 kat değerli **[hesap]**. Cookie Clicker'ın kısa süre görünen altın kurabiyeleri dikkati ödüllendiriyor. Golden Switch ise onları kapatıp pasif üretimi artırarak oyun tarzı seçimini açık bir takasa çeviriyor **[inceleme, topluluk kaynağı]** ([cookieclickercalc](https://cookieclickercalc.com/articles/idle-vs-active-play); [Steam rehberi](https://steamcommunity.com/sharedfiles/filedetails/?id=2591407770)).

### Rahatlatan yükseltmeler hareketi adım adım söndürüyor

Aynı oyunlar hareket baskısını zamanla bilerek gevşetiyor. Alan büyüyor, toplama otomatikleşiyor, yardımcı birimler ve dronlar geliyor, can çalma hasarı dengeliyor, boşta çalışan bir katman açılıyor. Nodebuster'ın sonunda dronlar ateş ediyor, kaynak geniş bir yarıçaptan kendiliğinden toplanıyor ve bir eleştirmene göre artık hiç hareket etmek gerekmiyor **[inceleme]** ([The Stack](https://www.wurb.com/stack/archives/7797)). Can çalma yeterince yükselince can barı azalmayı bırakıyor ([IncrementalDB: Nodebuster](https://www.incrementaldb.com/community/review/5808)). KoM'da açılan Maden kazıyı ve eritmeyi kendiliğinden yapıyor **[doğrulandı]** ([Steam: KoM](https://store.steampowered.com/app/3769130/Keep_on_Mining/)). Kongregate'ten Anthony Pecorella boşta oyunlarda oyuncu etkileşiminin edinimi hızlandırmak için tasarlandığını söylüyor ([Game Developer](https://gamedeveloper.com/design/the-rise-of-games-you-mostly-don-t-play)).

Bu oyunlarda aslında tek bir düğme ayarlanıyor: değerin ne kadarı imlecin erişiminin dışında duruyor **[hesap]**. Rahatlama ucuzsa hareket ölüyor. Pahalıysa ya da tavanı düşükse geç oyun yorucu bir süpürmeye dönüyor (bir sonraki bölümün konusu). Bu düğme yükseltme fiyatlarından kendiliğinden çıkmamalı, açıkça tasarlanıp ölçülmeli.

Kaynaklarda bulunmayanlar da önemli. Nodebuster, KoM, Cursorblade ya da Space Rock Breaker için geliştiricinin bu kuralları neden seçtiğini anlatan bir yazı ya da konuşma bulunamadı, yani bütün niyet mekanikten çıkarılıyor. Doğma hızı, alan boyutu ya da can azalma hızı için birincil kaynakta sayı yok. İmleç oyunlarında zayıf nokta, tek darbede rota zinciri, önceden haber verilen doğuş (altın kurabiye dışında) ya da risk bölgesi için kaynaklı bir örnek de bulunamadı.

## İlk dakikalar 15–60 saniyelik koşu ve hemen gelen alımla doluyor

Hover oyunlarının açılışı kısa koşulardan oluşuyor. Nodebuster yalnız iki ekranla açılıyor: yükseltme ağacı ve savaş oturumu. İçerik adım adım açılıyor, oturumlar başta etkin girdi istiyor ve oyun sona doğru boşta oynanabilir hale geliyor **[inceleme]** ([The Mancunion](https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/)). Arama özetlerine göre bir tur en fazla bir dakika sürüyor ve boss ~30 saniye sonra geliyor **[özet, doğrulanmadı]** ([Backloggd](https://backloggd.com/u/TrayKeyDan/review/2040755); [Higher Plain Games: Nodebuster](https://higherplaingames.com/pc/nodebuster-review/)). Bir hayran rehberi erken hedefi ~60 saniye hayatta kalmak diye koyuyor **[hayran]** ([Mejoress](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/)). KoM'da imleç ilk saniyeden kazıyor. Bir incelemeye göre ilk oturum sayacı **15 saniye** ve yükseltmelerle uzuyor **[inceleme, tek kaynak]** ([Missi: KoM](https://www.missitheachievementhuntress.com/keep-on-mining-review/)). Sayacın varlığını bir hile modunun sayaç ayarı dolaylı olarak doğruluyor ([Nexus Mods](https://www.nexusmods.com/keeponmining/mods/1)). Her yetenek puanında 3 karttan biri seçiliyor **[doğrulandı]** ([Steam: KoM](https://store.steampowered.com/app/3769130/Keep_on_Mining/)). Cursorblade her dalganın ardından 3 silahtan birini sunuyor, en fazla 6 silah taşınıyor **[inceleme]** ([AUTOMATON](https://automaton-media.com/articles/newsjp/20231109-271413/)). I Only Moved My Mouse her run'ı iki silah ve bir kart seçimiyle açıyor ([Steam: IOMMM](https://store.steampowered.com/app/5242350/I_Only_Moved_My_Mouse/)). Bir eleştirmen Space Rock Breaker'ı kolay, az beceri isteyen süreli bir mini oyunla ağaç alımının döngüsü diye anlatıyor; ilk prestij dört yükseltme aldırıyor **[inceleme]** ([IncrementalDB: SRB](https://www.incrementaldb.com/community/review/8138)).

Bu örneklerden çıkan açılış kalıbı şu: imleç birkaç saniye içinde bir şey yapıyor, hızla biten bir kısıt (can ya da sayaç) ilk koşuyu bitiriyor, ilk karar bir dakika içinde geliyor ve bir sonraki koşu görünür biçimde farklı oluyor **[hesap]**. İlk beş dakika tek bir uzun koşu değil, birkaç kısa koşu. Gerilim çok sayıda sistemden değil, işleyen saatten geliyor. Oyuncular da açılışı övüyor. Bir KoM oyuncusu oyunun en iyi kısmının ilk 20–30 dakika olduğunu yazıyor **[inceleme]** ([Steam yorumları: KoM](https://steamcommunity.com/app/3769130/reviews/?browsefilter=toprated)). Bir eleştirmen KoM – Worlds'ün oyuncuyu sürekli küçük kazançlarla beslediğini ve ilerlemenin uzun süre durmadığını söylüyor **[inceleme]** ([GamingHQ: KoM Worlds](https://gaminghq.eu/2026/04/01/keep-on-mining-worlds-review/)).

Yavaş başlangıç ikincil bir şikâyet. Nodebuster'da erken ilerlemenin yavaş olduğu, dengesiz ilerleme temasının içinde geçiyor ve can darboğazına bağlanıyor **[izlenim]** ([Vaporlens: Nodebuster](https://vaporlens.app/app/3107330/nodebuster)). Gnorp Apologue'da yavaş erken oyun ve sonraki adımın belirsizliği sürtünme olarak sayılıyor **[izlenim]** ([Vaporlens: Gnorp Apologue](https://vaporlens.app/app/1473350/the_gnorp_apologue)). KoM – Worlds için 0–2 saatlik yorumcuların ~%79, 2–10 saatlik yorumcuların ~%95 olumlu olduğunu söyleyen bir özet görüldü, ama aracın etiketleri tutarsız göründüğü için bu yalnız bir yön işareti **[özet]** ([Vaporlens: KoM Worlds](https://vaporlens.app/app/4286550/keep_on_mining_worlds/stats/details)). Laura Michet'in eleştirisi açılış için ayrı bir ders taşıyor. Nodebuster'da hover dışındaki hasar mekanikleri ancak oyunun yarısında açılıyor ve çok az ([Michet](https://blog.lauramichet.com/played-nodebuster/)). Açılış yalnız stat artışıyla değil, erken gelen ikinci bir hareket nedeniyle de zenginleşmeli **[hesap]**.

ERIGONE'nin açılışı karar sıklığında artık bu bandın içinde **[proje]**. Güncel profilde (Run50_GecOyunV1) R1 45 saniye sürüyor, tırpan 3,0 saniyede bir vuruyor, hasat ~0,27/sn ve ilk karar 45. saniyede geliyor. ErkenTempoV1 denemesinin önerilen C varyantında R1 30 saniye, ilk level 15. saniyede, ilk kart ve ilk alım 30. saniyede, R1 hasadı 0,55/sn. Bu, KoM'un tek incelemeye dayanan 15 saniyelik ilk oturumuna ve Brotato'nun 20 saniyelik ilk dalgasına yakın ([Brotato Wiki: Waves](https://brotato.wiki.spellsandguns.com/Waves)). Açılışta kalan asıl açık karar sıklığı değil, hareket.

## Oyuncular büyümeyi övüyor, ortaya park edilen imleci cezalandırıyor

### Övgü imlece değil, imlecin büyümesine

Olumlu yorumlar imleci bir kontrol olarak nadiren övüyor. Övülen şey tırmanış: başta zayıf olan işaretçinin kısa bir oyunda ekranı temizleyen bir güce dönüşmesi. Nodebuster oyuncuları kendiliğinden ateş eden imleci ekranı temizleyene kadar büyütmeyi büyüleyici buluyor ve oyunu baştan sona bir dopamin makinesi diye anlatıyor **[inceleme]** ([Steam yorumları: Nodebuster](https://steamcommunity.com/app/3107330/reviews/?browsefilter=toprated)). Space Rock Breaker'da aşırı güçlenilen son aşamalar çok iyi hissettiriyor, KoM'da oyuncu derine indikçe güçlendiğini hissediyor **[inceleme]** ([Steam yorumları: SRB](https://steamcommunity.com/app/4035270/reviews/?browsefilter=toprated); [All Game No Filter](https://allgamenofilter.com/2025/08/02/game-review-keep-on-mining-a-chill-grind-that-eventually-hits-bedrock/)). Hover'ın tıklamasız olması bileğe daha az yük olarak anılıyor. Bir eleştirmen KoM'un tıklama oyunlarından daha az yorduğunu ve otomatik tıklayıcı gerekmediğini yazıyor **[inceleme]** ([Steam yorumları: KoM](https://steamcommunity.com/app/3769130/reviews/?browsefilter=toprated); [Missi: KoM](https://www.missitheachievementhuntress.com/keep-on-mining-review/)). Kısalık da başlı başına bir övgü. Nodebuster'ın en güçlü olumlu teması temponun oyunu hiç uzatmaması; Space Rock Breaker'da fiyatına göre değer ve kısa oturumlara uygunluk öne çıkıyor **[izlenim]** ([Vaporlens: Nodebuster](https://vaporlens.app/app/3107330/nodebuster); [Vaporlens: SRB](https://vaporlens.app/app/4035270/space_rock_breaker)). Aksiyon ailesinde PC Gamer, DS98'in farenin hızında, yani epey hızlı aktığını başlığına taşıyor. Ars Technica ise sıkı fare kontrollerini öne çıkarıyor **[doğrulandı: başlık; Ars yazısı Wikipedia üzerinden]** ([PC Gamer](https://www.pcgamer.com/games/roguelike/desktop-survivors-98-is-an-action-roguelike-that-moves-at-the-speed-of-your-mouse-which-is-to-say-pretty-fast/); [Wikipedia: DS98](https://en.wikipedia.org/wiki/Desktop_Survivors_98)). İmleç hissini (ivme, isabet alanının cömertliği, alan boyutu) ayrıntılı tartışan bir yorum bulunamadı. Oyuncular kullanım hissini değil sonucu anlatıyor.

### En sert eleştiri: oyun kendi kendine oynuyor

Olumsuz yorumların ağırlık merkezi açılış değil, oyunun ikinci yarısı. Nodebuster'ın en çok beğeni alan olumsuz yorumlarında son 45 dakikanın kendi kendine oynadığı, son bir saatte hiçbir şey yapmak gerekmediği, orta ve geç oyunda imleci ekranın ortasında tutmanın yettiği ve oyunun başka bir sekmedeyken bitirildiği yazıyor **[inceleme]** ([Steam olumsuz yorumları: Nodebuster](https://steamcommunity.com/app/3107330/negativereviews/?browsefilter=toprated)). Bir oyuncu saldırılar otomatik olduğu için Clicker ve Strateji etiketlerini yanıltıcı buluyor (aynı kaynak). Vaporlens bu temayı geç oyunun tatminsiz bir AFK öğütmesine dönüşmesi diye özetliyor **[izlenim]** ([Vaporlens: Nodebuster](https://vaporlens.app/app/3107330/nodebuster)). Laura Michet son beş seviyede ölme riskinin kalmadığını ve savaşın angaryaya döndüğünü yazıyor **[inceleme]** ([Michet](https://blog.lauramichet.com/played-nodebuster/)). Olumlu yorumlarda bile oyunun biraz daha etkin olması isteniyor ([Steam yorumları: Nodebuster](https://steamcommunity.com/app/3107330/reviews/?browsefilter=toprated)). KoM'da da bir oyuncu oyunun yarısından sonra fareyi ortada bırakıp kazmaya devam ettiğini anlatıyor **[inceleme]** ([Steam yorumları: KoM](https://steamcommunity.com/app/3769130/reviews/?browsefilter=toprated)).

### Ters hata: zorunlu daire ve kararsız gezinti

Ters hata da cezalandırılıyor. KoM'da boşta kazı çok zayıf: bir oyuncu pasif kazıya yatırımın hiç değmediğini ve etkin oyunun her zaman daha verimli olduğunu yazıyor. Bir başkası yükseltme almadan önce 30 saniye fareyi daire çizerek döndürdüğünü, her yükseltmenin aynı hareketi istediğini, ortada ne yapı ne strateji olduğunu söylüyor **[inceleme]** ([Steam yorumları: KoM](https://steamcommunity.com/app/3769130/reviews/?browsefilter=toprated)). Forumda bir yeni oyuncu bütün oyun boyunca imleçle kazmak zorunda olup olmadığını soruyor, aldığı cevap kısmen evet ([Steam tartışması: KoM](https://steamcommunity.com/app/3769130/discussions/0/725768672857237304/)). Nodebuster'da toplama yarıçapının tavanı küçük, otomatik toplama da çok pahalı kalınca geç oyun para toplamak için fareyi çılgınca döndürmeye dönüşüyor **[inceleme]** ([IncrementalDB: Nodebuster](https://www.incrementaldb.com/community/review/5808)). Kararsız hareket de yetmiyor. Bir eleştirmen KoM'da imleci kaynaklar arasında düşünmeden gezdirmenin onu oyuna bağlamadığını yazıyor **[özet]** ([Higher Plain Games: KoM](https://higherplaingames.com/pc/keep-on-mining-review/)) ve KoM'un en büyük olumsuz kümesi kısa, tekrarlı ve angarya oynanış **[izlenim]** ([Vaporlens: KoM](https://vaporlens.app/app/3769130/keep_on_mining)). Okunurluk ayrı bir sorun. Nodebuster'da açıklanamayan ölümler, görsel karşılığı olmayan yükseltmeler, geç oyunda görünmeyen imleç ve flaşlar eleştiriliyor ([Michet](https://blog.lauramichet.com/played-nodebuster/); [Steam olumsuz yorumları: Nodebuster](https://steamcommunity.com/app/3107330/negativereviews/?browsefilter=toprated)). Geliştirici flaşları kapatma seçeneği ekledi ([Nodebuster duyurusu, 2024-08-23](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/5875595438692820441)), ama bir oyuncu seçeneğin tam çalışmadığını yazıyor. Space Rock Breaker'da silahları 10–15 saniye susturan matkap oyuncularca lanet gibi karşılanıyor ve kaldırılması isteniyor; run içinde gücü geçici düşüren her şey tepki çekiyor ([Steam yorumları: SRB](https://steamcommunity.com/app/4035270/reviews/?browsefilter=toprated)).

### Yorgunluk sinyali zayıf, çünkü oyunlar kısa

Doğrulanan tek açık söz olumlu: hover'ın bileğe tıklamadan daha az yük bindirdiği. KoM için sürekli fare hareketinden el yorgunluğu söyleyen bir özet görüldü ama kaynağı doğrulanamadı **[özet]**. Nodebuster'ın görünen ~20 yorumunda ve KoM forumunda bilek ya da el ağrısı geçmiyor ([Steam tartışmaları: KoM](https://steamcommunity.com/app/3769130/discussions/)). Bu bir yokluk kanıtı, güvenlik kanıtı değil. Bu oyunlar toplamda 2–7 saat sürüyor ve geç oyunda otomatikleşiyor. Erişilebilirlik kılavuzları yine de çizgiyi net çekiyor: tekrarlı girdiden ve uzun süre basılı tutmaktan kaçınmak, otomatik ateş gibi seçenekler sunmak ([Microsoft XAG 107](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/107); [Game Accessibility Guidelines](https://gameaccessibilityguidelines.com/avoid-provide-alternatives-to-requiring-buttons-to-be-held-down/); [Unity](https://unity.com/blog/video-game-accessibility-basics)). Sevilen orta yol belli: boşta katman imleci destekliyor ama yerini almıyor ve imleç her zaman en iyi ödül kaynağı kalıyor **[hesap]**. ERIGONE'nin 52 dakikalık run'ı bu oyunların kısalıktan gelen korumasını kendiliğinden almıyor.

| Şikâyet | Türdeki örnek | ERIGONE'de nerede doğabilir **[hesap]** |
|---|---|---|
| Oyun kendi kendine oynuyor | Nodebuster'ın son 45–60 dakikası; imleç ortada | Geç round'larda zincirler tarlayı imleçten bağımsız temizlerse (ölçülmedi) |
| Zorunlu daire, toplama angaryası | KoM'da 30 sn daire; Nodebuster'da küçük toplama yarıçapı | Tarla alandan çok hızlı büyürse ya da imlece özel bir toplama eklenirse |
| Kararsız gezinti | KoM'da düşünmeden gezinme | Hareket yalnız "en yakın bitkiye git" olursa |
| Okunmayan etki | Nodebuster'da ölüm ve yükseltmeler | Geç oyun kaosu imleci ve halkayı örterse |
| Run içinde güç kaybı | SRB'nin silahları susturan matkabı | Hareket ödülü bir ceza olarak kurulursa |

## Brotato'yu beden kurtarıyor, fare oyunlarını hedefin yerini oyunun seçmesi

Brotato'da nişan ve saldırı otomatik. Bir eleştirmenin deyişiyle oyuncunun tek işi hareket etmek **[inceleme]** ([Adrian Hon, mssv.net](https://mssv.net/2023/08/29/brotato/)). Buna rağmen kimse yerinde durmuyor, çünkü beden aynı anda üç iş görüyor. Birincisi menzil. Başlangıç tabancasının menzili sınırlı (400 birim) ve ilk dalgalarda düşman o kadar az ki oyuncu onları kovalıyor **[doğrulandı / inceleme]** ([Brotato Wiki: Pistol](https://brotato.wiki.spellsandguns.com/Pistol); [Hon](https://mssv.net/2023/08/29/brotato/)). İkincisi tehdit. Düşmanlar oyuncuya doğru geliyor ve sonra ateş etmeye başlıyor, yani hareket aynı zamanda savunma. Üçüncüsü toplama. Malzeme düşmanın öldüğü yere düşüyor ve dalga sonuna kadar toplanmayan kısmı torbaya giriyor; toplama baskısı yumuşak **[doğrulandı]** ([Brotato Wiki: Waves](https://brotato.wiki.spellsandguns.com/Waves)). Aynı eleştirmen Brotato'nun en sıkıcı yapısını oyuncunun yerinde durduğu taret yapısı olarak anıyor ([Hon](https://mssv.net/2023/08/29/brotato/)). Duran oyuncu Brotato'da bile en az sevilen oyuncu.

Yalnız fareyle oynanan oyunlar bu üç işi ayrı ayrı yeniden kuruyor. Hover ailesi menzili dağınık ve yenilenen hedeflerle, toplamayı düşen kaynakla, tehdidin yerini de işleyen bir run saatiyle dolduruyor. El becerisi ailesi tehdidi doğrudan imlece yöneltiyor: imlecin canı var ve mermilerden kaçmak gerekiyor ([Steam: DS98](https://store.steampowered.com/app/3339780/Desktop_Survivors_98/); [AUTOMATON](https://automaton-media.com/articles/newsjp/20231109-271413/)). Ticari tablo hover ailesinden yana **[hesap]**. İki ailenin de Brotato'yla paylaştığı bir koşul var: **oyuncu hedefin nerede doğacağını seçmiyor**.

ERIGONE'nin R1'inde bu üç işin hiçbiri yok **[proje]**. Hedefler tek alanın içinde, imlece tehdit yok, toplanacak düşüş yok. Daha önemlisi hedeflerin yerini oyuncu seçiyor. Saksıyı round arasında kendisi yerleştiriyor ve her saksı kendi hücrelerinde bitki doğuruyor. Chop Chains'in sonradan sattığı doğuş kontrolünü ERIGONE ilk dakikada veriyor. Planlama ekranındaki en akıllı hamle saksıları tek tırpan alanının altına toplamak ve sonra imleci oraya bırakmak. Kullanıcının "olduğun yerde durup olduğun yere vuruyorsun" tespiti bir tempo eksiği değil, doğru oynanmış bir planın sonucu **[hesap]**.

Planlama oyunun en sevilen kısmı olduğu için kontrolü geri almak çözüm değil. Çözüm kontrolü korumak, ama açılışta kusursuz toplamayı imkânsız ya da pahalı yapmak. ERIGONE'nin bir avantajı da var: tarla büyüdükçe uzamsal baskı kendiliğinden oluşuyor (sonraki bölüm). Nodebuster'ın can kaybı ya da Cursorblade'in mermi kaçışı gibi yeni bir baskı ithal etmek gerekmiyor. Gereken, bu baskının R10 yerine R1'de başlaması.

## ERIGONE'de hareket R3'ten sonra başlıyor, erken tempo denemesi açılışta onu neredeyse sildi

Bu bölüm araştırma değil proje verisi **[proje]**. Bot ölçümleri üç imleç politikasıyla yapıldı. Işınlanan bot her vuruşta en çok canlı bitkiye değen noktaya sıçrıyor; bu insanüstü bir üst sınır. Gezen bot saniyede 5 hücre hızla en yakın canlı bitkiye yürüyor. Sabit bot round başında en çok üretim noktasını kapsayan yerde duruyor. Set 8 run'dan oluşuyor ve R1–R10'u kapsıyor. A güncel profil (Run50_GecOyunV1), C ise ErkenTempoV1 denemesinin önerilen varyantı.

| Round | A sabit | A gezen | A fark | C sabit | C gezen | C fark |
|---|---|---|---|---|---|---|
| R1 | 0,27 | 0,27 | %0 | 0,55 | 0,55 | %0 |
| R2 | 0,32 | 0,36 | +%13 | 0,63 | 0,64 | +%2 |
| R5 | 0,38 | 0,55 | +%45 | 0,53 | 0,57 | +%8 |
| R10 | 0,32 | 0,67 | +%109 | 0,35 | 0,59 | +%69 |
| R1–R10 toplam hasat | 167 | 251 | +%50 | 213 | 272 | +%28 |

Hücreler hasat/sn; fark = gezen / sabit − 1 **[hesap, proje verisinden]**. R3, R4 ve R6–R9 bu sette ayrı raporlanmadı.

Tablodan dört sonuç çıkıyor. **Birincisi, R1'de fark iki profilde de sıfır.** Başlangıçtaki iki 1×2 saksının dört üretim noktası 3×3 tarlada tek tırpan alanına sığıyor **[proje]**. İmleç kıpırdamasa da her bitki biçiliyor.

**İkincisi, C'nin erken desteği büyük ölçüde duran oyuncuya gitti.** R5'te sabit bot 0,38'den 0,53'e (+%39) çıkarken gezen bot yalnız 0,55'ten 0,57'ye (+%4) çıktı **[hesap]**. C'de duran oyuncu, A'da gezen oyuncu kadar topluyor (0,53'e karşı 0,55). Nedeni ölçülmedi ama mekanik açık. C aynı noktalarda üretimi ×1,45–2,2 hızlandırıyor ve bitki canını düşürüyor, böylece çoğu bitki tek vuruşta ölüyor **[proje]**. Ek değer tam da duran halkanın altında doğuyor. Tempo ile hareket ters yönlere çekti. C'de R1–R5 toplam 195 saniye sürüyor ve ölçülen R1, R2 ve R5'te hareketin getirisi %0–8 **[hesap]**. Demo oyuncusunun ilk ~3 dakikasında fareyi oynatmak neredeyse hiçbir şey kazandırmıyor.

**Üçüncüsü, R10'da uzamsal baskı kendiliğinden çalışıyor.** Tarla büyüdüğü için sabit bot 0,32–0,35'e düşüyor, gezen bot iki kata yakın topluyor. C'nin R10 farkı (+%69, yani ~1,69 kat), I Only Moved My Mouse'un %60'lık boşta gücünün ima ettiği ~1,67 katla neredeyse aynı **[hesap]**. Hedef oran makul, sorun yalnız geç başlaması. Aynı round'da gezen bot ışınlanan botun A'da %83'ünü, C'de %74'ünü topluyor (0,67 / 0,81 ve 0,59 / 0,80) **[hesap]**. Saniyede 5 hücre hızla yol süresi R10'da bile bir maliyet. Bu, ters hatanın (yetişilemeyen tarla, zorunlu süpürme) erken işareti olabilir. İnsan imlecinin gerçek hızı bilinmiyor.

**Dördüncüsü, bazı şeyler bu ölçümde görünmüyor.** Olgunluk kıpırdaması botu etkilemiyor, çünkü bot görseli görmüyor; insanı hareket ettirip ettirmediği ancak Play'de anlaşılır. R11–R50 için gezen/sabit farkı henüz ölçülmedi, bu yüzden geç oyunun kendi kendine oynayıp oynamadığı bilinmiyor.

## Bizim oyuna uygulama: aynı arzı tek alana sığmayan noktalara dağıt

Kollar türün ilkelerinden türetildi, başka oyunların sayıları kopyalanmadı. Sıralamayı üç şey belirliyor: R1–R5 hareket farkına beklenen etki, kullanıcının kısıtlarıyla uyum ve geri alınabilirlik. Kısıtlar şunlar: planlama, rastlantı ve oyun sonu kaosu korunacak; combo, hit-stop, vinyet nabzı ve tekrar eden yazı yok; his kodunda Random yok; juice yalnız hareket ve ses; post-processing kapalı; her cila değişikliği performans ve sızıntı açısından denetlenecek **[proje]**. Tablodaki bütün beklentiler **[hesap]**, hiçbiri ölçülmedi.

| Öncelik | Kol | Beklenen etki | Kısıtlara göre risk | Nasıl ölçülür |
|---|---|---|---|---|
| 1 | Açılış hedeflerini tek alanın dışına taşı: (a) 3 saksı ve aynı toplam üretim, (b) R1–R5'e özel, oyunun yerleştirdiği geçici noktalar | R1–R2 farkı %0'dan pozitife geçer; bereket anı ilk süpürme anına döner | (a) bütün run'a taşınır, öğretici 2 saksı varsayıyor olabilir; (b) yeni varlık, kapris kimliğiyle karışma | Kapsama oranı, R1–R5 gezen/sabit, gelir/taban, R25/R50 hasat/sn |
| 2 | Erken tempo desteğini "aynı noktada daha hızlı"dan "daha çok nokta"ya kaydır; imleç ölçütünü kabul ölçütü yap | C'nin tempo kazancı korunur, R5 farkı +%8'den yükselir | Düşük; yalnız deneme profilinin verisi | `erkenImlec` setini her varyantta koşmak |
| 3 | Rastgele karo değerinin saksıları ayırmasına izin ver | Hareket ihtiyacını planlama kararı üretir | Rastlantıyı daraltma; bonus çok güçlüyse zorunlu hareket | Play'de sesli düşünme; karoya duyarlı yerleştirme botu |
| 4 | Olgunluk kıpırdamasına gerçek değer bağla (yavaş solma, yüksek taban) | Bekleyen bitki bilgi değil fırsat olur; ortalama bekleyiş kısalır | Duran oyuncuya ceza hissi; dinlendirici ton | Hasat öncesi bekleyiş, solmuş hasat payı, gezen/sabit |
| 5 | Alan/tarla eğrisini kapsama oranına bağla | Alanla tarla arasındaki oran bilinçli tasarlanır | Alan kartları sınırlanmış hissedebilir | Round başına kapsama oranı |
| 6 | Geç oyunda otomasyon gevşetsin, silmesin | Son round'larda "kendi kendine oynuyor" önlenir | Oyun sonu kaosuna dokunmamak gerekiyor | R25/R40/R50 gezen/sabit |
| 7 | Yorgunluk güvenceleri: hareket sıçrama olsun, süpürme değil | 52 dakikada bilek yükü sınırlı kalır | Az | Işınlanan/gezen oranı; Play'de imleç yol uzunluğu |
| 8 | Vuruş anını halkada yalnız hareketle göster | Sıçrama zamanlaması okunur hale gelir | Görsel gürültü; kullanıcı onayı gerekli | Play |
| 9 | Son çare: imleçle toplanan affedici düşüş | Toplama ikinci bir hareket işi olur | Toplama angaryası, kalabalık, performans | Toplama payı, canlı nesne sayısı |

### 1. Açılış hedeflerini tek alanın dışına taşı

Bu raporun ana kolu. Amaç hedef sayısını artırmak değil, **aynı arzı daha çok noktaya dağıtmak**. İki yol var.

**(a) Üç saksıyla başlamak.** Başlangıç altınını 120'ye çıkarmak üçüncü bir 1×2 saksıya yer açıyor ve 3×3 tarlada 6 üretim noktası veriyor **[proje: önerildi, ölçülmedi]**. Tempo ekonomisi bozulmasın diye C'nin üretim desteği yeniden dağıtılmalı. R1'de 4 noktada ×2,2 ile 6 noktada ~×1,47 aynı toplam doğuşu verir **[hesap]**. Round geliri yaklaşık aynı kalır, ama en iyi sabit konum noktaların bir kısmını kaçırır. 6 noktanın R1 yarıçapında tek alanı gerçekten aşıp aşmadığı ölçülmeli. Aşmıyorsa R1–R3'te alan yarıçapını biraz küçültüp bitki canıyla dengelemek ikinci bir seçenek. Türde alan zaten satın alınarak büyüyen bir eksen ([Vaporlens: KoM](https://vaporlens.app/app/3769130/keep_on_mining); [Mejoress](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/)). Üçüncü saksı bütün run'a taşındığı için R25 ve R50 gücü tabanla karşılaştırılmalı ve öğretici adımlarının iki saksı varsayıp varsaymadığına bakılmalı.

**(b) Run'a taşınmayan geçici noktalar.** R1–R5'te saksı dışındaki boş hücrelerde, oynanış tohumuyla seçilen yerlerde küçük yabani filizler doğabilir. KoM'un kayaları ve Chop Chains'in ağaçları gibi yerlerini oyun seçer. Değerleri aynı round'larda saksı veriminden düşülerek güç nötr tutulur ve R10'a doğru azalarak biterler. Bu, Hopson'ın paralel etkinlik ilkesine de uyuyor: bir akış ödülsüzleştiğinde oyuncunun geçebileceği ikinci bir akış ([Hopson 2001](https://www.gamedeveloper.com/design/behavioral-game-design)). Projede bir tarla olayı altyapısı (FieldEventDirector) zaten var **[proje]**. Ama yabani filiz geç oyundaki kapris olaylarının kimliğini taşımamalı: yazısız, küçük ve sessize yakın olmalı.

İki yolun ortak ve değerli bir yan etkisi var. R2'nin 12. saniyesindeki bereket anı bugün duran halkanın altında patlıyor **[proje]**. Noktalar yayılınca bu an oyuncunun ilk süpürme anına dönüşür **[hesap]**. Önerilen kabul ölçütü **[öneri]**: R1–R5'te en iyi sabit konumun kapsadığı canlı üretim noktası payı %60–70'i geçmesin ve gezen/sabit en az 1,15 olsun.

### 2. Erken tempo desteğini noktalara kaydır ve imleç ölçütünü kabul ölçütü yap

C'nin R1 tempo kazancı (0,55/sn, ilk level 15. saniyede) korunmalı. Değişecek şey kazancın nereye düştüğü. Desteğin bir kısmı "aynı noktada daha hızlı üretim"den kol 1'in "daha çok nokta"sına kaydırılınca tempo aynı kalır, hareket getirisi geri gelir **[hesap]**. C'nin geç oyundaki %9–11'lik düşüşü için önerilen iki aday da (ilk kartı R2 sonuna bırakmak ya da R7–R9 hasat değerini 1'e yakın tutmak) aynı ölçütle sınanmalı **[proje]**. Bundan sonra hiçbir tempo varyantı yalnız hasat/sn ile kabul edilmemeli. `erkenImlec` seti her varyantın standart parçası olmalı. Risk düşük, çünkü yalnız deneme profilinin verisi değişiyor.

### 3. Rastgele karo değerinin saksıları ayırmasına izin ver

Planlamanın kendisi hareket ihtiyacı üretebilir. R1–R5'te tarladaki en değerli iki karo değiştiricisi tek halka çapının içinde doğmazsa oyuncu bir takasla karşılaşır: saksıları sabit imleç için toplamak mı, karo bonusu için ayırmak mı **[hesap]**. Hangi karonun hangi davranışı taşıdığı rastgele kalır. Yalnız ilk round'larda aralarındaki mesafeye bir alt sınır konur. Bu, oynanış üretim kodunda tohumlu bir kural olur ve his kodundaki Random yasağıyla çelişmez. Risk iki uçta duruyor. Kural rastlantıyı görünür biçimde daraltırsa ya da bonus çok güçlüyse hareket zorunlu bir vergiye döner. Bonus zayıfsa oyuncu görmezden gelir. Ölçmek için önce iki şeyi bilmek gerekiyor: R1–R3'te tarlada karo değiştiricisi var mı ve bot saksıları nasıl yerleştiriyor (açık soru). Ardından Play'de test edenlerin yerleştirirken halkanın erişimini sesli düşünüp düşünmediği izlenmeli.

### 4. Olgunluk kıpırdamasına gerçek bir değer bağla

Kıpırdama bugün bilgi taşıyor ama ödül taşımıyor. Biçilmeyi bekleyen bitki 0,8 saniye sonra kıpırdamaya başlıyor ve 2,5 saniyede tam güce ulaşıyor (en çok 9°) **[proje]**. Onu görmezden gelmenin bedeli yalnız zaman. Bekleyen bitkinin değeri kıpırdama tam güce ulaştıktan sonra yavaşça yüksek bir tabana doğru solarsa (örneğin birkaç saniyede %70'e **[öneri]**), kıpırdamanın büyüyen şiddeti büyüyen aciliyeti doğru anlatır. Cookie Clicker'ın altın kurabiyesi aynı ilkeyi kullanıyor: kısa süreli değer dikkati ödüllendiriyor ([cookieclickercalc](https://cookieclickercalc.com/articles/idle-vs-active-play)). Hopson'ın uyarısı nedeniyle düşüş ani değil kademeli olmalı ve değer hiçbir zaman sıfıra inmemeli ([Hopson 2001](https://www.gamedeveloper.com/design/behavioral-game-design)). Güç nötr kalsın diye taban hasat değeri, hareket eden oyuncunun ortalaması bugünküyle aynı kalacak kadar artırılır. Bu bir combo değil (zincir sayacı yok) ve yeni bir yazı ya da etiket gerektirmiyor; değer zaten uçan sayılarda okunuyor. Risk dinlendirici tonu bozmak ve duran oyuncuya ceza gibi gelmek. Bu yüzden kol 1'den sonra ve yalnız kol 1 yetmezse denenmeli. Ölçüm: hasat öncesi ortalama bekleyiş (C'nin R1'inde 2,7 sn **[proje]**), solmuş hasat payı ve gezen/sabit farkı.

### 5. Alan/tarla eğrisini kapsama oranına bağla

KoM ve Nodebuster alanı satın alınan bir büyüme ekseni yapıyor. Hole.io ve Agar.io'da büyüyen alan güç hissinin kendisi. Agar.io ayrıca büyüyen hücreyi yavaşlatıyor ve kütleyi zamanla eritiyor, yani büyüme hareketi bitirmiyor ([Wikipedia: Agar.io](https://en.wikipedia.org/wiki/Agar.io)). ERIGONE'de alan yarıçapı stat'ı ile tarla açılımı ayrı eğrilerle büyüyor **[proje]**. İkisinin oranı, yani en iyi sabit konumun kapsadığı canlı üretim noktası payı, round başına tek bir sayı olarak bot raporuna eklenmeli. Önerilen bant **[öneri]**: R1–R10'da %60–70'in altında. Geç oyunda kaos için yükselebilir ama son round'lardan önce %100'e dayanmamalı. Risk, alan kartlarının sınırlanmış hissetmesi. Bu yüzden tavan koymak yerine eğrinin şekli ayarlanmalı.

### 6. Geç oyunda otomasyon gevşetsin, silmesin

ERIGONE'nin geç oyun zincirleri imleçten başlıyor **[proje]**. Karo davranışları (patlama, elektrik, hortum, bumerang) hasatla tetikleniyor. Hilal dalgası imleç halkasının kenarından doğuyor ve rotası imlecin hücresinden başlıyor. Hilal sayacı ise saldırı başına doğrudan isabetle doluyor (eşik 6). Zincirler imlecin akış aşağısında kaldıkça konum önemli kalıyor. Tehlike, zincirlerin tarlanın tamamını imlecin yerinden bağımsız temizlediği an. O noktada sabit ile gezen eşitlenir ve Nodebuster'ın son 45–60 dakikası ERIGONE'nin son ~15 round'unda yaşanır; round başına 55–65 saniyeyle bu ~14–16 dakika **[hesap]**. Önerilen ölçüt **[öneri]**: R25, R40 ve R50'de gezen/sabit 1,10–1,15'in altına düşmesin. Düşerse kaosu kısmak yerine imlece zincirlerin alamayacağı bir rol bırakılmalı. Hilal sayacının yalnız doğrudan isabetle dolması bu yönde mevcut bir örnek.

Bir üst sınır da var. I Only Moved My Mouse'un ~1,67 katı sayıyla verilmiş tek emsal ve KoM'da boşta oyunun hiç değmemesi şikâyet konusu ([Steam yorumları: KoM](https://steamcommunity.com/app/3769130/reviews/?browsefilter=toprated)). 1,7 katın çok üstü, fareyi bırakmanın hiç mümkün olmadığı bir oyun demek **[hesap]**. Şu da unutulmamalı: I Only Moved My Mouse yalnız 29 yorumlu yeni bir oyun ve %60 kuralı oyuncu tepkisiyle henüz sınanmış değil.

### 7. Yorgunluk güvenceleri: hareket sıçrama olsun, süpürme değil

ERIGONE'nin üç doğal koruması var **[proje]**: tıklama yok, her 30–65 saniyede bir planlama molası geliyor ve açılışta tırpan 3 saniyede bir vuruyor. Dakikada ~20 konum kararı rahat bir sıçrama ritmi **[hesap]**. Risk vuruş hızıyla birlikte büyüyor. Aralık R25'te ~0,9 saniyeye iniyor **[proje]**. Hareket ihtiyacı vuruş başına kalırsa bu dakikada ~67 sıçrama, yani süpürme demek **[hesap]**. Bu yüzden geç oyunda hareket ihtiyacı vuruş sıklığıyla değil, kümeler arası mesafeyle ölçeklenmeli. İki ölçüt yeterli **[öneri]**. Birincisi, her round'da ışınlanan/gezen oranı ~1,3'ü aşmasın, yani tarla insan hızıyla yetişilebilir kalsın. İkincisi, Play'de yalnız geliştirici günlüğüne yazılan imleç yol uzunluğu (hücre/dakika) R1, R10, R25 ve R50'de karşılaştırılsın. Hızı hasara bağlayan Cursorblade tipi mekanikler 52 dakikalık bir run'da sürekli süpürmeyi en iyi oyun yapacağı için dışarıda kalmalı. Kılavuzların tekrarlı girdiden kaçınma ilkesi de bunu destekliyor ([Microsoft XAG 107](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/107); [Game Accessibility Guidelines](https://gameaccessibilityguidelines.com/avoid-provide-alternatives-to-requiring-buttons-to-be-held-down/)).

### 8. Vuruş anını halkada yalnız hareketle göster

Nodebuster'daki darbe taahhüdü, oyuncu darbenin ne zaman geleceğini bildiğinde beceriye dönüşüyor ([The Stack](https://www.wurb.com/stack/archives/7797)). Kodda sıradaki saldırıya kalan ilerleme zaten salt okunur bir değer olarak var. Bugün bu değeri yalnız geç oyundaki Açgözlü Hasat ağzı kullanıyor ve ağzın hazırlık hareketi kısa aralıklarda kendiliğinden sönüyor **[proje, kod]**. Aynı değerle mevcut halkaya darbeden hemen önce küçük bir toplanma hareketi verilebilir. Bu yeni bir arayüz öğesi değil, var olan halkanın hareketi. Random, yeni nesne ya da bellek ayırma gerektirmiyor. Risk görsel gürültü ve hızlı aralıklarda titreme. Bu yüzden ağızdaki gibi kısa aralıklarda sönmeli ve kullanıcı onayını beklemeli. Etkisi yalnız Play'de görülebilir.

### 9. Son çare: imleçle toplanan affedici düşüş

Kol 1–4 yetmezse hasattan kısa mesafeye düşen ve halkayla toplanan bir ödül ikinci bir hareket işi yaratır. Türün dersi açık: düşüş affedici olmalı. Toplanmayan değer Brotato'daki gibi round sonunda kendiliğinden toplanmalı, kaybolmamalı ([Brotato Wiki: Waves](https://brotato.wiki.spellsandguns.com/Waves)). Toplama yarıçapı zorunlu bir düz yükseltme değil, Vampire Survivors'taki gibi bir yapı tercihi olmalı ([VS Wiki: Experience Gem](https://vampire-survivors.fandom.com/wiki/Experience_Gem)). Nodebuster'ın küçük yarıçap ve pahalı otomatik toplama hatası tekrarlanmamalı ([IncrementalDB: Nodebuster](https://www.incrementaldb.com/community/review/5808)). Risk yüksek: toplama angaryası, oyun sonu patlamalarıyla görsel kalabalık, yeni havuzlanmış nesneler ve üst sınırlar. Bu yüzden en sonda.

### Ölçüm planı: her round'da iki yönden sınırlanmış tek sayı

Bütün varyantlar Run50_GecOyunV1'in kopyası olan ayrı deneme profillerinde denenmeli. Kullanıcı onaylayana kadar güncel profil değişmemeli. Bot tarafında `erkenImlec` seti bugünkü R1–R10'dan R1–R50'ye genişletilmeli ve aynı 8 run'la koşulmalı. Her round için şunlar kaydedilmeli: gezen/sabit, ışınlanan/gezen, kapsama oranı (en iyi sabit konumun kapsadığı canlı üretim noktası payı), hasat öncesi ortalama bekleyiş, gezen botun yol uzunluğu, hasat/sn ve tabana göre gelir ile XP. Run düzeyinde R25 ve R50 hasat/sn, kazanma oranı ve kota geçme oranı kaydedilmeli. Önerilen varyantlar C (referans), C + 1a, C + 1b ve C + 1a + 4. Kabul ölçütleri bu rapordan geliyor ve kullanıcı onayı bekliyor.

| Ölçüt **[öneri]** | Hedef | C'nin bugünkü durumu **[proje / hesap]** |
|---|---|---|
| R1–R5 gezen/sabit | ≥ 1,15 | 1,00–1,08 (R1, R2, R5) |
| R6–R50 gezen/sabit | 1,15–1,7 bandı; 1,7 üstü uyarı | R10'da 1,69; sonrası ölçülmedi |
| Her round ışınlanan/gezen | ≤ ~1,3 | R10'da 1,36 |
| R1–R10 en iyi sabit kapsama | ≤ %60–70 | R1'de %100 |
| R1 hasat/sn | ≥ 0,5 (C'nin kazancı korunur) | 0,55 |
| R25 / R50 hasat/sn | Güncel profilin ±%10'u | −%11 / −%9 |
| Kazanma ve kota | 8 run'ın gürültüsü içinde | 8/8, taban 6/8 |

Play tarafında kullanıcı ve daha önce sesli düşünerek oynayan test edenler C'yi ve en iyi bot varyantını ilk 10 round boyunca, sırayı değiştirerek oynamalı. İzlenecekler şunlar: oyuncu R1–R2'de söylenmeden fareyi oynatıyor mu, saksı yerleştirirken halkanın erişimini düşünüyor mu, bereket anını ve kıpırdamayı fark ediyor mu. Tam bir run'dan sonra bilek ve el yorgunluğu sorulmalı. Bot dengeyi ve hareketin getirisini ölçer, Play ise hissi ölçer. Biri diğerinin yerini tutmaz.

### Yapılmayacaklar

| Yapma | Neden |
|---|---|
| Duran imlece can kaybı ya da imlece saldıran düşman eklemek | Nodebuster'da neyin can götürdüğü okunamıyor; dinlendirici tonla ve kota baskısıyla çakışır; ERIGONE'nin uzamsal baskısı zaten var |
| Hızı hasara bağlamak (temas ya da süpürme hasarı) | 52 dakika boyunca sürekli süpürmeyi en iyi oyun yapar; yorgunluk riski |
| Tıklama zorunluluğu getirmek | Tıklamasız hover övülen bir rahatlık; tekrarlı girdi erişilebilirlik riski |
| Tek darbede rota zinciri, seri sayacı ya da ardışık hasat çarpanı | Kullanıcı combo sistemlerini reddetti |
| Toplanmayan değeri yok etmek, toplama yarıçapını küçük tutup otomatik toplamayı pahalı satmak | Nodebuster'da çılgın daireye ve toplama angaryasına dönüştü |
| İmleci gereksizleştiren otomasyon ya da boşta mod | "Kendi kendine oynuyor" türün en sert eleştirisi |
| Boşta oynamayı tamamen değersiz bırakıp sürekli hareket istemek | KoM'da 30 saniyelik daire şikâyeti |
| Saksı yerleşimini otomatikleştirmek, karo seçtirmek ya da karo rastlantısını kaldırmak | Planlama ve rastlantı oyunun en sevilen kısmı |
| Hareket nedenini yazı, rozet, ok ya da tekrar eden etiketle anlatmak | Juice yalnız hareket ve ses; arayüz süsü reddedildi |
| Hit-stop, vinyet nabzı ya da post-processing ile vuruş hissi | Kullanıcı kararları |
| His ve kıpırdama kodunda Random | Kural; deterministik faz kullanılmalı |
| Run içinde gücü geçici düşüren bir hareket "ödülü" | SRB'nin matkabı oyuncularca lanet gibi görüldü |
| I Only Moved My Mouse'un %60'ını ya da KoM'un sayacını aynen almak | İlke alınır, sayı botla türetilir |
| Bir tempo varyantını yalnız hasat/sn ile kabul etmek | C, tempo artarken açılıştaki hareket getirisini sildi |

## Açık sorular ve boşluklar

Araştırma tarafında önemli boşluklar var. Nodebuster, KoM, Cursorblade ve Space Rock Breaker geliştiricilerinden imleç kuralları ya da açılış temposu üzerine bir yazı, konuşma veya postmortem bulunamadı; tasarım niyeti tamamen mekanikten ve oyuncu tepkisinden çıkarıldı. Doğma hızı, alan boyutu ya da can azalma hızı için birincil kaynakta sayı yok. KoM'un 15 saniyelik ilk sayacı tek bir incelemeye, Nodebuster'ın bir dakikalık turu yalnız arama özetlerine dayanıyor. Space Rock Breaker, Timber Rush, Void Miner ve Leaf Blower Revolution'da imlecin gerçekte ne yaptığı doğrulanamadı. Reddit okunamadı ve oyuncu duygusunun bir kısmı Vaporlens'in makine özetlerine dayanıyor. Bilek ve el yorgunluğu için doğrulanmış tek bir şikâyet bulunamadı; bu sessizlik oyunların kısalığından kaynaklanıyor olabilir. Bu örneklemde 50 dakikalık tek run'ı olan bir imleç oyunu yok, I Only Moved My Mouse'un %60 kuralı ise oyuncu tepkisiyle sınanamayacak kadar yeni. İmleç oyunlarında önceden haber verilen doğuşlar, zayıf noktalar ve risk bölgeleri için kaynaklı bir örnek de bulunamadı.

Proje tarafında önerilerin bir kısmı birkaç sorunun cevabına bağlı. Üç saksının 6 noktası R1 yarıçapında tek alanı gerçekten aşıyor mu? Bot saksıları nasıl yerleştiriyor: kümeleyerek mi, karo değerine göre mi? R1–R3'te tarlada karo değiştiricisi var mı? R11–R50 arasında gezen/sabit farkı ne, yani geç oyun kendi kendine oynuyor mu? İnsan imlecinin gerçek hızı botun saniyede 5 hücresine göre nerede? Öğretici iki başlangıç saksısı varsayıyor mu ve başlangıç saksıları hazır mı yerleşiyor? Kullanıcının vermesi gereken kararlar da var: (a) üç saksı mı yoksa (b) geçici yabani noktalar mı tercih ediliyor; güç nötr solma kabul ediliyor mu; halkaya vuruş öncesi hareket verilmesi isteniyor mu; C'nin geç oyundaki %9–11'lik düşüşü hangi yolla kapatılacak?

## Sonuç

Hareket sorunu aslında "değerin yerini kim seçiyor" sorusu. Hover oyunları bu seçimi kendilerinde tutuyor ve oyuncuya ancak geç oyunda bir rahatlık olarak geri satıyor: hedef seçme kilidi, otomatik toplama, büyük alan. ERIGONE ise bu seçimi ilk dakikada veriyor. Bu yüzden oyunun en sevilen parçası olan planlama, açılıştaki hareketsizliğin de nedeni. Bu bakış çözümün sınırını da çiziyor. Kontrolü geri almak planlamayı öldürür. Doğru hamle kontrolü bırakmak ama ilk round'larda kusursuz kullanılamaz hale getirmek: tek halkaya sığmayan noktalar, birbirinden uzak doğan değerli karolar ve oyunun yerleştirdiği küçük bir hedef akışı.

İkinci ders, tempo ile hareketin ayrı eksenler olduğu ve birbirini itebildiği. C, R1 hasadını ikiye katladı ama R5'teki hareket getirisini neredeyse sıfırladı. Türün hiçbir örneği 50 dakikalık tek bir run'ı sınamadığı için "gevşet ama silme" eğrisini ERIGONE kendisi tanımlamak zorunda. Bunun için iki yönden sınırlanmış tek bir sayı yeter: alttan gezen/sabit (oyun kendi kendine oynamasın), üstten ışınlanan/gezen (tarla yetişilemez olmasın). İyi haber şu: oyun R10'da I Only Moved My Mouse'un seçtiği ~1,67 katlık oranı zaten kendiliğinden buluyor. İş yeni bir sistem kurmak değil, bu oranı Next Fest demosunun açılacağı ilk üç dakikaya taşımak.

## Kaynaklar

**Mağaza, geliştirici ve yama sayfaları**
- [Steam: Nodebuster](https://store.steampowered.com/app/3107330/Nodebuster/)
- [Steam: Keep on Mining!](https://store.steampowered.com/app/3769130/Keep_on_Mining/)
- [Steam: Space Rock Breaker](https://store.steampowered.com/app/4035270/Space_Rock_Breaker/)
- [Steam: Chop Chains](https://store.steampowered.com/app/4139720/Chop_Chains) ve [demo](https://store.steampowered.com/app/4170580)
- [Steam: Timber Rush](https://store.steampowered.com/app/4298880/Timber_Rush/)
- [Steam: Leaf Blower Revolution](https://store.steampowered.com/app/1468260/Leaf_Blower_Revolution__Idle_Game/)
- [Steam: (the) Gnorp Apologue](https://store.steampowered.com/app/1473350/)
- [Steam: Desktop Survivors 98](https://store.steampowered.com/app/3339780/Desktop_Survivors_98/)
- [Steam: Cursorblade](https://store.steampowered.com/app/2449040/Cursorblade/)
- [Steam: I Only Moved My Mouse](https://store.steampowered.com/app/5242350/I_Only_Moved_My_Mouse/) ve [Missroot geliştirici sayfası](https://missroot.com/i-only-moved-my-mouse/)
- [Steam: Cosmic Cursor](https://store.steampowered.com/app/2611750/Cosmic_Cursor/)
- [Steam: Mouselash](https://store.steampowered.com/app/3210870/Mouselash/)
- [KoM duyurusu, 2025-08-16 (100 bin satış)](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/1808061939401719)
- [Nodebuster duyurusu, 2024-09-03 (otomatik toplama)](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/6240387642473407362)
- [Nodebuster duyurusu, 2024-08-23 (flaş kapatma)](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/5875595438692820441)
- [Nexus Mods: KoM sayaç modu](https://www.nexusmods.com/keeponmining/mods/1)
- [App Store: Hole.io](https://apps.apple.com/app/hole-io/id1389111413)

**Ansiklopedi, wiki ve izleyiciler**
- [Wikipedia: Agar.io](https://en.wikipedia.org/wiki/Agar.io)
- [Wikipedia: Hole.io](https://en.wikipedia.org/wiki/Hole.io)
- [Wikipedia: Desktop Survivors 98](https://en.wikipedia.org/wiki/Desktop_Survivors_98)
- [Brotato Wiki: Waves](https://brotato.wiki.spellsandguns.com/Waves)
- [Brotato Wiki: Pistol](https://brotato.wiki.spellsandguns.com/Pistol)
- [Vampire Survivors Wiki: Experience Gem](https://vampire-survivors.fandom.com/wiki/Experience_Gem)
- [Raijin: Nodebuster](https://raijin.gg/app/3107330/Nodebuster) (tahmin)
- [Raijin: Space Rock Breaker](https://raijin.gg/app/4035270/Space_Rock_Breaker)
- [SteamData.ai: Desktop Survivors 98](https://steamdata.ai/game/3339780) (tahmin)
- [gg.deals: Nodebuster'a benzer oyunlar](https://gg.deals/game/nodebuster/similar-games/)

**İncelemeler ve eleştiriler**
- [Laura Michet, "Played: Nodebuster"](https://blog.lauramichet.com/played-nodebuster/)
- [The Mancunion, Nodebuster incelemesi, 2025-05-08](https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/)
- [The Stack (wurb.com), Nodebuster](https://www.wurb.com/stack/archives/7797)
- [IncrementalDB: Nodebuster incelemesi](https://www.incrementaldb.com/community/review/5808)
- [IncrementalDB: Keep on Mining! incelemesi](https://www.incrementaldb.com/community/review/5998)
- [IncrementalDB: Space Rock Breaker incelemesi](https://www.incrementaldb.com/community/review/8138)
- [Higher Plain Games: Nodebuster](https://higherplaingames.com/pc/nodebuster-review/) (kısmen özet)
- [Higher Plain Games: Keep on Mining!](https://higherplaingames.com/pc/keep-on-mining-review/) (özet)
- [Backloggd: Nodebuster incelemesi](https://backloggd.com/u/TrayKeyDan/review/2040755) (özet)
- [Missi the Achievement Huntress: Keep on Mining!](https://www.missitheachievementhuntress.com/keep-on-mining-review/)
- [Missi the Achievement Huntress: Space Rock Breaker](https://www.missitheachievementhuntress.com/space-rock-breaker-review/)
- [All Game No Filter: Keep on Mining!](https://allgamenofilter.com/2025/08/02/game-review-keep-on-mining-a-chill-grind-that-eventually-hits-bedrock/)
- [GamingHQ: Keep on Mining! – Worlds](https://gaminghq.eu/2026/04/01/keep-on-mining-worlds-review/)
- [AUTOMATON: Cursorblade, 2023-11-09](https://automaton-media.com/articles/newsjp/20231109-271413/)
- [PC Gamer: Desktop Survivors 98](https://www.pcgamer.com/games/roguelike/desktop-survivors-98-is-an-action-roguelike-that-moves-at-the-speed-of-your-mouse-which-is-to-say-pretty-fast/) (başlık ve özet)
- [Adrian Hon, "Brotato", mssv.net, 2023-08-29](https://mssv.net/2023/08/29/brotato/)

**Oyuncu yorumları ve tartışmalar**
- [Steam yorumları: Nodebuster (en beğenilen)](https://steamcommunity.com/app/3107330/reviews/?browsefilter=toprated)
- [Steam yorumları: Nodebuster (olumsuz)](https://steamcommunity.com/app/3107330/negativereviews/?browsefilter=toprated)
- [Steam yorumları: Keep on Mining!](https://steamcommunity.com/app/3769130/reviews/?browsefilter=toprated)
- [Steam yorumları: Space Rock Breaker](https://steamcommunity.com/app/4035270/reviews/?browsefilter=toprated)
- [Steam tartışması: KoM'da imleçle kazma zorunlu mu](https://steamcommunity.com/app/3769130/discussions/0/725768672857237304/)
- [Steam tartışmaları: Keep on Mining!](https://steamcommunity.com/app/3769130/discussions/)
- [cookieclickercalc: Idle vs Active Play](https://cookieclickercalc.com/articles/idle-vs-active-play) (topluluk kaynağı)
- [Steam rehberi: Cookie Clicker, Casual Clicking](https://steamcommunity.com/sharedfiles/filedetails/?id=2591407770) (topluluk kaynağı)
- [Mejoress: Nodebuster rehberi](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/) (hayran)

**Oyuncu duygusu özetleri (Vaporlens, makine özeti)**
- [Vaporlens: Nodebuster](https://vaporlens.app/app/3107330/nodebuster)
- [Vaporlens: Keep on Mining!](https://vaporlens.app/app/3769130/keep_on_mining)
- [Vaporlens: Keep on Mining! – Worlds](https://vaporlens.app/app/4286550/keep_on_mining_worlds/stats/details)
- [Vaporlens: Space Rock Breaker](https://vaporlens.app/app/4035270/space_rock_breaker)
- [Vaporlens: (the) Gnorp Apologue](https://vaporlens.app/app/1473350/the_gnorp_apologue)

**Tasarım ve erişilebilirlik**
- [Hopson, "Behavioral Game Design", 2001](https://www.gamedeveloper.com/design/behavioral-game-design)
- [Game Developer, "The rise of games you mostly don't play" (Pecorella)](https://gamedeveloper.com/design/the-rise-of-games-you-mostly-don-t-play)
- [Microsoft, Xbox Accessibility Guideline 107](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/107)
- [Game Accessibility Guidelines: basılı tutma gerektirmeyin](https://gameaccessibilityguidelines.com/avoid-provide-alternatives-to-requiring-buttons-to-be-held-down/)
- [Unity, video game accessibility basics](https://unity.com/blog/video-game-accessibility-basics)

**Proje girdisi (araştırma kaynağı değil):** ErkenTempoV1 bot ölçümleri ve imleç politikaları (`Docs/ErkenTempoV1.md`, `Docs/ErkenTempoV1/olcum/`), Hilal'in fare rotası kuralı (`Docs/CrescentFamily/CursorRoute.md`), `PlayerController` saldırı ritmi kodu, round süre tablosu (45/55/65 sn) ve kullanıcının daha önce verdiği his ve tasarım kararları.
