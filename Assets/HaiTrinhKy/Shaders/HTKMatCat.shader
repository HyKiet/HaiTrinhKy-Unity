// Mặt nước đứng ở chỗ biển bị cắt (MatCat.cs): lớp kính nước mỏng, mép bọt theo đúng sóng của mặt biển, nước đục che luồng chưa dò, vạch an toàn, vòng loang chỗ chì chạm.
// Phần đặc phía sau do HTKDayCat vẽ. p = (x web tính từ gốc khối, y).
Shader "HTK/MatCat"
{
    Properties { [NoScaleOffset] _Strokes("Nét sóng", 2D) = "black" {} [NonModifiableTextureData][NoScaleOffset] _Song("Ảnh sóng", 2D) = "gray" {} }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "HTKNuoc.hlsl"
            #include "HTKCat.hlsl"
            TEXTURE2D(_Strokes); SAMPLER(sampler_Strokes);
            struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; float mat:TEXCOORD1; };
            // Lưới: x theo cảnh, y = 0 đáy .. 1 mép trên bám mặt sóng
            V vert(float4 p:POSITION)
            {
                V o; float3 w = TransformObjectToWorld(p.xyz); w.z = _HTCat.x + .08; float xa = distance(w.xz, _WorldSpaceCameraPos.xz); o.mat = SongLon(w.xz, _Time.y).z * SongCon(float2(-w.x, w.z), xa); w.y = lerp(-60, o.mat, p.y); o.w = w; o.hcs = TransformWorldToHClip(w); return o;
            }
            float hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float noise(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(hash(i), hash(i + float2(1,0)), f.x), lerp(hash(i + float2(0,1)), hash(i + 1), f.x), f.y); }
            void Phu(inout half4 c, half3 m, half a) { half r = a + c.a * (1 - a); c.rgb = r > 1e-3 ? (m * a + c.rgb * c.a * (1 - a)) / r : c.rgb; c.a = r; }
            half4 frag(V i):SV_Target
            {
                float2 p = float2(-i.w.x - _MCGoc.x, i.w.y); float t = _Time.y, d = i.mat - p.y, trong = smoothstep(-.05, .25, p.y + DayCat(p.x)); // trong = 1 ở lòng nước, 0 ở vách đất
                float muc = SAMPLE_TEXTURE2D(_Strokes, sampler_Strokes, p * float2(.016, .034) + float2(t * .004, 0)).r * .6 + SAMPLE_TEXTURE2D(_Strokes, sampler_Strokes, p * float2(.041, .083) - float2(t * .007, 0)).g * .4;
                half3 nuoc = MauLongNuoc(d); half4 c = half4(nuoc * (.9 + .5 * muc), trong * (.12 + .16 * smoothstep(0, 22, d)));
                // Tia nắng xiên xuống, ánh lên ở lớp nước mặt
                float tia = smoothstep(.52, .86, noise(float2(p.x * .15 + p.y * .075 + t * .06, t * .12))) * exp(-d * .09); Phu(c, lerp(_MCNong.rgb, 1, .55), trong * tia * .20); Phu(c, lerp(_MCNong.rgb, 1, .30), trong * exp(-d * 1.6) * .34);

                // Luồng chưa dò: nước đục cuộn che kín; thả chì tới đâu mở ra tới đó
                [unroll] for (int n = 0; n < 3; n++)
                {
                    float4 q = _MCKenh[n]; if (q.y <= 0) continue; float mep = (noise(p * .35 + float2(0, t * .25)) - .5) * 2.4; float m = 1 - smoothstep(q.y - 1.4, q.y + .9, abs(p.x - q.x) + mep * .55); m *= smoothstep(1.7, 3.4, d + mep * .3);
                    float xa = length(p - float2(q.x, -q.w * _MCSo.x)); m *= (1 - smoothstep(0, 1, q.z * 2.6 - xa / 17)) * (1 - smoothstep(.7, 1, q.z)); if (m <= 0) continue; float2 u = p * .16 + float2(sin(p.y * .21 + t * .33), cos(p.x * .19 - t * .27)) * .45; float cuon = noise(u + float2(0, -t * .10)) * .5 + noise(u * 2.3 + float2(t * .13, 4)) * .28 + noise(u * 5.1 - t * .11) * .14 + muc * .14; Phu(c, lerp(_MCSau.rgb * .75, _MCVua.rgb * .85, smoothstep(.28, .80, cuon)), saturate(m * 1.3));
                }
                // Vạch an toàn
                if (_MCSo.y > 0) { float v = abs(p.y + _MCSo.y * _MCSo.x); Phu(c, half3(1,.83,.42), (1 - smoothstep(.06, .13, v)) * step(frac(p.x / 2.2 + t * .1), .58) * .92); }
                // Vòng loang chỗ chì chạm đáy
                if (_MCChi.z < 1) { float r = length((p - _MCChi.xy) * float2(1, 1.5)); Phu(c, half3(1,.95,.8), (1 - smoothstep(.12, .3, abs(r - _MCChi.z * 6))) * (1 - _MCChi.z) * .8); }
                // Mép nước: đường bọt sáng ôm theo sóng
                float bot = SAMPLE_TEXTURE2D(_Song, sampler_Song, float2(p.x * .11 + t * .02, d * .3)).a; Phu(c, half3(1,1,1), max(1 - smoothstep(.07, .15, d), (1 - smoothstep(.1, .75, d)) * smoothstep(.45, .7, bot)) * .92);
                return half4(c.rgb, saturate(c.a));
            }
            ENDHLSL
        }
    }
}
