// Run the same inputs as walkthrough.tmp.html without a browser or a GPU.
// No assertions about CSS, sound or pixels. Each callback advances game time.
require('./test-route.cjs');
const path=require('node:path'),fs=require('node:fs'),vm=require('node:vm');
const dir=__dirname;
const source=file=>fs.readFileSync(path.join(dir,file),'utf8');
global.window=globalThis;
const noop=()=>{},gradient=()=>({addColorStop:noop});
const ctx=new Proxy({createLinearGradient:gradient,createRadialGradient:gradient},{get:(obj,k)=>obj[k]||noop});
const ids={},listeners={};
class Element {
 constructor(tag){
   this.tagName=tag;this.style={};this.dataset={};this.classList={add:noop,remove:noop,toggle:noop};
   this.clientWidth=1350;this.clientHeight=760;this.children=[];this.els={};
 }
 getContext(){return ctx}
 append(o){this.children.push(o)}
 appendChild(o){this.append(o)}
 replaceChildren(...objs){this.children=objs;this.els={}}
 get firstChild(){return this.children[0]}
 set innerHTML(html){
   this.replaceChildren();
   const parents=[this];
   for(const [tag,close,type,attrs] of html.matchAll(/<(\/?)([\w-]+)\b([^>]*)>/g)){
     if(close){if(parents.length>1)parents.pop();continue}
     const el=new Element(type);
     parents.at(-1).append(el);
     const selectors=[type];
     for(const [,name,val] of attrs.matchAll(/([\w-]+)="([^"]*)"/g)){
       if(name==='class')selectors.push(...val.split(' ').map(c=>'.'+c));
       if(name==='id')ids[val]=el;
       if(name.startsWith('data-'))selectors.push('['+name+'="'+val+'"]');
     }
     for(const parent of parents)for(const key of selectors)parent.els[key]??=el;
     if(!attrs.endsWith('/')&&!['br','hr','img','input','path','rect','line','circle','ellipse','stop','use','polygon','polyline'].includes(type))parents.push(el);
   }
 }
 querySelector(name){return this.els[name]||null}
 focus(){}
 setAttribute(){}
 toDataURL(){return 'data:image/jpeg;base64,R0FNRA=='}
 click(){if(this.onclick)this.onclick()}
 remove(){}
 addEventListener(){}
}
global.document={createElement:t=>new Element(t),getElementById:id=>ids[id],body:new Element('body'),addEventListener:noop};
for(const [,tag,id] of source('index.html').matchAll(/<(\w+) id="(\w+)"/g))ids[id]=new Element(tag);
ids.room.replaceChildren(...['small','h2','div'].map(t=>new Element(t)));
Object.defineProperty(document,'title',{set:s=>{console.log(s);if(s.startsWith('PASSED'))process.exit(0);if(s.startsWith('FAILED'))realTimeout(()=>process.exit(1),5)}});
global.addEventListener=(k,fn,o={})=>{
 const queue=listeners[k]??=[];queue[o.capture?'unshift':'push']({fn,o});
};
global.KeyboardEvent=class {constructor(type,d){this.type=type;Object.assign(this,d)}preventDefault(){}stopImmediatePropagation(){this.stopped=true}};
global.dispatchEvent=e=>{for(const {fn,o} of [...listeners[e.type]])if(!e.stopped&&!o.signal?.aborted)fn(e)};
global.localStorage={setItem(k,v){this[k]=v},getItem(k){return this[k]},removeItem(k){delete this[k]}};
global.score={unlock:noop,mute:noop,sfx:noop,room:noop,pause:noop,note:noop};
global.devicePixelRatio=1; global.Path2D=class{};
global.THREE={...require(dir+'/vendor/three.min.js'),WebGLRenderer:class {constructor(){this.shadowMap={}}setPixelRatio(){}setSize(){}render(){}}};
let sim=0;
global.requestAnimationFrame=callback=>realTimeout(()=>{sim+=40;callback(sim)},1);
const realTimeout=setTimeout;
global.setTimeout=(fn,delay)=>realTimeout(fn,delay>200?Math.max(18,delay/10):Math.min(8,delay));
for(const [,file] of source('index.html').matchAll(/<script src="([\w-]+)\.js"/g)){
 if(file!=='audio'&&file!=='game')require(path.join(dir,file+'.js'));
}
realTimeout(()=>{console.error('Route timed out');process.exit(1)},100000);
const script=source('walkthrough.tmp.html').split('<script>').at(-1).split('</script>')[0];
vm.runInThisContext(script);
