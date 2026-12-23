// Vật thể low-poly tô kiểu vẽ tay: hai mảng sáng tối, bóng ngả lạnh, viền sáng nhẹ.
// Màu = texture × màu đỉnh × _BaseColor (màu đỉnh trong FBX là sRGB nên phải đổi sang linear).
Shader "HTK/Stylized"
{
    Properties
    {
        [MainTexture] _BaseMap("Texture", 2D) = "white" {}
        [MainColor] _BaseColor("Màu phủ", Color) = (1,1,1,1)
        _ShadeTint("Màu mảng tối", Color) = (0.50,0.56,0.76,1)
        _Edge("Vị trí mép sáng tối", Range(-0.5,0.8)) = 0.12
        _Soft("Độ mềm mép", Range(0.01,0.6)) = 0.12
        _Rim("Viền sáng", Range(0,1)) = 0.18
        _Wind("Gió lay (m)", Range(0,0.6)) = 0
        _WindFrom("Gió lay từ độ cao (m)", Float) = 0.5
        [Toggle(_FLATUP)] _FlatUp("Mặt đất: coi như phẳng", Float) = 0
        _Tan("Tan biến (0 rõ, 1 mất hẳn)", Range(0,1)) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Mặt vẽ", Float) = 2
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Cull [_Cull]
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST; half4 _BaseColor; half4 _ShadeTint;
            half _Edge; half _Soft; half _Rim; float _Wind; float _WindFrom; half _FlatUp; half _Cull; half _Tan;
        CBUFFER_END
        // Đèn dầu trong phòng (HTK.AnhSang đặt); mặc định bằng 0 nên cảnh ngoài trời không đổi
        float4 _HTKDenViTri; half4 _HTKDenMau;
        struct A { float4 pos:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; half4 col:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
        float3 World(A v)
        {
            float3 w = TransformObjectToWorld(v.pos.xyz);
            if (_Wind > 0)
            {
                float k = saturate((w.y - GetObjectToWorldMatrix()._m13 - _WindFrom) * 0.35) * _Wind;
                float t = _Time.y;
                w.x += k * (sin(t * 1.7 + w.x * 0.45 + w.z * 0.3) + 0.4 * sin(t * 3.9 + w.z * 1.7));
                w.z += k * 0.6 * sin(t * 1.3 + w.z * 0.5);
            }
            return w;
        }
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
            #pragma shader_feature_local _FLATUP
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; float3 n:TEXCOORD1; float2 uv:TEXCOORD2; half4 col:COLOR; half fog:TEXCOORD3; UNITY_VERTEX_OUTPUT_STEREO };
            V vert(A v)
            {
                V o; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.w = World(v); o.hcs = TransformWorldToHClip(o.w);
                o.n = TransformObjectToWorldNormal(v.n); o.uv = TRANSFORM_TEX(v.uv, _BaseMap);
                o.col = half4(SRGBToLinear(v.col.rgb), 1); o.fog = ComputeFogFactor(o.hcs.z);
                return o;
            }
            half4 frag(V i, bool face:SV_IsFrontFace):SV_Target
            {
                // Tan biến bằng lưới chấm: không phải chuyển vật liệu sang trong suốt
                if (_Tan > 0) clip(frac(52.9829189 * frac(dot(floor(i.hcs.xy), float2(0.06711056, 0.00583715)))) - _Tan);
                half3 alb = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * i.col.rgb * _BaseColor.rgb;
                float3 n = normalize(i.n) * (face ? 1 : -1);
                #ifdef _FLATUP
                n = normalize(lerp(n, float3(0,1,0), 0.8));
                #endif
                Light l = GetMainLight(TransformWorldToShadowCoord(i.w));
                half ndl = dot(n, l.direction);
                half lit = smoothstep(_Edge - _Soft, _Edge + _Soft, ndl);
                lit *= lerp(1, l.shadowAttenuation, 0.94);
                half ao = 1;
                #ifdef _SCREEN_SPACE_OCCLUSION
                ao = GetScreenSpaceAmbientOcclusion(GetNormalizedScreenSpaceUV(i.hcs)).indirectAmbientOcclusion;
                #endif
                half3 amb = SampleSH(n);
                half3 shade = alb * _ShadeTint.rgb * (amb * 1.05 + 0.10);
                half3 light = alb * (l.color * lerp(0.86, 1.04, saturate(ndl)) + amb * 0.32);
                half3 c = lerp(shade, light, lit) * lerp(0.62, 1, ao);
                float3 toDen = _HTKDenViTri.xyz - i.w; float dDen = length(toDen);
                c += alb * _HTKDenMau.rgb * (pow(saturate(1 - pow(dDen / 13, 4)), 2) / (3.14159 * pow(max(dDen, 0.3), 1.8))) * (0.35 + 0.65 * smoothstep(-0.1, 0.4, dot(n, toDen / max(dDen, 0.01))));
                float3 v = normalize(GetWorldSpaceViewDir(i.w));
                half rim = pow(1 - saturate(dot(n, v)), 4) * _Rim * (0.35 + 0.65 * lit);
                c += rim * l.color * (alb * 0.6 + 0.2);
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
            float3 _LightDirection;
            float4 vert(A v):SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(v);
                float4 c = TransformWorldToHClip(ApplyShadowBias(World(v), TransformObjectToWorldNormal(v.n), _LightDirection));
                #if UNITY_REVERSED_Z
                c.z = min(c.z, UNITY_NEAR_CLIP_VALUE);
                #else
                c.z = max(c.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return c;
            }
            half4 frag():SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode"="DepthOnly" } ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            float4 vert(A v):SV_POSITION { UNITY_SETUP_INSTANCE_ID(v); return TransformWorldToHClip(World(v)); }
            half4 frag():SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode"="DepthNormals" } ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct V { float4 hcs:SV_POSITION; float3 n:TEXCOORD0; };
            V vert(A v) { V o; UNITY_SETUP_INSTANCE_ID(v); o.hcs = TransformWorldToHClip(World(v)); o.n = TransformObjectToWorldNormal(v.n); return o; }
            half4 frag(V i):SV_Target { return half4(normalize(i.n), 0); }
            ENDHLSL
        }
    }
}
