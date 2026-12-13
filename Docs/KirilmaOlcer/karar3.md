# Karar anı çatalı — üç kol (R10, Elektrik Anteni ↔ Hızlı Bilek)

Kaynak `Docs/KirilmaOlcer/olcum/BalanceRuns_kararCatal.csv` (bilek, anten + şeride öncelik) ve `Docs/KirilmaOlcer/olcum/BalanceRuns_kararSerbest.csv` (anten + normal yerleşim). Aynı 17 karar anı, kolda 5 rastgele akış; akış numaraları üç kolda aynı. Anten iki anten kolunda aynı yere konur (şeritteki saksı boyu toplamı). Bilek kolu sonradan anten almadı: yerleşimi normal.

**Okuma:** Her çift (aynı an, aynı akış) iki kolun da oynadığı son ortak dönemde karşılaştırılır (ikisi de R20'yi bitirdiyse R20; biri R13'te elendiyse R13). Toplam puan = R11'den o dönemin sonuna kadar. Kota ve Sınama o dönemin oranı, akışların medyanı. **Rezonanslı puan** = puan rezonansı olan saksıların puanı (R11 → dönem); **rezonanslı saksı** = dönem sonunda en az bir rezonansı olan saksı. **Antenin şeridi**: R10'da antenin vurduğu üç hücre (saksı boyu ve tile; oyuncunun karar anında gördüğü).

## Ödülü değiştirmek: anten + normal yerleşim (a) ↔ bilek (b)

Oyuncu saksı düzenini değiştirmeden ödülü değiştirince ne kazanıyor?

| # | Yön | Tohum | Antenin şeridi (R10: saksı tile) | Son ortak dönem | Toplam puan log2 (a ÷ b): medyan (+ / −) | Kota (a / b) | Sınama (a / b) | Erken elenen (a / b) | Rezonanslı puan log2 | Rezonanslı saksı (a / b) | Anten puanı (a / b) | Karar |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Davranış yönü | 104 | 1×2 Ve · 1×2 Pa+2 · 1×2 El+3 | R13×1 · R20×4 | -0,13 (1 / 4) | 2,58 / 2,57 | 3,40 / 2,80 | 0 / 0 | — | 5 / 6 | 444 / 0 | a kaybettiriyor |
| 2 | Davranış yönü | 116 | 1×2 Pa+2 · 1×2 En · 1×2 En+1 | R20×5 | -0,20 (2 / 3) | 2,72 / 3,02 | 3,39 / 3,69 | 0 / 0 | -0,07 | 6 / 7 | 686 / 0 | fark yok |
| 3 | Davranış yönü | 117 | 1×2 Ha · 1×2 Su+1 · 1×2 En | R13×1 · R16×4 | -0,01 (2 / 3) | 0,80 / 1,02 | 0,85 / 1,23 | 3 / 1 | — | 3 / 4 | 141 / 0 | a kaybettiriyor |
| 4 | Elektrik yolu | 104 | 1×2 El+3 · 1×2 Ha+1 · 1×2 Ve | R13×4 · R16×1 | -0,16 (1 / 4) | 0,93 / 0,99 | 1,06 / 1,13 | 2 / 0 | — | 2 / 1 | 29 / 0 | a kaybettiriyor |
| 5 | Elektrik yolu | 117 | 1×2 El · 1×2 Ha · 1×2 El+2 | R13×3 · R16×2 | 0,05 (3 / 2) | 1,04 / 0,91 | 0,99 / 1,05 | 1 / 2 | — | 4 / 4 | 125 / 0 | fark yok |
| 6 | Hasar-alan | 101 | 1×2 Su · 1×2 Ha · 1×2 Ve+3 | R20×5 | -0,07 (2 / 3) | 1,83 / 1,84 | 2,82 / 2,26 | 0 / 0 | 0,77 | 8 / 6 | 329 / 0 | fark yok |
| 7 | Hasar-alan | 104 | 1×3 En+2 · 1×3 Ve · 1×3 Pa | R20×5 | 0,01 (3 / 2) | 2,44 / 2,45 | 2,42 / 2,45 | 0 / 0 | — | 7 / 5 | 1452 / 0 | fark yok |
| 8 | Hasar-alan | 118 | 1×2 Ha+2 · 1×2 Ve+1 · 1×2 Su | R16×1 · R20×4 | -0,22 (1 / 4) | 2,17 / 2,84 | 3,29 / 3,43 | 1 / 0 | 0,95 | 6 / 7 | 761 / 0 | a kaybettiriyor |
| 9 | Patlama yolu | 104 | 1×2 Pa+2 · 1×2 Su+2 · 1×2 El+1 | R20×5 | 0,08 (3 / 2) | 2,53 / 2,25 | 2,78 / 3,23 | 0 / 0 | — | 5 / 4 | 479 / 0 | fark yok |
| 10 | Patlama yolu | 116 | 1×2 Pa · 1×2 Pa+1 · 1×2 Ha | R16×1 · R20×4 | 0,09 (3 / 2) | 2,43 / 2,52 | 3,25 / 2,64 | 1 / 0 | — | 7 / 8 | 634 / 0 | fark yok |
| 11 | Patlama yolu | 117 | 1×2 Pa+3 · 1×2 El · 1×2 Ve | R13×3 · R16×2 | -0,17 (2 / 3) | 0,99 / 0,98 | 0,93 / 1,19 | 1 / 1 | — | 0 / 0 | 62 / 0 | fark yok |
| 12 | Rezonans arayan | 101 | 1×2 En · 1×2 En+1 · 1×2 En+1 | R13×1 · R16×2 · R20×2 | -0,44 (1 / 4) | 1,15 / 2,36 | 1,55 / 2,73 | 2 / 1 | -0,20 | 6 / 6 | 179 / 0 | a kaybettiriyor |
| 13 | Rezonans arayan | 104 | 1×2 Su+1 · 1×2 Kr · 1×2 Kr | R20×5 | 0,15 (3 / 2) | 6,11 / 4,99 | 6,41 / 6,19 | 0 / 0 | 0,16 | 7 / 6 | 1161 / 0 | fark yok |
| 14 | Rezonans arayan | 118 | 1×2 En · 1×2 Kr · 1×2 En+3 | R20×5 | -0,21 (1 / 4) | 3,07 / 3,96 | 2,75 / 3,45 | 0 / 0 | -0,53 | 7 / 8 | 433 / 0 | a kaybettiriyor |
| 15 | Rezonansı yok sayan | 101 | 1×2 Ha · 1×2 En · 1×2 El | R13×3 · R16×2 | -0,26 (1 / 4) | 0,87 / 1,14 | 1,02 / 1,65 | 2 / 2 | — | 1 / 1 | 47 / 0 | a kaybettiriyor |
| 16 | Rezonansı yok sayan | 104 | 1×3 Pa · 1×3 Ve · 1×3 En | R20×5 | -0,24 (2 / 3) | 3,34 / 4,17 | 3,00 / 5,11 | 0 / 0 | 0,41 | 6 / 5 | 1202 / 0 | fark yok |
| 17 | Rezonansı yok sayan | 118 | 1×2 Kr+1 · 1×2 En · 1×2 Ve+2 | R20×5 | -0,10 (2 / 3) | 2,29 / 2,41 | 3,66 / 2,76 | 0 / 0 | -1,25 | 5 / 4 | 926 / 0 | fark yok |

- **Akış düzeyinde toplam puan** (son ortak dönem): a önde 33, b önde 52 (işaret testi p = 0,050).
- **Erken elenme:** a daha erken elendi 13, b daha erken elendi 7 (p = 0,263).
- **Karar anı başına:** fark yok 10, a kaybettiriyor 7. Kural (sonuçtan önce yazıldı): erken elenmede b aleyhine fark ≥ 2 ya da 5 akışın ≥ 4'ünde toplam puan a lehine (erken elenme a aleyhine değilken) → "a kazandırıyor"; tersi "a kaybettiriyor"; diğerleri "fark yok".

## Şerit yatırımı: anten + şeride öncelik (a) ↔ anten + normal yerleşim (b)

Oyuncu anten için tarlasını yeniden düzenleyince bu yatırım karşılığını veriyor mu? (Rezonanslı puan ve saksı sütunu: antenin kendi puanı artarken bozulan rezonansın bedeli.)

| # | Yön | Tohum | Antenin şeridi (R10: saksı tile) | Son ortak dönem | Toplam puan log2 (a ÷ b): medyan (+ / −) | Kota (a / b) | Sınama (a / b) | Erken elenen (a / b) | Rezonanslı puan log2 | Rezonanslı saksı (a / b) | Anten puanı (a / b) | Karar |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Davranış yönü | 104 | 1×2 Ve · 1×2 Pa+2 · 1×2 El+3 | R13×1 · R20×4 | -0,03 (1 / 3) | 2,11 / 2,58 | 2,39 / 3,40 | 0 / 0 | — | 6 / 5 | 351 / 444 | fark yok |
| 2 | Davranış yönü | 116 | 1×2 Pa+2 · 1×2 En · 1×2 En+1 | R16×1 · R20×4 | -0,04 (0 / 3) | 2,63 / 2,72 | 3,12 / 3,39 | 1 / 0 | 0,00 | 6 / 6 | 366 / 464 | fark yok |
| 3 | Davranış yönü | 117 | 1×2 Ha · 1×2 Su+1 · 1×2 En | R13×1 · R16×3 · R20×1 | 0,00 (1 / 0) | 0,85 / 0,80 | 0,85 / 0,85 | 0 / 0 | 0,00 | 3 / 3 | 158 / 141 | fark yok |
| 4 | Elektrik yolu | 104 | 1×2 El+3 · 1×2 Ha+1 · 1×2 Ve | R13×4 · R16×1 | 0,00 (2 / 0) | 0,97 / 0,93 | 1,43 / 1,06 | 0 / 1 | — | 2 / 2 | 29 / 29 | fark yok |
| 5 | Elektrik yolu | 117 | 1×2 El · 1×2 Ha · 1×2 El+2 | R13×1 · R16×3 · R20×1 | 0,00 (2 / 2) | 1,04 / 0,91 | 1,13 / 0,99 | 0 / 1 | — | 6 / 6 | 246 / 148 | fark yok |
| 6 | Hasar-alan | 101 | 1×2 Su · 1×2 Ha · 1×2 Ve+3 | R20×5 | -0,11 (2 / 3) | 1,72 / 1,83 | 2,67 / 2,82 | 0 / 0 | -0,75 | 8 / 8 | 476 / 329 | fark yok |
| 7 | Hasar-alan | 104 | 1×3 En+2 · 1×3 Ve · 1×3 Pa | R20×5 | -0,14 (1 / 4) | 2,45 / 2,44 | 2,13 / 2,42 | 0 / 0 | 1,27 | 6 / 7 | 1442 / 1452 | a kaybettiriyor |
| 8 | Hasar-alan | 118 | 1×2 Ha+2 · 1×2 Ve+1 · 1×2 Su | R16×1 · R20×4 | 0,00 (1 / 2) | 2,30 / 2,17 | 3,48 / 3,29 | 0 / 0 | 0,00 | 6 / 6 | 445 / 761 | fark yok |
| 9 | Patlama yolu | 104 | 1×2 Pa+2 · 1×2 Su+2 · 1×2 El+1 | R20×5 | -0,18 (1 / 3) | 2,53 / 2,53 | 2,93 / 2,78 | 0 / 0 | -1,36 | 6 / 5 | 440 / 479 | fark yok |
| 10 | Patlama yolu | 116 | 1×2 Pa · 1×2 Pa+1 · 1×2 Ha | R16×1 · R20×4 | 0,00 (2 / 2) | 2,40 / 2,43 | 3,25 / 3,25 | 0 / 1 | — | 7 / 7 | 528 / 634 | fark yok |
| 11 | Patlama yolu | 117 | 1×2 Pa+3 · 1×2 El · 1×2 Ve | R13×3 · R16×1 · R20×1 | 0,00 (0 / 2) | 0,99 / 0,99 | 0,93 / 0,93 | 0 / 0 | -0,73 | 0 / 0 | 62 / 62 | fark yok |
| 12 | Rezonans arayan | 101 | 1×2 En · 1×2 En+1 · 1×2 En+1 | R13×1 · R16×1 · R20×3 | 0,00 (2 / 1) | 2,23 / 2,23 | 1,73 / 2,68 | 0 / 1 | 0,00 | 6 / 6 | 648 / 1046 | fark yok |
| 13 | Rezonans arayan | 104 | 1×2 Su+1 · 1×2 Kr · 1×2 Kr | R20×5 | 0,00 (1 / 2) | 7,00 / 6,11 | 7,51 / 6,41 | 0 / 0 | 0,00 | 7 / 7 | 5396 / 1161 | fark yok |
| 14 | Rezonans arayan | 118 | 1×2 En · 1×2 Kr · 1×2 En+3 | R20×5 | 0,03 (3 / 0) | 3,53 / 3,07 | 6,32 / 2,75 | 0 / 0 | 0,22 | 7 / 7 | 510 / 433 | fark yok |
| 15 | Rezonansı yok sayan | 101 | 1×2 Ha · 1×2 En · 1×2 El | R13×2 · R16×2 · R20×1 | 0,17 (3 / 2) | 1,09 / 0,87 | 1,39 / 1,02 | 1 / 2 | — | 1 / 1 | 112 / 49 | fark yok |
| 16 | Rezonansı yok sayan | 104 | 1×3 Pa · 1×3 Ve · 1×3 En | R20×5 | -0,02 (2 / 3) | 3,33 / 3,34 | 3,66 / 3,00 | 0 / 0 | -0,68 | 7 / 6 | 1100 / 1202 | fark yok |
| 17 | Rezonansı yok sayan | 118 | 1×2 Kr+1 · 1×2 En · 1×2 Ve+2 | R20×5 | 0,07 (3 / 2) | 2,37 / 2,29 | 2,85 / 3,66 | 0 / 0 | 2,76 | 4 / 5 | 996 / 926 | fark yok |

- **Akış düzeyinde toplam puan** (son ortak dönem): a önde 27, b önde 34 (işaret testi p = 0,443).
- **Erken elenme:** a daha erken elendi 2, b daha erken elendi 6 (p = 0,289).
- **Karar anı başına:** fark yok 16, a kaybettiriyor 1. Kural (sonuçtan önce yazıldı): erken elenmede b aleyhine fark ≥ 2 ya da 5 akışın ≥ 4'ünde toplam puan a lehine (erken elenme a aleyhine değilken) → "a kazandırıyor"; tersi "a kaybettiriyor"; diğerleri "fark yok".

