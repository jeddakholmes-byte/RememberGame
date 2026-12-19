// Exterior rooms. Coordinates are in metres, with the terrace at y = 0.
(() => {
  'use strict';
  window.makeGarden = function (id, { root, block, shade, animate }, bloom = false) {
    const T = THREE, { PI, sin, cos } = Math, tau = PI * 2;
    const garden = id === 'glasshouse';
    let seed = garden ? 2503 : 715;
    const random = () => (seed = Math.imul(1664525, seed) + 1013904223 >>> 0) / 4294967296;
    const rand = (a, b) => a + random() * (b - a);
    const pick = items => items[Math.floor(random() * items.length)];
    const v = (x, y, z) => new T.Vector3(x, y, z);
    const Y = v(0, 1, 0);
    const position = [], colour = [], normal = [], index = [];
    const colours = new Map();
    function rgb(c) {
      if (!colours.has(c)) colours.set(c, new T.Color(c));
      return colours.get(c);
    }
    // Write directly into one draw buffer per room, including the leaf veins,
    // masonry and ironwork. No individual foliage objects survive construction.
    const cube = new T.BoxGeometry(1, 1, 1), pebble = new T.IcosahedronGeometry(1);
    const oval = new T.SphereGeometry(1, 9, 6);
    const transform = new T.Matrix4(), normals = new T.Matrix3(), point = v();
    const rotation = new T.Quaternion(), euler = new T.Euler();
    function solid(shape, c, p, scale, q, brightness = 1) {
      const tint = rgb(c), layer = position.length / 3;
      transform.compose(p, q, scale);
      normals.getNormalMatrix(transform);
      const a = shape.attributes;
      for (let i = 0; i < a.position.count; i++) {
        point.fromBufferAttribute(a.position, i).applyMatrix4(transform).toArray(position, position.length);
        point.fromBufferAttribute(a.normal, i).applyNormalMatrix(normals).toArray(normal, normal.length);
        colour.push(tint.r * brightness, tint.g * brightness, tint.b * brightness);
        if (!shape.index) index.push(layer + i);
      }
      if (shape.index) for (const i of shape.index.array) index.push(layer + i);
    }
    function shape(g, c, x, y, z, w, h, d, yaw = 0, pitch = 0, roll = 0, b = 1) {
      solid(g, c, v(x, y, z), v(w, h, d), rotation.setFromEuler(euler.set(pitch, yaw, roll, 'YXZ')), b);
    }
    const box = (...args) => shape(cube, ...args);
    const stone = (...args) => shape(pebble, ...args);
    const ball = (...args) => shape(oval, ...args);
    function face(c, a, b, d, f) {
      const base = position.length / 3, tint = rgb(c);
      const n = v().subVectors(b, a).cross(v().subVectors(d, a)).normalize();
      for (const p of f ? [a, b, d, f] : [a, b, d]) {
        p.toArray(position, position.length);
        n.toArray(normal, normal.length);
        colour.push(tint.r, tint.g, tint.b);
      }
      index.push(base, base + 1, base + 2);
      if (f) index.push(base, base + 2, base + 3);
    }
    function rod(c, a, b, r, s = r, sides = 6, caps = false) {
      const axis = v().subVectors(b, a).normalize();
      const u = v().crossVectors(axis, Math.abs(axis.y) > .98 ? v(1, 0, 0) : Y).normalize();
      const w = v().crossVectors(axis, u);
      let p, q;
      for (let i = 0; i <= sides; i++) {
        const t = i * tau / sides;
        const dir = v().addScaledVector(u, cos(t)).addScaledVector(w, sin(t));
        const lo = a.clone().addScaledVector(dir, r), hi = b.clone().addScaledVector(dir, s);
        if (i) {
          face(c, p, lo, hi, q);
          if (caps) {
            face(c, a, lo, p);
            face(c, b, q, hi);
          }
        }
        p = lo; q = hi;
      }
    }
    const pot = (c, x, y, z, h, r, s = r, sides = 12) => rod(c, v(x,y,z), v(x,y+h,z), r, s, sides, true);
    function chain(c, points, thickness) {
      for (let i = 1; i < points.length; i++) rod(c, points[i-1], points[i], thickness, thickness, 5);
    }
    function arc(c, x, y, z, r, depth, start = 0, end = PI, steps = 16) {
      chain(c, Array.from({length: steps + 1}, (_, i) => {
        const a = start + i * (end - start) / steps;
        return v(x + r * cos(a), y + r * sin(a), z);
      }), depth);
    }

    const iron = garden ? 0x36564c : 0x293945, gold = 0xc3944e, bark = 0x594133;
    const leaves = garden ? [0x58733a,0x8c9c49,0x43673b,0x6a8647,0x384e31] :
      [0x314f46,0x375451,0x627760,0x416554,0x566f52];
    const flowers = [0xffedd0,0xfff6ea,0xffdda9,0xe4a295];
    function leaf(p, yaw, length, rise, c, width = .28) {
      const a = v(cos(yaw) * length, rise, sin(yaw) * length);
      const e = p.clone().add(a), half = p.clone().addScaledVector(a, .46);
      const n = v(-sin(yaw), 0, cos(yaw)).multiplyScalar(length * width);
      const vein = half.clone().add(v(0, length * .17, 0));
      face(c, p, half.clone().add(n), e, vein);
      face(c, p, vein, e, half.clone().sub(n));
    }
    function blossom(p, size, c, lily = false) {
      const toward = v(rand(-.6,.6), rand(.2,.95), rand(.2,.9)).normalize();
      const right = v().crossVectors(Y, toward).normalize(), up = v().crossVectors(toward, right);
      const count = lily ? 6 : 5;
      for (let i=0; i<count; i++) {
        const a = i * tau / count, l = size * rand(.87,1.1);
        const axis = v().addScaledVector(right,cos(a)).addScaledVector(up,sin(a));
        const side = v().crossVectors(toward,axis).multiplyScalar(l * (lily ? .23 : .35));
        const mid = p.clone().addScaledVector(axis,.58*l).addScaledVector(toward,(lily ? .7 : .23)*l);
        const tip = p.clone().addScaledVector(axis,l).addScaledVector(toward,.4*l);
        face(c,p,mid.clone().sub(side),tip,mid.clone().add(side));
        if (lily) {
          const pollen = p.clone().addScaledVector(axis,.21*l).addScaledVector(toward,.7*l);
          rod(0xe8ce88,p,pollen,.004,.003,3);
          stone(0xb67236,pollen.x,pollen.y,pollen.z,.012,.019,.011);
        }
      }
      stone(0xe9b558,p.x,p.y+.009,p.z+.009,size*.24,size*.25,size*.24);
    }
    function herbs(x, y, z, size, flowering = false, count = 14) {
      for (let i=0; i<count; i++) {
        const a = rand(0,tau), d = rand(0,.29) * size, h = rand(.18,.78)*size;
        const p = v(x+d*cos(a), y, z+d*sin(a));
        leaf(p,a,rand(.28,.62)*size,h,pick(leaves));
        if (flowering && i % 4 === 0) {
          const tip = p.clone().add(v(.18*size*cos(a),h+.21*size,.18*size*sin(a)));
          rod(0x476037,p,tip,.009,.005,3);
          blossom(tip,.087*size,pick(flowers));
        }
      }
    }
    function ivy(x,y,z,n,size) {
      let last = v(x,y,z);
      for (let i=1; i<=n; i++) {
        const p=v(x+sin(i*.72)*.05,y-i*size*.54,z+cos(i*.86)*.06);
        rod(pick(leaves),last,p,.01,.008,4);
        leaf(p,(i%2 ? .3 : PI-.3)+rand(-.5,.5),size*.83,-size*.72,pick(leaves),.52);
        last=p;
      }
    }

    function tree(x, z, scale, pear) {
      const origin = v(x,0,z);
      const at = (a,b,c) => origin.clone().add(v(a,b,c).multiplyScalar(scale));
      const fork = at(-.22,1.69,0);
      rod(bark,origin,at(-.08,.63,.02),.35*scale,.23*scale,9);
      rod(bark,at(-.08,.61,.02),fork,.24*scale,.19*scale,9);
      for (let i=0; i<7; i++) {
        const a = i * tau / 7;
        rod(bark, at(0,.32,0),at(.7*cos(a),.01,.69*sin(a)),.16*scale,.022*scale,6);
      }
      for (let j=0; j<7; j++) {
        const a = j * 2.4, bend = at(-.12+.78*cos(a),rand(2,2.77),sin(a)*.64);
        rod(bark,fork,bend,.135*scale,.089*scale);
        for (let i=0; i<3; i++) {
          const ang = a+(i-1)*.56, radius = rand(1.1,2.17);
          const tip=at(radius*cos(ang),rand(2.88,4.12),radius*sin(ang)*.8);
          rod(bark,bend,tip,.075*scale,.012*scale);
          const {x:X,y:Y,z:Z}=tip;
          stone(pick(leaves),X,Y+.12*scale,Z,.57*scale,.35*scale,.53*scale,a,.2,.19);
          if (!pear) continue;
          for(let k=0; k<21; k++) {
            const t = rand(0,tau), r=rand(.18,.58)*scale;
            const p=v(X+cos(t)*r,Y+rand(-.26,.31)*scale,Z+sin(t)*r);
            leaf(p,t,rand(.17,.37)*scale,rand(-.3,.15)*scale,pick(leaves),.35);
            if (k%7===0) {
              const colour=pick(flowers);
              if(bloom) blossom(p,.121*scale,colour);
            }
          }
          if (bloom && i===1 && j<6) {
            const p = tip.clone().add(v(0,-.27,0));
            rod(bark,tip,p,.013,.01);
            pot(0xd6aa51,p.x,p.y-.15,p.z,.15,.103,.045);
            ball(0xd4a252,p.x,p.y-.17,p.z,.111,.11,.111);
          }
          if (j===0 || (j===3 && i===1)) ivy(X,Y,Z,7,.14);
        }
      }
    }

    function bench() {
      const x=-.65, z=-.95, wood=0x915538, rail=0x70432c;
      for(const side of [-1,1]) {
        const a=x+side*1.12;
        for(const d of [-1,1]) {
          const joint = v(a,.43,z+d*.25);
          rod(rail, v(a+side*.05,.02,z+d*.32),joint,.055,.062,7);
          rod(rail,joint,v(a,d<0 ? 1.14 : .69,z+(d<0 ? -.41 : .25)),.06,.053);
          pot(iron,a+side*.05,0,z+d*.32,.066,.07);
        }
        box(rail,a,.363,z,.115,.094,.7);
        box(wood,a,.696,z-.02,.137,.069,.79);
        for (let i=0; i<3; i++) ball(gold,a,.66+i*.185,z-.283-i*.04,.019,.019,.015);
      }
      for(let i=0;i<5;i++) box(i%2 ? 0xae7042 : 0xba804e,x,.441,z-.26+i*.132,2.45,.058,.12);
      for(let i=0;i<3;i++) box(i%2 ? 0xb87b47 : 0xb07442,x,.66+i*.185,z-.31-i*.04,2.41,.161,.05,0,-.19);
      box(rail,x,.302,z-.167,2.3,.118,.076);
      // The knitted throw falls over the left arm, beyond the two seat anchors.
      for(let i=0;i<17;i++) {
        const a=z-.217+i*.031, b=.33+sin(i*1.35)*.037;
        const c=i%6===0 ? 0xf1c38c : i%3===0 ? 0x9e5a32 : 0xc88742;
        const left=x-1.203-sin(i*1.5)*.02;
        box(c,x-1.122,.748+sin(i)*.007,a,.22,.046,.034);
        box(c,left,(.75+b)*.5,a,.035,.75-b,.036);
        rod(c,v(left,b,a),v(left-.014,b-.078,a+.011),.008,.006,4);
      }
      block(x,z,2.45,.76); shade(x,z,3.1,1.42);

      const tx=1.35, tz=-.9;
      pot(wood,tx,.606,tz,.074,.388,.4,24);
      pot(rail,tx,.56,tz,.053,.318,.38,24);
      pot(iron,tx,.09,tz,.49,.069,.056);
      for(let i=0;i<3;i++) {
        const a=tau*i/3;
        rod(iron,v(tx,.23,tz),v(tx+.29*cos(a),.03,tz+.29*sin(a)),.04,.035);
      }
      block(tx,tz,.76,.76); shade(tx,tz,1.14,1.14);
    }

    function greenhouse() {
      box(0x75685b,0,-.23,0,10.68,.36,7.83);
      for(let i=-8;i<=8;i++) for(let j=-6;j<=6;j++) {
        const x=i*.62,z=j*.59;
        const c=(i+j)%2 ? 0xc6ac89 : 0xceb699;
        box(c,x,-.034,z,.611,.068,.581,0,0,0,rand(.84,1.1));
        if(Math.abs(i)===7 || Math.abs(j)===5) {
          box(0x6d8173,x,.003,z,.54,.005,.52);
          box(0xb9af87,x,.007,z,.27,.004,.27,PI/4);
          box(0x778066,x,.01,z,.14,.004,.14,PI/4);
        }
      }
      for(let i=0;i<126;i++) {
        const a = rand(-4.8,4.8), b = rand(-3.4,3.4);
        leaf(v(a,.014,b),rand(0,tau),rand(.07,.19),.005,pick([0xb8833c,0xc39958,0x9c8d46,0xe0b76b]));
      }
      const back=-3.52;
      // Tracery forms a series of arched windows. The fourth bay opens to the path.
      for (let bay=0; bay<4; bay++) {
        const x=-4+bay*2.4, door=bay===3;
        if(!door) {
          box(0x938269,x,.31,back,2.4,.62,.28);
          box(0xd7bf93,x,.61,back,2.4,.093,.36);
          for(let j=-2;j<=2;j++) {
            const h=2.55+Math.sqrt(1.17**2-(.398*j)**2);
            box(iron,x+j*.398,(.66+h)/2,back,.032,h-.66,.04);
          }
          for(const y of [1.13,2.56]) box(iron,x,y,back,2.35,.045,.054);
          for(let j=0;j<4;j++) ivy(x+rand(-1,1),.78,back+.22,Math.floor(rand(3,8)),.144);
        } else {
          box(0xe1cf9e,x,.018,back,2.2,.035,.65);
          box(0xb7966f,x,-.096,back-2,1.97,.19,4);
        }
        arc(iron,x,2.55,back,1.16,.056);
        arc(gold,x,2.55,back+.013,1.03,.02);
        for (const sign of [-1,1]) {
          const post=x+sign*1.19;
          pot(iron,post,0,back,4.25,.072);
          for(const y of [.12,.61,2.52,3.8]) pot(gold,post,y,back,.07,.115);
        }
        arc(iron,x,3.884,back,.169,.02,0,tau);
        box(iron,x,4.14,back,2.41,.114,.11);
        rod(iron,v(x-1.2,4.15,back),v(x-1.2,5.4,-2),.055);
      }
      box(0x938269,4.77,.31,back,.74,.62,.28);
      box(0xd7bf93,4.77,.61,back,.74,.093,.36);
      box(iron,4.77,4.14,back,.74,.114,.11);
      for (const x of [4.7,4.94]) box(iron,x,2.36,back,.035,3.5,.046);
      for (const y of [1.13,2.56]) box(iron,4.77,y,back,.74,.05,.06);
      for(const side of [-1,1]) {
        box(0x9d8766,side*5.12,.23,0,.22,.46,7.2);
        box(iron,side*5.12,.492,0,.27,.078,7.2);
        for(let i=0;i<12;i++) {
          const z=back+i*.46, h=i<6 ? 4.1 : .63;
          pot(iron,side*5.12,0,z,h,i%4===0 ? .056 : .021);
        }
        for(const y of [1.26,2.68,4.05]) box(iron,side*5.12,y,back+1.15,.048,.052,2.7);
      }
      for(let i=0;i<14;i++) {
        const x=rand(-5.1,5.1);
        ivy(x,4.2,back+.14,Math.floor(rand(4,11)),.17);
      }
      for(const x of [-4.28,.85,4.56]) {
        const z=back+.49, y=x>1?2.09:2.41;
        rod(iron,v(x,4.15,back),v(x,4.15,z),.035);
        for (let j=0;j<3;j++) {
          const a=j*tau/3;
          rod(iron,v(x+.3*cos(a),y,z+.3*sin(a)),v(x,4.15,z),.009,.009,4);
        }
        pot(0x8a4931,x,y-.15,z,.22,.18,.34);
        pot(0xb87b4a,x,y+.02,z,.066,.356);
        herbs(x,y+.025,z,.6,true,26);
        ivy(x+.11,y+.09,z+.34,8,.14);
        ivy(x-.16,y+.09,z+.34,5,.13);
      }
      // Daisies push through the outer joins of the paving.
      for(let i=0;i<28;i++) {
        const x=pick([-1,1])*rand(2.6,4.13), z=rand(1.16,3.1);
        const p=v(x,.055,z);
        for (let j=0;j<4;j++) leaf(p,rand(0,tau),.13,.058,pick(leaves));
        if (i%2) blossom(p.clone().add(v(0,.04,0)),.049,0xffebdb);
      }
      tree(-2.92,-2.07,1,true);
      block(-2.92,-2.07,.83,.81); shade(-2.92,-2.07,1.85,1.54);
      bench();
      for(const side of [-1,1]) {
        block(side*4.67,-.15,.78,6.54);
        for(let i=0;i<16;i++) {
          const z=-3+i*.4;
          herbs(side*rand(4.18,4.92),0,z,rand(.44,1.25),true);
        }
      }
      for(let i=0;i<13;i++) herbs(-4+i*.45,0,rand(-3.27,-2.88),rand(.6,1.3),true);
      block(-1.12,-3.07,6.42,.71);
      for(const [x,z] of [[-2.53,-.88],[-3.42,-1.04],[4.07,1.92]]) {
        pot(0xb86744,x,0,z,.43,.21,.31);
        pot(0xce8658,x,.33,z,.098,.329);
        pot(0x4e3725,x,.41,z,.024,.307);
        herbs(x,.435,z,.64,false,18);
        for(let i=0;i<5;i++) {
          const a=tau*i/5;
          const p=v(x+.212*cos(a),.87+rand(-.12,.15),z+.22*sin(a));
          rod(pick(leaves),v(x,.41,z),p,.016);
          for(let j=0;j<12;j++){
            const t=rand(0,tau);
            blossom(p.clone().add(v(.116*cos(t),rand(0,.14),.116*sin(t))),.072,
              pick([0x9b9fc0,0xc5c9e3,0xe1dde6,0x8399bc]));
          }
        }
        shade(x,z,1,1); block(x,z,.6,.6);
      }
      // Cast brass stopcock feeding the watering can.
      rod(iron,v(-3.7,.02,-.48),v(-3.7,.69,-.48),.048);
      rod(gold,v(-3.7,.575,-.48),v(-3.25,.575,-.42),.046);
      rod(gold,v(-3.25,.575,-.42),v(-3.25,.49,-.42),.041);
      for(let i=0;i<8;i++) {
        const at=k=>v(-3.7+.143*cos(k*PI/4),.69,-.48+.143*sin(k*PI/4));
        rod(0xa1392d,at(i),at(i+1),.022);
        if(i%2===0)rod(gold,at(i),v(-3.7,.69,-.48),.014);
      }
      block(-3.7,-.48,.22,.23);
      if(bloom)rod(0x89deda,v(-3.25,.49,-.42),v(-3.25,.32,-.42),.017);
      // Galvanized watering can below the hydrangea.
      const tin=0x82958b;
      pot(tin,-3.16,0,-.37,.338,.176,.169);
      for (const h of [.025,.282,.336]) pot(0x52665f,-3.16,h,-.37,.021,.183);
      arc(tin,-3.16,.344,-.37,.145,.022);
      arc(tin,-3.295,.207,-.37,.118,.02,PI/2,1.5*PI);
      rod(tin,v(-3.04,.079,-.37),v(-2.73,.373,-.37),.071,.024);
      rod(tin,v(-2.73,.373,-.37),v(-2.68,.431,-.37),.024,.076);
      block(-3.11,-.37,.56,.36); shade(-3.11,-.37,.74,.48);
    }

    function cemetery() {
      box(0x455a50,0,-.151,0,10.64,.3,7.76);
      for(let i=0;i<14;i++) {
        const z=3.54-i*.544, x=.32*sin(z*1.4)-.1;
        for(let j=-1;j<=1;j++) {
          box(pick([0x7e898d,0x626f73,0x737f82,0x899395]),x+j*.49,.006,z,.473,.025,.513,rand(-.045,.045));
        }
      }
      for(let i=0;i<380;i++) {
        const x=rand(-5,5), z=rand(-3.57,3.57);
        if (Math.abs(x-.32*sin(z*1.4)+.1)<.84) continue;
        const c=pick(leaves);
        for(let j=0;j<5;j++) leaf(v(x,.003,z),rand(0,tau),rand(.043,.128),rand(.049,.167),c,.154);
      }
      for(let i=0;i<143;i++) leaf(v(rand(-5,5),.027,rand(-3.42,3.52)),rand(0,tau),rand(.07,.21),.009,
        pick([0xb07543,0x86553e,0xbba673,0x91653d]));
      // Damp patches and the last rings of three raindrops.
      for(const [x,z,s] of [[-1.56,1.47,.7],[1.47,-.43,.57],[1.39,2.69,.41]]) {
        for (let i=0; i<6; i++) {
          const k=i*tau/6;
          ball(0x526d76,x+.23*s*cos(k),.002,z+.14*s*sin(k),s*.65,.008,s*.43,k*.044);
        }
        for (const r of [.088,.17]) {
          const pts=[];
          for (let i=0; i<=16; i++) pts.push(v(x+r*cos(i*PI/8),.011,z+r*sin(i*PI/8)));
          chain(0x82989a,pts,.004);
        }
      }
      const cast=0x56616a;
      for(let i=-25;i<=25;i++) {
        const x=i*.215, y=1.73+.128*cos(x*1.6);
        pot(iron,x,.16,-3.61,y,.019,.019,6);
        stone(iron,x,y+.175,-3.61,.056,.129,.056);
        if(i%2===0) arc(iron,x,.95,-3.61,.192,.012,0,tau,10);
      }
      for(const y of [.47,.78,1.151,1.521]) box(iron,0,y,-3.61,10.36,.04,.056);
      for(const x of [-5.1,-2.54,0,2.54,5.1]) {
        box(cast,x,.92,-3.61,.31,1.84,.32);
        box(0x829396,x,1.84,-3.61,.425,.128,.425);
        ball(cast,x,2.061,-3.61,.16,.194,.16);
        ivy(x,1.85,-3.39,10,.172);
      }
      for(const x of [-2.54,2.54]) {
        const z=-3.61;
        pot(iron,x,2.03,z,.12,.11,.189,8);
        pot(0xffcb7c,x,2.15,z,.344,.152,.173,8);
        for(let j=0;j<6;j++) {
          const a=j*PI/3;
          rod(iron,v(x+.157*cos(a),2.13,z+.157*sin(a)),v(x+.18*cos(a),2.5,z+.18*sin(a)),.012);
        }
        pot(iron,x,2.49,z,.176,.232,.032,8);
        ball(gold,x,2.679,z,.041,.065,.041);
      }
      for(const side of [-1,1]) {
        box(cast,side*5.11,.23,0,.21,.46,7.41);
        box(iron,side*5.11,.96,0,.054,.049,7.41);
        for (let i=0;i<30;i++) pot(iron,side*5.11,0,i*.246-3.55,1.16,.021,.023,5);
        tree(side*4.55,-2.69,1.15,false);
        block(side*4.55,-2.69,.88,.86); shade(side*4.55,-2.69,1.64,1.54);
        for(let i=0;i<15;i++) herbs(side*rand(4.45,4.88),0,-3+i*.43,rand(.41,1.16),i%3===0);
      }
      function headstone(x,z,h,w,hero=false) {
        const rock=hero ? 0xbbc3bc : pick([0x727c7a,0x626c72,0x808a87,0x96988e]);
        box(rock,x,.093,z,w*1.25,.186,.43);
        box(rock,x,h*.53,z,w,h*.9,.22);
        if(hero || random()<.6) {
          rod(rock,v(x,h*.98,z-.11),v(x,h*.98,z+.11),w*.499,w*.499,24,true);
          arc(0x5b696b,x,h*.98,z+.116,w*.42,.013);
          for(const s of [-1,1]) box(0x5b696b,x+s*w*.42,(h*.98+.22)/2,z+.116,.022,h*.98-.22,.012);
        } else {
          box(rock,x,h,z,w*1.13,.121,.3);
          box(rock,x,h+.28,z,.112,.52,.11);
          box(rock,x,h+.345,z,.37,.106,.11);
        }
        if(!hero) {
          for(let j=0;j<3;j++) box(cast,x,h*(.52+j*.109),z+.115,w*rand(.36,.61),.024,.012);
          herbs(x-.16,0,z+.27,.488,false);
        }
        block(x,z,w*1.25,.54); shade(x,z,w*1.78,1.12);
      }
      for(const p of [[-3.4,-2.5,.95,.68],[-3.79,.28,.76,.66],[1.84,-2.41,.67,.69],
        [3.45,-1.28,.82,.64],[-3.21,2.64,.63,.57],[4.47,2.43,.57,.63]]) headstone(...p);
      headstone(-1.5,-1.35,1.024,1.08,true);
      const canvas=document.createElement('canvas');
      canvas.width=512; canvas.height=512;
      const pen=canvas.getContext('2d');
      pen.fillStyle='#364443'; pen.textAlign='center';
      pen.font='bold 65px Georgia, serif';
      pen.fillText('ELEANOR',256,173); pen.fillText('VANCE',256,253);
      pen.font='italic 36px Georgia, serif';
      pen.fillText('Beloved mother',256,358);
      pen.fillText('and grandmother',256,408);
      const tex=new T.CanvasTexture(canvas);
      tex.colorSpace=T.SRGBColorSpace;
      const plaque = new T.Mesh(new T.PlaneGeometry(.857,.857),new T.MeshBasicMaterial({map:tex,transparent:true}));
      plaque.position.set(-1.5,.701,-1.231); plaque.userData.dynamic=true; root.add(plaque);
      arc(0x56665d,-1.5,1.212,-1.229,.082,.014,0,tau,12);
      for(const side of [-1,1]) {
        const x=-1.5+side*.556,z=-1.025;
        pot(0x65787a,x,0,z,.311,.135,.109);
        pot(0x9f8752,x,.28,z,.04,.12);
        herbs(x,.223,z,.5);
        for(let i=0;i<7;i++) {
          const a=i*2.4, p=v(x+.215*cos(a),rand(.473,.923),z+.188*sin(a));
          rod(0x77905f,v(x,.29,z),p,.011);
          blossom(p,.15,pick([0xfff7e8,0xfffdf1,0xf2f2e6]),true);
        }
      }
      block(-1.5,-1.01,1.53,.297);
      // A ribbon slipped from the family wreath onto the birdbath.
      const x=2.45,z=1.16;
      pot(cast,x,0,z,.121,.33,.235);
      pot(0x747f7b,x,.114,z,.45,.14,.108);
      pot(cast,x,.51,z,.206,.1,.404,20);
      pot(0x8e9a98,x,.697,z,.08,.41,.41,20);
      pot(0x86b3bc,x,.775,z,.008,.34,.34,20);
      for(const side of [-1,1]) {
        ball(0x408dee,x+side*.124,.824,z+.334,.153,.071,.058,0,0,.313*side);
        const a=v(x,.835,z+.364), b=v(x+.108*side,.68,z+.457),c=v(x+side*.18,.32+side*.079,z+.399);
        const offset=v(.098,0,0);
        face(0x4c9cee,a,b,b.clone().add(offset),a.clone().add(offset));
        face(0x4884d5,b,c,c.clone().add(offset),b.clone().add(offset));
      }
      ball(0x225897,x,.826,z+.385,.071,.063,.065);
      block(x,z,.737,.737); shade(x,z,1.4,1.32);
    }

    if (garden) greenhouse();
    else cemetery();
    // Silhouettes outside the ironwork give parallax during camera travel.
    box(garden ? 0x728458 : 0x45584f,0,-.58,-6.4,29,.21,20.4);
    for(let i=0;i<56;i++) {
      const x=rand(-13,13),z=rand(-12,-4.7), h=rand(1.8,6.4);
      if (garden && Math.abs(x-3.2)<1.34 && z>-7) continue;
      rod(bark,v(x,-.51,z),v(x,h*.67,z),.164,.069,5);
      const c=pick(leaves);
      for(let j=0;j<3;j++) {
        const w=(garden?1.56:.79)*(1-.227*j);
        stone(c,x,h*(.39+j*.19),z,w,h*.34,w,rand(0,tau));
      }
    }
    // Brambles and softer shrubs outside the fence. Keep the exit path visible.
    for (let i=0; i<104; i++) {
      const side=i<54, x=side ? pick([-1,1])*rand(5.7,7.4) : rand(-6.5,6.5);
      const z=side ? rand(-5.7,3.58) : rand(-6.7,-4.41);
      if (garden && !side && Math.abs(x-3.2)<1.47) continue;
      const h=rand(.48,side ? (z>0 ? .83 : 1.27) : 1.81), c=pick(leaves);
      for (let j=0;j<4;j++) {
        const a=j*2.4, r=rand(.34,.73);
        stone(c,x+.34*cos(a),h*.48-.2,z+.31*sin(a),r,h*.74,r*.88,a,0,.12);
      }
      herbs(x,h-.214,z,.68,garden && i%5===0,8);
    }
    const geometry=new T.BufferGeometry();
    geometry.setAttribute('position',new T.Float32BufferAttribute(position,3));
    geometry.setAttribute('normal',new T.Float32BufferAttribute(normal,3));
    geometry.setAttribute('color',new T.Float32BufferAttribute(colour,3));
    geometry.setIndex(index);
    position.length=colour.length=normal.length=index.length=0;
    const mesh=new T.Mesh(geometry,new T.MeshStandardMaterial({vertexColors:true,side:T.DoubleSide,roughness:garden ? .81 : .67}));
    mesh.name=id+' architecture and botanicals';
    mesh.castShadow=mesh.receiveShadow=true;
    mesh.userData.dynamic=true;
    root.add(mesh);
    cube.dispose(); pebble.dispose(); oval.dispose();
    if(garden && bloom) {
      // Each petal tumbles about its own stem, drawn in a single call.
      const petals=new T.InstancedMesh(new T.CircleGeometry(.046,7),
        new T.MeshStandardMaterial({color:0xffeed3,side:T.DoubleSide}),88);
      const transform=new T.Object3D();
      petals.frustumCulled=false;
      root.add(petals);
      animate(t=>{
        for(let i=0;i<petals.count;i++){
          const age=(i*.637+t*(.13+.007*(i%7)))%1;
          const a=i*7.73+t*1.86;
          transform.position.set(-2.79+cos(i*3.38)*1.65+age*2.66+.21*sin(a),3.65*(1-age),-1.8+1.37*sin(i*4)+age*2+.27*cos(a));
          transform.rotation.set(a,age*9,i);
          transform.scale.set(.56,1,1);
          transform.updateMatrix();
          petals.setMatrixAt(i,transform.matrix);
        }
        petals.instanceMatrix.needsUpdate=true;
      });
    }
    if(garden) {
      for(let i=0;i<4;i++) {
        const insect=new T.Group();
        insect.userData.dynamic=true;
        const mat=new T.MeshBasicMaterial({color:i%2 ? 0xffecbd : 0xffbb55,side:T.DoubleSide});
        for(const s of [-1,1]) {
          const wing=new T.Group(); insect.add(wing);
          for(const j of [0,1]) {
            const cell=new T.Mesh(new T.CircleGeometry(j ? .036 : .05,8),mat);
            cell.position.set(s*(j ? .036 : .058),0,j ? .027 : -.031);
            cell.rotation.x=-PI/2;
            wing.add(cell);
          }
        }
        root.add(insect);
        animate(t=>{
          const a=t*.49+i*1.73;
          insect.position.set(-.92+2.56*cos(a),1.3+.46*sin(2.53*a)+.074*sin(t*5),-.62+1.18*sin(a));
          insect.rotation.y=PI-a;
          insect.children[0].rotation.z=-.52-sin(t*16+i)*.72;
          insect.children[1].rotation.z=-insect.children[0].rotation.z;
        });
      }
    }
  };
})();
