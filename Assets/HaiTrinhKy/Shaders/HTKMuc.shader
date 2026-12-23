// Viền mực: vỏ của vật nở ra theo pháp tuyến, chỉ vẽ mặt trong. Độ dày theo khoảng cách tới máy quay.
Shader "HTK/Muc"
{
    Properties
    {
        _BaseColor("Màu mực", Color) = (0.063,0.059,0.090,1)
        _PerMeter("Dày trên mỗi mét xa", Float) = 0.0022
        _Min("Dày ít nhất", Float) = 0.016
        _Max("Dày nhiều nhất", Float) = 0.32
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Cull Front
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _BaseColor; float _PerMeter, _Min, _Max; CBUFFER_END
            struct V { float4 hcs:SV_POSITION; half fog:TEXCOORD0; };
            V vert(float4 p:POSITION, float3 n:NORMAL)
            {
                V o; float3 w = TransformObjectToWorld(p.xyz);
                w += TransformObjectToWorldNormal(n) * clamp(distance(w, _WorldSpaceCameraPos) * _PerMeter, _Min, _Max);
                o.hcs = TransformWorldToHClip(w); o.fog = ComputeFogFactor(o.hcs.z); return o;
            }
            half4 frag(V i):SV_Target { return half4(MixFog(_BaseColor.rgb, i.fog), 1); }
            ENDHLSL
        }
    }
}
