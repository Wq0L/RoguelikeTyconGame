# Kırılma Ölçer — deney kolu ↔ taban

Kol: **ilk 1x3 -%15** · kaynak `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaFiyat.csv` ↔ taban `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaTaban.csv` (sonuç, ağaç) ve `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaErken_buys.csv` (alışveriş). Aynı 4 yön × 10 tohum. Kayıp nedeni kayıp round'undaki satırdan: dönem kotası ve / veya Sınama hedefi < 1×. İlk 1×3: alındığı mağaza (round sonu). Ağaç: R16'ya kadar alınan kademe sayısı ve altın.

| Politika | Tohum | Taban | Kol | İlk 1×3 (taban → kol) | Ağaç kademesi R16 (taban → kol) | Ağaca altın R16 (taban → kol) |
|---|---|---|---|---|---|---|
| Davranış yönü | 100 | kazandı | kazandı | R9 → R9 | 78 → 78 | 2790 → 2790 |
| Davranış yönü | 101 | kazandı | R16 (kota) | R10 → R10 | 59 → 53 | 994 → 866 |
| Davranış yönü | 102 | R13 (kota) | kazandı | yok → R9 | 49 → 72 | 814 → 2060 |
| Davranış yönü | 103 | R16 (kota + Sınama) | R16 (kota + Sınama) | R12 → R12 | 60 → 62 | 1148 → 1190 |
| Davranış yönü | 104 | kazandı | kazandı | R14 → R9 | 73 → 76 | 2290 → 2440 |
| Davranış yönü | 105 | kazandı | R13 (Sınama) | R11 → R11 | 65 → 40 | 1444 → 563 |
| Davranış yönü | 106 | R13 (kota + Sınama) | R16 (kota + Sınama) | yok → R11 | 35 → 56 | 433 → 934 |
| Davranış yönü | 107 | R13 (kota) | R13 (kota) | yok → yok | 44 → 44 | 683 → 683 |
| Davranış yönü | 108 | kazandı | kazandı | R10 → R10 | 66 → 67 | 1465 → 1615 |
| Davranış yönü | 109 | kazandı | kazandı | R9 → R9 | 80 → 77 | 2845 → 2385 |
| Elektrik yolu | 100 | kazandı | kazandı | R12 → R10 | 68 → 67 | 1900 → 1720 |
| Elektrik yolu | 101 | R16 (kota + Sınama) | R16 (kota + Sınama) | R10 → R10 | 56 → 57 | 973 → 994 |
| Elektrik yolu | 102 | kazandı | kazandı | R12 → R9 | 67 → 68 | 1720 → 1900 |
| Elektrik yolu | 103 | R13 (kota) | R13 (kota + Sınama) | yok → R9 | 44 → 42 | 683 → 646 |
| Elektrik yolu | 104 | kazandı | kazandı | R14 → R14 | 71 → 72 | 2265 → 2265 |
| Elektrik yolu | 105 | R16 (kota + Sınama) | R16 (kota) | R11 → R11 | 59 → 58 | 1188 → 1148 |
| Elektrik yolu | 106 | R13 (kota + Sınama) | kazandı | yok → R9 | 44 → 69 | 683 → 2060 |
| Elektrik yolu | 107 | R16 (kota + Sınama) | kazandı | R12 → R10 | 61 → 63 | 1209 → 1573 |
| Elektrik yolu | 108 | R16 (kota + Sınama) | R16 (kota) | R9 → R9 | 58 → 60 | 1148 → 1188 |
| Elektrik yolu | 109 | R16 (kota + Sınama) | R16 (kota) | R15 → R14 | 64 → 64 | 1465 → 1465 |
| Hasar-alan | 100 | kazandı | kazandı | R11 → R10 | 73 → 69 | 1960 → 1609 |
| Hasar-alan | 101 | kazandı | kazandı | R10 → R9 | 68 → 71 | 1449 → 1830 |
| Hasar-alan | 102 | R13 (kota + Sınama) | R13 (kota + Sınama) | R12 → R12 | 40 → 40 | 574 → 580 |
| Hasar-alan | 103 | R16 (kota + Sınama) | R16 (kota) | R13 → R13 | 58 → 58 | 1227 → 1227 |
| Hasar-alan | 104 | kazandı | kazandı | R9 → R9 | 68 → 69 | 1769 → 1829 |
| Hasar-alan | 105 | R23 (Sınama) | kazandı | R12 → R12 | 70 → 70 | 1850 → 1850 |
| Hasar-alan | 106 | kazandı | kazandı | R11 → R8 | 72 → 73 | 1890 → 1960 |
| Hasar-alan | 107 | R20 (Sınama) | kazandı | R11 → R11 | 69 → 68 | 1470 → 1449 |
| Hasar-alan | 108 | kazandı | kazandı | R12 → R10 | 81 → 79 | 3000 → 2770 |
| Hasar-alan | 109 | kazandı | kazandı | R10 → R9 | 74 → 73 | 2010 → 1960 |
| Patlama yolu | 100 | kazandı | kazandı | R12 → R12 | 77 → 77 | 2845 → 2790 |
| Patlama yolu | 101 | R16 (kota + Sınama) | R16 (kota + Sınama) | yok → yok | 54 → 54 | 1032 → 1032 |
| Patlama yolu | 102 | kazandı | kazandı | R9 → R9 | 69 → 68 | 2159 → 2159 |
| Patlama yolu | 103 | R13 (kota + Sınama) | R13 (kota + Sınama) | R12 → R12 | 39 → 38 | 563 → 549 |
| Patlama yolu | 104 | kazandı | kazandı | R12 → R9 | 76 → 75 | 2635 → 2465 |
| Patlama yolu | 105 | kazandı | kazandı | R13 → R13 | 68 → 68 | 2020 → 2020 |
| Patlama yolu | 106 | R13 (kota) | R13 (kota) | R11 → R11 | 39 → 40 | 563 → 603 |
| Patlama yolu | 107 | kazandı | kazandı | R11 → R11 | 68 → 69 | 1900 → 2159 |
| Patlama yolu | 108 | R16 (kota + Sınama) | R16 (kota + Sınama) | yok → yok | 60 → 60 | 1188 → 1188 |
| Patlama yolu | 109 | R13 (kota + Sınama) | R16 (kota + Sınama) | R10 → R10 | 43 → 64 | 661 → 1465 |

## Özet

- **Başarı ölçüsü:** Tabanda R13'te kaybeden 9 run'ın 4 tanesi R13'ü, **2 tanesi R20'yi de** geçti.
- **Eskiden geçenler:** Tabanda R16'yı geçen 22 run'ın 2 tanesi kolda daha erken ya da yeni kaybetti.
- **İlk 1×3:** 7 → 3 run hiç almadı; alan run'larda medyan 0,0 round erken (pozitif = kolda daha erken).
- **Ağaç:** R12'ye kadar ağaca altın medyanı (bütün run'lar) 610 → 605; R16'ya kadar (iki kolda da R16'yı geçen 20 run) kademe medyanı 70 → 70, altın medyanı 1985 → 1990. (Tablodaki R16 sütunu R16'dan önce kaybeden run'da kayıp round'unda durur; özet bu yüzden kesilmeyen ölçüyü kullanır.)
- **Kazanç:** taban 20/40 (R13: 9, R16: 9, R20: 1, R23: 1) → kol 23/40 (R13: 6, R16: 11).

