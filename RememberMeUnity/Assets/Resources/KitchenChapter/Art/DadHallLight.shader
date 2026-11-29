Shader "RememberMe/Dad in the hallway"
{
    Properties
    {
        [PerRendererData] _MainTex ("Father's painted poses", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [HideInInspector] _RendererColor ("Renderer Color", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        _Tension ("Corridor light", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="False" }
        Cull Off Lighting Off ZWrite Off
        Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment FatherPaint
            #include "UnitySprites.cginc"
            half _Tension;

            fixed4 FatherPaint(v2f input) : SV_Target
            {
                fixed4 paint = SampleSpriteTexture(input.texcoord) * input.color;
                half3 ink = paint.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                    ink = LinearToGammaSpace(ink);
                #endif
                // Light is fixed to each of the nine poses in each of the three rows.
                half2 pose = frac(input.texcoord * half2(9, 3));
                half sideLight = smoothstep(.30, .68, pose.x + .12 * (pose.y - .6));
                half value = dot(ink, half3(.30, .59, .11));
                half highlight = smoothstep(.44, .83, value);
                half3 cool = lerp(value.xxx, ink, .68) * half3(.63, .66, .78);
                half3 lit = ink * half3(.96, .88, .84);
                half3 stressed = lerp(cool, lit, .18 + .48 * sideLight + .26 * highlight);
                ink = lerp(ink, stressed, _Tension);
                #ifndef UNITY_COLORSPACE_GAMMA
                    ink = GammaToLinearSpace(ink);
                #endif
                return fixed4(ink * paint.a, paint.a);
            }
            ENDCG
        }
    }
}
