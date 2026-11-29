Shader "RememberMe/Baking with Eleanor"
{
    Properties
    {
        [PerRendererData] _MainTex ("Four kitchen paintings", 2D) = "white" {}
        _PressTex ("Grandma's hand and stamp", 2D) = "white" {}
        _Progress ("Time", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex, _PressTex;
            float _Progress;
            struct App { float4 vertex:POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR; };
            struct Vary { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR; };
            Vary vert(App v) { Vary o; o.pos=UnityObjectToClipPos(v.vertex); o.uv=v.uv; o.color=v.color; return o; }
            half3 panel(float2 uv,float2 quadrant)
            {
                return tex2D(_MainTex,(clamp(uv,.002,.998)+quadrant)*.5).rgb;
            }
            // Width of Eleanor's fingers, cuff, handle and brass base, traced down the original painting.
            float2 outline(float2 ends,float t,float first,float last,float left,float right)
            {
                return lerp(ends,float2(left,right),saturate((t-first)/(last-first)));
            }
            float handAlpha(float2 uv)
            {
                float y=(1-uv.y)*640, x=uv.x*640;
                float2 e=float2(447,670);
                e=outline(e,y,0,35,425,670); e=outline(e,y,35,66,382,670);
                e=outline(e,y,66,115,336,670); e=outline(e,y,115,155,311,670);
                e=outline(e,y,155,192,284,669); e=outline(e,y,192,211,283,596);
                e=outline(e,y,211,225,302,527); e=outline(e,y,225,256,309,482);
                e=outline(e,y,256,277,320,456); e=outline(e,y,277,295,334,447);
                e=outline(e,y,295,312,347,433); e=outline(e,y,312,328,365,421);
                e=outline(e,y,328,343,358,418); e=outline(e,y,343,353,330,431);
                e=outline(e,y,353,365,310,444); e=outline(e,y,365,389,301,450);
                e=outline(e,y,389,403,295,449); e=outline(e,y,403,415,299,441);
                e=outline(e,y,415,428,322,420); e=outline(e,y,428,435,354,392);
                return smoothstep(e.x-1,e.x+2,x)*(1-smoothstep(e.y-2,e.y+1,x))*(1-smoothstep(432,437,y))
                       *step(0,uv.y)*step(uv.y,1)*step(0,uv.x)*step(uv.x,1);
            }
            half3 stamping(float2 uv,float t)
            {
                float2 mark=float2(.49,.35);
                uv=(uv-.5)*lerp(.94,.90,smoothstep(0,.28,t))+.5;
                half3 board=panel(uv,float2(0,1));
                float2 around=(uv-mark)/float2(.156,.158);
                float reveal=smoothstep(.137,.160,t);
                half3 dough=panel(uv+float2(-.08,.16),float2(0,1));
                board=lerp(board,dough,(1-reveal)*(1-smoothstep(.85,1.16,length(around))));
                float down=smoothstep(.033,.146,t);
                float lift=smoothstep(.176,.302,t);
                float2 face=mark+float2(.045*(1-down)+.17*lift,.235*(1-down)+.40*lift+.009);
                float2 q=(uv-face)/float2(.84,.84*1.50)+float2(.585,.337);
                float shadow=(1-smoothstep(.35,1,length((uv-(face-float2(.009,.046)))/float2(.119,.045))));
                board*=1-.21*shadow*(.45+.55*down)*(1-lift);
                return lerp(board,tex2D(_PressTex,q).rgb,handAlpha(q));
            }
            half3 baking(float2 uv,float t)
            {
                float toast=smoothstep(.39,.697,t);
                float warmth=sin(toast*3.14159);
                // The tray slides away along the runners; the heat moves the air just above it.
                float into=smoothstep(.275,.40,t),outOf=smoothstep(.664,.765,t);
                uv=(uv-.5)*(.88+.095*into-.070*outOf)+.5;
                uv.y+=.047*(1-into)-.026*outOf;
                uv.x+=.0018*warmth*sin(uv.y*25-t*68);
                float2 dish=float2(.50,.43);
                float2 bakedUV=dish+(uv-dish)/(1+.018*toast);
                half3 raw=panel(uv,float2(1,1));
                half3 gold=panel(bakedUV,float2(0,0));
                return lerp(raw,gold,toast);
            }
            half3 serving(float2 uv,float t)
            {
                float rest=smoothstep(.727,.93,t);
                uv=(uv-.5)*lerp(.90,.985,rest)+.5;
                // A local bend lowers Grace’s fingertips and the biscuit together; the plate stays put.
                float hand=smoothstep(.40,.63,uv.x)*smoothstep(.39,.59,uv.y);
                uv.y-=.061*(1-rest)*hand*(1-smoothstep(.83,1,uv.y));
                return panel(uv,float2(1,0));
            }
            fixed4 frag(Vary i):SV_Target
            {
                float t=_Progress;
                half3 c;
                if(t<.28) c=stamping(i.uv,t);
                else if(t<.345) c=lerp(stamping(i.uv,t),baking(i.uv,t),smoothstep(.28,.345,t));
                else if(t<.712) c=baking(i.uv,t);
                else if(t<.777) c=lerp(baking(i.uv,t),serving(i.uv,t),smoothstep(.712,.777,t));
                else c=serving(i.uv,t);
                return fixed4(c,1)*i.color;
            }
            ENDCG
        }
    }
}
