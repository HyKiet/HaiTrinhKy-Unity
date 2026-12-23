// Người hiện hình qua màn chiếu của Diễn đàn: bóng mực xanh, viền sáng, vạch quét ngang. _Hien 0 = tan hết.
Shader "HTK/BongMuc"
{
    Properties { [HDR]_BaseColor("Màu viền", Color) = (0.55,1.5,1.7,1) _Muc("Màu mực", Color) = (0.03,0.10,0.16,1) _Hien("Hiện (0 tan, 1 rõ)", Range(0,1)) = 1 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Pass { Name "Sau" Tags { "LightMode"="SRPDefaultUnlit" } ZWrite On ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _BaseColor, _Muc; half _Hien; CBUFFER_END
            float4 vert(float4 p:POSITION):SV_POSITION { return TransformObjectToHClip(p.xyz); }
            half4 frag():SV_Target { clip(_Hien - 0.02); return 0; }
            ENDHLSL }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Blend SrcAlpha OneMinusSrcAlpha ZWrite Off ZTest LEqual
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _BaseColor, _Muc; half _Hien; CBUFFER_END
            struct A { float4 p:POSITION; float3 n:NORMAL; half4 c:COLOR; };
            struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; float3 n:TEXCOORD1; half s:TEXCOORD2; };
            V vert(A v)
            {
                V o; o.w = TransformObjectToWorld(v.p.xyz); float g = step(0.985, frac(sin(floor(o.w.y * 14) * 12.9 + floor(_Time.y * 9) * 7.1) * 437.5)); o.w.x += g * 0.035;
                o.hcs = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(v.n); o.s = dot(SRGBToLinear(v.c.rgb), half3(0.3,0.6,0.1)); return o;
            }
            half4 frag(V i):SV_Target
            {
                float r = frac(52.98 * frac(dot(floor(i.hcs.xy), float2(0.0671, 0.00584)))); clip(_Hien * 1.02 - r * step(_Hien, 0.99) - 0.01);
                float3 n = normalize(i.n), v = normalize(GetWorldSpaceViewDir(i.w)); half f = pow(1 - saturate(dot(n, v)), 2.2), q = 0.82 + 0.18 * sin(i.w.y * 210 - _Time.y * 7);
                half3 c = lerp(_Muc.rgb, _BaseColor.rgb * 0.62, i.s) * (0.75 + 0.4 * saturate(n.y * 0.5 + 0.5)) + _BaseColor.rgb * f * 0.9;
                return half4(c * q, saturate(0.86 + f) * (0.35 + 0.65 * saturate(i.w.y * 2.2)));
            }
            ENDHLSL
        }
    }
}
