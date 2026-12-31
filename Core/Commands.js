let g, selected=[], multi=false, offer=-1, dieIndex=-1, face=-1, commands=[], page='', zoom=-1;
function resetChoice(){selected=[];multi=false;offer=dieIndex=face=-1}
function beginRun(seed){g=new Voyage(seed,'actions',true);resetChoice();page='';zoom=-1}
function snapshot(){
 return JSON.stringify({version:1,g,backs:g.pool?.map(v=>v?.back),saved:g.saved?.back})
}
function restoreRun(json){
 const s=JSON.parse(json);
 if(s.version!==1||!s.g?.ocean?.length)throw Error('无效存档');
 if(s.backs?.some((n,i)=>n!=null&&!s.g.pool?.[i])||(s.saved!=null&&!s.g.saved))throw Error('存档的骰面与骰背不匹配');
 g=Object.assign(Object.create(Voyage.prototype),s.g);
 s.backs?.forEach((n,i)=>{if(n!=null)g.pool[i].back=n});
 if(s.saved!=null)g.saved.back=s.saved;
 resetChoice();page='';zoom=-1
}
function press(i){const fn=commands[i];commands=[];const result=fn?.();return result?.cue??""}
const seas=['特洛伊余波','双险海峡','伊萨卡近海'];
const labels=['补给','祭坛','未知','休整','遗宝','战斗','伊萨卡','精英','商港','险地','首领'];
function skillText(id){
 let [name,r,d,b,x]=g.skill(id);
 x=({流血:'流血 +2，每次敌人行动前按层数造成伤害',穿甲:'忽略固定护甲，对岩甲额外削甲 6',留盾:'余盾保留至下回合',反射:'按预告伤害反击，旋涡首领除外'})[x]||x;
 if(x==='雷击')x='另加雷击 '+(g.phase==='fight'?g.boltDamage:4+6*g.has(10));
 return name+'  '+(id<4&&g.has(26)?'合计 ':'')+r+'  ·  '+g.costOf([],id)+' 行动点  '+(id<4?'可重复':[30,37].includes(id)?'用后冷却一回合':'每回合一次')+'\n'+[d?'伤害 '+d:'',b?'护盾 '+b:'',x].filter(Boolean).join('  ')
}
function skillCaption(id,delta){
 const [name,r,d,b,x]=g.skill(id);
 const title=name+(delta?delta>0?' +1':' −1':'');
 const cost=(id<4&&g.has(26)?'合计 ':'')+r+' / '+g.costOf([],id)+' 行动点';
 const details={33:'调整点数，保留刻印',34:'收起此骰，下回合取回',35:'平分成两骰，后者取大',36:'两骰合一，点数相加',37:'额外复制一颗无印骰',38:'翻到背面，保留刻印'};
 const effect=details[id]||({流血:'流血 +2',穿甲:'穿甲',留盾:'保留余盾',反射:'反射',雷击:'雷击 +'+g.boltDamage})[x]||x;
 return {title,cost,detail:[d?'伤害 '+d:'',b?'护盾 '+b:'',effect].filter(Boolean).join(' · ')}
}
function pact(k){
 const a=legacies[k];return a?a[0]+' · '+a[1]+' / '+a[2]+' · '+a[3]+'（两战）':'决战后驶入伊萨卡'
}
function screen(){
 commands=[];
 const v={section:page||g.phase,phase:g.phase,seed:g.seed,stop:g.stops.length,region:g.region,title:g.forecast+'    ·    生命 '+g.hp+'/48    银币 '+g.silver+'    补给 '+g.supplies+'    命运 '+g.fp+'/3',rows:[]};
 const cmd=f=>commands.push(f)-1;
 const action=(key,...args)=>()=>{
  if(key==='travel'){
   const path=[g.position,...g.paths[args[0]].via];
   g.travel(args[0]);resetChoice();zoom=-1;
   return {cue:JSON.stringify({path})};
  }
  const combat=g.phase==='fight'&&['use','move','end','provision','reroll'].includes(key);
  const before=combat&&{hp:g.hp,enemy:g.enemy,shield:g.guard,shell:g.shell,intent:g.incoming,spare:g.spare,dist:g.dist};
  g[key](...args);resetChoice();zoom=-1;
  if(!combat)return '';
  const id=key==='use'?args[0]:-1;
  const effect=key==='use'?(g.range(id)<=1?'slash':'arrow'):key;
  return {cue:JSON.stringify({effect,enemyTurn:key==="end",hp:g.hp-before.hp,enemy:g.enemy-before.enemy,armor:g.shell-before.shell,
    block:key==='end'&&g.enemy?Math.min(before.shield+before.spare,before.intent):0,
    shield:key==='end'?0:g.guard-before.shield,step:g.dist-before.dist,dead:g.enemy===0,lost:g.hp===0,
    attack:key==='end'&&before.intent>0&&g.enemy>0,heavy:id===4})};
 };
 const button=(text,fn,ok=true,on=false)=>({text,id:ok?cmd(fn):-1,on});
 const row=(...items)=>{if(items.length)v.rows.push(items)};
 const line=text=>{if(text)row({text,id:-2})};
 const grid=(items,n=3)=>{for(let i=0;i<items.length;i+=n)row(...items.slice(i,i+n))};
 const top=v.top=[];
 top.push(button(page?'返回':'船队与日志',()=>page=page?'':'book'));
 if(!page&&g.phase!=='chart')top.push(button('查看海图',()=>{page='map';zoom=g.region}));
 if(page==='book'){
  v.journal=[
    [g.forecast+'   ·   航行 '+(g.trail.length-1)+' 格', '生命 '+g.hp+' / 48     银币 '+g.silver+'     补给 '+g.supplies+'     命运 '+g.fp+' / 3',
     ...g.relics.map(k=>legacies[k][0]+' · '+legacies[k][1]),
     ...g.burdens.map(b=>b.title+' · '+b.detail+' · 剩 '+b.turns+' 战'),
     ...g.boons.map(i=>gifts[i].join(' · '))],
    [...g.deck.map(id=>skillText(id)),...g.reserve.map(id=>'备用 · '+skillText(id))],
    g.dice.map((d,i)=>'第 '+(i+1)+' 颗    D'+d.length+'\n'+d.map(f=>f.join('')).join('   ')),
    g.log.slice().reverse()
  ];
  v.slots=g.deck.length+'/'+g.slots;
 }else if(page==='map'||g.phase==='chart'){
  const stage=zoom<0?g.region:zoom, live=!page&&stage===g.region;
  row(...seas.map((s,i)=>button(s+' · '+(3-i)+' 位首领',()=>zoom=i,true,stage===i)),button('全程总览',()=>zoom=3,true,stage===3));
  if(live){
   line('航行骰 '+g.rolled+'   /   本次走 '+g.steps+' 格    ·    点击金色落点出航，仅落点触发遭遇，首领必停。'+(g.effects||''));
   row(...[-1,0,1].map(i=>button(['少走 1 格 · 1 补给','照常航行','多走 1 格 · 1 补给'][i+1],()=>g.preview(i),!i||!!g.supplies&&g.rolled+i>0,g.steps===g.rolled+i)),button('治疗 6 · 2 补给',()=>g.treat(),!g.treated&&g.supplies>=2&&g.hp<48));
  }
  const map=v.map={stage,live,unknownHint:live&&g.paths.some(p=>p.t===2)?'本次可选未知落点：可能遇到战斗、获得补给、受到诅咒或触发其他事件。':'',rolled:g.rolled,steps:g.steps,nodes:[],trail:g.trail,ways:live?g.paths.map(p=>[g.position,...p.via]):[]};
  const entry=stage?g.trail.find(i=>g.ocean[i].stage===stage-1&&g.ocean[i].stop)??g.ocean.findIndex(n=>n.stage===stage-1&&n.stop):0;
  g.ocean.forEach((n,i)=>{
   const start=i===entry&&stage!==3;
   if(stage!==3&&!start&&n.stage!==stage)return;
   const k=live?g.paths.findIndex(p=>p.id===i):-1;
   const name=start?'入口':n.stop?n.name:labels[n.t]||'出发';
   const tip=name+(n.name&&n.name!==name?'  '+n.name:'')+' · '+tides[n.tide]+(n.stop?'\n'+pact(n.boss):'')+(!start&&n.t===2?'\n未知海域：落点可能遇到战斗、获得补给、受到诅咒或触发其他事件。':'');
   map.nodes.push({i,x:start?35:(n.stop?1360:n.x)+(stage===3?(n.stage||0)*1450:0),y:start?275:n.y,next:n.next,name,tip,here:i===g.position,kind:n.t,id:k>=0?cmd(action('travel',k)):-1});
  });
  v.rows.push([]);
  if(live)grid(g.paths.map((p,i)=>button((p.stop?p.name:p.name+' · '+labels[p.t])+'  '+p.via.length+' 格 · '+tides[p.tide]+(g.steps!==g.rolled&&!(p.stop&&p.via.length<=g.rolled)?' · −1补给':''),action('travel',i))));
  map.nodes.filter(n=>n.kind===10&&n.name!=='入口').forEach(n=>line(n.tip));
  if(!live&&!page)row(button('回到船队',()=>zoom=-1));
 }else if(g.phase==='fight'){
  v.battle={boss:!!g.ocean?.[g.position]?.stop,round:g.round,left:g.left,cap:g.cap,values:g.pool.map(d=>d?.[0]||0),hp:g.hp,guard:g.guard,enemy:g.enemy,max:g.foe[1],name:g.foe[0],dist:g.dist,kind:g.kind,plan:(g.incoming!==g.intent?'流血打断':g.kind===1?'射刺':g.plan[0])+'   伤害 '+g.incoming+'   预计失血 '+Math.max(0,g.incoming-g.guard-g.spare)};
  line(g.trait+'   '+(g.tell||'')+'   护甲 '+(g.foe[3]||0)+(g.kind===2?'   岩甲 '+g.shell:'')+'   流血 '+g.bleed+(g.mark?'   已标记':''));
  line(g.log.at(-1));
  const close=g.deck.filter(id=>g.range(id)===0);
  if(g.dist>0&&close.some(id=>g.blocked(id)))line('当前距离 '+g.dist+'，'+close.map(id=>g.skill(id)[0]).join('、')+'需要贴船。前进可以靠近。');
  if(g.reaction||g.has(21)||g.seal||g.bonus||g.spare)line([g.reaction?'后撤先受 '+g.reaction+' 伤':'',g.has(21)?'前进至贴船撞击 8 伤':'',g.seal?'下回合封锁 '+g.seal+' 骰':'',g.bonus?'下击 +'+g.bonus:'',g.spare?'余力盾 +'+g.spare:''].filter(Boolean).join('  ·  '));
  if(g.heads)row(...g.heads.map((h,i)=>button('蛇首组 '+(i+1)+' · '+h,()=>g.target(i),h>0,i===g.focus)));
  v.battle.controls=v.rows.length;
  row(button('回合 '+g.round+'   行动点 '+g.left+'/'+g.cap+'   距离 '+g.dist+'   '+(g.reverseFlow&&!g.rowing?'双向逆流':['向前','平静','向后'][g.flow+1]),()=>{},false),button(multi?'组合中 · 切回单选':'组合选骰',()=>{multi=!multi;selected=[]},true,multi),button('结束回合',action('end')));
  grid(g.pool.map((d,i)=>{
   const locked=i<g.dice.length && i>=g.dice.length-g.sealed;
   const label=d?(g.dice[i]?'D'+g.dice[i].length:'临时')+(g.deck.includes(38)&&d.back!=null?' ↔ '+d.back:''):locked?'封锁':'已用';
   const mark=d?.[1]||'';
   return {...button(d?d.join('')+'  '+label:label,()=>selected=selected.includes(i)?selected.filter(x=>x!==i):multi?[...selected,i]:[i],!!d,selected.includes(i)),label,mark,locked}
  }),8);
  const s=selected.slice().sort((a,b)=>a-b),one=s.length===1;
  v.battle.helm=v.rows.length;
  const helm=[-1,1].map(dir=>{
   let a=g.steer(dir,s);
   return button((dir===1?'后撤':'前进')+' ≥'+g.cost(dir)+' · '+g.sailCost+' 行动点'+(a?' 失血 '+a.loss+(a.ram?' 撞击 8':''):''),action('move',dir,s),!!a)
  });
  if(g.kind===8)helm.push(button('拼命后撤 · 扣5生命',action('move',1,s,true),!!g.steer(1,s,true)));
  row(...helm);
  const moves=[];
  for(const id of g.deck){
   const valid=g.canPay(id,s);
   const why=g.blocked(id)?(g.range(id)===0?'需要贴船':'需距离 ≤ '+g.range(id)):g.locked(id)?(g.cd[id]>=g.round?'冷却至第 '+(g.cd[id]+1)+' 回合':'本回合已用'):g.left<g.costOf([],id)?'行动点不足':!s.length?'请选择骰子':id===38&&one&&g.pool[s[0]].back==null?'这颗骰没有背面':'点数不符';
   for(const delta of id===33?[1,-1]:[0]){
    const reason=!valid?why:delta&&g.pool[s[0]][0]+delta<1?'点数最低为 1':'';
    const label=delta?skillText(id).replace('微调',delta>0?'微调 +1':'微调 −1'):skillText(id);
    moves.push({...button(label+(reason?' · '+reason:''),action('use',id,s,delta),!reason),...skillCaption(id,delta),reason})
   }
  }
  v.battle.skills=g.deck.flatMap(id=>id===33?[id,id]:[id]);
  grid(moves,5);
  line('合计可选任意颗整骰，先点组合选骰。已选合计 '+s.reduce((a,i)=>a+g.pool[i][0],0)+'    剩余操船 '+(2-g.moves)+' 次   封锁 '+g.sealed+' 骰   '+g.effects);
  row(button('重掷 · '+(g.once||g.free?'免费':'1 命运'),action('reroll',s[0]),!!(one&&g.left&&(g.once||g.free||g.fp))),button('重掷 · 1 补给',action('provision','roll',s[0]),!!(one&&g.left&&g.supplies)),button('忽略逆流 · 1 补给',action('provision','row'),!!(g.canRow&&g.supplies)),button('抢修 +8盾 · 2 补给',action('provision','repair'),g.supplies>=2));
 }else if(g.phase==='loot'){
  v.prize={skill:g.offers[0][0]==='skill'?g.offers[0][1]:-1,selected:offer,worked:g.worked,types:g.offers.map(o=>o[0]),silver:g.elite||g.ocean[g.position].t===10?6:3};
  line('银币 +'+v.prize.silver+'     ·     剩余生命 '+g.hp+'/48     ·     战后恢复 '+g.recovered+'     ·     战技槽 '+g.slots);
   if(g.level===0&&g.deck.length<g.slots)line('新开了一个战技槽，新战技可以直接装上，不必换下原来的战技');
  if(g.newRelic!=null)line(pact(g.newRelic));
  if(!g.worked){
   line('可先免费进化一颗骰子，选择战利品后离开');
   grid(g.dice.map((d,i)=>button('#'+(i+1)+' D'+d.length+' → '+(sizes[sizes.indexOf(d.length)+1]||'满级'),action('forge',i),d.length<20)),7)
  }
  v.prize.row=v.rows.length;
  grid(g.offers.map(([t,id],k)=>button(t==='skill'?skillText(id):t==='gift'?gifts[id].join('\n'):t+'\n'+({盾:'攻防额外 +4 盾',雷:'攻防附加雷击，基础伤害 4',数字:'改写一面点数',命运:'重掷资源 +2',进化:'增加面数，保留刻印'}[t]||'增加一颗骰子'),()=>{offer=k;dieIndex=face=-1},true,k===offer)));
  if(offer>=0){
   const [t,id]=g.offers[offer],take=(...args)=>action('take',offer,...args);
   if(t==='skill'&&g.deck.length>=g.slots){
    row(button('收入技能库，休整时装配',take(-1)));
    grid(g.deck.map((s,i)=>button('换下 '+skillText(s),take(i))));
   }else if(['雷','盾','进化','数字'].includes(t)){
    line('选择要改造的骰子');
    grid(g.dice.map((d,i)=>button('#'+(i+1)+' D'+d.length,()=>{dieIndex=i;face=-1},t!=='进化'||d.length<20,i===dieIndex)),7);
    const d=g.dice[dieIndex];
    if(d&&t!=='进化'){
     line('选择骰面 · 当前点数 ↔ 背面');
     grid(d.map(([n,m],i)=>button(n+m+' ↔ '+d[d.length-1-i][0],()=>face=i,true,i===face)),8);
     if(face>=0&&t==='数字')grid(d.map((_,i)=>button('改为 '+(i+1),take(dieIndex,face,i+1))),8);
    }
    if(d&&(t==='进化'||face>=0&&t!=='数字'))row(button('确认改造并启航',take(dieIndex,face)));
   }else row(button('领取并启航',take()));
  }
 }else if(g.phase==='shop'){
  line('斐亚基人的商港 · 只够完成一笔交易');
  row(...['补给 +3 · 2 银币','治疗 12 · 3 银币','命运 +1 · 4 银币','离港'].map((t,i)=>button(t,action('shop',i),i===3||g.silver>=i+2&&!(i===1&&g.hp===48||i===2&&g.fp===3))));
 }else if(g.phase==='camp'){
  line('泊船整备 · 可先调整战技，再选治疗或精修一招');
  g.reserve.forEach((id,i)=>{
   line(skillText(id));
   if(g.deck.length<g.slots)row(button('装入空槽',()=>g.deck.push(...g.reserve.splice(i,1))));
   else grid(g.deck.map((s,j)=>button('换下 '+skills[s][0],()=>{g.deck[j]=id;g.reserve[i]=s})),5);
  });
  row(button('休整 · 恢复15生命',action('rest',-1)));
  grid(g.deck.map(id=>button(skillText(id)+'\n'+(g.up.includes(id)?'已精修':skills[id][2]?'精修 · 伤害 +4':'精修 · 护盾 +4'),action('rest',id),!g.up.includes(id))));
 }else if(g.phase==='event'){
  const e=g.event,r=g.rite;
  line(e[0]);line(e[1]);
  if(r)g.burdens.forEach(b=>row(button('赎罪 · '+r.cost+r.label+' 解除 '+b.title+' · '+b.detail,action('atone',b.id),g[r.resource]>=r.cost)));
  if(g.outcome)row(button(e[2],action('resolve',0)));
  else{
   if(e[0]!=='潮汐祭司')row(...[0,1].map(i=>button(e[2+i],action('resolve',i),g.supplies+(e[i+4].supplies||0)>=0&&g.hp+(e[i+4].hp||0)>0)));
   if(e[0]==='海上祭坛')row(button('献祭 3 补给 · 下战每回合 +3盾，操船要求 −2',action('offer'),g.supplies>=3));
   row(button('离开并继续航行',action('resolve',2)));
  }
 }else if(g.phase==='harbor'){
  line('最后一道封锁已经解除。海雾散去，伊萨卡就在眼前。');
  row(button('驶入伊萨卡港',action('dock')));
 }else{
  const bosses=g.stops.map(id=>g.ocean[id]).filter(n=>n.stop&&(g.phase==='won'||n!==g.ocean[g.position]));
  v.summary={bosses:bosses.map(n=>n.name),boons:g.boons.map(i=>gifts[i][0]),moves:g.deck.length+g.reserve.length,dice:g.dice.length,steps:g.trail.length-1};
  line(g.phase==='won'?'归航 · 奥德修斯终于回到了伊萨卡':'船队覆没 · 远征结束');
  line('经过 '+(g.stops.length-1)+' 处落点，赢得 '+(g.level+Number(g.phase==='won'))+' 场战斗');
  row(button('同种子重开',()=>beginRun(g.seed)),button('新的远征',()=>beginRun(Math.imul(g.seed+1,1664525)+1013904223|0)));
 }
 return JSON.stringify(v)
}
