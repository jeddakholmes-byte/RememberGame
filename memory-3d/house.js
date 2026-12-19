// The house is built at one scale, including the tiny set used for close-ups.
(() => {
'use strict';
const T=THREE, PI=Math.PI, {sin,cos}=Math;
function texture(w,h,draw){
  const canvas=document.createElement('canvas');canvas.width=w;canvas.height=h;
  const ctx=canvas.getContext('2d');draw(ctx,w,h);
  const tex=new T.CanvasTexture(canvas);tex.colorSpace=T.SRGBColorSpace;tex.anisotropy=4;
  return tex;
}
function grain(c,w,h,rand,n=3000) {
  for(let i=0;i<n;i++){
    c.fillStyle=rand()<.5?'#fff0ce17':'#20132e1a';
    c.fillRect(rand()*w,rand()*h,rand()*2+1,.72);
  }
}
function cloth(c,w,h,rand){
  c.fillStyle='#7e3232';c.fillRect(0,0,w,h);
  for(const [i,v] of [[10,'#e0a65b'],[26,'#394b50'],[62,'#b87943'],[68,'#ebc78b'],[78,'#4d2730']]){
    c.lineWidth=i===26?26:6;c.strokeStyle=v;c.strokeRect(i,i,w-2*i,h-2*i);
  }
  function rhomb(x,y,l,fill){
    c.beginPath();c.moveTo(x,y-l);c.lineTo(x+l,y);c.lineTo(x,y+l);c.lineTo(x-l,y);c.closePath();c.fillStyle=fill;c.fill();
  }
  for(let i=0;i<16;i++)for(let j=0;j<10;j++){
    const x=107+i*54,y=100+j*49;
    rhomb(x,y,18,'#602c31');rhomb(x,y,7,'#ce8352');
    for(let a=0;a<4;a++)rhomb(x+17*sin(a*PI/2),y+17*cos(a*PI/2),3,'#ddb979');
  }
  for(const x of [w/2-258,w/2,w/2+258]){
    const scale=x===w/2?1:.67;
    for(const [d,col] of [[183,'#d99b59'],[174,'#412733'],[146,'#476466'],[117,'#dfa765'],[104,'#7f3431'],[69,'#542735'],[48,'#d79b52']])rhomb(x,h/2,d*scale,col);
    for(let a=0;a<8;a++){
      rhomb(x+79*scale*sin(a*PI/4),h/2+79*scale*cos(a*PI/4),15*scale,'#e6bd74');
    }
  }
  for(let i=0;i<62;i++)for(const y of [26,h-26])rhomb(i*16+22,y,6,'#e7c187');
  grain(c,w,h,rand,50000);
}
function wall(c,w,h,rand){
  c.fillStyle='#fff9dd';c.fillRect(0,0,w,h);
  for(let i=0;i<4;i++)for(let j=0;j<4;j++){
    c.save();c.translate(i*64+32,j*64+32);
    c.strokeStyle='#754d354d';c.lineWidth=1;c.beginPath();c.moveTo(0,-32);c.lineTo(-32,0);c.lineTo(0,32);c.lineTo(32,0);c.closePath();c.stroke();
    for(let a=0;a<4;a++){c.rotate(PI/2);c.beginPath();c.ellipse(0,9,3,9,0,0,PI*2);c.fillStyle='#493a3030';c.fill()}
    c.restore();
  }
  grain(c,w,h,rand);
}
function batch(root) {
  // Merge static parts with the same finish. Keep moving parts and transparent details separate.
  const sets=new Map();
  root.updateMatrixWorld(true);
  function find(obj){
    if(obj.userData.dynamic)return;
    if(obj.isMesh&&!obj.isInstancedMesh&&!Array.isArray(obj.material)&&!obj.material.transparent&&obj.geometry.attributes.normal){
      const m=obj.material;
      const k=[m.type,m.map?.uuid,m.metalness,m.roughness,m.emissive?.getHex(),m.emissiveIntensity,m.side,m.vertexColors,obj.castShadow,obj.receiveShadow].join(',');
      if(!sets.has(k))sets.set(k,[]);
      sets.get(k).push(obj);
    }
    obj.children.forEach(find);
  }
  find(root);
  for(const items of sets.values()){
    if(items.length<2)continue;
    let count=0,tri=0;
    for(const {geometry:g} of items){count+=g.attributes.position.count;tri+=g.index?.count||g.attributes.position.count}
    const p=new Float32Array(count*3),n=new Float32Array(count*3),uv=new Float32Array(count*2),col=new Float32Array(count*3),idx=new Uint32Array(tri);
    let offset=0,base=0;
    const v=new T.Vector3(),norm=new T.Matrix3();
    for(const o of items){
      const g=o.geometry,a=g.attributes,m=o.material,c=m.color;
      norm.getNormalMatrix(o.matrixWorld);
      for(let i=0;i<a.position.count;i++){
        const j=base+i;
        v.fromBufferAttribute(a.position,i).applyMatrix4(o.matrixWorld).toArray(p,j*3);
        v.fromBufferAttribute(a.normal,i).applyNormalMatrix(norm).toArray(n,j*3);
        if(a.uv){uv[j*2]=a.uv.getX(i);uv[j*2+1]=a.uv.getY(i)}
        if(a.color&&m.vertexColors)v.fromBufferAttribute(a.color,i).multiply(c).toArray(col,j*3);
        else c.toArray(col,j*3);
      }
      for(let i=0;i<(g.index?.count||a.position.count);i++)idx[offset++]=base+(g.index?g.index.getX(i):i);
      base+=a.position.count;
      o.removeFromParent();
    }
    const geo=new T.BufferGeometry();
    for(const [name,a,k] of [['position',p,3],['normal',n,3],['color',col,3],['uv',uv,2]])geo.setAttribute(name,new T.BufferAttribute(a,k));
    geo.setIndex(new T.BufferAttribute(idx,1));
    const first=items[0],mat=first.material.clone();
    mat.vertexColors=true;mat.color.setHex(0xffffff);
    const out=new T.Mesh(geo,mat);out.castShadow=first.castShadow;out.receiveShadow=first.receiveShadow;
    root.add(out);
  }
}
window.buildSet=function(state,close=false){
  const id=state.room, night=id==='station'||state.phase==='storm'||state.phase==='lost'||id==='bedroom', storm=night||id==='cemetery'||state.phase==='flash';
  const root=new T.Group(), blocks=[], animations=[], lights=[];
  let seed=43073;
  const rand=()=>((seed=Math.imul(48271,seed)>>>0)/4294967296);
  const block=(...b)=>blocks.push(b),animate=fn=>animations.push(fn);
  const tint=(color,values={})=>new T.MeshStandardMaterial({color,roughness:.77,...values});
  const flat=color=>new T.MeshBasicMaterial({color});
  const grainMap=texture(512,256,(c,w,h)=>{
    c.fillStyle='#fff6eb';c.fillRect(0,0,w,h);
    for(let i=0;i<690;i++){
      const y=rand()*h,x=rand()*600-100,f=rand()*6;
      c.lineWidth=.3+rand()*1.6;c.strokeStyle=rand()<.65?'#481b1029':'#b66e3d1a';c.beginPath();
      for(let j=0;j<320;j+=5)c.lineTo(x+j,y+sin(j*.017+f)*2+sin(j*.035+f)*.66);
      c.stroke();
    }
    grain(c,w,h,rand,9000);
  });
  const wood=color=>tint(color,{map:grainMap,roughness:.53});
  const gold=tint(0xc3974e,{metalness:.56,roughness:.29});
  const walnut=wood(0x6c3923),oak=wood(0x995c36),ebony=wood(0x37202a);
  const shadeMap=texture(96,96,c=>{
    const g=c.createRadialGradient(48,48,0,48,48,48);
    for(const [k,v] of [[0,'#130c14ea'],[.53,'#12081aa1'],[1,'#170b1700']])g.addColorStop(k,v);
    c.fillStyle=g;c.fillRect(0,0,96,96);
  });
  function put(obj,x,y,z,p=root){obj.position.set(x,y,z);p.add(obj);return obj}
  function mesh(g,m,x,y,z,p=root){
    const o=new T.Mesh(g,m.isMaterial?m:tint(m));o.castShadow=o.receiveShadow=true;
    return put(o,x,y,z,p);
  }
  const box=(m,x,y,z,w,h,d,p)=>mesh(new T.BoxGeometry(w,h,d),m,x,y,z,p);
  const plane=(m,x,y,z,w,h,p)=>{
    const o=mesh(new T.PlaneGeometry(w,h),m,x,y,z,p);o.castShadow=false;return o;
  };
  const ball=(m,x,y,z,w,h,d,p)=>{const o=mesh(new T.SphereGeometry(1,12,8),m,x,y,z,p);o.scale.set(w,h,d);return o};
  const disc=(m,x,y,z,r,h,r2=r,p)=>mesh(new T.CylinderGeometry(r,r2,h,32),m,x,y,z,p);
  const shade=(x,z,w,d,y=.021,p=root)=>{
    const o=plane(new T.MeshBasicMaterial({map:shadeMap,opacity:.68,transparent:true,depthWrite:false}),x,y,z,w,d,p);
    o.rotation.x=-PI/2;o.receiveShadow=false;return o;
  };
  const glowMap=texture(128,128,(c,w,h)=>{
    const g=c.createRadialGradient(64,64,0,64,64,64);
    for(const [k,v] of [[0,'#ffffffbd'],[.19,'#ffffff55'],[.53,'#ffffff13'],[1,'#ffffff00']])g.addColorStop(k,v);
    c.fillStyle=g;c.fillRect(0,0,w,h);
  });
  function glow(x,y,z,r,color,opacity=.55){
    const o=new T.Sprite(new T.SpriteMaterial({map:glowMap,color,opacity,transparent:true,depthWrite:false,blending:T.AdditiveBlending}));
    o.scale.set(r,r,1);return put(o,x,y,z);
  }
  function light(x,y,z,power,color=0xffb052,r=5){
    const o=put(new T.PointLight(color,power,r,1.65),x,y,z);lights.push(o);
    if(color===0xffb052)glow(x,y,z+.12,1.85,0xffb35b,.48);
    return o;
  }
  const kit={root,block,shade,animate,wood};
  function piece(kind,x,z,w,d,y=0,rotation=0){
    const item=put(furniture(kind,kit),x,y,z);
    item.rotation.y=rotation;
    if(w){block(x,z,w,d);shade(x,z,w*1.34,d*1.6)}
    return item;
  }
  function plant(x,y,z,scale=1){
    const p=put(new T.Group(),x,y,z);p.scale.setScalar(scale);
    disc(0xad5133,0,.16,0,.23,.32,.146,p);disc(0xce6c45,0,.31,0,.25,.07,.25,p);
    disc(0x402620,0,.35,0,.212,.01,.212,p);
    for(let j=0;j<23;j++){
      const a=j*2.4,b=.14+rand()*.3;
      const stem=ball([0x849845,0x486348,0x395141,0x84975c][j%4],cos(a)*b*.43,.55+rand()*.2,sin(a)*b*.43,.075,.28,.038,p);
      stem.rotation.set(sin(a)*b*2,0,-cos(a)*b*2);
      if(j%3===0)ball(j%2?0xffcc86:0xffede1,cos(a)*b*.75,.8+rand()*.15,sin(a)*b*.75,.069,.083,.07,p);
    }
  }
  function frame(x,y,z,w,h,a=0){
    const p=put(new T.Group(),x,y,z);p.rotation.z=a;
    box(ebony,0,0,0,w,h,.073,p);box(gold,0,0,.035,w-.052,h-.052,.02,p);
    box(0xf4d9a3,0,0,.052,w-.09,h-.09,.025,p);
    const print=texture(200,200,c=>{
      c.fillStyle='#646561';c.fillRect(0,0,200,200);
      c.fillStyle='#dfbe89';c.beginPath();c.arc(145,45,27,0,2*PI);c.fill();
      for(let i=0;i<3;i++){
        c.fillStyle=['#797654','#5c614e','#383637'][i];c.beginPath();c.moveTo(0,200);
        for(let j=0;j<=200;j++)c.lineTo(j,95+23*i+17*sin(j*.034+i*4));
        c.lineTo(200,200);c.fill();
      }
      for(const [xx,yy,k] of [[73,92,1],[130,106,.92],[106,137,.66]]){
        c.fillStyle='#362831';c.beginPath();c.ellipse(xx,yy+49*k,27*k,47*k,0,0,PI*2);c.fill();
        c.beginPath();c.arc(xx,yy,19*k,0,2*PI);c.fill();
        c.fillStyle='#e4b37b';c.beginPath();c.arc(xx,yy+6*k,13*k,0,PI);c.fill();
      }
      grain(c,200,200,rand);
    });
    plane(tint(0xffffff,{map:print}),0,0,.069,w-.15,h-.15,p);
  }
  function door(x,shadeColor){
    const p=put(new T.Group(),x,0,-3.50);
    box(ebony,0,1.34,0,1.78,2.72,.11,p);
    const doorWood=wood(shadeColor);
    box(doorWood,0,1.29,.085,1.49,2.52,.11,p);
    for(const s of [-1,1]){
      box(oak,s*.826,1.35,.12,.142,2.74,.24,p);
      box(gold,s*.762,1.33,.194,.012,2.59,.035,p);
      for(const j of [.62,1.87]){
        box(walnut,s*.335,j,.152,.57,1.02,.058,p);
        box(doorWood,s*.335,j,.189,.49,.934,.045,p);
      }
    }
    box(walnut,0,2.677,.122,1.92,.18,.27,p);box(gold,0,2.77,.108,1.96,.028,.3,p);
    box(gold,.556,1.137,.224,.109,.31,.073,p);
    ball(gold,.556,1.172,.316,.066,.066,.066,p);
    box(oak,0,.034,.208,1.88,.066,.5,p);
    box(flat(night?0xfdb557:0xffe0a8),0,.083,.174,1.45,.021,.06,p);
    box(gold,0,2.68,.27,.226,.226,.015,p).rotation.z=PI/4;
    if(state.phase==='lost')glow(x,.13,-3.11,1.42,0xff973c,.65);
  }
  function windowGlass(x,w=2.74){
    const glass=texture(384,384,(c,W,H)=>{
      const g=c.createLinearGradient(0,0,0,H);
      g.addColorStop(0,storm?'#233254':'#66aac2');g.addColorStop(.7,storm?'#639ac2':'#ffe0a2');g.addColorStop(1,storm?'#232c50':'#79855d');c.fillStyle=g;c.fillRect(0,0,W,H);
      for(let i=0;i<150;i++){
        const r=rand()*53+4;c.fillStyle=storm?'#24384a80':'#72844c78';
        c.beginPath();c.arc(rand()*W,294+rand()*123,r,0,2*PI);c.fill();
      }
      for(let i=0;i<130;i++){c.fillStyle='#fff7cf5f';c.fillRect(rand()*W,rand()*H,1.5,rand()*(storm?18:3))}
    });
    box(walnut,x,2.31,-3.5,w+.32,2.56,.19);
    plane(new T.MeshBasicMaterial({map:glass}),x,2.31,-3.385,w,2.35);
    for(let i=-2;i<=2;i++)box(oak,x+i*w/4,2.31,-3.337,.049,2.44,.08);
    for(let i=-1;i<=1;i++)box(oak,x,2.3+i*.77,-3.32,w,.055,.09);
    box(oak,x,1.118,-3.222,w+.45,.116,.51);
    box(gold,x,3.666,-3.06,w+.9,.058,.069);
    for(const s of [-1,1]){
      for(let i=0;i<8;i++){
        const x0=x+s*(w/2-.15+i*.061);
        const m=tint(i%2?0xa64b3a:0x823439);
        const panel=box(m,x0,2.64,-3.08+.046*sin(i*2.7),.082,2.03,.098);
        panel.rotation.z=s*.128;
        box(m,x0+s*.06,1.08,-3.04+.036*sin(i*2.7),.087,1.21,.13).rotation.z=-s*.093;
      }
      box(gold,x+s*(w/2+.19),1.66,-2.97,.49,.072,.11);
    }
    glow(x,2.38,-3,4,storm?0x5abfff:0xffe7a3,.35);
    light(x,2.5,-2.7,night?5:7,storm?0x77b9ff:0xffde95,6.8);
    if(storm)rain(x,-3.365,w,1.25,2.2,.012,52);
  }
  function rain(x,z,w,y,h,d,count){
    const geo=new T.BufferGeometry(),line=new Float32Array(count*6);
    const drops=Array.from({length:count},()=>[x+(rand()-.5)*w,z+rand()*d,rand(),.8+rand()*.35]);
    geo.setAttribute('position',new T.BufferAttribute(line,3));
    const l=new T.LineSegments(geo,new T.LineBasicMaterial({color:0xb7e6ff,transparent:true,opacity:.32,depthWrite:false}));
    l.frustumCulled=false;root.add(l);
    animate(t=>{
      drops.forEach(([a,b,u,v],i)=>{
        const j=i*6;line[j]=a;line[j+1]=y+h*(1-((u+t*4*v/h)%1));line[j+2]=b;
        line[j+3]=a+.018;line[j+4]=line[j+1]+.118;line[j+5]=b;
      });
      geo.attributes.position.needsUpdate=true;
    });
  }
  function shell(){
    const floors=[0xa16d48,0x895235,0x966242,0x9c6740,0xab7955,0x805035].map(wood);
    box(ebony,0,-.26,.02,10.58,.44,7.58);
    box(gold,0,-.175,3.824,10.59,.033,.03);
    box(walnut,0,-.029,3.743,10.68,.106,.17);
    for(let i=0;i<22;i++){
      let x=-5.16;
      while(x<5.15){
        const w=Math.min(1.68+rand()*2.1,5.16-x);
        box(floors[Math.floor(rand()*6)],x+w/2,-.039,-3.539+i*.336,w-.008,.078,.329);
        x+=w;
      }
    }
    const damask=texture(256,256,(c,w,h)=>wall(c,w,h,rand));
    damask.wrapS=damask.wrapT=T.RepeatWrapping;damask.repeat.set(7,2.8);
    const color={bedroom:0x56817e,hall:0x44615e,study:0x527366,kitchen:0xd5ad7b,parlour:0x7e544b,ending:0x7e544b}[id];
    const m=tint(color,{map:damask});
    const wallPiece=box(m,0,2.06,-3.73,10.56,4.26,.24);wallPiece.castShadow=false;
    for(const s of [-1,1]){
      box(m,s*5.2,2.05,-2.1,.19,4.21,3.14).castShadow=false;
      box(walnut,s*5.2,.35,1.58,.198,.78,4.28);
      box(oak,s*5.2,.78,1.58,.24,.103,4.28);
      box(walnut,s*5.2,2,-.56,.213,4.28,.16);
    }
    for(let i=-7;i<=7;i++){
      box(walnut,i*.696,.516,-3.572,.687,1.08,.093);
      box(oak,i*.696,.519,-3.505,.544,.77,.079);
    }
    for(const [y,h,d] of [[.087,.17,.205],[1.03,.087,.238],[1.11,.045,.15],[3.9,.073,.2],[4.08,.202,.34]]){
      box(walnut,0,y,-3.55,10.49,h,d);
    }
    const rug=plane(tint(0xffffff,{map:texture(1024,640,(c,w,h)=>cloth(c,w,h,rand))}),id==='bedroom'?.86:0,.011,id==='hall'?-.56:.62,id==='hall'?8.85:5.59,id==='hall'?2.94:3.51);
    rug.rotation.x=-PI/2;
    if(id==='hall'){
      [-3.35,0,3.35].forEach((x,i)=>door(x,[0x703e2b,0x4f6f64,0x733e32][i]));
      for(const x of [-1.69,1.69]){frame(x,2.38,-3.51,.808,.974,x*.018);plant(x,0,-2.84,1.2);block(x,-2.84,.64,.66)}
      piece('nightstand',-4.06,.32,.84,.72);frame(-4.08,1.07,.22,.64,.63,-.07);
      piece('clock',4.42,-.79,.83,.62,0,-PI/2);
      for(const x of [-1.67,1.67]){
        ball(flat(0xffd38a),x,1.48,-3.04,.091,.132,.091);disc(gold,x,1.32,-3.04,.115,.071);
        light(x,1.58,-2.8,4.32);
      }
      box(oak,0,.044,3.39,2.17,.084,.36);
      if(state.echoes.length===3){box(flat(0xffcb68),0,.09,3.28,2,.032,.047);glow(0,.12,3.28,2.8,0xffbb65)}
    }else {
      door(3.35,0x77412a);
      if(id==='bedroom'){
        windowGlass(.02,2.36);
        piece('clock',-1.91,-3,.81,.54);
        piece('bed',-3.59,-1.64,2.05,2.62);
        piece('desk',.18,-2.4,2.35,1.02);light(-.62,1.41,-2.62,5.94);
        piece('books',4.68,-.58,.6,1.77,0,-PI/2);
        frame(-3.83,2.36,-3.57,1,.87,-.064);
        piece('nightstand',-2.09,-1.14,.82,.72);
        piece('lamp',-2.09,-1.14,0,0,.72);light(-2.09,1.31,-1.14,5.2);plant(4.1,0,1.97,1.4);
      }else if(id==='kitchen'){
        windowGlass(.56,2.12);
        piece('stove',-3.79,-2.88,1.62,.94);light(-4.06,.54,-2.31,4.1);
        piece('pantry',-1.73,-3.13,2.12,.7);
        piece('table',-.26,.26,2.75,1.32);
        piece('chair',1.71,.33,.68,.66,0,-PI/2);
        piece('chair',.41,-.83,.65,.65);plant(1.26,1.19,-3,.76);
        piece('books',4.67,-.63,.62,1.77,0,-PI/2);
        disc(0xe3cc99,-.28,.96,.28,.258,.24,.135);
        disc(0x305f7c,-.28,1.081,.28,.27,.037);
        disc(0xffe9c3,-.28,1.105,.28,.249,.018);
        disc(wood(0xa56232),-.41,1.23,.28,.024,.415).rotation.z=.61;
        for(let i=0;i<4;i++)disc(0xcb8032,.35+(i%2)*.34,.865,.04+Math.floor(i/2)*.35,.138,.05);
        disc(0xd4985c,-1.1,.92,.3,.09,.904).rotation.x=PI/2;
        for(const z of [-.26,.86])disc(walnut,-1.1,.92,z,.035,.23).rotation.x=PI/2;
        piece('nightstand',-4.53,1.12,.82,.72);plant(-4.53,.72,1.12,.87);
      }else if(id==='study'){
        windowGlass(-1,2.81);
        piece('desk',-1,-1.37,2.35,1.02);light(-1.8,1.42,-1.58,5.6);
        box(0x6a2921,-.9,.87,-1.29,.61,.075,.504);
        box(0xffe09f,-.9,.917,-1.29,.58,.027,.456);
        piece('books',-3.83,-3.04,1.72,.62);piece('clock',1.53,-3,.81,.55);
        piece('chair',-1.15,-2.49,.66,.65);
        piece('fireplace',4.63,-.63,.67,2.27,0,-PI/2);light(4.08,.79,-.64,6);
        plant(-4.26,0,.68,1.44);block(-4.26,.68,.56,.57);
      }else{
        piece('fireplace',-.86,-3.11,2.25,.65);light(-.86,.49,-2.66,6.12);
        piece('piano',-3.42,-2.99,1.98,.78);
        piece('couch',0,id==='ending'?-.75:.46,2.85,1.02);
        piece('books',4.69,-.68,.62,1.77,0,-PI/2);
        piece('nightstand',1.35,-2.95,.83,.75);piece('lamp',1.35,-2.95,0,0,.72);
        light(1.35,1.3,-2.95,4.2);
        frame(1.33,2.48,-3.53,1,.817,-.039);frame(-3.5,2.205,-3.53,1.21,.856,.02);
        if(id==='ending')plant(-2.33,0,-1.15,1.36);
      }
    }
    for(const [x,z] of blocks){if(Math.abs(z)<2.29&&Math.abs(x)>4)shade(x,z,.86,.92)}
  }
  function closeup(){
    box(wood(0x75422f),0,-.108,0,6,.2,5);
    const runner=plane(tint(0x6c989a,{map:grainMap}),0,-.003,0,1.64,3.6);
    runner.rotation.x=-PI/2;runner.rotation.z=.225;
    for(const s of [-1,1])for(const a of [0,.019]){
      const r=box(gold,s*(.759+a),-.002,-s*.173,.004,.002,3.6);
      r.rotation.y=.225;
    }
    shade(0,0,1.065,.735,.001);
    for(let i=0;i<9;i++){
      const x=.43+rand()*.28,z=.16+rand()*.24;
      disc(i%2?gold:0xe4caa5,x,.002,z,.018+rand()*.017,.007);
    }
    for(let i=0;i<4;i++){
      const book=put(new T.Group(),-.59,.018+i*.048,-.34);
      book.rotation.y=-.2-.31*rand();
      box(0xe4c791,0,0,0,.451,.042,.364,book);
      for(const y of [-.021,.021])box([0x462532,0x25645c,0x815143,0x534245][i],0,y,0,.46,.006,.372,book);
    }
    plant(.69,0,-.66,.82);
    for(let i=0;i<27;i++)glow(rand()*4-2,rand()*1.35+.05,-1-rand(),.065+rand()*.29,i%3?0xffbd50:0x7fdada,rand()*.5+.12);
    light(-.59,.54,.167,.73,0xffbf78,2.25);
    light(.72,.8,-.38,1.48,0x9cd4ff,2.87);
    light(.081,.134,-.492,.38,0xff9933,1.2);
  }
  if(close)closeup();
  else if(id==='station')makeStation(kit,state);
  else if(id==='shop'){
    makeShop(kit,state);
    if(state.phase==='morning'){
      const camera=put(new T.Group(),3.942,.915,-.621);
      camera.rotation.y=-.58;
      const leather=tint(0x2d2626),silver=tint(0xc2ad8b,{metalness:.62,roughness:.18});
      box(leather,0,.158,0,.43,.302,.199,camera);
      for(const y of [.019,.292])box(silver,0,y,0,.445,.034,.209,camera);
      for(const [z,r,h,m] of [[.122,.13,.055,silver],[.169,.116,.089,leather],[.216,.112,.024,silver],[.232,.093,.011,0x143046]])
        disc(m,0,.152,z,r,h,r,camera).rotation.x=PI/2;
      for(const x of [-.144,.144])disc(silver,x,.32,0,.048,.037,.048,camera);
      box(leather,0,.341,0,.112,.07,.105,camera);
      box(0x9ec5cc,0,.341,.057,.074,.042,.008,camera);
      ball(flat(0xffbf78),-.024,.18,.242,.019,.014,.007,camera);
    }
  }
  else if(id==='cemetery'||id==='glasshouse'){
    makeGarden(id,kit,state.bloom);
    if(id==='cemetery')rain(0,-7,17,-.1,8,12,590);
  }else shell();
  batch(root);
  const motes=new Float32Array(3*(close?114:136));
  for(let i=0;i<motes.length;i+=3){
    motes[i]=(rand()-.5)*(close?2:10);motes[i+1]=rand()*(close?1.3:4);motes[i+2]=rand()*(close?1:6)-(close?.76:3);
  }
  const mGeo=new T.BufferGeometry();mGeo.setAttribute('position',new T.BufferAttribute(motes,3));
  const dust=new T.Points(mGeo,new T.PointsMaterial({size:close?.012:.047,color:0xffe598,map:glowMap,transparent:true,opacity:.8,depthWrite:false,blending:T.AdditiveBlending}));
  root.add(dust);animate(t=>{dust.rotation.y=t*.037;dust.position.y=sin(t*.64)*(close?.025:.16)});
  return {root,blocks,night,storm,kit,animations,glow,shade,lights};
};
})();
