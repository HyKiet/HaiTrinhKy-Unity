// Mặt cắt đứng của biển cho cảnh thả dây dò: trời, mặt nước, lòng nước, đáy cát và rạn san hô; chỗ chưa dò bị nước đục che.
// Số liệu do MatCat.cs gửi qua biến toàn cục _MC*. p = (x web, y). _Truoc = 1: dải nước mỏng phủ trước thân ghe.
Shader "HTK/MatCat"
{
    Properties { [NoScaleOffset] _Strokes("Nét sóng", 2D) = "black" {} _Truoc("Lớp nước phía trước", Float) = 0
        _TroiCao("Trời cao", Color) = (.4,.7,.85,1) _TroiThap("Trời thấp", Color) = (1,.9,.75,1) _Nong("Nước mặt", Color) = (.35,.8,.75,1) _Vua("Nước giữa", Color) = (.08,.45,.52,1) _Sau("Nước sâu", Color) = (.03,.12,.26,1) }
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
            TEXTURE2D(_Strokes); SAMPLER(sampler_Strokes);
            CBUFFER_START(UnityPerMaterial) half4 _TroiCao, _TroiThap, _Nong, _Vua, _Sau; float _Truoc; CBUFFER_END
            float _MCDay[128]; float4 _MCRong, _MCSo, _MCKenh[3], _MCChi; // Rong: x đầu, x cuối. So: mét mỗi sải, vạch an toàn (sải, 0 = không), tối dần, -. Kenh: x, nửa rộng, độ mở, sâu. Chi: x, y, tuổi vòng loang, -
            struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; };
            V vert(float4 p:POSITION) { V o; o.w = TransformObjectToWorld(p.xyz); o.hcs = TransformWorldToHClip(o.w); return o; }
            float hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float noise(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(hash(i), hash(i + float2(1,0)), f.x), lerp(hash(i + float2(0,1)), hash(i + 1), f.x), f.y); }
            float day(float x) { float u = saturate((x - _MCRong.x) / (_MCRong.y - _MCRong.x)) * 127; int i = min((int)u, 126); return lerp(_MCDay[i], _MCDay[i + 1], u - i) * _MCSo.x; }
            half4 frag(V i):SV_Target
            {
                float3 mat = _WorldSpaceCameraPos; float2 p = lerp(mat.xy, i.w.xy, mat.z / (mat.z - i.w.z)); p.x = -p.x; /* chiếu về mặt phẳng z = 0 của dây dò cho khỏi lệch */ float t = _Time.y, song = .30 * sin(p.x * .27 + t * 1.2) + .16 * sin(p.x * .71 - t * 1.7);
                float muc = SAMPLE_TEXTURE2D(_Strokes, sampler_Strokes, p * float2(.016, .034) + float2(t * .004, 0)).r * .6 + SAMPLE_TEXTURE2D(_Strokes, sampler_Strokes, p * float2(.041, .083) - float2(t * .007, 0)).g * .4;
                float d = song - p.y, bot = 1 - smoothstep(.10, .24, abs(d - .10 - .12 * noise(float2(p.x * 1.4, t))));
                if (_Truoc > .5) { float a = smoothstep(-.02, .08, d) * (1 - smoothstep(.5, 3.4, d)) * .62; return half4(lerp(_Nong.rgb * .85, half3(1,1,1), bot), max(a, bot * .95)); }

                // Trời: mây nét cọ, dải đảo mờ ở chân trời
                float3 c = lerp(_TroiThap.rgb, _TroiCao.rgb, saturate(p.y / 17 + (muc - .3) * .35)); float may = noise(float2(p.x * .045 + t * .012, p.y * .16)) * .65 + noise(float2(p.x * .13 - t * .01, p.y * .4)) * .35; c = lerp(c, lerp(_TroiThap.rgb, half3(1,1,1), .55), smoothstep(.54, .70, may + muc * .12) * .55);
                float nui = 1.1 + 2.6 * noise(float2(p.x * .055 + 4, 1)) * smoothstep(.42, .7, noise(float2(p.x * .02 + 2, 7))); c = lerp(c, lerp(_TroiCao.rgb, _Vua.rgb, .55), smoothstep(.12, -.12, p.y - nui) * .75);
                c *= 1.18; if (d < 0) return half4(lerp(c, 1, bot), 1);

                // Lòng nước: ba nấc màu, tia nắng xiên, nét cọ
                float k = saturate(d / 25); c = lerp(_Nong.rgb, _Vua.rgb, smoothstep(0, .24, k + (muc - .3) * .12)); c = lerp(c, _Sau.rgb, smoothstep(.22, 1, k + (muc - .3) * .18)); c *= .88 + .34 * muc;
                float tia = noise(float2(p.x * .15 + p.y * .075 + t * .06, t * .12)); c += _TroiThap.rgb * smoothstep(.52, .86, tia) * pow(1 - k, 2) * .22; c = lerp(c, 1, smoothstep(.62, .8, noise(float2(p.x * .8 + t * .6, p.y * 1.6))) * (1 - smoothstep(.3, 2.2, d)) * .3);

                // Đáy: rạn san hô ở chỗ nông, cát ở chỗ sâu; lớp đất vẽ theo dải
                float sau = day(p.x), go = (noise(p * .55) - .5) * .7 + (noise(p * 1.7) - .5) * .35, h = p.y + sau; h = -h + go * .5;
                float3 dat = 0; float laDat = smoothstep(-.03, .03, h);
                if (laDat > 0)
                {
                    float ran = 1 - smoothstep(3.6, 6.2, sau / _MCSo.x); float dai = h + (noise(float2(p.x * .12, 3)) - .5) * 3 + muc * 1.2; float3 cat = lerp(half3(.93,.80,.55), half3(.70,.50,.33), smoothstep(.5, 1.5, dai)); cat = lerp(cat, half3(.47,.31,.25), smoothstep(3, 4.2, dai)); cat = lerp(cat, half3(.30,.20,.21), smoothstep(7.5, 9.5, dai));
                    float2 o = p * .85; float2 id = floor(o + noise(o * .7) * .8); float hs = hash(id); float3 sh = lerp(half3(.86,.40,.30), half3(.94,.62,.42), hs); sh = lerp(sh, half3(.72,.30,.46), step(.72, hs)); sh = lerp(sh, half3(.45,.29,.30), smoothstep(1.2, 4.5, dai)); dat = lerp(cat, sh, ran * (1 - smoothstep(2.4, 4.2, dai))); dat = dat * dat * 1.12;
                    dat *= (.80 + .45 * muc) * (.92 + .16 * noise(p * 2.3)); dat = lerp(dat * 1.22, dat, smoothstep(.12, .7, h)); dat = lerp(half3(.16,.09,.10), dat, smoothstep(.02, .17, h)); dat = lerp(dat, _Sau.rgb * 1.1, saturate(k * .55 + _MCSo.z * k * .3)); dat = lerp(dat, _Vua.rgb, .14);
                }
                c = lerp(c, dat, laDat);

                // Luồng chưa dò: nước đục cuộn che kín; thả chì tới đâu mở ra tới đó
                [unroll] for (int n = 0; n < 3; n++)
                {
                    float4 q = _MCKenh[n]; if (q.y <= 0) continue; float mep = (noise(p * .35 + float2(0, t * .25)) - .5) * 2.4; float m = 1 - smoothstep(q.y - .8, q.y + .9, abs(p.x - q.x) + mep * .55); m *= smoothstep(1.9, 3.0, d + mep * .3);
                    float xa = length(p - float2(q.x, -q.w * _MCSo.x)); m *= 1 - smoothstep(0, 1, q.z * 2.6 - xa / 17); if (m <= 0) continue; float cuon = noise(float2(p.x * .22 + sin(p.y * .25 + t * .3) * .9, p.y * .2 - t * .16)) * .7 + muc * .4; c = lerp(c, lerp(_Sau.rgb * .55, _Vua.rgb * .62, smoothstep(.3, .85, cuon)), saturate(m * 1.15));
                }
                // Vạch an toàn
                if (_MCSo.y > 0) { float v = abs(p.y + _MCSo.y * _MCSo.x); c = lerp(c, half3(1,.83,.42), (1 - smoothstep(.07, .13, v)) * step(frac(p.x / 2.2 + t * .1), .58) * .92 * smoothstep(_MCSo.w, _MCSo.w + .6, p.x)); }
                // Vòng loang chỗ chì chạm đáy
                if (_MCChi.z < 1) { float r = length((p - _MCChi.xy) * float2(1, 1.5)); c = lerp(c, half3(1,.95,.8), (1 - smoothstep(.12, .3, abs(r - _MCChi.z * 6))) * (1 - _MCChi.z) * .8); }
                return half4(lerp(c, 1, bot), 1);
            }
            ENDHLSL
        }
    }
}
