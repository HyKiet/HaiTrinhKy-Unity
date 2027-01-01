// Mặt nước dùng chung cho mọi biển trong game (trừ biển sa bàn): gợn sóng, khúc xạ đáy, phản chiếu trời, nắng xuyên ngọn sóng, bọt.
// Gợn và bọt lấy từ một ảnh lặp T_SongNuoc (Tools/ve-song.py): rg độ dốc, b độ cao, a mạng bọt. Ba lần đọc ảnh thay cho nhiễu tính trong shader.
#ifndef HTK_NUOC_INCLUDED
#define HTK_NUOC_INCLUDED
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
#include "HTKAnhSang.hlsl"
TEXTURE2D(_Song); SAMPLER(sampler_Song);

// Bốn con sóng lớn: hướng x, z, số sóng, biên độ (m). Trùng với SongBien.cs để thuyền nhấp nhô đúng mặt nước.
static const float4 SONG_LON[4] = { float4(.970,.243,.139,.34), float4(.707,-.707,.214,.21), float4(.316,.949,.331,.12), float4(-.832,.555,.503,.065) };
/// xy: độ dốc, z: độ cao
float3 SongLon(float2 p, float t)
{
    float3 r = 0; [unroll] for (int i = 0; i < 4; i++) { float4 s = SONG_LON[i]; float a, b; sincos(dot(p, s.xy) * s.z - t * 2.35 * sqrt(s.z), a, b); r += float3(s.xy * (s.w * s.z * b), s.w * a); } return r;
}

struct Gon { float2 doc; float2 lap; float cao; float bot; float botTo; float rong; };
/// Gợn sóng nhỏ: doc = độ dốc, lap = độ dốc của lớp mịn nhất (nắng lấp lánh), cao 0..1, bot = mạng bọt mịn, botTo = mạng bọt thưa, rong = loang lớn
Gon GonSong(float2 p, float t, float xa)
{
    Gon g; float2 q = float2(p.x * .927 - p.y * .375, p.x * .375 + p.y * .927), r = float2(p.x * .857 + p.y * .515, -p.x * .515 + p.y * .857);
    float4 a = SAMPLE_TEXTURE2D(_Song, sampler_Song, p * .0221 + t * float2(-.0105, -.0040)), b = SAMPLE_TEXTURE2D(_Song, sampler_Song, q * .0583 + t * float2(-.0240, .0060)), c = SAMPLE_TEXTURE2D(_Song, sampler_Song, r * .163 + t * float2(-.0470, -.0230));
    float2 da = a.rg * 2 - 1, db = b.rg * 2 - 1, dc = c.rg * 2 - 1; db = float2(db.x * .927 + db.y * .375, -db.x * .375 + db.y * .927); dc = float2(dc.x * .857 - dc.y * .515, dc.x * .515 + dc.y * .857);
    float gan = 1 - smoothstep(30, 190, xa); g.lap = dc; g.doc = da * .40 + db * .34 + dc * (.10 + .20 * gan); g.cao = a.b * .56 + b.b * .30 + c.b * .14; g.bot = c.a * .62 + b.a * .38; g.botTo = b.a * .7 + a.a * .3; g.rong = a.a; return g;
}
/// Bọt tan dần: day 0..1 là lượng bọt, mang là mạng bọt
float BotTan(float mang, float day) { float n = 1 - day; return smoothstep(n - .02, n + .20, mang) * smoothstep(0, .06, day); }

/// Độ cao đáy (y thế giới) nhìn thấy ở điểm màn hình suv; trời thì coi như rất sâu
float DayNhin(float2 suv, out float mat) { float z = SampleSceneDepth(suv); mat = LinearEyeDepth(z, _ZBufferParams); return z == UNITY_RAW_FAR_CLIP_VALUE ? -40 : ComputeWorldSpacePosition(suv, z, UNITY_MATRIX_I_VP).y; }

struct Nuoc { float3 w; float3 n; float3 v; float2 doc; float2 lap; float2 suv; float sau; float cao; float bot; float botTo; float rong; float bongMat; half3 nangMau; float3 nang; };
struct MauNuoc { half3 can, vua, sau, chan, dinh; float trong_; /* trong: mét nhìn xuyên được */ };

/// Màu nước chưa có bọt
half3 ToNuoc(Nuoc k, MauNuoc m)
{
    // Đáy nhìn xuyên qua mặt nước, lệch theo gợn sóng
    float zMat = dot(k.w - _WorldSpaceCameraPos, -UNITY_MATRIX_V[2].xyz), z2, z3; float2 lech = k.doc * .11 * saturate(k.sau * .7) / (1 + zMat * .035); float y2 = DayNhin(k.suv + lech, z2); float2 suv = k.suv + (z2 > zMat ? lech : 0);
    float sau = z2 > zMat ? min(k.sau, max(0, k.w.y - y2)) : k.sau; half3 day = SampleSceneColor(suv);
    // Lưới nắng dưới nước cạn
    float luoi = pow(saturate(min(k.bot, k.botTo) * 1.55), 5); day *= 1 + k.nangMau * k.bongMat * luoi * 1.5 * smoothstep(.05, .5, sau) * (1 - smoothstep(2.2, 5.5, sau));
    float di = sau / (m.trong_ * max(.20, k.v.y)); half3 qua = exp(-di * half3(3.1, 1.02, .82)); // đỏ mất trước, lam còn lại
    float g = saturate(k.cao * 1.25 - .18 + (k.rong - .5) * .30);
    half3 than = lerp(m.can * (.80 + .34 * g), lerp(m.sau, m.vua, smoothstep(.12, .95, g) * .80) , smoothstep(.10, 1.25, sau / m.trong_));
    // Nắng xuyên qua ngọn sóng mỏng khi nhìn ngược nắng
    float xuyen = pow(saturate(dot(normalize(k.v.xz + 1e-4), -normalize(k.nang.xz + 1e-4)) * .5 + .5), 2) * smoothstep(.50, .92, k.cao) * (.35 + .65 * saturate(length(k.doc) * 3)); than += m.can * k.nangMau * xuyen * .34 * k.bongMat;
    half3 c = day * qua + than * (1 - qua) * (.80 + .20 * k.bongMat);
    // Trời phản chiếu: chân trời sáng, đỉnh trời đậm
    float nv = saturate(dot(k.n, k.v)), F = .025 + .84 * pow(1 - nv, 4.6); float3 r = reflect(-k.v, k.n); float cao = saturate(abs(r.y)); half3 troi = lerp(m.chan, m.dinh, sqrt(cao)); troi += (k.rong - .5) * .16 * (1 - cao); return lerp(c, troi, F * saturate(.15 + sau * 7));
}
/// Nắng lấp lánh: vệt mềm rộng và đốm sáng gắt trên gợn mịn
half3 NangNuoc(Nuoc k, float xa)
{
    float3 h = normalize(k.v + k.nang), n2 = normalize(float3(-k.doc.x - k.lap.x * .22, 1, -k.doc.y - k.lap.y * .22)); float mem = pow(saturate(dot(k.n, h)), 70) * .22, gat = smoothstep(.9925, .9972, dot(n2, h)) * (1 - smoothstep(140, 420, xa));
    return k.nangMau * (mem + gat * 1.35) * k.bongMat;
}
/// Bọt ven bờ: mép nước viền trắng liếm lên rút xuống, tan mềm vào cát ướt; các làn bọt nối nhau trôi vào bờ rồi tan
float BotBo(float sau, float t, float mang, float botTo, float rong)
{
    float len = .055 + .050 * sin(t * .85 + rong * 7) + .07 * mang, mep = 1 - smoothstep(len * .35, max(.03, len), sau), x = frac(sau * .95 + t * .115 + rong * .55), lan = pow(x, 3.2) * (1 - smoothstep(.94, 1, x)); float xa = 1 - smoothstep(.45, 2.1, sau);
    return max(mep * (.30 + .70 * smoothstep(.22, .55, mang)), BotTan(mang * .8 + botTo * .2, lan * xa * .92)) * smoothstep(0, .03, sau);
}
/// Sương theo khoảng cách, giống mọi vật trong cảnh (fog kiểu Linear)
half3 SuongNuoc(half3 c, float3 w) { float z = -mul(UNITY_MATRIX_V, float4(w, 1)).z; return unity_FogParams.z == 0 && unity_FogParams.w == 0 ? c : lerp(MauSuong(w), c, saturate(z * unity_FogParams.z + unity_FogParams.w)); }
#endif
