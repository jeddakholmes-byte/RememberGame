// The family bakery, seen first in late afternoon, then on reopening day.
// +Z is toward the cutaway edge. All coordinates are metres.
(() => {
  'use strict';
  window.makeShop = function ({ root, block, shade, animate, wood }, s) {
    const T = THREE, { PI, sin, cos } = Math, half = PI / 2, tau = 2 * PI;
    const morning = s.phase === 'morning';
    const walnut = wood(0x75432e), oak = wood(0xa96a40), espresso = wood(0x49272a);
    const claret = 0x92394a, sage = 0x638779, pine = 0x304e48, cream = 0xffe4b3;
    const gold = new T.MeshStandardMaterial({color:0xd99e52, metalness:.56, roughness:.31});
    const enamel = new T.MeshStandardMaterial({color:0x234d4a, metalness:.21, roughness:.25});
    const pastry = 0xd68a42, crust = 0xb95a27, cherry = 0xc23133, paper = 0xd6a465;
    const finish = new Map(), cube = new T.BoxGeometry(), oval = new T.SphereGeometry(1,9,6);
    const leaf = new T.IcosahedronGeometry(1), cylinder = new T.CylinderGeometry(1,1,1,12);
    const basic = (color, extra) => new T.MeshBasicMaterial({color, ...extra});
    function material(m) {
      if (m.isMaterial) return m;
      if (!finish.has(m)) finish.set(m, new T.MeshStandardMaterial({color:m, roughness:.8}));
      return finish.get(m);
    }
    function add(obj,x,y,z,p=root) {
      obj.position.set(x,y,z); p.add(obj); return obj;
    }
    function mesh(geo,m,x,y,z,w,h,d,p) {
      const o = new T.Mesh(geo,material(m));
      o.scale.set(w,h,d);
      o.castShadow = o.receiveShadow = !o.material.isMeshBasicMaterial;
      return add(o,x,y,z,p);
    }
    const box=(...a)=>mesh(cube,...a), ball=(...a)=>mesh(oval,...a);
    const pot=(m,x,y,z,r,h,p)=>mesh(cylinder,m,x,y,z,r,h,r,p);
    const group=(x,y,z,p)=>add(new T.Group(),x,y,z,p);
    function ring(m,x,y,z,r,t,p,arc=tau) {
      return mesh(new T.TorusGeometry(r,t,5,20,arc),m,x,y,z,1,1,1,p);
    }
    function card(m,x,y,z,w,h,p) {
      const o=mesh(new T.PlaneGeometry(w,h),m,x,y,z,1,1,1,p);
      o.castShadow=false;
      return o;
    }
    function paint(w,h,fn) {
      const canvas=document.createElement('canvas');
      canvas.width=w; canvas.height=h;
      fn(canvas.getContext('2d'),w,h);
      const map=new T.CanvasTexture(canvas);
      map.colorSpace=T.SRGBColorSpace; map.anisotropy=4;
      return map;
    }
    function sign(w,h,bg,fg,painter) {
      const map=paint(w,h,(c,W,H)=>{
        c.fillStyle=bg; c.fillRect(0,0,W,H);
        c.strokeStyle=fg; c.lineWidth=4; c.strokeRect(10,10,W-20,H-20);
        c.textBaseline='middle'; c.textAlign='center';
        const line=(txt,y,font,color=fg)=>{
          c.fillStyle=color; c.font=font; c.fillText(txt,W*.5,y,W-45);
        };
        painter(c,line);
      });
      return new T.MeshStandardMaterial({map,roughness:.76});
    }
    const glowMap=paint(128,128,c=>{
      const g=c.createRadialGradient(64,64,0,64,64,64);
      g.addColorStop(0,'#fff8d0c4'); g.addColorStop(.3,'#ffda885c'); g.addColorStop(1,'#ffad4400');
      c.fillStyle=g; c.fillRect(0,0,128,128);
    });
    function glow(x,y,z,size,opacity) {
      const m=new T.SpriteMaterial({map:glowMap,opacity,depthWrite:false,blending:T.AdditiveBlending,transparent:true});
      const sprite=add(new T.Sprite(m),x,y,z);
      sprite.scale.setScalar(size);
      return sprite;
    }

    // A tile border uses the shop's two enamel colours.
    const tiles=paint(1024,768,(c,w,h)=>{
      c.fillStyle='#9b7759'; c.fillRect(0,0,w,h);
      for(let i=0;i<16;i++) for(let j=0;j<12;j++){
        const rim=i===0||i===15||j===0||j===11;
        c.fillStyle=rim?((i+j)%2?'#56756a':'#638273'):((i+j)%2?'#efc991':'#f9deb2');
        c.fillRect(i*64+1,j*64+1,62,62);
        if(rim){
          c.save(); c.translate(i*64+32,j*64+32); c.rotate(PI/4);
          c.strokeStyle='#d3ad79'; c.lineWidth=3; c.strokeRect(-16,-16,32,32); c.restore();
        }
      }
      for(let i=1;i<16;i++) for(let j=1;j<12;j++){
        c.save(); c.translate(i*64,j*64); c.rotate(PI/4);
        c.fillStyle='#b26d4c'; c.fillRect(-10,-10,20,20);
        c.fillStyle='#673934'; c.fillRect(-7,-7,14,14); c.restore();
      }
      for(const [inset,color,size] of [[58,'#e4bc76',4],[66,'#814c34',5],[75,'#59766b',4]]) {
        c.lineWidth=size; c.strokeStyle=color; c.strokeRect(inset,inset,w-2*inset,h-2*inset);
      }
    });
    box(espresso,0,-.24,.02,10.55,.46,7.58);
    box(gold,0,-.177,3.82,10.58,.028,.029);
    box(walnut,0,-.047,3.747,10.64,.114,.176);
    card(new T.MeshStandardMaterial({map:tiles}),0,0,0,10.37,7.43).rotation.x=-half;

    // An actual recessed terrace beyond the shopfront gives the view parallax.
    // Keep it inside the cutaway silhouette, with a painted sky behind it.
    const skyline=paint(768,320,(c,w,h)=>{
      const g=c.createLinearGradient(0,0,0,h);
      g.addColorStop(0,morning?'#92d9db':'#faab72');
      g.addColorStop(.62,morning?'#fffdd5':'#ffdf91');
      g.addColorStop(1,morning?'#afb990':'#ef9256');
      c.fillStyle=g; c.fillRect(0,0,w,h);
      c.fillStyle='#fff8d8'; c.beginPath(); c.arc(morning?535:185,morning?94:148,34,0,tau); c.fill();
      for(let j=0;j<3;j++) {
        c.beginPath(); c.moveTo(0,h);
        for(let i=0;i<=w;i+=4) c.lineTo(i,192+j*44+18*sin(i*.025+j*1.3)+13*cos(i*.043+j*.68));
        c.lineTo(w,h); c.fillStyle=['#96867677','#71685188','#48584488'][j]; c.fill();
      }
    });
    card(basic(0xffffff,{map:skyline,fog:false}),0,2,-5.84,10.28,4.11);
    box(basic(morning?0xd6cb9a:0xd0986b),0,-.104,-4.74,10.27,.18,2.07);
    const roofs=[0x8e5947,0x826e61,0x985f45], walls=[0xe6c792,0xba8061,0xe2b079];
    for(let j=-4;j<=4;j++){
      const x=j*1.13, y=1.04+.26*cos(5*j), k=(j+6)%3;
      box(basic(walls[k]),x,y/2,-5.37,1.04,y,.64);
      for(const side of [-1,1]){
        box(basic(roofs[k]),x+.265*side,y+.218,-5.37,.764,.109,.751).rotation.z=-.682*side;
        box(basic(0x80604b),x+.253*side,y*.59,-5.039,.19,.304,.021);
      }
      box(basic(walls[k]),x,y+.102,-5.37,.588,.604,.615).rotation.z=PI/4;
      box(basic(0x825148),x-.331,y+.397,-5.37,.135,.517,.147);
    }
    for(const side of [-1,1]){
      const trunk=3.61*side;
      pot(basic(0x78543d),trunk,.85,-4.65,.093,1.73);
      for(let i=0;i<23;i++){
        const x=trunk+.77*sin(i*2.4), y=1.56+.67*cos(i*1.743);
        mesh(leaf,basic((morning?[0x9cae5d,0xc4c576,0x7f9353]:[0xc57d3a,0xe5a14b,0x9d8646])[i%3]),x,y,-4.71+.21*cos(i),.41,.424,.328);
      }
      for(let j=0;j<8;j++) box(basic(0xe4b67c),side*(j*.499+1.29),.545,-4.071,.047,1.09,.059);
      box(basic(0xaa7650),3.01*side,.991,-4.071,4.086,.06,.064);
    }

    // Reeded shopfront, transoms and fanlight. The glass catches a soft diagonal shine.
    const glass=basic(0xfff5d4,{transparent:true,opacity:morning?.17:.12,depthWrite:false});
    const reflection=paint(384,256,(c,w,h)=>{
      const g=c.createLinearGradient(0,0,w,h);
      g.addColorStop(0,'#ffddb97a'); g.addColorStop(.52,'#fff7cd24'); g.addColorStop(1,'#f5faff05');
      c.fillStyle=g; c.fillRect(0,0,w,h);
      for(const [x,d,a] of [[138,36,.17],[187,11,.24],[319,22,.14]]){
        c.fillStyle='rgba(255,245,221,'+a+')';
        c.beginPath(); c.moveTo(x,0); c.lineTo(x+d,0); c.lineTo(x+d-126,h); c.lineTo(x-126,h); c.closePath(); c.fill();
      }
    });
    const glazing=basic(0xffffff,{map:reflection,transparent:true,depthWrite:false});
    const fascia=sign(1024,192,'#23443e','#f8ce89',(c,line)=>{
      line('V A N C E',88,'bold 102px Georgia, serif');
      line('B R E A D   •   C A K E S   •   T E A',155,'24px Georgia, serif');
      for(const x of [113,911]){
        c.save();c.translate(x,93);c.rotate(PI/4);
        c.strokeRect(-26,-26,52,52);c.fillRect(-15,-15,30,30);c.restore();
      }
    });
    box(pine,0,3.777,-3.518,10.46,.866,.254);
    box(oak,0,4.215,-3.481,10.62,.137,.334);
    for(const h of [3.384,4.112]) box(gold,0,h,-3.344,10.38,.052,.09);
    for(const side of [-1,1]) {
      box(pine,side*5.13,2.061,-2.139,.232,4.213,3.029);
      box(walnut,side*5.13,.308,1.521,.213,.669,4.32);
      box(oak,side*5.13,.678,1.521,.257,.096,4.32);
      for (const x of [1.122,4.981]){
        box(pine,side*x,1.813,-3.44,.277,3.718,.299);
        box(sage,side*x,1.821,-3.264,.179,3.466,.077);
        for(const y of [.26,3.217,3.345]){
          box(oak,side*x,y,-3.392,.387,.119,.434);
          box(gold,side*x,y+.06,-3.377,.368,.035,.436);
        }
      }
      const x=side*3.058;
      box(sage,x,.432,-3.479,3.701,.88,.194);
      box(oak,x,.927,-3.382,3.782,.112,.436);
      card(glazing,x,2.187,-3.494,3.755,2.522);
      for(let i=-1;i<=1;i++) box(pine,x+i*.928,2.165,-3.383,.066,2.462,.091);
      for(const h of [1.846,2.776]) box(pine,x,h,-3.369,3.776,.068,.114);
      for(let j=0;j<4;j++){
        const xx=x+(j-1.5)*.93;
        box(sage,xx,3.009,-3.354,.051,.629,.067).rotation.z=PI/4;
        box(sage,xx,3.009,-3.354,.051,.629,.067).rotation.z=-PI/4;
      }
      box(sage,.502*side,.46,-3.428,.979,.929,.129);
      box(sage,.502*side,2.56,-3.428,.979,.151,.129);
      for(const x of [.058,.941]) box(sage,x*side,1.722,-3.428,.112,1.658,.134);
      card(glass,.502*side,1.706,-3.418,.784,1.601);
      box(pine,.502*side,1.756,-3.345,.785,.057,.046);
      box(pine,.502*side,1.706,-3.34,.048,1.619,.058);
      box(pine,.502*side,.479,-3.354,.769,.673,.069);
      box(sage,.502*side,.479,-3.316,.68,.572,.044);
      box(gold,.134*side,1.176,-3.289,.094,.493,.054);
      pot(gold,.134*side,1.177,-3.186,.033,.321);
      for(const h of [1.034,1.319]) ball(gold,.134*side,h,-3.237,.047,.049,.095);
    }
    box(pine,0,2.665,-3.333,2.033,.128,.181);
    for(let j=-3;j<=3;j++){
      const o=box(gold,.378*sin(j*.393),2.68+.378*cos(j*.393),-3.336,.025,.762,.039);
      o.rotation.z=-j*.393;
    }
    ring(oak,0,2.675,-3.321,.757,.039,root,PI);
    box(oak,0,.026,-3.361,2.108,.054,.411);
    box(gold,0,.055,-3.184,1.927,.012,.02);
    box(claret,0,.01,-2.713,2.487,.019,.932);
    for(const z of [-3.115,-2.315]) box(cream,0,.021,z,2.347,.004,.018);

    const awning=paint(304,128,(c,w,h)=>{
      c.fillStyle='#ffedcd'; c.fillRect(0,0,w,h);
      for(let i=0;i<w;i+=32){ c.fillStyle='#8f203b95'; c.fillRect(i,0,16,h); }
      for(let i=0;i<h;i+=32){ c.fillStyle='#84192a79'; c.fillRect(0,i,w,16); }
    });
    const cotton=new T.MeshStandardMaterial({map:awning,side:T.DoubleSide});
    for(const side of [-1,1]){
      const x=side*3.034;
      card(cotton,x,3.687,-2.984,4.134,1.269).rotation.x=-1.169;
      box(claret,x,3.407,-2.405,4.141,.142,.075);
      for(let j=-8;j<=8;j++){
        const xx=x+j*.242;
        ball(j%2?claret:cream,xx,3.345,-2.389,.127,.157,.032);
        ball(gold,xx,3.223,-2.376,.023,.028,.018);
      }
    }
    box(espresso,0,3.717,-2.424,3.776,.817,.207);
    card(fascia,0,3.717,-2.308,3.626,.729);
    const plaque=group(0,2.206,-3.143);
    plaque.userData.dynamic=true;
    for(const side of [-1,1]){
      const cord=box(gold,side*.203,-.22,0,.016,.596,.018,plaque);
      cord.rotation.z=side*.748;
    }
    box(walnut,0,-.52,0,1.112,.397,.06,plaque);
    const closed=morning&&!s.open;
    const doorSign=sign(512,168,closed?'#822e3e':'#34594c','#ffe6b0',(_,line)=>{
      line(closed?'C L O S E D':'O P E N',86,'bold 76px Georgia, serif');
    });
    card(doorSign,0,-.52,.033,1.061,.349,plaque);
    animate(t=>{plaque.rotation.z=.036*sin(t*1.531)+.019*sin(.83*t)});

    // A pair of hanging milk-glass pendants and warm shafts across the mosaic.
    const bulb=basic(0xffe4a3);
    for(const side of [-1,1]){
      const x=side*2.447, z=-1.545;
      box(walnut,x,3.796,-2.555,.11,.123,2.143);
      pot(gold,x,3.348,z,.019,.843);
      for(const h of [3,3.163,3.411]) pot(gold,x,h,z,.048,.067);
      pot(enamel,x,2.972,z,.112,.161);
      mesh(new T.CylinderGeometry(.123,.348,.237,22),enamel,x,2.784,z,1,1,1);
      ring(gold,x,2.664,z,.345,.022).rotation.x=half;
      ball(bulb,x,2.619,z,.188,.142,.188);
      glow(x,2.568,z+.076,1.56,morning?.31:.49);
      add(new T.PointLight(morning?0xffdfac:0xffbf73,morning?4.4:4,5.4,1.85),x,2.425,z);
    }
    const lightPool=paint(512,384,(c,w,h)=>{
      const g=c.createLinearGradient(0,0,0,h);
      g.addColorStop(0,'#fff9c8b8'); g.addColorStop(.55,'#ffe9ac80'); g.addColorStop(1,'#fff2c800');
      c.fillStyle=g;
      const skew=morning?-47:59;
      for(let j=0;j<5;j++) for(let i=0;i<9;i++){
        const y=j*68,x=46+i*46+skew*y/h;
        c.beginPath();c.moveTo(x,y);c.lineTo(x+42,y);
        c.lineTo(x+42+skew*.165,y+63);c.lineTo(x+skew*.165,y+63);c.closePath();c.fill();
      }
    });
    const rays=basic(0xffdc97,{map:lightPool,transparent:true,opacity:morning?.38:.28,blending:T.AdditiveBlending,depthWrite:false});
    card(rays,0,.023,.16,10.011,6.451).rotation.x=-half;
    glow(morning?2.8:-3.34,2.213,-3.079,5.167,morning?.46:.59);

    // The back counter is a glazed case, the front one has a clear working edge.
    function cabinetry(x,z,w,d,h) {
      block(x,z,w,d); shade(x,z,w*1.25,d*1.56);
      box(espresso,x,h/2,z,w-.126,h-.025,d-.081);
      box(oak,x,h-.061,z,w,.113,d);
      box(gold,x,h-.12,z,w-.033,.027,d-.014);
      box(walnut,x,.09,z,w-.066,.154,d-.042);
      for(let i=-1;i<=1;i++) {
        const a=x+i*(w-.181)/3, b=z+d/2;
        box(sage,a,h/2,b-.04,(w-.257)/3,h-.26,.042);
        box(pine,a,h/2,b-.017,(w-.557)/3,h-.39,.024);
        box(sage,a,h/2,b-.002,(w-.743)/3,h-.459,.02);
        ring(gold,a,h*.55,b+.025,.055,.011);
        ball(gold,a,h*.55+.062,b+.025,.031,.031,.032);
      }
    }
    function loaf(x,y,z,r,tilt) {
      const p=group(x,y,z);p.rotation.y=tilt;
      ball(pastry,0,0,0,r*.59,r*.46,r*1.68,p);
      for(let j=-2;j<=2;j++){
        const incision=ball(cream,0,r*(.443-.022*j*j),j*.497*r,r*.367,r*.039,r*.091,p);
        incision.rotation.y=.377;
      }
    }
    function cake(x,y,z,r,m) {
      const p=group(x,y,z);
      pot(cream,0,.012,0,r*1.17,.023,p);
      pot(crust,0,.093,0,r,.139,p);
      pot(cream,0,.096,0,r*1.018,.029,p);
      pot(m,0,.17,0,r*1.043,.038,p);
      for(let j=0;j<7;j++){
        const a=j*tau/7, u=cos(a)*r*.714, v=sin(a)*r*.714;
        ball(cream,u,.199,v,.04,.039,.04,p);
        ball(cherry,u,.243,v,.024,.031,.024,p);
      }
    }
    function star(x,y,z,r) {
      const shape=new T.Shape();
      for(let i=0;i<10;i++){
        const v=i*PI/5,l=i%2?r*.5:r;
        shape[i?'lineTo':'moveTo'](sin(v)*l,cos(v)*l);
      }
      shape.closePath();
      mesh(new T.ExtrudeGeometry(shape,{depth:.029,bevelEnabled:false}),pastry,x,y,z,1,1,1).rotation.x=-half;
      ball(cherry,x,y+.035,z,.029,.019,.029);
    }
    function display(side) {
      const x=side*3.248, z=-2.781;
      cabinetry(x,z,3.162,.876,.805);
      box(pine,x,.952,z-.37,3.119,.436,.072);
      for(let j=-1;j<=1;j++){
        const a=x+j*.978;
        box(cream,a,.827,z,.904,.051,.581);
        if(j===0){
          cake(a,.86,z,.235,side>0?claret:cream);
        } else if(j*side===1){
          for(let i=-1;i<=1;i++) loaf(a+.244*i,.941,z,.163,-.157);
        } else {
          for(let i=-1;i<=1;i++) for(const k of [-1,1]) star(a+.271*i,.854,z+.133*k,.131);
        }
        box(gold,a,.955,z+.358,.271,.159,.027).rotation.x=-.25;
        box(cream,a,.962,z+.377,.249,.128,.016).rotation.x=-.25;
        for(let k=-1;k<=1;k++) box(walnut,a,.955+k*.021,z+.39,.105-k*.033,.006,.007);
      }
      for(const y of [.891,1.289]) box(gold,x,y,z+.371,3.079,.034,.039);
      for(const a of [x-1.515,x-.513,x+.513,x+1.515]) pot(gold,a,1.082,z+.37,.018,.413);
      card(glass,x,1.087,z+.369,3.077,.394);
      card(glass,x,1.292,z,3.084,.761).rotation.x=-half;
      box(gold,x,1.293,z-.374,3.087,.031,.031);
      for(const a of [x-1.511,x+1.511]){
        pot(gold,a,1.075,z-.373,.017,.424);
        box(gold,a,1.292,z,.038,.034,.79);
        ball(gold,a,1.307,z+.369,.047,.053,.047);
      }
    }
    for(const side of [-1,1]){
      display(side);
      cabinetry(side*3.432,-.716,2.717,.976,.914);
    }

    // Copper till, sloping keys, price flags and a service bell.
    const till=group(3.174,.914,-.632);
    till.rotation.y=-.156;
    box(walnut,0,.083,0,.896,.159,.685,till);
    box(gold,0,.149,0,.907,.041,.697,till);
    box(espresso,0,.076,.351,.748,.111,.021,till);
    box(gold,0,.076,.374,.216,.031,.042,till);
    box(enamel,0,.332,-.093,.759,.377,.473,till);
    box(enamel,0,.448,-.173,.758,.291,.305,till);
    pot(gold,0,.535,-.175,.126,.772,till).rotation.z=half;
    for(const side of [-1,1]){
      ring(gold,side*.398,.526,-.176,.106,.016,till).rotation.y=half;
      box(gold,side*.288,.581,-.164,.064,.158,.073,till);
    }
    const keyboard=group(0,.332,.132,till);
    keyboard.rotation.x=.458;
    box(gold,0,0,0,.771,.108,.362,keyboard);
    for(let j=-1;j<=1;j++)for(let i=-3;i<=3;i++){
      pot(espresso,.094*i,.079,j*.101,.038,.04,keyboard);
      pot(i===3?claret:cream,.094*i,.105,j*.101,.03,.017,keyboard);
    }
    box(gold,0,.701,-.17,.721,.216,.173,till);
    const price=sign(384,96,'#25322c','#ffe4ac',(_,line)=>line('0    0    6',52,'bold 74px Georgia, serif'));
    card(price,0,.707,-.077,.653,.173,till);
    box(gold,.465,.373,-.097,.041,.292,.038,till).rotation.x=.377;
    box(walnut,.535,.517,-.034,.18,.047,.051,till);
    pot(espresso,2.488,.953,-.527,.153,.079);
    ball(gold,2.488,1.007,-.527,.134,.138,.134);
    pot(espresso,2.488,1.154,-.527,.023,.047);
    pot(gold,2.488,1.184,-.527,.05,.021);

    // Paper gussets, twine, folded bags and a stack of small biscuit boxes.
    const seal=sign(192,96,'#833642','#ffe0a4',(_,line)=>line('VANCE',51,'bold 38px Georgia, serif'));
    for(const [x,z,k] of [[-3.459,-.813,.908],[-3.153,-.569,1]]){
      const bag=group(x,.914,z);
      bag.scale.setScalar(k);bag.rotation.y=k<1?-.2:.132;
      box(paper,0,.222,0,.421,.444,.24,bag);
      for(const side of [-1,1]){
        box(0xe9c393,side*.205,.228,0,.024,.454,.269,bag);
        ring(walnut,0,.422,.094*side,.103,.012,bag,PI);
      }
      box(0x965c36,0,.449,0,.385,.016,.22,bag);
      for(const side of [-1,1]) box(0xe4b977,0,.449,side*.122,.431,.027,.021,bag);
      card(seal,0,.245,.123,.277,.134,bag);
    }
    for(let i=0;i<4;i++){
      const e=box(i%2?0xba7e49:paper,-2.545,.928+i*.018,-.608,.534,.019,.394);
      e.rotation.y=.039*i;
    }
    for(let j=0;j<2;j++){
      const x=-4.081,y=.914+j*.178,z=-.679;
      box(j?sage:cream,x,y+.074,z,.536,.14,.465);
      box(j?pine:claret,x,y+.156,z,.558,.042,.486);
      box(cream,x,y+.089,z,.05,.181,.491);
      for(const side of [-1,1]) ball(cream,x+.06*side,y+.192,z,.071,.03,.041).rotation.z=side*.32;
    }

    // An A-board and the flowers are tucked against the cutaway side rails.
    const menu=sign(384,528,'#233937','#edd6a9',(c,line)=>{
      line('Vance',88,'italic bold 93px Georgia, serif');
      line('T O D A Y',168,'32px Georgia, serif');
      c.fillRect(64,213,256,3);
      line('Scones',266,'italic 52px Georgia, serif');
      line('Tea cakes',335,'italic 52px Georgia, serif');
      line('Star biscuits',404,'italic 49px Georgia, serif');
      line('✦    ✦    ✦',472,'33px Georgia, serif');
    });
    const board=group(-4.059,0,1.238);
    board.rotation.y=.236;
    box(oak,0,.847,0,.982,1.303,.106,board).rotation.x=-.152;
    card(menu,0,.853,.066,.876,1.191,board).rotation.x=-.152;
    for(const i of [-1,1]) for(const j of [-1,1]){
      box(walnut,.442*i,.756,.119*j-.073,.067,1.54,.067,board).rotation.x=-.187*j;
    }
    block(-4.059,1.238,1.076,.8); shade(-4.059,1.238,1.438,1.129);

    function bouquet(x,y,z,k,base) {
      const p=group(x,y,z);
      p.scale.setScalar(k);
      mesh(new T.CylinderGeometry(.213,.16,.351,14),base,0,.177,0,1,1,1,p);
      pot(gold,0,.345,0,.224,.044,p);
      pot(espresso,0,.367,0,.201,.018,p);
      for(let j=0;j<14;j++){
        const a=j*2.4, r=.177+.119*cos(4.41*j);
        const u=cos(a)*r,v=sin(a)*r,h=.714+.144*sin(j*4.31);
        const stalk=pot(pine,u*.5,(h+.33)*.5,v*.5,.012,h-.256,p);
        stalk.quaternion.setFromUnitVectors(new T.Vector3(0,1,0),new T.Vector3(u,h-.336,v).normalize());
        const blade=mesh(leaf,j%2?0x708552:0x51735b,u,.541+.073*sin(a),v,.075,.229,.051,p);
        blade.rotation.set(.906*sin(a),.2,-.984*cos(a));
        if(j%2) continue;
        const col=[0xffe6b7,0xe49583,0xffcf62,0xc44845][j/2%4];
        for(let i=0;i<5;i++){
          const ang=tau*i*.2;
          ball(col,u+.045*cos(ang),h+.035*sin(ang),v+.026*sin(ang),.042,.035,.039,p);
        }
        ball(gold,u,h+.031,v+.031,.035,.029,.029,p);
      }
    }
    bouquet(4.49,.915,-.904,.74,enamel);
    for(const side of [-1,1]) {
      bouquet(1.966*side,1.307,-2.806,.815,cream);
      const x=4.535*side, z=side>0?1.381:2.364;
      bouquet(x,0,z,1.509,claret);
      block(x,z,.707,.721);shade(x,z,1.244,1.087);
    }
  };
})();

