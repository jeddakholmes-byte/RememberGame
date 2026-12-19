// A single sheet of dough. Cutter positions use the top-left corner of the
// bounding box, so pointer, keyboard and saved moves share the same rules.
(() => {
  'use strict';
  const cutters = [
    ['大星星', '010/111/010', '#b76726', 'M0 -28 8 -8 29 -8 12 6 18 26 0 14 -18 26 -12 6 -29 -8 -8 -8Z'],
    ['小马蹄', '101/111', '#994827', 'M-22 -23Q-37 30 0 30Q37 30 22 -23L10 -20Q20 17 0 17Q-20 17 -10 -20Z'],
    ['短靴', '10/10/11', '#976032', 'M-19 -26H7V3L22 9Q30 12 26 23H-19ZM-22 -28H10V-18H-22Z'],
    ['麦穗', '011/110', '#986223', 'M-20 24 18 -18M-8 10Q-30 1 -17 -14Q-6 -4 -8 10ZM-8 11Q7 6 15 19Q0 28 -8 11ZM5 -5Q-10 -14 0 -25Q10 -17 5 -5ZM7 -6Q15 -18 28 -10Q22 3 7 -6Z'],
    ['方糖', '11/11', '#b05438', 'M0 24Q-38 0 -23 -18Q-13 -28 0 -12Q13 -28 23 -18Q38 0 0 24Z']
  ];
  const hints = [
    '星星左边那只角，刚好能碰到面团左边的中点。',
    '把马蹄倒过来，扣在星星最上面那只角上。',
    '靴子横着躺在左下角。鞋尖朝上，挨着星星。',
    '麦穗竖起来，绕开右边缺的那一格。',
    '方糖藏在右上角。它的左边挨着马蹄。'
  ];
  // One complete packing, also used by the optional tracing-paper hint.
  const answer = [[0,1,0],[0,0,2],[0,3,3],[3,2,1],[3,0,0]];
  const dough = new Set(Array.from({length:25}, (_,i) => i).filter(i => ![14,15,23].includes(i)));
  const clamp = (x, max) => Math.max(0, Math.min(x, max));
  function shape(i, r) {
    let cells = [];
    cutters[i][1].split('/').forEach((row,y) => [...row].forEach((c,x) => {
      if (c === '1') cells.push([x,y]);
    }));
    for (let n=0; n<r; ++n) {
      const bottom = Math.max(...cells.map(c => c[1]));
      cells = cells.map(([x,y]) => [bottom-y,x]);
    }
    const w = 1 + Math.max(...cells.map(c => c[0])), h = 1 + Math.max(...cells.map(c => c[1]));
    const center = ([x,y]) => (2*x+1-w)**2 + (2*y+1-h)**2;
    cells.sort((a,b) => center(a)-center(b));
    return {cells,w,h};
  }
  function tiles({i,x,y,r}) {
    return shape(i,r).cells.map(([a,b]) => (x+a>=0 && x+a<5 ? 5*(y+b)+x+a : -1));
  }
  function fits(p, pieces) {
    const used = new Set(pieces.flatMap(tiles));
    return tiles(p).every(k => dough.has(k) && !used.has(k));
  }
  const target = i => ({i,x:answer[i][0],y:answer[i][1],r:answer[i][2]});
  function misplaced(p) {
    const goal = tiles(target(p.i));
    return tiles(p).some(k => !goal.includes(k));
  }

  // Cancel shared edges, then fillet each turn, including the inside corners.
  function contour(cells) {
    const edges = new Map();
    for (const [x,y] of cells) {
      const v = [[x,y],[x+1,y],[x+1,y+1],[x,y+1]];
      v.forEach((a,i) => {
        const b = v[(i+1)%4];
        if (!edges.delete(b+'>'+a)) edges.set(a+'>'+b, [a,b]);
      });
    }
    const next = new Map([...edges.values()].map(([a,b]) => [a+'',b]));
    let p = edges.values().next().value[0];
    const points = [];
    for (let i=0; i<next.size; ++i) {
      points.push(p.map(n => n*80));
      p = next.get(p+'');
    }
    const blend = (a,b) => a.map((v,i) => v*.77+b[i]*.23).join(' ');
    return points.map((a,i) => {
      const n = points.length;
      return (i?'L':'M') + blend(a,points[(i+n-1)%n])+'Q'+a.join(' ')+' '+blend(a,points[(i+1)%n]);
    }).join('')+'Z';
  }
  function grain(count,w,h) {
    let seed=681;
    const rand=() => ((seed=Math.imul(seed,16807)>>>0)/4294967296);
    let d='';
    for(let k=0;k<count;k++) d+='M'+Math.round(rand()*w)+' '+Math.round(rand()*h)+'h'+(1+rand()*2).toFixed(1);
    return '<path d="'+d+'" stroke="#fff5d6" stroke-width="2" stroke-linecap="round" opacity=".48"/>';
  }
  const prep = contour([...dough].map(k => [k%5,Math.floor(k/5)]));
  const base = `
    <defs>
      <linearGradient id="rbWalnut" x2=".3" y2="1"><stop stop-color="#a35e38"/><stop offset="1" stop-color="#50291e"/></linearGradient>
      <linearGradient id="rbPastry" x2=".35" y2="1"><stop stop-color="#ffe4ac"/><stop offset="1" stop-color="#dfa461"/></linearGradient>
      <linearGradient id="rbBrass" x2=".68" y2="1"><stop stop-color="#fff3cc"/><stop offset=".29" stop-color="#bd752c"/><stop offset=".64" stop-color="#fff0a7"/><stop offset="1" stop-color="#8e4e15"/></linearGradient>
      <pattern id="rbOak" width="511" height="64" patternUnits="userSpaceOnUse">
        <path d="M0 5H511M0 17Q98 24 193 17T380 12L511 17M0 41Q141 30 237 43T511 37M0 52Q176 48 335 54T511 61" stroke="#361a10" stroke-width="1.3" opacity=".31" fill="none"/>
        <path d="M0 7H511M0 24Q108 18 204 27T511 23M0 49Q135 39 249 47T511 40" stroke="#ffd19b" opacity=".19" fill="none"/>
      </pattern>
      <pattern id="rbCrumb" width="72" height="72" patternUnits="userSpaceOnUse">${grain(48,72,72)}<path d="M17 22h3m10 22h2M67 5h2M52 62h4" stroke="#ab692f" stroke-width="2" opacity=".43"/></pattern>
    </defs>
    <rect x="5" y="9" width="490" height="490" rx="32" fill="#351b13"/>
    <rect x="5" y="3" width="490" height="490" rx="32" fill="url(#rbWalnut)" stroke="#b27e51" stroke-width="3"/>
    <rect x="6" y="4" width="488" height="485" rx="32" fill="url(#rbOak)"/>
    <rect x="21" y="19" width="458" height="456" rx="22" fill="none" stroke="#4b2315" stroke-width="6"/>
    <rect x="21" y="21" width="458" height="456" rx="22" fill="none" stroke="#dfa260" stroke-width="1.4"/>
    <g transform="translate(29 31)">${grain(680,438,438)}</g>
    <g transform="translate(50 46)">
      <path d="${prep}" transform="translate(1 5)" fill="#bd733f" stroke="#5c301a" stroke-width="4"/>
      <path d="${prep}" fill="url(#rbPastry)" stroke="#f9dfad" stroke-width="3"/>
      <path d="${prep}" fill="url(#rbCrumb)"/>
      <path d="${[...dough].map(k=>'M'+(k%5*80+4)+' '+(Math.floor(k/5)*80+4)+'h72v72h-72Z').join('')}" fill="none" stroke="#955828" stroke-opacity=".38" stroke-dasharray="2 6" stroke-width="1.7"/>
    </g>`;

  function cookie(p, mode) {
    const {i,r,x,y} = p, {cells} = shape(i,r), [, ,color,icon] = cutters[i];
    const d = contour(cells), [ax,ay] = cells[0];
    const ink = mode==='bad' ? '#9d291b' : mode==='set' ? color : '#164e4b';
    const flat = mode==='set' || mode==='icon';
    return `<g transform="translate(${80*x} ${80*y})" stroke-linejoin="round">
      <path d="${d}" fill="${ink}" fill-opacity="${flat ? .74 : .28}" stroke="${ink}" stroke-width="8"/>
      <path d="${d}" fill="${flat?'url(#rbCrumb)':'none'}" stroke="${flat?'#ffe2a3':'url(#rbBrass)'}" stroke-width="${flat?3:5}"/>
      <g transform="translate(${ax*80+40} ${ay*80+40})">
        <path d="${icon}" transform="rotate(${r*90})" fill="${flat?'#fff1c5':ink}" stroke="${flat?'#80412a':'#fff1cd'}" stroke-width="2"/>
      </g></g>`;
  }
  const thumb = i => {
    const {w,h} = shape(i,0);
    return `<svg viewBox="-9 -9 ${w*80+18} ${h*80+18}" aria-hidden="true">${cookie({i,x:0,y:0,r:0},'icon')}</svg>`;
  };
  const style = `
    .rm-bake {position:absolute;inset:0;display:grid;place-items:center;background:rgba(6,20,21,.44);user-select:none;touch-action:none;z-index:8;line-height:1.52}
    .rm-bake .bk {container-type:inline-size;width:min(94vw,151vh,1180px);color:#243c37;font-family:"Songti SC","STSong","Source Han Serif SC","SimSun",serif;text-align:left;letter-spacing:normal}
    .rm-bake .bk-body {display:grid;grid-template-columns:53% 47%;align-items:center;filter:drop-shadow(0 16px 28px #12080391);font-size:1.55cqw}
    .rm-bake .bk-board {display:block;position:relative;z-index:1;width:100%;cursor:crosshair;touch-action:none;overflow:visible}
    .rm-bake .bk-paper {margin-left:-2.5cqw;padding:2.5cqw 2.9cqw 2.3cqw 4.1cqw;min-height:47cqw;box-sizing:border-box;display:flex;flex-direction:column;justify-content:space-between;gap:1.25cqw;
      background:radial-gradient(ellipse at 13% 8%,#fff5dc,transparent 65%),repeating-linear-gradient(24deg,#936c3b07 0 1px,transparent 1px 4px),#f4e3bf;
      border-radius:.5cqw 1.6cqw 1.6cqw .5cqw;box-shadow:inset 0 0 2.5cqw #8a53242c,0 4px #b8935b,0 6px #f8e1b1;outline:1px solid #ad855493;outline-offset:-.9cqw}
    .rm-bake .bk-row {display:flex;align-items:center;justify-content:space-between;gap:.7cqw}
    .rm-bake .bk-kicker {font-size:1.34cqw;color:#90511d;letter-spacing:.15em;font-weight:600}
    .rm-bake .bk-title {font-size:3.05cqw;font-weight:700;line-height:1.22;letter-spacing:.055em}
    .rm-bake .bk-note {background:#e9d2a885;min-height:5.8cqw;box-sizing:border-box;padding:.62cqw 1.13cqw;border-left:.26cqw solid #bd874b;display:flex;align-items:center;font-size:1.46cqw}
    .rm-bake .bk button {all:unset;box-sizing:border-box;display:grid;place-items:center;cursor:pointer;font:600 1.41cqw/1.5 "Songti SC","STSong",serif;border-radius:.68cqw;padding:.68cqw .74cqw;transition:background .15s,color .15s;text-align:center}
    .rm-bake .bk button:hover,.rm-bake .bk button:focus-visible {background-color:#dfbf85;outline:1px solid #94622c}
    .rm-bake .bk button:disabled {opacity:.4;cursor:default}
    .rm-bake .bk .bk-item {flex:1;gap:.5cqw;background:#fff8e484;box-shadow:inset 0 0 0 1px #b08a59aa;padding:.8cqw .15cqw .5cqw;cursor:grab}
    .rm-bake .bk .bk-item svg {width:5.2cqw;height:5.2cqw;pointer-events:none;overflow:visible}
    .rm-bake .bk .bk-item[aria-pressed=true],.rm-bake .bk .bk-primary {background:#174a46;color:#fff3ce;box-shadow:inset 0 0 0 2px #d4aa60}
    .rm-bake .bk .bk-primary {flex:1;padding:.92cqw .55cqw;font-size:1.59cqw}
    .rm-bake .bk .bk-primary:hover {background:#2b6259}
    .rm-bake .bk .bk-small {border:1px solid #99653269;padding:.83cqw .89cqw}
    .rm-bake .bk-help {border-top:1px solid #b3855861;padding-top:.83cqw;color:#6f4b32;font-size:1.33cqw;text-align:center}
    .rm-bake .bk .bk-gift svg {width:8cqw;height:8cqw}
    @media(max-aspect-ratio:1/1){.rm-bake .bk {width:min(94vw,72vh)}.rm-bake .bk-body{display:flex;flex-direction:column}.rm-bake .bk-board{width:82%}.rm-bake .bk-paper{margin:-1.5cqw 0 0;width:90%;padding:3cqw 5cqw}.rm-bake .bk-title{font-size:4cqw}.rm-bake .bk .bk-paper,.rm-bake .bk .bk-paper button,.rm-bake .bk .bk-note,.rm-bake .bk .bk-help,.rm-bake .bk .bk-kicker{font-size:2.5cqw}}
  `;

  window.startBaking = function(host, done, exit, saved, save) {
    const events = new AbortController(), {signal} = events;
    const sound = id => window.score?.sfx(id);
    const root = document.createElement('div');
    root.className = 'rm-bake';
    root.innerHTML = `<style>${style}</style><div class="bk" role="dialog" aria-label="奶奶的烘焙坊" aria-modal="true">
      <div class="bk-body">
        <svg class="bk-board" viewBox="0 0 500 500" aria-label="面团和饼干压模">${base}<g transform="translate(50 46)" class="bk-stamps"></g></svg>
        <div class="bk-paper"></div>
      </div></div>`;
    host.appendChild(root);
    const board = root.querySelector('.bk-board'), stamps = root.querySelector('.bk-stamps');
    const paper = root.querySelector('.bk-paper');
    let pieces = [], active, hint = 0, gift = 0, drag = null, message = '';
    const left = () => [0,1,2,3,4].filter(i => !pieces.some(p => p.i===i));
    function valid(p) {
      return p && left().includes(p.i) && [0,1,2,3].includes(p.r) &&
        Number.isInteger(p.x) && Number.isInteger(p.y) && p.x>=0 && p.y>=0 &&
        p.x+shape(p.i,p.r).w<=5 && p.y+shape(p.i,p.r).h<=5;
    }
    function select(i) {
      message = ''; hint = 0;
      if (i===undefined) { active=null; return; }
      const {w,h} = shape(i,0);
      active = {i,x:Math.floor((5-w)/2),y:Math.floor((5-h)/2),r:0};
    }
    function persist() {
      save?.({pieces:pieces.map(p=>({...p})),active:active && {...active},gift});
    }
    function finish(fn) {
      events.abort();
      root.remove();
      fn();
    }
    if (Array.isArray(saved?.pieces)) {
      for (const p of saved.pieces) if (valid(p) && fits(p,pieces)) pieces.push({...p});
    }
    if (valid(saved?.active)) active = {...saved.active};
    else select(left()[0]);
    if (saved?.gift===1) gift=1;

    function preview() {
      const ok = active && fits(active,pieces);
      const wrong = pieces.find(misplaced);
      const trace = hint>=2 && active ? target(wrong ? wrong.i : active.i) : null;
      stamps.innerHTML = pieces.map(p=>cookie(p,'set')).join('') +
        (active ? cookie(active,ok?'ok':'bad') : '') +
        (trace ? `<path d="${contour(shape(trace.i,trace.r).cells)}" transform="translate(${trace.x*80} ${trace.y*80})" fill="#fffbd4" fill-opacity=".36" stroke="#143d43" stroke-dasharray="10 5" stroke-width="5"/>` : '');
      if (!active) return;
      let note = ok ? '奶奶　“就剩这一小团了，你说够咱们分吗？”' : '红边碰到了缺口或别的饼干。挪一挪，或者把模子转个方向。';
      if (hint) note = wrong ? '奶奶　“把「'+cutters[wrong.i][0]+'」拿起来试试？” 点它的模子就能取回。' : '奶奶　“'+hints[active.i]+'”';
      if (hint===2) note += ' 虚线是奶奶比画的位置。';
      if (hint===3) note = '奶奶把模子扶好了。你来按吧。';
      paper.querySelector('.bk-note').textContent = message || note;
      paper.querySelector('[data-act="place"]').textContent = ok ? '压下去  E' : '再挪一挪';
      paper.querySelector('[data-act="hint"]').textContent = ['问奶奶 H','比画一下 H',wrong?'取回来 H':'帮我扶 H','问奶奶 H'][hint];
    }
    function render() {
      const giftArt = k => `<svg viewBox="-44 -44 88 88"><circle r="41" fill="#ab622a" stroke="#f1d391" stroke-width="3"/><circle r="34" fill="none" stroke="#eeb574" stroke-width="3" stroke-dasharray="2 4"/><path d="${k?'M12 -25 Q-39 -5 4 26 A26 26 0 1 1 12 -25Z':cutters[0][3]}" fill="#fff5d8"/></svg>`;
      paper.innerHTML = `
        <div class="bk-row"><span class="bk-kicker">埃莉诺的烘焙坊　·　${pieces.length} / 5</span><button data-act="exit">收起　Esc</button></div>
        <div class="bk-title">${active?'最后一团面':'留给爸爸的那块'}</div>
        ${active ? `
          <div>五个模子各压一次，刚好用完所有面团。给爸爸的星星最大，别忘了给它留位置。</div>
          <div class="bk-row">${cutters.map(([name],i)=>`<button class="bk-item" data-i="${i}" aria-pressed="${active.i===i}" title="${left().includes(i)?'拖到面团上':'点击取回'}">${thumb(i)}${left().includes(i)?name:'↶ '+name}</button>`).join('')}</div>
          <div class="bk-note" role="status"></div>
          <div class="bk-row"><button class="bk-small" data-act="rotate">旋转 R</button><button class="bk-small" data-act="undo" ${pieces.length?'':'disabled'}>撤销 Z</button><button class="bk-primary" data-act="place"></button></div>
          <div class="bk-row"><button data-act="reset">重新揉面 T</button><button data-act="hint"></button></div>
          <div class="bk-help">拖放或点击面团　·　方向键移动　·　Q 换模　·　点已用模子取回</div>` : `
          <div>格蕾丝　“奶奶，你猜他会先吃哪个角？”</div>
          <div>奶奶　“你在上面画什么，他就把哪儿留到最后。”</div>
          <div class="bk-row">${['糖霜星星','弯月糖衣'].map((name,k)=>`<button class="bk-item bk-gift" data-gift="${k}" aria-pressed="${gift===k}">${giftArt(k)}${name}</button>`).join('')}</div>
          <div class="bk-note">用${gift?'一弯月亮，像那晚窗外的月牙。':'两颗星星，一大一小，就像我们。'}</div>
          <div class="bk-row"><button class="bk-small" data-act="undo">撤销 Z</button><button class="bk-primary" data-act="place">包好送给爸爸　E</button></div>
          <div class="bk-help">左右键选择糖霜图案　·　回车确认</div>`}
      `;
      preview();
    }

    function recover(i) {
      const index = pieces.findIndex(p=>p.i===i);
      if (index<0) return select(i);
      active = pieces.splice(index,1)[0];
      hint = 0; message = '';
      sound('page');
    }
    function position(x,y) {
      const {w,h}=shape(active.i,active.r);
      active.x=clamp(x,5-w); active.y=clamp(y,5-h);
    }
    function action(id) {
      message = '';
      if (id==='exit') { persist(); finish(exit); return; }
      if (id==='reset') { pieces=[]; gift=0; select(0); sound('page'); }
      else if (id==='undo') { if (pieces.length) recover(pieces[pieces.length-1].i); }
      else if (!active) {
        if (id==='place') { sound('pick'); finish(()=>done(gift?'moon':'star')); return; }
        gift=1-gift; sound('tick');
      } else if (id==='place') {
        if (!fits(active,pieces)) {
          message = '这里压不下。让模子的每一格都落在空着的面团上。';
          sound('wrong');
        } else {
          pieces.push({...active});
          select(left()[0]);
          sound(active?'stamp':'correct');
        }
      } else if (id==='rotate') {
        active.r=(active.r+1)%4;
        position(active.x,active.y);
        sound('turn'); hint = Math.min(2,hint);
      } else if (id==='cycle') {
        const choices = left();
        select(choices[(choices.indexOf(active.i)+1)%choices.length]);
        sound('pick');
      } else if (id==='hint') {
        hint = hint%3+1;
        if (hint===3) {
          const wrong = pieces.find(misplaced);
          if (wrong) recover(wrong.i);
          else active = target(active.i);
        }
        sound('page');
      }
      persist(); render();
    }
    const keys = {ArrowLeft:[-1,0],a:[-1,0],ArrowRight:[1,0],d:[1,0],ArrowUp:[0,-1],w:[0,-1],ArrowDown:[0,1],s:[0,1]};
    const actions = {Escape:'exit',Enter:'place',' ':'place',e:'place',r:'rotate',q:'cycle',h:'hint',z:'undo',Backspace:'undo',t:'reset'};
    window.addEventListener('keydown', e=>{
      if (e.altKey||e.metaKey||e.ctrlKey) return;
      const k=e.key.length===1?e.key.toLowerCase():e.key;
      e.stopImmediatePropagation();
      if (!Object.hasOwn(keys,k) && !Object.hasOwn(actions,k) && !/^[1-5]$/.test(k)) return;
      e.preventDefault();
      if (drag!==null || (e.repeat && !Object.hasOwn(keys,k))) return;
      if (Object.hasOwn(keys,k)) {
        if (!active) return action('swap');
        const [dx,dy]=keys[k];
        position(active.x+dx,active.y+dy);
        message=''; hint=Math.min(hint,2);
        persist(); preview();
      } else if (/^[1-5]$/.test(k) && active) {
        recover(+k-1); persist(); render();
      } else if (Object.hasOwn(actions,k)) {
        if (!active && ['rotate','cycle','hint'].includes(actions[k])) return;
        action(actions[k]);
      }
    },{capture:true,signal});
    paper.addEventListener('click', e=>{
      const button=e.target.closest('button');
      if (!button || drag!==null) return;
      if (button.dataset.act) action(button.dataset.act);
      else if (button.dataset.gift!==undefined) {
        gift=Number(button.dataset.gift); sound('tick'); persist(); render();
      }
    },{signal});

    function aim(e) {
      if (!active) return false;
      const b=board.getBoundingClientRect();
      const x=Math.floor(((e.clientX-b.left)/b.width*500-50)/80);
      const y=Math.floor(((e.clientY-b.top)/b.height*500-46)/80);
      if (x<0 || y<0 || x>=5 || y>=5) return false;
      const [cx,cy]=shape(active.i,active.r).cells[0];
      position(x-cx,y-cy);
      message=''; hint=Math.min(hint,2); preview();
      return true;
    }
    root.addEventListener('pointerdown', e=>{
      if (!active || e.button!==0 || drag!==null) return;
      const item=e.target.closest('[data-i]');
      if (item) {
        const i=Number(item.dataset.i);
        if (i!==active.i) { recover(i); persist(); render(); }
      } else if (!board.contains(e.target) || !aim(e)) return;
      drag=e.pointerId;
      root.setPointerCapture(drag);
      e.preventDefault();
    },{signal});
    root.addEventListener('pointermove', e=>{
      if (drag===e.pointerId || (drag===null && board.contains(e.target))) aim(e);
    },{signal});
    root.addEventListener('pointerup', e=>{
      if (e.pointerId!==drag) return;
      drag=null;
      if (aim(e)) action('place');
      else persist();
    },{signal});
    root.addEventListener('lostpointercapture', ()=>{drag=null;},{signal});
    render();
    return () => { events.abort(); root.remove(); };
  };
})();
