// Two heirlooms use the same quarter-turn mechanism. Define a route through
// row-major tile indices; the routes give hints, connectivity decides victory.
(() => {
  'use strict';
  const plans = {
    station: [
      {title:'雨夜的站台', goal:'接上左侧电源，经过信号灯，把电送到右边的车站。',
        detail:'“爸爸，你以前也趴在玻璃上看电车吗？”', win:'灯亮了。下一站就是桥那头。',
        width:4, routes:[[4,5,1,2,6,10,11]], signal:[2], spare:{0:6,7:9,9:10},
        twists:{5:3,1:1,6:1,10:2}, cursor:5},
      {title:'桥上，桥下', goal:'让同一条线路点亮两盏信号灯，通到终点。',
        detail:'十字桥分上下两层。电流只能直走，可以从另一层再经过一次。', win:'最后一班车来了。爸爸给我留了靠窗的位子。',
        width:5, routes:[[5,6,11,12,13,8,3,2,7,12,17,18,19]], signal:[3,17],
        spare:{1:3,4:12,9:5,14:6,15:10,16:3}, twists:{6:1,11:2,13:3,8:1,3:1,2:3,17:2,18:1}, cursor:6}
    ],
    garden: [
      {title:'第一滴雨', goal:'把左边的雨水分成两路，让右边的两根枯枝一起开花。',
        detail:'“格蕾丝，试试那个有三个口子的铜管。”', win:'我还没数到二，两朵花就一起开了。',
        width:4, routes:[[4,5,6,2,3],[4,5,9,10,11]], spare:{1:5,7:12,8:3},
        twists:{5:3,6:1,2:2,9:1,11:1}, cursor:5},
      {title:'两只蓝阀', goal:'把水引到三根枝头。转动一只蓝阀，另一只就会反着转。',
        detail:'“以前得咱们两个一人站一边。现在呀，你一个人就够得着了。”', win:'白花落了我一肩。奶奶笑着，替我拂掉一片。',
        width:5, routes:[[10,11,6,1,2,3,4],[10,11,6,7,8,9],[10,11,12,17,18,19]],
        pair:[1,17], spare:{0:6,5:9,13:5,14:3,16:6}, twists:{11:2,6:3,1:3,17:1,2:1,4:1,7:1,8:1,12:3,19:1}, cursor:11}
    ]
  };

  // Ports are N,E,S,W bits in screen coordinates. A four-port bridge
  // has two electrically isolated spans, unlike a three-way water valve.
  const bits = [1,2,4,8], directions = ['上','右','下','左'];
  function rotate(mask, turns) {
    const n=turns & 3;
    return ((mask<<n)|(mask>>(4-n)))&15;
  }
  const openTo = mask => directions.filter((_,i)=>mask&bits[i]).join('、');
  function layout(plan) {
    const {width:w,routes,twists,spare,signal=[],pair=[]}=plan;
    const tiles=Array(w*(w-1)).fill(0);
    const order=[...new Set(routes.flat())];
    const input=order[0], outputs=routes.map(path=>path.at(-1));
    const steps=[-w,1,w,-1];
    for(const path of routes) {
      tiles[path[0]]|=8; tiles[path.at(-1)]|=2;
      for(let i=1;i<path.length;i++) {
        const a=path[i-1], b=path[i], d=steps.indexOf(b-a);
        tiles[a]|=bits[d]; tiles[b]|=bits[d^2];
      }
    }
    Object.assign(tiles,spare);
    const initial=tiles.map((_,i)=>twists[i]||0);
    return {...plan,w,tiles,order,input,outputs,steps,pair,signal,initial};
  }
  function trace(plan, turns) {
    const {tiles,w,input,outputs,steps,signal}=plan;
    const masks=tiles.map((m,i)=>rotate(m,turns[i]));
    const flow=tiles.map(()=>0), entry=flow.slice();
    const queue=[[input,8]];
    for(let n=0;n<queue.length;n++) {
      const [i,from]=queue[n];
      if(!(masks[i]&from) || flow[i]&from) continue;
      const span=masks[i]===15 ? (from&5 ? 5 : 10) : masks[i];
      flow[i]|=span; entry[i]|=from;
      for(let d=0;d<4;d++) {
        if(!(span&bits[d]) || bits[d]===from) continue;
        if((d===3 && i%w===0)||(d===1 && i%w===w-1)) continue;
        const j=i+steps[d];
        if(j>=0 && j<tiles.length) queue.push([j,bits[d^2]]);
      }
    }
    const lit=signal.filter(i=>flow[i]).length;
    const fed=outputs.filter(i=>flow[i]&2).length;
    return {masks,flow,entry,lit,fed,won:lit===signal.length&&fed===outputs.length};
  }

  const style=`
  .rm-sb{position:absolute;inset:0;display:grid;place-items:center;overflow:auto;
    background:radial-gradient(ellipse,#1c303a6e,#03121ad9);backdrop-filter:blur(5px);
    --live:#ffd06c;--shine:#fff4bc;--blue:#7de2f8;--surface:#203844;--shadow:#0c202a;--tile:#365568;
    font-family:var(--serif);color:#fff0d1;line-height:1.55;touch-action:manipulation}
  .rm-sb.sb-garden{--live:#5ae8da;--shine:#c3fff3;--surface:#234942;--shadow:#102e2d;--tile:#39675a}
  .rm-sb .sb-case{container-type:inline-size;width:min(95vw,154vh,1280px);padding:clamp(5px,.75vw,14px);
    border-radius:20px;border:1px solid #ecc288;box-shadow:0 7px #3f241c,0 24px 70px #000b,inset 0 0 0 3px #47281c;
    background:repeating-linear-gradient(4deg,#b7814e17 0 1px,transparent 2px 6px),linear-gradient(143deg,#926342,#482819 26%,#aa7240 66%,#532e1e)}
  .rm-sb .sb-plate{display:grid;grid-template-columns:64% 36%;align-items:center;border-radius:12px;
    position:relative;background:radial-gradient(ellipse at 10% 0,var(--surface),var(--shadow) 76%);
    border:2px solid #bd9256;outline:1px solid #f7db99a0;outline-offset:-7px;
    box-shadow:inset 0 0 24px #050d1380;padding:3.1cqw 2.6cqw;font-size:1.48cqw}
  .rm-sb .sb-screw{position:absolute;background:linear-gradient(135deg,#ffedb2,#8b5827);width:1cqw;height:1cqw;border-radius:50%;box-shadow:0 1px 3px #000}
  .rm-sb .sb-screw:after{content:"";position:absolute;top:45%;height:13%;width:78%;left:11%;background:#624422;transform:rotate(-42deg)}
  .rm-sb .sb-body{padding:0 1.2cqw 0 2.3cqw;display:grid;gap:1.2cqw}
  .rm-sb .sb-caption,.rm-sb .sb-controls{display:flex;align-items:center;justify-content:space-between;gap:.6cqw}
  .rm-sb .sb-caption{color:#e9c886;letter-spacing:.13em;font-size:1.22cqw}
  .rm-sb .sb-caption button{padding:.2em .3em;letter-spacing:.06em}
  .rm-sb .sb-scenery{width:100%;display:block;border:1px solid #e4c080a0;border-radius:5px}
  .rm-sb h2{letter-spacing:.09em;font:500 3cqw/1.38 var(--serif)}
  .rm-sb .sb-progress{font:500 1.25cqw/1.5 var(--sans);color:var(--shine);margin-top:.42em;letter-spacing:.06em}
  .rm-sb .sb-note{border-left:2px solid #debd82;padding:.58em .86em;color:#f1debc;
    font-size:1.34cqw;min-height:5.9cqw;display:flex;align-items:center;background:#ffe9b00a}
  .rm-sb .sb-controls button{flex:1;border:1px solid #d6ac68a6;font:500 1.29cqw/1.45 var(--sans);border-radius:4px;
    padding:.62em 0;letter-spacing:.03em;background:#eab96b09}
  .rm-sb .sb-controls .sb-next,.rm-sb .sb-controls .sb-step{background:linear-gradient(125deg,#f7dd9e,#d7a759);color:#0e2626;box-shadow:0 2px 0 #764823}
  .rm-sb .sb-body button:hover,.rm-sb .sb-body button:focus-visible{outline:1px solid #fff3c1;outline-offset:2px;filter:brightness(1.15)}
  .rm-sb .sb-legend{color:#eee2c5c9;font:400 1.16cqw/1.55 var(--sans);letter-spacing:.02em;text-align:center}
  .rm-sb .sb-board{display:grid;grid-template-columns:minmax(0,.65fr) repeat(var(--width),minmax(0,1fr)) minmax(0,.65fr);align-items:center;isolation:isolate}
  .rm-sb .sb-node{position:relative;aspect-ratio:1;min-width:0;width:100%;display:grid;place-items:center;outline:none}
  .rm-sb .sb-node svg,.rm-sb .sb-terminal svg{width:100%;display:block;pointer-events:none}
  .rm-sb button.sb-node:after{content:"";position:absolute;inset:3.5%;border-radius:13%;box-shadow:inset 0 0 0 2px transparent;transition:box-shadow .15s}
  .rm-sb button.sb-node:hover:after{box-shadow:inset 0 0 0 2px #e9d394}
  .rm-sb button.sb-node[tabindex="0"]:after{box-shadow:inset 0 0 0 3px #fff2bf,0 0 11px #ffc96b85}
  .rm-sb .sb-rotor{transform-origin:50px 50px;transition:transform .24s cubic-bezier(.2,.62,.35,1.34)}
  .rm-sb .sb-ray,.rm-sb .sb-stream,.rm-sb .sb-lamp{opacity:0;transition:opacity .24s}
  .rm-sb .sb-lit .sb-ray,.rm-sb .sb-lit .sb-stream,.rm-sb .sb-lit .sb-lamp{opacity:1}
  .rm-sb .sb-stream{stroke-dasharray:2 12;stroke-linecap:round}
  .rm-sb .sb-lit .sb-stream{animation:sb-flow .8s linear infinite}
  .rm-sb .sb-lit.sb-reverse .sb-stream{animation-direction:reverse}
  .rm-sb .sb-hint{opacity:0}
  .rm-sb .sb-target .sb-hint{opacity:1;animation:sb-fade 1.4s ease-in-out infinite alternate}
  .rm-sb .sb-rain{animation:sb-rain .8s linear infinite}
  .rm-sb .sb-bud{transform-box:fill-box;transform-origin:center;transform:scale(.18);opacity:.43;transition:transform .56s cubic-bezier(.24,.88,.29,1.48),opacity .46s}
  .rm-sb .sb-lit .sb-bud{transform:scale(1);opacity:1;transition-delay:var(--delay,0s)}
  .rm-sb .sb-moving{transform:translateX(149px);transition:transform 2.4s cubic-bezier(.6,.1,.38,.96)}
  .rm-sb .sb-road{opacity:.38}
  .rm-sb .sb-moving .sb-road{opacity:1}
  @keyframes sb-flow{to{stroke-dashoffset:-28}}
  @keyframes sb-fade{to{opacity:.43}}
  @keyframes sb-rain{to{transform:translate(-12px,38px)}}
  @media(max-aspect-ratio:21/20){
    .rm-sb .sb-case{width:min(95vw,77vh)}.rm-sb .sb-plate{display:flex;flex-direction:column;padding:5cqw 4cqw 3.7cqw}
    .rm-sb .sb-board{width:96%}.rm-sb .sb-body{width:100%;font-size:2.56cqw;grid-template-columns:37% 61%;gap:2cqw;padding:2.5cqw 0 0}
    .rm-sb .sb-caption,.rm-sb .sb-note,.rm-sb .sb-controls,.rm-sb .sb-legend{grid-column:1/3}
    .rm-sb .sb-scenery{align-self:center}.rm-sb .sb-caption,.rm-sb .sb-progress,.rm-sb .sb-note,.rm-sb .sb-controls button,.rm-sb .sb-legend{font-size:2.45cqw}
    .rm-sb h2{font-size:4cqw}.rm-sb .sb-note{min-height:0}
  }`;

  const times=(n,fn)=>Array.from({length:n},(_,i)=>fn(i)).join('');
  const defs=`<svg width="0" height="0" style="position:absolute" aria-hidden="true"><defs>
    <linearGradient id="sb-enamel" x2=".22" y2="1"><stop stop-color="var(--tile)"/><stop offset="1" stop-color="var(--surface)"/></linearGradient>
    <linearGradient id="sb-brass" gradientUnits="userSpaceOnUse" x1="-10" x2="86" y1="7" y2="125">
      <stop stop-color="#84532b"/><stop offset=".22" stop-color="#ffe8ad"/><stop offset=".45" stop-color="#ac7543"/><stop offset=".72" stop-color="#e3bc78"/><stop offset="1" stop-color="#68432e"/>
    </linearGradient>
    <linearGradient id="sb-sky" x2="0" y2="1"><stop stop-color="#193348"/><stop offset="1" stop-color="#7494ab"/></linearGradient>
    <radialGradient id="sb-dawn" cx=".72" cy=".8" r="1"><stop stop-color="#ffeab3"/><stop offset=".46" stop-color="#b7cb9b"/><stop offset="1" stop-color="#58918a"/></radialGradient>
    <radialGradient id="sb-flare"><stop stop-color="var(--shine)"/><stop offset="1" stop-color="var(--live)" stop-opacity="0"/></radialGradient>
    <pattern id="sb-drops" patternUnits="userSpaceOnUse" width="47" height="38"><path d="M0 36l4-13M42 26l4-13M21 4l1-4m3 30 2-7M12 15l2-6M37 37l2-7" stroke="#afdaf2" opacity=".44"/></pattern>
    <g id="sb-blossom">${times(5,i=>`<ellipse cy="-7" rx="5.8" ry="8" fill="#fff8dc" stroke="#e2a578" stroke-width=".6" transform="rotate(${72*i})"/>`)}<circle r="4" fill="#e9aa40"/></g>
    <g id="sb-bed"><rect x="1" y="1" width="98" height="98" rx="12" fill="#061b1c"/>
      <rect x="2.5" y="2.5" width="95" height="92" rx="11" fill="url(#sb-enamel)" stroke="#9eab9c" stroke-opacity=".48"/>
      <rect x="6" y="6" width="88" height="84" rx="9" fill="none" stroke="#e5d9a1" opacity=".16"/>
      <circle cx="50" cy="50" r="36" fill="none" stroke="#142d2e" stroke-width="3"/>
      <circle cx="50" cy="50" r="35" fill="none" stroke="#dcc486" stroke-opacity=".54" stroke-dasharray="1 6.85"/>
    </g>
  </defs></svg>`;

  function vignette(garden) {
    // Little illuminated scenes in the enamel window, fed by the live outputs.
    if(garden) return `
      <rect width="340" height="110" fill="url(#sb-dawn)"/>
      <circle cx="258" cy="48" r="26" fill="#fff4ca"/>
      <path fill="#518473" opacity=".52" d="M0 75Q70 34 130 74T340 40V110H0"/>
      <path d="M0 0Q180 121 340 38M53 0V110M177 0V110M310 0V110M0 80H340" fill="none" stroke="#20443f" stroke-width="3" opacity=".62"/>
      <path fill="#2e5a51" d="M0 90Q80 66 172 94T340 68V110H0"/>
      <path fill="#442e25" d="M22 110Q70 85 79 40L62 15 88 30 141 6 100 43Q93 56 200 19L278 21 213 31Q120 66 100 62L152 71Q193 79 245 47 193 90 155 83L84 71Q70 94 66 110Z"/>
      <path stroke="#553626" stroke-width="3" d="M95 38 22 30M145 44 169 10M257 24 306 10M203 30 157 20M173 76 220 87M308 40 329 92L336 110M70 80 16 58M64 61 35 72"/>
      ${[[[27,30],[55,33],[79,20],[110,28],[136,9],[64,77],[36,68]],[[130,51],[159,19],[187,35],[226,23],[260,24],[297,14],[280,37]],[[144,74],[182,73],[233,57],[207,84],[263,51],[311,49],[327,85]]].map((coords,i)=>`
        <g class="sb-cluster${i}">${coords.map(([x,y],j)=>`<g transform="translate(${x} ${y}) rotate(${j*43}) scale(${.58+(j%4)*.12})">
          <path d="M0 0Q-18 6-25-15Q-3-18 0 0" fill="#347255" stroke="#7baa79"/>
          <use class="sb-bud" style="--delay:${j*.057}s" href="#sb-blossom"/></g>`).join('')}</g>`).join('')}`;
    return `
      <rect width="340" height="110" fill="url(#sb-sky)"/>
      <circle cx="254" cy="33" r="21" fill="#f5deb0"/>
      <path d="M0 73V36H17V25H41V53H49L71 32 96 54V39H105V47H166L188 33 207 44V25H214V16H236V29H255V53H274V16L284 3 296 16V56H317V34H338L340 85H0" fill="#2a455a"/>
      ${times(24,i=>`<rect fill="#ffdd91" opacity="${i%4===0?.93:.38}" x="${12+i*13.5}" y="${53+(i%4)*4}" width="5" height="8"/>`)}
      <circle cx="285" cy="24" r="8" fill="#ffeab7"/><path d="M285 18V24L291 25" stroke="#2d313c" fill="none" stroke-width="1.7"/>
      <path d="M0 14Q151 25 340 13M43 2V88M305 0V85" fill="none" stroke="#142838" stroke-width="2"/>
      <path d="M0 85H340V110H0" fill="#172b3a"/>
      <path d="M0 86H340M0 92H340M20 98H100M209 103H294" stroke="#b6cfcb" opacity=".6"/>
      <g class="sb-car">
        <path d="M18 38 48 20H65" stroke="#142735" stroke-width="3" fill="none"/>
        <circle cx="17" cy="81" r="6" fill="#0b141e"/><circle cx="94" cy="81" r="6" fill="#0b141e"/>
        <rect x="-25" y="37" width="136" height="42" rx="5" fill="#963c36" stroke="#261821" stroke-width="3"/>
        <path d="M-20 39V62H108V39" fill="#f1c98a"/>
        ${times(6,i=>`<rect x="${-14+20*i}" y="42" width="16" height="17" rx="1" fill="#213346"/><rect class="sb-road" x="${-13+20*i}" y="44" width="14" height="14" fill="#ffe6a3"/>`)}
        <path d="M-20 64H108M-21 74H110M-18 35H110" stroke="#e3a95e" stroke-width="1.7"/>
        <path d="M37 44H60V77H37Z" fill="#1d434a" stroke="#d5aa6a"/><path d="M48 44V77" stroke="#fae7b8"/>
        <circle cx="100" cy="69" r="6" fill="#fff4d1"/><text x="100" y="72.7" text-anchor="middle" fill="#133644" font-size="11">7</text>
        <path class="sb-lamp" d="M111 65L199 56V86L111 73" fill="#fff3ae" opacity=".32" fill-opacity=".38"/>
      </g>
      <rect x="0" y="-38" width="366" height="148" fill="url(#sb-drops)" class="sb-rain"/>`;
  }

  const points=['50 0','100 50','50 100','0 50'];
  // Draw true rail bends. Twin stripes on a crossing remain separate spans.
  function paths(mask) {
    if(mask===15) return [...paths(5),...paths(10)];
    const exits=bits.filter(b=>b&mask);
    const pos=b=>points[bits.indexOf(b)];
    if(exits.length===3) return exits.map(b=>({span:b,from:0,d:'M50 50L'+pos(b)}));
    const [a,b]=exits;
    return [{span:mask,from:a,d:'M'+pos(a)+(b===a*4?'L':'Q50 50 ')+pos(b)}];
  }
  function channel({d},garden,index) {
    const stripe=(color,width,extra='')=>`<path d="${d}" fill="none" stroke="${color}" stroke-width="${width}" ${extra}/>`;
    return `<g data-part="${index}">
      ${stripe('#0b1b22',garden?22:27)}
      ${garden?'':stripe('#b88f64',25,'stroke-dasharray="4 6"')}
      ${stripe('url(#sb-brass)',garden?19:18)}
      ${stripe(garden?'#513e33':'#28343a',12)}
      ${stripe('var(--live)',10,'class="sb-ray"')}
      ${stripe('var(--shine)',4,'class="sb-stream"')}
    </g>`;
  }
  function tile(plan,i,garden) {
    const m=plan.tiles[i], bridge=m===15, signal=plan.signal.includes(i), linked=plan.pair.includes(i);
    const tracks=m?paths(m):[];
    const tag=!m||bridge?'div':'button';
    const center=tracks.length===3;
    const marker=signal?`<g class="sb-signal" transform="translate(15 15)">
      <circle r="11.5" fill="#191921" stroke="#ffe0a1" stroke-width="2"/>
      <circle r="7" fill="#b96345"/><path d="M-4 0H4" stroke="#feefe1" stroke-width="2"/>
      <g class="sb-lamp"><circle r="23" fill="url(#sb-flare)"/><circle r="8" fill="var(--shine)"/><path d="M-4 0 -1 3 4 -3" fill="none" stroke="#61451d" stroke-width="2"/></g></g>`:'';
    const lock=linked?`<g transform="translate(15 15)" fill="#173960" stroke="var(--blue)" stroke-width="2.5">
      <circle r="11"/><path d="M-5 0H5M-5-5V5M5-5V5"/></g>`:'';
    const engraved=`<path d="M14 50 50 14 86 50 50 86Z" fill="none" stroke="#d7b779" opacity=".3"/>
      <path d="M50 20Q52 48 77 50Q52 53 50 80Q48 53 23 50Q48 48 50 20" fill="#e9c989" opacity=".4"/>`;
    return `<${tag} class="sb-node" data-i="${i}" ${tag==='button'?'tabindex="-1"':'aria-hidden="true"'}>
      <svg viewBox="0 0 100 100" aria-hidden="true"><use href="#sb-bed" opacity="${m?1:.48}"/>
      ${m?`<g class="sb-rotor">${tracks.map((p,n)=>channel(p,garden,n)).join('')}</g>
        ${center?'<circle cx="50" cy="50" r="7" fill="url(#sb-brass)" stroke="#844720"/><circle cx="50" cy="50" r="3" fill="#724b2c"/>':''}
        <g class="sb-hint">${tracks.map(p=>`<path d="${p.d}" stroke="#fff6c9" stroke-width="5" stroke-dasharray="6 4" fill="none"/>`).join('')}</g>${marker}${lock}`:engraved}</svg>
    </${tag}>`;
  }
  function terminal(garden,start,row) {
    const icon=start?(garden?
      '<path d="M26 29C22 40 13 47 13 55A13 13 0 0 0 39 55C39 47 30 40 26 29" fill="var(--live)"/><path d="M21 49Q15 55 23 61" stroke="white" stroke-width="2" fill="none"/>':
      '<path d="M32 29 10 54H24L19 72 43 45H29Z" fill="var(--live)"/>'):(garden?
      '<path d="M39 73Q45 62 39 35M38 55Q22 51 26 44Q38 42 38 55" stroke="#d3be81" fill="none" stroke-width="3"/><circle cx="38" cy="39" r="5" fill="#c68256"/><g transform="translate(39 41) scale(1.18)"><use class="sb-bud" href="#sb-blossom"/></g>':
      '<g fill="url(#sb-brass)"><path d="M17 45 39 32 61 45ZM21 61H56V65H21Z"/><path d="M27 45V61M39 45V61M51 45V61" stroke="#e4c487" stroke-width="5"/></g><circle class="sb-lamp" cx="39" cy="40" r="6" fill="var(--shine)"/>');
    return `<div class="sb-terminal" data-output="${start?-1:row}" aria-hidden="true">
      <svg viewBox="0 0 65 100"><path d="M0 50H65" stroke="#b59666" stroke-width="14"/>
        <path d="M0 50H65" stroke="#2e3939" stroke-width="9"/><path d="M0 50H65" class="sb-ray" stroke="var(--live)" stroke-width="8"/>
        <circle cx="${start?26:39}" cy="50" r="24" fill="var(--shadow)" stroke="url(#sb-brass)" stroke-width="3"/>
        <circle class="sb-lamp" cx="${start?26:39}" cy="50" r="28" fill="url(#sb-flare)" fill-opacity=".54"/>${icon}
      </svg></div>`;
  }

  window.startSwitchboard=function(ui,theme,done,back,state,onSave,easy=false) {
    const garden=theme==='garden', series=plans[garden?'garden':'station'];
    const root=document.createElement('div');
    root.className='rm-sb'+(garden?' sb-garden':'');
    const events=new AbortController(), {signal}=events;
    const sfx=name=>window.score?.sfx(name);
    const find=name=>root.querySelector('.sb-'+name);
    const saved=state?.v===1 && state.theme===theme ? state : null;
    let level=saved?.level===1?1:0, plan, turns, cursor, power, cells, hint=-1;
    ui.appendChild(root);
    const monitor=typeof MutationObserver==='undefined'?null:new MutationObserver(()=>{
      if(root.parentNode!==ui) close();
    });
    monitor?.observe(ui,{childList:true});
    function close(cb) {
      if(signal.aborted) return;
      events.abort(); monitor?.disconnect(); root.remove(); cb?.();
    }
    function persist() {
      onSave?.({v:1,theme,level,turns:turns.map(n=>n&3),cursor});
    }
    function movable(i) { return !!plan.tiles[i] && plan.tiles[i]!==15; }
    function setup(data) {
      plan=layout(series[level]);
      const {w,tiles,input,outputs,pair}=plan;
      const ok=Array.isArray(data?.turns) && data.turns.length===tiles.length &&
        tiles.every((_,i)=>[0,1,2,3].includes(data.turns[i]) && (movable(i)||!data.turns[i])) &&
        (!pair.length || (data.turns[pair[0]]+data.turns[pair[1]])%4===0);
      turns=ok ? data.turns.slice() : plan.initial.slice();
      cursor=ok && Number.isInteger(data.cursor) && movable(data.cursor)?data.cursor:plan.cursor;
      power=trace(plan,turns);
      hint=-1;
      const board=times(w-1,y=>{
        const left=y*w, right=left+w-1;
        return (left===input?terminal(garden,true,left):'<div></div>')+
          times(w,x=>tile(plan,left+x,garden))+
          (outputs.includes(right)?terminal(garden,false,right):'<div></div>');
      });
      root.innerHTML=`<style>${style}</style>${defs}<div class="sb-case" role="dialog" aria-modal="true" aria-label="${plan.title}" aria-live="off">
        <div class="sb-plate">
          ${times(4,i=>`<i class="sb-screw" aria-hidden="true" style="${i<2?'top':'bottom'}:1.1cqw;${i%2?'left':'right'}:1.1cqw"></i>`)}
          <div class="sb-board" role="group" aria-label="${garden?'引水铜管':'接电轨道'}" style="--width:${w}">${board}</div>
          <div class="sb-body">
            <div class="sb-caption"><span>${garden?'梨树花房':'七路电车'}　·　0${level+1} / 02</span><button data-act="back">收起 Esc</button></div>
            <svg class="sb-scenery" viewBox="0 0 340 110" aria-hidden="true">${vignette(garden)}</svg>
            <div><h2>${plan.title}</h2><p>${plan.goal}</p><div class="sb-progress" role="status"></div></div>
            <p class="sb-note" aria-live="polite"></p>
            <div class="sb-controls">
              <button data-act="reset">重置 R</button>
              <button data-act="undo">逆转 Q</button>
              <button data-act="hint" class="sb-help"></button>
              <button data-act="next" class="sb-next" hidden></button>
            </div>
            <p class="sb-legend"></p>
          </div>
        </div></div>`;
      cells=tiles.map((m,i)=>{
        const el=root.querySelector('[data-i="'+i+'"]');
        if(!el || !m) return null;
        return {el,rotor:el.querySelector('.sb-rotor'),marker:el.querySelector('.sb-signal'),
          tracks:paths(m).map((p,k)=>({...p,part:el.querySelector('[data-part="'+k+'"]')}))};
      });
      paint();
      focusTile();
    }

    function focusTile() {
      const el=power.won?find('next'):cells[cursor]?.el;
      el?.focus?.({preventScroll:true});
    }
    function selection() {
      cells.forEach((cell,i)=>{
        if(!cell) return;
        const selected=cursor===i&&!power.won;
        cell.el.tabIndex=selected?0:-1;
        cell.el.classList.toggle('sb-target',i===hint);
      });
      const left=1+Math.floor(plan.input/plan.w), right=plan.outputs.map(i=>1+Math.floor(i/plan.w)).join('、');
      const note=hint>=0 ? `第 ${1+Math.floor(hint/plan.w)} 行第 ${1+hint%plan.w} 格。把接口对准${openTo(plan.tiles[hint])}。再按 H 帮你转好。`:
        (power.won?plan.win:plan.detail);
      const geography=`左边第 ${left} 行是起点，右边第 ${right} 行是终点。`;
      find('note').textContent=note;
      find('board').setAttribute?.('aria-description',geography);
      find('help').textContent=easy||hint>=0?'帮我转 H':'提示 H';
      find('help').classList.toggle('sb-step',hint>=0);
    }
    function paint() {
      const {pair,w,input,signal:lamps,outputs}=plan;
      const {flow,entry,lit,fed,masks,won}=power;
      cells.forEach((cell,i)=>{
        if(!cell) return;
        cell.rotor.style.transform='rotate('+turns[i]*90+'deg)';
        for(const {span,from,part} of cell.tracks) {
          const spanNow=rotate(span,turns[i]);
          const reverse=from?!(entry[i]&rotate(from,turns[i])):!!(entry[i]&spanNow);
          part.classList.toggle('sb-lit',!!(flow[i]&spanNow));
          part.classList.toggle('sb-reverse',reverse);
        }
        cell.marker?.classList.toggle('sb-lit',!!flow[i]);
        const name=pair.includes(i)?'蓝色联动阀':lamps.includes(i)?'信号灯':i===input?'起点':outputs.includes(i)?'出口':'';
        const label=`第${1+Math.floor(i/w)}行第${1+i%w}列 ${name}，接口朝${openTo(masks[i])}，${flow[i]?'已接通':'未接通'}`;
        cell.el.setAttribute('aria-label',label);
        if(movable(i)) cell.el.disabled=won;
      });
      root.querySelector('[data-output="-1"]')?.classList.add('sb-lit');
      outputs.forEach((i,j)=>{
        const active=!!(flow[i]&2);
        root.querySelector('[data-output="'+i+'"]')?.classList.toggle('sb-lit',active);
        find('cluster'+j)?.classList.toggle('sb-lit',active);
      });
      if(garden) {
        if(outputs.length===2) find('cluster2').classList.toggle('sb-lit',won);
        find('progress').textContent='开花的枝条　'+fed+' / '+outputs.length;
      } else {
        find('car').classList.toggle('sb-moving',won);
        find('car').classList.toggle('sb-lit',won);
        find('progress').textContent='信号灯　'+lit+' / '+lamps.length+'　·　'+(fed?'车站已通电':'车站待接电');
      }
      for (const act of ['reset','hint','undo']) root.querySelector('[data-act="'+act+'"]').hidden=won;
      find('next').hidden=!won;
      find('next').textContent=(!level?'下一段':garden?'去看梨花':'回到站台')+'　E';
      find('legend').textContent=won?'按 E 继续，或按 Esc 保留进度':'点击顺转 · 右键逆转 · 方向键选格 · E 顺转';
      selection();
    }

    function turn(n) {
      hint=-1;
      turns[cursor]+=n;
      const mate=plan.pair.indexOf(cursor);
      if(mate!==-1) turns[plan.pair[1-mate]]-=n;
      const old=power;
      power=trace(plan,turns);
      const length=state=>state.flow.filter(Boolean).length;
      if(power.won) sfx(garden?'correct':'bell');
      else if(power.lit>old.lit || power.fed>old.fed) sfx(garden?'correct':'bell');
      else if(length(power)>length(old)) window.score?.note(Math.min(5,Math.floor(length(power)/2)));
      else sfx('tick');
      paint(); persist(); focusTile();
    }
    function assist() {
      // Both blue valves share a shaft. Their signed rotation always sums to
      // zero modulo four, so aligning either one aligns its partner too.
      const next=plan.order.find(i=>power.masks[i]!==plan.tiles[i]);
      if(next===undefined) return;
      cursor=next;
      if(easy || hint===next) {
        const d=turns[next]&3;
        turn(d===3?1:-d);
      } else {
        hint=next; sfx('page'); selection(); focusTile();
      }
    }
    function action(id) {
      if(id==='back') { persist(); close(back); return; }
      if(power.won) {
        if(id==='next' || id==='turn') {
          if(level===1) { close(done); return; }
          level=1; setup(null); persist(); sfx('page');
        }
        return;
      }
      if(id==='hint') assist();
      if(id==='reset') { setup(null); persist(); sfx('latch'); }
      if(id==='turn' || id==='undo') turn(id==='turn'?1:-1);
    }
    function move(dx,dy) {
      if(power.won) return;
      let x=cursor%plan.w, y=Math.floor(cursor/plan.w);
      do {
        x+=dx; y+=dy;
        if(x<0 || x>=plan.w || y<0 || y>=plan.w-1) return;
      } while(!movable(y*plan.w+x));
      cursor=y*plan.w+x;
      hint=-1; selection(); focusTile();
    }
    const movement={w:[0,-1],s:[0,1],a:[-1,0],d:[1,0],
      ArrowUp:[0,-1],ArrowDown:[0,1],ArrowLeft:[-1,0],ArrowRight:[1,0]};
    const hotkeys={Escape:'back',r:'reset',h:'hint',q:'undo',e:'turn',Enter:'turn',' ':'turn'};
    window.addEventListener('keydown',e=>{
      if(e.altKey || e.ctrlKey || e.metaKey) return;
      if(root.isConnected===false) { close(); return; }
      const key=e.key.length===1?e.key.toLowerCase():e.key;
      e.stopImmediatePropagation();
      if(key==='Tab') {
        const list=[...root.querySelectorAll('button:not([hidden]):not(:disabled):not([tabindex="-1"])')];
        const current=list.indexOf(document.activeElement);
        e.preventDefault();
        list[(current+list.length+(e.shiftKey?-1:1))%list.length]?.focus();
        return;
      }
      if(!Object.hasOwn(movement,key) && !Object.hasOwn(hotkeys,key)) return;
      e.preventDefault();
      if(Object.hasOwn(movement,key)) return move(...movement[key]);
      if(e.repeat) return;
      if((key==='Enter'||key===' ') && e.target?.dataset?.act) return action(e.target.dataset.act);
      action(hotkeys[key]);
    },{capture:true,signal});
    for(const type of ['click','contextmenu']) root.addEventListener(type,e=>{
      const btn=e.target.closest('button');
      if(!btn) return;
      e.preventDefault();
      if(btn.dataset.act) { if(type==='click') action(btn.dataset.act); return; }
      if(power.won || !movable(+btn.dataset.i)) return;
      cursor=+btn.dataset.i;
      turn(type==='click'?1:-1);
    },{signal});
    setup(saved);
    return ()=>close();
  };
})();
