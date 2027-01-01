// Biển quanh các đảo (1B, trạm 48860, dựng bia 1956, đảo xanh 2026): mặt nước chung HTKNuoc.hlsl, thêm màu đầm san hô (T_Lagoon), độ sâu thật của đảo (HeightMap), sóng bão và vết tàu.
Shader "HTK/Water"
{
    Properties
    {
        [NonModifiableTextureData][NoScaleOffset] _Song("Ảnh sóng", 2D) = "gray" {}
        _Lagoon("Màu đầm san hô", 2D) = "white" {}
        _HeightMap("Độ cao đảo (m)", 2D) = "black" {}
        _Bounds("Vùng bản đồ (tâm x z, rộng, dài)", Vector) = (0,0,280,220)
        _Shallow("Nước cạn", Color) = (0.373,0.878,0.824,1)
        _Mid("Nước vừa", Color) = (0.133,0.651,0.847,1)
        _Deep("Nước sâu", Color) = (0.082,0.29,0.51,1)
        _Sky("Trời phản chiếu", Color) = (0.79,0.925,1,1)
        _Dinh("Đỉnh trời phản chiếu", Color) = (0.30,0.58,0.90,1)
        _Foam("Bọt", Color) = (1,1,1,1)
        _Trong("Nhìn xuyên (m)", Range(0.5,8)) = 2.6
        _SunDir("Hướng mặt trời", Vector) = (0.78,0.16,0.6,0)
        [HideInInspector] _DaoTram("Nắng trên đảo trạm", Float) = -1
        [HideInInspector] _DayTram("Đáy biển trạm", 2D) = "black" {}
        [HideInInspector] _VungTram("Vùng đáy biển", Vector) = (0,0,1,1)
        [HideInInspector] _LechLai("Độ lệch vệt sau lái", Vector) = (0,0,0,0)
        [HideInInspector] _Tau0("Tâm và hướng", Vector) = (0,0,0,0)
        [HideInInspector] _Co0("Kích thước và tốc độ", Vector) = (0,0,0,0)
        [HideInInspector] _Tau1("Tâm và hướng", Vector) = (0,0,0,0)
        [HideInInspector] _Co1("Kích thước và tốc độ", Vector) = (0,0,0,0)
        [HideInInspector] _Tau2("Tâm và hướng", Vector) = (0,0,0,0)
        [HideInInspector] _Co2("Kích thước và tốc độ", Vector) = (0,0,0,0)
        [Toggle] _TheoCanh("Lấy độ sâu từ vật trong cảnh (không có ảnh độ cao)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-10" }
        Pass
        {
            Name "Water" Tags { "LightMode"="UniversalForward" }
            Blend One Zero ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "HTKNuoc.hlsl"
            TEXTURE2D(_Lagoon); SAMPLER(sampler_Lagoon);
            TEXTURE2D(_DayTram); SAMPLER(sampler_DayTram);
            TEXTURE2D(_HeightMap); SAMPLER(sampler_HeightMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _Bounds; half4 _Shallow, _Mid, _Deep, _Sky, _Dinh, _Foam; float4 _SunDir; float _TheoCanh, _DaoTram, _Trong; float4 _VungTram;
                float4 _Tau0, _Tau1, _Tau2, _Co0, _Co1, _Co2, _LechLai;
            CBUFFER_END
            struct V { float4 hcs:SV_POSITION; float3 w:TEXCOORD0; float fog:TEXCOORD1; };
            float4 _HTKGio, _HTKSet;
            float _HTKBao, _HTKChop;
            float3 Swell(float2 p)
            {
                float2 d=_HTKGio.xy, b=float2(-d.y,d.x);
                float2 k=d*.46+b*.19, j=d*.71-b*.39;
                float3 phase=float3(dot(p,d)*.31,dot(p,k),dot(p,j))
                    -_Time.y*float3(1.84,2.19,2.93);
                float3 a,beta;
                sincos(phase,a,beta);
                float2 slope=d*(.31*.52*beta.x)+k*(.245*beta.y)+j*(.126*beta.z);
                return float3(slope,dot(a,float3(.52,.245,.126)));
            }
            V vert(float4 p:POSITION)
            {
                V o; o.w = TransformObjectToWorld(p.xyz);
                [branch] if(_DaoTram>=0 && _HTKBao>0) {
                    float2 st=(-o.w.xz-_VungTram.xy)/_VungTram.zw;
                    float edge=min(min(st.x,st.y),min(1-st.x,1-st.y));
                    float bed=SAMPLE_TEXTURE2D_LOD(_DayTram,sampler_DayTram,saturate(st),0).r;
                    float depth=lerp(9,-bed,smoothstep(0,.045,edge));
                    float amp=(.08+.92*smoothstep(.15,4.4,depth))*(1-smoothstep(155,205,max(abs(o.w.x),abs(o.w.z))));
                    o.w.y+=Swell(o.w.xz).z*_HTKBao*amp;
                }
                o.hcs=TransformWorldToHClip(o.w);
                o.fog=ComputeFogFactor(o.hcs.z);
                return o;
            }

            float hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float noise(float2 p)
            {
                float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
                return lerp(lerp(hash(i), hash(i + float2(1,0)), f.x), lerp(hash(i + float2(0,1)), hash(i + 1), f.x), f.y);
            }
            // Dải bọt nằm trên chính lưới sóng. pose = tâm, hướng mũi. size = nửa dài, nửa rộng, vận tốc, bão.
            // x: bọt vỡ, y: bóng tiếp xúc. Không viền kín theo khoảng cách tới vỏ.
            float2 Wake(float2 p, float4 pose, float4 size, float bend, float lace, float spray, float crest, float t)
            {
                float2 v = p - pose.xy;
                float speed = saturate(size.z);
                float reach = size.x + 4 + speed * 27;
                [branch] if (dot(v,v) > reach*reach || size.x <= 0) return 0;
                float z = dot(v,pose.zw);
                float x = dot(v,float2(pose.w,-pose.z));
                float u = z / size.x;
                float aft = max(0,-z-size.x);
                float width = size.y * (.94 - .30 * smoothstep(.51,1,-u)) * (1 - pow(saturate(u),3));
                float side = abs(x) - width;
                float shadow = (1 - smoothstep(-.45,1.3,side)) * (1 - smoothstep(.86,1.12,abs(u)));

                // Các mảng nước vỡ theo đỉnh sóng, không cùng pha ở hai mạn.
                float churn = noise(float2(x * 1.25, z * .68 + t * (.95 + speed * 2.3)) + spray);
                float froth = .42 * churn + .4 * lace + .18 * spray;
                float jitter = (froth - .47) * 1.65;
                float hit = smoothstep(-.22,.66,crest + spray * .38 + jitter * .55);
                float broken = smoothstep(.29,.64,froth);
                float flank = (1 - smoothstep(.02,.98 + .36 * speed,abs(side + jitter)))
                            * (1 - smoothstep(.75,1.03,abs(u)));
                float foam = flank * (.09 + .59 * hit * size.w) * broken;
                [branch] if (speed > .005)
                {
                    // Sóng mũi tách sang hai bên, loang rộng rồi tan sau lái.
                    float behind = max(0,size.x * .96 - z);
                    float bow = smoothstep(.34,.77,u) * (1 - smoothstep(.92,1.11,u));
                    float bowFoam = bow * (1 - smoothstep(.12,1.43,abs(side + jitter - .15)));
                    float drift = bend * smoothstep(0,16,aft);
                    float arm = abs(x - drift) - .21 * size.y - behind * .268 + jitter * (1.1 + .056 * behind);
                    float ridge = (1 - smoothstep(.04,.66 + behind * .058,abs(arm)))
                                * smoothstep(.1,2,behind) * (1 - smoothstep(.1,17,aft));
                    float mixWidth = size.y * .89 + aft * .15;
                    float prop = (1 - smoothstep(0,mixWidth,abs(x - drift + jitter * 1.65)))
                               * smoothstep(.87,1.18,-u);
                    float fade = 1 - smoothstep(0,1.2 + 24 * speed,aft);
                    float trail = max(.88 * ridge, .96 * prop) * fade;
                    foam = max(foam, speed * max(bowFoam,trail) * (.18 + .82 * broken) * (.79 + .21 * hit));
                }
                return float2(foam,shadow);
            }
            half4 frag(V i):SV_Target
            {
                float t = _Time.y; float2 p = i.w.xz; float dist = distance(i.w, _WorldSpaceCameraPos);
                // Độ sâu: bản đồ độ cao của đảo, rồi vật thấy qua mặt nước (đá, cọc, mạn ghe) để bọt ôm đúng chân vật
                float2 uv = (p - _Bounds.xy) / _Bounds.zw + .5, e = smoothstep(0, .06, uv) * smoothstep(0, .06, 1 - uv); float inside = _TheoCanh > .5 ? 0 : e.x * e.y, zNhin; float2 suv = GetNormalizedScreenSpaceUV(i.hcs);
                float ground = _TheoCanh > .5 ? -40 : lerp(-9, SAMPLE_TEXTURE2D(_HeightMap, sampler_HeightMap, saturate(uv)).r, inside);
                if (_DaoTram >= 0) { float2 st = (-p - _VungTram.xy) / _VungTram.zw, fade = smoothstep(0, .036, min(st, 1 - st)); ground = max(ground, lerp(-9, SAMPLE_TEXTURE2D(_DayTram, sampler_DayTram, saturate(st)).r, fade.x * fade.y)); }
                ground = max(ground, DayNhin(suv, zNhin));

                float bao = _DaoTram >= 0 ? _HTKBao : 0; Gon g = GonSong(p, t, dist); float3 lon = SongLon(p, t) * (.55 * (1 - bao) * (1 - smoothstep(120, 420, dist))), swell = 0; [branch] if (bao > 0) swell = Swell(p);
                Nuoc k; k.w = i.w; k.sau = max(0, i.w.y - ground); k.doc = g.doc * (.36 + .26 * bao) + lon.xy + bao * swell.xy * (1 - smoothstep(75, 164, dist)); k.lap = g.lap; k.n = normalize(float3(-k.doc.x, 1, -k.doc.y)); k.v = normalize(_WorldSpaceCameraPos - i.w); k.suv = suv; k.bot = g.bot; k.botTo = g.botTo; k.rong = g.rong; k.cao = saturate(g.cao * .74 + .13 + lon.z * .30 + bao * swell.z * .42);
                Light ml = GetMainLight(TransformWorldToShadowCoord(i.w)); k.bongMat = lerp(.35, 1, ml.shadowAttenuation); k.nangMau = ml.color * lerp(1, .55, bao); k.nang = normalize(_SunDir.xyz);
                MauNuoc m; m.can = _Shallow.rgb; m.vua = _Mid.rgb; m.sau = _Deep.rgb; m.chan = _Sky.rgb; m.dinh = _Dinh.rgb; m.trong_ = _Trong * (1 - .45 * bao);
                if (inside > 0) { half3 dam = SAMPLE_TEXTURE2D(_Lagoon, sampler_Lagoon, saturate(1 - uv)).rgb; m.can = lerp(m.can, dam, .34 * inside); m.vua = lerp(m.vua, dam, .50 * inside); m.sau = lerp(m.sau, dam, .40 * inside); }
                half3 col = ToNuoc(k, m); half3 nang = NangNuoc(k, dist);

                // Bọt ven bờ và đầu sóng bạc
                float foam = BotBo(k.sau, t, g.bot, g.botTo, g.rong), wake = 0; foam = max(foam, BotTan(g.bot, smoothstep(.74, .95, k.cao + (g.rong - .5) * .2) * (1 - smoothstep(90, 260, dist)) * smoothstep(.6, 2.5, k.sau) * .52));
                [branch] if (bao > 0)
                {
                    float live = bao * (1 - smoothstep(80, 175, dist)), along = dot(p, _HTKGio.xy), crossWind = dot(p, float2(-_HTKGio.y, _HTKGio.x)); float4 vet = SAMPLE_TEXTURE2D(_Song, sampler_Song, float2(along * .052 - t * .20, crossWind * .021)); float spray = vet.b * .55 + vet.a * .45;
                    float comb = swell.z + spray * .34 + .20 * g.cao, cap = BotTan(g.bot, smoothstep(.50, .86, comb) * smoothstep(.07, 1.35, k.sau) * .86); float lip = 1 - smoothstep(.02, .06 + fwidth(comb), abs(comb - .72)); cap = max(cap, lip * smoothstep(.32, .56, spray) * .72);
                    foam = max(foam, live * max(cap, smoothstep(.58, .80, vet.a) * smoothstep(-.25, .6, swell.z) * .30 * smoothstep(.5, 2, k.sau))); // vệt bọt kéo dài theo chiều gió
                    col *= 1 + live * swell.z * .38; col += live * half3(.012,.074,.098) * smoothstep(.22, .70, comb);
                    [branch] if (_Co0.x > 0 && dist < 195)
                    {
                        // Hai tàu chạy gần nhau thì vệt nước chồng lên nhau, không cắt ngang
                        float2 vetTau = 0;
                        float2 d0 = p - _Tau0.xy, d1 = p - _Tau1.xy, d2 = p - _Tau2.xy;
                        [branch] if (dot(d0,d0) < 2100) vetTau = Wake(p,_Tau0,_Co0,_LechLai.x,g.bot,spray,swell.z,t);
                        [branch] if (dot(d1,d1) < 2100) vetTau = max(vetTau,Wake(p,_Tau1,_Co1,_LechLai.y,g.bot,spray,swell.z,t));
                        [branch] if (dot(d2,d2) < 2100) vetTau = max(vetTau,Wake(p,_Tau2,_Co2,_LechLai.z,g.bot,spray,swell.z,t));
                        vetTau *= 1 - smoothstep(160,195,dist);
                        wake = vetTau.x;
                        col *= 1 - vetTau.y * .19;
                        // Không áp bọt bờ biển lên phần vỏ tàu chìm dưới nước.
                        foam = max(foam * (1 - .94 * vetTau.y), wake);
                    }
                    float gleam = dot(normalize(p - _WorldSpaceCameraPos.xz + .0001), _HTKSet.xy); col += bao * _HTKChop * half3(.35,.53,.81) * (.075 + smoothstep(.94, 1, gleam) * (.35 + .48 * spray + k.doc.x));
                }
                col += nang * (1 - foam); half3 sangBot = ml.color * .62 * k.bongMat + lerp(.40, .52, bao) + .08 * g.cao; col = lerp(col, _Foam.rgb * sangBot, foam); col = lerp(col, half3(.81,.965,1), wake * .36);
                return half4(SuongNang(col, i.w, i.fog), 1);
            }
            ENDHLSL
        }
    }
}
