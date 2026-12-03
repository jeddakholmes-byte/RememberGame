Shader "RememberMe/Fading passages"
{
    Properties
    {
        [PerRendererData] _MainTex ("Dining room painting", 2D) = "white" {}
        _Layout ("Passage cells", 2D) = "black" {}
        _RibbonTrace ("Ribbon memory", 2D) = "black" {}
        _Board ("Grid size", Vector) = (25,20,0,0)
        _Walker ("Feet and light", Vector) = (0,0,0,0)
        _FailWing ("Fading room", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="False" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            sampler2D _MainTex, _Layout, _RibbonTrace;
            float4 _Board,_Walker;
            float _FailWing, _Breath, _Collapse, _Remembering; float4 _Echo;
            struct Vertex {float4 pos:POSITION; float2 uv:TEXCOORD0;};
            struct Pixel {float4 pos:SV_POSITION; float2 uv:TEXCOORD0;};
            Pixel vert(Vertex v){Pixel o;o.pos=UnityObjectToClipPos(v.pos);o.uv=v.uv;return o;}
            float4 cell(float2 c) { return tex2Dlod(_Layout,float4((c+.5)/_Board.xy,0,0)); }
            float cover(float2 p)
            {
                float2 k=floor(p-.5), f=smoothstep(.34,.66,frac(p-.5));
                float top=lerp(cell(k).r,cell(k+float2(1,0)).r,f.x);
                float bottom=lerp(cell(k+float2(0,1)).r,cell(k+1.).r,f.x);
                return lerp(top,bottom,f.y);
            }
            float3 paper(float2 refPixel) { return tex2D(_MainTex,float2(refPixel.x/600.,1.-refPixel.y/450.)).rgb; }
            float mirror(float x) {return abs(frac(x*.5)*2.-1.);}
            float box(float2 uv,float2 lo,float2 hi) {
                return smoothstep(-.008,.008,min(min(uv.x-lo.x,uv.y-lo.y),min(hi.x-uv.x,hi.y-uv.y)));
            }
            fixed4 frag(Pixel i):SV_Target
            {
                float2 p=float2(i.uv.x,1.-i.uv.y)*_Board.xy, k=floor(p), f=frac(p);
                float4 state=cell(k);float marker=floor(state.g*255.+.5);
                float2 d=p-_Walker.xy;float dist=length(d);
                float3 ink=float3(.019,.026,.034);
                #ifndef UNITY_COLORSPACE_GAMMA
                    ink=GammaToLinearSpace(ink);
                #endif
                float pulse=.5+.5*cos(_Time.y*(3.1+_Breath*2.));
                float radius=2.24+_Remembering*.67-.46*_Walker.z-_Breath*(.63+.19*pulse);
                float breakUp=frac(sin(dot(k,float2(12.9898,78.233)))*43758.5453);
                if(_Collapse>.02 && breakUp<(_Collapse*.88))return float4(ink,1);
                if(dist>radius)return float4(ink,1);
                float sight=1.;
                [unroll]for(int n=1;n<=10;n++){
                    float2 raySample=_Walker.xy+d*(n/11.);
                    if(any(floor(raySample)!=k))sight=min(sight,cover(raySample));
                }
                if(_Remembering>.5 && state.r<.5)sight=lerp(sight,1.,.84);
                float2 pattern=float2(mirror(p.x*.83),mirror(p.y*.71));
                float3 color=paper(float2(88.,174.)+pattern*float2(94.,143.));
                if(state.r<.5){
                    float north=cell(k+float2(0,-1)).r,south=cell(k+float2(0,1)).r;
                    float west=cell(k+float2(-1,0)).r,east=cell(k+float2(1,0)).r;
                    color=ink;
                    if(south>.5 && f.y>.37)color=paper(float2(410.+mirror(p.x*.8)*107.,lerp(37.,134.,saturate((f.y-.37)/.63))))*.83;
                    if(north>.5 && f.y<.18)color=paper(float2(390.+pattern.x*120.,lerp(347.,374.,f.y/.18)))*.74;
                    if(west>.5 && f.x<.13)color=paper(float2(lerp(519.,540.,f.x/.13),125.+pattern.y*165.))*.72;
                    if(east>.5 && f.x>.87)color=paper(float2(lerp(54.,77.,(f.x-.87)/.13),125.+pattern.y*165.))*.75;
                }
                else {
                    float shade=1.;
                    if(cell(k+float2(0,-1)).r<.5)shade*=.68+.32*smoothstep(0.,.27,f.y);
                    if(cell(k+float2(-1,0)).r<.5)shade*=.82+.18*smoothstep(0.,.14,f.x);
                    color*=shade;
                    if(marker==1.||marker==4.||(marker>=6.&&_Remembering<.5)){
                        float2 lo=float2(.15,.22),hi=float2(.85,.78);
                        float3 textile=paper(lerp(float2(193,169),float2(403,293),saturate((f-lo)/(hi-lo))));
                        color=lerp(color,textile,box(f,lo,hi)*.91);
                    }
                    if(marker==2.){
                        float2 lo=float2(.14,.23), hi=float2(.86,.77);
                        float2 uv=saturate((f-lo)/(hi-lo));
                        float3 trace=tex2D(_RibbonTrace,float2(uv.x,1.-uv.y)).rgb;
                        color=lerp(color,trace,box(f,lo,hi));
                    }
                    if(marker==3.)color=lerp(color,paper(lerp(float2(403,52),float2(468,101),saturate((f-float2(.23,.28))/float2(.54,.42)))),box(f,float2(.23,.28),float2(.77,.70)));
                    if(_Remembering>.5&&marker>=8.){
                        float2 lo=float2(.28,.29), hi=float2(.72,.71);
                        float2 sheet=saturate((f-lo)/(hi-lo));
                        float gleam=exp(-8.*length(f-.5));
                        float3 trace=paper(lerp(float2(403,52),float2(468,101),sheet));
                        color=lerp(color,trace*float3(.89,1.03,1.10),box(f,lo,hi));
                        color+=float3(.22,.38,.44)*gleam;
                    }
                    if(marker==5.){
                        color=lerp(color,paper(lerp(float2(269,23),float2(327,135),saturate((f-float2(.18,.06))/float2(.64,.8)))),box(f,float2(.18,.06),float2(.82,.86)));
                        color+=float3(.72,.43,.13)*exp(-length((f-float2(.5,.85))*float2(2.8,12.))*3.);
                    }
                }
                float lamp=1.-smoothstep(.57,radius,dist);
                float warm=1.-smoothstep(.24,1.85,dist);
                float fail=(_FailWing>.5 && abs(state.b*255.-_FailWing)<.5)?_Walker.w:0.;
                color*=lerp(float3(.65,.71,.79),float3(1.20,1.08,.91),warm);
                float glint=exp(-7.*length((p-_Echo.xy)*float2(1.,1.5)));
                color+=float3(.72,.48,.16)*glint*smoothstep(.38,1.,_Echo.z)*(.68+.32*sin(_Time.y*2.4))*state.r;
                color*=1.-.53*fail;
                color=lerp(color,color*float3(.55,.65,.85),_Breath*(.36+.24*pulse));
                return float4(lerp(ink,color,lamp*sight*(1.-.22*_Walker.z)),1);
            }
            ENDCG
        }
    }
}
