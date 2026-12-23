using System.Linq;
using UnityEngine;

namespace HTK
{
    /// <summary>Phần Phòng Lưu trữ của sân khấu: vào phòng, bước tới chỗ được nhấp, phím E</summary>
    public partial class SanKhau
    {
        public PhongLuuTru phong;
        void MoPhong(string khiSac) { may.tuDat = phong.DatMay; may.Cam.nearClipPlane = .05f; may.Cam.farClipPlane = 40; may.phimXoay = false; phong.Vao(may, khiSac != "phongToi"); }
        bool NhapPhong(Vector2 p)
        {
            if (Dang != San.Phong) return false; if (phong.Kieu != PhongLuuTru.Nhin.DiBo) return true; if (DiemDuoi(p) is { } d) { phong.DiToi(d); return true; }
            if (TrenMat(p, 0) is { } w) { var u = Web.T3(w); if (Mathf.Abs(u.x) < 5.3f && Mathf.Abs(u.z) < 3.8f) phong.nguoi.GoTo(u, .15f); } return true;
        }
        void KhungPhong() { if (Dang != San.Phong || phong.Kieu != PhongLuuTru.Nhin.DiBo || phong.nguoi.locked) return; if (PhongLuuTru.PhimE && phong.GanNhat(diem) is { } d) { phong.nguoi.Cancel(); phong.nguoi.Face(Web.T3(d.cho)); d.lam?.Invoke(); } }
    }
}
