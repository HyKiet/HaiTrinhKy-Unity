// Vệt sáng cộng: _Kieu 0 = đường sáng chạy dần tới _Toi (uv.x dọc đường, uv.y ngang), 1 = quạt sáng quét theo đầu đường (uv.x góc, uv.y từ tâm ra rìa), 2 = cột sáng đứng (uv.y từ chân lên).
// Đẩy về phía máy quay một chút (_Nhac) để sóng không nuốt mất, còn đảo cao hơn thì vẫn che được.
Shader "HTK/VetSang"
{
    Properties { [HDR]_Mau("Màu", Color) = (1.6,1.05,0.42,1) _Manh("Độ mạnh", Range(0,4)) = 1 _Toi("Chạy tới", Range(0,1)) = 1 _Loe("Bừng lúc khép", Range(0,2)) = 0 _Kieu("Kiểu", Float) = 0 _Nhac("Nhấc về máy quay", Float) = 0 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+6" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Blend One One ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _Mau; float _Manh, _Toi, _Loe, _Kieu, _Nhac; CBUFFER_END
            struct V { float4 hcs:SV_POSITION; float2 uv:TEXCOORD0; };
            V vert(float4 p:POSITION, float2 uv:TEXCOORD0) { V o; float3 w = TransformObjectToWorld(p.xyz); w += normalize(_WorldSpaceCameraPos - w) * _Nhac; o.hcs = TransformWorldToHClip(w); o.uv = uv; return o; }
            half4 frag(V i):SV_Target
            {
                float t = _Time.y, a;
                if (_Kieu < .5)
                {
                    float y = abs(i.uv.y * 2 - 1), s = i.uv.x, sau = _Toi - s, dau = _Toi < .999 ? exp(-max(sau, 0) * 26) : 0, da = smoothstep(0, .006, sau) + step(.999, _Toi); da = saturate(da);
                    float loi = exp(-y * y * 70), quang = pow(saturate(1 - y), 2.6) * .30, chay = .78 + .22 * sin(s * 88 - t * 3.2);
                    a = da * (loi * chay * (1 + .8 * _Loe) + quang * (1 + 2.2 * dau + 1.8 * _Loe) + dau * exp(-y * y * 9) * 1.3);
                }
                else if (_Kieu < 1.5)
                {
                    float r = saturate(i.uv.y), sau = _Toi - i.uv.x, qua = step(0, sau); float quet = _Toi < .999 ? exp(-max(sau, 0) * 7) * qua : 0;
                    float gon = pow(.5 + .5 * sin(r * 34 - t * 2.6 + sin(i.uv.x * 25.13) * 1.5), 5) * .30;
                    a = quet * (.16 + .34 * r * r) + max(qua, step(.999, _Toi)) * (.02 + .12 * r * r * r + gon * r * .30) + _Loe * (.22 + .5 * exp(-pow((r - 1 + _Loe * .5) * 5, 2)));
                }
                else { float x = abs(i.uv.x * 2 - 1), y = saturate(i.uv.y); a = (exp(-x * x * 26) + pow(saturate(1 - x), 2) * .28) * pow(1 - y, 1.7) * smoothstep(0, .02, y) * (.86 + .14 * sin(y * 26 - t * 6)); }
                return half4(_Mau.rgb * (a * _Manh), 0);
            }
            ENDHLSL
        }
    }
}
