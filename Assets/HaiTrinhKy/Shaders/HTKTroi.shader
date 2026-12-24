// Vòm trời vẽ tay của chương 2: chuyển sắc ba tầng, dãy cumulus sát chân trời, mây nhỏ, mây tơ trên cao; _Phu kéo mây dông phủ kín. Màu do DaoTram.cs đặt theo thời tiết.
Shader "HTK/Troi"
{
    Properties
    {
        [NoScaleOffset] _May("Mây (Tools/dung-troi.py)", 2D) = "black" {}
        _Dinh("Đỉnh trời", Color) = (0.12,0.38,0.80,1)
        _Giua("Giữa trời", Color) = (0.31,0.62,0.92,1)
        _Chan("Chân trời", Color) = (0.75,0.90,0.95,1)
        _MayS("Mây: chỗ sáng", Color) = (1,1,1,1)
        _MayT("Mây: chỗ tối", Color) = (0.62,0.74,0.90,1)
        _NangMau("Quầng nắng", Color) = (1,0.93,0.75,1)
        _NangHuong("Hướng nắng", Vector) = (0,1,0,0)
        _Phu("Mây dông phủ", Range(0,1)) = 0
        _Troi("Quãng mây trôi", Float) = 0
        _Xoay("Xoay vòm", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "HTKDao.hlsl"
            TEXTURE2D(_May); SAMPLER(sampler_May); half4 _Dinh, _Giua, _Chan, _MayS, _MayT, _NangMau; float4 _NangHuong; float _Phu, _Troi, _Xoay, _HTKChop;
            struct V { float4 hcs:SV_POSITION; float3 d:TEXCOORD0; };
            V vert(float4 p:POSITION) { V o; o.hcs = TransformObjectToHClip(p.xyz); o.d = p.xyz; return o; }
            float Fbm(float2 p) { return DaoOn(p) * .5 + DaoOn(p * 2.1 + 3) * .27 + DaoOn(p * 4.3 + 7) * .15 + DaoOn(p * 8.9 + 1) * .08; }
            half4 May(float u, float v) { v = clamp(v, .002, .998); u = frac(u); return SAMPLE_TEXTURE2D_LOD(_May, sampler_May, float2(u, v), 0); }
            half4 frag(V i):SV_Target
            {
                float3 d = normalize(i.d); float cao = degrees(asin(clamp(d.y, -1, 1))), goc = atan2(d.x, d.z) / 6.28318 + _Xoay; half3 c = lerp(_Chan.rgb, _Giua.rgb, smoothstep(0, 16, cao)); c = lerp(c, _Dinh.rgb, smoothstep(10, 62, cao));
                float nang = saturate(dot(d, normalize(_NangHuong.xyz))); half3 quang = _NangMau.rgb * (pow(nang, 7) * .22 + pow(nang, 60) * .4); c += quang * (1 - _Phu);
                float2 p = d.xz / (max(d.y, 0) + .16);
                // Mây tơ: vệt dài mảnh như quệt cọ khô
                float to = Fbm(float2(dot(p, float2(.8,.6)) * .5 + _Troi * .6, dot(p, float2(-.6,.8)) * 3.1 + Fbm(p * .7) * 2)); to = smoothstep(.5, .86, to) * smoothstep(12, 34, cao) * (1 - _Phu); c = lerp(c, _MayS.rgb, to * .5);
                half4 b = May(goc * 3 + _Troi * .5 + .13, (cao - 9) / 34); half a2 = b.a * step(9, cao) * (1 - .6 * _Phu); half3 m2 = lerp(_MayT.rgb, _MayS.rgb, smoothstep(.12, .9, b.b)); c = lerp(c, m2 + quang * .5, a2 * .96);
                half4 a = May(goc * 2 + _Troi * .2, cao / 41); half a1 = a.g * step(0, cao); half3 m1 = lerp(_MayT.rgb, _MayS.rgb, smoothstep(.1, .88, a.r)); m1 = lerp(m1, _Chan.rgb, .5 * (1 - smoothstep(0, 13, cao))); c = lerp(c, m1 + quang * .6, a1);
                // Mây dông: tầng cuộn thấp, sáng lên khi có chớp
                if (_Phu > 0) { float2 q = p * .42 + float2(_Troi * 2.2, _Troi * .9); float f = Fbm(q + Fbm(q * 1.7 + _Troi) * 1.3), kin = smoothstep(.98 - _Phu * .85, 1.18 - _Phu * .7, f + .22) * smoothstep(-1, 9, cao); half3 md = lerp(_MayT.rgb, _MayS.rgb, smoothstep(.36, .8, Fbm(q * 1.4 + 5 + f))); md = lerp(md, _Chan.rgb, .55 * (1 - smoothstep(3, 24, cao))); c = lerp(c, md, kin * .96); c += half3(.55,.66,.95) * (_HTKChop * _HTKChop) * (.12 + .8 * pow(f, 2.2)); }
                c = lerp(_Chan.rgb, c, smoothstep(-1.2, 1.6, cao)); return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
