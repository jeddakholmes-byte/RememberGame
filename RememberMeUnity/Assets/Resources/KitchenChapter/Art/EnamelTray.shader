Shader "RememberMe/EnamelTray" {
 Properties { _MainTex ("Surface",2D)="white" {}
 _RemoveLargest ("Largest cookie served",Float)=0
 _SingleCookie ("Small plate",Float)=0
 _Cake ("Star cake on china",Float)=0
 _RawDough ("Raw dough portion",Float)=0
 [HideInInspector] _PaintOnDesk ("Room prop",Float)=0
 [HideInInspector] _HouseDark ("Maze light",Vector)=(0,0,0,0)
 [HideInInspector] _HouseMood ("Room state",Vector)=(0,0,0,0)
 [HideInInspector] _HouseCoordinates ("Room coordinates",Vector)=(1,1,0,0) }
 SubShader { Tags {"Queue"="Transparent" "RenderType"="Transparent"} Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass { CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 #include "HousePaint.cginc"
 float _RemoveLargest, _SingleCookie, _Cake, _RawDough, _PaintOnDesk;
 struct PlatePixel {
   float4 pos:SV_POSITION;
   float2 uv:TEXCOORD0;
   float4 room:TEXCOORD1;
   UNITY_VERTEX_OUTPUT_STEREO
 };
 PlatePixel vert(appdata_img input){
   PlatePixel output;
   UNITY_SETUP_INSTANCE_ID(input);
   UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
   output.pos=UnityObjectToClipPos(input.vertex);
   output.uv=input.texcoord;
   output.room=0;
   if(_PaintOnDesk>.5){
     float3 world=mul(unity_ObjectToWorld,input.vertex).xyz;
     float3 draw=HouseDrawWorld(world);
     output.pos=UnityWorldToClipPos(draw);
     output.room=float4(HouseRoomUV(draw.xy),HouseRoomUV(world.xy));
   }
   return output;
 }
 float grain(float2 p){return frac(sin(dot(p,float2(35.1,73.4)))*2418.32);}
 float rounded(float2 p,float2 h,float r){float2 q=abs(p)-h+r;return length(max(q,0))+min(max(q.x,q.y),0)-r;}
 // A layered wedge on an oval plate. The same drawing is used in the bag and during the handoff.
 float polygonEdge(float2 p,float2 a,float2 b){float2 v=b-a;return (v.x*(p.y-a.y)-v.y*(p.x-a.x))/length(v);}
 float cakeTriangle(float2 p,float2 a,float2 b,float2 c){
   float d=min(polygonEdge(p,a,b),min(polygonEdge(p,b,c),polygonEdge(p,c,a)));
   return smoothstep(-.009,.009,d);
 }
 fixed4 rawDough(float2 uv){
   float2 q = (uv - float2(.5,.55)) / float2(.43,.29);
   float2 broad = q + float2(.02,.34);
   float radius = length(q) + .025 * cos(7 * atan2(q.y,q.x)) + .018 * sin(11 * q.x + 4 * q.y);
   float baseRadius = length(broad) + .022 * sin(9 * broad.x);
   float top = 1 - smoothstep(.96,1.02,radius);
   float underside = 1 - smoothstep(.96,1.025,baseRadius);
   float contact = .33 * (1 - smoothstep(.80,1.14,length((q + float2(-.05,.48))*float2(.95,1.1))));
   float crumbs = grain(floor(uv * 90));
   float grainWide = grain(floor(uv * 41));
   float roundedTop = sqrt(saturate(1 - radius * radius));
   float light = saturate(.25 + .65 * roundedTop + .18 * q.y - .12 * q.x);
   float3 surface = lerp(float3(.60,.36,.19),float3(.98,.78,.49),light);
   surface += (crumbs - .5) * .038 + (grainWide - .5) * .024;
   float fissure = pow(saturate(1 - 17 * abs(q.y + .24 + .17 * sin(q.x * 4))),2);
   surface *= 1 - .15 * fissure * smoothstep(0,.75,q.x + .50) * roundedTop;
   float3 side = lerp(float3(.45,.26,.15),float3(.72,.48,.27),saturate(.75 + broad.y));
   float3 color = lerp(float3(.18,.11,.07),side,underside);
   return float4(lerp(color,surface,top),max(contact,max(top,underside)));
 }
 fixed4 starCake(float2 uv){
   float2 p=uv*2.-1.;
   float plate=length((p-float2(0,-.32))/float2(.96,.48));
   float alpha=1.-smoothstep(.98,1.,plate);
   float3 color=lerp(float3(.30,.39,.41),float3(.88,.84,.71),1.-smoothstep(.86,.97,plate));
   color=lerp(color,float3(.27,.43,.49),1.-smoothstep(.014,.035,abs(plate-.88)));
   float2 tip=float2(-.62,-.08), back=float2(.35,.57), rim=float2(.62,.05);
   float depth=.43;
   float crust= cakeTriangle(p,tip,tip-float2(0,depth),rim-float2(0,depth));
   crust=max(crust,cakeTriangle(p,tip,rim-float2(0,depth),rim));
   float layer=(p.y-lerp(tip.y,rim.y,saturate((p.x-tip.x)/(rim.x-tip.x))))/depth+1.;
   float crumbs=grain(floor(uv*float2(99,78)))-.5;
   float3 sponge=float3(.79,.53,.25)+.10*crumbs;
   sponge=lerp(sponge,float3(.53,.16,.16),1.-smoothstep(.05,.10,abs(layer-.47)));
   sponge=lerp(sponge,float3(.96,.82,.59),1.-smoothstep(.045,.11,abs(layer-.59)));
   sponge=lerp(sponge,float3(.49,.28,.15),1.-smoothstep(.02,.10,layer));
   color=lerp(color,sponge,crust);
   float top=cakeTriangle(p,tip,rim,back);
   color=lerp(color,float3(.98,.84,.66)+.04*crumbs,top);
   float2 q=(p-float2(.14,.19))/float2(.26,.18);
   float angle=atan2(q.y,q.x);
   float rad=.54+.26*cos(5.*(angle-1.5708));
   float star=(1.-smoothstep(rad-.035,rad+.045,length(q)))*top;
   color=lerp(color,float3(.72,.37,.10),star);
   return float4(color,max(alpha,max(top,crust)));
 }
 fixed4 frag(PlatePixel i):SV_Target {
   if(_RawDough>.5) return rawDough(i.uv);
   if(_Cake>.5){
     fixed4 cake=starCake(i.uv);
     if(_PaintOnDesk>.5){
       float split;
       HouseSourceUV(i.room.xy,split);
       cake.rgb=HouseGrade(cake.rgb*(1-split),i.room.xy);
     }
     return cake;
   }
   float2 u=i.uv; float2 p=(u-.5)*float2(2.15,1);
   float d=_SingleCookie>.5?length(p*float2(.48,1))-.42:rounded(p,float2(1.01,.42),.16);
   float aa=max(fwidth(d),.005);
   float a=1-smoothstep(-aa,aa,d);
   float grit=grain(floor(u*float2(225,115)));
   float3 col=lerp(float3(.16,.26,.30),float3(.42,.55,.58),u.y);
   if(_SingleCookie>.5) col=lerp(float3(.43,.37,.27),float3(.79,.72,.53),u.y);
   col+=.18*exp(-7500*pow(d+.041,2))-.13*exp(-2500*pow(d+.085,2))+.025*(grit-.5);
   for(int n=0;n<3;n++){
     if((_SingleCookie>.5 && n!=2) || (_SingleCookie<.5 && _RemoveLargest>.5 && n==2)) continue;
     float x=_SingleCookie>.5?0:-.63+n*.62;
     float2 q=(p-float2(x,.035))*float2(1,1.18)/(n==2?.31:.235);
     float rim=length(q)+.025*sin(atan2(q.y,q.x)*9+n);
     col*=1-.32*(1-smoothstep(.92,1.18,length(q+float2(-.05,.17))));
     float3 biscuit=lerp(float3(.52,.29,.12),float3(.88,.68,.40),1-smoothstep(.6,.99,rim));
     biscuit+=.065*(grit-.4)+.05*q.y;
     float2 dots=q*4.6; float k=grain(floor(dots)+n);
     float speck=1-smoothstep(.04,.16,length(frac(dots)-float2(.3+k*.3,.43)));
     biscuit*=1-.43*speck*step(.45,k);
     if(n==2){
       float thumb=exp(-dot(q*float2(2.8,2.35),q*float2(2.8,2.35)));
       biscuit*=1-.28*thumb;
     }
     col=lerp(col,biscuit,1-smoothstep(.95,1.01,rim));
   }
   return fixed4(col,a);
 }
 ENDCG } } }
