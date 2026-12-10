# Denge protokolü

Tarih: 5 Aralık 2026. İlgili belgeler: `Docs/Kirilma-Tasarimi.md` (hedefler, kovalar, faz bütçesi), `Docs/Denge-Defteri.md` (kayıt).

## Neden var

Oyunda on kol ailesi var ve birbirlerini çarpıyorlar. Hiçbir insan bunların ortak sonucunu kafadan öngöremez. Bu yüzden her yeni şey dengeye hep aynı yoldan oturtulur:
- Geliştirici **hissi ve rolü** söyler.
- Ölçüm aracı **sayıyı** bulur.
- Karar ortak verilir.
- **Son söz Play testinin.**

"Yeni şey" şunlardan biri demek: yetenek düğümü, karo, rezonans kuralı, Sınama ödülü (bedelli dahil), çiftçi ya da tırpan, tarla olayı.

## Kim ne yapar

| Adım | Kim | Çıktı |
|---|---|---|
| 1. Ekleme kartı | Geliştirici | 6–9 satırlık form |
| 2. Geri yazma | Claude | "Şunu anladım" paragrafı. **Onay gelmeden koda geçilmez** |
| 3. Yerleştirme | Claude | Veri ve kod, deneme profilinde |
| 4. Ölçüm | Kırılma Ölçer | Önce / sonra karşılaştırması ve alarm tablosu |
| 5. Karar | Birlikte | Geçti / uyarı / kaldı ve tek satırlık öneri |
| 6. Play testi | Geliştirici | His, okunurluk, anlaşılırlık |
| 7. Defter | Claude | `Docs/Denge-Defteri.md` satırı |

---

## 1. Ekleme kartı

Serbest metin yerine bu form doldurulur. Bilinmeyen satır "bilmiyorum" diye bırakılabilir; boş bırakılan yeri Claude soru olarak geri sorar.

```
Ad:
Ne yapar (tek cümle, oyuncunun diliyle):
Hangi aile: ağaç / karo / rezonans / Sınama ödülü / çiftçi-tırpan / olay
Ne zaman gelir: erken (R1–10) / orta (R11–25) / geç (R26+)
Rolü: taban güç / kırılma parçası / bedel (bir şey götürür)
Nasıl hissettirmeli (bir cümle):
(İsteğe bağlı) Neyi götürür:
(İsteğe bağlı) Neyle birlikte çalışmalı:
(İsteğe bağlı) Neyi yapmamalı:
```

Örnek:

```
Ad: Kök Ağı
Ne yapar: Yan yana iki rezonanslı saksı birbirinin rezonansını bir basamak yükseltir
Hangi aile: rezonans
Ne zaman gelir: orta
Rolü: kırılma parçası
Nasıl hissettirmeli: iki kümeyi birleştirince "oha" dedirtsin
Neyle birlikte çalışmalı: Enerji yolu, büyük saksılar
Neyi yapmamalı: tarlanın tamamını tek aileyle doldurmayı ödüllendirmesin
```

**Rol ne demek:**
- **Taban güç:** Ortalama oyuncunun (P50) kotada kalmasına yardım eder. Küçük, güvenilir, herkese yarar.
- **Kırılma parçası:** Doğru birleşimle iyi kuranların (P90) oyunu kırmasını sağlar. Tek başına kırmaz; bir başka kova ya da sayı ekseniyle birleşince patlar.
- **Bedel:** Bir şey verirken bir şey götürür (`Docs/Kirilma-Tasarimi.md` 6.2). Zorluk buradan gelir; baskıyı oyuncu kendisi seçer.

## 2. Geri yazma: anlama kontrolü

Claude kodlamadan önce tek paragrafta şunları yazar:
- **Anladığı:** Ne yapıyor, hangi durumda tetikleniyor, ne zaman geliyor.
- **Kovası:** Hangi çarpan kovasına giriyor, yoksa bir kovanın içinde mi toplanıyor.
- **Başlangıç değeri ve gerekçesi:** Faz bütçesinden hesaplanan beklenen katkı (M birimi).
- **Ölçüm planı:** Hangi botlar, kaç run, yaklaşık süre.
- **Açık sorular.**

Geliştirici "evet" demeden hiçbir şey yazılmaz. Yanlış anlama burada, koda ve ölçüme ulaşmadan yakalanır.

## 3. Yerleştirme

- **Deneme profilinde:** Değişiklik güncel profilin (Run50_GecOyunV1) bir kopyasında yapılır. Güncel profil onaydan sonra değişir.
- **Kova kuralı:** En çok 3 görünür çarpan kovası var. Her yeni şey var olan bir kovaya girer. Yeni bir çarpan katmanı ancak açık bir kararla, defterde gerekçesiyle açılır.
- **Faz bütçesi:** Başlangıç değeri, ailenin o fazdaki payını aşmayacak şekilde seçilir (`Docs/Kirilma-Tasarimi.md`, faz bütçesi tablosu).
- **Proje kuralları:**
  - Arayüz parçası editörde görülebilir ve düzenlenebilir olur (AGENTS.md).
  - Her yazı çeviri tablosuna girer.
  - Görsel geri bildirim yalnız hareket ve sestir: kombo, hit-stop, vinyet nabzı ya da tekrarlayan yazı yok.
  - Her görsel değişiklikte sızıntı ve performans kontrolü yapılır.

## 4. Ölçüm

Araç: Kırılma Ölçer (`Tools/Verification/Editor/BalanceRunMeasurement.cs` + `Tools/Balance/KirilmaOlcer/analyze.py`).

- **Önce / sonra:** Aynı tohumlarla iki profil koşulur: güncel profil ve deneme profili. Ayrı bir koda gerek yok; ölçüm seti iki profili yan yana listeler.
- **Standart küçük set:** Karışık nüfus, yani dört yön × 5 tohum = 20 run. Önce + sonra = 40 run, yaklaşık 1 saat.
  - Yeni şey bir yola aitse o yolun botu, rezonansla ilgiliyse "Rezonans arayan" botu eklenir.
- **Ödül ve kart için ek ölçüm:** Alındığı ve alınmadığı run'ların karşılaştırması (teklif kayıtları `_rewards.csv`, `_nodes.csv`).
- **Çıktılar:**
  - M'nin P10 / P50 / P90 farkı;
  - dönem sonu aşımı;
  - kol payı;
  - puan kaynakları;
  - alarm tablosu.
- **Yük kuralı:** Unity düşük öncelikte ve 4 çekirdekte çalışır. Uzun setler önceden duyurulur. Bir R50 run'ı yaklaşık 90 sn sürer (`wallSec`).

## 5. Karar kuralları

Eşikler `Docs/Kirilma-Tasarimi.md`'deki önerilerdir. Bot ölçümleri biriktikçe defterde güncellenir.

| Ölçüt | Hedef |
|---|---|
| Ortalama oyuncu (P50) M, R1–10 | +0,4 … +0,7 |
| P50 M, R11–25 | +0,3 … +0,6 |
| P50 M, R26–40 | 0 … +0,3 |
| P50 M, R41–50 | −0,3 … +0,3 |
| İyi kuranlar (P90) M, R25'ten önce | ≤ +2 (erken kırılma yok) |
| P90 M, R30–R40 | ≥ +3, en az bir tam dönem (kırılma penceresi) |
| Tek kol ailesinin bir fazdaki payı | > %40 uyarı, > %50 baskın |
| Kota tutturma (rezonansı yok sayan bot) | %60–80 |
| Kota tutturma (rezonans arayan bot) | ≥ %95 |

**Sonuçlar:**
- **Geçti:** Bandın içinde. Play testine gider.
- **Uyarı:** Tek bir ölçüt sınırda. Küçük bir ayar önerilir ve yeniden ölçülür.
- **Kaldı:** Ayar sırasına göre bir değişiklik önerilir. Gerekirse ekleme kartı birlikte yeniden konuşulur.

**Ayar sırası (önce en hafifi):**
1. **Değer:** Ör. ×0,8.
2. **Faz kapısı:** Ne zaman gelir; ör. R20'den önce teklif edilmesin.
3. **Teklif sıklığı ya da nadirlik.**
4. **Bedel ekle:** Bir şey götürsün.
5. **Kural değişikliği:** Son çare.

Sevilen bir şey silinmez; ona ulaşmak zorlaştırılır. Slay the Spire 2'nin Mart 2026 yamasına gelen tepki bunun dersi.

## 6. Play testi

Bot sayıları ölçer ama hissi, okunurluğu ve anlaşılırlığı göremez. Her eklemeden sonra Play'de üç soru:
1. Aldığımda fark ettim mi?
2. Neden güçlendiğimi anladım mı?
3. Başka seçenekleri gereksiz hâle getiriyor mu?

Bir "hayır" ya da "evet, gereksiz hâle getiriyor" cevabı, bot geçti dese bile kararı geri açar.

## 7. Defter

Her değişiklik `Docs/Denge-Defteri.md`'ye bir satır olarak yazılır: tarih, ne, rol, ölçüm, sonuç, karar, Play. Amaç, "bu neden böyle olmuştu?" sorusunun her zaman cevabının olması.

## Sabit kurallar

Değişken sayısının kontrolden çıkmaması için bu kurallar geçerli:
1. En çok 3 görünür çarpan kovası var; yeni şey var olan kovaya girer.
2. Hareket statlarına (saldırı aralığı, yarıçap) denge için dokunulmaz.
3. Kalıcı güç küçük kalır: başlangıç seçimleri bedelli yan değişimdir.
4. Kota tek başına büyütülmez. Baskı bedellerden, Sınama kurallarından ve geri alınan seçimsiz güçten gelir.
5. Bedava ek başlangıç saksısı yok. Yayılma, saksı isteyen karo kartlarından doğar.
6. Önce ölç, sonra karar ver. Tahminle sayı değiştirilmez.

## Bugünkü durum (5 Aralık 2026)

- **Kırılma Ölçer v1 hazır ve güncel oyuna uyarlandı:** Bölüm 3.8 ödülleri, Dolunay duraklaması, anten konumu, çiftçi / tırpan kolu ve gezen imleç eklendi. Taban ölçümü koşuyor.
- **Henüz yok:**
  - çift etkileşimi;
  - ±%10 esneklik;
  - teklif istatistiği raporu;
  - botun kartın düşeceği hücreyi seçmesi (karo önizlemesi gelince).
