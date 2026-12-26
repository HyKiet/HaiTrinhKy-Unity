Shader "HTK/BongNuocKyUc"
{
    SubShader
    {
        Tags { "Queue"="Transparent+12" "RenderType"="Transparent" }
        Pass
        {
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Varying { float4 pos: SV_POSITION; float2 uv:TEXCOORD0; };
            Varying vert(appdata_base v)
            {
                Varying o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy*2-1;
                return o;
            }
            half4 frag(Varying i):SV_Target
            {
                float2 p = i.uv;
                float r = length(p);
                float aa = max(fwidth(r),.02);
                float edge = 1-smoothstep(.81-aa,.85+aa,r);
                float rim = smoothstep(.65-aa,.83,r)*edge;
                float shine = (1-smoothstep(.045,.11+aa,abs(r-.62))) *
                    smoothstep(.29,.61,dot(p,float2(-.57,.82)));
                float glint = 1-smoothstep(.04,.105+aa,length(p-float2(.39,-.51)));
                float a = .09*edge + rim*.58 + shine*.94 + glint*.76;
                return half4(lerp(half3(.09,.54,.63),half3(.95,1,.97),saturate(.54*rim+shine+glint)),saturate(a));
            }
            ENDHLSL
        }
    }
}
