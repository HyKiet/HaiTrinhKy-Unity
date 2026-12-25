// Cụm bụi mềm kiểu vẽ tay cho hệ hạt: mép gợn, phía trên sáng, phía dưới ngả lạnh. Màu và độ đậm lấy từ màu đỉnh của hạt.
Shader "HTK/Bui"
{
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            struct A { float4 p:POSITION; float2 uv:TEXCOORD0; half4 c:COLOR; };
            struct V { float4 hcs:SV_POSITION; float2 uv:TEXCOORD0; half4 c:COLOR; float fog:TEXCOORD1; float sau:TEXCOORD2; };
            V vert(A v) { V o; float3 w = TransformObjectToWorld(v.p.xyz); o.hcs = TransformWorldToHClip(w); o.uv = v.uv * 2 - 1; o.c = half4(SRGBToLinear(v.c.rgb), v.c.a); o.fog = ComputeFogFactor(o.hcs.z); o.sau = -TransformWorldToView(w).z; return o; }
            half4 frag(V i):SV_Target
            {
                float r = length(i.uv), a = atan2(i.uv.y, i.uv.x); float mep = .8 + .09 * sin(a * 5 + i.sau) + .06 * sin(a * 8 - 1.7);
                float d = smoothstep(mep, mep * .45, r); float canh = LinearEyeDepth(SampleSceneDepth(i.hcs.xy / _ScaledScreenParams.xy), _ZBufferParams) - i.sau; d *= saturate(canh * 2.2);
                half3 m = i.c.rgb * lerp(half3(.74, .78, .9), half3(1.08, 1.05, 1), smoothstep(-.6, .5, i.uv.y));
                return half4(MixFog(m, i.fog), d * i.c.a);
            }
            ENDHLSL
        }
    }
}
