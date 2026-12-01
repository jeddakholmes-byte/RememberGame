Shader "RememberMe/House Prop"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [HideInInspector] _RendererColor ("Renderer Color", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
        [PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
        [HideInInspector] _HouseDark ("Maze light", Vector) = (0,0,0,0)
        [HideInInspector] _HouseMood ("Room state", Vector) = (0,0,0,0)
        [HideInInspector] _HouseWeather ("Story weather", Vector) = (0,0,0,0)
        [HideInInspector] _HouseCoordinates ("Room coordinates", Vector) = (1,1,0,0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
        Cull Off Lighting Off ZWrite Off
        Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_instancing
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
            #include "UnitySprites.cginc"
            #include "HousePaint.cginc"

            struct PaintPixel
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 room : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            PaintPixel vert(appdata_t input)
            {
                PaintPixel output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                float3 world = mul(unity_ObjectToWorld, UnityFlipSprite(input.vertex.xyz, _Flip)).xyz;
                float3 draw = HouseDrawWorld(world);
                output.vertex = UnityWorldToClipPos(draw);
                output.color = input.color * _Color * _RendererColor;
                output.texcoord = input.texcoord;
                output.room = float4(HouseRoomUV(draw.xy), HouseRoomUV(world.xy));
                return output;
            }

            fixed4 frag(PaintPixel input) : SV_Target
            {
                fixed4 color = SampleSpriteTexture(input.texcoord) * input.color;
                float split;
                HouseSourceUV(input.room.xy, split);
                color.rgb = HouseGrade(color.rgb * (1 - split), input.room.xy) * color.a;
                return color;
            }
            ENDCG
        }
    }
}
