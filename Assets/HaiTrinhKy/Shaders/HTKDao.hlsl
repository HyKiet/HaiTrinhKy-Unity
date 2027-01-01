// Gió, bóng mây và màu cỏ dùng chung cho cả đảo chương 2: mặt đất, cỏ, hoa, tán lá đọc cùng một nguồn nên lay và tối sáng cùng nhịp.
// Các biến toàn cục do DaoTram.cs đặt; cảnh khác để bằng 0 thì không có tác dụng.
#ifndef HTK_DAO_INCLUDED
#define HTK_DAO_INCLUDED
float _HTKBao, _HTKChop;
float4 _HTKSet; // hướng ngang của chớp, hạt ngẫu nhiên và khoảng cách tương đối
float4 _HTKGio;      // xy = hướng gió thổi tới (xz của Unity), z = độ mạnh 0..2, w = quãng gió đã đi (m)
float4 _HTKMay;      // x = độ đậm bóng mây, yz = quãng mây đã trôi
half4 _HTKCoNgon, _HTKCoGoc, _HTKCoKho;

float DaoBam(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
float DaoOn(float2 p)
{
    float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
    return lerp(lerp(DaoBam(i), DaoBam(i + float2(1,0)), f.x), lerp(DaoBam(i + float2(0,1)), DaoBam(i + 1), f.x), f.y);
}
/// Luồng gió giật chạy qua đồng cỏ, 0..1
float LuongGio(float2 xz)
{
    float2 d = _HTKGio.xy; float doc = dot(xz, d) - _HTKGio.w, ngang = dot(xz, float2(-d.y, d.x));
    float n = DaoOn(float2(doc * .085, ngang * .045)) * .7 + DaoOn(float2(doc * .21 + 7, ngang * .12)) * .3; return smoothstep(.48, .8, n) * saturate(_HTKGio.z * 1.6);
}
/// Ngọn cỏ dời ngang bao nhiêu phần chiều cao. Mỗi khóm có nhịp và pha riêng (rieng 0..1) nên lắc lư chậm, không đều hàng.
/// Nhịp phải là hằng số: nhân _Time với sức gió đang đổi thì pha nhảy loạn, cỏ rung bần bật.
float2 GioLay(float2 xz, float rieng, float luong)
{
    float t = _Time.y, m = _HTKGio.z, bao = _HTKBao, pha = rieng * 6.283; float2 d = _HTKGio.xy, n = float2(-d.y, d.x); float nhip = .95 + .75 * frac(rieng * 7.31) + 2.0 * bao;
    float doc = sin(t * nhip + pha + dot(xz, d) * .30) * .7 + sin(t * nhip * .57 + pha * 2.7 + dot(xz, n) * .43) * .3, ngang = sin(t * nhip * .71 + pha * 4.1 + dot(xz, n) * .36);
    return d * (m * (.09 + (.17 + .29 * bao) * luong) + (.17 - .06 * bao) * doc) + n * ((.115 - .04 * bao) * ngang);
}
// Băm bằng số nguyên: mây trôi xa bao nhiêu cũng không mất độ chính xác (DaoBam thì gãy thành đường thẳng)
float MayBam(int2 i) { uint h = (uint)i.x * 374761393u + (uint)i.y * 668265263u; h = (h ^ (h >> 13)) * 1274126177u; return ((h ^ (h >> 16)) & 0xffffu) / 65535.0; }
float MayOn(float2 p)
{
    float2 o = floor(p), f = p - o; int2 i = (int2)o; f = f * f * (3 - 2 * f);
    return lerp(lerp(MayBam(i), MayBam(i + int2(1,0)), f.x), lerp(MayBam(i + int2(0,1)), MayBam(i + int2(1,1)), f.x), f.y);
}
half BongMay(float2 xz)
{
    float2 p = xz + _HTKMay.yz; float n = MayOn(p * .034) * .66 + MayOn(p * .093 + 3) * .34; return 1 - _HTKMay.x * smoothstep(.47, .66, n);
}
/// Màu ngọn cỏ ở một chỗ: mảng xanh non xen mảng ngả vàng, như quệt màu lớn
half3 MauNgonCo(float2 xz) { float a = DaoOn(xz * .055) * .65 + DaoOn(xz * .19 + 9) * .35; return lerp(_HTKCoNgon.rgb, _HTKCoKho.rgb, smoothstep(.32, .80, a)); }
half3 MauGocCo(float2 xz) { return lerp(_HTKCoGoc.rgb, MauNgonCo(xz), .17); }
/// Đồng cỏ nhìn xa chỉ còn một màu trung bình: cỏ và mặt đất cùng dần về màu này nên không vụn thành hạt
half3 MauCoXa(half3 ngon) { return lerp(_HTKCoGoc.rgb, ngon, .66h); }
half DoXaCo(float d) { return smoothstep(9, 48, d); }
#endif
