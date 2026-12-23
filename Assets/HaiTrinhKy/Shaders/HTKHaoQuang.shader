// Hào quang cộng sáng sau con số và quanh khe la bàn: quầng, tia xoay, vòng loang lúc vừa bừng lên.
Shader "HTK/HaoQuang"
{
    Properties { [HDR]_Mau("Màu", Color) = (1,0.66,0.26,1) _Manh("Độ mạnh", Range(0,3)) = 0 _Loang("Vòng loang (0..1)", Range(0,1)) = 0 _Tia("Tia sáng", Range(0,1)) = 1 _Rong("Lỗ giữa (0..1)", Range(0,1)) = 0  _Toi("Phủ tối phía sau", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+5" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _Mau; float _Manh, _Loang, _Tia, _Rong, _Toi; CBUFFER_END
            struct V { float4 hcs:SV_POSITION; float2 uv:TEXCOORD0; };
            V vert(float4 p:POSITION, float2 uv:TEXCOORD0) { V o; o.hcs = TransformObjectToHClip(p.xyz); o.uv = uv * 2 - 1; return o; }
            half4 frag(V i):SV_Target
            {
                float r = length(i.uv), a = atan2(i.uv.y, i.uv.x), t = _Time.y, tat = saturate(1 - r);
                float tia = pow(saturate(.5 + .5 * sin(a * 9 + t * .35) * sin(a * 5 - t * .22 + 1.3)), 3) * tat * smoothstep(.05, .3, r) * 1.3;
                float quang = tat * tat * tat * .85; if (_Rong > 0) quang = exp(-pow((r - _Rong) * 11, 2)) * .9;
                float x = (r - _Loang) * 16, vong = exp(-x * x) * (1 - _Loang) * step(.001, _Loang) * 1.3;
                return half4(_Mau.rgb * ((quang + tia * _Tia) * _Manh + vong), _Toi * smoothstep(1, .45, r)); // _Toi: phủ tối phía sau cho con số nổi lên
            }
            ENDHLSL
        }
    }
}
