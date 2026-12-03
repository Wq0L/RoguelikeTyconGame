# Bölüm 3.9.4 · Açılış duyurusu (Eri + kart)

30 Kasım 2026. Kullanıcı:

- "Oyun içinde görev açılınca Eri söyler: artık bunu yeni denemelerinde kullanabilirsin. Kartlar sıra sıra gelir. Run sonu ekranında da gösterebiliriz tabii ki."
- "Diyalog varken açıldığında problem çıkmamalı. Diyalog varken bekletiriz, gidince açabiliriz ya da farklı bir çözüm uygulayabiliriz."

## Oyun içi

- **Ne olur:** Bir çiftçi ya da tırpan kalıcı olarak açıldığı anda Eri küçük konuşma kutusunda söyler:
  - Çiftçi için: "Mmm, Tüccar artık seninle! Yeni denemelerinde onu seçebilirsin."
  - Tırpan için: "Mmm, Geniş Orak artık senin! Yeni denemelerinde onu kullanabilirsin."
- **Kart:** Kutunun üstünde açılış kartı zıplayarak belirir. Görünümü run sonundaki kartla aynı: krem kart, altın "YENİ ÇİFTÇİ!" / "YENİ TIRPAN!" etiketi, altın kare yuvada portre ve ad. Kart Eri susunca çıkar.
- **Birden çok açılış:** Sırayla gelir; her biri kendi cümlesi ve kartıyla.
- **Round dışında açılan:** Yerleştirme, dükkân, kart seçimi ya da round sonu sırasında açılan seçeneği Eri bir sonraki round başında söyler.
- **Zaferle açılan:** Run sonu ekranında görünür.
- **Tıklama:** Kart tıklama almaz; oyuncunun vuruşunu engellemez.

## Diyalogla çakışma

| Durum | Ne olur |
|---|---|
| Eri başka bir şey söylerken seçenek açılır | Duyuru sıraya girer, konuşma bitince gelir |
| Duyuru sürerken öğretim / hikâye / adlandırma gelir | Duyuru ona yol verir: konuşma hemen açılır, anı kaçmaz. Duyuru henüz okunmadıysa (yazı bitmemiş ya da 1,5 sn'den az okunmuş) konuşmadan sonra yeniden gelir |
| Duyuru sürerken round içi tepki gelir | Duyuru kesilmez, tepki ondan sonra gelir |
| Kart seçimi gibi bir ekran duyuruyu okunmadan keser | Duyuru sıranın başına döner, sonraki round başında yinelenir. Okunmuşsa yinelenmez |
| Run sonunda Eri'nin büyük konuşması açık (Sınama kaybı, zafer hikâyesi) | Açılış kartları perdenin arkasında zıplamaz. Gizli bekler, konuşma kapandıktan 0,3 sn sonra sırayla zıplar |
| Ana menü, run sonu, yeni run | Bekleyen duyurular boşalır. Bu run'ın açılışları run sonu ekranında kartla görünür |

## Run sonu

- Kart yeri 2'den 4'e çıktı.
- 3–4 açılışta satır, kart tasarımı bozulmadan orantılı küçülür. Satırın dayanak noktası üst kenarda olduğu için kartlar panelin alt kenarına iliştirili kalır.
- Kart ölçüleri sahneden okunur; kodda sabit ölçü yok.

## Kod

- `QuestTracker.OptionUnlocked` (yeni olay): Seçenek kayda yazıldıktan sonra, açılan seçenek başına bir kez tetiklenir.
- `DialogueDirector`, "açılış duyurusu" bölümü:
  - duyuru sırası, `AnnounceUnlock` ve `TryAnnounce`;
  - yol verme `Offer` içinde;
  - kesilme `OnState` içinde;
  - boşaltma `ClearAnnouncements` içinde.
- Duyuru diyalog kataloğuna ve "görüldü" kaydına bağlı değil; her açılış zaten bir kez olur.
- `DialogueBox.Show(entry, argument)`: Satırdaki {0} her yazımda yeniden okunur. Bu yüzden dil değişince ad da çevrilir.
- `UnlockToastUI` (yeni):
  - Kartın verisi ve hareketi; saati Eri kutusununki.
  - Tek örnek; giriş bitince ve kapalıyken Update çalışmaz; karede bellek ayırmaz.
- `RunEndVignette`: Açılış kartları Eri'nin büyük konuşması kapanana kadar bekler (`StepLate`).
- `RunCompleteUI.FitUnlockRow`.
- Yazılar: `unlock.farmer.0` ve `unlock.scythe.0` (tr / en). Kartın etiketi, run sonundakiyle aynı anahtar.

## Kurulum (editör kuralı)

1. `Tools > Comic UI > Açılış Kartı: Kur - Güncelle`:
   - Yeni prefab: `Assets/Resources/UI/Unlock/UnlockToast.prefab`.
   - Editörde açınca örnek bir seçenekle dolu görünür.
   - İkinci çalıştırma düzene dokunmaz.
   - `Prefab'ı Sıfırdan Kur` (onay ister) baştan yazar.
2. `Tools > Comic UI > Run Sonu Ekranı`: 4 kart yeri ve satır.

Kart prefab'ı yoksa Eri yine söyler, yalnız kart çıkmaz.

## Doğrulama (izole kopya)

| Test | Sonuç |
|---|---|
| `UnlockAnnouncementVerification` (yeni) | 24 / 24 |
| `RunEndScreenVerification` | 41 / 41. Zaferde 3 açılış: satır küçüldü, kartlar panele iliştirili, butonlara değmiyor |
| `DialogueFlowVerification` | 86 |
| `DialogueVerification` | 74 |
| `StartLoadoutVerification` | 102 / 102 |
| `QuestUnlockVerification` | 24 / 24 |
| `DemoVerification` | 65 / 0 |
| `IntroVideoVerification` | 45 |
| `LocalizationVerification` | geçti |
| `TextFitTourVerification` | 10 / 10 |

**`UnlockAnnouncementVerification` (yeni) neleri sınıyor:**
- **Kurulum:** Kurulum aracı kartı kuruyor; ikinci çalıştırma düzene dokunmuyor. Prefab önizlemesi dolu ("YENİ ÇİFTÇİ! · Tüccar"), kart tıklama almıyor.
- **Gerçek görev:** Tek vuruşta 9 Efsanevi; önceki run'lardan 995 hasat birikmiş.
  - Tüccar ve Geniş Orak açıldı.
  - Eri hemen Tüccar'ı söyledi; Geniş Orak sırada bekledi, sonra tırpan cümlesi ve "YENİ TIRPAN!" kartıyla geldi.
  - Kart tek örnek; ekranın içinde, Eri'nin kutusunun üstünde.
  - Kartın hareketi 300 adımda 0 bayt bellek ayırdı.
- **Kesilme:** Okunmadan kesilen duyuru tekrarlandı, okunmuş olan tekrarlanmadı.
- **Round dışı:** Dükkânda açılan seçenek round başında söylendi.
- **Boşaltma:** Yeni run ve ana menü bekleyen duyuruları boşalttı.
- **Dil:** Dil değişince cümle ve kart çevrildi.
- **Diyalog çakışması:** Öğretim gelince duyuru yol verdi, sonra yeniden geldi; tepki duyuruyu kesmedi.
- **Run sonu:** Eri'nin büyük konuşması 10 sn açık kaldı; kart bu sürede gizli bekledi, konuşma kapanınca zıpladı ve tam boya ulaştı.
- **Sığma:** 10 açılışın cümlesi kutuya, adı ve etiketi karta sığıyor (tr / en).

**Diyalog akışı testinde bulunan sorun (düzeltildi).** Kart ilk duyuruda, yani round ortasında oluşturuluyordu. Testin "konuşma gösterirken nesne
oluşmaz" kontrolü bunu yakaladı. Artık kart, Eri'nin yöneticisi kurulurken bir kez oluşturuluyor.

**Henüz yapılmadı:** Play'de gözle bakılmadı. Test ekranı 640×480; kartın oyundaki boyu ve yerini kullanıcı görecek.
