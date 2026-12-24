// Vật tự sáng theo màu đỉnh (lửa đèn, màn hình, kính): không nhận bóng, có thể trong suốt.
Shader "HTK/Sang"
{
    Properties
    {
        [MainTexture] _BaseMap("Texture", 2D) = "white" {}
        [HDR][MainColor] _BaseColor("Màu phủ", Color) = (1,1,1,1)
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Mặt vẽ", Float) = 0
        [Enum(UnityEngine.Rendering.BlendMode)] _Src("Trộn nguồn", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _Dst("Trộn đích", Float) = 0
        [Toggle] _ZWrite("Ghi độ sâu", Float) = 1
        _Mem("Mềm viền (khói bụi)", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Cull [_Cull] Blend [_Src] [_Dst] ZWrite [_ZWrite]
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial) float4 _BaseMap_ST; half4 _BaseColor; half _Cull, _Src, _Dst, _ZWrite, _Mem; CBUFFER_END
            struct A { float4 p:POSITION; float2 uv:TEXCOORD0; float3 n:NORMAL; half4 c:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 hcs:SV_POSITION; float2 uv:TEXCOORD0; half4 c:COLOR; half fog:TEXCOORD1; float3 n:TEXCOORD2; float3 w:TEXCOORD3; };
            V vert(A v) { V o; UNITY_SETUP_INSTANCE_ID(v); o.hcs = TransformObjectToHClip(v.p.xyz); o.uv = TRANSFORM_TEX(v.uv, _BaseMap); o.c = half4(SRGBToLinear(v.c.rgb), v.c.a); o.w = TransformObjectToWorld(v.p.xyz); o.n = TransformObjectToWorldNormal(v.n); o.fog = ComputeFogFactor(o.hcs.z); return o; }
            half4 frag(V i):SV_Target { half4 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv) * i.c * _BaseColor; if (_Mem > 0) { half d = saturate(dot(normalize(i.n), normalize(_WorldSpaceCameraPos - i.w))); c.a *= lerp(1, d * d * (1.5 - .5 * d), _Mem); } return half4(MixFog(c.rgb, i.fog), c.a); }
            ENDHLSL
        }
    }
}
