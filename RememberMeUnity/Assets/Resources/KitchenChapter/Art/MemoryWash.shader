Shader "RememberMe/Memory Wash"
{
    Properties
    {
        [PerRendererData] _MainTex ("Room illustration", 2D) = "white" {}
        _Decay ("Memory loss", Range(0, 1)) = 0
        _Path ("Warm path", Range(0, 1)) = 0
        _ClockTime ("Clock time", Float) = 0
        _ClockMissing ("Hide minute hand", Float) = 0
        _DoorFlicker ("Fading threshold", Range(0, 1)) = 0
        [HideInInspector] _LiftedGlass ("Glass in Grace’s hands", Float) = 0
        [HideInInspector] _HouseDark ("Maze light", Vector) = (0,0,0,0)
        [HideInInspector] _HouseMood ("Room state", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="False" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "HousePaint.cginc"
            sampler2D _MainTex;
            float4 _Sealed;
            float _Decay;
            float _Path;
            float _ClockTime;
            float _ClockMissing;
            float _DoorFlicker;
            float _LiftedGlass;
            struct Vertex { float4 pos:POSITION; float2 uv:TEXCOORD0; };
            struct Pixel { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
            Pixel vert(Vertex input)
            {
                Pixel output;
                output.pos = UnityObjectToClipPos(input.pos);
                output.uv = input.uv;
                return output;
            }
            float wash(float2 uv)
            {
                float grain = frac(sin(dot(floor(uv * float2(365,277)), float2(12.9898,78.233))) * 43758.5453);
                float edge = max(abs(uv.x - .5) * 2, abs(uv.y - .5) * 1.36);
                float ripples = .055 * sin(uv.y * 91 + uv.x * 31) + .045 * sin(uv.x * 151 - uv.y * 33);
                float loss = smoothstep(.85 - _Decay * .66, 1.03 - _Decay * .54, edge + ripples + (grain - .5) * .17);
                float central = 1 - smoothstep(.035,.13,abs(uv.x - .5));
                return saturate(loss * _Decay + _Decay * .19) * (1 - central * _Path * .82);
            }
            // Painting corrections operate in pixels of the Kitchen and Parlor source illustrations.
            float3 artColor(float2 pixel)
            {
                return tex2D(_MainTex, float2(pixel.x / 1448, 1 - pixel.y / 1086)).rgb;
            }
            float clockHand(float2 p, float2 tip, float width)
            {
                float2 projected = tip * saturate(dot(p, tip) / dot(tip, tip));
                return 1 - smoothstep(width, width + .8, length(p - projected));
            }
            float3 kitchenChanges(float3 color, float2 p)
            {
                float2 face = p - float2(838, 144);
                float distance = length(face);
                if (distance < 19)
                {
                    float faceLight = saturate((face.x - face.y + 17) / 34);
                    float3 paper = lerp(artColor(float2(836, 157)), artColor(float2(842, 151)), faceLight);
                    color = lerp(paper, color, smoothstep(16, 19, distance));
                    float angle = _ClockTime * .22 + 1.04;
                    float2 minute = 14 * float2(sin(angle), -cos(angle));
                    float hourMask = clockHand(face, float2(-8, -6.4), 1);
                    float minuteMask = clockHand(face, minute, .72) * (1 - _ClockMissing);
                    color = lerp(color, artColor(float2(819, 182)), max(hourMask, minuteMask));
                }
                if (_DoorFlicker > .001)
                {
                    float threshold = smoothstep(653, 662, p.x) * (1 - smoothstep(783, 794, p.x));
                    threshold *= smoothstep(841, 864, p.y);
                    color = lerp(color, artColor(float2(610, 955)), threshold * _DoorFlicker);
                }
                return color;
            }
            float3 parlorChanges(float3 color, float2 p)
            {
                float2 table = (p - float2(977, 366)) / float2(43, 24);
                float mask = 1 - smoothstep(.94, 1.05, length(table));
                if (mask <= 0) return color;
                float3 mid = artColor(float2(1019, 367));
                float3 tone = lerp(mid * .78, artColor(float2(980, 340)), saturate(.68 - table.y * .3));
                float grain = sin(p.x * .26 + sin(p.y * .11) + sin(p.x * .37) * .65);
                return lerp(color, tone * (1 + grain * .032), mask);
            }
            float3 bedroomChanges(float3 color, float2 p)
            {
                // Extend the same painted plaster, dado and boards across the unused opening.
                float mask = smoothstep(670, 684, p.x) * (1 - smoothstep(759, 773, p.x));
                mask *= smoothstep(130, 143, p.y) * (1 - smoothstep(261, 279, p.y));
                color = lerp(color, artColor(p - float2(128, 0)), mask);
                float2 slippers = p - float2(531, 720);
                float oldPair = 1 - smoothstep(.82, 1, length(slippers / float2(43, 34)));
                color = lerp(color, artColor(p - float2(90, 0)), oldPair);
                float2 smallPair = ((p - float2(523, 720)) / .54);
                float newPair = 1 - smoothstep(.71, .95, length(smallPair / float2(43, 34)));
                return lerp(color, artColor(float2(531, 720) + smallPair), newPair);
            }
            fixed4 frag(Pixel input):SV_Target
            {
                float2 uv=input.uv;
                float room = _HouseMood.x;
                // Once a false room is abandoned, its painted entrance disappears as well.
                if(_HouseDark.z>.5){
                    if(room == 1 && uv.y>.619 && uv.y<.885){
                        if(_Sealed.x>.5 && uv.x>.217 && uv.x<.327)uv.x=.083+frac(uv.x*4)*.09;
                        if(_Sealed.y>.5 && uv.x>.439 && uv.x<.557)uv.x=.813+frac(uv.x*4)*.09;
                    }
                    if(room == 2 && _Sealed.z>.5 && uv.x>.146 && uv.x<.231 && uv.y>.737 && uv.y<.901)
                        uv.x+=.205;
                    if(room == 9 && _Sealed.w>.5 && uv.x>.073 && uv.x<.112 && uv.y>.524 && uv.y<.699)
                        uv.y=.36+frac(uv.y*9)*.08;
                }
                float split;
                uv = HouseSourceUV(uv, split);
                fixed4 color = tex2D(_MainTex,saturate(uv));
                float2 artPixel = float2(uv.x, 1 - uv.y) * float2(1448, 1086);
                if (room == -2)
                {
                    // The night hallway painting contains a baked amber leak at a closed door.
                    // Reuse the neighboring unlit boards, preserving the same floor perspective.
                    float mask = smoothstep(333, 365, artPixel.x) * (1 - smoothstep(457, 488, artPixel.x));
                    mask *= smoothstep(395, 413, artPixel.y) * (1 - smoothstep(540, 590, artPixel.y));
                    color.rgb = lerp(color.rgb, artColor(artPixel + float2(185, 0)), mask);
                }
                else if (room == 0) color.rgb = kitchenChanges(color.rgb, artPixel);
                else if (room == 2) color.rgb = parlorChanges(color.rgb, artPixel);
                else if (room == 3) color.rgb = bedroomChanges(color.rgb, artPixel);
                if (_LiftedGlass > 0)
                {
                    float2 p = artPixel;
                    float mask = smoothstep(1192, 1198, p.x) * (1 - smoothstep(1227, 1236, p.x));
                    mask *= smoothstep(248, 254, p.y) * (1 - smoothstep(297, 305, p.y));
                    color.rgb = lerp(color.rgb, artColor(float2(1226 + (p.x - 1192) * .47, p.y)), mask * _LiftedGlass);
                }
                color.rgb *= 1 - split;
                if (room == 4 && _DoorFlicker > 0)
                {
                    float u = input.uv.x - lerp(-.19, 1.19, 1 - _DoorFlicker);
                    float2 head = float2(u * 1.8, input.uv.y - .63);
                    float crown = 1 - smoothstep(.044, .09, length(head));
                    float body = (1 - smoothstep(.065, .16, abs(u))) * smoothstep(.68, .46, input.uv.y);
                    color.rgb *= 1 - .51 * max(crown, body);
                }
                float loss = wash(input.uv);
                if (_Decay > .5 && loss > .16)
                {
                    float2 blur = float2(.0014, .0018) * _Decay;
                    float3 surround = .25 * (tex2D(_MainTex, uv + float2(blur.x, 0)).rgb +
                        tex2D(_MainTex, uv - float2(blur.x, 0)).rgb +
                        tex2D(_MainTex, uv + float2(0, blur.y)).rgb +
                        tex2D(_MainTex, uv - float2(0, blur.y)).rgb);
                    color.rgb = lerp(color.rgb, surround, loss * .25);
                }
                float gray = dot(color.rgb,float3(.2126,.7152,.0722));
                float3 cold = lerp(float3(.046,.055,.075),gray * float3(.54,.64,.77),.72);
                color.rgb = lerp(color.rgb,cold,loss);
                color.rgb = HouseGrade(color.rgb, input.uv);
                return color;
            }
            ENDCG
        }
    }
}
