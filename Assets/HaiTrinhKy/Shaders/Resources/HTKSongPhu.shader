// Con sóng dâng kín màn hình để đổi cảnh rồi rút xuống (Scripts/SanKhau/SongPhu.cs). Lượt 0 phủ lên ảnh vừa vẽ, lượt 1 vẽ lưới nắng dưới nước cho ngọn đèn hắt lên trần phòng.
Shader "HTK/SongPhu"
{
    Properties { [NonModifiableTextureData][NoScaleOffset] _Song("Ảnh sóng", 2D) = "gray" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" } ZWrite Off ZTest Always Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        TEXTURE2D(_Song); SAMPLER(sampler_Song); float _Luc;
        struct V { float4 hcs:SV_POSITION; float2 uv:TEXCOORD0; };
        V vert(uint id:SV_VertexID) { V o; o.uv = float2((id << 1) & 2, id & 2); o.hcs = float4(o.uv * 2 - 1, UNITY_NEAR_CLIP_VALUE, 1);
            #if UNITY_UV_STARTS_AT_TOP
            o.uv.y = 1 - o.uv.y;
            #endif
            return o; }
        float4 Song(float2 p) { return SAMPLE_TEXTURE2D(_Song, sampler_Song, p); }
        ENDHLSL
        Pass
        {
            Name "Phu"
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            TEXTURE2D_X(_HTKCanh); float _Phu, _Rut, _Toi; // _Phu: nước dâng 0..1, _Rut: nước rút 0..1
            // Bọt khí nổi lên: mỗi ô lưới một hạt
            float BotKhi(float2 p, float k, float toc, float t)
            {
                p = p * k + float2(0, -t * toc); float2 o = floor(p), f = frac(p) - .5; float3 r = frac(sin(float3(dot(o, float2(127.1, 311.7)), dot(o, float2(269.5, 183.3)), dot(o, float2(419.2, 371.9)))) * 43758.5453); if (r.z < .55) return 0;
                f -= (r.xy - .5) * .55; f.x += sin(t * 3 + r.x * 6.3) * .06; float R = .05 + .15 * r.z * r.x, d = length(f); return smoothstep(R, R * .80, d) * (.25 + .75 * smoothstep(R * .45, R, d)) + smoothstep(R * .30, 0, length(f + R * float2(.35, -.35))) * .8;
            }
            half4 frag(V i):SV_Target
            {
                float2 uv = i.uv; float asp = _ScreenParams.x / _ScreenParams.y, t = _Luc; float2 p = float2(uv.x * asp, uv.y); float h = _Rut > 0 ? 1 - _Rut : _Phu;
                // Mép nước: một con sóng nghiêng, lúc dâng ập từ trái sang, lúc rút chảy về phải
                float4 s0 = Song(float2(p.x * .22 - t * .10, .31 + t * .02)); float nghieng = (uv.x - .5) * (_Rut > 0 ? .30 : -.42) * sin(3.14159 * saturate(h)), muc = lerp(-.42, 1.42, h) + nghieng + .055 * sin(p.x * 2.4 + t * 2.3) + .030 * sin(p.x * 5.3 - t * 3.4) + (s0.b - .5) * .16; float d = muc - uv.y;
                float4 s1 = Song(p * float2(.34, .50) + t * float2(-.07, .05)), s2 = Song(p * float2(.80, 1.15) + t * float2(.06, -.12)); float2 gon = s1.rg + s2.rg - 1;
                float2 lech; half3 c;
                float duoi = smoothstep(0, .012, d), day = saturate(d * 1.15 + pow(saturate(h), 4) * 1.35) * duoi;
                // Trên mép nước khi đang rút: ống kính còn ướt, nước chảy thành vệt xuống dưới
                float uot = _Rut > 0 ? (1 - duoi) * pow(saturate(1.12 - _Rut), 1.4) : 0; float4 v1 = Song(float2(p.x * 1.10, p.y * .16 + t * .16)); float vet = smoothstep(.50, .74, v1.b);
                lech = lerp((v1.rg - .5) * float2(.11, .05) * uot * (.35 + vet), gon * .050 + float2(0, -.02 * saturate(1 - d * 8)), duoi);
                c = SAMPLE_TEXTURE2D_X_LOD(_HTKCanh, sampler_LinearClamp, saturate(uv + lech), 0).rgb; c *= 1 + uot * vet * .22;
                [branch] if (d > -.12)
                {
                    // Thân nước: trên sáng dưới thẫm, tia nắng xiên từ mặt nước, mạng nắng lay động, bọt khí
                    float sauD = saturate(1 - uv.y + (1 - h) * .2); half3 than = lerp(lerp(half3(.085,.56,.60), half3(.075,.27,.36), _Toi), lerp(half3(.006,.080,.17), half3(.004,.030,.075), _Toi), smoothstep(.02, .95, sauD)); float2 tia = float2(p.x * .55 + p.y * .30, .17 + t * .018); float ray = pow(saturate(Song(tia).b * .7 + Song(tia * 2.3 + .4).b * .5 - .12), 3) * smoothstep(1.0, .1, sauD);
                    float luoi = pow(saturate(min(s1.a, s2.a) * 1.7), 4); than += (half3(.45,.95,.85) * ray * .75 + half3(.35,.85,.75) * luoi * .17 * (1.1 - sauD)) * (1 - .75 * _Toi); float khi = BotKhi(p, 5, 1.5, t) * .55 + BotKhi(p + 7.3, 9, 2.2, t) * .7 + BotKhi(p + 3.1, 17, 2.9, t) * .5; than += half3(.55,.95,.95) * khi * .55 * (.35 + .65 * sin(3.14159 * saturate(h * .9)));
                    half3 qua = c * exp(-d * half3(4.2, 1.5, 1.2) * 1.4); c = lerp(c, lerp(qua + than * saturate(d * 1.6 + .12), than, day), duoi);
                    // Mép sóng: đường sáng của mặt nước, dải bọt ren rồi bụi nước bắn lên
                    float mang = s2.a * .65 + s1.a * .35, min_ = Song(p * float2(1.9, 2.4) + float2(t * .10, -t * .22)).a, bot = smoothstep(.40, .66, mang * .5 + min_ * .5 + .30 * (1 - smoothstep(0, .06, d))) * (1 - smoothstep(.03, .24, d)) * duoi, vien = 1 - smoothstep(.002, .016, abs(d - .004)); float bui = smoothstep(.70, .86, Song(p * float2(2.3, 2.9) + float2(-t * .3, -t * .8)).b) * smoothstep(-.12, -.004, d) * (1 - duoi);
                    c = lerp(c, lerp(half3(.95,1.05,1.02), half3(.42,.82,.82), smoothstep(.01, .17, d)), saturate(bot * .92 + vien * .85 + bui * .8));
                }
                return half4(c, 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "LuoiNang"
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half4 frag(V i):SV_Target { float2 p = i.uv; float a = Song(p * .55 + _Luc * float2(.030, .012)).a, b = Song(p.yx * .72 - _Luc * float2(.024, .030)).a, k = pow(saturate(min(a, b) * 1.75), 2.6), r = length(p - .5) * 2; k = (.10 + 1.4 * k) * smoothstep(1, .55, r); return half4(k, k, k, k); }
            ENDHLSL
        }
    }
}
