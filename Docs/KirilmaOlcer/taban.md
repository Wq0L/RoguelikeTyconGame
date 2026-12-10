# Kırılma Ölçer — taban ölçümü

Kaynak: `Docs/KirilmaOlcer/olcum/BalanceRuns_kirilmaTaban.csv` · 80 run · 4352 round satırı. Bot ölçümü; insan oyunu değil. M = log2(puan/sn ÷ kotanın gerektirdiği puan/sn): 0 kotada başa baş, +1 kotanın 2 katı, +3 kotanın 8 katı.

## Run sonuçları

| Kol | Politika | Run | Kazandı | Kayıp round'ları |
|---|---|---|---|---|
| seçim | Davranış yönü | 10 | 6 | R10 kota, R16 kota, R16 Sınama, R16 kota |
| seçim | Hasar-alan | 10 | 6 | R13 kota, R16 kota, R23 kota, R50 Sınama |
| taban | Davranış yönü | 10 | 6 | R13 kota, R13 kota, R13 kota, R16 kota |
| taban | Elektrik yolu | 10 | 3 | R13 kota, R13 kota, R16 kota, R16 kota, R16 kota, R16 kota, R16 kota |
| taban | Hasar-alan | 10 | 6 | R13 kota, R16 kota, R20 Sınama, R23 Sınama |
| taban | Patlama yolu | 10 | 5 | R13 kota, R13 kota, R13 kota, R16 kota, R16 kota |
| taban | Rezonans arayan | 20 | 16 | R13 Sınama, R13 kota, R16 kota, R36 kota |
| taban | Rezonansı yok sayan | 20 | 15 | R13 kota, R13 kota, R16 kota, R16 kota, R16 kota |
| taban · gezen | Davranış yönü | 5 | 1 | R13 kota, R13 kota, R16 kota, R16 kota |
| taban · gezen | Elektrik yolu | 5 | 1 | R13 kota, R16 kota, R16 kota, R16 kota |
| taban · gezen | Hasar-alan | 5 | 2 | R13 kota, R16 kota, R16 Sınama |
| taban · gezen | Patlama yolu | 5 | 1 | R13 kota, R13 Sınama, R13 kota, R13 kota |

## M yüzdelikleri (yalnız o round'a ulaşan run'lar)

### Karışık nüfus (dört yön, ışınlanan nişan: üst sınır)

| Round | n | P10 | P50 | P90 |
|---|---|---|---|---|
| R1 | 40 | 0,24 | 0,51 | 1,02 |
| R3 | 40 | 0,49 | 1,07 | 1,82 |
| R5 | 40 | 0,58 | 1,21 | 1,69 |
| R8 | 40 | 0,43 | 1,02 | 1,41 |
| R10 | 40 | 0,74 | 1,28 | 1,64 |
| R13 | 40 | -0,39 | 0,44 | 1,11 |
| R15 | 31 | -0,60 | 0,41 | 1,58 |
| R18 | 22 | 0,46 | 1,44 | 2,33 |
| R20 | 22 | 0,76 | 1,60 | 2,38 |
| R23 | 21 | 0,26 | 1,39 | 1,90 |
| R25 | 20 | 1,18 | 1,63 | 2,83 |
| R28 | 20 | 1,21 | 1,99 | 2,99 |
| R30 | 20 | 1,38 | 1,87 | 2,73 |
| R33 | 20 | 0,88 | 1,56 | 2,30 |
| R35 | 20 | 0,59 | 1,61 | 2,38 |
| R38 | 20 | 0,63 | 1,40 | 1,99 |
| R40 | 20 | 0,50 | 1,31 | 1,74 |
| R43 | 20 | 0,78 | 1,15 | 1,81 |
| R45 | 20 | 0,69 | 1,21 | 1,73 |
| R48 | 20 | 0,71 | 1,12 | 1,81 |
| R50 | 20 | 0,35 | 0,94 | 1,47 |

### Karışık nüfus, gezen imleç (insana daha yakın)

| Round | n | P10 | P50 | P90 |
|---|---|---|---|---|
| R1 | 20 | 0,07 | 0,51 | 1,07 |
| R3 | 20 | 0,84 | 1,17 | 1,39 |
| R5 | 20 | 0,66 | 1,40 | 1,69 |
| R8 | 20 | 0,15 | 0,73 | 0,96 |
| R10 | 20 | 0,27 | 0,71 | 1,32 |
| R13 | 20 | -0,24 | 0,38 | 0,83 |
| R15 | 12 | -0,85 | -0,07 | 0,49 |
| R18 | 5 | 0,49 | 1,19 | 1,94 |
| R20 | 5 | 1,09 | 1,73 | 1,85 |
| R23 | 5 | 0,32 | 0,78 | 1,45 |
| R25 | 5 | 0,90 | 1,67 | 2,18 |
| R28 | 5 | 0,90 | 1,31 | 2,42 |
| R30 | 5 | 0,87 | 1,42 | 2,76 |
| R33 | 5 | 0,31 | 1,08 | 2,24 |
| R35 | 5 | 0,74 | 1,17 | 2,50 |
| R38 | 5 | 0,55 | 0,80 | 2,18 |
| R40 | 5 | 0,30 | 0,80 | 2,25 |
| R43 | 5 | 0,69 | 1,38 | 1,95 |
| R45 | 5 | 0,43 | 1,24 | 1,61 |
| R48 | 5 | 0,41 | 1,08 | 1,72 |
| R50 | 5 | -0,06 | 0,77 | 1,34 |

### Rezonans arayan

| Round | n | P10 | P50 | P90 |
|---|---|---|---|---|
| R1 | 20 | 0,25 | 0,51 | 1,18 |
| R3 | 20 | 0,43 | 1,15 | 1,82 |
| R5 | 20 | 1,06 | 1,64 | 2,16 |
| R8 | 20 | 0,68 | 1,09 | 1,61 |
| R10 | 20 | 0,71 | 1,52 | 3,62 |
| R13 | 20 | 0,13 | 1,01 | 1,68 |
| R15 | 18 | 0,30 | 1,47 | 2,54 |
| R18 | 17 | 1,22 | 2,40 | 3,10 |
| R20 | 17 | 1,38 | 2,26 | 3,05 |
| R23 | 17 | 1,11 | 1,59 | 2,14 |
| R25 | 17 | 1,00 | 1,74 | 2,83 |
| R28 | 17 | 1,02 | 2,18 | 2,84 |
| R30 | 17 | 0,89 | 1,90 | 2,98 |
| R33 | 17 | 0,76 | 1,96 | 2,67 |
| R35 | 17 | 1,02 | 1,93 | 2,80 |
| R38 | 16 | 0,90 | 2,07 | 2,84 |
| R40 | 16 | 1,05 | 1,98 | 2,65 |
| R43 | 16 | 1,27 | 2,07 | 2,57 |
| R45 | 16 | 1,21 | 2,07 | 2,43 |
| R48 | 16 | 1,39 | 1,98 | 2,54 |
| R50 | 16 | 1,07 | 1,64 | 2,20 |

### Rezonansı yok sayan

| Round | n | P10 | P50 | P90 |
|---|---|---|---|---|
| R1 | 20 | 0,25 | 0,51 | 1,18 |
| R3 | 20 | 0,34 | 1,10 | 1,82 |
| R5 | 20 | 0,77 | 1,19 | 1,90 |
| R8 | 20 | 0,71 | 0,98 | 1,42 |
| R10 | 20 | 0,65 | 1,16 | 1,51 |
| R13 | 20 | 0,23 | 0,72 | 1,38 |
| R15 | 18 | 0,05 | 0,83 | 1,45 |
| R18 | 15 | 0,76 | 1,48 | 2,44 |
| R20 | 15 | 0,76 | 1,31 | 2,57 |
| R23 | 15 | 0,36 | 1,08 | 2,51 |
| R25 | 15 | 0,81 | 1,63 | 2,68 |
| R28 | 15 | 1,27 | 1,50 | 2,92 |
| R30 | 15 | 1,13 | 1,86 | 3,00 |
| R33 | 15 | 0,99 | 1,40 | 2,36 |
| R35 | 15 | 1,01 | 1,59 | 2,32 |
| R38 | 15 | 0,83 | 1,35 | 2,27 |
| R40 | 15 | 0,77 | 1,11 | 2,04 |
| R43 | 15 | 0,76 | 1,24 | 1,81 |
| R45 | 15 | 0,52 | 1,17 | 1,65 |
| R48 | 15 | 0,72 | 1,18 | 1,79 |
| R50 | 15 | 0,21 | 0,95 | 1,28 |

## Dönem sonu aşımı (dönem puanı ÷ kota, dönemin son round'unda)

| Dönem | Son round | Kota | Nüfus P10 | P50 | P90 | Gezen P50 | Arayan P50 | Yok sayan P50 |
|---|---|---|---|---|---|---|---|---|
| P1 | R3 | 40 | 1,62 | 2,15 | 2,45 | 1,95 | 2,12 | 2,04 |
| P2 | R6 | 75 | 1,39 | 2,13 | 2,81 | 2,24 | 2,43 | 2,11 |
| P3 | R10 | 190 | 1,77 | 2,07 | 2,46 | 1,83 | 2,54 | 2,18 |
| P4 | R13 | 500 | 0,91 | 1,16 | 1,90 | 1,11 | 1,45 | 1,36 |
| P5 | R16 | 1200 | 0,72 | 1,53 | 3,34 | 1,03 | 2,66 | 1,87 |
| P6 | R20 | 3900 | 1,46 | 2,69 | 4,60 | 2,80 | 5,03 | 2,81 |
| P7 | R23 | 5200 | 1,60 | 2,42 | 5,06 | 1,81 | 3,51 | 2,44 |
| P8 | R26 | 7100 | 2,22 | 2,99 | 6,88 | 2,26 | 3,38 | 2,98 |
| P9 | R30 | 13000 | 2,57 | 3,97 | 7,56 | 2,52 | 4,51 | 3,04 |
| P10 | R33 | 16000 | 1,88 | 3,23 | 5,69 | 2,05 | 3,58 | 2,81 |
| P11 | R36 | 22000 | 1,69 | 2,89 | 4,73 | 1,91 | 3,51 | 2,99 |
| P12 | R40 | 38000 | 1,58 | 2,64 | 3,71 | 1,77 | 4,11 | 2,50 |
| P13 | R43 | 37000 | 1,79 | 2,42 | 3,80 | 2,64 | 4,28 | 2,71 |
| P14 | R46 | 48000 | 1,45 | 2,18 | 3,08 | 2,12 | 3,76 | 2,25 |
| P15 | R50 | 68000 | 1,55 | 2,09 | 3,08 | 2,06 | 3,52 | 2,28 |

## Kırılmalar (dönem sonu toplam aşımı ≥ 8×; kırılma zamanı = dönemin son round'u)

| Kol | Politika | Tohum | Dönem | Round | Aşım |
|---|---|---|---|---|---|
| taban | Rezonans arayan | 113 | P3 | R10 | 11,04× |
| taban | Rezonans arayan | 119 | P5 | R16 | 9,19× |
| taban | Davranış yönü | 100 | P6 | R20 | 8,86× |
| taban | Rezonans arayan | 119 | P6 | R20 | 8,59× |
| taban | Patlama yolu | 104 | P8 | R26 | 9,16× |
| taban | Rezonans arayan | 119 | P8 | R26 | 11,18× |
| taban | Patlama yolu | 102 | P9 | R30 | 8,27× |
| taban | Patlama yolu | 104 | P9 | R30 | 8,94× |
| taban | Rezonans arayan | 111 | P9 | R30 | 9,69× |
| taban | Rezonans arayan | 119 | P9 | R30 | 14,64× |
| taban | Rezonansı yok sayan | 111 | P9 | R30 | 8,35× |
| taban | Rezonans arayan | 119 | P10 | R33 | 13,82× |
| taban | Rezonans arayan | 119 | P11 | R36 | 11,89× |
| taban | Rezonans arayan | 119 | P12 | R40 | 10,67× |

## Puan kaynakları (faz toplamı)

### Karışık nüfus

| | R1–10 | R11–25 | R26–40 | R41–50 |
|---|---|---|---|---|
| Puan: Common | 33 % | 5 % | 3 % | 3 % |
| Puan: Uncommon | 28 % | 8 % | 7 % | 7 % |
| Puan: Rare | 28 % | 20 % | 20 % | 19 % |
| Puan: Epic | 10 % | 33 % | 34 % | 35 % |
| Puan: Legendary | 0 % | 33 % | 35 % | 36 % |
| Puan: 1 hücreli saksı | 39 % | 3 % | 1 % | 1 % |
| Puan: 2 hücreli saksı | 60 % | 3 % | 1 % | 1 % |
| Puan: 3 hücreli saksı | 1 % | 16 % | 13 % | 11 % |
| Puan: 4 hücreli saksı | 0 % | 9 % | 6 % | 4 % |
| Puan: 6 hücreli saksı | 0 % | 68 % | 79 % | 83 % |
| Puan: doğrudan öldürme | 88 % | 48 % | 35 % | 36 % |
| Puan: davranış öldürmesi | 10 % | 48 % | 61 % | 60 % |
| Puan: Sınama ödülü etkisi | 2 % | 4 % | 3 % | 4 % |
| Puan: rezonanslı hasat | 1 % | 21 % | 19 % | 21 % |
| Ort. saksı kovası (1 + HR + Energy) | 1,06 | 1,45 | 2,16 | 2,41 |
| Ort. puan rezonansı | 1,00 | 1,03 | 1,04 | 1,05 |
| Ort. saksı altı Energy (round sonu) | 0,6 | 3,9 | 7,2 | 8,9 |
| Ort. puan rezonanslı saksı | 0,0 | 0,5 | 1,1 | 1,3 |

### Rezonans arayan

| | R1–10 | R11–25 | R26–40 | R41–50 |
|---|---|---|---|---|
| Puan: Common | 26 % | 3 % | 2 % | 2 % |
| Puan: Uncommon | 23 % | 7 % | 5 % | 5 % |
| Puan: Rare | 26 % | 21 % | 18 % | 19 % |
| Puan: Epic | 16 % | 35 % | 36 % | 37 % |
| Puan: Legendary | 10 % | 35 % | 39 % | 39 % |
| Puan: 1 hücreli saksı | 32 % | 2 % | 1 % | 0 % |
| Puan: 2 hücreli saksı | 48 % | 2 % | 0 % | 0 % |
| Puan: 3 hücreli saksı | 20 % | 10 % | 7 % | 5 % |
| Puan: 4 hücreli saksı | 0 % | 11 % | 3 % | 2 % |
| Puan: 6 hücreli saksı | 0 % | 76 % | 90 % | 93 % |
| Puan: doğrudan öldürme | 85 % | 67 % | 64 % | 67 % |
| Puan: davranış öldürmesi | 14 % | 18 % | 18 % | 18 % |
| Puan: Sınama ödülü etkisi | 1 % | 15 % | 18 % | 16 % |
| Puan: rezonanslı hasat | 22 % | 72 % | 77 % | 75 % |
| Ort. saksı kovası (1 + HR + Energy) | 1,19 | 1,87 | 2,69 | 2,93 |
| Ort. puan rezonansı | 1,03 | 1,32 | 1,47 | 1,47 |
| Ort. saksı altı Energy (round sonu) | 2,2 | 12,5 | 21,6 | 26,7 |
| Ort. puan rezonanslı saksı | 0,2 | 3,1 | 5,9 | 7,6 |

### Rezonansı yok sayan

| | R1–10 | R11–25 | R26–40 | R41–50 |
|---|---|---|---|---|
| Puan: Common | 33 % | 4 % | 3 % | 3 % |
| Puan: Uncommon | 29 % | 8 % | 7 % | 6 % |
| Puan: Rare | 28 % | 21 % | 20 % | 19 % |
| Puan: Epic | 10 % | 33 % | 36 % | 36 % |
| Puan: Legendary | 0 % | 34 % | 35 % | 36 % |
| Puan: 1 hücreli saksı | 40 % | 3 % | 1 % | 1 % |
| Puan: 2 hücreli saksı | 60 % | 3 % | 1 % | 1 % |
| Puan: 3 hücreli saksı | 0 % | 16 % | 12 % | 11 % |
| Puan: 4 hücreli saksı | 0 % | 8 % | 4 % | 2 % |
| Puan: 6 hücreli saksı | 0 % | 71 % | 82 % | 85 % |
| Puan: doğrudan öldürme | 87 % | 54 % | 52 % | 54 % |
| Puan: davranış öldürmesi | 12 % | 34 % | 34 % | 31 % |
| Puan: Sınama ödülü etkisi | 1 % | 12 % | 14 % | 15 % |
| Puan: rezonanslı hasat | 0 % | 31 % | 32 % | 32 % |
| Ort. saksı kovası (1 + HR + Energy) | 1,08 | 1,46 | 2,19 | 2,46 |
| Ort. puan rezonansı | 1,00 | 1,06 | 1,08 | 1,08 |
| Ort. saksı altı Energy (round sonu) | 0,9 | 5,6 | 8,9 | 10,4 |
| Ort. puan rezonanslı saksı | 0,0 | 0,8 | 1,7 | 2,0 |

## Çiftçi ve tırpan (seçim kolu; nüfusa katılmaz, tohum 100)

| Politika | Çiftçi + tırpan | Sonuç | Son round | M R15 | M R25 | M R40 | P9 aşımı |
|---|---|---|---|---|---|---|---|
| Davranış yönü | alim+standart | KOTA | R16 | -0,12 | — | — | — |
| Hasar-alan | alim+standart | KAZANDI | R50 | 0,72 | 1,50 | 1,57 | 3,22 |
| Davranış yönü | bahcivan+dar_kesim | KAZANDI | R50 | 2,92 | 2,25 | 0,87 | 5,36 |
| Hasar-alan | bahcivan+dar_kesim | KAZANDI | R50 | 1,32 | 2,08 | 1,84 | 6,01 |
| Davranış yönü | bahcivan+genis_orak | KAZANDI | R50 | 2,02 | 1,92 | 0,88 | 3,62 |
| Hasar-alan | bahcivan+genis_orak | KAZANDI | R50 | 0,93 | 2,80 | 2,10 | 7,81 |
| Davranış yönü | bahcivan+seri_orak | KAZANDI | R50 | 1,60 | 2,07 | 0,78 | 3,71 |
| Hasar-alan | bahcivan+seri_orak | KAZANDI | R50 | 2,28 | 2,24 | 1,55 | 5,74 |
| Davranış yönü | elektrikci+standart | BOSS | R16 | 0,12 | — | — | — |
| Hasar-alan | elektrikci+standart | KOTA | R16 | -0,38 | — | — | — |
| Davranış yönü | fidelerin_ustasi+standart | KAZANDI | R50 | 1,28 | 1,69 | 0,74 | 3,22 |
| Hasar-alan | fidelerin_ustasi+standart | KOTA | R23 | 0,74 | — | — | — |
| Davranış yönü | gozu_kara+standart | KAZANDI | R50 | 0,29 | 1,21 | 0,91 | 2,94 |
| Hasar-alan | gozu_kara+standart | BOSS | R50 | 1,15 | 1,85 | 0,94 | 3,69 |
| Davranış yönü | kasif+standart | KOTA | R10 | — | — | — | — |
| Hasar-alan | kasif+standart | KOTA | R13 | — | — | — | — |
| Davranış yönü | secici_yetistirici+standart | KOTA | R16 | -0,29 | — | — | — |
| Hasar-alan | secici_yetistirici+standart | KAZANDI | R50 | 0,41 | 1,61 | 1,97 | 4,04 |
| Davranış yönü | tuccar+standart | KAZANDI | R50 | 2,92 | 1,58 | 0,50 | 2,94 |
| Hasar-alan | tuccar+standart | KAZANDI | R50 | 2,72 | 2,87 | 1,35 | 6,72 |

## Alarm tablosu (eşikler öneri; Docs/Kirilma-Tasarimi.md)

| Alarm | Eşik | Sonuç | Ayrıntı |
|---|---|---|---|
| Par kırık | Nüfus P50 M > +1 (R10 sonrası) | AŞILDI | 32 round; ilk: R16 1,11, R18 1,44, R19 1,65, R20 1,60 |
| Erken kırılma | P90 M > +3 (R25 öncesi; nüfus + arayan) | AŞILDI | R18 3,08 |
| Kırılma penceresi (round M) | P90 M ≥ +3, R30–R40 | yok | en yüksek P90 2,83 |
| Erken kırılma (dönem sonu, nüfus) | ≥ 8× bir dönem R25 öncesi | VAR | 1/40 run: Davranış yönü 100 |
| Kırılma penceresi (dönem sonu, nüfus) | ≥ 8× bir dönem R30–R40 (hedef: ~%10) | 2/40 run | Patlama yolu 102, Patlama yolu 104 |
| Erken kırılma (dönem sonu, arayan) | ≥ 8× bir dönem R25 öncesi | VAR | 2/20 run: Rezonans arayan 113, Rezonans arayan 119 |
| Kırılma penceresi (dönem sonu, arayan) | ≥ 8× bir dönem R30–R40 (hedef: ~%10) | 2/20 run | Rezonans arayan 111, Rezonans arayan 119 |
| Geç büyüme | P90 puan/sn büyümesi R35→R50 ≥ talep büyümesi | AŞILDI | güç 0,84 · talep 1,21 ikilenme |
| Arayan − yok sayan (R1–10) | bilgi | 0,17 | arayan P50 1,15 · yok sayan P50 0,98 |
| Arayan − yok sayan (R11–25) | bilgi | 0,59 | arayan P50 1,56 · yok sayan P50 0,96 |
| Arayan − yok sayan (R26–40) | bilgi | 0,40 | arayan P50 1,93 · yok sayan P50 1,54 |
| Arayan − yok sayan (R41–50) | bilgi | 0,72 | arayan P50 1,96 · yok sayan P50 1,23 |

Not: M yalnız o round'a ulaşan run'lardan; kaybeden run'lar sonraki round'larda yok (hayatta kalan yanlılığı).

