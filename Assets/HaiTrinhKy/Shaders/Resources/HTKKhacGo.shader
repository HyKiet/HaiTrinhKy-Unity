// Vẽ mặt cọc đang khắc dở vào một ảnh: gỗ trơn chuyển dần sang gỗ có chữ theo từng nhát đục của hai người (Scripts/Ch1B/IslandGame.Khac.cs).
Shader "HTK/KhacGo"
{
    Properties { [NoScaleOffset] _MainTex("Gỗ trơn", 2D) = "white" {} [NoScaleOffset] _Chu("Gỗ đã khắc", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" } ZWrite Off ZTest Always Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex, _Chu; float4 _Tien; // x, y: số chữ đã khắc ở cột phải và cột trái; z: vệt nắng lướt dọc cọc; w: vết đục còn mới
            struct V { float4 hcs:SV_POSITION; float2 uv:TEXCOORD0; };
            V vert(appdata_img v) { V o; o.hcs = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord; return o; }
            float Nhieu(float2 p) { float2 o = floor(p), f = frac(p); f = f * f * (3 - 2 * f); float4 r = frac(sin(float4(dot(o, float2(127.1, 311.7)), dot(o + float2(1, 0), float2(127.1, 311.7)), dot(o + float2(0, 1), float2(127.1, 311.7)), dot(o + 1, float2(127.1, 311.7)))) * 43758.55); return lerp(lerp(r.x, r.y, f.x), lerp(r.z, r.w, f.x), f.y); }
            half4 frag(V i):SV_Target
            {
                // Hàng chữ tính từ trên xuống: chữ đầu có tâm ở 145, cách nhau 132,3 điểm ảnh trên tấm cao 2048
                float hang = ((1 - i.uv.y) * 2048 - 145) / 132.3 + .5, tien = i.uv.x > .5 ? _Tien.x : _Tien.y, n = Nhieu(i.uv * float2(34, 180));
                half4 a = tex2D(_MainTex, i.uv), b = tex2D(_Chu, i.uv); float d = tien - hang + (n - .5) * .55, m = smoothstep(0, .12, d); half4 c = lerp(a, b, m);
                float net = saturate((dot(a.rgb, 1) - dot(b.rgb, 1)) * 1.6), moi = net * m * exp(-max(d, 0) * 1.1) * _Tien.w; c.rgb = lerp(c.rgb, half3(1, .80, .46) * (.80 + .4 * n), moi * .85);
                float quet = exp(-pow((_Tien.z - hang) * .75, 2)); c.rgb += (net * half3(1.1, .72, .25) + half3(.10, .07, .03)) * quet; return c;
            }
            ENDHLSL
        }
    }
}
