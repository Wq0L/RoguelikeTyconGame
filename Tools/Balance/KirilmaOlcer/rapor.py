"""Unity kayıtlarını tarayıcıda çevrimdışı açılabilen tek bir HTML raporunda paketler."""
import argparse
import csv
import io
import json
import re
from statistics import median
from collections import defaultdict
from pathlib import Path

import analyze


HERE = Path(__file__).resolve().parent
MEASUREMENTS = HERE.parents[2] / 'Docs' / 'KirilmaOlcer' / 'olcum'
SAMPLE = ('kirilmaTaban', 'kirilmaTaban2', 'kirilmaFiyat', 'kirilmaFiyat2',
          'kararCatal', 'kararSerbest')
COLUMNS = ('run', 'policy', 'farmer', 'scythe', 'seed', 'label', 'round', 'outcome',
           'score', 'period', 'periodSec', 'segScore', 'segTarget', 'bossScore', 'bossTarget', 'aim', 'rewards',
           'profile', 'kills')


def measurement(name):
    return MEASUREMENTS / f'BalanceRuns_{name}.csv'


def tile_data():
    assets = HERE.parents[2] / 'Assets'
    ui = (assets / 'Scripts/UI/CardUI/CardSelectionUI.cs').read_text(encoding='utf-8')
    weights = {key: float(value) for key, value in re.findall(
        r'\{ TileModifierType\.(\w+),\s+([\d.]+)f \}', ui)}
    tiers = ui.split('float[,] RarityTiers =', 1)[1].split('};', 1)[0]
    rarity = [[int(v) for v in re.findall(r'\d+', line)] for line in tiers.splitlines() if ',' in line]
    rolls = {key: [None]*4 for key in weights}
    for file in (assets / 'ScriptableObjects/GridModifiers').glob('*/*.asset'):
        fields = dict(re.findall(r'^\s*(rarity|minValue|maxValue): ([-.\d]+)', file.read_text(encoding='utf-8'), re.M))
        rolls[file.parent.name][int(fields['rarity'])] = sorted([float(fields['minValue']), float(fields['maxValue'])])
    if len(weights) != 10 or any(None in ranges for ranges in rolls.values()) or len(rarity) != 10:
        raise ValueError('Kart havuzu değişti. Karo verisini kontrol et.')
    return dict(weights=weights, rarity=rarity, rolls=rolls)


def timelines(paths):
    # ShopRound, tamamlanan round numarasıdır. Satın alımlar sıradaki round'a uygulanır.
    result = []
    for path in paths:
        purchases = defaultdict(list)
        for node in analyze.read(path.with_name(path.stem + '_nodes.csv')):
            purchases[node['run'], int(node['round'])].append(node)
        for (policy, seed, label, _), rounds in analyze.by_run(analyze.read(path)).items():
            if policy not in analyze.POPULATION or label != 'taban':
                continue
            side, luck = 3, 0
            active = ['Fertile', 'Water', 'Crystal', 'Energy', 'Explosive', 'Damage', 'Electric']
            stages = []
            for rnd, row in sorted(rounds.items()):
                for item in purchases[row['run'], rnd-1]:
                    if item['category'] == 'Grid':
                        side += 2
                    if item['node'].startswith('Kart Sezgisi'):
                        luck += 1
                    for prefix, tile in [('Tornado', 'Tornado'), ('Bumerang Orak Kart', 'Boomerang'),
                                         ('Çifte Hasat Kart', 'Duplicate')]:
                        if item['node'].startswith(prefix) and tile not in active:
                            active.append(tile)
                total, water = int(row['cardTiles']), int(row['cardWater'])
                if not 0 <= water <= total <= side*side <= 121 or luck > 9:
                    raise ValueError(f'{policy} {seed} R{rnd} alan veya kart sayısı tutarsız')
                stages.append(dict(round=rnd, side=side, total=total, water=water, luck=luck,
                                   active=active.copy(), end=float(row['bossTarget']) > 0))
            result.append(dict(policy=policy, seed=seed, stages=stages))
    return result


def compact(path, standard_only):
    buffer = io.StringIO()
    writer = csv.writer(buffer, lineterminator='\n')
    writer.writerow(COLUMNS)
    for row in analyze.read(path):
        if standard_only and (row['label'] != 'taban' or row['policy'] not in analyze.POPULATION):
            continue
        writer.writerow([row[column] for column in COLUMNS])
    return {'name': path.name, 'text': buffer.getvalue()}


def snapshots(path):
    """Yalnız tarla fotoğrafı ve hücre puanlarının aynı round'a ait olduğu anlar."""
    scores = defaultdict(int)
    for row in analyze.read(path.with_name(path.stem + '_cells.csv')):
        scores[row['run'], row['round'], row['x'], row['z']] += int(row['score'])
    totals = {(r['run'], r['round']): int(r['score']) for r in analyze.read(path) if r['score']}
    fields = {}
    for r in analyze.read(path.with_name(path.stem + '_field.csv')):
        if r['locked'] == '1':
            continue
        key = r['run'], r['round']
        if key not in fields:
            fields[key] = dict(policy=r['policy'], seed=r['seed'], round=int(r['round']),
                               total=totals[key], field=[], ground=[])
        fields[key]['ground'].append([int(r['x']), int(r['z']), int(r['planter']), r['tile']])
        if int(r['planter']) < 0:
            continue
        fields[key]['field'].append(dict(x=int(r['x']), z=int(r['z']), id=int(r['planter']),
                                         tile=r['tile'], score=scores[key + (r['x'], r['z'])]))
    for key, snap in fields.items():
        if snap['total'] <= 0 or sum(c['score'] for c in snap['field']) != snap['total']:
            raise ValueError(f'{path} {key} hücre puanları round toplamıyla uyuşmuyor')
    return list(fields.values())


def pilot():
    source = measurement('rezonansPilot')
    if not source.exists():
        return None
    metrics = {
        'focus': ('Odak', 'damage', 'Saksı hasarı'),
        'fame': ('Şöhret', 'expectedScore', 'Puan / doğuş¹'),
        'bounty': ('Bolluk', 'gold', 'Altın çarpanı'),
        'wisdom': ('Bilgelik', 'xp', 'Normal XP'),
        'crystal-garden': ('Kristal Bahçe', 'expectedScore', 'Puan / doğuş¹'),
        'empowered-harvest': ('Güçlendirilmiş Hasat', 'behavior', 'Elektrik hasarı'),
        'precious-harvest': ('Değerli Hasat', 'expectedScore', 'Puan / doğuş¹'),
        'fertile-soil': ('Verimli Toprak', 'gold', 'Altın çarpanı'),
        'electric-wisdom': ('Elektrik Bilgisi', 'electricXP', 'Elektrik XP kaynağı'),
        'rare-nursery': ('Nadir Fidanlık', 'expectedScore', 'Puan / doğuş¹'),
    }
    def rows(suffix):
        return analyze.read(source.with_name(source.stem + suffix + '.csv'))
    values, natural = rows('_values'), rows('_recipes')
    pairs = {(int(v['repeat']), v['id'], int(v['enabled'])): v for v in values}
    labs = [r for r in rows('') if r['label'].startswith('LAB ')]
    runs = {r['label']: r for r in labs}
    if len(pairs) != 60 or len(values) != 60 or len(runs) != 36 or len(labs) != 36 or len(natural) != 500:
        raise ValueError('Rezonans pilotu eksik veya yinelenmiş.')
    checks = set(labs[0]) - {'label', 'frameMsAvg', 'frameMsP95', 'frameMsMax', 'botMsAvg', 'gc0'}
    control = all(runs[f'LAB {i} all'][k] == runs[f'LAB {i} copy'][k] for i in range(3) for k in checks)
    result = []
    for key, (name, field, metric) in metrics.items():
        timeline = [r for r in natural if r['id'] == key]
        if [int(r['round']) for r in timeline] != list(range(1, 51)):
            raise ValueError('Eksik doğal kayıt ' + key)
        active = sum(int(r['active']) > 0 for r in timeline)
        def factor(i):
            return float(pairs[i,key,1][field]) / float(pairs[i,key,0][field])
        effects = [factor(i) for i in range(3)]
        target = {'gold': 'gold', 'xp': 'xp', 'electricXP': 'xp'}.get(field, 'score')
        scores = [int(runs[f'LAB {i} all'][target]) / int(runs[f'LAB {i} {key}'][target]) for i in range(3)]
        result.append(dict(name=name, active=active, metric=metric, mid=median(effects),
                           unit={'gold':'Altın','xp':'XP','score':'Puan'}[target],
                           lo=min(scores) if control else None, hi=max(scores) if control else None,
                           score=median(scores) if control else None))
    return result


def build(args):
    paths = args.files or [measurement(name) for name in SAMPLE]
    records = [compact(path, not args.files and path.stem.startswith('BalanceRuns_kirilmaTaban'))
               for path in paths]
    field_path = args.field if args.field or args.files else measurement('kararAn')
    data = dict(records=records, fields=snapshots(field_path) if field_path else [],
                fieldName=field_path.name if field_path else '', tiles=tile_data(),
                paths=timelines(paths[:2]) if not args.files else [], pilot=pilot() if not args.files else None)
    page = (HERE / 'elek.html').read_text(encoding='utf-8')
    encoded = json.dumps(data, ensure_ascii=False, separators=(',', ':')).replace('<', r'\u003c')
    page = page.replace('application/json">null', 'application/json">' + encoded)
    for name in ('elek.js', 'olasilik.js', 'gelisim.js', 'rezonans.js', 'ekran.js'):
        script = (HERE / name).read_text(encoding='utf-8')
        page = page.replace(f'<script src="{name}"></script>', f'<script>{script}</script>')
    target = args.output.resolve()
    if target.suffix.lower() != '.html' or target == HERE / 'elek.html':
        raise ValueError('Çıktı için şablondan ayrı bir HTML yolu seç.')
    temp = target.with_suffix('.html.tmp')
    temp.write_text(page, encoding='utf-8')
    temp.replace(target)
    print(target)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('files', type=Path, nargs='*', help='BalanceRuns ana CSV dosyaları')
    parser.add_argument('--field', type=Path, help='Yanında _field ve _cells bulunan ana CSV')
    parser.add_argument('-o', '--output', type=Path, default=MEASUREMENTS.parent / 'Denge-Laboratuvari.html')
    build(parser.parse_args())
