// Cỏ và hoa rải bằng GPU (DongCo.cs): mỗi khóm hai float4 trong _Khom. Màu đỉnh R = cao thấp, G = 1 là cánh hoa, B = sáng tối vẽ sẵn.
// Gốc cỏ lấy đúng màu mặt đất nên không thấy ranh; cỏ rạp theo luồng gió, rẽ ra quanh người chơi, thấp dần ở rìa tầm nhìn.
Shader "HTK/CoDay"
{
    Properties
    {
        [NoScaleOffset] _BaseMap("Ảnh lá và hoa", 2D) = "white" {}
        [Toggle(_ANH)] _Anh("Dùng ảnh (hoa, dương xỉ)", Float) = 0
        _Xuyen("Nắng xuyên lá", Range(0,1)) = 0.5
    }
    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" }
        Cull Off
        Pass
        {
            Name "ForwardLit" Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local _ANH
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "HTKDao.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                half _Xuyen, _Anh;
            CBUFFER_END
            StructuredBuffer<float4> _Khom; uint _Dau; float _Xa, _Rong;
            struct A { float4 pos:POSITION; float2 uv:TEXCOORD0; half4 col:COLOR; uint id:SV_InstanceID; };
            struct V { float4 hcs:SV_POSITION; float2 uv:TEXCOORD0; half4 col:TEXCOORD1; half3 sang:TEXCOORD2; half3 mau:TEXCOORD3; half fog:TEXCOORD4; };
            static const half3 HOA[6] = { half3(.98,.24,.17), half3(.47,.44,.98), half3(1,.97,.93), half3(.98,.52,.70), half3(.72,.42,.92), half3(1,.80,.24) };
            V vert(A v)
            {
                V o; uint k = (_Dau + v.id) * 2; float4 a = _Khom[k], b = _Khom[k + 1]; float s, c; sincos(a.w, s, c);
                float cam = length(_WorldSpaceCameraPos.xz - a.xz), con = 1 - smoothstep(_Xa * .72, _Xa, cam + b.w * _Xa * .2); float h = saturate(v.col.r); float3 p = v.pos.xyz; p.xz *= b.x * lerp(1, _Rong, 1); p.y *= b.y * con; p.xz = float2(p.x * c + p.z * s, -p.x * s + p.z * c);
                float cao = max(.05, b.y * .8); float2 lay = GioLay(a.xz, h, b.w) * cao; float2 d = a.xz - _HTKNguoi.xz; float r = length(d) + 1e-3, day = saturate(1 - r / max(_HTKNguoi.w, .01)) * step(abs(a.y - _HTKNguoi.y), 1.4); lay += d / r * day * h * .7 * cao; p.y *= 1 - .62 * day * h;
                p.xz += lay; p.y -= dot(lay, lay) * .45 / cao * h; float3 w = a.xyz + p; o.hcs = TransformWorldToHClip(w); o.uv = v.uv; o.col = half4(v.col.rgb, b.w);
                float luong = LuongGio(a.xz); half3 goc = MauGocCo(a.xz), ngon = MauNgonCo(a.xz) * (.9 + .28 * b.z); ngon = lerp(ngon, half3(ngon.r * 1.12, ngon.g, ngon.b * .7), b.w * .5);
                #ifdef _ANH
                o.mau = v.col.g > .5 ? HOA[(uint)(b.z * 5.99)] : ngon * 1.05;
                #else
                o.mau = lerp(goc, ngon, pow(h, .85)) * (.93 + .14 * v.col.b) + half3(.20,.20,.07) * luong * h * h;
                #endif
                Light l = GetMainLight(TransformWorldToShadowCoord(a.xyz + float3(0, .35, 0))); half bong = l.shadowAttenuation * BongMay(a.xz); half3 amb = SampleSH(float3(0,1,0)); float3 vn = normalize(_WorldSpaceCameraPos - w);
                half3 am = half3(.50,.60,.80) * (amb * 1.05 + .08), nang = l.color * lerp(.88, 1.06, h) + amb * .32; nang += l.color * half3(1,.95,.45) * (_Xuyen * h * h * pow(saturate(dot(vn, -l.direction) * .5 + .5), 3)); o.sang = lerp(am, nang, bong * lerp(.72, 1, h)); o.fog = ComputeFogFactor(o.hcs.z); return o;
            }
            half4 frag(V i):SV_Target
            {
                half3 alb = i.mau;
                #ifdef _ANH
                half4 t = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv); clip(t.a - .45); half do_ = dot(t.rgb, half3(.35,.5,.15));
                alb = i.col.g > .5 ? lerp(t.rgb, i.mau * (.45 + .8 * do_), .84) : lerp(i.mau * (.35 + 1.1 * do_), t.rgb, .3) * lerp(.6, 1, i.col.r);
                #endif
                return half4(MixFog(alb * i.sang, i.fog), 1);
            }
            ENDHLSL
        }
    }
}
