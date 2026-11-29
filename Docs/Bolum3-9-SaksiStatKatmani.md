# Bölüm 3.9 · Saksı stat katmanı (altyapı)

29 Kasım 2026. Çiftçi ve tırpan açıklamalarındaki etkilerin kurulabilmesi için stat sistemine iki katman eklendi:
saksının kendi statı ve genel oyuncu statı. Bu adım **yalnız altyapıdır**: oyundaki hiçbir veri değişmedi, oynanış
birebir aynıdır (aşağıda ölçüldü). Çiftçi ve tırpan etkileri sonraki adımlarda bu altyapıyla veri olarak kurulacak.

## Neden

- Saksılar kendi statını zaten hesaplıyordu: taban + bütün saksılara giden genel katkılar + altındaki karolar + rezonans.
  Ama bütün saksı türlerinin tabanı aynıydı. Asset'lerde üretim 5 sn; denge seti bunu bütün saksılar için 8 sn ile eziyordu.
- Genel katkı bütün saksılara birden uygulanıyordu. "Yalnız 1–2 hücreli saksılar" gibi bir etki yazılamıyordu
  (örneğin Fidelerin Ustası).

## Ne eklendi

| Parça | Ne yapar |
|---|---|
| `PlanterScope` (Assets/Scripts/Stats/PlanterScope.cs) | Bayrak: 1x1, 1x2, 1x3, 2x2, 2x3. Hiçbiri işaretli değilse "Bütün saksılar", yani eski davranış. Yön önemsiz: 2x1 = 1x2. |
| `StatModifier.planters` | Her modifier'a kapsam alanı. Eski dosyalarda bu alan yok, 0 okunur: bütün saksılar. |
| `PlanterScopes.Applies` | Tek kural. Kapsamsız katkı her hesaba uygulanır. Kapsamlı katkı yalnız bayrağı eşleşen saksıya uygulanır. Saksısı belli olmayan hesap (oyuncu statı, saksı belirtmeyen önizleme) kapsamlı katkıyı almaz. |
| `StatCalculator.ForPlanter / ForPlanterRaw` | Saksı statının tek hesabı: saksının tabanı ve kapsamı saksıdan okunur. Oyun, dükkân, simülatör, ekonomi analizörü ve lab bu yoldan hesaplar. |
| `RunBalanceSO.planterOwnBaseStats` | Tek bir saksıya özel taban (saksı + stat + değer). Öncelik sırası: saksıya özel değer, sonra bütün saksılar değeri, sonra saksının kendi asset değeri. Bütün denge setlerinde liste boş. |
| `StatManager.AddToSummedGroup` | Kapsamlı katkı toplanan temel güç kartı grubuna girmez (girseydi kapsamı kaybolurdu). Normal modifier olarak eklenir ve hata kaydı düşer. |
| Lab | Stat paneli, inceleme metni ("[yalnız 1x1, 1x2]"), kaynak dökümü ve bağımsız aritmetik kapsamı biliyor. Taban kaynağında "bu saksıya özel / bütün saksılar" ayrımı yapılıyor. |

**Sıra değişmedi.** Önce saksının tabanı gelir, sonra genel katkılar, altındaki karolar, rezonans, alt sınır (0,5 sn) ve en son tabandan taşan hızın nadirliğe dönmesi. Kapsam yalnız "bu katkı bu saksıya uygulanır mı" sorusunu ekler.

**Tırpan ayrı katman almadı.** Tek oyuncu ve tek tırpan olduğu için genel oyuncu statı zaten tırpanın katmanıdır. Planlanan tırpan etkilerinin hepsi oyuncu geneli için.

## Kullanım (editörde)

Bir modifier listesinde (çiftçi / tırpan seçeneği, boss ödülü, yetenek düğümü) her satırda artık **Planters** alanı var.
Boş bırakılırsa bütün saksılara uygulanır. 1x1 ve 1x2 işaretlenirse yalnız o saksılara uygulanır. Yalnız saksı
statlarında anlamlıdır: üretim, nadirlik, kaynak, XP, skor, davranış şansı, saksı hasarı. Oyuncu statına hiç uygulanmaz.

Saksıya özel taban için denge setinin **Planter Own Base Stats** listesine saksı, stat ve değer eklenir.

## Henüz yok (sonraki adımlar)

- Saksı fiyat çarpanı (genel ve saksıya özel). Fidelerin Ustası (2x3 +%50) ve Kâşif (+%20) bunu bekliyor. Geri satışta iade, ödenen fiyatın yarısı olmalı.
- Başlangıç altını (`StartingGoldBonus` tanımlı ama hiçbir yer okumuyor), Sınama ödülü seçim sayısı, Sınama kota çarpanı.
- Oyuncuya görünen kart yazısında kapsam ("1–2 hücreli saksılarda"). Kapsamlı veri eklenmeden önce yazılmalı, yoksa yazı etkiyi yanlış anlatır.
- Not: denge setleri patlama ve elektrik kilidini run başında açıyor (`startingUnlocks`). Kullanıcı kararı (29 Kasım): bu bilerek açık bir deneme, ileride kapatılacak. Elektrikçi'nin kilidi yine kurulur; etkisi deneme kapanınca görünür.

## Doğrulama

Hepsi izole kopyada (Library/VerificationProject) yapıldı. Kodu değiştirmeden önce (A) ve sonra (B), aynı işler aynı sırayla ve aynı tohumlarla koşuldu.
Kanıtlar: [Bolum3-9/](Bolum3-9/).

### 1) Oynanış değişmedi (B ↔ A)

| Ölçüm | Sonuç |
|---|---|
| Bot ölçümü `k39taban`: seçili profil Run50_GecOyunV1, 4 politika, 3 çiftçi, 2 tırpan, 8 run × R30, hedefsiz | 248 round satırında 151 oynanış sütunu aynı (hasat, skor, XP, level, kaynak, kart, boss). Farklı olanlar yalnız zaman sütunları (kare süresi, bot süresi). |
| Boss ödülü teklifleri ve seçimleri | 72 / 72 satır aynı |
| Yetenek ağacı alımları | dosya birebir aynı (md5 aynı) |
| Run sonu özeti | yalnız duvar saati sütunları farklı (`clockPrep`, `clockCards`, `clockRoundChoice`) |
| Lab sayısal kataloğu (80 kontrol) | birebir aynı: 61 PASS · 7 UYARI · 6 FAIL. Eski sonuç, yeni değil. |
| Lab durum özetleri (hash) | birebir aynı |
| Koşu simülatörü skor tablosu | birebir aynı |
| Karo denetimi (`ModifierAudit`, 40 karo gerçek saksı altında) | "saksıya ulaştı" stat satırlarının hepsi aynı |
| Rezonans testi | birebir aynı |

**Kalan farklar test gürültüsü, kod farkı değil.** Bazı testler sabitlenmemiş rastlantı kullanıyor: bitki canı, kritik hasar, kesilen bitkinin nadirliği.
Aynı B kodu ikinci kez koşulunca (B2) aynı satırlar yine farklı çıktı:

- karo denetiminde "bitki kesince XP" sayıları ve hata sayısı (A 18, B 19, B2 20);
- başlangıç seçimi testinde "B HP 98 / 157" (B2'de yine 98);
- geç oyun testinde kritik ark ve taşan hasar sayıları;
- lab'de taşma örneği.

Bu testler değişiklikten önce de düşüyordu:

| Test | Düşüş sebebi |
|---|---|
| Lab | Artçı gecikmesi: 0,6 sn ölçülüyor, ödül verisi 0,2 sn |
| Başlangıç seçimi | Run sonu metni |
| Geç oyun | Unity arama veritabanının kendi hata kaydı |
| Rezonans | Simge sırası |
| Ekonomi analizörü | Sahne XP asset'i ön koşulu |

Bunlar bu adımda düzeltilmedi.

### 2) Yeni davranış doğru (`PlanterScopeVerification`: 84 / 84 PASS)

**Eski veri ve eski hesap**
- Taban eski kuralla aynı: 5 saksı × 26 stat.
- Yeni hesap eski formülle bit düzeyinde aynı: 40 rastgele modifier seti, 5 200 hesap.
- Asset ve prefab'lardaki 603 modifier'ın hepsi "bütün saksılar" olarak okunuyor.
- Kaynak taraması: saksı statını kapsamı atlayarak hesaplayan çağrı yok.

**Kapsamın kendisi** (gerçek karolar Su ve Kristal, üretim −%10; büyük saksılarda XP ve nadirlik rezonansı aktif)
- 1–2 hücreli saksılara üretim ×0,80 tam doğru uygulanıyor. Kapsam dışındaki saksıların bütün değerleri bit düzeyinde aynı.
- Rezonans kapsamdan etkilenmiyor ve aynı sırayla üstüne uygulanıyor.
- Kapsamlı ve kapsamsız yüzdeler aynı havuzda toplanıyor (1 + 0,50 + 0,25). Ayrı çarpanlar çarpılıyor (×0,72).
- Hasat XP'si, hasat skoru ve patlama şansı yolları doğru.

**Sınırlar ve yan etkiler**
- Alt sınır 0,5 sn tutuyor; taşan hız nadirliğe dönüyor; kapsam dışındaki saksıda taşma yok.
- Yalnız kapsamı farklı iki modifier'dan doğru olanı siliniyor, önbellek yenileniyor.
- Kapsamlı katkı oyuncu statına sızmıyor. Kapsamsız katkı eskisi gibi uygulanıyor.
- Toplanan temel güç kartı grubuna girmiyor.
- Hepsi kaldırılınca saksılar başlangıç değerlerine bit düzeyinde dönüyor.

**Saksıya özel taban ve lab**
- Saksıya özel değer bütün saksılar değerinden, bütün saksılar değeri de asset değerinden önce geliyor.
- Lab'in bağımsız aritmetiği her boyutta oyunla aynı sonucu veriyor.

### Performans

- Hesaba her modifier için bir bayrak karşılaştırması eklendi. Yeni bellek ayrılmıyor, nesne oluşturulmuyor.
- 240 round'un toplamında ortalama kare süresi ×1,003 çıktı. Satır başına fark −%3 ile +%9 arasında ve iki yöne de dağılıyor; bu, sınırlı çekirdekte çalışan makinenin gürültüsü.

## Açık

- Kullanıcının Play'de bakması. Bu adımda görünür bir değişiklik yok; yalnız inspector'da modifier satırlarında **Planters** alanı çıkar.
- Commit yapılmadı.
