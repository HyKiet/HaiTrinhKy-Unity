// Viền sáng ôm quanh vật có việc cần làm (Scripts/SanKhau/VienSang.cs).
// Lượt 0 vẽ bóng của vật vào mặt nạ: R = có vật, G = phần không bị che, B = độ mạnh, A = độ phủ trong lòng.
// Lượt 1, 2 làm nhòe mặt nạ thành quầng; lượt 3 dò quanh từng điểm ảnh để ra nét viền rồi phủ lên cảnh.
Shader "HTK/Vien"
{
    Properties
    {
        [NoScaleOffset] _BaseMap("Ảnh lá", 2D) = "white" {}
        _Cat("Ngưỡng cắt", Float) = 0
        _Manh("Độ mạnh", Float) = 1
        _Lap("Phủ trong lòng", Float) = 0
        _HopTam("Hộp cắt: tâm", Vector) = (0,0,0,0)
        _HopNua("Hộp cắt: nửa cạnh", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        ENDHLSL

        Pass
        {
            Name "MatNa" ZWrite Off ZTest Always Cull Off BlendOp Max Blend One One
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial) float4 _HopTam, _HopNua; float _Cat, _Manh, _Lap; CBUFFER_END
            struct A { float4 pos:POSITION; float2 uv:TEXCOORD0; };
            struct V { float4 hcs:SV_POSITION; float2 uv:TEXCOORD0; float3 w:TEXCOORD1; };
            V vert(A v) { V o; o.w = TransformObjectToWorld(v.pos.xyz); o.hcs = TransformWorldToHClip(o.w); o.uv = v.uv; return o; }
            half4 frag(V i):SV_Target
            {
                if (_HopNua.x > 0) clip(_HopNua.xyz - abs(i.w - _HopTam.xyz));
                if (_Cat > 0) clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).a - _Cat);
                float sau = LinearEyeDepth(SampleSceneDepth(i.hcs.xy / _ScaledScreenParams.xy), _ZBufferParams), nay = i.hcs.w;
                return half4(1, nay <= sau + .06 + nay * .012 ? 1 : 0, _Manh, _Lap);
            }
            ENDHLSL
        }

        HLSLINCLUDE
        // Vẽ một ô chữ nhật vừa đủ ôm các vật có viền, khỏi dò cả màn hình
        TEXTURE2D_X(_HTKVienMat); TEXTURE2D_X(_HTKVienNhoe); float4 _Vung, _Mau; float _Net;
        struct VO { float4 hcs:SV_POSITION; float2 uv:TEXCOORD0; };
        VO vertO(uint id:SV_VertexID)
        {
            static const float2 G[6] = { float2(0,0), float2(1,0), float2(1,1), float2(0,0), float2(1,1), float2(0,1) };
            VO o; o.uv = lerp(_Vung.xy, _Vung.zw, G[id]); float2 p = o.uv * 2 - 1;
            #if UNITY_UV_STARTS_AT_TOP
            p.y = -p.y;
            #endif
            o.hcs = float4(p, UNITY_NEAR_CLIP_VALUE, 1); return o;
        }
        // Độ sáng viền tại một điểm của mặt nạ: phần bị che chỉ còn mờ mờ
        half Do(half4 m) { return m.r * m.b * lerp(.3h, 1, m.g); }
        half Mo(TEXTURE2D_X(t), float2 uv, float2 d, bool matNa)
        {
            static const half W[4] = { .1964h, .1745h, .1210h, .0655h }; half s = 0;
            for (int k = -3; k <= 3; k++) { half4 m = SAMPLE_TEXTURE2D_X_LOD(t, sampler_LinearClamp, uv + d * k, 0); s += (matNa ? Do(m) : m.r) * W[abs(k)]; } return s * 1.09h;
        }
        ENDHLSL

        Pass
        {
            Name "NhoeNgang" ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vertO
            #pragma fragment frag
            half4 frag(VO i):SV_Target { return Mo(_HTKVienMat, i.uv, float2(4.5 * _ScreenParams.y / 1080 / _ScreenParams.x, 0), true); }
            ENDHLSL
        }
        Pass
        {
            Name "NhoeDoc" ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vertO
            #pragma fragment frag
            half4 frag(VO i):SV_Target { return Mo(_HTKVienMat, i.uv, float2(0, 4.5 / 1080), false); }
            ENDHLSL
        }
        Pass
        {
            Name "Vien" ZWrite Off ZTest Always Cull Off Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vertO
            #pragma fragment frag
            half4 frag(VO i):SV_Target
            {
                static const float2 H[8] = { float2(1,0), float2(.7071,.7071), float2(0,1), float2(-.7071,.7071), float2(-1,0), float2(-.7071,-.7071), float2(0,-1), float2(.7071,-.7071) };
                float2 px = _Net * _ScreenParams.y / 1080 / _ScreenParams.xy; half4 c = SAMPLE_TEXTURE2D_X_LOD(_HTKVienMat, sampler_LinearClamp, i.uv, 0); half net = 0;
                for (int k = 0; k < 8; k++) net += Do(SAMPLE_TEXTURE2D_X_LOD(_HTKVienMat, sampler_LinearClamp, i.uv + H[k] * px, 0));
                half quang = SAMPLE_TEXTURE2D_X_LOD(_HTKVienNhoe, sampler_LinearClamp, i.uv, 0).r, d = Do(c), ngoai = 1 - c.r;
                // Nét ngoài mép, quầng mềm lan ra, mép trong hơi hắt sáng, thêm lớp phủ mỏng với vật chưa dựng
                half vien = ngoai * saturate(net * .5h), mem = ngoai * quang * 1.9h, long_ = saturate(d - quang) * .55h + c.r * c.a * lerp(.45h, 1, c.g);
                // Quầng ngả hổ phách và che bớt nền, nhờ vậy giữa trời nắng vẫn thấy rõ
                half a = saturate(max(vien, mem) + long_); return half4(lerp(_Mau.rgb * half3(.95h, .62h, .3h), _Mau.rgb * 1.22h + .07h, vien) * a, a * lerp(.72h, 1, vien));
            }
            ENDHLSL
        }
    }
}
