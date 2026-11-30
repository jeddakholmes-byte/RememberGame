Shader "RememberMe/Coat Smoke"
{
 Properties { _Strength ("Breath",Range(0,1))=1 }
 SubShader {
 Tags {"Queue"="Transparent" "RenderType"="Transparent" "DisableBatching"="True"}
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct v {float4 pos:POSITION;float2 uv:TEXCOORD0;};
 struct p {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 p vert(v i){p o;o.pos=UnityObjectToClipPos(i.pos);o.uv=i.uv;return o;}
 float _Strength;
 float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
 float noise(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
 fixed4 frag(p i):SV_Target {
 float2 q=i.uv;
 float t=_Time.y;
 float n=noise(q*7-float2(.15*t,t*.80))*.65+noise(q*16-float2(0,t*1.35))*.35;
 float y=q.y;
 float turn=sin(y*10-t*1.15)*.038+(n-.5)*.14;
 float plume=abs(abs(q.x-.5-turn)-(.11+.18*y));
 float a=(1-smoothstep(.02,.16,plume))*smoothstep(.03,.29,y)*(1-smoothstep(.60,1,y));
 a*=smoothstep(.21,.68,n)*_Strength;
 return fixed4(lerp(float3(.035,.027,.044),float3(.13,.12,.15),n),a*.86);
 }
 ENDCG
 }
 }
}
