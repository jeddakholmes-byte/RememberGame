#ifndef REMEMBER_ME_HOUSE_PAINT
#define REMEMBER_ME_HOUSE_PAINT

float4 _HouseDark; // Grace's painting coordinates, maze active, lantern active
float4 _HouseMood; // Room index, failure active, alarm
float4 _HouseCoordinates; // Scale and offset from world XY to room UV
float4 _HouseWeather; // Rain, night, room dimming, easing epilogue

float2 HouseRoomUV(float2 world)
{
    return world * _HouseCoordinates.xy + _HouseCoordinates.zw;
}

float2 HouseSourceUV(float2 uv, out float split)
{
    split = 0;
    if (_HouseMood.y < .001) return uv;
    float2 original = uv;

    // The distortion falls away at Grace's feet and the doorway.
    float wall = smoothstep(.08, .55, uv.y);
    // The floor and the wall/floor junction are physical geometry. Distort only the
    // upper wallpaper, leaving room edges, doorway feet and furniture contacts fixed.
    float back = _HouseMood.x == 3 ? 206 : _HouseMood.x == 2 ? 225 :
        _HouseMood.x == 9 ? 246 : _HouseMood.x == 7 ? 383 :
        _HouseMood.x == 10 ? 387 : _HouseMood.x == 11 ? 310 :
        _HouseMood.x == 12 ? 293 : 330;
    wall *= smoothstep(1-back/864+.04,1-back/864+.13,uv.y);
    float t = _Time.y;
    if (_HouseMood.x == 5 || _HouseMood.x == 8)
    {
        float strip = floor(uv.x * 9);
        float slip = .5 + .5 * sin(t * 1.65 + strip * 2.3);
        uv.y += wall * .058 * slip;
        split = (1 - smoothstep(.004, .032, frac(uv.x * 9))) * slip * wall * .65;
    }
    else if (_HouseMood.x == 10)
    {
        uv.x += wall * (uv.x - .5) * (.12 + .06 * sin(t * 1.8));
        uv.y += .028 * wall * cos(uv.x * 13 - t);
    }
    else if (_HouseMood.x == 3)
    {
        uv.x += .036 * wall * sin(uv.y * 12 - t * 2.1);
    }
    else
    {
        uv.x += wall * .016 * sin(uv.y * 26 + t * 2.6);
        uv.y += wall * .010 * sin(uv.x * 19 - t * 1.5);
    }
    split *= _HouseMood.y;
    return lerp(original, uv, _HouseMood.y);
}

float3 HouseDrawWorld(float3 world)
{
    if (_HouseMood.y < .001) return world;

    // The backdrop pulls from the source painting; sprites move to where it reads those pixels.
    float2 source = HouseRoomUV(world.xy);
    float2 draw = source;
    float split;
    [unroll] for (int step = 0; step < 3; step++)
        draw += source - HouseSourceUV(draw, split);
    world.xy += (draw - source) / _HouseCoordinates.xy;
    return world;
}

float3 HouseGrade(float3 color, float2 roomUV)
{
    float daylight = 1 - _HouseWeather.y;
    float lumaWeather = dot(color, float3(.26, .56, .18));
    // Remove baked golden sunbeams along with the sky. Keep the watercolor's value and grain.
    float3 cloudy = lerp(color, lumaWeather * float3(.80, .91, 1.06), .57 * daylight);
    color = lerp(color, cloudy * .77, _HouseWeather.z);
    // The floor and furniture share room coordinates. A thin pool of window
    // light follows the painted window position, never an individual sprite.
    float2 fromCentre = (roomUV - float2(.5,.54)) * float2(1.23,1);
    float corner = smoothstep(.15,.57,dot(fromCentre,fromCentre));
    color *= 1 - corner * lerp(.115,.19,_HouseWeather.x);
    float outside = (_HouseMood.x == 10 || _HouseMood.x == 11) ? 1.0 : 0.0;
    float glassX = _HouseMood.x == 1 || _HouseMood.x == -2 ? .085 :
        _HouseMood.x == 2 || _HouseMood.x == 9 ? .61 :
        _HouseMood.x == 5 || _HouseMood.x == 7 || _HouseMood.x == 12 ? .24 : .485;
    float drop = saturate(.84-roomUV.y);
    float along = roomUV.x - glassX - (glassX < .5 ? .34 : -.29)*drop;
    if (_HouseMood.x == 0 || _HouseMood.x == 3)
        along = abs(roomUV.x-.5) - (.27-.20*drop);
    float shaft = (1 - smoothstep(.015,.15+.20*drop,abs(along))) *
        smoothstep(.08,.55,roomUV.y) * (1-smoothstep(.82,1.,roomUV.y));
    float cloud = .90+.10*sin(_Time.y*.47+roomUV.x*3.);
    float3 skylight = lerp(float3(.083,.061,.024),float3(.018,.048,.096),max(_HouseWeather.x,_HouseWeather.y));
    color += skylight * shaft * cloud * (1-outside) * (.24 + .6*color);
    if (_HouseMood.w > .5)
    {
        float lamp = smoothstep(.46, .92, roomUV.x) * lerp(.67, 1, roomUV.y);
        float guide = _HouseDark.w * (1 - smoothstep(.08, .26, length(roomUV - _HouseDark.xy)));
        return color * lerp(float3(.64, .73, .88), float3(.95, .86, .75), max(lamp, guide));
    }
    if (_HouseDark.z < .5) return color;

    float d = length((roomUV - _HouseDark.xy) * float2(1.33, 1));
    float halo = 1 - smoothstep(.10 + .12 * _HouseDark.w, .34 + .18 * _HouseDark.w, d);
    float luma = dot(color, float3(.26, .56, .18));
    float3 moon = lerp(color, luma * float3(.66, .80, .94), .68);
    float3 bruise = luma * float3(1.21, .38, .36);
    return lerp(moon, bruise, _HouseMood.z) * lerp(.022, .92, halo);
}

#endif
