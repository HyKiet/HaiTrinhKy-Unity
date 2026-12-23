// Con số khối nổi trong tủ kính: lúc đang soi chỉ lấm tấm bụi vàng, soi đủ thì hiện dần theo một mép cháy sáng rồi có ánh quét qua. UV 0..1 theo bề ngang và cao của số.
Shader "HTK/SoSang"
{
    Properties { _Tu("Đang tụ (0..1)", Range(0,1)) = 0 _Mo("Giây từ lúc hiện (âm: chưa)", Float) = -1 [HDR]_Vang("Vàng", Color) = (1.7,0.72,0.1,1) [HDR]_Chay("Mép cháy", Color) = (5,2.6,0.8,1) }
    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _Vang, _Chay; float _Tu, _Mo; CBUFFER_END
            struct V { float4 hcs:SV_POSITION; float2 uv:TEXCOORD0; float3 n:TEXCOORD1; float3 w:TEXCOORD2; };
            V vert(float4 p:POSITION, float2 uv:TEXCOORD0, float3 n:NORMAL) { V o; o.w = TransformObjectToWorld(p.xyz); o.hcs = TransformWorldToHClip(o.w); o.uv = uv; o.n = TransformObjectToWorldNormal(n); return o; }
            float hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float noise(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(hash(i), hash(i + float2(1,0)), f.x), lerp(hash(i + float2(0,1)), hash(i + 1), f.x), f.y); }
            half4 frag(V i):SV_Target
            {
                float2 q = i.w.xy * 38; float n = noise(q) * .6 + noise(q * 2.7 + 9) * .4, t = _Time.y; float hien = _Mo < 0 ? _Tu * .42 : max(.42, _Mo * 1.15 - (i.uv.x * .55 + i.uv.y * .35) + .42);
                float mep = hien - n; clip(mep); float chay = 1 - smoothstep(0, .16, mep);
                float3 N = normalize(i.n), E = normalize(GetWorldSpaceViewDir(i.w)); float mat = saturate(dot(N, E)), ria = pow(1 - mat, 2);
                float3 c = _Vang.rgb * lerp(.42, 1.15, smoothstep(-.1, 1.05, i.uv.y)) * (.35 + .65 * smoothstep(.35, .95, mat)) + _Vang.rgb * ria * .5;
                float quet = frac((_Mo - .9) / 3.4) * 2.6 - .5, dai = _Mo > .9 ? 1 - smoothstep(0, .13, abs(i.uv.x + i.uv.y * .3 - quet)) : 0; c += float3(2.6, 2.1, 1.2) * dai;
                c *= 1 + 1.5 * exp(-max(_Mo, 0) * 2.2) * step(0, _Mo) + .10 * sin(t * 2.1); c = lerp(c, _Chay.rgb * (.65 + .35 * sin(t * 23 + n * 30)), chay * (_Mo < 0 ? .8 : 1));
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
