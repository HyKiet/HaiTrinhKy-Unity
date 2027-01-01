// Vật thể low-poly tô kiểu vẽ tay: hai mảng sáng tối, bóng ngả lạnh, viền sáng nhẹ.
// Màu = texture × màu đỉnh × _BaseColor (màu đỉnh trong FBX là sRGB nên phải đổi sang linear).
Shader "HTK/Stylized"
{
    Properties
    {
        [MainTexture] _BaseMap("Texture", 2D) = "white" {}
        [MainColor] _BaseColor("Màu phủ", Color) = (1,1,1,1)
        _ShadeTint("Màu mảng tối", Color) = (0.50,0.56,0.76,1)
        _Edge("Vị trí mép sáng tối", Range(-0.5,0.8)) = 0.12
        _Soft("Độ mềm mép", Range(0.01,0.6)) = 0.12
        _Rim("Viền sáng", Range(0,1)) = 0.18
        _Wind("Gió lay (m)", Range(0,0.6)) = 0
        _WindFrom("Gió lay từ độ cao (m)", Float) = 0.5
        [Toggle(_FLATUP)] _FlatUp("Mặt đất: coi như phẳng", Float) = 0
        _Net("Nét cọ sơn", Range(0,1)) = 0.5
        _NetTo("Cỡ nét cọ (m mỗi lần lặp)", Float) = 1.6
        _Kim("Kim loại", Range(0,1)) = 0
        _Bong("Độ bóng", Range(0,1)) = 0
        [NonModifiableTextureData][NoScaleOffset] _NetCo("Ảnh nét cọ", 2D) = "gray" {}
        _Tan("Tan biến (0 rõ, 1 mất hẳn)", Range(0,1)) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Mặt vẽ", Float) = 2
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Cull [_Cull]
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST; half4 _BaseColor; half4 _ShadeTint;
            half _Edge; half _Soft; half _Rim; float _Wind; float _WindFrom; half _FlatUp; half _Cull; half _Tan; half _Net; float _NetTo; half _Kim; half _Bong;
        CBUFFER_END
        TEXTURE2D(_NetCo); SAMPLER(sampler_NetCo);
        // Đèn dầu trong phòng (HTK.AnhSang đặt); mặc định bằng 0 nên cảnh ngoài trời không đổi
        float4 _HTKDenViTri; half4 _HTKDenMau;
        struct A { float4 pos:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; half4 col:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
        float3 World(A v)
        {
            float3 w = TransformObjectToWorld(v.pos.xyz);
            if (_Wind > 0)
            {
                float k = saturate((w.y - GetObjectToWorldMatrix()._m13 - _WindFrom) * 0.35) * _Wind;
                float t = _Time.y;
                w.x += k * (sin(t * 1.7 + w.x * 0.45 + w.z * 0.3) + 0.4 * sin(t * 3.9 + w.z * 1.7));
                w.z += k * 0.6 * sin(t * 1.3 + w.z * 0.5);
            }
            return w;
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit" Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma shader_feature_local _FLATUP
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include "HTKDao.hlsl"
            #include "HTKAnhSang.hlsl"
            struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; float3 n:TEXCOORD1; float2 uv:TEXCOORD2; half4 col:COLOR; half fog:TEXCOORD3; float3 p:TEXCOORD4; float3 no:TEXCOORD5; UNITY_VERTEX_OUTPUT_STEREO };
            V vert(A v)
            {
                V o; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.w = World(v); o.hcs = TransformWorldToHClip(o.w);
                o.n = TransformObjectToWorldNormal(v.n); o.uv = TRANSFORM_TEX(v.uv, _BaseMap);
                o.col = half4(SRGBToLinear(v.col.rgb), 1); o.fog = ComputeFogFactor(o.hcs.z);
                float3x3 m = (float3x3)GetObjectToWorldMatrix(); o.p = v.pos.xyz * float3(length(m._m00_m10_m20), length(m._m01_m11_m21), length(m._m02_m12_m22)); o.no = v.n;
                return o;
            }
            // Nét cọ bám theo vật (chiếu ba mặt): r, g đổi sắc, b làm mép sáng tối gợn như quệt màu
            half3 NetCo(float3 p, float3 n)
            {
                float3 w = pow(abs(n), 4); w /= w.x + w.y + w.z + 1e-4; p /= _NetTo;
                return (SAMPLE_TEXTURE2D(_NetCo, sampler_NetCo, p.zy).rgb * w.x + SAMPLE_TEXTURE2D(_NetCo, sampler_NetCo, p.xz).rgb * w.y + SAMPLE_TEXTURE2D(_NetCo, sampler_NetCo, p.xy).rgb * w.z - 0.5) * _Net;
            }
            half3 Bong(half3 alb, half3 mau, float3 n, float3 v, float3 l)
            {
                half nh = saturate(dot(n, normalize(v + l))); half e = exp2(2 + _Bong * 8);
                return pow(nh, e) * (_Bong * (0.5 + e * 0.02)) * mau * lerp(half3(0.35,0.35,0.35), alb * 2, _Kim);
            }
            half4 frag(V i, bool face:SV_IsFrontFace):SV_Target
            {
                // Tan biến bằng lưới chấm: không phải chuyển vật liệu sang trong suốt
                if (_Tan > 0) clip(frac(52.9829189 * frac(dot(floor(i.hcs.xy), float2(0.06711056, 0.00583715)))) - _Tan);
                half3 alb = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * i.col.rgb * _BaseColor.rgb;
                float3 n = normalize(i.n) * (face ? 1 : -1);
                #ifdef _FLATUP
                // T_Cat: lấy độ phủ trước khi pha màu. Cỏ vàng vẫn có kênh lam thấp.
                half3 net = (SAMPLE_TEXTURE2D(_NetCo, sampler_NetCo, i.w.xz/_NetTo).rgb-.5h)*_Net;
                half3 base = SAMPLE_TEXTURE2D_BIAS(_BaseMap, sampler_BaseMap, i.uv, 1.5).rgb;
                half meadow = (1-smoothstep(.159h,.298h,base.b))*smoothstep(.35h,.44h,base.g)*(1-smoothstep(.59h,.73h,base.r));
                // Làm tròn chỗ tiếp giáp sân miếu với hai nhánh đường (UV đảo 160 x 128 m).
                float2 junction = (i.uv-.5)*float2(160,128)+float2(0,3.18);
                junction.x *= .68;
                half yard = 1-smoothstep(2.14,4.42,dot(junction,junction)+net.r*1.6);
                meadow *= 1-yard;
                half tint = smoothstep(.26h,.59h,base.r);
                half3 grass = lerp(half3(.16,.32,.09),half3(.36,.42,.13),tint);
                // Cảnh có đồng cỏ GPU (DongCo.cs): đất dưới cỏ lấy đúng màu gốc cỏ, nhìn xa dần về màu chung
                [branch] if (_HTKCoNgon.a > 0) { half xaCo = DoXaCo(distance(_WorldSpaceCameraPos, i.w)); grass = lerp(MauGocCo(i.w.xz), MauCoXa(MauNgonCo(i.w.xz)), xaCo * .88h); }
                half3 sand = lerp(alb,half3(.93,.84,.66)*i.col.rgb,smoothstep(.66h,.84h,base.g)*.6h);
                sand = lerp(sand,half3(.75,.59,.35)*i.col.rgb,yard*.5h);
                alb = lerp(sand,grass*i.col.rgb,meadow)*(1 + net.r*.7h + net.g*.22h);
                n = normalize(lerp(n, float3(0,1,0), 0.8));
                #else
                half3 net = NetCo(i.p, i.no); alb *= (1 + net.r * 0.55) * lerp(half3(1,1,1), half3(1.16,1,0.84), net.g);
                #endif
                Light l = GetMainLight(TransformWorldToShadowCoord(i.w));
                half ndl = dot(n, l.direction) + net.b * 0.34;
                half lit = smoothstep(_Edge - _Soft, _Edge + _Soft, ndl);
                lit *= lerp(1, l.shadowAttenuation, 0.94);
                [branch] if (_HTKMay.x > 0) lit *= BongMay(i.w.xz);
                l.color *= MepBong(lit);
                half ao = 1;
                #ifdef _SCREEN_SPACE_OCCLUSION
                ao = GetScreenSpaceAmbientOcclusion(GetNormalizedScreenSpaceUV(i.hcs)).indirectAmbientOcclusion;
                #endif
                half3 amb = SampleSH(n) + NangHat(n), khe = KheMau(ao, alb);
                #ifdef _FLATUP
                // Đất gần như phẳng: nắng xiên vẫn phải cho thấy chỗ gồ, chỗ trũng
                l.color *= clamp(1 + (dot(normalize(i.n), l.direction) - l.direction.y) * 1.5, .78, 1.14);
                #endif
                half3 shade = alb * _ShadeTint.rgb * (amb * 1.05 + 0.10);
                half3 light = alb * (l.color * lerp(0.86, 1.04, saturate(ndl)) + amb * 0.32);
                float3 v = normalize(GetWorldSpaceViewDir(i.w)); half3 kd = lerp(1, 0.62, _Kim);
                half3 c = kd * lerp(shade * khe, light * lerp(1, khe, .45), lit);
                float3 toDen = _HTKDenViTri.xyz - i.w; float dDen = length(toDen);
                c += alb * _HTKDenMau.rgb * (pow(saturate(1 - pow(dDen / 13, 4)), 2) / (3.14159 * pow(max(dDen, 0.3), 1.8))) * (0.35 + 0.65 * smoothstep(-0.1, 0.4, dot(n, toDen / max(dDen, 0.01))));
                c += Bong(alb, l.color * lit, n, v, l.direction);
                // Kim loại, sơn bóng: phản chiếu trời và sàn giả lập
                float3 rf = reflect(-v, n); c += (amb * 0.5 + 0.04) * (_Bong * ao) * smoothstep(-0.2, 0.9, rf.y + net.b * 0.3) * lerp(half3(0.2,0.2,0.2), alb * 2.2, _Kim);
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0; inputData.positionWS = i.w; inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.hcs);
                uint soDen = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(soDen)
                    Light d = GetAdditionalLight(lightIndex, i.w, half4(1,1,1,1));
                    half manh = d.distanceAttenuation * d.shadowAttenuation, nl = dot(n, d.direction) + net.b * 0.3;
                    c += alb * kd * lerp(khe, 1, .4) * d.color * (manh * (0.12 + 0.88 * smoothstep(-0.12, 0.75, nl))) + Bong(alb, d.color * manh * saturate(nl * 4), n, v, d.direction);
                LIGHT_LOOP_END
                #endif
                half rim = pow(1 - saturate(dot(n, v)), 4) * _Rim * (0.35 + 0.65 * lit);
                c += rim * l.color * (alb * 0.6 + 0.2);
                return half4(SuongNang(c, i.w, i.fog), 1);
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
            float4 vert(A v):SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(v);
                float3 w = World(v), huong = _LightDirection;
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                huong = normalize(_LightPosition - w);
                #endif
                float4 c = TransformWorldToHClip(ApplyShadowBias(w, TransformObjectToWorldNormal(v.n), huong));
                #if UNITY_REVERSED_Z
                c.z = min(c.z, UNITY_NEAR_CLIP_VALUE);
                #else
                c.z = max(c.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return c;
            }
            half4 frag():SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode"="DepthOnly" } ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            float4 vert(A v):SV_POSITION { UNITY_SETUP_INSTANCE_ID(v); return TransformWorldToHClip(World(v)); }
            half4 frag():SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode"="DepthNormals" } ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct V { float4 hcs:SV_POSITION; float3 n:TEXCOORD0; };
            V vert(A v) { V o; UNITY_SETUP_INSTANCE_ID(v); o.hcs = TransformWorldToHClip(World(v)); o.n = TransformObjectToWorldNormal(v.n); return o; }
            half4 frag(V i):SV_Target { return half4(normalize(i.n), 0); }
            ENDHLSL
        }
    }
}
