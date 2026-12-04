"""Erken Tempo V1 ölçüm çözümleyicisi. BalanceRunMeasurement çıktılarını (BalanceRuns_<set>.csv ve _final.csv) etikete göre gruplar.

  python analyze_erken.py rounds <set.csv[,set2.csv]> [ilk round] [son round] [--labels a,b]   round başına ortalamalar
  python analyze_erken.py runs   <set.csv[,…]>                                                 run düzeyi: ilk olaylar, sonuç, R25/R50
  python analyze_erken.py ratio  <set.csv[,…]> <taban etiketi> [son round]                     etiket başına gelir / hasat oranı (tabana göre)

Sütunlar (round): hasat/sn = killsPerSec; vuruş/sn = attacks / duration; boş = 1 − fill (üretim noktalarının boş kalma payı);
vkv = vuruş başına hedef; htk = Common bitkinin öldüğü doğrudan vuruş sayısı; bekle = bitkinin tarlada biçilmeyi beklediği ortalama
süre (sn); gelir = altın + 3×demir + 6×taş (botun alışveriş ağırlığı); skor; XP. Bot ölçümüdür; insan Play testi değildir.
"""
import csv, io, sys, statistics as st
from collections import defaultdict, OrderedDict


def read(paths):
    rows = []
    for path in paths.split(','):
        rows += list(csv.DictReader(io.open(path, encoding='utf-8')))
    return rows


def f(x, default=float('nan')):
    try: return float(x)
    except (TypeError, ValueError): return default


def mean(values):
    values = [v for v in values if v == v]
    return st.mean(values) if values else float('nan')


def round_rows(rows):
    return [r for r in rows if (r.get('outcome') or '') in ('', 'kesildi') and (r.get('round') or '').isdigit() and r.get('kills')]


def outcome_rows(rows):
    return [r for r in rows if (r.get('outcome') or '') not in ('', 'kesildi') and not r.get('kills')]


def income(r):
    return f(r['gold'], 0) + 3 * f(r['iron'], 0) + 6 * f(r['stone'], 0)


def labels_of(rows, wanted=None):
    out = list(OrderedDict.fromkeys(r['label'] for r in rows))
    return [l for l in out if not wanted or l in wanted]


def cmd_rounds(paths, first=1, last=12, wanted=None):
    rows = round_rows(read(paths))
    for label in labels_of(rows, wanted):
        sel = [r for r in rows if r['label'] == label]
        runs = len(set((r['policy'], r['seed']) for r in sel))
        print('\n### %s (%d run)\n' % (label, runs))
        print('| R | süre | hasat/sn | hasat | vuruş/sn | vkv | htk | boş | bekle | gelir | skor | XP | level | n |')
        print('|---|---|---|---|---|---|---|---|---|---|---|---|---|---|')
        for rd in range(first, last + 1):
            g = [r for r in sel if int(r['round']) == rd]
            if not g: continue
            dur = mean(f(r['duration']) for r in g)
            print('| %d | %s | %.3f | %.1f | %.2f | %.2f | %.2f | %.2f | %.1f | %.1f | %.1f | %.0f | %.1f | %d |' % (
                rd, '%g' % dur, mean(f(r['killsPerSec']) for r in g), mean(f(r['kills']) for r in g),
                mean(f(r['attacks']) / f(r['duration']) for r in g), mean(f(r['hitsPerAttack']) for r in g), mean(f(r['htkCommon']) for r in g),
                mean(1 - f(r['fill']) for r in g), mean(f(r['plantWait']) for r in g), mean(income(r) for r in g),
                mean(f(r['score']) for r in g), mean(f(r['xp']) for r in g), mean(f(r['level']) for r in g), len(g)))
        # Sınama dışı monotonluk (round ortalamaları)
        series = []
        for rd in range(first, min(last, 10) + 1):
            g = [r for r in sel if int(r['round']) == rd]
            if g: series.append((rd, mean(f(r['killsPerSec']) for r in g), g[0].get('bossTarget', '0') not in ('', '0')))
        drops = ['R%d (%.3f < %.3f%s)' % (rd, v, p, ', Sınama' if boss else '') for (rd, v, boss), (_, p, _) in zip(series[1:], series[:-1]) if v < p]
        print('\nR%d–R10 düşüş: %s' % (first, ', '.join(drops) if drops else 'yok'))


def cmd_runs(paths):
    rows = read(paths)
    finals = read(paths.replace('.csv', '_final.csv')) if '_final' not in paths else rows
    outs = outcome_rows(rows)
    allrounds = round_rows(rows)
    for label in labels_of(finals):
        fsel = [r for r in finals if r['label'] == label]
        osel = [r for r in outs if r['label'] == label]
        print('\n### %s (%d run)\n' % (label, len(fsel)))
        for key, name in (('firstLevelSec', 'ilk level'), ('firstCardSec', 'ilk kart'), ('firstAffordSec', 'ilk alım mümkün'), ('firstBuySec', 'ilk alım'),
                          ('firstPlanterSec', 'ilk saksı alımı'), ('firstTreeSec', 'ilk ağaç alımı'), ('cards5min', 'ilk 5 dk kart seçimi'), ('buys5min', 'ilk 5 dk alım')):
            vals = [f(r.get(key)) for r in fsel if f(r.get(key), -1) >= 0]
            print('- %s: ort %s · %s' % (name, '%.1f' % mean(vals) if vals else '—', ' '.join('%g' % v for v in vals)))
        results = defaultdict(int)
        for r in osel: results[r['outcome'].split(' ')[0]] += 1
        print('- sonuç: ' + ', '.join('%s %d' % kv for kv in sorted(results.items())))
        sel = [r for r in allrounds if r['label'] == label]
        for rd in (10, 25, 50):
            g = [r for r in sel if int(r['round']) == rd]
            if g: print('- R%d hasat/sn: ort %.2f (n %d) · %s' % (rd, mean(f(r['killsPerSec']) for r in g), len(g), ' '.join('%.2f' % f(r['killsPerSec']) for r in g)))
        active = [f(r.get('clockActiveGame')) for r in fsel]
        if active: print('- aktif süre (sn): ' + ' '.join('%g' % a for a in active))


def cmd_ratio(paths, base, last=10):
    rows = round_rows(read(paths))
    by = defaultdict(lambda: defaultdict(list))
    for r in rows: by[r['label']][int(r['round'])].append(r)
    print('| etiket | ' + ' | '.join('R%d' % rd for rd in range(1, last + 1)) + ' |')
    print('|---|' + '---|' * last)
    for label in labels_of(rows):
        cells = []
        for rd in range(1, last + 1):
            a, b = by[base].get(rd), by[label].get(rd)
            if not a or not b: cells.append('—'); continue
            ki = mean(f(r['kills']) for r in b) / max(1e-9, mean(f(r['kills']) for r in a))
            inc = mean(income(r) for r in b) / max(1e-9, mean(income(r) for r in a))
            sc = mean(f(r['score']) for r in b) / max(1e-9, mean(f(r['score']) for r in a))
            xp = mean(f(r['xp']) for r in b) / max(1e-9, mean(f(r['xp']) for r in a))
            cells.append('h %.2f · g %.2f · s %.2f · x %.2f' % (ki, inc, sc, xp))
        print('| %s | %s |' % (label, ' | '.join(cells)))


if __name__ == '__main__':
    cmd = sys.argv[1]
    if cmd == 'rounds':
        args = [a for a in sys.argv[2:] if not a.startswith('--')]
        wanted = None
        if '--labels' in sys.argv: wanted = sys.argv[sys.argv.index('--labels') + 1].split(',')
        args = [a for a in args if not (wanted and a == ','.join(wanted))]
        cmd_rounds(args[0], int(args[1]) if len(args) > 1 else 1, int(args[2]) if len(args) > 2 else 12, wanted)
    elif cmd == 'runs': cmd_runs(sys.argv[2])
    elif cmd == 'ratio': cmd_ratio(sys.argv[2], sys.argv[3], int(sys.argv[4]) if len(sys.argv) > 4 else 10)
