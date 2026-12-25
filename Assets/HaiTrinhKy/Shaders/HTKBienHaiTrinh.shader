// Biển của ba chặng hải trình (1A), màn hình đầu và nền các trang chữ: mặt nước chung HTKNuoc.hlsl, thêm sóng lớn nhấp nhô thật, vết ghe, xoáy nước lõm, luồng gió, giọt mưa.
// Số liệu cảnh do HaiTrinh (Chuong1.cs) và DayBien.cs gửi vào qua biến toàn cục _HT*. p = (x web, z web).
Shader "HTK/BienHaiTrinh"
{
    Properties
    {
        [NonModifiableTextureData][NoScaleOffset] _Song("Ảnh sóng", 2D) = "gray" {}
        _Deep("Nước sâu", Color) = (0.03,0.13,0.26,1)
        _Mid("Nước vừa", Color) = (0.04,0.30,0.38,1)
        _Shallow("Nước cạn", Color) = (0.20,0.68,0.66,1)
        _Anh("Chân trời phản chiếu", Color) = (0.95,0.75,0.60,1)
        _Dinh("Đỉnh trời phản chiếu", Color) = (0.25,0.45,0.65,1)
        _Foam("Bọt", Color) = (0.95,0.98,1,1)
        _BienDo("Sóng lớn (m)", Range(0,2)) = 1
        _Trong("Nhìn xuyên (m)", Range(0.5,8)) = 3
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One Zero ZWrite On Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "HTKNuoc.hlsl"
            #include "HTKCat.hlsl"
            #define MAXVET 32
            CBUFFER_START(UnityPerMaterial) half4 _Deep, _Mid, _Shallow, _Anh, _Dinh, _Foam; float _BienDo, _Trong; CBUFFER_END
            float4 _HTVet[MAXVET], _HTVetHop, _HTXoay[4], _HTGio[4]; // Vet: x z tuổi 0..1; VetHop: hộp bao vết ghe; Xoay: x z bán kính; Gio: x z nửa rộng nửa dài
            float4 _HTSo;     // độ gợn thêm, số điểm vết, mưa 0..1, chớp 0..1
            struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; float bien:TEXCOORD1; };

            // Lòng xoáy lõm xuống; trùng với SongBien.Xoay. xy: độ dốc theo web, z: độ cao
            float3 Lom(float2 p) { float3 o = 0; [unroll] for (int q = 0; q < 4; q++) { float R = _HTXoay[q].z; if (R <= 0) continue; float2 v = p - _HTXoay[q].xy; float s = R * .30, h = -R * .17 * exp(-dot(v, v) / (s * s)); o += float3(v * (-2 * h / (s * s)), h); } return o; }
            V vert(float4 p:POSITION)
            {
                V o; o.w = TransformObjectToWorld(p.xyz); float2 q = float2(-o.w.x, o.w.z); float xa = distance(o.w.xz, _WorldSpaceCameraPos.xz);
                o.bien = _BienDo * SongCon(q, xa); o.w.y += SongLon(o.w.xz, _Time.y).z * o.bien + Lom(q).z; o.hcs = TransformWorldToHClip(o.w); return o;
            }
            float hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            half4 frag(V i):SV_Target
            {
                CatBien(i.w); float2 p = float2(-i.w.x, i.w.z); float t = _Time.y, xa = distance(i.w, _WorldSpaceCameraPos);
                Gon g = GonSong(i.w.xz, t, xa); float3 lon = SongLon(i.w.xz, t) * i.bien, lom = Lom(p); lom.x = -lom.x; float gon = .40 + .16 * _HTSo.z + _HTSo.x;
                Nuoc k; k.w = i.w; k.doc = g.doc * gon + lon.xy * 1.25 + lom.xy; k.lap = g.lap; k.v = normalize(_WorldSpaceCameraPos - i.w); k.suv = GetNormalizedScreenSpaceUV(i.hcs); k.bot = g.bot; k.botTo = g.botTo; k.rong = g.rong;
                k.cao = saturate(g.cao * .72 + .14 + lon.z * .34); float zNhin, map = DayMap(p); k.sau = max(0, i.w.y - max(map, DayNhin(k.suv, zNhin)));

                // Xoáy nước: hai cánh bọt xoắn vào lòng tối
                float bot = 0, toi = 0; [unroll] for (int q = 0; q < 4; q++)
                {
                    float R = _HTXoay[q].z; if (R <= 0) continue; float2 v = p - _HTXoay[q].xy; float r = length(v); if (r > R * 1.3) continue; float goc = atan2(v.y, v.x), m = 1 - smoothstep(R * .62, R * 1.25, r), xoan = goc * 2 + log(r + .8) * 6.2 + t * 2.7;
                    float canh = pow(saturate(.5 + .5 * sin(xoan + (g.cao - .5) * 2.4)), 2.6), canh2 = pow(saturate(.5 + .5 * sin(xoan * 2 + 1.3)), 5); bot = max(bot, BotTan(g.bot, m * (canh * .80 + canh2 * .22) * smoothstep(R * .07, R * .26, r))); toi = max(toi, m * (1 - smoothstep(0, R * .62, r))); float2 tt = float2(-v.y, v.x) / max(r, .5); k.doc += float2(-tt.x, tt.y) * cos(xoan) * .30 * m;
                }
                k.n = normalize(float3(-k.doc.x, 1, -k.doc.y));
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.w)); float may = smoothstep(.44, .66, SAMPLE_TEXTURE2D(_Song, sampler_Song, p * .0027 + t * float2(.0016, .0007)).b); k.bongMat = lerp(.30, 1, sun.shadowAttenuation) * (1 - .42 * may); k.nangMau = sun.color; k.nang = sun.direction;
                MauNuoc m; m.can = _Shallow.rgb; m.vua = _Mid.rgb; m.sau = _Deep.rgb * (1 - .55 * toi); m.chan = _Anh.rgb; m.dinh = _Dinh.rgb; m.trong_ = _Trong;
                half3 c = ToNuoc(k, m) * (1 - .35 * toi); c += NangNuoc(k, xa);

                // Bọt: ven bờ và quanh đá, đầu sóng bạc, luồng gió, vết ghe
                bot = max(bot, BotBo(k.sau, t, g.bot, g.botTo, g.rong)); float bac = smoothstep(.70, .93, k.cao + (g.rong - .5) * .22 + gon * .10) * (1 - smoothstep(110, 260, xa)); bot = max(bot, BotTan(g.bot, bac * (.50 + .28 * _HTSo.z)));
                // Luồng gió: vệt sáng mềm chạy theo chiều gió, thưa dần ở hai mép
                [unroll] for (int w = 0; w < 4; w++)
                {
                    if (_HTGio[w].z <= 0) continue; float2 v = (p - _HTGio[w].xy) / _HTGio[w].zw; float tr = (1 - v.x * v.x) * (1 - v.y * v.y); if (abs(v.x) >= 1 || abs(v.y) >= 1) continue;
                    float x = p.x + sin(p.y * .16 + t * .7) * .7, s1 = SAMPLE_TEXTURE2D(_Song, sampler_Song, float2(x * .055, p.y * .0045 + t * .060)).b, s2 = SAMPLE_TEXTURE2D(_Song, sampler_Song, float2(x * .121 + .37, p.y * .0085 + t * .105)).b; float vach = smoothstep(.52, .86, s1 * .62 + s2 * .46);
                    c = lerp(c, m.chan * (.55 + .55 * sun.color), saturate(vach * tr * .80 + tr * .10));
                }
                int nv = (int)_HTSo.y; if (nv > 1 && p.x > _HTVetHop.x && p.y > _HTVetHop.y && p.x < _HTVetHop.z && p.y < _HTVetHop.w)
                {
                    float vet = 0; [loop] for (int j = 0; j + 1 < nv; j++)
                    {
                        float2 a = _HTVet[j].xy, b = _HTVet[j + 1].xy - a, v = p - a; float h = saturate(dot(v, b) / max(dot(b, b), .001)), x = length(v - b * h), tuoi = lerp(_HTVet[j].z, _HTVet[j + 1].z, h), rong = 1.7 + 5.4 * sqrt(tuoi); if (x > rong * 1.2) continue;
                        float u = x / rong, giua = (1 - smoothstep(.30, 1, u)) * pow(1 - tuoi, 1.7) * .88, mep = (1 - smoothstep(.10, .24, abs(u - .92))) * (1 - tuoi) * smoothstep(0, .10, tuoi) * .74; vet = max(vet, max(giua, mep));
                    }
                    bot = max(bot, BotTan(g.bot * .84 + .16 * g.cao, vet));
                }
                // Giọt mưa loang vòng
                if (_HTSo.z > .01) { float2 o = p / 3.6, id = floor(o); float hs = hash(id), ph = frac(t * .85 + hs * 9); float2 tam = (frac(o) - .5 - (float2(hash(id + 3), hash(id + 8)) - .5) * .5) * 3.6; bot = max(bot, (1 - smoothstep(.03, .10, abs(length(tam) - ph * 1.1))) * (1 - ph) * _HTSo.z * step(.55, hash(id + 17)) * .24 * (1 - smoothstep(60, 130, xa))); }

                c = lerp(c, _Foam.rgb * (sun.color * .92 * k.bongMat + .40 + .12 * g.cao), saturate(bot)); c *= 1 + _HTSo.w * .8; return half4(SuongNuoc(c, i.w), 1);
            }
            ENDHLSL
        }
    }
}
