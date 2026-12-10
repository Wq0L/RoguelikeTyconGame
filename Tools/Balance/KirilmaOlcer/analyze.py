"""Kırılma Ölçer çözümleyicisi (Aralık 2026, Docs/Kirilma-Tasarimi.md §7).

  python analyze.py taban <BalanceRuns_kirilmaTaban.csv> [çıktı.md]
  python analyze.py kol   <BalanceRuns_kirilmaKol.csv> <BalanceRuns_kirilmaTaban.csv> [çıktı.md]
  python analyze.py catal <BalanceRuns_kirilmaCatal.csv> <BalanceRuns_kirilmaTaban.csv> [çıktı.md]   (yanında _rewards.csv gerekir)

taban: güncel profilin gerçek hedefli ölçümü. Çıktı:
  - run sonuçları (politika başına kazanç ve kayıp round'u),
  - M = log2(round'un puan/sn'si ÷ kotanın gerektirdiği puan/sn) için P10 / P50 / P90 (karışık nüfus = dört yön politikası;
    ayrıca "Rezonans arayan" ve "Rezonansı yok sayan"),
  - dönem sonu aşımı (dönem puanı ÷ kota),
  - faz faz puan kaynakları (nadirlik, saksı boyu, öldüren kaynak, rezonanslı puan payı),
  - alarm tablosu (tasarım belgesindeki eşikler; öneri değerleri, karar değil).
kol: kol kapatma ölçümü (hedefsiz). Her kol için aynı politika + tohum + round eşleşmesinde log2(puan/sn: hepsi açık ÷ kol kapalı);
  faz başına ortalama ve kolların payı. Gereken puan/sn tabandaki gerçek kota tablosundan alınır.

Yalnız standart kütüphane. Ondalık nokta. Satırlar "durduruldu"/"kesildi" sonuçlu olanlar dahil round satırlarıdır.
"""
import csv
import io
import math
import sys
from collections import defaultdict

POPULATION = ('Hasar-alan', 'Davranış yönü', 'Patlama yolu', 'Elektrik yolu')
SEEKER, IGNORER = 'Rezonans arayan', 'Rezonansı yok sayan'
PHASES = ((1, 10), (11, 25), (26, 40), (41, 50))
SHOW = (1, 3, 5, 8, 10, 13, 15, 18, 20, 23, 25, 28, 30, 33, 35, 38, 40, 43, 45, 48, 50)
SIZES = ('S1', 'S2', 'S3', 'S4', 'S6')
RARITY = ('Common', 'Uncommon', 'Rare', 'Epic', 'Legendary')


def read(path):
    return list(csv.DictReader(io.open(path, encoding='utf-8')))


def f(row, key, default=float('nan')):
    try:
        v = row.get(key, '')
        return float(v) if v not in ('', None) else default
    except ValueError:
        return default


def pct(values, q):
    v = sorted(x for x in values if not math.isnan(x))
    if not v:
        return float('nan')
    if len(v) == 1:
        return v[0]
    k = (len(v) - 1) * q
    lo, hi = math.floor(k), math.ceil(k)
    return v[lo] + (v[hi] - v[lo]) * (k - lo)


def fmt(x, d=2):
    if x is None or (isinstance(x, float) and math.isnan(x)):
        return '—'
    return f'{x:.{d}f}'.replace('.', ',')


def run_key(r):
    return (r["policy"], r["seed"], r["label"], r["farmer"] + "+" + r["scythe"])


def phase_of(rnd):
    for i, (a, b) in enumerate(PHASES):
        if a <= rnd <= b:
            return i
    return None


OUTCOMES = {}


def by_run(rows):
    """Run → round → veri satırı. Run sonu satırı (yalnız sonuç sütunu dolu, puan boş) veriyi ezmez; OUTCOMES'a yazılır."""
    runs = defaultdict(dict)
    for r in rows:
        if r.get('score') in ('', None):
            OUTCOMES[run_key(r)] = (int(r['round']), r.get('outcome', ''))
            continue
        runs[run_key(r)][int(r['round'])] = r
    return runs


def required_table(rows):
    """period → gereken puan/sn (gerçek hedefli satırlardan)."""
    table = {}
    for r in rows:
        req = f(r, 'reqScorePerSec')
        if not math.isnan(req) and req > 0 and f(r, 'segTarget', 0) > 1:
            table[int(r['period'])] = req
    return table


def m_value(row, req=None):
    sps = f(row, 'scorePerSec')
    if req is None:
        req = f(row, 'reqScorePerSec')
    return math.log2(sps / req) if sps > 0 and req and req > 0 else float('nan')


def group_m(runs, names, rnd):
    out = []
    for (pol, seed, label, loadout), rr in runs.items():
        if pol in names and rnd in rr:
            out.append(f(rr[rnd], 'M'))
    return out


def taban(path, out):
    rows = read(path)
    every = by_run(rows)
    # Kollar: "taban" (ışınlanan nişan; nüfus + rezonans politikaları), "taban · gezen" (gezen imleç), "seçim" (çiftçi / tırpan).
    runs = {k: v for k, v in every.items() if k[2] in ('taban', 'smoke')}
    walking = {k: v for k, v in every.items() if 'gezen' in k[2]}
    picks = {k: v for k, v in every.items() if k[2] == 'seçim'}
    w = []
    w.append('# Kırılma Ölçer — taban ölçümü\n')
    w.append(f'Kaynak: `{path}` · {len(runs)} run · {len(rows)} round satırı. Bot ölçümü; insan oyunu değil. M = log2(puan/sn ÷ '
             'kotanın gerektirdiği puan/sn): 0 kotada başa baş, +1 kotanın 2 katı, +3 kotanın 8 katı.\n')

    # 1. sonuçlar
    w.append('## Run sonuçları\n')
    w.append('| Kol | Politika | Run | Kazandı | Kayıp round\'ları |')
    w.append('|---|---|---|---|---|')
    groups = sorted({(k[2], k[0]) for k in every})
    for label, pol in groups:
        rr = [v for k, v in every.items() if k[0] == pol and k[2] == label]
        wins, losses, other = 0, [], 0
        for k, v in every.items():
            if k[0] != pol or k[2] != label:
                continue
            rnd, res = OUTCOMES.get(k, (max(v), ''))
            if 'KAZANDI' in res:
                wins += 1
            elif 'KOTA' in res or 'BOSS' in res:
                losses.append(f'R{rnd} {"kota" if "KOTA" in res else "Sınama"}')
            else:
                other += 1
        w.append(f'| {label} | {pol} | {len(rr)} | {wins} | {", ".join(sorted(losses, key=lambda x: int(x.split()[0][1:]))) or "—"}'
                 f'{f" · {other} başka sonuç" if other else ""} |')
    w.append('')

    # 2. M yüzdelikleri
    def m_table(title, names, source=None):
        w.append(f'### {title}\n')
        w.append('| Round | n | P10 | P50 | P90 |')
        w.append('|---|---|---|---|---|')
        for rnd in SHOW:
            vals = group_m(runs if source is None else source, names, rnd)
            if vals:
                w.append(f'| R{rnd} | {len(vals)} | {fmt(pct(vals, .1))} | {fmt(pct(vals, .5))} | {fmt(pct(vals, .9))} |')
        w.append('')

    w.append('## M yüzdelikleri (yalnız o round\'a ulaşan run\'lar)\n')
    m_table('Karışık nüfus (dört yön, ışınlanan nişan: üst sınır)', POPULATION)
    if walking:
        m_table('Karışık nüfus, gezen imleç (insana daha yakın)', POPULATION, walking)
    m_table(SEEKER, (SEEKER,))
    m_table(IGNORER, (IGNORER,))

    # 3. dönem sonu aşımı
    w.append('## Dönem sonu aşımı (dönem puanı ÷ kota, dönemin son round\'unda)\n')
    w.append('| Dönem | Son round | Kota | Nüfus P10 | P50 | P90 | Gezen P50 | Arayan P50 | Yok sayan P50 |')
    w.append('|---|---|---|---|---|---|---|---|---|')
    ends = defaultdict(lambda: defaultdict(list))
    targets = {}
    for (pol, seed, label, loadout), rr in list(runs.items()) + list(walking.items()):
        if 'gezen' in label:
            pol = 'gezen'
        periods = defaultdict(list)
        for rnd, r in rr.items():
            periods[int(r['period'])].append(rnd)
        for p, rnds in periods.items():
            last = max(rnds)
            r = rr[last]
            tgt = f(r, 'segTarget')
            if tgt > 1:
                targets[p] = (last, tgt)
                ends[p][pol].append(f(r, 'segScore') / tgt)
    for p in sorted(ends):
        pop = [x for pol in POPULATION for x in ends[p].get(pol, [])]
        last, tgt = targets.get(p, (0, 0))
        w.append(f'| P{p} | R{last} | {int(tgt)} | {fmt(pct(pop, .1))} | {fmt(pct(pop, .5))} | {fmt(pct(pop, .9))} | '
                 f'{fmt(pct(ends[p].get("gezen", []), .5))} | {fmt(pct(ends[p].get(SEEKER, []), .5))} | {fmt(pct(ends[p].get(IGNORER, []), .5))} |')
    w.append('')

    # 3b. Kırılmalar (5 Aralık, GPT incelemesi): dönem sonu TOPLAM aşımı ≥ 8×. Kırılma zamanı dönemin son round'udur (R30'da biten
    # dönemdeki kırılma R30 sayılır). Round başına M'den ayrı bir ölçü: M o round'un puan/sn'sini, bu dönem toplamını ölçer.
    breaks = []
    for (pol, seed, label, loadout), rr in list(runs.items()) + list(walking.items()):
        periods = defaultdict(list)
        for rnd, r in rr.items():
            periods[int(r['period'])].append(rnd)
        for p, rnds in periods.items():
            last = max(rnds)
            tgt = f(rr[last], 'segTarget')
            if tgt > 1 and f(rr[last], 'segScore') / tgt >= 8:
                breaks.append((label, pol, seed, p, last, f(rr[last], 'segScore') / tgt))
    w.append('## Kırılmalar (dönem sonu toplam aşımı ≥ 8×; kırılma zamanı = dönemin son round\'u)\n')
    if breaks:
        w.append('| Kol | Politika | Tohum | Dönem | Round | Aşım |')
        w.append('|---|---|---|---|---|---|')
        for b in sorted(breaks, key=lambda b: (b[4], b[1], b[2])):
            w.append(f'| {b[0]} | {b[1]} | {b[2]} | P{b[3]} | R{b[4]} | {fmt(b[5])}× |')
    else:
        w.append('Yok.')
    w.append('')

    # 4. puan kaynakları
    def shares(names):
        acc = [defaultdict(float) for _ in PHASES]
        for (pol, seed, label, loadout), rr in runs.items():
            if pol not in names:
                continue
            for rnd, r in rr.items():
                ph = phase_of(rnd)
                if ph is None:
                    continue
                a = acc[ph]
                total = sum(f(r, 'sc' + x, 0) for x in RARITY)
                a['total'] += total
                for x in RARITY:
                    a['r' + x] += f(r, 'sc' + x, 0)
                for s in SIZES:
                    a[s] += f(r, 'sc' + s, 0)
                a['direct'] += f(r, 'scDirect', 0)
                a['behavior'] += f(r, 'scBehavior', 0)
                a['reward'] += f(r, 'scReward', 0)
                a['resonant'] += f(r, 'scResonant', 0)
                n = sum(f(r, 'hv' + s, 0) for s in SIZES)
                if n > 0:
                    a['bucket'] += f(r, 'bucketAvg', 0) * n
                    a['res'] += f(r, 'resAvg', 0) * n
                    a['n'] += n
                a['energy'] += f(r, 'energyUnder', 0)
                a['scoreRes'] += f(r, 'scoreResPlanters', 0)
                a['rows'] += 1
        return acc

    def share_table(title, names):
        acc = shares(names)
        w.append(f'### {title}\n')
        w.append('| | ' + ' | '.join(f'R{a}–{b}' for a, b in PHASES) + ' |')
        w.append('|---' * (len(PHASES) + 1) + '|')

        def line(label, fn):
            w.append(f'| {label} | ' + ' | '.join(fn(a) for a in acc) + ' |')

        def share(key):
            return lambda a: fmt(100 * a[key] / a['total'], 0) + ' %' if a['total'] > 0 else '—'
        for x in RARITY:
            line(f'Puan: {x}', share('r' + x))
        for s in SIZES:
            line(f'Puan: {s[1:]} hücreli saksı', share(s))
        line('Puan: doğrudan öldürme', share('direct'))
        line('Puan: davranış öldürmesi', share('behavior'))
        line('Puan: Sınama ödülü etkisi', share('reward'))
        line('Puan: rezonanslı hasat', share('resonant'))
        line('Ort. saksı kovası (1 + HR + Energy)', lambda a: fmt(a['bucket'] / a['n']) if a['n'] else '—')
        line('Ort. puan rezonansı', lambda a: fmt(a['res'] / a['n']) if a['n'] else '—')
        line('Ort. saksı altı Energy (round sonu)', lambda a: fmt(a['energy'] / a['rows'], 1) if a['rows'] else '—')
        line('Ort. puan rezonanslı saksı', lambda a: fmt(a['scoreRes'] / a['rows'], 1) if a['rows'] else '—')
        w.append('')

    w.append('## Puan kaynakları (faz toplamı)\n')
    share_table('Karışık nüfus', POPULATION)
    share_table(SEEKER, (SEEKER,))
    share_table(IGNORER, (IGNORER,))

    # 4b. seçim kolu
    if picks:
        w.append('## Çiftçi ve tırpan (seçim kolu; nüfusa katılmaz, tohum 100)\n')
        w.append('| Politika | Çiftçi + tırpan | Sonuç | Son round | M R15 | M R25 | M R40 | P9 aşımı |')
        w.append('|---|---|---|---|---|---|---|---|')
        for k in sorted(picks, key=lambda k: (k[3], k[0])):
            rr = picks[k]
            rnd, res = OUTCOMES.get(k, (max(rr), ''))
            p9 = [rr[r] for r in sorted(rr) if int(rr[r]['period']) == 9]
            over = f(p9[-1], 'segScore') / f(p9[-1], 'segTarget') if p9 and f(p9[-1], 'segTarget', 0) > 1 else float('nan')
            w.append(f'| {k[0]} | {k[3]} | {res or "—"} | R{rnd} | {fmt(f(rr.get(15, {}), "M"))} | {fmt(f(rr.get(25, {}), "M"))} | '
                     f'{fmt(f(rr.get(40, {}), "M"))} | {fmt(over)} |')
        w.append('')

    # 5. alarmlar
    w.append('## Alarm tablosu (eşikler öneri; Docs/Kirilma-Tasarimi.md)\n')
    w.append('| Alarm | Eşik | Sonuç | Ayrıntı |')
    w.append('|---|---|---|---|')
    par = [(rnd, pct(group_m(runs, POPULATION, rnd), .5)) for rnd in range(11, 51)]
    par_hit = [f'R{r} {fmt(m)}' for r, m in par if not math.isnan(m) and m > 1]
    w.append(f'| Par kırık | Nüfus P50 M > +1 (R10 sonrası) | {"AŞILDI" if par_hit else "geçti"} | {len(par_hit)} round; ilk: {", ".join(par_hit[:4]) or "—"} |')
    early = [(rnd, pct(group_m(runs, POPULATION + (SEEKER,), rnd), .9)) for rnd in range(1, 25)]
    early_hit = [f'R{r} {fmt(m)}' for r, m in early if not math.isnan(m) and m > 3]
    w.append(f'| Erken kırılma | P90 M > +3 (R25 öncesi; nüfus + arayan) | {"AŞILDI" if early_hit else "geçti"} | {", ".join(early_hit[:4]) or "—"} |')
    window = [(rnd, pct(group_m(runs, POPULATION + (SEEKER,), rnd), .9)) for rnd in range(30, 41)]
    best = max((m for _, m in window if not math.isnan(m)), default=float('nan'))
    w.append(f'| Kırılma penceresi (round M) | P90 M ≥ +3, R30–R40 | {"var" if best >= 3 else "yok"} | en yüksek P90 {fmt(best)} |')
    def broke(names, lo, hi):
        return sorted({(b[1], b[2]) for b in breaks if b[1] in names and 'gezen' not in b[0] and lo <= b[4] <= hi})
    for title, names, n in (('nüfus', POPULATION, sum(1 for k in runs if k[0] in POPULATION)),
                            ('arayan', (SEEKER,), sum(1 for k in runs if k[0] == SEEKER))):
        early_b, window_b = broke(names, 1, 24), broke(names, 30, 40)
        w.append(f'| Erken kırılma (dönem sonu, {title}) | ≥ 8× bir dönem R25 öncesi | {"VAR" if early_b else "yok"} | '
                 f'{len(early_b)}/{n} run: {", ".join(f"{p} {s}" for p, s in early_b) or "—"} |')
        w.append(f'| Kırılma penceresi (dönem sonu, {title}) | ≥ 8× bir dönem R30–R40 (hedef: ~%10) | {len(window_b)}/{n} run | '
                 f'{", ".join(f"{p} {s}" for p, s in window_b) or "—"} |')
    def growth(names):
        a = pct([math.log2(f(rr[35], 'scorePerSec')) for k, rr in runs.items() if k[0] in names and 35 in rr and f(rr[35], 'scorePerSec') > 0], .9)
        b = pct([math.log2(f(rr[50], 'scorePerSec')) for k, rr in runs.items() if k[0] in names and 50 in rr and f(rr[50], 'scorePerSec') > 0], .9)
        return b - a
    req = required_table(rows)
    demand = math.log2(req[max(req)] / req[11]) if req and 11 in req and max(req) in req else float('nan')
    g = growth(POPULATION + (SEEKER,))
    w.append(f'| Geç büyüme | P90 puan/sn büyümesi R35→R50 ≥ talep büyümesi | {"geçti" if g >= demand else "AŞILDI"} | güç {fmt(g)} · talep {fmt(demand)} ikilenme |')
    for (a, b) in PHASES:
        s = pct([m for rnd in range(a, b + 1) for m in group_m(runs, (SEEKER,), rnd)], .5)
        i = pct([m for rnd in range(a, b + 1) for m in group_m(runs, (IGNORER,), rnd)], .5)
        w.append(f'| Arayan − yok sayan (R{a}–{b}) | bilgi | {fmt(s - i)} | arayan P50 {fmt(s)} · yok sayan P50 {fmt(i)} |')
    w.append('')
    w.append('Not: M yalnız o round\'a ulaşan run\'lardan; kaybeden run\'lar sonraki round\'larda yok (hayatta kalan yanlılığı).\n')
    write(out, w)


def kol(path, base_path, out):
    rows = read(path)
    req = required_table(read(base_path))
    runs = by_run(rows)
    # politika + tohum → kol → round → log2(puan/sn)
    table = defaultdict(lambda: defaultdict(dict))
    for (pol, seed, label, loadout), rr in runs.items():
        lever = label.split('kapalı:')[-1].strip() if 'kapalı:' in label else label
        for rnd, r in rr.items():
            sps = f(r, 'scorePerSec')
            if sps > 0:
                table[(pol, seed)][lever][rnd] = math.log2(sps)
    levers = sorted({lv for d in table.values() for lv in d if lv != '-'})
    w = ['# Kırılma Ölçer — kol kapatma\n',
         f'Kaynak: `{path}` (hedefsiz) · karşılaştırma kolu "kapalı: -" (aynı politika ve tohum). Değer: log2(puan/sn hepsi açık ÷ '
         'kol kapalı), yani kolun o fazda kazandırdığı ikilenme (M birimi). Faz değeri: fazdaki round\'ların ortalaması, sonra run\'ların '
         'medyanı. Pay: kolun değeri ÷ bütün kolların değerlerinin toplamı (etkileşim yok sayılır; toplam %100 olmayabilir).\n']
    vals = {lv: [[] for _ in PHASES] for lv in levers}
    for key, d in table.items():
        base = d.get('-')
        if not base:
            continue
        for lv in levers:
            off = d.get(lv)
            if not off:
                continue
            for i, (a, b) in enumerate(PHASES):
                diffs = [base[r] - off[r] for r in range(a, b + 1) if r in base and r in off]
                if diffs:
                    vals[lv][i].append(sum(diffs) / len(diffs))
    med = {lv: [pct(v, .5) for v in vals[lv]] for lv in levers}
    totals = [sum(max(0.0, med[lv][i]) for lv in levers if not math.isnan(med[lv][i])) for i in range(len(PHASES))]
    w.append('| Kol | ' + ' | '.join(f'R{a}–{b}' for a, b in PHASES) + ' |')
    w.append('|---' * (len(PHASES) + 1) + '|')
    for lv in levers:
        cells = []
        for i in range(len(PHASES)):
            m = med[lv][i]
            share = 100 * max(0.0, m) / totals[i] if totals[i] > 0 and not math.isnan(m) else float('nan')
            cells.append(f'{fmt(m)} ({fmt(share, 0)} %)')
        w.append(f'| {lv} | ' + ' | '.join(cells) + ' |')
    w.append('')
    w.append('Alarm: bir kol bir fazda payın %50\'sinden fazlası → baskın; %40 üstü uyarı.\n')
    if req:
        w.append('Kota tablosu (tabandan): ' + ', '.join(f'P{p} {fmt(v, 3)} puan/sn' for p, v in sorted(req.items())) + '\n')
    write(out, w)


FAMILIES = {'hilal': ('hilal_darbesi', 'buyuyen_ay', 'dolunay'), 'anten': ('elektrik_anteni', 'iletken_hat', 'kapali_devre')}


def catal(path, base_path, out):
    """Çatal: "al: <ödül>" ya da "aile: <aile>" kolundaki her run, aynı politika + tohumlu taban run'ıyla eşleşir. İkisi ödülün ilk
    alındığı ana kadar birebir aynıdır (aynı tohum); fark o andan sonraki karardır."""
    arms = by_run(read(path))
    base = {k: v for k, v in by_run(read(base_path)).items() if k[2] == 'taban'}
    rewards = read(path.replace('.csv', '_rewards.csv'))
    taken = defaultdict(list)
    offered, chosen = defaultdict(int), defaultdict(int)
    for r in rewards:
        taken[(r['policy'], r['seed'], r['label'])].append((int(r['round']), r['chosen']))
        for o in r['offered'].split():
            offered[(r['label'], o)] += 1
        chosen[(r['label'], r['chosen'])] += 1

    def outcome(k):
        rnd, res = OUTCOMES.get(k, (0, ''))
        return 'kazandı' if 'KAZANDI' in res else ('kaybetti R' + str(rnd)) if ('KOTA' in res or 'BOSS' in res) else (res or '—')

    def d(a, b, rnd):
        if rnd in a and rnd in b and f(a[rnd], 'scorePerSec') > 0 and f(b[rnd], 'scorePerSec') > 0:
            return math.log2(f(a[rnd], 'scorePerSec') / f(b[rnd], 'scorePerSec'))
        return float('nan')

    w = ['# Kırılma Ölçer — çatal karşılaştırması\n',
         f'Kaynak: `{path}` ↔ taban `{base_path}`. Aynı politika ve tohum; iki run ödülün ilk alındığı ana kadar birebir aynı. '
         'ΔM = log2(puan/sn: ödülü alan ÷ almayan), aynı round, ikisi de hayattayken. Bot ölçümü.\n']
    for label in sorted({k[2] for k in arms}):
        ids = FAMILIES.get(label.split(':', 1)[1].strip(), None) if label.startswith('aile:') else (label.split(':', 1)[1].strip(),)
        w.append(f'## {label}\n')
        w.append('Teklif / alınma: ' + ', '.join(f'{i} {offered[(label, i)]} / {chosen[(label, i)]}' for i in ids) + '\n')
        w.append('| Politika | Tohum | İlk alış | Taban | Alan eş | ΔM sonraki 4 round | ΔM R25 | ΔM R40 | ΔM R50 |')
        w.append('|---|---|---|---|---|---|---|---|---|')
        agg = defaultdict(list); flips = [0, 0]; n = took = 0
        for k in sorted(k for k in arms if k[2] == label):
            a = arms[k]; bk = (k[0], k[1], 'taban', k[3]); b = base.get(bk)
            if b is None:
                continue
            n += 1
            fork = min((rnd for rnd, c in taken[(k[0], k[1], label)] if c in ids), default=None)
            if fork is not None:
                took += 1
            nxt = [d(a, b, r) for r in range(fork + 1, fork + 5)] if fork else []
            nxt = [x for x in nxt if not math.isnan(x)]
            dn = sum(nxt) / len(nxt) if nxt else float('nan')
            d25, d40, d50 = (d(a, b, r) if fork and r > fork else float('nan') for r in (25, 40, 50))
            for key, v in (('next', dn), ('25', d25), ('40', d40), ('50', d50)):
                if not math.isnan(v):
                    agg[key].append(v)
            ob, oa = outcome(bk), outcome(k)
            if ob != 'kazandı' and oa == 'kazandı':
                flips[0] += 1
            if ob == 'kazandı' and oa != 'kazandı':
                flips[1] += 1
            w.append(f'| {k[0]} | {k[1]} | {("R" + str(fork)) if fork else "alınmadı"} | {ob} | {oa} | {fmt(dn)} | {fmt(d25)} | {fmt(d40)} | {fmt(d50)} |')
        w.append('')
        w.append(f'**Özet:** {n} çift · ödül {took}/{n} run\'da alındı · kaybeden tabandan kazanan eşe {flips[0]}, kazanan tabandan kaybeden eşe {flips[1]} · '
                 f'ΔM medyanı: sonraki 4 round {fmt(pct(agg["next"], .5))}, R25 {fmt(pct(agg["25"], .5))}, R40 {fmt(pct(agg["40"], .5))}, R50 {fmt(pct(agg["50"], .5))}\n')
    write(out, w)


def write(out, lines):
    text = '\n'.join(lines) + '\n'
    if out:
        io.open(out, 'w', encoding='utf-8', newline='\n').write(text)
        print('yazıldı:', out)
    else:
        sys.stdout.reconfigure(encoding='utf-8')
        print(text)


if __name__ == '__main__':
    if len(sys.argv) >= 3 and sys.argv[1] == 'taban':
        taban(sys.argv[2], sys.argv[3] if len(sys.argv) > 3 else None)
    elif len(sys.argv) >= 4 and sys.argv[1] == 'kol':
        kol(sys.argv[2], sys.argv[3], sys.argv[4] if len(sys.argv) > 4 else None)
    elif len(sys.argv) >= 4 and sys.argv[1] == 'catal':
        catal(sys.argv[2], sys.argv[3], sys.argv[4] if len(sys.argv) > 4 else None)
    else:
        print(__doc__)
