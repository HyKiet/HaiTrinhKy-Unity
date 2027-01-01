// Nắng trong không khí: đi dọc tia nhìn ở nửa độ phân giải, chỗ nào không bị bóng đổ che thì sáng lên. Ba bước: dò tia, làm mịn có xét độ sâu, chồng lên hình.
// Đèn tròn tính bằng công thức kín (không phải dò), đèn pin dò chung với nắng. Số liệu do Scripts/AnhSang/TiaSang.cs đưa vào.
Shader "Hidden/HTK/TiaSang"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" } ZWrite Off ZTest Always Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
        float4 _TiaCo;      // xy: cỡ một điểm của ảnh nhỏ, zw: cỡ ảnh nhỏ
        float SauMat(float2 uv) { return LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams); }
        ENDHLSL
        Pass
        {
            Name "DoTia"
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment frag
            #pragma multi_compile_fragment _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "HTKDao.hlsl"
            #define MAXDEN 8
            float4 _TiaSo;      // số bước, tầm xa (m), độ đặc, độ cao sương còn một nửa (m)
            float4 _TiaPha;     // g của chùm về phía mặt trời, phần tán đều, độ sáng đèn, mặt nền sương (y)
            half4 _TiaMau;
            float4 _TiaDenCho[MAXDEN], _TiaDenMau[MAXDEN], _TiaDenHuong[MAXDEN]; int _TiaSoDen; // cho.w: 1/tầm; mau.w: 1 nếu là đèn pin; huong.w: cos nửa góc
            float Pha(float c, float g) { float k = 1 + g * g - 2 * g * c; return (1 - g * g) / (k * sqrt(k)); }
            half4 frag(Varyings i):SV_Target
            {
                float2 uv = i.texcoord; float z = SampleSceneDepth(uv);
                #if !UNITY_REVERSED_Z
                z = lerp(UNITY_NEAR_CLIP_VALUE, 1, z);
                #endif
                float3 cuoi = ComputeWorldSpacePosition(uv, z, UNITY_MATRIX_I_VP), o = _WorldSpaceCameraPos, d = cuoi - o; float dai = length(d); d /= dai; float L = min(dai, _TiaSo.y);
                int n = (int)_TiaSo.x; float buoc = L / n, lech = InterleavedGradientNoise(i.positionCS.xy, 0); Light nang = GetMainLight(); float cos_ = dot(d, nang.direction), nangPha = lerp(Pha(cos_, _TiaPha.x), 1, _TiaPha.y); half3 tong = 0;
                [loop] for (int k = 0; k < n; k++)
                {
                    float t = (k + lech) * buoc; float3 p = o + d * t; float dac = exp2(-max(0, p.y - _TiaPha.w) / _TiaSo.w);
                    #if defined(_MAIN_LIGHT_SHADOWS) || defined(_MAIN_LIGHT_SHADOWS_CASCADE)
                    float4 sc = TransformWorldToShadowCoord(p); float bong = BEYOND_SHADOW_FAR(sc) ? 1 : SAMPLE_TEXTURE2D_SHADOW(_MainLightShadowmapTexture, sampler_LinearClampCompare, sc.xyz); bong = lerp(bong, 1, GetMainLightShadowFade(p));
                    #else
                    float bong = 1;
                    #endif
                    [branch] if (_HTKMay.x > 0) bong *= BongMay(p.xz);
                    tong += _TiaMau.rgb * (nangPha * bong * dac);
                    [loop] for (int j = 0; j < _TiaSoDen; j++) if (_TiaDenMau[j].w > .5)
                    {
                        float3 v = p - _TiaDenCho[j].xyz; float r2 = max(dot(v, v), .04), r = sqrt(r2), c = dot(v / r, _TiaDenHuong[j].xyz), q = saturate(1 - pow(r * _TiaDenCho[j].w, 4));
                        tong += _TiaDenMau[j].rgb * (smoothstep(_TiaDenHuong[j].w, lerp(_TiaDenHuong[j].w, 1, .7), c) * q * q / (r2 + .35) * _TiaPha.z);
                    }
                }
                tong *= buoc;
                // Quầng quanh đèn tròn: tích phân 1/r² dọc tia nhìn có công thức kín
                [loop] for (int m = 0; m < _TiaSoDen; m++) if (_TiaDenMau[m].w < .5)
                {
                    float3 v = o - _TiaDenCho[m].xyz; float b = dot(d, v), h = sqrt(max(dot(v, v) - b * b, 0) + .02), q = saturate(1 - h * _TiaDenCho[m].w); tong += _TiaDenMau[m].rgb * ((atan((L + b) / h) - atan(b / h)) / h * q * q * _TiaPha.z);
                }
                return half4(min(tong * _TiaSo.z, 8), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "LamMin"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag
            float2 _TiaHuong;
            half4 frag(Varyings i):SV_Target
            {
                static const float NANG[4] = { .214, .190, .133, .074 }; float2 uv = i.texcoord; float z0 = SauMat(uv), w = NANG[0]; half3 c = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_PointClamp, uv, 0).rgb * w;
                [unroll] for (int k = 1; k < 4; k++) [unroll] for (int s = -1; s <= 1; s += 2)
                { float2 u = uv + _TiaHuong * _TiaCo.xy * (k * s); float e = NANG[k] * exp(-abs(SauMat(u) - z0) / (.06 * z0 + .02)); c += SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_PointClamp, u, 0).rgb * e; w += e; }
                return half4(c / w, 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ChongLen" Blend One One ColorMask RGB
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag
            half4 frag(Varyings i):SV_Target
            {
                // Lấy lại bốn điểm gần nhất của ảnh nhỏ, điểm nào cùng độ sâu thì nặng hơn: mép vật không bị lem sáng
                float2 uv = i.texcoord, g = uv * _TiaCo.zw - .5, f = frac(g), goc = (floor(g) + .5) * _TiaCo.xy; float z0 = SauMat(uv), w = 1e-4; half3 c = 0;
                [unroll] for (int k = 0; k < 4; k++) { float2 o = float2(k & 1, k >> 1), u = goc + o * _TiaCo.xy; float e = (o.x > 0 ? f.x : 1 - f.x) * (o.y > 0 ? f.y : 1 - f.y) / (.02 + abs(SauMat(u) - z0) / (.05 * z0 + .01)) + 1e-5; c += SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_PointClamp, u, 0).rgb * e; w += e; }
                return half4(c / w, 0);
            }
            ENDHLSL
        }
    }
}
