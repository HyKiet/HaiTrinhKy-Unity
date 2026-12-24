// Gió, bóng mây và màu cỏ dùng chung cho cả đảo chương 2: mặt đất, cỏ, hoa, tán lá đọc cùng một nguồn nên lay và tối sáng cùng nhịp.
// Các biến toàn cục do DaoTram.cs đặt; cảnh khác để bằng 0 thì không có tác dụng.
#ifndef HTK_DAO_INCLUDED
#define HTK_DAO_INCLUDED
float4 _HTKGio;      // xy = hướng gió thổi tới (xz của Unity), z = độ mạnh 0..2, w = quãng gió đã đi (m)
float4 _HTKNguoi;    // xyz = chân người chơi, w = bán kính rẽ cỏ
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
/// Dời ngang do gió cho một điểm cao h (0 gốc .. 1 ngọn), tính bằng phần chiều cao
float2 GioLay(float2 xz, float h, float rieng)
{
    float t = _Time.y, g = LuongGio(xz), m = _HTKGio.z; float2 d = _HTKGio.xy, n = float2(-d.y, d.x);
    float nga = m * (.16 + .5 * g) + .05 * sin(t * (1.6 + m) + xz.x * .7 + rieng * 6.28), run = (.03 + .07 * m) * sin(t * (5 + 3 * m) + rieng * 40 + dot(xz, n) * 1.7);
    return (d * nga + n * run) * h * h;
}
half BongMay(float2 xz)
{
    float2 p = xz + _HTKMay.yz; float n = DaoOn(p * .017) * .68 + DaoOn(p * .05 + 3) * .32; return 1 - _HTKMay.x * smoothstep(.5, .64, n);
}
/// Màu ngọn cỏ ở một chỗ: mảng xanh non xen mảng ngả vàng, như quệt màu lớn
half3 MauNgonCo(float2 xz) { float a = DaoOn(xz * .055) * .65 + DaoOn(xz * .19 + 9) * .35; return lerp(_HTKCoNgon.rgb, _HTKCoKho.rgb, smoothstep(.38, .78, a)); }
half3 MauGocCo(float2 xz) { return lerp(_HTKCoGoc.rgb, MauNgonCo(xz), .34); }
#endif
