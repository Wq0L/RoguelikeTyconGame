// Bir aileye odaklanan bot, üç normal adaydan o aileyi görünce alır.
// Yeni karo sayısı ve kilitler sabit. Seçimler XP'yi veya sonraki takvimi değiştirmez.
function selectedCount(stage, family, picks, random, focus) {
    const {weights} = example.tiles;
    const total = stage.active.reduce((sum,tile)=>sum+weights[tile],0);
    const p = stage.active.includes(family) ? weights[family]/total : 0;
    const offer = focus ? 1-(1-p)**3 : p;
    let hits=0;
    for (let i=0;i<picks;i++) if (random()<offer) hits++;
    return hits;
}

// Tohumlu yeniden dağıtım. Yeni halka açıldığında eski karolar yerlerinde kalır.
function pairPath(stages, seed, trials, draw=null) {
    const random = sampler(seed);
    const roll = sampler(seed+1);
    const rings = [];
    for (let radius=1;radius<=5;radius++) {
        for (let x=-radius;x<=radius;x++) for (let z=-radius;z<=radius;z++) {
            if (radius===1 || Math.max(Math.abs(x),Math.abs(z))===radius)
                rings.push((x+6)*13+z+6);
        }
    }
    // 13×13 tamponun dış çerçevesi satır uçlarının komşu sayılmasını önler.
    const water = new Uint8Array(169);
    const free = new Uint8Array(121);
    const checkpoints = stages.filter(s=>s.end).map(stage=>({stage,hits:0,edges:0,count:0}));
    for (let trial=0;trial<trials;trial++) {
        water.fill(0);
        let open=0, left=0, placed=0, waters=0, edges=0, index=0;
        for (const s of stages) {
            while (open<s.side*s.side) free[left++]=rings[open++];
            const added = s.total-placed;
            const selected = draw ? draw(s,added,roll) : s.water-waters;
            if (added<0 || added>left || selected<0 || selected>added)
                throw Error('Karo zaman çizgisi tutarsız • R'+s.round);
            for (let i=0;i<added;i++) {
                const pick = Math.floor(random()*left);
                const cell = free[pick];
                free[pick]=free[--left];
                if (i>=selected) continue;
                water[cell]=1;
                edges+=water[cell-13]+water[cell+13]+water[cell-1]+water[cell+1];
            }
            waters+=selected;
            placed=s.total;
            if (s.end) {
                const row = checkpoints[index++];
                row.hits+=Number(edges>0);
                row.edges+=edges;
                row.count+=waters;
            }
        }
    }
    return checkpoints.map(({stage,hits,edges,count})=>({stage,any:hits/trials,mean:edges/trials,count:count/trials}));
}

// Tek karonun düzgün dağılan zarını, üst sınırı uyguladıktan sonra ortala.
function clippedMean(lo,hi,cap) {
    if (lo>=cap) return cap;
    if (hi<=cap) return (lo+hi)/2;
    return cap - (cap-lo)**2/(2*(hi-lo));
}

const families = {Water:'Su',Energy:'Enerji',Crystal:'Kristal',Fertile:'Verimli',Damage:'Hasar',
    Explosive:'Patlama',Electric:'Elektrik',Duplicate:'İkiz',Boomerang:'Bumerang',Tornado:'Hortum'};

function rollStats(tile, luck, level, chanceFactor) {
    const {rolls,rarity} = example.tiles;
    const chance = behaviors.includes(tile) || tile==='Duplicate';
    const multiplier = (1+level*.25)*(behaviors.includes(tile)?chanceFactor:1);
    const cap = chance?1:tile==='Crystal'?95:Infinity;
    const tiers = rolls[tile].map(([low,high],i)=>{
        const lo = low*multiplier, hi = high*multiplier;
        return {lo:Math.min(cap,lo),hi:Math.min(cap,hi),p:rarity[luck][i]/100,value:clippedMean(lo,hi,cap)};
    });
    const expected = tiers.reduce((sum,t)=>sum+t.p*t.value,0);
    return {tiers,expected,chance};
}

function drawPath() {
    const path = example.paths[el('timeline').value];
    const rounds = path.stages.filter(s=>s.end);
    options('stage',rounds.map(s=>[s.round,'R'+s.round+' · '+s.side+'×'+s.side]));
    el('stage').value = rounds.find(s=>s.round>=20)?.round || rounds.at(-1).round;
    drawPairs();
    drawRolls();
}

function drawPairs() {
    const path = example.paths[el('timeline').value];
    const recorded = el('policyChoice').value==='recorded';
    el('pairFamily').disabled=recorded;
    const family = recorded?'Water':el('pairFamily').value;
    if (recorded) el('pairFamily').value='Water';
    const focus = el('policyChoice').value==='focus';
    const draw = recorded?null:(s,n,rng)=>selectedCount(s,family,n,rng,focus);
    const estimates = pairPath(path.stages,119,4000,draw);
    el('progression').innerHTML = table(['Dönem','Alan','Karo toplamı',families[family]+' adedi','En az bir 1×2 çifti','Ort. çift','Kart Sezgisi'],
        estimates.map(({stage:s,count,any,mean})=>['R'+s.round,s.side+'×'+s.side,s.total,number(count),rate(any,1),number(mean),s.luck]));
}

function drawRolls() {
    const path = example.paths[el('timeline').value];
    const s = path.stages.find(row=>row.round===Number(el('stage').value));
    const tile = el('family').value;
    const weight = example.tiles.weights;
    const total = s.active.reduce((sum,id)=>sum+weight[id],0);
    const p = s.active.includes(tile)?weight[tile]/total:0;
    const level = Number(el('tileLevel').value);
    const factor = Number(el('procBoost').value);
    const {tiers,expected,chance} = rollStats(tile,s.luck,level,factor);
    const display = v=>tile==='Crystal'?number(v)+' puan':(v<0?'−':'')+'%'+number(Math.abs(v)*100);
    const units = {Fertile:'Doğum aralığı',Crystal:'Nadirlik bonusu',Energy:'Puan katkısı',Damage:'Doğrudan hasar katkısı',Water:'XP katkısı'};
    const card = s.total===s.side*s.side?'Alan dolu':p===0?'Aile kilitli':rate(1-(1-p)**3,1);
    el('rollTitle').textContent = s.active.length+' açık aile · Kart Sezgisi '+s.luck+' · '+s.total+'/'+s.side**2+' karo';
    el('rollResult').textContent = 'Üç normal kartta en az bir teklif → '+card+'  /  '+
        (chance?'Uygun olay başına ortalama olasılık':units[tile])+' → '+display(expected);
    el('rollTable').innerHTML=table(['Nadirlik','Tek kartta nadirlik','En düşük','En yüksek','Ortalama'],
        tiers.map((t,i)=>[['Common','Rare','Epic','Legendary'][i],rate(t.p,1),display(t.lo),display(t.hi),display(t.value)]));
    el('procBoost').disabled=!behaviors.includes(tile);
}
