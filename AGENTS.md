# Proje talimatları

## Zorunlu dış kaynak ve lisans kuralı

Bu kural kullanıcının açık talebidir ve proje genelinde geçerlidir.

- İnternetten alınacak her yeni font, görsel, ses, model, animasyon, ikon, kod,
  paket, eklenti, araç veya diğer üçüncü taraf içerik için lisans, projede
  kullanılmadan veya bağımlılık olarak kurulmadan önce kontrol edilmelidir.
- “Ücretsiz”, “açık kaynak” veya bir paket deposunda bulunması tek başına izin
  sayılmaz. İlgili sürümün resmî lisans metni ve varsa varlığa özel koşulları
  incelenmelidir: ticari kullanım, değiştirme, oyuna gömme/dağıtma, atıf,
  telif bildirimi, adlandırma ve kaynak paylaşma yükümlülükleri.
- Kullanıcıya kullanımdan ÖNCE mutlaka açıkça bildirilmelidir: alınacak içeriğin
  adı ve kaynağı, lisans adı/sürümü, kullanım amacı ve projeyi etkileyen koşullar.
  Bildirimi yalnızca dosyaya, araç çıktısına veya commit mesajına yazmak yetmez;
  konuşmada da görünür biçimde açıklanmalıdır.
- Kullanıcı ücretsiz ticari kullanım istiyor. Her bildirimde ücret/royalty,
  oyun ekranında veya jenerikte kredi zorunluluğu ve dağıtım paketinde lisans/telif
  metni bulundurma zorunluluğu ayrı ayrı açıklanır. Ücretli lisans veya satış başına
  ödeme gerektiren içerik, kullanıcı bunu ayrıca kabul etmeden seçilmez.
- Lisans bulunamıyorsa, belirsizse veya amaçlanan kullanıma uygun değilse içerik
  projeye eklenmemeli/kullanılmamalıdır. Durum kullanıcıya açıklanmalıdır.
- Mevcut üçüncü taraf içerikten türev üretilirken de kaynak ve lisans açıklanır.
  Türev içerik sıfırdan özgün üretilmiş gibi sunulmaz. Gerekiyorsa isim değiştirilir;
  özgün telif, lisans ve NOTICE dosyaları korunur ve dağıtımda taşınır.
- Eklenen içeriğin kaynağı, sürümü, lisansı, kontrol edilen belge ve yükümlülükleri
  `Docs/ThirdParty-Licenses.md` dosyasına kaydedilir. Geliştirme araçları ile
  oyunda dağıtılan varlıklar ayrı belirtilir.
- Bu kural bildirim zorunluluğudur; kullanıcı ayrıca istemedikçe her uygun
  lisanslı içerik için tekrarlanan onay talebi oluşturmaz. Bildirim atlanamaz.

## Zorunlu oyun yazısı (çeviri listesi) kuralı

Bu kural kullanıcının açık talebidir (5 Kasım 2026) ve proje genelinde geçerlidir.
Ayrıntılar: `Docs/Ceviri/Yerellestirme.md`.

- **Oyuncunun gördüğü her yeni yazı** ana listeye eklenir:
  `Assets/Localization/GameText.csv`. Kapsam: düğme, başlık, ipucu, tooltip,
  bildirim, kart, diyalog, veri adı ve açıklaması.
- Yazı koda, sahneye, prefab'a ya da asset alanına **düz metin olarak bırakılmaz**.
  - Koddaki yazı `GameText.Get` / `GameText.Format` ile okunur.
  - Sahnedeki ya da koddan kurulan etiket `LocalizedText` (veya `LocalizedText.Bind`)
    ile bağlanır.
  - Veri adları asset'in çeviri özelliğinden okunur: `DisplayName` benzeri,
    `GameText.Data` kullanır.
- Her satırda üç alan doldurulur:
  - `en`: kaynak dil, boş kalamaz;
  - `tr`;
  - `note`: çevirmen notu. Yazının nerede göründüğünü ve her yer tutucunun ne
    olduğunu söyler.
- Cümle parça parça birleştirilmez. Değişken yer tutucuyla (`{0}`) tek anahtarda
  yazılır. Sayıya göre değişen İngilizce çoğul `{0:plural:{} round|{} rounds}`
  biçimiyle yazılır.
- Hücrede satır sonu kullanılmaz; gerekirse `<br>` kullanılır. Renk ve boyut
  etiketleri mümkünse kodda kalır.
- Sayılar dile göre biçimlenir: `GameText.Number` ve `GameText.Culture`. Binlik
  ayırıcı için `GameText.GroupSeparator` kullanılır.
- Dil değişince yazı yenilenmeli: `LocalizedText` ya da `GameText.Changed`.
  Karede yazı kurulmaz.
- Yeni yazı ekleyen iş bitince `LocalizationVerification` çalıştırılır. Kapsam
  kontrolü koddaki her anahtarın ve oyuna giren her veri adının listede olduğunu,
  İngilizce sütunda Türkçe harf kalmadığını denetler. Sonuç kullanıcıya bildirilir.
- Yalnız geliştiriciye görünen yazılar (log, doğrulama mesajı, test penceresi,
  Mechanics Test Lab) bu kurala tabi değildir.

## Görsel tasarım

UI çalışmaları için `Docs/UI-Art-Direction.md` esas alınır. Ortak comic dil,
her öğenin birebir aynı şekil ve detaylara sahip olması anlamına gelmez.

## Zorunlu editörde düzenleme ve önizleme kuralı

Bu kural kullanıcının açık talebidir (11 Kasım 2026). UI ve görsel yerleşim
işlerinde, MCP ile yapılan değişiklikler dahil, proje genelinde geçerlidir.

- **Görünüm Play'e basmadan editörde incelenebilmeli ve düzenlenebilmelidir.**
  Yalnız oyun başlayınca görünen bir tasarım, editör tarafı tamamlanmadan
  bitmiş iş olarak sunulmaz.
- Sabit görsel iskelet, hiyerarşi, konum, boyut, anchor, boşluk, font, sprite
  ve materyal tercihleri sahne, prefab veya uygun serileştirilmiş tasarım
  verisinde tutulur. Bunları değiştirmek için C# kodu düzenlemek gerekmemelidir.
- `Awake`, `Start`, `OnEnable` veya runtime bootstrap içinde, editörde
  kaydedilmiş tasarımı sabit değerlerle yeniden yazan görünüm yamaları eklenmez.
  Kod veri bağlama, oyun durumuna göre görünürlük ve durum değişimi, etkileşim
  ve animasyonu yönetir. Duruma veya ekran boyutuna bağlı yerleşim gerekiyorsa
  ayarları editörden yönetilir ve aynı kurallar önizlemede de kullanılır.
- Dinamik kart, liste ve yetenek ağacı gibi veriden üretilen arayüzlerde
  düzenlenebilir görsel prefab'lar kullanılır. Editörde örnek/veri tabanlı
  önizleme veya açık bir "Oluştur / Güncelle" aracı sağlanır. Önizleme ile
  oyun aynı tasarım verisini ve yerleşim hesabını kullanır; iki ayrı tasarım
  sürümü oluşturulmaz. Dinamik içeriğin runtime'da üretilmesi yasak değildir.
- Editör önizlemesi oyun manager'larının çalışmasına, aktif bir run'a veya
  satın alma/kayıt işlemlerine ihtiyaç duymaz; oyun ilerlemesini değiştirmez.
  `[ExecuteAlways]` mevcut oyun sınıflarına topluca eklenerek çözüm üretilmez;
  editör işlemleri ile oyun davranışı açıkça ayrılır.
- Oluşturma/güncelleme aracı tekrar çalıştırıldığında nesne, bileşen, materyal
  veya olay dinleyicisi çoğaltmaz. Yalnız yönettiği öğeleri günceller; mevcut
  referansları ve kullanıcı düzenlemelerini korur. Kalıcı editör değişiklikleri
  Undo ve sahne/prefab kayıt akışına uygun yapılır; geçici önizlemeler temizlenir.
- MCP ile yapılan kalıcı görsel düzenlemeler Edit Mode'da doğru sahne/prefab'a
  uygulanıp kaydedilir. Play Mode'da yapılan geçici değişiklikler veya yalnız
  ekran görüntüsü alınması kalıcı uygulama sayılmaz.
- UI işi tamamlanırken hem Edit Mode görünümü hem Play Mode davranışı kontrol
  edilir: kaydedilmiş görünüm yeniden açıldığında korunmalı, oyun başladığında
  beklenmedik biçimde değişmemeli; panel aç/kapa ve önizleme yenilemede çoğalma
  olmamalıdır. Dil değişimi ve ilgili ekran boyutları da kontrol edilir.
  Yapılmayan doğrulamalar ve kalan eksikler kullanıcıya açıkça bildirilir.
- Görsel kurulum/yerleşim, veri bağlama ve oyun kuralları ayrı sorumluluklar
  olarak tutulur. Mevcut runtime ağırlıklı ekranlar, ilgili ekran üzerinde
  çalışılırken bu yapıya aşamalı taşınır; bu kural tek başına tüm projeyi
  yeniden yazma talimatı değildir. Ölçüler ve tamamlanma notları ilgili UI
  dokümanlarında son uygulamayla tutarlı tutulur.

## Genel çalışma kuralları

### Başlarken

- Projede zaten olan bilgiyi kullan: talimat dosyaları, dokümanlar, önceki
  kararlar. Her işe soru listesiyle başlama. Gerçekten eksik olan için az ve
  odaklı soru sor. Cevap beklerken bağımsız işlere devam et.
- Yeni oyunda önce çekirdek döngüyü, hedeflenen deneyimi, kapsamı ve küçük,
  oynanabilir bir ilk hedefi belirle. O hedef oynanıp doğrulanmadan ona bağlı
  sistemlere geçme.
- Mevcut mimariye, adlandırmaya, kod stiline ve onaylı görsel referanslara uy.
  Bilerek yarım bırakılmış öğretici hedeflere dokunma.
- Büyük adımlardan önce kısa bir plan sun ve onay bekle. Yayınlama, satın alma,
  kapsamı genişletme ve projenin kendi onay adımları her zaman onay ister.
  Küçük ve kapsam içindeki işleri sormadan yap.

### Uygularken

- İşe başlamadan başarının neye benzeyeceğini kısaca yaz: gözle kontrol
  edilebilir kabul ölçütleri.
- Özellik gerçek projede bitirilir: sahne bağlantısı, varlıklar, girdi, UI, ses
  ve ayarlar dahil. Hiçbir yere bağlanmamış bir script bitmiş özellik sayılmaz.
- Motorun desteklenen iş akışlarını kullan. Varlık kimliklerini (GUID),
  serileştirmeyi, kayıtları, açık arayüzleri ve kullanıcının düzenlemelerini koru.
- Kapsam dışına çıkma: ilgisiz yeniden düzenleme, yeni framework, paket
  yükseltmesi ya da istenmemiş özellik ekleme.
- Tanıdık olmayan bir görsel ya da teknik yöntemi önce tek örnekte dene.
  Beğenilirse yay. Onaylı varlıkları ve çözümleri yeniden kullan.
- Her işin tek sahibi olur. Paralel çalışma yalnız kullanıcı isterse yapılır.
  Editör, sahne ve prefab her zaman tek elde kalır. Worktree kullanılmaz.
- Görsel ve cila değişikliklerinde performans ve sızıntı kontrol edilir:
  havuzlama, üst sınır, her karede bellek ayırmama, temizlik. Sonuç raporlanır.

### Doğrularken

- Kod: gerçek projede derlendiğini doğrula, ilgili mevcut testleri çalıştır.
  Anlamlı bir davranışı koruyacaksa test ekle.
- Oynanış: etkilenen yolu gerçekten çalıştır. UI ve görsel: ekrana çıkan sonuca
  bak. Animasyon, ses ve zamanlama: kod ya da tek bir kare yerine deneyimin
  kendisini incele.
- Kayıt ve ortak sistemlerde uyumluluk ve gerileme yollarını geçici veriyle test
  et. Gerçek kayıtları koru, geçici ayarları geri al.
- Önce etkilenen davranışı test et. Bağımlılık, hata ya da risk varsa testi
  genişlet. Her küçük görsel ayardan sonra bütün testleri yeniden çalıştırma.
  Ağır testler kullanıcının bilgisayarını yavaşlatacaksa önceden haber ver.
- Tekrarlanabilir gerileme testlerini keşif amaçlı oynamadan ayır. Hata için
  beklenen davranışı, gerçekleşeni, tekrar adımlarını ve kanıtı yaz.
- Şunları birbirine karıştırma: benzetilmiş girdi ile gerçek cihaz, editör
  performansı ile build performansı, gözlenen oyuncu davranışı ile "eğlenceli
  olur" varsayımı.
- Yapılmamış bir kontrolü geçti diye raporlama.

### Gözden geçirme ve düzeltme

- Gözden geçirme gerçek değişikliğe, ilgili arayüzlere ve doğrulama kanıtına
  bakar. Uygulamayı baştan tekrar etmez.
- Birbiriyle ilgili düzeltmeleri birlikte yap. Aynı hata odaklı bir düzeltmeden
  sonra da sürüyorsa yeniden deneme: teşhisi sorgula, eksik kanıtı topla.
- Kabul ölçütü tuttuktan sonra cilalamaya devam etme. Onaylanmış şeyi yeniden
  üretme.

### Bağlam ve rapor

- Hedefli arama, sınırlı log ve mevcut dokümanlarla çalış. Gerekiyorsa kısa bir
  devir notu tut. Yeni bir doküman sistemi kurma.
- Ara güncellemeler kısa olsun: yalnız önemli bulgular, kararlar ve engeller.
- İş sonu raporu şunları içerir: ne teslim edildi; ne doğrulandı (yazıldı / test
  edildi / ekranda görüldü / kullanıcı onayladı ayrı ayrı); kalan eksikler ve
  bekleyen kararlar; varsa önemli yeniden iş.

### Bu projeye özel ekler

- Denge kararları `Docs/Denge-Defteri.md` dosyasına işlenir. Güncel profil
  `Run50_GecOyunV1`'dir; eski profillerin sonuçları bulgu sayılmaz.
- Toplu Unity testleri seri ve düşük öncelikle çalışır. Ses ya da video çalan
  testler sessize alınır. Uzun ölçüm setleri önceden haber verilir.
