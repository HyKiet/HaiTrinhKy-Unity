// Gợi sóng vô tuyến trong màn mưa, chỉ trong vùng gần đầu phát.
Shader "HTK/MatSong"
{
    Properties { _Pha("Pha truyền", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+5" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Pha;
            CBUFFER_END
            struct V { float4 hcs:SV_POSITION; float2 xy:TEXCOORD0; };
            V vert(float4 p:POSITION, float2 uv:TEXCOORD0)
            {
                V o;
                o.hcs = TransformObjectToHClip(p.xyz);
                o.xy = (uv - .5) * float2(56,32) + float2(0,15);
                return o;
            }
            float Pulse(float radius, float phase)
            {
                float d = (radius - 28 * phase) / (.29 + radius * .019);
                float fade = smoothstep(0,.12,phase) * (1 - smoothstep(.26,1,phase));
                return fade * (.64 * exp2(-d*d*2.6) + .36 * exp2(-d*d*.12));
            }
            half4 frag(V i):SV_Target
            {
                float radius = length(i.xy);
                float fwd = i.xy.y / max(radius, .01);
                float angle = smoothstep(.38, .97, fwd);
                float mist = .78 + .14 * sin(i.xy.x * .73 + _Pha * 5) + .08 * sin(i.xy.x * 1.61 - _Pha * 8);
                float arc = Pulse(radius, _Pha * 1.35) + .66 * Pulse(radius, _Pha * 1.35 - .35);
                return half4(half3(.205,.32,.36) * (arc * angle * mist), 0);
            }
            ENDHLSL
        }
    }
}
