// Người hiện hình qua màn chiếu của Diễn đàn: giữ màu thật của nhân vật, hai mảng sáng tối, viền lam và vạch quét mảnh cho biết là hình chiếu. _Hien 0 = tan hết.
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
            struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; float3 n:TEXCOORD1; half3 c:TEXCOORD2; };
            V vert(A v)
            {
                V o; o.w = TransformObjectToWorld(v.p.xyz);
                o.hcs = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(v.n); o.c = SRGBToLinear(v.c.rgb); return o;
            }
            half4 frag(V i):SV_Target
            {
                float r = frac(52.98 * frac(dot(floor(i.hcs.xy), float2(0.0671, 0.00584)))); clip(_Hien * 1.02 - r * step(_Hien, 0.99) - 0.01);
                float3 n = normalize(i.n), v = normalize(GetWorldSpaceViewDir(i.w)); half f = pow(1 - saturate(dot(n, v)), 3), q = 0.955 + 0.045 * sin(i.w.y * 330 - _Time.y * 5);
                // Nắng giả từ bên phải phía trước, mép sáng tối mềm; mảng tối ngả lam như mọi vật trong game
                half s = smoothstep(-0.08, 0.34, dot(n, normalize(float3(-0.45, 0.62, -0.64)))), b = smoothstep(0.35, 0.95, dot(reflect(-v, n), normalize(float3(-0.45, 0.62, -0.64))));
                half3 c = i.c * lerp(half3(0.40, 0.55, 0.86), half3(1.28, 1.16, 1.0), s) + i.c * b * 0.25 + _Muc.rgb * 0.15 + _BaseColor.rgb * f * 0.27;
                half quet = smoothstep(0.985, 1, sin(i.w.y * 2.1 - _Time.y * 1.4)); c += _BaseColor.rgb * quet * 0.09;
                return half4(c * q, 0.25 + 0.75 * saturate(i.w.y * 3));
            }
            ENDHLSL
        }
    }
}
