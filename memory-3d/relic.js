// The Vance music box. Metres, y up. Draw the marquetry locally, including
// the same lit window on both the outside and inside of the lid.
(() => {
  'use strict';
  const T = THREE, tau = Math.PI * 2;
  function lacquer(w, h, paint) {
    const canvas = document.createElement('canvas');
    canvas.width = w; canvas.height = h;
    const c = canvas.getContext('2d');
    let seed = 8921;
    const random = () => (seed = (Math.imul(seed, 1664525) + 1013904223) >>> 0) / 4294967296;
    function dot(x,y,r,fill) {
      c.fillStyle = fill; c.beginPath(); c.arc(x,y,r,0,tau); c.fill();
    }
    function path(d, fill, stroke, width=1) {
      const p = new Path2D(d);
      if (fill) { c.fillStyle = fill; c.fill(p); }
      if (stroke) { c.strokeStyle = stroke; c.lineWidth = width; c.stroke(p); }
    }
    function star(x,y,r,col) {
      c.save(); c.translate(x,y); c.scale(r,r);
      path('M0 -1 Q.05 -.05 .74 0 Q.05 .05 0 1 Q-.05 .05 -.74 0 Q-.05 -.05 0 -1', col);
      c.restore();
    }
    paint(c, dot, path, star, random);
    const map = new T.CanvasTexture(canvas);
    map.colorSpace = T.SRGBColorSpace; map.anisotropy = 4;
    return new T.MeshStandardMaterial({map, roughness:.58, emissive:0xffffff,
      emissiveMap:map, emissiveIntensity:.31});
  }

  function panorama(inner) {
    return lacquer(1200,720,(c,dot,path,star,rand) => {
      const gold = '#e6bf75', gilt = '#ffeeaf';
      const sky = c.createLinearGradient(0,0,0,720);
      [inner ? '#091529' : '#2c100e', inner ? '#1c4558' : '#723825',
        inner ? '#539296' : '#9e5736', inner ? '#ffcc88' : '#e29d50'].forEach((v,i)=>sky.addColorStop(i*.236,v));
      c.fillStyle = sky; c.fillRect(0,0,1200,720);
      c.strokeStyle = gold;
      for (const margin of [14,23,40]) {
        c.lineWidth = margin===23 ? 4 : 1.7;
        c.strokeRect(margin,margin,1200-margin*2,720-margin*2);
      }
      for (let i=0;i<105;i++) {
        const x=rand()*1050+75, y=rand()*300+65;
        dot(x,y,.7+rand()*1.8,gilt);
        if(i%7===0) star(x,y,rand()*10+6,gilt);
      }
      // Twin arcs frame a copper moon over the family house.
      for (const r of [396,406,454]) {
        c.beginPath(); c.arc(600,524,r,Math.PI, tau); c.stroke();
      }
      for(let i=0;i<=36;i++) {
        const a=Math.PI*i/36;
        dot(600+430*Math.cos(a),524-430*Math.sin(a),i%3 ? 2 : 5, gilt);
      }
      dot(600,217,49,'#ffeaa4');
      dot(618,203,44,inner?'#1b4153':'#663221');
      star(626,225,17,gilt);
      const hills = inner ? ['#467e82','#285861','#153648','#0a2133'] : ['#b47742','#874428','#592418','#301211'];
      path('M40 401 Q254 326 470 460 Q805 325 1160 440 V680 H40Z', hills[0],gold,2);
      path('M40 412 Q460 577 794 405 Q985 322 1160 350 V680 H40Z', hills[1],gold,2);
      for (let i=0;i<38;i++) {
        const x=rand()*1060+70, h=35+rand()*120;
        if(x>432 && x<765) continue;
        path('M'+(x-22)+' 520 L'+x+' '+(520-h)+' L'+(x+22)+' 520Z',hills[2]);
      }
      path('M40 482 Q314 543 541 488 T1160 485 V680 H40Z',hills[3],gold,3);
      path('M542 481 Q799 533 526 568 Q417 595 679 680 H456 Q317 579 506 554 Q750 525 516 481Z',inner?'#68a5b0':'#cb8243',gold,3);
      path('M433 485 V396 L527 316 H682 L759 395 V485Z',hills[3],gold,5);
      path('M421 396 L527 309 L633 396 H774 L690 308 H527 L633 396 M658 304 V271 H687 V304', hills[2],gold,6);
      c.fillStyle=gilt; c.fillRect(504,412,47,73);
      for(const x of [450,568,644,702]) {
        c.fillRect(x,414,30,39); c.fillStyle=hills[2]; c.fillRect(x+13,414,4,39);
        c.fillRect(x,431,30,3); c.fillStyle=gilt;
      }
      dot(527,366,14,gilt);
      for (const mirror of [false,true]) {
        c.save(); if(mirror) { c.translate(1200,0); c.scale(-1,1); }
        path('M60 647 Q247 610 224 353 Q177 236 134 235 Q200 232 237 333 Q244 195 375 161 Q261 226 258 336 Q314 254 427 252 Q291 289 261 384 Q275 518 213 630Z', hills[3],gold,4);
        for (let i=0;i<62;i++) {
          const x=rand()*290+108, y=rand()*156+134+(i%4)*14;
          const r=8+rand()*17;
          c.save(); c.translate(x,y); c.rotate(rand()*tau);
          path('M-'+r+' 0 Q0 -14 '+r+' 0 Q0 14 -'+r+' 0',i%3===1 ? gold : hills[1],gold,1.6);
          c.restore();
          if(i%5===0) {
            for(let j=0;j<5;j++) dot(x+8*Math.cos(j*tau/5),y+8*Math.sin(j*tau/5),6,gilt);
            dot(x,y,4,'#cd793e');
          }
        }
        for(let i=0;i<21;i++) {
          const x=63+rand()*270,y=545+rand()*102;
          path('M'+x+' 664 q10 -37 0 '+(y-664),null,gold,2);
          star(x,y,8+rand()*13,gilt);
        }
        for(const y of [70,650]) {dot(70,y,17,gold);dot(70,y,13,hills[2]); star(70,y,12,gilt);}
        c.restore();
      }
      for(let i=0;i<16500;i++) {
        c.fillStyle=i%2?'rgba(255,234,182,.06)':'rgba(35,15,9,.07)';
        c.fillRect(rand()*1200,rand()*720,rand()*9+1,1.5);
      }
    });
  }

  function filigree() {
    const enamel=lacquer(600,210,(c,dot,path,star) => {
      const gold='#efbd66', light='#ffe9a8', blue='#398a94';
      path('M18 130 Q114 -8 217 110 T420 98 Q492 9 582 102', null,gold,8);
      path('M30 116 Q106 50 139 111 Q157 147 117 155 Q79 159 89 126',null,gold,5);
      path('M562 84 Q492 33 449 132 Q425 200 519 164 Q543 149 522 121',null,gold,5);
      for(const [x,y,a] of [[77,76,-.42],[170,76,3.9],[229,124,-.6],
        [289,167,3.13],[347,159,-2.2],[407,112,-1.55],[476,66,-.32],[468,169,-.57]]) {
        c.save(); c.translate(x,y); c.rotate(a);
        path('M0 0 Q21 -43 73 -24 Q50 9 0 0',blue,gold,4);
        path('M1 0 L48 -18',null,light,3);
        c.restore();
      }
      for(const [x,y,r] of [[312,59,42],[112,125,15],[508,127,21],[23,155,14]]) {
        star(x,y,r,light); dot(x,y,r*.16,gold);
      }
      for(let i=0;i<11;i++) dot(230+i*16,48+Math.abs(i-5)*7,i===5?2:4,light);
    });
    enamel.alphaTest=.42;
    return enamel;
  }

  // A single draw per material in each independently movable part. Match
  // attributes explicitly because extrusions and turned brass use different indices.
  function consolidate(group) {
    const sets = new Map();
    for(const mesh of [...group.children]) {
      if(!mesh.isMesh) continue;
      const list=sets.get(mesh.material) || [];
      list.push(mesh); sets.set(mesh.material,list);
    }
    for (const [mat, meshes] of sets) {
      if (meshes.length < 2) continue;
      const size=meshes.reduce((sum,m)=>sum+(m.geometry.index || m.geometry.attributes.position).count,0);
      const buf = new T.BufferGeometry();
      for(const k of ['position','normal','uv']) {
        const n=k==='uv'?2:3;
        buf.setAttribute(k,new T.BufferAttribute(new Float32Array(size*n),n));
      }
      let offset=0;
      for(const mesh of meshes) {
        mesh.updateMatrix();
        const g=mesh.geometry.index?mesh.geometry.toNonIndexed():mesh.geometry;
        g.applyMatrix4(mesh.matrix);
        for(const k of ['position','normal','uv']) {
          const attr=buf.attributes[k];
          attr.array.set(g.attributes[k].array,offset*attr.itemSize);
        }
        offset+=g.attributes.position.count;
        group.remove(mesh); g.dispose(); if (g!==mesh.geometry) mesh.geometry.dispose();
      }
      const batch=new T.Mesh(buf,mat); batch.castShadow=batch.receiveShadow=true; group.add(batch);
    }
  }

  window.makeRelic = function(kit) {
    const root=new T.Group();
    root.name='Eleanor’s music box'; root.userData.dynamic=true;
    const brass= new T.MeshStandardMaterial({color:0xe8ad54,roughness:.28,metalness:.52,emissive:0x382009});
    const edge= new T.MeshStandardMaterial({color:0xffdc88,roughness:.25,metalness:.36,emissive:0x4b2d0b});
    const bronze= new T.MeshStandardMaterial({color:0x985226,roughness:.41,metalness:.45,emissive:0x241106});
    const steel= new T.MeshStandardMaterial({color:0xb9c7cd,roughness:.32,metalness:.48,emissive:0x16212b});
    const walnut=kit.wood(0x683621), dark=kit.wood(0x351913);
    const velvet=new T.MeshStandardMaterial({color:0x0c3542,roughness:.93});
    function add(g,o,x,y,z) {
      o.position.set(x,y,z); g.add(o); return o;
    }
    function shape(g,geo,m,x,y,z) {
      const o=add(g,new T.Mesh(geo,m),x,y,z);
      o.castShadow=o.receiveShadow=true;
      return o;
    }
    function box(g,m,x,y,z,w,h,d,b=0) {
      if(!b) return shape(g,new T.BoxGeometry(w,h,d),m,x,y,z);
      const u=w/2-b, v=d/2-b;
      const s = new T.Shape();
      s.moveTo(-u,-v); s.lineTo(u,-v);s.lineTo(u,v);s.lineTo(-u,v);s.closePath();
      const geo=new T.ExtrudeGeometry(s,{depth:h-b*2,bevelSize:b,bevelThickness:b,bevelSegments:2});
      geo.rotateX(-Math.PI/2); geo.center();
      const uv = geo.attributes.uv;
      for(let i=0;i<uv.count;i++) uv.setXY(i,uv.getX(i)+.5,uv.getY(i)+.5);
      return shape(g,geo,m,x,y,z);
    }
    function axle(g,m,x,y,z,r,len,n=24) {
      const a=shape(g,new T.CylinderGeometry(r,r,len,n),m,x,y,z);
      a.rotation.z=Math.PI/2;
      return a;
    }
    function ring(g,m,x,y,z,r,t) {
      return shape(g,new T.TorusGeometry(r,t,7,32),m,x,y,z);
    }
    function frame(g,m,w,d,y,t,h) {
      for(const s of [-1,1]) {
        box(g,m,0,y,s*(d-t)/2,w,h,t);
        box(g,m,s*(w-t)/2,y,0,t,h,d-t*2);
      }
    }
    const body=add(root,new T.Group(),0,0,0);
    const lid=add(root,new T.Group(),0,.185,-.186);
    const top=add(lid,new T.Group(),0,0,.186);
    for(const sx of [-1,1]) for(const sz of [-1,1]) {
      const x=sx*.245, z=sz*.145;
      shape(body,new T.CylinderGeometry(.026,.016,.021,18),bronze,x,.0105,z);
      shape(body,new T.CylinderGeometry(.025,.025,.005,18),brass,x,.008,z);
      box(body,brass,sx*.272,.095,sz*.172,.023,.112,.022,.003);
    }
    box(body,dark,0,.029,0,.58,.026,.38,.006);
    box(body,brass,0,.041,0,.574,.005,.374,.002);
    box(body,walnut,0,.08,0,.562,.076,.363,.008);
    box(body,velvet,0,.118,0,.539,.006,.335,.002);
    frame(body,walnut,.562,.363,.143,.02,.071);
    frame(body,dark,.576,.376,.166,.015,.026);
    frame(body,brass,.578,.378,.158,.02,.005);
    frame(body,brass,.574,.374,.181,.018,.004);
    frame(body,edge,.54,.34,.179,.003,.004);
    for(const y of [.057,.14]) frame(body,brass,.564,.365,y,.003,.003);
    const ornament=filigree();
    for(const sign of [-1,1]) {
      const plaque=shape(body,new T.PlaneGeometry(.186,.07),ornament,sign*.134,.098,.1823);
      const uv = plaque.geometry.attributes.uv;
      if(sign<0) for(let i=0;i<uv.count;i++) uv.setX(i,1-uv.getX(i));
      plaque.castShadow=false;
      const side=shape(body,new T.PlaneGeometry(.125,.066),ornament,sign*.2821,.097,-.09);
      side.rotation.y=sign*Math.PI/2;
      side.castShadow=false;
    }
    // Key plate, lock and the two hinged straps on the lid.
    for(const s of [-1,1]) {
      axle(body,brass,s*.186,.185,-.186,.009,.082);
      for(let i=-1;i<=1;i++) axle(body,bronze,s*.186+.022*i,.185,-.186,.0093,.003);
      box(top,brass,s*.186,.015,.007,.037,.027,.016,.004);
      box(body,bronze,s*.24,.098,.182,.024,.103,.004);
      for(const y of [.056,.139]) shape(body,new T.SphereGeometry(.004,10,6),edge,s*.24,y,.186);
    }
    box(body,bronze,0,.115,.184,.069,.073,.008,.003);
    ring(body,edge,0,.115,.19,.028,.002);
    shape(body,new T.CircleGeometry(.022,32),brass,0,.115,.19);
    shape(body,new T.CircleGeometry(.008,24),dark,0,.12,.191);
    box(body,dark,0,.109,.191,.008,.018,.001);
    box(top,dark,0,.013,0,.578,.026,.378,.005);
    box(top,walnut,0,.026,0,.559,.018,.359,.007);
    frame(top,brass,.579,.379,.009,.009,.004);
    for(const s of [-1,1]) {
      frame(top,brass,.534,.331,s<0?-.001:.035,.007,.004);
      const panel=shape(top,new T.PlaneGeometry(.521,.317),panorama(s<0),0,s<0?-.0007:.0357,0);
      panel.rotation.x=-s*Math.PI/2; panel.castShadow=false;
    }
    // Fluted winding key, deliberately offset from the cylinder to make
    // space for the reduction gear inside. The bow turns on the X axis.
    const key=add(root,new T.Group(),.289,.097,.015);
    axle(key,bronze,0,0,0,.032,.015);
    axle(key,brass,.011,0,0,.024,.012);
    axle(key,bronze,.033,0,0,.009,.044);
    for(const x of [.019,.043,.05]) axle(key,edge,x,0,0,.012,.004);
    for(const sign of [-1,1]) {
      const bow=ring(key,brass,.065,sign*.024,0,.022,.005);
      bow.scale.x=.81;
      axle(key,edge,.065,sign*.048,0,.006,.005);
    }
    box(key,brass,.065,0,0,.028,.011,.009,.003);

    // Engine bed, end bearings, scored brass barrel and steel comb.
    box(body,bronze,0,.125,-.05,.479,.011,.203,.003);
    box(body,dark,0,.132,-.05,.463,.005,.19);
    const drum=add(root,new T.Group(),0,.152,-.089);
    axle(body,steel,0,.152,-.089,.005,.47);
    axle(drum,brass,0,0,0,.025,.342,48);
    for (const side of [-1,1]) {
      box(body,brass,side*.18,.146,-.089,.013,.04,.063,.003);
      axle(drum,bronze,side*.166,0,0,.028,.012);
      axle(drum,edge,side*.156,0,0,.026,.004);
      axle(drum,edge,side*.171,0,0,.028,.002);
      for (const z of [-.132,.024]) {
        const x=side*.225;
        shape(body,new T.CylinderGeometry(.0075,.0075,.006,16),brass,x,.136,z);
        box(body,bronze,x,.139,z,.011,.001,.002).rotation.y=side*.45;
      }
    }
    box(body,bronze,0,.149,.032,.341,.029,.034,.003);
    box(body,brass,0,.165,.034,.334,.004,.018);
    for(let i=0;i<24;i++) {
      const x=(i-11.5)*.0127;
      const len=.091+i*.00036;
      box(body,steel,x,.16,.026-len/2,.01,.003,len).rotation.x=.048;
      box(body,edge,x,.162,.029-len,.009,.003,.002);
      for(let j=0;j<4;j++) {
        const a=tau*((i*7+j*13+i*j*5)%55)/55;
        box(drum,edge,x,.026*Math.cos(a),.026*Math.sin(a),.004,.005,.003).rotation.x=a;
      }
    }
    for(let i=-2;i<=2;i++) {
      const x=i*.067;
      shape(body,new T.CylinderGeometry(.006,.006,.003,16),bronze,x,.168,.033);
      box(body,edge,x,.17,.033,.009,.001,.001).rotation.y=.8*i;
    }
    const wheels=[];
    for(const side of [-1,1]) {
      for(let k=0;k<2;k++) {
        const wheel=add(root,new T.Group(),side*.209,.148,-.076+k*.049);
        const n=k?9:15, r=k?.016:.028;
        wheels.push(wheel);
        ring(wheel,brass,0,0,0,r,.003).rotation.x=Math.PI/2;
        for(let i=0;i<n;i++) {
          const a=i*tau/n;
          box(wheel,brass,Math.cos(a)*(r+.003),0,Math.sin(a)*(r+.003),.007,.006,.004).rotation.y=-a;
          if(i%3===0) box(wheel,bronze,Math.cos(a)*r/2,0,Math.sin(a)*r/2,r,.004,.004).rotation.y=-a;
        }
        shape(wheel,new T.CylinderGeometry(.006,.006,.012,16),edge,0,0,0);
        box(wheel,bronze,0,.006,0,.009,.001,.0015);
      }
    }
    // The six inlaid lever tops, numbered by the small pips beneath each star.
    const keys=[];
    for(let i=0;i<6;i++) {
      const lever=add(root,new T.Group(),(i-2.5)*.075,.176,.116);
      const ivory=lacquer(216,264,(c,dot,path,star) => {
        const tint=c.createLinearGradient(0,0,205,248);
        ['#ebcc94','#fff3ce','#f5dfa9'].forEach((v,j)=>tint.addColorStop(j/2,v));
        c.fillStyle=tint; c.fillRect(0,0,216,264);
        c.strokeStyle='#ba8236'; c.lineWidth=4;
        c.strokeRect(9,9,198,246);
        c.strokeStyle='#946128'; c.lineWidth=3;
        c.beginPath(); c.arc(108,110,62,0,tau); c.stroke();
        const ink='#184154';
        c.save(); c.translate(108,110); c.rotate(i*.35);
        star(0,0,59,ink); c.rotate(Math.PI/4); star(0,0,41,ink);
        dot(0,0,8,'#e8a438'); c.restore();
        for(let j=0;j<=i;j++) dot(108+(j-i/2)*24,213,7,ink);
      });
      box(lever,brass,0,-.015,0,.069,.027,.084,.004);
      box(lever,ivory,0,-.005,0,.067,.009,.08,.003);
      const face=shape(lever,new T.PlaneGeometry(.061,.074),ivory,0,0,0);
      face.rotation.x=-Math.PI/2; face.castShadow=false;
      keys.push({lever,ivory});
    }
    for(const part of [body, top, key, drum,...wheels]) consolidate(part);
    function update(t,open,turn,active) {
      lid.rotation.x=-Math.min(1,Math.max(0,open))*tau*105/360;
      key.rotation.x=tau*turn;
      drum.rotation.x=-turn*tau*.42;
      wheels.forEach((wheel,i)=>wheel.rotation.y=turn*tau*(i%2===0 ? .6 : -1));
      keys.forEach(({lever,ivory},i)=>{
        const hit=active===i;
        lever.position.y=.176-(hit ? .004 : 0);
        ivory.emissive.setHex(hit?0xffc04b:0xffffff);
        ivory.emissiveIntensity=hit ? 1.5+.23*Math.cos(t*19):.22;
      });
    }
    update(0,0,0,-1);
    return {root,update};
  };
})();
