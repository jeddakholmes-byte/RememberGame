// Build a local browser walkthrough. It uses a separate save namespace and the real renderer.
'use strict';
const fs=require('node:fs'), path=require('node:path');
const read=file=>fs.readFileSync(path.join(__dirname,file),'utf8');
const runner=async()=>{
  const log=document.createElement('div');
  log.style.cssText='position:absolute;bottom:0;left:0;color:#fff;background:#073035;z-index:30;padding:5px;font:13px monospace';
  document.body.append(log);
  const report=text=>{log.textContent=text;document.title=text};
  const sleep=t=>new Promise(r=>setTimeout(r,t));
  const until=async(fn,msg)=>{
    const start=Date.now();
    while(!fn()){
      if(Date.now()-start>12000)throw Error(msg+' ('+mode+' / '+s.phase+' / '+s.room+')');
      await sleep(45);
    }
  };
  const key=k=>{
    const code=k.length===1?(isNaN(+k)?'Key':'Digit')+k.toUpperCase():k;
    for(const event of ['keydown','keyup'])window.dispatchEvent(new KeyboardEvent(event,{code,key:k,bubbles:true,cancelable:true}));
  };
  const waitMode=v=>until(()=>mode===v,'expected '+v);
  const click=async(id,expected)=>{
    await waitMode('play');
    report('Checking '+s.room+' / '+s.phase+' / '+id);
    const a=anchors.find(a=>a.id===id);
    if(!a)throw Error('missing '+id);
    a.el.click();
    if(expected==='walk')await until(()=>!destination&&!path.length,'stalled walking to '+id);
    else if(expected==='change')await until(()=>mode!=='play','interaction '+id);
    else await waitMode(expected);
  };
  const dialog=async(v='play')=>{
    await waitMode('dialogue');
    while(mode==='dialogue'){key('e');await sleep(76)}
    await waitMode(v);
  };
  const advance=async(id,v='play')=>{await click(id,'dialogue');await dialog(v)};
  const through=async id=>{await click(id,'change');await waitMode('play')};
  const assert=(yes,what)=>{if(!yes)throw Error(what)};
  async function walk(moon){
    await waitMode('title');await sleep(550);
    buttons.find(b=>b.el.textContent==='新的故事').el.click();
    if(mode==='choice')key('e');
    await dialog();
    key('m');await waitMode('plan');key('m');await waitMode('play');
    await advance('bear');key('i');await waitMode('bag');key('i');await waitMode('play');
    await advance('light','knock');for(const k of 'eeee')key(k);await dialog();
    assert(s.knocked,'bedside signal');
    await through('back');
    await advance('door1','dialogue');await dialog();
    if(!moon)await click('ribbon','walk');
    await advance('grave');await advance('dad','dialogue');await dialog();
    await advance('ask');await advance('shut','dialogue');await dialog();
    await click('wind','music');key('6');for(const k of '124')key(k);await dialog();
    await advance('gran');await click('bake','baking');
    for(const k of 'aeze')key(k);
    key('Escape');await waitMode('play');assert(s.bake.pieces.length===1,'baking save');
    await click('bake','baking');
    for(const k of 'rrawerrrasserddsed dwe'.replaceAll(' ',''))key(k);
    if(moon)key('d');key('e');await dialog();
    assert(s.mark===(moon?'moon':'star'),'icing');
    await advance('till');await click('wrap','counter');
    if(moon){key('1');key('z')}key('1');key('Escape');await waitMode('play');
    assert(s.counter?.moves.length===1,'rack save');
    await click('wrap','counter');for(const k of '2e113qre221q23rre')key(k);await dialog();
    assert(s.served&&s.perfect===!moon&&s.keeps.includes('seal')===!moon,'three orders');
    await advance('sign');await through('door2');
    if(!moon)await advance('shelf');
    await advance('deliver','dialogue');await dialog();
    key('Escape');await waitMode('pause');buttons[2].el.click();
    assert(read('manual')?.phase==='lost','manual save');
    buttons[3].el.click();await waitMode('play');
    for(let n=0;n<3;n++){
      const i=H.order(s)[n],j=H.rooms(s).indexOf(['bedroom','kitchen','study'][i]);
      if(!n){
        await click('door'+((j+1)%3),'choice');key('e');await waitMode('play');
        assert(!pad,'wrong room');await through('back');
      }
      await click('door'+j,'choice');key('e');await waitMode('play');
      if(n===0){
        await click('pad','walk');await until(()=>replay?.recording,'record');await sleep(230);key('q');
      }else{
        await click('start','walk');await until(()=>replay?.recording,'record');
        await click('pad','walk');await until(()=>replay?.ghost,'replay');
        if(n===2)await click('answer','walk');
      }
      await until(charged,'pad charge');
      await advance('cue'+i);assert(s.echoes.length===n+1,'echo');
      await through('back');
    }
    await through('final');
    if(!moon){
      key('q');await click('boots','walk');await click('pear','walk');await click('relic','music');for(const i of H.notes(s))key(String(i+1));
      await dialog();await click('water','switchboard');
      for(const k of 'edqweeassqddqe')key(k);
      assert(s.board.level===1,'garden level two');
      for(const k of 'eewewedqddqaasqdqaseddsqe')key(k);
      await dialog();assert(s.bloom,'flowers');
      await advance('bench','choice');key('s');key('e');await waitMode('play');
      await click('leave','choice');key('e');await dialog();await click('leave','choice');key('s');key('e');
    }else{
      await until(()=>mode==='choice','catch');
      key('s');key('e');await waitMode('play');key('q');await click('call','choice');key('e');await dialog('dialogue');await dialog();
      await advance('machine');await click('tracks','switchboard');
      key('e');key('w');key('Escape');await waitMode('play');
      assert(s.board.theme==='station'&&read('auto').board.cursor===s.board.cursor,'station save');
      key('Escape');buttons.at(-1).el.click();await waitMode('title');key('e');await waitMode('play');
      await click('tracks','switchboard');
      for(const k of 'qdsqseee')key(k);
      assert(s.board.level===1,'station level two');
      for(const k of 'qseedewqwqaesseedqe')key(k);
      await dialog();assert(s.powered,'station power');await advance('wait');
      await click('tram','choice');key('s');key('e');await dialog('dialogue');
    }
    await dialog();await advance('sofa','choice');if(moon)key('s');key('e');await dialog('dialogue');
    await dialog();assert(s.route===(moon?'station':'garden'),'ending');
    await advance('sign');await click('wrap','choice');if(!moon)key('s');key('e');await dialog();
    await click('till','choice');if(moon)key('s');key('e');await waitMode('play');
    assert(selfTimer,'camera timer');
    if(moon){await waitMode('choice');key('e');await waitMode('play')}
    await click('pose','pose');await waitMode('proof');
    if(!moon){
      key('Escape');await waitMode('play');await click('till','choice');key('e');
      await click('pose','pose');await waitMode('proof');
    }
    key('e');await waitMode('credits');key('e');await dialog('end');
    assert(FamilyAlbum.load(saveKey,FamilyAlbum.page(s).id)?.finished,'album entry');
    assert(read('morning')&&read('home')&&read(s.route),'bookmarks');
    report('Passed '+s.route+' / '+s.mark);
    await sleep(410);
    if(!moon){
      key('s');key('e');await waitMode('play');assert(s.room==='hall'&&s.echoes.length===3&&s.photos.length===0,'branch replay');
      key('Escape');buttons.at(-1).el.click();
    }else{
      key('w');key('e');await waitMode('title');
      buttons.find(b=>b.el.textContent==='万斯家的相册').el.click();await waitMode('album');
      key('e');await waitMode('print');key('Escape');await waitMode('album');key('Escape');
      buttons.find(b=>b.el.textContent==='重访章节').el.click();await waitMode('chapters');
      buttons.find(b=>b.el.textContent==='梨树花房').el.click();key('e');await waitMode('play');
      assert(s.phase==='garden'&&!s.bloom,'garden revisit');
      key('Escape');buttons.at(-1).el.click();
    }
  }
  try{
    await walk(false);await walk(true);
    report('PASSED • both routes, orders, four circuits, resume, clock, pursuit retry, retake, album, chapter select');
  }catch(e){report('FAILED '+e.message);console.error(e)}
};
const source=read('game.js').replace('remember.vance.3d.1.','qa.3d.vance.').replace('title();requestAnimationFrame(frame);',
  'for(const slot of ["auto","manual","mute","easy",...bookmarks.map(p=>p[0]),...FamilyAlbum.pages.map(p=>"print."+p.id)])localStorage.removeItem(saveKey+slot);title();requestAnimationFrame(frame);('+runner.toString()+')();');
const file=path.join(__dirname,'walkthrough.tmp.html');
fs.writeFileSync(file,read('index.html').replace('<script src="game.js"></script>',()=>'<script>'+source+'</script>'));
console.log('Open '+file+' in a foreground desktop browser and wait for PASSED or FAILED.');
