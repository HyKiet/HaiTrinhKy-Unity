using System.Linq;
using UnityEngine;

namespace HTK
{
    /// <summary>Phần Phòng Lưu trữ của sân khấu: vào phòng, bước tới chỗ được nhấp, phím E</summary>
    public partial class SanKhau
    {
        public PhongLuuTru phong;
        /// <summary>Phòng hiện ở hai cảnh: để đi lại, và phóng to quanh sa bàn vì sa bàn mở ra ngay trên bàn trong phòng này</summary>
        void HienPhong(San s) { if (phong.kyUc) phong.kyUc.DonDep(); phong.gameObject.SetActive(s is San.Phong or San.SaBan); if (s is San.Phong or San.SaBan) phong.LamPhongSaBan(s == San.SaBan); }
        void MoPhong(string khiSac) { may.tuDat = phong.DatMay; may.Cam.nearClipPlane = .05f; may.Cam.farClipPlane = 40; may.phimXoay = false; phong.Vao(may, khiSac != "phongToi"); phong.manhLaBan.SetActive(DaGanLaBan()); }
        /// <summary>Ba mảnh đồng đã nằm trong la bàn chưa: la bàn trên bàn phải giống hệt lúc người chơi rời nó</summary>
        public System.Func<bool> DaGanLaBan = () => false;
        /// <summary>Trời của phòng ở giữa hai kiểu (CacKhi), cộng tia chớp ngoài cửa sổ. Tính thẳng từ bảng nên gọi mỗi khung cũng không dồn sai số.</summary>
        public void PhaPhong(string tu, string toi, float k, float chop = 0)
        {
            Khi a = CacKhi[tu], b = CacKhi[toi]; khi = k < .5f ? a : b; Color L(string h) => Web.Mau(h).linear; Color Troi(Khi x) => (L(x.amb) * x.a + L(x.troi) * x.h) * x.M; Color Dat(Khi x) => (L(x.amb) * x.a + L(x.dat) * x.h) * x.M;
            nang.color = Color.Lerp(Color.Lerp(Web.Mau(a.nang), Web.Mau(b.nang), k), Web.Mau("#dbe8ff"), chop); nang.intensity = Mathf.Lerp(a.n * a.N, b.n * b.N, k) + 5.5f * chop; may.Cam.backgroundColor = Color.Lerp(Web.Mau(a.nen), Web.Mau(b.nen), k); ambTroi = Color.Lerp(Troi(a), Troi(b), k); ambDat = Color.Lerp(Dat(a), Dat(b), k); ApAmb(chop * .16f); phong.ChopNgoai(chop);
        }
        bool NhapPhong(Vector2 p)
        {
            if (Dang != San.Phong) return false; if (phong.Kieu != PhongLuuTru.Nhin.DiBo) return true; if (DiemDuoi(p) is { } d) { phong.DiToi(d); return true; }
            if (TrenMat(p, 0) is { } w) { var u = Web.T3(w); if (Mathf.Abs(u.x) < 5.3f && Mathf.Abs(u.z) < 3.8f) phong.nguoi.GoTo(u, .15f); } return true;
        }
        void KhungPhong() { if (Dang != San.Phong || phong.Kieu != PhongLuuTru.Nhin.DiBo || phong.nguoi.locked) return; if (PhongLuuTru.PhimE && phong.GanNhat(diem) is { } d) { phong.nguoi.Cancel(); phong.nguoi.Face(Web.T3(d.cho)); d.lam?.Invoke(); } }
    }
}
