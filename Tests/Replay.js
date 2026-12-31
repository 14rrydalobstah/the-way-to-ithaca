const rule="actions",mode=2;let counts={won:0,lost:0},wins=[];
for(let i=1;i<=100;i++){
beginRun(i);let steps=0;
while(++steps<500){
if(i<=3||g.phase==='won'||g.phase==='harbor'){
 const view=screen();
 restoreRun(snapshot());
 if(screen()!==view)throw Error("load "+g.phase);
}
if(g.phase==='shop'){g.shop(3);continue}
if(g.phase==='harbor'){g.dock();continue}
if(g.phase==='chart'){g.travel(i%g.paths.length);continue}
if(g.phase==='event'){g.resolve(0);if(g.phase==='event')g.resolve(2);continue}
if(g.phase==='camp'){g.rest(g.hp<30?-1:g.deck.find(id=>!g.up.includes(id)));continue}
if(g.phase==='loot'){
let t=g.offers[2][0],k=t.startsWith('D')?2:g.deck.length<g.slots?0:1;
g.take(k);continue}
if(g.phase!=='fight')break;
if(g.left&&mode===2&&g.kind===8&&g.dist===0){
 let i=g.pool.findIndex((v,j)=>g.steer(1,[j]));
 if(i>=0){g.move(1,[i]);continue}
 i=g.pool.findIndex(Boolean);if(i>=0){g.move(1,[i],true);continue}
}
let acts=g.deck.flatMap(id=>g.options(id).map(ids=>[id,ids]));
if(!acts.length){g.end();continue}
function score([id,ids]){let [,,d,b=0]=skills[id];return (d+Math.min(b,Math.max(0,g.intent-g.guard))*(mode?1.4:0))/ids.length}
let [id,ids]=acts.sort((a,b)=>score(b)-score(a))[0];g.use(id,ids,1)
}
if(steps>=500)throw Error("loop");counts[g.phase]++;if(g.phase==='won')wins.push(g.level+1)
}

// Inspect each first-sea exit without depending on the replay bot winning it.
const seen=new Set();
for(let seed=1;seed<=100;seed++){
 beginRun(seed);
 const gates=g.ocean.filter(n=>n.stage===0&&n.t===10);
 if(gates.length!==3||new Set(gates.map(n=>n.boss)).size!==3)throw Error('first gates '+seed);
 for(const gate of gates){
  const k=gate.boss;
  if(seen.has(k))continue;
  beginRun(seed);
  g.position=g.ocean.findIndex(n=>n.boss===k&&n.stage===0);
  g.route[g.level]=k;
  g.start();
  if(g.foe[0]!==gate.name)throw Error('gate name '+k);
  g.enemy=0;g.win();
  restoreRun(snapshot());
  if(!g.hasRelic(k)||g.curses[k]!==2)throw Error('legacy '+k);
  g.phase='event';g.event=['海上祭坛'];g.supplies=1;g.atone(k);
  if(!g.cursed(k)||g.supplies!==1)throw Error('free rite '+k);
  g.supplies=2;g.atone(k);
  if(g.cursed(k)||!g.hasRelic(k)||g.supplies!==0)throw Error('rite '+k);
  seen.add(k);
 }
}
if(seen.size!==5)throw Error('missing first boss');
// Fixed encounters exercise the live Expedition command layer, not the old Battle demo.
function fixture(kind=0){
 beginRun(17);
 g.route[g.level]=kind;
 g.start();
}
function expect(pass,what){if(!pass)throw Error('combat audit: '+what)}
function endCue(){
 const view=JSON.parse(screen());
 return JSON.parse(press(view.rows[view.battle.controls][2].id))
}
for(const [shield,keep,expected] of [[3,false,0],[5,false,0],[7,false,2],[19,false,6],[19,true,14]]){
 fixture();
 g.boons=[2];g.guard=shield;g.keep=keep;
 const cue=endCue();
 expect(g.guard===expected&&cue.block===Math.min(shield,5),'spent guard '+shield)
}
fixture();g.boons=[2,30];g.guard=2;g.end();
expect(g.guard===1,'spare guard');
fixture(1);g.dist=2;g.guard=11;g.keep=true;g.end();
expect(g.guard===1,'ranged damage before retreat');
fixture(13);g.heads=[2,40];g.enemy=42;g.bleed=2;
expect(g.incoming===0&&JSON.parse(screen()).battle.plan.includes('流血打断'),'head preview');
const cut=endCue();
expect(!cut.attack&&g.hp===48&&g.heads[0]===0&&g.heads[1]===40,'no attack after sever');
fixture(13);g.heads=[2,40];g.enemy=42;g.bleed=2;g.focus=1;
expect(g.incoming>0&&endCue().attack,'other head remains active');
fixture(2);g.dist=0;g.enemy=1;g.bleed=2;
expect(g.incoming>0&&endCue().attack,'shell absorbs bleeding');
fixture();g.bleed=g.enemy;
expect(!endCue().attack&&g.hp===48&&g.phase==='loot','bleed kill');
for(const id of [13,33,34,35,36,37,38]){
 fixture();g.hp=30;g.deck.push(id);g.up.push(id);
 const die=[id===35?5:1,'雷'];die.back=6;
 g.pool=[die,[1,''],[3,''],null,null];
 g.use(id,id===36?[0,1]:[0],1);
 expect(g.guard===4&&g.hp===(id===13?34:30),'upgrade '+id);
 restoreRun(snapshot());
 expect(g.guard===4&&g.locked(id),'upgrade save '+id)
}
fixture();g.fx.bind=true;g.start();g.deck.push(38);g.pool[0]=null;g.pool.push([3,'']);
restoreRun(snapshot());
const ui=JSON.parse(screen()), dice=ui.rows[ui.battle.controls+1];
expect(dice[0].label==='已用'&&dice[3].locked&&dice[4].label==='封锁'&&dice[5].label==='临时','dice labels');
press(dice[5].id);
const moves=JSON.parse(screen()).rows[ui.battle.helm+2];
expect(moves[0].id<0&&moves[0].reason==='这颗骰没有背面','flip missing back');
// Exact UI payment and exhaustive bot enumeration must agree for every subset.
for(const fused of [false,true]){
 fixture();g.dist=0;g.deck=skills.map((_,id)=>id);
 g.pool=[1,2,2,2,3,6,20].map(n=>Object.assign([n,''],{back:1}));
 g.pool[6].back=undefined;
 if(fused)g.boons.push(26);
 for(const id of g.deck){
  const valid=new Set(g.options(id).map(a=>a.join(',')));
  for(let mask=1;mask<128;mask++){
   const ids=g.pool.map((_,i)=>i).filter(i=>mask&(1<<i));
   expect(g.canPay(id,ids)===valid.has(ids.join(',')),'exact payment '+id+' '+mask)
  }
 }
 expect(!g.canPay(10,[1,1])&&!g.canPay(38,[6]),'invalid payment');
}
JSON.stringify(counts);
