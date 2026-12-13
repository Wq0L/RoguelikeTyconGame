// BalanceRunMeasurement'ın dönem kayıtları. Aynı seed'in farklı bot ve akışları ayrı eşlerdir.
const standard = ['Hasar-alan', 'Davranış yönü', 'Patlama yolu', 'Elektrik yolu'];
const needed = ['run','policy','farmer','scythe','seed','label','round','outcome','score',
    'period','periodSec','segScore','segTarget','bossScore','bossTarget','aim'];

function positive(value, name, allowZero = false) {
    const number = Number(value);
    if (!value?.trim() || !Number.isFinite(number) || number < 0 || (!allowZero && !number))
        throw Error('Geçersiz ölçüm • ' + name);
    return number;
}

// Unity bu kayıtlara virgül içermeyen alanlar ve kısa bitiş satırları yazar.
function readRuns(text, filename) {
    const [header, ...lines] = text.trim().split(/\r?\n/);
    const columns = header.split(',');
    const positions = needed.map(name => columns.indexOf(name));
    const rewardIndex = columns.indexOf('rewards');
    const profileIndex = columns.indexOf('profile');
    const killsIndex = columns.indexOf('kills');
    if (positions.includes(-1)) throw Error(filename + ' • Ana BalanceRuns CSV dosyası gerekli.');
    const runs = new Map();
    for (const line of lines) {
        if (!line.trim()) continue;
        const values = line.split(',');
        const [id,policy,farmer,scythe,seed,label,round,outcome,score,period,seconds,
            points,quota,boss,bossTarget,aim] = positions.map(i => values[i]);
        const end = positive(round, 'round');
        const [arm, stream = ''] = label.split(/ #(?=\d+$)/);
        if (!runs.has(id)) {
            const key = [policy,farmer,scythe,seed,aim,stream];
            runs.set(id, {key: JSON.stringify(key), policy, seed, arm, aim, filename, periods: [], last: 0,
                profile:values[profileIndex], harvests:0});
        }
        const run = runs.get(id);
        if (run.status || arm !== run.arm || run.seed !== seed || run.policy !== policy)
            throw Error(filename + ' • Tutarsız run ' + id);
        if (!score) {
            if (!outcome || end !== run.last) throw Error(filename + ' • Eksik bitiş ' + id);
            run.status = outcome;
            continue;
        }
        if (end !== run.last + 1) throw Error(filename + ' • Round sırası bozuk ' + id);
        run.last = end;
        if (killsIndex>=0) run.harvests += positive(values[killsIndex], 'kills', true);
        if (positive(bossTarget, 'bossTarget', true) === 0) continue;
        const previous = run.periods.at(-1);
        if (positive(period, 'period') !== run.periods.length + 1)
            throw Error(filename + ' • Sınama sonu bulunamayan dönem ' + id);
        const total = positive(points, 'segScore', true);
        const target = positive(quota, 'segTarget');
        if (target === 1 && Number(bossTarget) === 1)
            throw Error(filename + ' • Hedefsiz ölçüm için analyze.py kol komutunu kullan.');
        const duration = positive(seconds, 'periodSec');
        const rewards = rewardIndex < 0 ? null : values[rewardIndex].trim().split(/\s+/).sort().join(' ');
        run.periods.push({start: (previous?.end || 0) + 1, end, total, target, duration, rewards, harvests:run.harvests,
            power: total/duration, demand: target/duration, ratio: total/target,
            trial: positive(boss,'bossScore',true) / Number(bossTarget)});
        run.harvests = 0;
    }
    for (const run of runs.values()) {
        if (!run.periods.length || !run.status || !/^(KAZANDI|BOSS|KOTA|durduruldu \(ölçüm sınırı\))$/.test(run.status))
            throw Error(filename + ' • Tamamlanmamış veya hedefsiz run ' + run.seed);
    }
    if (!runs.size) throw Error(filename + ' • Kayıt yok');
    return [...runs.values()];
}

function groupRuns(runs) {
    const groups = new Map();
    for (const run of runs) {
        if (!groups.has(run.arm)) groups.set(run.arm,new Map());
        const group = groups.get(run.arm);
        if (group.has(run.key))
            throw Error('Aynı kolda yinelenen politika, tohum, ekipman ve akış • ' + run.arm + ' / ' + run.seed);
        group.set(run.key,run);
    }
    return groups;
}

function quantile(values, fraction = .5) {
    const sorted = values.filter(Number.isFinite).sort((a,b) => a-b);
    if (!sorted.length) return null;
    const index = fraction*(sorted.length-1);
    const low = Math.floor(index);
    return sorted[low] + (sorted[Math.ceil(index)] - sorted[low]) * (index-low);
}

function passed(run, end) {
    return run.last > end || (run.last === end && !['KOTA','BOSS'].includes(run.status));
}

function matches(groups, names, filter) {
    const selected = names.map(name => groups.get(name));
    const byPolicy = r => filter === '*' || (filter === 'standard' ? standard.includes(r.policy) : r.policy === filter);
    const keys = new Set(selected.flatMap(group => [...group.values()].filter(byPolicy).map(r => r.key)));
    const pairs = [];
    let missing = 0;
    for (const key of keys) {
        const pair = selected.map(group => group.get(key));
        if (pair.some(run => !run)) missing++;
        else pairs.push(pair);
    }
    if (!pairs.length) throw Error('Ortak başlangıç yok. Kol ve bot seçimlerini kontrol et.');
    return {pairs, missing};
}

function ratioChange(values) {
    const logs = values.filter(([a,b]) => a>0 && b>0).map(([a,b]) => Math.log2(b/a));
    const m = quantile(logs);
    return {n: logs.length, m, factor: m === null ? null : 2**m};
}

// Aynı pozitif eşlerde geometrik ortalamalar çarpım özdeşliğini korur.
function components(rows) {
    const valid = rows.filter(([a,b])=>a.harvests && b.harvests && a.total && b.total);
    if (!valid.length) return null;
    function factor(measure) {
        const logs = valid.map(([a,b])=>Math.log2(measure(b)/measure(a)));
        return 2**(logs.reduce((sum,v)=>sum+v,0)/logs.length);
    }
    return {count:valid.length, speed:factor(p=>p.harvests/p.duration), value:factor(p=>p.total/p.harvests),
        demand:factor(p=>p.demand), quota:factor(p=>p.ratio)};
}

function column(rows, index, field) {
    return rows.map(row => row[index][field]);
}

function breakDistance(runs, goal, threshold, strict) {
    const peaks=runs.map(run=>Math.max(0,...run.periods
        .filter(p=>(strict?p.start:p.end)>=30 && p.end<=40).map(p=>p.ratio))).sort((a,b)=>b-a);
    const rank=Math.ceil(goal*runs.length/100);
    const edge=peaks[rank-1] || 0;
    return {rank,edge,gap:edge?threshold/edge:null};
}

function curve(pairs, limit) {
    const endpoints = new Set();
    for (const pair of pairs) for (const run of pair)
        for (const period of run.periods) if (period.end <= limit) endpoints.add(period.end);
    const result = [];
    for (const end of [...endpoints].sort((a,b) => a-b)) {
        const rows = [];
        const jumps = [];
        const baseJumps = [];
        const demands = [];
        let gains = 0, losses = 0;
        for (const pair of pairs) {
            const [before,after] = pair;
            const states = pair.map(run => run.periods.find(p => p.end === end));
            if (states.every(Boolean)) {
                if (states.some(p => p.start !== states[0].start))
                    throw Error('Kolların dönem takvimleri farklı • R' + end);
                rows.push(states);
            }
            if (passed(before,end) !== passed(after,end)) {
                if (passed(after,end)) gains++;
                else losses++;
            }
            const basePrevious = before.periods.find(p => p.end === states[0]?.start-1);
            if (basePrevious) baseJumps.push([basePrevious.power,states[0].power]);
            const current = states[1];
            if (!current) continue;
            const prev = after.periods.find(p => p.end === current.start-1);
            if (prev) {
                jumps.push([prev.power,current.power]);
                demands.push([prev.demand,current.demand]);
            }
        }
        const quota = ratioChange(rows.map(([a,b]) => [a.ratio,b.ratio]));
        const trial = ratioChange(rows.map(([a,b]) => [a.trial,b.trial]));
        const cost = pairs[0].length === 3 ? ratioChange(rows.map(([,full,free])=>[free.power,full.power])).factor : null;
        const gross = pairs[0].length === 3 ? ratioChange(rows.map(([base,,free])=>[base.power,free.power])).factor : null;
        const synergy = pairs[0].length === 4
            ? quantile(rows.filter(row => row.every(p => p.power>0))
                .map(([base,ab,a,b]) => ab.power*base.power/(a.power*b.power))) : null;
        const values = column(rows,1,'ratio');
        const diversity = [0,1].map(i => effectiveCount(column(rows,i,'rewards')));
        result.push({end, n:rows.length, quota, trial, synergy, gains, losses, gross, cost, parts:components(rows),
            diversity, jumpCount:jumps.length, baseJump:ratioChange(baseJumps).factor,
            before:quantile(column(rows,0,'ratio')), after:quantile(values),
            low:quantile(values,.1), high:quantile(values,.9),
            jump:ratioChange(jumps).factor, demand:ratioChange(demands).factor,
            net:ratioChange(jumps.map(([a,b],i) => [a/demands[i][0], b/demands[i][1]])).factor,
            pass:pairs.filter(([,r]) => passed(r,end)).length,
            prevPass:pairs.filter(([r]) => passed(r,end)).length});
    }
    return result;
}

// Shannon entropisinin üssü. Sıra önemsiz, ödülün yığın sayısı önemlidir.
function effectiveCount(labels) {
    if (!labels.length || labels.includes(null)) return null;
    const counts = new Map();
    for (const label of labels) counts.set(label,(counts.get(label) || 0) + 1);
    let entropy = 0;
    for (const count of counts.values()) {
        const share = count / labels.length;
        entropy -= share * Math.log(share);
    }
    return Math.exp(entropy);
}

function summary(runs, limit, threshold, strict) {
    const incomplete = runs.some(r => !['BOSS','KOTA'].includes(r.status) && r.last < limit);
    if (incomplete) throw Error('Ölçüm sınırı seçilen süreden kısa. R20 görünümünü veya daha uzun kayıtları seç.');
    const completed = runs.filter(r => passed(r,limit)).length;
    const firstBreak = [];
    let early = 0;
    for (const r of runs) {
        const ends = r.periods.filter(p => p.end <= limit && p.ratio >= threshold);
        if (ends.some(p => p.end < 25)) early++;
        const first = ends.find(p => (strict ? p.start : p.end) >= 30 && p.end <= 40);
        if (first) firstBreak.push(first.end);
    }
    return {completed, early, broken: limit>=40 ? firstBreak.length : null, first:quantile(firstBreak)};
}

// B: bir kenardan bitişik, C: tam iki adım uzaktaki saksılar. Aynı saksı tek kez sayılır.
function neighbors(field) {
    const ids = new Map(field.map(c => [[c.x,c.z].join(), c.id]));
    const graph = new Map([...new Set(ids.values())].map(id => [id,new Set()]));
    for (const cell of field) {
        for (const [dx,dz] of [[1,0],[0,1]]) {
            const other = ids.get([cell.x+dx,cell.z+dz].join());
            if (other === undefined || other === cell.id) continue;
            graph.get(cell.id).add(other);
            graph.get(other).add(cell.id);
        }
    }
    return graph;
}

function coverage(snapshot, source) {
    const graph = neighbors(snapshot.field);
    const direct = graph.get(source);
    const indirect = new Set();
    for (const near of direct) for (const far of graph.get(near))
        if (far !== source && !direct.has(far)) indirect.add(far);
    const points = ids => snapshot.field.reduce((sum,c) => sum + (ids.has(c.id) ? c.score : 0),0);
    return {direct,indirect,b:points(direct),c:points(indirect)};
}

// Karar yalnız görünen saksı sayısına dayanır. Eşit adayların beklenen puanını al.
function placementTest(fields, bonusB, bonusC) {
    const mean = xs => xs.reduce((sum,x)=>sum+x,0)/xs.length;
    const trials = fields.map(snap=>{
        const options = [...neighbors(snap.field).keys()].map(id=>{
            const reach = coverage(snap,id);
            return {
                visible:reach.direct.size*bonusB + reach.indirect.size*bonusC,
                gain:(reach.b*bonusB + reach.c*bonusC)/snap.total
            };
        });
        const best = Math.max(...options.map(o=>o.visible));
        const planned = mean(options.filter(o=>o.visible===best).map(o=>o.gain));
        const random = mean(options.map(o=>o.gain));
        return {planned,random,relative:(1+planned)/(1+random)};
    });
    return {
        planned:quantile(trials.map(t=>t.planned)), random:quantile(trials.map(t=>t.random)),
        relative:quantile(trials.map(t=>t.relative)),
        wins:trials.filter(t=>t.relative>1+1e-10).length,
        losses:trials.filter(t=>t.relative<1-1e-10).length
    };
}
