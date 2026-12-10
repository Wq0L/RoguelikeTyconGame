# Kırılma Ölçer — çatal karşılaştırması

Kaynak: `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaAile.csv` ↔ taban `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaTaban.csv`. Aynı politika ve tohum; iki run ödülün ilk alındığı ana kadar birebir aynı. ΔM = log2(puan/sn: ödülü alan ÷ almayan), aynı round, ikisi de hayattayken. Bot ölçümü.

## aile: anten

Teklif / alınma: elektrik_anteni 18 / 18, iletken_hat 10 / 10, kapali_devre 9 / 9

| Politika | Tohum | İlk alış | Taban | Alan eş | ΔM sonraki 4 round | ΔM R25 | ΔM R40 | ΔM R50 |
|---|---|---|---|---|---|---|---|---|
| Davranış yönü | 100 | R3 | kazandı | kazandı | -0,04 | -1,42 | -0,81 | -0,65 |
| Davranış yönü | 101 | R6 | kazandı | kazandı | -0,12 | -0,33 | -0,75 | -0,79 |
| Davranış yönü | 102 | alınmadı | kaybetti R13 | kaybetti R13 | — | — | — | — |
| Davranış yönü | 103 | R6 | kaybetti R16 | kazandı | 0,35 | — | — | — |
| Davranış yönü | 104 | R10 | kazandı | kaybetti R16 | -0,22 | — | — | — |
| Elektrik yolu | 100 | R3 | kazandı | kazandı | 0,00 | 0,00 | 0,00 | 0,00 |
| Elektrik yolu | 101 | R6 | kaybetti R16 | kazandı | 0,00 | — | — | — |
| Elektrik yolu | 102 | R13 | kazandı | kaybetti R16 | 0,01 | — | — | — |
| Elektrik yolu | 103 | R6 | kaybetti R13 | kaybetti R13 | 0,00 | — | — | — |
| Elektrik yolu | 104 | R10 | kazandı | kazandı | 0,00 | -0,72 | -0,17 | 0,27 |
| Hasar-alan | 100 | R3 | kazandı | kazandı | -0,12 | -0,64 | -0,08 | 0,96 |
| Hasar-alan | 101 | R6 | kazandı | kazandı | 0,13 | 1,00 | -0,39 | -0,64 |
| Hasar-alan | 102 | alınmadı | kaybetti R13 | kaybetti R13 | — | — | — | — |
| Hasar-alan | 103 | R6 | kaybetti R16 | kazandı | -0,02 | — | — | — |
| Hasar-alan | 104 | R10 | kazandı | kaybetti R23 | -0,07 | — | — | — |
| Patlama yolu | 100 | R3 | kazandı | kazandı | -0,25 | -0,42 | -0,81 | -0,53 |
| Patlama yolu | 101 | R6 | kaybetti R16 | kazandı | 0,19 | — | — | — |
| Patlama yolu | 102 | R13 | kazandı | kazandı | -0,78 | -0,29 | -0,22 | -0,13 |
| Patlama yolu | 103 | R6 | kaybetti R13 | kaybetti R13 | -0,31 | — | — | — |
| Patlama yolu | 104 | R10 | kazandı | kazandı | -0,51 | -2,43 | -0,61 | -0,70 |

**Özet:** 20 çift · ödül 18/20 run'da alındı · kaybeden tabandan kazanan eşe 4, kazanan tabandan kaybeden eşe 3 · ΔM medyanı: sonraki 4 round -0,03, R25 -0,42, R40 -0,39, R50 -0,53

## aile: hilal

Teklif / alınma: hilal_darbesi 20 / 20, buyuyen_ay 4 / 4, dolunay 2 / 2

| Politika | Tohum | İlk alış | Taban | Alan eş | ΔM sonraki 4 round | ΔM R25 | ΔM R40 | ΔM R50 |
|---|---|---|---|---|---|---|---|---|
| Davranış yönü | 100 | R3 | kazandı | kazandı | 0,13 | -2,05 | -0,93 | -1,43 |
| Davranış yönü | 101 | R6 | kazandı | kaybetti R13 | -0,07 | — | — | — |
| Davranış yönü | 102 | R3 | kaybetti R13 | kaybetti R50 | -0,02 | — | — | — |
| Davranış yönü | 103 | R10 | kaybetti R16 | kaybetti R16 | 0,07 | — | — | — |
| Davranış yönü | 104 | R6 | kazandı | kaybetti R13 | 0,15 | — | — | — |
| Elektrik yolu | 100 | R3 | kazandı | kaybetti R16 | 0,26 | — | — | — |
| Elektrik yolu | 101 | R6 | kaybetti R16 | kaybetti R13 | -0,37 | — | — | — |
| Elektrik yolu | 102 | R3 | kazandı | kaybetti R13 | -0,06 | — | — | — |
| Elektrik yolu | 103 | R10 | kaybetti R13 | kaybetti R13 | 0,11 | — | — | — |
| Elektrik yolu | 104 | R6 | kazandı | kaybetti R13 | -0,02 | — | — | — |
| Hasar-alan | 100 | R3 | kazandı | kazandı | 0,02 | 0,77 | 0,75 | 0,48 |
| Hasar-alan | 101 | R6 | kazandı | kazandı | 0,00 | 0,00 | 0,00 | 0,00 |
| Hasar-alan | 102 | R3 | kaybetti R13 | kaybetti R13 | 0,00 | — | — | — |
| Hasar-alan | 103 | R10 | kaybetti R16 | kaybetti R16 | 0,00 | — | — | — |
| Hasar-alan | 104 | R6 | kazandı | kazandı | -0,06 | 0,09 | 0,63 | 0,69 |
| Patlama yolu | 100 | R3 | kazandı | kazandı | -0,19 | -0,61 | -0,24 | -1,17 |
| Patlama yolu | 101 | R6 | kaybetti R16 | kaybetti R13 | 0,09 | — | — | — |
| Patlama yolu | 102 | R3 | kazandı | kaybetti R16 | -0,07 | — | — | — |
| Patlama yolu | 103 | R10 | kaybetti R13 | kaybetti R16 | 0,21 | — | — | — |
| Patlama yolu | 104 | R6 | kazandı | kazandı | 0,11 | -1,02 | -0,37 | -0,09 |

**Özet:** 20 çift · ödül 20/20 run'da alındı · kaybeden tabandan kazanan eşe 0, kazanan tabandan kaybeden eşe 6 · ΔM medyanı: sonraki 4 round 0,00, R25 -0,30, R40 -0,12, R50 -0,04

