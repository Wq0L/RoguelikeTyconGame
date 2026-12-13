"""R30 Kristal Bahçe × Nadir Reaktör. Yalnız tamamlanmış ve kontrolü geçmiş eşler."""
import csv
import math
import sys
from pathlib import Path
from statistics import median


def compare(folder):
    stem = Path(folder) / 'BalanceRuns_kristalReaktor'
    if not stem.with_suffix('.txt').read_text(encoding='utf-8-sig').startswith('DONE'):
        raise ValueError('Unity henüz bitmedi.')

    def read(suffix):
        with Path(str(stem) + suffix + '.csv').open(encoding='utf-8-sig', newline='') as handle:
            return list(csv.DictReader(handle))

    effects = read('_effect')
    runs = [r for r in read('') if r['label'].startswith('LAB ')]
    cells = {(r['repeat'], r['arm']): r for r in effects}
    expected = {(str(i), k) for i in range(5) for k in ('none','copy','boss','high','highBoss','low','lowBoss')}
    if len(runs) != 35 or len(effects) != 35 or set(cells) != expected:
        raise ValueError('Eksik veya tekrarlanan kol.')
    seen = set()
    for r in runs:
        _, i, arm = r['label'].split()
        if (i,arm) in seen or r['round'] != '30' or r['seed'] != '110':
            raise ValueError('Beklenmeyen deney koşulları.')
        seen.add((i,arm))
        row = cells[i,arm]
        row.update(r)
        if int(row['prevHigh']) <= int(row['prevLow']) or float(row['sampleSec']) <= 0:
            raise ValueError('Konum veya süre doğrulanamadı.')
        row['uptime'] = 100 * float(row['activeSec']) / float(row['sampleSec'])
        row['speed'] = int(row['score']) / float(row['duration'])
        row['trial'] = int(row['bossScore']) / float(row['bossTarget'])
    for i in map(str, range(5)):
        a, b = cells[i,'none'], cells[i,'copy']
        ignore = {'arm','label','frameMsAvg','frameMsP95','frameMsMax','botMsAvg','gc0'}
        mismatch = [k for k in a if k not in ignore and a[k] != b[k]]
        if mismatch:
            raise ValueError(f'Kontrol eşleşmedi {i} {mismatch}')
    results = []
    for location in ('high','low'):
        for i in map(str, range(5)):
            base, a, b, ab = [cells[i,k] for k in ('none',location,'boss',location+'Boss')]
            def change(x,y):
                return 100 * (x['speed']/y['speed'] - 1)
            def diff(key):
                return float(ab[key])-float(b[key])
            results.append(dict(place=location,repeat=i,base=base['score'],garden=a['score'],
                reactor=b['score'],both=ab['score'],gardenPct=change(a,base),bossPct=change(b,base),
                bothPct=change(ab,base),gardenWithBossPct=change(ab,b),
                synergy=ab['speed'] * base['speed'] / (a['speed'] * b['speed']),
                activeBoss=b['uptime'],activeBoth=ab['uptime'],deltaUptime=diff('uptime'),
                deltaRare=diff('directRare'),deltaStarted=diff('started'),deltaKills=diff('kills'),
                deltaTrial=diff('trial'),localRare=diff(location+'Rare')))
    for place in ('high','low'):
        group = [r for r in results if r['place']==place]
        print(place, 'previous', cells['0','none']['prev'+place.title()])
        for key in list(results[0])[6:]:
            values = [r[key] for r in group]
            if not all(map(math.isfinite,values)):
                raise ValueError('Geçersiz ölçüm')
            print(key, *(round(v,4) for v in (min(values), median(values),max(values))))
    return results


if __name__ == '__main__':
    values = compare(sys.argv[1])
    if len(sys.argv) > 2:
        with Path(sys.argv[2]).open('w', newline='', encoding='utf-8-sig') as output:
            writer = csv.DictWriter(output, fieldnames=list(values[0]))
            writer.writeheader()
            writer.writerows(values)
