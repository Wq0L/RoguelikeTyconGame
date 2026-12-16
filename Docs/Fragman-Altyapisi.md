# Fragman altyapısı

10 Aralık 2026. Steam fragmanı, sosyal medya klipleri ve festival videoları için oyunun kendi görüntüsünden, müziğe oturan hızlı kurgu.
İlk ürün: `fragman-v3.mp4` (28 sn, 43 kesme, yalnız müzik).

## Nerede ne var

| Parça | Yer | Repoda mı |
|---|---|---|
| Çekim sahneleri | `Tools/Verification/Editor/SteamTrailerShots.cs` (+ `SteamMediaCapture.cs`) | Evet |
| Kurgu | `Tools/Trailer/kurgu.py` | Evet |
| Kesme listeleri (EDL) | `Tools/Trailer/edl/*.txt` (`v2`, `v3`) | Evet |
| Aksiyon anı analizi | `Tools/Trailer/hareket.py` | Evet |
| Kontrol özeti | `Tools/Trailer/ozet.py` | Evet |
| Ham çekimler ve videolar | `C:\Users\User\Desktop\Games\Erigone-Medya\Fragman-20261210\` | **Hayır** |

Videolar repo dışında durur: GitHub tek dosyada 100 MB sınırı koyuyor ve tek çekim klasörü 2 GB'ı geçiyor (kullanıcı, 10 Aralık:
"GitHub'a push ederken boyut sıkıntısı oluyor"). `.gitignore` da `output/` ve `Docs/` altındaki yeni video, GIF ve zip dosyalarını
dışarıda tutar (oyunun kendi medyası `Assets/` altında etkilenmez; önceden commit'lenmiş dosyalar izlenmeye devam eder).

## Akış

1. **Sahne ekle / değiştir**: `SteamTrailerShots.cs`. Hazır kalıplar:
   - `Burst(id, senaryo, zoom, odak)`: 0,3. saniyede odağa en yakın patlama / elektrik parseline vurur, zincir garantili (2,2 sn).
   - `Dense(ad, seed, boy)`: tarlanın yarısı efsanevi patlama / elektrik; boy 5, 7, 9, 11.
   - `Lively(senaryo, davranış)`: sık vuruş, çabuk hasat, çabuk yeniden büyüme (oyunun ~2,7 sn saldırı aralığı klipte "boş" görünür).
   - Arayüz sahneleri: sahte imleç (`cursor`, `CursorKeyAt`), `Enter` / `Press` / `Release` (oyunun kendi olay yolu: hover büyümesi,
     basış). Örnekler: kart seçimi `t3card`, dükkân `t5shop`, ağaç `t6fast`, harita `t17map`, Sınama ödülü `t18reward`, zafer `t19win`.
   - Tarla büyümesi `t16grow`: `TestField.SetGridSize` → oyunun açılma efekti (GridUnlockFeel), kamera oyunun kendi çerçevesinde.
2. **Çek** (izole kopya, düşük öncelik, 4 çekirdek; ses kapalı):
   ```powershell
   $env:STEAM_SHOTS="t16grow,b12huge"; $env:STEAM_OUT="C:\Users\User\Desktop\Games\Erigone-Medya\Fragman-20261210\ham6"
   Tools/run-isolated-verification.ps1 -Method SteamMediaCapture.RunBatch -Full -TimeoutSec 3600
   ```
   Çıktı `<id>_master.mp4` (2560×1440, 60 kare/sn). Aynı çekim birden çok `ham*` klasöründeyse kurgu en yenisini (en büyük numara) alır.
3. **Aksiyon anlarını bul**: `python -I Tools/Trailer/hareket.py [çekim …]` → her çekimde patlama / ekran değişimi saniyeleri.
4. **Kes**: `Tools/Trailer/edl/<ad>.txt`, satır başına `çekim başlangıç vuruş [hız] [etki …]`. 1 vuruş = 0,414 sn (müzik
   145 BPM); en hızlı kesme yarım vuruş. Başlangıç `0.33@0.15` yazılırsa kaynaktaki 0,33. saniyedeki olay (patlama tepesi, tık)
   kesmenin 0,15. vuruşuna düşer: olay vuruşa kilitlenir. Etkiler: `zoom` (vuruşa darbe, %8 yakından başlar), `flash` (beyazdan
   açılış, düşüş anı), `itme` (sakin sahnede yavaş yakınlaşma). `!nefes` … `!nefes` arası müzik boğuklaşır (Eri anı), bitişte açılır.
   Güncel liste: `edl/v5-45sn.txt` (41 sn, 49 kesme).
5. **Üret**: `python -I Tools/Trailer/kurgu.py <edl> <ad>` → `<klasör>/<ad>.mp4` (1920×1080, 60 kare/sn, −15 LUFS).
   `--efekt` oyunun kısa seslerini ekler (kullanıcı fragmanda istemedi), `--logo=<vuruş>` kapanış süresi, `--klasor=` başka klasör.
6. **Kontrol**: `python -I Tools/Trailer/ozet.py <video>` → her vuruştan bir kare, tek görsel. Videoyu izleyip sesini dinlemek kullanıcıda.

## Kurallar (kullanıcı kararları)

- Tempo: boşluk yok, yarım / tam vuruşluk kesmeler, "pat pat pat"; ekran hep dolu, yakın kadraj.
- Ses: **yalnız müzik** (oyunun kendi parçası RoundMusic, CC0). Oyun efekt sesi yok.
- Tarla boyu çeşitli (3×3 … 11×11); yalnız tarla değil, arayüz de görünsün (kart, dükkân, ağaç, harita, ödül, run sonu).
- Gökyüzü hep başlangıç renginde (`sky = 0`): kırmızı güç gökyüzü oyunda sürpriz kalır (14 Aralık'ta yeniden onaylandı).
- Grid koordinatları (A–K / 1–11, satranç hissi) fragmanda açık (`Shot.coords`); mağaza görsellerinde kapalı.
- Süre ~45 sn. Steam önizlemesi ilk videodan rastgele 1 sn'lik parçalar alır ve sayfa sessiz başlar: görüntü kendini anlatmalı.
- Kart / dükkân / ağaç ekranlarında İngilizce arayüz (yazısız sürümde ipucu sayıları üst üste biniyor).

## Tuzaklar

- Gezegendeki Eri (`GreenhouseMascot`) yalnız pencere odaktayken oynar; batch kipte görünmez → konuşma kutusu kullanılır, kutu için
  `DialogueDirector.Ensure()` + yeni tuvaller kameraya çevrilir.
- Run sonu tablosu oyunun gerçek değerlerini okur; boş çekimde 0 görünür → `t19win` skor ve süreyi yansıtmayla doldurur.
- Dükkânda saksılar ağaçla açılır; önce ağaç düğümleri alınır, yoksa kartlar "kilitli".
- Önizleme ekranında İngilizce arayüzde Türkçe "Güçlendirilmiş Hasat" etiketi var (çeviri eksik; oyunda düzeltilmeli).
- Kameraya çizilen arayüz, dünyadaki sıralı sprite'ların (koordinat plakaları, sıra 10–12) altında kalır; `LiftCanvases` arayüz
  tuvallerini +200 sıraya taşır. Oyunda arayüz overlay olduğu için sorun yalnız çekimde.
- Parselin saksı altına düşmesi (c2res) görünmüyor, parsel saksının altında kalıyor: rezonansı saksı yerleştirmeyle göster (c1place).
