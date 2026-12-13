"""Yerel 1.000 oyun serisinin tamamlanan koşularını özetler. Doğrulama grubu ayrı tutulur."""
import argparse
import csv
from collections import Counter, defaultdict
from pathlib import Path
from statistics import median

LOGS = Path(__file__).resolve().parents[3] / 'Library' / 'Resonance1000' / 'Logs'


def records(path):
    with path.open(encoding='utf-8-sig', newline='') as handle:
        yield from csv.DictReader(handle)


def summarize(root, validation=False):
    group = range(16, 20) if validation else range(16)
    finished, peaks, active, played = {}, defaultdict(float), defaultdict(set), Counter()
    for i in group:
        name = f'BalanceRuns_rezonansSeri_{i:02d}'
        final = root / (name + '_final.csv')
        if not final.exists():
            continue
        batch = {}
        for row in records(final):
            if row['outcome'] not in ('KOTA','BOSS','KAZANDI'):
                raise ValueError(f'Eksik sonuç {i} {row["seed"]}')
            seed = row['seed']
            if seed in finished or seed in batch:
                raise ValueError(f'Tekrarlanan tohum {seed}')
            batch[seed] = row
        if len(batch) != 50 and (root / (name+'.ok')).exists():
            raise ValueError(f'Eksik dilim {i}')
        finished.update(batch)
        rounds = Counter()
        for row in records(root / (name + '.csv')):
            seed = row['seed']
            if seed not in batch or not row['score']:
                continue
            rounds[seed] += 1
            if int(row['round']) in (33,36,40) and int(row['bossTarget']) > 0:
                peaks[seed] = max(peaks[seed], int(row['segScore']) / int(row['segTarget']))
        for seed, run in batch.items():
            if rounds[seed] != int(run['round']):
                raise ValueError(f'Tur sayısı tutarsız {seed}')
        for row in records(root / (name + '_recipes.csv')):
            seed, recipe = row['seed'], row['id']
            if seed not in batch:
                continue
            played[recipe] += 1
            if int(row['active']) > 0:
                active[recipe].add(seed)
    n = len(finished)
    title = 'Doğrulama' if validation else 'Ayar'
    lines = [f'# {title} grubu · {n}/{len(group)*50} başlangıç', '']
    if not n:
        return '\n'.join(lines)
    if len(played) != 10 or set(played.values()) != {sum(int(r['round']) for r in finished.values())}:
        raise ValueError('Rezonans kaydı eksik')
    lines += [f"Kazanan {sum(r['outcome']=='KAZANDI' for r in finished.values())}/{n}. "
              f"R30–40 içinde tam dönemde 8× gören {sum(x>=8 for x in peaks.values())}/{n}.",
              '', '| Politika | İmleç | Başlangıç | Kazanan | 8× | Medyan süre (sn) |',
              '|---|---|---:|---:|---:|---:|']
    for policy, aim in sorted({(r['policy'],r['aim']) for r in finished.values()}):
        runs = [r for r in finished.values() if (r['policy'],r['aim']) == (policy,aim)]
        wins = sum(r['outcome']=='KAZANDI' for r in runs)
        broken = sum(peaks[r['seed']]>=8 for r in runs)
        lines.append(f"| {policy} | {aim} | {len(runs)} | {wins} | {broken} | {median(float(r['wallSec']) for r in runs):.1f} |")
    lines += ['', '| Rezonans | En az bir tur başında kurulu | Başlangıç payı |', '|---|---:|---:|']
    for key in sorted(played):
        lines.append(f'| {key} | {len(active[key])} | %{100*len(active[key])/n:.1f} |')
    lines += ['', 'Bu tablo görülme sıklığını ölçer. Tek başına güç veya nedensel kazanma katkısı vermez.']
    return '\n'.join(lines)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--validation', action='store_true')
    parser.add_argument('--root', type=Path, default=LOGS)
    args = parser.parse_args()
    print(summarize(args.root, args.validation))
