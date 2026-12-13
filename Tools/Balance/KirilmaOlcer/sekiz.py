"""Eight observed breaks, crossed recipe/reward switches, R40 measurement stop."""
import argparse
import csv
from collections import defaultdict
from pathlib import Path


ROOT = Path(__file__).resolve().parents[3]
DOC = ROOT / 'Docs/KirilmaOlcer'
SOURCE = ROOT / 'Library/Resonance1000/Logs'
ARMS = ('both', 'reward', 'recipe', 'neither')
STARTS = {20: 17, 23: 21, 26: 24, 30: 27, 33: 31, 36: 34, 40: 37}
MATCH = ('policy farmer scythe aim score kills gold iron stone xp level '
         'cardTiles cardUpgrades segScore segTarget bossScore bossTarget rewards '
         'scDirect scBehavior scReward scResonant echoKills rhythmAttacks').split()


def rows(file):
    with file.open(encoding='utf-8-sig', newline='') as handle:
        yield from csv.DictReader(handle)


def save(path, values):
    with path.open('w', encoding='utf-8-sig', newline='') as handle:
        writer = csv.DictWriter(handle, fieldnames=list(values[0]))
        writer.writeheader()
        writer.writerows(values)


def check(condition, message):
    if not condition:
        raise ValueError(message)


def original(archive=None):
    baseline = {}
    setups = {}
    rewards = {}
    selected = {r['seed']: int(r['batch']) for r in rows(DOC / 'Seri-1000.csv') if r['break8'] == '1'}
    check(len(selected) == 8, 'Expected eight breaks')
    if archive:
        for row in rows(archive / 'sekiz-taban.csv'):
            key = row['seed'], int(row['round'])
            check(key not in baseline, ('Duplicate baseline', key))
            baseline[key] = row
        for row in rows(archive / 'sekiz-kurulum.csv'):
            key = row.pop('seed'), int(row.pop('round'))
            rewards[key] = row.pop('afterRound')
            setups[key] = row
    for batch in ([] if archive else sorted(set(selected.values()))):
        name = f'BalanceRuns_rezonansSeri_{batch:02d}'
        for suffix, registry in (('', baseline), ('_recipes', setups), ('_rewards', rewards)):
            for row in rows(SOURCE / (name + suffix + '.csv')):
                seed, n = row['seed'], int(row['round'])
                if seed not in selected or n > 40:
                    continue
                if suffix == '_recipes':
                    registry.setdefault((seed, n), {})[row['id']] = row['active']
                elif suffix == '_rewards':
                    registry[seed, n] = row['chosen']
                elif row['score']:
                    registry[seed, n] = row
    for seed in selected:
        for n in range(1, 41):
            check(baseline[seed, n]['profile'] == 'Run50_GecOyunV1', 'Profile changed')
            check(len(setups[seed, n]) == 10, 'Missing recipe')
    return selected, baseline, setups, rewards


def analyze(logs, target=None, partial=False, cursor=False, archived=False):
    selected, baseline, setups, rewards = original(logs if archived else None)
    stem = 'BalanceRuns_kiranGezen' if cursor else 'BalanceRuns_kiranSekiz'
    report = 'gezen' if cursor else 'sekiz'
    if not partial:
        check((logs / (stem + '.txt')).read_text(encoding='utf-8-sig').startswith('DONE'), 'Unity incomplete')
    effects = {}
    for r in rows(logs / (stem + '_effect.csv')):
        key = r['seed'], r['arm'], int(r['round'])
        check(key not in effects, ('Duplicate measurement', key))
        effects[key] = r
    runs = defaultdict(dict)
    for r in rows(logs / (stem + '.csv')):
        if not r['score']:
            continue
        seed, arm, n = r['seed'], r['label'], int(r['round'])
        check(arm in ARMS and seed in selected and n not in runs[seed, arm], (seed, arm, n))
        check(r['profile'] == 'Run50_GecOyunV1' and r['invalidNumbers'] == '0' and r['saturated'] == '0', (seed, arm, n))
        runs[seed, arm][n] = r
    included = [s for s in selected if (s == '10168') == cursor]
    if not partial:
        expected = ['10168'] if cursor else selected
        check(set(runs) == {(s, a) for s in expected for a in ARMS}, 'Missing arms')
        final = {(r['seed'],r['label']): r for r in rows(logs / (stem + '_final.csv'))}
        check(set(final) == set(runs), 'Missing final rows')
        for key, data in runs.items():
            check(int(final[key]['round']) == max(data) and
                  (max(data) == 40 or final[key]['outcome'] in ('BOSS','KOTA')), ('Incomplete replay', key))
        if not cursor:
            check(all(max(runs[s,'both']) == 40 for s in included), 'Incomplete control')
    if cursor:
        # A deterministic replay of the cursor is a separate experiment. It is not
        # necessarily the original trajectory. Compare the four prefixes within it.
        control = runs['10168','both']
        print('Fixed cursor first historical difference', next((n for n,r in control.items()
              if any(r[f] != baseline['10168',n][f] for f in MATCH)), None))
        if not partial and max(control) < 27:
            check(not effects and all(max(d) == max(control) for d in runs.values()),
                  'Cursor arms did not end together')
            print('All controls ended before intervention at round',max(control))
        for n, r in control.items():
            baseline['10168',n] = r
    else:
        for (seed,arm), data in runs.items():
            if seed == '10168':
                mismatch = next((n for n,r in data.items() if any(
                    r[f] != baseline[seed,n][f] for f in MATCH)), None)
                print('Historical cursor excluded',seed,arm,'first difference',mismatch)
    periods = []
    windows = []
    for (seed, arm), data in runs.items():
        if seed not in included:
            continue
        fork = 34 if seed == '10652' else 27
        check(list(data) == list(range(1, max(data)+1)), ('Missing round', seed, arm))
        check(cursor or max(data) >= fork, ('Missing fork', seed, arm))
        for n, r in data.items():
            if arm == 'both' or n < fork:
                diff = [f for f in MATCH if r[f] != baseline[seed, n][f]]
                check(not diff, ('Replay mismatch', seed, arm, n, diff))
            if n < fork:
                continue
            e = effects[seed, arm, n]
            check(int(e['fork']) == fork and int(e['recipeOn']) == (arm in ('both','recipe'))
                  and int(e['bossOn']) == (arm in ('both','reward')), ('Switch mismatch', seed, arm, n))
            if cursor and n == fork:
                check(e['active'] == effects[seed,'both',n]['active'], ('Cursor recipe mismatch', seed, arm, n))
            elif not cursor and (n == fork or arm == 'both'):
                check(e['active'] == setups[seed, n][e['recipe']], ('Recipe mismatch', seed, arm, n))
            if e['recipe'] == 'empowered-harvest' and e['bossOn'] == '0':
                check(int(r['echoSched']) == 0, ('Echo still enabled', seed, arm, n))
        for end, start in STARTS.items():
            if end not in data:
                continue
            rr = [data[n] for n in range(start, end+1)]
            def total(col):
                return sum(int(t[col]) for t in rr)
            points, kills = total('score'), total('kills')
            check(points == int(rr[-1]['segScore']), ('Segment mismatch', seed, arm, end))
            periods.append(dict(seed=seed, arm=arm, end=end, fork=fork, after=int(start>=fork),
                quota=points/int(rr[-1]['segTarget']), points=points, kills=kills,
                perSecond=kills/float(rr[-1]['periodSec']), perKill=points/kills if kills else 0,
                resonantPoints=total('scResonant'), behaviorPoints=total('scBehavior'),
                rewardPoints=total('scReward'), echoKills=total('echoKills'), rhythm=total('rhythmAttacks'),
                greedySpent=sum(int(effects[seed,arm,n]['greedySpent']) for n in range(start,end+1) if n>=fork),
                rewards=rr[-1]['rewards']))
    for seed in included:
        if not all((seed, arm) in runs for arm in ARMS):
            check(partial, ('Incomplete arms', seed))
            continue
        if cursor and max(runs[seed,'both']) < 27:
            continue
        for end in (30,33,36,40):
            if seed=='10652' and end<36:
                continue
            group = {r['arm']: r['quota'] for r in periods if r['seed']==seed and r['end']==end}
            if len(group)<4:
                print('Elimination before comparison', seed, end, list(group))
                continue
            ab, b, a, base = (group[s] for s in ARMS)
            windows.append(dict(seed=seed, end=end, both=ab, reward=b, recipe=a, neither=base,
                                synergy=ab*base/(a*b) if a*b else '',
                                recipeWithReward=ab/b if b else '', rewardWithRecipe=ab/a if a else ''))
        group = [r for r in windows if r['seed']==seed and r['end']>=33]
        if group:
            print(seed, 'peaks', *(round(max(r[a] for r in group),3) for a in ARMS))
    print('Verified prefixes',sum(k in included for k,_ in runs), 'runs', len(windows), 'windows')
    if target and not partial:
        save(target / (report+'-donem.csv'), periods)
        if windows:
            save(target / (report+'-etki.csv'), windows)
        if not cursor:
            save(target / 'sekiz-taban.csv', [baseline[seed,n] for seed in selected for n in range(1,41)])
            save(target / 'sekiz-kurulum.csv', [dict(seed=seed,round=n,afterRound=rewards.get((seed,n),''),
                 **setups[seed,n]) for seed in selected for n in range(1,41)])


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--logs',type=Path,default=ROOT / 'Library/VerificationProject/Logs')
    parser.add_argument('--output',type=Path)
    parser.add_argument('--partial',action='store_true')
    parser.add_argument('--cursor',action='store_true')
    parser.add_argument('--archived',action='store_true',help='Use original snapshots saved under --logs')
    args=parser.parse_args()
    analyze(args.logs, args.output, args.partial, args.cursor, args.archived)
