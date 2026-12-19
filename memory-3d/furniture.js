// Original miniature furniture. Units are metres. The back of a piece is at -Z.
(() => {
  'use strict';
  const T = THREE;
  const pi = Math.PI, tau = pi * 2, half = pi * .5;
  window.furniture = function furniture(kind, kit) {
    const root = new T.Group();
    root.name = 'Furniture / ' + kind;
    const palette = new Map(), shapes = new Map();
    function paint(color, finish = {}) {
      if (color.isMaterial) return color;
      if (!palette.has(color))
        palette.set(color, new T.MeshStandardMaterial({color, roughness:.82, ...finish}));
      return palette.get(color);
    }
    const walnut = kit.wood(0x754129), oak = kit.wood(0xb77a45), dark = kit.wood(0x4a2a22);
    const gold = paint(0xc9954d, {metalness:.47,roughness:.31});
    const brass = paint(0x906039, {metalness:.48,roughness:.39});
    const iron = paint(0x303032, {metalness:.34,roughness:.59});
    const copper = paint(0xc26c41, {metalness:.49,roughness:.34});
    const ivory = paint(0xffebc2, {roughness:.42});
    const glass = paint(0x337473, {roughness:.18,metalness:.21});
    const ember = paint(0xff8032, {emissive:0xe2430b,emissiveIntensity:1.4});
    const glow = paint(0xffdf97, {emissive:0xff9b33,emissiveIntensity:1.2});
    const ink = 0x241827, paper = 0xe7cc99, linen = 0xffe5c7;
    const spines = [0x904039,0x3f6263,0x6f3931,0xa57141,0x354756,0x687450,0x8a5846,0x4c3850];
    let seed = 531;
    const random = () => (seed = seed * 16807 % 2147483647) / 2147483647;
    function mesh(geometry, material, x, y, z, parent = root) {
      const object = new T.Mesh(geometry, paint(material));
      object.position.set(x, y, z);
      object.castShadow = object.receiveShadow = true;
      parent.add(object);
      return object;
    }
    function part(x, y, z, parent = root) {
      const p = new T.Group();
      p.position.set(x, y, z);
      parent.add(p);
      return p;
    }
    // Keep planar faces broad. Only the narrow bands near the edges are rounded.
    function box(m,x,y,z,w,h,d,r=0,parent) {
      const key = [w,h,d,r].join('/');
      if (!shapes.has(key)) {
        const n = r ? 5 : 1;
        const geo = new T.BoxGeometry(w,h,d,n,n,n);
        if (r) {
          const v = geo.attributes.position, normal = geo.attributes.normal;
          const p = new T.Vector3(), mid = new T.Vector3(), dir = new T.Vector3();
          const size = [w,h,d];
          const radius = Math.min(r, Math.min(w,h,d) * .499);
          for (let i=0; i<v.count; i++) {
            p.fromBufferAttribute(v,i);
            for (let k=0; k<3; k++) {
              const c = p.getComponent(k), a = size[k] * .5;
              const step = Math.round(Math.abs(c) / a * 2.5 + .001);
              mid.setComponent(k, Math.sign(c) * (a-radius));
              dir.setComponent(k, Math.sign(c) * (step-1));
            }
            dir.normalize();
            p.copy(mid).addScaledVector(dir,radius);
            normal.setXYZ(i,dir.x,dir.y,dir.z);
            v.setXYZ(i,p.x,p.y,p.z);
          }
        }
        shapes.set(key,geo);
      }
      return mesh(shapes.get(key),m,x,y,z,parent);
    }
    function oval(m,x,y,z,rx,ry,rz,parent) {
      const n = Math.max(rx,ry,rz) > .1 ? 16 : 10;
      if (!shapes.has(n)) shapes.set(n,new T.SphereGeometry(1,n,n*.6 | 0));
      const o = mesh(shapes.get(n),m,x,y,z,parent);
      o.scale.set(rx,ry,rz);
      return o;
    }
    function cylinder(m,x,y,z,r,h,rb=r,parent,n=16) {
      return mesh(new T.CylinderGeometry(r,rb,h,n),m,x,y,z,parent);
    }
    function ring(m,x,y,z,r,t,parent,arc=tau) {
      return mesh(new T.TorusGeometry(r,t,6,28,arc),m,x,y,z,parent);
    }
    function disc(m,x,y,z,r,h,parent) {
      const o = cylinder(m,x,y,z,r,h,r,parent,24);
      o.rotation.x = half;
      return o;
    }
    function lathe(m,x,y,z,profile,parent,n=16) {
      const points = profile.map(([r,h]) => new T.Vector2(r,h));
      return mesh(new T.LatheGeometry(points,n),m,x,y,z,parent);
    }
    function piping(m,points,r,parent,closed=false) {
      const line = new T.CatmullRomCurve3(points.map(p=>new T.Vector3(...p)),closed);
      return mesh(new T.TubeGeometry(line,points.length*3,r,5,closed),m,0,0,0,parent);
    }
    function leg(x,z,h,r=.067,m=walnut) {
      lathe(m,x,0,z,[[0,0],[.7,0],[.96,.04],[.94,.1],[.57,.15],[.58,.2],[.83,.23],
        [.54,.26],[.86,.54],[1,.6],[.9,.66],[.62,.69],[.91,.74],[.91,.79],[.76,.8],
        [.76,.95],[1,1],[0,1]].map(([a,b])=>[a*r,b*h]),root,12);
      cylinder(brass,x,h*.12,z,.79*r,.014,.79*r,root,12);
    }
    function knob(x,y,z,parent) {
      disc(brass,x,y,z,.035,.012,parent);
      oval(gold,x,y,z+.028,.027,.027,.031,parent);
    }
    function panel(x,y,z,w,h,m=walnut,inset=dark,parent) {
      box(m,x,y,z,w,h,.038,.012,parent);
      box(inset,x,y,z+.021,w-.068,h-.062,.014,0,parent);
      box(m,x,y,z+.031,w-.096,h-.087,.022,.009,parent);
    }
    function board(y,w,d,m=walnut,z=0) {
      box(dark,0,y-.076,z,w-.073,.042,d-.036,.013);
      box(m,0,y-.034,z,w,.068,d,.019);
    }
    function frame(w,h,z,m=walnut) {
      for (const s of [-1,1]) {
        box(m,s*(w-.085)*.5,h*.5,z,.085,h,.08,.015);
        box(gold,s*(w*.5-.08),h*.5,z+.037,.009,h-.035,.01);
      }
    }
    function lamp(x,y,z,green=false) {
      const p = part(x,y,z);
      lathe(brass,0,0,0,[[0,0],[.148,0],[.15,.019],[.134,.04],[.072,.052],[.05,.081],
        [.027,.108],[.025,.32],[.047,.348],[.036,.39],[.026,.41],[0,.41]],p);
      cylinder(gold,0,.052,0,.092,.012,.092,p);
      if (green) {
        box(paint(0x35836b,{roughness:.2,emissive:0x174838}),0,.525,0,.45,.166,.228,.075,p);
        box(glow,0,.45,0,.413,.037,.196,.016,p);
        for (const s of [-1,1]) {
          piping(gold,[[0,.328,0],[s*.20,.353,0],[s*.233,.424,0],[s*.233,.515,0]],.014,p);
          oval(gold,s*.225,.521,0,.036,.031,.031,p);
        }
      } else {
        lathe(glass,0,.083,0,[[0,0],[.068,.01],[.099,.044],[.085,.107],[.053,.159],
          [.035,.21],[.06,.223],[0,.24]],p);
        cylinder(glow,0,.49,0,.14,.279,.23,p,32);
        for (let i=0; i<32; i++) {
          const a = tau*i/32, rib = box(0xe6af73,.186*Math.sin(a),.49,.186*Math.cos(a),.007,.293,.006,0,p);
          rib.rotation.order = 'YXZ';
          rib.rotation.set(-.31,a,0);
        }
        for (const [h,r] of [[.63,.142],[.35,.23]]) ring(brass,0,h,0,r,.009,p).rotation.x=half;
        oval(gold,0,.646,0,.024,.028,.024,p);
      }
      cylinder(brass,.102,.33,.061,.004,.255,.004,p,6);
      oval(gold,.102,.195,.061,.012,.022,.012,p);
    }
    function mug(x,y,z,m=ivory,parent) {
      const p = part(x,y,z,parent);
      lathe(m,0,0,0,[[0,0],[.045,0],[.044,.015],[.068,.046],[.078,.11],[.069,.11],[.059,.048],[0,.03]],p);
      cylinder(0x694437,0,.091,0,.069,.006,.069,p);
      ring(gold,0,.11,0,.075,.004,p).rotation.x=half;
      ring(m,.072,.066,0,.037,.009,p);
      return p;
    }
    function vase(x,y,z,m=glass,size=1) {
      const p=part(x,y,z);
      p.scale.setScalar(size);
      lathe(m,0,0,0,[[0,0],[.082,0],[.077,.02],[.112,.07],[.103,.145],[.049,.225],
        [.041,.28],[.054,.294],[.047,.306],[.034,.294],[.035,.254],[0,.24]],p);
      ring(gold,0,.294,0,.053,.005,p).rotation.x=half;
      for(let i=0;i<5;i++) {
        const a=i*2.4;
        const x1=.128*Math.cos(a), z1=.112*Math.sin(a), y1=.40+random()*.13;
        piping(0x4c6544,[[0,.266,0],[x1*.3,.35,z1*.4],[x1,y1,z1]],.005,p);
        oval(0x607044,x1*.68,.366,z1*.68,.029,.081,.016,p).rotation.z=-x1*6;
        oval(i%2?0xe4906a:ivory,x1,y1,z1,.047,.043,.046,p);
        oval(gold,x1,y1+.033,z1,.019,.016,.021,p);
      }
    }
    function book(x,y,z,w,h,d,m,parent) {
      const p=part(x,y,z,parent);
      box(paper,0,h/2,-d/2,w-.012,h-.018,d-.026,0,p);
      box(m,0,h/2,0,w,h,.034,.012,p);
      for (const s of [-1,1]) {
        box(m,s*(w/2-.004),h/2,-d/2,.008,h,d,0,p);
        box(gold,0,h/2+s*h*.372,.018,w*.96,.009,.004,0,p);
      }
      box(brass,0,h*.66,.018,w*.74,h*.17,.004,0,p);
      box(0xf0cb83,0,h*.682,.021,w*.5,.006,.004,0,p);
      return p;
    }
    function books(from,to,y,z) {
      for(let x=from;x<to-.07;) {
        const w=Math.min(to-x,.058+.075*random());
        const m=spines[Math.floor(random()*8)];
        book(x+w*.5,y,z-random()*.036,w,.265+.129*random(),.28+random()*.07,m);
        x+=w+.003;
      }
    }
    function teddy(x,y,z) {
      const p=part(x,y,z);
      const fur=0xbe7840, snout=0xf1ba7c, paw=0x8c5029;
      oval(fur,0,.169,0,.135,.177,.106,p);
      oval(snout,0,.18,.079,.083,.112,.039,p);
      oval(fur,0,.361,.015,.154,.14,.127,p);
      oval(snout,0,.331,.128,.069,.054,.042,p);
      oval(ink,0,.352,.169,.026,.018,.011,p);
      for (const s of [-1,1]) {
        oval(fur,.123*s,.456,.016,.064,.063,.034,p);
        oval(paw,.123*s,.456,.04,.041,.04,.018,p);
        oval(ink,.064*s,.384,.129,.014,.016,.011,p);
        oval(fur,.131*s,.195,.043,.045,.109,.049,p).rotation.z=.42*s;
        oval(fur,.105*s,.064,.074,.062,.061,.112,p);
        oval(paw,.105*s,.064,.178,.043,.044,.018,p);
        oval(0x973c30,.035*s,.246,.101,.04,.025,.019,p).rotation.z=.21*s;
      }
      p.rotation.x=-.16;
      p.rotation.y=-.35;
    }
    function quilt() {
      const quilt = part(0,0,.305);
      const stripes = [0x9d4744,0xd77458,0x963e45,0xb6594b];
      box(0x8f3d3c,0,.61,0,2.016,.285,1.858,.113,quilt);
      for (let row=0;row<6;row++)
        for (let col=0;col<7;col++) {
          const x=(col-3)*.278, z=(row-2.5)*.292;
          const m=stripes[(row*2+col)%stripes.length];
          box(m,x,.717,z,.284,.123,.3,.054,quilt);
          if ((col+row)%2) {
            const leaf=box(0xeab582,x,.779,z,.093,.004,.093,0,quilt);
            leaf.rotation.y=pi/4;
            box(m,x,.784,z,.039,.004,.039,0,quilt).rotation.y=pi/4;
          }
        }
      for(const s of [-1,1]) {
        const path=[];
        for(let i=0;i<=42;i++) {
          const z=-.87+i*1.74/42, x=s*(.97+.023*Math.sin(i*1.8));
          path.push([x,.394+.015*Math.cos(i*1.8),z]);
          if (i%2===0)
            oval(0xefcbaf,x*.99,.451,z,.042,.141,.079,quilt).rotation.x=.16*Math.sin(i);
          if (i%3===0)
            oval(stripes[i%4],x,.586,z,.05,.15,.14,quilt).rotation.x=.11*Math.sin(i);
        }
        piping(0xbc6252,path,.019,quilt);
      }
      box(linen,0,.753,-.793,2.027,.15,.286,.067,quilt);
      for(const z of [-.709,-.668]) box(0xb1805e,0,.829,z,1.92,.003,.012,0,quilt);
    }
    function dial(x,y,z) {
      disc(brass,x,y,z,.286,.041);
      disc(ivory,x,y,z+.024,.253,.023);
      ring(gold,x,y,z+.036,.258,.017);
      for(let i=0;i<12;i++) {
        const a=tau*i/12, p=part(x+.209*Math.sin(a),y+.209*Math.cos(a),z+.04);
        p.rotation.z=-a;
        const n=i%3===0?3:1;
        for(let j=0;j<n;j++) box(ink,(j-(n-1)/2)*.018,0,0,.01,.045,.005,0,p);
      }
      for(const [a,length] of [[-.92,.176],[1.19,.133]]) {
        const hand=part(x,y,z+.043);
        hand.rotation.z=a;
        box(ink,0,length*.42,0,.014,length,.009,0,hand);
      }
      disc(gold,x,y,z+.054,.018,.014);
    }
    function hearth(x,y,z,small) {
      const p=part(x,y,z);
      if (small) p.scale.set(.59,.57,.59);
      for(const s of [-1,1]) {
        const log=cylinder(0x5f3526,.025*s,.106,.023*s,.083,.764,.074,p,9);
        log.rotation.set(.18,.168*s,half+.094*s);
      }
      for(let i=-4;i<=4;i++) {
        const size=.122+.12*random();
        const flicker=oval(ember,.093*i,size,.001,.075,size,.076,p);
        flicker.rotation.z=.33*Math.sin(i);
        oval(glow,.093*i,size*.75,.059,.052,size*.64,.05,p);
        oval(ember,.095*i,.087,.138,.064,.034,.045,p);
      }
      for(const y1 of [.092,.24]) box(iron,0,y1,.168,1.015,.032,.049,0,p);
      for(let i=-4;i<=4;i++) {
        const x1=i*.119;
        cylinder(iron,x1,.19,.175,.014,.304,.014,p,8);
        oval(brass,x1,.345,.175,.025,.031,.026,p);
      }
    }
    switch (kind) {
      case 'lamp':
        lamp(0,0,0);
        break;
      case 'bed': {
        box(walnut,0,.341,0,1.963,.182,2.41,.034);
        box(linen,0,.521,0,1.934,.255,2.43,.116);
        for(const s of [-1,1])
          for (const t of [-1,1]) {
            const h=t<0?1.431:.792;
            const x=s*.951, z=t*1.225;
            leg(x,z,.382,.074);
            cylinder(walnut,x,(h+.31)/2,z,.05,h-.31);
            for (const y of [.422,h-.094,h]) cylinder(oak,x,y,z,.064,.04);
            oval(walnut,x,h+.079,z,.068,.082,.068);
            oval(gold,x,h+.153,z,.029,.029,.029);
          }
        panel(0,.795,-1.231,1.88,1.059,walnut,oak);
        const arc=[[ -.943,1.285,-1.225],[-.61,1.341,-1.225],[0,1.466,-1.225],[.61,1.341,-1.225],[.943,1.285,-1.225]];
        piping(walnut,arc,.061);
        oval(walnut,0,1.296,-1.226,.621,.17,.041);
        oval(gold,0,1.332,-1.174,.107,.061,.012);
        for(const s of [-1,1]) {
          panel(s*.45,.931,-1.153,.83,.57,oak,brass);
          const pillow=part(s*.419,.784,-.861);
          pillow.rotation.set(-.315,.065*s,.052*s);
          box(linen,0,0,0,.846,.273,.597,.134,pillow);
          piping(0xd7ad8a,[[-.409,0,-.195],[-.33,0,-.283],[.33,0,-.283],[.41,0,-.195],
            [.41,0,.195],[.33,0,.283],[-.33,0,.283],[-.41,0,.195]],.009,pillow,true);
        }
        panel(0,.476,1.235,1.828,.472,walnut,brass);
        box(oak,0,.711,1.227,1.853,.052,.103,.023);
        quilt();
        teddy(.631,.808,-.454);
        break;
      }
      case 'desk':
      case 'table': {
        const desk=kind==='desk', w=desk?2.35:2.75, d=desk?1.02:1.32;
        for(const s of [-1,1]) {
          box(walnut,0,.677,s*(d/2-.128),w-.284,.194,.091,.01);
          box(walnut,s*(w/2-.149),.677,0,.083,.194,d-.243,.01);
          for(const t of [-1,1]) leg(s*(w/2-.153),t*(d/2-.138),.776,.083);
        }
        board(.84,w,d,desk?walnut:oak);
        if(desk) {
          for(let i=-1;i<=1;i++) {
            panel(i*.626,.673,.425,.614,.178,walnut,brass);
            knob(i*.626,.681,.471);
          }
          box(0x345450,0,.841,.036,1.376,.007,.694);
          lamp(-.8,.84,-.22,true);
          const letters=part(.816,.846,.136);
          letters.rotation.y=-.213;
          for(let i=0;i<3;i++) {
            const sheet=part(0,i*.006,0,letters);
            sheet.rotation.y=.139*i;
            box(paper,0,0,0,.366,.005,.243,0,sheet);
            for(let j=0;j<4;j++) box(brass,-.062,.004,.012+j*.018,.156-j*.013,.002,.004,0,sheet);
          }
          cylinder(ink,.915,.907,-.21,.069,.126,.082);
          cylinder(gold,.915,.984,-.21,.044,.038);
          cylinder(0x262031,.92,1.063,-.199,.009,.236).rotation.z=-.31;
          oval(ivory,.969,1.18,-.201,.031,.095,.016).rotation.z=-.32;
        } else {
          for(let j=-1;j<=1;j++) box(walnut,0,.84,.326*j,2.708,.001,.008);
        }
        break;
      }
      case 'nightstand':
        for(const s of [-1,1])
          for(const t of [-1,1]) leg(.292*s,.237*t,.226);
        box(dark,0,.406,0,.752,.499,.638,.017);
        board(.72,.82,.72);
        frame(.763,.631,.298);
        for(let i=0;i<2;i++) {
          panel(0,.282+.219*i,.324,.594,.206);
          knob(0,.282+.219*i,.383);
        }
        break;
      case 'chair':
        for (const s of [-1,1]) {
          for(const t of [-1,1]) leg(.24*s,.242*t,.42,.046);
          box(walnut,.238*s,.712,-.265,.049,.755,.055,.018).rotation.x=-.062;
          oval(oak,.238*s,1.093,-.284,.038,.051,.036);
          box(walnut,.24*s,.219,0,.029,.029,.466,.01);
        }
        box(walnut,0,.407,0,.618,.082,.634,.031);
        box(0x937546,0,.461,.032,.559,.075,.551,.036);
        box(oak,0,.995,-.285,.51,.119,.062,.03);
        for(let i=-2;i<=2;i++) cylinder(walnut,i*.073,.676,-.267,.014,.557,.021).rotation.x=-.062;
        break;
      case 'couch': {
        const velvet=0x31625b, trim=0x65826b, seam=0x214b46;
        for(const s of [-1,1])
          for(const t of [-1,1]) leg(s*1.215,t*.365,.217,.092,dark);
        box(seam,0,.247,0,2.707,.191,.978,.077);
        box(walnut,0,.179,0,2.678,.065,.965,.032);
        box(velvet,0,.695,-.346,2.657,.759,.323,.151).rotation.x=-.124;
        for (let i=-1;i<=1;i++) {
          box(velvet,i*.759,.393,.109,.764,.163,.786,.077);
          box(trim,i*.759,.39,.498,.727,.009,.008);
          for(let j=0;j<3;j++)
            for (let k=0;k<2;k++) {
              const x=i*.759+(j-1)*.251+(k?.041:-.041), y=.638+k*.219;
              oval(velvet,x,y,-.214,.181,.157,.126);
              disc(seam,x,y,-.093,.02,.015);
            }
        }
        piping(trim,[[-1.237,.971,-.266],[-.99,1.04,-.303],[0,1.066,-.312],[.99,1.04,-.303],[1.237,.971,-.266]],.016);
        for(const s of [-1,1]) {
          box(velvet,s*1.247,.514,.007,.303,.544,.99,.145);
          cylinder(velvet,s*1.265,.733,.023,.155,.931).rotation.x=half;
          ring(trim,s*1.265,.733,.489,.127,.009);
          disc(seam,s*1.265,.733,.491,.034,.015);
          for(let i=0;i<6;i++) disc(brass,s*1.248,.286+.045*i,.497,.011,.009);
        }
        break;
      }
      case 'clock': {
        box(dark,0,1.169,-.055,.626,2.212,.355,.04);
        box(dark,0,.039,0,.765,.078,.449,.013);
        board(.153,.795,.5);
        box(walnut,0,.313,0,.74,.369,.456,.023);
        panel(0,.315,.214,.626,.278,walnut,brass);
        board(.53,.756,.492);
        box(ink,0,1.081,.138,.455,1.17,.045,.018);
        ring(brass,0,1.081,.174,.194,.014).scale.y=2.67;
        for (const s of [-1,1]) {
          cylinder(walnut,.288*s,1.08,.143,.047,1.159);
          for(const y of [.597,1.537]) {
            cylinder(gold,.288*s,y,.143,.057,.035);
            cylinder(oak,.288*s,y+.038,.143,.066,.04);
          }
          const low=s>0?.903:1.027;
          cylinder(gold,.103*s,(low+1.635)/2,.165,.006,1.635-low);
          cylinder(brass,.103*s,low,.17,.031,.184);
        }
        cylinder(gold,0,1.213,.188,.013,.821);
        disc(gold,0,.798,.189,.124,.026);
        disc(brass,0,.798,.204,.088,.014);
        disc(gold,0,.798,.211,.069,.013);
        board(1.714,.746,.489);
        box(walnut,0,1.985,-.008,.708,.6,.349,.022);
        disc(walnut,0,2.074,.002,.339,.34);
        ring(brass,0,2.074,.171,.309,.013);
        dial(0,2.033,.178);
        for(const s of [-1,1]) {
          cylinder(walnut,s*.319,1.988,.177,.03,.592);
          oval(brass,s*.317,2.312,.175,.042,.059,.042);
        }
        oval(gold,0,2.408,0,.045,.053,.045);
        break;
      }
      case 'books':
        board(.152,1.692,.54);
        box(dark,0,1.309,-.222,1.584,2.444,.063);
        for(const s of [-1,1]) box(walnut,s*.755,1.297,0,.088,2.43,.466,.017);
        frame(1.608,2.524,.221);
        board(2.609,1.704,.55);
        for(let row=0;row<5;row++) {
          const y=.165+.474*row;
          box(walnut,0,y-.023,.003,1.502,.046,.46,.009);
          if(row===2) {
            vase(-.431,y,.034,ivory,.791);
            books(-.16,.674,y,.207);
          } else if(row===3) {
            books(-.681,.083,y,.201);
            for(let j=0;j<4;j++) {
              const stack=book(.526,y+.032+j*.068,.193,.068,.401,.314,spines[j]);
              stack.rotation.set(0,j*.044,half,'YXZ');
            }
          } else {
            books(-.677,.671,y,.203);
          }
        }
        break;
      case 'pantry': {
        const mint=0x738878, trim=0xa5ad8d;
        box(dark,0,.027,0,1.922,.054,.527,.01);
        box(mint,0,.449,0,2.006,.85,.571,.017);
        board(.906,2.1,.64,oak);
        for(const s of [-1,1]) {
          for(const k of [-1,1]) {
            const x=.481*s+.23*k;
            panel(x,.36,.283,.439,.57,trim,mint);
            knob(x-k*.13,.499,.349);
          }
          panel(.481*s,.732,.283,.916,.174,trim,mint);
          knob(.481*s,.746,.349);
          box(mint,s*.947,1.639,-.092,.079,1.467,.419,.017);
        }
        for(let i=-8;i<=8;i++) box(trim,i*.112,1.622,-.267,.111,1.486,.059,.01);
        box(mint,0,2.371,-.083,2.076,.091,.478,.026);
        box(oak,0,2.43,-.083,2.097,.04,.501,.018);
        for(const y of [1.431,1.89]) box(oak,0,y-.027,-.081,1.879,.054,.409,.012);
        for(let j=-2;j<=2;j++) {
          const x=.349*j;
          disc(ivory,x,2.064,-.138,.163,.037);
          ring(glass,x,2.064,-.116,.135,.009);
          ring(gold,x,2.064,-.116,.095,.004);
          for(let j=0;j<5;j++) oval(glass,x+.031*Math.sin(j*1.257),2.064+.031*Math.cos(j*1.257),-.117,.012,.014,.005);
          mug(x,1.447,.003,j%2?glass:ivory);
          const r=.104+random()*.03, h=.194+random()*.141;
          const m=j===-1?glass:ivory;
          const jar=part(x,.906,-.033);
          lathe(m,0,0,0,[[0,0],[r*.8,0],[r,.029],[r,h-.033],[r*.716,h],[0,h]],jar);
          cylinder(oak,0,h+.016,0,r*.818,.037,r*.872,jar);
          oval(brass,0,h+.052,0,.026,.024,.026,jar);
          box(paper,0,h*.534,r,.115,.079,.008,0,jar);
          for(let k=0;k<3;k++) box(brass,0,h*.534+.013*(k-1),r+.006,.062-.014*k,.004,.002,0,jar);
        }
        break;
      }
      case 'stove': {
        for(const s of [-1,1])
          for(const t of [-1,1]) leg(s*.659,t*.344,.195,.077,iron);
        box(iron,0,.52,0,1.479,.793,.785,.033);
        box(0x192024,0,.927,0,1.55,.073,.85,.021);
        box(iron,0,1.088,-.372,1.484,.31,.061,.025);
        cylinder(iron,-.529,1.936,-.264,.114,2.09);
        for(const y of [1.241,2.562]) cylinder(0x1f1b22,-.529,y,-.264,.139,.055);
        panel(.377,.444,.386,.571,.497,iron,brass);
        box(ink,.377,.436,.441,.416,.312,.021,.01);
        box(brass,.377,.624,.464,.403,.038,.041,.018);
        box(ink,-.30,.42,.396,.66,.419,.035,.017);
        hearth(-.30,.28,.421,true);
        for(let j=-3;j<=3;j++) {
          disc(brass,.192*j,.806,.398,.051,.039);
          disc(iron,.192*j,.806,.427,.038,.022);
          box(gold,.192*j,.819,.444,.009,.032,.007);
        }
        for(const s of [-1,1]) {
          const x=s*.351;
          cylinder(iron,x,.975,.072,.255,.037);
          if (s>0) {
            cylinder(copper,x,1.099,.072,.228,.201,.202);
            cylinder(brass,x,1.203,.072,.241,.025);
            oval(copper,x,1.221,.072,.206,.057,.206);
            oval(iron,x,1.298,.072,.055,.029,.055);
            for(const t of [-1,1]) ring(brass,x+t*.233,1.143,.072,.061,.013).rotation.x=half;
          } else {
            oval(copper,x,1.135,.082,.209,.15,.204);
            cylinder(iron,x,1.269,.082,.113,.035);
            oval(brass,x,1.31,.082,.037,.038,.037);
            cylinder(copper,x-.201,1.194,.082,.038,.281,.074).rotation.z=.84;
            ring(iron,x,1.24,.082,.171,.023,root,pi);
          }
        }
        break;
      }
      case 'fireplace': {
        box(0x554037,0,.699,-.164,1.917,1.367,.292);
        box(ink,0,.66,.004,1.426,1.159,.071);
        box(0x6f5549,0,.058,0,2.232,.116,.642,.021);
        box(walnut,0,1.274,0,2.08,.365,.525,.025);
        panel(0,1.275,.249,1.405,.274,walnut,brass);
        for(const s of [-1,1]) {
          const x=.866*s;
          box(walnut,x,.741,.016,.346,1.339,.531,.028);
          for(let i=-2;i<=2;i++) cylinder(oak,x+i*.047,.67,.275,.016,.941);
          for(const y of [.192,1.136,1.348]) {
            box(dark,x,y,.011,.396,.127,.588,.017);
            box(oak,x,y+.061,.011,.399,.029,.594,.011);
          }
          oval(brass,x,1.244,.297,.074,.071,.02);
          oval(brass,s*.323,1.273,.315,.239,.013,.014);
        }
        oval(gold,0,1.268,.313,.068,.072,.021);
        for(let j=0;j<4;j++)
          for(let i=-4;i<=4;i++)
            box(j%2===0?0x70412f:0x5d372d,.146*i+(j%2)*.068,.165+j*.103,.056,.141,.098,.039,.01);
        board(1.55,2.25,.64);
        hearth(0,.111,.113,false);
        const mirror=part(0,2.232,-.213);
        mirror.scale.y=1.113;
        disc(paint(0x748d8c,{roughness:.29,metalness:.25}),0,0,0,.497,.045,mirror);
        ring(walnut,0,0,0,.543,.074,mirror);
        ring(gold,0,0,.061,.497,.028,mirror);
        ring(brass,0,0,.039,.591,.029,mirror);
        for (let j=0;j<20;j++) oval(gold,.547*Math.sin(j*tau/20),.547*Math.cos(j*tau/20),.074,.014,.014,.014,mirror);
        vase(-.824,1.55,0,ivory);
        for(let j=0;j<2;j++) {
          const h=.167+j*.142;
          const x=.644+j*.192;
          cylinder(brass,x,1.55+h/2,.014,.022,h,.039);
          cylinder(gold,x,1.57,.014,.073,.028,.087);
          cylinder(gold,x,1.55+h,.014,.057,.039);
          cylinder(ivory,x,1.633+h,.014,.035,.162);
          oval(glow,x,1.749+h,.014,.02,.051,.019);
        }
        break;
      }
      case 'piano': {
        box(dark,0,.687,-.15,1.882,1.343,.431,.031);
        board(1.419,1.95,.512,dark,-.108);
        panel(0,1.11,.071,1.746,.426,walnut,brass);
        panel(0,.361,.073,1.657,.554,walnut);
        for (const s of [-1,1]) {
          leg(.849*s,.272,.719,.077,dark);
          box(walnut,.851*s,.813,.209,.107,.191,.333,.039);
          box(walnut,.908*s,.705,-.101,.102,1.362,.514,.012);
        }
        box(dark,0,.729,.216,1.83,.117,.327,.021);
        for(let i=-22;i<=22;i++) {
          box(ivory,i*.035,.804,.251,.033,.038,.23,.005);
          if (![2,6].includes((i+28)%7) && i<22)
            box(ink,i*.035+.0175,.839,.213,.021,.048,.146,.005);
        }
        for(let i=-1;i<=1;i++) box(brass,i*.07,.071,.186,.046,.04,.226,.014);
        box(oak,0,.906,.151,.909,.033,.101,.011);
        for (const s of [-1,1]) {
          const p=part(s*.116,.928,.155);
          p.rotation.set(-.147,s*.091,0);
          box(paper,0,.148,0,.23,.301,.009,0,p);
          for(let j=0;j<4;j++) {
            for(let i=0;i<5;i++) box(0x8f7355,0,.04+.062*j+i*.007,.005,.193,.002,.002,0,p);
            for(let i=0;i<8;i++) oval(ink,-.082+i*.024,.04+.062*j+.027*random(),.008,.005,.004,.002,p);
          }
        }
        vase(-.717,1.422,-.063);
        break;
      }
      default:
        throw new Error('Unknown furniture: ' + kind);
    }
    return root;
  };
})();

