// Original articulated miniatures, based on the project's Grace, Eleanor and family portraits.
(() => {
  'use strict';
  const {Group, Mesh, MeshStandardMaterial, BufferGeometry, Float32BufferAttribute, Vector3, Color, CatmullRomCurve3} = THREE;
  const {sin, cos, PI, sqrt, max, min, abs} = Math;
  const tau = 2 * PI;
  const mix = (a,b,u) => a + (b-a)*u;
  const clamp = x => max(-1, min(1,x));
  function joint(parent, name, x=0, y=0, z=0) {
    const node = new Group();
    node.name = name;
    parent.add(node);
    node.position.set(x,y,z);
    return node;
  }

  // Bake each rigid section into a single draw, including seams, locks of hair and trim.
  function sculpt(node, material) {
    const coords=[], tones=[], indices=[];
    const v = new Vector3();
    function surface(color, n, levels, sample) {
      const offset = coords.length / 3;
      const c = new Color(color);
      for (let j=0; j<=levels; ++j) {
        for (let i=0; i<n; ++i) {
          const k = offset + j*n + i, next = offset + j*n + (i+1)%n;
          const light = sample(v, i*tau/n, j/levels, j) ?? 1;
          coords.push(v.x,v.y,v.z);
          tones.push(c.r*light, c.g*light, c.b*light);
          if (j) indices.push(k-n,next-n,k, k,next-n,next);
        }
      }
    }
    function oval(color,x,y,z,w,h,d,slant=0,yaw=0,n=12) {
      surface(color,n,Math.ceil(n*.66),(p,a,t)=>{
        const b = (t-.5)*PI;
        const u = sin(a)*cos(b)*w, f = cos(a)*cos(b)*d;
        const r = u*cos(yaw)+f*sin(yaw), s = h*sin(b);
        p.set(x+r*cos(slant)-s*sin(slant), y+r*sin(slant)+s*cos(slant), z+f*cos(yaw)-u*sin(yaw));
        return .84+.16*sin(b);
      });
    }
    // Rings go from hem to neckline. Optional folds catch light on moving skirts.
    function shape(color, rings, folds=0) {
      surface(color,folds?64:20,rings.length-1,(p,a,t,j)=>{
        const [y,w,d,z=0,pleat=0] = rings[j];
        const ripple=sin(a*folds+.42*sin(a*3))*pleat;
        p.set(sin(a)*(w+ripple),y,cos(a)*(d+ripple)+z);
        return .83+.13*t+.055*cos(3*a+1.5*t)+ripple*5;
      });
    }
    // Swept elliptical cross-sections along a spline. The previous frame keeps
    // the ribbon from turning inside out when a strand bends around the head.
    function strand(color,points,w,d=w,taper=.12,steps=9) {
      const curve = new CatmullRomCurve3(points.map(a=>new Vector3(...a)));
      const wide = new Vector3(), normal = new Vector3(0,0,1);
      const center = new Vector3(), tangent = new Vector3();
      surface(color,8,steps,(p,a,t)=>{
        if (!a) {
          curve.getPoint(t,center);
          curve.getTangent(t,tangent);
          if(abs(tangent.dot(normal))>.997) normal.set(0,1,0);
          wide.crossVectors(tangent,normal).normalize();
          normal.crossVectors(wide,tangent).normalize();
        }
        const radius=taper+(1-taper)*Math.pow(max(0,sin(PI*t)),.57);
        p.copy(center).addScaledVector(wide,w*sin(a)*radius).addScaledVector(normal,d*cos(a)*radius);
        return .85+.14*cos(a)+.08*sin(t*PI*2);
      });
    }
    function finish() {
      const geo = new BufferGeometry();
      geo.setAttribute('position', new Float32BufferAttribute(coords,3));
      geo.setAttribute('color',new Float32BufferAttribute(tones,3));
      geo.setIndex(indices);
      geo.computeVertexNormals();
      const part = new Mesh(geo,material);
      part.name=node.name + ' surface';
      part.castShadow=true;
      part.receiveShadow=true;
      node.add(part);
      return part;
    }
    return {oval,shape,surface,strand,finish};
  }

  function portrait(neck,mat,role) {
    const child=role==='grace', older=role==='grandma', man=role==='dad';
    const hair=older?0xd9c9b8:man?0x382a29:child?0x683d2d:0x523731;
    const dark=older?0x98877e:man?0x231d20:0x3c231e;
    const glint=older?0xf3e9da:man?0x5b4035:child?0x95583b:0x734734;
    const skin=man?0xe9ad84:older?0xf0b58d:0xffc59f;
    const face=joint(neck,'Face',0,.213,0);
    const {oval,strand,surface,finish}=sculpt(face,mat);
    surface(skin,36,26,(p,a,t)=>{
      const b=(t-.5)*PI, r=cos(b), h=sin(b), jaw=1-(man ? .085:.17)*max(-h,0);
      p.set(.217*r*sin(a)*jaw,.234*h,.205*r*cos(a)+max(-h,0)*.033);
      return .89+.10*h+.10*cos(a);
    });
    for(const s of [-1,1]) {
      oval(skin,s*.206,-.068,-.001,.041,.052,.031);
      oval(0xcf896b,s*.221,-.071,.022,.021,.031,.01);
      oval(0xfca58e,s*.124,-.091,.149,.031,.012,.005,s*.11,s*.70);
      if(!child&&!man) oval(0xf4c16a,s*.221,-.116,.021,.013,.014,.013);
      if(older) {
        strand(0xcb866c,[[s*.124,-.103,.154],[s*.104,-.137,.148],[s*.095,-.16,.136]],.0026);
        strand(0xc07d6c,[[s*.124,-.043,.169],[s*.148,-.034,.15],[s*.159,-.024,.141]],.0029);
      }
    }
    oval(skin,0,-.091,.201,.018,.015,.015);
    strand(0x913e3a,[[-.045,-.133,.177],[0,-.144,.181],[.045,-.133,.177]],.0048,.0043,.27);
    if(man) {
      for (let i=0;i<24;i++) {
        const a = 2.8*(i/23-.5), h = -.18-.022*sin(i*3);
        const r = sqrt(1-(h/.234)**2);
        oval(0xb37a5e,.202*r*sin(a),h,.206*r*cos(a)+.028,.0031,.004,.003);
      }
    }

    // Cut away the cap over the forehead. Keep the nape full when viewed from behind.
    surface(dark,40,20,(p,a,t)=>{
      const lower = man?-.46-.25*max(0,-cos(a)):-1.06;
      const angle = mix(lower+(.49-lower)*max(cos(a),0)**3,PI/2,t);
      const r = cos(angle);
      p.set(.247*r*sin(a),.266*sin(angle)+.016,.239*r*cos(a)-.018);
      return .75+.25*t;
    });
    const part=older?-.012:man ? .096:.067;
    for(const s of [-1,1]) {
      for(let i=0;i<8;i++) {
        const a=.96+i*.292, x=s*sin(a), z=cos(a);
        if(man) {
          const h=.015+.074*(1-z)+.029*sin(i*5);
          const lock=[[part,.254,-.043],[x*.142,.224,z*.17-.037],
            [x*.219,.152,z*.212-.032],[x*.222,.048,z*.234-.02],[x*.202,-h,z*.213]];
          strand(i%4===1?glint:hair,lock,.051,.034,.065,9);
          const edge=lock.map(([a,b,c],k)=>[a+x*.024,b+.012,c+z*.038+.026*(k-2)]);
          strand(i%3===0?dark:hair,edge,.051,.019,.012,9);
          continue;
        }
        const length=.18+.035*sin(i*1.75)+(older ? .006:.038);
        const lock=[[part*.55,.265,-.041],[x*.163,.208,z*.18-.018],[x*.247,.06,z*.241-.014],
          [x*.256,-length*.62,z*.248-.012],[x*.22,-length,z*.224-.005]];
        strand(i%3===0?glint:hair,lock,.059,.052,.055,13);
        if (!man) {
          const curl=lock.map(([u,v,w],k)=>[u+x*.038+.01*sin(k*2),v+.005,w+z*.046]);
          strand(i%2===0?glint:dark,curl,.009,.007,.09);
        }
      }
      // Sweep the front pieces across the forehead, leaving eyes and brows readable.
      for(let i=0;i<5;i++) {
        const u = i/4;
        const endX = mix(man ? .019:part*.72,s*.218,u);
        const endY = (child ? .071:man ? .096:.113) - u*u*(man ? .062:.142)+.013*sin(i*4.1+s);
        const z = sqrt(max(.001,.245**2-endX**2));
        if(man && s===1 && i===0) continue;
        const fringe = [[part,.258,.023],[mix(part,endX,.48)+s*.014,.226,.125],
          [mix(part,endX,.81)+.018,.17,z*.72+.053],[endX+.023,endY+.055,z-.006],[endX,endY,z-.014]];
        if(man) {
          const offset = s===1 ? .022:.066;
          fringe[2][0]+=offset;
          fringe[3][0]+=offset;
          fringe[3][2]+=.013;
          fringe[1][1]+=.039;
          fringe[2][1]+=.024;
          fringe.at(-1)[1]+=.023*cos(2*i+.2);
          const top=fringe.map(([x,y,z],j)=>[x-.066,y+.031,z-.12]);
          strand(i%2===0?hair:glint,top,.041,.041,.02);
        }
        strand(i===4?dark:hair,fringe,.041,.025,.022,12);
        strand(glint,fringe.map(([x,y,z])=>[x-.003,y+.008,z+.022]),.004,.003,.04);
      }
      if(child) {
        const x=s*.203, y=.057, z=.191;
        for(let i=0;i<5;i++) {
          const a=i*tau/5;
          oval(0xffefc5,x+.031*cos(a)*.77,y+.031*sin(a),z-s*.02*cos(a),.021,.021,.019,a,s*.73);
        }
        oval(0xffb73a,x+s*.007,y,z+.012,.015,.015,.015);
      }
    }
    if(!child&&!older&&!man) {
      for(let i=0;i<5;i++) oval(i%2===0?dark:hair,.039*(i-2),-.21,-.24,.062,.15,.06,.13*(i-2));
    }
    finish();
    const lids=[], brows=[];
    for(const s of [-1,1]) {
      const eye=joint(face,'Eye',s*.092,-.043,.186);
      eye.rotation.y=s*.421;
      const e=sculpt(eye,mat);
      const h=child ? .046:man ? .031:.038;
      e.oval(0xfff3de,0,0,0,.046,h,.015);
      e.oval(0x563126,-s*.004,0,.009,.032,h,.013);
      e.oval(0x301e20,-s*.004,.006,.018,.023,h*.74,.008);
      e.oval(0xc78040,0,-h*.63,.019,.012,.005,.003);
      e.oval(0xfff9e9,-.012,.014,.026,.009,.01,.005);
      e.oval(0xfff9e9,.012,-.009,.026,.004,.004,.003);
      e.strand(0x392423,[[-s*.043,.008,.007],[0,h,.008],[s*.037,h*.65,.009],[s*.056,h*.74,0]],.006,.005);
      e.finish();
      lids.push(eye);
      const brow=joint(face,'Brow',s*.09,h-.001,.192);
      brow.rotation.y=s*.42;
      const b=sculpt(brow,mat);
      b.strand(older?0x8e7a66:dark,[[-s*.04,0,.003],[s*.01,.016,.004],[s*.052,.004,-.009]],man ? .012:.007,.007,.3);
      b.finish();
      brows.push(brow);
    }
    return {lids,brows};
  }
  window.makeActor = function makeActor(role) {
    const child=role==='grace', older=role==='grandma', man=role==='dad';
    const cloth=child?0x674136:older?0x888a55:man?0x423d42:0x424353;
    const trim=child?0x3b2827:older?0x5f6440:man?0x332d32:0x323342;
    const hem=child?0x663c31:older?0x86543e:0x3d3338;
    const skin=man?0xe9ad84:older?0xefb58d:0xffc59f;
    const pearl=0xffedcb;
    const hip=child ? .494:man ? .807:older ? .722:.758;
    const torso=child ? .288:man ? .494:older ? .439:.457;
    const span=child ? .143:man ? .213:.176;
    const ankle=child ? .065:.083;
    const radius=child ? .050:.067;
    const armLength=child ? .162:man ? .286:.24;
    const legLength=(hip-ankle)*.506;
    const mat=new MeshStandardMaterial({vertexColors:true,roughness:.72,metalness:.015});
    const root=new Group();
    root.name=role;
    const hips=joint(root,'Hips',0,hip);
    const chest=joint(hips,'Spine');
    const neck=joint(chest,'Neck',0,torso,.018);
    const {lids,brows}=portrait(neck,mat,role);
    const coat=joint(chest,'Bodice');
    coat.scale.set(span,torso,child ? .10:.135);
    const bodice=sculpt(coat,mat);
    bodice.shape(cloth,[[-.11,.01,.01],[-.1,1,.95],[.03,1.08,1],[.26,.93,.89],[.61,1,.99],[.79,1.04,.92],[.89,.9,.77],[.97,.45,.53],[1,.1,.11]]);
    bodice.oval(skin,0,.96,.03,.46,.22,.49);
    if (!child) {
      bodice.oval(older?pearl:0x7f7466,0,.52,.71,.49,.45,.33);
      for (const s of [-1,1]) {
        bodice.strand(trim,[[s*.43,.917,.6],[s*.43,.72,.84],[s*.36,.37,1],[s*.25,-.083,.947]],.065,.06,.8);
        if(!older) bodice.strand(0x615b5a,[[s*.53,.93,.51],[s*.70,.79,.78],[s*.34,.54,.99]],.16,.051,.12);
        bodice.strand(trim,[[s*.46,.16,.89],[s*.69,.16,.78],[s*.93,.15,.49]],.054,.06,.83);
      }
      if (man) {
        bodice.strand(0x423039,[[0,.87,.84],[0,.8,.955],[0,.55,1.06],[0,.34,1.02]],.134,.064,.07);
        bodice.oval(0x513c41,0,.826,.94,.138,.064,.09);
      }
    } else {
      bodice.shape(trim,[[.116,.985,.929],[.13,1.04,.967],[.21,1.028,.947],[.217,.98,.93]]);
    }
    for(const s of [-1,1]) {
      bodice.oval(child?trim:pearl,s*.251,.878,.686,.3,.119,.19,-s*.28,s*.38);
    }
    for(let k=0;k<3;k++) {
      bodice.oval(older||child?0xe3a95b:0x99846d,older ? .276:0,(child ? .715:.50)-k*.174,child ? .984:1.027,.07,.034,.06);
    }
    bodice.finish();
    let skirt, drape;
    const drop = child ? .20:older ? .349:.295;
    if (!man) {
      skirt=joint(hips,'Skirt');
      const r=child ? .206:.248;
      const clothShape=sculpt(skirt,mat);
      clothShape.shape(hem,[[-drop,.01,.01],[-drop,r,.82*r,0,.007],[-drop*.78,r*.962,.785*r,0,.006],[-drop*.25,r*.809,.644*r,0,.004],[.064,span*.91,child ? .086:.112],[.068,.01,.01]],14);
      clothShape.shape(child?0x965e40:0x593f34,[[-drop+.009,r*1.008,r*.832,0,.007],[-drop+.018,r*1.003,r*.828,0,.007]],14);
      const clothMesh=clothShape.finish();
      // The skirt hangs past bent knees. Morph the same pleats around the seated
      // silhouette, so the thighs don't poke through a rotating cone.
      const seat=sculpt(new Group(), mat);
      const folded=child ? .091 : older ? .177 : .127;
      const knee=legLength;
      seat.shape(hem,[
        [-folded,.01,.01,knee],[-folded,r,.141,knee,.007],
        [-.048,r,.15,knee,.006],[.003,r,.645*knee+.106,.51*knee,.004],
        [.097,r*.888,.547*knee+.107,.49*knee],[.108,.01,.01,.415*knee]
      ],14);
      seat.shape(child?0x965e40:0x593f34,[
        [-folded+.009,r*1.008,.145,knee,.007],
        [-folded+.018,r*1.004,.148,knee,.007]
      ],14);
      const foldedMesh=seat.finish();
      for(const name of ['position','normal']) {
        clothMesh.geometry.morphAttributes[name]=[foldedMesh.geometry.attributes[name]];
      }
      clothMesh.updateMorphTargets();
      drape=clothMesh.morphTargetInfluences;
    }
    const arms=[],legs=[];
    for(const s of [-1,1]) {
      const arm=joint(chest,'Shoulder',s*span,torso*.782);
      arm.rotation.order='ZXY';
      const elbow=joint(arm,'Elbow',0,-armLength);
      const u=sculpt(arm,mat), f=sculpt(elbow,mat);
      const r=radius*1.18;
      u.oval(cloth,0,-armLength*.402,0,r,armLength*.457+r,r);
      u.oval(cloth,0,-armLength,0,r*.93,r*.9,r*.94);
      u.finish();
      f.shape(cloth,[[-armLength,.01,.01],[-armLength,r*.775,r*.763],[-armLength*.66,r*.90,r*.944],[-armLength*.38,r,r],[.005,r*.94,r*.93]]);
      f.shape(trim,[[-armLength-.002,r*.846,r*.851],[-armLength*.818,r*.912,r*.88]]);
      f.oval(0xdfae75,s*r*.86,-armLength*.892,0,.009,.011,.011);
      f.oval(skin,0,-armLength-.029,.01,r*.692,r*.935,r*.774);
      f.oval(skin,-s*r*.46,-armLength-.016,r*.661,r*.354,r*.59,r*.314,-s*.20);
      f.finish();
      arms.push({arm,elbow,s});
      const thigh=joint(hips,'Hip',s*radius*1.46);
      const knee=joint(thigh,'Knee',0,-legLength);
      const foot=joint(knee,'Ankle',0,-legLength);
      const upper=sculpt(thigh,mat), lower=sculpt(knee,mat), shoe=sculpt(foot,mat);
      const stockings=man?0x423d42:child?0x68473b:older?0xe0b190:0x483a3c;
      upper.oval(stockings,0,-legLength*.47,0,r*1.14,legLength*.791,r*1.14);
      upper.oval(stockings,0,-legLength,0,r,r*.897,r);
      upper.finish();
      lower.shape(stockings,[[-legLength,r*.771,r*.8],[-legLength*.782,r*.791,r*.79],[-legLength*.421,r*.98,r],[-legLength*.272,r,r],[0,r*.932,r*.941]]);
      if(child) lower.shape(trim,[[-legLength*.8,r*.904,r*.864],[-legLength*.572,r*.935,r*.991]]);
      lower.finish();
      shoe.oval(0x291c1c,0,-ankle*.73,ankle*.50,r*1.088,ankle*.27,ankle*1.568);
      shoe.oval(0x51342a,0,-ankle*.263,ankle*.532,r*1.053,ankle*.652,ankle*1.516);
      shoe.oval(0x372528,0,ankle*.071,0,r*.987,ankle*.602,ankle*.941);
      shoe.oval(0x855343,0,ankle*.225,ankle*.581,r,.019,.023);
      if(child||older) shoe.oval(0xe8af5d,s*r*.94,ankle*.225,ankle*.569,.013,.015,.016);
      shoe.finish();
      legs.push({thigh,knee,foot,s});
    }

    let last,phase=0,pace=0;
    const pose={sit:0, carry:0, crouch:0, wave:0, reach:0, scared:0};
    const lag=child?0:older?1.34:man?2.08:3.1;
    function update(t,speed=0,action='idle') {
      const dt=last===undefined ? .016:min(.09,max(0,t-last));
      const settle=last===undefined?1:1-Math.exp(-14*dt);
      last=t;
      for(const key in pose) pose[key]=mix(pose[key],Number(action===key),settle);
      const {sit,carry,crouch,wave,reach,scared}=pose;
      const time=t+lag;
      const breathe=sin(time*2.16);
      pace=mix(pace,min(1,speed/.85)*(1-sit),settle);
      const run=min(1,max(0,(speed-1.68)/1.75));
      // Match foot travel to the distance covered per cycle. Solve both joints
      // against the sole height to avoid sliding straight legs through the floor.
      const stride=legLength*(.688+run*.32)*(1-.38*crouch);
      phase=(phase+min(16,speed*PI/(2*stride))*dt)%tau;
      const step=pace*sin(phase);
      const h=hip-.002+.002*breathe-hip*(.346*crouch+.15*scared);
      const gaitDrop=(.134+.156*run)*(step*step)*legLength;
      hips.position.y=mix(h-gaitDrop,.475,sit);
      hips.position.x=.014*pace*cos(phase);
      chest.rotation.x=.037 + (older ? .116:.0)+.19*run+.38*crouch+.19*reach+.22*scared+.013*breathe;
      chest.rotation.z=.008*sin(time*1.6)-hips.position.x*1.65;
      chest.rotation.y=-step*.102;
      neck.rotation.x=-.132-.7*chest.rotation.x+.032*sin(time*1.93)+.26*carry+.14*reach-.08*wave;
      neck.rotation.y=.088*sin(time*.88)+step*.072+.12*scared*sin(7*t);
      neck.rotation.z=.039*sin(time*1.25)+.11*wave;
      const blink=min(1,abs((time+.25*sin(2*time))%4.77-3.51)/.088);
      for(let i=0;i<2;i++) {
        lids[i].scale.y=max(.074,blink)*(1+scared*.16-.25*wave);
        brows[i].rotation.z=(2*i-1)*(-scared*.32+.10*reach);
        brows[i].position.y=(child ? .045:man ? .03:.037)+scared*.022+.004*breathe;
      }
      for(const {arm,elbow,s} of arms) {
        const waving=s===-1?wave:0, reaching=s===-1?reach:0;
        const free=1-waving-reaching-carry-scared;
        arm.rotation.x=(s*step*(.53+.23*run)+.086-.67*sit-.52*crouch)*free
          -carry*.506-reaching*1.134-waving*.35-scared*.51;
        arm.rotation.z=s*(.143+.035*breathe+.115*abs(step)+1.52*waving-.169*carry+.062*scared);
        elbow.rotation.x=(-.226-.66*run-.31*crouch)*free-1.01*carry-.36*reaching
          -waving*.24-scared*1.78;
        elbow.rotation.z=-s*(.113*carry+.38*scared-waving*(1.01+.29*cos(t*9)));
      }
      for(const {thigh,knee,foot,s} of legs) {
        const forward=s*step*stride;
        const lift=pace*legLength*(.363+.44*run)*max(0,cos(phase)*s);
        const down=hips.position.y-ankle-lift;
        const bend=Math.acos(clamp(Math.hypot(forward,down)/(legLength*2)));
        thigh.rotation.x=mix(-Math.atan2(forward,down)-bend,-PI*.505,sit);
        knee.rotation.x=mix(2*bend,PI*.50+.1*sin(time*4+s*1.57)*(child?1:0),sit);
        foot.rotation.x=-thigh.rotation.x-knee.rotation.x+.44*lift;
      }
      if(skirt) {
        skirt.rotation.x=-sin(PI*sit)*.29-.62*crouch-.35*abs(step);
        skirt.rotation.z=.063*step;
        skirt.scale.z=1+.17*abs(step)+.24*crouch;
        drape[0]=sit;
      }
    }
    return {root,update};
  };
})();
