# Genel çalışma kuralları (şablon)

Projeden bağımsız sürüm. Yeni projede "## Genel çalışma kuralları" başlığından
itibaren `AGENTS.md` dosyasına kopyalanır (Codex ve Claude ikisi de okur).
Aynı metin `~/.claude/CLAUDE.md` dosyasında da var. Değiştirirsen ikisini birlikte
güncelle. ClickerGame'e özel ekler `AGENTS.md` içinde ayrıca durur.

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
