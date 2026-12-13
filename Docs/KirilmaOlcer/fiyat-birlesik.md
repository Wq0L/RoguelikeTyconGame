# Kırılma Ölçer — deney kolu, tohum grupları birlikte

Her satır aynı politika + tohumun iki kolu (eşleşme). Run'lar tohuma göre belirlenimci; ama kolda küçük bir fark (ör. 10 altın) sonraki alımları ve rastgele sırayı değiştirir, run oradan sonra ayrı bir yol izler. Bu yüzden sonuç sayıları gürültülüdür; asıl ölçü dönem sonu kota ve Sınama oranının eşleşmeli farkıdır (log2: +0,15 ≈ %11 fazla puan). Dönem sonu satırı yalnız iki kolda da o round'a ulaşan run'larda vardır.

Kaynaklar: `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaFiyat.csv` ↔ `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaTaban.csv`; `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaFiyat2.csv` ↔ `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaTaban2.csv`

### Tohum 100–109 (40 eşleşme)

- **Kazanç:** 20 → 23. Daha uzun yaşayan 7, daha kısa 2, aynı 31 (işaret testi p = 0,180).
- **Geçiş:** R13 31 → 34, R16 22 → 23, R20 21 → 23. R20 dönüşü: yeni geçen 4 (sonra kazanan 4), yeni kalan 2 (p = 0,688). R20 sonrası kayıp 1 → 0.
- **R13'te kaybedenler (9):** kolda R13'ü geçen 4, R20'yi geçen 2.
- **İlk 1×3:** hiç almayan 7 → 3; iki kolda da alanlarda daha erken 11, aynı 22, daha geç 0 (ortalama 0,73 round erken).
- **Ağaca altın:** R12'ye kadar (bütün run'lar) medyan 610 → 605; R16'ya kadar (iki kolda da R16'yı geçen 20) 1985 → 1990.

| Dönem sonu | Run | Kota oranı log2(kol ÷ taban): ortalama · medyan | + / − | p | Sınama oranı log2: ortalama | + / − | p |
|---|---|---|---|---|---|---|---|
| R10 | 40 | 0,03 · 0,00 | 9 / 2 | 0,065 | 0,10 | 9 / 2 | 0,065 |
| R13 | 40 | 0,17 · 0,00 | 17 / 10 | 0,248 | 0,20 | 17 / 10 | 0,248 |
| R16 | 30 | 0,04 · 0,13 | 17 / 8 | 0,108 | -0,01 | 15 / 10 | 0,424 |
| R20 | 20 | 0,00 · 0,03 | 11 / 8 | 0,648 | 0,06 | 11 / 8 | 0,648 |
| R23 | 19 | -0,14 · -0,04 | 8 / 11 | 0,648 | -0,03 | 7 / 12 | 0,359 |
| R26 | 18 | -0,04 · -0,00 | 9 / 9 | 1,000 | -0,04 | 8 / 10 | 0,815 |
| R30 | 18 | -0,04 · -0,05 | 8 / 10 | 0,815 | -0,04 | 9 / 9 | 1,000 |

### Tohum 110–119 (40 eşleşme)

- **Kazanç:** 27 → 25. Daha uzun yaşayan 6, daha kısa 7, aynı 27 (işaret testi p = 1,000).
- **Geçiş:** R13 36 → 34, R16 28 → 31, R20 28 → 31. R20 dönüşü: yeni geçen 4 (sonra kazanan 3), yeni kalan 1 (p = 0,375). R20 sonrası kayıp 1 → 6.
- **R13'te kaybedenler (4):** kolda R13'ü geçen 1, R20'yi geçen 0.
- **İlk 1×3:** hiç almayan 2 → 2; iki kolda da alanlarda daha erken 16, aynı 22, daha geç 0 (ortalama 0,95 round erken).
- **Ağaca altın:** R12'ye kadar (bütün run'lar) medyan 628 → 592; R16'ya kadar (iki kolda da R16'yı geçen 27) 2060 → 2205.

| Dönem sonu | Run | Kota oranı log2(kol ÷ taban): ortalama · medyan | + / − | p | Sınama oranı log2: ortalama | + / − | p |
|---|---|---|---|---|---|---|---|
| R10 | 40 | 0,04 · 0,00 | 11 / 2 | 0,022 | 0,12 | 11 / 2 | 0,022 |
| R13 | 40 | 0,14 · 0,08 | 22 / 9 | 0,029 | 0,09 | 18 / 13 | 0,473 |
| R16 | 33 | 0,27 · 0,13 | 22 / 10 | 0,050 | 0,28 | 18 / 14 | 0,597 |
| R20 | 27 | -0,09 · 0,00 | 13 / 13 | 1,000 | -0,17 | 11 / 15 | 0,557 |
| R23 | 27 | -0,01 · 0,16 | 15 / 11 | 0,557 | -0,01 | 17 / 9 | 0,169 |
| R26 | 26 | 0,01 · 0,09 | 13 / 12 | 1,000 | 0,02 | 14 / 11 | 0,690 |
| R30 | 24 | 0,04 · 0,11 | 13 / 10 | 0,678 | 0,04 | 12 / 11 | 1,000 |

### Bütün gruplar birlikte (80 eşleşme)

- **Kazanç:** 47 → 48. Daha uzun yaşayan 13, daha kısa 9, aynı 58 (işaret testi p = 0,523).
- **Geçiş:** R13 67 → 68, R16 50 → 54, R20 49 → 54. R20 dönüşü: yeni geçen 8 (sonra kazanan 7), yeni kalan 3 (p = 0,227). R20 sonrası kayıp 2 → 6.
- **R13'te kaybedenler (13):** kolda R13'ü geçen 5, R20'yi geçen 2.
- **İlk 1×3:** hiç almayan 9 → 5; iki kolda da alanlarda daha erken 27, aynı 44, daha geç 0 (ortalama 0,85 round erken).
- **Ağaca altın:** R12'ye kadar (bütün run'lar) medyan 618 → 603; R16'ya kadar (iki kolda da R16'yı geçen 47) 2060 → 2159.

| Dönem sonu | Run | Kota oranı log2(kol ÷ taban): ortalama · medyan | + / − | p | Sınama oranı log2: ortalama | + / − | p |
|---|---|---|---|---|---|---|---|
| R10 | 80 | 0,04 · 0,00 | 20 / 4 | 0,002 | 0,11 | 20 / 4 | 0,002 |
| R13 | 80 | 0,15 · 0,00 | 39 / 19 | 0,012 | 0,14 | 35 / 23 | 0,148 |
| R16 | 63 | 0,16 · 0,13 | 39 / 18 | 0,008 | 0,14 | 33 / 24 | 0,289 |
| R20 | 47 | -0,05 · 0,01 | 24 / 21 | 0,766 | -0,07 | 22 / 23 | 1,000 |
| R23 | 46 | -0,06 · 0,00 | 23 / 22 | 1,000 | -0,02 | 24 / 21 | 0,766 |
| R26 | 44 | -0,01 · 0,04 | 22 / 21 | 1,000 | -0,01 | 22 / 21 | 1,000 |
| R30 | 42 | 0,00 · 0,05 | 21 / 20 | 1,000 | 0,00 | 21 / 20 | 1,000 |

### Yol gürültüsü

İlk 1×3'ü iki kolda da aynı round'da alıp sonucu yine de değişen 12 run:

| Grup | Politika | Tohum | İlk 1×3 | Yaşam (taban → kol) | R13 kota log2 |
|---|---|---|---|---|---|
| 100–109 | Hasar-alan | 105 | R12 | R23 → kazandı | 0,00 |
| 100–109 | Hasar-alan | 107 | R11 | R20 → kazandı | 0,00 |
| 100–109 | Davranış yönü | 101 | R10 | kazandı → R16 | -0,09 |
| 100–109 | Davranış yönü | 105 | R11 | kazandı → R13 | -0,45 |
| 100–109 | Patlama yolu | 109 | R10 | R13 → R16 | 0,15 |
| 110–119 | Hasar-alan | 116 | R10 | R26 → R36 | 0,11 |
| 110–119 | Davranış yönü | 114 | R11 | R16 → R46 | -0,03 |
| 110–119 | Patlama yolu | 115 | R12 | kazandı → R50 | -0,17 |
| 110–119 | Patlama yolu | 117 | R10 | R16 → R13 | -0,14 |
| 110–119 | Elektrik yolu | 111 | R10 | kazandı → R13 | -0,24 |
| 110–119 | Elektrik yolu | 116 | R10 | R16 → kazandı | 0,13 |
| 110–119 | Elektrik yolu | 117 | R10 | R13 → R16 | 0,48 |
