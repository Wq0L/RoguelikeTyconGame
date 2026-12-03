# Bölüm 3.9.3 · Çiftçi ve tırpan etkileri

30 Kasım 2026. Kullanıcı isteği: "Henüz yok" damgası kalksın, yedi seçenek de kilitli gelsin. Her biri kendi göreviyle açılır (Bölüm 3.9.2).

Önce etkilerin kodu yazıldı. Sonra yedi seçenek oynanabilir listeye taşındı. Değerler, kullanıcının kartlarda gördüğü önizleme satırlarından
alındı. **Değerler dengelenmedi.** Bot ölçümü seçim etkilerini kullanmıyor; ayar Play testinden sonra yapılacak.

## Etkiler

| Seçenek | Kazanç | Bedel | Nerede uygulanır |
|---|---|---|---|
| Elektrikçi | Elektrik kartları baştan açık | Başlangıç altını 60 (80 yerine) | `UnlockManager` run başında; ağaçta elektrik düğümü "Başlangıçtan açık" (`SkillTreeManager.HasStartingAccess`). Altın `ResourceManager` |
| Fidelerin Ustası | 1×1 ve 1×2 saksılarda üretim aralığı ×0,80 | 2×3 saksı fiyatı +%50 | Saksı kapsamlı modifier (Bölüm 3.9: `PlanterScope`). Fiyat `RunBalanceSO.PriceOf` |
| Kâşif | 5×5 tarla ile başlar | Bütün saksı fiyatları +%20 | Ağaçta Tarla Genişlemesi I'in 1. kademesi bedelsiz alınmış gelir (`SkillTreeManager.GrantLevel`). Fiyat `PriceOf` |
| Âlim | TP kazancı ×1,30 | Hasat kaynağı ×0,85 | Global modifier (saksı TP'si). Kaynak, Tüccar'la aynı yoldan |
| Gözü Kara | Sınama ödülünde +1 seçenek (3 → 4 kart) | Sınama hasadı hedefi ×1,20 | `BossRewardManager.OfferSlots` (en çok 4). Hedef `RoundManager.BossTargetFor`; kota değişmez |
| Geniş Orak | Vuruş yarıçapı ×1,20 | Doğrudan vuruş hasarı ×0,80 | Oyuncu modifier'ı; doğrudan hasar, Dar Kesim'le aynı yoldan |
| Seri Orak | Saldırı aralığı ×0,80 | Doğrudan vuruş hasarı ×0,80 | Oyuncu modifier'ı; doğrudan hasar aynı yoldan |

**Kurallar:**
- **Fiyat:** Fiyat yukarı yuvarlanır (80 × 1,2 = 96). Dükkân, geri satış ve fiyat yazısı aynı fiyatı okur. Seçim yokken (menü, araçlar, botlar) çarpan 1'dir.
- **Başlangıç altını:** Fark run başında bir kez uygulanır. Elde 20'den az altın varsa yalnız eldeki harcanır. Aynı sahnede yeni run başlarsa önceki fark geri alınır; fark katlanmaz.
- **Sınama ödülü:** Ek seçenek teklif dizisine bir çekiliş ekler. Normal teklifin kartları yine teklifte olur. Ödül paneli 4 kartı ekrana sığdırır: satır gerekirse tuvalin genişliğine göre küçülür. 3 kart eskisi gibi tam boy kalır.

## Kart yazıları

Yazılar asset değerlerinden üretilir, sayılar elle yazılmaz.

- **Yeni anahtarlar:** `ui.start.effect.starting_gold`, `unlock.tilebehavior_electric`, `planter_price_all`, `planter_price`, `scoped`, `trial_choices` (+ `.detail`), `trial_target` (+ `.detail`), `field_size`.
- **Silinen satırlar:** Kullanılmayan 14 önizleme satırı (`data.start.<id>.preview_plus / preview_minus`). Seçenek ileride yeniden "henüz yok" yapılırsa kod o anahtarları yine okur.
- **Önizlemeden farklı yazılanlar:**
  - "1–2 hücreli saksılarda üretim aralığı ×0,80" yerine "Üretim aralığı ×0,80 (1×1, 1×2 saksılarda)". Kapsam veriden yazılır.
  - "Sınama kotaları ×1,20" yerine "Sınama hasadı hedefi ×1,20". Oyunda "Sınama kotası" ayrı bir şey; bu etki yalnız Sınama turunun kendi hasat hedefini değiştirir. Açıklama satırı: "kota aynı kalır".
  - İngilizce: "+1 choice …" yerine "1 extra choice on Trial rewards". Satırın başında zaten yeşil "+" var; çift artı olmasın diye.

## Kurulum

`Tools > Comic UI > Seçim Ekranı: Kur - Güncelle` şunları yapar:
- Yedi seçeneğe etkiyi **yalnız o seçenek hâlâ "henüz yok" iken, bir kez** yazar ve kutuyu kapatır.
- Seçenekleri oynanabilir listeye taşır.
- Görev bağlantıları olduğu gibi kalır.
- İkinci çalıştırma hiçbir şeyi değiştirmez. Inspector'dan değiştirilen değerler ezilmez.

## Bulgular ve kararlar (30 Kasım 2026)

1. **Elektrikçi'nin kazancı şu an boş: SORUN DEĞİL (kullanıcı).** Güncel denge seti (Run50_GecOyunV1) elektrik ve patlama kartlarını
   herkese baştan açıyor. Bu, test için bilerek açık bırakılmış bir deneme; ileride kapatılacak. O zaman Elektrikçi'nin kazancı anlam
   kazanır. Test, Elektrikçi'nin kendi kilidini denge setinin kilidi geçici kapatılarak sınadı.
2. **Kâşif ve son tarla kademesi: ÇÖZÜLDÜ.** Kullanıcı: "Elektrik kartının açık gelmesi gibi; Kâşif seçilirse ağaçta o 5×5 açık olsun,
   bir level satın alınmış gibi."
   - Eski çözüm "+2 tarla" modifier'ıydı. Ağacın "eşitle" düğümlerinin üstüne ekleniyordu: son kademe (11×11, 450 altın) boşa gidiyordu,
     ağaçtaki yazılar bir boy eksik görünüyordu.
   - Şimdi Kâşif'le ağaçta Tarla Genişlemesi I'in 1. kademesi bedelsiz alınmış gelir. Ağaç o seviyede görünür ve komşu düğümler açılır.
     Sonraki kademe (7×7) normal satılır; son kademe de boşa gitmez.
   - Veri: `StartOptionSO.startingNodes`. Kurulum aracı, eski "+2 tarla" değeri tam olarak duruyorsa onu bu kademeye çevirir.
3. **Gözü Kara'nın bedeli: SORUN DEĞİL (kullanıcı), böyle kalır.** Yalnız Sınama hasadı hedefi ×1,2; kota aynı.
   - Neden sorulmuştu? Önizleme satırı "Sınama kotaları ×1,20" diyordu, oyunda ise "Sınama kotası" ayrı bir şey. Uygulama yalnız
     Sınama turunun kendi hasat hedefini büyüttüğü için tasarımı sessizce değiştirmemek adına teyit istendi. Kotanın büyümesi öneri
     değildi.
4. **Run sonu ekranında 2 açılış kartı yeri vardı: ÇÖZÜLDÜ** (Bölüm 3.9.4, `Docs/Bolum3-9-4-AcilisDuyurusu.md`).
   - Oyun içinde Eri her açılışı söylüyor; run sonunda 4 kart yeri var.
   - Run sonu ekranının genel düzeni daha sonra ele alınacak (kullanıcı ertelendi).

## Kurulum aracının yeni temizliği

Silinmiş bir görev asset'i katalogda boş referans bırakıyordu. Kurulum aracı artık bu boşlukları listeden çıkarıyor ve raporda "N boş görev
referansı listeden çıktı" diye yazıyor. Testlerde ortaya çıktı: test görevleri sıfırdan kurarken eski bağlantılar boş kalıyordu.

## Doğrulama (izole kopya)

| Test | Sonuç |
|---|---|
| `StartOptionEffectsVerification` (yeni) | 48 / 48 (Kâşif ağaç kademesine geçtikten sonra) |
| `QuestUnlockVerification` | 24 / 24. Yedi seçeneğin görevleri de sayılıyor. "Henüz yok" kuralı, Elektrikçi geçici işaretlenerek sınandı |
| `StartLoadoutVerification` | 102 / 102. 8 çiftçi + 4 tırpan, yeni yedisi görev bandıyla kilitli ve seçilemiyor. Testin R50 adımı Kâşif'i de açtı (run'da iki açılış) |
| `StartSelectionVerification` | 35 geçti, 0 düştü. "Henüz yok" kartı kalmadığı için o kartın hover kontrolü atlanıyor (eskiden 36) |
| `LocalizationVerification` | 89 / 0 |
| `DemoVerification` | 65 / 0 |
| `GecOyunV1Verification` | 99 / 99 |
| `RewardTextFitVerification` | 23 / 23 |
| `RunEndScreenVerification` | 40 / 40 |
| `PlanterScopeVerification` | 81 |
| `TextFitTourVerification` | 10 / 10 |

**Oynanış A/B** (`BalanceRunMeasurement.RunK39Taban`, 8 bot run R30'a kadar, seçim yok; taban D: İletken Hat düzeltmesinden sonra):
oynanış birebir aynı. 8 run'ın skorları, 248 tur satırındaki 148 oynanış sütunu, ağaç ve ödül seçimleri (bayt bayt) aynı. Farklı çıkan
sütunlar yalnız gerçek zamanlı ölçümler: kare süresi (`frameMs…`, `botMs…`) ve ekranda geçen süre (`clockCards`, `clockPrep`,
`clockRoundChoice`, gerçek saniye). Seçim yokken yeni kancalar hiçbir değeri değiştirmiyor.

Demo raporundaki "editor infrastructure" notu Unity'nin arama dizininden geliyor (`UnityEditor.Search`); önceki koşularda da vardı.

**Etki testinin ölçtükleri.** Her seçenek gerçek run başıyla uygulandı:
- **Elektrikçi:** Altın 80 → 60. Aynı sahnede ikinci run başında fark katlanmıyor. Elde 5 altın varsa 5 harcanıyor, dönüşte 5 geri geliyor. Elektrik kilidi ve ağaçta "Çapraz Elektrik Kartları" baştan açık. Denge setinin kilidi bu testte geçici kapatıldı.
- **Fidelerin Ustası:** Yerleşik 1×1 saksıda üretim aralığı 8 → 6,4 sn; 1×2'de ×0,8; 1×3 / 2×2 / 2×3 değişmiyor. Yalnız 2×3 fiyatı değişiyor: 20 → 30.
- **Kâşif (ağaç kademesi):** Ağaçta Tarla Genişlemesi I 0 → 1. kademe, bedelsiz. Tarla 3×3 → 5×5, "+2" modifier'ı yok. Sonraki kademe bedeli ödenerek alındı → tam 7×7. Bahçıvan'la yeni run'da kademe kalktı. Fiyatlar ×1,2 (20 → 24 … 70 → 84). Fiyat okuması 0 bayt bellek ayırıyor (1.000 okuma). Kurulum aracı eski "+2" verisini çevirdi.
- **Âlim:** TP ×1,3. Gerçek hasatta 9 bitkiden altın 18 → 15.
- **Gözü Kara:** 15 Sınama hedefinin hepsi ×1,2 (10 → 12 … 13.000 → 15.600), kotalar aynı. R3'te gerçek teklif 3 → 4 kart; normal teklifin kartları da içinde. Panel 4 kartı ekrana sığdırıyor (1663 px tuvalde satır ölçeği 0,87).
- **Geniş Orak:** Yarıçap 0,9 → 1,08. Gerçek vuruşta 3×3'te 1 yerine 5 bitki.
- **Seri Orak:** Saldırı aralığı 3 → 2,4 sn. Gerçek vuruşta doğrudan hasar ×0,8. Hasarın ±%15 rastgele sapması aynı tohumla sabitlendi.
- **Dönüş:** Bahçıvan + Standart'a dönünce her şey nötr.

**İlk koşuda bulunan gerçek hata (düzeltildi).** Sınama hedefinde 13.000 × 1,2 = 15.601 çıkıyordu: kayan noktalı 1,2 biraz büyük. Fiyat ve
hedef artık ondalık (decimal) hesaplanıyor.
