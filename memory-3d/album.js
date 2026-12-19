// The roll lives on this device. Only small contact prints go into localStorage.
(() => {
  'use strict';
  const routes={
    garden:['梨树下的第二声','梨树下，谁也没说话'],
    station:['七路车，下一站','坐到终点的人']
  };
  const captions={
    garden:['奶奶在花房里接的那一声，爸爸在家里也接住了。','我翻过照片，找到了奶奶的字。爸爸凑过来，跟我一块儿辨认。'],
    station:['电车钻进了隧道。爸爸又数了一遍，我抢在他前面喊了“二”。','他把票根放在我的手心。两个人挨在一起，连窗上的雾也连成了一片。']
  };
  const route=s=>s.route==='garden'?'garden':'station';
  const entry=s=>route(s)+(s.whisper?0:1);
  const pages=Object.entries(routes).flatMap(([name,list])=>list.map((title,i)=>({
    id:name+i,title,text:captions[name][i],place:name==='garden'?'花房':'车站',reply:i?'照片':'数数'
  })));
  function page(s){return pages.find(x=>x.id===entry(s))}
  function print(source,s){
    if(!source.width||!source.height)return null;
    const paper=document.createElement('canvas');
    paper.width=1420;paper.height=1136;
    const c=paper.getContext('2d');
    c.fillStyle='#f9edce';c.fillRect(0,0,paper.width,paper.height);
    const w=Math.min(source.width,source.height*1.5),h=w/1.5;
    c.drawImage(source,(source.width-w)/2,(source.height-h)/2,w,h,44,44,1332,888);
    c.fillStyle='#cf884513';c.fillRect(44,44,1332,888);
    const g=c.createRadialGradient(710,490,390,710,490,820);
    g.addColorStop(0,'#280d0900');g.addColorStop(1,'#280d094a');c.fillStyle=g;c.fillRect(44,44,1332,888);
    c.strokeStyle='#885b375f';c.lineWidth=2;c.strokeRect(37,37,1346,902);
    c.fillStyle='#543629';c.font='italic 49px Georgia, serif';c.fillText('Vance   &   Family',58,1012);
    c.font='33px "Songti SC", serif';
    c.fillText((s.parcel==='cinema'?'四点去看电影':'重新开张的早晨')+'    ·    '+page(s).title,60,1081);
    c.translate(1232,1037);c.rotate(-.09);c.textAlign='center';c.strokeStyle=c.fillStyle='#963e30';
    c.lineWidth=3;c.strokeRect(-123,-49,246,99);c.strokeRect(-116,-42,232,85);
    c.font='bold 23px Georgia';c.fillText('V A N C E   •   07',0,-8);
    c.font='24px "Songti SC", serif';c.fillText(s.mark==='moon'?'一弯月亮':'歪星星',0,25);
    const small=document.createElement('canvas');
    small.width=500;small.height=400;
    small.getContext('2d').drawImage(paper,0,0,500,400);
    return {full:paper.toDataURL('image/jpeg',.95),thumb:small.toDataURL('image/jpeg',.84)};
  }
  function download(photo){
    if(!photo)return;
    const a=document.createElement('a');
    a.href=photo;a.download='Remember-Me-Vance.jpg';document.body.append(a);a.click();a.remove();
  }
  function load(key,id){
    try{
      const p=JSON.parse(localStorage.getItem(key+'print.'+id));
      if(p?.finished)return {finished:true,url:typeof p.url==='string'&&/^data:image\/jpeg;base64,[\w+/=]+$/.test(p.url)?p.url:null};
    }catch{}
    return null;
  }
  function store(key,s,shot){
    const slot=key+'print.'+entry(s);
    try{localStorage.setItem(slot,JSON.stringify({finished:true,url:shot?.thumb}));return true}
    catch{
      try{localStorage.setItem(slot,'{"finished":true}')}catch{}
      return false;
    }
  }
  window.FamilyAlbum={print,download,load,store,pages,page};
})();
