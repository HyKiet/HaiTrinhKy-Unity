// Cỏ và hoa rải bằng GPU (DongCo.cs): mỗi khóm hai float4 trong _Khom. Màu đỉnh R = cao thấp, G = 1 là cánh hoa, B = sáng tối vẽ sẵn.
// Gốc cỏ lấy đúng màu mặt đất nên không thấy ranh; cỏ lắc lư nhẹ, mỗi khóm một nhịp (GioLay), thấp dần ở rìa tầm nhìn.
// Mức chi tiết và độ thưa tính cho từng khóm ở đây, đổi dần theo khoảng cách; nhìn xa thì gốc và ngọn dần về một màu.
Shader "HTK/CoDay"
{
    Properties
    {
        [NoScaleOffset] _BaseMap("Ảnh lá và hoa", 2D) = "white" {}
        [Toggle(_ANH)] _Anh("Dùng ảnh (hoa, dương xỉ)", Float) = 0
        [Toggle(_POPPY)] _Poppy("Hoa đỏ trạm", Float) = 0
        _Xuyen("Nắng xuyên lá", Range(0,1)) = 0.5
    }
    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" }
        Cull Off
        Pass
        {
            Name "ForwardLit" Tags { "LightMode"="UniversalForward" }
            AlphaToMask On // cuống hoa mảnh nhìn xa mờ dần theo MSAA thay vì đứt nét
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local _ANH
            #pragma shader_feature_local _POPPY
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "HTKDao.hlsl"
            #include "HTKAnhSang.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                half _Xuyen, _Anh, _Poppy;
            CBUFFER_END
            StructuredBuffer<float4> _Khom; uint _Dau; float _Dem, _Xa; float4 _Muc; // _Muc: từ, đến (m) của lưới này; z = 1 nếu loài có nhiều mức; w = hệ số máy yếu
            struct A { float4 pos:POSITION; float2 uv:TEXCOORD0; half4 col:COLOR; uint id:SV_InstanceID; };
            // centroid: cánh cỏ mảnh hơn một điểm ảnh thì MSAA lấy màu ngoài mép tam giác, vọt lên thành đốm sáng
            struct V { float4 hcs:SV_POSITION; centroid float2 uv:TEXCOORD0; centroid half4 col:TEXCOORD1; centroid half3 sang:TEXCOORD2; centroid half3 mau:TEXCOORD3; centroid half fog:TEXCOORD4; centroid half3 suong:TEXCOORD5; };
            static const half3 HOA[6] = { half3(.98,.24,.17), half3(.47,.44,.98), half3(1,.97,.93), half3(.98,.52,.70), half3(.72,.42,.92), half3(1,.80,.24) };
            float Buoc(float a, float b, float x) { return saturate((x - a) / (b - a)); }
            V vert(A v)
            {
                V o = (V)0; uint k = (_Dau + v.id) * 2; float4 a = _Khom[k], b = _Khom[k + 1]; float s, c; sincos(a.w, s, c);
                float cam = distance(_WorldSpaceCameraPos, a.xyz), muc = cam * (1 + (b.w - .5) * .24); // .24 = hai lần Lech trong DongCo.cs
                [branch] if (muc < _Muc.x || muc >= _Muc.y) { o.hcs = float4(2, 2, 2, 1); return o; }
                // Thưa dần theo khoảng cách: khóm sắp bỏ lùn xuống rồi mới mất. Cùng công thức DongCo.ConLai
                #if defined(_ANH) || defined(_POPPY)
                float giu = lerp(1.08, .45, smoothstep(6, _Xa, cam));
                #else
                float giu = lerp(1.08, .34, smoothstep(14, _Xa, cam));
                #endif
                float con = (1 - smoothstep(_Xa * .72, _Xa, cam + b.w * _Xa * .2)) * saturate((giu - (v.id + .5) / _Dem) / .08);
                // RenderMeshPrimitives bỏ qua transform xoay -90 độ X trên FBX CoHoa.
                #ifdef _POPPY
                float3 p = v.pos.xyz;
                float h = saturate(p.y * 1.3);
                #else
                float3 p = float3(v.pos.x, v.pos.z, -v.pos.y);
                float h = saturate(v.col.r);
                #endif
                float rong = 1;
                if (_Muc.z > .5)
                {
                    // Ba mức của khóm cỏ chung một bộ cánh (Tools/dung-dong-co.py): cánh thừa thụt xuống, cánh còn lại nở ra bù, xong mới đổi lưới
                    float n1 = Buoc(5 * _Muc.w, 9 * _Muc.w, muc), n2 = Buoc(15 * _Muc.w, 25 * _Muc.w, muc);
                    con *= 1 - (v.col.g > .5 ? n1 : v.col.g > .28 ? n2 : 0); rong = 1 + .5 * n1 + .8 * n2 + .9 * Buoc(27, 90, cam);
                }
                p.xz *= b.x * rong; p.y *= b.y * con; p.xz = float2(p.x * c + p.z * s, -p.x * s + p.z * c);
                float cao = max(.05, b.y * .68) * con;
                float luong = LuongGio(a.xz);
                float2 lay = GioLay(a.xz, b.w, luong) * h * h * cao;
                p.y *= 1 - _HTKBao*h*(.08+.26*luong);
                p.xz += lay; p.y -= dot(lay, lay) * .45 / max(.01,cao) * h; float3 w = a.xyz + p; o.hcs = TransformWorldToHClip(w); o.uv = v.uv; o.col = half4(v.col.rgb, b.w);
                half xa = DoXaCo(cam); half3 non = MauNgonCo(a.xz), ngon = non*lerp(.81h+.33h*b.z, .97h, xa);
                half3 goc = lerp(_HTKCoGoc.rgb, ngon, .09h);
                #ifdef _POPPY
                o.mau = lerp(half3(.55,.78,.61),half3(1.22,1.06,.91),h);
                #elif defined(_ANH)
                o.mau = v.col.g > .5 ? HOA[(uint)(b.z * 5.99)] : ngon * 1.05;
                #else
                o.mau = lerp(goc, ngon, h*(.62+.38*h)) * (.84 + .25 * v.col.b);
                o.mau = lerp(o.mau, MauCoXa(non) * (.95h + .1h * h), .88h * xa) + half3(.07,.08,.03) * luong * h * h;
                #endif
                Light l = GetMainLight(TransformWorldToShadowCoord(a.xyz + float3(0, .35, 0))); half bong = l.shadowAttenuation * BongMay(a.xz); half3 amb = SampleSH(float3(0,1,0)); l.color *= MepBong(bong); float3 vn = normalize(_WorldSpaceCameraPos - w);
                half3 am = half3(.50,.60,.80) * (amb * 1.05 + .08), nang = l.color * lerp(.88, 1.06, lerp(h, .7, xa)) + amb * .32; nang += l.color * half3(1,.95,.45) * (_Xuyen * (1 - .7 * xa) * h * h * pow(saturate(dot(vn, -l.direction) * .5 + .5), 3)); o.sang = lerp(am, nang, bong * lerp(.72, 1, lerp(h, .8, xa))); o.fog = ComputeFogFactor(o.hcs.z); o.suong = MauSuong(w); return o;
            }
            half4 frag(V i):SV_Target
            {
                half3 alb = i.mau; half phu = 1;
                #ifdef _ANH
                half4 t = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv); phu = saturate((t.a - .4h) / max(fwidth(t.a), .001h) + .5h); clip(phu - .1h); half do_ = dot(t.rgb, half3(.35,.5,.15));
                #ifdef _POPPY
                alb = t.rgb * i.mau + half3(.036,.052,.012)*t.r;
                #else
                alb = i.col.g > .5 ? lerp(t.rgb, i.mau * (.45 + .8 * do_), .84) : lerp(i.mau * (.35 + 1.1 * do_), t.rgb, .3) * lerp(.6, 1, i.col.r);
                #endif
                #endif
                // Chặn dưới ngưỡng lóa sáng của hậu kỳ để ngọn cỏ không chớp
                return half4(MixFogColor(min(alb * i.sang, .88h), i.suong, i.fog), phu);
            }
            ENDHLSL
        }
    }
}
