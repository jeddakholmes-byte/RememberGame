(() => {
'use strict';
const $=id=>document.getElementById(id), H=House;
const ui=$('panel'),world=$('world'),stage=makeStage(world),pressed=new Set();
const hud=['keys','room','tools','spots','bar','prompt'].map($);
const {min,max,abs,hypot,sin,cos,atan2,PI}=Math;
const confirmKeys=['KeyE','Enter','NumpadEnter','Space'];
const saveKey='remember.vance.3d.1.';
let circuit=null,selfTimer=null,painted=-1;
const activities=['baking','switchboard','counter'];
const keepsakes={
  seal:['黄铜印章','三只纸袋，一个褶子也没多打。奶奶把它按在我的手心。'],
  receipt:['寄存条','雨靴一双。那个小男孩后来长到了比奶奶还高。'],
  fare:['七路车票','小孩两名。影院站上车，终点站下车。'],
  boots:['小靴子','那天爸爸的鞋掉进了水坑。奶奶卷起裤脚把它捞了回来。'],
  pear:['梨树','长椅背面刻了两个字母，是爷爷和奶奶的名字。'],
  ribbon:['蓝丝带','鸟浴盆边捡到的，尾巴剪成了小燕子的形状。'],
 photo:['折了一角的照片','穿着短靴的小男孩是爸爸。奶奶在他背后伸着手。'],
 key:['黄铜发条','盒盖内侧，有人用针尖划了三个数字。 1  2  4'],
 star:['歪星星','我给爸爸留了最大的那块。有只角长得不太像样。'],
 moon:['一弯月亮','把糖霜抹在半边。奶奶说，缺的那口算是她吃的。'],
 button:['大衣扣子','以前在我们的小店里，爷爷拿它付过一次钱。'],
 paper:['铅笔画','图上有三双鞋。中间最小的一双踩在爸爸的脚背上。'],
 card:['一张夹在书里的票','背面有爸爸小时候的字。“妈妈，两张票都买好了。”']
};
let s=H.initial(),mode='title',buttons=[],chosen=0,cancel=null,nextLine=null,sequence=0,clock=0;
let muted=preference('mute'),easy=preference('easy'),lastTime=0,path=[],destination=null,nearby=null,anchors=[],footstep=0,action=0;
let toastUntil=0,drag=null,melody=null,replay=null,pad=null,pursuit=null,dirty=false,saveAt=0;
const avatar=()=>stage.hero.root;
const here=()=>[avatar().position.x,avatar().position.z];
const dist=(a,b)=>hypot(b[0]-a[0],b[1]-a[1]);
function hint(text,seconds=3){
  $('toast').textContent=text;$('toast').className='visible';toastUntil=clock+seconds;
}
function silence(){toastUntil=0;$('toast').textContent='';$('toast').className=''}
function stop(){path=[];destination=null;pressed.clear();if(stage.hero)stage.hero.speed=0;if(stage.dad)stage.dad.speed=0}
function show(view,style=''){
  mode=view;sequence++;stop();silence();nextLine=cancel=null;buttons=[];chosen=0;
  ui.className=style;ui.replaceChildren();
  for(const o of hud)o.hidden=view!=='play';
  $('prompt').hidden=true;
  $('panic').style.opacity='0';$('wipe').style.opacity=view==='fade'?'1':'0';
  score.pause(view==='pause');
}
function preference(key,value){
  try{
    if(value!==undefined)localStorage.setItem(saveKey+key,value?'1':'0');
    return localStorage.getItem(saveKey+key)==='1';
  }catch{return false}
}
function read(slot){
  try{
    const a=JSON.parse(localStorage.getItem(saveKey+slot));
    if(a?.version===1&&H.phases.includes(a.phase)&&Object.hasOwn(H.names,a.room)&&
      a.pos?.length===2&&a.pos.every(Number.isFinite)&&a.echoes?.every(x=>[0,1,2].includes(x))&&Array.isArray(a.keeps))return a;
  }catch{}
  return null;
}
function save(slot='auto'){
  if(stage.mode==='play'&&!stage.seated)s.pos=here();
  try{localStorage.setItem(saveKey+slot,JSON.stringify(s));dirty=false;return true}
  catch{hint('浏览器没有允许本地存档，这次进度只保留到关窗。');return false}
}
function retain(item){if(!s.keeps.includes(item)){s.keeps.push(item);score.sfx('pick')}}
function choose(n){
  if(!buttons.length)return;
  chosen=(n+buttons.length)%buttons.length;
  buttons.forEach(({el},i)=>el.classList.toggle('sel',i===chosen));
}
function menu(host,options,back){
  cancel=back;
  const list=document.createElement('div');list.className='menu';host.append(list);
  options.forEach(([text,run],i)=>{
    const el=document.createElement('button');el.textContent=text;list.append(el);
    el.onpointerenter=()=>choose(i);el.onclick=()=>{score.sfx('tick');run()};
    buttons.push({el,run});
  });
  choose(0);
}
function sheet(title,body,options,back,kind='menu',kicker='REMEMBER ME'){
  show(kind,'overlay');
  ui.innerHTML='<article class="sheet"><small>'+kicker+'</small><h2>'+title+'</h2><p>'+body+'</p></article>';
  menu(ui.firstChild,options,back);
}
function ask(title,body,opts,back=resume){sheet(title,body,opts,back,'choice','格蕾丝')}
function instructions(back){
  sheet('操作','<em>WASD / 方向键</em>　走路　　<em>Shift</em>　跑　　<em>C</em>　蹲下\n<em>E / 空格 / 回车</em>　互动、继续　　<em>Esc</em>　暂停或退回\n<em>Q</em>　录下或放出脚步　　<em>I</em>　口袋　　<em>M</em>　手绘地图\n\n点击地面走动，点击光点会走过去调查。按住右键拖动，或用左右方括号转动视角。滚轮可拉近镜头。\n\n声音线索都有文字和数字。轻松模式会延长回声停留时间，放慢追逐者。',[['返回',back]],back);
}
function options(back){
  sheet('偏好','改变难度不会影响故事结局。',[
    [easy?'节奏　轻松':'节奏　标准',()=>{easy=!easy;preference('easy',easy);options(back)}],
    [muted?'声音　关闭':'声音　开启',()=>{muted=!muted;preference('mute',muted);score.mute(muted);options(back);choose(1)}],
    [document.fullscreenElement?'退出全屏':'进入全屏',async()=>{
      try{if(document.fullscreenElement)await document.exitFullscreen();else await document.documentElement.requestFullscreen()}catch{hint('当前窗口不支持全屏')}
      options(back);choose(2);
    }],['查看操作',()=>instructions(()=>options(back))],['返回',back]
  ],back);
}
function nightLight(){
  show('knock','night');
  stage.focus({x:-2.09,z:-1.14});
  const knocks=[1,2,4],heard=[];
  ui.innerHTML='<article><small>上个星期　·　隔壁的灯</small><h2>我敲一下，她回两下。</h2><div id="beats"></div><p id="answer"></p><button id="rap" class="chip">敲敲墙　E</button></article>';
  const answer=$('answer');
  function draw(){
    $('beats').innerHTML=knocks.map((n,i)=>'<span class="'+(i<heard.length?'lit':'')+'">'+
      (i<heard.length?n:'·')+'</span>').join('');
  }
  function tap(){
    if(heard.length===3){
      s.knocked=true;save();return dialog([
        ['奶奶','一、二、四。明天可别忘了。','turn'],
        ['格蕾丝','那三呢？'],['奶奶','三在睡觉。'],
        ['','今晚，墙那头静悄悄的。','thunder'],['格蕾丝','……奶奶？']
      ]);
    }
    const n=knocks[heard.length];
    heard.push(n);score.sfx('knock');draw();
    answer.textContent=['隔壁回了两下。','咚、咚、咚、咚。','奶奶笑出了声。'][heard.length-1];
    $('rap').textContent=['回敲两下','回敲四下','贴近墙听听'][heard.length-1]+'　E';
    playNotes(Array(heard.length===1?2:heard.length===2?4:1).fill(n-1),.19);
  }
  answer.textContent='我把指节贴在墙上。';
  draw();nextLine=tap;$('rap').onclick=tap;
}
const bookmarks=[
  ['grave','折角的照片'],['bake','最后一张面皮'],['shop','第一天当老板'],
  ['lost','换位的钟廊'],['crossroads','两条归路'],['garden','梨树花房'],['station','七路末班车'],
  ['home','起居室的灯'],['morning','开张的早晨']
];
function chapterMenu(back){
  const available=bookmarks.filter(([key])=>read(key));
  const options=available.map(([key,name])=>[name,()=>ask('翻回这一页？','会替换自动进度，保留手动存档和相册。',[
    ['回到'+name,()=>load(read(key))],['取消',()=>chapterMenu(back)]
  ],()=>chapterMenu(back))]);
  sheet('重访章节','每次走到新的一页，书里就会多一枚书签。',[...options,['返回',back]],back,'chapters','V A N C E　 /　书签');
  ui.firstChild.classList.add('chapterList');
}
function album(back){
  const pages=FamilyAlbum.pages;
  const seen=pages.map(p=>FamilyAlbum.load(saveKey,p.id));
  sheet('万斯家的相册','已冲洗 '+seen.filter(Boolean).length+' / '+pages.length+'　·　沿不同的归路，在沙发上给爸爸不同的回答。',[
    ...pages.map((p,i)=>[p.place+'　·　'+(seen[i]?p.title:'尚未冲洗'),()=>{
      const returnToAlbum=()=>album(back);
      if(!seen[i])return hint('在'+p.place+'回来之后，选择'+(p.reply==='数数'?'轻轻数“一”。':'把照片递给爸爸。'));
      sheet(p.title,(seen[i].url?'<img class="proof" src="'+seen[i].url+'" alt="万斯家的合影">':'')+p.text,
        [['合上这一页',returnToAlbum]],returnToAlbum,'print','VANCE　 /　0'+(i+1));
    }]),['返回',back]
  ],back,'album','F A M I L Y　 A L B U M');
}
function title(){
  s=H.initial();pursuit=pad=replay=selfTimer=null;show('title','title');
  stage.build(s,'title');score.room('title');
  ui.innerHTML='<article id="intro"><h1>Remember<span>Me</span></h1><div class="subtitle">雨停之前</div></article><footer><span>✧　建议佩戴耳机</span><span>↑ ↓　选择　　 Enter　确认</span></footer>';
  const start=()=>{s=H.initial();travel('bedroom',s.pos,'storm',()=>dialog([
    ['','今晚打雷了。屋檐上的水一股股地往下跑。','thunder'],['格蕾丝','一。'],['','我等着隔壁那声“二”。']
  ]))};
  const saved=read('auto'),opts=[];
  if(saved)opts.push(['继续　·　'+H.names[saved.room],()=>load(saved)]);
  opts.push(['新的故事',()=>saved?ask('从头开始？','新的故事会替换自动存档。手动存档会保留。',[['从头开始',start],['返回',title]],title):start()]);
  if(read('crossroads'))opts.push(['重访　·　两条归路',()=>ask('回到那一晚？','会从起居室门口重新开始，替换当前自动存档。',[['回到门口',()=>load(read('crossroads'))],['取消',title]],title)]);
  if(read('manual'))opts.push(['读取手动存档',()=>load(read('manual'))]);
  if(bookmarks.some(([key])=>read(key)))opts.push(['重访章节',()=>chapterMenu(title)]);
  if(FamilyAlbum.pages.some(p=>FamilyAlbum.load(saveKey,p.id)))opts.push(['万斯家的相册',()=>album(title)]);
  opts.push(['偏好与操作',()=>options(title)]);
  menu($('intro'),opts);
}
function load(data){
  if(!data)return;
  s=data;s.photos??=[];
  if(s.route==='porch')s.route='station';
  if(s.sat)s.bloom=true;
  travel(s.room,s.pos,s.phase);
}
function pause(){
  const manual=read('manual');
  const opts=[['继续',resume],['口袋',()=>inventory(pause)],['手动存档',()=>{
    const ok=save('manual');pause();if(ok)hint('已存到手动栏位');
  }]];
  if(manual)opts.push(['读取　·　'+H.names[manual.room],()=>load(manual)]);
  opts.push(['偏好与操作',()=>options(pause)],['回到标题',()=>{save();title()}]);
  sheet('暂停',H.acts[H.act(s)]+'　·　'+H.names[s.room],opts,resume,'pause');
}
function inventory(back=resume){
  let text=s.keeps.filter(k=>keepsakes[k]).map(k=>'<em>'+keepsakes[k][0]+'</em>　'+keepsakes[k][1]).join('\n');
  if(s.echoes.length)text+='\n<em>八音盒</em>　'+H.notes(s).map(i=>i+1).join('  ');
  sheet('格蕾丝的口袋',text||'里面只有几根毛线。',[['合上',back]],back,'bag');
}
function map(){
  const lost=s.phase==='lost';
  const names=lost?H.rooms(s).map((r,i)=>s.memory[i]?H.names[r]:'？'):['卧室',s.phase==='storm'?'奶奶的房间':'烘焙间','书房'];
  const indoors=['hall','bedroom','kitchen','study'].includes(s.room);
  const [x,z]=here(), toX=x=>200+x*35,toY=z=>149+z*31;
  const blocks=stage.blocks.map(([a,b,w,d])=>'<rect x="'+toX(a-w/2)+'" y="'+toY(b-d/2)+'" width="'+w*35+'" height="'+d*31+'" rx="2" fill="#8c694b" opacity=".62"/>').join('');
  const marks=anchors.filter(a=>a.primary||a.num).map(a=>{
    const px=toX(a.x),py=toY(a.z);
    return '<text x="'+px+'" y="'+(py+6)+'" font-size="18" fill="#944027">'+(a.num||'✦')+'</text>';
  }).join('');
  const namesOnPlan=s.room==='hall'?names.map((n,i)=>{
    const pos=toX((i-1)*3.35);
    return '<text x="'+pos+'" y="23" font-size="13" fill="#4e3d2a">'+n+'</text><path d="M'+(pos-24)+' 37h48" stroke="#967134" stroke-width="6"/>';
  }).join(''):'<text x="200" y="23" fill="#543724">'+H.names[s.room]+'</text>';
  const plan='<svg class="plan" viewBox="0 0 400 288" role="img" aria-label="房间平面图，青色圆点是格蕾丝，星号是目标位置" text-anchor="middle">'+
    '<rect x="23" y="37" width="354" height="224" rx="3" fill="none" stroke="#543724" stroke-width="2"/>'+namesOnPlan+blocks+marks+
    '<circle cx="'+toX(x)+'" cy="'+toY(z)+'" r="7" fill="#1c7771" stroke="#fff7dc" stroke-width="2"/></svg>';
  sheet('手绘地图',plan+'青点是我。星星是可以去看看的地方。'+
    (indoors&&lost&&s.room==='hall'?'每收好一段旋律，门就会换位。听过才知道门后是什么。':'')+
    '\n<em>现在</em>　'+H.objective(s),[['收起来',resume]],resume,'plan');
}
function fade(fn){
  show('fade');const ticket=sequence;
  setTimeout(()=>{if(ticket===sequence)fn()},265);
}
function travel(room,pos,phase=s.phase,then){
  score.sfx('latch');
  fade(()=>{
    const arriving=phase!==s.phase;
    s.room=room;s.pos=[...pos];s.phase=phase;
    selfTimer=null;
    circuit=H.circuit(s);pad=circuit?.hold;
    replay=pursuit=null;action=0;melody=null;
    stage.build(s,'play',pad);score.room(phase==='morning'?'morning':room);
    if(!H.free(stage.blocks,...pos))avatar().position.set(0,0,2.43);
    if(phase==='lost'&&room==='parlour')pursuit={time:0,refresh:0,route:[],cool:0,aim:null,panic:0};
    resume();save();
    if(arriving&&bookmarks.some(([key])=>key===phase))save(phase);
    if(then)then();
    else if(pad)hint(circuit.first?'从金色 1 号盘录到 2 号盘。'+(circuit.answer?'回放时由你点亮蓝色 3 号盘。':'让过去的自己留在终点。'):'在金色圆盘上按 Q 录下脚步。再按一次，让回声留在那里。',5.5);
    else if(pursuit)hint('绕开沙发。按 Q 引开爸爸，捡回两张相片。也可以走到门边喊他。',6);
  });
}
function resume(){
  show('play');stage.focus(null);
  const r=$('room');
  r.children[0].textContent=['序　幕','第一幕','第二幕','第三幕','第四幕','第四幕','第五幕','尾　声'][H.act(s)]+'　·　'+H.acts[H.act(s)];
  r.children[1].textContent=H.names[s.room];
  r.children[2].textContent=H.objective(s);
  const tools=$('tools');tools.replaceChildren();
  for(const [text,fn] of [['口袋　I',()=>inventory()],['地图　M',map],['暂停　Esc',pause]]){
    const b=document.createElement('button');b.textContent=text;b.onclick=fn;tools.append(b);
  }
  $('keys').innerHTML=pad?'<kbd>Q</kbd> 录制 / 重放六秒　　<kbd>R</kbd> 重播　　<kbd>E</kbd> 触摸发光物件':
    pursuit?'<kbd>Q</kbd> 留下脚步声　　<kbd>C</kbd> 蹲下　　<kbd>Shift</kbd> 跑　　<kbd>E</kbd> 互动':
    '<kbd>WASD</kbd> 移动　　<kbd>E</kbd> 互动　　<kbd>Shift</kbd> 跑　　右键拖动视角　　点击光点调查';
  anchors=H.targets(s);nearby=null;$('spots').replaceChildren();$('bar').replaceChildren();delete $('bar').dataset.label;
  if(selfTimer){
    anchors=[{id:'pose',name:'站到爸妈中间',x:0,y:.16,z:-.54,r:.68,primary:true}];
    r.children[2].textContent='快跑到金圈里，或点击它';
    $('keys').innerHTML='<kbd>Shift</kbd> 跑　　点击金圈自动走过去';
    selfTimer.last=0;
  }
  if(pad){
    function plate(id,point,name,num){
      if(point)anchors.push({id,name,x:point[0],z:point[1],y:.16,r:.58,num});
    }
    plate('start',circuit.first,'开始记录',1);
    plate('pad',pad,circuit.first?'停下并重放':'录音 / 重放',circuit.first?2:1);
    plate('answer',circuit.answer,'接上回声',3);
  }
  for(const a of anchors){
    const b=document.createElement('button');
    b.className='spot'+(a.primary?' main':'');b.innerHTML='<i></i><b>'+a.name+'</b>';
    if(a.num){b.className='spot plate '+a.id;b.firstChild.textContent=a.num}b.ariaLabel=a.name;b.onclick=()=>walkTo(a);a.el=b;$('spots').append(b);
  }
}
function dialog(lines,done=resume,focus){
  show('dialogue','dialogue');
  if(focus){stage.focus(focus);avatar().rotation.y=atan2(focus.x-here()[0],focus.z-here()[1])}
  let index=0;
  function advance(){
    if(index>=lines.length){nextLine=null;stage.focus(null);done();return}
    const [name,line,sound]=lines[index++];
    if(sound)score.sfx(sound);
    ui.innerHTML='<article role="button" tabindex="0"><aside>继续　✦</aside><small>'+(name||'·　·　·')+'</small><p>'+line+'</p></article>';
    ui.firstChild.onclick=advance;
  }
  nextLine=advance;advance();
}
function bake(){
  show('baking','baking');
  startBaking(ui,mark=>{
    s.mark=mark;s.bake=null;retain(mark);
    travel('shop',[0,2.5],'shop',()=>dialog([['奶奶',mark==='moon'?'哎呀。谁把月亮咬了一口？':'这只角怎么这么长？'],['格蕾丝',mark==='moon'?'我会跟爸爸说是你。':'给爸爸捏着。他每次都烫手。'],['奶奶','嘘。先帮我招呼完这三个客人。爸爸那份，另外收着。','bell']]));
  },resume,s.bake,data=>{s.bake=data;save()});
}
function playNotes(notes,step=.48){
  const ticket=sequence;
  notes.forEach((n,i)=>setTimeout(()=>{if(sequence===ticket){score.note(n);stage.note(n)}},i*step*1000));
}
function instrument(final){
  show('music','instrument');stage.build(s,'box');
  const goal=final?H.notes(s):[0,1,3];
  const entered=[];
  ui.innerHTML='<article><header><small>V A N C E　 ·　 N° 06</small><h2>'+(final?'把三段声音接起来':'盖子上的划痕')+'</h2><div id="melody"></div><p id="tip">点击琴键，或按数字 1 – 6</p></header><div class="keys"></div><button id="listen">听一遍　R</button>　<button id="away">合上　Esc</button></article>';
  const draw=()=>{$('melody').innerHTML=goal.map((n,i)=>'<span class="'+(i<entered.length?'sung':'')+'">'+(i<entered.length||!final||melody.help?n+1:'·')+'</span>').join('')};
  function back(){travel(s.room,s.pos,s.phase)}
  function play(k){
    if(melody.solved)return;
    score.note(k);stage.note(k);
    const b=ui.querySelector('.keys').children[k];
    b.classList.add('hit');setTimeout(()=>b.classList.remove('hit'),170);
    if(goal[entered.length]!==k){
      entered.length=0;score.sfx('wrong');$('tip').textContent='滚筒退回了起点。再听一遍？';
    }else{
      entered.push(k);$('tip').textContent='听到了。';
    }
    draw();
    if(entered.length===goal.length){
      melody.solved=true;score.sfx('correct');$('tip').textContent=final?'墙的那边，花开了。':'有黄油和烤糖的味道。';
      setTimeout(()=>{
        if(final){
          s.route='garden';travel('glasshouse',[0,2.45],'garden',()=>dialog([
            ['格蕾丝','咦，梨花都去哪儿了？'],['奶奶','左边那根水管又闹别扭了。帮我搭把手？']
          ]));
        }
        else travel('kitchen',[2.73,2.07],'bake',()=>dialog([['格蕾丝','奶奶？你怎么……'],['奶奶','小声一点。店还没开，顾客可别都进来了。']]));
      },870);
    }
  }
  melody={play,help:false,solved:false};
  for(let i=0;i<6;i++){
    const el=document.createElement('button');el.textContent=i+1;el.onclick=()=>play(i);ui.querySelector('.keys').append(el);
  }
  draw();$('away').onclick=()=>{if(!melody.solved)back()};
  $('listen').onclick=()=>{if(melody.solved)return;melody.help=true;draw();playNotes(goal)};
  if(final)playNotes(goal);
}

function ending(whisper){
  s.whisper=whisper;
  dialog(whisper?[
    ['格蕾丝','一。'],['','他把照片翻过来，在背面写下了今天的日期。','page'],
    ['爸爸','二。'],['格蕾丝','这次你没有慢。'],['爸爸','三呢？'],['格蕾丝','三在睡觉。']
  ]:[
    ['','我把照片放在两个人中间。'],['爸爸','你看，我那时候的鞋穿反了。'],
    ['格蕾丝','奶奶看见了。她没告诉你。'],['爸爸','嗯。她等着我自己发现。']
  ],()=>{
    travel('shop',[0,2.5],'morning',()=>dialog([
      ['','第二天早上，妈妈从衣柜深处翻出了三条围裙。'],
      ['妈妈','这条最小的，奶奶改了两次。她说你长得太快。'],
      ['格蕾丝','那我穿着它翻门牌，应该够高了。']
    ]));
  });
}
function shutter(wave){
  selfTimer={wave,left:easy?14:6,last:0};
  resume();stage.chalk(true);
}
function tickCamera(dt){
  const timer=selfTimer;
  if(!timer)return;
  timer.left-=dt;
  const seconds=Math.ceil(timer.left);
  if(timer.last!==seconds){
    timer.last=seconds;
    $('bar').innerHTML='<div class="info">快门　·　'+max(0,seconds)+' 秒</div>';
    score.sfx('tick');
  }
  if(dist(here(),[0,-.54])<=.72){
    selfTimer=null;stop();
    show('pose','portrait');
    stage.pose(timer.wave);
    const ticket=sequence;
    let count=0;
    ui.innerHTML='<article id="exposure">一</article>';
    function expose(){
      if(ticket!==sequence)return;
      if(document.hidden){setTimeout(expose,250);return}
      if(++count===1){
        score.note(1);$('exposure').textContent='二';
        setTimeout(expose,760);return;
      }
      score.sfx('stamp');
      let photo=null;
      try{photo=FamilyAlbum.print(stage.expose(clock),s)}catch{photo=null}
      showPrint(photo,true);
    }
    score.note(0);setTimeout(expose,720);
  }else if(timer.left<=0){
    selfTimer=null;stage.chalk(false);
    ask('差了半个肩膀','照片里只剩一截辫子。爸爸把快门线又拉长了一点。',[
      ['重新倒计时',()=>shutter(timer.wave)],['让妈妈帮忙按快门',()=>{
        shutter(timer.wave);selfTimer.left=60;walkTo(anchors[0]);
      }],['歇一下',resume]
    ]);
  }
}
function showPrint(photo,fresh){
  show('proof','finale');
  const caption=s.parcel==='cinema'?'今天四点，准时打烊。':'今天的第一位客人，没带钱。';
  ui.innerHTML='<article class="ending printCard">'+(photo?'<img class="proof" src="'+photo.full+'" alt="格蕾丝与爸爸妈妈在店里拍的合影">':'')+
    '<p>'+caption+'</p></article>';
  const again=()=>travel('shop',[2.24,1.14],'morning');
  menu(ui.firstChild,[
    ['把合影夹进相册',()=>credits(photo)],
    ...(photo?[['保存这张照片　↓',()=>FamilyAlbum.download(photo.full)]]:[]),
    ['再拍一张',again]
  ],again);
  if(fresh)ui.firstChild.classList.add('shutter');
}
function credits(photo){
  show('credits','finale');score.room('credits');
  const page=FamilyAlbum.page(s);
  const stored=FamilyAlbum.store(saveKey,s,photo);
  const secret=s.keeps.includes('ribbon')&&s.keeps.includes('card');
  const snippet=s.route==='garden'?
    (s.returned?'我回头的时候，奶奶伸出两根手指。':'走到街上，我还在用左手练习打结。'):
    (s.ride==='window'?'那条鲸鱼一路跟到了面包巷。':'那张空座位陪我们坐到了终点。');
  ui.innerHTML='<article class="ending credits"><small>R E M E M B E R　 M E　 /　完</small><h2>'+page.title+'</h2><p>'+
    snippet+'<br>'+page.text+'</p><div class="cast">格蕾丝　·　埃莉诺　·　爸爸　·　妈妈</div>'+
    '<div class="byline">Remember Me　 /　万斯家的故事<br>3D 版《雨停之前》　 ·　 Three.js<br>献给那些在门口等过我们的人</div></article>';
  const after=()=>{
    const lines=secret?[
      ['','我用蓝丝带把书里那两张旧电影票系在一起。'],
      ['妈妈','等等。这一张背面还有字。','page'],
      ['奶奶','“电影没赶上。儿子带我坐了两圈电车。靠窗。好看。”']
    ]:s.parcel==='cinema'?[
      ['','四点差五分，爸爸已经穿好了大衣。'],['爸爸','这一次换我在门口等你们。']
    ]:[
      ['','爸爸把一颗扣子放在柜台上。','coins'],['格蕾丝','这个价钱可不找零。']
    ];
    dialog(lines,()=>finish(photo));
  };
  menu(ui.firstChild,[['听听门外的声音',after]],after);
  if(!stored)hint('相册空间不足。可在下一页单独保存合影。',5);
}
function finish(photo){
  show('end','finale');
  ui.innerHTML='<article class="ending"><small>雨停之前　 /　尾声</small><h2>明天，照常营业</h2><p>'+
    (s.mark==='moon'?'爸爸后来承认，月亮的另一半也是他吃的。':'爸爸还是捏着星星最长的那只角。')+
    '<br>'+(s.whisper?'后来每逢打雷，我们就一人接一句。':'有时我们一句话也不说，光是看着照片就能笑半天。')+'</p></article>';
  const back=()=>finish(photo);
  const actions=[['再看一次合影',()=>showPrint(photo,false)]];
  if(read('crossroads'))actions.push(['重访　·　两条归路',()=>load(read('crossroads'))]);
  actions.push(['万斯家的相册',()=>album(back)],['回到标题',title]);menu(ui.firstChild,actions);
}
function takeSeat(){
  if(s.room==='glasshouse'&&!s.bloom)return hint('奶奶正看着树下的红色水阀。');
  stage.sit(true);
  if(s.room==='ending'){
    dialog([['爸爸',s.waited?'那扇门的事，我还欠你一句话。':'那次关门，我声音太大了。'],['格蕾丝','我从楼上都听得见。'],['爸爸','我知道。对不起，格蕾丝。']],
      ()=>ask('窗外还有一声雷','爸爸把手摊开，等着我。',[['轻轻说“一”',()=>ending(true)],['把照片放在他手上',()=>ending(false)]],()=>{stage.sit(false);travel('ending',[0,1.1])}));
    return;
  }
  const leaveSeat=()=>{stage.sit(false);travel('glasshouse',[-.3,.25],'garden')};
  const extra=s.sat;
  s.sat=true;save();
  dialog(extra?[['奶奶','听，梨子掉了一颗。'],['格蕾丝','我们等下一颗？']]:
    [['格蕾丝','明天我们还开店吗？'],['奶奶','你不是已经会做了吗？'],['格蕾丝','可我不会在纸袋上打结。'],
    ['奶奶',s.keeps.includes('ribbon')?'拿你的蓝带子来。看，左边压住右边。':'手伸出来。绕过这根指头，再拉回来。']],
    ()=>ask('长椅','有一小片光，慢慢从她的袖子爬到我手上。',[
      ['再听一段曲子',()=>{playNotes(H.notes(s));hint('风吹动了头顶的玻璃。按 E 起身。',5);
        buttons=[];ui.replaceChildren();mode='listening';nextLine=leaveSeat;cancel=leaveSeat;
        ui.className='';const b=document.createElement('button');b.className='chip';b.style.cssText='position:absolute;bottom:7%';b.textContent='起身　E';b.onclick=leaveSeat;ui.append(b)}],
      ['从长椅上起来',leaveSeat]],leaveSeat));
}
function goHome(){
  travel('ending',[0,2.36],'home',()=>dialog([
    ['','我在沙发旁边醒来。爸爸正在给一张旧照片抹平折角。'],
    ['爸爸',s.route==='garden'?'你在梦里一直伸着左手。':'你刚才喊我了。我听见了。'],
    ['格蕾丝',s.route==='garden'?'我在学打蝴蝶结。':'爸爸，七路车要坐到哪儿才回家？']
  ]));
}
function respond(){
  ask('门的那边','我听见他也在喘气。',[
    ['喊爸爸，跟他回去',()=>{s.route='station';dialog([
      ['格蕾丝','爸，我在这儿。'],['爸爸','我也在。我走慢一点，你等等我，好不好？']
    ],()=>travel('station',[0,2.5],'station',()=>dialog([
      ['','我推开门，踩进一洼雨水里。街对面的电影院刚刚散场。','thunder'],
      ['爸爸','那年我就站在这儿。七路车是最后一班。'],
      ['格蕾丝','先买票。今天换我带你回去。']
    ])))}],
    ['回到钢琴边找奶奶',()=>{resume();pursuit.time=-1.8;pursuit.cool=0;pursuit.aim=null}]
  ]);
}
function door(i,a){
  if(s.phase==='storm'){
    if(i===0)return travel('bedroom',[3.35,-2.29]);
    if(i===2)return dialog([['','门缝里塞着一张纸条。'],['格蕾丝','“给她留一盏灯。”']],resume,a);
    return dialog([['格蕾丝','一。'],['','我数了十五下心跳。','tick'],['格蕾丝','二。'],['妈妈','她最后几天，连我的名字也记不住了。'],['爸爸','可是每晚都要我替她敲两下墙。'],['妈妈','明天把那个盒子也带去吧。她一直握着。'],['爸爸','先别上发条。孩子睡着了。']],
      ()=>travel('cemetery',[.4,2.5],'grave',()=>dialog([['','第二天，雨一直下到葬礼结束。','thunder']])),a);
  }
  const room=H.rooms(s)[i],j=H.roomIndex(room),enter=()=>travel(room,[3.35,-2.32]);
  if(s.phase!=='lost')return enter();
  s.memory[i]=true;save();
  if(s.echoes.length===3)return enter();
  ask('门上的划痕',H.hints[j],[['推开门',enter],['记住声音，去听别的门',resume]]);
  playNotes(H.notes({echoes:[j]}));
}
function collect(i,a){
  const lines=[
    [['','钟摆动了一下。两只指针都挤在十二点。'],['奶奶','你数一，我数二。等雷走过去了，就轮到你给我讲故事。']],
    [['格蕾丝','我能打蛋了，你不用帮我。'],['奶奶','我扶碗。你上次可是把它打到地上去了。']],
    [['','纸上写着“雨天，鞋要放远一点”。下面一行被涂掉，又写了一遍。'],['爸爸','“明天我早点回来，陪她走一圈。”']]
  ];
  if(s.phase!=='lost')return dialog([
    [['格蕾丝','奶奶说这钟快了五分钟。可她一直不肯把它拨回去。']],
    [['格蕾丝','碗底还黏着一点糖。']],
    [['','好几页上都写着同一件事。“下班买梨。”']]
  ][i],resume,a);
  if(s.echoes.includes(i))return hint('这段旋律已经收在八音盒里。');
  if(!pad)return hint('没有回应。回钟廊听听别的门。');
  if(!charged())return hint(holding()?'现在，轮到我去蓝色的 3 号盘了。':'还差一个人。让六秒前的我留在圆盘上，再回来试试。',4);
  s.echoes.push(i);s.turns++;s.memory=[];score.sfx('correct');
  const pair=H.notes({echoes:[i]});
  dialog(lines[i],()=>{
    travel(s.room,here(),s.phase,()=>{
      playNotes(pair);
      hint('收进旋律　'+pair.map(v=>v+1).join('　')+'　·　'+(s.echoes.length===3?'去钟廊另一头的起居室':'钟廊里的门换了位置'),4);
    });
  },a);
}
function use(a){
  if(!a||mode!=='play'||dist(here(),[a.x,a.z])>a.r+.03)return;
  stop();action=clock+.45;
  if(a.id.startsWith('door'))return door(+a.id[4],a);
  if(a.id.startsWith('cue'))return collect(+a.id[3],a);
  if(a.id==='pose')return;
  const actions=chapterActions(s,{dialog,ask,hint,save,retain,resume,travel,here,show,goHome,shutter,easy,ui,nightLight});
  if(Object.hasOwn(actions,a.id))return actions[a.id](a);
  switch(a.id){
    case 'start':
      if(replay?.recording)replay=null;
      return record();
    case 'pad':return record();
    case 'answer':
      if(!replay?.ghost)return hint('先把从 1 到 2 的路录下来。');
      replay.answered=true;score.note(3);return hint('接住了！去碰那件熟悉的东西。',2);
    case 'pear':case 'boots':
      retain(a.id);s.photos.push(a.id);stage.hidePrint(a.id);
      pursuit.time=-.5;pursuit.refresh=0;stage.dad.speed=0;
      resume();save();
      return hint(s.photos.length===2?'他伸出了手。趁他停下来，去找琴上的八音盒。':'爸爸看见了相片。他停住了。',2.2);
    case 'back':{
      const x=s.phase==='storm'?-3.35:[-3.35,0,3.35][H.rooms(s).indexOf(s.room)];
      return travel('hall',[x,-1.93]);
    }
    case 'bear':
      if(!s.keeps.includes('button')){retain('button');save();return dialog([['格蕾丝','爷爷给的第一笔生意。两块饼干，一颗扣子。']],resume,a)}
      return hint('熊先生的口袋空了。');
    case 'letter':
      retain('paper');save();return dialog([['格蕾丝','奶奶给我画了条回家的路。画着画着，就把我画到爸爸脚背上去了。']],resume,a);
    case 'frame':return dialog([['格蕾丝','那年夏天，爸爸的头发还没有白。']],resume,a);
    case 'ribbon':
      retain('ribbon');save();resume();return hint('蓝丝带收进了口袋。');
    case 'grave':
      s.read=true;save();return dialog([['','ELEANOR　VANCE'],['格蕾丝','“埃莉诺·万斯。”'],['格蕾丝','他们把你的名字写得好大。']],resume,a);
    case 'dad':
      if(!s.read)return hint('爸爸一直在看那束白花。');
      retain('photo');return dialog([['爸爸','这张，奶奶说要给你。'],['格蕾丝','照片的角怎么折了？']],
        ()=>travel('parlour',[.18,2.2],'flash',()=>dialog([['','我记得它掉在地上的那一晚。']])),a);
    case 'ask':
      s.asked=true;save();return dialog([['奶奶','你看见我妈妈了吗？她说了，放学来接我的。'],['格蕾丝','可是……外面下着雨呀。'],['奶奶','那她就更得来了。']],resume,a);
    case 'mother':return dialog([['妈妈','格蕾丝，站到我这边来。']],resume,a);
    case 'shut':
      if(!s.asked)return hint('奶奶在找谁？');
      return dialog([['爸爸','妈！我说了多少遍，别开那扇门！','thunder'],['','门砰地合上。照片落地，折起了一个角。','catch'],['妈妈','小声点。你吓着她们了。']],
        ()=>travel('cemetery',[.35,.37],'grave',()=>{
          retain('key');dialog([['爸爸','我那时候……怕她在台阶上摔倒。'],['爸爸','她给你留了这把发条。这个盒子，只让你碰。']],
            ()=>travel('bedroom',[-.35,.67],'wind'));
        }),a);
    case 'wind':s.pos=here();save();return instrument(false);
    case 'gran':
      if(s.met)return hint('“替你爸爸留一块大的。”');
      s.met=true;save();return dialog([['奶奶','今天只剩这一张面皮了。五个模子，一个也不能少。'],
        ['格蕾丝','马蹄也要？'],['奶奶','那是咱们的招牌呀，老板。']],resume,a);
    case 'bake':return s.met?bake():hint('听听奶奶今天想做什么。');
    case 'tin':return dialog([['','铁皮盒里空空的。盖子背面刻了一行字。'],['奶奶','“偷偷拿第二块的人，记得盖好。”']],resume,a);
    case 'shelf':retain('card');save();return dialog([['','电影开场前五分钟。票根连在一起，谁都没有撕过。']],resume,a);
    case 'deliver':
      return dialog([['爸爸',s.mark==='moon'?'月亮少一半。谁先尝了？':'给我的？这只角正好能拿。'],
        ['格蕾丝','快点吃。奶奶说再等就凉了。'],['爸爸','让我把这页写完。就这一页。'],['','纸张翻过去的声音，持续得太久了。','page']],
        ()=>travel('hall',[3.28,-1.76],'lost',()=>dialog([
          ['格蕾丝','刚才中间那扇门，明明通向厨房……'],['','八音盒里少了三小段。把耳朵贴上去，每扇门都会漏出一点声音。','turn']
        ])),a);
    case 'final':save('crossroads');return travel('parlour',[.23,2.56]);
    case 'relic':if(s.photos.length<2)return hint('盒盖上留着两处空白。得先捡回地上的照片。');s.pos=here();save();return instrument(true);
    case 'call':return respond();
    case 'bench':case 'sofa':s.pos=here();return takeSeat();
    case 'again':playNotes(H.notes(s));return hint('玻璃也跟着轻轻地响。');
    case 'leave':
      if(!s.sat)return hint('奶奶给我留了半张长椅。');
      return ask('门外有盏灯','奶奶坐在树下，朝我扬了扬手。',[
        ['回头叫她一声',()=>{s.returned=true;save();dialog([['格蕾丝','一！'],['奶奶','二！'],['格蕾丝','明天的第一块，给你留着。']])}],
        ['推开门，回家',goHome]
      ]);
  }
}
// The echo is recorded in world space. Walking time pauses with the simulation.
function snapshot(){
  const [x,z]=here();return {x,z,rot:avatar().rotation.y,speed:stage.hero.speed};
}
function record(){
  if(!pad&&!pursuit)return;
  if(pursuit){
    if(pursuit.cool>0)return hint('发条还在回转。',1);
    pursuit.aim=here();pursuit.cool=6;pursuit.refresh=0;
    score.sfx('turn');playNotes([0,1]);return hint('脚步声留在了这里。快走。',1.8);
  }
  if(replay?.recording)return rewind();
  if(circuit.first&&dist(here(),circuit.first)>.64)return hint('站上金色 1 号盘再开始录制。');
  replay={recording:true,t:0,frames:[{...snapshot(),t:0}],index:0};
  score.sfx('turn');hint('正在记录。走到最后一个金色圆盘，再按 Q。',2.7);
}
function rewind(){
  if(!replay)return;
  const r=replay;
  if(r.recording)r.frames.push({...snapshot(),t:r.t,speed:0});
  const first=r.frames[0];
  r.recording=false;r.duration=r.frames.at(-1).t;r.t=0;r.index=0;r.ghost=first;r.answered=false;r.glowed=false;
  stop();avatar().position.set(first.x,0,first.z);avatar().rotation.y=first.rot;
  score.sfx('whisper');hint('回声会在最后的位置停留。',1.65);
}
function holding(){return !!(pad&&replay?.ghost&&dist([replay.ghost.x,replay.ghost.z],pad)<.625)}
function charged(){return holding()&&(!circuit.answer||replay.answered)}
function updateEcho(dt){
  const r=replay;
  if(!r)return;
  r.t+=dt;
  if(r.recording){
    if(r.t-r.frames.at(-1).t>.04)r.frames.push({...snapshot(),t:r.t});
    if(r.t>=6)rewind();
  }else{
    while(r.index+1<r.frames.length&&r.frames[r.index+1].t<=r.t)r.index++;
    r.ghost=r.t<r.duration+(easy?30:7)?r.frames[r.index]:null;
    if(r.ghost&&circuit.answer&&!r.answered&&dist(here(),circuit.answer)<.605){
      r.answered=true;score.note(3);
    }
    if(r.ghost&&charged()&&!r.glowed){r.glowed=true;score.sfx('correct')}
  }
}
function chase(dt){
  const p=pursuit,dad=stage.dad,xyz=dad.root.position;
  p.time+=dt;p.refresh-=dt;p.cool-=dt;
  const target=here(),from=[xyz.x,xyz.z],distance=dist(from,target);
  const playerHidden=pressed.has('KeyC')&&!H.clear(stage.blocks,...from,...target,.075);
  const decoy=p.cool>2.4&&p.aim;
  if(p.time<1.42||playerHidden&&!decoy){dad.speed=0;p.panic=0;$('panic').style.opacity=0;return}
  const goal=decoy||target;
  if(p.refresh<=0){p.route=H.path(stage.blocks,...from,...goal,.196);p.refresh=.36}
  const to=p.route[0];
  dad.speed=0;
  if(to){
    const d=dist(from,to),rate=(easy?.66:1.36)*(decoy?1.51:1)*(1-s.photos.length*.16);
    if(d<.04)p.route.shift();
    else{
      const step=min(1,rate*dt/d);
      xyz.x+=(to[0]-xyz.x)*step;xyz.z+=(to[1]-xyz.z)*step;
      dad.root.rotation.y=atan2(to[0]-from[0],to[1]-from[1]);dad.speed=rate;
    }
  }
  p.panic=max(0,1-distance/4);$('panic').style.opacity=p.panic;
  if(distance<.65&&!decoy&&!playerHidden){
    s.missed++;score.sfx('catch');
    ask('脚步停下来了','“格蕾丝？是我。”',[
      ['先听爸爸说完',respond],
      ['再试一次',()=>travel('parlour',[.23,2.56])],
      ['放慢脚步再试',()=>{easy=true;travel('parlour',[.23,2.56])}]
    ],()=>travel('parlour',[.23,2.56]));
  }
}

function walkTo(a){
  if(mode!=='play')return;
  if(dist(here(),[a.x,a.z])<=a.r)return use(a);
  destination=a;path=H.path(stage.blocks,...here(),a.x,a.z);
}
function move(dt){
  const key=(k,l)=>Number(pressed.has(k)||pressed.has(l));
  const g=avatar(),p=g.position;
  let x=key('KeyD','ArrowRight')-key('KeyA','ArrowLeft'),z=key('KeyS','ArrowDown')-key('KeyW','ArrowUp');
  const length=hypot(x,z);
  const crouch=pressed.has('KeyC'),carry=s.phase==='deliver';
  const speed=carry?1.95:crouch?1.32:key('ShiftLeft','ShiftRight')?3.85:2.35;
  const was=here();
  if(length){
    path=[];destination=null;
    const a=stage.yaw;
    const dx=(x*cos(a)+z*sin(a))*speed*dt/length,dz=(z*cos(a)-x*sin(a))*speed*dt/length;
    if(H.free(stage.blocks,p.x+dx,p.z))p.x+=dx;
    if(H.free(stage.blocks,p.x,p.z+dz))p.z+=dz;
  }else if(path.length){
    const [tx,tz]=path[0],d=hypot(tx-p.x,tz-p.z),k=min(1,dt*speed/max(d,.0001));
    const nx=p.x+(tx-p.x)*k,nz=p.z+(tz-p.z)*k;
    if(H.free(stage.blocks,nx,nz)){p.x=nx;p.z=nz;if(k===1)path.shift()}
    else{path=[];destination=null}
  }
  const moved=dist(was,here());
  stage.hero.speed=dt?moved/dt:0;
  stage.hero.pose=carry?'carry':crouch?'crouch':clock<action?'reach':'idle';
  if(moved>.0001){
    dirty=true;const a=atan2(p.x-was[0],p.z-was[1])-g.rotation.y;
    g.rotation.y+=atan2(sin(a),cos(a))*(1-Math.exp(-dt*20));footstep+=moved;
    if(footstep>.58){footstep=0;score.sfx(speed>3?'run':'step')}
  }
  if(destination&&(dist(here(),[destination.x,destination.z])<=destination.r*.84||!path.length)){
    const a=destination;destination=null;path=[];use(a);
  }
  if(dirty&&clock>saveAt&&mode==='play'){saveAt=clock+3;save()}
}
function status(){
  const pos=here();let near=null,best=Infinity;
  for(const a of anchors){
    const [px,py]=stage.project(a.x,a.y,a.z+.05);
    a.el.style.transform='translate('+Math.round(px-24)+'px,'+Math.round(py-24)+'px)';
    const d=dist(pos,[a.x,a.z]);
    if(d<=a.r&&d<best){near=a;best=d}
  }
  if(near!==nearby){
    nearby?.el.classList.remove('near');nearby=near;
    const prompt=$('prompt');prompt.hidden=!near;
    if(near){
      near.el.classList.add('near');
      prompt.innerHTML='<button><kbd>E</kbd> '+near.name+'</button>';
      prompt.firstChild.onclick=()=>use(near);
    }
  }
  if(s.phase!=='lost')return;
  const r=replay,bar=$('bar');
  let label='已找回　'+s.echoes.length+' / 3',fill=null;
  if(pad){
    if(r?.recording){label='录制中　再按 Q 回放';fill=(6-r.t)/6}
    else if(r?.ghost){label=charged()?'圆盘亮了　触摸'+H.symbols[H.roomIndex(s.room)]:
        circuit.answer&&!r.answered?'走上蓝色 3 号盘':r.t>r.duration?'没踩稳，按 Q 重新录制':'等待回声踩上圆盘';fill=min(1,1+(r.duration-r.t)/(easy?30:7))}
    else label=r?'R 重播　·　Q 重新录制':circuit.first?'从 1 录到 2'+(circuit.answer?'　回放时踩 3':''):'圆盘需要两个人';
  }
  if(pursuit){
    label='照片 '+s.photos.length+' / 2　'+(pursuit.cool>2.4?'脚步声正在引开他':pursuit.cool>0?'发条回转中':'Q　留下脚步声');
    if(pursuit.cool>0)fill=1-pursuit.cool/6;
  }
  if(bar.dataset.label!==label){
    bar.dataset.label=label;bar.innerHTML='<div class="info">'+label+'<progress max="1"></progress></div>';
  }
  const progress=bar.querySelector('progress');
  if(progress){progress.hidden=fill===null;progress.value=max(0,fill||0)}
}
function handle(k){
  if(activities.includes(mode)||mode==='fade')return;
  if(mode==='music'){
    if(k==='Escape')$('away').click();
    if(k==='KeyR')$('listen').click();
    if(/^(Numpad|Digit)[1-6]$/.test(k))melody.play(Number(k.at(-1))-1);
    return;
  }
  if(mode!=='play'){
    if((k==='Escape'||k==='KeyI'&&mode==='bag'||k==='KeyM'&&mode==='plan')&&cancel)return cancel();
    if(confirmKeys.includes(k)){
      if(nextLine)return nextLine();
      if(buttons.length){score.sfx('tick');buttons[chosen].run()}
    }else if(['KeyW','KeyA','ArrowUp','ArrowLeft'].includes(k))choose(chosen-1);
    else if(['KeyS','KeyD','ArrowDown','ArrowRight'].includes(k))choose(chosen+1);
    return;
  }
  if(k==='Escape')return pause();
  if(k==='KeyI')return inventory();
  if(k==='KeyM')return map();
  if(k==='KeyQ')return record();
  if(k==='KeyR')return rewind();
  if(confirmKeys.includes(k)&&nearby)return use(nearby);
}
window.addEventListener('keydown',ev=>{
  if(ev.metaKey||ev.ctrlKey||ev.altKey||activities.includes(mode))return;
  if(/^Arrow/.test(ev.code)||confirmKeys.includes(ev.code))ev.preventDefault();
  if(ev.repeat)return;
  score.unlock();pressed.add(ev.code);handle(ev.code);
});
window.addEventListener('keyup',ev=>pressed.delete(ev.code));
window.addEventListener('blur',()=>{pressed.clear();drag=null;if(mode==='play')pause()});
window.addEventListener('pagehide',()=>{if(mode==='play')save()});
document.addEventListener('pointerdown',()=>score.unlock(),{capture:true});
world.addEventListener('contextmenu',e=>e.preventDefault());
world.addEventListener('pointerdown',e=>{
  const x=e.clientX,y=e.clientY;
  if(mode==='music'){
    const note=stage.click(x,y,true);
    if(note!==null&&note<6)melody.play(note);return;
  }
  if(mode!=='play')return;
  if(e.button===2){drag=x;world.setPointerCapture(e.pointerId);return}
  const point=stage.click(x,y);
  if(point){destination=null;path=H.path(stage.blocks,...here(),...point)}
});
world.addEventListener('pointermove',e=>{if(drag!==null&&mode==='play'){stage.pan((e.clientX-drag)*.004,0);drag=e.clientX}});
world.addEventListener('lostpointercapture',()=>drag=null);
world.addEventListener('pointerup',()=>drag=null);
world.addEventListener('wheel',e=>{if(mode==='play')stage.pan(0,e.deltaY*.0006)});
function frame(ms){
  requestAnimationFrame(frame);
  const live=['play','music','dialogue','listening','title','pose','knock'].includes(mode);
  if(document.hidden||(!live&&painted===sequence&&!toastUntil))return;
  const limit=mode==='play'?60:mode==='title'?24:30;
  if(ms-lastTime<1000/limit-.75&&painted===sequence)return;
  const dt=min(.05,(ms-lastTime)/1000);lastTime=ms;
  if(mode!=='pause')clock+=dt;
  if(toastUntil&&clock>toastUntil)silence();
  if(mode==='play'){
    if(pressed.has('BracketLeft')||pressed.has('BracketRight'))stage.pan((pressed.has('BracketLeft')?-1:1)*dt,0);
    move(dt);
    if(mode==='play'&&pad)updateEcho(dt);
    if(mode==='play'&&pursuit)chase(dt);
    if(mode==='play'&&selfTimer)tickCamera(dt);
  }
  if(live||painted!==sequence)stage.render(clock,dt,replay?.ghost,charged(),pursuit?.panic);
  painted=sequence;
  if(mode==='play')status();
}
score.mute(muted);title();requestAnimationFrame(frame);
})();
