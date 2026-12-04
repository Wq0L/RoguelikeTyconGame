# Steam görselleri: 3 Aralık 2026 (yeni arka planla)

18 Kasım setinin aynısı, oyunun güncel hâliyle yeniden çekildi: yeni 3D toon gökyüzü, auralar, güncel arayüz. Hepsi yazısız. Arayüzlü iki görüntüde round kartında yalnızca sayı var; "TIME" ve "LV." oyundaki gibi duruyor. Çekim izole kopyada yapıldı.

**Gökyüzü hep başlangıç renginde (camgöbeği + lacivert).** Kullanıcı kararı: güç arttıkça gökyüzünün mercan, gün batımı ve kırmızıya dönmesi oyunda sürpriz kalsın, mağaza sayfası bunu göstermesin.

| # | Dosya | İçerik |
|---|---|---|
| 1 | 01-zincir-yakin-plan | Yakın plan zincir patlama |
| 2 | 02-baslangic-2-saksi | Başlangıç: 2 saksı |
| 3 | 03-orta-oyun-kaynaklar | Orta oyun: sayaçlara uçan altınlar |
| 4 | 04-gec-oyun-zincir | Geç oyun: ~50 saksıda zincir |
| 5 | 05-boss-don-cephesi | Don Cephesi: mavi tipi |
| 6 | 06-boss-sert-kabuk | Sert Kabuk: kum fırtınası |
| 7 | 07-hasat-yakin-plan | Yakın plan hasat |
| 8 | 08-yetenek-agaci | Yetenek ağacı |

## Ekran görüntüleri

- `ekran-goruntuleri/3840x2160/`: 4K (asıl dosyalar).
- `ekran-goruntuleri/1920x1080/`: aynı kareler, Steam'in en küçük boyu.

Steam 1920×1080 ve üstünü kabul ediyor; 4K yüklenebilir.

## Klipler

| Klip | Süre | Açıklamadaki yeri |
|---|---|---|
| klip1-hasat-dongusu | 9 sn | İlk paragraftan sonra (GIF satırının yerine) |
| klip2-zincir-patlama | 4,8 sn | "Küçük bir tarla, büyük zincirleme tepkiler" başlığının altı |
| klip3-don-cephesi | 8 sn | "Eri acıkıyor…" bölümünün sonu (isteğe bağlı) |

Klasörler:
- `klipler/steam-1170/`: **Steam'e yüklenecek MP4** (1170 px, Steam'in önerdiği genişlik).
- `klipler/3840x2160/`: 4K MP4.
- `klipler/1920x1080/`: 1920 MP4.
- `klipler/gif-yuksek-1170/`: yüksek GIF (1170 px, 15 fps; büyük dosyalar).
- `klipler/gif-kucuk-640/`: küçük GIF (640 px, 12 fps; Discord / sosyal medya).

4K GIF yapılmadı: tek bir klip yüzlerce MB olurdu ve hiçbir yer o boyutta GIF kabul etmez. 4K hareketli sürüm MP4 olarak var.

## Ham çekimler

`ham-gorsel*/`, `ham-klip*/`: bütün aday kareler ve 4K ham klipler (`-2` ekli olanlar başlangıç rengiyle son çekim). Seçim bitince silinebilir.

## Yeniden çekmek

`Tools/Verification/Editor/SteamMediaCapture.cs` (yalnızca izole kopyada çalışır):

```powershell
$env:STEAM_SHOTS="s2,e0,s7t,s1,s4,s5,s3,s8t"; $env:STEAM_OUT="<klasör>"
Tools/run-isolated-verification.ps1 -Method SteamMediaCapture.RunBatch -Full -TimeoutSec 5400
```

Klipler: `STEAM_SHOTS="c2x,c1w,c3w"`. Gökyüzü basamağı betikte her çekimin `sky = 0f` alanında (mağaza için hep 0).
