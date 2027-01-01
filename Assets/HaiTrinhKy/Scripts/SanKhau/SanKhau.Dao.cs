using UnityEngine;

namespace HTK
{
    /// <summary>Di chuyển trên đảo: nhấp để đi, phím Space, nhãn chỉ đường ở mép màn hình</summary>
    public partial class SanKhau
    {
        public DaoTram dao;
        internal PlayerController nguoiBia;
        internal bool TrongTam(Diem d)
        {
            var v = Web.T3(d.cho) - nguoiBia.transform.position;
            v.y = 0;
            return v.magnitude <= d.r + 1.1f;
        }

        bool NhapDao(Vector2 p)
        {
            if (Dang == San.DungBia)
            {
                if (!nguoiBia) return true;
                if (nguoiBia.locked)
                {
                    if (DiemDuoi(p) is { id: "nen" } bia) bia.lam?.Invoke();
                    return true;
                }
                if (DiemDuoi(p) is { } vat) vat.lam?.Invoke();
                else if (Physics.Raycast(Tia(p), out var cat, 120, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                    && cat.normal.y > .5f && cat.point.y >= nguoiBia.minGround && cat.collider is MeshCollider)
                    nguoiBia.GoTo(cat.point, .3f);
                return true;
            }
            if (Dang != San.TramBao) return false; if (!dao.DangDi) return true; if (DiemDuoi(p) is { } d) { dao.DiToi(d); return true; }
            if (Physics.Raycast(Tia(p), out var h, 120, ~(1 << 2), QueryTriggerInteraction.Ignore) && h.normal.y > .5f) dao.nguoi.GoTo(h.point, .3f); return true;
        }
        /// <summary>Phím Space: làm việc ngay cạnh nhân vật, trong phòng cũng như trên đảo. Trả về false khi không có việc nào trong tầm.</summary>
        public bool LamViecCanh() { if (DiemCanh() is not { } d) return false; var n = Dang == San.Phong ? phong.nguoi : Dang == San.DungBia ? nguoiBia : dao.nguoi; n.Cancel(); n.Face(Web.T3(d.cho)); d.lam?.Invoke(); return true; }
        /// <summary>Việc đang ở ngay trong tầm phím Space của nhân vật, null nếu không có hoặc nhân vật đang đứng xem</summary>
        Diem DiemCanh() => Dang == San.DungBia
            ? nguoiBia && !nguoiBia.locked && diem.Count == 1 && TrongTam(diem[0]) ? diem[0] : null
            : Dang == San.TramBao ? dao.DangDi ? dao.GanNhat(diem) : null : Dang == San.Phong && phong.Kieu == PhongLuuTru.Nhin.DiBo && !phong.nguoi.locked ? phong.GanNhat(diem) : null;
        /// <summary>Điểm ở xa hoặc ngoài khung hình: nhãn bám mép và ghi còn bao nhiêu mét. Trả về false khi đã tới gần, nhãn hiện như thường.</summary>
        bool NhanXa(Diem d)
        {
            if (Dang == San.Phong) { if (DiemCanh() == d) return false; U.Hien(d.tam, false); return true; }
            bool bia = Dang == San.DungBia;
            bool di = bia ? nguoiBia && !nguoiBia.locked : dao.DangDi; if (!di) { U.Hien(d.tam, false); return true; } var ngang = (bia ? nguoiBia.transform.position : dao.ChoNguoi) - Web.T3(d.cho); ngang.y = 0; float xa = ngang.magnitude; bool gan = ReferenceEquals(DiemCanh(), d); if (d.gan && !gan) { U.Hien(d.tam, false); return true; } string chu = gan ? d.nhan : $"{d.nhan}  ·  {xa:0} m"; if (d.chu.text != chu) d.chu.text = chu; if (gan && !bia) return false;
            var v = may.Cam.WorldToViewportPoint(Web.T3(d.cho) + Vector3.up * d.cao); if (v.z < 0) { v.x = v.x < .5f ? 1 : 0; v.y = .35f; } U.Hien(d.tam, true); var cha = d.tam.parent.resolvedStyle; float W = cha.width, H = cha.height, nua = d.tam.resolvedStyle.width / 2 + 14; if (!(W > 0) || !(nua > 14)) return true;
            DatNhan(d, Mathf.Clamp(v.x * W, nua, W - nua), Mathf.Clamp((1 - v.y) * H, bia ? 204 : 150, H - 260)); return true;
        }
    }
}
