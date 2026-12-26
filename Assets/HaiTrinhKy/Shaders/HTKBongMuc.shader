// Người hiện hình qua màn chiếu của Diễn đàn: giữ màu thật của nhân vật, hai mảng sáng tối, viền lam và vạch quét mảnh cho biết là hình chiếu.
// _Hien 0 = chưa có gì, 1 = rõ hẳn; ở giữa thì người dựng lên từ chân tới đầu, mép đang dựng cháy sáng và vỡ hạt vuông. _Khoang: cao độ chân, chiều cao (tọa độ thế giới).
Shader "HTK/BongMuc"
{
    Properties { [HDR]_BaseColor("Màu viền", Color) = (0.55,1.5,1.7,1) _Muc("Màu mực", Color) = (0.03,0.10,0.16,1) _Hien("Hiện (0 tan, 1 rõ)", Range(0,1)) = 1 _Khoang("Chân, chiều cao", Vector) = (0.12,1.8,0,0) }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial) half4 _BaseColor, _Muc; half _Hien; float4 _Khoang; CBUFFER_END
        float Bam(float2 p) { return frac(52.98 * frac(dot(p, float2(0.0671, 0.00584) * 7.3))); }
        half DangDung() { return step(0.001, _Hien) * step(_Hien, 0.999); }
        // Nhiễu sóng: vài dải ngang lệch sang bên, nhiều lúc đang dựng, thỉnh thoảng một nháy khi đã yên
        float3 Lech(float3 w)
        {
            float nhay = max(DangDung() * (1 - _Hien * 0.6), step(0.985, frac(_Time.y * 0.17)) * 0.35), g = Bam(float2(floor(w.y * 24), floor(_Time.y * 15)));
            w.x += (g > 0.72 ? (g - 0.86) * 0.95 : 0) * nhay; return w;
        }
        // Khoảng cách tới mép đang dựng, âm là chưa dựng tới
        float Mep(float3 w)
        {
            if (_Hien > 0.999) return 1; float y = (w.y - _Khoang.x) / _Khoang.y, o = Bam(floor(float2(w.x + w.z * 0.6, w.y) * 46) + floor(_Time.y * 12)); return _Hien * 1.22 - 0.11 - y - o * o * 0.11;
        }
        ENDHLSL
        Pass { Name "Sau" Tags { "LightMode"="SRPDefaultUnlit" } ZWrite On ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; };
            V vert(float4 p:POSITION) { V o; o.w = Lech(TransformObjectToWorld(p.xyz)); o.hcs = TransformWorldToHClip(o.w); return o; }
            half4 frag(V i):SV_Target { clip(Mep(i.w)); return 0; }
            ENDHLSL }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Blend SrcAlpha OneMinusSrcAlpha ZWrite Off ZTest LEqual
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct A { float4 p:POSITION; float3 n:NORMAL; half4 c:COLOR; };
            struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; float3 n:TEXCOORD1; half3 c:TEXCOORD2; };
            V vert(A v)
            {
                V o; o.w = Lech(TransformObjectToWorld(v.p.xyz));
                o.hcs = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(v.n); o.c = SRGBToLinear(v.c.rgb); return o;
            }
            half4 frag(V i):SV_Target
            {
                float m = Mep(i.w); clip(m);
                float3 n = normalize(i.n), v = normalize(GetWorldSpaceViewDir(i.w)); half f = pow(1 - saturate(dot(n, v)), 3), q = 0.955 + 0.045 * sin(i.w.y * 330 - _Time.y * 5);
                // Nắng giả từ bên phải phía trước, mép sáng tối mềm; mảng tối ngả lam như mọi vật trong game
                half s = smoothstep(-0.08, 0.34, dot(n, normalize(float3(-0.45, 0.62, -0.64)))), b = smoothstep(0.35, 0.95, dot(reflect(-v, n), normalize(float3(-0.45, 0.62, -0.64))));
                half3 c = i.c * lerp(half3(0.40, 0.55, 0.86), half3(1.28, 1.16, 1.0), s) + i.c * b * 0.25 + _Muc.rgb * 0.15 + _BaseColor.rgb * f * 0.27;
                half quet = smoothstep(0.985, 1, sin(i.w.y * 2.1 - _Time.y * 1.4)); c += _BaseColor.rgb * quet * 0.09;
                // Vừa dựng xong thì còn là khối ánh sáng lam, một nhịp sau mới ngả về màu thật
                half dung = DangDung(), tre = exp(-m * 5) * dung, chay = exp(-m * 26) * dung; c = lerp(c, _BaseColor.rgb * (0.30 + 0.45 * s + 0.6 * f), tre) + _BaseColor.rgb * chay * 1.9;
                return half4(c * q, 0.25 + 0.75 * saturate(i.w.y * 3));
            }
            ENDHLSL
        }
    }
}
