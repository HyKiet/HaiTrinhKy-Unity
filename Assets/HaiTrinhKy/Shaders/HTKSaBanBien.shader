// Mặt biển sa bàn, chuyển từ bản web (scenes3d/diorama/Sea.tsx): dải màu theo độ sâu, vân giấy dó, nước chia mảng,
// hoa gió, bọt sóng giấy cắt ba lớp, dải vùng biển sáng dần. Trục x của web ngược với Unity nên đổi dấu ở đây.
Shader "HTK/SaBanBien"
{
    Properties
    {
        [NoScaleOffset] _Field("Trường khoảng cách (R đất, G bờ, B rạn, A đầm)", 2D) = "white" {}
        [NoScaleOffset] _Day("Đáy biển (R độ sâu, G sáng tối sườn dốc, B rạn)", 2D) = "white" {}
        [NoScaleOffset] _Paper("Giấy dó", 2D) = "gray" {}
        _Shallow("Nông", Color) = (0.50,0.89,0.80,1)
        _Mid("Vừa", Color) = (0.09,0.53,0.67,1)
        _Deep("Sâu", Color) = (0.06,0.22,0.38,1)
        _Foam("Bọt", Color) = (0.957,0.945,0.902,1)
        _Sun("Hướng nắng", Vector) = (0.4,0.8,0.3,0)
        _SunColor("Màu nắng", Color) = (1,0.95,0.84,1)
        _Chop("Sóng", Float) = 1
        _ZoneLevel("Số vùng đã sáng", Float) = 0
        _ZonePulse("Vùng nhấp nháy", Float) = -1
        _ZoneShow("Hiện vùng", Float) = 0
        _ZoneColor("Màu vùng", Color) = (1,0.83,0.42,1)
        _Lo("Hải đồ thành biển tới bán kính", Float) = 99
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_Field); SAMPLER(sampler_Field); TEXTURE2D(_Paper); SAMPLER(sampler_Paper); TEXTURE2D(_Day); SAMPLER(sampler_Day);
            CBUFFER_START(UnityPerMaterial)
                half4 _Shallow, _Mid, _Deep, _Foam, _SunColor, _ZoneColor; float4 _Sun; float _Chop, _ZoneLevel, _ZonePulse, _ZoneShow, _Lo;
            CBUFFER_END
            static const float3 RANGE = float3(0.6, 4.5, 0.35);
            static const float EDGES[5] = { 0.12, 0.34, 0.56, 2.05, 2.95 };
            float2 FieldUV(float2 p) { float2 u = (p + 4) / 8; return float2(u.x, 1 - u.y); }
            struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; float2 p:TEXCOORD1; float wave:TEXCOORD2; half fog:TEXCOORD3; };
            V vert(float4 pos:POSITION)
            {
                V o; float3 w = TransformObjectToWorld(pos.xyz); float2 p = float2(-w.x, w.z); float t = _Time.y;
                float h = sin(p.x * 2.1 + t * 0.9) * 0.012 + sin(-p.y * 2.7 - t * 0.7) * 0.01 + sin((p.x - p.y) * 5.0 + t * 1.6) * 0.004;
                float2 s = SAMPLE_TEXTURE2D_LOD(_Field, sampler_Field, FieldUV(p), 0).rb;
                h *= _Chop * lerp(0.16, 1.0, smoothstep(0.05, 0.68, min(s.x, s.y)));
                float xa = length(p) - _Lo; h = h * smoothstep(.2, -.8, xa) + .075 * exp(-pow((xa + .25) * 2.6, 2)) * smoothstep(.02, .25, s.x); // ngoài vòng loang là giấy phẳng, mép vòng là một gờ sóng
                w.y += h; o.w = w; o.p = p; o.wave = h; o.hcs = TransformWorldToHClip(w); o.fog = ComputeFogFactor(o.hcs.z); return o;
            }
            float Layer(float d, float at) { float w = fwidth(d) * 0.75 + 1e-5; return 1 - smoothstep(at - w, at + w, d); }
            half3 PaperTex(float2 uv) { return SAMPLE_TEXTURE2D(_Paper, sampler_Paper, uv).rgb; }
            half4 frag(V i):SV_Target
            {
                float t = _Time.y; float2 p = i.p; float4 f = SAMPLE_TEXTURE2D(_Field, sampler_Field, FieldUV(p));
                float dLand = f.r * RANGE.x, dCoast = f.g * RANGE.y, dReef = f.b * RANGE.z;
                float3 dy = SAMPLE_TEXTURE2D(_Day, sampler_Day, FieldUV(p)).rgb; float bac = dy.r * 6 + (PaperTex(p * 0.5).g - 0.5) * 0.5, depth = saturate(lerp(dy.r, (floor(bac) + smoothstep(0.3, 0.7, frac(bac))) / 6, 0.7));   // nước chia mảng màu, mép mềm
                float3 col = lerp(_Shallow.rgb, _Mid.rgb, smoothstep(0.02, 0.42, depth));
                col = lerp(col, _Deep.rgb, smoothstep(0.38, 0.95, depth)); col *= 0.7 + 0.6 * dy.g;
                float3 paper = PaperTex(p * 1.1); float wash = PaperTex(p * 1.1 * 0.21 + 0.37).g - 0.5;
                col *= 1 + (paper.r - 0.5) * 0.14 + wash * 0.38;
                col = lerp(col, col * float3(1.06, 1.05, 0.96), smoothstep(0.05, 0.3, wash) * 0.5);
                col = lerp(col, float3(0.93, 0.84, 0.60) * (0.62 + 0.72 * paper.g), dy.b * 0.8);


                float2 grid = abs(frac(p) - .5); float ruling = 1 - smoothstep(.001, .002 + fwidth(p.x) + fwidth(p.y), min(grid.x, grid.y));
                float open = smoothstep(.09, .38, dLand) * (1 - _ZoneShow);
                col = lerp(col, _Shallow.rgb, .1 * ruling * open);
                float2 wind = p - float2(3.15, -3.15); float radius = length(wind), pen = max(.003, fwidth(radius));
                if (radius < .61)
                {
                    float a = atan2(wind.y, wind.x), rays = abs(frac(a * 1.27323954 + .5) - .5), reach = .31 + .105 * cos(a * 4);
                    float star = 1 - smoothstep(.064, .064 + pen, radius * (rays + .16));
                    float ring = 1 - smoothstep(.003, .003 + pen, min(abs(radius - .46), abs(radius - .39)));
                    float ticks = step(.425, radius) * step(radius, .49) * step(.80, cos(48 * a));
                    col = lerp(col, float3(1, .79, .39), max(star * (1 - smoothstep(reach, reach + pen, radius)), max(ring, ticks)) * .68 * open);
                }

                float3 facet = normalize(cross(ddx(i.w), ddy(i.w))); if (facet.y < 0) facet = -facet;
                float3 L = normalize(_Sun.xyz); col *= 0.93 + 0.12 * max(dot(facet, L), 0);
                float3 n = normalize(float3((sin(p.x * 11 + t * 1.7) + sin(p.y * 7 - t * 1.3)) * 0.05 * _Chop, 1, (cos(p.y * 13 + t * 1.5) + cos(p.x * 6 + t)) * 0.05 * _Chop));
                float3 H = normalize(L + normalize(_WorldSpaceCameraPos - i.w));
                col += _SunColor.rgb * smoothstep(0.35, 0.45, pow(max(dot(n, H), 0), 180)) * 0.55 * saturate(2.2 - _Chop); // trời giông thì không có đốm nắng
                float2 sw = p * float2(2.2, 5.5) + float2(t * 0.05, t * 0.02); float stroke = PaperTex(sw * 0.18).g;
                float band = abs(frac(sw.y * 0.5 + stroke * 1.6) - 0.5);
                col = lerp(col, 1, (1 - smoothstep(0.012, 0.03, band)) * smoothstep(0.62, 0.7, stroke) * smoothstep(0.45, 0.8, depth) * 0.4 * smoothstep(0.003, 0.008, fwidth(p.x) + fwidth(p.y)));
                col += i.wave * 0.5;

                float wob = (PaperTex(p * 0.66).g - 0.5) * 0.007, d = dLand + wob, br = sin(t * 1.25);
                float r1 = 0.007 + 0.002 * br, r2 = 0.019 + 0.004 * sin(t * 1.25 - 0.9), r3 = 0.034 + 0.005 * sin(t * 1.25 - 1.8);
                float l1 = Layer(d, r1), ring2 = Layer(d, r2) - Layer(d, r2 - 0.004), ring3 = Layer(d, r3) - Layer(d, r3 - 0.0025);
                col *= 1 - ((Layer(d, r1 + 0.003) - l1) + (Layer(d, r2 + 0.0025) - Layer(d, r2)) * 0.7) * 0.18;
                float reefD = dReef + wob * 0.6, reefRing = Layer(reefD, 0.009 + 0.002 * br) - Layer(reefD, 0.003);
                col = lerp(col, _Foam.rgb * (0.96 + paper.r * 0.08), saturate(max(max(l1, ring2 * 0.95), max(ring3 * 0.7, reefRing * 0.75))));

                if (_ZoneShow > 0 && dLand > 0.0001)
                {
                    float idx = 0, edge = 0; for (int k = 0; k < 5; k++) { idx += step(EDGES[k], dCoast); edge = max(edge, 1 - smoothstep(0.0, 0.025, abs(dCoast - EDGES[k]))); }
                    if (idx < 5)
                    {
                        float lit = step(idx, _ZoneLevel - 1), pulse = step(abs(idx - _ZonePulse), 0.1) * (0.35 + 0.35 * sin(t * 4));
                        col = lerp(col, _ZoneColor.rgb, (lit * (0.32 + 0.1 * (4 - idx) / 4) + pulse) * _ZoneShow);
                        col = lerp(col, float3(1, 0.93, 0.7), edge * 0.6 * _ZoneShow * step(idx, _ZoneLevel));
                    }
                }
                [branch] if (_Lo < 90)
                {
                    // Chưa loang tới: tấm hải đồ giấy cổ, bờ đảo và đường đồng mức vẽ bằng nét mực nâu
                    float loe = (PaperTex(p * .33).g - .5) * .9 + (PaperTex(p * 1.3 + .2).r - .5) * .3, x = length(p) + loe - _Lo, giay = smoothstep(-.10, .10, x);
                    float3 to = float3(.80, .66, .43) * (.72 + .5 * paper.g + wash * .5); float dm = frac(depth * 5 - .02), wd = fwidth(depth * 5) + 1e-4, dong = (1 - smoothstep(wd * .8, wd * 2, min(dm, 1 - dm))) * .35;
                    float bo = 1 - smoothstep(.004, .010 + fwidth(dLand), abs(dLand - .010)), dat = 1 - smoothstep(0, .006, dLand), muc = saturate(max(max(bo, dong), max(ruling * .30, reefRing * .5))); to = lerp(to, to * float3(.80,.72,.56), dat * .8); float g2 = length(p - float2(3.15,-3.15)); if (g2 < .61) { float a2 = atan2(-(p.y + 3.15), p.x - 3.15); muc = max(muc, (1 - smoothstep(.004, .010, min(abs(g2 - .46), abs(g2 - .39)))) * .7); muc = max(muc, (1 - smoothstep(.060, .070, g2 * (abs(frac(a2 * 1.27323954 + .5) - .5) + .16))) * (1 - smoothstep(.31, .33, g2)) * .7); }
                    to = lerp(to, float3(.23, .13, .07), muc); to = lerp(to, float3(1.5, 1.0, .42), muc * smoothstep(1.3, 0, x) * step(.001, _Lo)); // nét mực rực lên ngay trước khi hóa thành nước
                    col = lerp(col, to, giay); col += float3(2.1, 1.35, .55) * exp(-pow(x * 9, 2)) * step(.001, _Lo) + float3(.10, .55, .55) * smoothstep(-1.5, 0, x) * (1 - giay) * .8;
                }
                Light l = GetMainLight(TransformWorldToShadowCoord(i.w)); col *= lerp(0.72, 1, l.shadowAttenuation);
                return half4(MixFog(col, i.fog), 1);
            }
            ENDHLSL
        }
    }
}
