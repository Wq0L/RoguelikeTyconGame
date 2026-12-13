# Karar anı çatalı — Hızlı Bilek ↔ Elektrik Anteni (R10)

Kaynak `Docs/KirilmaOlcer/olcum/BalanceRuns_kararCatal.csv`. Her karar anı için iki kol (aynı R10 durumu), her kolda 5 rastgele akış: seçimden hemen sonra iki kolda aynı numarayla yeniden başlatılır (kol farkı seçimden, şans farkı numaradan gelir). Anten kolunda bot anteni şeritteki saksı boyuna göre yerleştirir ve sonraki saksıları antenin hücrelerine öncelikle koyar. R20'ye kadar.

**Okuma:** "geçen" = 5 akıştan kaçı o round'u geçti. Kota ve Sınama oranı R13'te (dönem puanı ÷ kota; Sınama puanı ÷ hedef), akışların medyanı. **Anten R11–13** = anten kolunda antenin kendi vuruşlarıyla gelen hasat puanı (medyan) ve bunun R13 dönem puanındaki payı. **Fark** = aynı numaralı akışlarda log2(anten ÷ bilek) R13 dönem puanı; + anten lehine.

| # | Yön | Tohum | Geçen R13 (bilek / anten) | R16 | R20 | Kota R13 (b / a) | Sınama R13 (b / a) | Anten R11–13 puan (pay) | Fark R13 log2 (+ / −) | Fark R16 log2 | Karar |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Davranış yönü | 104 | 4 / 4 | 4 / 4 | 4 / 4 | 1,16 / 1,14 | 1,43 / 1,50 | 47 (8 %) | -0,05 (2 / 3) | -0,23 | fark yok |
| 2 | Davranış yönü | 116 | 5 / 5 | 5 / 4 | 5 / 4 | 1,47 / 1,50 | 1,69 / 1,59 | 131 (18 %) | 0,09 (3 / 2) | -0,65 | Bilek |
| 3 | Davranış yönü | 117 | 5 / 4 | 3 / 1 | 3 / 1 | 1,07 / 1,19 | 1,13 / 1,23 | 84 (14 %) | 0,17 (3 / 2) | -0,30 | Bilek |
| 4 | Elektrik yolu | 104 | 2 / 1 | 2 / 1 | 2 / 1 | 0,99 / 0,97 | 1,42 / 1,06 | 29 (6 %) | -0,12 (1 / 4) | 0,24 | Bilek |
| 5 | Elektrik yolu | 117 | 3 / 4 | 1 / 2 | 1 / 2 | 1,06 / 1,11 | 1,08 / 1,60 | 42 (8 %) | 0,12 (3 / 2) | 0,41 | Anten |
| 6 | Hasar-alan | 101 | 5 / 5 | 5 / 5 | 5 / 5 | 1,59 / 1,50 | 2,44 / 2,35 | 40 (5 %) | -0,19 (2 / 3) | -0,34 | fark yok |
| 7 | Hasar-alan | 104 | 5 / 5 | 5 / 5 | 5 / 5 | 2,78 / 3,44 | 4,37 / 4,35 | 531 (30 %) | 0,15 (4 / 1) | -0,04 | Anten (yalnız puan) |
| 8 | Hasar-alan | 118 | 5 / 5 | 5 / 4 | 5 / 4 | 1,14 / 1,26 | 1,62 / 1,93 | 49 (8 %) | 0,17 (4 / 1) | 0,05 | Bilek |
| 9 | Patlama yolu | 104 | 5 / 5 | 5 / 5 | 5 / 5 | 1,41 / 1,26 | 1,87 / 1,37 | 50 (8 %) | -0,18 (1 / 4) | 0,19 | Bilek (yalnız puan) |
| 10 | Patlama yolu | 116 | 5 / 5 | 5 / 5 | 5 / 5 | 1,22 / 1,24 | 1,31 / 1,53 | 39 (6 %) | 0,01 (3 / 2) | -0,48 | fark yok |
| 11 | Patlama yolu | 117 | 3 / 2 | 1 / 1 | 0 / 1 | 1,38 / 1,08 | 1,10 / 1,03 | 44 (9 %) | -0,17 (1 / 4) | 0,28 | Bilek (yalnız puan) |
| 12 | Rezonans arayan | 101 | 5 / 4 | 4 / 4 | 4 / 4 | 1,32 / 1,10 | 1,49 / 1,43 | 66 (11 %) | -0,29 (0 / 5) | -0,20 | Bilek |
| 13 | Rezonans arayan | 104 | 5 / 5 | 5 / 5 | 5 / 5 | 1,52 / 1,64 | 2,65 / 2,23 | 52 (8 %) | 0,14 (4 / 1) | -0,19 | Anten (yalnız puan) |
| 14 | Rezonans arayan | 118 | 5 / 5 | 5 / 5 | 5 / 5 | 1,83 / 1,79 | 2,45 / 2,13 | 58 (7 %) | -0,03 (2 / 3) | -0,79 | fark yok |
| 15 | Rezonansı yok sayan | 101 | 3 / 3 | 2 / 3 | 2 / 3 | 1,17 / 1,03 | 1,71 / 1,39 | 36 (8 %) | -0,22 (0 / 5) | 0,14 | Anten |
| 16 | Rezonansı yok sayan | 104 | 5 / 5 | 5 / 5 | 5 / 5 | 2,36 / 2,48 | 3,53 / 3,27 | 296 (24 %) | 0,09 (3 / 2) | -0,21 | fark yok |
| 17 | Rezonansı yok sayan | 118 | 5 / 5 | 5 / 5 | 5 / 5 | 1,61 / 1,62 | 2,60 / 2,16 | 88 (10 %) | -0,28 (2 / 3) | -0,15 | fark yok |

## R13 açığı ve antenin katkısı

Bilek kolunun R13'te kaybettiği akışlar. **Kota açığı** = kota − dönem puanı (bilek); **Sınama açığı** = hedef − Sınama puanı (bilek). **Anten puanı** = aynı numaralı anten akışında antenin R11–13 hasat puanı (yalnız R13 Sınama round'unda gelen payı ayrıca Sınama'ya sayılır; burada dönem toplamı). **Anten kolu** = aynı akışın sonucu.

| Yön | Tohum | Akış | Kota açığı | Sınama açığı | Anten puanı R11–13 | Anten kolu R13 |
|---|---|---|---|---|---|---|
| Davranış yönü | 104 | 3 | 33 | 8 | 73 | kaybetti |
| Elektrik yolu | 104 | 0 | 15 | yok | 29 | kaybetti |
| Elektrik yolu | 104 | 2 | 7 | 4 | 21 | kaybetti |
| Elektrik yolu | 104 | 3 | 69 | yok | 63 | kaybetti |
| Elektrik yolu | 117 | 0 | 44 | 51 | 327 | geçti |
| Elektrik yolu | 117 | 1 | 36 | yok | 44 | geçti |
| Patlama yolu | 117 | 1 | 9 | yok | 62 | kaybetti |
| Patlama yolu | 117 | 4 | yok | 11 | 43 | kaybetti |
| Rezonansı yok sayan | 101 | 1 | yok | 50 | 35 | geçti |
| Rezonansı yok sayan | 101 | 3 | 15 | yok | 34 | kaybetti |

## Seçim mi, şans mı

- **Seçim çiftleri** (aynı karar anı, aynı rastgele akış numarası, tek fark seçim): anten kolu daha uzun yaşadı 8, bilek kolu 10, aynı 67 (işaret testi p = 0,815). Sonucu farklı çift: 18 / 85.
- **Şans çiftleri** (bilek kolu, aynı seçim, komşu akış numarası k ↔ k+1): sonucu farklı çift 25 / 85.
- **Şans çiftleri** (anten kolu, aynı seçim, komşu akış numarası k ↔ k+1): sonucu farklı çift 24 / 85.
- Okuma: seçim çiftleri aynı akış numarasıyla başladığından ilk round'larda aynı şansı paylaşır; şans çiftleri baştan farklıdır. Seçim çiftlerinin sonucu şans çiftlerinden sık değişmiyorsa seçimin etkisi bu ölçümde şanstan ayrılamıyor demektir.

**Antenin payı** (anten kolu, bütün akışlar toplamı): antenin kendi hasadının round puanındaki payı ve antenin hasat ettiği hücrelerdeki saksı boyu (hücre; anten kolunda yeni saksılar antenin hücrelerine öncelikle konur).

| Round | R11 | R12 | R13 | R14 | R15 | R16 | R17 | R18 | R19 | R20 |
|---|---|---|---|---|---|---|---|---|---|---|
| Antenin puan payı | %16,7 | %14,6 | %12,7 | %10,3 | %10,3 | %6,8 | %8,9 | %8,1 | %6,8 | %4,8 |
| Saksı boyu (ort.) | 2,1 | 2,1 | 2,3 | 2,4 | 2,6 | 3,0 | 3,4 | 3,9 | 4,3 | 4,7 |

## Özet

- **Karar:** fark yok 6, Bilek 5, Anten 2, Anten (yalnız puan) 2, Bilek (yalnız puan) 2 (17 karar anı).
- Karar kuralı (sonuçtan önce yazıldı): R13 + R16 + R20 geçen akış toplamında fark ≥ 2 ya da fark 1 ve 5 akışın ≥ 4'ünde aynı yönde R13 dönem puanı → o kol; sonuç farkı yok ama ≥ 4 akış aynı yönde → "yalnız puan"; diğerleri "fark yok".

