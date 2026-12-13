// Yer dağılımı, seçilmiş karo sayıları sabitken ve alan tek aşamada açıkken.
// Kademeler Assets/Resources/ResonanceRules.asset ile aynı hücre sayımlarını kullanır.
const recipes = [
    ['Bilgelik','Water',2], ['Şöhret','Energy',2], ['Odak','Damage',2],
    ['Bolluk','Duplicate',2], ['Kristal Bahçe','Crystal',2],
    ['Elektrik Bilgisi','Water',2,'Electric'], ['Değerli Hasat','Energy',2,'Crystal'],
    ['Verimli Toprak','Duplicate',2,'Fertile'], ['Nadir Fidanlık','Crystal',2,'Fertile'],
    ['Güçlendirilmiş Hasat','Damage',1,'Behavior']
];
const tileNames = {Water:'Su / XP', Energy:'Enerji', Damage:'Hasar', Duplicate:'İkiz', Crystal:'Kristal',
    Electric:'Elektrik', Fertile:'Verimli', Behavior:'Davranış'};
const sizes = [[1,2],[1,3],[2,2],[2,3]];
const behaviors = ['Explosive','Electric','Tornado','Boomerang'];

function choose(n,k) {
    if (k<0 || k>n) return 0;
    let count = 1;
    for (let i=1;i<=k;i++) count = count*(n-i+1)/i;
    return count;
}

function fixedChance(n, a, b, size, minA, minB) {
    if (size>n) return 0;
    let count = 0;
    for (let x=minA;x<=size;x++) {
        for (let y=minB;y<=size-x;y++) {
            count += choose(a,x)*choose(b,y)*choose(n-a-b,size-x-y);
        }
    }
    return count/choose(n,size);
}

function footprints(ground, width, height) {
    const index = new Map(ground.map(([x,z],i)=>[[x,z].join(),i]));
    const places = [];
    const shapes = width===height ? [[width,height]] : [[width,height],[height,width]];
    for (const [w,h] of shapes) {
        for (const [x,z] of ground) {
            const cells = [];
            for (let i=0;i<w;i++) for (let j=0;j<h;j++) cells.push(index.get([x+i,z+j].join()));
            if (!cells.includes(undefined)) places.push(cells);
        }
    }
    return places;
}

function matchesRecipe(board, cells, minA, minB) {
    let a=0, b=0;
    for (const index of cells) {
        if (board[index]===1) a++;
        if (board[index]===2) b++;
    }
    return a>=minA && b>=minB;
}

function observed(snapshot, recipe, minA, minB, size) {
    const ground = snapshot.ground;
    const board = ground.map(([,,id,tile])=>{
        if (tile===recipe[1]) return 1;
        if (recipe[3]==='Behavior' ? behaviors.includes(tile) : tile===recipe[3]) return 2;
        return 0;
    });
    const planted = new Map();
    ground.forEach(([,,id],index)=>{
        if (id<0) return;
        if (!planted.has(id)) planted.set(id,[]);
        planted.get(id).push(index);
    });
    const eligible = cells=>matchesRecipe(board,cells,minA,minB);
    const possible = footprints(ground,...size).filter(eligible);
    return {possible:possible.length>0,
        vacant:possible.some(cells=>cells.every(i=>ground[i][2]<0)),
        active:[...planted.values()].some(eligible)};
}

function sampler(seed) {
    let state = seed>>>0;
    return function random() {
        state = (state + 0x9e3779b9) >>> 0;
        let v = state;
        v = Math.imul(v ^ (v>>>16),0x21f0aaad);
        v = Math.imul(v ^ (v>>>15),0x735a2d97);
        return ((v ^ (v>>>15))>>>0)/4294967296;
    };
}

// Aynı hücre farklı saksı adaylarında yer alabilir. Bir tarlanın en az bir eşleşmesi tek olaydır.
function placementOdds(side, a, b, minA, minB, seed, trials) {
    const n = side*side;
    const ground = Array.from({length:n},(_,i)=>[i%side, Math.floor(i/side)]);
    const models = sizes.map(([w,h])=>{
        const places = footprints(ground,w,h);
        const p = fixedChance(n,a,b,w*h,minA,minB);
        return {w,h,p,places,hits:0};
    });
    const board = new Uint8Array(n);
    const order = new Uint8Array(n);
    const random = sampler(seed);
    for (let trial=0;trial<trials;trial++) {
        for (let i=0;i<n;i++) order[i]=i;
        board.fill(0);
        for (let i=0;i<a+b;i++) {
            const j = i+Math.floor(random()*(n-i));
            const cell = order[j];
            order[j]=order[i];
            board[cell]=i<a?1:2;
        }
        for (const model of models) {
            if (model.p && model.places.some(cells=>matchesRecipe(board,cells,minA,minB))) model.hits++;
        }
    }
    for (const model of models) {
        model.any = model.hits/trials;
        // İki aynı karo ve domino için her komşu ikili tek bir yerleşimdir.
        model.exact = model.p===0 || model.p===1 || (model.w*model.h===2 && a+b===2);
        if (model.exact) model.any = model.p===1 ? 1 : model.places.length*model.p;
    }
    return models;
}

function changeRecipe() {
    const recipe = recipes[Number(el('recipe').value)];
    el('aLabel').textContent = tileNames[recipe[1]]+' karo sayısı';
    el('bLabel').textContent = tileNames[recipe[3]]+' karo sayısı';
    el('secondary').hidden = !recipe[3];
    const max = recipe[3] ? (recipe[3]==='Behavior' ? 2 : recipe[2]) : 4;
    options('tier',Array.from({length:max-recipe[2]+1},(_,i)=>[recipe[2]+i,'En az '+(recipe[2]+i)+' '+tileNames[recipe[1]]]));
    renderOdds();
}

function renderOdds() {
    const recipe = recipes[Number(el('recipe').value)];
    const side = Number(el('side').value);
    const a = Number(el('countA').value);
    const b = recipe[3]?Number(el('countB').value):0;
    const minA = Number(el('tier').value);
    const minB = recipe[3]?1:0;
    el('oddsOutput').hidden=true;
    if (!Number.isInteger(a)||!Number.isInteger(b)||a<0||b<0||a+b>side*side)
        throw Error('Karo sayıları açık alanı aşmayan tam sayılar olmalı.');
    const trials = 4000;
    const models = placementOdds(side,a,b,minA,minB,Number(el('sampleSeed').value),trials);
    const pct = v=>'%'+number(v*100,4);
    el('oddsTable').innerHTML=table(['Saksı','Olası yer','Sabit konum','En az bir yer','Beklenen yer sayısı'],
        models.map(m=>[m.w+'×'+m.h,m.places.length,pct(m.p),(m.exact?'':'≈ ')+pct(m.any),number(m.places.length*m.p,3)]));
    const snapshots = fields.filter(s=>s.ground);
    el('realFields').hidden = !snapshots.length;
    if (snapshots.length) {
        el('realRows').innerHTML = table(['Saksı','Uygun desen','Boş alanda desen'],sizes.map(size=>{
            const stats = snapshots.map(s=>observed(s,recipe,minA,minB,size));
            return [size.join('×'),stats.filter(v=>v.possible).length+' / '+stats.length,
                stats.filter(v=>v.vacant).length+' / '+stats.length];
        }));
        const count = snapshots.filter(s=>observed(s,recipe,minA,minB,sizes[0]).active).length;
        el('active').textContent = snapshots.length+' kayıtlı tarlanın '+count+' tanesinde seçilen tarif bir saksının altında kurulmuş (tüm boylar).';
    }
    el('oddsOutput').hidden=false;
}
