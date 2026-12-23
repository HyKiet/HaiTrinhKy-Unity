// Biển của ba chặng hải trình (1A), chuyển từ bản web (scenes3d/ch1/PassageSea.tsx): nét cọ hai lớp, vệt nước sau ghe, mù xa.
Shader "HTK/BienHaiTrinh"
{
    Properties
    {
        [NoScaleOffset] _Strokes("Nét sóng", 2D) = "black" {}
        _Haze("Màu chân trời", Color) = (1,0.93,0.76,1)
        _Deep("Màu nước sâu", Color) = (0.024,0.22,0.41,1)
        _Boat("Vị trí ghe (x, z)", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Cull Off
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Strokes); SAMPLER(sampler_Strokes);
            CBUFFER_START(UnityPerMaterial) half4 _Haze, _Deep; float4 _Boat; CBUFFER_END
            struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; };
            V vert(float4 p:POSITION)
            {
                V o; float3 w = TransformObjectToWorld(p.xyz); float x = -w.x, t = _Time.y;
                w.y += .17 * sin(w.z * .42 + x * .16 + t * 1.5) + .09 * sin(x * .63 - w.z * .31 + t * 2.);
                o.hcs = TransformWorldToHClip(w); o.w = float3(x, w.y, w.z); return o;
            }
            half4 frag(V i):SV_Target
            {
                float3 wp = i.w, cam = float3(-_WorldSpaceCameraPos.x, _WorldSpaceCameraPos.yz); float2 p = wp.xz; float t = _Time.y;
                float2 a = SAMPLE_TEXTURE2D(_Strokes, sampler_Strokes, p * .026 + float2(t * .012, t * .021)).rg;
                float2 b = SAMPLE_TEXTURE2D(_Strokes, sampler_Strokes, p * .057 - float2(t * .016, t * .007)).rg;
                float ink = wp.y + a.x * .38 + b.x * .17;
                float3 col = lerp(_Deep.rgb, float3(.035, .61, .59), .24 + ink * .62 + step(.21, ink) * .12);
                float2 v = p - _Boat.xy; float crest = abs(abs(v.x) - 1.65 - max(v.y, 0) * .29);
                float wake = (1 - smoothstep(.28, 1.7, crest + a.x * .9)) * smoothstep(-6., 1., v.y) * (1 - smoothstep(5., 33., v.y));
                float glint = max(0, 1 - abs((p.x - cam.x) / max(cam.z - p.y, 1) - .46) * 4);
                float fleck = smoothstep(.58, .84, a.y + b.x * .36 + glint * .36 + ink * .3);
                col = lerp(col, float3(.86, 1, .93), min(1, wake * (.6 + b.y) + fleck * (.18 + .78 * glint)));
                col *= 1 - .49 * (1 - smoothstep(.55, 1., length(v / float2(3, 9))));
                return half4(lerp(col, _Haze.rgb, smoothstep(65., 205., length(p - cam.xz) / (1 + max(cam.y - 13, 0) * .015))), 1);
            }
            ENDHLSL
        }
    }
}
