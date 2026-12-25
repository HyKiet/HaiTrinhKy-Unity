// Mưa trên cửa kính Phòng Lưu trữ trong đêm mất điện: vệt mưa xiên ngoài trời, giọt đọng và giọt chảy trên kính. Tia chớp (_Chop) làm tất cả sáng bừng.
Shader "HTK/MuaKinh"
{
    Properties { _Mau("Màu nước", Color) = (0.42,0.60,0.92,1) _Chop("Tia chớp", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-20" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Blend One One ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _Mau; float _Chop; CBUFFER_END
            struct V { float4 hcs:SV_POSITION; float2 uv:TEXCOORD0; };
            V vert(float4 p:POSITION, float2 uv:TEXCOORD0) { V o; o.hcs = TransformObjectToHClip(p.xyz); o.uv = uv; return o; }
            float N(float2 p) { p = frac(p * float2(.1031, .1130)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x); }
            half4 frag(V i):SV_Target
            {
                float t = _Time.y; float2 u = i.uv * float2(3.1, 2); half v = 0;
                // Mưa ngoài trời: vệt mảnh, xiên theo gió, lớp xa nhanh và mờ hơn
                [unroll] for (int k = 0; k < 2; k++) { float2 q = float2(u.x + u.y * .22, u.y) * (k ? float2(26, 1.1) : float2(15, .8)); float c = floor(q.x), r = N(float2(c, k * 7 + 3)); q.y += t * (3.2 + 1.6 * r) + r * 11; float d = abs(frac(q.x) - .5 - (r - .5) * .6), o = N(float2(c, floor(q.y))); v += smoothstep(.10, 0, d) * smoothstep(0, .25, frac(q.y)) * smoothstep(.8, .3, frac(q.y)) * step(.45, o) * (k ? .16 : .26); }
                // Giọt chảy trên kính: mỗi cột một giọt, đuôi mảnh còn đọng lại phía trên
                [unroll] for (int j = 0; j < 2; j++) { float2 q = u * (j ? float2(9, 2.2) : float2(5.5, 1.5)); float c = floor(q.x), r = N(float2(c + j * 31, 5)); q.y += t * (.16 + .34 * r) + .10 * sin(t * (1.1 + r) + c) + r * 9; float2 o = float2(c, floor(q.y)), f = frac(q); float x = .5 + (N(o + j * 17) - .5) * .5 + .05 * sin(f.y * 9 + r * 6), co = .5 + .5 * N(o + 9); float2 g = (f - float2(x, .26)) * float2(1, j ? 4.1 : 3.7); v += smoothstep(.13, .04, length(g)) * .55 * co + smoothstep(.045, 0, abs(f.x - x)) * smoothstep(.26, .34, f.y) * smoothstep(.95, .4, f.y) * .20 * co; }
                // Giọt nhỏ đọng im, lấp lánh
                { float2 q = u * 15, o = floor(q), f = frac(q) - .5 - (float2(N(o), N(o + 5)) - .5) * .6; v += smoothstep(.16, .05, length(f)) * step(.62, N(o + 11)) * .22; }
                return half4(_Mau.rgb * v * (.42 + 2.6 * _Chop), 1);
            }
            ENDHLSL
        }
    }
}
