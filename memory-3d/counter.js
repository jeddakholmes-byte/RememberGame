// The button shop. A single saucer doubles as the baker's buffer between
// three cooling racks and the current paper parcel. All orders are untimed.
(() => {
  'use strict';
  const orders = [
    {
      name:'爷爷', line:'零钱忘带了。收大衣上的扣子吗？',
      rows:[[2,3],[1,0],[4,2]], want:[2,1], ribbon:0
    },{
      name:'妈妈', line:'我还得抱着花。帮我把袋口扎紧些。',
      rows:[[0,3],[2,1],[4,3]], want:[3,4,0], ribbon:1
    },{
      name:'送信人', line:'五家信箱，一家一块。第一家画着星星。',
      rows:[[1,2,4],[3,0,4],[2,1,1]], want:[0,1,3,4,2], ribbon:2
    }
  ];
  const ribbons = [['海蓝','#295379'],['莓红','#a22e37'],['蜂蜜金','#ae6612']];
  const shapes = [
    ['星星','M50 8 Q52 7 55 14 L65 35 88 37 Q95 38 90 44 L72 62 76 85 Q77 92 70 88 L50 77 29 88 Q22 92 24 84 L28 62 10 44 Q4 38 12 37 L36 35 46 13 Q48 8 50 8Z'],
    ['马蹄','M15 19 Q16 12 25 13 L36 16 Q40 17 38 23 C17 81 83 81 62 23 Q60 17 65 16 L76 13 Q84 12 85 19 C114 110 -14 110 15 19Z'],
    ['短靴','M21 14 Q20 9 26 9 H63 Q69 9 68 16 L66 27 61 29 60 49 78 57 Q91 61 88 78 L86 84 Q84 88 75 88 H27 Q19 88 21 78 L26 30 20 26Z'],
    ['爱心','M50 90 C42 82 8 60 8 36 C8 13 33 4 50 22 C68 4 92 13 92 36 C92 60 59 82 50 90Z'],
    ['麦穗','M19 85 Q11 80 20 69 C12 65 9 46 14 38 Q20 32 33 42 Q31 30 39 20 Q45 16 54 24 Q58 10 84 10 Q90 12 89 19 Q88 37 76 45 Q83 54 80 61 Q74 68 58 67 Q67 81 60 85 Q44 91 31 80 Q24 91 19 85Z'],
    ['月亮','M59 8 C16 29 52 83 91 59 C80 116 -1 92 11 42 Q18 7 59 8Z']
  ];
  const icing = [
    'M50 25 59 43 78 45 63 59 66 77 50 68 34 77 37 59 22 45 41 43Z',
    'M25 26 C8 91 92 91 75 26',
    'M30 21H59 M32 63 Q53 60 53 77 M62 76 Q65 64 75 65 M37 38H49 M36 48H48',
    'M50 77 C34 63 15 49 20 31 Q28 15 50 35 Q71 15 80 31 C85 49 66 63 50 77Z',
    'M24 76 74 23 M32 67 Q19 58 21 50 Q32 57 32 67 Q44 68 49 77 M49 49 Q40 39 44 31 Q51 38 49 49 Q60 48 69 56 M60 37 Q61 23 74 23 Q75 34 60 37',
    'M26 36 Q16 72 55 78'
  ];

  const defs = `<svg width="0" height="0" style="position:absolute" aria-hidden="true"><defs>
    <radialGradient id="ct-pastry" cx=".41" cy=".39" r=".61">
      <stop stop-color="#ffe4a0"/><stop offset=".67" stop-color="#edb25d"/>
      <stop offset=".9" stop-color="#da8741"/><stop offset="1" stop-color="#b35f2a"/>
    </radialGradient>
    <linearGradient id="ct-paper" x2=".92" y2=".17">
      <stop stop-color="#ad7133"/><stop offset=".12" stop-color="#fad896"/>
      <stop offset=".44" stop-color="#eabd70"/><stop offset=".96" stop-color="#e1ae61"/>
      <stop offset="1" stop-color="#aa6928"/>
    </linearGradient>
    <pattern id="ct-crumbs" width="23" height="24" patternUnits="userSpaceOnUse">
      <path d="M3 4h1.5m10 3h.6M8 13h.4M15 20h2" stroke-width="2" stroke-linecap="round" stroke="#9f512f" opacity=".55"/>
      <path d="M3 6h1.5M6 20h1M15 22h2" stroke-width="2" stroke-linecap="round" stroke="#fff0b4"/>
    </pattern>
    <pattern id="ct-wheat" width="18" height="26" patternUnits="userSpaceOnUse">
      <path d="M8 24V5M8 17Q0 15 3 9Q8 10 8 17M8 12Q17 11 14 4Q8 6 8 12M8 7Q3 5 8 1Q13 5 8 7" fill="#81400c"/>
    </pattern>
  </defs></svg>`;

  function biscuit(i, angle=0) {
    const d=shapes[i][1];
    return `<svg aria-hidden="true" viewBox="0 0 100 104" class="ct-cookie">
      <g transform="rotate(${angle} 50 50)" stroke-linejoin="round" stroke-linecap="round">
        <path d="${d}" transform="translate(1 5)" fill="#a45224" stroke="#672f17" stroke-width="2"/>
        <path d="${d}" fill="url(#ct-pastry)" stroke="#ffd17e" stroke-width="2"/>
        <path d="${d}" fill="url(#ct-crumbs)" opacity=".55"/>
        <path d="${icing[i]}" fill="none" transform="translate(0 2)" stroke="#a55124" stroke-width="5"/>
        <path d="${icing[i]}" fill="none" stroke="#fff8da" stroke-width="4.5"/>
      </g></svg>`;
  }
  function bow(key) {
    return `<svg aria-hidden="true" class="ct-bow" viewBox="0 0 120 58" style="color:${ribbons[key][1]}">
      <path fill="currentColor" d="M59 17 Q40 27 18 45 L32 44 30 57 Q53 42 62 23 Q74 46 100 54 L96 41 110 43 Q74 24 59 17Z"/>
      <path fill="currentColor" d="M59 17 C21 -5 3 -3 6 22 Q12 37 58 24 Q118 43 114 13 Q110 -9 59 17Z"/>
      <path d="M54 21 Q12 -1 12 18 Q18 33 54 21 M66 21 Q107 -2 109 18 Q101 31 66 21" fill="#180e0d" opacity=".34"/>
      <path d="M55 19 Q8 -11 8 15 M66 16 Q107 -9 112 12 M58 23L29 47 M60 23L91 44" fill="none" stroke="#fff0bd" opacity=".6" stroke-width="2"/>
      <rect x="52" y="11" width="17" height="19" rx="5" fill="currentColor" stroke="#582408" stroke-width="1.3"/>
      <path d="M56 14H65" stroke="#ffe9b1" stroke-width="2"/>
    </svg>`;
  }
  function parcel(order, count, ribbon) {
    return `<div class="ct-parcel" role="img" aria-label="已装 ${count} 块">
        <svg viewBox="0 0 270 146" aria-hidden="true">
          <path fill="#a06029" d="M26 31 42 15H223L246 31 234 138H39Z"/>
          <path fill="#6c361e" d="M27 32 63 21H212L246 32 219 82H53Z"/>
          <path fill="#ffdda1" d="M44 37 55 24 64 27 77 22 94 26 109 23 117 26 134 22 155 28 170 24 185 28 193 24 209 27 222 25 235 52Z"/>
        </svg>
        <div class="ct-packed">${order.want.slice(0,count).map((id,i) => biscuit(id,i%2?12:-11)).join('')}</div>
        <svg viewBox="0 0 270 146" aria-hidden="true">
          <path fill="url(#ct-paper)" stroke="#854821" d="M27 41 42 47 61 44 91 47 117 44 147 49 166 45 196 47 213 44 232 47 245 41 235 137 39 137Z"/>
          <path d="M39 137 57 119H215L235 137M57 119 51 48M215 119 220 47" stroke="#84440f" fill="none" opacity=".5"/>
          <path fill="url(#ct-wheat)" opacity=".2" d="M58 117 52 47H219L215 117Z"/>
          <path stroke="${ribbons[ribbon][1]}" stroke-width="11" d="M30 64 Q134 71 243 64"/>
          <path stroke="#fff1cc" opacity=".7" d="M30 60 Q134 67 243 60"/>
          <ellipse cx="136" cy="95" rx="41" ry="21" stroke="#934d27" stroke-width="1.4" fill="#ffedbb"/>
          <text x="136" y="100" fill="#80361f" text-anchor="middle" font-size="17" font-family="Georgia,serif" font-style="italic">Vance</text>
        </svg>
        ${bow(ribbon)}
      </div>`;
  }
  const styles = `
    #panel.counter {pointer-events:auto;background:#07151999}
    .ct-game {width:min(95vw,154vh,1240px);container-type:inline-size;font-family:var(--serif);user-select:none}
    .ct-game .ct-table {background:radial-gradient(ellipse at 32% 17%,#ffbf6b29,transparent 69%),repeating-linear-gradient(175deg,#250e050f 0 1px,transparent 1px 8px),repeating-linear-gradient(to bottom,#7e431f 0,#854624 8cqw,#613315 8.1cqw,#ad703c 8.3cqw);border:.36cqw solid #482610;box-shadow:0 1cqw 5cqw #0f08049c,0 .55cqw #32170e,inset 0 0 0 .14cqw #dda867,inset 0 0 5cqw #250806aa;border-radius:2cqw;padding:1.35cqw 2.2cqw 1.7cqw;color:#fff4d7;font-size:1.53cqw;line-height:1.4}
    .ct-game .ct-row,.ct-game .ct-top {display:flex;align-items:center;justify-content:space-between;gap:1cqw}
    .ct-game button {font:500 1.45cqw/1.25 var(--sans);border-radius:.7cqw;display:flex;align-items:center;justify-content:center;gap:.46cqw;border:.12cqw solid #f8c3857a;background:#371e16af;padding:.74cqw .98cqw;color:#ffefcd;transition:background-color .15s,box-shadow .15s}
    .ct-game button:hover,.ct-game button:focus-visible {outline:.16cqw solid #ffde96;outline-offset:.13cqw;background:#6c3b1f}
    .ct-game button.ct-guide {outline:.26cqw solid #ffe38b;outline-offset:.17cqw;box-shadow:0 0 1.5cqw #ffe799c9}
    .ct-game kbd {font-size:1.18cqw;font-weight:700;line-height:1.2;margin:0;border-color:#f9cf8399;padding:.18cqw .38cqw}
    .ct-game .ct-top {min-height:4.3cqw;text-shadow:0 2px 4px #2e0e03}
    .ct-game .ct-top h2 {font-size:2.54cqw;letter-spacing:.12em;line-height:1.4}
    .ct-game .ct-coin {display:inline-block;width:2.32cqw;height:2.32cqw;box-shadow:inset 0 0 .4cqw #47250c,0 .16cqw .2cqw #30140588;border:.14cqw solid #fbdca0;border-radius:50%;background:radial-gradient(circle,#572608 13%,transparent 16%) center/50% 50%,linear-gradient(137deg,#fff6bb,#ca8535 48%,#a55c24 53%,#ffce68);rotate:18deg}
    .ct-game .ct-coin.dim {opacity:.32;filter:grayscale(.6)}
    .ct-game .ct-main {display:grid;grid-template-columns:44fr 51fr;gap:2.45cqw;margin:1.46cqw 0}
    .ct-game .ct-rack {display:flex;position:relative;gap:.8cqw;height:32.6cqw;background:linear-gradient(106deg,#f1d8aa,#fbeac6 39%,#e9cca1);border:.7cqw solid #452c22;outline:.16cqw solid #dea262;box-shadow:0 .51cqw #311a0c,0 .72cqw 1cqw #301c1380,inset 0 .6cqw 1.4cqw #511c0e69;border-radius:1.6cqw;padding:1.05cqw}
    .ct-game .ct-tray {position:relative;flex:1;flex-direction:column-reverse;justify-content:flex-start;gap:0;border:.11cqw dashed #84512863;background:transparent;color:#5b331c;padding:0 0 .66cqw;min-width:0}
    .ct-game .ct-tray:hover,.ct-game .ct-tray:focus-visible,.ct-game .ct-tray.ct-guide {background:#fffbddbd;outline:.14cqw solid #c08238;outline-offset:.1cqw}
    .ct-game .ct-tray.ct-guide {outline:.3cqw solid #146753;box-shadow:0 .15cqw .8cqw #13625444}
    .ct-game .ct-tab {display:flex;align-items:center;justify-content:center;gap:.58cqw;width:90%;font:600 1.35cqw/1.2 var(--serif);color:#fff0c5;background:#623619;border-radius:.5cqw;min-height:3.05cqw;box-shadow:inset 0 -.18cqw #3d1f0d}
    .ct-game .ct-cookie {width:9.46cqw;height:9.46cqw;display:block;filter:drop-shadow(.14cqw .4cqw .25cqw #702c1455);flex-shrink:0}
    .ct-game .ct-tray .ct-cookie:nth-of-type(2) {width:7.99cqw;height:7.99cqw}
    .ct-game .ct-tray .ct-cookie:nth-of-type(3) {width:7.42cqw;height:7.42cqw}
    .ct-game .ct-plates {margin-top:1.82cqw;display:flex;align-items:center;justify-content:space-between;gap:1.5cqw}
    .ct-game .ct-rest {display:flex;align-items:center;justify-content:flex-start;flex:1;padding:.42cqw 1cqw .42cqw .42cqw;gap:1cqw;color:#fcdb9f;font:500 1.3cqw/1.7 var(--sans);text-align:left}
    .ct-game .ct-rest b {display:block;font:700 1.66cqw/1.6 var(--serif);color:#fff4d8}
    .ct-game .ct-dish {display:grid;place-items:center;flex-shrink:0;position:relative;width:8.85cqw;height:8.85cqw;border-radius:50%;border:.35cqw double #ac6425;background:radial-gradient(#f1dfb9 40%,#ddb988 53%,#fff9dd 56%,#f9edd0 67%,#ae8050 70%);box-shadow:0 .4cqw .36cqw #2d100898,0 0 0 .12cqw #fff6d9}
    .ct-game .ct-dish.blue {border-color:#2d637d}
    .ct-game .ct-dish .ct-cookie {width:6.9cqw;height:6.9cqw}
    .ct-game .ct-dish:empty:after {content:'✧';font-size:3cqw;color:#a87946}
    .ct-game .ct-order {position:relative;color:#4b301f;min-height:21.9cqw;padding:1.78cqw 2cqw 1.48cqw;background:repeating-linear-gradient(0deg,transparent 0 2.24cqw,#9453211c 2.26cqw 2.35cqw),linear-gradient(128deg,#fff4d8,#f8e7bf);border-radius:.36cqw;rotate:-.62deg;box-shadow:.33cqw .38cqw #c89863,.4cqw .7cqw 1cqw #35180f88}
    .ct-game .ct-order:before {content:"";position:absolute;top:-.65cqw;left:41%;width:9cqw;height:2.14cqw;background:repeating-linear-gradient(55deg,#b2813766 0 .4cqw,#dca55355 .4cqw .9cqw);rotate:3deg}
    .ct-game .ct-order h3 {font:700 2.23cqw/1.2 var(--serif);color:#2d5147;letter-spacing:.05em;margin:0}
    .ct-game .ct-order em {font:italic bold 1.58cqw Georgia;color:#ad402c;letter-spacing:.1em}
    .ct-game .ct-order p {font:500 1.65cqw/1.55 "Kaiti SC","KaiTi",var(--serif);margin:.5cqw 0 1cqw}
    .ct-game .ct-want {display:flex;gap:1.35cqw;align-items:center;border-top:.13cqw dashed #9c683c91;padding-top:1.16cqw}
    .ct-game .ct-icon {position:relative;display:grid;justify-items:center;gap:.16cqw;font:600 1.37cqw var(--serif);text-align:center;min-width:5.2cqw}
    .ct-game .ct-icon .ct-cookie {width:5.38cqw;height:5.38cqw;filter:none}
    .ct-game .ct-icon.ct-picked .ct-cookie {opacity:.33}
    .ct-game .ct-picked:after {content:"✓";font:700 4.12cqw Georgia;position:absolute;top:.5cqw;color:#1a5d4e;rotate:-12deg}
    .ct-game .ct-icon.ct-next {outline:.18cqw dashed #99542c;outline-offset:.21cqw;border-radius:.43cqw;background:#e8b3532e}
    .ct-game .ct-bow {width:7.2cqw;height:4.66cqw;display:block}
    .ct-game .ct-icon:last-child {margin-left:auto;gap:.86cqw;border-left:.12cqw dotted #844c28;padding-left:1cqw}
    .ct-game .ct-wrap {display:grid;align-items:center;grid-template-columns:1fr 1fr;gap:1.2cqw;margin:1.1cqw 0 .66cqw;min-height:15.55cqw}
    .ct-game .ct-parcel {position:relative;height:14cqw;filter:drop-shadow(.3cqw .69cqw .54cqw #3919067c)}
    .ct-game .ct-parcel>svg {position:absolute;inset:0;width:100%;height:100%}
    .ct-game .ct-parcel .ct-bow {width:40%;height:42%;left:31%;top:31%;rotate:3deg;filter:drop-shadow(.2cqw .24cqw .12cqw #411a0b5c)}
    .ct-game .ct-packed {position:absolute;display:flex;inset:0 12% auto;justify-content:center}
    .ct-game .ct-packed .ct-cookie {width:6.8cqw;height:6.8cqw;margin:0 -1.92cqw}
    .ct-game .ct-spool {height:9.3cqw;display:grid;place-items:center;gap:.25cqw;font-size:1.42cqw}
    .ct-game .ct-reels {display:flex;align-items:center;justify-content:center;gap:1.32cqw}
    .ct-game .ct-reel {position:relative;display:block;width:4.34cqw;height:4.7cqw;border-radius:29%;background:linear-gradient(95deg,#1115,#fff4 39%,transparent 57%,#17090166),repeating-linear-gradient(#3002 0 .11cqw,transparent .13cqw .29cqw),var(--roll);box-shadow:0 .21cqw .34cqw #2b0c07;border-bottom:.41cqw solid #ca8842}
    .ct-game .ct-reel:before {content:"";position:absolute;top:-.18cqw;left:-5%;width:110%;height:42%;border-radius:50%;background:radial-gradient(ellipse at center,#422307 0 18%,#e9ca86 22% 55%,#b86e2b 60%,#ffe4a2 68%)}
    .ct-game .ct-reel.active {outline:.16cqw solid #ffe5a3;outline-offset:.3cqw;translate:0 -.26cqw}
    .ct-game .ct-actions {display:flex;gap:.75cqw}
    .ct-game .ct-actions button {height:4.83cqw;flex:1}
    .ct-game .ct-actions .ct-send {flex:1.65;background:#164a42;border-color:#f2c671;font:700 1.67cqw var(--serif)}
    .ct-game .ct-send:hover {background:#266556}
    .ct-game .ct-message {border-top:.12cqw solid #dab26985;padding-top:1.13cqw;display:flex;align-items:center;justify-content:center;min-height:3.74cqw;text-shadow:0 .1cqw .3cqw #38160a;font-size:1.57cqw;letter-spacing:.033em;color:#fff3d1}
    @media(prefers-reduced-motion:no-preference){
      @keyframes ct-arrive {from{transform:translateY(-1.7cqw) rotate(-4deg);opacity:.3}to{transform:none;opacity:1}}
      @keyframes ct-pick {from{transform:translate(-2.8cqw,-2cqw) rotate(-12deg)}to{transform:none}}
      @keyframes ct-knock {30%{transform:translateX(-.4cqw)}70%{transform:translateX(.4cqw)}}
      .ct-game .ct-new {animation:ct-arrive .34s ease-out}
      .ct-game .ct-drop .ct-cookie:last-child {animation:ct-pick .24s ease-out}
      .ct-game .ct-error {animation:ct-knock .26s}
    }
  `;
  const empty = () => ({front:[0,0,0], saucer:null, packed:0});
  const frontOf = (order, board, lane) => order.rows[lane][board.front[lane]];
  // A move takes the front pastry from one lane or the small saucer. The
  // sequence of moves reconstructs the board for undo, save and restore.
  function take(order, board, source) {
    const lane = Number(source)-1;
    const next = order.want[board.packed];
    const cookie = source==='q' ? board.saucer : frontOf(order,board,lane);
    if (cookie==null || next==null) return null;
    const b={...board, front:board.front.slice()};
    if (source==='q') {
      if (cookie!==next) return null;
      b.saucer=null;
    } else {
      b.front[lane]++;
      if (cookie!==next) {
        if (b.saucer!==null) return null;
        b.saucer=cookie;
        return b;
      }
    }
    b.packed++;
    return b;
  }
  function replay(order, moves) {
    let board=empty();
    for (const m of moves) {
      if (!['1','2','3','q'].includes(m)) return null;
      board=take(order,board,m);
      if (!board) return null;
    }
    return board;
  }
  // Test legal continuations, always trying the saucer and direct picks first.
  // There are at most six picks per order and every step consumes a resource.
  function plan(order, b) {
    if (b.packed===order.want.length) return !!(b.saucer===null);
    const moves=['q','1','2','3'].map(k=>[k,take(order,b,k)]).filter(([,p])=>p);
    moves.sort((a,b)=>b[1].packed-a[1].packed);
    for (const [key,after] of moves) if (plan(order,after)) return key;
    return false;
  }

  window.startCounter = function startCounter(ui,done,back,state,onSave,easy,mark) {
    const root=document.createElement('div');
    const events=new AbortController();
    const {signal}=events;
    root.className='ct-game';
    ui.appendChild(root);
    let guest=Number.isInteger(state?.guest) && orders[state.guest] ? state.guest : 0;
    let order=orders[guest];
    let moves=Array.isArray(state?.moves)&&state.moves.length<=10 ? state.moves.slice() : [];
    if (!replay(order,moves)) moves=[];
    let ribbon=[0,1,2].includes(state?.ribbon) ? state.ribbon : 0;
    let perfect=state?.perfect!==false;
    let message='', error=false, hint=false;
    let board=replay(order,moves);
    const save=()=>onSave?.({guest,moves:moves.slice(),ribbon,perfect});
    const full=()=>board.packed===order.want.length;
    const close=()=>{events.abort();root.remove()};
    const sound=key=>window.score?.sfx(key);
    function assist() {
      const key=plan(order,board);
      if (!key) return ['z','这条路走不通了。把刚才那一块放回去。'];
      if (key===true) return ribbon===order.ribbon ? ['e','袋口系好了。递给'+order.name+'吧。'] :
        ['r','把丝带换成'+ribbons[order.ribbon][0]+'色。'];
      if (key==='q') return ['q','轮到小碟里的'+shapes[board.saucer][0]+'了。'];
      const id=frontOf(order,board,+key-1);
      return [key,'拿第 '+key+' 列的'+shapes[id][0]+(id===order.want[board.packed]?'，放进纸袋。':'，先搁在小碟里，露出后面那块。')];
    }
    function instructions() {
      if (full()) {
        if (board.saucer!==null) return '小碟还剩一块。撤回几步，换个顺序试试。';
        return ribbon===order.ribbon ? '丝带也配好了。把纸袋递给'+order.name+'吧。' :
          '饼干装好了。按 R 换成订单上的'+ribbons[order.ribbon][0]+'色丝带。';
      }
      if (board.saucer!==null) return board.saucer===order.want[board.packed]
        ? '现在可以按 Q 把小碟里的'+shapes[board.saucer][0]+'装袋了。'
        : '小碟一次只能放一块。下一块要拿'+shapes[order.want[board.packed]][0]+'。';
      if (guest===0) return '照订单从左往右装袋。点一列，或按 1、2、3 拿最前面的饼干。';
      return '想拿后面那块？先拿走前面的。没轮到的饼干会暂放在小碟里。';
    }
    function button(key,body,cls='',guide='') {
      return `<button type="button" class="${cls}${key===guide?' ct-guide':''}" data-act="${key}">${body}</button>`;
    }
    function draw(effect='') {
      const [guide,tip]=hint||easy?assist():['',''];
      const keepFocus=document.activeElement?.dataset?.act;
      const lanes=order.rows.map((row,i)=>{
        const id=frontOf(order,board,i);
        const list=row.slice(board.front[i]).map((k,j)=>biscuit(k,[-9,8,-6][(i+j)%3])).join('');
        return button(String(i+1),`<span class="ct-tab"><kbd>${i+1}</kbd>${id===undefined?'空架':shapes[id][0]}</span>`+list,'ct-tray',guide);
      }).join('');
      const slip=order.want.map((id,i)=>
        `<div class="ct-icon ${i<board.packed?'ct-picked':i===board.packed?'ct-next':''}">
           ${biscuit(id)}${shapes[id][0]}
         </div>`).join('');
      const coins=orders.map((_,i)=>`<i class="ct-coin${i<guest?'':' dim'}"></i>`).join('');
      const reels=ribbons.map(([,color],i)=>`<i class="ct-reel${i===ribbon?' active':''}" style="--roll:${color}"></i>`).join('');
      const dish=board.saucer===null?'':biscuit(board.saucer,8);
      root.innerHTML=`<style>${styles}</style>${defs}
        <div class="ct-table">
          <div class="ct-top">
            <h2>万斯烘焙店</h2>
            <div class="ct-row">第 ${guest+1} / 3 单　${coins}</div>
            <div class="ct-row">
              ${button('h','<kbd>H</kbd> 问奶奶')}
              ${button('exit','<kbd>Esc</kbd> 收起')}
            </div>
          </div>
          <div class="ct-main">
            <div>
              <div class="ct-rack">${lanes}</div>
              <div class="ct-plates">
                ${button('q',`<span class="ct-dish">${dish}</span>
                  <span><b>小碟</b><kbd>Q</kbd> 取回</span>`,'ct-rest'+(effect==='rest'?' ct-drop':''),guide)}
                <div class="ct-rest"><span class="ct-dish blue">${biscuit(mark==='moon'?5:0,-9)}</span>
                  <span><b>给爸爸</b>留到打烊</span>
                </div>
              </div>
            </div>
            <div>
              <div class="ct-order ${effect==='new'?'ct-new':''}">
                <div class="ct-row"><h3>${order.name}的订单</h3><em>No. 00${guest+1}</em></div>
                <p>“${order.line}”</p>
                <div class="ct-want">${slip}
                  <div class="ct-icon">${bow(order.ribbon)}${ribbons[order.ribbon][0]}丝带</div>
                </div>
              </div>
              <div class="ct-wrap ${effect==='pack'?'ct-drop':''}">
                ${parcel(order,board.packed,ribbon)}
                ${button('r',`<span class="ct-reels">${reels}</span><span><kbd>R</kbd> 换丝带　${ribbons[ribbon][0]}</span>`,'ct-spool',guide)}
              </div>
              <div class="ct-actions">
                ${button('z','<kbd>Z</kbd> 撤回','',guide)}
                ${button('t','<kbd>T</kbd> 重做')}
                ${button('e','<kbd>E</kbd> 递给'+order.name,'ct-send',guide)}
              </div>
            </div>
          </div>
          <div class="ct-message ${error?'ct-error':''}" role="status">${message||tip||instructions()}</div>
        </div>`;
      if (keepFocus) root.querySelector('[data-act="'+keepFocus+'"]')?.focus({preventScroll:true});
    }
    function reject(text) {
      error=true; message=text;
      sound('wrong'); draw();
    }
    function act(k) {
      if (signal.aborted) return;
      error=false; message=''; hint=false;
      let effect='';
      if (k==='exit') {save();close();back();return}
      if (k==='h') {hint=true;sound('page');draw();return}
      if (k==='e') {
        if (!full()) return reject('纸袋里还差'+(order.want.length-board.packed)+'块。');
        if (board.saucer!==null) return reject('小碟里还有饼干。撤回几步，再把它收好。');
        if (ribbon!==order.ribbon) {
          perfect=false;save();
          return reject('丝带拿错了。按 R 换成'+ribbons[order.ribbon][0]+'色。');
        }
        sound('correct');
        if (guest===orders.length-1) { close();done({perfect});return }
        guest++;order=orders[guest];moves=[];ribbon=0;effect='new';
      } else if (k==='r') {
        ribbon=(ribbon+1)%ribbons.length;
        sound('page');
      } else if (k==='z'||k==='t') {
        if (k==='z' && !moves.length) return reject('还没拿饼干。');
        if (moves.length) perfect=false;
        if (k==='z') moves.pop();
        else {moves=[];ribbon=0}
        sound('page');
      } else {
        const next=take(order,board,k);
        if (!next) {
          if (full()) return reject(instructions());
          if (k==='q') return reject(board.saucer===null?'小碟是空的。':'还没轮到这块。先拿'+shapes[order.want[board.packed]][0]+'。');
          if (frontOf(order,board,+k-1)===undefined) return reject('这一列拿空了。');
          return reject('小碟放不下两块。找找'+shapes[order.want[board.packed]][0]+'，或按 Z 撤回。');
        }
        moves.push(k);
        if (board.packed===next.packed) {effect='rest';sound('pick')}
        else {effect='pack';window.score?.note([0,1,3,4,5][board.packed])}
        if (!plan(order,next)) message='这块占住了小碟。按 Z 放回去，再换一列试试。';
      }
      board=replay(order,moves);
      save();draw(effect);
    }

    const shortcuts={Escape:'exit',KeyH:'h',KeyT:'t',KeyZ:'z',Backspace:'z',KeyR:'r',KeyQ:'q',
      KeyE:'e',Enter:'e',NumpadEnter:'e',Space:'e',Digit1:'1',Digit2:'2',Digit3:'3',Numpad1:'1',Numpad2:'2',Numpad3:'3'};
    window.addEventListener('keydown',ev=>{
      if (ev.altKey||ev.ctrlKey||ev.metaKey) return;
      ev.stopImmediatePropagation();
      const k=shortcuts[ev.code];
      if (!k) return;
      ev.preventDefault();
      if (!ev.repeat) act(k);
    },{capture:true,signal});
    root.addEventListener('click',ev=>{
      const target=ev.target.closest('button[data-act]');
      if (target) act(target.dataset.act);
    },{signal});
    draw('new');
    return close;
  };
})();
