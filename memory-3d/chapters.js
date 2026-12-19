// Room interactions that can pause, leave, and resume without advancing time.
(() => {
'use strict';
window.chapterActions=function(s,ctx){
  const {dialog,ask,hint,save,retain,resume,travel,here,show,goHome,shutter,easy,ui,nightLight}=ctx;
  function network(theme){
    show('switchboard','switchboard');
    startSwitchboard(ui,theme,()=>{
      s.board=null;
      if(theme==='garden'){
        s.bloom=true;
        travel('glasshouse',here(),'garden',()=>dialog([
          ['','水沿着铜管跑了一圈。头顶下起了一场很小的雨。','bloom'],
          ['格蕾丝','奶奶，你的头发里有花。'],
          ['奶奶','别摘。难得有人送我花。']
        ],resume,{x:-2.31,z:-1.2}));
      }else{
        s.powered=true;
        travel('station',here(),'station',()=>dialog([
          ['','车厢一节一节地亮了。玻璃上，爸爸的手套小得像我的。','tram'],
          ['爸爸','我把电影票藏在作业本里，想等她关店，给她个惊喜。'],
          ['格蕾丝','她来了吗？'],
          ['爸爸','来了。发梢上还沾着面粉。电影散场了。']
        ],resume,{x:0,z:-2.4}));
      }
    },resume,s.board,data=>{s.board=data;save()},easy);
  }
  function orders(){
    show('counter','counter');
    startCounter(ui,result=>{
      s.counter=null;s.served=true;s.perfect=result.perfect;
      if(s.perfect)retain('seal');
      save();
      dialog([
        ['','最后一只纸袋在门口晃了一下。店里突然空了。','bell'],
        ['奶奶',s.perfect?'三只袋子，一只也没装错。柜台上的小印章归你了。':'第一天开店我连纸袋都忘了买。你爷爷用帽子兜着饼干回家。'],
        ['格蕾丝','奶奶，收银机里面怎么还有一双小靴子？'],
        ['奶奶','你爸爸小时候，下雨天就把它们藏在这儿。他怕我打烊以后偷偷走掉。']
      ]);
    },resume,s.counter,data=>{s.counter=data;save()},easy,s.mark);
  }
  function bag(kind){
    s.parcel=kind;
    save();
    dialog(kind==='cinema'?[
      ['格蕾丝','三张票。要最中间的。'],
      ['妈妈','那就四点关门。谁来敲门，都说老板看电影去了。'],
      ['爸爸','那老板准不准我带一袋饼干进去？']
    ]:[
      ['格蕾丝','第一袋送给今天第一个来的人。'],
      ['','爸爸跑到门外，又把门推开了一次。','bell'],
      ['爸爸','早上好。请问我是第一个吗？']
    ]);
  }
  function ride(kind){
    s.ride=kind;
    dialog(kind==='window'?[
      ['格蕾丝','窗子借我。你记得那部电影的名字吗？'],
      ['爸爸','《海底的火车》。海里有一条很长的隧道。'],
      ['','我在起雾的车窗上画了一条鲸鱼。爸爸在它背上画了两排车窗。','tram'],
      ['格蕾丝','这么看，咱们也没错过多少。']
    ]:[
      ['','我往里挪了一点，空出一个座位。','tram'],
      ['爸爸','那天我们坐了两圈。她每到一站就编一段没看成的电影。'],
      ['格蕾丝','最后呢？'],
      ['爸爸','她讲睡着了。我把头借给她靠了一会儿。']
    ],goHome);
  }
  return {
    light(a){
      dialog([['','上个星期，奶奶教了我一个隔着墙也能玩的游戏。'],['奶奶','打雷了？敲一下给我听。','thunder']],nightLight,a);
    },
    water(a){
      if(s.bloom)return dialog([['','最后一滴水挂在壶嘴上，里面有两棵倒过来的梨树。']],resume,a);
      network('garden');
    },
    machine(a){
      if(s.fare)return dialog([['格蕾丝','票背面盖着两个小洞。凑在一起像一双眼睛。']],resume,a);
      dialog([
        ['','投币口旁有一行小字。一个大人，一个孩子。'],
        ['爸爸','糟糕。咱俩加起来，好像只有两个小孩。'],
        ['格蕾丝',s.keeps.includes('button')?'爷爷说过，这颗扣子也算钱。':'我掏了掏大衣，摸到一枚热乎乎的便士。'],
        ['','咔哒。两张车票滑了出来。右边的站牌忽闪了一下。','coins']
      ],()=>{s.fare=true;retain('fare');save();resume()},a);
    },
    tracks(a){
      if(!s.fare)return hint('站牌底下有一道窄缝，刚好能插进一张车票。');
      if(s.powered)return dialog([['爸爸','下一站是面包巷。再下一站，就是家。']],resume,a);
      network('station');
    },
    wait(a){
      s.waited=true;save();
      dialog([['爸爸','那天我在门边冲奶奶喊。你还记得吗？'],['格蕾丝','她站在那儿，一直扶着门把手。'],
        ['爸爸','刚才等车的时候我才想起，我也这样等过她。']],resume,a);
    },
    tram(){
      if(!s.powered)return hint('车上的灯都是黑的。'+(s.fare?'去看看站牌。':'先去买票吧。'));
      ask('最后一趟七路车','有一排空座位。爸爸把票交给我，自己走在后面。',[
        ['在车窗上放一场电影',()=>ride('window')],['给奶奶也留个座位',()=>ride('seat')]
      ]);
    },
    wrap(){
      if(s.phase==='shop')return s.served?hint('灯绳晃了晃。蓝边盘子还在门口。'):orders();
      if(!s.open)return hint('门牌还挂着“休息”。');
      if(s.parcel)return hint('今天的第一袋，扎好了。去找相机吧。');
      ask('最后一截细绳',s.keeps.includes('ribbon')?'蓝丝带刚好够绕一圈。':'我照着记忆打了个蝴蝶结，左耳朵比右耳朵长。',[
        ['留给第一个客人',()=>bag('shop')],['带去看一场电影',()=>bag('cinema')]
      ]);
    },
    partner(a){
      if(s.phase==='morning')return dialog([
        ['妈妈','我把围裙的口袋补好了。'],
        ['格蕾丝','右边怎么还有个洞？'],
        ['妈妈','奶奶特意留的。她从这儿偷塞给你糖，以为我没看见。']
      ],resume,a);
      dialog([['奶奶','如果有人用扣子付钱，你可别找零。'],['格蕾丝','为什么？'],['奶奶','因为他还欠我一件大衣。']],resume,a);
    },
    partnerDad(a){
      dialog([['爸爸','这么大一间店，连张咱们几个的合影也没有。'],
        ['格蕾丝','你每次都站在相机后面呀。']],resume,a);
    },
    till(a){
      if(s.phase==='morning'){
        if(!s.parcel)return hint('先把今天的第一袋饼干包好。');
        return ask('爸爸的老相机','快门线只有这么长。按下自拍，跑到爸妈中间的金圈里。',[
          ['一起挥手',()=>shutter(true)],['站好，让妈妈挥手',()=>shutter(false)],['等一下',resume]
        ]);
      }
      retain('receipt');save();
      dialog([['','抽屉里有张褪色的收据。','coins'],['格蕾丝','“雨靴一双，寄存十分钟。”'],['','最下面另有一行小小的字。“已经等了二十年。”']],resume,a);
    },
    sign(a){
      if(s.phase==='morning'){
        if(s.open)return hint(s.parcel==='cinema'?'今天四点打烊。老板有约。':'营业中。');
        s.open=true;
        return travel('shop',here(),'morning',()=>dialog([
          ['','我踮起脚，翻过“休息”的那一面。','bell'],
          ['妈妈','早上好，老板。今天的第一袋怎么包？']
        ]));
      }
      if(!s.served)return hint('三个客人已经在左边的柜台等了。');
      travel('hall',[0,-1.93],'deliver',()=>dialog([
        ['奶奶','去吧。别让他等太久。'],['','我从店里跨了一步，就踩上了家里的地毯。']
      ]));
    }
  };
};
})();
