// Biển của ba chặng hải trình (1A), nhìn chéo xuống: mảng màu vẽ cọ, viền bọt quanh đảo và đá, xoáy nước, vệt ghe, luồng gió, giọt mưa.
// Số liệu cảnh do HaiTrinh (Chuong1.cs) gửi vào qua biến toàn cục _HT*. p = (x web, z web).
Shader "HTK/BienHaiTrinh"
{
    Properties
    {
        [NoScaleOffset] _Strokes("Nét sóng", 2D) = "black" {}
        _Deep("Nước sâu", Color) = (0.03,0.13,0.26,1)
        _Mid("Nước vừa", Color) = (0.04,0.30,0.38,1)
        _Shallow("Nước cạn", Color) = (0.20,0.68,0.66,1)
        _Anh("Ánh trời", Color) = (0.95,0.62,0.55,1)
        _Foam("Bọt", Color) = (0.95,0.98,1,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Cull Off
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #define MAXDA 40
            #define MAXVET 32
            TEXTURE2D(_Strokes); SAMPLER(sampler_Strokes);
            CBUFFER_START(UnityPerMaterial) half4 _Deep, _Mid, _Shallow, _Anh, _Foam; CBUFFER_END
            float4 _HTDa[MAXDA], _HTVet[MAXVET], _HTXoay[4], _HTGio[4], _HTLuong[3]; // Da: x z bán kính bề rộng nước cạn; Vet: x z tuổi 0..1; Xoay: x z bán kính; Gio: x z nửa rộng nửa dài; Luong: x z độ nông 0..1
            float4 _HTSo; // số đá, số điểm vết, mưa 0..1, chớp 0..1
            struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; };
            V vert(float4 p:POSITION) { V o; o.w = TransformObjectToWorld(p.xyz); o.hcs = TransformWorldToHClip(o.w); return o; }
            float hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float noise(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(hash(i), hash(i + float2(1,0)), f.x), lerp(hash(i + float2(0,1)), hash(i + 1), f.x), f.y); }
            half4 frag(V i):SV_Target
            {
                float2 p = float2(-i.w.x, i.w.z); float t = _Time.y;
                float2 s1 = SAMPLE_TEXTURE2D(_Strokes, sampler_Strokes, p * float2(.017, .030) + float2(t * .006, t * .010)).rg, s2 = SAMPLE_TEXTURE2D(_Strokes, sampler_Strokes, p * float2(.043, .071) - float2(t * .009, t * .005)).rg;
                float muc = s1.x * .65 + s2.x * .35, n = noise(p * .021 + t * .02) * .65 + noise(p * .057 - t * .03) * .35;
                // Mảng nước sâu và vừa có mép cọ
                float3 c = lerp(_Deep.rgb, _Mid.rgb, smoothstep(.30, .66, n + (muc - .3) * .38)); c *= .86 + .3 * muc;
                float2 lech = float2(noise(p * .33 + 7), noise(p * .33 + 31)) - .5;

                // Đảo và đá: nước cạn, hai viền bọt thở theo sóng
                float can = 0, bot = 0; [loop] for (int k = 0; k < (int)_HTSo.x; k++)
                {
                    float4 d = _HTDa[k]; float2 v = p + lech * 3 - d.xy; float x = length(v) - d.z; if (x > d.w + 6) continue;
                    can = max(can, 1 - smoothstep(0, d.w, x + (muc - .4) * 2)); float tho = .5 * sin(t * 1.1 + k * 1.7);
                    float trong_ = smoothstep(.40, .62, noise(p * .55 + k * 3 - t * .06) * .62 + muc * .5); bot = max(bot, (1 - smoothstep(.25, .7, x - .4 - tho * .5)) * max(trong_ * .85, smoothstep(-1.3, -.2, x - tho * .5))); bot = max(bot, (1 - smoothstep(.12, .34, abs(x - 2.6 - tho * .9 - lech.x))) * step(.30, noise(p * .6 + k)) * .75);
                }
                // Luồng cạn nhạt màu hơn luồng sâu
                [unroll] for (int l = 0; l < 3; l++) { float2 v = abs(p - _HTLuong[l].xy + lech * 3) - float2(4.5, 6); can = max(can, _HTLuong[l].z * (1 - smoothstep(0, 6, max(v.x, v.y))) * .62); }
                c = lerp(c, _Shallow.rgb * (.82 + .36 * muc), saturate(can) * .82);

                // Ánh trời lấp lánh theo nét cọ
                float anh = smoothstep(.68, .90, s2.y * .7 + s1.y * .45 + n * .16 - can * .12); c = lerp(c, _Anh.rgb, anh * .42);
                float mang = smoothstep(.72, .9, noise(p * .013 + 3) + s2.y * .22); c = lerp(c, _Anh.rgb, mang * smoothstep(.34, .6, s2.y) * .38);

                // Luồng gió: vệt trắng chạy tới
                [unroll] for (int w = 0; w < 4; w++) { if (_HTGio[w].z <= 0) continue; float2 v = (p - _HTGio[w].xy) / _HTGio[w].zw; float tr = saturate(1 - max(abs(v.x), abs(v.y))); float vach = noise(float2(p.x * 2.6, p.y * .11 + t * 1.5)); c = lerp(c, _Foam.rgb, smoothstep(.62, .80, vach) * smoothstep(0, .55, tr) * smoothstep(.12, .5, muc + noise(p * .4)) * .42); }

                // Xoáy nước
                [unroll] for (int q = 0; q < 4; q++)
                {
                    float R = _HTXoay[q].z; if (R <= 0) continue; float2 v = p - _HTXoay[q].xy; float r = length(v); if (r > R * 1.25) continue; float g = atan2(v.y, v.x), m = 1 - smoothstep(R * .72, R * 1.2, r + lech.x * 5);
                    float so = sin(g * 2 + log(r + .6) * 7.5 + t * 3.1 + lech.y * 1.6); c = lerp(c, _Deep.rgb * .42, m * (1 - smoothstep(0, R * .9, r)) * .95);
                    c = lerp(c, _Foam.rgb * float3(.78, .76, .95), smoothstep(.62, .84, so + lech.x * .5 - .34 + muc * 1.1) * smoothstep(.25, .7, m) * smoothstep(.6, 3, r) * .62); bot = max(bot, smoothstep(.95, 1.12, sin(g + log(r + .6) * 3.7 + t * 1.55) - .15 + muc) * smoothstep(.3, .7, m) * smoothstep(R * .25, R * .6, r) * .9);
                }

                // Vệt sau ghe: bọt đặc gần đuôi, rách dần
                float vet = 0; int nv = (int)_HTSo.y; [loop] for (int j = 0; j + 1 < nv; j++)
                {
                    float2 a = _HTVet[j].xy, b = _HTVet[j + 1].xy - a; float2 v = p - a; float h = saturate(dot(v, b) / max(dot(b, b), .001)); float x = length(v - b * h), tuoi = lerp(_HTVet[j].z, _HTVet[j + 1].z, h), rong = 1.5 + 4.6 * sqrt(tuoi);
                    float ra = noise(p * .95 + 11) * .6 + noise(p * 2.6) * .4, vien = smoothstep(rong * .35, rong, x); if (x < rong) { float day = ra * .62 + muc * .55 - tuoi * .80 - .24 + vien * .22; vet = max(vet, smoothstep(.10, .20, day) * (1 - tuoi * .5) * (1 - smoothstep(.93, 1, x / rong))); }
                }
                bot = max(bot, vet * .8);
                // Giọt mưa
                if (_HTSo.z > .01) { float2 o = p / 5, id = floor(o); float hs = hash(id), ph = frac(t * .75 + hs * 9); float2 tam = (frac(o) - .5 - (float2(hash(id + 3), hash(id + 8)) - .5) * .5) * 5; bot = max(bot, (1 - smoothstep(.05, .13, abs(length(tam) - ph * 1.5))) * (1 - ph) * _HTSo.z * step(.55, hash(id + 17)) * .4); }

                c = lerp(c, _Foam.rgb * (1.12 + .16 * s2.x), saturate(bot));
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.w)); float may = smoothstep(.52, .70, noise(p * .011 + float2(t * .018, 90)) ); c *= lerp(.50, 1, sun.shadowAttenuation) * (1 - .26 * may);
                c *= 1 + _HTSo.w * .9;
                // Xa thì mờ dần vào màu trời, cùng sương với các vật trong cảnh
                float xaMay = -mul(UNITY_MATRIX_V, float4(i.w, 1)).z; c = lerp(unity_FogColor.rgb, c, saturate(xaMay * unity_FogParams.z + unity_FogParams.w));
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
