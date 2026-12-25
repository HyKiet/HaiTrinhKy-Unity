Shader "HTK/MuaDao"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+12" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _Dich, _HTKGio;
            float _HTKBao, _HTKChop;
            struct V { float4 pos:SV_POSITION; half3 mask:TEXCOORD0; float3 w:TEXCOORD1; };
            V vert(float3 seed:POSITION,float2 corner:TEXCOORD0)
            {
                V o;
                float s=frac(dot(seed,float3(29.13,37.94,51.57)));
                float3 cam=_WorldSpaceCameraPos;
                float3 center=cam-UNITY_MATRIX_V[2].xyz*12;
                float3 vol=float3(48,26,48);
                float3 drift=float3(_Dich.x,-_Time.y*(18+s*10),_Dich.y);
                float3 p=(frac(seed+(drift-center)/vol)-.5)*vol+center;
                float dist=distance(cam,p);
                float fade=smoothstep(1.6,5.4,dist)*(1-smoothstep(24,38,dist));
                float3 dir=normalize(float3(_HTKGio.x,-(18+s*10)/(6+6*_HTKGio.z),_HTKGio.y));
                float3 edge=cross(dir,p-cam);
                edge*=rsqrt(max(.0001,dot(edge,edge)));
                float width=(.005+.00058*dist)*(.63+.65*s)*_Dich.z;
                p+=dir*(corner.y-.5)*(.48+.84*s)*(.8+.2*_HTKGio.z)+edge*corner.x*width;
                // Chặn mưa dưới mái, kể cả khi mái bị ẩn lúc vào nhà.
                o.w=p;
                o.mask=half3(corner,fade*smoothstep(-.12,.18,p.y)*_HTKBao*(.15+.28*s));
                o.pos=TransformWorldToHClip(p);
                return o;
            }
            half4 frag(V i):SV_Target
            {
                float2 box=abs(i.w.xz-float2(2,-8.9))-float2(7.53,5.84);
                float roof=max(max(box.x,box.y),i.w.y-6.05);
                clip(roof);
                half a=smoothstep(0,.25,roof)*(1-abs(i.mask.x))*i.mask.z*(.2+.8*i.mask.y);
                return half4(half3(.43,.66,.91)+_HTKChop*.61,a);
            }
            ENDHLSL
        }
    }
}
