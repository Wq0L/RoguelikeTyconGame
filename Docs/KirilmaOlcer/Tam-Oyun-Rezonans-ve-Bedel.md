# Tam oyun · Rezonans, güç eğrisi ve Sınama bedelleri

12 Aralık 2026 · Run50_GecOyunV1 · Tasarım ve ölçüm taslağı

## Karar

İlk denemede B düzeyini, kenardan komşu saksıların birbirine fayda sağlaması olarak sınayalım. C düzeyi aynı etkinin iki adım uzağa ulaşmasını sağlasın. İkinci halkaya ulaşmak için ileride özel bir ödül ya da rezonans gereksinimi denenebilir. Bir saksı, üç hücresi temas etse de, aynı kaynağın bonusunu bir kez alır. Laboratuvarın yerleşim sayfası bu varsayımı sabit hasatlarla hesaplar.

İlk hedef, aynı tarlada **farklı iki yerleşimin farklı ödülleri değerli hale getirmesi**. Örneğin üç saksıyı destekleyen bir konum ile nadir hasadı yüksek tek saksıyı destekleyen konum arasında gerçek bir tercih olmalı. Çok komşu saymak her tarlada tek doğru cevap olursa yeni bir güç kaynağı eklemiş oluruz. O durumda ikinci halkayı açmadan önce bonusu hangi saksıların kullanabildiğini değiştirelim.

## Emsallerde oyuncunun gördüğü fark

Oyuncu görüşleri tekil örneklerdir. Oranlar ve tasarım önerileri ERIGONE için sınanacak varsayımlardır.

| Emsal | Gözlem | ERIGONE için karar |
|---|---|---|
| Backpack Hero | Bir oyuncu, düzenli dizilimle en etkili konum arasında seçim yapmayı ve doğru yerleşimle yüksek güce ulaşmayı özellikle seviyor. Tote güncellemesi mevcut eşyalarla uyumlu parçaların teklif ihtimalini de artırmış. [Oyuncu yorumu](https://steamcommunity.com/profiles/76561198172087829/recommended/1970580) · [Geliştirici notu](https://steamcommunity.com/app/1970580/announcements/) | Karo teklifini, tarlada tarif oluşmasını ve o tarifi kullanabilmeyi ayrı say. Önce alanın gerçekten kullanılabildiğini ölç. Otomatik teklif desteğini ancak parça kıtlığı doğrulanırsa dene. |
| Balatro | Bir oyuncu yeni Joker birleşimlerinin planını değiştirmesini seviyor. Başka bir oyuncu farklı kartların aynı optimizasyon sırasına çıkmasından yakınıyor. Geliştirici 1.0.1f ile hem hedef eğrisini hem bazı zorluk bedellerini değiştirmiş. [Olumlu yorum](https://steamcommunity.com/profiles/76561197993677183/recommended/2379780) · [Çeşitlilik tartışması](https://steamcommunity.com/app/2379780/discussions/0/4345491756988854781/) · [Yama](https://store.steampowered.com/news/app/2379780/view/4208127528883891675) | Ödül adediyle birlikte hangi saksıların üretim yaptığına bak. Aynı 2×3 Enerji düzeni bütün yolların en iyi sonu olursa ikinci bir oynanış yolu aç. |
| Luck be a Landlord | Geliştirici bir run boyunca birden çok stratejinin kullanılmasını ödüllendiriyor. [Tasarımcı yanıtları](https://blog.trampolinetales.com/questions-and-danswers/) | Su ile erken XP kazanmış bir oyuncu sonradan Elektrik Bilgisi veya başka bir yola dönebilsin. Birleşimin tüm halkalarını bulmadan da ilk yatırım bir işe yarasın. |
| Slay the Spire | Oyuncular ellerindeki desteye göre bazı boss ödüllerinden vazgeçmeyi tartışıyor. [Oyuncu tartışması](https://steamcommunity.com/app/646570/discussions/0/3288067088099430863/) | Güçlü havuzun tamamı bedelli olduğunda her teklifte bedelsiz bir alt aşama alternatifi veya geçme hakkı bırak. Kalıcı bedelin kapsamını kartta göster. |

Önceki emsal raporundaki Balatro ve CloverPit sayıları farklı süre birimlerinde. ERIGONE'de dönemler 3 veya 4 round ve süreleri değişebiliyor. Her dönemde üretilen puan/sn artışını gereken puan/sn artışına böl. R13'te taban grubunda bu değer yaklaşık 1,78 / 2,97 = 0,60. Bu, oyuncunun kota payının medyan %40 düştüğünü anlatır. R16 ve R20'ye ulaşan grubun bileşimi değişir. Kayıpları ayrıca izle. [Emsal eğrileri](../../reports/Kotalı%20roguelike%20kırılma%20eşiği.md) · [Laboratuvar](Denge-Laboratuvari.html)

## Karo nasıl güce dönüşüyor?

1. Aile açılır. Normal tek adayda aile şansı, ağırlığının açık ağırlıklar toplamına oranıdır. Üç bağımsız adayda en az bir kez görünme olasılığı `1 − (1 − p)³`. Özel ilk davranış teklifi ayrı bir çekiliştir.
2. Oyuncu seçer. Karo açık ve karosuz hücrelerden birine eşit şansla gider. Saksı hücreyi kaplasa da altına karo gelebilir. Yeni alan açılınca eski karolar yerinde kalır. Dolu alanda yükseltme veya temel güç seçilir.
3. Karo zarının aralığını nadirlik belirler. Kademeli açılım sayfası aile ağırlıklarını, nadirlik tablosunu ve 40 karo aralığını proje kaynaklarından okur. Tek karoda seviye katsayısı `1 + 0,25 × seviye`. Tetik şansı her zar için en çok %100 alınır. Kristal puanı nadirlik ağırlığıdır. Elektrik tetiği kullanılabilir hedef yokken boşa gidebilir.
4. Saksının kapladığı hücreler tarifi oluşturur. Su çiftinin verdiği Bilgelik ×1,5 XP'dir. Oyuncunun sonraki seviye ve kart fırsatları simüle edilince puana etkisi ölçülür. İki Su 11×11 açık tarlaya eşit dağıtıldığında belirli bir çift için 1/7.260, herhangi bir kenar çifti için 220/7.260 olasılık vardır.
5. Toplam güçte `kota oranı = hasat/sn × puan/hasat ÷ gereken puan/sn`. Eşleşmiş oranların geometrik ortalamaları bu çarpımı korur. Gerçek nedensel katkı için aynı seçim anından çatallanmak gerekir.

**Saha bulgusu.** R10 Anten ve Bilek teklifine göre seçilmiş 17 tarlanın 6’sında en az bir bitişik Su çifti var. İkisinde Bilgelik kurulu. Hiçbirinde iki hücresi de boş ve bitişik Su çifti yok. Bu sonuç tüm R10 tarlalarının oranını vermez. Tekliflerden önceki saksı yerleşimleri, saksı satma ve yenisini alma maliyeti sonraki ölçümde önemli.

**Sınır.** Kademeli sayfa 80 bot başlangıcının mağaza kayıtlarından alanı, açık aileleri ve Kart Sezgisi'ni çıkarır. Su sayısı günlükte var. Diğer ailelerin adetleri üç normal kart varsayımıyla örneklenir. Kayıtlı alışveriş ve kart adetleri sabit kalır. Oyuncu davranışı, kazanma olasılığı ve XP geri beslemesi yalnız bu modelle belirlenemez.

## Ödül bedelleri

Tam oyun havuzu 7 erken, 12 orta ve 12 güçlü ödül içeriyor. İlk test adayları aşağıda. Değerler deneme başlangıcıdır. Bol Seçenek ve Saksılara Güven mevcut takaslarını korur. Çiftçi ve tırpanda olduğu gibi her kartta kazanılan ve kaybedilen şey, süresi ve etkilenen hedef açıkça yazılmalı. [Mevcut katalog](../Odul-Rezonans-Katalogu.md) · [Önceki bedel araştırması](../../reports/Roguelike%20ödül%20bedelleri.md)

### Orta havuz · R12 sonrası

| Ödül | Artı | İlk deneme bedeli | Kontrol |
|---|---|---|---|
| Kolay Tetik | Davranış şansı ×1,35 | Yalnız ikinci ve üçüncü alımda bir dönem doğrudan hasar ×0,95 | Tavan yüzünden ek tetik yoksa bu yığını tekliften çek |
| Nadir Avcısı | Nadir+ bitkiye doğrudan ×1,5 | Sıradan ve sıra dışı bitkilere doğrudan ×0,90 | Zaten tek vuruşsa bedel fiilen sıfırdır |
| Ağır Darbe | Kritik çarpanı +0,75 | Bir dönem kritik olmayan doğrudan hasar ×0,92 | Kritik ağırlıklı ve davranış ağırlıklı tarlalarda ayrı ölç |

Kalan dokuz orta ödülü ilk karşılaştırmada bedelsiz tut. Anten ve Hilal yollarını açan parçaların üst üste maliyet üretmesini önle.

### Güçlü havuz · R22 sonrası

| Ödül | Artı | İlk deneme bedeli | İzlenecek kayıp |
|---|---|---|---|
| Dev Tırpan | Doğrudan ×1,6 | Davranış hasarı ×0,85 | Davranışla alınan ek hasat |
| Çevik Bilek | Vuruş aralığı ×0,70 | Sonraki iki dönem yeni 2×3 alımı kapalı | Alınabilirken kaçırılan saksı. Önceden alınanlar korunur |
| Geniş Savuruş | Yarıçap ×1,32 | İki dönem seviye başına bir seçim eksik | Gerçekte kaybedilen seçim sayısı |
| Artçı Patlama | İkinci patlama dalgası | Elektrik hasarı ×0,80 | Karma tarlada kaybolan elektrik hasadı |
| Çifte Akım | İkinci elektrik dalgası | Patlama hasarı ×0,80 | Karma tarlada kaybolan patlama hasadı |
| Hasat Ritmi | Her beş doğrudan hasatta güçlenen vuruş | Güçlü vuruş dışındaki doğrudan hasar ×0,95 | Eşik altına düşen normal vuruşlar |
| Zincir Hasat | Davranış yeni davranışı tetikler | Sonraki Sınama hedefi ×1,25 | Kota ve Sınama kaybını ayrı izle |
| Bol Seçenek | Seviye başına +1 seçim | Doğrudan hasar ×0,80, mevcut | Kazanılan seçimler ve doğrudan hasat |
| Saksılara Güven | Davranış hasarı ×1,5 | Seviye başına −1 seçim, mevcut | Ulaşılan seviyelerde eksilen seçim |
| Kapalı Devre | Hattan ek vuruş | Bir dönem antenin hedeflediği saksılarda XP ×0,80 | Yerel XP ve kaçan seviye |
| Dolunay | Büyük ek hilal | Bir dönem doğrudan kritik şansı −5 yüzde puanı | Kaçırılan kritikler. Duraklamayı ayrıca bedel sayma |
| Çifte Tetik | Davranışı tekrarlar | Sonraki Sınama ödülünde bir aday eksik | Seçilebilir başka ödül ekranı varsa uygula |

**Uygulama sırası.** İlk deneme Dev Tırpan, Kolay Tetik ve Zincir Hasat. Kapalı Devre, Dolunay ve Çifte Tetik için önce bedelsiz gücü ve erişimi doğrula. Mevcut çiftçi veya tırpanla üst üste binen bir bedeli birleşik sonuçla göster. Aynı eksi iki defa alındığında tek bir kayıp yaratıyorsa ikinci bedelin gerçek maliyetini sıfır say. Güçlülerin tamamına bedel verilmesi, eski üç anlaşma sınırıyla çakışabilir. Bu taslakta üç sınırı uygulanmıyor.

## Birleşim ve bedel nasıl sınanacak?

- **Birleşim** için aynı tarlayı dört kolda oynat. Taban, yalnız rezonans, yalnız boss ve ikisi birlikte. Aynı dönem ve akışta pozitif puan/sn ile `S = birlikte × taban ÷ yalnız rezonans ÷ yalnız boss`. S = 1 bağımsız çarpıma eşittir. S > 1 fazla etkileşimi gösterir. Erken elenenleri ayrıca say.
- **Bedel** için aynı teklifi üç kolda oynat. Alternatif, yeni ödülün bedelsiz hali, bedelli hali. Net katkı bedelli ÷ alternatif, bedel katsayısı bedelli ÷ bedelsiz güçtür. Bir sonraki Sınama hedefi değişiyorsa ayrıca Sınama oranını karşılaştır. Net gücü eşleştirmek için ilk tahmin `hedef net oran ÷ ölçülen brüt oran`. Sonuç toplam üretim katsayısıdır. Örneğin 1,40× brüt gücü 1,10× nete yaklaştırmak yaklaşık 0,786× toplam güç gerektirir. Bu değeri doğrudan hasar statına uygulama. Önce o statın üretime etkisini farklı değerlerde ölç.
- **Karar** için deneyden önce tek ana ölçü seç. İlk öneri, aynı tekliften sonraki iki dönemde uygun ve uyumsuz tarlalarda net kota katkısının yön değiştirmesi. Destekleyici ölçüler erken eleme, teklif sıklığı ve R30–40 kırılması. %10 hedefi için payda bütün başlangıçlar. Tek bir run birkaç dönem eşiği aşsa da bir kez sayılır. Aynı tohumun botları ve akışları birbirine bağlıdır. Adayı ayrı tohumlarda tekrar et.
- **İnsan kontrolü** için aynı tarlada oyuncunun seçimi, ilk büyük saksı zamanı ve R10–16 kota payını botla karşılaştır. Bugünkü bot verisi oyuncuların ne kadar eğlendiğini veya hangi ödülü adil bulduğunu ölçmüyor.
