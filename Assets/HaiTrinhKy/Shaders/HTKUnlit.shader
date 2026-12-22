// Vòm trời và mũi tên chỉ việc: không nhận ánh sáng, không sương.
Shader "HTK/Unlit"
{
    Properties { [MainTexture] _BaseMap("Texture", 2D) = "white" {} [HDR][MainColor] _BaseColor("Màu", Color) = (1,1,1,1) [Enum(UnityEngine.Rendering.CullMode)] _Cull("Mặt vẽ", Float) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Cull [_Cull]
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial) float4 _BaseMap_ST; half4 _BaseColor; half _Cull; CBUFFER_END
            struct V { float4 hcs:SV_POSITION; float2 uv:TEXCOORD0; float3 n:TEXCOORD1; };
            V vert(float4 p:POSITION, float2 uv:TEXCOORD0, float3 n:NORMAL) { V o; o.hcs = TransformObjectToHClip(p.xyz); o.uv = uv * _BaseMap_ST.xy + _BaseMap_ST.zw; o.n = TransformObjectToWorldNormal(n); return o; }
            half4 frag(V i):SV_Target { return SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv) * _BaseColor; }
            ENDHLSL
        }
    }
}
