const skills=[
['挥砍','4或5',7],['射击','4或6',5],['格挡','2或3',0,5],['闪避','1或2',0,3],['重击','合计≥11',20],
['背刺','1',10],['盾墙','合计≥10',0,16],['穿甲箭','≥6',10,0,'穿甲'],['招架','偶数',4,6],['毒刃','奇数',4,0,'流血'],
['双斩','对子',20],['冲撞','3',8,3],['猛攻','≥5',11],['休整','1',0,0,'治疗4'],['诡计','合计=7',12,8],
['雷矢','≥4',7,0,'雷击'],['坚守','3~6',0,9],['嗜血','5',9,0,'治疗3'],['连射','顺子',25],['赌命','任意',0,0,'D20≥11 伤16，否则伤2'],
['重盾','≥8',0,18],['破城','≥10',22,0,'穿甲'],['铁壁','合计≥12',0,24,'留盾'],['战神之怒','合计≥20',42],['英雄巨力','≥16',40],
['神盾','≥15',0,35,'反射'],['狩猎','≤2',6,0,'流血'],['怒潮','三同',12,10],['雷暴','合计≥9',15,0,'雷击'],['审判','20',60]
];
const gifts=[
['幸运币','每场战斗免费重掷一骰'],['骰盅','每回合免费重掷一骰'],['远见','跨回合保留最多6盾'],['铜甲','每回合开始获得2盾'],['战鼓','每回合首次攻击伤害+4'],['磨刀石','每次攻击伤害+2'],['镜盾','每次获得护盾反伤3'],['铁砧','每次获得护盾额外+3'],['酒壶','战后恢复6生命'],['血契','攻击流血目标伤害+5'],['风暴','每次雷击额外伤害+6'],['幸运星','每次重掷获得4盾'],['双生','使用对子额外伤害8'],['巨人','投入单颗10以上骰时伤害+7'],['巧手','每使用一颗1点骰恢复2生命'],['猎弓','射击和穿甲箭伤害+6'],['祝酒','每场战斗获得1命运点'],['决心','生命≤20时攻击伤害+5'],['神火','每回合第三次行动额外伤害8'],['先锋','首回合每次攻击伤害+4']
];
const foes=[
['礁湾幼兽',21,[5,7]],['噬舟残骸',29,[6,6,9]],['三面沉殿',30,[6,9]],['潮汐猎手',39,[0,15,7]],['巨型雷鳗',45,[8,10,12]],['深渊之眼',53,[10,0,19]],['巨颚',50,[9,13],2],['雷脊巨兽',70,[0,22,10]],['卡律布狄斯',92,[11,14,0,26],2]
];
const sizes=[4,6,8,10,12,20], die=n=>Array.from({length:n},(_,i)=>[i+1,'']);
function legal(id,v){
 const r=skills[id][1],n=v.length,a=v[0],sum=v.reduce((x,y)=>x+y,0);
 if(!n)return false;
 if(r==='顺子')return n===3&&new Set(v).size===3&&Math.max(...v)-Math.min(...v)===2;
 if(r.startsWith('合计'))return r[2]==='='?sum===Number(r.slice(3)):sum>=Number(r.slice(3));
 if(r==='三同'||r==='对子')return n===(r==='三同'?3:2)&&v.every(x=>x===a);
 if(n!==1)return false;
 return r==='任意'||(r==='偶数'?a%2===0:r==='奇数'?a%2===1:r==='3~6'?a>=3&&a<=6:r.startsWith('≥')?a>=+r.slice(1):r.startsWith('≤')?a<=Number(r.slice(1)):r.split('或').map(Number).includes(a));
}
gifts.push(['协同划桨','操船可合计多骰支付'],['青铜撞角','操船前进，从距离 1 到 0 时撞击敌人，造成 8 点伤害'],['护航','操船前获得3盾'],['风帆','操船门槛降低1'],['游击','后撤后本回合下一箭+5'],['绝缘船板','借机伤害减少4'],['命运熔炉','挥砍、射击、格挡、闪避可用任意颗合计代替单骰']);
const traits=[
 '撕咬 · 贴船时才能咬到你。',
 '蓄刺 · 距离 ≥ 2 格时，射刺伤害更高。',
 '岩甲 · 外壳会不断增厚。',
 '蓄力 · 蓄力时更容易受伤。',
 '静电缠绕 · 贴船后强行离开会遭到电击。',
 '潮汐牵引 · 攻击会把船拉近。',
 '利齿 · 脱离贴身距离时会遭到撕咬。',
 '雷雨 · 雷击能覆盖整片海域。',
 '深渊旋涡 · 贴船时结束回合会被吞噬！',
 '缚咒 · 连续出招会削弱手中最大的骰子。',
 '镜鳞 · 完好的镜鳞能抵御强力一击。',
 '铁甲 · 厚甲会削减每次攻击的伤害。',
 '禁歌 · 同一回合出招过多会封锁多颗骰子。',
 '群首 · 两组蛇首轮流攻击，生命独立。',
 '狂怒 · 战斗拖得越久，攻击越强。',
 '缠锁 · 会周期性封锁骰子。',
 '尖刺 · 近战命中时会遭到反刺。',
 '汲血 · 伤及你的生命时会恢复自身生命。',
 '献祭 · 你本回合出招越多，它的攻击越强。',
 '吞雷 · 雷击对它效果微弱。',
 '缠桨 · 贴船的鬼手会缠住船桨，封锁骰子。',
 '鼓腹 · 受伤后会膨胀，减轻后续伤害。',
 '锁定 · 锚链会瞄准船只在回合开始时的位置。',
 '再生 · 受伤的组织会自行愈合。',
 '诱光 · 高点数的骰子容易受到灯光干扰。',
 '钳击 · 双镰咬住坚固的护盾时容易卡住。',
 '百腕 · 多只鬼手合力发动粉碎。'
];
skills.push(['速射','≤2',3,0,'射击后，下回合不能再用速射。'],['破浪斩','≥5',19],['贯日','≥8',34],['微调','任意',0,0,'点数 +1 或 −1，最低1。保留刻印，本骰仍可用，不改永久骰面。'],['蓄势','任意',0,0,'本回合收起这颗骰，下回合额外拿回，保留点数和刻印。'],['拆分','≥4',0,0,'把一颗骰拆成两颗，本回合可用。例：5雷 → 2雷 和 3。奇数时第二颗多1点。'],['合铸','对子',0,0,'把两颗同点骰合成一颗，点数相加（如 4＋4 → 8）。本回合可继续用，只保留编号较小那颗的刻印。'],['复刻','≤3',0,0,'保留原骰，额外获得一颗同点数的临时骰。例：1雷 → 1雷 和 1。新骰无刻印、无背面。']);
gifts.push(['英雄气概','每回合行动点上限 +1，每回合开始时多获得 1 行动点'],['整军','每回合首次格挡后下一击 +6'],['风之子','每回合首次操船后下一击 +6'],['余力','每回合每颗未用骰获得1盾，最多4']);
foes.push(['缚咒海巫',66,[8,10,12]],['镜鳞巨兽',74,[9,12,9]],['铁甲鲸',80,[9,10,12],4],['塞壬女王',84,[10,12,14]],['群首海蛇',86,[11,12,14]]);
skills.push(['命运翻转','任意',0,0,'换成实际背面的数字，保留当前刻印。翻后仍可用。']);
foes.push(['狂潮巨鲨',35,[5,6]],['锁链幽灵',44,[6,8]],['荆棘海胆',36,[7,8]],['吸血水母',39,[7,9]],['祭潮巨人',62,[7,10]],['暴食鲸',78,[10,12]]);
const tales=[
 ['海神的贡物','浪花托起一盏金杯，杯沿刻着波塞冬的三叉戟。','取走 · 命运+2，下战双向逆流','归还 · 恢复4生命',{fp:2,curse:true},{hp:4}],
 ['风神的皮囊','风在皮囊里拍打，缆绳逐渐绷紧。','放风 · 下战操船门槛降2','封存 · 命运+1',{wind:true},{fp:1}],
 ['塞壬的回声','礁石后传来故乡的歌声。','聆听 · 命运+2，下战首回合封末两骰','封耳 · 消耗1补给，恢复8生命',{fp:2,bind:true},{supplies:-1,hp:8}],
 ['太阳神牧场','船员们盯着岸边金色的牛群。','猎牛 · 补给+5，下战敌人攻击+3','守戒 · 命运+1',{supplies:5,rage:true},{fp:1}],
 ['漂流的货箱','货箱正在沉没，只来得及救一箱。','干粮 · 补给+4','药材 · 恢复9生命',{supplies:4},{hp:9}],
 ['冥河渡口','亡灵向你伸手，索要一份渡资。','献血 · 失去5生命，命运+3','供食 · 补给−1，下战每回合+3盾',{hp:-5,fp:3},{supplies:-1,ward:true}],
 ['喀耳刻的宴席','银盘旁摆着两杯不同颜色的酒。','红酒 · 恢复14生命，下战首回合封末两骰','清水 · 恢复4生命',{hp:14,bind:true},{hp:4}],
 ['雅典娜的猫头鹰','神鸟在两条船索之间盘旋。','索取指引 · 命运+1','请求守护 · 下战每回合+3盾',{fp:1},{ward:true}],
 ['破碎的渔舟','幸存者愿意用自己的手艺换一顿饭。','款待 · 补给−2，下战每击+3伤害','收网 · 补给+2',{supplies:-2,edge:true},{supplies:2}],
 ['食莲人的岸边','花香令人忘记归途。','停留 · 补给−2，恢复16生命','采摘 · 补给+2',{supplies:-2,hp:16},{supplies:2}]
];
const tides=['平静','向前','向后','每两回合反转','乱流'];
foes.push(['缠桨百手',38,[9,10]],['鼓腹刺鲀',31,[6,7]],['沉海哀悼者',38,[8,9]],['赤潮水螅',40,[7,9]],['深渊灯笼鱼',39,[9,7]],['双镰悲面',58,[10,13]],['百腕海魔',82,[12,15]]);
foes.push(['独眼巨人波吕斐摩斯',78,[10,23]],['塞壬歌者',71,[9,12,15]],['风囊守卫',75,[9,14]],['铜躯巨人塔洛斯',82,[12,16]],['食莲祭司',74,[8,11,15]]);
traits.push('独眼 · 巨石瞄准了船只原来的位置。','惑音 · 频繁出招会让歌声愈发致命。','风压 · 风势会将船推向远处。','铜躯 · 护甲会随连续打击而松动。','忘忧 · 未使用的骰子会滋养莲花。');
const legacies={
 27:['独眼巨力','每回合首次近战伤害 +5','波塞冬的诅咒','双向逆流'],
 28:['回声海螺','每回合首次射击伤害 +4','塞壬的迷惑','首回合封锁最后一颗骰'],
 29:['风神皮囊','每战首次操船不消耗行动点','破帆','首回合敌人攻击 +3'],
 30:['青铜护心镜','每回合开始获得 3 盾','沉重船身','操船门槛 +1'],
 31:['莲花蜜','每场胜利恢复 5 生命','倦意','首回合少 1 行动点'],
 13:['蛇牙','每回合第二次造成伤害的招式额外 +5 伤害','蛇毒','敌人攻击 +2'],
 8:['涡心石','每次操船后获得 5 盾','晕船','首回合少 1 行动点']
};
class Voyage{
 hasRelic(k){return this.relics.includes(k)}
 cursed(k){return !!this.curses[k]}
 get reverseFlow(){return this.fx.curse||this.cursed(27)}
 get hull(){return Number(this.cursed(30))}
 get sailCost(){return this.mode==='actions'&&this.hasRelic(29)&&!this.sailed?0:1}

 get snare(){return this.kind===20&&!this.dist&&this.hitsTotal<12}
 get stagger(){return this.kind===26&&this.round%2===0&&this.hits>=2}
 get tell(){
 switch(this.kind){
 case 2:return this.shell?'岩甲完好':'岩甲已碎';
 case 20:return this.snare?'缠绕中':'';
 case 21:return this.hits?'已膨胀':'';
 case 22:return this.dist===this.origin?'已锁定':'已脱离';
 case 23:return this.bleed||this.major?'再生受阻':'';
 case 24:return this.lure?'诱光已消耗':'';
 case 26:return this.stagger?'鬼手已断':'';
 default:return ''
 }
 }

 sailMap(){
 this.phase='chart';this.event=null;this.outcome=null;this.guard=0;this.enemy=0;this.dist=0;this.r=(this.seed^Math.imul((this.stops?.length||1),717131))>>>0;
 this.rolled=this.rand(6)+1;this.treated=false;
 if(!this.ocean)this.buildChart();this.preview(0)
 }
 buildChart(){
  this.position=0;this.trail=[0];this.stops=[0];this.ocean=[];this.silver=4;
  const node=(x,y,t,parents,extra={})=>{
   const id=this.ocean.length;
   this.ocean.push({x,y,t,next:[],tide:this.rand(5),event:this.rand(tales.length),secret:this.rand(100),...extra});
   parents.forEach(k=>this.ocean[k].next.push(id));return id
  };
  const start=node(40,246,-1,[]);
  const boss=(x,y,stage,kind,name=foes[kind][0])=>node(x,y,10,[],{stage,boss:kind,stop:true,name});
  const first=this.shuffle([27,28,29,30,31]).slice(0,3).map((k,i)=>boss(470,95+150*i,0,k));
  const second=[boss(900,140,1,13,'斯库拉'),boss(900,350,1,8)];
  this.gate=boss(1300,246,2,this.shuffle([12,19,26])[0]);
  const shapes=[
   [3,3,4,4,3,2,3,4,5,4,3,3,4,4,3,4,5,4],
   [2,3,4,3,4,5,4,3,2,2,3,4,3,4,5,4,3,3],
   [3,4,5,4,3,2,3,3,4,5,4,4,3,2,3,4,3,2]
  ];
  const coasts=[['独眼礁','风神群岛','塞壬湾'],['断崖群岛','双潮水道','黑潮海沟'],['赤潮暗礁','橄榄群岛','太阳神牧场']];
  for(let stage=0;stage<3;stage++){
   const entries=[[start],first,second][stage],exits=[first,second,[this.gate]][stage];
   let prev=entries;
   const link=(u,v)=>{if(!this.ocean[u].next.includes(v))this.ocean[u].next.push(v)};
   // Divide or rejoin adjacent channels without crossing the other passages.
   const weave=(row,col)=>{
    const a=prev.length,b=row.length;
    if(col===0){for(const from of prev)for(const to of row)link(from,to)}
    else if(a===b){
     row.forEach((id,i)=>link(prev[i],id));
     const k=this.rand(a-1),d=this.rand(2);link(prev[k+d],row[k+1-d])
    }else{
     const pivot=this.rand(Math.min(a,b));
     for(let i=0;i<Math.max(a,b);i++){
      const j=i>pivot?i-1:i;
      if(a>b)link(prev[i],row[j]);else link(prev[j],row[i])
     }
    }
    if(col===5||col===11){
     // A narrow strait has two approaches from the neighbouring islands.
     row.forEach((id,i)=>{
      const sources=prev.filter(k=>this.ocean[k].next.includes(id));
      if(sources.length===1){
       const k=prev.indexOf(sources[0]);
       link(prev[k===0?1:k-1],id)
      }
     })
    }
    prev=row
   };
   shapes[stage].forEach((count,col)=>{
    const row=[],mid=274+Math.sin(col*.79+stage*2)*49,spread=82+this.rand(14);
    const pool=this.shuffle([5,2,5,[0,3,8,1,4,7][(col+stage)%6],this.rand(2)?3:5].slice(0,count));
    if(count<=3)pool[this.rand(count)]=[3,0,7,8,4,1][(col+stage)%6];
    for(let i=0;i<count;i++){
     const y=mid+(i-(count-1)/2)*spread+this.rand(21)-10;
     row.push(node(105+col*67+this.rand(17)-8,y,pool[i],[],{stage,col,name:coasts[stage][Math.floor(col/6)]}))
    }
    weave(row,col);
    if(col===5||col===11){
     const side=this.rand(2)?0:row.length-1,source=row[side],from=this.ocean[source];
     const detour=node(from.x+33,from.y+(side?-1:1)*-61,col===5?8:3,[source],{stage,col,name:'隐蔽小港'});
     from.detour=detour
    }
   });
   exits.forEach((id,i)=>Object.assign(this.ocean[id],{x:1325,y:275+(i-(exits.length-1)/2)*173}));
   weave(exits,19);
   for(const n of this.ocean.filter(n=>n.stage===stage&&n.detour!=null)){
    this.ocean[n.detour].next=n.next.filter(id=>id!==n.detour)
   }
  }
  this.openBranches();
  node(1430,275,6,[this.gate],{stage:2,name:'伊萨卡'})
 }

  openBranches(){
   // Add some adjacent forward branches. Keep narrow rows, and leave some single exits.
   const columns=(stage)=>{
    const cols=[];
    this.ocean.forEach((n,i)=>{
     if(n.stage!==stage||n.col==null||n.name==='隐蔽小港'||n.stop)return;
     (cols[n.col]||=[]).push(i)
    });
    for(const col of Object.keys(cols)) cols[col].sort((a,b)=>this.ocean[a].y-this.ocean[b].y);
    return cols
   };
   const crosses=(row,next,u,v)=>{
    const ui=row.indexOf(u), vi=next.indexOf(v);
    if(ui<0||vi<0)return true;
    for(let i=0;i<row.length;i++)for(const id of this.ocean[row[i]].next){
     const j=next.indexOf(id);
     if(j<0)continue;
     if((i-ui)*(j-vi)<0)return true
    }
    return false
   };
   for(let stage=0;stage<3;stage++){
    const cols=columns(stage);
    for(const col of Object.keys(cols).map(Number)){
     const row=cols[col], next=cols[col+1]||[];
     if(row.length<=2||next.length<=2)continue;
     for(const id of row){
      const from=this.ocean[id];
      if(from.next.length!==1)continue;
      if((id+stage*3+col)%3!==0)continue;
      const current=from.next[0];
      const idx=next.indexOf(current);
      if(idx<0)continue;
      const options=[];
      if(idx>0)options.push(next[idx-1]);
      if(idx<next.length-1)options.push(next[idx+1]);
      options.sort((a,b)=>Number(this.ocean[a].t===this.ocean[current].t)-Number(this.ocean[b].t===this.ocean[current].t));
      const pick=options.find(v=>v!==current&&!from.next.includes(v)&&!crosses(row,next,id,v));
      if(pick!=null)from.next.push(pick)
     }
    }
   }
  }
 dock(){
  if(this.phase!=='harbor')return;
  this.position=this.ocean.length-1;this.trail.push(this.position);this.stops.push(this.position);
  this.phase='won';this.log.push('奥德修斯驶入伊萨卡港，远征结束。')
 }
 preview(offset){
 if(this.phase!=='chart'||![-1,0,1].includes(offset)||(offset&&(!this.supplies))||this.rolled+offset<1)return;
 this.steps=this.rolled+offset;
 let edges=new Map([[this.position,[]]]);
 for(let j=0;j<this.steps;j++){
  const stage=new Map();
  for(const [id,via] of edges)if(via.length&&this.ocean[id].stop){if(!stage.has(id))stage.set(id,via)}else for(const n of this.ocean[id].next)if(!stage.has(n))stage.set(n,[...via,n]);
  edges=stage
 }
 this.paths=Array.from(edges,([id,via])=>({...this.ocean[id],id,via})).sort((a,b)=>a.y-b.y)
 }
 treat(){
 if(this.phase!=='chart'||this.treated||this.hp>=48||this.supplies<2)return;
 this.treated=true;this.supplies-=2;const heal=Math.min(6,48-this.hp);this.hp+=heal;
 this.log.push('分发食物 · 补给−2，生命+'+heal);
 if(!this.supplies)this.preview(0)
 }
 travel(i){
 if(this.phase!=='chart'||!this.paths[i])return;
 if(this.steps!==this.rolled&&!(this.paths[i].stop&&this.paths[i].via.length<=this.rolled)){
 if(!this.supplies)return;
 this.supplies--;this.log.push((this.steps>this.rolled?'奋力划桨':'提前抛锚')+' · 补给−1，航行 '+this.rolled+' → '+this.steps)
 }
 const p=this.paths[i],t=p.t;
 this.position=p.id;this.trail.push(...p.via);this.stops.push(p.id);
 this.lastRoute=i;this.tide=p.tide;
 this.log.push('航行 '+p.via.length+' 格 · 航线 '+(i+1)+' · '+tides[p.tide]);
 if(!this.hp){this.phase='lost';return}
 this.event=null;this.outcome=null;
 this.elite=t===7;this.final=p.id===this.gate;
 const pick=a=>{const pool=a.filter(k=>!this.ocean.some(n=>n.boss===k));return pool[this.rand(pool.length)]};
 const groups=[[0,1,2,16,21,22],[3,4,9,15,17,20,23,24],[5,6,10,11,14,18,25]];
 this.route[this.level]=t===10?p.boss:this.elite?pick([6,10,11,25,7,18]):pick(groups[p.stage]);
 if(t===5||t===7||t===10){this.start();return}
 if(t===8){this.phase='shop';return}
 if(t===3){this.phase='camp';return}
 if(t===2){
  if(p.secret<40)this.outcome=['潜伏的猎手','水下的暗影突然贴近船舷。准备迎战 '+this.foe[0]+'。','迎战','fight'];
  else if(p.secret<60)this.outcome=['漂来的密封陶罐','船员捞起一罐橄榄油。','收下 2 补给',{supplies:2}];
  else if(p.secret<80)this.outcome=[
   ['波塞冬的诅咒','海神击碎船尾的祭杯。','下战双向逆流',{curse:true}],
   ['塞壬的低语','桨手被歌声迷惑。','下战首回合封末两骰',{bind:true}],
   ['赤潮之兆','海面泛红，血腥味激怒了猎手。','下战敌人攻击 +3',{rage:true}]
  ][p.event%3];
  if(this.outcome){
   this.event=this.outcome;this.phase='event';return
  }
  this.event=p.secret>=90&&this.burdens.length
   ?['潮汐祭司','祭司将一枝橄榄浸入海水。交出祭品，他便能替你洗去一道诅咒。']
   :tales[p.event]
 }

 if(t===0)this.event=['补给船','船舱里腾出了一点位置。','补给+3','恢复7生命',{supplies:3},{hp:7}];
 if(t===1)this.event=['海上祭坛','祭火随浪摇曳。','下战每回合+3盾','命运+1',{ward:true},{fp:1}];
 if(t===4)this.event=['沉船遗宝','捞起的密封铜箱中尚有几件完好的物资。','命运+2','补给+4',{fp:2},{supplies:4}];
 this.phase='event'
 }
 get burdens(){
  const list=Object.keys(this.curses).filter(k=>this.cursed(k)).map(k=>({
   id:k,title:legacies[k][2],detail:legacies[k][3],turns:this.curses[k]
  }));
  for(const [id,title,detail] of [['curse','海神震怒','双向逆流'],['bind','塞壬低语','首回合封末两骰'],['rage','赤潮之兆','敌人攻击 +3']]){
   if(this.fx[id])list.push({id,title,detail,turns:1})
  }
  return list
 }
 get rite(){
  if(this.phase!=='event')return null;
  if(this.event[0]==='海上祭坛')return {cost:2,resource:'supplies',label:'补给'};
  if(this.event[0]==='潮汐祭司')return {cost:3,resource:'silver',label:'银币'};
  return null
 }
 atone(id){
  const rite=this.rite,b=this.burdens.find(item=>item.id===String(id));
  if(!rite||!b||this[rite.resource]<rite.cost)return;
  this[rite.resource]-=rite.cost;
  if(legacies[b.id])delete this.curses[b.id];else delete this.fx[b.id];
  this.log.push('赎罪 · 献上 '+rite.cost+' '+rite.label+'，解除「'+b.title+'」'+(this.burdens.some(x=>x.detail===b.detail)?'，仍有同类诅咒生效':''));
  this.onward()
 }
 get effects(){
 const labels={curse:'双向逆流',bind:'首回合封末两骰',rage:'敌人攻击 +3',ward:'每回合 +3盾',wind:'操船要求 −2',edge:'攻击伤害 +3'};
 return Object.keys(labels).filter(k=>this.fx[k]).map(k=>labels[k]).join(' ｜ ')
 }
 onward(e={}){
 const {supplies=0,hp=0,fp=0,...effects}=e;
 this.supplies+=supplies;this.hp=Math.min(48,this.hp+hp);this.fp=Math.min(3,this.fp+fp);
 Object.assign(this.fx,effects);this.sailMap()
 }
 shop(i){
 if(this.phase!=='shop')return;
 const price=[2,3,4,0][i];
 if(price==null||price>this.silver||i===1&&this.hp>=48||i===2&&this.fp>=3)return;
 this.silver-=price;
 this.log.push(['购入 3 补给','医治伤口 · 最多恢复 12 生命','获得 1 命运点','离开商港'][i]);
 this.onward([{supplies:3},{hp:12},{fp:1},{}][i])
 }
 offer(){
 if(this.phase!=='event'||this.event[0]!=='海上祭坛'||this.supplies<3)return;
 this.decision=3;this.supplies-=3;this.log.push('献祭 · 补给−3，下战每回合+3盾，操船门槛−2');this.onward({ward:true,wind:true})
 }
 resolve(i){
 if(this.phase!=='event'||![0,1,2].includes(i))return;
 if(this.event[0]==='潮汐祭司'&&i!==2)return;
 if(this.outcome){
  if(i!==0)return;
  const [name,,result,e]=this.outcome;
  this.log.push(name+' · '+result);this.event=this.outcome=null;
  if(e==='fight')this.start();else this.onward(e);
  return
 }
 if(i===2){this.log.push('离开 '+this.event[0]);this.onward();return}
 const e=this.event[i+4];if(this.supplies+(e.supplies||0)<0||this.hp+(e.hp||0)<=0)return;
 this.log.push(this.event[0]+' · '+this.event[i+2]);this.onward(e)
 }
 rest(id){
 if(this.phase!=='camp')return;
 if(id===-1)this.hp=Math.min(48,this.hp+15);
 else if(this.deck.includes(id)&&!this.up.includes(id))this.up.push(id);else return;
 this.log.push(id===-1?'入港疗伤':'精修 '+skills[id][0]);this.sailMap()
 }
 skill(id){
 let [n,r,d,b=0,x='']=skills[id];
 if(this.up.includes(id)){n+=' ★';if(d)d+=4;else b+=4}
 return [n,r,d,b,x]
 }
 tideAt(r){return [0,-1,1,Math.floor((r-1)/2)%2?1:-1,((Math.imul(this.seed+this.level*31+r*1337,1597334677)>>>12)%3)-1][this.tide]}

 drawFace(d){
  const j=this.rand(d.length),v=d[j].slice();
  v.back=d[d.length-1-j][0];
  return v
 }

 costOf(ids,id){return this.mode==='dice'?ids.length:[30,33,34,35,36,37,38].includes(id)?0:[31,22].includes(id)?2:id===32?3:1}
 get cap(){return 3+Number(this.has(27))}
 get region(){const n=this.ocean[this.position];return Math.min(2,(n.stage||0)+Number(!!n.stop&&this.phase==='chart'))}
 get forecast(){return this.campaign?['特洛伊余波','双险海峡','伊萨卡近海'][this.region]:''}
 get seal(){return this.used?.length>=3?(this.kind===12?2:0):0}
 get spare(){return this.has(30)?Math.min(4,this.pool.filter(Boolean).length):0}
 target(i){if(this.heads?.[i]>0){this.focus=i;this.log.push('目标 · 蛇首组 '+(i+1))}}
 wound(d,breaker=false){
 if(this.shell&&d>0){
 const before=this.shell;
 const bonus=breaker?Math.min(6,this.shell):0;
 const absorbed=Math.min(d,this.shell-bonus);
 this.shell-=bonus+absorbed;d-=absorbed;
 this.log.push('岩甲 '+before+' → '+this.shell+(this.shell?'':' · 已击碎')+'，生命伤害 '+d);
 }
 if(this.heads){this.heads[this.focus]=Math.max(0,this.heads[this.focus]-d);this.enemy=this.heads[0]+this.heads[1];if(!this.heads[this.focus])this.focus=1-this.focus}else this.enemy=Math.max(0,this.enemy-d)}

 constructor(seed,mode='actions',campaign=false){this.relics=[];this.curses={};this.campaign=campaign;this.supplies=2;this.fx={};this.up=[];
 this.mode=mode;
 this.seed=seed;this.r=seed;this.hp=48;this.fp=0;this.reserve=[];this.deck=[0,1,2,3,4];this.slots=5;this.boons=[];this.dice=Array.from({length:5},()=>die(6));this.log=[];this.level=0;
 this.stats=[];this.route=[0,...this.shuffle([1,2]),...this.shuffle([3,4,5,9]).slice(0,3),[6,7,10,11][this.rand(4)],[8,12,13][this.rand(3)]];
 if(campaign){this.r=Math.imul(this.seed+11,2654435761)>>>0;
 this.route=[0,...this.shuffle([1,2,14,16,21,22]).slice(0,2),...this.shuffle([3,4,5,9,15,17,20,23,24]).slice(0,3),[6,7,10,11,18,25][this.rand(5)],[8,12,13,19,26][this.rand(4)]];
 this.bag=this.shuffle(tales.map((_,i)=>i));this.sailMap()
 }else this.start()
 }
 rand(n){this.r=(Math.imul(1664525,this.r)+1013904223)>>>0;return Math.floor(this.r/4294967296*n)}
 shuffle(a){for(let i=a.length-1;i;i--){let j=this.rand(i+1);[a[i],a[j]]=[a[j],a[i]]}return a}
 has(i){return this.boons.includes(i)}
 get foe(){let [n,h,a,b]=foes[this.route[this.level]];const rank=Math.min(7,this.level),scale=this.campaign&&this.ocean[this.position].t===10&&!this.final?(this.ocean[this.position].stage===0?.78:.87):this.elite?1.1:1;
 return [this.campaign&&this.ocean[this.position].t===10?this.ocean[this.position].name:n,Math.round((h+rank*2)*scale),a.map(x=>x?Math.round((x+Math.floor(rank*.55))*scale):0),b]}
 get power(){let a=this.foe[2];return a[(this.round-1)%a.length]}
 start(){this.sailed=false;this.retreatReady=1;this.used=[];this.cd={};this.saved=null;this.shell=this.kind===2?12:0;this.focus=0;this.heads=this.kind===13?[Math.ceil(this.foe[1]/2),Math.floor(this.foe[1]/2)]:null;this.dist=[0,2,2,3,0,2,1,3,4,2,1,1,2,1,1,2,0,2,1,2,0,1,1,0,2,1,1,2,2,1,1,2][this.kind];this.phase='fight';this.keep=false;this.enemy=this.foe[1];this.trapped=false;this.round=0;this.hitsTotal=0;this.bleed=0;this.guard=0;this.free=+this.has(0);this.fp=Math.min(3,this.fp+this.has(16));this.log.push('第'+(this.level+1)+'战 · '+this.foe[0]);this.roll()}
 roll(){this.rowing=false;const seal=Math.max(!this.round&&this.cursed(28)?1:0,this.trapped?2:0,this.seal,((this.kind===15&&(this.round+1)%2===0)||(this.kind===19&&(this.round+1)%3===0)||(!this.round&&this.fx.bind))?2:0);this.round++;this.origin=this.dist;this.hitsTotal=this.hits=0;this.major=this.lure=false;this.broken=false;this.bonus=0;this.firstMelee=true;this.firstArrow=true;this.left=this.cap-(this.round===1?Number(this.cursed(31))+Number(this.cursed(8)):0);this.r=(this.seed^Math.imul(this.level+1,2654435761)^Math.imul(this.round,1597334677))>>>0;this.moves=0;this.reacted=false;this.kite=false;this.mark=false;this.used=[];this.hit=false;this.once=+this.has(1);this.guard=(this.keep?this.guard:this.has(2)?Math.min(6,this.guard):0)+2*this.has(3)+(this.fx.ward?3:0)+3*this.hasRelic(30);this.keep=false;this.pool=this.dice.map(d=>this.drawFace(d));this.sealed=seal;for(let i=0;i<seal;i++)this.pool[this.pool.length-1-i]=null;
 if(this.saved){this.pool.push(this.saved);this.saved=null}
 this.log.push('回合 '+this.round+' · '+this.pool.map(x=>!x?"封":x.join('')).join(' / '))}
 provision(kind,i){
 if(!this.campaign||this.phase!=='fight'||this.supplies<1)return;
 if(kind==='repair'&&this.supplies>=2){
 this.supplies-=2;this.guard+=8;this.log.push('紧急抢修 · 补给−2，护盾+8')
 }else if(kind==='row'&&this.canRow){
 this.supplies--;this.rowing=true;this.log.push('全力划桨 · 补给−1，本回合逆流视作平静')
 }else if(kind==='roll'&&this.left&&this.pool[i]){
 this.supplies--;this.redraw(i,'犒劳船员 · 补给−1，')
 }
 }
 get canRow(){return !this.rowing&&this.left>=this.sailCost&&this.moves<2&&[-1,1].some(d=>this.dist+d>=0&&this.dist+d<=4&&this.cost(d)>Math.max(1,3+this.hull-this.has(23)-(this.fx.wind?2:0)))}
 reroll(i){if(this.phase!=='fight'||!this.left||!this.pool[i])return;if(this.once)this.once--;else if(this.free)this.free--;else if(this.fp)this.fp--;else return;this.redraw(i,"")}
 redraw(i,label){let d=this.dice[i]||die(6);this.pool[i]=this.drawFace(d);this.guard+=4*this.has(11);this.log.push(label+'重掷 → '+this.pool[i].join(''))}

 get kind(){return this.route[this.level]}
 get boltDamage(){return this.kind===19?1:4+6*this.has(10)}
 get trait(){return traits[this.kind]}
 get far(){return this.dist>=2}
 get flow(){if(this.campaign)return this.tideAt(this.round);if(this.kind>8)return 0;return [0,-1,1,0,-1,2,1,2,0][this.kind]===2?(this.round%2?1:-1):[0,-1,1,0,-1,2,1,2,0][this.kind]}
 get reaction(){return this.dist||this.reacted?0:Math.max(0,({4:6,6:8}[this.kind]||0)-4*this.has(25))}
 get plan(){
  const k=this.kind,p=this.power+(k===1&&this.far?4:0)+(this.fx.rage?3:0)+(this.cursed(13)?2:0)+(this.cursed(29)&&this.round===1?3:0)+(k===14?Math.min(10,2*(this.round-1)):k===18?2*this.used.length:0),r=this.dist;
  if(k===27)return this.round%2?['挥棒逼近',p,1]:r===this.origin?['掷石',p,0]:['巨石落空',0,0];
  if(k===28)return ['惑音',p+3*Math.max(0,this.used.length-1),0];
  if(k===29)return ['狂风',p,r<3?-1:0];
  if(k===30)return ['挥剑',p,1];
  if(k===31)return ['莲眠',p,1];
  if(k===13&&!this.heads[(this.round-1)%2])return ['断首停手',0,0];
  if(k===25&&this.guard+this.spare>=5)return ['钳击被挡',0,1];
  if(k===26&&this.round%2===0)return this.stagger?['鬼手已断',0,1]:['粉碎',p+18,1];
  if(k===22&&this.origin===r)return ['锁链命中',p+7,1];
  if(k===12)return ['琴音',p,1];
  if(k>8)return [k===13?'蛇首组'+(1+(this.round-1)%2):'投射',p,1];
  if(k===8)return r===0?['吞噬',this.hp+this.guard+this.spare,0]:['吸近 '+(this.round%3?1:2)+' 格'+(this.round%3?'':' · 巨浪'),this.round%3?0:6,this.round%3?1:2];
  if(!p)return ['蓄力',0,0];
  if(k===1){
   if(this.far)return ['远射',p,0];
   return this.round>=this.retreatReady?['射刺后撤 1 格',p,-1]:['原地射刺',p,0]
  }
  if([5,7].includes(k))return [k===7?'雷击':'射刺',p,1];
  const reach=k===3?2:k===6?1:0;
  return r>reach?['追击 '+Math.max(1,reach)+' 格',0,Math.max(1,reach)]:[r?'突袭':'撕咬',p,reach]
 }
 get nextDistance(){return Math.max(0,Math.min(4,this.dist-this.plan[2]))}
 get intent(){return this.plan[1]}
 // Predict the attack after start-of-turn bleeding without mutating either head.
 get incoming(){
  if(this.bleed){
   const damage=Math.max(0,this.bleed-this.shell);
   if(this.heads){
    const active=(this.round-1)%2;
    if(this.focus===active&&this.heads[active]<=damage)return 0
   }else if(this.enemy<=damage)return 0
  }
  return this.intent
 }
 cost(dir){const base=this.reverseFlow?5:3-2*this.flow*dir;return Math.max(1,(this.rowing?Math.min(base,3):base)+this.hull-this.has(23)-(this.fx.wind?2:0))}
 steer(dir,ids,rescue=false){
  if((this.mode==='dice'?ids.length:this.sailCost)>this.left||this.phase!=='fight'||![1,-1].includes(dir)||this.dist+dir<0||this.dist+dir>4||!ids.length||new Set(ids).size!==ids.length||ids.some(i=>!this.pool[i]))return;
  if(rescue){if(this.kind!==8||dir!==1||ids.length!==1)return}
  else if(this.moves>=2||(!this.has(20)&&ids.length>1)||ids.reduce((n,i)=>n+this.pool[i][0],0)<this.cost(dir))return;
  const hit=dir===1?this.reaction:0;
  const shield=this.guard+3*this.has(22),loss=rescue?5:Math.max(0,hit-shield);
  const next=this.dist+dir;
  return {hit,loss,next,shield:Math.max(0,shield-hit),ram:next===0&&this.has(21)?8:0}
 }
 move(dir,ids,rescue=false){
  const a=this.steer(dir,ids,rescue);if(!a)return;
  this.stats.push([this.level,this.round,dir===1?-1:-2,this.mode==="dice"?ids.length:this.sailCost]);this.left-=this.mode==="dice"?ids.length:this.sailCost;this.sailed=true;ids.forEach(i=>this.pool[i]=null);if(!rescue)this.moves++;
  const before=this.enemy,armor=this.shell;this.guard=a.shield+5*this.hasRelic(8);if(a.hit)this.reacted=true;
  this.hp=Math.max(0,this.hp-a.loss);
  if(this.hp){this.dist=a.next;if(dir===1)this.kite=true;this.wound(a.ram);if(this.has(29)&&this.moves===1)this.bonus+=6}
  this.log.push((rescue?'拼命划桨':dir>0?'后撤':'前进')+' · 借机 '+a.hit+' · 失血 '+a.loss+' · 距离 '+this.dist+(a.ram?' · 青铜撞角造成 '+(before-this.enemy)+' 点生命伤害'+(armor>this.shell?'，削甲 '+(armor-this.shell):''):''));
  if(!this.hp)this.phase='lost';else if(!this.enemy)this.win()
 }
 locked(id){return this.cd[id]>=this.round||id>=4&&this.used.includes(id)}
 range(id){if(id===31)return 1;if(id===30)return 3;return [0,4,5,9,10,12,17,21,24].includes(id)?0:id===11?1:[1,7,18].includes(id)?3:4}
 blocked(id){return this.dist>this.range(id)}
 available(id){
  return this.phase==='fight'&&this.deck.includes(id)&&!this.locked(id)&&!this.blocked(id)&&this.costOf([],id)<=this.left
 }
 // Player input is already an exact set. Enumerate combinations only for bots.
 canPay(id,ids){
  if(!ids.length||!this.available(id)||this.costOf(ids,id)>this.left||new Set(ids).size!==ids.length)return false;
  if(ids.some(i=>!Number.isInteger(i)||!this.pool[i]||(id===38&&this.pool[i].back==null)))return false;
  const values=ids.map(i=>this.pool[i][0]);
  return legal(id,this.has(26)&&id<4?[values.reduce((a,b)=>a+b,0)]:values)
 }
 options(id,sel=[]){
 if(!this.available(id))return [];
 let out=[],p=this.pool;
 const fuse=this.has(26)&&id<4;
 const max=fuse||skills[id][1].startsWith('合计')?p.length:3;
 const limit=this.mode==='dice'?Math.min(this.left,max):max;
 function visit(i,ids){
  const values=ids.map(j=>p[j][0]);
  if(ids.length&&sel.every(j=>ids.includes(j))&&legal(id,fuse?[values.reduce((x,y)=>x+y,0)]:values))out.push(ids);
  if(ids.length<limit)for(let j=i;j<p.length;j++)if(p[j]&&(id!==38||p[j].back!=null))visit(j+1,[...ids,j])
 }
 visit(0,[]);return out.sort((a,b)=>a.length-b.length||a.reduce((n,i)=>n+p[i][0],0)-b.reduce((n,i)=>n+p[i][0],0))
 }
 use(id,ids,delta){
 const count=this.stats.length;
 this.perform(id,ids,delta);
 if(this.stats.length!==count&&this.phase==='fight'&&this.kind===9&&this.used.length===2){
  const i=this.pool.reduce((best,v,j)=>v&&v[0]>(this.pool[best]?.[0]||1)?j:best,-1);
  if(i<0)return;
  const old=this.pool[i][0];this.pool[i][0]--;
  this.log[this.log.length-1]+=' · 缚咒：骰 #'+(i+1)+' 从 '+old+' 降至 '+(old-1)
 }
 }
 perform(id,ids,delta){
 if(id===33&&(![1,-1].includes(delta)||!this.pool[ids[0]]||this.pool[ids[0]][0]+delta<1))return;
 if(!this.canPay(id,ids))return;
 let [name,,d,b=0,x='']=this.skill(id),v=ids.map(i=>this.pool[i][0]),marks=ids.map(i=>this.pool[i][1]),heal=x.startsWith('治疗')?parseInt(x.slice(2),10):0;
 const dazzle=this.kind===24&&!this.lure&&v.some(n=>n>=6);
 if(dazzle)this.lure=true;
 this.stats.push([this.level,this.round,id,this.costOf(ids,id)]);
 if([30,37].includes(id))this.cd[id]=this.round+1;
 if(id>=33){
 const [i,j]=ids,n=v[0],m=marks[0],original=this.pool[i],flip=id===33?[n+delta,m]:id===38?[original.back,m]:null;
 if(flip&&original.back!=null)flip.back=id===38?n:original.back;
 ids.forEach(k=>this.pool[k]=null);
 if(flip){
  this.pool[i]=flip;
  name+=' · '+n+(m||'')+' → '+flip.join('')+'，仍可使用';
 }
 if(id===34)this.saved=original;
 if(id===35){this.pool[i]=[Math.floor(n/2),m];this.pool.push([Math.ceil(n/2),''])}
 if(id===36)this.pool[i]=[n+v[1],m];
 if(id===37){this.pool[i]=original;this.pool.push([n,'']);name+=' · 保留 '+original.join('')+'，新增临时骰 #'+this.pool.length+'（'+n+'点），第'+(this.round+2)+'回合可再用'}
 this.guard+=b;
 this.used.push(id);this.left-=this.costOf(ids,id);this.log.push(id===37?name:id===36?'合铸 · '+v.join(' + ')+' → '+this.pool[i].join('')+'，可继续使用':flip?name:name+' · '+v.join('+'));return
 }
 if(id===19){let n=this.rand(20)+1;d=n>=11?16:2;name+=' D20='+n}
 if(id===1){if(this.far)d+=3;if(this.has(24)&&this.kite)d+=5;this.kite=false;this.mark=true}
 if(id===0&&this.mark){d+=3;this.mark=false;name+=' · 命中破绽 +3'}
 if(d&&this.range(id)===0&&this.firstMelee&&this.hasRelic(27)){d+=5;this.firstMelee=false;name+=' · 独眼巨力+5'}
 if(id===1&&this.firstArrow&&this.hasRelic(28)){d+=4;this.firstArrow=false;name+=' · 回声+4'}
 if(d){d+=(this.kind===3&&!this.power?3:0)+this.bonus+(this.fx.edge?3:0);this.bonus=0;d+=4*(!this.hit&&this.has(4))+2*this.has(5)+5*(this.bleed&&this.has(9))+8*(id===10&&this.has(12))+7*(Math.max(...v)>=10&&this.has(13))+6*([1,7].includes(id)&&this.has(15))+5*(this.hp<=20&&this.has(17))+4*(this.round===1&&this.has(19));this.hit=true;if(x!=='穿甲')d=Math.max(0,d-(this.foe[3]||0))}
 if(skills[id][3])b+=3*this.has(7);
 const shieldMark=marks.filter(m=>m==='盾').length*4;
 b+=shieldMark;
 if(shieldMark)name+=' · 盾印+'+shieldMark;
 if(skills[id][3]||shieldMark)d+=3*this.has(6);
 if(x==='留盾')this.keep=true;
 if(x==='反射'&&this.kind!==8)d+=this.intent;
 if(x==='流血')this.bleed+=2;
 const bolts=marks.filter(m=>m==='雷').length;
 if(x==='雷击')name+=' · 雷击+'+this.boltDamage;
 if(bolts)name+=' · 雷印+'+bolts*this.boltDamage;
 d+=(bolts+Number(x==='雷击'))*this.boltDamage+8*(this.used.length===2&&this.has(18));
 heal+=2*this.has(14)*v.filter(n=>n===1).length;
 this.hp=Math.min(48,this.hp+heal);this.guard+=b;if(this.kind===10&&!this.broken&&d){d=Math.min(6,d);this.broken=true}
 if(id===2&&!this.used.includes(2)&&this.has(28))this.bonus+=6;
 if(this.kind===16&&this.range(id)===0&&d){this.hp=Math.max(0,this.hp-Math.max(0,3-this.guard));this.guard=Math.max(0,this.guard-3)}
 if(d&&this.kind===30&&this.hits===0&&x!=='穿甲'){d=Math.max(1,d-6);name+=' · 铜躯'}
 if(d&&this.hits===1&&this.hasRelic(13)){d+=5;name+=' · 蛇牙+5'}
 if(dazzle)d=Math.max(0,d-8);
 if(this.kind===21&&this.hits&&d){name+=' · 鼓腹抵消'+Math.min(d,4);d=Math.max(0,d-4)}
 if(d>0){this.hits++;this.hitsTotal+=d;if(d>=12)this.major=true}
 const prior=this.enemy,armor=this.shell;this.wound(d,id===4||x==="穿甲");d=prior-this.enemy;if(armor>this.shell)name+=" · 削甲 "+(armor-this.shell)+(this.shell?"":" · 破甲！");this.used.push(id);this.left-=this.costOf(ids,id);ids.forEach(i=>this.pool[i]=null);
 this.log.push(name+' · 距离 '+this.dist+' · '+v.join('+')+' → 伤 '+d+' / 盾 +'+b+(heal?' / 治疗 '+heal:''));
 if(!this.hp)this.phase="lost";else if(!this.enemy)this.win()
 }
 end(){if(this.phase!=='fight')return;this.wound(this.bleed);if(!this.enemy)return this.win();if(this.shell){this.shell+=4;this.log.push('岩甲生长至 '+this.shell)}
 if(this.kind===31){const old=this.enemy;this.enemy=Math.min(this.foe[1],old+2*this.pool.filter(Boolean).length);if(old<this.enemy)this.log.push('莲花汲取 · 恢复 '+(this.enemy-old))}
 if(this.kind===23&&!this.major&&!this.bleed)this.enemy=Math.min(this.foe[1],this.enemy+6);
 const damage=this.intent,available=this.guard+this.spare,loss=Math.max(0,damage-available);if(this.kind===17)this.enemy=Math.min(this.foe[1],this.enemy+Math.min(6,loss));this.trapped=this.snare;const action=this.plan[0],next=this.nextDistance;
 if(this.kind===1&&next>this.dist)this.retreatReady=this.round+2;
 this.guard=Math.max(0,available-damage);this.dist=next;this.hp=Math.max(0,this.hp-loss);this.log.push(action+' · 失去 '+loss+' 生命 · 距离 '+this.dist);if(!this.hp)this.phase='lost';else this.roll()}
 win(){if(this.phase!=='fight')return;
 this.newRelic=null;
 for(const k of Object.keys(this.curses))if(!--this.curses[k])delete this.curses[k];
 if(this.campaign&&this.ocean[this.position].stop&&!this.final){
  this.newRelic=this.kind;this.relics.push(this.kind);this.curses[this.kind]=2;
  this.log.push('获得 '+legacies[this.kind][0]+' · '+legacies[this.kind][2]+' 持续两战')
 }
 this.r=(this.seed^Math.imul(this.level+1,2246822519))>>>0;
 this.fx={};this.log.push('击败 '+this.foe[0]);if(this.campaign?this.final:this.level===7){this.phase=this.campaign?'harbor':'won';return}
 if(this.campaign)this.silver+=this.elite||this.ocean[this.position].t===10?6:3;
 this.worked=false;this.phase='loot';this.recovered=Math.min(48-this.hp,6*this.has(8)+5*this.hasRelic(31));this.hp+=this.recovered;this.slots=Math.max(6,5+Math.floor((this.level+1)/2));
 const pick=a=>a.length?a[this.rand(a.length)]:undefined,max=Math.max(...this.dice.map(d=>d.length));
 const s=pick(skills.map((_,i)=>i).filter(i=>!this.deck.includes(i)&&!this.reserve.includes(i)&&(i===38||i===32&&max>=8||i<20||i>=26&&i<=28||i===22||i===23||max>=[8,10,0,0,16,15,0,0,0,20][i-20])));
 this.offers=[['skill',this.level%2?s:pick([30,31,33,34,35,36,37,38].filter(i=>!this.deck.includes(i)&&!this.reserve.includes(i)))??s ],['gift',pick(gifts.map((_,i)=>i).filter(i=>!this.has(i)&&(this.level%2||i>=20)))??gifts.findIndex((_,i)=>!this.has(i))], [pick(['雷','盾','数字','数字',...(this.dice.length<7?['D6','D4']:[]),'命运'])]];
 if(this.offers[0][1]==null)this.offers[0]=['命运'];
 if(this.offers[1][1]<0)this.offers[1]=['数字'];
 }
 forge(i){
 if(this.phase!=='loot'||this.worked||!this.dice[i]||this.dice[i].length>=20)return;
 let d=this.dice[i],n=sizes[sizes.indexOf(d.length)+1];this.dice[i]=d.concat(die(n).slice(d.length));this.worked=true;this.log.push('工坊 #'+(i+1)+' → D'+n);
 }
 take(k,i,j,num){
 if(this.phase!=='loot'||!this.offers[k])return;
 const [type,id]=this.offers[k],d=this.dice[i];
 if(type==='skill'){if(i===-1)this.reserve.push(id);else if(this.deck.length<this.slots)this.deck.push(id);else if(this.deck[i]!=null){this.reserve.push(this.deck[i]);this.deck[i]=id} else return}
 else if(type==='gift')this.boons.push(id);
 else if(type==='命运')this.fp=Math.min(3,this.fp+2);
 else if(type.startsWith('D'))this.dice.push(die(+type.slice(1)));
 else if(type==='进化'){if(!d||d.length===20)return;this.dice[i]=d.concat(die(sizes[sizes.indexOf(d.length)+1]).slice(d.length))}
 else{if(!d?.[j])return;if(type==='数字'){if(!(num>=1&&num<=d.length))return;d[j][0]=num}else d[j][1]=type}
 this.log.push('获得 '+(type==='skill'?skills[id][0]:type==='gift'?gifts[id][0]:type));this.level++;if(!this.campaign)this.start();else this.sailMap()
 }
}
if(typeof module!=='undefined')module.exports={Voyage,skills};
