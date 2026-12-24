// Tán lá stylized: từng mảnh lá cắt theo ảnh T_La, sáng ở đỉnh cụm và đậm dần xuống đáy, nắng xuyên qua lá.
// Màu đỉnh là số liệu (Tools/dung-cay.py): R = đáy tới đỉnh cụm, G = sắc riêng từng cụm (1 = hoa), B = độ lay gió.
Shader "HTK/La"
{
    Properties
    {
        [NoScaleOffset] _BaseMap("Ảnh lá", 2D) = "white" {}
        _Sang1("Sắc 1: đỉnh cụm", Color) = (0.77,0.86,0.33,1)
        _Toi1("Sắc 1: đáy cụm", Color) = (0.10,0.42,0.30,1)
        _Sang2("Sắc 2: đỉnh cụm", Color) = (0.50,0.80,0.42,1)
        _Toi2("Sắc 2: đáy cụm", Color) = (0.05,0.34,0.36,1)
        _Hoa("Màu hoa", Color) = (1,0.72,0.80,1)
        _LoangCay("Khác nhau giữa các cây", Range(0,1)) = 0.8
        _LoangCum("Khác nhau giữa các cụm", Range(0,1)) = 0.35
        _Cat("Ngưỡng cắt lá", Range(0,1)) = 0.4
        _Xuyen("Nắng xuyên lá", Range(0,1)) = 0.45
        _Gio("Gió lay (m)", Range(0,0.6)) = 0.09
    }
    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" }
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "HTKDao.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        CBUFFER_START(UnityPerMaterial)
            half4 _Sang1, _Toi1, _Sang2, _Toi2, _Hoa; half _LoangCay, _LoangCum, _Cat, _Xuyen; float _Gio;
        CBUFFER_END
        struct A { float4 pos:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; half4 col:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
        float3 World(A v)
        {
            float3 w = TransformObjectToWorld(v.pos.xyz); float t = _Time.y, k = _Gio * v.col.b;
            w.x += k * (sin(t * 1.5 + w.x * 0.4 + w.z * 0.3) + 0.35 * sin(t * 3.7 + w.z * 1.9 + w.y * 1.3));
            w.z += k * 0.7 * sin(t * 1.2 + w.z * 0.5 + w.y * 0.8);
            w.y += k * 0.25 * sin(t * 2.6 + (w.x + w.z) * 1.4);
            // Đảo chương 2 có gió thật: tán nghiêng và rung theo cùng luồng gió với cỏ
            w.xz += _HTKGio.xy * v.col.b * _HTKGio.z * (0.10 + 0.34 * LuongGio(w.xz)) + _HTKGio.z * v.col.b * 0.07 * float2(sin(t * 7 + w.y * 3 + w.z), sin(t * 6.1 + w.x * 2.3));
            return w;
        }
        void CatLa(float2 uv) { clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv).a - _Cat); }
        // Lá sát ống kính tan dần để không che người chơi
        void CatGan(float4 hcs) { clip(saturate((hcs.w - 1.0) / 2.4) - frac(52.9829189 * frac(dot(floor(hcs.xy), float2(0.06711056, 0.00583715)))) * 0.99 - 0.005); }
        ENDHLSL

        Pass
        {
            Name "ForwardLit" Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; float3 n:TEXCOORD1; float2 uv:TEXCOORD2; half3 col:COLOR; half fog:TEXCOORD3; half cay:TEXCOORD4; };
            V vert(A v)
            {
                V o; UNITY_SETUP_INSTANCE_ID(v); o.w = World(v); o.hcs = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(v.n); o.uv = v.uv; o.col = v.col.rgb; o.fog = ComputeFogFactor(o.hcs.z);
                float3 g = GetObjectToWorldMatrix()._m03_m13_m23; o.cay = frac(sin(dot(floor(g.xz * 4), float2(12.9898, 78.233))) * 43758.5453); return o;
            }
            half4 frag(V i):SV_Target
            {
                half4 la = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv); clip(la.a - _Cat); CatGan(i.hcs);
                half hoa = step(0.92, i.col.g), sac = saturate(lerp(0.5, i.cay, _LoangCay) + (min(i.col.g, 0.8) / 0.8 - 0.5) * 2 * _LoangCum);
                half r = saturate(i.col.r); half3 dinh = lerp(_Sang1.rgb, _Sang2.rgb, sac), day = lerp(_Toi1.rgb, _Toi2.rgb, sac);
                half3 alb = lerp(day, dinh, r) * (0.62 + 0.42 * la.r); alb = lerp(alb, _Hoa.rgb * (0.55 + 0.5 * r) * la.r, hoa);
                float3 n = normalize(i.n), v = normalize(GetWorldSpaceViewDir(i.w));
                Light l = GetMainLight(TransformWorldToShadowCoord(i.w));
                half ndl = dot(n, l.direction), lit = smoothstep(-0.35, 0.55, ndl) * lerp(0.25, 1, l.shadowAttenuation) * BongMay(i.w.xz);
                half3 amb = SampleSH(n);
                half3 c = alb * lerp(half3(0.62,0.74,0.88) * (amb * 1.05 + 0.1), l.color * 0.98 + amb * 0.32, lit);
                // Ngược nắng: lá mỏng ở mép tán sáng vàng lên
                c += dinh * l.color * (_Xuyen * pow(saturate(dot(v, -l.direction)), 3) * r * lerp(0.3, 1, l.shadowAttenuation));
                return half4(MixFog(c, i.fog), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster" Tags { "LightMode"="ShadowCaster" } ZWrite On ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            float3 _LightDirection, _LightPosition;
            struct V { float4 hcs:SV_POSITION; float2 uv:TEXCOORD0; };
            V vert(A v)
            {
                V o; UNITY_SETUP_INSTANCE_ID(v); float3 w = World(v), huong = _LightDirection;
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                huong = normalize(_LightPosition - w);
                #endif
                float4 c = TransformWorldToHClip(ApplyShadowBias(w, huong, huong));
                #if UNITY_REVERSED_Z
                c.z = min(c.z, UNITY_NEAR_CLIP_VALUE);
                #else
                c.z = max(c.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                o.hcs = c; o.uv = v.uv; return o;
            }
            half4 frag(V i):SV_Target { CatLa(i.uv); return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode"="DepthOnly" } ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct V { float4 hcs:SV_POSITION; float2 uv:TEXCOORD0; };
            V vert(A v) { V o; UNITY_SETUP_INSTANCE_ID(v); o.hcs = TransformWorldToHClip(World(v)); o.uv = v.uv; return o; }
            half4 frag(V i):SV_Target { CatLa(i.uv); CatGan(i.hcs); return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode"="DepthNormals" } ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct V { float4 hcs:SV_POSITION; float3 n:TEXCOORD0; float2 uv:TEXCOORD1; };
            V vert(A v) { V o; UNITY_SETUP_INSTANCE_ID(v); o.hcs = TransformWorldToHClip(World(v)); o.n = TransformObjectToWorldNormal(v.n); o.uv = v.uv; return o; }
            half4 frag(V i):SV_Target { CatLa(i.uv); CatGan(i.hcs); return half4(normalize(i.n), 0); }
            ENDHLSL
        }
    }
}
