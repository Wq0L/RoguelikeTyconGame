const el = id => document.getElementById(id);
const number = (v, digits=2) => Number.isFinite(v) ? v.toLocaleString('tr-TR',{maximumFractionDigits:digits}) : '—';
const times = v => Number.isFinite(v) ? number(v)+'×' : '—';
const rate = (n,total) => '%'+number(100*n/total,1);
const delta = factor => factor === null ? '—' : (factor>=1?'+':'−')+rate(Math.abs(factor-1),1);
const escapeText = text => String(text).replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('>','&gt;');
const tinted = v => '<span class="'+(v<1?'down':'up')+'">'+times(v)+'</span>';
const example = JSON.parse(el('example').textContent);
let groups = new Map();
let fields = [];
let source;

function options(id, values) {
    const select = el(id);
    select.replaceChildren();
    for (const [value,label] of values) select.add(new Option(label,value));
}

function table(headers, rows, focus=-1) {
    return '<table><thead><tr>'+headers.map(title=>'<th>'+title+'</th>').join('')+
        '</tr></thead><tbody>'+rows.map((row,i)=>'<tr class="'+(i===focus?'focus':'')+'">'+
            row.map(v=>'<td>'+v+'</td>').join('')+'</tr>').join('')+'</tbody></table>';
}

function card(title, value, caption) {
    return '<article><small>'+title+'</small><b>'+value+'</b><small>'+caption+'</small></article>';
}

function chart(points, threshold) {
    const visible = points.filter(p=>p.n);
    if (!visible.length) return '';
    const top = Math.ceil(Math.log2(Math.max(threshold,...visible.map(p=>Math.max(p.high,p.before)))));
    const bottom = Math.min(-1,Math.floor(Math.log2(Math.min(...visible.flatMap(p=>[p.low,p.before]).filter(x=>x>0)))));
    const x = r => 60 + (r-1)*936/(points.at(-1).end-1);
    const y = value => 23+231*(top-Math.log2(Math.max(value,2**bottom)))/(top-bottom);
    const path = (key,list=visible) => list.map(p=>x(p.end)+','+y(p[key])).join(' ');
    let svg = '<svg class="chart" viewBox="0 0 1040 294" role="img" aria-label="Dönem sonu kota oranları" font-size="13" fill="#51655d">';
    for (let i=bottom;i<=top;i++) {
        const line = y(2**i);
        svg += '<path d="M55 '+line+'H1010" stroke="'+(i===0?'#799486':'#e3e9e3')+'"/>'+
            '<text x="46" y="'+(line+4)+'" text-anchor="end">'+times(2**i)+'</text>';
    }
    svg+='<path d="M55 '+y(threshold)+'H1010" stroke="#bd7b38" stroke-dasharray="5 5"/>'+
        '<polygon points="'+path('low')+' '+path('high',[...visible].reverse())+'" fill="#51ba86" opacity=".16"/>';
    for (const [key,color] of [['before','#66768a'],['after','#127255']]) {
        svg+='<polyline points="'+path(key)+'" fill="none" stroke="'+color+'" stroke-width="3"/>';
        for (const p of visible) {
            svg+='<circle cx="'+x(p.end)+'" cy="'+y(p[key])+'" r="5" fill="'+color+'"><title>R'+p.end+
                ' · '+times(p[key])+' · '+p.n+' çift</title></circle>';
        }
    }
    for (const p of points) svg+='<text x="'+x(p.end)+'" y="280" text-anchor="middle">R'+p.end+'</text>';
    return svg+'</svg>';
}

function jumpChart(points) {
    const data = points.filter(p=>p.demand!==null);
    if (!data.length) return '';
    const scale = 138/Math.max(1,...data.flatMap(p=>[p.jump,p.demand]));
    const baseline = 164;
    const step = 980/data.length;
    const width = Math.min(34, step*.34);
    let svg = '<svg class="chart" viewBox="0 0 1040 198" role="img" aria-label="Üretim ve gerekli hız sıçramaları" fill="#51655d" text-anchor="middle" font-size="13">';
    svg += '<path d="M36 '+(baseline-scale)+'h980" stroke="#84998f" stroke-dasharray="4 3"/><text x="18" y="'+(baseline-scale+4)+'">1×</text>';
    data.forEach((p,i)=>{
        const x = 36+step*(i+.5);
        svg+='<text x="'+x+'" y="186">R'+p.end+'</text>';
        for (const [value,left,color] of [[p.jump,x-width-2,'#187758'],[p.demand,x+2,'#c68237']]) {
            if (!Number.isFinite(value)) continue;
            const height = value*scale;
            svg+='<rect x="'+left+'" y="'+(baseline-height)+'" width="'+width+'" height="'+height+
                '" rx="3" fill="'+color+'"><title>R'+p.end+' · '+times(value)+'</title></rect>';
            if (step>110) svg+='<text x="'+(left+width/2)+'" y="'+(baseline-height-7)+'">'+times(value)+'</text>';
        }
    });
    return svg+'</svg>';
}

function settings() {
    const names = ['base','test','soloA','soloB'].map(id=>el(id).value).filter(Boolean);
    if (names.length===3) throw Error('Sinerji için hem A hem B kolunu seç.');
    if (names.length===4 && new Set(names).size<4) throw Error('Sinerji dört ayrı kol gerektirir.');
    if (el('free').value) {
        if (names.length!==2 || new Set([...names,el('free').value]).size!==3)
            throw Error('Bedel hesabında üç ayrı kol seç, yalnız A ve B kollarını kapat.');
        names.push(el('free').value);
    }
    for (const id of ['goal','floor','threshold'])
        if (!el(id).value || !el(id).validity.valid) throw Error('Eşik ve hedef değerlerini kontrol et.');
    return {names, filter:el('bot').value, limit:Number(el('limit').value),
        threshold:Number(el('threshold').value), strict:el('window').value==='strict'};
}

function render() {
    el('ranking').replaceChildren();
    el('results').hidden = true;
    el('status').textContent = '';
    if (!groups.size) throw Error('Başlamak için Unity ölçüm CSV dosyalarını seç.');
    const {names,filter,limit,threshold,strict} = settings();
    const {pairs,missing} = matches(groups,names,filter);
    const n = pairs.length;
    const seeds = new Set(pairs.map(([r])=>r.seed)).size;
    const [a,b] = [0,1].map(i=>summary(pairs.map(row=>row[i]),limit,threshold,strict));
    for (let i=2;i<names.length;i++) summary(pairs.map(row=>row[i]),limit,threshold,strict);
    const points = curve(pairs,limit);
    const edge=breakDistance(pairs.map(p=>p[1]),Number(el('goal').value),threshold,strict);
    el('distance').hidden=limit!==50 || !edge.rank;
    el('distance').textContent=(strict?'Tamamı R30–40 içinde':'Sonu R30–40 içinde')+' · '+
        (edge.edge?'Hedef için gereken '+edge.rank+'. en yüksek dönem zirvesi '+times(edge.edge)+
        '. Eşik / bu zirve = '+times(edge.gap)+'. Bu oran yalnızca mesafeyi gösterir.':
        'Hedef sayıda başlangıç bu pencerede puan üretemedi.');
    el('margin').innerHTML=table(['Dönem','Ulaşan','Kota P50','Sınama P50','Birlikte P50','Kota daha dar','Sınama daha dar'],points.map(({end})=>{
        const rows=pairs.map(([,r])=>r.periods.find(p=>p.end===end)).filter(Boolean);
        return ['R'+end,rows.length,times(quantile(rows.map(p=>p.ratio))),times(quantile(rows.map(p=>p.trial))),
            times(quantile(rows.map(p=>Math.min(p.ratio,p.trial)))),rows.filter(p=>p.ratio<p.trial).length,rows.filter(p=>p.ratio>p.trial).length];
    }));
    const worst = points.filter(p=>p.net!==null).sort((l,r)=>l.net-r.net)[0];
    const last = points.at(-1);
    const title = limit===20?'R20 geçişi':'R50 geçişi';
    const profiles = new Set(pairs.flat().map(r=>r.profile).filter(Boolean));
    el('status').textContent = [...profiles].join(' / ')+' · '+n+' eşleşme · '+seeds+' ayrı tohum · '+missing+' eşleşmeyen başlangıç dışarıda'+
        (names[0]===names[1]?' · Aynı kol seçildi, taban eğrisi gösteriliyor.':'');
    el('cards').innerHTML = card(title,a.completed+' → '+b.completed,rate(b.completed,n)+' / '+n+' başlangıç')+
        card('En sert göreli düşüş',worst && worst.net<1?'R'+worst.end:'—',worst && worst.net<1?'Kota payı '+delta(worst.net):'Düşüş gözlenmedi')+
        card('R25 öncesi ≥ '+times(threshold),a.early+' → '+b.early,'R'+Math.min(23,limit)+' sonuna kadar')+
        (limit===50?card('R30–40 kırılma',a.broken+' → '+b.broken,rate(b.broken,n)+' · hedef %'+el('goal').value+
            (b.first?' · ilk R'+number(b.first):'')):card('R20 eşleşmeli etki',last?.end===20?delta(last.quota.factor):'—','Kota oranı medyan değişimi'));
    el('plot').innerHTML = chart(points,threshold);
    el('finding').textContent = worst ? 'R'+worst.end+' döneminde deneme kolunun üretim hızı '+times(worst.jump)+
        ', kotanın istediği hız '+times(worst.demand)+' oldu. Bu dönemi '+n+' başlangıçtan '+worst.pass+' tanesi geçti.' :
        'İki ardışık tamamlanmış dönem gerekli.';
    el('bars').innerHTML = jumpChart(points);
    el('jumps').innerHTML = table(['Dönem','Deneme n','Taban gücü','Deneme gücü','Baskı','Net','Eşitleme','Ortak P10','P50','P90','Geçiş / başlangıç'],
        points.map(p=>['R'+p.end,p.jumpCount||'—',times(p.baseJump),times(p.jump),times(p.demand),tinted(p.net),times(1/p.net),times(p.low),times(p.after),times(p.high),p.pass+' / '+n]),
        points.indexOf(worst));
    const headers = ['Dönem','Çift','Kota ΔM','Kota etkisi','Sınama etkisi','Geçiş','Yeni geçen','Yeni kalan'];
    if (names.length===4) headers.push('Sinerji');
    if (names.length===3) headers.push('Brüt güç','Bedel katsayısı');
    el('effects').innerHTML = table(headers,points.map(p=>{
        const row = ['R'+p.end,p.n,number(p.quota.m,3),delta(p.quota.factor),delta(p.trial.factor),p.prevPass+' → '+p.pass,p.gains,p.losses];
        if (names.length===4) row.push(times(p.synergy));
        if (names.length===3) row.push(times(p.gross),times(p.cost));
        return row;
    }));
    el('interaction').textContent = names.length===4?'Sinerji = medyan (birlikte × taban / A / B), dört kolda da pozitif puan/sn olan eşlerde. 1× bağımsız çarpıma denk gelir.':'';
    if (names.length===3) el('interaction').textContent='Brüt güç = bedelsiz hali ÷ alternatif. Bedel katsayısı = bedelli ÷ bedelsiz puan/sn. Örneğin 0,85× gücün %15’inin kaybı demektir. Sınama hedefi bedeli ayrıca Sınama sütunundan okunur.';
    el('parts').innerHTML=table(['Dönem','Çift','Hasat/sn','Puan/hasat','Gereken puan/sn','Kota etkisi'],
        points.map(({end,parts})=>['R'+end,parts?.count||0,times(parts?.speed),times(parts?.value),times(parts?.demand),times(parts?.quota)]));
    el('diversity').innerHTML = table(['Dönem','Çift','Taban','Deneme'],
        points.map(p=>['R'+p.end,p.n,...p.diversity.map(v=>number(v,1))]));
    const botName = r=>r.policy+' · '+r.aim;
    const bots = new Set(pairs.map(([r])=>botName(r)));
    el('profiles').innerHTML = table(['Politika','Başlangıç',title,'Yeni geçen','Yeni kalan','Kırılma R30–40'],
        [...bots].map(bot=>{
            const subset = pairs.filter(([r])=>botName(r)===bot);
            const [base,test] = [0,1].map(i=>summary(subset.map(row=>row[i]),limit,threshold,strict));
            const gained = subset.filter(([r,s])=>!passed(r,limit)&&passed(s,limit)).length;
            return [escapeText(bot),subset.length,base.completed+' → '+test.completed,gained,
                base.completed+gained-test.completed,limit===50?base.broken+' → '+test.broken:'—'];
        }));
    el('sweep').hidden = limit!==50;
    el('results').hidden = false;
}

function rank() {
    const {names,filter,threshold,strict} = settings();
    const base = names[0];
    const rows = [];
    for (const name of groups.keys()) {
        if (name===base) continue;
        let matched;
        try { matched = matches(groups,[base,name],filter); }
        catch { continue; }
        if (matched.missing) continue;
        const runs = matched.pairs.map(pair=>pair[1]);
        if (runs.some(r=>!['BOSS','KOTA'].includes(r.status) && r.last<50)) continue;
        const result = summary(runs,50,threshold,strict);
        const early = runs.filter(r=>passed(r,20)).length;
        const qualified = 100*early/runs.length>=Number(el('floor').value);
        rows.push({name, early, result, qualified, n:runs.length,
            distance:Math.abs(100*result.broken/runs.length-Number(el('goal').value))});
    }
    rows.sort((a,b)=>Number(b.qualified)-Number(a.qualified) || a.distance-b.distance);
    const message = rows.length<2?'Tarama için tabanla tam eşleşen en az iki ayrı R50 denemesi yükle.':
        !rows[0].qualified?'R20 alt sınırını geçen aday yok.':
        'En yakın ölçüm • '+rows.filter(r=>r.qualified&&r.distance===rows[0].distance).map(r=>r.name).join(', ')+
        '. Aynı değişkenin farklı değerlerini kıyasla ve ayrı tohumlarla doğrula.';
    el('ranking').innerHTML = '<aside>'+escapeText(message)+'</aside>'+table(['Kol','Başlangıç','R20','R50','Kırılma','Hedeften fark (puan)'],
        rows.map(r=>[escapeText(r.name),r.n,rate(r.early,r.n),rate(r.result.completed,r.n),rate(r.result.broken,r.n),number(r.distance)]));
}

function selectField() {
    const snap = fields[el('snapshot').value];
    source = snap.field[0].id;
    renderFarm();
}

function renderFarm() {
    const snap = fields[el('snapshot').value];
    const grid = el('farm');
    grid.replaceChildren();
    const {direct,indirect,b,c} = coverage(snap,source);
    const advanced = el('mode').value==='C';
    el('cControl').hidden = !advanced;
    const cells = new Map(snap.field.map(cell=>[[cell.x,cell.z].join(),cell]));
    const xs = snap.field.map(cell=>cell.x), zs = snap.field.map(cell=>cell.z);
    grid.style.gridTemplateColumns = 'repeat('+(Math.max(...xs)-Math.min(...xs)+1)+',1fr)';
    for (let z=Math.max(...zs);z>=Math.min(...zs);z--) {
        for (let x=Math.min(...xs);x<=Math.max(...xs);x++) {
            const cell = cells.get([x,z].join());
            if (!cell) { grid.append(document.createElement('span')); continue; }
            const button = document.createElement('button');
            button.className = cell.id===source?'source':direct.has(cell.id)?'near':advanced&&indirect.has(cell.id)?'far':'';
            button.innerHTML = '<b>'+(cell.id+1)+'</b>'+cell.score+' p';
            button.title = cell.tile+' · '+x+', '+z;
            button.onclick = ()=>{ source=cell.id; renderFarm(); };
            grid.append(button);
        }
    }
    const bonus = b*el('boostB').value/100 + (advanced? c*el('boostC').value/100:0);
    el('bValue').textContent = '%'+el('boostB').value;
    el('cValue').textContent = '%'+el('boostC').value;
    el('estimate').textContent = 'R'+snap.round+' · '+snap.total+' → '+number(snap.total+bonus)+' puan · '+times((snap.total+bonus)/snap.total);
    el('reach').textContent = 'B · '+direct.size+' saksı, '+b+' puan'+(advanced?'  /  C · '+indirect.size+' ek saksı, '+c+' puan':'');
    const required = snap.total*Number(el('desired').value) - (advanced ? c*el('boostC').value : 0);
    let advice = 'Bitişik saksılardan puan gelmediği için B bonusu etkisiz.';
    if (required<=0) advice = 'Hedef için B bonusu gerekmiyor.';
    else if (b>0) advice = 'Hedef için gereken B bonusu yaklaşık %'+number(required/b,1)+
        (required/b>300?' (kaydırıcı aralığının üzerinde).':'.');
    el('solve').textContent = el('desired').value && el('desired').validity.valid ? advice : '0–1000 arasında bir yüzde yaz.';
    const stats = placementTest(fields,Number(el('boostB').value)/100,advanced?Number(el('boostC').value)/100:0);
    el('fieldStats').innerHTML = card('Rastgele kaynak',delta(1+stats.random),'Medyan puan artışı')+
        card('Planlı kaynak',delta(1+stats.planned),'Medyan puan artışı')+
        card('Planlı / rastgele',delta(stats.relative),'Eşleşmiş puan farkı')+
        card('Planlı seçimin önde olduğu',stats.wins+' / '+fields.length,stats.losses+' geride · '+(fields.length-stats.wins-stats.losses)+' eşit');
    el('fieldNote').textContent = example.fieldName+' · '+fields.length+' kayıt · Sabit tarla örnekleri güç eğrisi seçiminden bağımsızdır.';
}

function guard(fn) {
    el('problem').hidden = true;
    try { fn(); }
    catch (e) { el('problem').textContent=e.message; el('problem').hidden=false; }
}

function panel(name) {
    for (const tab of ['power','farm','odds','path','pilot']) {
        el(tab+'Tab').classList.toggle('active',name===tab);
        el(tab+'Panel').hidden=name!==tab;
    }
    guard({power:render,farm:renderFarm,odds:renderOdds,path:drawPath,pilot:renderPilot}[name]);
}

function load(records, split=false) {
    const runs = records.flatMap(({name,text})=>readRuns(text,name));
    if (split) for (const run of runs) run.arm = run.filename+' · '+run.arm;
    const grouped = groupRuns(runs);
    groups = grouped;
    const choices = [...groups.keys()].map(name=>[name,name]);
    for (const id of ['base','test']) options(id,choices);
    for (const id of ['soloA','soloB','free']) options(id,[['','Kapalı'],...choices]);
    const compare = records!==example?.records && choices.length>1 &&
        [...groups.get(choices[0][0]).keys()].some(key=>groups.get(choices[1][0]).has(key));
    el('test').selectedIndex = compare?1:0;
    const bots = [...new Set(runs.map(r=>r.policy))];
    options('bot',[['standard','Dört standart bot'],['*','Tüm botlar'],...bots.map(b=>[b,b])]);
    if (!bots.some(b=>standard.includes(b))) el('bot').value='*';
    el('files').textContent = records.map(file=>file.name).join(' · ');
    el('limit').value=runs.some(r=>r.last>20)?'50':'20';
    panel('power');
}

function reset() {
    if (!example) return;
    fields=example.fields;
    options('snapshot',fields.map((s,i)=>[i,'R'+s.round+' · '+s.policy+' · Tohum '+s.seed]));
    if (fields.length) selectField();
    load(example.records);
}

el('upload').onchange = async event=>{
    const files = [...event.target.files];
    event.target.value='';
    if (!files.length) return;
    try {
        const records = await Promise.all(files.map(async file=>({name:file.name,text:await file.text()})));
        guard(()=>load(records,el('split').checked));
    } catch (e) { guard(()=>{throw e;}); }
};
el('reset').onclick = ()=>guard(reset);
for (const name of ['power','farm','odds','path','pilot']) el(name+'Tab').onclick=()=>panel(name);
el('pilotTab').hidden=!example?.pilot?.length;
el('pilotSeed').onchange=()=>guard(renderPilot);
el('pathTab').hidden=!example?.paths.length;
if (example?.paths.length) {
    options('timeline',example.paths.map((path,i)=>[i,path.policy+' · '+path.seed]));
    options('family',Object.entries(families));
    options('pairFamily',Object.entries(families));
    for (const id of ['pairFamily','policyChoice']) el(id).onchange=()=>guard(drawPairs);
    el('family').value='Electric';
    el('timeline').onchange=()=>guard(drawPath);
    for (const id of ['stage','family','tileLevel','procBoost']) el(id).onchange=()=>guard(drawRolls);
}
options('recipe',recipes.map((r,i)=>[i,r[0]]));
el('recipe').onchange=()=>guard(changeRecipe);
for (const id of ['side','tier','countA','countB','sampleSeed']) el(id).onchange=()=>guard(renderOdds);
guard(changeRecipe);
for (const id of ['base','test','bot','limit','threshold','goal','window','soloA','soloB','free','floor'])
    el(id).onchange=()=>guard(render);
el('snapshot').onchange=selectField;
for (const id of ['mode','boostB','boostC','desired']) el(id).oninput=renderFarm;
el('rank').onclick=()=>guard(rank);
el('reset').hidden=!example;
el('farmTab').hidden=!example?.fields.length;
if (example) guard(reset);
else {
    el('results').hidden=true;
    el('status').textContent='Başlamak için ana BalanceRuns CSV dosyalarını seç.';
}
