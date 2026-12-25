// Khối biển cắt ra để nhìn thấy lòng nước (cảnh dò luồng, đo rạn). Số liệu do MatCat.cs gửi. p = (x web tính từ gốc khối, y).
#ifndef HTK_CAT_INCLUDED
#define HTK_CAT_INCLUDED
TEXTURE2D(_HTDay); SAMPLER(sampler_HTDay); // độ cao đáy (m) của chặng, DayBien.cs vẽ
float4 _HTVung;   // vùng của _HTDay: x, z góc đầu (web), rộng, dài; rộng = 0 thì không có
float4 _HTCat;    // x = z của mặt cắt, y = 1 đang cắt; biển trước mặt cắt (phía máy quay) không vẽ
float4 _MCGoc;    // x, z web của gốc khối
float _MCSauDay[256]; float4 _MCRong, _MCSo, _MCKenh[3], _MCChi; // Rong: x đầu, x cuối. So: mét mỗi sải, vạch an toàn (sải, 0 = không), tối dần, hình rạn hiện bao nhiêu (0 = còn ngoài biển sâu). Kenh: x, nửa rộng, độ mở, sâu. Chi: x, y, tuổi vòng loang, -
half4 _MCNong, _MCVua, _MCSau;

float DayMap(float2 p) { if (_HTVung.z <= 0) return -40; float2 u = (p - _HTVung.xy) / _HTVung.zw; float2 e = smoothstep(0, .04, u) * smoothstep(0, .04, 1 - u); return lerp(-14, SAMPLE_TEXTURE2D_LOD(_HTDay, sampler_HTDay, u, 0).r, e.x * e.y); }
/// Sóng lớn còn bao nhiêu ở chỗ này: xa và cạn thì dịu
float SongCon(float2 q, float xa) { return (1 - smoothstep(170, 330, xa)) * lerp(.10, 1, smoothstep(.4, 7, -DayMap(q))); }
void CatBien(float3 w) { if (_HTCat.y > .5) clip(_HTCat.x - w.z); }

float DayCat(float x) { float u = saturate((x - _MCRong.x) / (_MCRong.y - _MCRong.x)) * 255; int i = min((int)u, 254); return lerp(27, lerp(_MCSauDay[i], _MCSauDay[i + 1], u - i) * _MCSo.x, _MCSo.w); }
half3 MauLongNuoc(float sau) { float k = saturate(sau / 25); half3 c = lerp(_MCNong.rgb, _MCVua.rgb, smoothstep(0, .24, k)); return lerp(c, _MCSau.rgb, smoothstep(.22, 1, k)); }
/// Quãng đường tia nhìn đi trong nước tới điểm w: vào từ mặt cắt hoặc từ mặt biển
float QuangNuoc(float3 w)
{
    float3 c = _WorldSpaceCameraPos, d = w - c; float t = max(d.z < -1e-3 ? (_HTCat.x - c.z) / d.z : 1, d.y < -1e-3 ? -c.y / d.y : 0); return length(d) * saturate(1 - saturate(t));
}
#endif
