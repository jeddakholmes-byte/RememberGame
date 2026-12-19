(() => {
'use strict';
const T=THREE,V=T.Vector3,pi=Math.PI;
const {sin,cos,min,max}=Math;
function release(scene){
  const textures=new Set(),materials=new Set(),geometry=new Set();
  scene.traverse(o=>{
    if(o.geometry&&!o.isSprite)geometry.add(o.geometry);
    if(o.material)for(const m of [].concat(o.material)){
      materials.add(m);for(const v of Object.values(m))if(v?.isTexture)textures.add(v);
    }
    if(o.shadow)o.shadow.dispose();
    if(o.isInstancedMesh)o.dispose();
  });
  for(const resource of [...textures,...materials,...geometry])resource.dispose();
}
function character(role,x,z,rotation=0,pose='idle',ghost=false) {
  const actor=makeActor(role);
  actor.root.position.set(x,0,z);
  actor.root.rotation.y=rotation;
  actor.pose=pose;actor.speed=0;
  if(ghost){
    const mat=new T.MeshBasicMaterial({color:0x7ffbff,opacity:.24,transparent:true,depthWrite:false,blending:T.AdditiveBlending});
    actor.root.traverse(o=>{if(o.isMesh){o.material=mat;o.castShadow=false}});
  }
  actor.update(0,0,pose);
  return actor;
}
function tray(actor,mark){
  function disk(color,r,h,y) {
    const obj=new T.Mesh(new T.CylinderGeometry(r,r,h,36),new T.MeshStandardMaterial({color}));
    actor.root.add(obj);obj.position.set(0,y,.295);obj.castShadow=true;
  }
  disk(0x25577f,.224,.026,.616);disk(0xffe4ae,.198,.012,.636);
  const shape=new T.Shape();
  if(mark==='moon'){
    shape.absarc(0,0,.142,.89,Math.PI*2-.89);shape.absarc(.083,0,.112,-1.524,1.524,true);
  }else for(let i=0;i<10;i++){
    const v=i*pi/5,r=i%2?.075:.161;
    shape[i?'lineTo':'moveTo'](r*sin(v),r*cos(v));
  }
  shape.closePath();
  const cookie=new T.Mesh(new T.ExtrudeGeometry(shape,{depth:.024,bevelSegments:2,bevelSize:.006,bevelThickness:.005}),new T.MeshStandardMaterial({color:0xe99b3b}));
  cookie.position.set(0,.649,.295);cookie.rotation.x=-pi/2;actor.root.add(cookie);
}
window.makeStage=function(canvas) {
  const renderer=new T.WebGLRenderer({canvas,antialias:true,alpha:false,powerPreference:'default'});
  renderer.shadowMap.enabled=true;renderer.shadowMap.type=T.PCFSoftShadowMap;
  renderer.toneMapping=T.ACESFilmicToneMapping;
  const camera=new T.PerspectiveCamera(38,1,.035,55),ray=new T.Raycaster();
  const playerPlane=new T.Plane(new V(0,1,0),0);
  const v=new V(),target=new V(),eye=new V(),origin=new V(),position=new V();
  let portrait=false,markRing,scene,set,grace,father,echo,cast,relic,sun,mode,focus,seat,pad,figures=[],sparks=[],state;
  let angle=0,zoom=1,open=0,pulse=0,active=-1,turn=0,wind=0,ready=false;
  const width=()=>canvas.clientWidth,height=()=>canvas.clientHeight;
  function resize(){
    camera.aspect=width()/height();
    renderer.setPixelRatio(min(1.6,devicePixelRatio,Math.sqrt(2150000/(width()*height()))));
    renderer.setSize(width(),height(),false);camera.updateProjectionMatrix();
  }
  window.addEventListener('resize',resize);resize();
  // A strip of pale windows gives brass and enamel reflected highlights.
  const data=new Uint8Array(256*128*4);
  for(let i=0;i<256*128;i++){
    const x=i%256,y=i>>8,n=(x%56<17&&y>49&&y<108)?228:(y>67?101:37);
    data.set([n,Math.floor(n*.92),Math.floor(n*.85),255],i*4);
  }
  const env=new T.DataTexture(data,256,128);env.mapping=T.EquirectangularReflectionMapping;env.needsUpdate=true;
  function put(actor){
    set.root.add(actor.root);cast.push(actor);
    if(actor!==echo)set.shade(0,0,.97,.55,.028,actor.root);
    return actor;
  }
  function build(s,view='play',padPos=null){
    if(scene)release(scene);
    portrait=false;markRing=null;state=s;mode=view;ready=false;focus=null;seat=false;
    angle=0;zoom=1;open=0;turn=0;wind=0;pulse=0;active=-1;
    cast=[];figures=[];sparks=[];echo=pad=grace=father=relic=null;
    const close=mode!=='play',id=s.room;
    scene=new T.Scene();
    set=buildSet(s,close);scene.add(set.root);
    const {night,storm}=set,day=!night&&id!=='cemetery',garden=id==='glasshouse',fog=garden?0xfde8bf:id==='cemetery'?0x8da0ae:night?0x152639:0x502f2d;
    scene.background=new T.Color(close?0x142833:fog);scene.environment=env;
    if(!close)scene.fog=new T.Fog(fog,14.3,garden?26:22);
    renderer.toneMappingExposure=close?1.24:night?1.05:1.12;
    scene.add(new T.HemisphereLight(close?0xffe9cd:day?0xfff4da:0xb7daff,day?0xb88066:0x816080,close?1.02:night?.78:1.47));
    sun=new T.DirectionalLight(close?0xffdfa6:day?0xffe4b5:0xadd7ff,close?1.92:night?1.03:2.04);
    sun.position.set(...(close?[-2,3,2]:[-4.1,8,2.8]));sun.castShadow=true;
    const range=close?1.3:7.2;
    Object.assign(sun.shadow.camera,{left:-range,right:range,top:range,bottom:-range,near:.1,far:25});
    const shadowSize=close?1024:1280;sun.shadow.mapSize.set(shadowSize,shadowSize);sun.shadow.bias=-.00028;sun.shadow.normalBias=close?.0015:.018;
    scene.add(sun);
    const rim=new T.DirectionalLight(day?0xffcf7b:0x86c4ff,close?1.1:night?.78:1.22);
    rim.position.set(3,4,-5);scene.add(rim);
    function addBox(x,y,z){
      relic=makeRelic(set.kit);relic.root.position.set(x,y,z);set.root.add(relic.root);
      set.shade(x,z,.914,.5,y+.004);
    }
    if(close){addBox(0,0,0);open=view==='title'?.33:.94;return}
    grace=put(character('grace',s.pos[0],s.pos[1],s.room==='bedroom'?.55:pi));
    if(s.phase==='deliver')tray(grace,s.mark);
    function person(role,x,z,rot,pose='idle',solid=true){
      const a=put(character(role,x,z,rot,pose));
      if(solid)set.blocks.push([x,z,.439,.439]);
      if(role==='dad')father=a;
      figures.push(a);return a;
    }
    if(id==='station')person('dad',1.6,.36,-.74);
    if(id==='shop'){
      if(s.phase==='morning'){
        person('mom',-1.4,-1,.6);
        person('dad',1.38,-1,-.56);
        markRing=new T.Mesh(new T.RingGeometry(.651,.706,60),
          new T.MeshBasicMaterial({color:0xffe7a5,transparent:true,opacity:.84,side:T.DoubleSide}));
        markRing.rotation.x=-pi/2;markRing.position.set(0,.038,-.54);
        markRing.visible=false;set.root.add(markRing);
      }else person('grandma',-1.4,-1,.68);
    }
    if(id==='cemetery')person('dad',0,-.85,-1.21,'idle');
    if(id==='kitchen'&&s.phase!=='lost')person('grandma',-2.48,-.56,.98);
    if(id==='study'&&s.phase==='deliver')person('dad',1.12,-1.32,-.53);
    if(id==='parlour'){
      if(s.phase==='flash'){
        person('grandma',-.92,-.32,1.76);person('mom',-3.17,1.38,1.43);person('dad',2.39,-2.05,-.95);
      }else{
        person('dad',3.33,-2.11,-.71,'idle',false);addBox(-3.42,1.41,-2.84);
        const aura=set.glow(0,1,0,3.63,0xb73933,.57);father.root.add(aura);
      }
    }
    if(id==='bedroom'&&s.phase==='wind')addBox(.22,.84,-2.37);
    if(id==='glasshouse'){
      person('grandma',-1.18,-.94,.27,'sit',false);addBox(1.35,.68,-.91);
    }
    if(id==='ending')person('dad',-.51,-.74,.37,'sit',false);
    if(padPos){
      const [x,z]=padPos;
      pad=new T.Group();pad.position.set(x,.032,z);set.root.add(pad);
      const brass=new T.MeshStandardMaterial({color:0xe0a862,metalness:.62,roughness:.28});
      const base=new T.Mesh(new T.CylinderGeometry(.615,.67,.031,64),brass);pad.add(base);
      const rings=new T.MeshBasicMaterial({color:0xffc659});
      function ring(radius,thickness,m){
        const o=new T.Mesh(new T.RingGeometry(radius-thickness,radius,64),m);
        o.rotation.x=-pi/2;o.position.y=.02+radius*.001;pad.add(o);
      }
      ring(.577,.576,new T.MeshStandardMaterial({color:0x173c4b}));
      for(const radius of [.532,.462,.22])ring(radius,.019,rings);
      for(let i=0;i<12;i++){
        const a=i*pi/6;
        const dot=new T.Mesh(new T.OctahedronGeometry(.052),rings);
        dot.scale.y=.37;dot.position.set(.34*sin(a),.027,.34*cos(a));pad.add(dot);
      }
      pad.userData.rings=rings;
      pad.userData.light=set.glow(x,.14,z,2.3,0xffbc46,.59);
      echo=character('grace',x,z,0,'idle',true);put(echo);echo.root.visible=false;
    }
    const circuit=House.circuit(s);
    for(const [i,at] of [circuit?.first,circuit?.answer].entries()){
      if(!at)continue;
      const [x,z]=at;
      const plate=new T.Group();plate.position.set(x,.04,z);set.root.add(plate);
      const accent=i?0x79edfc:0xffc96e;
      const disc=new T.Mesh(new T.CylinderGeometry(.51,.56,.039,36),new T.MeshStandardMaterial({color:0x183644}));
      plate.add(disc);
      for(const radius of [.48,.38]){
        const ring=new T.Mesh(new T.RingGeometry(radius-.024,radius,42),new T.MeshBasicMaterial({color:accent,side:T.DoubleSide}));
        ring.rotation.x=-pi*.5;ring.position.y=.023;plate.add(ring);
      }
      const shaft=set.glow(x,.14,z,1.7,accent,.77);
      set.animations.push(t=>{shaft.material.opacity=.58+.22*sin(t*3)});
    }
    for(const t of House.targets(s)){
      if(['boots','pear'].includes(t.id)){
        const photo=new T.Group();photo.name=t.id;set.root.add(photo);photo.position.set(t.x,.045,t.z);
        photo.rotation.y=t.id==='pear'?.29:-.35;
        const part=(col,x,y,z,w,d)=>{
          const o=new T.Mesh(new T.BoxGeometry(w,.009,d),new T.MeshStandardMaterial({color:col}));
          o.position.set(x,y,z);photo.add(o);
        };
        part(0xffecbb,0,0,0,.66,.53);part(0x463335,0,.011,-.023,.59,.407);
        part(0x947157,0,.021,-.087,.55,.23);
        for(const x of [-.083,.086]){
          part(0x473432,x,.036,0,.105,.218);
          part(0xe2b281,x,.047,-.104,.086,.073);
        }
      }
      const spark=set.glow(t.x,t.y,t.z+.17,t.primary?.83:.38,t.primary?0xffce67:0xfff0c5,.72);
      spark.name=t.id;sparks.push(spark);
    }
  }
  function hidePrint(name){
    const p=set.root.getObjectByName(name);
    if(p)p.visible=false;
    for(const spark of sparks)if(spark.name===name)spark.visible=false;
    if(state.photos?.length===2&&father)father.pose='reach';
  }
  function sit(value){seat=value;if(!value)return;
    grace.root.position.set(...(state.room==='ending'?[.39,0,-.69]:[-.17,0,-.89]));
    grace.root.rotation.y=-.44;grace.pose='sit';
  }
  function direct(t,dt){
    const close=mode!=='play', title=mode==='title',a=camera.aspect;
    if(close){
      const s=title?max(1.08,1.75/a):max(1.07,1.12/a),side=title?.263*min(1.3,a/1.61):0;
      target.set(-side,.231,side*.46);eye.set(.425+.066*sin(t*.22),.496+cos(t*.3)*.021,1.02).multiplyScalar(s);
      if(!title){target.set(0,.19,.02);eye.set(.055,.693,.905).multiplyScalar(s)}
      eye.add(target);
    }else if(portrait){
      target.set(0,1.04,-.88);
      eye.set(0,.27,3.84).multiplyScalar(max(1,1.53/a)).add(target);
    }else if(focus||seat){
      const g=grace.root.position;
      if(seat)target.set(-.38,.93,-.7);
      else target.set((focus.x+g.x)/2,.94,(focus.z+g.z)/2);
      eye.set(.87,1.42,4.69).multiplyScalar(max(1,1.36/a)).add(target);
    }else{
      const g=grace.root.position;
      const yaw=.128+angle;
      target.set(g.x*.38,.9,g.z*.395-.32);
      eye.set(10.48*sin(yaw),6.17,10.48*cos(yaw)).multiplyScalar(max(1,1.48/a)*zoom).add(target);
    }
    const ease=ready?1-Math.exp(-dt*(close?2.2:4.6)):1;
    position.lerp(eye,ease);origin.lerp(target,ease);ready=true;
    camera.position.copy(position);camera.lookAt(origin);camera.updateMatrixWorld();
  }
  function render(t,dt,ghost,charged,panic=0){
    if(!set)return;
    set.animations.forEach(f=>f(t,dt));
    if(relic){
      turn+=dt*(mode==='title'?.053:.029);
      wind*=Math.exp(-dt*3.6);turn+=dt*wind;
      open+=(.961-open)*(1-Math.exp(-dt*1.6));
      pulse-=dt;relic.update(t,open,turn,pulse>0?active:-1);
    }
    if(echo){
      echo.root.visible=!!ghost;
      if(ghost){echo.root.position.set(ghost.x,0,ghost.z);echo.root.rotation.y=ghost.rot;echo.speed=ghost.speed}
      const c=charged?0x65ffed:0xffc765;
      pad.userData.rings.color.setHex(c);pad.userData.light.material.color.setHex(c);
    }
    for(const a of cast)a.update(t,a.speed,a.pose);
    for(const [i,spark] of sparks.entries())spark.material.opacity=.65+.25*sin(i+t*2);
    if(state.phase==='lost'&&mode==='play'){
      sun.intensity=.92+.087*sin(t*2.72)-panic*.38;
      if(state.room==='hall')set.lights.forEach((l,i)=>l.intensity=3.5+.64*sin(t*4+i*3)+.35*sin(t*13.51));
    }
    direct(t,dt);renderer.render(scene,camera);
  }
  function project(x,y,z){v.set(x,y,z).project(camera);return [(v.x+1)*.5*width(),(1-v.y)*.5*height()]}
  function click(x,y,key=false){
    ray.setFromCamera({x:x/width()*2-1,y:1-y/height()*2},camera);
    playerPlane.constant=key?-.176:0;
    if(!ray.ray.intersectPlane(playerPlane,v))return null;
    if(key)return Math.abs(v.x)<.225&&Math.abs(v.z-.116)<.056?Math.floor(v.x/.075+3):null;
    return [v.x,v.z];
  }
  // Stage a real shot from the shop. Render and copy it within the same frame.
  function pose(wave){
    portrait=true;ready=false;markRing.visible=false;
    for(const o of sparks)o.visible=false;
    grace.root.position.set(0,0,-.54);
    for(const [i,a] of [grace,...figures].entries()){
      a.root.rotation.y=[0,.21,-.21][i];
      a.root.position.x=[0,-.82,.82][i];
      a.speed=0;
      a.pose=(wave?i!==1:i===1)?'wave':'idle';
    }
  }
  return {build,render,project,click,sit,hidePrint,pose,
    chalk(show){if(markRing)markRing.visible=show},
    expose(t){render(t,0,null,false);return canvas},
    note(i){active=i;pulse=.43;wind+=.63},
    focus(point){focus=point},
    pan(dx,dy){angle=max(-.56,min(.48,angle+dx));zoom=max(.76,min(1.12,zoom+dy))},
    get yaw(){return angle+.128},get blocks(){return set.blocks},get hero(){return grace},get dad(){return father},
    get mode(){return mode},get seated(){return seat}
  };
};
})();
