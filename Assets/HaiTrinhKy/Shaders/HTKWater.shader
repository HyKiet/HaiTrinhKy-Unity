// Biển Hoàng Sa: màu theo ảnh đầm san hô (T_Lagoon) và độ sâu thật của đảo (HeightMap), bọt lan vào bờ, nắng lấp lánh.
Shader "HTK/Water"
{
    Properties
    {
        _Lagoon("Màu đầm san hô", 2D) = "white" {}
        _HeightMap("Độ cao đảo (m)", 2D) = "black" {}
        _Bounds("Vùng bản đồ (tâm x z, rộng, dài)", Vector) = (0,0,280,220)
        _Shallow("Nước cạn", Color) = (0.373,0.878,0.824,1)
        _Mid("Nước vừa", Color) = (0.133,0.651,0.847,1)
        _Deep("Nước sâu", Color) = (0.082,0.29,0.51,1)
        _Sky("Trời phản chiếu", Color) = (0.79,0.925,1,1)
        _Foam("Bọt", Color) = (1,1,1,1)
        _SunDir("Hướng mặt trời", Vector) = (0.78,0.16,0.6,0)
        [Toggle] _TheoCanh("Lấy độ sâu từ vật trong cảnh (không có ảnh độ cao)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-10" }
        Pass
        {
            Name "Water" Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            TEXTURE2D(_Lagoon); SAMPLER(sampler_Lagoon);
            TEXTURE2D(_HeightMap); SAMPLER(sampler_HeightMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _Bounds; half4 _Shallow, _Mid, _Deep, _Sky, _Foam; float4 _SunDir; float _TheoCanh;
            CBUFFER_END
            struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; float fog:TEXCOORD1; };
            V vert(float4 p:POSITION) { V o; o.w = TransformObjectToWorld(p.xyz); o.hcs = TransformWorldToHClip(o.w); o.fog = ComputeFogFactor(o.hcs.z); return o; }

            float hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float noise(float2 p)
            {
                float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
                return lerp(lerp(hash(i), hash(i + float2(1,0)), f.x), lerp(hash(i + float2(0,1)), hash(i + 1), f.x), f.y);
            }
            float2 grad(float2 p, float t)
            {
                float2 a = normalize(float2(1,.3)), b = normalize(float2(-.4,1)), c = normalize(float2(.7,-.8)), d = normalize(float2(-.9,-.2));
                return a * .024 * cos(dot(p,a) * .35 + t * 1.1) + b * .026 * cos(dot(p,b) * .6 + t * 1.6)
                     + c * .024 * cos(dot(p,c) * 1.3 + t * 2.3) + d * .020 * cos(dot(p,d) * 2.7 + t * 3.1);
            }
            half4 frag(V i):SV_Target
            {
                float t = _Time.y; float2 p = i.w.xz;
                float2 uv = (p - _Bounds.xy) / _Bounds.zw + .5;
                float2 e = smoothstep(0, .06, uv) * smoothstep(0, .06, 1 - uv); float inside = e.x * e.y;
                float ground = lerp(-9, SAMPLE_TEXTURE2D(_HeightMap, sampler_HeightMap, saturate(uv)).r, inside);
                if (_TheoCanh > .5)
                {
                    inside = 0; float2 suv = GetNormalizedScreenSpaceUV(i.hcs); float z = SampleSceneDepth(suv);
                    ground = z == UNITY_RAW_FAR_CLIP_VALUE ? -9 : ComputeWorldSpacePosition(suv, z, UNITY_MATRIX_I_VP).y;
                }
                float depth = max(0, i.w.y - ground);
                float dist = length(_WorldSpaceCameraPos.xz - p);
                float2 g = grad(p, t) * saturate(1.05 - dist / 240) + (noise(p * 1.6 + t * .7) - .5) * .05 * saturate(1 - dist / 90);
                float3 n = normalize(float3(-g.x, 1, -g.y)), v = normalize(_WorldSpaceCameraPos - i.w);
                float fres = pow(1 - saturate(dot(n, v)), 4);
                float shallow = 1 - smoothstep(0, 3.5, depth);
                half3 col = lerp(lerp(_Deep.rgb, _Mid.rgb, smoothstep(.10, .30, shallow)), _Shallow.rgb, smoothstep(.45, .75, shallow));
                col = lerp(col, SAMPLE_TEXTURE2D(_Lagoon, sampler_Lagoon, saturate(1 - uv)).rgb, .82 * inside);
                float wash = noise(p * .06 + t * .02) - .5;
                // Dải sóng vẽ tay: các mảng xanh uốn lượn, mép sáng như vệt cọ
                float2 q = float2(dot(p, float2(.94,.34)), dot(p, float2(-.34,.94))); float uon = noise(q * float2(.035, .09) + t * .03) * 5 + noise(q * float2(.12, .3) - t * .05) * 1.4;
                float dai = frac(q.y * .13 + uon * .42 - t * .035), fd2 = fwidth(q.y * .13 + uon * .42) + .003, xaDan = 1 - smoothstep(90, 420, dist);
                float mang = smoothstep(0, .5 + fd2, dai) * (1 - smoothstep(1 - fd2 * 1.5, 1, dai));
                col *= 1 + wash * .16 + (mang - .5) * .26 * xaDan * (1 - .6 * shallow);
                col = lerp(col, lerp(col, _Sky.rgb, .55), smoothstep(.86, .93, dai) * (1 - smoothstep(1 - fd2, 1, dai)) * .5 * xaDan * smoothstep(.35, .6, noise(q * float2(.09, .4) + 7)) * (1 - shallow));
                col = lerp(col, _Sky.rgb, smoothstep(.2, .96, fres) * .32);
                // nét sóng trắng, trôi chậm theo gió
                float w = noise(p * float2(.10, .26) + float2(t * .16, t * .10)) * .65 + noise(p * float2(.31,.62) - t * .12) * .35;
                float fw = fwidth(w) + .004;
                float stroke = smoothstep(.60 - fw, .60 + fw, w) - smoothstep(.635 - fw, .635 + fw, w);
                col = lerp(col, _Foam.rgb, stroke * .26 * smoothstep(.45, .7, noise(p * .13 - t * .05)) * (1 - smoothstep(60, 260, dist)));
                // bọt lan từ rạn vào bờ
                float lace = noise(p * 1.9 + t * .15);
                float dd = depth + (noise(p * .7) - .5) * .16;
                float crest = sin(dd * 13 + t * 2.356 + wash * 6);
                float fd = fwidth(dd) + .001;
                float edge = (1 - smoothstep(.05 - fd, .05 + fd, dd + .045 * crest)) * lerp(.55, 1, smoothstep(.25, .6, lace));
                float foam = max(edge, smoothstep(.56, .95, crest) * (1 - smoothstep(.18, .76, dd)) * smoothstep(.3, .7, lace));
                col = lerp(col, _Foam.rgb * (.92 + .08 * lace), foam);
                // nắng
                float3 r = reflect(-v, n); float s = saturate(dot(r, normalize(_SunDir.xyz)));
                float light = .55 * smoothstep(.988, .996, s) + .16 * smoothstep(.86, 1, s);
                Light ml = GetMainLight(TransformWorldToShadowCoord(i.w));
                col *= lerp(.80, 1, ml.shadowAttenuation);
                col += half3(1, .86, .56) * light * (1 - foam);
                float a = lerp(.5, .96, smoothstep(.05, .9, depth));
                a = saturate(max(max(a, fres), max(foam * .97, .7 * light)));
                return half4(MixFog(col, i.fog), a);
            }
            ENDHLSL
        }
    }
}
