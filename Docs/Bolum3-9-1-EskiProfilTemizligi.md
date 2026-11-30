# Bölüm 3.9.1 · Eski run profillerinin temizliği

29 Kasım 2026. Kullanıcının kararı: güncel profil dışındaki run profilleri bitmiş denge denemeleridir, silinir. Bu profillere
bağlı testler ya güncel profile çevrildi ya da silindi. Oyunun kendisi değişmedi; aşağıda ölçüldü.

## Ne kaldı

| Profil | Neden |
|---|---|
| `Run50_GecOyunV1` | Oyunun güncel profili (seçim dosyası bunu gösteriyor). |
| `Run50_AlphaDengeV1` | Demo sahnesi kaynak olarak bunu kullanıyor (`DemoSceneSettings.sourceProfile`). Güncel profilin üretim betiği de bunu temel alıyor. |

Güncel profil eski adları taşıyan birçok veriye hâlâ bağlıdır ve bunlar **silinmedi**:
- `CoreStat_DengeV1`, `SkillTreeSet_DengeV1` ve yetenek düğümleri;
- `Progression_XPV1`;
- DengeV1 / BedelliOdullerV1 / KirilmaErisimiV1 / AlphaDengeV1 boss ödülleri;
- `BossPool_DengeV1` ve `SegmentEvents/DengeV1/*_V1`.

`Tools/Balance` (python üretim betikleri) silinmedi, çünkü hâlâ oyunda olan verilerin kaynağıdır. Örneğin `DengeV1/treelib.py` ve `generation_guard.py` güncel profilin üretiminde kullanılıyor.

## Ne silindi

- **15 profil:**
  - Deney22_20, Prototip10, Prototip10_DebugButce, Uzmanlasma20, UzunRun130;
  - Run50_BedelliOdullerV1, Run50_BossPrototip, Run50_DengeV1, Run50_KirilmaErisimiV1, Run50_KirilmaV1, Run50_OdulAsamalariV1, Run50_Referans, Run50_TakvimV1, Run50_XPV1, Run50_ZincirV1.
- **29 veri dosyası:** yalnız bu profillerin kullandığı veriler; başka hiçbir sahne, prefab ya da asset bunları göstermiyordu (GUID taraması). Kapsam:
  - eski denge setleri, can ve XP tabloları;
  - 7 ödül havuzu ve 11 ödül;
  - eski boss havuzu;
  - V1 öncesi 3 boss olayı;
  - 3 uzmanlaşma.
  - Liste: [Bolum3-9-1/silinen_veri.txt](Bolum3-9-1/silinen_veri.txt).
- **Boşalan 4 klasör.**
- **23 test ve ölçüm dosyası:** yalnız eski bir denemenin verisini ya da artık oyunda olmayan bir özelliği sınıyorlardı. Liste: [Bolum3-9-1/silinen_testler.txt](Bolum3-9-1/silinen_testler.txt).
  - Silmeden önce 14'ü koşuldu; yalnız 3'ü geçiyordu ve bu 3'ü güncel profile çevrildi. Diğer 11'i, 26 Kasım'da yeniden yazılan oyun metinlerini eski hâliyle beklediği için zaten düşüyordu: [Bolum3-9-1/once_eski_profil_testleri.txt](Bolum3-9-1/once_eski_profil_testleri.txt).

## Güncel profile çevrilenler

| Dosya | Değişiklik | Sonuç |
|---|---|---|
| Tools > Run Profili (`RunProfileMenu`) | Yalnız Geç Oyun V1, Alpha Denge V1 (demo) ve "Profil yok" | — |
| `XPV1Verification` | Güncel profille koşar; eski profille karşılaştırma adımları çıktı; kart miktarı ve toplama kuralı profilden (`BasePowerCardRules`) | PASS 34 |
| `StartLoadoutVerification` | Güncel profil; yarıçap beklentisi veriden (taban × tırpan çarpanı); run sonu kontrolü yeni comic kit ekranına göre; uzmanlaşma bellekte | PASS 98 (ilk kez baştan sona) |
| `LocalizationVerification` | "Kullanılmayan dosya" kuralı eski profil örneği yerine genel sınanır | PASS |
| `HarvestBehaviorVerification`, `SimpleResonanceVerification` | Ortak veri profili bellekte (`SharedDataTestProfile`, eski UzunRun130'un alanları) | 114 PASS / eskisiyle aynı yerde düşüyor (simge sırası) |
| `FullGameFixVerification` | Eski kart kuralı bellekteki bir denge setinde | eskisiyle aynı yerde düşüyor (yerleşim) |
| `GecOyunV1Verification` | Profil sayısı 2 | eskisiyle aynı yerde düşüyor (bulgu 3) |
| `TestPlanters` (yeni) | Silinen ölçümdeki saksı yerleştirme yardımcısı buraya taşındı | — |
| `BalanceRunMeasurement` | 31 eski ölçüm seti çıktı; varsayılan profil güncel | — |
| `RunSimulator` | Bölüm 3.2 referans bölümü çıktı | — |
| `ChainDebugMenu`, `SpaceSkyVerification`, `SteamMediaCapture` | Güncel veriye (ZincirHasat_A1, *_V1 boss olayları) | — |

## Kanıt: oyun değişmedi

Silmeden önce ve sonra aynı bot ölçümü (`k39taban`) aynı tohumlarla koşuldu: güncel profil, 4 politika, 3 çiftçi, 2 tırpan, 8 run, R30.

| Ölçüm | Sonuç |
|---|---|
| Round satırları | 248 / 248; 151 oynanış sütunu aynı (yalnız kare süresi farklı) |
| Boss ödülü teklifleri | 72 / 72 aynı |
| Yetenek ağacı alımları | md5 aynı |
| Karo denetimi (40 karo, gerçek saksı altında) | 87 stat satırı aynı |
| Demo testi | 65 PASS, 0 FAIL (demo, Alpha Denge V1 ile çalışıyor) |
| Seçim ekranı / saksı stat testi | 36 / 81 PASS |

Saksı stat testi 84'ten 81'e indi; eksik 3 kontrol, silinen 3 denge setinin "liste boş" kontrolüdür.

## Bulgular (düzeltilmedi, kullanıcı kararı)

1. **Run sonu ekranı kalıcı açılan çiftçi / tırpanı göstermiyor.** Yeni comic kit ekranında "Başlangıç: …" ve "Kalıcı olarak açıldı: …" satırları yok; yalnız eski ekran yolunda kalmışlar. Açılış kaydediliyor ama oyuncu run sonunda bunu görmüyor; görev bildirimi de bulunamadı. Çiftçi / tırpan açma ilerlemesi için önemli.
2. **Dar Kesim — KARAR (29 Kasım): böyle kalsın.** Yarıçap bedeli başta değil, yarıçap bonusları gelince hissedilir. Güncel profilin temel yarıçapı 0,9. Tam dolu 3×3 tarlada Standart (0,9) ile Dar Kesim (0,675) aynı sayıda bitkiye vuruyor: merkez 1, iki hücre arası 2, köşe 4. Eski profilde (yarıçap 1,0) Standart 5 / 6 / 4 vuruyordu. Yani Dar Kesim'in +%40 hasarı bu düzende karşılıksız. Gerçek oyunda nişan ve tarla düzeni farklı olabilir; denge kararı gerekir.
3. **İletken Hat — ÇÖZÜLDÜ (29 Kasım).** Ödül oyunda çalışıyordu.
   - Hata kaydı, testin bilerek yaptığı geçersiz denemeden geliyordu: İletken Hat'a yanlış kenar (batı 4) verilmesi.
   - Oyun bu isteği doğru reddediyordu, ama ret kurulumun içinde kaldığı için "etki kurulamadı" iç hatası olarak kayda düşüyordu. Test hata sayacını sıfırlamadığından bu kayıt sonra "12 etki birlikte" adımını düşürüyordu.
   - Düzeltme (`BossRewardManager.TryApply`): konum istemeyen bir etkiye açıkça konum verilirse o konum kurulumdan önce sınanır ve geçersizse istek sessizce reddedilir, Elektrik Anteni'nde olduğu gibi. Normal oyunda ödül paneli konumsuz çağırdığı için oynanış değişmez.
   - Doğrulama:
     - geç oyun testi ilk kez baştan sona geçti: 99/99;
     - anten görsel testi 52/52, demo 65/65, başlangıç seçimi 98/98;
     - bot ölçümü düzeltmeden öncekiyle birebir aynı: 248 satır, 72 teklif, ağaç alımları.

## Yapılacak (kullanıcı)

- Unity editörünü açınca silinen dosyalar listeden kendiliğinden düşer.
- Commit.
