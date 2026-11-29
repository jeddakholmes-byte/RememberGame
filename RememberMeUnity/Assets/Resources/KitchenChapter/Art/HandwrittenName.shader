Shader "RememberMe/Handwritten Name"
{
    Properties
    {
        [PerRendererData] _MainTex ("Painted keepsake", 2D) = "white" {}
        _StrokeMap ("Pen timing and coverage", 2D) = "black" {}
        _Progress ("Ink", Range(0,1)) = 0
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
            sampler2D _MainTex, _StrokeMap;
            float _Progress;
            struct Vertex {float4 vertex:POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR;};
            struct Varying {float4 pos:SV_POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR;};
            Varying vert(Vertex v) {
                Varying o; o.pos=UnityObjectToClipPos(v.vertex); o.uv=v.uv; o.color=v.color; return o;
            }
            half3 adjacentWood(float2 uv,float2 offset)
            {
                // Both sides of the same narrow stroke stay on the box's front panel.
                half3 a=tex2D(_MainTex,uv+offset/800).rgb;
                half3 b=tex2D(_MainTex,uv-offset/800).rgb;
                return a.g>b.g?a:b;
            }
            fixed4 frag(Varying i):SV_Target
            {
                // Ink was traced from the original box, within this sub-rectangle of an 800px study.
                float2 q=(i.uv*800-float2(245,258))/float2(410,152);
                half2 stroke=tex2D(_StrokeMap,saturate(q)).rg;
                half hidden=stroke.g*smoothstep(_Progress-.012,_Progress+.012,stroke.r);
                half3 paint=tex2D(_MainTex,i.uv).rgb;
                half3 wood=.25*(adjacentWood(i.uv,float2(9,2))+adjacentWood(i.uv,float2(1,10))+
                                adjacentWood(i.uv,float2(8,-7))+adjacentWood(i.uv,float2(7,8)));
                hidden*=saturate((wood.g-paint.g-.012)/.048);
                return fixed4(lerp(paint,wood,hidden),1)*i.color;
            }
            ENDCG
        }
    }
}
