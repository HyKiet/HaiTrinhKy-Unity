// Luồng sáng chiếu từ mặt máy tính bảng lên người đối thoại. uv.y: 0 ở mặt máy, 1 ở chỗ người đứng; uv.x: ngang luồng.
Shader "HTK/TiaChieu"
{
    Properties { [HDR]_Mau("Màu", Color) = (0.35,1.25,1.45,1) _Manh("Độ mạnh", Range(0,3)) = 0 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+4" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Blend One One ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _Mau; half _Manh; CBUFFER_END
            struct V { float4 hcs:SV_POSITION; float2 uv:TEXCOORD0; };
            V vert(float4 p:POSITION, float2 uv:TEXCOORD0) { V o; o.hcs = TransformObjectToHClip(p.xyz); o.uv = uv; return o; }
            half4 frag(V i):SV_Target
            {
                float x = saturate(i.uv.x), y = saturate(i.uv.y), t = _Time.y; // mép tam giác có thể lố quá 1, pow số âm là cháy trắng cả màn hình
                float soc = 0.45 + 0.35 * sin(x * 43 + t * 2.1) * sin(x * 17 - t * 1.3) + 0.35 * pow(0.5 + 0.5 * sin(x * 71 - t * 3.3), 6); // các sợi sáng dọc luồng
                float song = 0.75 + 0.45 * pow(0.5 + 0.5 * sin(y * 20 - t * 9), 4); // nhịp sáng chạy từ máy ra
                float mep = smoothstep(0, 0.10, x) * smoothstep(1, 0.90, x), xa = pow(1 - y, 1.6) * 0.9 + 0.10 * smoothstep(1, 0.8, y);
                return half4(_Mau.rgb * (_Manh * soc * song * mep * xa * smoothstep(0, 0.02, y)), 0);
            }
            ENDHLSL
        }
    }
}
