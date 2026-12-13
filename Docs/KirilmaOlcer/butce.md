# Kırılma Ölçer — bütçe deneyi

Kaynak: `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaButce.csv` ↔ taban `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaTaban.csv` (sonuç) ve `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaErken_buys.csv` (alışveriş). Aynı 4 politika × 10 tohum. Tek fark: sıradaki round R8–R16 iken 1×3 ve 2×2 alımında botun saksı bütçesi aranmaz (kasa yetiyorsa alınır). Fiyat, kaynak, kota ve yer kuralı aynı. İlk büyük saksı: 1×3 ya da 2×2'nin ilk alındığı mağaza (round sonu; saksı bir sonraki round üretir). Büyük saksı puanı: o andan dönemin son round'una kadar 3 ve 4 hücreli saksıların puanı.

## Eskiden R16'ya kadar elenen run'lar (18)

| Politika | Tohum | Taban | Gevşek | İlk büyük saksı (taban → gevşek) | Gevşek alım | Büyük saksı puanı dönem sonuna kadar (taban → gevşek) | Dönem aşımı (taban → gevşek) |
|---|---|---|---|---|---|---|---|
| Davranış yönü | 102 | kaybetti R13 | kazandı | yok → R9 | — | 0 → 11 (R10–R10) | 2,03 → 1,89 |
| Davranış yönü | 103 | kaybetti R16 | kaybetti R16 | R12 → R8 | — | 0 → 112 (R9–R10) | 1,83 → 2,27 |
| Davranış yönü | 106 | kaybetti R13 | kaybetti R16 | yok → R8 | — | 0 → 67 (R9–R10) | 2,04 → 1,95 |
| Davranış yönü | 107 | kaybetti R13 | kazandı | yok → R9 | — | 0 → 32 (R10–R10) | 2,05 → 2,61 |
| Elektrik yolu | 101 | kaybetti R16 | kaybetti R13 | R10 → R9 | — | 0 → 24 (R10–R10) | 2,26 → 2,12 |
| Elektrik yolu | 103 | kaybetti R13 | kaybetti R16 | yok → R9 | — | 0 → 4 (R10–R10) | 1,88 → 1,91 |
| Elektrik yolu | 105 | kaybetti R16 | kaybetti R16 | R11 → R9 | — | 0 → 15 (R10–R10) | 1,95 → 1,82 |
| Elektrik yolu | 106 | kaybetti R13 | kaybetti R16 | yok → R8 | — | 0 → 66 (R9–R10) | 1,86 → 2,22 |
| Elektrik yolu | 107 | kaybetti R16 | kaybetti R13 | R12 → R9 | — | 0 → 3 (R10–R10) | 2,45 → 2,36 |
| Elektrik yolu | 108 | kaybetti R16 | kaybetti R20 | R9 → R9 | — | 53 → 53 (R10–R10) | 2,14 → 2,14 |
| Elektrik yolu | 109 | kaybetti R16 | kaybetti R16 | R12 → R9 | — | 0 → 15 (R10–R10) | 2,43 → 2,42 |
| Hasar-alan | 102 | kaybetti R13 | kaybetti R23 | R12 → R9 | — | 0 → 117 (R10–R10) | 1,58 → 2,16 |
| Hasar-alan | 103 | kaybetti R16 | kaybetti R23 | R13 → R9 | — | 0 → 8 (R10–R10) | 2,62 → 2,56 |
| Patlama yolu | 101 | kaybetti R16 | kaybetti R16 | R12 → R9 | — | 0 → 39 (R10–R10) | 1,52 → 1,71 |
| Patlama yolu | 103 | kaybetti R13 | kaybetti R16 | R12 → R9 | — | 0 → 11 (R10–R10) | 2,62 → 2,29 |
| Patlama yolu | 106 | kaybetti R13 | kaybetti R20 | R11 → R8 | — | 0 → 159 (R9–R10) | 1,56 → 1,91 |
| Patlama yolu | 108 | kaybetti R16 | kaybetti R16 | R14 → R9 | — | 0 → 47 (R10–R10) | 2,75 → 2,77 |
| Patlama yolu | 109 | kaybetti R13 | kaybetti R16 | R10 → R8 | — | 0 → 122 (R9–R10) | 2,19 → 2,46 |

## Eskiden R16'yı geçen run'lar (22)

| Politika | Tohum | Taban | Gevşek | İlk büyük saksı (taban → gevşek) | Gevşek alım | Büyük saksı puanı dönem sonuna kadar (taban → gevşek) | Dönem aşımı (taban → gevşek) |
|---|---|---|---|---|---|---|---|
| Davranış yönü | 100 | kazandı | kazandı | R9 → R9 | — | 20 → 20 (R10–R10) | 2,24 → 2,24 |
| Davranış yönü | 101 | kazandı | kaybetti R16 | R10 → R9 | — | 0 → 6 (R10–R10) | 1,94 → 1,92 |
| Davranış yönü | 104 | kazandı | kazandı | R14 → R9 | — | 0 → 18 (R10–R10) | 1,79 → 1,83 |
| Davranış yönü | 105 | kazandı | kazandı | R11 → R10 | — | 201 → 383 (R11–R13) | 1,54 → 1,53 |
| Davranış yönü | 108 | kazandı | kazandı | R10 → R9 | — | 0 → 12 (R10–R10) | 2,15 → 2,02 |
| Davranış yönü | 109 | kazandı | kazandı | R9 → R8 | — | 120 → 187 (R9–R10) | 2,98 → 3,16 |
| Elektrik yolu | 100 | kazandı | kaybetti R20 | R12 → R8 | — | 0 → 94 (R9–R10) | 2,28 → 2,55 |
| Elektrik yolu | 102 | kazandı | kazandı | R12 → R9 | — | 0 → 39 (R10–R10) | 1,83 → 1,91 |
| Elektrik yolu | 104 | kazandı | kazandı | R12 → R9 | — | 0 → 2 (R10–R10) | 1,86 → 1,76 |
| Hasar-alan | 100 | kazandı | kazandı | R11 → R9 | — | 0 → 20 (R10–R10) | 2,24 → 2,39 |
| Hasar-alan | 101 | kazandı | kaybetti R16 | R10 → R9 | — | 0 → 1 (R10–R10) | 2,00 → 1,92 |
| Hasar-alan | 104 | kazandı | kazandı | R9 → R8 | — | 17 → 281 (R9–R10) | 2,33 → 3,42 |
| Hasar-alan | 105 | kaybetti R23 | kaybetti R23 | R12 → R10 | — | 89 → 163 (R11–R13) | 1,33 → 1,65 |
| Hasar-alan | 106 | kazandı | kaybetti R20 | R11 → R8 | — | 0 → 101 (R9–R10) | 2,02 → 2,49 |
| Hasar-alan | 107 | kaybetti R20 | kaybetti R20 | R11 → R8 | — | 0 → 16 (R9–R10) | 1,96 → 1,65 |
| Hasar-alan | 108 | kazandı | kazandı | R12 → R10 | — | 159 → 130 (R11–R13) | 1,61 → 1,23 |
| Hasar-alan | 109 | kazandı | kaybetti R20 | R10 → R8 | — | 0 → 253 (R9–R10) | 2,29 → 3,17 |
| Patlama yolu | 100 | kazandı | kazandı | R12 → R12 | — | 120 → 151 (R13–R13) | 1,49 → 1,43 |
| Patlama yolu | 102 | kazandı | kazandı | R9 → R9 | — | 9 → 9 (R10–R10) | 2,31 → 2,31 |
| Patlama yolu | 104 | kazandı | kazandı | R12 → R8 | — | 0 → 53 (R9–R10) | 2,12 → 2,19 |
| Patlama yolu | 105 | kazandı | kazandı | R12 → R9 | — | 0 → 42 (R10–R10) | 2,08 → 2,22 |
| Patlama yolu | 107 | kazandı | kazandı | R11 → R8 | — | 0 → 139 (R9–R10) | 1,61 → 2,00 |

## Üç soru

1. **Eskiden elenen 18 run'ın 6 tanesi R16'yı geçti.** Bunların 2 tanesi run'ı kazandı.
2. **Eskiden geçen 22 run'ın 2 tanesi bu kez R16'ya kadar elendi**; 3 tanesi R16'yı geçip sonra kaybetti (tabanda kazanıyordu).
3. **Sonucu değişen 8 run:** ilk büyük saksı medyan 2 round erken alındı (2 run tabanda hiç almamıştı); dönem sonuna kadar büyük saksı puanı medyan 0 → 22.

