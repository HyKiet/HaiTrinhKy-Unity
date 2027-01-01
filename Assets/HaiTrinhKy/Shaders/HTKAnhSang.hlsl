// Ánh sáng dùng chung cho mọi vật: mép bóng ngả ấm, nắng hắt từ mặt đất, khe khuất có màu, sương sáng lên về phía mặt trời.
// Các biến toàn cục do Scripts/AnhSang/AnhSang.cs đặt mỗi khung; bằng 0 (Editor chưa Play) thì không có tác dụng.
#ifndef HTK_ANH_SANG_INCLUDED
#define HTK_ANH_SANG_INCLUDED
half4 _HTKDoi;       // rgb: nắng mặt đất hắt ngược lên; a: độ ấm của mép bóng 0..1
half4 _HTKSuongNang; // rgb: màu sương sáng thêm khi nhìn về phía mặt trời
float4 _HTKNangHuong; // xyz: hướng tới mặt trời

/// Nắng đi qua mép bóng mềm thì đỏ ấm lên (ánh sáng tán trong lớp mỏng của bề mặt); s: 0 tối, 1 sáng
half3 MepBong(half s) { return lerp(half3(1,1,1), half3(1.16,.90,.70), 4 * s * (1 - s) * _HTKDoi.a); }
/// Nắng hắt từ đất lên mặt nghiêng và mặt dưới của vật
half3 NangHat(float3 n) { return _HTKDoi.rgb * (.5 - .5 * n.y); }
/// Khe khuất: ánh sáng dội nhiều lần trong khe nhuốm màu của chính vật, không xám đen (Jimenez 2016)
half3 KheMau(half ao, half3 alb) { half3 a = 2.0404 * alb - .3324, b = -4.7951 * alb + .6417, c = 2.7552 * alb + .6903; return max(ao, ((ao * a + b) * ao + c) * ao); }
half3 MauSuong(float3 w) { half k = saturate(dot(normalize(w - _WorldSpaceCameraPos), _HTKNangHuong.xyz)); return unity_FogColor.rgb + _HTKSuongNang.rgb * (k * k * k * k * .30 + pow(k, 24) * .55); }
/// Thay cho MixFog: cùng khoảng cách sương, nhưng phía mặt trời thì sương bắt nắng
half3 SuongNang(half3 c, float3 w, half fog) { return MixFogColor(c, MauSuong(w), fog); }
#endif
