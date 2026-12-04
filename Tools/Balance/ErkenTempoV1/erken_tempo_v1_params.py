# Run50_ErkenTempoV1 (Erken Tempo V1 denemesi, Aralık 2026) — TEK düzenleme kaynağı. Üretici: make_erken_tempo_v1.py.
# Güncel profil (Run50_GecOyunV1) ve denge seti (RunBalance_AlphaDengeV1) DEĞİŞMEZ: burada yazılanlar yalnız kopyalara uygulanır.
# Kaynak: reports/Erken oyun tempo hissi.md ("Bizim oyuna uygulama", kollar 1–6). Sayılar bot ölçümüyle seçildi; ölçüm ve
# gerekçe Docs/ErkenTempoV1.md'de. Kullanıcı Play testi yapılmadı.

DISPLAY_NAME = 'Run50 Erken Tempo V1 · 50 round'

# Kol 2 · kısa açılış: (bu round'dan itibaren, saniye). R1–R5 30/35/40/45/45; R6'dan sonrası güncel profille aynı.
# Alt sınır RoundDurations.MinSeconds = 30 sn (değişmedi). Kısalan 30 sn sonraki round'lara eklenmedi (R6+ birebir aynı kalsın).
ROUND_DURATIONS = [(1, 30), (2, 35), (3, 40), (4, 45), (6, 55), (11, 65)]

# Başlangıç altını (güncel profil: 80).
STARTING_GOLD = 80

# Kol 1 · arz (güç nötr): round -> (üretim hızı çarpanı, hasat değeri çarpanı). Tabloda olmayan round x1 / x1.
# Hasat değeri kaynak, Harvest Score ve XP'ye birlikte uygulanır (kesirli kalan taşınır): round geliri güncel profile yakın kalsın.
SUPPORT = {
    1: (2.2, 0.70),
    2: (2.0, 0.64),
    3: (1.8, 0.55),
    4: (1.6, 0.63),
    5: (1.45, 0.76),
    6: (1.3, 0.9),
    7: (1.2, 0.88),
    8: (1.1, 0.95),
    9: (1.05, 0.97),
}

# Kol 1 · küçük bitki: erken can eğrisi çapaları (round, Common canı). R1–R10 burada; R15 ve sonrası güncel profilin eğrisiyle aynı
# (kopyalanır, burada yazılmaz). Güncel profil: R1 20, R5 25, R10 31.
HP_EARLY = [(1, 9), (2, 10), (3, 13), (4, 17), (5, 21), (6, 23), (7, 25), (8, 27), (9, 29), (10, 31)]

# Kol 3 · ilk karar: XP tablosunun ilk iki level maliyeti. Toplam güncel profildekiyle (390 + 410 = 800) aynı: ilk level öne gelir,
# ikinci level aynı XP'de kalır, sonraki bütün level'lar ve run'daki level sayısı değişmez.
FIRST_LEVELS = [150, 650]

# Kol 5 · bereket anı: bu round'da, round başından bu kadar oyun saniyesi sonra boş üretim noktaları birlikte filizlenir (0: kapalı).
BOUNTY = {'round': 2, 'second': 12.0}

# Kol 4 · vuruş ritmi (aynı saniyelik hasar). Profilde kapalı; D varyantında ölçümle açılır.
RHYTHM = {'enabled': False, 'stat': 3.0, 'start': 1.5, 'late': 0.9}

# Kol 6 · olgunluk kıpırdaması (yalnız görsel; PlantRipeWiggleSO alanları).
WIGGLE = {
    'startDelay': 0.8,
    'rampSeconds': 2.5,
    'maxAngle': 9.0,
    'burstPeriod': 1.3,
    'burstDuration': 0.42,
    'burstFrequency': 7.0,
    'squash': 0.045,
    'phaseSpread': 0.85,
}
# Inspector önizlemesinde gösterilen bitki (yalnız editör): Common bitki prefab'ı (Assets/ yoluyla). None: önizleme kendisi seçer.
WIGGLE_PREVIEW_PLANT = None
