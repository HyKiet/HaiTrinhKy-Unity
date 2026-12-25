// Mọi thứ đặc nằm dưới nước trong khối biển cắt (MatCat.cs): đáy cát và rạn, san hô, vách đất ở mặt cắt, phông nước xa.
// Càng đi sâu vào trong khối càng tan vào màu nước, nên thấy rõ chiều sâu mà không cần lớp trong suốt chồng nhau. Màu đỉnh sRGB; alpha < 1 = phần lay theo nước.
Shader "HTK/DayCat"
{
    Properties { [NoScaleOffset] _Strokes("Nét cọ", 2D) = "black" {} [NonModifiableTextureData][NoScaleOffset] _Song("Ảnh sóng", 2D) = "gray" {} [Enum(Day,0,Vach,1,Phong,2)] _Loai("Là gì", Float) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "HTKCat.hlsl"
            TEXTURE2D(_Strokes); SAMPLER(sampler_Strokes); TEXTURE2D(_Song); SAMPLER(sampler_Song);
            CBUFFER_START(UnityPerMaterial) float _Loai; CBUFFER_END
            struct A { float4 pos:POSITION; float3 n:NORMAL; half4 col:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; float3 n:TEXCOORD1; half3 col:TEXCOORD2; };
            float hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float noise(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(hash(i), hash(i + float2(1,0)), f.x), lerp(hash(i + float2(0,1)), hash(i + 1), f.x), f.y); }
            V vert(A v)
            {
                V o; UNITY_SETUP_INSTANCE_ID(v); o.w = TransformObjectToWorld(v.pos.xyz); if (_Loai > .5 && _Loai < 1.5) o.w.z = _HTCat.x;
                float lay = 1 - v.col.a, t = _Time.y; o.w.x += lay * .55 * sin(t * 1.1 + o.w.x * .6 + o.w.z * .4); o.w.z += lay * .3 * sin(t * .9 + o.w.x * .5);
                o.hcs = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(v.n); o.col = SRGBToLinear(v.col.rgb); return o;
            }
            half4 frag(V i, bool mat:SV_IsFrontFace):SV_Target
            {
                float2 p = float2(-i.w.x - _MCGoc.x, i.w.y); float sau = max(0, -i.w.y), t = _Time.y; half3 nuoc = MauLongNuoc(sau);
                Light sun = GetMainLight(); half3 nang = sun.color;
                if (_Loai > 1.5)
                {
                    // Phông nước xa: màu theo độ sâu, vài dải sáng chảy xuống
                    float tia = noise(float2(p.x * .10 + p.y * .05 + t * .05, t * .1)); return half4(nuoc * (1 + .25 * smoothstep(.5, .9, tia) * exp(-sau * .08)), 1);
                }
                half3 net = SAMPLE_TEXTURE2D(_Strokes, sampler_Strokes, (_Loai > .5 ? p : i.w.xz) * float2(.05, .09)).rgb; float muc = net.r * .6 + net.g * .4;
                if (_Loai > .5)
                {
                    // Vách đất: cát trên mặt, xuống nữa là các lớp đá vôi uốn theo đáy rồi phẳng dần, đá cuội rải rác; dưới rạn là thân san hô cũ
                    float day = DayCat(p.x), h = -day - p.y; h += (noise(p * .55) - .5) * .16 + .04; clip(h); float lop = lerp(h, -p.y - 14, smoothstep(5, 16, h)) + (noise(float2(p.x * .10, 3)) - .5) * 3 + (noise(p * .35) - .5) * .9;
                    half3 dat = lerp(half3(.96,.84,.58), half3(.86,.62,.40), smoothstep(.7, 1.3, h)); dat = lerp(dat, half3(.70,.44,.31), smoothstep(3.0, 3.6, lop)); dat = lerp(dat, half3(.55,.33,.29), smoothstep(8, 8.8, lop)); dat = lerp(dat, half3(.39,.25,.29), smoothstep(15, 16, lop));
                    float van = frac(lop * .38 + noise(p * float2(.07, .2)) * .8); dat *= lerp(1, .84 + .26 * smoothstep(0, .06, van) * (1 - smoothstep(.55, .68, van)), smoothstep(1, 2, h));
                    float ran = 1 - smoothstep(3.6, 6.2, day / _MCSo.x); float2 o = p * .85, oi = floor(o + noise(o * .7) * .8); float hs = hash(oi); half3 sh = lerp(half3(.88,.46,.36), half3(.97,.70,.50), hs); sh = lerp(sh, half3(.78,.40,.52), step(.76, hs)); dat = lerp(dat, sh, ran * (1 - smoothstep(1.6, 3.0, h + noise(p * .8) * 1.4)) * .9);
                    float2 c0 = p * .42, ci = floor(c0), cf = frac(c0) - .5 - (float2(hash(ci + 5), hash(ci + 9)) - .5) * .5; float cr = .13 + .16 * hash(ci + 2), cd = length(cf * float2(1, 1.35)) + (noise(p * 2.2) - .5) * .05, co = step(.52, hash(ci)) * smoothstep(1.4, 2.4, h); dat = lerp(dat, lerp(half3(.62,.50,.46), half3(.93,.80,.66), hash(ci + 13)) * (.80 + .55 * saturate(cf.y / cr * .5 + .5)), co * (1 - smoothstep(cr - .03, cr, cd))); dat *= 1 - .35 * co * (1 - smoothstep(cr, cr + .07, cd)) * step(cr, cd);
                    dat = dat * dat * (.80 + .55 * muc); dat *= 1 + .8 * (1 - smoothstep(.0, .5, h)); // mép trên bắt nắng
                    half3 c = dat * (nang * .74 + .40); c = lerp(c, _MCSau.rgb, saturate(sau / 95 + _MCSo.z * sau / 75)); return half4(lerp(c, nuoc, .07), 1);
                }
                CatBien(i.w); float3 n = normalize(i.n) * (mat ? 1 : -1); half ndl = dot(n, sun.direction), lit = smoothstep(-.35, .75, ndl);
                half3 c = i.col * (.80 + .42 * muc) * lerp(half3(.42,.52,.66), nang * .78 + .30, lit);
                // Lưới nắng nhảy múa trên đáy nông
                float4 a = SAMPLE_TEXTURE2D(_Song, sampler_Song, i.w.xz * .075 + t * float2(.012, .006)), b = SAMPLE_TEXTURE2D(_Song, sampler_Song, i.w.zx * .061 - t * float2(.010, .008)); c += i.col * nang * pow(saturate(min(a.a, b.a) * 1.6), 4) * 1.5 * saturate(n.y) * exp(-sau * .11);
                c = lerp(c, c * nuoc * 2.2, saturate(sau * .028)); return half4(lerp(c, nuoc, 1 - exp(-QuangNuoc(i.w) * .030)), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode"="DepthOnly" } ZWrite On ColorMask R Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "HTKCat.hlsl"
            CBUFFER_START(UnityPerMaterial) float _Loai; CBUFFER_END
            struct A { float4 pos:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID }; struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; };
            V vert(A v) { V o; UNITY_SETUP_INSTANCE_ID(v); o.w = TransformObjectToWorld(v.pos.xyz); if (_Loai > .5 && _Loai < 1.5) o.w.z = _HTCat.x; o.hcs = TransformWorldToHClip(o.w); return o; }
            half4 frag(V i):SV_Target { if (_Loai < .5) CatBien(i.w); else if (_Loai < 1.5) clip(-DayCat(-i.w.x - _MCGoc.x) - i.w.y); return 0; }
            ENDHLSL
        }
    }
}
