// Story state and spatial contracts. Coordinates are metres, with +Z towards the audience.
(function (global) {
  'use strict';
  const names = {bedroom:'阁楼卧室',hall:'钟廊',cemetery:'万斯家墓园',parlour:'起居室',
    kitchen:'烘焙间',study:'爸爸的书房',glasshouse:'梨树花房',ending:'起居室',shop:'万斯烘焙店',station:'影院站'};
  const acts = ['夜里有人在数数','一张折角的照片','留给爸爸的那一块','门的另一面','七路末班车','梨树下的约定','借一张照片','今天也营业'];
  function initial() {
    return {version:1, phase:'storm', room:'bedroom', pos:[-1.6,.85], keeps:[], echoes:[], missed:0,
      mark:'', bake:null, memory:[], photos:[], returned:false, turns:0};
  }
  const phases = ['storm','grave','flash','wind','bake','shop','deliver','lost','station','garden','home','morning'];
  const symbols = ['钟摆','茶匙','纸页'];
  const hints = ['木钟走了两步，停了一下。','一把茶匙敲在蓝边的碗上。','哗啦。有人翻过了一页。'];
  function act(s) {return [0,1,1,1,2,2,2,3,4,5,6,7][phases.indexOf(s.phase)]}
  function order(s) {return s.mark==='moon'?[2,0,1]:[1,2,0]}
  function notes(s) {
    const score = [[0,1],[4,2],[5,3]];
    return s.echoes.flatMap(i=>score[i]);
  }
  function objective(s) {
    switch(s.phase) {
      case 'storm': return s.room==='bedroom'?(s.knocked?'去钟廊找奶奶':'靠近床头的灯，听听隔壁'):'听听奶奶门后的声音';
      case 'grave': return !s.read?'找到白花边的墓碑':'走到爸爸身边';
      case 'flash': return s.asked?'赶到门边':'听听奶奶在等谁';
      case 'wind': return '试试爸爸交给你的发条';
      case 'bake': return s.met?'把五块饼干排进同一张面皮':'去看看炉火边的奶奶';
      case 'shop': return s.served?'从店门回去，把留好的那块送给爸爸':'在左边的柜台接下今天的订单';
      case 'station': return !s.fare?'到售票机前买两张回家的票':!s.powered?'接通站牌里的两段轨道':'和爸爸一起上车';
      case 'morning': return !s.open?'翻过店门的牌子':!s.parcel?'去左手边，包好今天的第一袋':'在收银台架好相机，拍张全家福';
      case 'deliver': return s.room==='study'?'把蓝边盘子递给爸爸':'经过钟廊，送饼干到书房';
      case 'lost': {
        if(s.room==='parlour')return (s.photos?.length||0)<2?'捡回两张照片，或在门边喊爸爸':'去钢琴边，弹响八音盒';
        if(s.echoes.includes(roomIndex(s.room)))return '这一段找到了，回钟廊去';
        if(s.echoes.length===3)return s.room==='hall'?'回到起居室，找到八音盒':'回钟廊去';
        const i=order(s)[s.echoes.length];
        if(s.room==='hall')return '听门 · 找到'+symbols[i]+'的声音';
        return roomIndex(s.room)===i?'找到声音的来处 · '+symbols[i]:'这扇门通向了别处，回钟廊再听';
      }
      case 'garden': return !s.bloom?'接好水管，给梨树浇水':s.sat?'可以再陪奶奶一会儿，也可以走出花房':'坐到梨树下的长椅上';
      case 'home': return '跟爸爸一起看照片';
    }
  }
  function rooms(s) {
    const list=['bedroom','kitchen','study'];
    if(s.phase==='lost') {
      const shift = (s.turns*2 + (s.mark==='moon'?1:2))%3;
      return list.slice(shift).concat(list.slice(0,shift));
    }
    return list;
  }
  function roomIndex(room){return ['bedroom','kitchen','study'].indexOf(room)}
  // Visible anchors also own the interaction points. Every position has a walkable approach.
  function targets(s) {
    const list=[];
    const add=(id,name,x,y,z,r=1.5,primary=false)=>list.push({id,name,x,y,z,r,primary});
    const lost=s.phase==='lost', want=order(s)[s.echoes.length];
    const cue=(i,label,x,y,z)=>add('cue'+i,label,x,y,z,1.74,lost&&want===i);
    const back=()=>add('back','走进钟廊',3.35,1.3,-3.38,1.62,true);
    switch(s.room) {
      case 'bedroom':
        if(s.phase==='storm'&&!s.knocked)add('light','床头灯的暗号',-2.09,1.33,-1.14,1.34,true);
        else if(s.phase!=='wind')back();
        if(s.phase==='wind')add('wind','拧动八音盒',.2,1.17,-2.25,1.64,true);
        else add('letter','桌上的铅笔画',.25,.97,-2.36,1.62);
        cue(0,'停住的钟摆',-1.9,1.62,-3);
        add('bear','小熊的口袋',-3.45,1.06,-.32,1.94);
        break;
      case 'hall':
        rooms(s).forEach((room,i)=>{
          const x=[-3.35,0,3.35][i];
          const label=s.phase==='storm'?['回卧室','奶奶的房门','书房'][i]:lost?'贴近门板':names[room];
          add('door'+i,label,x,1.52,-3.45,1.6,lost?false:s.phase==='storm'?i===1:i===2);
        });
        if(lost&&s.echoes.length===3)add('final','去起居室',0,.68,2.88,1.55,true);
        else add('frame','歪掉的相框',-4.02,1,.32,1.5);
        break;
      case 'cemetery':
        add('grave','擦去石头上的雨水',-1.5,1,-1.35,1.55,!s.read);
        add('dad','牵爸爸的手',0,1.57,-.85,1.38,s.read);
        if(!s.keeps.includes('ribbon'))add('ribbon','拾起蓝丝带',2.45,.94,1.48,1.32);
        break;
      case 'kitchen':
        if(!lost)add('gran','和奶奶说话',-2.48,1.62,-.56,1.45,!s.met);
        if(s.phase==='bake')add('bake','拿起饼干模具',-.24,1,.26,1.72,s.met);
        else cue(1,'蓝边的搅拌碗',-.24,1,.26);
        add('tin','翻开铁皮盒',-1.42,1.19,-2.94,1.61);
        back();
        break;
      case 'study':
        if(!lost)add('deliver','递给爸爸',1.12,1.6,-1.32,1.56,true);
        cue(2,'书桌上的记事本',-1,.99,-1.36);
        add('shelf','旧书里夹着什么',-3.76,1.46,-3.06,1.6);
        back();
        break;
      case 'parlour':
        if(s.phase==='flash'){
          add('ask','奶奶在看谁',-.92,1.6,-.32,1.54,!s.asked);
          add('shut','门外的雨声',3.35,1.52,-3.4,1.6,!!s.asked);
          add('mother','扯一扯妈妈的袖口',-3.17,1.6,1.38,1.48);
        }else{
          if(!s.photos?.includes('boots'))add('boots','雨里的小靴子',2.84,.16,.18,1.07,true);
          if(!s.photos?.includes('pear'))add('pear','梨树下的长椅',-3.02,.16,1.46,1.07,true);
          add('relic','弹出完整的旋律',-3.42,1.52,-2.76,1.61,s.photos?.length===2);
          add('call','隔着门喊爸爸',3.35,1.42,-3.4,1.6);
        }
        break;
      case 'shop': {
        const morning=s.phase==='morning';
        add('sign',morning?(s.open?'今天的营业时间':'翻转营业牌'):'带饼干回家',0,2.14,-3,1.52,morning?!s.open:s.served);
        add('wrap',morning?'扎好纸袋':'接下订单',-3.2,1.17,.05,1.47,morning?s.open&&!s.parcel:!s.served);
        add('till',morning?'架起照相机':'打开收银机',morning?3.9:3.2,1.17,morning?-.62:.05,1.47,morning&&s.parcel);
        add('partner',morning?'妈妈的围裙':'奶奶的零钱袋',-1.4,2.04,-1,1.22);
        if(morning)add('partnerDad','爸爸在找什么',1.38,2.06,-1,1.22);
        break;
      }
      case 'station':
        add('machine',s.fare?'看看票根':'买两张票',-3.45,1.17,.1,1.54,!s.fare);
        add('tracks',s.powered?'线路图':'站牌下的扳手',3.2,1.45,-.6,1.52,s.fare&&!s.powered);
        add('tram','登上七路电车',0,1.4,-2.35,1.58,s.powered);
        add('wait','听爸爸说完',1.6,2.06,.36,1.37);
        break;
      case 'glasshouse':
        add('water',s.bloom?'去看看新芽':'转动水阀',-3.7,.69,-.48,1.45,!s.bloom);
        add('bench',s.sat?'再坐一会儿':'挨着奶奶坐下',-.68,.92,-.95,1.67,s.bloom&&!s.sat);
        add('again','再听一遍',1.35,1.04,-.91,1.45);
        add('leave','推开花房的门',3.2,1.36,-3.28,1.74,!!s.sat);
        break;
      case 'ending':add('sofa','把照片递过去',-.3,1.2,-.75,1.78,true);break;
    }
    return list;
  }
  // In the later rooms the recorded walk must connect both gold plates.
  function circuit(s){
    const index=roomIndex(s.room);
    if(index<0||s.phase!=='lost'||order(s)[s.echoes.length]!==index)return null;
    const hold=[[-3.18,1.9],[2.65,1.82],[2.72,1.84]][index];
    const first=[[1.97,.55],[-2.61,1.56],[-2.87,.12]][index];
    const answer=[[-.87,-.42],[.15,2.3],[.15,-.13]][index];
    return {hold,first:s.echoes.length>0?first:null,answer:s.echoes.length>1?answer:null};
  }
  const limit=4.78, depth=3.39;
  function free(blocks,x,z,r=.205){
    if(Math.abs(x)>limit||Math.abs(z)>depth)return false;
    return !blocks.some(([a,b,w,d])=>Math.hypot(Math.max(0,Math.abs(a-x)-w/2),Math.max(0,Math.abs(b-z)-d/2))<r);
  }
  function clear(blocks,x,z,tx,tz,r=.205){
    const n=Math.ceil(Math.hypot(tx-x,tz-z)/.015);
    for(let i=1;i<=n;i++)if(!free(blocks,x+(tx-x)*i/n,z+(tz-z)*i/n,r))return false;
    return true;
  }
  // A flood from the player's actual position also resolves clicks inside solid furniture.
  function path(blocks,x,z,tx,tz,r=.205){
    if(clear(blocks,x,z,tx,tz,r))return [[tx,tz]];
    const size=.17, W=57, H=41;
    const key=(a,b)=>Math.round(a/size+28)+Math.round(b/size+20)*W;
    const point=i=>[(i%W-28)*size,(Math.floor(i/W)-20)*size];
    const start=key(x,z), prev=new Int32Array(W*H).fill(-1), queue=[start];
    prev[start]=start;
    let best=start, dist=Infinity;
    for(let i=0;i<queue.length;i++){
      const p=queue[i], [a,b]=point(p), d=(a-tx)**2+(b-tz)**2;
      if(d<dist){dist=d;best=p;if(d<.008)break}
      for(const k of [1,-1,W,-W]){
        const next=p+k;
        if(prev[next]!==-1||Math.abs(p%W-next%W)>1)continue;
        const [nx,nz]=point(next);
        if(free(blocks,nx,nz,r)){prev[next]=p;queue.push(next)}
      }
    }
    const points=[];
    for(let p=best;p!==start;p=prev[p])points.push(point(p));
    const route=[];
    for(let i=0;i<points.length;){
      if(i===points.length-1||clear(blocks,x,z,...points[i],r)){
        [x,z]=points[i];route.push(points[i]);points.length=i;
        i=0;
      }else i++;
    }
    return route;
  }
  global.House={circuit,initial,names,phases,symbols,hints,act,acts,order,notes,rooms,objective,roomIndex,targets,free,clear,path};
})(globalThis);
