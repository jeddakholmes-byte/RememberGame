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
        [HideInInspector] _GlazedDoor ("Weather through door glass", Float) = 0
        [HideInInspector] _SunnyView ("Painted daylight", 2D) = "gray" {}
        [HideInInspector] _WeatherView ("Painted rain", 2D) = "gray" {}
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
            float _GlazedDoor;
            sampler2D _SunnyView, _WeatherView;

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
                // Physical props render at the same transform used by their colliders.
                float3 draw = world;
                output.vertex = UnityWorldToClipPos(draw);
                output.color = input.color * _Color * _RendererColor;
                output.texcoord = input.texcoord;
                output.room = float4(HouseRoomUV(draw.xy), HouseRoomUV(world.xy));
                return output;
            }

            fixed4 frag(PaintPixel input) : SV_Target
            {
                fixed4 color = SampleSpriteTexture(input.texcoord) * input.color;
                if (_GlazedDoor > .5)
                {
                    float2 p = float2(input.texcoord.x*1774,(1-input.texcoord.y)*877);
                    float glass = smoothstep(250,253,p.x)*(1-smoothstep(501,504,p.x));
                    glass *= smoothstep(103,106,p.y)*(1-smoothstep(407,410,p.y));
                    glass *= p.y>205 ? 1 : 1-smoothstep(125,129,length(p-float2(376,232)));
                    float mullion = min(abs(p.x-335),abs(p.x-420));
                    if(p.y>208) glass *= smoothstep(3,6,mullion);
                    else
                    {
                        glass *= smoothstep(3,6,abs(p.x-376));
                        glass *= smoothstep(3,6,abs(abs(p.x-376)-(205-p.y)));
                    }
                    glass *= smoothstep(3,6,min(abs(p.y-205),abs(p.y-308)));
                    float2 sunnyUV = float2(259+31*frac(p.x/127),230+45*frac(p.y/163));
                    float2 rainyUV = float2(264+36*frac(p.x/109),122+29*frac(p.y/143));
                    float3 sunny=tex2D(_SunnyView,float2(sunnyUV.x/1448,1-sunnyUV.y/1086)).rgb;
                    float3 rainy=tex2D(_WeatherView,float2(rainyUV.x/1448,1-rainyUV.y/1086)).rgb*float3(.80,.91,1.03);
                    color.rgb=lerp(color.rgb,lerp(sunny,rainy,_HouseWeather.x)*input.color.rgb,glass);
                }
                float split;
                HouseSourceUV(input.room.xy, split);
                color.rgb = HouseGrade(color.rgb * (1 - split), input.room.xy) * color.a;
                return color;
            }
            ENDCG
        }
    }
}
