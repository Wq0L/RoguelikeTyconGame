# Dış kaynak ve lisans kayıtları

## Unity Localization 1.5.13 (+ Addressables 2.9.1) — yerelleştirme paketi (5 Kasım 2026)

- **Kategori:** paket bağımlılığı. Çalışma zamanı kodu oyunla dağıtılır; eklentilerin bir kısmı yalnız editörde kalır.
- **Kaynak ve kurulum:** Unity Registry'den `com.unity.localization` 1.5.13. Kullanıcı Package Manager'dan kendisi kurdu (5 Kasım).
  - Getirdiği bağımlılıklar: `com.unity.addressables` 2.9.1, `com.unity.scriptablebuildpipeline` 2.6.1, `com.unity.nuget.newtonsoft-json` 3.0.2, `com.unity.profiling.core` 1.0.3.
- **Kontrol edilen belgeler:**
  - paketin `LICENSE.md` ve `Third Party Notices.md` dosyaları (Library/PackageCache);
  - Addressables ve Newtonsoft-json `LICENSE.md` dosyaları;
  - Unity Companion License v1.4 (10.29.2024), https://unity.com/legal/licenses/unity-companion-license.
- **Lisans:** Unity Companion License v1.4 (Localization, Addressables, Unity'nin Newtonsoft paketi).
  - Ücretsiz ve royalty'siz. Unity motoru lisansıyla, uygulama yapmak ve dağıtmak için kullanılabilir.
  - Oyunun kendisi paketin türevi sayılmaz (madde 3.1).
  - Paketin kendi kodu değiştirilirse o türevin hakları Unity'ye geçer. Paket kodu değiştirilmeyecek.
- **İçindeki üçüncü taraf bileşenler:**
  - **SmartFormat:** MIT, © axuno gGmbH, Scott Rippey, Bernhard Millauer ve katkıcılar. Paketin çalışma zamanında (`Runtime/Smart Format`), yani oyunla dağıtılır.
  - **CsvHelper** (Apache 2.0 / MS-PL) ve **Google.Apis.Sheets.v4** (Apache 2.0): yalnız `Editor/Plugins`. Oyunla dağıtılmaz.
- **Yükümlülükler:**
  - Ücret ve royalty yok.
  - Oyunda veya jenerikte görünür kredi zorunlu değil.
  - Dağıtım paketinde lisans / telif metni GEREKLİ:
    - SmartFormat'ın MIT telif ve izin bildirimi;
    - Unity Companion License bildirimi.
    - İkisi oyunla birlikte giden bir üçüncü taraf bildirimleri dosyasında (ör. `ThirdPartyNotices.txt`) bulunmalı.
  - Unity, Addressables ile derlenen içerik için oyuncu derlemesinden önce bir "Addressables build" adımı ister. Bu adım otomatik ayarlanabilir.
- **Durum (5 Kasım):** kullanıcının onayıyla kullanılıyor.
  - `GameText` yazıları Unity Localization'ın "GameText" tablosundan okuyor.
  - Tablo `Assets/Localization/GameText.csv` ana listesinden üretiliyor (`LocalizationSetup`).
  - Addressables oyuncu derlemesiyle kendiliğinden paketleniyor.
  - Paket kodu değiştirilmedi.
  - Yapılacak: oyun dağıtılırken `ThirdPartyNotices.txt`'ye SmartFormat MIT ve Unity Companion License bildirimi eklenecek.

## Kenney "Input Prompts" 1.5A — oyundaki tuş ikonları (4 Kasım 2026)

- Kategori: oyunda dağıtılan içerik (türev). Geliştirme aracı veya paket bağımlılığı eklenmedi.
- Kaynak: https://kenney.nl/assets/input-prompts, Kenney Vleugels. Sitenin kendi indirme bağlantısı kullanıldı. İndirilen dosya `kenney_input-prompts_1.5.zip` (5 070 075 bayt, SHA-256 `ac2fcf599080b0f3ba2d174c9474db6df1a0e96ff0662580e2da79a122ab78a1`). Paketin içindeki `License.txt` sürümü 1.5A, tarihi 11-07-2026.
- Kontrol edilen belgeler: sayfadaki lisans alanı ("Creative Commons CC0"), paketteki `License.txt` ("kişisel, eğitim ve ticari amaçla kullanılabilir"; Kenney'yi anmak isteğe bağlı), https://creativecommons.org/publicdomain/zero/1.0/.
- Lisans: Creative Commons CC0 1.0.
- Yükümlülükler:
  - Ücret ve royalty yok.
  - Oyunda veya jenerikte kredi zorunluluğu yok.
  - Dağıtım paketinde lisans metni zorunluluğu yok. Yine de `License.txt` ve bir teşekkür notu `Assets/StreamingAssets/ThirdParty/KenneyInputPrompts/` altında dağıtıma gider.
- Projeye alınanlar: yalnız kullanılan 14 kalıp ("Keyboard & Mouse/Double": space, enter, r ve harf/ok kalıpları a, b, c, e, g, l, p, s, t, arrow_up, arrow_down) ve özgün `License.txt` → `Tools/Art/KeyPrompts/kenney-input-prompts-1.5a/`. Bunlar oyunla dağıtılmaz.
- Türev: `Tools/Art/KeyPrompts/build_key_prompts.py` beyaz kalıpları oyunun renklerine boyar (krem tuş yüzü, kehribar tuş yanı, mürdüm harf ve kalın mürekkep kontur) ve tek atlasa toplar: `Assets/Resources/UI/KeyPrompts/KeyPromptsAtlas.png` + `KeyPromptsLayout.json`. Kaynağı Kenney'dir; sıfırdan özgün çizim olarak sunulmaz.
  - Space, Esc, Tab, Alt, PgUp ve PgDn tuşları birleştirmedir: Kenney'nin harf ve ok kalıplarındaki şekiller, Space tuşunun ölçüsündeki geniş bir tuş yüzüne tek satır ve kalın yerleştirildi ("SPACE", "ESC", "TAB", "ALT", "PG↑", "PG↓"). Kenney'nin kare ESC, iki satırlı "PAGE UP" ve ince yazılı tuşları oyundaki küçük ipucu boyunda (19 pt) okunmuyordu.
- Kullanım: `KeyPrompts.cs`, TextMeshPro yazılarında tuş adlarının yerine ikon koyar. Yerleri: açılış videosunu geçme ipucu (Space), tur önizlemesi (Tab/Esc), ödül yerleştirme (Esc), açılır pencere kaydırma (PgUp/PgDn), rezonans ayrıntısı (Alt).
- Kullanıcıya kaynak, lisans, ücret, kredi ve dağıtım koşulları kullanımdan önce konuşmada bildirildi.

## Açılış videosu — oyuna giren dosya (4 Kasım 2026)

- Kategori: oyunda dağıtılan içerik. Dosya: `Assets/StreamingAssets/Intro/ErigoneIntro.webm` (1920×1080, 24 fps, 16,25 sn, 14,4 MB).
- Görüntü: kendi Blender render'ımız (`Tools/Art/IntroAnimatic/build_intro_v5.py`, v5.12). İçinde AI ile üretilmiş piksel yok; Higgsfield kareleri yalnız görsel hedef olarak kullanıldı (aşağıdaki Higgsfield kaydı).
- Ses: Kenney ses paketleri (CC0) + OpenGameArt "Siberian Intro" (CC0) + özgün sentez (aşağıdaki kayıtlar). Ücret/royalty, oyunda kredi ve lisans metni zorunluluğu yok.
- Kodlama: VP8 görüntü + Vorbis ses, WebM kabı (`Tools/Art/IntroAnimatic/export_intro_unity.py`; mevcut FFmpeg 9.0.2, libvpx BSD, libvorbis BSD). İkisi de telifsiz codec. H.264/AAC patent havuzu meselesine girmemek için seçildi. FFmpeg oyunla dağıtılmaz.
- Unity tarafı: yerleşik Video modülü (`com.unity.modules.video`), Unity lisansı kapsamında; ek paket yok.

## OpenGameArt müzikleri — açılış videosunun müziği (4 Kasım 2026)

- Kategori: oyunda dağıtılacak içerik. Seçilen parçanın bir bölümü açılış videosunun ses izine karışır.
- Kaynak: OpenGameArt.org, "CC0 - Cinematic Music" koleksiyonu (https://opengameart.org/content/cc0-cinematic-music).
- Beş aday indirildi ve kullanıcıya dinletildi. Kullanıcı 1 ve 2'yi beğendi; yalnız bu ikisi projeye kopyalandı (`Docs/AcilisVideosu/Ses/OpenGameArt/`, `KAYNAK.md` ile):
  - **Siberian Intro**, Vehicle — https://opengameart.org/content/siberian-intro. Sayfada lisans CC0, notta "CC0.". Final karışımda kullanılan bu.
  - **Epic Endgame Cinematic**, cynicmusic — https://opengameart.org/content/epic-endgame-cinematic. Sayfada lisans CC0. Yalnız deneme karışımında.
  - Denenip projeye alınmayanlar: Unexplored (short ver.) / TAD, A Legend Will Rise / CodeManu, The Hope / TAD (hepsi CC0).
- Lisans: Creative Commons CC0 1.0.
- Yükümlülükler:
  - Ücret ve royalty yok.
  - Oyunda veya jenerikte kredi zorunluluğu yok; sayfalar atfın isteğe bağlı olduğunu söylüyor.
  - Dağıtım paketinde lisans metni zorunluluğu yok.
- Kullanım: `Tools/Art/IntroAnimatic/mix_intro_v5_music.py` parçadan 16,25 sn'lik bir bölüm alır, sıkıştırır ve kullanıcının çizdiği düzey eğrisini uygular.
- Kullanıcıya kaynak, lisans, ücret, kredi ve dağıtım koşulları kullanımdan önce konuşmada bildirildi.

## Kenney ses paketleri — açılış videosunun sesi (4 Kasım 2026)

- Kategori: oyunda dağıtılacak içerik. Açılış videosunun ses izine karışır, video oyuna girerse onunla dağıtılır.
- Kaynak: kenney.nl, Kenney Vleugels. İndirilen paketler (sitenin kendi indirme bağlantısıyla):
  - Sci-Fi Sounds 1.0 (`kenney_sci-fi-sounds.zip`, 5,9 MB)
  - Impact Sounds 1.0 (`kenney_impact-sounds.zip`, 0,8 MB)
  - Interface Sounds 1.0 (`kenney_interface-sounds.zip`, 0,8 MB)
- Projeye yalnız kullanılan OGG'ler kopyalandı: `Docs/AcilisVideosu/Ses/Kenney/` (sci-fi-sounds, impact-sounds, interface-sounds). Her pakette `License.txt` aynen korundu.
  - İlk 19 dosya v5.7'de geldi.
  - v5.8'de sondaki "içeride biri var" sesleri için 10 dosya daha eklendi: doorOpen, computerNoise, impactMetal, impactMetal_light, impactPlate_light, impactSoft_medium, footstep_concrete.
- Lisans: Creative Commons CC0 1.0 (kamu malı). Paketlerin `License.txt` dosyaları kontrol edildi: "kişisel, eğitim ve ticari projelerde kullanmak serbest". Kenney'yi anmak isteğe bağlı, zorunlu değil.
- Yükümlülükler:
  - Ücret ve royalty yok.
  - Oyun ekranında veya jenerikte kredi zorunluluğu yok.
  - Dağıtım paketinde lisans metni zorunluluğu yok.
- Kullanım: `Tools/Art/IntroAnimatic/make_intro_v5_sound.py` örnekleri FFmpeg ile çözüp yerleştirir; kesme, alçak geçiren süzgeç ve zarf uygular.
  - Kullanılanlar: patlamalar (lowFrequency_explosion, explosionCrunch), motor (spaceEngineLarge, spaceEngineLow), itici ateşi (thrusterFire), gövde ve kaya çarpmaları (impactMetal_heavy, impactPlate_heavy, impactMining), uyarı bibi ve tık (error, tick, click, confirmation).
  - Rüzgâr, hışırtı, yükselen uğultu ve yakalanma uğultusu özgün sentez.
- Kullanıcıya kaynak, lisans, ücret, kredi ve dağıtım koşulları kullanımdan önce konuşmada bildirildi.

## Comic Paper UI Pack v2 — kullanıcının Codex (OpenAI image_gen) ile ürettiği UI paketi, OYUNDA DAĞITILIR (6 Kasım 2026)

- **Kategori:** oyunda dağıtılan varlık (UI sprite'ları).
- **Kaynak:** kullanıcı üretti. Codex'in yerleşik görsel üreticisi kullanıldı (OpenAI; model sürümü araçta gösterilmiyor). İnternetten başka içerik indirilmedi.
  - Paket: `output/ComicPaperUI-Pack-v2` (41 sprite + 1 referans sayfası). İstemler pakette: `prompts.json`.
  - Kullanıcının reddettiği skill konsept sayfası paketten çıkarıldı, `output/_Cikarilan` altında.
- **Türetilen dosyalar:**
  - `Assets/Resources/ComicPack/*.png` (oyunda kullanılanlar) ve `Assets/Art/UI/ComicPack/*.png` (hazır, build'e girmez).
  - Üreten betik: `Tools/Art/ComicPack/comicpack_prepare.ps1` (Windows .NET System.Drawing, ek araç yok). Envanter: `Docs/UI-Envanter.md`.
- **Pikseller nasıl değişti:**
  - Hepsi kırpıldı ve küçültüldü.
  - Butonların hover / basılı / pasif hâlleri normal görselden renk işlemiyle türetildi. Mavi buton yeşilden renk döndürmeyle elde edildi.
  - `sidebar_navy`'nin üstündeki silinmiş yazı lekesi düz lacivertle boyandı. `bar_fill`, bar zemininin iç bölgesinden üretildi.
  - Yeni çizim eklenmedi.
- **Lisans:** OpenAI Kullanım Şartları (ROW / Türkiye sürümü, geçerlilik 1 Ocak 2026; 6 Kasım 2026'da okundu, HUD kiti kaydıyla aynı belge).
  - Çıktı kullanıcıya aittir; OpenAI haklarını kullanıcıya atar. Ticari kullanım engeli yok.
  - Çıktı benzersiz olmayabilir.
  - AI çıktısını insan yapımı gibi göstermek yasak.
- **Ücret / royalty:** yok (yalnız kullanıcının aboneliği).
- **Kredi:** oyun ekranında veya jenerikte kredi zorunluluğu yok.
- **Dağıtım:** dağıtım paketine lisans/telif metni koyma zorunluluğu yok.
- **Dikkat:** **Steam'de "önceden üretilmiş AI içeriği" beyanı ZORUNLU** (UI görselleri). Saf AI çıktısının telif koruması bazı ülkelerde sınırlı olabilir.
- **Bildirim:** koşullar kullanıcıya konuşmada bildirildi, paketi incelerken (6 Kasım 2026). Oyuna bağlama kullanıcının isteğiyle: "elimizde olanları uygula".

## Bungee 2.000 — yeni UI kitinin başlık / buton / sayı fontu (6 Kasım 2026)

- **Kategori:** oyunda dağıtılan font. 6 Kasım 2026'da kullanıcı isteğiyle bağlandı ("fontumuzu da ekleyelim artık").
  - TMP varlığı: `Assets/Art/UI/ComicToon/Fonts/Bungee-Regular SDF.asset` (90 pt SDF atlas).
  - Konturlu malzeme: `Assets/Art/UI/ComicToon/Bungee Outline.mat`. Tema alanı: `displayFont`.
  - Üretici: `Tools/Verification/Editor/ComicFontBuilder.cs` (izole kopyada).
  - Font dosyası değiştirilmedi; atlas, fontun kendi glifleriyle Unity tarafından üretildi.
- **Dosyalar:** `Assets/Art/UI/ComicToon/Fonts/Bungee-Regular.ttf` ve lisans metni `Bungee-OFL.txt`.
  - Değiştirilmeden kopyalandı. SHA-256: `c4f5361ce120af3e6b9156d0bf379fa19cda2ea0cd18ac01fd99596c6bf66e3f`.
- **Kaynak:** Google Fonts resmî deposu, `https://github.com/google/fonts/tree/main/ofl/bungee` (6 Kasım 2026 indirildi, 119 KB).
  - Tasarımcı David Jonathan Ross. Font içi sürüm "Version 2.000".
- **Telif:** "Copyright 2023 The Bungee Project Authors (https://github.com/djrrb/Bungee)". Ayrılmış font adı (RFN) yok.
- **Lisans:** SIL Open Font License 1.1. Kontrol edilen belgeler: depodaki `OFL.txt` ve `METADATA.pb`, fontun `name` tablosu (13/14). Gömme izni (fsType 0) açık.
- **Ücret / royalty:** yok; ticari kullanım ücretsiz.
- **Kredi:** oyun ekranında veya jenerikte kredi zorunluluğu yok.
- **Dağıtım:** dağıtım paketinde telif ve OFL metni bulunmalı (`Bungee-OFL.txt`). Font tek başına satılamaz. Değiştirilmiş hâli OFL altında kalır; RFN olmadığından ad değiştirme zorunluluğu yok.
- **Dil kapsamı (ölçüldü):** 26 Latin dil grubunun özel harfleri tam. Rapor: `Docs/Font-Adaylari/bungee_diller.png`.
  - Kapsananlar: Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, Portekizce, Polonyaca, Çekçe, Romence, Vietnamca ve diğerleri.
  - Kiril, Yunan, CJK ve Arap harfleri yok.
- **Bağlarken dikkat:**
  - Bungee küçük harfleri büyük harf gibi çiziyor. Küçük "i" noktasız "I" çıkar; fontta Türkçe `locl` yok (yalnız CAT, ROM). Türkçede i→İ dönüşümü kodda yapılmalı.
  - Fontun kendisi değiştirilmeyecek.
- **Bildirim:** kullanıcıya kullanımdan önce konuşmada bildirildi, indirme onayı alındı (6 Kasım 2026).
- Aday karşılaştırması (Lilita One, Bangers, Russo One, Chakra Petch, Oxanium, Exo 2, Passion One, Bungee): `Docs/Font-Adaylari/font_adaylari_1.png`.
  - Yalnız tarayıcıda web fontu olarak görüntülendi. Başka font indirilmedi.

## HUD kart kiti — kullanıcının ChatGPT ile ürettiği UI kiti, OYUNDA DAĞITILACAK (6 Kasım 2026)

- **Kategori:** oyunda dağıtılan varlık (HUD sprite'ları). Henüz oyuna bağlanmadı: `ComicHud` örnek olarak hazır, kullanıcı onayı bekliyor.
- **Kaynak:** kullanıcı bu konuşmada sağladı ("gptye ben yaptırdım"). Kullanıcının kendi ChatGPT hesabıyla, OpenAI görsel üretimiyle yapıldı.
  - Orijinal: `Docs/HUD-Toon/Kaynak/ui_kit_gpt.png` (1536×1024, saydam zemin, 4×3 parça).
  - İnternetten başka içerik indirilmedi.
- **Türetilen dosyalar:** `Assets/Resources/HudKit/hud_*.png` (12 parça + 3 çubuğun `_frame` / `_fill` türevleri).
  - Kesen araç: `Tools/Art/HudKit/hudkit_slice.ps1` (Windows .NET System.Drawing; ek araç kurulmadı).
  - Çubuk türevlerinde iç kısım düz renge boyandı. Bunun dışında pikseller değiştirilmedi; yalnız kırpıldı. 9-dilim sınırları meta dosyalarında.
- **Kullanım amacı:** HUD'u kartların karakterine yaklaştırmak. Kullanılan parçalar: round kartı, süre, kaynaklar, kota kartı, level çubuğu.
- **Lisans:** OpenAI Kullanım Şartları (ROW / Türkiye sürümü, geçerlilik 1 Ocak 2026). Kontrol tarihi 6 Kasım 2026, `openai.com/tr-TR/policies/row-terms-of-use/`.
  - "İçeriğin sahipliği": Çıktı kullanıcıya aittir. OpenAI, Çıktı üzerindeki haklarını kullanıcıya atar. Ticari kullanım engeli yok.
  - "İçerik benzerliği": Çıktı benzersiz olmayabilir; başka kullanıcılar benzer çıktı alabilir.
  - Yasak: AI çıktısını insan yapımıymış gibi göstermek.
- **Ücret / royalty:** yok. Kullanıcının ChatGPT aboneliği dışında ödeme yok; satış başına ödeme yok.
- **Kredi:** oyun ekranında veya jenerikte kredi zorunluluğu yok.
- **Dağıtım:** dağıtım paketine lisans/telif metni koyma zorunluluğu yok.
- **Dikkat:**
  - **Steam'de "önceden üretilmiş AI içeriği" beyanı ZORUNLU.** HUD görselleri AI ile üretildi ve oyunda gösteriliyor. Bu beyan, "insan yapımı gibi gösterme" yasağını da karşılar.
  - Saf AI çıktısının telif koruması bazı ülkelerde sınırlı olabilir. Benzer bir kiti başkası da kullanabilir.
- **Bildirim:** kullanıcıya kullanımdan (oyuna bağlamadan) önce konuşmada bildirildi (6 Kasım 2026).

## Sekizgen saksı modelleri — kullanıcının GPT ile ürettiği modeller, OYUNDA DAĞITILIR; boyalı dokuları prototipte (11 Kasım 2026)

- **Kategori:** oyunda dağıtılan varlık (3B model + palet dokusu). Modeller zaten oyunda kullanılıyor; kaynakları bu tarihe kadar kayıtlı değildi.
- **Kaynak:** kullanıcı bu konuşmada bildirdi: "gpt ile üretildi, ben yaptım". Kullanıcı OpenAI araçlarıyla üretti.
  - Dosyalar: `Assets/3D Assets/AI/Models/Saksı 1x1.fbx`, `Saksı 1x2.fbx`, `Saksı 1x3.fbx`, `Saksı 2x2.fbx`, `Saksı 2x3.fbx`, `M_Saksı.mat`, palet dokuları `M_AIs/CAN_02_*.png`.
  - Kaydedilmedi: hangi OpenAI aracının kullanıldığı ve hangi adımların elle yapıldığı.
- **Türetilen dosyalar (12 Kasım 2026'dan beri OYUNDA):**
  - `Tools/Art/HadesPrototype/paint_planter.py` (Blender + numpy) yeni bir UV açar. Özgün paletten rengi aktarır, kuralla boyar (AI kullanılmadı).
  - Çıktılar: `Assets/Art/Painted/Meshes/Saksi_<boy>_Boyali.fbx`, `Assets/Art/Painted/Textures/T_Saksi_<boy>_Boyali.png`. Özgün FBX'ler değişmedi.
  - Ayrıntı: `Docs/Boyali-Gorunum.md`.
- **Lisans:** OpenAI Kullanım Şartları. Koşullar yukarıdaki "HUD kart kiti" kaydıyla aynıdır (o kayıttaki kontrol tarihi 6 Kasım 2026):
  - Çıktı kullanıcıya aittir; ticari kullanım engeli yoktur.
  - AI çıktısını insan yapımıymış gibi göstermek yasaktır.
- **Ücret / royalty:** yok.
- **Kredi:** zorunlu değil.
- **Dağıtım:** lisans metni koyma zorunluluğu yok.
- **Dikkat:** Steam'deki "önceden üretilmiş AI içeriği" beyanına saksı modelleri de yazılmalı. Modeller oyunda sürekli görünüyor.
- **Bildirim:** 11 Kasım 2026, boyalı dokular oyuna girmeden önce konuşmada kaydedildi.
- **Açık konu:** karo modeli `Assets/3D Assets/Main Assets/GroundFBX/SM_Floor_V1.fbx` (boyalı karo dokusu bunun geometrisinden üretildi). Kaynağı ve lisansı bu dosyada kayıtlı değil. Boyalı karo oyuna girmeden önce sorulmalı.

## Yetenek ve kaynak ikonları (19 adet) — kullanıcının sağladığı görseller, OYUNDA DAĞITILIR (12 Kasım 2026)

- **Kategori:** oyunda dağıtılan varlık (UI sprite).
- **Dosyalar:** `Assets/Art/SkillIcons/*.png`, 512×512 saydam PNG.
  - Yetenek ağacının 19 ikonu.
  - `gold`, `iron` ve `stone` aynı zamanda oyunun kaynak ikonları.
- **Kaynak:** Kullanıcı teyit etti: "gpt ile yapıldı" (12 Kasım 2026). Kullanıcı kendi ChatGPT hesabıyla, OpenAI görsel üretimiyle yaptırdı.
  - Liste ve teknik istek `Docs/SkillTree-Ikon-Listesi.md` içinde.
  - İnternetten başka içerik indirilmedi.
- **Lisans:** OpenAI Kullanım Şartları. Koşullar yukarıdaki "HUD kart kiti" kaydıyla aynı (o kayıttaki kontrol tarihi 6 Kasım 2026):
  - Çıktı kullanıcıya aittir; ticari kullanım engeli yoktur.
  - Çıktı benzersiz olmayabilir.
  - AI çıktısını insan yapımıymış gibi göstermek yasaktır.
- **Ücret / royalty:** yok (kullanıcının ChatGPT aboneliği dışında).
- **Kredi:** zorunlu değil.
- **Dağıtım:** lisans metni koyma zorunluluğu yok.
- **Dikkat:**
  - Steam'deki "önceden üretilmiş AI içeriği" beyanına yetenek ve kaynak ikonları da yazılmalı.
  - Saf AI çıktısının telif koruması bazı ülkelerde sınırlı olabilir.
- **Değiştirme:** Pikseller değiştirilmedi; Unity içe aktarmada en çok 256 px'e küçültülür.
- **Bildirim:** 12 Kasım 2026, konuşmada kaynak soruldu.

## Exo 2 Black Italic — küçük harfli etki satırlarının fontu (29 Kasım 2026)

- **Kategori:** oyunda dağıtılacak font. Bungee'nin küçük harfi yok; büyük harfle başlayıp küçük harfle süren satırlar (seçim ekranında yeşil + / kırmızı − etki satırları) bu fontla yazılacak. Kullanıcı seçti: "exo 2 italic 900".
- **Dosyalar:** `Assets/Art/UI/ComicToon/Fonts/Exo2-BlackItalic.ttf` (143 844 bayt, Google Fonts'un statik TTF'i), `Exo2-OFL.txt` (lisans metni), `Exo2-BlackItalic SDF.asset` (TMP font varlığı; izole kopyada Bungee'nin ayarlarıyla üretildi, yedek font LilitaOne SDF).
- **Kaynak:** Google Fonts, `fonts.googleapis.com/css2?family=Exo+2:ital,wght@1,900` → `fonts.gstatic.com/s/exo2/v26/…ttf`. Lisans metni: `github.com/google/fonts/blob/main/ofl/exo2/OFL.txt`. Telif: "Copyright 2013 The Exo 2 Project Authors (https://github.com/googlefonts/Exo-2.0)".
- **Lisans:** SIL Open Font License 1.1. Ücretsiz, ticari kullanım serbest, oyunla birlikte dağıtılabilir.
  - Font tek başına satılamaz.
  - Telif satırında "Reserved Font Name" bildirimi yok; OFL'nin ad kısıtı bu fonta uygulanmaz. Font değiştirilmeden kullanılıyor.
  - Lisans metni fontla birlikte durmalı: `Exo2-OFL.txt` (oyunun kredi / lisans sayfasına da eklenebilir).
- **Kontrol (29 Kasım 2026):** ağırlık Black (900), italik, 985 glif; Türkçe harfler, Â Î Û, × − ₺ € eksiksiz; 26 küçük harfin hepsi büyük harften farklı. TMP varlığında → ← yok (yedek fontta).
- **Değiştirme:** font dosyası değiştirilmedi.
- **Build:** GUID `BuildFontAtlasPreparer` listesinde (atlas build'de doldurulur, temizlenmez).

## Çiftçi, tırpan ve kilit ikonları (13 adet) — kullanıcının ChatGPT ile ürettiği görseller, OYUNDA DAĞITILACAK (29 Kasım 2026)

- **Kategori:** oyunda dağıtılacak varlık (UI sprite). Şu an yalnız seçim ekranı denemesinde kullanılıyor (izole kopya); kalıcı ekranla oyuna girecek.
- **Dosyalar:** `Assets/Art/StartIcons/*.png`, 512×512 saydam PNG.
  - 8 çiftçi: `bahcivan`, `tuccar`, `secici_yetistirici`, `elektrikci`, `fidelerin_ustasi`, `kasif`, `alim`, `gozu_kara`.
  - 4 tırpan: `standart`, `dar_kesim`, `genis_orak`, `seri_orak`.
  - `kilit`: kilitli kart bandı.
- **Kaynak:** kullanıcı bu konuşmada bildirdi: "gpt ile" yaptı (29 Kasım 2026). Kullanıcı kendi ChatGPT hesabıyla, OpenAI görsel üretimiyle yaptırdı.
  - Kullanıcının teslim klasörleri: `Desktop/Erigone-Simgeler/PNG` ve `output/Erigone-Ciftci-Tirpan-20261129/PNG` (önizleme ve zip dahil).
  - `gozu_kara.png` = kullanıcının düzelttiği `meydan-okuyan-duzeltilmis.png` (ilk sürümün ortasında bulanık leke vardı).
  - Dosyalar kimlik adlarıyla yeniden adlandırıldı (`dar-kesim` → `dar_kesim`, `standart-tirpan` → `standart`, `meydan-okuyan` → `gozu_kara`); içerik bayt bayt aynı.
  - İnternetten başka içerik indirilmedi.
- **Lisans:** OpenAI Kullanım Şartları; koşullar yukarıdaki "HUD kart kiti" ve "Yetenek ve kaynak ikonları" kayıtlarıyla aynı:
  - Çıktı kullanıcıya aittir; ticari kullanım engeli yoktur.
  - Çıktı benzersiz olmayabilir.
  - AI çıktısını insan yapımıymış gibi göstermek yasaktır.
- **Ücret / royalty:** yok (kullanıcının ChatGPT aboneliği dışında).
- **Kredi:** zorunlu değil.
- **Dağıtım:** lisans metni koyma zorunluluğu yok.
- **Dikkat:** Steam'deki "önceden üretilmiş AI içeriği" beyanına bu ikonlar da yazılmalı.
- **Değiştirme:** pikseller değiştirilmedi.
- **Bildirim:** 29 Kasım 2026, konuşmada.

## Ana menü canlı arka plan taslakları — Higgsfield / GPT Image 2.6 + Kling 3.0, DAĞITILMAZ (11 Kasım 2026)

- **Kategori:** deneme çıktısı, oyunda yok. **Kullanıcı reddetti** ("stili AI slop duruyor, benzersiz stil korunmalı"); oyuna girmeyecek.
  - Dosyalar: `Docs/MenuArkaPlan/Taslak1/` (3 sabit sahne + canlandırılmış döngü videoları).
- **Üretim:** kullanıcının Higgsfield hesabından, kullanıcı onayıyla (bütçe 20 kredi).
  - Sabit sahneler: GPT Image 2.6 (OpenAI), orta kalite 2K, 3 görsel, 3 kredi.
  - Canlandırma: Kling 3.0 std, sessiz, başlangıç ve bitiş karesi aynı görsel (döngü). 5 sn ve 4 sn, 7,5 + 6 kredi. Kling 3.0 pro Starter planda açık değil, std kullanıldı.
  - Referans olarak yalnız oyunun kendi comic kağıt kiti parçalarından derlenen örnek sayfa verildi (`Assets/Resources/ComicPack/` sprite'ları).
- **Lisans:** aşağıdaki Higgsfield kaydının koşulları (çıktı kullanıcıya ait, ücretli planda ticari kullanım dahil). Ücret: yalnız kredi. Kredi ya da lisans metni zorunluluğu yok. Alt sağlayıcılar (OpenAI, Kling) için yayından önce güncel şartlar bir kez daha okunmalı.
- **Oyuna girerse:** Steam'de "önceden üretilmiş AI içeriği" beyanı zaten zorunlu (Eri tabloları, UI kiti); menü arka planı da o beyana eklenir.
- **İkinci tur (aynı gün, kullanıcı isteği "Blender ile Higgsfield'ı birleştir"):** kompozisyon bizim Blender iskeletimiz (`Tools/Art/MenuScene/build_menu_blockout.py`, özgün basit geometri, dış varlık yok). Higgsfield yalnız yüzeyi boyadı: GPT Image 2.6 yüksek 2K ×2 + Nano Banana Pro 2K ×1 (7,5 kredi), seçilen sürüm Kling 3.0 std ile 5 sn döngü (7,5 kredi). Dosyalar `Docs/MenuArkaPlan/Taslak2/`. Kullanıcının 30 kredi sınırı içinde, sormadan gönderme izniyle. Henüz oyunda değil; seçilirse bu kayıt "dağıtılır" olur.
  Kullanıcı: "fena değil ama hâlâ AI slop hissi var", "öndeki objelerin basitliği sorun".
- **Üçüncü tur (aynı gün):** temel kare oyunun kendi sahnesinden, izole kopyada çekildi (`Tools/Verification/Editor/MenuSceneCapture.cs`: GameScene + Mechanics Test Lab oturumu, arayüz gizli, perspektif kamera). İçinde oyunun kullandığı modeller var: sekizgen saksılar (`Assets/3D Assets/AI/Models/Saksı *.fbx`), mahsuller (NewLua Studios "Stylized Farm Crops", satın alınmış paket), karolar, oyunun uzay arka planı ve gezegeni. Bu kareler Higgsfield'a referans olarak gönderildi (model dosyası değil, yalnız ekran görüntüsü). GPT Image 2.6 yüksek 2K ×2 + Nano Banana Pro ×1 (7,5 kredi), seçilen sürüm Kling 3.0 std 5 sn döngü (7,5 kredi). Dosyalar `Docs/MenuArkaPlan/Taslak3/`. **Açık konu:** NewLua paketinin (Unity Asset Store) lisansı, ekran görüntüsünün bir AI hizmetine referans olarak verilmesi hakkında bir şey söylüyor mu, okunmadı; seçilen arka plan oyuna girmeden önce paket lisansı okunmalı.

## HUD toon denemesi — Higgsfield / GPT Image 2.6, DAĞITILMAZ (6 Kasım 2026)

- **Kategori:** deneme çıktısı, oyunda yok.
  - Dosyalar: `Docs/HUD-Toon/Deneme1/` (A_tohum_etiketi, B_sera_makinesi, C_cizgi_roman).
  - Kullanıcı reddetti ("çok ai matik").
- **Üretim:** kullanıcının Higgsfield hesabından, GPT Image 2.6 (OpenAI), orta kalite 2K, 3 görsel, toplam 3 kredi (kullanıcı onayıyla).
  - Referans olarak oyunun kendi ekran görüntüsü verildi.
- **Lisans:** aşağıdaki Higgsfield kaydının koşulları (çıktı kullanıcıya ait, ücretli planda ticari kullanım dahil). Ücret: yalnız kredi. Kredi ya da lisans metni zorunluluğu yok.
- Oyuna girmediği için Steam beyanını etkilemez.

## Eri'nin üç hâl tablosu — Higgsfield / GPT Image 2.5 çıktısı, OYUNDA DAĞITILIR (5 Kasım 2026)

- **Kategori:** oyunda dağıtılan varlık. Oyunun içinde dağıtılan ilk AI görseli.
- **Dosyalar:**
  - `Assets/Resources/GreenhouseMascotFrames_Mutlu.png`, `_Uzgun.png`, `_Seytani.png` (2880², 4×4 kare; kaynakları `Docs/EriHalleri/Son/`).
  - Bunlardan türetilen konuşma kutusu silüetleri: `Assets/Resources/Dialogue/EriSilhouette_<Hâl>.png`.
- **Üretim:** kullanıcının Higgsfield hesabından, GPT Image 2.5 (OpenAI) modeli, yüksek kalite 4K (4 Kasım 2026).
  - Referans: oyunun bugünkü Eri tablosu (`Assets/Resources/GreenhouseMascotFrames.png`).
  - Üzgün tablonun arka karelerindeki yüzler ve cam çizgileri yerel araçla, kredisiz düzeltildi (`Tools/Art/EriMoods/`).
- **Kullanım amacı:** Eri'nin hikâye aşamasına göre görünüşü (gezegendeki Eri ve konuşma kutusu).
  - Mutlu: aşama 0–1. Üzgün: aşama 2. Şeytani: aşama 3.
  - Kare sınırları ve silüetler `Tools/Art/EriMoods/eri_frames.ps1` ile üretildi (Windows'un .NET System.Drawing'i; ek araç kurulmadı).
- **Lisans:** Higgsfield Kullanım Şartları; koşullar aşağıdaki Higgsfield kaydında (28 Ekim kontrolü).
  - Çıktı kullanıcıya ait; ücretli planda (Starter) ticari kullanım dahil.
  - Alt model sağlayıcısı (OpenAI) için Higgsfield belgelerinde ek şart görülmedi.
  - 5 Kasım'da yeniden kontrol edilmedi; yayından önce güncel şartlar bir kez daha okunmalı.
- **Ücret / royalty:** yalnız abonelik ve kredi (bu turda ~14,75 kredi); satış başına ödeme yok.
- **Kredi:** oyun ekranında veya jenerikte kredi zorunluluğu yok.
- **Dağıtım:** dağıtım paketine lisans/telif metni koyma zorunluluğu yok.
- **Dikkat:**
  - **Steam'de "önceden üretilmiş AI içeriği" beyanı ZORUNLU.** Karakter görselleri AI ile üretildi ve oyunda gösteriliyor.
  - Saf AI çıktısının telif koruması bazı ülkelerde sınırlı olabilir.
  - Bugünkü `GreenhouseMascotFrames.png` artık yalnız yedek: hâl tablosu bulunamazsa kullanılır.
- **Bildirim:** kullanıcıya kullanımdan önce konuşmada bildirildi (5 Kasım 2026).

## Higgsfield (MCP) — açılış videosu AI düzenleme denemesi (28 Ekim 2026)

- Kategori: hizmet + deneme çıktısı. Şimdilik oyunda dağıtılan varlık yok; çıktılar `Docs/AcilisVideosu/Higgsfield-Deneme/` altında. Oyuna girmesi kullanıcının karşılaştırma sonrası kararına bağlı.
- Hizmet: Higgsfield, Inc. (https://higgsfield.ai). Bağlantı: resmî MCP sunucusu `https://mcp.higgsfield.ai/mcp`, OAuth ile. Kurulan yerel araç, paket veya CLI yok.
- Plan: Starter (15 $/ay, 200 kredi/ay, kredi devretmez). Kullanıcı kendisi satın aldı.
- Model: Kling 4.0 (`kling4_0`, sağlayıcı Kling), `video-edit` kipi, 1080p. Girdi: projenin kendi Blender v5.2 render'ı ve ondan alınmış iki kare. Dış görsel verilmedi.
- Kontrol edilen belgeler (28 Ekim 2026): higgsfield.ai/pricing (karşılaştırma tablosunda Starter için "Commercial use: Included"); yardım merkezi "What is Higgsfield MCP" ve "How do I connect Higgsfield to Claude…" (MCP her üretimde kredi düşer, "Developer Terms" geçerli, hesap sahibi üretimlerden sorumlu); Kullanım Şartları özeti (çıktı kullanıcıya ait, ücretli planda ticari kullanım ve filigransız çıktı).
- Ücret/royalty: yalnız abonelik ve kredi; satış başına ödeme yok. Oyun ekranında veya jenerikte kredi zorunluluğu yok. Dağıtım paketine lisans/telif metni koyma zorunluluğu yok.
- Dikkat:
  - Yüklenen kaynak videolar Higgsfield sunucularına gider. Enterprise dışı planlarda içerik model eğitiminde kullanılabilir.
  - Steam'de önceden üretilmiş AI içeriği beyan edilmeli.
  - Saf AI üretimi kısımların telif koruması bazı ülkelerde sınırlı olabilir.
  - Alt model sağlayıcısına (Kling) özel ek şart Higgsfield belgelerinde görülmedi; çıktı oyuna alınırsa yeniden kontrol edilir.
- Kullanıcıya hizmet, lisans, ücret, kredi ve dağıtım koşulları kullanımdan önce konuşmada bildirildi.
- Ek modeller: GPT Image 2.5 (OpenAI) ve Nano Banana 2.1 (Google) ile birer stil karesi; Kling 3.0 Omni Edit (Kling) ile bir video düzenleme denemesi. Hepsi aynı Higgsfield hesabından, aynı koşullarla.
- Türev kullanım: Blender v5.3 (`build_intro_v5.py`), GPT Image 2.5 stil karesini (`Docs/AcilisVideosu/Higgsfield-Deneme/stil/stil_gpt-image-2-5.png`) yalnız görsel hedef olarak aldı: boyalı bulutsu, fırça mürekkebi, anime alev yıldızı, gök parıltıları. AI pikseli videoya girmedi; geometri ve gölgelendirme kodla üretildi. Steam beyanında "geliştirmede AI ile üretilmiş referans görsel kullanıldı" notu düşülmesi önerilir.

## Açılış videosu animatik v1 ve previs v2 — özgün içerik, Blender ile (28 Ekim 2026)

- Kategori: yalnızca geliştirme/önizleme. Oyunda dağıtılan varlık yok; çıktılar `Docs/AcilisVideosu/Animatik/` altında.
- Kullanılan araçlar:
  - Blender 5.2.3 LTS: mevcut Steam kurulumu; lisans kaydı aşağıdaki Blender 5.2.2 bölümünde, koşullar aynı.
  - FFmpeg 9.0.2: mevcut PATH kurulumu; kaydı yukarıdaki 27 Ekim bölümünde.
  - Yeni indirme, eklenti, paket veya MCP sunucusu yok.
- Üretim betikleri: `Tools/Art/IntroAnimatic/`
  - `build_intro_animatic.py`, `build_intro_previs.py`, `make_intro_*_sound.py`, `assemble_intro_*.py`.
  - Geometri, renkler, animasyon ve sesler bu iş için özgün üretildi. Ses yalnızca gürültü ve sinüs sentezi; kayıt, örnek veya müzik yok.
- Etiketler:
  - Blender'ın yerleşik yazı tipiyle yalnızca inceleme videosuna yazıldı, oyuna girmez.
  - Blender paketi yazı tiplerini SIL OFL 1.1 altında listeliyor.
- Kullanılan referanslar:
  - Renk referansı: kullanıcının kendi ERIGONE bannerı.
  - Sondaki oyun karesi: projenin kendi ekran görüntüsü (`Docs/DiyalogPlani/Faz2/Faz2_01_Secim.png`).
- Ücret/royalty yok, oyunda kredi zorunluluğu yok, dağıtım paketine lisans metni gerekmiyor. Blender ve FFmpeg oyunla dağıtılmıyor.
- `arjun988/blender-skills` (MIT) yalnızca incelendi, kurulmadı ve kullanılmadı.
- v4'te çizgi için Blender'ın yerleşik Freestyle motoru kullanıldı. Bu, Blender'ın kendi parçası; ek indirme, eklenti veya fırça paketi yok.

## Blender 4.5.15 LTS — ayrı açılış animasyonu demosu, 27 Ekim 2026

- Kategori: yalnız geliştirme/önizleme aracı. Oyun asset'i, shader'ı veya çalışma zamanı bağımlılığı eklenmedi.
- Kaynak: https://download.blender.org/release/Blender4.5/blender-4.5.15-windows-x64.zip
- Resmî SHA-256 dosyası: https://download.blender.org/release/Blender4.5/blender-4.5.15.sha256
  İndirilen arşiv doğrulandı: `52dd02fd74877fa08e74b67d7854cf32468a232c02aaa19b6844c91285574f8d`.
- Taşınabilir araç ve demo proje deposu dışında, Codex önizleme klasöründeki `intro-25d/` altında. Sistem PATH'i değiştirilmedi.
- Sürüm lisans belgesi: https://raw.githubusercontent.com/blender/blender/v4.5.15/release/license/license.md
  ve çıktı koşulları: https://www.blender.org/about/license/ . Lisans dosyasının kopyası önizleme araç klasöründe korundu.
- Blender ikili dağıtımı GPL-3.0-or-later; bileşen lisansları resmî paket içinde korunur. Kullanım ve ticari çıktı üretimi ücretsiz; royalty yok.
- Üretilen özgün video ve .blend veri dosyaları nedeniyle oyun ekranı/jenerik kredisi veya oyun paketine Blender lisans/telif metni ekleme zorunluluğu yok. Blender yazılımı oyunla dağıtılmıyor; dağıtılırsa GPL bildirim ve karşılık gelen kaynak sağlama koşulları ayrıca uygulanır.
- `bpy` kullanan üretici betik GPL-3.0-or-later işaretli; bu betik oyun kodu değildir. Render çıktıları Blender yazılımından türemiş kod olarak sunulmaz.
- Kullanıcıya araç, kaynak, lisans, ücret/royalty, kredi ve dağıtım koşulları indirmeden/kullanmadan önce konuşmada bildirildi.
- Roket/gezegen/kaya geometrileri ve efektler bu demo için kodla oluşturuldu; üçüncü taraf model, doku, font veya müzik indirilmedi. Kullanıcının banner'ı ve storyboard'u yalnız yön referansı. Bu kayıt nihai sanatsal kalite veya tüm haklar için garanti değildir.
- MP4 kodlama: mevcut PATH kurulumu FFmpeg 9.0.2 full_build (Gyan), `--enable-gpl --enable-version3`. Yerel paket `LICENSE` (GNU GPL v3) ve derleme yapılandırması kontrol edildi. Yeni FFmpeg indirmesi yapılmadı. Yalnız üretim aracı; araç için ücret/royalty, video içinde kredi veya yalnız çıktı nedeniyle oyun paketinde GPL metni gerekmiyor. FFmpeg yazılımı oyunla dağıtılmıyor; dağıtılırsa bildirim/kaynak yükümlülükleri yeniden ele alınmalı. Bu kayıt codec patentleri için genel bir lisans garantisi değildir. Kullanım öncesi konuşmada bildirildi.
- Wing It! (Blender Studio) ve Pixar kamera/ışık üretim yazıları yalnız araştırma referansıdır. Filmlerden görüntü, model, ses veya kod alınmadı. Lisanslı film varlığı kullanıldığı iddia edilmez.

## DejaVu Sans - AI sistem rehberi PDF'si (10 Ekim 2026)

- Kullanım yalnız `output/pdf/Oyun-Sistem-Rehberi-20261010.pdf` belgesine Türkçe font gömme içindir; oyun asset'i veya runtime bağımlılığı eklenmedi.
- Kaynak: yerel Codex çalışma ortamının Poppler paketindeki `Library/share/fonts/DejaVuSans.ttf`; internetten yeni indirme yapılmadı.
- Kontrol edilen belge: kullanılan TTF'nin gömülü `name` tablosundaki telif, lisans ve lisans URL alanları (0, 13, 14). DejaVu değişiklikleri public domain; kaynak glifler Bitstream Vera ve Arev izin koşulları altındadır.
- Telif: Bitstream, Inc. (2003), Tavmjong Bah (2006). Lisanslar sürüm numarası olmayan Bitstream Vera / Arev font izin metinleridir; OFL olarak etiketlenmedi.
- Ticari kullanım, değiştirme, gömme ve dağıtım ücretsiz; lisans ücreti veya royalty yok. Oyun ekranında ya da jenerikte kredi zorunluluğu yok.
- Fontu dağıtırken telif ve izin metinleri korunur; font tek başına satılamaz. Değiştirilirse lisansın saklı ad koşulları uygulanır. Bu belgede font değiştirilmedi; PDF'ye alt küme gömüldü. Oyun kodunu kaynak olarak paylaşma şartı yok.
- Kullanıcıya kaynak ve koşullar üretim öncesinde konuşmada bildirildi. İzin metni PDF ekinde ve `output/pdf/DejaVuSans-LICENSE.txt` içinde korunur.
- Kategori: belge üretimi / teslim edilen PDF; oyunda dağıtılan yeni içerik değildir.

## Harvest Panel TR / Bangers ve Harvest CJK Support / Noto Sans SC

- Bangers: projedeki TMP örnek fontu. Vernon Adams, 2010; saklı adı Bangers.
  Türkçe harfler ve lira işareti eklenerek Harvest Panel TR adıyla türetildi.
- Noto Sans SC: Google Fonts resmî deposu `ofl/notosanssc`; Adobe 2014–2021,
  saklı adı Source. 800 ağırlığı sabitlenerek Harvest CJK Support adıyla türetildi.
  Kaynak ve lisans: <https://github.com/google/fonts/tree/main/ofl/notosanssc>.
- İkisi de SIL OFL 1.1: ücretsiz ticari kullanım, lisans ücreti/royalty yok.
  Oyun ekranında veya jenerikte teşekkür şartı yok; dağıtımda telif ve OFL metni
  korunmalı, türev fontlar OFL altında kalmalıdır. Font tek başına satılamaz.
- Kullanıcıya kaynak, lisans ve koşullar 7 Ekim 2026'da kullanımdan önce bildirildi.
- Kaynak hash'i ve karakter kontrolleri: `Docs/UI-Button-Preview/coverage.json`.
- Kullanım şu anda onay önizlemesi; tüm oyun yerelleştirilmiş değildir.
- İlgili NOTICE/OFL dosyaları `Assets/Art/UI/ComicToon/Fonts` altında.

Bu kayıt yeni incelenen içerikleri kapsar; tüm mevcut deponun lisans denetimi değildir.
Kullanıcıya önceden bildirim zorunluluğu için kök `AGENTS.md` geçerlidir.

## Orbit Ink TR / Harvest Comic TR / Lilita One

- Kullanım: onay için hazırlanan comic buton önizlemesindeki font.
- Kaynak: projede zaten bulunan `HarvestComicTR-Regular.ttf`; onun kaynağı Lilita One.
  Yeni bir font internetten indirilmedi. Orbit Ink TR proje için verilen türev ismidir.
- Özgün telif: Copyright (c) 2011 Juan Montoreano; saklı font adı: Lilita.
- Lisans: SIL Open Font License 1.1.
- Kontrol: `Assets/Art/UI/ComicToon/Fonts/HarvestComicTR-OFL.txt` ve
  <https://openfontlicense.org/open-font-license-official-text/>.
- Koşullar: telif ve OFL bildirimi korunur; türev font OFL altında kalır; saklı
  font adı izinsiz kullanılmaz; font tek başına satılamaz. Oyun kodu için OFL
  kaynak paylaşımı şartı doğmaz.
- Türev belgeleri: aynı klasörde `OrbitInkTR-OFL.txt` ve `OrbitInkTR-NOTICE.txt`.
- Kullanıcıya kaynak ve koşullar 7 Ekim 2026 konuşmasında açıklandı.

## fontTools 4.65.0

- Kaynak: PyPI `fonttools` paketi, <https://pypi.org/project/fonttools/4.65.0/>.
- Kullanım: yalnızca yerel font oluşturma/doğrulama aracı; oyun çalışma zamanı
  bağımlılığı değildir. `Tools/.font-deps/` Git dışında tutulur.
- Lisans: MIT; kurulu dağıtımın METADATA ve LICENSE dosyaları kontrol edildi.
  LICENSE.external ayrıca test fontlarının OFL bildirimlerini içerir; bu test
  fontları oyun fontuna dahil edilmedi.
- Dağıtılacaksa telif ve izin bildirimi korunmalıdır.
- Bu paket önceki çalışma sırasında kurulmuştur; yeni ön-bildirim kuralından
  önceki bu kurulum için kullanıcıya geriye dönük bilgi verilmiştir.

## Kullanıcının sağladığı comic buton ve kota paneli görselleri — 7 Ekim 2026

- Kaynak: kullanıcı bu konuşmada dört yerel PNG dosyası sağladı ve oyuna
  uygulanmasını istedi. Bu adımda internetten yeni içerik indirilmedi.
- Orijinaller piksel değişikliği olmadan `Assets/Resources/ComicArtwork/` içine
  kopyalandı; kaynak ve hedef SHA-256 eşitliği kontrol edildi.
- GoldButton: `exec-4b5148ad-0eec-4266-abf8-233461724c9b.png` → Skill Shop.
- CyanButton: `exec-8997b508-3d98-4296-ac6e-c609b60b7cd1.png` → Başlat / Önizleme.
- GreenButton: `exec-4b403f24-36c4-42f9-86f8-5d7a322262c7.png` → Planter Shop.
- QuotaPanel: `exec-0a851caf-8d59-45dc-854a-426553418ef5.png` → sol hazırlık/round özeti.
- Kaynak klasörü: kullanıcının `.codex/generated_images/01a0fe64-3f65-7db0-b7a5-f931e5c35125/`.
- Bunlar üçüncü taraf bir siteden lisanslanmış içerik olarak sunulmaz;
  kullanıcı tarafından sağlanan görsellerdir. Bu kayıtta ayrıca bir üçüncü taraf
  lisansı, ücret veya kredi koşulu doğrulandığı iddia edilmez.

## Reference coordinate cuts v2 — 7 Ekim 2026

- Kaynak: bu konuşmada Imagegen ile üretilen ve kullanıcının seçtiği
  `exec-2814e3d5-1750-4bcb-861d-1a58ebcc3954.png` ekran taslağı.
- 22 UI doğrudan kesimi; dünya için 12 kesim ve 10 örtülü etiket uyarlaması.
  PNG'ler kullanıcının onayladığı v2 paketinden değiştirilmeden kopyalandı,
  SHA-256 eşitliği doğrulandı. Maskeler ve kaynak türleri `sources.json` içinde.
- Yeni üçüncü taraf içerik, font veya araç indirilmedi. Bu kayıt bir üçüncü taraf
  lisansı varmış gibi sunulmaz; kullanıcı tarafından uygulanması istenen, bu
  konuşmada üretilmiş görsellerin kaynak kaydıdır. Ayrı lisans adı/sürümü yoktur.
- Bu entegrasyon kapsamında ücretli varlık lisansı veya satış başına royalty
  satın alınmadı. Üçüncü taraf ekran/jenerik kredisi veya dağıtılacak üçüncü taraf
  lisans/telif metni eklenmedi; bu kayıt AI çıktıları için hukuki garanti değildir.
- Oyunda dağıtılan PNG'ler: `Assets/Resources/CoordinateReference/`.
  Altın hover kopyası çalışma zamanında yalnız mavi pikseller yeniden renklendirilerek
  oluşturulur; beyaz yazı, koyu mürekkep ve alfa korunur.

## Diken Kuşatması — özgün yerel içerik, 7 Ekim 2026

- Meshler, toon shader, prefablar ve beş sentez ses bu görevde proje için özgün kodla üretildi.
  İnternetten model, VFX, ses örneği, paket veya araç alınmadı; mevcut üçüncü taraf modelden türev yapılmadı.
- Oyun varlıkları: `Assets/Art/LateGame/ThornSiege/`, shader: `Assets/Resources/ThornComicToon.shader`.
- Üretim araçları: mevcut Unity 6000.3.14f1 editörü ve mevcut Python standart kütüphanesi;
  yeni araç/bağımlılık kurulmadı. Üretici kodu `Assets/Editor/ThornArtBuilder.cs`, `Tools/Art/build-thorn-audio.py`.
- Bu özgün varlıklar için harici asset lisansı, üçüncü taraf royalty/ücret, ekran/jenerik kredisi veya
  dağıtımda ayrıca asset lisans metni gerektiren bir kaynak kullanılmadı. Mevcut Unity/URP şartları değiştirilmez.
- Bu kayıt mevcut projenin/Unity lisansının tamamının denetlendiği anlamına gelmez.

## İstilacı Filiz ve olay hedef konturu — özgün yerel içerik, 8 Ekim 2026

- Filiz gövdesi, dört yapraklı ana taç, iki yapraklı yayılma parçaları, darbe/kırılma parçaları ve dört ses,
  bu görevde özgün geometrik üretim ve standart kütüphane ses senteziyle hazırlandı. İnternetten içerik alınmadı.
- Mevcut özgün Diken toprağı, toprak patlaması, toon/ink materyalleri, hazırlık ve kırılma sesleri yeniden kullanılır.
  Yeni kırmızı kontur materyalleri mevcut meshleri paylaşır; dış içerikten türev değildir.
- Dağıtılan varlıklar: `Assets/Art/LateGame/InvasiveSprout/`, `Assets/Art/LateGame/Attention/`.
- Geliştirme kodu: `Assets/Editor/SproutArtBuilder.cs`, `LateGameMeshBuilder.cs`, `LateGameAttentionBuilder.cs`,
  `Tools/Art/build-sprout-audio.py`. Mevcut Unity/Python kullanıldı; Blender veya yeni bağımlılık kurulmadı.
- Bu yeni özgün varlıklar için harici lisans adı/sürümü, ücret/royalty, ekran/jenerik kredi zorunluluğu veya
  dağıtımda üçüncü taraf lisans/telif bildirimi gerektiren kaynak yoktur. Mevcut Unity/URP şartları aynen sürer.


## Aşılı Kabuk — özgün yerel üretim, 8 Ekim 2026

- Kaynak: bu görevde yazılan ShellArtBuilder ve build-shell-audio.py; internetten model, örnek ses, ikon,
  paket veya araç alınmadı. Kabuk düğümleri, menteşeli paneller, üçgen/çift baklava motifleri özgün geometridir.
- Diken'in daha önce özgün üretilmiş toon/ink/kırmızı kontur materyalleri, toprak patlaması, darbe/kırılma
  meshleri ve darbe/kırılma sesleri ortak kullanılır. Bunlar dış içerik türevi değildir.
- Oyunda dağıtılan yeni varlıklar: Assets/Art/LateGame/GraftedShell/. Dört özgün mono ses: Prepare, Choice, Close, Open.
- Geliştirme araçları: mevcut Unity 6000.3.14f1 ve mevcut Python standart kütüphanesi. Yeni bağımlılık kurulmadı.
  Üretici kaynakları Assets/Editor/ShellArtBuilder.cs ve Tools/Art/build-shell-audio.py.
- Harici asset lisansı/sürümü yok; bu varlıklarda üçüncü taraf ücret/royalty, oyun ekranında/jenerikte
  kredi veya dağıtımda ayrıca lisans/telif metni gerektiren kaynak kullanılmadı. Mevcut Unity/URP koşulları korunur.

### Aşılı Kabuk — sıcak tomurcuk / buz kozası revizyonu (2026-10-08)

Kullanıcının konuşmada verdiği tasarım görseli genel sanat yönü referansıdır; PNG oyuna
alınmadı, dokusu/mesh'i çıkarılmadı. Sıcak kabuk tomurcuğu, soğuk kristal koza, kıvrımlı
sarmaşık, yaprak/dal/puf geometrileri proje içindeki ShellArtBuilder C# koduyla oluşturuldu.
Yeni dış varlık, paket veya geliştirme aracı indirilmedi. Mevcut proje üretimi toon materyal,
havuz ve sentez sesleri kullanılır. Bu eklemeler nedeniyle üçüncü taraf ücret/royalty,
oyun içi/jenerik kredi veya dağıtımda yeni lisans/telif metni yükümlülüğü doğmadı.

### Diken / Filiz hücre çevreleri — 2026-10-08
Yeni FieldFootprints meshleri proje içindeki C# builder ile özgün üretildi. Küçük Filiz parçası
önceki proje üretimi SproutPiece üzerinden türetildi; mevcut özgün toon/ink materyalleri kullanılır.
Dış kaynak indirme veya yeni araç/paket kurulumu yok. Ek ücret/royalty, ekran/jenerik kredisi ya da
dağıtımda yeni üçüncü taraf lisans/telif metni yükümlülüğü yok. Ayrıntı: Docs/FieldFootprints/README.md.

## FFmpeg 9.0.2 essentials — jam videosu kurgu aracı, 8 Ekim 2026

- Yalnızca geliştirme aracı; oyunda dağıtılmaz ve depoya girmez. Kullanıcının isteğiyle proje
  dışında, `C:\Users\User\Desktop\JamVideo\tools\ffmpeg-9.0.2-essentials_build\` altında taşınabilir
  olarak durur; sistem PATH'ine eklenmedi.
- Kaynak: <https://www.gyan.dev/ffmpeg/builds/> (ffmpeg.org'un Windows için yönlendirdiği derleme),
  `ffmpeg-9.0.2-essentials_build.zip`, SHA-256
  `60f467265b1e312373dbcd92200c2618a74850f98d3d078e94296bb3fa2047ba` yayınlanan değerle eşleşti.
- Lisans: GNU GPL v3 (`--enable-gpl --enable-version3`); kontrol edilen belge arşivdeki `LICENSE`
  ve <https://ffmpeg.org/legal.html>.
- Kullanım: oynanış kayıtlarını kesme, geçiş, yazı, ses karıştırma ve render. Lisans programı
  kapsar, üretilen videoyu kapsamaz; çıktı ticari kullanılabilir.
- Ücret/royalty yok. Videoda veya oyunda kredi zorunluluğu yok. Program dağıtılmadığı için
  dağıtım paketinde lisans/telif metni taşıma yükümlülüğü doğmaz; FFmpeg oyuna gömülürse GPL
  yükümlülükleri başlar, bu yapılmayacak.
- Kullanıcıya kaynak, lisans ve koşullar 8 Ekim 2026 konuşmasında indirmeden önce bildirildi.

## Jam videosu fon müziği — Wee Free Music, "Free Music Retro Sci-Fi Music", 10 Ekim 2026

- Kullanım: yalnızca jam başvuru videosunun fon müziği. Oyunda dağıtılmaz, depoya girmez;
  dosya `C:\Users\User\Desktop\JamVideo\muzik\` altında durur.
- Kaynak: <https://www.youtube.com/watch?v=I4Coe-ld68U>, kanal Wee Free Music, 156 sn.
  Dosyayı kullanıcı kendisi bir dönüştürme sitesi (notube.net) üzerinden MP3 olarak indirdi;
  192 kbps, SHA-256 `A3D272EC0B03D8A0EF7D00363047381AFC6E5AD896783B196A07E3370D681708`.
- Sayfadaki beyan: YouTube lisans alanı "Creative Commons Atıf" (CC BY 4.0,
  <https://creativecommons.org/licenses/by/4.0/>); açıklamada videolarda ve gelir getiren
  YouTube videolarında ücretsiz kullanılabileceği yazıyor.
- Doğrulanamayan: besteci, parça adı ve asıl kaynak belirtilmemiş; kanal açıklamasındaki
  "hak sahibiyseniz yazın, kaldıralım" notu kanalın hak sahibi olmayabileceğini düşündürüyor.
  Kontrol edilen belge yalnızca video sayfası ve YouTube'un Creative Commons yardım sayfasıdır.
  Lisans bu nedenle kanıtlanmış sayılmaz.
- Karar: Claude lisansı belirsiz bulup kullanmamayı önerdi; kullanıcı 10 Ekim 2026 konuşmasında
  kendisinin kontrol ettiğini belirterek kullanmaya karar verdi.
- Beyana göre ücret/royalty yok. CC BY gereği kredi zorunlu: video açıklamasında parça adı, kanal,
  bağlantı ve lisans yazılır. Dağıtımda ayrıca lisans metni taşınmaz; kredi satırındaki bağlantı yeter.
- Risk: gerçek hak sahibi ortaya çıkarsa videoya telif talebi gelebilir. Deep Jam başvuru
  kılavuzundaki "Telif Hakkı ve Özgünlük Beyanı" geçerli lisans beyanı ister; yanlış beyan
  diskalifiye sebebi sayılır. Bu parça için lisans kanıtı yoktur.

## Jam videosu yazı fontu — Harvest Comic TR, 10 Ekim 2026

- Videodaki başlık ve alt yazılar, projede zaten bulunan `HarvestComicTR-Regular.ttf` ile
  yazıldı (Lilita One türevi, Copyright (c) 2011 Juan Montoreano, SIL OFL 1.1; ayrıntı yukarıdaki
  "Orbit Ink TR / Harvest Comic TR / Lilita One" kaydında). İnternetten yeni font indirilmedi.
- Font dosyası OFL ve NOTICE metinleriyle birlikte `C:\Users\User\Desktop\JamVideo\fontlar\`
  altına kopyalandı; değiştirilmedi. Videoda yazı olarak kullanmak OFL kapsamında serbesttir:
  ücret/royalty yok, kredi zorunluluğu yok; font dosyası videoyla dağıtılmadığı için lisans metni
  taşıma yükümlülüğü doğmaz.

### Gezgin Bereket — 2026-10-08
Krem/şeftali polen çiçekleri, akış ve canlanma meshleri BountyArtBuilder ile proje içinde üretildi.
Arrive/Progress/Bloom sesleri build-bounty-audio.py ile Python standart kütüphanesinde özgün sentezlendi;
örnek ses alınmadı. Önceki özgün ThornToon/ThornInk materyalleri yeniden kullanılır.
Yeni dış içerik, bağımlılık veya geliştirme aracı indirilmedi. Ek ücret/royalty yok; ekran/jenerik kredi
ve dağıtımda yeni üçüncü taraf lisans/telif metni yükümlülüğü yok. Kaynaklar Docs/WanderingBounty/README.md.

### Gezgin Bereket pasif tarama revizyonu — 2026-10-08
BountyAuroraToon.shader ve tarama/aurora meshleri proje içinde özgün kodla üretildi; dış shader, doku,
model veya araç indirilmedi. Çiçeklerde önceki özgün geometri kullanılıyor. Yeni ücret/royalty, ekran/jenerik
kredisi veya dağıtımda üçüncü taraf lisans metni yükümlülüğü yok. Kaynak: Docs/WanderingBounty/README.md.

### Gezgin Bereket — altın perde / robot / geçici bitki rengi (2026-10-08)
Tek 3×3 altın perde, toplama robotu ve ışın geometrisi proje içindeki BountyArtBuilder ile üretildi.
BountyPlantGold.shader özgün ek renk geçişidir; mevcut bitki meshlerini değiştirmeden yeniden çizer.
Üçüncü taraf materyal/shader değiştirilmedi, yeni dış içerik veya araç alınmadı. Ek ücret/royalty,
oyun/jenerik kredisi veya yeni üçüncü taraf lisans metni dağıtım yükümlülüğü yok.

### Anten ailesi — 2026-10-08
- Model, taş/yaprak kaide, bobin/çatal başlık, elektrik parçaları, temas yıldızları ve yerleşim
  işaretleri proje içindeki özgün AntennaArtBuilder C# geometrisiyle üretildi. Kullanıcının
  paylaştığı görsel tasarım yönü olarak incelendi; görselin kendisi oyuna/dokuya eklenmedi.
- Settle/Snap/Line/Circuit sesleri Tools/Art/build-antenna-audio.py ile Python standart
  kütüphanesinde özgün sentezlendi; harici ses örneği kullanılmadı.
- Önceden bu proje için üretilen ThornToon/ThornInk ortak materyalleri ve mevcut havuzlar
  yeniden kullanılır. Yeni shader, paket, eklenti veya geliştirme aracı indirilmedi/kurulmadı.
- Yeni dış içerik lisansı yok; ek ücret/royalty yok; yeni ekran/jenerik kredisi veya dağıtım
  paketinde üçüncü taraf lisans/telif metni taşıma yükümlülüğü yok. Mevcut projenin önceki
  üçüncü taraf yükümlülükleri değişmez. Ayrıntı: Docs/AntennaFamily/README.md.


### Hilal ailesi — 2026-10-09
Cyan kesici yüzey, koyu kontur, kısa iz, sıcak ters hilal ve temas parçaları özgün
MoonArtBuilder geometrisidir. Kullanıcının görseli sanat yönü için incelendi; görselin
kendisi doku/oyun varlığı olarak alınmadı. Launch/Grow/Return sesleri build-moon-audio.py
ile Python standart kütüphanesinde özgün sentezlendi; dış ses örneği alınmadı.
Projenin özgün ThornToon/ThornInk materyalleri tekrar kullanıldı. Yeni harici içerik,
paket, shader veya geliştirme aracı kurulmadı. Ek ücret/royalty, ekran/jenerik kredisi
ve yeni üçüncü taraf lisans/telif metni dağıtım yükümlülüğü yok. Önceki üçüncü taraf
koşulları değişmez. Kaynaklar ve doğrulama: Docs/CrescentFamily/README.md.

### Kritik Ark — 2026-10-12
Proje için özgün üretilmiş AntennaSnap/ContactDouble ve ThornToon yeniden kullanıldı
(kaynak: AntennaArtBuilder ve yukarıdaki Anten ailesi kaydı). Yeni CritArcClick.wav,
Tools/Art/build-crit-arc-audio.py ile harici örnek olmadan özgün sentezlendi. Yeni dış
varlık/araç/paket yok. Ek ücret/royalty, ekran/jenerik kredi zorunluluğu veya yeni üçüncü
taraf lisans/telif metni dağıtma zorunluluğu yok. Önceki yükümlülükler değişmez.

### Taşan Hasar — 2026-10-12
Özgün OverflowShard, üç kırıntı ve OverflowFup.wav proje içinde üretildi; ses Python
standart kütüphanesiyle sentezdir, harici örnek yok. Önceden proje için üretilen
ContactDouble yıldız mesh’i ve ThornToon/ThornInk yeniden kullanıldı (Anten ailesi kaydı).
Yeni dış varlık/araç/paket yok. Ek ücret/royalty, ekran/jenerik kredi zorunluluğu veya yeni
üçüncü taraf lisans/telif metni dağıtma zorunluluğu yok. Mevcut yükümlülükler korunur.

### Hasat Yankısı — 2026-10-12
EchoPreparation/EchoImpact geometrisi ve EchoTok.wav proje içinde özgün üretildi; ses
Python standart kütüphanesiyle sentezdir, dış örnek yok. Önceden proje için üretilen
ThornToon/ThornInk ve ortak geometri/parça altyapısı yeniden kullanıldı. Kritik Ark ve
Taşan Hasar varlıkları değiştirilmedi. Yeni dış içerik/araç/paket yok: ek ücret/royalty,
ekran/jenerik kredi zorunluluğu veya yeni üçüncü taraf lisans/telif metni dağıtım
zorunluluğu doğmaz. Önceki üçüncü taraf yükümlülükleri korunur.

### Nadir Reaktör — 2026-10-12
ReactorCore/ReactorOpening ve ReactorCharge.wav proje içinde özgün üretildi; ses Python
standart kütüphanesiyle sentezdir, harici örnek yok. Önceden proje için üretilen ThornToon /
ThornInk, ortak mesh üretimi ve parça hareketi yeniden kullanıldı. Yeni dış içerik/araç/paket
yok. Ek ücret/royalty, ekran/jenerik kredisi veya yeni üçüncü taraf lisans/telif metni dağıtımı
zorunluluğu doğmaz. Mevcut üçüncü taraf yükümlülükleri korunur.

### Açgözlü Hasat — 2026-10-12
GreedTeeth mesh/prefab ve GreedReady/GreedSpent.wav proje içinde özgün üretildi.
Sesler Tools/Art/build-greed-audio.py ile Python standart kütüphanesinde, dış örneksiz
sentezlendi. Mevcut özgün ThornToon, mesh yazarı, havuz ve merkezi ses altyapısı paylaşıldı.
Yeni üçüncü taraf içerik/araç/paket yok. Ek ücret/royalty, oyun ekranında veya jenerikte
kredi ve yeni üçüncü taraf lisans/telif metni dağıtımı zorunluluğu doğmaz. Önceki
üçüncü taraf yükümlülükleri korunur. Araçlar Tools altında, dağıtılan varlıklar Assets altında.

### Kritik Patlama — 2026-10-12
CritBurstImpact yıldız/çekirdek/parça meshleri ve CritBurstThump.wav özgün üretildi.
Mevcut proje için özgün ThornToon ve mesh/parça/havuz altyapısı yeniden kullanıldı.
Ses Tools/Art/build-crit-burst-audio.py ile Python standart kütüphanesinde dış örneksiz
sentezdir. Yeni üçüncü taraf içerik, araç veya paket yok. Ek ücret/royalty, ekran/jenerik
kredi veya yeni üçüncü taraf lisans/telif metni dağıtımı zorunluluğu doğmaz. Önceki lisans
koşulları korunur. Tools geliştirme üreticileri, Assets oyunda kullanılan varlıklardır.

### Aşırı Yükleme — 2026-10-12
OverloadCharge/OverloadRelease prefabları, üç ortak mesh ve iki kısa mono ses proje içinde
özgün üretildi. Sesler Tools/Art/build-overload-audio.py ile Python standart kütüphanesinde
dış örneksiz sentezdir. Önceden proje için özgün ThornToon ve mesh/parça/havuz altyapısı
paylaşıldı. Yeni dış içerik, araç veya paket yok: ek ücret/royalty, ekran/jenerik kredisi
ya da yeni üçüncü taraf lisans/telif metni dağıtımı zorunluluğu doğmaz. Önceki koşullar
korunur. Tools geliştirme üreticileri; Assets oyunda dağıtılan varlıklardır.

## Blender — Comic Black Hole öğrenme örneği (15 Ekim 2026)

- Kategori: mevcut yerel geliştirme aracı; yeni paket veya eklenti kurulmadı.
- Araç: Blender 5.2.2 LTS, mevcut Steam kurulumu; resmî kaynak https://www.blender.org/.
- Kontrol edilen belgeler: kurulumdaki copyright.txt ve license/spdx/GPL-3.0-or-later.txt; çıktıların durumu için https://www.blender.org/about/license/.
- Lisans: ana bildirim GPL-2.0-or-later; dağıtım GPL-3.0-or-later uyumlu bileşenler içerir. Blender yazılımını yeniden dağıtmak ayrı GPL yükümlülüklerine tabidir; burada yazılım dağıtılmıyor.
- Kullanım: özgün mesh ve animasyon üretimi, .blend kaynak dosyası ve örnek render. Haricî model, font, doku, ses veya eklenti kullanılmadı.
- Ücret/royalty: üretilen özgün içerik için yok. Oyun ekranında/jenerikte Blender kredisi: zorunlu değil. Oyun dağıtımına sırf Blender çıktısı kullanımı nedeniyle Blender lisans/telif metni ekleme: zorunlu değil. Oyun kaynak kodunu açma şartı doğmaz.
- Bu içerik üretiminden önce kullanıcıya konuşmada lisans bildirimi yapıldı.
- Dosyalar: Tools/Art/ComicBlackHole/build_black_hole.py, Docs/ComicBlackHole/.

### Comic meteor örneği — 15 Ekim 2026

- Yukarıdaki mevcut Blender 5.2.2 LTS geliştirme aracı ve aynı çıktı lisans koşulları geçerlidir.
- Özgün geometri ve anahtar kare animasyonu: Tools/Art/ComicBlackHole/build_comic_meteor.py; çıktı Docs/ComicMeteor/ComicMeteor.blend.
- Yeni dış kaynak, paket, eklenti, ses, font veya doku alınmadı. Blender oyunla dağıtılmıyor.
- Özgün çıktılar için ücret/royalty yok; oyun ekranında/jenerikte Blender kredisi yok; yalnız çıktı kullanımı nedeniyle dağıtımda Blender lisans metni zorunluluğu yok.

## nene — Boss Battle #3 V1 (17 Ekim 2026)

- Kategori: oyunda dağıtılan müzik; yeni geliştirme aracı veya paket eklenmedi.
- Eser/sürüm: Boss Battle #3 [8-bit re-upload], V1 WAV; yayımlayan nene, 16 Mayıs 2018.
- Kaynak: https://opengameart.org/content/boss-battle-3-8-bit-re-upload
- Kontrol edilen belgeler: kaynak sayfasının CC0 lisans alanı ve https://creativecommons.org/publicdomain/zero/1.0/legalcode (17 Ekim 2026).
- Lisans: CC0 1.0 Universal. Ticari kullanım, değiştirme, oyuna gömme ve dağıtım serbest.
- Ücret/royalty: yok. Oyun ekranında veya jenerikte kredi zorunluluğu: yok.
- Dağıtımda lisans/telif metni bulundurma zorunluluğu: yok. Kaynak paylaşımı veya yeniden adlandırma yükümlülüğü yok.
- CC0 marka/patent haklarını kapsamaz ve garanti vermez; kaynakta bu parçaya özel ek kullanım koşulu belirtilmiyor.
- Kullanım: aktif round müzik havuzunun ilk ve şimdilik tek parçası; tüm aşamalarda loop.
- Kullanıcıya kaynağı, lisans sürümü ve koşullar dosya kopyalanmadan önce konuşmada açıklandı.
- Kullanıcının sağladığı yerel dosya: C:/Users/User/Downloads/Boss Battle #3 V1.wav.
- Hedef: Assets/Resources/Music/RoundMusic.wav. WAV değiştirilmedi; Unity build/import sırasında Vorbis'e kodlar.
- Kaynak ve hedef SHA-256: 34406888886469E6012330E1C496D4818A2EB9BE131CBBD22958CCC85CC8A661.

## Cozy Farm SFX — Bramble & Byte (17 Ekim 2026)

- Kategori: oyunda dağıtılan dört ses; geliştirme bağımlılığı eklenmedi.
- Kaynak: https://aquumgifts.itch.io/cozy-farm-sfx ; kullanıcıdaki cozy-farm-sfx indirmesi, sürüm numarası belirtilmemiş.
- Kontrol edilen belge: C:/Users/User/Desktop/sesler/cozy-farm-sfx/LICENSE.txt ve resmî https://creativecommons.org/licenses/by/4.0/legalcode.
- Lisans: CC BY 4.0 International. Ücretsiz ticari kullanım, değişiklik ve oyuna gömülü dağıtım serbest; lisans ücreti/royalty yok.
- Atıf zorunlu; özellikle oyun ekranı/jenerik şartı yok. Uygun dağıtım kredisi içinde üretici, kaynak, lisans bağlantısı ve değişiklik bildirimi sağlanır. Tam lisans metni yerine URI yeterlidir; verilen LICENSE.txt ayrıca korunur.
- Dağıtılan kayıtlar: Assets/StreamingAssets/ThirdParty/CozyFarm/LICENSE.txt ve CREDITS.txt. Oyun kaynak kodunu paylaşma/ad değiştirme şartı yok; lisanslı içeriğin haklarını kısıtlayan ek koşul/DRM uygulanmamalıdır.
- Kullanımlar: place-item.wav = saksı inişi; bush-rustle.wav = bitki hasarı; ui-error.wav = geçersiz yerleştirme; ui-back.wav = yerleştirmeyi iptal.
- Hedef: Assets/Audio/CozyFarm/. Orijinal WAV değişmedi; ses seviyesi oynatmada ayarlanır ve oyun aksiyonlarıyla senkronize edilir; Unity platform kodlaması yapabilir.
- Masaüstündeki dört WAV ile lisanslı indirmedeki sfx dosyalarının SHA-256 eşitliği doğrulandı.
- place-item: 12E3AC609354B5E0631BCC31D93062F76C2F58E2DD640F5F0411D53F4D627FC6
- bush-rustle: 667A8835E88CC3AD2D3A6C21D0B004B76FC29E28841081025C1B6EBFAA2C8D18
- ui-error: 6DC16242FDF9E0BEA09E06355820974DA00AE20C343E7AEB8C4AAC8A873E7196
- ui-back: CA5C1A7665946BA76399D66ED62BE9093629645C7EE6EE1EB9AB25ED3FEF175B
- Kullanıcıya lisans ve ayrı ücret/kredi/dağıtım yükümlülükleri kopyalamadan önce konuşmada bildirildi.
# Unity Pipeline bağlantısı — 2026-10-17

- Amaç: geliştirme aracı; açık Unity Editor'ı resmî CLI / MCP üzerinden yönetmek.
- Kaynak: https://packages.unity.com/com.unity.pipeline — `com.unity.pipeline` **0.8.0-exp.1**, Unity Technologies.
- Kontrol edilen belgeler: sürüm tarball'ındaki `LICENSE.md`, `Third Party Notices.md`, `package.json`; https://unity.com/legal/terms-of-service (30 Haziran 2026), https://unity.com/features/ai.
- Lisans: **Unity Terms of Service**; MIT değildir. Mevcut geçerli Unity lisansı ve ilgili koşullar geçerlidir. CLI/MCP ücretsizdir; ayrı kullanım ücreti/royalty ve bu araç için ekran/jenerik kredisi yoktur. Kaynak paylaşma yükümlülüğü getirmez. Deneysel sürümdür.
- Paket içi Roslyn Common/CSharp 3.11.0, System.Collections.Immutable / System.Reflection.Metadata 10.0.1 ve Unsafe 6.1.2: **MIT**. Unity tarafından `UnityPipeline.` ad alanı/assembly önekiyle değiştirilmiş; değişiklik tarafımızdan yapılmadı. Dağıtılan kopyalarda telif/izin metinleri korunur.
- Yeni bağımlılık `com.unity.nuget.newtonsoft-json` **3.0.2**: Unity Companion License (resmî güncel metin **v1.4**, https://unity.com/legal/licenses/unity-companion-license); içerdiği Newtonsoft/Unity uyarlamaları MIT. Geçerli Unity lisansıyla ticari Unity projesinde ücretsiz/royalty-free kullanım; ekran/jenerik kredisi yok; dağıtılan bileşenlerin lisans ve telif metinleri korunmalı. Unity motoru lisansını değiştirmez.
- Diğer bağımlılıklar projede zaten mevcut: Test Framework, Mono.Cecil ve Unity engine modules.
- Geliştirme aracı kaydı ile oyunda dağıtılan varlıklar ayrıdır: Pipeline bu projeye Editor otomasyonu amacıyla eklendi; runtime bileşenleri bulunabildiği için üçüncü taraf bildirimleri `Assets/StreamingAssets/ThirdParty/UnityPipeline/` altında dağıtıma taşınır. Paket lisans kopyası `Docs/Licenses/UnityPipeline/` altındadır.
- Kullanıcıya kurulumdan önce konuşmada kaynak/sürüm, lisans, ücret, kredi ve dağıtım yükümlülükleri bildirildi. Mevcut Unity CLI **1.0.0-beta.13** güncel olarak doğrulandı; CLI yeniden kurulmadı.

# Kullanıcının AI ile ürettiği bitki hasar sesi — 2026-10-17

- `plant-thwack-v6.wav`: kullanıcı dosyayı sağladı ve konuşmada AI ile ürettiklerini doğruladı. Üretim hizmeti/lisans sürümü belirtilmedi; üçüncü taraf ses paketine aitmiş veya CC0/MIT lisanslıymış gibi etiketlenmedi.
- Kaynak: `C:/Users/User/Downloads/plant-thwack-v6.wav`; proje kopyası: `Assets/Audio/Generated/plant-thwack-v6.wav`.
- SHA-256: `E7096EBA67469A2F359009FD22F287485E2BC5A65F38289A044F08549ADD7DF2`.
- WAV değiştirilmeden kopyalandı. GameScene SoundManager PlantDamage klibi olarak bush-rustle yerine atandı; volume 0.3, pitch 1 korundu. Cozy Farm lisansı bu dosyaya uygulanmaz; diğer Cozy Farm sesleri için mevcut bildirimler korunur.

# Kullanıcının AI ile ürettiği bitki hasar sesi v7 — 2026-10-17

- `cartoon-roguelike-hit-v7.wav`: kullanıcı dosyayı sağladı ve AI ile kendilerinin ürettiğini doğruladı. Üretim hizmeti/lisans sürümü belirtilmedi; CC0/MIT veya Cozy Farm lisansı atfedilmedi.
- Kaynak: `C:/Users/User/Downloads/cartoon-roguelike-hit-v7.wav`; proje kopyası: `Assets/Audio/Generated/cartoon-roguelike-hit-v7.wav`.
- SHA-256: `5530E342DB82B2F80435D8B1D08B7A18785AF182668712CC979259B598047EF0`.
- Dosya değiştirilmeden kopyalandı. GameScene SoundManager PlantDamage ataması v6 yerine v7 olarak Unity CLI ile kaydedildi; volume 0.3, pitch 1 korundu.


## CartoonVFX9x — Comic Explosion Effect / Battle_Effect_White (22 Ekim 2026)
- Oyunda dağıtılan mevcut üçüncü taraf varlık; yeni indirme yok. Kaynak: https://assetstore.unity.com/packages/vfx/particles/fire-explosions/comic-explosion-effect-317348
- Resmî sürüm: 1.0 (22 Nisan 2025); yerel prefab: Assets/3D Assets/CartoonVFX9x/Comic_FX/Prefabs/Battle_Effect_White.prefab. Yerel paket sürüm etiketi yok; mağaza yalnız 1.0 gösteriyor.
- Lisans: Standard Unity Asset Store EULA, https://unity.com/legal/as-terms (22 Ekim 2026 kontrolü), Appendix 1, 2.2–2.3. Yerel Readme/Readme.pdf incelendi; ek lisans koşulu içermiyor.
- Kullanım: Artçı Patlama'nın ikinci darbesinde, daha küçük ölçekle ve mevcut sınırlı VFXPool üzerinden. Kaynak prefab değiştirilmez; özgün üretim olarak sunulmaz.
- Ücret/royalty: mağazada FREE; oyunun satışına bağlı royalty yok. Ticari oyuna gömülü dağıtım ve değişiklik izinli; bağımsız asset/kaynak yeniden dağıtımı izinli değil.
- Ekran/jenerik kredisi: ayrıca zorunluluk belirtilmiyor. Dağıtım paketine ayrı EULA/telif metni ekleme yükümlülüğü belirtilmiyor; var olan kaynak bildirimleri korunur. Kaynak kod paylaşma yükümlülüğü yok.
- Mağaza Extension Asset etiketi taşıyor: ilgili koltuk/iki bilgisayar sınırı ve yüklenicilerin kendi lisansı koşulu dikkate alınmalı; yalnız test/build makineleri istisnası var. Yeni lisans satın alınmadı.

## Hasat Yankısı kuzey ışığı meteoru — özgün içerik, Blender ile (23 Ekim 2026)

- Oyunda dağıtılan varlıklar: `Assets/Art/LateGame/AuroraMeteor/` (22 ağ), `Assets/Resources/AuroraMeteorArt.asset`.
- Üretim: Blender 5.2 LTS (mevcut Steam kurulumu; lisans kaydı yukarıdaki Blender bölümünde) komut satırından Python ile:
  `Tools/Art/AuroraMeteor/build_aurora_meteor.py` (tasarım ve önizleme), `export_aurora_meteor.py` (dışa aktarma),
  `Tools/Verification/Editor/AuroraMeteorArtBuilder.cs` (Unity ağları). Önizlemeler: `Docs/AuroraMeteor/`.
- Bütün geometri ve renkler bu görev için özgün üretildi. Dış model, doku, eklenti, MCP sunucusu veya paket kullanılmadı.
- Blender çıktıları kullanıcınındır; Blender yazılımı dağıtılmıyor. Ücret veya royalty yok, oyunda kredi zorunluluğu yok,
  dağıtım paketine lisans metni gerekmiyor.
- Kullanılan proje malzemeleri: `ThornToon.mat` / `ThornInk.mat` (mevcut özgün) ve `Resources/ParticleVertexColor` shader'ı.

## Açgözlü Hasat “aç ağız” örneği — özgün içerik, Blender ile (24 Ekim 2026)

- Oyunda dağıtılan varlıklar (24 Ekim 2026'dan beri): `Assets/Art/LateGame/GreedJaw/` (14 ağ + `GreedJawInk.mat`),
  `Assets/Resources/GreedJawArt.asset`. Ağlar `Tools/Art/GreedJaw/export_greed_jaw.py` → `Tools/Verification/Editor/GreedJawArtBuilder.cs`
  ile üretildi; malzeme mevcut özgün `ThornComicToon` shader'ını kullanır. Önizlemeler `Docs/GreedJaw/`.
- Üretim: Blender 5.2 LTS (mevcut kurulum; lisans kaydı yukarıdaki Blender bölümünde), `Tools/Art/GreedJaw/build_greed_jaw.py`.
  Çıktılar `Docs/GreedJaw/`; MP4/GIF dönüşümü mevcut FFmpeg geliştirme aracıyla (yeni kurulum yok).
- Geometri, renkler ve animasyon bu görev için özgün üretildi; dış model, doku, font dosyası, eklenti veya paket kullanılmadı
  (önizleme etiketleri Blender'ın yerleşik yazı tipiyle yalnız videoya yazıldı, oyuna girmez).
- Ücret/royalty yok, oyunda kredi zorunluluğu yok, dağıtım paketine lisans metni gerekmiyor.

## Diken Kuşatması çıkış patlaması — özgün içerik, Blender ile (24 Ekim 2026)

- Oyunda dağıtılan varlıklar (24 Ekim 2026'dan beri): `Assets/Art/LateGame/ThornBurst/` (10 ağ), `Assets/Resources/ThornBurstArt.asset`.
  Üretim: Blender 5.2 LTS (mevcut kurulum; lisans kaydı yukarıda), `Tools/Art/ThornBurst/build_thorn_burst.py` → `export_thorn_burst.py`
  → `Tools/Verification/Editor/ThornBurstArtBuilder.cs`; önizlemeler `Docs/ThornBurst/`, MP4/GIF mevcut FFmpeg ile.
- Geometri, renkler ve animasyon özgün; dış model, doku, font, eklenti veya paket yok. Ücret/royalty yok, kredi zorunluluğu yok,
  dağıtım paketine lisans metni gerekmiyor.

## İstilacı Filiz kişiliği — özgün içerik, Blender ile (24 Ekim 2026)

- Oyunda dağıtılan varlıklar (25 Ekim 2026'dan beri): `Assets/Art/LateGame/SproutBurst/` (61 ağ), `Assets/Resources/SproutBurstArt.asset`.
  Üretim: Blender 5.2 LTS (mevcut kurulum; lisans kaydı yukarıda), `Tools/Art/SproutBurst/build_sprout_burst.py` → `export_sprout_burst.py`
  → `Tools/Verification/Editor/SproutBurstArtBuilder.cs`; önizlemeler `Docs/SproutBurst/`, MP4/GIF mevcut FFmpeg ile.
- Geometri, renkler ve animasyon özgün; dış model, doku, font, eklenti veya paket yok. Ücret/royalty yok, kredi zorunluluğu yok,
  dağıtım paketine lisans metni gerekmiyor.

## Aşılı Kabuk kişiliği — özgün içerik, Blender ile (25 Ekim 2026)

- Oyunda dağıtılan varlıklar (25 Ekim 2026'dan beri): `Assets/Art/LateGame/ShellBurst/` (66 ağ), `Assets/Resources/ShellBurstArt.asset`.
  Üretim: Blender 5.2 LTS (mevcut kurulum), `Tools/Art/ShellBurst/build_shell_burst.py` → `export_shell_burst.py`
  → `Tools/Verification/Editor/ShellBurstArtBuilder.cs`; önizlemeler `Docs/ShellBurst/`, MP4/GIF mevcut FFmpeg ile.
  Diken çalışmasının özgün toon yardımcıları yeniden kullanılır.
- Aynı gün oyundaki Kabuk B rengi maviden mora çevrildi: `Assets/Editor/ShellArtBuilder.cs` (proje içi özgün builder) ile
  yeniden üretilen B ağları `Assets/Art/LateGame/GraftedShell/` altında; dış kaynak yok.
- Geometri, renkler ve animasyon özgün; dış model, doku, font, eklenti veya paket yok. Ücret/royalty yok, kredi zorunluluğu yok,
  dağıtım paketine lisans metni gerekmiyor.

## Skill Icons — kullanıcı onaylı AI ikonları (12 Kasım 2026)

- Kaynak: Bu konuşmada yerleşik OpenAI image_gen ile üretilen 19 ikon; kullanıcı üretim setini onaylayıp Assets/Art/SkillIcons/ klasörüne taşınmasını istedi.
- Dosyalar: attack, speed, area, critical, spawn, rare, gold, iron, stone, xp, score, grid, planter, cards, explosion, duplicate, tornado, scythe, electric (.png).
- Üretim istemleri ve kaynaklar: output/SkillIcons-20261112/prompts.json; onay görünümü: output/SkillIcons-20261112/Review.png. Arşiv: output/SkillIcons-20261112.zip.
- İşlem: Saydam 512×512 teslim PNG'leri onay setinden değiştirilmeden taşındı; 19 SHA-256 değeri manifest ile karşılaştırıldı. Stil referansı bu konuşmada üretilen comic UI kitidir. HUD ikon pikselleri kopyalanmadı.
- Yeni üçüncü taraf görsel, font, paket veya araç indirilmedi. Bu kayıt özgün üretim kaydıdır; yeni üçüncü taraf lisansı beyanı değildir. Mevcut Comic Paper UI kaydındaki OpenAI çıktı koşulları kaynak bağlamıdır.
- Durum: Varlıklar Assets altında hazır; sahneye, prefab'a veya skill verilerine bağlanmadı. Unity import ayarları ve Edit/Play görünümü bu dosya taşıma görevinde değiştirilmedi/doğrulanmadı.

## Bungee Regular — Steam kapsül taslakları (13 Kasım 2026)

- İkinci taslak: `output/SteamCapsules-20261113-v2/`. Aynı mevcut Bungee ile E/G konturlarına özel kırıklar işlendi; font yazılımı değiştirilmedi. Üç yeni yazısız hasat çizimi yerleşik image_gen ile üretildi, küçük kapsülün önceki yazısız kaynağı korundu. Yeni dış kaynak veya bağımlılık yok; aşağıdaki lisans koşulları aynen geçerlidir.
- Mevcut Assets/Art/UI/ComicToon/Fonts/Bungee-Regular.ttf dosyası kullanıldı; tema displayFont referansı ve TMP kaynak font adı doğrulandı. Yeni indirme veya font değişikliği yok.
- Amaç: output/SteamCapsules-20261113/ altındaki dört mağaza kapsül taslağına gerçek ERIGONE yazısı yerleştirme. Kullanıcı açıkça proje fontunu istedi. Çizimler kullanıcının kendi ERIGONE bannerından yerleşik image_gen ile türetildi; diğer oyunların görselleri yalnız araştırıldı ve tasarıma kopyalanmadı.
- Kaynak: Google Fonts resmî ofl/bungee dizini (mevcut kayıttaki kaynak). Lisans: SIL OFL 1.1. Kontrol edilen belge: Assets/Art/UI/ComicToon/Fonts/Bungee-OFL.txt (13 Kasım 2026).
- Ücret/royalty: yok. Oyun ekranı veya jenerikte kredi: zorunlu değil. Yalnız raster PNG çıktıları için lisans/telif metni dağıtma: zorunlu değil. Font yazılımı dağıtılırsa telif ve OFL metni korunur. Paket font binary dosyası içermez.
- Kullanıcıya kullanım öncesinde bu koşullar konuşmada bildirildi. Üretim aracı mevcut Windows System.Drawing; yeni bağımlılık kurulmadı.
- Durum: yalnız mağaza görsel taslakları ve tasarım incelemesi; Steam'e yüklenmedi ve oyuna eklenmedi. Tasarım kullanıcı onayı bekliyor.

## Lilita One — küçük Steam kapsülü v3 (13 Kasım 2026)

- Kullanım: `output/SteamSmall-20261113-v3/` içindeki 462×174 ve 1848×696 kapsül yazısı. Kullanıcı UI temasına daha yakın font ve orijinal açıdaki görünür zemini istedi.
- Kaynak: projede mevcut `Assets/Art/UI/ComicToon/Fonts/LilitaOne-Regular.ttf`; ComicUITheme.headingFont bu ailenin TMP varlığına bağlıdır. Yeni indirme yok. Özgün tasarım: Juan Montoreano, 2011; saklı ad Lilita.
- Kontrol edilen belge: aynı klasördeki `LilitaOne-OFL.txt`. Lisans SIL OFL 1.1. Ticari kullanımda ücret/royalty yok; ekran/jenerikte kredi zorunlu değil. Yalnız PNG çıktısında OFL/telif dosyası dağıtılması gerekmiyor. Font yazılımı dağıtılırsa telif ve OFL metni korunmalı; türev fontun adı saklı ad koşuluna uymalı ve OFL korunmalıdır. Font tek başına satılamaz. Bu işte font yazılımı değiştirilmedi ve teslim klasörüne konmadı.
- Kullanıcıya koşullar kullanım öncesi konuşmada bildirildi. Çizim, kullanıcının referanslarıyla yerleşik image_gen üzerinden uyarlandı; gerçek font System.Drawing ile dizildi. Tam istem ve yerleşim `design.json` içinde. Başka oyun görselleri kullanılmadı. Unity ve Steam entegrasyonu yapılmadı.
