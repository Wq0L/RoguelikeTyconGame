# Bölüm 3.9 · A ↔ B

| Çıktı | Sonuç |
|---|---|
| MechanicsNumericVerification.txt | 209 / 209 satır; farklı 2 (zaman dışı 1), fazladan 0 |
|   | satır 38: A `ok: 1 canlı bitkiye 21 hasar: gerçek can azalması 1, taşan 20` · B `ok: 1 canlı bitkiye 22 hasar: gerçek can azalması 1, taşan 21` |
| MechanicsNumericChecks.txt | birebir aynı (1140 satır, md5 b3df0b0f) |
| MechanicsNumericVerification.hashes.txt | birebir aynı (461 satır, md5 3b8c9021) |
| MechanicsTestLabVerification.txt | 124 / 124 satır; farklı 1 (zaman dışı 0), fazladan 0 |
| MechanicsTestLabVerification.hashes.txt | birebir aynı (461 satır, md5 3b8c9021) |
| RunSimScore.txt | birebir aynı (81 satır, md5 76da0fcf) |
| StartLoadoutVerification.txt | 80 / 80 satır; farklı 1 (zaman dışı 1), fazladan 0 |
|   | satır 62: A `ok: Electric source A and diagonal target B (B HP 98 at R50)` · B `ok: Electric source A and diagonal target B (B HP 157 at R50)` |
| GecOyunV1Verification.txt | 93 / 93 satır; farklı 2 (zaman dışı 2), fazladan 0 |
|   | satır 69: A `ok: Kritik Ark: a direct crit (170) arcs to the nearest OTHER plant the attack did not touch — (4,5) by the fixed scan order — for 30 % of the compute` · B `ok: Kritik Ark: a direct crit (222) arcs to the nearest OTHER plant the attack did not touch — (4,5) by the fixed scan order — for 30 % of the compute` |
|   | satır 78: A `ok: Taşan Hasar: the direct hit (106) on a plant with 30 health leaves 76 real overkill; half (38) moves to the nearest plant (10 health → dies), half` · B `ok: Taşan Hasar: the direct hit (91) on a plant with 30 health leaves 61 real overkill; half (30) moves to the nearest plant (10 health → dies), half ` |
| ModifierAudit.txt | 218 / 218 satır; farklı 4 (zaman dışı 4), fazladan 0 |
|   | satır 1: A `FAIL: 156 ok, 18 fail` · B `FAIL: 155 ok, 19 fail` |
|   | satır 99: A `  FAIL bitki kesince XP 40 → 36 (beklenen 24)` · B `  FAIL bitki kesince XP 30 → 48 (beklenen 24)` |
|   | satır 102: A `  FAIL bitki kesince XP 60 → 28 (beklenen 28)` · B `  FAIL bitki kesince XP 30 → 28 (beklenen 28)` |
|   | satır 105: A `  OK   bitki kesince XP 20 → 32 (beklenen 32)` · B `  FAIL bitki kesince XP 40 → 32 (beklenen 32)` |
| SimpleResonanceVerification.txt | birebir aynı (6 satır, md5 918aed53) |
| BalanceRuns_k39taban.txt | birebir aynı (9 satır, md5 c93980aa) |
| BalanceRuns_k39taban_nodes.csv | birebir aynı (1254 satır, md5 296de3e0) |
| BalanceRuns_k39taban_final.csv | 9 / 9 satır; farklı 8 (zaman dışı 8), fazladan 0 |
|   | satır 2: A `1,Run50_GecOyunV1,Hasar-alan,bahcivan,standart,100,stat A/B,durduruldu,30,191836,90,89,267,267,81,181,5,2,11,2,3,3,5,30,2755,1.8682,0.0008,44000,27028` · B `1,Run50_GecOyunV1,Hasar-alan,bahcivan,standart,100,stat A/B,durduruldu,30,191836,90,89,267,267,81,181,5,2,11,2,3,3,5,30,2755,1.8682,0.0008,44000,27028` |
|   | satır 3: A `2,Run50_GecOyunV1,Hasar-alan,bahcivan,standart,101,stat A/B,durduruldu,30,170860,73,72,216,216,81,135,0,0,6,2,3,3,5,0,2755,2.3333,0,25000,19108,0,0,0,` · B `2,Run50_GecOyunV1,Hasar-alan,bahcivan,standart,101,stat A/B,durduruldu,30,170860,73,72,216,216,81,135,0,0,6,2,3,3,5,0,2755,2.3333,0,25000,19108,0,0,0,` |
|   | satır 4: A `3,Run50_GecOyunV1,Patlama yolu,tuccar,standart,100,stat A/B,durduruldu,30,178015,76,75,225,225,81,144,0,0,8,2,3,3,8,0,1895,1.8,0,28000,10457,0,0,0,15,` · B `3,Run50_GecOyunV1,Patlama yolu,tuccar,standart,100,stat A/B,durduruldu,30,178015,76,75,225,225,81,144,0,0,8,2,3,3,8,0,1895,1.8,0,28000,10457,0,0,0,15,` |
|   | satır 5: A `4,Run50_GecOyunV1,Patlama yolu,tuccar,standart,101,stat A/B,durduruldu,30,100999,78,77,231,231,81,150,0,0,10,2,3,3,7,0,1895,1.8,0,30000,20853,0,0,0,15` · B `4,Run50_GecOyunV1,Patlama yolu,tuccar,standart,101,stat A/B,durduruldu,30,100999,78,77,231,231,81,150,0,0,10,2,3,3,7,0,1895,1.8,0,30000,20853,0,0,0,15` |
|   | satır 6: A `5,Run50_GecOyunV1,Elektrik yolu,secici_yetistirici,dar_kesim,100,stat A/B,durduruldu,30,126857,72,71,213,213,81,132,0,0,10,2,3,3,5,0,1895,1.8,0,24000,` · B `5,Run50_GecOyunV1,Elektrik yolu,secici_yetistirici,dar_kesim,100,stat A/B,durduruldu,30,126857,72,71,213,213,81,132,0,0,10,2,3,3,5,0,1895,1.8,0,24000,` |
|   | satır 7: A `6,Run50_GecOyunV1,Elektrik yolu,secici_yetistirici,dar_kesim,101,stat A/B,durduruldu,30,111670,61,60,180,180,81,99,0,0,10,2,3,5,5,0,1165,1.7333,0,1600` · B `6,Run50_GecOyunV1,Elektrik yolu,secici_yetistirici,dar_kesim,101,stat A/B,durduruldu,30,111670,61,60,180,180,81,99,0,0,10,2,3,5,5,0,1165,1.7333,0,1600` |
| MechanicsNumericExport/ | aynı: 0, farklı: [], yalnız A: ['rapor-20261129-160921'], yalnız B: ['rapor-20261129-162601'] |

## Birikimli run satırları

248 eşleşen satır: 8 özdeş, 240 farklı · yalnız eskide 0 · yalnız yenide 0 · karşılaştırılan sütun 151

Yalnız görsel sayaç (skipExplosionVisual) 0 satırda farklı; oynanış farkı sayılmadı.

Farklı sütunlar: frameMsMax (240), frameMsP95 (225), frameMsAvg (223), botMsAvg (119)

- Davranış yönü · stat A/B · 100 · 1: frameMsAvg 0.353 → 0.357, frameMsP95 0.435 → 0.444, frameMsMax 1.64 → 1.737
- Davranış yönü · stat A/B · 100 · 2: frameMsAvg 0.377 → 0.379, frameMsP95 0.465 → 0.47, frameMsMax 1.137 → 1.22, botMsAvg 0.01 → 0.011
- Davranış yönü · stat A/B · 100 · 3: frameMsAvg 0.395 → 0.385, frameMsP95 0.491 → 0.482, frameMsMax 1.306 → 1.32
- Davranış yönü · stat A/B · 100 · 4: frameMsP95 0.501 → 0.503, frameMsMax 1.486 → 1.549
- Davranış yönü · stat A/B · 100 · 5: frameMsAvg 0.427 → 0.431, frameMsP95 0.532 → 0.539, frameMsMax 1.68 → 1.734
- Davranış yönü · stat A/B · 100 · 6: frameMsAvg 0.427 → 0.429, frameMsP95 0.515 → 0.516, frameMsMax 1.576 → 1.688
- Davranış yönü · stat A/B · 100 · 7: frameMsAvg 0.439 → 0.447, frameMsP95 0.546 → 0.551, frameMsMax 1.399 → 1.491
- Davranış yönü · stat A/B · 100 · 8: frameMsAvg 0.522 → 0.529, frameMsP95 0.648 → 0.67, frameMsMax 1.53 → 1.39
- Davranış yönü · stat A/B · 100 · 9: frameMsAvg 0.453 → 0.451, frameMsP95 0.584 → 0.57, frameMsMax 1.521 → 1.523, botMsAvg 0.015 → 0.014
- Davranış yönü · stat A/B · 100 · 10: frameMsAvg 0.522 → 0.526, frameMsP95 0.69 → 0.698, frameMsMax 1.602 → 1.651, botMsAvg 0.014 → 0.015
- Davranış yönü · stat A/B · 100 · 11: frameMsAvg 0.519 → 0.518, frameMsP95 0.696 → 0.691, frameMsMax 2.018 → 2.199
- Davranış yönü · stat A/B · 100 · 12: frameMsAvg 0.467 → 0.509, frameMsP95 0.616 → 0.688, frameMsMax 1.805 → 2.086, botMsAvg 0.018 → 0.02
- Davranış yönü · stat A/B · 100 · 13: frameMsP95 0.679 → 0.686, frameMsMax 2.061 → 2.328, botMsAvg 0.018 → 0.019
- Davranış yönü · stat A/B · 100 · 14: frameMsAvg 0.572 → 0.577, frameMsP95 0.792 → 0.817, frameMsMax 7.708 → 8.169, botMsAvg 0.025 → 0.026
- Davranış yönü · stat A/B · 100 · 15: frameMsAvg 0.652 → 0.657, frameMsP95 0.924 → 0.926, frameMsMax 3.901 → 4.033, botMsAvg 0.024 → 0.025
- Davranış yönü · stat A/B · 100 · 16: frameMsAvg 0.722 → 0.734, frameMsP95 1.071 → 1.075, frameMsMax 2.617 → 2.853, botMsAvg 0.023 → 0.024
- Davranış yönü · stat A/B · 100 · 17: frameMsAvg 0.725 → 0.709, frameMsP95 1.2 → 1.087, frameMsMax 4.631 → 3.212, botMsAvg 0.028 → 0.026
- Davranış yönü · stat A/B · 100 · 18: frameMsAvg 0.586 → 0.593, frameMsP95 0.796 → 0.798, frameMsMax 2.506 → 2.537
- Davranış yönü · stat A/B · 100 · 19: frameMsAvg 0.604 → 0.611, frameMsP95 0.853 → 0.858, frameMsMax 6.775 → 7.311, botMsAvg 0.028 → 0.029
- Davranış yönü · stat A/B · 100 · 20: frameMsAvg 0.604 → 0.612, frameMsP95 0.813 → 0.83, frameMsMax 2.199 → 2.378, botMsAvg 0.025 → 0.027
- Davranış yönü · stat A/B · 100 · 21: frameMsAvg 0.727 → 0.732, frameMsP95 1.048 → 1.041, frameMsMax 3.283 → 2.968, botMsAvg 0.028 → 0.03
- Davranış yönü · stat A/B · 100 · 22: frameMsAvg 0.703 → 0.71, frameMsP95 0.969 → 0.964, frameMsMax 3.16 → 2.901
- Davranış yönü · stat A/B · 100 · 23: frameMsAvg 0.726 → 0.724, frameMsP95 1.022 → 1.005, frameMsMax 3.525 → 3.431, botMsAvg 0.033 → 0.03
- Davranış yönü · stat A/B · 100 · 24: frameMsAvg 0.968 → 0.964, frameMsP95 1.583 → 1.579, frameMsMax 13.683 → 13.788, botMsAvg 0.038 → 0.035
- Davranış yönü · stat A/B · 100 · 25: frameMsAvg 0.921 → 0.922, frameMsP95 1.559 → 1.538, frameMsMax 5.561 → 5.484, botMsAvg 0.039 → 0.037
- Davranış yönü · stat A/B · 100 · 26: frameMsAvg 0.898 → 0.903, frameMsP95 1.417 → 1.457, frameMsMax 72.295 → 72.602, botMsAvg 0.033 → 0.032
- Davranış yönü · stat A/B · 100 · 27: frameMsAvg 0.907 → 0.909, frameMsP95 1.532 → 1.499, frameMsMax 3.27 → 3.187, botMsAvg 0.039 → 0.036
- Davranış yönü · stat A/B · 100 · 28: frameMsAvg 1.052 → 1.047, frameMsP95 1.738 → 1.731, frameMsMax 3.708 → 4, botMsAvg 0.043 → 0.04
- Davranış yönü · stat A/B · 100 · 29: frameMsAvg 1.029 → 1.033, frameMsP95 1.711 → 1.691, frameMsMax 3.988 → 4.221, botMsAvg 0.042 → 0.041
- Davranış yönü · stat A/B · 100 · 30: frameMsAvg 0.99 → 0.999, frameMsP95 1.682 → 1.701, frameMsMax 4.278 → 4.969, botMsAvg 0.041 → 0.039
- Davranış yönü · stat A/B · 101 · 1: frameMsAvg 0.373 → 0.367, frameMsP95 0.452 → 0.454, frameMsMax 1.472 → 1.541
- Davranış yönü · stat A/B · 101 · 2: frameMsAvg 0.382 → 0.378, frameMsMax 1.855 → 1.679, botMsAvg 0.012 → 0.011
- Davranış yönü · stat A/B · 101 · 3: frameMsAvg 0.393 → 0.382, frameMsMax 1.236 → 1.253
- Davranış yönü · stat A/B · 101 · 4: frameMsAvg 0.395 → 0.391, frameMsP95 0.491 → 0.494, frameMsMax 1.372 → 1.354, botMsAvg 0.012 → 0.011
- Davranış yönü · stat A/B · 101 · 5: frameMsP95 0.519 → 0.521, frameMsMax 2.288 → 2.04, botMsAvg 0.013 → 0.012
- Davranış yönü · stat A/B · 101 · 6: frameMsAvg 0.417 → 0.42, frameMsP95 0.538 → 0.543, frameMsMax 2.278 → 1.952
- Davranış yönü · stat A/B · 101 · 7: frameMsAvg 0.417 → 0.414, frameMsP95 0.541 → 0.54, frameMsMax 1.551 → 1.469, botMsAvg 0.013 → 0.012
- Davranış yönü · stat A/B · 101 · 8: frameMsMax 1.343 → 1.354
- Davranış yönü · stat A/B · 101 · 9: frameMsAvg 0.447 → 0.445, frameMsMax 1.749 → 1.681
- Davranış yönü · stat A/B · 101 · 10: frameMsAvg 0.449 → 0.451, frameMsP95 0.557 → 0.571, frameMsMax 1.524 → 1.424
- … 200 satır daha

## Boss ödülü teklifleri ve seçimleri

72 eşleşen satır: 72 özdeş, 0 farklı · yalnız eskide 0 · yalnız yenide 0 · karşılaştırılan sütun 8
