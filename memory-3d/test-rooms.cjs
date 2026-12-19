// Run with node test-rooms.cjs. No DOM, browser, network or saved game required.
// The actual scene constructors run here. The texture paint calls are no-ops.
'use strict';
const assert = require('node:assert/strict');
const {performance} = require('node:perf_hooks');
const start = performance.now();
global.window = globalThis;
global.Path2D = class {};
const blank = () => {};
const gradient = () => ({addColorStop: blank});
global.document = {
  createElement(type) {
    assert.equal(type, 'canvas');
    return {getContext(mode) {
      assert.equal(mode, '2d');
      return {
        beginPath: blank, moveTo: blank, lineTo: blank, closePath: blank, arc: blank,
        ellipse: blank, fill: blank, stroke: blank, fillText: blank, fillRect: blank,
        strokeRect: blank, save: blank, restore: blank, translate: blank, scale: blank,
        bezierCurveTo:blank,quadraticCurveTo:blank,roundRect:blank,setLineDash:blank,rotate: blank, createLinearGradient: gradient, createRadialGradient: gradient
      };
    }};
  }
};
// Stub just the GPU boundary. Stage builds its real NPC collisions, camera,
// lights, props, animated actors and picking rays.
global.devicePixelRatio = 1;
global.addEventListener = blank;
let lastScene;
global.THREE = {...require('./vendor/three.min.js'), WebGLRenderer: class {
  constructor() { this.shadowMap = {}; }
  setPixelRatio() {}
  setSize() {}
  render(scene, camera) {
    assert(camera.matrixWorld.elements.every(Number.isFinite));
    lastScene = scene;
  }
}};
for (const file of ['story','actors','relic','garden','station','shop','furniture','house','stage']) require('./'+file+'.js');

const {House:H} = globalThis;
let sets = 0, routes = 0, faults = 0;
const pads = [[-3.18,1.9],[2.65,1.82],[2.72,1.84]];
const times = new Map();
const stage = makeStage({clientWidth:1440,clientHeight:900});

function check(label, fn) {
  try { fn(); }
  catch (error) {
    if (++faults <= 10) console.error(label, String(error.message).slice(0,220));
  }
}

function inspect(root, geometry = true) {
  root.updateMatrixWorld(true);
  let meshes = 0;
  const checked = new Set();
  root.traverse(obj => {
    assert(obj.matrixWorld.elements.every(Number.isFinite), 'invalid transform '+obj.name);
    if (obj.isMesh) meshes++;
    if (obj.morphTargetInfluences) assert(obj.morphTargetInfluences.every(Number.isFinite));
    const g = obj.geometry;
    if (!geometry || !g || checked.has(g)) return;
    checked.add(g);
    const vertices = g.attributes.position.count;
    assert(vertices > 0 && vertices < 1e6, 'invalid vertex count in '+obj.name);
    const arrays = [...Object.values(g.attributes), ...Object.values(g.morphAttributes).flat()];
    for (const attr of arrays) {
      assert.equal(attr.count, vertices, 'attribute size mismatch in '+obj.name);
      for (const n of attr.array) assert(Number.isFinite(n), 'invalid vertex in '+obj.name);
    }
    if (g.index) for (const i of g.index.array) assert(i < vertices, 'invalid index in '+obj.name);
  });
  assert(meshes, 'empty model');
}

// Use the exact click route, including its last approach when an anchor lies in furniture.
function travel(blocks, spawn, target) {
  const {x, z, id, r} = target;
  assert([x,z,r,...spawn].every(Number.isFinite) && r>0, 'invalid point '+id);
  assert(H.free(blocks,...spawn), 'blocked spawn '+spawn);
  const steps = H.path(blocks,...spawn,x,z);
  assert(steps.length < 300, 'excessive path length');
  let [a,b] = spawn, metres = 0;
  for (const [u,v] of steps) {
    assert(Number.isFinite(u) && Number.isFinite(v) && H.free(blocks,u,v), 'blocked waypoint '+[u,v]);
    assert(H.clear(blocks,a,b,u,v), 'blocked segment '+[a,b]+' to '+[u,v]);
    // Sample more finely than the pathfinder to catch furniture corner cuts.
    const length = Math.hypot(u-a,v-b);
    const count = Math.ceil(length/.01);
    for(let i=1; i<count; i++) assert(H.free(blocks,a+(u-a)*i/count,b+(v-b)*i/count), 'corner cut');
    metres += length;
    a=u; b=v;
  }
  const distance = Math.hypot(a-x,b-z);
  assert(distance < r, 'stopped '+distance.toFixed(2)+' m from '+id+' (range '+r+')');
  routes++;
  return metres;
}

function scene(phase, room, override={}) {
  const state = {...H.initial(), phase, room, ...override};
  const label = phase+'/'+room+' '+state.echoes.length;
  check(label, () => {
    const pad = phase==='lost' ? pads[H.roomIndex(room)] : undefined;
    state.pos = room==='bedroom' ? [-1.6,.85] : [0,2.45];
    stage.build(state,'play',pad);
    const blocks = stage.blocks;
    sets++;
    assert(H.objective(state), 'missing objective');
    for (const b of blocks) assert(b.length===4 && b.every(Number.isFinite) && b[2]>0 && b[3]>0);
    for (const t of [0,1.25,8.6]) {
      const ghost = pad && t ? {x:pad[0],z:pad[1],rot:.4,speed:1.5} : null;
      stage.render(t,1/60,ghost,!!ghost);
      inspect(lastScene,t===8.6);
    }
    const targets = H.targets(state);
    assert(targets.length && targets.length===new Set(targets.map(o=>o.id)).size);
    for (const target of targets) {
      const {x,z} = target;
      const point = stage.click(...stage.project(x,0,z));
      assert(point && Math.hypot(point[0]-x,point[1]-z)<.001,'incorrect floor pick '+target.id);
    }
    const spawns = [[0,2.45]];
    if (room==='bedroom') spawns.push([-1.6,.85]);
    if (room==='hall') spawns.push([0,2.4],[-3.35,-2.38],[0,-2.38],[3.35,-2.38]);
    if (['bedroom','parlour','study','kitchen','ending'].includes(room)) spawns.push([3.35,-2.38]);
    if (room==='cemetery') spawns.push([.4,2.5]);
    // Also try consecutive clicks. Passing from one desk to a shelf or a toy can
    // graze a furniture corner even if the route from the doorway is clear.
    for (const target of targets) {
      const steps = H.path(blocks,...spawns[0],target.x,target.z);
      if (steps.length) spawns.push(steps.at(-1));
    }
    for (const spawn of spawns) for (const target of targets)
      check(label+' '+spawn+' → '+target.id, () => travel(blocks,spawn,target));
    const i = H.roomIndex(room);
    if (phase==='lost' && i>=0) {
      const cue = targets.find(o=>o.id==='cue'+i);
      assert(cue, 'missing cue '+i);
      travel(blocks,[3.35,-2.38],{id:'pad',x:pad[0],z:pad[1],r:.1});
      const length = travel(blocks,pad,cue);
      assert(length/2.35 < 6, 'walk exceeds recording window');
      times.set(room,length);
    }
  });
}

for (const role of ['grace','dad','mom','grandma']) check(role, () => {
  const actor = makeActor(role);
  let frame = 0;
  for (const action of ['idle','carry','reach','sit','wave','scared','crouch','idle']) {
    const speed = action==='carry' ? 2 : action==='scared' ? 4 : 0;
    for (let k=0;k<20;k++) actor.update(++frame/60,speed,action);
    inspect(actor.root,frame===20);
  }
});
check('music box', () => {
  for (const mode of ['title','box']) {
    stage.build(H.initial(),mode);
    for(let i=0;i<6;i++) {
      stage.note(i);
      stage.render(i*.15,1/60);
      inspect(lastScene,i===0);
      const key = stage.project((i-2.5)*.075,.176,.116);
      assert.equal(stage.click(...key,true),i,'wrong key selected');
    }
  }
  const set = buildSet(H.initial(),true);
  const relic = makeRelic(set.kit);
  set.root.add(relic.root);
  for(let i=0;i<=8;i++) {
    relic.update(i/4,Math.min(1,i/3),i*.142,i<6 ? i : -1);
    for (const animate of set.animations) animate(i/4,1/60);
    inspect(set.root,i===0);
  }
});

scene('storm','bedroom');
scene('storm','bedroom',{knocked:true});
scene('storm','hall');
scene('grave','cemetery');
scene('grave','cemetery',{read:true,keeps:['ribbon']});
scene('flash','parlour');
scene('flash','parlour',{asked:true});
scene('wind','bedroom');
scene('bake','kitchen');
scene('bake','kitchen',{met:true});
for (const room of ['kitchen','hall','study']) scene('deliver',room);
for (const mark of ['star','moon']) {
  const order = H.order({mark});
  for(let turns=0;turns<=order.length;turns++) {
    const status = {turns,mark,echoes:order.slice(0,turns)};
    scene('lost','hall',status);
    assert.equal(new Set(H.rooms({...status,phase:'lost'})).size,3);
    if (turns<order.length) {
      const room = ['bedroom','kitchen','study'][order[turns]];
      scene('lost',room,status);
    } else scene('lost','parlour',status);
  }
}
scene('garden','glasshouse');
scene('garden','glasshouse',{bloom:true});
scene('garden','glasshouse',{bloom:true,sat:true});
scene('station','station');
scene('station','station',{fare:true});
scene('station','station',{fare:true,powered:true});
scene('shop','shop');
scene('shop','shop',{served:true});
scene('morning','shop');
scene('morning','shop',{open:true});
scene('morning','shop',{open:true,parcel:'cinema'});
check('family portrait',()=>{
  stage.chalk(true);
  travel(stage.blocks,[3.4,.7],{id:'chalk',x:0,z:-.54,r:.68});
  for(const wave of [false,true]){
    stage.pose(wave);stage.expose(11.5);
    inspect(lastScene);
    for(const x of [-.82,0,.82]){
      const [left,top]=stage.project(x,1.8,-1);
      assert(left>240&&left<1200&&top>0&&top<460,'camera crops a face');
    }
  }
});
scene('home','ending');
const details = [...times].map(([room,m])=>room+' '+m.toFixed(2)+' m, '+(m/2.35).toFixed(2)+' s walk / '+(m/3.85).toFixed(2)+' s run').join(', ');
console.log(sets+' room states, '+routes+' paths, 4 actors and music box, '+faults+' failures in '+Math.round(performance.now()-start)+' ms');
console.log('Pad to cue route lengths: '+details);
if(faults || times.size!==pads.length) process.exitCode=1;
