using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;
// Güncel hilal kuralı (Docs/CrescentFamily/CursorRoute.md + 22–24 Ekim düzeltmeleri, Docs/FullMoonSingle-20261022): dalga imleç halkasının
// kenarından (halka + bıçak ucu) doğar, rastgele bir ana yönde CursorRange kadar ilerler (hız moveSpeed), her bitkiye bir kez vurur. Dolunay
// her ana hilalle yalnız bir büyük ek hilal çıkarır, ana hilalden farklı yönde. 3 Aralık 2026: "tam imleç noktasından doğar", "Dolunay iki
// ek dalga" ve sabit hücre / 0,3 sn beklentileri bu kurala göre güncellendi; geometri beklentileri dalganın kendi verisinden hesaplanır.
// Halkadan doğuşun görsel ayrıntıları MoonPolishVerification'da.
[InitializeOnLoad]
public static class MoonCursorVerification
{
 static object W(int i){var a=(Array)typeof(CrescentEffect).GetField("waves",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(C);return a.GetValue(i);}
 static T WF<T>(object w,string n)=>(T)w.GetType().GetField(n,BindingFlags.Public|BindingFlags.Instance).GetValue(w);
 // Dalganın rota hücreleri (doğumdaki açık tarla sınırı içinde kalanlar): oyunun vurabileceği hücreler.
 static List<GridPosition> RouteCells(CrescentEffect.VisualWave r,FieldBounds b){var list=new List<GridPosition>();int dx=(int)r.Direction.x,dz=(int)r.Direction.z;for(int s=0;s<r.Steps;s++){var c=new GridPosition(r.StartX+dx*s,r.StartZ+dz*s);if(b.Contains(c)&&FieldCells.IsOpen(FieldCells.Grid,c))list.Add(c);}return list;}
 const string Key="MoonCursorVerification";static int phase=-1;static double next;static readonly List<string> notes=new();static readonly List<GridPosition> hits=new();
 static RunEffects Fx=>RunEffects.Instance;static CrescentEffect C=>Fx.Find<CrescentEffect>();static LateGamePresenter P=>Object.FindAnyObjectByType<LateGamePresenter>();
 static readonly List<int> amounts=new();static readonly List<double> times=new();static double started;
 static object Lab(string n,params object[] a){var m=typeof(GecOyunV1Verification).GetMethod(n,BindingFlags.NonPublic|BindingFlags.Static);return m.Invoke(null,m.GetParameters().Select((p,i)=>i<a.Length?a[i]:p.DefaultValue).ToArray());}
 static object Call(object o,string n,params object[] a)=>o.GetType().GetMethod(n,BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).Invoke(o,a);
 static void Check(bool c,string n){if(!c)throw new Exception(n);notes.Add("PASS "+n);}
 static void Add(string id){var r=(BossRewardSO)Lab("Find",id);if(!Fx.TryAdd(r.effect,-1))throw new Exception(id);}
 static void Fresh(){Fx.ClearAll();Fx.enabled=false;Lab("Refill",false);Add("hilal_darbesi");hits.Clear();}
 static void Damage(PlantHealth p,int amount,DamageType type){if(type==DamageType.Reward){hits.Add(FieldCells.Grid.GetGridPosition(p.transform.position));amounts.Add(amount);times.Add(Fx.Clock);}}
 static CrescentEffect.VisualWave Launch(Vector3 at){Call(C,"Launch",at);C.TryVisual(0,out var v);return v;}
 static void Drain(){for(int n=0;n<30&&C.ActiveWaves>0;n++)for(int i=0;i<4;i++)C.OnTimer(0,i,0,0);Call(Fx,"DropTimers");}
 static MoonCursorVerification(){EditorApplication.update+=Tick;}
 public static void RunBatch(){if(!Application.dataPath.Contains("VerificationProject"))throw new Exception("isolated only");GecOyunV1Verification.RunBatch();SessionState.SetBool("GecOyunV1Verification",false);SessionState.SetBool(Key,true);}
 static void Tick(){if(!SessionState.GetBool(Key,false)||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;if(next==0){next=EditorApplication.timeSinceStartup+2;return;}if(EditorApplication.timeSinceStartup<next){EditorApplication.QueuePlayerLoopUpdate();return;}
 try{switch(phase){
 case -1:if(double.IsNaN((double)Lab("Lab")))return;PlantHealth.AnyDamaged+=Damage;Check(MetaSave.LastLoad==MetaSave.LoadResult.MemoryOnly,"isolated memory-only GameScene");break;
 case 0:
  Fresh();Lab("Strike",100f,.1f,0f);Lab("AttackAt",new Vector3(9,0,9));Check(C.Counter==4&&C.Launched==0,"one real direct swing damaging four plants charges four");
  Lab("AttackAt",new Vector3(9,0,9));Check(C.Counter==2&&C.Launched==1,"second four-target swing launches once and retains 2/6");
  C.TryVisual(0,out var v);var w0=W(0);var center=WF<Vector3>(w0,"cursorCenter");float ring=WF<float>(w0,"ringRadius");
  Check(Vector3.Distance(v.Position,center+v.Direction*(ring+CrescentEffect.BladeTip))<.001f&&Mathf.Abs(center.x-9)<.001f&&Mathf.Abs(center.z-9)<.001f,$"wave is born on the cursor ring edge (ring {ring:0.##} + blade tip), straight out from the attack point");
  Drain();Check(C.Counter==2,"wave damage does not refill direct counter");Lab("AttackAt",new Vector3(-50,0,-50));Check(C.Counter==2,"empty swing does not charge");
  Fresh();Lab("Strike",100f,100f,0f);Lab("AttackAt",new Vector3(10,0,10));Check(C.Counter==1&&C.Launched==4&&C.Skipped==16,"121 real plant hits produce 20 threshold attempts, capacity four, remainder one");Drain();
  Fresh();Lab("Strike",100f,.1f,1f);Lab("AttackAt",new Vector3(9,0,9));Check(C.Counter==4,"four critical hits count four plants, not extra crit charges");
  var untouched=(PlantHealth)Lab("PlantAt",1,1);untouched.TakeDamage(10,DamageType.Explosion);Check(C.Counter==4,"behavior damage never charges cursor wave");
  // A zero-damage direct attack is recorded by the shared feed but must not count.
  Lab("Strike",0f,.1f,0f);
  var report=new DirectAttackReport();typeof(DirectAttackReport).GetMethod("Start",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(report,new object[]{Vector3.zero,1f,new List<GridObject>()});
  typeof(DirectAttackReport).GetMethod("Record",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(report,new object[]{FieldCells.Grid.GetGridObject(new GridPosition(1,1)),untouched,100,false,false,null});
  C.AttackEnd(report);Check(C.Counter==4,"blocked/non-damaging recorded hits do not charge");
  Fresh();var rng=typeof(RunEffects).GetField("random",BindingFlags.NonPublic|BindingFlags.Instance);var initial=rng.GetValue(Fx);var dirs=new HashSet<Vector3>();
  FieldCells.TryBounds(out var openBounds);
  for(int n=0;n<40;n++){hits.Clear();var cursor=new Vector3(10.3f,0,10.2f);var r=Launch(cursor);dirs.Add(r.Direction);CheckRoute(r);var born=WF<Vector3>(W(0),"birth");var expected=RouteCells(r,openBounds);Drain();
   if(hits.Count!=expected.Count||hits.Distinct().Count()!=hits.Count||hits.Any(h=>!expected.Contains(h)))throw new Exception($"once-only route hits {n}: {hits.Count} hits, route cells {expected.Count}");
   C.TryVisual(0,out var end);Check(Vector3.Distance(end.Position,born)<=C.CursorRange+.001f&&Vector3.Cross(end.Position-born,r.Direction).sqrMagnitude<.001f,"bounded straight route from its ring birth, no cursor snap "+n);}
  Check(dirs.Count==4,"all four cardinal directions selected from the cursor cell");Check(initial.Equals(rng.GetValue(Fx)),"private direction RNG leaves reward RNG untouched");
  Fresh();Lab("Strike",100f,.1f,0f);Add("buyuyen_ay");Add("dolunay");var forward=Launch(new Vector3(10,0,10));
  C.TryVisual(1,out var extra);bool third=C.TryVisual(2,out _);var fw=W(0);var extraBirth=WF<Vector3>(W(1),"birth");
  Check(C.FullMoons==1&&extra.Active&&extra.Returning&&extra.HalfWidth>=1&&extra.Direction!=forward.Direction&&!third,$"Dolunay: one large extra moon at launch in a different direction, not two (extra half {extra.HalfWidth}, third wave {third})");
  Check(Vector3.Distance(extraBirth,WF<Vector3>(fw,"cursorCenter")+extra.Direction*(WF<float>(fw,"ringRadius")+CrescentEffect.BladeTip))<.001f,"extra moon starts at its own side of the original cursor ring");
  Lab("SetHealth",forward.StartX,forward.StartZ,1);Lab("SetHealth",forward.StartX+(int)forward.Direction.x,forward.StartZ+(int)forward.Direction.z,1);
  Capture("Base");amounts.Clear();C.OnTimer(0,0,0,0);Check(amounts.Count==1&&amounts[0]==80,"base moon deals configured 80 damage");C.TryVisual(0,out var grown);Check(grown.HalfWidth==1,"first-cell harvest grows remaining wave");Capture("Growth");
  amounts.Clear();C.OnTimer(0,0,0,0);Check(forward.Steps<2||amounts.Count==3&&amounts.All(a=>a==100),$"grown front applies 100 damage to three cells ({amounts.Count} hits: {string.Join(",",amounts)}, steps {forward.Steps})");
  amounts.Clear();C.OnTimer(0,1,0,0);Check(amounts.Count>0&&amounts.All(a=>a==56),$"extra moon applies configured 56 damage ({string.Join(",",amounts)})");
  typeof(RunEffects).GetProperty("Clock").GetSetMethod(true).Invoke(Fx,new object[]{Fx.Clock+.15});Capture("FullMoonPair");Drain();Check(C.FullMoons==1,"extra moon cannot create another full moon");
  var pairs=new HashSet<string>();
  for(int n=0;n<40;n++)
  {
   Lab("Refill",false);var f=Launch(new Vector3(10,0,10));C.TryVisual(1,out var one);
   Check(one.Active&&one.Direction!=f.Direction&&!C.TryVisual(2,out _),"main + one extra in distinct directions on trigger "+n);
   pairs.Add(string.Join("/",new[]{f.Direction.ToString(),one.Direction.ToString()}.OrderBy(s=>s)));Drain();
  }
  Check(pairs.Count==6,"all six distinct unordered cardinal pairs exercised");
  Fresh();Add("buyuyen_ay");var resetWave=Launch(new Vector3(10,0,10));Lab("SetHealth",resetWave.StartX,resetWave.StartZ,1);C.OnTimer(0,0,0,0);C.OnTimer(0,0,0,0);Check(C.GrowthGains==1&&C.GrowthResets==1,$"harvest grows and next nonlethal step resets growth (gains {C.GrowthGains}, resets {C.GrowthResets}, steps {resetWave.Steps})");Drain();
  Fresh();Lab("Strike",100f,1.5f,0f);Add("buyuyen_ay");Add("dolunay");
  // Halkadan doğan dalga saldırı alanının dışındaki bitkileri biçer (eski kuralda imleç hücresinden başlıyordu): dışarıdakiler kırılgan.
  for(int x=0;x<11;x++)for(int z=0;z<11;z++)Lab("SetHealth",x,z,x>=4&&x<=6&&z>=4&&z<=6?150:1);
  Lab("AttackAt",new Vector3(10,0,10));Drain();Check(C.Launched==1&&C.GrowthGains>=2&&C.FullMoons==1,$"real direct attack naturally charges crescent, grows it and triggers full moon pair (launched={C.Launched}, growth={C.GrowthGains}, full={C.FullMoons}, counter={C.Counter})");
  for(int x=0;x<11;x++)for(int z=0;z<11;z++)if(x<4||x>6||z<4||z>6)FieldCells.Ground(FieldCells.Grid,new GridPosition(x,z)).Lock();break;
 case 1:
  Fresh();Lab("Strike",100f,.1f,0f);FieldCells.TryBounds(out var smallBounds);var smallDirs=new HashSet<Vector3>();
  for(int n=0;n<32;n++){hits.Clear();var r=Launch(new Vector3(10,0,10));smallDirs.Add(r.Direction);CheckRoute(r);var cells=RouteCells(r,smallBounds);Drain();if(hits.Count!=cells.Count||hits.Any(h=>h.x<4||h.x>6||h.z<4||h.z>6))throw new Exception($"small-field bounds: {hits.Count} hits, {cells.Count} open route cells");}
  Check(smallDirs.Count==4,"3x3 cursor routes choose all directions and never strike outside the open field");
  var frozen=Launch(new Vector3(10,0,10));var frozenCells=RouteCells(frozen,smallBounds);GridUnlockManager.Instance.UnlockNextTier(11);hits.Clear();Drain();Check(hits.Count==frozenCells.Count,$"expansion does not extend born route ({hits.Count} / {frozenCells.Count})");break;
 case 2:
  Fresh();var last=Launch(new Vector3(10,0,10));Call(P,"LateUpdate");Check(P.MoonItems==1,"one pooled visual per wave");Time.timeScale=0;C.TryVisual(0,out last);paused=last.Position;break;
 case 3:
  C.TryVisual(0,out var pausedView);Check(pausedView.Position==paused&&C.Steps==0,"pause freezes cursor wave");Time.timeScale=1;Call(Fx,"HandleRoundEnded");Call(P,"LateUpdate");Check(C.ActiveWaves==0&&P.MoonItems==0&&Fx.PendingTimers==0,"round cleanup removes waves and timers");
  Fresh();Launch(new Vector3(10,0,10));Call(Fx,"HandleRunStarted");Call(P,"LateUpdate");Check(P.MoonItems==0&&Fx.Active.Count==0,"restart clears cursor effects");break;
 case 4:
  Fresh();times.Clear();started=Fx.Clock;var timed=Launch(new Vector3(10,0,10));var tw=W(0);FieldCells.TryBounds(out var timedBounds);
  timedFirst=WF<float>(tw,"firstDistance")/WF<float>(tw,"speed");timedStep=FieldCells.CellSize/WF<float>(tw,"speed");timedTotal=WF<float>(tw,"travelDistance")/WF<float>(tw,"speed");timedHits=RouteCells(timed,timedBounds).Count;
  Fx.enabled=true;Time.captureDeltaTime=.05f;break;
 case 5:
  if(Fx.Clock-started<timedTotal+.3){EditorApplication.QueuePlayerLoopUpdate();return;}
  bool onTime=times.Count==timedHits;for(int i=0;i<times.Count&&onTime;i++){double due=timedFirst+i*timedStep;onTime=times[i]-started>=due-.001&&times[i]-started<=due+.06;}
  Check(onTime,$"real scheduler strikes each cell when the blade reaches it (distance / speed): {string.Join(", ",times.Select(t=>(t-started).ToString("0.00")))} s, expected {timedHits} from {timedFirst:0.00} s every {timedStep:0.00} s");
  Check(C.ActiveWaves==0&&Fx.PendingTimers==0,"real scheduler completes trailing movement and releases jobs");Finish(null);return;
 }phase++;next=EditorApplication.timeSinceStartup+.12;}catch(Exception e){Finish(e.InnerException??e);}EditorApplication.QueuePlayerLoopUpdate();}
 static Vector3 paused;static float timedFirst,timedStep,timedTotal;static int timedHits;
 static void Capture(string name){for(int i=0;i<10;i++)Call(P,"LateUpdate");Lab("Capture","MoonFamily_"+name);}
 static void CheckRoute(CrescentEffect.VisualWave r){if(r.Steps<0||Mathf.Abs(r.Direction.x)+Mathf.Abs(r.Direction.z)!=1)throw new Exception("cursor route direction");}
 static void Finish(Exception e){SessionState.SetBool(Key,false);PlantHealth.AnyDamaged-=Damage;Time.timeScale=1;Time.captureDeltaTime=0;File.WriteAllLines("Logs/MoonCursorVerification.txt",new[]{e==null?"PASS "+notes.Count+" checks":"FAIL "+e}.Concat(notes));EditorApplication.Exit(e==null?0:1);}
}
