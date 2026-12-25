// Vòm trời vẽ tay của chương 2: chuyển sắc ba tầng, dãy cumulus sát chân trời, mây nhỏ, mây tơ trên cao; _Phu kéo mây dông phủ kín. Màu do DaoTram.cs đặt theo thời tiết.
Shader "HTK/Troi"
{
    Properties
    {
        [NoScaleOffset] _May("Mây (Tools/dung-troi.py)", 2D) = "black" {}
        _Dinh("Đỉnh trời", Color) = (0.12,0.38,0.80,1)
        _Giua("Giữa trời", Color) = (0.31,0.62,0.92,1)
        _Chan("Chân trời", Color) = (0.75,0.90,0.95,1)
        _MayS("Mây: chỗ sáng", Color) = (1,1,1,1)
        _MayT("Mây: chỗ tối", Color) = (0.62,0.74,0.90,1)
        _NangMau("Quầng nắng", Color) = (1,0.93,0.75,1)
        _NangHuong("Hướng nắng", Vector) = (0,1,0,0)
        _Phu("Mây dông phủ", Range(0,1)) = 0
        _Troi("Quãng mây trôi", Float) = 0
        _Xoay("Xoay vòm", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "HTKDao.hlsl"
            TEXTURE2D(_May); SAMPLER(sampler_May); half4 _Dinh, _Giua, _Chan, _MayS, _MayT, _NangMau; float4 _NangHuong; float _Phu, _Troi, _Xoay;
            struct V { float4 hcs:SV_POSITION; float3 d:TEXCOORD0; };
            V vert(float4 p:POSITION) { V o; o.hcs = TransformObjectToHClip(p.xyz); o.d = p.xyz; return o; }
            float Fbm(float2 p) { return DaoOn(p) * .5 + DaoOn(p * 2.1 + 3) * .27 + DaoOn(p * 4.3 + 7) * .15 + DaoOn(p * 8.9 + 1) * .08; }
            half4 May(float u, float v) { v = clamp(v, .002, .998); u = frac(u); return SAMPLE_TEXTURE2D_LOD(_May, sampler_May, float2(u, v), 0); }
            float Gay(float h, float seed)
            {
                float f=h*53, j=floor(f);
                float a=frac((j+seed)*.113); float b=frac((j+1+seed)*.113);
                return lerp(frac(91.7*a*a),frac(91.7*b*b),frac(f))-.5;
            }
            float Tia(float h)
            {
                return .087*Gay(h*.26,_HTKSet.z)+.033*Gay(h,_HTKSet.z+8)
                    +.012*Gay(h*4.3,_HTKSet.z+19)+.004*Gay(h*13.1,_HTKSet.z+3);
            }
            float Nhanh(float x, float h, float y, float slope)
            {
                float k=y-h;
                float dx=abs(x-Tia(y)-k*slope-.57*(Tia(.9+k)-Tia(.9))*smoothstep(0,.045,k));
                return (1-smoothstep(.0003,.0017,dx))*step(0,k)*(1-smoothstep(.012,.137,k));
            }
            // Mắt bão trong hệ tọa độ hướng nhìn, không cắt qua địa hình hay vật thể.
            // xy: phương vị tâm, z: độ hiện, w: thời gian kể từ khi xác định hướng.
            float4 _TamBao;
            half3 MatBao(half3 sky,float3 view,float bank)
            {
                float front=dot(view.xz,_TamBao.xy);
                if(front<.54 || view.y<0 || view.y>.68) return sky;
                // Giữ pha cuộn khác nhau giữa ba lần đo.
                float t=_TamBao.w+dot(_TamBao.xy,float2(3.8,6.1));
                float x=dot(view.xz,float2(_TamBao.y,-_TamBao.x))/front;
                float y=view.y/front;
                float2 p=float2(x*1.49,(y-.288)*3.83);
                float r=length(p);
                float veil=Fbm(float2(x*16+y*3+t*.24,y*2.4+t*.47));
                float rain=smoothstep(.38,.67,veil)*(1-smoothstep(.06,.26,y))*(1-smoothstep(.25,.79,abs(x)));
                sky=lerp(sky,half3(.038,.083,.137),rain*.56*_TamBao.z);
                if(r>1.3) return sky;
                float drift=Fbm(p*3.7+float2(.16,-.08)*t);
                p+=float2(drift-.5,veil-.5)*.126*saturate(r*4);
                r=length(p);
                // Xoắn theo bán kính, hai tầng mây trượt tương đối.
                float s,c;
                sincos(2.42*r-t*.37-.55*drift,s,c);
                float2 q=float2(p.x*c-p.y*s,p.x*s+p.y*c);
                float body=Fbm(q*4+float2(.23*t,7));
                float detail=Fbm(p*float2(12,8)+float2(5,-.34*t)+body*.83);
                // Mép các cụm mây hứng sáng, mặt dưới khuất sáng.
                float billow=detail-Fbm(p*float2(12,8)+float2(5.08,.18-.34*t)+body*.83);
                float a=atan2(q.y,q.x+1e-6);
                float arm=sin(4*a+body*3.3+1.5*detail)*.5+.5;
                float h=body*.43+detail*.24+arm*.33+.26*billow;
                float edge=r+.18*(.5-drift)+.12*(.5-detail);
                float wall=1-smoothstep(.012,.14,abs(edge-.209));
                float cover=smoothstep(.109,.194,edge)*(1-smoothstep(.54,1.18,edge-.28*(h-.5)));
                float shade=smoothstep(.29,.72,h+.135*p.y+.085*q.x);
                float rim=smoothstep(.58,.86,h+.12*wall);
                half3 cloud=lerp(half3(.008,.023,.055),half3(.215,.336,.461),shade);
                cloud+=half3(.29,.39,.48)*(rim*.74+wall*.39)*(.47+detail);
                cloud*=1.0+.92*billow;
                cloud+=half3(.14,.19,.31)*_HTKChop*(.7+wall+rim);
                float spark=pow(saturate(sin(t*2.7-1.65)),16)*exp2(-32*dot(p-float2(-.32,.06),p-float2(-.32,.06)));
                cloud+=half3(.21,.37,.57)*spark;
                sky=lerp(sky,half3(.012,.034,.069)+bank*.023,(1-smoothstep(.08,.235,edge))*.92*_TamBao.z);
                return lerp(sky,cloud,cover*_TamBao.z*smoothstep(.015,.12,y));
            }
            half4 frag(V i):SV_Target
            {
                float3 d = normalize(i.d); float cao = degrees(asin(clamp(d.y, -1, 1))), goc = atan2(d.x, d.z) / 6.28318 + _Xoay; half3 c = lerp(_Chan.rgb, _Giua.rgb, smoothstep(0, 12, cao)); c = lerp(c, _Dinh.rgb, smoothstep(9, 49, cao));
                float nang = saturate(dot(d, normalize(_NangHuong.xyz))); half3 quang = _NangMau.rgb * (pow(nang, 7) * .22 + pow(nang, 60) * .4); c += quang * (1 - _Phu);
                float2 p = d.xz / (max(d.y, 0) + .16);
                // Mây tơ: vệt dài mảnh như quệt cọ khô
                [branch] if(_Phu<.98) {
                    float to=Fbm(float2(dot(p,float2(.8,.6))*.5+_Troi*.6,dot(p,float2(-.6,.8))*3.1+Fbm(p*.7)*2));
                    to=smoothstep(.5,.86,to)*smoothstep(12,34,cao)*(1-_Phu);
                    c=lerp(c,_MayS.rgb,to*.5);
                }
                half4 b = May(goc * 4 + _Troi * .5 + .13, (cao - 4) / 21); half a2 = b.a * step(4, cao) * (1 - .6 * _Phu); half3 m2 = lerp(_MayT.rgb, _MayS.rgb, smoothstep(.12, .9, b.b)); c = lerp(c, m2 + quang * .5, a2 * .96);
                half4 a = May(goc * 3 + _Troi * .2, cao / 26); half a1 = a.g * step(0, cao); half3 m1 = lerp(_MayT.rgb, _MayS.rgb, smoothstep(.1, .88, a.r)); m1 = lerp(m1, _Chan.rgb, .31 * (1 - smoothstep(0, 9, cao))); c = lerp(c, m1 + quang * .6, a1);
                // Mây dông: tầng cuộn thấp, sáng lên khi có chớp
                if (_Phu>0)
                {
                    float2 q=p*.52+_HTKMay.yz*(2.6/900.);
                    float curl=Fbm(q*1.6+_Troi);
                    float mass=Fbm(q+curl*1.28);
                    float front=Fbm(q*1.64+mass+5.2);
                    float sheet=smoothstep(.27,.66,mass)*smoothstep(0,8,cao);
                    half3 back=lerp(_Chan.rgb,_MayS.rgb,smoothstep(.33,.76,front));
                    half3 low=lerp(_MayT.rgb,_MayS.rgb,smoothstep(.26,.86,front)*.51);
                    half3 bank=lerp(back,low,smoothstep(.31,.55,mass));
                    bank+=half3(.065,.098,.145)*(1-smoothstep(.008,.07,abs(mass-.375)))*front;
                    c=lerp(c,bank,_Phu*saturate(.74*sheet+.6*smoothstep(0,17,cao)));
                    float veil=smoothstep(.42,.78,DaoOn(float2(goc*58+_Troi*3,cao*.06+curl)));
                    c=lerp(c,_Chan.rgb,veil*(1-smoothstep(0,18,cao))*_Phu*.64);
                    [branch] if (_TamBao.z>.001) c=MatBao(c,d,front);
                    [branch] if (_HTKChop>.001)
                    {
                        float h=d.y, facing=dot(d.xz,_HTKSet.xy);
                        float x=dot(d.xz,float2(_HTKSet.y,-_HTKSet.x));
                        float halo=saturate(facing*1.2)*exp2(-10*abs(x)-4*abs(h-.29));
                        c+=half3(.49,.7,1)*_HTKChop*(.10+halo*(.6+front));
                        [branch] if(facing>.6 && abs(x)<.35 && h>0 && h<.56) {
                            float dx=abs(x-Tia(h));
                            float forks=Nhanh(x,h,.305,.87)+Nhanh(x,h,.217,-.65)+Nhanh(x,h,.137,.46);
                            float bolt=(1-smoothstep(.00055,.0024,dx))*2.7 + .85*forks + .83*exp2(-dx*119);
                            c+=half3(.68,.84,1)*bolt*_HTKChop*smoothstep(0,.047,h)*(1-smoothstep(.31,.52,h));
                        }
                    }
                }
                c = lerp(_Chan.rgb, c, smoothstep(-1.2, 1.6, cao)); return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
