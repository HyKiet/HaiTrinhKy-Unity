Shader "HTK/HoangHon3"
{
    Properties { _Vai("Lá cờ", Float)=0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Vai;
            CBUFFER_END
            struct V { float4 clip:SV_POSITION; float2 uv:TEXCOORD0; float3 world:TEXCOORD1; float3 normal:TEXCOORD2; };
            V vert(float4 pos:POSITION,float2 uv:TEXCOORD0,float3 n:NORMAL)
            {
                V o;
                o.world=TransformObjectToWorld(pos.xyz);
                o.clip=TransformWorldToHClip(o.world);
                o.uv=uv;
                o.normal=TransformObjectToWorldNormal(n);
                return o;
            }
            float hat(float2 p)
            {
                float3 a=frac(float3(p.xyx)*float3(.1031,.1030,.0973));
                a+=dot(a,a.yzx+33.33);
                return frac((a.x+a.y)*a.z);
            }
            float vet(float2 p)
            {
                float2 a=floor(p),q=frac(p);
                q=q*q*(3-2*q);
                return lerp(lerp(hat(a),hat(a+float2(1,0)),q.x),
                    lerp(hat(a+float2(0,1)),hat(a+1),q.x),q.y);
            }
            half4 frag(V i):SV_Target
            {
                if(_Vai>.5)
                {
                    // Năm cánh thẳng trên mặt vải tỉ lệ 3:2.
                    float2 d=(i.uv-.5)*float2(1.5,1);
                    float a=abs(frac(atan2(d.x,d.y)*.7957747+.5)-.5)*1.256637;
                    float r=length(d)*cos(1.256637-a);
                    float sao=1-smoothstep(.091,.094,r);
                    float mau=.57+.54*abs(dot(normalize(i.normal),normalize(float3(-.55,.45,-.55))));
                    return half4(lerp(float3(.87,.018,.012),float3(1.28,.85,.04),sao)*mau,1);
                }
                float3 v=normalize(i.world-_WorldSpaceCameraPos);
                float t=_Time.y;
                float2 p=float2(v.x,v.y+.053);
                float2 sun=float2(-.286,.082);
                float dst=length(p-sun);
                float3 gold=float3(1.2,.46,.12);
                float3 sky=lerp(float3(1,.44,.16),float3(.18,.35,.59),smoothstep(.01,.36,p.y));
                float2 uv=p*float2(6,25)+float2(t*.033,3.3);
                float cloud=vet(uv)*.63+vet(uv*2.4)*.31+vet(uv*5.4)*.14;
                sky=lerp(sky,float3(.91,.53,.34),smoothstep(.53,.66,cloud)*.64);
                sky+=float3(1,.53,.18)*exp(-dst*9)*.9;
                sky+=float3(2,1.85,1.18)*(1-smoothstep(.045,.047,dst));
                if(p.y>=0)return half4(sky,1);
                float z=-p.y;
                float2 f=float2(v.x*5,12)/(z+.057);
                float w=vet(f+float2(t*.65,-t*3.1))*.7+vet(f*2.18-t*2.2)*.3;
                float3 sea=lerp(float3(.31,.34,.4),float3(.016,.15,.21),smoothstep(0,.27,z));
                sea*=.65+.62*w;
                float streak=abs(p.x-sun.x+(w-.5)*.18);
                sea+=gold*exp(-streak*10)*(.22+smoothstep(.38,.67,w)*1.38);
                sea+=float3(.32,.27,.18)*smoothstep(.72,.82,w);
                sea=lerp(sky*.6,sea,smoothstep(0,.009,z));
                return half4(sea,1);
            }
            ENDHLSL
        }
    }
}
