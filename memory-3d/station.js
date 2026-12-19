// Rain on the last platform. Metres, +Z towards the camera. The tram is
// stopped: the destination blinds and compartment lights wake up with power.
(() => {
  'use strict';
  window.makeStation = function makeStation({root,block,shade,animate,wood},s) {
    const T=THREE, {sin,cos,PI}=Math, turn=PI*2, live=!!s.powered;
    let seed=192603;
    const random=()=>((seed=Math.imul(1664525,seed)+1013904223>>>0)/4294967296);
    const vec=(...a)=>new T.Vector3(...a);
    const cube=new T.BoxGeometry(), sphere=new T.SphereGeometry(1,12,8);
    const cylinder=new T.CylinderGeometry(1,1,1,12), plane=new T.PlaneGeometry();
    const finishes=new Map();
    function material(color,roughness=.63,metalness=.08) {
      if(color.isMaterial)return color;
      if(!finishes.has(color))finishes.set(color,new T.MeshStandardMaterial({color,roughness,metalness}));
      return finishes.get(color);
    }
    function lit(color,emissive,intensity) {
      return new T.MeshStandardMaterial({color,emissive,emissiveIntensity:intensity,roughness:.27});
    }
    function draw(g,m,x,y,z,a=1,b=1,c=1) {
      const o=new T.Mesh(g,material(m));
      o.position.set(x,y,z);o.scale.set(a,b,c);
      o.castShadow=o.receiveShadow=true;root.add(o);
      return o;
    }
    const box=(...args)=>draw(cube,...args);
    const ball=(...args)=>draw(sphere,...args);
    const pipe=(m,x,y,z,r,h)=>draw(cylinder,m,x,y,z,r,h,r);
    function coin(m,x,y,z,r,d) {
      const o=pipe(m,x,y,z,r,d);o.rotation.x=PI/2;return o;
    }
    const up=vec(0,1,0);
    function rod(m,a,b,r) {
      const d=vec(...b).sub(vec(...a)), p=vec(...a).addScaledVector(d,.5);
      const o=pipe(m,p.x,p.y,p.z,r,d.length());
      o.quaternion.setFromUnitVectors(up,d.normalize());return o;
    }
    function painted(w,h,paint) {
      const paper=document.createElement('canvas');
      paper.width=w;paper.height=h;
      paint(paper.getContext('2d'),w,h);
      const map=new T.CanvasTexture(paper);
      map.colorSpace=T.SRGBColorSpace;map.anisotropy=4;return map;
    }
    function sign(x,y,z,width,height,map,emission=.18) {
      const m=lit(0xffffff,0xffeed7,emission);
      m.map=m.emissiveMap=map;
      const card=draw(plane,m,x,y,z,width,height);
      card.castShadow=false;
    }
    function enamel(text,bg='#153645',ink='#ffe6ac') {
      return painted(512,116,(c,w,h)=>{
        c.fillStyle=bg;c.fillRect(0,0,w,h);
        c.strokeStyle=ink;c.lineWidth=4;c.strokeRect(7,7,w-14,h-14);
        c.fillStyle=ink;c.textAlign='center';c.font='bold 67px Georgia, serif';
        c.fillText(text,w/2,82,w-38);
      });
    }
    const iron=material(0x263949,.38,.56), rim=material(0x52616c,.29,.45);
    const gold=material(0xc79c53,.29,.57), brass=material(0x886338,.39,.45);
    const enamelRed=material(0x9b302f,.36,.16), wine=material(0x622232,.37,.18);
    const trim=material(0xe4c280,.41), teal=material(0x22615f,.35,.22);
    const pale=0xf4dfad, ink=0x152233, black=0x0e1a27, slate=0x425368;
    const plank=wood(0x9e6138);
    const flame=lit(pale,0xffbf62,2.2), lightGlass=lit(0xeeaa58,0xffaf49,.98);
    const moonGlass=lit(0x254362,0x6ca4ec,.17), red=lit(0xbb3528,0xff341b,.77);
    const cell=live?flame:moonGlass;
    const halo=painted(128,128,c=>{
      const g=c.createRadialGradient(64,64,0,64,64,64);
      for(const [p,a] of [[0,1],[.18,.42],[.48,.11],[1,0]])g.addColorStop(p,'rgba(255,251,231,'+a+')');
      c.fillStyle=g;c.fillRect(0,0,128,128);
    });
    function glow(x,y,z,r,opacity,color=0xffbd62) {
      const o=new T.Sprite(new T.SpriteMaterial({map:halo,transparent:true,depthWrite:false,
        blending:T.AdditiveBlending,color,opacity}));
      o.position.set(x,y,z);o.scale.set(r,r,1);root.add(o);return o;
    }
    function light(x,y,z,power,r,color=0xffb460) {
      const lamp=new T.PointLight(color,power,r,1.63);
      lamp.position.set(x,y,z);root.add(lamp);return lamp;
    }

    // Wet granite, brass warning strip and runnels along the rail.
    box(ink,0,-.28,.46,10.8,.52,6.81);
    box(rim,0,-.15,3.89,10.86,.05,.048);
    const pavers=[0x48596d,0x3b4a63,0x43536b,0x465973,0x33465b,0x536276].map(c=>material(c,.25,.15));
    for(let j=0;j<12;j++) {
      const z=-2.65+j*.564;
      for(let i=0;i<=(j%2?12:11);i++) {
        const end=j%2 && (i===0||i===12);
        const x=(i-(j%2?6:5.5))*.892+(end?(i===0 ? .223 : -.223):0);
        box(pavers[Math.floor(random()*pavers.length)],x,-.04,z,end ? .436 : .882,.08,.554);
      }
    }
    box(trim,0,.003,-2.36,10.71,.006,.082);
    box(brass,0,.005,-2.236,10.71,.007,.018);
    for(let i=-22;i<=22;i++)box(0xe2b26b,i*.234,.009,-2.13,.154,.009,.048);
    for(const x of [-4.54,-2.75,2.75,4.54]) {
      box(iron,x,.004,-1.82,.639,.011,.22);
      for(let i=-5;i<=5;i++)box(black,x+.052*i,.013,-1.82,.029,.01,.173);
    }
    block(0,-3.25,10.8,1.02);
    box(black,0,-.51,-4.23,28,.14,3);
    for(const z of [-3.25,-4.57])box(rim,0,-.31,z,28,.105,.086);
    for(let i=-14;i<=14;i++)box(0x332c33,i*.79,-.41,-3.92,.196,.148,2);

    // A reflected column of light breaks into hundreds of thin ripples.
    const shimmer=painted(256,512,(c,w,h)=>{
      for(let i=0;i<670;i++){
        const y=random()*h,spread=.13+.69*y/h,x=(random()+random()-1)*w*.49*spread;
        const len=(.04+random()*.33)*w*spread;
        c.fillStyle='rgba(255,255,255,'+(.6*(1-y/h)*random())+')';
        c.fillRect((w-len)/2+x,y,len,1.5+random()*4);
      }
    });
    function reflection(x,z,w,d,color,opacity) {
      const m=new T.MeshBasicMaterial({map:shimmer,transparent:true,color,opacity,
        blending:T.AdditiveBlending,depthWrite:false});
      const o=draw(plane,m,x,.016,z+d*.5,w,d);
      o.castShadow=o.receiveShadow=false;o.rotation.x=-PI/2;
      const phase=random()*7;
      animate(t=>{m.opacity=opacity*(.92+.08*sin(t*3+phase));o.position.x=x+.022*sin(phase+t*2.2)});
    }
    const puddle=material(0x304964,.09,.38);
    for(const [x,z,r] of [[-2.44,1.35,.98],[.93,2.82,.86],[2.84,.43,.52],[-.72,-.83,.62],[3.35,2.32,.36]]) {
      for(let i=0;i<5;i++) {
        const a=i*2.4;
        ball(puddle,x+cos(a)*r*.34,-.004,z+sin(a)*r*.23,r*.71,.012,r*.47).rotation.y=a*.13;
      }
    }
    function tram() {
      // The opening in the centre of the sill is real; the steps lead into
      // the car instead of terminating against a painted door texture.
      const windowTint=live ? lightGlass : moonGlass;
      box(ink,0,.077,-3.88,10.46,.194,1.65);
      box(plank,0,.38,-3.93,10.38,.106,1.6);
      box(wine,0,1.31,-4.76,10.36,2.07,.143);
      box(windowTint,0,1.75,-4.67,10.17,.99,.036);
      box(iron,0,2.53,-3.886,10.64,.147,1.94);
      box(rim,0,2.63,-3.91,10.48,.102,1.74);
      box(slate,0,2.72,-3.89,10.24,.11,1.48);
      box(iron,0,2.811,-3.91,8.97,.164,.86);
      box(gold,0,2.43,-2.923,10.57,.039,.047);
      for(let i=-18;i<=18;i++)box(rim,i*.26,2.902,-3.91,.041,.032,.839);
      for(const side of [-1,1]) {
        const mid=side*3;
        for(const x of [2.85,4.08]) {
          coin(black,side*x,-.08,-3.32,.37,.183);
          coin(iron,side*x,-.08,-3.222,.281,.061);
          coin(rim,side*x,-.08,-3.17,.121,.071);
        }
        box(wine,mid,.314,-3.01,4.37,.27,.153);
        box(enamelRed,mid,.871,-3.01,4.39,.908,.137);
        box(trim,mid,1.87,-3.058,4.395,1.19,.097);
        box(wine,mid,2.32,-2.974,4.394,.163,.115);
        for(const y of [.413,.527,1.212,1.291,2.39])box(gold,mid,y,-2.921,4.39,.026,.031);
        for(let j=0;j<4;j++) {
          const x=side*(1.362+j*1.072);
          box(iron,x,1.765,-2.986,.956,.981,.066);
          box(windowTint,x,1.78,-2.949,.871,.887,.047);
          box(wine,x,1.78,-2.91,.027,.941,.046);
          box(gold,x,2.031,-2.906,.899,.02,.031);
          box(plank,x,1.306,-2.88,1,.057,.116);
          box(wine,x,.876,-2.93,.937,.556,.047);
          box(enamelRed,x,.873,-2.89,.871,.49,.038);
          for(const y of [.607,1.138])for(const d of [-1,1])coin(gold,x+.448*d,y,-2.897,.019,.021);
          for(let k=0;k<5;k++) {
            box(live?trim:slate,x+random()*.735-.37,1.46+.598*random(),-2.92,.008,.025+random()*.12,.004);
          }
          if(live && j%2===0)glow(x,1.75,-2.78,1.98,.24);
        }
        box(wine,side*5.195,1.31,-3.865,.16,2.16,1.833);
        box(windowTint,side*5.283,1.794,-3.84,.048,.88,1.43);
        box(iron,side*5.205,.34,-3.86,.335,.172,2.055);
        coin(gold,side*5.021,.846,-2.849,.108,.075);
        coin(live?red:wine,side*5.021,.846,-2.8,.077,.062);
        const jamb=side*.783;
        box(wine,jamb,1.305,-2.963,.139,2.25,.189);
        rod(gold,[jamb,.43,-2.793],[jamb,1.838,-2.793],.028);
        for(const y of [.435,1.833])rod(brass,[jamb,y,-2.97],[jamb,y,-2.793],.029);
        // Folding doors retract, exposing the illuminated rear handrail.
        const leaf=live ? .126 : .685, x=side*(.704-leaf*.5);
        box(live?wine:teal,x,1.346,-3.025,leaf,1.963,.123);
        if(!live) {
          box(brass,x,1.724,-2.955,.534,.973,.03);
          box(moonGlass,x,1.724,-2.933,.485,.914,.027);
          box(iron,x,.78,-2.951,.536,.578,.026);
          box(teal,x,.78,-2.924,.478,.517,.037);
          rod(gold,[side*.117,.903,-2.853],[side*.117,1.248,-2.853],.023);
        }
        rod(gold,[side*.489,.41,-3.718],[side*.489,2.451,-3.718],.033);
        box(wine,side*.709,.643,-4.366,.905,.34,.458);
        box(enamelRed,side*.709,.828,-4.366,.936,.119,.503);
      }
      for(let j=0;j<3;j++) {
        box(iron,0,.073+.138*j,-2.737-.177*j,1.451,.135,.242);
        box(live?lightGlass:gold,0,.128+.138*j,-2.612-.177*j,1.426,.026,.025);
      }
      box(iron,0,2.424,-2.94,1.61,.282,.16);
      sign(0,2.409,-2.85,1.395,.273,enamel('7  ·  HOME'),live ? .95 : .23);
      box(cell,0,2.337,-3.456,1.156,.06,.269);
      if(live) {
        light(0,1.94,-2.605,4.85,4.72);
        glow(0,1.1,-2.67,3.56,.43);
        reflection(.09,-2.115,2.54,5.18,0xffab37,.76);
      } else reflection(.03,-2.118,2.28,3.86,0x7bbaff,.27);
      for (const x of [-4,-2.58,2.58,4])reflection(x,-2.12,1.73,3.48,live?0xffb150:0x92cfff,live ? .49 : .18);

      // Pantograph, insulators and overhead supply.
      for(const z of [-3.698,-4.1]) {
        rod(iron,[-1.19,2.88,z],[.55,3.47,z],.044);
        rod(rim,[.55,3.47,z],[-.514,4.04,z],.032);
        rod(iron,[-.514,4.04,z],[-1.87,3.48,z],.033);
        rod(rim,[-1.87,3.48,z],[-1.19,2.88,z],.045);
      }
      box(brass,-.514,4.04,-3.91,.15,.056,1.41);
      for(const x of [-5.82,5.82]){
        pipe(iron,x,2.34,-4.32,.09,5.47);
        rod(rim,[x,4.64,-4.31],[x,4.64,-3],.053);
        rod(iron,[x,3.54,-4.31],[x,4.64,-3.2],.035);
        for(let i=0;i<5;i++)pipe(trim,x,4.49-i*.037,-3.91,.068,.022);
        rod(ink,[x,4.41,-3.91],[0,4.082,-3.91],.019);
      }
      for(const z of [-3.91,-5.47])rod(iron,[-15,4.86,z],[15,4.86,z],.018);
    }

    function tickets() {
      const x=-3.45, z=.1;
      block(x,z-.05,1.21,1.17);shade(x,z,1.55,1.27);
      // Glazed, cast-iron ticket dispenser with a brass dial and crank.
      box(iron,x,.093,z,.961,.186,.75);
      box(brass,x,.194,z,.92,.049,.7);
      box(wine,x,.861,z,.845,1.315,.577);
      box(enamelRed,x,.853,z+.24,.752,1.234,.152);
      for(const side of [-1,1]) {
        box(gold,x+.39*side,.858,z+.306,.033,1.281,.048);
        box(wine,x+.435*side,.858,z,.042,1.189,.498);
        for(let j=0;j<6;j++)box(rim,x+.455*side,.37+j*.052,z,.028,.019,.317);
        for(const h of [.274,.89,1.423])coin(brass,x+.34*side,h,z+.331,.021,.029);
      }
      box(iron,x,1.53,z,.947,.114,.738);
      box(gold,x,1.593,z,.921,.044,.693);
      box(wine,x,1.723,z,.826,.23,.613);
      box(iron,x,1.865,z,.927,.062,.656);
      box(gold,x,1.911,z,.714,.035,.524);
      sign(x,1.732,z+.314,.764,.169,enamel('TICKETS','#ffdda4','#5c2122'),.47);
      coin(brass,x,1.202,z+.349,.261,.085);
      coin(gold,x,1.202,z+.4,.219,.052);
      coin(ink,x,1.202,z+.431,.191,.028);
      for(let i=0;i<15;i++){
        const a=turn*i/15;
        coin(trim,x+.151*cos(a),1.202+.151*sin(a),z+.448,.014,.018);
      }
      coin(pale,x,1.202,z+.451,.122,.018);
      sign(x,1.202,z+.463,.155,.155,painted(128,128,c=>{
        c.fillStyle='#fde6b6';c.fillRect(0,0,128,128);c.fillStyle='#821e22';
        c.font='bold 122px Georgia, serif';c.textAlign='center';c.fillText('7',64,103);
      }));
      box(iron,x,.738,z+.342,.564,.195,.074);
      box(gold,x,.73,z+.389,.513,.107,.032);
      box(black,x,.722,z+.409,.459,.055,.019);
      const ticket=box(pale,x,.664,z+.459,.296,.137,.014);
      ticket.rotation.x=-.622;
      box(wine,x,.634,z+.491,.235,.016,.018).rotation.x=-.622;
      box(brass,x,.546,z+.421,.59,.038,.217);
      box(iron,x,.36,z+.32,.481,.083,.042);
      for(let j=-2;j<=2;j++)box(gold,x+.076*j,.361,z+.344,.054,.043,.012);
      coin(gold,x+.333,.935,z+.346,.076,.067);
      rod(brass,[x+.333,.935,z+.383],[x+.511,.794,z+.416],.029);
      coin(iron,x+.511,.794,z+.468,.05,.159);

      // A small canopy over the machine leaves the centre open to the rain.
      for(const px of [-4.78,-2.245]) {
        block(px,-.714,.286,.292);shade(px,-.714,.624,.59);
        pipe(iron,px,1.37,-.714,.061,2.74);
        for(const [h,r,d] of [[.158,.139,.316],[.345,.097,.067],[2.181,.077,.081],[2.53,.126,.104]])
          pipe(teal,px,h,-.714,r,d);
        for(const h of [.29,.382,2.23,2.566])pipe(gold,px,h,-.714,.096,.036);
        rod(iron,[px,2.043,-.714],[px,2.713,.584],.041);
        rod(teal,[px,2.723,-1.19],[px,2.723,.701],.046);
        const hoop=new T.TorusGeometry(.181,.018,6,19);
        draw(hoop,brass,px,2.514,-.338).rotation.y=PI/2;
      }
      for(let j=0;j<17;j++){
        const px=-4.972+j*.184;
        box(j%2 ? teal : 0x34736c,px,2.842,-.212,.185,.072,2.14).rotation.x=.122;
        box(iron,px-.093,2.89,-.212,.016,.029,2.151).rotation.x=.122;
        coin(j%2?teal:0x34736c,px,2.675,.829,.095,.055);
      }
      box(iron,-3.51,2.721,.853,3.194,.098,.113);
      box(gold,-3.51,2.652,.87,3.153,.018,.054);
      box(flame,x,2.619,.271,1.023,.061,.144);
      light(x,2.337,.678,5.47,4.82);glow(x,2.429,.635,1.961,.39);
      reflection(-3.405,.66,1.91,3.14,0xffac43,.78);
    }

    function board() {
      const x=3.2,z=-.6;
      // Include the switch cabinet at the back. The nearest walkable approach
      // to the map must be on its readable side, even with click-to-walk.
      block(x,z-.072,1.385,.547);shade(x,z,2.026,.876);
      for(const side of [-1,1]) {
        const px=x+side*.633;
        pipe(iron,px,1.121,z,.048,2.242);
        for(const [y,h,r] of [[.078,.155,.143],[.254,.201,.087],[.41,.035,.073],[2.21,.05,.073]])
          pipe(y>.4 ? gold : teal,px,y,z,r,h);
        ball(gold,px,2.315,z,.069,.092,.069);
      }
      box(iron,x,1.321,z,1.329,1.751,.119);
      box(teal,x,1.315,z+.062,1.25,1.686,.051);
      box(gold,x,1.287,z+.092,1.171,1.458,.037);
      box(iron,x,.257,z-.106,.818,.489,.408);
      box(brass,x,.268,z+.106,.726,.369,.036);
      box(teal,x,.268,z+.128,.668,.318,.024);
      coin(gold,x,.267,z+.152,.111,.042);
      const end=x+(live ? .208 : -.208);
      rod(iron,[x,.267,z+.179],[end,.394,z+.26],.035);
      ball(live?flame:red,end,.394,z+.26,.069,.069,.069);
      const map=painted(640,800,(c,w,h)=>{
        c.fillStyle='#f3deb2';c.fillRect(0,0,w,h);
        for(let i=0;i<100;i++) {
          c.save();c.translate(random()*w,random()*h);c.rotate(random()*1.4);
          c.fillStyle='#dbc797';c.fillRect(0,0,4+random()*150,3);c.restore();
        }
        c.strokeStyle='#8bb4bf';c.lineWidth=33;c.beginPath();
        for(let i=0;i<40;i++)c.lineTo(i*17,427+50*sin(i*.25));c.stroke();
        c.strokeStyle='#b2432e';c.lineWidth=24;c.beginPath();
        c.ellipse(320,425,202,236,-.37,0,turn);c.stroke();
        for(let j=0;j<8;j++) {
          const a=j*turn/8, dx=202*cos(a), dy=236*sin(a);
          const px=320+dx*cos(.37)+dy*sin(.37), py=425-dx*sin(.37)+dy*cos(.37);
          c.beginPath();c.arc(px,py,20,0,turn);c.fillStyle=j===4 ? '#203f48' : '#fffce0';
          c.fill();c.strokeStyle='#263942';c.lineWidth=7;c.stroke();
        }
        c.fillStyle='#23454b';c.font='bold 53px Georgia, serif';c.textAlign='center';
        c.fillText('CINEMA',320,100);c.fillText('HOME',328,450);
        c.fillStyle='#b34631';c.font='bold 42px Georgia, serif';c.fillText('NIGHT LINE',320,755);
      });
      sign(x,1.286,z+.114,1.111,1.379,map,.42);
      box(iron,x,2.057,z+.089,1.26,.268,.132);
      box(flame,x,1.924,z+.141,1.088,.036,.09);
      sign(x,2.065,z+.164,1.128,.217,enamel('CINEMA'),.53);
      pipe(gold,x,2.444,z,.039,.668);
      coin(gold,x,2.548,z,.322,.105);
      coin(trim,x,2.548,z+.053,.293,.052);
      sign(x,2.548,z+.084,.491,.491,painted(256,256,c=>{
        c.fillStyle='#f4dfad';c.fillRect(0,0,256,256);
        c.fillStyle='#912e31';c.beginPath();c.arc(128,128,122,0,turn);c.fill();
        c.fillStyle='#fff1cc';c.font='bold 202px Georgia, serif';c.textAlign='center';
        c.fillText('7',128,192);
      }),.53);
      light(x,2.03,z+.664,2.54,3.49,0xffd68c);
      glow(x,2.015,z+.29,1.317,.25);
      reflection(x,-.26,1.458,2.921,0xffbe64,.53);
    }

    function bench() {
      const x=4.503,z=1.641;
      block(x,z,.732,1.983);shade(x,z,1.08,2.47);
      for(const side of [-1,1]){
        const p=z+side*.783;
        for(const d of [-1,1])
          rod(iron,[x+.28*d,0,p],[x+.21*d,.432,p],.048);
        rod(iron,[x-.337,.408,p],[x+.282,.408,p],.047);
        rod(iron,[x+.226,.408,p],[x+.396,1.195,p],.051);
        rod(iron,[x-.217,.41,p],[x-.217,.698,p],.032);
        rod(brass,[x-.256,.698,p],[x+.298,.698,p],.043);
        ball(gold,x+.394,1.208,p,.068,.067,.067);
      }
      for(let i=0;i<5;i++)box(plank,x-.252+i*.118,.468,z,.107,.059,1.981);
      for(let i=0;i<3;i++)box(plank,x+.217+i*.042,.679+i*.182,z,.055,.139,1.969).rotation.z=-.215;
      // A small leather case and a rolled newspaper, left behind on the seat.
      box(wine,x-.024,.671,z+.426,.378,.339,.605);
      for(const s of [-1,1]) {
        box(brass,x-.219,.672,z+.426+.184*s,.028,.359,.046);
        box(brass,x-.024,.847,z+.426+.184*s,.396,.025,.046);
        box(gold,x-.237,.696,z+.426+.184*s,.025,.071,.068);
        rod(iron,[x,.83,z+.426+.08*s],[x,.923,z+.426+.08*s],.018);
      }
      box(iron,x,.923,z+.426,.034,.033,.186);
      pipe(pale,x,.549,z-.381,.053,.558).rotation.x=PI/2;
      pipe(0x934029,x,.55,z-.381,.055,.048).rotation.x=PI/2;
    }

    function lamp(x,z,side) {
      const a=x+side*.61;
      block(x,z,.364,.364);shade(x,z,.766,.766);
      pipe(iron,x,1.802,z,.057,3.604);
      for(const [h,r,d] of [[.054,.169,.108],[.191,.122,.164],[.373,.095,.239],[.514,.082,.044],
        [2.842,.084,.073],[3.381,.093,.079],[3.586,.08,.096]])pipe(h>.4 ? brass : iron,x,h,z,r,d);
      ball(gold,x,3.698,z,.072,.101,.072);
      rod(iron,[x,3.498,z],[a,3.498,z],.034);
      rod(iron,[x,3.03,z],[a,3.498,z],.026);
      pipe(brass,a,3.37,z,.032,.276);
      draw(new T.CylinderGeometry(.045,.247,.206,8),teal,a,3.255,z);
      pipe(gold,a,3.156,z,.251,.044);
      draw(new T.CylinderGeometry(.186,.116,.418,8),flame,a,2.927,z);
      for(let j=0;j<6;j++) {
        const angle=j*turn/6;
        rod(iron,[a+.194*cos(angle),3.17,z+.194*sin(angle)],[a+.123*cos(angle),2.695,z+.123*sin(angle)],.014);
      }
      pipe(iron,a,2.697,z,.161,.064);
      ball(gold,a,2.606,z,.057,.092,.057);
      const lantern=glow(a,2.944,z+.074,3.21,.61);
      const bulb=light(a,2.618,z,7.82,6.04);
      animate(t=>{
        const breath=.968+.031*sin(3.735*t+side)+.014*sin(10.33*t);
        lantern.material.opacity=breath*.61;bulb.intensity=7.82*breath;
      });
    }

    function street() {
      box(0x22324b,0,-.531,-.72,36,.188,12.42);
      for(let i=-5;i<=5;i++){
        const x=3.183*i,z=-7.23-.77*random(),height=3.66+random()*3.26;
        const brick=[0x293349,0x3f3a4d,0x3b4660,0x353e5b][Math.floor(random()*4)];
        box(brick,x,height/2-.39,z,3.148,height,2.57);
        box(slate,x,height-.359,z,3.207,.167,2.742);
        box(iron,x,height-.225,z,3.176,.146,2.661);
        for(const sign of [-1,1]) {
          box(iron,x,height+.187,z+sign*.706,3.193,.129,1.722).rotation.x=sign*.548;
          box(brick,x+sign*1.19,height+.695,z,.317,1.568,.473);
          box(rim,x+sign*1.19,height+1.461,z,.401,.142,.556);
          pipe(wine,x+sign*1.19,height+1.67,z,.117,.344);
        }
        for(let y=height-1.34;y>.38;y-=1.48)for(let j=-1;j<=1;j++) {
          const dx=x+j*.946;
          box(black,dx,y,z+1.318,.724,1.045,.074);
          box(random()>.72 ? lightGlass : 0x223651,dx,y,z+1.361,.578,.91,.028);
          box(iron,dx,y,z+1.388,.036,.908,.03);
          box(iron,dx,y+.123,z+1.388,.578,.037,.03);
          box(rim,dx,y-.515,z+1.376,.815,.077,.149);
        }
      }
      // A second row seen between the eaves and the tram wires.
      for(let i=0;i<19;i++){
        const h=3.29+6.41*random();
        box(0x20314e,1.82*(i-9),h/2,-11.8,1.99,h,3.41);
      }
      for(const side of [-1,1]) {
        const x=5.245*side;
        for(let j=0;j<20;j++) {
          const z=-2.3+.31*j;
          const h=j%5 ? .79 : .924;
          pipe(iron,x,h/2,z,j%5 ? .025 : .057,h);
          if(!(j%5))ball(brass,x,h+.025,z,.073,.073,.073);
        }
        for(const h of [.188,.757])box(rim,x,h,.624,.084,.066,6.024);
        for(let j=0;j<6;j++){
          const tx=side*(6.423+random()*1.615),tz=-3.5+1.27*j;
          pipe(0x262334,tx,.632,tz,.157,2.517);
          for(let i=0;i<6;i++) draw(new T.IcosahedronGeometry(.82),i%2?0x223446:0x243f4d,
            tx+cos(i*2.41)*.42,1.542+i*.269,tz+.623*sin(i*2.41),1.23,1.34,1.26);
        }
      }
    }

    function rain() {
      // Pause drops above the machine roof, and keep them out of the carriage.
      const count=474, positions=new Float32Array(count*6);
      const drops=Array.from({length:count},()=>{
        const x=(random()-.5)*14.67,z=random()*7.64-2.52;
        const roof=x>-5.12&&x<-1.92&&z<.96&&z>-1.38;
        return [x,z,random(),4+random()*2.2,roof ? 2.94 : .043];
      });
      const geo=new T.BufferGeometry();
      geo.setAttribute('position',new T.BufferAttribute(positions,3).setUsage(T.DynamicDrawUsage));
      const lines=new T.LineSegments(geo,new T.LineBasicMaterial({
        color:0xc3e3ff,transparent:true,opacity:.294,depthWrite:false,blending:T.AdditiveBlending
      }));
      lines.frustumCulled=false;root.add(lines);
      const splashGeo=new T.RingGeometry(.074,.084,18);
      const splashes=new T.InstancedMesh(splashGeo,new T.MeshBasicMaterial({
        color:0xb6dfff,transparent:true,opacity:.395,depthWrite:false
      }),24);
      splashes.userData.dynamic=true;splashes.frustumCulled=false;root.add(splashes);
      const cursor=new T.Object3D();
      cursor.rotation.x=-PI/2;
      const points=drops.filter(d=>Math.abs(d[0])<4.32&&d[1]<3.54&&d[4]<1).slice(0,splashes.count);
      animate(t=>{
        drops.forEach(([x,z,phase,speed,bottom],i)=>{
          const j=i*6,y=bottom+(7-bottom)*(1-(phase+t*speed/(7-bottom))%1);
          positions[j]=x;positions[j+1]=y;positions[j+2]=z;
          positions[j+3]=x+.014;positions[j+4]=y+.118;positions[j+5]=z;
        });
        geo.attributes.position.needsUpdate=true;
        points.forEach(([x,z,phase,speed],i)=>{
          const k=(phase+t*speed/6.957)%1, r=k<.279 ? k*5 : .0001;
          cursor.position.set(x,.025,z);cursor.scale.set(r,r,1);
          cursor.updateMatrix();splashes.setMatrixAt(i,cursor.matrix);
        });
        splashes.instanceMatrix.needsUpdate=true;
      });
    }

    street();
    tram();
    tickets();
    board();
    bench();
    lamp(4.76,-1.63,-1);
    lamp(-4.91,2.347,1);
    reflection(-4.117,2.13,2.026,1.61,0xffbe64,.66);
    reflection(4.112,-1.462,1.926,4.841,0xffbc61,.51);
    light(.034,3.33,.545,live?4.21:5.123,7.8,0x88baff);
    rain();
  };
})();
