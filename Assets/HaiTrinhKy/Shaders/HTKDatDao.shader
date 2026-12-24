// Mặt đất đảo chương 2: cỏ, lối mòn cát lẫn sỏi, bãi cát; ranh giới tơi như nét cọ. Mặt nạ do Tools/dung-dao-tram.py vẽ (R cỏ, G lối mòn, A bóng tán cây).
Shader "HTK/DatDao"
{
    Properties
    {
        [NoScaleOffset] _MatNa("Mặt nạ", 2D) = "black" {}
        [NoScaleOffset] _NetCo("Nét cọ", 2D) = "gray" {}
        _Vung("Góc và cỡ vùng (toạ độ Blender)", Vector) = (-84,-88,184,144)
        _Cat("Cát", Color) = (0.96,0.88,0.70,1)
        _Loi("Lối mòn", Color) = (0.91,0.79,0.58,1)
        _LoiToi("Lối mòn: chỗ trũng", Color) = (0.74,0.58,0.41,1)
        _Soi("Sỏi", Color) = (0.90,0.86,0.78,1)
        _Bong("Màu mảng tối", Color) = (0.50,0.58,0.80,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "HTKDao.hlsl"
        TEXTURE2D(_MatNa); SAMPLER(sampler_MatNa); TEXTURE2D(_NetCo); SAMPLER(sampler_NetCo);
        CBUFFER_START(UnityPerMaterial)
            float4 _Vung; half4 _Cat, _Loi, _LoiToi, _Soi, _Bong;
        CBUFFER_END
        float4 _HTKDenViTri; half4 _HTKDenMau;
        struct A { float4 pos:POSITION; float3 n:NORMAL; };
        ENDHLSL
        Pass
        {
            Name "ForwardLit" Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; float3 n:TEXCOORD1; half fog:TEXCOORD2; };
            V vert(A v) { V o; o.w = TransformObjectToWorld(v.pos.xyz); o.hcs = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(v.n); o.fog = ComputeFogFactor(o.hcs.z); return o; }
            /// Sỏi: mỗi ô một viên lệch tâm; trả về (phủ, sáng tối, sắc riêng)
            float3 Vien(float2 p, float thua)
            {
                float2 o = floor(p); float3 r = 0; float gan = 1e3;
                for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++)
                {
                    float2 c = o + float2(x, y); float a = DaoBam(c + 3.1), b = DaoBam(c + 17.7), s = DaoBam(c + 41.3); if (s > thua) continue;
                    float2 d = p - c - .22 - .56 * float2(a, b); float g = a * 6.28; d = float2(d.x * cos(g) - d.y * sin(g), d.x * sin(g) + d.y * cos(g)) * float2(1, 1.45); float R = .16 + .24 * b, k = length(d) / R;
                    if (k < gan) { gan = k; r = float3(1 - smoothstep(.86, 1, k), dot(d / R, float2(.5, .7)), a); }
                }
                return r;
            }
            half4 frag(V i):SV_Target
            {
                float2 xz = i.w.xz, uv = (float2(-i.w.x, -i.w.z) - _Vung.xy) / _Vung.zw; half4 m = SAMPLE_TEXTURE2D(_MatNa, sampler_MatNa, uv); float xa = length(_WorldSpaceCameraPos - i.w);
                half3 k1 = SAMPLE_TEXTURE2D(_NetCo, sampler_NetCo, xz * .21).rgb, k2 = SAMPLE_TEXTURE2D(_NetCo, sampler_NetCo, xz.yx * .067 + .3).rgb; half net = (k1.r + k2.r) - 1, soi_ = (k1.b + k2.g) - 1;
                half co = smoothstep(.2, .42, m.r + net * .3), lo = smoothstep(.38, .56, m.g + net * .28 - co * .1);
                // Cát, lối mòn có vệt chân đi và sỏi
                half3 cat = _Cat.rgb * (1 + net * .16) * lerp(half3(1,1,1), half3(1.04,1,.92), k2.g); half3 duong = lerp(_LoiToi.rgb, _Loi.rgb, smoothstep(.32, .95, m.g + soi_ * .35)) * (1 + net * .2);
                float gan = 1 - smoothstep(14, 34, xa); if (gan > 0) { float3 a = Vien(xz * 2.3, .34), b = Vien(xz * 5.7 + 5, .3); half3 da = _Soi.rgb * (.86 + .2 * a.z); float ria = smoothstep(.75, .3, m.g); half pa = a.x * gan * saturate(.35 + ria), pb = b.x * gan * .8;
                    duong = lerp(duong, _Loi.rgb * .82 * (1 + .25 * b.y), pb); duong *= 1 - .28 * gan * saturate(Vien(xz * 2.3 + float2(.05, .07), .34).x - a.x); duong = lerp(duong, da * (1 + .28 * a.y), pa); cat = lerp(cat, da * (1 + .2 * b.y), pb * .35); }
                half3 alb = lerp(cat, duong, lo);
                half3 cot = MauGocCo(xz) * (1 + net * .3); alb = lerp(alb, cot, co);
                // Mép nước: cát ướt sẫm lại
                alb *= lerp(half3(1,1,1), half3(.74,.72,.72), (1 - smoothstep(.12, .5, i.w.y + net * .12)) * (1 - co));
                alb *= 1 - .42 * m.a * lerp(1, .6, lo);
                float3 n = normalize(i.n); Light l = GetMainLight(TransformWorldToShadowCoord(i.w)); half ndl = dot(normalize(lerp(n, float3(0,1,0), .35)), l.direction), lit = smoothstep(-.05, .45, ndl + soi_ * .1) * l.shadowAttenuation * BongMay(xz);
                half3 amb = SampleSH(n), c = alb * lerp(_Bong.rgb * (amb * 1.05 + .08), l.color * lerp(.9, 1.06, saturate(ndl)) + amb * .32, lit);
                float3 den = _HTKDenViTri.xyz - i.w; float dd = length(den); c += alb * _HTKDenMau.rgb * (pow(saturate(1 - pow(dd / 13, 4)), 2) / (3.14159 * pow(max(dd, .3), 1.8)));
                return half4(MixFog(c, i.fog), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode"="DepthOnly" } ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(A v):SV_POSITION { return TransformObjectToHClip(v.pos.xyz); }
            half4 frag():SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode"="DepthNormals" } ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 hcs:SV_POSITION; float3 n:TEXCOORD0; };
            V vert(A v) { V o; o.hcs = TransformObjectToHClip(v.pos.xyz); o.n = TransformObjectToWorldNormal(v.n); return o; }
            half4 frag(V i):SV_Target { return half4(normalize(i.n), 0); }
            ENDHLSL
        }
    }
}
