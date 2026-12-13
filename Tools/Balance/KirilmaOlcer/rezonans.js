// Tek bir çekilişte on tarif aynı tarlayı görür. Satın alma, hasat veya ölüm simüle edilmez.
function recipePaths(paths, weights, seed=110, trials=1000) {
    const complete=paths.filter(p=>p.stages.at(-1).round===50);
    if (!complete.length) throw Error('R50 takvimi bulunamadı.');
    const picks=sampler(seed), positions=sampler(seed+1), types=sampler(seed+2);
    const rounds=[10,20,30,40,50];
    const results=rounds.map(()=>recipes.map(()=>0));
    const windows=new Map();
    const rings=[];
    for (let r=1;r<=5;r++) {
        const lines=[];
        for(let x=-r;x<=r;x++) for(let z=-r;z<=r;z++) {
            const cell=11*(x+5)+z+5;
            if (r===1 || Math.max(Math.abs(x),Math.abs(z))===r) rings.push(cell);
            if (x+2<=r) lines.push([cell,cell+11,cell+22]);
            if (z+2<=r) lines.push([cell,cell+1,cell+2]);
        }
        windows.set(2*r+1,lines);
    }
    for(let t=0;t<trials;t++) {
        const path=complete[Math.floor(picks()*complete.length)];
        const board=Array(121).fill(null), free=[];
        let open=0,placed=0;
        for(const stage of path.stages) {
            const {side,total,active,round}=stage;
            if (side*side<open || total<placed || total>side*side || !windows.has(side))
                throw Error('Tarla takvimi tutarsız.');
            while(open<side*side) free.push(rings[open++]);
            const sum=active.reduce((s,key)=>s+weights[key],0);
            if (!(sum>0)) throw Error('Karo ağırlığı eksik.');
            while(placed<total) {
                const index=Math.floor(positions()*free.length);
                const cell=free[index];
                free[index]=free[free.length-1];
                free.pop();
                let ticket=types()*sum;
                board[cell]=active.find(k=>(ticket-=weights[k])<0) || active.at(-1);
                placed++;
            }
            const ri=rounds.indexOf(round);
            if (ri<0) continue;
            recipes.forEach(([,a,n,b],i)=>{
                const ok=windows.get(side).some(line=>{
                    let count=0,other=!b;
                    for(const c of line) {
                        if (board[c]===a) count++;
                        if (b==='Behavior'?behaviors.includes(board[c]):board[c]===b) other=true;
                    }
                    return count>=n && other;
                });
                if (ok) results[ri][i]++;
            });
        }
    }
    return {rounds,results,trials,paths:complete.length};
}

function renderPilot() {
    const {rounds,results,trials,paths}=recipePaths(example.paths,example.tiles.weights,Number(el('pilotSeed').value));
    el('sampleNote').textContent=number(trials)+' rastgele tarla · R50’ye ulaşan '+paths+' kayıtlı takvim · 1×3 saksı iki yönde de denenir.';
    el('access').innerHTML=table(['Tarif',...rounds.map(r=>'R'+r)],recipes.map(([name],i)=>
        [name,...results.map(counts=>rate(counts[i],trials))]));
    const data=example.pilot;
    if (!data) return;
    el('controlNote').textContent=data[0].score===null
        ? 'Özdeş kontrol tekrarları farklı sonuç üretti. Tarla puanı karşılaştırmasını gizledik. Saksının anlık değerleri aynı nesnede ölçüldü.'
        : 'Üç özdeş kontrol çifti eşleşti. Son üç sütun tüm tarlada gözlenen farkları gösterir. Kalıcı bir denge katsayısı çıkarmak için daha fazla tarla gerekiyor.';
    const change=v=>v===1?'%0':delta(v);
    el('probe').innerHTML=table(['Tarif','Etkin tur / 50','Saksıda ölçülen','Saksı medyanı','Tarla','En düşük','Medyan','En yüksek'],data.map(d=>
        [escapeText(d.name),d.active,escapeText(d.metric),change(d.mid),escapeText(d.unit),change(d.lo),change(d.score),change(d.hi)]));
}
