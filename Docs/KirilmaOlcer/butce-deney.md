# Kırılma Ölçer — deney kolu ↔ taban

Kol: **bütçe gevşek** · kaynak `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaButce.csv` ↔ taban `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaTaban.csv` (sonuç, ağaç) ve `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaErken_buys.csv` (alışveriş). Aynı 4 yön × 10 tohum. Kayıp nedeni kayıp round'undaki satırdan: dönem kotası ve / veya Sınama hedefi < 1×. İlk 1×3: alındığı mağaza (round sonu). Ağaç: R16'ya kadar alınan kademe sayısı ve altın.

| Politika | Tohum | Taban | Kol | İlk 1×3 (taban → kol) | Ağaç kademesi R16 (taban → kol) | Ağaca altın R16 (taban → kol) |
|---|---|---|---|---|---|---|
| Davranış yönü | 100 | kazandı | kazandı | R9 → R9 | 78 → 83 | 2790 → 3450 |
| Davranış yönü | 101 | kazandı | R16 (kota) | R10 → R9 | 59 → 34 | 994 → 403 |
| Davranış yönü | 102 | R13 (kota) | kazandı | yok → R9 | 49 → 61 | 814 → 1328 |
| Davranış yönü | 103 | R16 (kota + Sınama) | R16 (kota + Sınama) | R12 → R8 | 60 → 42 | 1148 → 603 |
| Davranış yönü | 104 | kazandı | kazandı | R14 → R9 | 73 → 79 | 2290 → 2715 |
| Davranış yönü | 105 | kazandı | kazandı | R11 → R10 | 65 → 70 | 1444 → 1900 |
| Davranış yönü | 106 | R13 (kota + Sınama) | R16 (kota + Sınama) | yok → R8 | 35 → 36 | 433 → 433 |
| Davranış yönü | 107 | R13 (kota) | kazandı | yok → R9 | 44 → 76 | 683 → 2580 |
| Davranış yönü | 108 | kazandı | kazandı | R10 → R9 | 66 → 70 | 1465 → 1765 |
| Davranış yönü | 109 | kazandı | kazandı | R9 → R8 | 80 → 61 | 2845 → 1148 |
| Elektrik yolu | 100 | kazandı | R20 (Sınama) | R12 → R8 | 68 → 47 | 1900 → 770 |
| Elektrik yolu | 101 | R16 (kota + Sınama) | R13 (Sınama) | R10 → R9 | 56 → 26 | 973 → 296 |
| Elektrik yolu | 102 | kazandı | kazandı | R12 → R9 | 67 → 65 | 1720 → 1659 |
| Elektrik yolu | 103 | R13 (kota) | R16 (kota + Sınama) | yok → R9 | 44 → 53 | 683 → 912 |
| Elektrik yolu | 104 | kazandı | kazandı | R14 → R9 | 71 → 63 | 2265 → 1573 |
| Elektrik yolu | 105 | R16 (kota + Sınama) | R16 (kota) | R11 → R9 | 59 → 44 | 1188 → 677 |
| Elektrik yolu | 106 | R13 (kota + Sınama) | R16 (kota + Sınama) | yok → R8 | 44 → 38 | 683 → 549 |
| Elektrik yolu | 107 | R16 (kota + Sınama) | R13 (Sınama) | R12 → R9 | 61 → 29 | 1209 → 338 |
| Elektrik yolu | 108 | R16 (kota + Sınama) | R20 (kota) | R9 → R9 | 58 → 46 | 1148 → 720 |
| Elektrik yolu | 109 | R16 (kota + Sınama) | R16 (kota + Sınama) | R15 → R9 | 64 → 55 | 1465 → 953 |
| Hasar-alan | 100 | kazandı | kazandı | R11 → R9 | 73 → 61 | 1960 → 1310 |
| Hasar-alan | 101 | kazandı | R16 (Sınama) | R10 → R9 | 68 → 35 | 1449 → 502 |
| Hasar-alan | 102 | R13 (kota + Sınama) | R23 (Sınama) | R12 → R9 | 40 → 56 | 574 → 1122 |
| Hasar-alan | 103 | R16 (kota + Sınama) | R23 (kota) | R13 → R9 | 58 → 59 | 1227 → 1190 |
| Hasar-alan | 104 | kazandı | kazandı | R9 → R8 | 68 → 62 | 1769 → 1332 |
| Hasar-alan | 105 | R23 (Sınama) | R23 (kota + Sınama) | R12 → R10 | 70 → 58 | 1850 → 1172 |
| Hasar-alan | 106 | kazandı | R20 (kota + Sınama) | R11 → R8 | 72 → 50 | 1890 → 842 |
| Hasar-alan | 107 | R20 (Sınama) | R20 (kota + Sınama) | R11 → R8 | 69 → 43 | 1470 → 660 |
| Hasar-alan | 108 | kazandı | kazandı | R12 → R10 | 81 → 72 | 3000 → 2115 |
| Hasar-alan | 109 | kazandı | R20 (kota + Sınama) | R10 → R8 | 74 → 35 | 2010 → 462 |
| Patlama yolu | 100 | kazandı | kazandı | R12 → R12 | 77 → 77 | 2845 → 2790 |
| Patlama yolu | 101 | R16 (kota + Sınama) | R16 (kota) | yok → R9 | 54 → 34 | 1032 → 483 |
| Patlama yolu | 102 | kazandı | kazandı | R9 → R9 | 69 → 70 | 2159 → 2220 |
| Patlama yolu | 103 | R13 (kota + Sınama) | R16 (kota + Sınama) | R12 → R9 | 39 → 30 | 563 → 373 |
| Patlama yolu | 104 | kazandı | kazandı | R12 → R8 | 76 → 62 | 2635 → 1423 |
| Patlama yolu | 105 | kazandı | kazandı | R13 → R9 | 68 → 56 | 2020 → 1054 |
| Patlama yolu | 106 | R13 (kota) | R20 (kota + Sınama) | R11 → R8 | 39 → 47 | 563 → 770 |
| Patlama yolu | 107 | kazandı | kazandı | R11 → R8 | 68 → 64 | 1900 → 1465 |
| Patlama yolu | 108 | R16 (kota + Sınama) | R16 (kota) | yok → R9 | 60 → 42 | 1188 → 646 |
| Patlama yolu | 109 | R13 (kota + Sınama) | R16 (kota) | R10 → R8 | 43 → 39 | 661 → 563 |

## Özet

- **Başarı ölçüsü:** Tabanda R13'te kaybeden 9 run'ın 9 tanesi R13'ü, **3 tanesi R20'yi de** geçti.
- **Eskiden geçenler:** Tabanda R16'yı geçen 22 run'ın 5 tanesi kolda daha erken ya da yeni kaybetti.
- **İlk 1×3:** 7 → 0 run hiç almadı; alan run'larda medyan 2,0 round erken (pozitif = kolda daha erken).
- **Ağaç R16:** kademe medyanı 66 → 56; ağaca altın medyanı 1457 → 1004.
- **Kazanç:** taban 20/40 (R13: 9, R16: 9, R20: 1, R23: 1) → kol 17/40 (R13: 2, R16: 12, R20: 6, R23: 3).

