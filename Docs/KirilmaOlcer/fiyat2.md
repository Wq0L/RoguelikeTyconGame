# Kırılma Ölçer — deney kolu ↔ taban

Kol: **ilk 1x3 -%15** · kaynak `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaFiyat2.csv` ↔ taban `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaTaban2.csv` (sonuç, ağaç) ve `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaTaban2_buys.csv` (alışveriş). Aynı 4 yön × 10 tohum. Kayıp nedeni kayıp round'undaki satırdan: dönem kotası ve / veya Sınama hedefi < 1×. İlk 1×3: alındığı mağaza (round sonu). Ağaç: R16'ya kadar alınan kademe sayısı ve altın.

| Politika | Tohum | Taban | Kol | İlk 1×3 (taban → kol) | Ağaç kademesi R16 (taban → kol) | Ağaca altın R16 (taban → kol) |
|---|---|---|---|---|---|---|
| Davranış yönü | 110 | kazandı | kazandı | R12 → R9 | 70 → 70 | 1765 → 1900 |
| Davranış yönü | 111 | R13 (kota + Sınama) | R13 (kota + Sınama) | yok → yok | 38 → 38 | 529 → 529 |
| Davranış yönü | 112 | kazandı | kazandı | R13 → R13 | 76 → 78 | 2535 → 2520 |
| Davranış yönü | 113 | kazandı | kazandı | R14 → R14 | 71 → 72 | 2060 → 2220 |
| Davranış yönü | 114 | R16 (kota + Sınama) | R46 (Sınama) | R11 → R11 | 64 → 70 | 1423 → 1900 |
| Davranış yönü | 115 | kazandı | R50 (Sınama) | R14 → R9 | 78 → 74 | 2520 → 2265 |
| Davranış yönü | 116 | kazandı | kazandı | R14 → R10 | 74 → 75 | 2340 → 2340 |
| Davranış yönü | 117 | R16 (kota) | R13 (kota + Sınama) | R11 → R10 | 64 → 40 | 1265 → 628 |
| Davranış yönü | 118 | R16 (kota + Sınama) | kazandı | R11 → R9 | 63 → 68 | 1388 → 1680 |
| Davranış yönü | 119 | kazandı | kazandı | R10 → R9 | 78 → 71 | 2660 → 2159 |
| Elektrik yolu | 110 | kazandı | R26 (Sınama) | R11 → R10 | 70 → 66 | 2060 → 1615 |
| Elektrik yolu | 111 | kazandı | R13 (kota) | R10 → R10 | 71 → 35 | 2220 → 500 |
| Elektrik yolu | 112 | kazandı | kazandı | R10 → R9 | 70 → 74 | 2060 → 2340 |
| Elektrik yolu | 113 | kazandı | kazandı | R10 → R10 | 71 → 75 | 2220 → 2440 |
| Elektrik yolu | 114 | kazandı | kazandı | R11 → R9 | 67 → 63 | 1720 → 1444 |
| Elektrik yolu | 115 | R13 (kota + Sınama) | R13 (kota + Sınama) | yok → yok | 41 → 41 | 628 → 628 |
| Elektrik yolu | 116 | R16 (kota + Sınama) | kazandı | R10 → R10 | 56 → 60 | 973 → 1190 |
| Elektrik yolu | 117 | R13 (kota + Sınama) | R16 (kota + Sınama) | R10 → R10 | 39 → 54 | 563 → 1032 |
| Elektrik yolu | 118 | R16 (kota + Sınama) | R16 (kota + Sınama) | R11 → R11 | 59 → 59 | 1348 → 1348 |
| Elektrik yolu | 119 | kazandı | kazandı | R10 → R8 | 74 → 72 | 2385 → 2265 |
| Hasar-alan | 110 | kazandı | kazandı | R11 → R11 | 65 → 67 | 1529 → 1569 |
| Hasar-alan | 111 | kazandı | kazandı | R12 → R9 | 73 → 75 | 1960 → 2205 |
| Hasar-alan | 112 | kazandı | kazandı | R12 → R9 | 72 → 73 | 2115 → 1960 |
| Hasar-alan | 113 | kazandı | kazandı | R10 → R9 | 76 → 80 | 2604 → 2820 |
| Hasar-alan | 114 | kazandı | kazandı | R11 → R11 | 67 → 68 | 1430 → 1449 |
| Hasar-alan | 115 | kazandı | kazandı | R11 → R11 | 69 → 64 | 1470 → 1509 |
| Hasar-alan | 116 | R26 (kota + Sınama) | R36 (kota + Sınama) | R10 → R10 | 69 → 63 | 1630 → 1349 |
| Hasar-alan | 117 | kazandı | R23 (Sınama) | R12 → R9 | 69 → 73 | 1829 → 1940 |
| Hasar-alan | 118 | kazandı | kazandı | R12 → R12 | 73 → 73 | 1960 → 1960 |
| Hasar-alan | 119 | kazandı | kazandı | R8 → R8 | 84 → 79 | 3385 → 2770 |
| Patlama yolu | 110 | R16 (kota + Sınama) | kazandı | R11 → R9 | 61 → 68 | 1388 → 1999 |
| Patlama yolu | 111 | R13 (kota) | R13 (Sınama) | R10 → R10 | 34 → 38 | 483 → 549 |
| Patlama yolu | 112 | kazandı | kazandı | R12 → R12 | 73 → 76 | 2340 → 2660 |
| Patlama yolu | 113 | kazandı | kazandı | R11 → R11 | 68 → 69 | 1860 → 1900 |
| Patlama yolu | 114 | kazandı | kazandı | R11 → R9 | 69 → 66 | 2020 → 1680 |
| Patlama yolu | 115 | kazandı | R50 (Sınama) | R12 → R12 | 73 → 74 | 2340 → 2385 |
| Patlama yolu | 116 | kazandı | kazandı | R12 → R12 | 75 → 77 | 2635 → 2870 |
| Patlama yolu | 117 | R16 (kota + Sınama) | R13 (kota) | R10 → R10 | 56 → 39 | 1109 → 603 |
| Patlama yolu | 118 | R16 (kota + Sınama) | R16 (kota) | R11 → R11 | 54 → 56 | 934 → 973 |
| Patlama yolu | 119 | kazandı | kazandı | R9 → R9 | 82 → 82 | 3450 → 3450 |

## Özet

- **Başarı ölçüsü:** Tabanda R13'te kaybeden 4 run'ın 1 tanesi R13'ü, **0 tanesi R20'yi de** geçti.
- **Eskiden geçenler:** Tabanda R16'yı geçen 28 run'ın 5 tanesi kolda daha erken ya da yeni kaybetti.
- **İlk 1×3:** 2 → 2 run hiç almadı; alan run'larda medyan 0,0 round erken (pozitif = kolda daha erken).
- **Ağaç:** R12'ye kadar ağaca altın medyanı (bütün run'lar) 628 → 592; R16'ya kadar (iki kolda da R16'yı geçen 27 run) kademe medyanı 72 → 73, altın medyanı 2060 → 2205. (Tablodaki R16 sütunu R16'dan önce kaybeden run'da kayıp round'unda durur; özet bu yüzden kesilmeyen ölçüyü kullanır.)
- **Kazanç:** taban 27/40 (R13: 4, R16: 8, R26: 1) → kol 25/40 (R13: 6, R16: 3, R23: 1, R26: 1, R36: 1, R46: 1, R50: 2).

