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
        [HideInInspector] _HouseWeather ("Story weather", Vector) = (0,0,0,0)
        [HideInInspector] _WindowLayout ("Window painting layout", Float) = -1
        [HideInInspector] _WeatherView ("Painted rainy view", 2D) = "gray" {}
        [HideInInspector] _SunnyView ("Painted dream daylight", 2D) = "gray" {}
        [HideInInspector] _DreamDay ("Dream daylight active", Float) = 0
        [HideInInspector] _StormRoom ("Same room in storm light", 2D) = "black" {}
        [HideInInspector] _IndependentRoom ("Independent room furniture", Float) = 0
        [HideInInspector] _StormBlend ("Storm painting crossfade", Float) = 0
        [HideInInspector] _InnerWallDay ("Repaired inner wall daylight", 2D) = "gray" {}
        [HideInInspector] _InnerWallNight ("Repaired inner wall night", 2D) = "gray" {}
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
            sampler2D _WeatherView;
            sampler2D _SunnyView;
            float _DreamDay;
            sampler2D _StormRoom;
            float _StormBlend, _IndependentRoom;
            sampler2D _InnerWallDay, _InnerWallNight;
            float _WindowLayout;
            float4 _Sealed;
            float _Decay;
            float _Path;
            float _ClockTime;
            float _ClockMissing;
            float _DoorFlicker;
            float _LiftedGlass;
            struct Vertex { float4 pos:POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR; };
            struct Pixel { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR; };
            Pixel vert(Vertex input)
            {
                Pixel output;
                output.pos = UnityObjectToClipPos(input.pos);
                output.uv = input.uv;
                output.color = input.color;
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
                if(_IndependentRoom > .5)return color;
                float2 slippers = p - float2(531, 720);
                float oldPair = 1 - smoothstep(.82, 1, length(slippers / float2(43, 34)));
                color = lerp(color, artColor(p - float2(90, 0)), oldPair);
                float2 smallPair = ((p - float2(523, 720)) / .54);
                float newPair = 1 - smoothstep(.71, .95, length(smallPair / float2(43, 34)));
                return lerp(color, artColor(float2(531, 720) + smallPair), newPair);
            }
            float glassRect(float2 p, float4 bounds)
            {
                float2 nearEdge = smoothstep(bounds.xy, bounds.xy + 1.4, p);
                float2 farEdge = 1 - smoothstep(bounds.zw - 1.4, bounds.zw, p);
                return nearEdge.x * nearEdge.y * farEdge.x * farEdge.y;
            }
            float glassGrid(float2 p, float4 bounds, float2 panes)
            {
                float2 cell = frac((p - bounds.xy) / (bounds.zw - bounds.xy) * panes);
                float2 edge = smoothstep(.045, .09, min(cell, 1 - cell));
                return glassRect(p, bounds) * edge.x * edge.y;
            }
            float roomGlass(float2 p)
            {
                float mask = 0;
                if (_WindowLayout == 0)
                    mask = max(glassGrid(p,float4(260,130,375,211),float2(2,2)),
                        glassGrid(p,float4(1105,130,1212,211),float2(2,2)));
                else if (_WindowLayout == 1)
                    mask = glassGrid(float2(p.x,p.y-(p.x-28)*.24),float4(28,62,158,139),float2(4,1));
                else if (_WindowLayout == 2)
                {
                    float open = saturate((p.y - 130) / 120);
                    float curtain = smoothstep(lerp(815,774,open),lerp(818,777,open),p.x) *
                        (1-smoothstep(lerp(939,977,open),lerp(942,980,open),p.x));
                    mask = glassGrid(p,float4(748,130,1010,250),float2(4,3)) * curtain;
                }
                else if (_WindowLayout == 3)
                    mask = max(glassGrid(p,float4(263,120,354,195),float2(2,2)),
                        glassGrid(p,float4(1052,120,1145,195),float2(2,2)));
                else if (_WindowLayout == 5)
                {
                    float leftX = saturate((p.x-191)/53);
                    float rightX = saturate((p.x-479)/54);
                    float leftY = (p.y-lerp(183,158,leftX))/lerp(161,148,leftX);
                    float rightY = (p.y-lerp(158,186,rightX))/lerp(148,157,rightX);
                    float left = glassGrid(100*float2(leftX,leftY),float4(0,0,100,100),float2(2,3));
                    float right = glassGrid(100*float2(rightX,rightY),float4(0,0,100,100),float2(2,3));
                    mask = max(glassGrid(p,float4(276,143,440,298),float2(4,3)),max(left,right));
                }
                else if (_WindowLayout == 7)
                {
                    float open = saturate((p.y-107)/212);
                    float curtain = smoothstep(lerp(256,215,open),lerp(259,218,open),p.x) *
                        (1-smoothstep(lerp(335,374,open),lerp(338,377,open),p.x));
                    mask = glassGrid(p,float4(214,107,382,319),float2(4,4)) * curtain;
                }
                else if (_WindowLayout == 8)
                {
                    // The independent foyer painting has its own measured glass bounds.
                    // Scaling the old doorway around its center shifted rain onto the wall
                    // and left half of the actual panes uncovered.
                    if(_IndependentRoom>.5)
                        mask = max(max(glassRect(p,float4(432,135,457,273)),glassRect(p,float4(656,135,682,273))),
                            max(glassRect(p,float4(494,135,551,235)),glassRect(p,float4(563,135,617,235))));
                    else mask = max(max(glassRect(p,float4(357,45,391,241)),glassRect(p,float4(710,45,745,241))),
                        max(glassRect(p,float4(456,45,540,191)),glassRect(p,float4(560,45,644,191))));
                }
                else if (_WindowLayout == 9)
                {
                    float open = saturate((p.y-129)/126);
                    float curtain = smoothstep(lerp(811,774,open),lerp(814,777,open),p.x) *
                        (1-smoothstep(lerp(939,975,open),lerp(942,978,open),p.x));
                    mask = glassGrid(p,float4(748,129,1010,255),float2(4,3)) * curtain;
                }
                else if (_WindowLayout == 10)
                    mask = glassRect(p,float4(48,110,1400,1050));
                else if (_WindowLayout == 11)
                    mask = max(1-smoothstep(116,180,p.x),1-smoothstep(95,125,p.y));
                else if (_WindowLayout == 12)
                    mask = glassGrid(p,float4(315,122,462,229),float2(2,2));
                return mask;
            }
            float3 storyWeather(float3 color, float2 p)
            {
                bool rainyPainting = _WindowLayout == 1 || _WindowLayout == 3 || _WindowLayout == 5 ||
                    _WindowLayout == 7 || _WindowLayout == 8 || _WindowLayout == 12;
                float clear = rainyPainting ? _DreamDay * (1 - _HouseWeather.x) : 0;
                float glass = roomGlass(p) * saturate(_HouseWeather.x + clear);
                if (glass <= .001) return color;
                // Reuse a pane of the existing rainy bedroom painting, preserving its watercolor grain.
                float2 view = float2(264,122) + (.5+.5*sin(p/float2(109,143))) * float2(36,29);
                float3 outside = tex2D(_WeatherView,float2(view.x/1448,1-view.y/1086)).rgb;
                outside *= lerp(float3(.80,.91,1.03),float3(.24,.36,.56),_HouseWeather.y);
                // Night paintings already contain the correct exterior. Keep its trees,
                // clouds and glass texture instead of replacing it with a tiny blue swatch.
                if (_HouseWeather.y>.5 || (_IndependentRoom>.5 &&
                    (_StormBlend>.5 || (_WindowLayout==8 && _HouseWeather.x>.5))))
                    outside = color * float3(.88,.94,1.0);
                if (clear > 0)
                {
                    float2 sunnyView = float2(259,230) + (.5+.5*sin(p/float2(127,163))) * float2(31,45);
                    float3 sunny = tex2D(_SunnyView,float2(sunnyView.x/1448,1-sunnyView.y/1086)).rgb;
                    outside = lerp(sunny,outside,_HouseWeather.x);
                }
                if (_WindowLayout == 10 || _WindowLayout == 11) outside = color * float3(.76,.86,.97);
                // Pixel Y grows downwards. Subtract time so rain follows gravity.
                // A per-column phase avoids the old synchronized rising lattice.
                float column = floor((p.x + p.y * .10) / 17);
                float seed = frac(sin(column * 7.1) * 413.7);
                float slide = p.y - _Time.y * (145 + 65 * seed) + seed * 97;
                float streak = (1-smoothstep(.35,1.1,abs(frac((p.x+p.y*.10)/17)*17-8.5))) *
                    (1-smoothstep(2,12,abs(frac(slide/97)*97-48.5)));
                outside += streak * lerp(.09,.045,_HouseWeather.y) * _HouseWeather.x;
                return lerp(color,outside,glass * .94);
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
                float3 storm = tex2D(_StormRoom,saturate(uv)).rgb;
                if (room == 5 && _IndependentRoom < .5)
                {
                    // The night source includes an office desk; this room already has the actual
                    // biscuit desk as a separate prop. Extend neighboring unoccupied wall and boards.
                    float oldDesk = smoothstep(820,837,artPixel.x) * (1-smoothstep(1194,1210,artPixel.x));
                    oldDesk *= smoothstep(274,294,artPixel.y) * (1-smoothstep(658,678,artPixel.y));
                    float2 bareBoards = float2((540+(artPixel.x-820)*.64)/1448,uv.y);
                    storm = lerp(storm,tex2D(_StormRoom,bareBoards).rgb,oldDesk);
                }
                color.rgb = lerp(color.rgb,storm,_StormBlend);
                if (_WindowLayout == 7)
                {
                    // Clear the old pictures behind the new doorway with adjacent matching plaster.
                    float wall = smoothstep(883,900,artPixel.x)*(1-smoothstep(1350,1375,artPixel.x));
                    wall *= smoothstep(27,42,artPixel.y)*(1-smoothstep(313,327,artPixel.y));
                    float3 repaired = lerp(tex2D(_InnerWallDay,uv).rgb,tex2D(_InnerWallNight,uv).rgb,
                        max(_StormBlend,_HouseWeather.y));
                    color.rgb = lerp(color.rgb,repaired,wall);
                }
                if (room == -2)
                {
                    // The night hallway painting contains a baked amber leak at a closed door.
                    // Reuse the neighboring unlit boards, preserving the same floor perspective.
                    float mask = smoothstep(333, 365, artPixel.x) * (1 - smoothstep(457, 488, artPixel.x));
                    mask *= smoothstep(395, 413, artPixel.y) * (1 - smoothstep(540, 590, artPixel.y));
                    color.rgb = lerp(color.rgb, artColor(artPixel + float2(185, 0)), mask);
                }
                else if (room == 0) color.rgb = kitchenChanges(color.rgb, artPixel);
                else if (room == 2 && _IndependentRoom < .5) color.rgb = parlorChanges(color.rgb, artPixel);
                else if (room == 3) color.rgb = bedroomChanges(color.rgb, artPixel);
                if (_WindowLayout == 10 && _DreamDay > .5 && _HouseWeather.x < 1)
                {
                    // The courtyard source has thin bright falling drops painted over wet stones.
                    // Only isolated bright vertical strokes are repaired; the surrounding watercolor
                    // is left untouched, including puddles from the earlier shower.
                    float3 left = tex2D(_MainTex,uv-float2(2.5/1448,0)).rgb;
                    float3 right = tex2D(_MainTex,uv+float2(2.5/1448,0)).rgb;
                    float3 above = tex2D(_MainTex,uv+float2(0,3.0/1086)).rgb;
                    float3 below = tex2D(_MainTex,uv-float2(0,3.0/1086)).rgb;
                    float3 lumaWeights = float3(.26,.56,.18);
                    float vertical = min(dot(color.rgb,lumaWeights),min(dot(above,lumaWeights),dot(below,lumaWeights)));
                    float neighbors = max(dot(left,lumaWeights),dot(right,lumaWeights));
                    float fallingDrop = smoothstep(.018,.045,vertical-neighbors);
                    color.rgb = lerp(color.rgb,(left+right)*.5,fallingDrop*(1-_HouseWeather.x));
                }
                color.rgb = storyWeather(color.rgb, artPixel);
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
                return color * input.color;
            }
            ENDCG
        }
    }
}
