using UnityEngine;

namespace HTK
{
    /// <summary>Hoạt động ở cảnh cận (trạm bão, bệ bia, đảo xanh): máy quay lướt từ xa vào, hướng "phải" để chừa chỗ cho bảng</summary>
    public abstract class CanhCan : HoatDong
    {
        protected abstract float Phuong { get; } protected Vector3 Phai => new(Mathf.Cos(Phuong), 0, -Mathf.Sin(Phuong));
        Vector3 nhaTam; float nhaXa, nhaNghieng;
        protected void VaoCan(Vector3 tam, float xa, float nghieng, float gan, float xaNhat, float lac = .8f)
        {
            nhaTam = tam; nhaXa = xa; nhaNghieng = nghieng; var m = sk.may; m.gioiXa = new(gan, xaNhat); m.gioiNghieng = new(nghieng - .45f, nghieng + .18f); m.gioiPhuong = new(Phuong - lac, Phuong + lac); m.Dat(tam, Phuong, nghieng - .45f, Mathf.Min(xa * 2.3f, xaNhat)); m.Luot(tam, xa, 2.6f, Phuong, nghieng);
        }
        protected void Nhin(Vector3 tam, float xa) => sk.may.Luot(tam, xa, 2.6f); protected void VeNha(bool ngay = false) { if (ngay) sk.may.Dat(nhaTam, Phuong, nhaNghieng, nhaXa); else sk.may.Luot(nhaTam, nhaXa, 2.6f, Phuong, nhaNghieng); }
        protected static Vector3 Cho(Transform t) => Web.T3(t.position);
    }
}
