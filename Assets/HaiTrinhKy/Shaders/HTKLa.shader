// Tán lá stylized: từng mảnh lá cắt theo ảnh T_La, sáng ở đỉnh cụm và đậm dần xuống đáy, nắng xuyên qua lá.
// Màu đỉnh là số liệu (Tools/dung-cay.py): R = đáy tới đỉnh cụm, G = sắc riêng từng cụm (1 = hoa), B = độ lay gió.
Shader "HTK/La"
{
    Properties
    {
        [NoScaleOffset] _BaseMap("Ảnh lá", 2D) = "white" {}
        _Sang1("Sắc 1: đỉnh cụm", Color) = (0.77,0.86,0.33,1)
        _Toi1("Sắc 1: đáy cụm", Color) = (0.10,0.42,0.30,1)
        _Sang2("Sắc 2: đỉnh cụm", Color) = (0.50,0.80,0.42,1)
        _Toi2("Sắc 2: đáy cụm", Color) = (0.05,0.34,0.36,1)
        _Hoa("Màu hoa", Color) = (1,0.72,0.80,1)
        _LoangCay("Khác nhau giữa các cây", Range(0,1)) = 0.8
        _LoangCum("Khác nhau giữa các cụm", Range(0,1)) = 0.35
        _Cat("Ngưỡng cắt lá", Range(0,1)) = 0.4
        _Xuyen("Nắng xuyên lá", Range(0,1)) = 0.45
        _Gio("Gió lay (m)", Range(0,0.6)) = 0.09
        _TanGan("Tan dần khi sát ống kính", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" }
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "HTKDao.hlsl"
        #include "HTKAnhSang.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        CBUFFER_START(UnityPerMaterial)
            half4 _Sang1, _Toi1, _Sang2, _Toi2, _Hoa; half _LoangCay, _LoangCum, _Cat, _Xuyen; float _Gio, _TanGan;
        CBUFFER_END
        struct A { float4 pos:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; half4 col:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
        float3 World(A v)
        {
            float3 w = TransformObjectToWorld(v.pos.xyz); float t = _Time.y, k = _Gio * v.col.b;
            if (v.uv.y > 1.5)
            {
                // Vạt cỏ cát 1B: cùng hướng gió biển, cố định chân.
                float wave = sin(dot(w.xz, float2(.84,.36)) - 1.9*t);
                w.xz += float2(.92,-.38) * k * (.54 + .78*wave + .24*sin(w.z*3.1 - t*4.6));
                return w;
            }
            w.x += k * (sin(t * 1.5 + w.x * 0.4 + w.z * 0.3) + 0.35 * sin(t * 3.7 + w.z * 1.9 + w.y * 1.3));
            w.z += k * 0.7 * sin(t * 1.2 + w.z * 0.5 + w.y * 0.8);
            w.y += k * 0.25 * sin(t * 2.6 + (w.x + w.z) * 1.4);
            // Đảo chương 2 có gió thật: tán nghiêng và rung theo cùng luồng gió với cỏ
            [branch] if (_HTKGio.z>0)
            {
                float gust=LuongGio(w.xz);
                float weight=v.col.b*_HTKGio.z;
                float2 flutter=float2(sin(t*1.9+w.y*1.1+w.z*.7),sin(t*1.5+w.x*.8+w.y*.6));
                w.xz+=weight*(_HTKGio.xy*(.08+.14*gust)+.045*flutter);
                float flex=_HTKBao*weight;
                flutter=float2(sin(t*7+w.y*3+w.z),sin(t*6.1+w.x*2.3));
                w.xz+=flex*(_HTKGio.xy*(.16+.32*gust)+.09*flutter);
                w.y-=flex*(.046+.083*gust+.033*flutter.y);
            }
            return w;
        }
        void CatLa(float2 uv) { if (uv.y < 1.5) clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv).a - _Cat); }
        // Lá sát ống kính tan dần để không che người chơi. Cây trên sa bàn bé xíu, máy luôn đứng gần nên tắt (_TanGan = 0)
        half Xa(float w) { return saturate((w - 1.0) / 2.4 + 1 - _TanGan); }
        void CatGan(float4 hcs) { clip(Xa(hcs.w) - frac(52.9829189 * frac(dot(floor(hcs.xy), float2(0.06711056, 0.00583715)))) * 0.99 - 0.005); }
        float _HTKMsaa; // CaiDat.cs đặt: 1 = đang khử răng cưa, khi đó lá tan mịn bằng AlphaToMask chứ không lấm tấm
        half PhuGan(float4 hcs) { half k = lerp(1, .25, _HTKMsaa); return saturate(Xa(hcs.w) * (1 + k) - frac(52.9829189 * frac(dot(floor(hcs.xy), float2(0.06711056, 0.00583715)))) * k); }
        ENDHLSL

        Pass
        {
            Name "ForwardLit" Tags { "LightMode"="UniversalForward" }
            AlphaToMask On // mép lá mịn theo MSAA thay vì răng cưa
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            // centroid: lá nhỏ hơn một điểm ảnh thì MSAA lấy số liệu ngoài mép tam giác, vọt lên thành đốm sáng
            struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; centroid float3 n:TEXCOORD1; centroid float2 uv:TEXCOORD2; centroid half3 col:COLOR; half fog:TEXCOORD3; half cay:TEXCOORD4; };
            V vert(A v)
            {
                V o; UNITY_SETUP_INSTANCE_ID(v); o.w = World(v); o.hcs = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(v.n); o.uv = v.uv; o.col = v.col.rgb; o.fog = ComputeFogFactor(o.hcs.z);
                float3 g = GetObjectToWorldMatrix()._m03_m13_m23; o.cay = frac(sin(dot(floor(g.xz * 4), float2(12.9898, 78.233))) * 43758.5453); return o;
            }
            half4 frag(V i):SV_Target
            {
                // Cỏ 1B đã có biên dạng bằng hình học. Không đọc atlas hay tính bóng mây chương 2.
                [branch] if (i.uv.y > 1.5)
                {
                    CatGan(i.hcs);
                    half r = i.col.r, sac = saturate(i.col.g * 2.5h - .5h);
                    half3 root = lerp(half3(.024,.18,.11),half3(.095,.287,.055),sac);
                    half3 tip = lerp(half3(.127,.603,.185),half3(.667,.86,.18),sac);
                    half3 blade = lerp(root,tip,r*(.46h+.54h*r));
                    Light sun = GetMainLight(TransformWorldToShadowCoord(i.w)); [branch] if (_HTKMay.x > 0) sun.shadowAttenuation *= BongMay(i.w.xz);
                    half3 amb = SampleSH(half3(0,1,0));
                    half3 lighting = lerp(half3(.62,.74,.88)*(amb*1.05h+.1h),sun.color*.98h+amb*.32h,
                                          .25h+.75h*sun.shadowAttenuation);
                    half back = saturate(dot(normalize(GetWorldSpaceViewDir(i.w)),-sun.direction));
                    half3 glow = tip*sun.color*(_Xuyen*back*back*back*r*(.3h+.7h*sun.shadowAttenuation));
                    return half4(SuongNang(min(blade*lighting+glow,.88h),i.w,i.fog),1);
                }
                half4 la = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv); half phu = saturate((la.a - _Cat) / max(fwidth(la.a), .001) + .5); phu = min(phu, PhuGan(i.hcs)); clip(phu - .1);
                half hoa = step(0.92, i.col.g), sac = saturate(lerp(0.5, i.cay, _LoangCay) + (min(i.col.g, 0.8) / 0.8 - 0.5) * 2 * _LoangCum);
                half r = saturate(i.col.r); half3 dinh = lerp(_Sang1.rgb, _Sang2.rgb, sac), day = lerp(_Toi1.rgb, _Toi2.rgb, sac);
                half3 alb = lerp(day, dinh, r) * (0.62 + 0.42 * la.r); alb = lerp(alb, _Hoa.rgb * (0.55 + 0.5 * r) * la.r, hoa);
                // Tán cây đảo: ngọn non bắt nắng, phần khuất lạnh hơn, hoa giữ nguyên sắc.
                if (_LoangCay > .5 && _Gio > .001 && hoa < .5)
                {
                    half layer = smoothstep(.17h,.84h,r);
                    day *= half3(1.02,.90,.62); // xanh lá sẫm, không ngả lam
                    dinh = lerp(half3(.695,.865,.132),half3(.165,.59,.14),sac);
                    alb = lerp(day,dinh,layer)*(.32h+.75h*la.r);
                }
                float3 n = normalize(i.n), v = normalize(GetWorldSpaceViewDir(i.w));
                Light l = GetMainLight(TransformWorldToShadowCoord(i.w));
                half ndl = dot(n, l.direction), lit = smoothstep(-0.35, 0.55, ndl) * lerp(0.25, 1, l.shadowAttenuation);
                [branch] if (_HTKMay.x > 0) lit *= BongMay(i.w.xz);
                half3 amb = SampleSH(n) + NangHat(n); l.color *= MepBong(lit);
                half3 c = alb * lerp(half3(.67,.77,.72) * (amb * 1.05 + 0.1), l.color * 0.98 + amb * 0.32, lit);
                if (_LoangCay > .5 && _Gio > .001)
                {
                    half rim = 1-saturate(abs(dot(n,v)));
                    c += half3(.95,.92,.46)*rim*rim*lit*r*.155h;
                }
                // Ngược nắng: lá mỏng ở mép tán sáng vàng lên
                c += dinh * l.color * (_Xuyen * pow(saturate(dot(v, -l.direction)), 3) * r * lerp(0.3, 1, l.shadowAttenuation));
                half edge=1-saturate(dot(n,v));
                c+=_HTKBao*half3(.037,.084,.102)*edge*edge*r*(.48+_HTKChop);
                return half4(SuongNang(min(c, .94h), i.w, i.fog), phu);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster" Tags { "LightMode"="ShadowCaster" } ZWrite On ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            float3 _LightDirection, _LightPosition;
            struct V { float4 hcs:SV_POSITION; float2 uv:TEXCOORD0; };
            V vert(A v)
            {
                V o; UNITY_SETUP_INSTANCE_ID(v); float3 w = World(v), huong = _LightDirection;
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                huong = normalize(_LightPosition - w);
                #endif
                float4 c = TransformWorldToHClip(ApplyShadowBias(w, huong, huong));
                #if UNITY_REVERSED_Z
                c.z = min(c.z, UNITY_NEAR_CLIP_VALUE);
                #else
                c.z = max(c.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                o.hcs = c; o.uv = v.uv; return o;
            }
            half4 frag(V i):SV_Target { CatLa(i.uv); return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode"="DepthOnly" } ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct V { float4 hcs:SV_POSITION; float2 uv:TEXCOORD0; };
            V vert(A v) { V o; UNITY_SETUP_INSTANCE_ID(v); o.hcs = TransformWorldToHClip(World(v)); o.uv = v.uv; return o; }
            half4 frag(V i):SV_Target { CatLa(i.uv); CatGan(i.hcs); return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode"="DepthNormals" } ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct V { float4 hcs:SV_POSITION; float3 n:TEXCOORD0; float2 uv:TEXCOORD1; };
            V vert(A v) { V o; UNITY_SETUP_INSTANCE_ID(v); o.hcs = TransformWorldToHClip(World(v)); o.n = TransformObjectToWorldNormal(v.n); o.uv = v.uv; return o; }
            half4 frag(V i):SV_Target { CatLa(i.uv); CatGan(i.hcs); return half4(normalize(i.n), 0); }
            ENDHLSL
        }
    }
}
