// Trang giấy của cuốn sổ lúc bước vào ký ức (Scripts/SanKhau/MoKyUc.cs): hai mặt lấy hai nửa của T_TrangSo, biển trong tranh (kênh A) chuyển động và hắt sáng lên giấy.
Shader "HTK/TrangSo"
{
    Properties
    {
        [NoScaleOffset] _BaseMap("Trang chữ | tranh", 2D) = "white" {}
        [NonModifiableTextureData][NoScaleOffset] _Song("Ảnh sóng", 2D) = "gray" {}
        _Day("Biển trong tranh sống dậy", Range(0,1)) = 0
        _Den("Chỗ ngọn đèn (thế giới)", Vector) = (0,2.4,0.8,0)
        [HDR] _DenMau("Màu đèn", Color) = (1,0.82,0.56,1)
        [HDR] _Nen("Ánh sáng chung", Color) = (0.30,0.24,0.19,1)
        _Bien("Chỗ biển hắt sáng (thế giới)", Vector) = (0,0,0,0)
        [HDR] _BienMau("Màu ánh biển", Color) = (0.25,1.1,1.05,1)
        _Bao("Biển trong tranh là biển đêm bão", Range(0,1)) = 0
        _Chop("Tia chớp trong tranh", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 _Den, _Bien; half4 _DenMau, _Nen, _BienMau; float _Day, _Bao, _Chop; CBUFFER_END
        ENDHLSL
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); TEXTURE2D(_Song); SAMPLER(sampler_Song);
            struct A { float4 pos:POSITION; float3 n:NORMAL; float4 uv:TEXCOORD0; }; // uv.xy trên trang (x tính từ gáy), z và w: nửa ảnh của mặt trước và mặt sau
            struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; float3 n:TEXCOORD1; float4 uv:TEXCOORD2; };
            V vert(A v) { V o; o.w = TransformObjectToWorld(v.pos.xyz); o.hcs = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(v.n); o.uv = v.uv; return o; }
            half4 frag(V i):SV_Target
            {
                float3 n = normalize(i.n), nhin = normalize(_WorldSpaceCameraPos - i.w); bool truoc = dot(n, nhin) > 0; if (!truoc) n = -n; float t = _Time.y;
                float nua = truoc ? i.uv.z : i.uv.w; float2 q = float2(truoc ? i.uv.x : 1 - i.uv.x, i.uv.y); float2 uv = float2(nua + clamp(q.x, .004, .996) * .5, q.y);
                half4 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv); half3 sang = 0;
                [branch] if (_Day > 0 && nua > .25)
                {
                    // Sóng mực trôi và nhấp nhô thật, càng gần chân tranh càng mạnh; mạng nắng và bọt hiện dần
                    float4 s1 = SAMPLE_TEXTURE2D(_Song, sampler_Song, q * float2(.42, .62) + t * float2(-.045, .012)), s2 = SAMPLE_TEXTURE2D(_Song, sampler_Song, q * float2(.95, 1.5) + t * float2(.05, -.028)); float gan = c.a * _Day; float2 lech = ((s1.rg + s2.rg - 1) * float2(.030, .040) + float2(sin(t * 1.1 + q.y * 9) * .006, sin(t * 1.7 + q.x * 7) * .008)) * gan;
                    half4 d = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, float2(max(.504, uv.x + lech.x), uv.y + lech.y)); c.rgb = lerp(c.rgb, d.rgb, min(1, d.a * 3)); gan = c.a * _Day; float cao = s1.b * .6 + s2.b * .4, luoi = pow(saturate(min(s1.a, s2.a) * 1.7), 3);
                    half3 nuoc = lerp(lerp(half3(.02,.20,.26), half3(.02,.07,.14), _Bao), lerp(half3(.13,.62,.60), half3(.16,.38,.50), _Bao), smoothstep(.25, .8, cao)); sang = (1 - c.a) * _Chop * half3(.42,.50,.62) * c.rgb; c.rgb = lerp(c.rgb, nuoc * (.55 + c.rgb), gan * .78); sang += gan * (_BienMau.rgb * (.10 + .55 * luoi) + smoothstep(.62, .80, cao) * half3(.35,.5,.46));
                }
                float3 l = _Den.xyz - i.w; float xa2 = dot(l, l); l *= rsqrt(xa2); float nl = dot(n, l); half3 a = _Nen.rgb + _DenMau.rgb * (saturate(nl) * .85 + saturate(-nl) * .28 + .10); // giấy mỏng: đèn phía sau vẫn hơi xuyên qua
                float3 b = _Bien.xyz - i.w; float b2 = dot(b, b) + .012; a += _BienMau.rgb * (_Day * .030 / b2) * saturate(.45 + .55 * dot(n, b * rsqrt(b2)));
                a *= lerp(.52, 1, smoothstep(0, .16, i.uv.x)); return half4(c.rgb * a + sang, 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode"="DepthOnly" } Cull Off ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(float4 p:POSITION):SV_POSITION { return TransformObjectToHClip(p.xyz); }
            half4 frag():SV_Target { return 0; }
            ENDHLSL
        }
    }
}
