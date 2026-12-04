# Run50_ErkenTempoV1 üreticisi (Erken Tempo V1 denemesi, Aralık 2026). Sayılar erken_tempo_v1_params.py içinde.
# Yazdıkları (hepsi YENİ dosya; güncel profil ve denge seti değişmez):
#   - RunProfiles/Run50_ErkenTempoV1.asset                     profil: Run50_GecOyunV1'in kopyası; süre tablosu, başlangıç altını,
#                                                                denge seti ve ad farklı
#   - Balance/ErkenTempoV1/RunBalance_ErkenTempoV1.asset       denge seti: RunBalance_AlphaDengeV1'in kopyası; can eğrisi, XP tablosu
#                                                                ve erken tempo verisi kendi kopyaları
#   - Balance/ErkenTempoV1/PlantHealth_ErkenTempoV1.asset      can eğrisi: Alpha eğrisi, R1–R10 çapaları HP_EARLY
#   - Balance/ErkenTempoV1/Progression_ErkenTempoV1.asset      XP tablosu: Progression_XPV1, ilk iki level FIRST_LEVELS
#   - Balance/ErkenTempoV1/EarlyTempo_ErkenTempoV1.asset       erken tempo: arz tablosu, bereket anı, ritim, kıpırdama bağlantısı
#   - Balance/ErkenTempoV1/PlantRipeWiggle_ErkenTempoV1.asset  olgunluk kıpırdaması ayarı (yalnız görsel)
# Kaynak asset'ler kopyalanır, değiştirilmez. Alpha ve XPV1 kaynakları kendi üreticilerinin manifest'iyle doğrulanır. Geç Oyun V1
# profili kendi manifest'inden zaten ayrılmış durumda (Inspector düzenlemesi, bu işten önce): o yüzden güncel asset olduğu gibi
# kopyalanır ve hash'i source_hashes.json'a yazılır; kaynak sonradan değişirse üretim uyarır.
# GUID'ler ad üzerinden sabittir. Üretimden önce manifest kontrolü yapılır (Inspector farkı varsa yazmadan durur).
#   python make_erken_tempo_v1.py --check    → salt okunur kontrol
#   python make_erken_tempo_v1.py            → kontrol, üretim, manifest kaydı
import hashlib, io, json, math, os, re, sys
HERE = os.path.dirname(os.path.abspath(__file__))
DENGE = os.path.abspath(os.path.join(HERE, '..', 'DengeV1'))
for folder in (DENGE, HERE): sys.path.insert(0, folder)
import treelib
from treelib import yaml_str, fmt
import generation_guard
import erken_tempo_v1_params as P

A = os.path.join(treelib.ROOT, 'Assets')
MANIFEST = os.path.join(HERE, 'generated_manifest.json')
SOURCES = os.path.join(HERE, 'source_hashes.json')
OUT = 'ScriptableObjects/Balance/ErkenTempoV1'
PROFILE = 'ScriptableObjects/RunProfiles/Run50_ErkenTempoV1.asset'
BALANCE = OUT + '/RunBalance_ErkenTempoV1.asset'
HEALTH = OUT + '/PlantHealth_ErkenTempoV1.asset'
PROGRESSION = OUT + '/Progression_ErkenTempoV1.asset'
TEMPO = OUT + '/EarlyTempo_ErkenTempoV1.asset'
WIGGLE = OUT + '/PlantRipeWiggle_ErkenTempoV1.asset'
PATTERNS = (OUT + '/*', PROFILE + '*')
BASE_PROFILE = 'ScriptableObjects/RunProfiles/Run50_GecOyunV1.asset'
BASE_BALANCE = 'ScriptableObjects/Balance/AlphaDengeV1/RunBalance_AlphaDengeV1.asset'
BASE_HEALTH = 'ScriptableObjects/Balance/AlphaDengeV1/PlantHealth_AlphaDengeV1.asset'
BASE_PROGRESSION = 'ScriptableObjects/Balance/XPV1/Progression_XPV1.asset'
TEMPO_SCRIPT = 'Scripts/ScriptableObjects/EarlyTempoSO.cs'
WIGGLE_SCRIPT = 'Scripts/ScriptableObjects/PlantRipeWiggleSO.cs'


def read(rel):
    return io.open(os.path.join(A, rel), encoding='utf-8').read().replace('\r\n', '\n')


def number(v):
    return isinstance(v, (int, float)) and not isinstance(v, bool) and not math.isnan(v) and not math.isinf(v)


def validate():
    """Veri düzeltilmez; hatalı parametrede yazmadan durur (oyundaki doğrulamalarla aynı sınırlar)."""
    rows = P.ROUND_DURATIONS
    if not rows or rows[0][0] != 1: raise SystemExit('ROUND_DURATIONS: ilk satır Round 1 olmalı.')
    previous = 0
    for start, seconds in rows:
        if not isinstance(start, int) or start <= previous or start > 50: raise SystemExit('ROUND_DURATIONS: round sırası geçersiz: %r' % (start,))
        if not number(seconds) or not 30 <= seconds <= 120: raise SystemExit('ROUND_DURATIONS: %r sn 30–120 arasında olmalı (RoundDurations).' % (seconds,))
        previous = start
    if not isinstance(P.STARTING_GOLD, int) or P.STARTING_GOLD < 0: raise SystemExit('STARTING_GOLD geçersiz.')
    for round_, (spawn, value) in P.SUPPORT.items():
        if not isinstance(round_, int) or round_ < 1: raise SystemExit('SUPPORT: round geçersiz: %r' % (round_,))
        if not number(spawn) or not 0.05 <= spawn <= 20: raise SystemExit('SUPPORT R%d: üretim hızı 0,05–20 olmalı.' % round_)
        if not number(value) or not 0 <= value <= 20: raise SystemExit('SUPPORT R%d: hasat değeri 0–20 olmalı.' % round_)
    previous = 0
    for round_, health in P.HP_EARLY:
        if not isinstance(round_, int) or round_ <= previous or round_ > 10: raise SystemExit('HP_EARLY: round 1–10, artan sırada olmalı.')
        if not number(health) or health < 1: raise SystemExit('HP_EARLY: can 1 ya da büyük olmalı.')
        previous = round_
    if len(P.FIRST_LEVELS) != 2 or any(not isinstance(x, int) or x < 1 for x in P.FIRST_LEVELS): raise SystemExit('FIRST_LEVELS: iki pozitif tam sayı.')
    if not isinstance(P.BOUNTY['round'], int) or P.BOUNTY['round'] < 0: raise SystemExit('BOUNTY round geçersiz.')
    if not number(P.BOUNTY['second']) or not 0 <= P.BOUNTY['second'] < 120: raise SystemExit('BOUNTY saniyesi geçersiz.')
    R = P.RHYTHM
    if not (0 < R['late'] <= R['start'] and R['late'] < R['stat']): raise SystemExit('RHYTHM: geç aralık < stat, geç aralık <= başlangıç olmalı.')
    for key, value in P.WIGGLE.items():
        if not number(value) or value < 0: raise SystemExit('WIGGLE.%s geçersiz.' % key)


validate()
if os.path.exists(MANIFEST) or generation_guard.snapshot(A, PATTERNS):
    generation_guard.verify(A, MANIFEST, PATTERNS, 'erken_tempo_v1_params.py')
if '--check' in sys.argv:
    print('Generated files match the reviewed manifest; no files written.')
    sys.exit(0)

# Kopyalanan Alpha / XPV1 asset'leri kendi üreticilerinin incelenmiş hâlinde olmalı.
for manifest_dir, rels in (('AlphaDengeV1', (BASE_BALANCE, BASE_HEALTH)), ('XPV1', (BASE_PROGRESSION,))):
    expected = json.load(io.open(os.path.join(HERE, '..', manifest_dir, 'generated_manifest.json'), encoding='utf-8'))
    for rel in rels:
        if generation_guard.snapshot(A, (rel,)).get(rel) != expected.get(rel):
            raise SystemExit('Kopyalanacak veri kendi üreticisinin dışında değişmiş; dosya yazılmadı: ' + rel)
# Geç Oyun V1 profili: güncel hâli kopyalanır; son üretimden beri değiştiyse uyarı (kopya yine güncel hâlden yapılır).
sources = generation_guard.snapshot(A, (BASE_PROFILE,))
if os.path.exists(SOURCES):
    before = json.load(io.open(SOURCES, encoding='utf-8'))
    if before.get(BASE_PROFILE) != sources.get(BASE_PROFILE):
        print('UYARI: Run50_GecOyunV1.asset son uretimden beri degismis; kopya guncel halinden yapildi.')

written = set()


def guid_for(key):
    return hashlib.md5(('ClickerGame/ErkenTempoV1/' + key).encode('utf-8')).hexdigest()


def guid_of(rel):
    for line in io.open(os.path.join(A, rel + '.meta'), encoding='utf-8'):
        if line.startswith('guid:'): return line.split()[1]
    raise Exception(rel)


def ensure_folder(rel):
    path = os.path.join(A, rel)
    parent = os.path.dirname(rel)
    if parent and not os.path.isdir(os.path.join(A, parent)): ensure_folder(parent)
    if not os.path.isdir(path): os.makedirs(path)
    meta = path + '.meta'
    if not os.path.exists(meta):
        io.open(meta, 'w', encoding='utf-8', newline='\n').write(
            'fileFormatVersion: 2\nguid: %s\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n' % guid_for('folder/' + rel))
        written.add(rel + '.meta')


def write_raw(rel, text):
    path = os.path.join(A, rel)
    io.open(path, 'w', encoding='utf-8', newline='\n').write(text)
    g = guid_for(rel)
    io.open(path + '.meta', 'w', encoding='utf-8', newline='\n').write(treelib.meta_yaml(g))
    written.update((rel, rel + '.meta'))
    return g


def ref(g): return '{fileID: 11400000, guid: %s, type: 2}' % g


def header(script_rel, name, cls):
    return ('%%YAML 1.1\n%%TAG !u! tag:unity3d.com,2011:\n--- !u!114 &11400000\nMonoBehaviour:\n  m_ObjectHideFlags: 0\n'
            '  m_CorrespondingSourceObject: {fileID: 0}\n  m_PrefabInstance: {fileID: 0}\n  m_PrefabAsset: {fileID: 0}\n'
            '  m_GameObject: {fileID: 0}\n  m_Enabled: 1\n  m_EditorHideFlags: 0\n'
            '  m_Script: {fileID: 11500000, guid: %s, type: 3}\n  m_Name: %s\n  m_EditorClassIdentifier: Assembly-CSharp::%s\n'
            % (guid_of(script_rel), name, cls))


def replace(text, field, value, indent='  '):
    line = '%s%s: %s' % (indent, field, value)
    text, n = re.subn(r'^%s%s: .*$' % (indent, re.escape(field)), lambda _: line, text, flags=re.M)
    assert n == 1, field
    return text


def replace_block(text, field, body):
    """'  field:' satırından bir sonraki aynı girintili alana kadar olan bloğu değiştirir (liste alanları)."""
    lines = text.split('\n')
    start = next(i for i, l in enumerate(lines) if l == '  %s:' % field or l.startswith('  %s: ' % field))
    end = start + 1
    while end < len(lines) and (lines[end].startswith('  - ') or lines[end].startswith('    ')): end += 1
    lines[start:end] = body.rstrip('\n').split('\n')
    return '\n'.join(lines)


ensure_folder(OUT)

# ---------------------------------------------------------------- olgunluk kıpırdaması
W = P.WIGGLE
wiggle_text = header(WIGGLE_SCRIPT, 'PlantRipeWiggle_ErkenTempoV1', 'PlantRipeWiggleSO')
for key in ('startDelay', 'rampSeconds', 'maxAngle', 'burstPeriod', 'burstDuration', 'burstFrequency', 'squash', 'phaseSpread'):
    wiggle_text += '  %s: %s\n' % (key, fmt(W[key]))
wiggle_text += '  previewPlant: %s\n' % ('{fileID: 0}' if not P.WIGGLE_PREVIEW_PLANT else P.WIGGLE_PREVIEW_PLANT)
wiggle = write_raw(WIGGLE, wiggle_text)

# ---------------------------------------------------------------- erken tempo verisi
R = P.RHYTHM
tempo_text = header(TEMPO_SCRIPT, 'EarlyTempo_ErkenTempoV1', 'EarlyTempoSO')
tempo_text += '  rounds:\n' + ''.join('  - round: %d\n    spawnSpeed: %s\n    harvestValue: %s\n' % (r, fmt(s), fmt(v))
                                      for r, (s, v) in sorted(P.SUPPORT.items()))
tempo_text += '  bountyRound: %d\n  bountySecond: %s\n' % (P.BOUNTY['round'], fmt(P.BOUNTY['second']))
tempo_text += '  rhythm: %d\n  rhythmStatInterval: %s\n  rhythmStartInterval: %s\n  rhythmLateInterval: %s\n' % (
    1 if R['enabled'] else 0, fmt(R['stat']), fmt(R['start']), fmt(R['late']))
tempo_text += '  ripeWiggle: %s\n' % ref(wiggle)
tempo = write_raw(TEMPO, tempo_text)

# ---------------------------------------------------------------- can eğrisi: Alpha eğrisi, R1–R10 çapaları erken eğri
health_text = read(BASE_HEALTH)
health_text = replace(health_text, 'm_Name', 'PlantHealth_ErkenTempoV1')
base_anchors = [(int(r), h) for r, h in re.findall(r'  - round: (\d+)\n    commonHealth: ([0-9.]+)', health_text)]
anchors = list(P.HP_EARLY) + [(r, float(h)) for r, h in base_anchors if r > 10]
health_text = replace_block(health_text, 'anchors', '  anchors:\n' + ''.join('  - round: %d\n    commonHealth: %s\n' % (r, fmt(float(h))) for r, h in anchors))
health = write_raw(HEALTH, health_text)

# ---------------------------------------------------------------- XP tablosu: ilk iki level
progression_text = read(BASE_PROGRESSION)
progression_text = replace(progression_text, 'm_Name', 'Progression_ErkenTempoV1')
requirements = re.search(r'  xpRequirements:\n((?:  - \d+\n)+)', progression_text)
values = [int(x) for x in re.findall(r'  - (\d+)', requirements.group(1))]
if sum(P.FIRST_LEVELS) != values[0] + values[1]:
    print('UYARI: FIRST_LEVELS toplami (%d) guncel profilin ilk iki levelinden (%d) farkli.' % (sum(P.FIRST_LEVELS), values[0] + values[1]))
values[0:2] = P.FIRST_LEVELS
progression_text = progression_text.replace(requirements.group(0), '  xpRequirements:\n' + ''.join('  - %d\n' % v for v in values))
progression = write_raw(PROGRESSION, progression_text)

# ---------------------------------------------------------------- denge seti: Alpha seti; can, XP ve erken tempo kendi kopyaları
balance_text = read(BASE_BALANCE)
balance_text = replace(balance_text, 'm_Name', 'RunBalance_ErkenTempoV1')
balance_text = replace(balance_text, 'plantHealth', ref(health))
balance_text = replace(balance_text, 'progression', ref(progression))
assert 'earlyTempo' not in balance_text
balance_text = balance_text.rstrip('\n') + '\n  earlyTempo: %s\n' % ref(tempo)
balance = write_raw(BALANCE, balance_text)

# ---------------------------------------------------------------- profil: Geç Oyun V1 profili; süre, altın, denge seti, ad farklı
profile_text = read(BASE_PROFILE)
profile_text = replace(profile_text, 'm_Name', 'Run50_ErkenTempoV1')
profile_text = replace(profile_text, 'displayName', yaml_str(P.DISPLAY_NAME))
profile_text = replace(profile_text, 'balance', ref(balance))
profile_text = replace(profile_text, 'startingGold', str(P.STARTING_GOLD))
profile_text = replace_block(profile_text, 'roundDurations', '  roundDurations:\n' + ''.join(
    '  - fromRound: %d\n    seconds: %s\n' % (r, fmt(s)) for r, s in P.ROUND_DURATIONS))
profile = write_raw(PROFILE, profile_text)

# Bu üretimde yazılmayan eski çıktılar silinir.
for rel in sorted(generation_guard.snapshot(A, PATTERNS)):
    if rel not in written:
        os.remove(os.path.join(A, rel))
        print('silindi (artik uretilmiyor): ' + rel)

print('ErkenTempoV1: profil %s, denge %s, erken tempo %s' % (profile, balance, tempo))
print('  sureler %s | baslangic altini %d | ilk leveller %s | bereket R%d %ss | ritim %s' % (
    P.ROUND_DURATIONS, P.STARTING_GOLD, P.FIRST_LEVELS, P.BOUNTY['round'], fmt(P.BOUNTY['second']), 'acik' if R['enabled'] else 'kapali'))
print('  destek ' + ' '.join('R%d x%s/v%s' % (r, fmt(s), fmt(v)) for r, (s, v) in sorted(P.SUPPORT.items())))
print('  can ' + ' '.join('R%d %s' % a for a in P.HP_EARLY))
generation_guard.record(A, MANIFEST, PATTERNS)
io.open(SOURCES, 'w', encoding='utf-8', newline='\n').write(json.dumps(sources, indent=2, sort_keys=True) + '\n')
