// Dải mảnh luôn quay mặt về máy quay, bay theo một đường cong. _Kieu 0: luồng gió bão, 1: tín hiệu Morse chạy trên không.
// Đỉnh nằm trên tim dải; normal: hướng đi; uv: (dọc 0..1, ngang 0..1); uv2: (hạt giống, nửa bề rộng, chiều dài mét).
Shader "HTK/DaiBay"
{
    Properties
    {
        [HDR]_Mau("Màu đầu", Color) = (0.55,0.80,0.95,1) [HDR]_Mau2("Màu cuối", Color) = (0.75,1.0,1.05,1) _Kieu("Kiểu", Float) = 0
        _Manh("Độ mạnh", Range(0,3)) = 0 _Dau("Đầu dải tới đâu", Float) = 1.3 _Duoi("Đuôi dải từ đâu", Float) = -0.3 _Toc("Tốc độ (m/s)", Float) = 14 _Lay("Biên độ uốn (m)", Float) = 0.12 _Ma("Mã Morse", 2D) = "white" {} _Nhip("Độ dài một vòng mã (m)", Float) = 60
    }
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
            TEXTURE2D(_Ma); SAMPLER(sampler_Ma);
            CBUFFER_START(UnityPerMaterial) half4 _Mau, _Mau2; float4 _Ma_ST; float _Kieu, _Manh, _Dau, _Duoi, _Toc, _Lay, _Nhip; CBUFFER_END
            struct A { float4 p:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; float3 k:TEXCOORD1; };
            struct V { float4 hcs:SV_POSITION; float2 uv:TEXCOORD0; float3 k:TEXCOORD1; half gan:TEXCOORD2; };
            float N(float x) { float i = floor(x), f = frac(x); f = f * f * (3 - 2 * f); return lerp(frac(sin(i * 127.1) * 43758.5), frac(sin((i + 1) * 127.1) * 43758.5), f); }
            V vert(A v)
            {
                V o; float3 w = TransformObjectToWorld(v.p.xyz), huong = TransformObjectToWorldDir(v.n); float x = v.uv.x * v.k.z, t = _Time.y;
                w.y += _Lay * sin(x * .42 - t * 5.1 + v.k.x * 40) * (1 + v.uv.x * 2); w.xz += float2(-huong.z, huong.x) * (_Lay * 1.6 * sin(x * .31 - t * 3.7 + v.k.x * 23));
                float3 nhin = _WorldSpaceCameraPos - w; float xa = length(nhin); float3 ben = normalize(cross(huong, nhin / max(xa, 1e-3)) + 1e-5); float nua = max(v.k.y, xa * .0011); // xa quá thì vẫn dày hơn một điểm ảnh, đỡ rung răng cưa
                w += ben * ((v.uv.y * 2 - 1) * nua); o.hcs = TransformWorldToHClip(w); o.uv = v.uv; o.k = v.k; o.gan = saturate((xa - 1.2) / 3.5) * saturate(v.k.y / nua + .15); return o;
            }
            half4 frag(V i):SV_Target
            {
                float u = i.uv.x, y = abs(i.uv.y * 2 - 1), t = _Time.y, x = u * i.k.z, g = i.k.x; float mem = 1 - y * y; mem *= mem;
                float hien = smoothstep(_Dau, _Dau - .16, u) * smoothstep(_Duoi, _Duoi + .14, u), dau = exp(-pow((u - _Dau + .05) * 22, 2)); half3 mau = lerp(_Mau.rgb, _Mau2.rgb, u); float k;
                if (_Kieu < .5)
                {
                    float vet = N(x * .11 - t * _Toc * .11 + g * 91), soi = N(x * .5 - t * _Toc * .62 + g * 37 + i.uv.y * 2.3); // từng quãng gió dài, trong đó là các sợi nhỏ
                    k = mem * smoothstep(.30, .85, vet) * (.35 + .9 * soi * soi) * hien + mem * dau * .40 * hien; k *= smoothstep(1, .80, u); // tan vào mây ở đầu kia
                }
                else
                {
                    float ma = SAMPLE_TEXTURE2D_LOD(_Ma, sampler_Ma, float2(frac((x - t * _Toc) / _Nhip), .5), 0).r; float loi = exp(-y * y * 42), quang = exp(-y * y * 5) * (1 - y); // lõi sáng của chấm và gạch, quầng mềm bọc ngoài
                    k = (ma * (loi * 1.5 + quang * .42) + .05 * quang + .10 * loi) * hien + dau * quang * 1.5 * hien;
                }
                return half4(mau * (k * _Manh * i.gan), 0);
            }
            ENDHLSL
        }
    }
}
