"""Kırılma Ölçer çözümleyicisi (Aralık 2026, Docs/Kirilma-Tasarimi.md §7).

  python analyze.py taban <BalanceRuns_kirilmaTaban.csv> [çıktı.md]
  python analyze.py kol   <BalanceRuns_kirilmaKol.csv> <BalanceRuns_kirilmaTaban.csv> [çıktı.md]
  python analyze.py catal <BalanceRuns_kirilmaCatal.csv> <BalanceRuns_kirilmaTaban.csv> [çıktı.md]   (yanında _rewards.csv gerekir)
  python analyze.py butce <BalanceRuns_kirilmaButce.csv> <BalanceRuns_kirilmaTaban.csv> <BalanceRuns_kirilmaErken_buys.csv> [çıktı.md]
  python analyze.py deney <BalanceRuns_<kol>.csv> <BalanceRuns_kirilmaTaban.csv> <BalanceRuns_kirilmaErken_buys.csv> [çıktı.md]   (ekonomi deneyleri; yanında _buys ve _nodes)
  python analyze.py birlesik <kol1.csv> <taban1.csv> <taban1_buys.csv> [<kol2.csv> <taban2.csv> <taban2_buys.csv> ...] [çıktı.md]
      (bir deney kolunun tohum grupları birlikte; asıl ölçü dönem sonu kota / Sınama oranının eşleşmeli farkı)
  python analyze.py karar_an <BalanceRuns_kararAn.csv> [çıktı.md]   (karar anının tarlası, sonuç yok; çıktı adıyla bir klasöre SVG şemalar)
  python analyze.py karar <BalanceRuns_kararCatal.csv> [çıktı.md]     (karar anı çatalı: Hızlı Bilek ↔ Elektrik Anteni, 5 akış; yanında _cells.csv)
  python analyze.py karar3 <BalanceRuns_kararCatal.csv> <BalanceRuns_kararSerbest.csv> [çıktı.md]   (üç kol: bilek / anten + şerit / anten + normal yerleşim)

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

KARAR_K = 5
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


def butce(path, base_path, base_buys_path, out):
    """Bütçe deneyi (11 Aralık): taban nüfusunun aynı 40 run'ı; tek fark R8–R16'da 1×3 ve 2×2 alımında botun saksı bütçesinin
    gevşemesi. Taban sonucu kirilmaTaban'dan, taban alışveriş kaydı kirilmaErken'den alınır (ikisi R1–R16'da birebir aynı).
    Alışveriş kaydındaki round, mağazadan önce biten round'dur; saksı bir sonraki round'dan itibaren üretir."""
    new = {k: v for k, v in by_run(read(path)).items() if k[0] in POPULATION}
    base = {k: v for k, v in by_run(read(base_path)).items() if k[2] == 'taban' and k[0] in POPULATION}
    new_buys, base_buys = read(path.replace('.csv', '_buys.csv')), read(base_buys_path)

    def first_big(buys, pol, seed):
        rs = [int(b['round']) for b in buys if b['policy'] == pol and b['seed'] == seed and b['planter'] in ('1x3', '2x2') and int(b['bought']) > 0]
        return min(rs) if rs else None

    def relaxed(pol, seed):
        # relaxedBought sütunu 11 Aralık'tan sonraki kayıtlarda var; eskilerde sayılamaz ("reason" alımdan sonra ezilebilir).
        if new_buys and 'relaxedBought' not in new_buys[0]:
            return '—'
        return sum(int(b['relaxedBought'] or 0) for b in new_buys if b['policy'] == pol and b['seed'] == seed)

    def result(k):
        rnd, res = OUTCOMES.get(k, (0, ''))
        lost = 'KOTA' in res or 'BOSS' in res
        return rnd, lost, ('kazandı' if 'KAZANDI' in res else f'kaybetti R{rnd}' if lost else (res or '—'))

    def window(rr, start):
        """start round'undan (saksının ilk ürettiği round) o round'un dönem sonuna kadar: büyük saksı puanı ve dönem aşımı."""
        if start is None or start not in rr:
            return float('nan'), float('nan'), None
        period = rr[start]['period']
        rounds = [r for r in rr if rr[r]['period'] == period and r >= start]
        end = max(rounds)
        big = sum(f(rr[r], 'scS3', 0) + f(rr[r], 'scS4', 0) for r in rounds)
        tgt = f(rr[end], 'segTarget')
        return big, (f(rr[end], 'segScore') / tgt if tgt > 1 else float('nan')), end

    pairs = []
    for k, rr in new.items():
        bk = (k[0], k[1], 'taban', k[3])
        if bk not in base:
            continue
        b_rnd, b_lost, b_txt = result(bk)
        n_rnd, n_lost, n_txt = result(k)
        fb, fn = first_big(base_buys, k[0], k[1]), first_big(new_buys, k[0], k[1])
        start = (fn + 1) if fn is not None else None
        nb, no, end = window(rr, start)
        bb, bo, _ = window(base[bk], start)
        pairs.append(dict(pol=k[0], seed=k[1], b_txt=b_txt, n_txt=n_txt, b_out=b_lost and b_rnd <= 16, n_out=n_lost and n_rnd <= 16,
                          b_lost=b_lost, n_lost=n_lost, fb=fb, fn=fn, relaxed=relaxed(k[0], k[1]), nb=nb, bb=bb, no=no, bo=bo, end=end))

    w = ['# Kırılma Ölçer — bütçe deneyi\n',
         f'Kaynak: `{path}` ↔ taban `{base_path}` (sonuç) ve `{base_buys_path}` (alışveriş). Aynı 4 politika × 10 tohum. Tek fark: sıradaki '
         'round R8–R16 iken 1×3 ve 2×2 alımında botun saksı bütçesi aranmaz (kasa yetiyorsa alınır). Fiyat, kaynak, kota ve yer kuralı aynı. '
         'İlk büyük saksı: 1×3 ya da 2×2\'nin ilk alındığı mağaza (round sonu; saksı bir sonraki round üretir). Büyük saksı puanı: o andan '
         'dönemin son round\'una kadar 3 ve 4 hücreli saksıların puanı.\n']
    groups = (('Eskiden R16\'ya kadar elenen run\'lar', [p for p in pairs if p['b_out']]),
              ('Eskiden R16\'yı geçen run\'lar', [p for p in pairs if not p['b_out']]))
    for title, ps in groups:
        w.append(f'## {title} ({len(ps)})\n')
        w.append('| Politika | Tohum | Taban | Gevşek | İlk büyük saksı (taban → gevşek) | Gevşek alım | Büyük saksı puanı dönem sonuna kadar (taban → gevşek) | Dönem aşımı (taban → gevşek) |')
        w.append('|---|---|---|---|---|---|---|---|')
        for p in sorted(ps, key=lambda p: (p['pol'], int(p['seed']))):
            fb = f'R{p["fb"]}' if p['fb'] is not None else 'yok'
            fn = f'R{p["fn"]}' if p['fn'] is not None else 'yok'
            span = f' (R{p["fn"] + 1}–R{p["end"]})' if p['end'] else ''
            w.append(f'| {p["pol"]} | {p["seed"]} | {p["b_txt"]} | {p["n_txt"]} | {fb} → {fn} | {p["relaxed"]} | '
                     f'{fmt(p["bb"], 0)} → {fmt(p["nb"], 0)}{span} | {fmt(p["bo"])} → {fmt(p["no"])} |')
        w.append('')
    lost = groups[0][1]; passed = groups[1][1]
    rescued = [p for p in lost if not p['n_out']]
    broken = [p for p in passed if p['n_out']]
    later = [p for p in passed if not p['n_out'] and p['n_lost'] and not p['b_lost']]
    changed = rescued + broken
    earlier = [p['fb'] - p['fn'] for p in changed if p['fb'] is not None and p['fn'] is not None]
    never_base = sum(1 for p in changed if p['fb'] is None and p['fn'] is not None)
    w.append('## Üç soru\n')
    w.append(f'1. **Eskiden elenen {len(lost)} run\'ın {len(rescued)} tanesi R16\'yı geçti.** '
             f'Bunların {sum(1 for p in rescued if p["n_txt"] == "kazandı")} tanesi run\'ı kazandı.')
    w.append(f'2. **Eskiden geçen {len(passed)} run\'ın {len(broken)} tanesi bu kez R16\'ya kadar elendi**; '
             f'{len(later)} tanesi R16\'yı geçip sonra kaybetti (tabanda kazanıyordu).')
    w.append(f'3. **Sonucu değişen {len(changed)} run:** ilk büyük saksı medyan {fmt(pct(earlier, .5), 0)} round erken alındı'
             f'{f" ({never_base} run tabanda hiç almamıştı)" if never_base else ""}; dönem sonuna kadar büyük saksı puanı medyan '
             f'{fmt(pct([p["bb"] for p in changed], .5), 0)} → {fmt(pct([p["nb"] for p in changed], .5), 0)}.\n')
    write(out, w)


def deney(path, base_path, base_buys_path, out):
    """Deney kolu ↔ taban (11 Aralık, ekonomi deneyleri): aynı 40 run (4 yön × 10 tohum). Başarı ölçüsü: tabanda R13'te kaybeden run'ların
    kaçı R13'ü ve R20'yi geçti. Yanında: ilk 1×3'ün round'u (mağaza; saksı bir sonraki round üretir), R16'ya kadar alınan ağaç kademesi ve
    ağaca harcanan altın, eskiden geçenlerden elenenler ve her kaybın nedeni (kota / Sınama / ikisi, kayıp round'undaki satırdan)."""
    new = {k: v for k, v in by_run(read(path)).items() if k[0] in POPULATION}
    base = {k: v for k, v in by_run(read(base_path)).items() if k[2] == 'taban' and k[0] in POPULATION}
    new_buys, base_buys = read(path.replace('.csv', '_buys.csv')), read(base_buys_path)
    new_nodes = read(path.replace('.csv', '_nodes.csv'))
    base_nodes = [n for n in read(base_path.replace('.csv', '_nodes.csv')) if n['label'] == 'taban']

    def first3(buys, pol, seed):
        rs = [int(b['round']) for b in buys if b['policy'] == pol and b['seed'] == seed and b['planter'] == '1x3' and int(b['bought']) > 0]
        return min(rs) if rs else None

    def tree(nodes, pol, seed, upto=16):
        sel = [n for n in nodes if n['policy'] == pol and n['seed'] == seed and int(n['round']) <= upto]
        return len(sel), sum(float(n['cost']) for n in sel if n['currency'] == 'Gold')

    def result(k, rr):
        rnd, res = OUTCOMES.get(k, (0, ''))
        lost = 'KOTA' in res or 'BOSS' in res
        cause = ''
        if lost and rnd in rr:
            r = rr[rnd]
            q = f(r, 'segScore') / f(r, 'segTarget') if f(r, 'segTarget', 0) > 1 else float('nan')
            b = f(r, 'bossScore') / f(r, 'bossTarget') if f(r, 'bossTarget', 0) > 0 else float('nan')
            fails = [n for n, v in (('kota', q), ('Sınama', b)) if not math.isnan(v) and v < 1]
            cause = ' + '.join(fails) or '?'
        return rnd, lost, ('kazandı' if 'KAZANDI' in res else f'R{rnd} ({cause})' if lost else (res or '—'))

    pairs = []
    for k, rr in new.items():
        bk = (k[0], k[1], 'taban', k[3])
        if bk not in base:
            continue
        b_rnd, b_lost, b_txt = result(bk, base[bk])
        n_rnd, n_lost, n_txt = result(k, rr)
        tb, gb = tree(base_nodes, k[0], k[1])
        tn, gn = tree(new_nodes, k[0], k[1])
        pairs.append(dict(pol=k[0], seed=k[1], b_rnd=b_rnd, b_lost=b_lost, b_txt=b_txt, n_rnd=n_rnd, n_lost=n_lost, n_txt=n_txt,
                          f3b=first3(base_buys, k[0], k[1]), f3n=first3(new_buys, k[0], k[1]), tb=tb, tn=tn, gb=gb, gn=gn,
                          g12b=tree(base_nodes, k[0], k[1], 12)[1], g12n=tree(new_nodes, k[0], k[1], 12)[1]))

    def passed(p, rnd, arm):
        lost, at = (p['n_lost'], p['n_rnd']) if arm == 'n' else (p['b_lost'], p['b_rnd'])
        return not (lost and at <= rnd)

    label = next(iter(new))[2] if new else '?'
    w = ['# Kırılma Ölçer — deney kolu ↔ taban\n',
         f'Kol: **{label}** · kaynak `{path}` ↔ taban `{base_path}` (sonuç, ağaç) ve `{base_buys_path}` (alışveriş). Aynı 4 yön × 10 tohum. '
         'Kayıp nedeni kayıp round\'undaki satırdan: dönem kotası ve / veya Sınama hedefi < 1×. İlk 1×3: alındığı mağaza (round sonu). '
         'Ağaç: R16\'ya kadar alınan kademe sayısı ve altın.\n',
         '| Politika | Tohum | Taban | Kol | İlk 1×3 (taban → kol) | Ağaç kademesi R16 (taban → kol) | Ağaca altın R16 (taban → kol) |',
         '|---|---|---|---|---|---|---|']
    for p in sorted(pairs, key=lambda p: (p['pol'], int(p['seed']))):
        f3b = f'R{p["f3b"]}' if p['f3b'] is not None else 'yok'
        f3n = f'R{p["f3n"]}' if p['f3n'] is not None else 'yok'
        w.append(f'| {p["pol"]} | {p["seed"]} | {p["b_txt"]} | {p["n_txt"]} | {f3b} → {f3n} | {p["tb"]} → {p["tn"]} | {p["gb"]:.0f} → {p["gn"]:.0f} |')
    w.append('')
    r13 = [p for p in pairs if p['b_lost'] and p['b_rnd'] == 13]
    r13_pass13 = [p for p in r13 if passed(p, 13, 'n')]
    r13_pass20 = [p for p in r13 if passed(p, 20, 'n')]
    old_pass16 = [p for p in pairs if passed(p, 16, 'b')]
    old_pass_lost = [p for p in old_pass16 if p['n_lost'] and not (p['b_lost'] and p['b_rnd'] <= p['n_rnd'])]

    def dist(arm):
        wins = sum(1 for p in pairs if (p['n_txt'] if arm == 'n' else p['b_txt']) == 'kazandı')
        rounds = sorted(p['n_rnd'] if arm == 'n' else p['b_rnd'] for p in pairs if (p['n_lost'] if arm == 'n' else p['b_lost']))
        c = defaultdict(int)
        for r in rounds:
            c[r] += 1
        return wins, ', '.join(f'R{r}: {n}' for r, n in sorted(c.items()))
    earlier = [p['f3b'] - p['f3n'] for p in pairs if p['f3b'] is not None and p['f3n'] is not None]
    wb, db = dist('b'); wn, dn = dist('n')
    w.append('## Özet\n')
    w.append(f'- **Başarı ölçüsü:** Tabanda R13\'te kaybeden {len(r13)} run\'ın {len(r13_pass13)} tanesi R13\'ü, **{len(r13_pass20)} tanesi R20\'yi de** geçti.')
    w.append(f'- **Eskiden geçenler:** Tabanda R16\'yı geçen {len(old_pass16)} run\'ın {len(old_pass_lost)} tanesi kolda daha erken ya da yeni kaybetti.')
    w.append(f'- **İlk 1×3:** {sum(1 for p in pairs if p["f3b"] is None)} → {sum(1 for p in pairs if p["f3n"] is None)} run hiç almadı; '
             f'alan run\'larda medyan {fmt(pct(earlier, .5), 1)} round erken (pozitif = kolda daha erken).')
    both16 = [p for p in pairs if passed(p, 16, 'b') and passed(p, 16, 'n')]
    w.append(f'- **Ağaç:** R12\'ye kadar ağaca altın medyanı (bütün run\'lar) {fmt(pct([p["g12b"] for p in pairs], .5), 0)} → '
             f'{fmt(pct([p["g12n"] for p in pairs], .5), 0)}; R16\'ya kadar (iki kolda da R16\'yı geçen {len(both16)} run) kademe medyanı '
             f'{fmt(pct([p["tb"] for p in both16], .5), 0)} → {fmt(pct([p["tn"] for p in both16], .5), 0)}, altın medyanı '
             f'{fmt(pct([p["gb"] for p in both16], .5), 0)} → {fmt(pct([p["gn"] for p in both16], .5), 0)}. '
             '(Tablodaki R16 sütunu R16\'dan önce kaybeden run\'da kayıp round\'unda durur; özet bu yüzden kesilmeyen ölçüyü kullanır.)')
    w.append(f'- **Kazanç:** taban {wb}/40 ({db}) → kol {wn}/40 ({dn}).\n')
    write(out, w)



def sign_p(k, n):
    """İki yönlü işaret testi (binom, p = 0,5): n eşleşmenin k'si bir yönde."""
    if n == 0:
        return 1.0
    k = min(k, n - k)
    return min(1.0, 2 * sum(math.comb(n, i) for i in range(k + 1)) / 2 ** n)


def birlesik(triplets, out):
    """Bir deney kolunun birden çok tohum grubundaki sonucu, eşleşmeli (11 Aralık). Her üçlü: kol.csv, taban.csv, taban_buys.csv.
    Sonuç sayıları (kazanç, R13 / R16 / R20 geçişi) 40 run'da tohum şansıyla birkaç run oynar; asıl ölçü sürekli ve eşleşmeli:
    aynı run'ın dönem sonu kota oranı ve Sınama oranı, log2(kol ÷ taban), işaret sayısı ve işaret testi."""
    ends = (10, 13, 16, 20, 23, 26, 30)
    pairs, groups = [], []

    def surv(k):
        rnd, res = OUTCOMES.get(k, (0, ''))
        return 51 if 'KAZANDI' in res else rnd

    def first3(buys, pol, seed):
        rs = [int(b['round']) for b in buys if b['policy'] == pol and b['seed'] == seed and b['planter'] == '1x3' and int(b['bought']) > 0]
        return min(rs) if rs else None

    def gold(nodes, pol, seed, upto):
        return sum(float(n['cost']) for n in nodes if n['policy'] == pol and n['seed'] == seed and int(n['round']) <= upto and n['currency'] == 'Gold')

    def ratio(r, a, b):
        t = f(r, b, 0)
        v = f(r, a) / t if t > 0 else float('nan')
        return v if v > 0 else float('nan')

    for arm, base, base_buys in triplets:
        OUTCOMES.clear()
        new = {k: v for k, v in by_run(read(arm)).items() if k[0] in POPULATION}
        bas = {k: v for k, v in by_run(read(base)).items() if k[2] == 'taban' and k[0] in POPULATION}
        nb, bb = read(arm.replace('.csv', '_buys.csv')), read(base_buys)
        nn = read(arm.replace('.csv', '_nodes.csv'))
        bn = [n for n in read(base.replace('.csv', '_nodes.csv')) if n['label'] == 'taban']
        seeds = sorted({int(k[1]) for k in new})
        name = f'{seeds[0]}–{seeds[-1]}' if seeds else '?'
        groups.append((name, arm, base))
        for k, rr in new.items():
            bk = (k[0], k[1], 'taban', k[3])
            if bk not in bas:
                continue
            p = dict(set=name, pol=k[0], seed=k[1], sb=surv(bk), sn=surv(k), fb=first3(bb, k[0], k[1]), fn=first3(nb, k[0], k[1]),
                     g12b=gold(bn, k[0], k[1], 12), g12n=gold(nn, k[0], k[1], 12),
                     g16b=gold(bn, k[0], k[1], 16), g16n=gold(nn, k[0], k[1], 16), q={}, s={})
            for R in ends:
                if R in rr and R in bas[bk]:
                    qd = math.log2(ratio(rr[R], 'segScore', 'segTarget') / ratio(bas[bk][R], 'segScore', 'segTarget'))
                    sd = math.log2(ratio(rr[R], 'bossScore', 'bossTarget') / ratio(bas[bk][R], 'bossScore', 'bossTarget'))
                    if not math.isnan(qd):
                        p['q'][R] = qd
                    if not math.isnan(sd):
                        p['s'][R] = sd
            pairs.append(p)

    def block(ps, title):
        n = len(ps)
        wb, wn = sum(p['sb'] == 51 for p in ps), sum(p['sn'] == 51 for p in ps)
        lo, sh = sum(p['sn'] > p['sb'] for p in ps), sum(p['sn'] < p['sb'] for p in ps)
        up = [p for p in ps if p['sb'] <= 20 < p['sn']]
        down = [p for p in ps if p['sn'] <= 20 < p['sb']]
        l13 = [p for p in ps if p['sb'] == 13]
        d = [p['fb'] - p['fn'] for p in ps if p['fb'] and p['fn']]
        both16 = [p for p in ps if p['sb'] > 16 and p['sn'] > 16]
        x = [f'### {title} ({n} eşleşme)\n',
             f'- **Kazanç:** {wb} → {wn}. Daha uzun yaşayan {lo}, daha kısa {sh}, aynı {n - lo - sh} (işaret testi p = {fmt(sign_p(lo, lo + sh), 3)}).',
             f'- **Geçiş:** R13 {sum(p["sb"] > 13 for p in ps)} → {sum(p["sn"] > 13 for p in ps)}, R16 {sum(p["sb"] > 16 for p in ps)} → '
             f'{sum(p["sn"] > 16 for p in ps)}, R20 {sum(p["sb"] > 20 for p in ps)} → {sum(p["sn"] > 20 for p in ps)}. R20 dönüşü: yeni geçen {len(up)} '
             f'(sonra kazanan {sum(p["sn"] == 51 for p in up)}), yeni kalan {len(down)} (p = {fmt(sign_p(len(up), len(up) + len(down)), 3)}). '
             f'R20 sonrası kayıp {sum(20 < p["sb"] < 51 for p in ps)} → {sum(20 < p["sn"] < 51 for p in ps)}.',
             f'- **R13\'te kaybedenler ({len(l13)}):** kolda R13\'ü geçen {sum(p["sn"] > 13 for p in l13)}, R20\'yi geçen {sum(p["sn"] > 20 for p in l13)}.',
             f'- **İlk 1×3:** hiç almayan {sum(p["fb"] is None for p in ps)} → {sum(p["fn"] is None for p in ps)}; iki kolda da alanlarda daha erken '
             f'{sum(v > 0 for v in d)}, aynı {sum(v == 0 for v in d)}, daha geç {sum(v < 0 for v in d)} (ortalama {fmt(sum(d) / len(d) if d else float("nan"))} round erken).',
             f'- **Ağaca altın:** R12\'ye kadar (bütün run\'lar) medyan {fmt(pct([p["g12b"] for p in ps], .5), 0)} → {fmt(pct([p["g12n"] for p in ps], .5), 0)}; '
             f'R16\'ya kadar (iki kolda da R16\'yı geçen {len(both16)}) {fmt(pct([p["g16b"] for p in both16], .5), 0)} → {fmt(pct([p["g16n"] for p in both16], .5), 0)}.\n',
             '| Dönem sonu | Run | Kota oranı log2(kol ÷ taban): ortalama · medyan | + / − | p | Sınama oranı log2: ortalama | + / − | p |',
             '|---|---|---|---|---|---|---|---|']
        for R in ends:
            qs = [p['q'][R] for p in ps if R in p['q']]
            ss = [p['s'][R] for p in ps if R in p['s']]
            if not qs:
                continue
            qp, qm = sum(v > 0 for v in qs), sum(v < 0 for v in qs)
            sp, sm = sum(v > 0 for v in ss), sum(v < 0 for v in ss)
            x.append(f'| R{R} | {len(qs)} | {fmt(sum(qs) / len(qs))} · {fmt(pct(qs, .5))} | {qp} / {qm} | {fmt(sign_p(qp, qp + qm), 3)} | '
                     f'{fmt(sum(ss) / len(ss)) if ss else "—"} | {sp} / {sm} | {fmt(sign_p(sp, sp + sm), 3) if ss else "—"} |')
        x.append('')
        return x

    w = ['# Kırılma Ölçer — deney kolu, tohum grupları birlikte\n',
         'Her satır aynı politika + tohumun iki kolu (eşleşme). Run\'lar tohuma göre belirlenimci; ama kolda küçük bir fark (ör. 10 altın) '
         'sonraki alımları ve rastgele sırayı değiştirir, run oradan sonra ayrı bir yol izler. Bu yüzden sonuç sayıları gürültülüdür; '
         'asıl ölçü dönem sonu kota ve Sınama oranının eşleşmeli farkıdır (log2: +0,15 ≈ %11 fazla puan). Dönem sonu satırı yalnız iki kolda da '
         'o round\'a ulaşan run\'larda vardır.\n',
         'Kaynaklar: ' + '; '.join(f'`{a}` ↔ `{b}`' for _, a, b in groups) + '\n']
    for name, _, _ in groups:
        w += block([p for p in pairs if p['set'] == name], f'Tohum {name}')
    if len(groups) > 1:
        w += block(pairs, 'Bütün gruplar birlikte')
    same = [p for p in pairs if p['fb'] == p['fn'] and p['sb'] != p['sn']]
    w.append(f'### Yol gürültüsü\n\nİlk 1×3\'ü iki kolda da aynı round\'da alıp sonucu yine de değişen {len(same)} run:\n')
    w.append('| Grup | Politika | Tohum | İlk 1×3 | Yaşam (taban → kol) | R13 kota log2 |')
    w.append('|---|---|---|---|---|---|')
    for p in same:
        life = lambda v: 'kazandı' if v == 51 else f'R{v}'
        w.append(f'| {p["set"]} | {p["pol"]} | {p["seed"]} | R{p["fb"]} | {life(p["sb"])} → {life(p["sn"])} | {fmt(p["q"].get(13, float("nan")))} |')
    write(out, w)


# ---------------------------------------------------------------- karar anı (12 Aralık, GPT'nin kurgusu)
TILE_TR = {'Fertile': 'Ve', 'Water': 'Su', 'Crystal': 'Kr', 'Energy': 'En', 'Explosive': 'Pa', 'Duplicate': 'Ko',
           'Damage': 'Ha', 'Tornado': 'Ka', 'Boomerang': 'Bu', 'Electric': 'El'}
TILE_NAME = {'Ve': 'Verimli', 'Su': 'Su', 'Kr': 'Kristal', 'En': 'Enerji', 'Pa': 'Patlama', 'Ko': 'Kopya', 'Ha': 'Hasar',
             'Ka': 'Kasırga', 'Bu': 'Bumerang', 'El': 'Elektrik'}
SIZE_FILL = {'1x1': '#dcebd2', '1x2': '#b5d89f', '1x3': '#86bd6c', '2x2': '#4f9a45', '2x3': '#2b6a2e'}
SIDE_TR = ('batı', 'doğu', 'güney', 'kuzey')


def moment_key(r):
    return (r['policy'], r['seed'])


def karar_fields(base):
    """_field / _slots / _cells → karar anı başına tarla, konumlar, karar round'unun hücre hasadı."""
    fields, slots, cells10 = defaultdict(list), defaultdict(list), defaultdict(dict)
    for r in read(base.replace('.csv', '_field.csv')):
        fields[moment_key(r)].append(r)
    for r in read(base.replace('.csv', '_slots.csv')):
        slots[moment_key(r)].append(r)
    try:
        for r in read(base.replace('.csv', '_cells.csv')):
            if r['round'] == '10':
                k = moment_key(r)
                if (int(r['x']), int(r['z'])) not in cells10[k]:   # aynı karar anının kolları R10'da aynı; ilkini al
                    cells10[k][(int(r['x']), int(r['z']))] = (int(r['harvests']), int(r['score']))
    except FileNotFoundError:
        pass
    # Aynı karar anı birden çok run'da kaydedilmiş olabilir (çatal kolları): ilk run'ınkini al.
    def first_run(rows):
        if not rows:
            return rows
        run = rows[0]['run']
        return [r for r in rows if r['run'] == run]
    return ({k: first_run(v) for k, v in fields.items()}, {k: first_run(v) for k, v in slots.items()}, cells10)


def field_svg(cells, slot_rows, path, title, caption=''):
    """Karar anındaki tarlanın şeması: saksılar boyuna göre renkli, tile kısaltması, antenin (antene göre seçilen) konumu ve vurduğu
    üç hücre. Oyuncu sınaması için de kullanılır (sonuç yazmaz)."""
    opened = [c for c in cells if c['locked'] == '0']
    if not opened:
        return
    xs = [int(c['x']) for c in opened]; zs = [int(c['z']) for c in opened]
    x0, x1, z0, z1 = min(xs), max(xs), min(zs), max(zs)
    S, M = 44, 56
    top = 30 + 16 * len(caption.split('\n'))
    W, H = max((x1 - x0 + 1) * S + 2 * M, 440), (z1 - z0 + 1) * S + 2 * M + top + 40
    def px(x): return M + (x - x0) * S
    def py(z): return top + M + (z1 - z) * S
    o = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H}" viewBox="0 0 {W} {H}" font-family="Segoe UI, Arial" font-size="11">',
         f'<rect width="{W}" height="{H}" fill="#f6f3ea"/>',
         f'<text x="12" y="20" font-size="14" font-weight="bold" fill="#222">{title}</text>',
         *[f'<text x="12" y="{38 + 16 * i}" font-size="11" fill="#444">{line}</text>' for i, line in enumerate(caption.split('\n'))]]
    by_planter = defaultdict(list)
    for c in opened:
        x, z = int(c['x']), int(c['z'])
        o.append(f'<rect x="{px(x)}" y="{py(z)}" width="{S}" height="{S}" fill="#e9e2cf" stroke="#c9bfa6"/>')
        if c['planter'] not in ('', '-1'):
            by_planter[c['planter']].append(c)
    for pid, pc in by_planter.items():
        size = pc[0]['size']
        ax0 = min(px(int(c['x'])) for c in pc); ax1 = max(px(int(c['x'])) for c in pc) + S
        ay0 = min(py(int(c['z'])) for c in pc); ay1 = max(py(int(c['z'])) for c in pc) + S
        o.append(f'<rect x="{ax0 + 3}" y="{ay0 + 3}" width="{ax1 - ax0 - 6}" height="{ay1 - ay0 - 6}" rx="6" fill="{SIZE_FILL.get(size, "#999")}" stroke="#2f4f2f" stroke-width="1.2"/>')
        o.append(f'<text x="{(ax0 + ax1) / 2:.0f}" y="{ay1 - 9:.0f}" text-anchor="middle" font-weight="bold" fill="{"#fff" if size in ("2x2", "2x3", "1x3") else "#1d3b1d"}">{size.replace("x", "×")}</text>')
    for c in opened:
        if c['tile']:
            t = TILE_TR.get(c['tile'], c['tile'][:2])
            lvl = f'+{c["tileLevel"]}' if c['tileLevel'] not in ('', '0') else ''
            o.append(f'<text x="{px(int(c["x"])) + 4}" y="{py(int(c["z"])) + 13}" font-size="10" fill="#6a2c00">{t}{lvl}</text>')
    ant = [r for r in slot_rows if r['reward'] == 'elektrik_anteni']
    pick = next((r for r in ant if r['awarePick'] == '1'), None)
    basic = next((r for r in ant if r['basicPick'] == '1'), None)
    def draw(r, color, dash):
        side, lane = int(r['side']), int(r['lane'])
        for cell in r['cells'].split('|'):
            x, z = map(int, cell.split(':'))
            o.append(f'<rect x="{px(x) + 1}" y="{py(z) + 1}" width="{S - 2}" height="{S - 2}" fill="none" stroke="{color}" stroke-width="4"{dash}/>')
        if side == 0: ax, ay = px(x0) - 26, py(lane) + S / 2
        elif side == 1: ax, ay = px(x1) + S + 26, py(lane) + S / 2
        elif side == 2: ax, ay = px(lane) + S / 2, py(z0) + S + 26
        else: ax, ay = px(lane) + S / 2, py(z1) - 26
        o.append(f'<circle cx="{ax:.0f}" cy="{ay:.0f}" r="13" fill="{color}"{dash}/>')
        o.append(f'<text x="{ax:.0f}" y="{ay + 4:.0f}" text-anchor="middle" font-weight="bold" fill="#fff">A</text>')
    if basic is not None and pick is not None and basic['slot'] != pick['slot']:
        draw(basic, '#9a9a9a', ' stroke-dasharray="6 4"')
    if pick is not None:
        draw(pick, '#e07a00', '')
    ly = H - 22
    lx = 12
    for size, color in SIZE_FILL.items():
        o.append(f'<rect x="{lx}" y="{ly - 10}" width="14" height="14" rx="3" fill="{color}" stroke="#2f4f2f"/>')
        o.append(f'<text x="{lx + 18}" y="{ly + 1}" fill="#333">{size.replace("x", "×")}</text>'); lx += 52
    o.append(f'<circle cx="{lx + 8}" cy="{ly - 3}" r="7" fill="#e07a00"/><text x="{lx + 19}" y="{ly + 1}" fill="#333">anten ve vurduğu 3 hücre</text>')
    o.append('</svg>')
    io.open(path, 'w', encoding='utf-8', newline='\n').write('\n'.join(o) + '\n')


def karar_an(path, out):
    """Karar anının tarlası, sonuç görülmeden (tahmin bunun üstüne yazılır). Kaynak: kararAn seti (R10 ödül ekranında kayıt)."""
    import os
    rows = by_run(read(path))
    fields, slots, cells10 = karar_fields(path)
    offers = {(r['policy'], r['seed']): r['offered'].split() for r in read(path.replace('.csv', '_rewards.csv')) if r['round'] == '10'}
    names = {'hizli_bilek': 'Hızlı Bilek', 'elektrik_anteni': 'Elektrik Anteni', 'hilal_darbesi': 'Hilal Darbesi', 'keskin_bicak': 'Keskin Bıçak',
             'bilgi_filizi': 'Bilgi Filizi', 'bereketli_toprak': 'Bereketli Toprak'}
    img_dir = os.path.splitext(out)[0] if out else 'karar-an'
    os.makedirs(img_dir, exist_ok=True)
    w = ['# Karar anı — tarla (sonuç yok)\n',
         'R10 Sınama ödül ekranı: teklifte Elektrik Anteni ve Hızlı Bilek yan yana. Bu belge yalnız karar anını gösterir; iki yolun sonucu '
         '`karar.md`de. Şema: saksılar boyuna göre renkli (açık → koyu: 1×1 … 2×3), hücre köşesinde tile (kısaltma, +seviye). Turuncu daire '
         've çerçeve: antenin antene göre seçilen konumu ve vurduğu üç hücre; gri kesikli: varsayılan botun seçeceği konum (farklıysa).\n',
         'Tile kısaltmaları: ' + ', '.join(f'{k} {v}' for k, v in TILE_NAME.items()) + '.\n',
         'Göstergeler (R10 satırı): **doluluk** (round boyunca tarladaki bitki / kapasite ortalaması; yüksekse bitki birikiyor, imleç yetişemiyor), '
         '**aralık** (saldırı aralığı, sn), **vuruş** (saldırı başına isabet), **vuruşla ölüm** (Common / Uncommon / Rare), **kota** ve **Sınama** '
         '(R10 dönem puanı ÷ kota; R10 Sınama puanı ÷ hedef). **Anten şeridi**: seçilen şeritteki saksı hücresi / 3 ve bu hücrelerin R10\'da '
         'imleçle verdiği hasat ve puan (iki kolda aynı round).\n']
    keys = sorted(fields, key=lambda k: (k[0], int(k[1])))
    w.append('| # | Yön | Tohum | Saksılar (1×1 / 1×2 / 1×3) | Doluluk | Aralık | Vuruş | Vuruşla ölüm C / U / R | Kota R10 | Sınama R10 | Anten şeridi | Şeridin R10 hasadı (adet · puan) | Tarla puanı R10 |')
    w.append('|---|---|---|---|---|---|---|---|---|---|---|---|---|')
    for i, k in enumerate(keys, 1):
        run = next((v for rk, v in rows.items() if rk[0] == k[0] and rk[1] == k[1]), {})
        r = run.get(10, {})
        ant = [s for s in slots.get(k, []) if s['reward'] == 'elektrik_anteni']
        pick = next((s for s in ant if s['awarePick'] == '1'), None)
        lane, lane_h, lane_s = '—', '—', '—'
        if pick is not None:
            lane = f'{SIDE_TR[int(pick["side"])]} {pick["lane"]}: {pick["planterCells"]}/3 (boy Σ {pick["sizeSum"]})'
            cs = [tuple(map(int, c.split(':'))) for c in pick['cells'].split('|')]
            hv = [cells10.get(k, {}).get(c, (0, 0)) for c in cs]
            if cells10.get(k):
                lane_h, lane_s = sum(h for h, _ in hv), sum(s for _, s in hv)
        total = sum(s for _, s in cells10.get(k, {}).values()) if cells10.get(k) else None
        q = f(r, 'segScore') / f(r, 'segTarget') if f(r, 'segTarget', 0) > 1 else float('nan')
        b = f(r, 'bossScore') / f(r, 'bossTarget') if f(r, 'bossTarget', 0) > 0 else float('nan')
        share = f' ({lane_s / total:.0%})'.replace('.', ',') if total else ''
        w.append(f'| {i} | {k[0]} | {k[1]} | {fmt(f(r, "p1"), 0)} / {fmt(f(r, "p2"), 0)} / {fmt(f(r, "p3"), 0)} | {fmt(f(r, "fill"))} | {fmt(f(r, "interval"))} | '
                 f'{fmt(f(r, "hitsPerAttack"), 1)} | {fmt(f(r, "htkCommon"), 1)} / {fmt(f(r, "htkUncommon"), 1)} / {fmt(f(r, "htkRare"), 1)} | '
                 f'{fmt(q)}× | {fmt(b)}× | {lane} | {lane_h} · {lane_s}{share} | {total if total is not None else "—"} |')
        title = f'{i}. {k[0]} · tohum {k[1]} · R10 karar anı'
        name = f'{i:02d}-{k[0].replace(" ", "-")}-{k[1]}.svg'
        caption = (f'Doluluk %{f(r, "fill") * 100:.0f} · kota {fmt(q)}× · Sınama {fmt(b)}× · saldırı aralığı {fmt(f(r, "interval"))} sn\n'
                   f'Teklif: Hızlı Bilek / Elektrik Anteni / {names.get(next((x for x in offers.get(k, []) if x not in ("hizli_bilek", "elektrik_anteni")), "?"), "?")}')
        field_svg(fields[k], slots.get(k, []), os.path.join(img_dir, name), title, caption)
    w.append('')
    for i, k in enumerate(keys, 1):
        name = f'{i:02d}-{k[0].replace(" ", "-")}-{k[1]}.svg'
        w.append(f'### {i}. {k[0]} · tohum {k[1]}\n\n![{k[0]} {k[1]}]({os.path.basename(img_dir)}/{name})\n')
    write(out, w)


def karar(path, out):
    """Karar anı çatalı: aynı R10 anından Hızlı Bilek ↔ Elektrik Anteni, her kolda 5 yeniden başlatılmış rastgele akış (aynı numaralar).
    Karar anı başına: R13 / R16 / R20'yi geçen akış sayısı, R13 kota ve Sınama oranı (ayrı ayrı), antenin R11–R13'te getirdiği hasat
    ve puan, kolların dönem puanı farkı ve bu farkın R13 açığını kapatıp kapatmadığı, üstünlüğün R16'ya taşınması."""
    rows = by_run(read(path))
    cells = read(path.replace('.csv', '_cells.csv'))
    ant_cells = defaultdict(lambda: defaultdict(lambda: [0, 0]))   # (pol, seed, label) → round → [antenna harvests, antenna score]
    for c in cells:
        a = ant_cells[(c['policy'], c['seed'], c['label'])][int(c['round'])]
        a[0] += int(c['antHarvests']); a[1] += int(c['antScore'])
    moments = defaultdict(lambda: {'bilek': {}, 'anten': {}})
    for k, rr in rows.items():
        arm, _, rep = k[2].partition(' #')
        if arm not in ('bilek', 'anten'):
            continue
        rnd, res = OUTCOMES.get(k, (max(rr) if rr else 0, ''))
        lost = 'KOTA' in res or 'BOSS' in res
        life = rnd if lost else 21
        def ratio(R, a, b):
            r = rr.get(R)
            return f(r, a) / f(r, b) if r and f(r, b, 0) > 0 else float('nan')
        seg = lambda R: sum(f(rr[x], 'score') for x in rr if R - 2 <= x <= R) if R in rr else float('nan')
        moments[(k[0], k[1])][arm][int(rep)] = dict(
            life=life, q13=ratio(13, 'segScore', 'segTarget'), s13=ratio(13, 'bossScore', 'bossTarget'),
            q16=ratio(16, 'segScore', 'segTarget'), s16=ratio(16, 'bossScore', 'bossTarget'),
            seg13=f(rr.get(13, {}), 'segScore'), tgt13=f(rr.get(13, {}), 'segTarget'), boss13=f(rr.get(13, {}), 'bossScore'), btgt13=f(rr.get(13, {}), 'bossTarget'),
            ant13=sum(ant_cells[(k[0], k[1], k[2])][R][1] for R in (11, 12, 13)),
            antk13=sum(ant_cells[(k[0], k[1], k[2])][R][0] for R in (11, 12, 13)))
    keys = sorted(moments, key=lambda k: (k[0], int(k[1])))

    def lg(a, b):
        return math.log2(a / b) if a > 0 and b > 0 and not (math.isnan(a) or math.isnan(b)) else float('nan')

    w = ['# Karar anı çatalı — Hızlı Bilek ↔ Elektrik Anteni (R10)\n',
         f'Kaynak `{path}`. Her karar anı için iki kol (aynı R10 durumu), her kolda {KARAR_K} rastgele akış: seçimden hemen sonra iki kolda aynı '
         'numarayla yeniden başlatılır (kol farkı seçimden, şans farkı numaradan gelir). Anten kolunda bot anteni şeritteki saksı boyuna göre '
         'yerleştirir ve sonraki saksıları antenin hücrelerine öncelikle koyar. R20\'ye kadar.\n',
         '**Okuma:** "geçen" = 5 akıştan kaçı o round\'u geçti. Kota ve Sınama oranı R13\'te (dönem puanı ÷ kota; Sınama puanı ÷ hedef), '
         'akışların medyanı. **Anten R11–13** = anten kolunda antenin kendi vuruşlarıyla gelen hasat puanı (medyan) ve bunun R13 dönem puanındaki '
         'payı. **Fark** = aynı numaralı akışlarda log2(anten ÷ bilek) R13 dönem puanı; + anten lehine.\n',
         '| # | Yön | Tohum | Geçen R13 (bilek / anten) | R16 | R20 | Kota R13 (b / a) | Sınama R13 (b / a) | Anten R11–13 puan (pay) | Fark R13 log2 (+ / −) | Fark R16 log2 | Karar |',
         '|---|---|---|---|---|---|---|---|---|---|---|---|']
    verdicts = {}
    for i, k in enumerate(keys, 1):
        m = moments[k]
        b, a = m['bilek'], m['anten']
        reps = sorted(set(b) & set(a))
        def passed(arm, R): return sum(1 for r in arm.values() if r['life'] > R)
        def med(arm, key): return pct([r[key] for r in arm.values()], .5)
        d13 = [lg(a[r]['seg13'], b[r]['seg13']) for r in reps]
        d16 = [lg(a[r]['q16'], b[r]['q16']) for r in reps]
        share = pct([a[r]['ant13'] / a[r]['seg13'] for r in a if a[r]['seg13'] > 0], .5)
        p_b = [passed(b, R) for R in (13, 16, 20)]; p_a = [passed(a, R) for R in (13, 16, 20)]
        diff = sum(pa - pb for pa, pb in zip(p_a, p_b))
        pos, neg = sum(v > 0 for v in d13 if not math.isnan(v)), sum(v < 0 for v in d13 if not math.isnan(v))
        if diff >= 2 or (diff >= 1 and pos >= 4):
            v = 'Anten'
        elif diff <= -2 or (diff <= -1 and neg >= 4):
            v = 'Bilek'
        elif pos >= 4 and diff >= 0:
            v = 'Anten (yalnız puan)'
        elif neg >= 4 and diff <= 0:
            v = 'Bilek (yalnız puan)'
        else:
            v = 'fark yok'
        verdicts[k] = v
        vals16 = [x for x in d16 if not math.isnan(x)]
        w.append(f'| {i} | {k[0]} | {k[1]} | {p_b[0]} / {p_a[0]} | {p_b[1]} / {p_a[1]} | {p_b[2]} / {p_a[2]} | '
                 f'{fmt(med(b, "q13"))} / {fmt(med(a, "q13"))} | {fmt(med(b, "s13"))} / {fmt(med(a, "s13"))} | '
                 f'{fmt(med(a, "ant13"), 0)} ({fmt(share * 100 if not math.isnan(share) else share, 0)} %) | '
                 f'{fmt(pct(d13, .5))} ({pos} / {neg}) | {fmt(pct(vals16, .5)) if vals16 else "—"} | {v} |')
    w.append('')
    # R13 açığı: bilek kolu R13'te kaybettiyse, anten kolunun antenle gelen puanı kota / Sınama açığını kapatır mıydı?
    w.append('## R13 açığı ve antenin katkısı\n')
    w.append('Bilek kolunun R13\'te kaybettiği akışlar. **Kota açığı** = kota − dönem puanı (bilek); **Sınama açığı** = hedef − Sınama puanı '
             '(bilek). **Anten puanı** = aynı numaralı anten akışında antenin R11–13 hasat puanı (yalnız R13 Sınama round\'unda gelen payı ayrıca '
             'Sınama\'ya sayılır; burada dönem toplamı). **Anten kolu** = aynı akışın sonucu.\n')
    w.append('| Yön | Tohum | Akış | Kota açığı | Sınama açığı | Anten puanı R11–13 | Anten kolu R13 |')
    w.append('|---|---|---|---|---|---|---|')
    n_gap = 0
    for k in keys:
        b, a = moments[k]['bilek'], moments[k]['anten']
        for r in sorted(b):
            if b[r]['life'] != 13 or r not in a:
                continue
            n_gap += 1
            qg = b[r]['tgt13'] - b[r]['seg13']; sg = b[r]['btgt13'] - b[r]['boss13']
            res = 'geçti' if a[r]['life'] > 13 else 'kaybetti'
            w.append(f'| {k[0]} | {k[1]} | {r} | {fmt(qg, 0) if qg > 0 else "yok"} | {fmt(sg, 0) if sg > 0 else "yok"} | {fmt(a[r]["ant13"], 0)} | {res} |')
    if n_gap == 0:
        w.append('| — | — | — | — | — | — | bilek kolunda R13 kaybı yok |')
    w.append('')
    # Akış çiftleri (aynı karar anı, aynı numara): seçim tek başına sonucu ne sıklıkla değiştiriyor; kol içi şans: aynı seçim, 5 akış.
    better = worse = same = 0
    for k in keys:
        b_, a_ = moments[k]['bilek'], moments[k]['anten']
        for r in set(b_) & set(a_):
            better += a_[r]['life'] > b_[r]['life']; worse += a_[r]['life'] < b_[r]['life']; same += a_[r]['life'] == b_[r]['life']
    w.append('## Seçim mi, şans mı\n')
    w.append(f'- **Seçim çiftleri** (aynı karar anı, aynı rastgele akış numarası, tek fark seçim): anten kolu daha uzun yaşadı {better}, bilek kolu '
             f'{worse}, aynı {same} (işaret testi p = {fmt(sign_p(better, better + worse), 3)}). Sonucu farklı çift: {better + worse} / {better + worse + same}.')
    # Eş koşullu şans ölçüsü: aynı kol, komşu akış numarası (k ↔ k+1, döngüsel): seçim çiftleriyle aynı sayıda çift.
    for arm in ('bilek', 'anten'):
        n_pairs = n_diff = 0
        for k in keys:
            m_ = moments[k][arm]
            for r in m_:
                r2 = (r + 1) % KARAR_K
                if r2 in m_:
                    n_pairs += 1; n_diff += m_[r]['life'] != m_[r2]['life']
        w.append(f'- **Şans çiftleri** ({arm} kolu, aynı seçim, komşu akış numarası k ↔ k+1): sonucu farklı çift {n_diff} / {n_pairs}.')
    w.append('- Okuma: seçim çiftleri aynı akış numarasıyla başladığından ilk round\'larda aynı şansı paylaşır; şans çiftleri baştan farklıdır. '
             'Seçim çiftlerinin sonucu şans çiftlerinden sık değişmiyorsa seçimin etkisi bu ölçümde şanstan ayrılamıyor demektir.\n')
    tot, antp, size = defaultdict(float), defaultdict(float), defaultdict(list)
    for c_ in cells:
        if not c_['label'].startswith('anten'):
            continue
        R = int(c_['round']); tot[R] += float(c_['score']); antp[R] += float(c_['antScore'])
        if int(c_['antHarvests']) > 0:
            size[R].append(int(c_['size']))
    w.append('**Antenin payı** (anten kolu, bütün akışlar toplamı): antenin kendi hasadının round puanındaki payı ve antenin hasat ettiği '
             'hücrelerdeki saksı boyu (hücre; anten kolunda yeni saksılar antenin hücrelerine öncelikle konur).\n')
    w.append('| Round | ' + ' | '.join(f'R{R}' for R in sorted(tot) if R > 10) + ' |')
    w.append('|---|' + '---|' * len([R for R in tot if R > 10]))
    w.append('| Antenin puan payı | ' + ' | '.join(f'%{fmt(100 * antp[R] / tot[R], 1)}' for R in sorted(tot) if R > 10) + ' |')
    w.append('| Saksı boyu (ort.) | ' + ' | '.join(fmt(sum(size[R]) / len(size[R]) if size[R] else float('nan'), 1) for R in sorted(tot) if R > 10) + ' |')
    w.append('')
    c = defaultdict(int)
    for v in verdicts.values():
        c[v] += 1
    w.append('## Özet\n')
    w.append('- **Karar:** ' + ', '.join(f'{v} {n}' for v, n in sorted(c.items(), key=lambda x: -x[1])) + f' ({len(keys)} karar anı).')
    w.append('- Karar kuralı (sonuçtan önce yazıldı): R13 + R16 + R20 geçen akış toplamında fark ≥ 2 ya da fark 1 ve 5 akışın ≥ 4\'ünde aynı '
             'yönde R13 dönem puanı → o kol; sonuç farkı yok ama ≥ 4 akış aynı yönde → "yalnız puan"; diğerleri "fark yok".\n')
    write(out, w)
    return verdicts



ARMS3 = ('bilek', 'anten', 'anten serbest')


def karar3(catal, serbest, out):
    """Karar anı çatalı, üç kol (12 Aralık, GPT'nin ikinci kurgusu): bilek (normal yerleşim), anten + şeride öncelik, anten + normal
    yerleşim; aynı 17 an, aynı 5 akış numarası. Her karşılaştırmada çift (aynı an, aynı akış) için iki kolun da oynadığı son ortak dönem
    (R13 / R16 / R20): R11'den o döneme toplam puan farkı (log2), o dönemin kota ve Sınama oranı ayrı ayrı, erken elenme ayrı sayılır.
    Rezonans: rezonanslı saksıların puanı (puan rezonansı, R11 → dönem) ve dönem sonunda en az bir rezonansı olan saksı sayısı."""
    data = {}
    for path in (catal, serbest):
        rows = by_run(read(path))
        ant = defaultdict(float)
        for c in read(path.replace('.csv', '_cells.csv')):
            ant[(c['policy'], c['seed'], c['label'], int(c['round']))] += float(c['antScore'])
        for k, rr in rows.items():
            arm, _, rep_ = k[2].rpartition(' #')
            if arm not in ARMS3:
                continue
            rnd, res = OUTCOMES.get(k, (max(rr) if rr else 0, ''))
            lost = 'KOTA' in res or 'BOSS' in res
            data[(k[0], k[1], arm, int(rep_))] = dict(life=rnd if lost else 21, rr=rr,
                                                       ant={R: ant[(k[0], k[1], k[2], R)] for R in range(11, 21)})
    fields, slots, _ = karar_fields(catal)
    moments = sorted({(p_, s_) for p_, s_, _, _ in data}, key=lambda m: (m[0], int(m[1])))

    def lane_text(m):
        ant = [x for x in slots.get(m, []) if x['reward'] == 'elektrik_anteni' and x['awarePick'] == '1']
        if not ant:
            return '—'
        cell = {(int(c['x']), int(c['z'])): c for c in fields.get(m, [])}
        parts = []
        for xz in ant[0]['cells'].split('|'):
            c = cell.get(tuple(map(int, xz.split(':'))), {})
            t = TILE_TR.get(c.get('tile', ''), '') + (f'+{c["tileLevel"]}' if c.get('tileLevel') not in ('', '0', None) else '')
            parts.append(f'{c.get("size", "?").replace("x", "×")} {t}'.strip())
        return ' · '.join(parts)

    def stats(run, P):
        rr = run['rr']
        cum = sum(f(rr[R], 'score', 0) for R in range(11, P + 1) if R in rr)
        r = rr.get(P, {})
        q = f(r, 'segScore') / f(r, 'segTarget') if f(r, 'segTarget', 0) > 0 else float('nan')
        b = f(r, 'bossScore') / f(r, 'bossTarget') if f(r, 'bossTarget', 0) > 0 else float('nan')
        res_score = sum(f(rr[R], 'scResonant', 0) for R in range(11, P + 1) if R in rr)
        return dict(cum=cum, q=q, b=b, res=res_score, resp=f(r, 'resPlanters'), ant=sum(run['ant'][R] for R in range(11, P + 1)))

    def lg(a, b):
        return math.log2(a / b) if a > 0 and b > 0 else float('nan')

    def compare(arm_a, arm_b, title, question):
        x = [f'## {title}\n', question + '\n',
             '| # | Yön | Tohum | Antenin şeridi (R10: saksı tile) | Son ortak dönem | Toplam puan log2 (a ÷ b): medyan (+ / −) | Kota (a / b) | Sınama (a / b) | '
             'Erken elenen (a / b) | Rezonanslı puan log2 | Rezonanslı saksı (a / b) | Anten puanı (a / b) | Karar |',
             '|---|---|---|---|---|---|---|---|---|---|---|---|---|']
        pooled_pos = pooled_neg = early_a = early_b = 0
        verdicts = defaultdict(int)
        for i, m in enumerate(moments, 1):
            d, qa, qb, ba, bb, rs, rpa, rpb, aa, ab, ps = [], [], [], [], [], [], [], [], [], [], []
            ea = eb = 0
            for k in range(KARAR_K):
                A_, B_ = data.get((m[0], m[1], arm_a, k)), data.get((m[0], m[1], arm_b, k))
                if A_ is None or B_ is None:
                    continue
                P = max(R for R in (13, 16, 20) if R <= min(A_['life'], B_['life']))
                ps.append(P)
                sa, sb = stats(A_, P), stats(B_, P)
                d.append(lg(sa['cum'], sb['cum'])); qa.append(sa['q']); qb.append(sb['q']); ba.append(sa['b']); bb.append(sb['b'])
                rs.append(lg(sa['res'], sb['res'])); rpa.append(sa['resp']); rpb.append(sb['resp']); aa.append(sa['ant']); ab.append(sb['ant'])
                ea += A_['life'] < B_['life']; eb += B_['life'] < A_['life']
            pos, neg = sum(v > 0 for v in d if not math.isnan(v)), sum(v < 0 for v in d if not math.isnan(v))
            pooled_pos += pos; pooled_neg += neg; early_a += ea; early_b += eb
            if eb - ea >= 2 or (pos >= 4 and eb >= ea):
                v = 'a kazandırıyor'
            elif ea - eb >= 2 or (neg >= 4 and ea >= eb):
                v = 'a kaybettiriyor'
            else:
                v = 'fark yok'
            verdicts[v] += 1
            pc = defaultdict(int)
            for P in ps:
                pc[P] += 1
            pt = ' · '.join(f'R{P}×{n}' for P, n in sorted(pc.items()))
            rsv = [v_ for v_ in rs if not math.isnan(v_)]
            x.append(f'| {i} | {m[0]} | {m[1]} | {lane_text(m)} | {pt} | {fmt(pct(d, .5))} ({pos} / {neg}) | {fmt(pct(qa, .5))} / {fmt(pct(qb, .5))} | '
                     f'{fmt(pct(ba, .5))} / {fmt(pct(bb, .5))} | {ea} / {eb} | {fmt(pct(rsv, .5)) if rsv else "—"} | '
                     f'{fmt(pct(rpa, .5), 0)} / {fmt(pct(rpb, .5), 0)} | {fmt(pct(aa, .5), 0)} / {fmt(pct(ab, .5), 0)} | {v} |')
        x.append('')
        x.append(f'- **Akış düzeyinde toplam puan** (son ortak dönem): a önde {pooled_pos}, b önde {pooled_neg} '
                 f'(işaret testi p = {fmt(sign_p(pooled_pos, pooled_pos + pooled_neg), 3)}).')
        x.append(f'- **Erken elenme:** a daha erken elendi {early_a}, b daha erken elendi {early_b} (p = {fmt(sign_p(early_a, early_a + early_b), 3)}).')
        x.append('- **Karar anı başına:** ' + ', '.join(f'{k_} {n}' for k_, n in sorted(verdicts.items(), key=lambda t: -t[1])) +
                 '. Kural (sonuçtan önce yazıldı): erken elenmede b aleyhine fark ≥ 2 ya da 5 akışın ≥ 4\'ünde toplam puan a lehine (erken elenme '
                 'a aleyhine değilken) → "a kazandırıyor"; tersi "a kaybettiriyor"; diğerleri "fark yok".\n')
        return x

    w = ['# Karar anı çatalı — üç kol (R10, Elektrik Anteni ↔ Hızlı Bilek)\n',
         f'Kaynak `{catal}` (bilek, anten + şeride öncelik) ve `{serbest}` (anten + normal yerleşim). Aynı 17 karar anı, kolda {KARAR_K} rastgele akış; '
         'akış numaraları üç kolda aynı. Anten iki anten kolunda aynı yere konur (şeritteki saksı boyu toplamı). Bilek kolu sonradan anten almadı: '
         'yerleşimi normal.\n',
         '**Okuma:** Her çift (aynı an, aynı akış) iki kolun da oynadığı son ortak dönemde karşılaştırılır (ikisi de R20\'yi bitirdiyse R20; biri '
         'R13\'te elendiyse R13). Toplam puan = R11\'den o dönemin sonuna kadar. Kota ve Sınama o dönemin oranı, akışların medyanı. **Rezonanslı puan** = '
         'puan rezonansı olan saksıların puanı (R11 → dönem); **rezonanslı saksı** = dönem sonunda en az bir rezonansı olan saksı. **Antenin şeridi**: '
         'R10\'da antenin vurduğu üç hücre (saksı boyu ve tile; oyuncunun karar anında gördüğü).\n']
    w += compare('anten serbest', 'bilek', 'Ödülü değiştirmek: anten + normal yerleşim (a) ↔ bilek (b)',
                 'Oyuncu saksı düzenini değiştirmeden ödülü değiştirince ne kazanıyor?')
    w += compare('anten', 'anten serbest', 'Şerit yatırımı: anten + şeride öncelik (a) ↔ anten + normal yerleşim (b)',
                 'Oyuncu anten için tarlasını yeniden düzenleyince bu yatırım karşılığını veriyor mu? (Rezonanslı puan ve saksı sütunu: '
                 'antenin kendi puanı artarken bozulan rezonansın bedeli.)')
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
    elif len(sys.argv) >= 5 and sys.argv[1] == 'butce':
        butce(sys.argv[2], sys.argv[3], sys.argv[4], sys.argv[5] if len(sys.argv) > 5 else None)
    elif len(sys.argv) >= 3 and sys.argv[1] == 'karar_an':
        karar_an(sys.argv[2], sys.argv[3] if len(sys.argv) > 3 else None)
    elif len(sys.argv) >= 3 and sys.argv[1] == 'karar':
        karar(sys.argv[2], sys.argv[3] if len(sys.argv) > 3 else None)
    elif len(sys.argv) >= 4 and sys.argv[1] == 'karar3':
        karar3(sys.argv[2], sys.argv[3], sys.argv[4] if len(sys.argv) > 4 else None)
    elif len(sys.argv) >= 5 and sys.argv[1] == 'birlesik':
        args = sys.argv[2:]
        out = args.pop() if args and args[-1].endswith('.md') else None
        birlesik([tuple(args[i:i + 3]) for i in range(0, len(args) - len(args) % 3, 3)], out)
    elif len(sys.argv) >= 5 and sys.argv[1] == 'deney':
        deney(sys.argv[2], sys.argv[3], sys.argv[4], sys.argv[5] if len(sys.argv) > 5 else None)
    else:
        print(__doc__)
