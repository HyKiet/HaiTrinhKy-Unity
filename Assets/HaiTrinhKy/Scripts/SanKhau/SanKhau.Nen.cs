using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace HTK
{
    /// <summary>Cảnh 3D để mờ sau tờ giấy, trang sổ; riêng màn hình đầu và hồ sơ thì để nét. Người chơi không chạm vào cảnh, máy quay chỉ lắc nhẹ cho nền có hồn.</summary>
    public partial class SanKhau
    {
        /// <summary>Lớp hậu kỳ làm mờ, chỉ bật khi có tờ giấy che phía trước</summary>
        public Volume mo; San canh = San.Ban; bool coNen, netRo; string tenNen;
        /// <summary>Cảnh đang hiện là biển và chiếc ghe, dù làm nền hay đang chơi</summary>
        public bool TrenBien => canh == San.HaiTrinh;
        /// <summary>Cảnh 3D đang thật sự hiện ra, dù đang chơi hay chỉ làm nền sau tờ giấy</summary>
        public San CanhDang => canh;
        /// <summary>Tạm để cảnh nền nét: sóng đang rút, hay nhân vật đang nói và bảng việc đã lùi đi</summary>
        [System.NonSerialized] public bool roNen;
        /// <summary>Tên cảnh đang làm nền (CacNen); null khi không có nền</summary>
        public string TenNen => coNen ? tenNen : null;
        /// <summary>Đang mở sổ hay cài đặt trên cảnh chơi: cũng làm mờ cảnh</summary>
        public void MoSau(bool co, bool ngay = false) { float d = co || coNen && !netRo && !roNen ? 1 : 0; mo.weight = ngay ? d : Mathf.MoveTowards(mo.enabled ? mo.weight : 0, d, Time.unscaledDeltaTime / .5f); mo.enabled = mo.weight > 0; }
        /// <summary>Cảnh nào, trời nào, máy quay đứng đâu và nhìn đâu (tọa độ Unity)</summary>
        static readonly Dictionary<string, (San san, string khi, Vector3 tu, Vector3 toi, float goc)> CacNen = new()
        {
            ["bien"] = (San.HaiTrinh, "haiTrinh", new(15, 7, -17), new(-6, 5, 12), 42),
            ["binhMinh"] = (San.HaiTrinh, "binhMinh", new(-15, 5, -19), new(5, 6, 12), 42),
            ["phong"] = (San.Phong, "phong", new(.3f, 1.75f, -3.2f), new(-.2f, 1.15f, 3), 50),
            ["phongToi"] = (San.Phong, "phongToi", new(.3f, 1.75f, -3.2f), new(-.2f, 1.15f, 3), 50),
            ["tram"] = (San.TramBao, "baoDao", new(26, 9, -22), new(0, 8, 8), 42),
            ["tramNgay"] = (San.TramBao, "ngayTram", new(26, 9, -22), new(0, 8, 8), 42),
            ["dao"] = (San.DaoXanh, "ngay", new(26, 13, -34), new(0, 4, 4), 42),
            ["tieuDe"] = (San.HaiTrinh, "binhMinh", new(-9.5f, 3.6f, -24), new(-7, 7.2f, 8), 40),
            ["hoSo"] = (San.Phong, "phong", new(.25f, 1.5f, -3.45f), new(.3f, 1.22f, 0), 44),
        };
        void DatNen(string ten)
        {
            var n = CacNen[ten]; may.khoa = true; if (ten == "hoSo") { phong.LamAnh(); DatDen(Web.T3(new Vector3(-1.5f, 2.1f, -2.6f)), Web.Mau("#ffe2b8"), 2.2f); } else if (n.san == San.Phong) phong.LamNen(); if (ten == "tieuDe") DungTieuDe();
            if (n.san == San.HaiTrinh)
            {
                foreach (var x in new[] { "Phao", "Ran", "Con" }) haiTrinh[x].gameObject.SetActive(false); bienHaiTrinh.gameObject.SetActive(true); DonBien(); ghe.localScale = Vector3.one;
                if (ten == "bien") TroiCho(bienHaiTrinh.material, "nang", new(.6f, .55f, .5f)); else TroiCho(bienHaiTrinh.material, "rangDong", new(.72f, .34f, .55f)); if (ten == "bien") MauBien("#0d3a5c", "#137a86", "#5fd0bf", "#dcefe8", "#5fa3c8"); else MauBien("#2a3f68", "#4a7f92", "#8fc4b8", "#ffb98a", "#6f8fb4");
            }
            float dau = Time.time; may.tuDat = c =>
            {
                float t = Time.time - dau; if (n.san == San.HaiTrinh) { var (cao, phap) = SongBien.Thuyen(Vector3.zero, Vector3.right, Time.time, 1); ghe.SetPositionAndRotation(Vector3.up * (cao - .15f), Quaternion.FromToRotation(Vector3.up, phap) * Web.Q(0, Mathf.PI / 2, 0) * Quaternion.Euler(1.8f * Mathf.Sin(t * .9f), 0, 0)); }
                if (ten == "tieuDe" && nguoiDau) { nguoiDau.SetPositionAndRotation(ghe.TransformPoint(new(-5.1f, 1.75f, .75f)), ghe.rotation * Quaternion.Euler(0, 20, 0)); for (int i = 0; i < hauDau.Count; i++) if (hauDau[i].t) { hauDau[i].t.position = hauDau[i].cho + new Vector3(Mathf.Sin(t * .22f + i) * 5, Mathf.Sin(t * .7f + i * 2) * .5f, Mathf.Cos(t * .22f + i) * 3); hauDau[i].t.rotation = Quaternion.Euler(0, 90 - (t * .22f + i) * Mathf.Rad2Deg, 12 * Mathf.Sin(t * .7f + i * 2)); } }
                var ngang = Vector3.Cross(Vector3.up, n.toi - n.tu); c.fieldOfView = n.goc; c.transform.position = n.tu + ngang * (.022f * Mathf.Sin(t * .23f)) + Vector3.up * (ngang.magnitude * .008f * Mathf.Sin(t * .31f)); c.transform.LookAt(n.toi);
            };
        }
        Transform nguoiDau;
        /// <summary>Cảnh màn hình đầu: thực tập sinh đứng trên ghe của người xưa, đảo có hàng cây phía xa</summary>
        void DungTieuDe()
        {
            hauDau.Clear(); var o = Instantiate(doDao.First(g => g.name == "ThucTapSinh"), Tam); foreach (var c in o.GetComponentsInChildren<Collider>()) Destroy(c); foreach (var t in o.GetComponentsInChildren<Transform>()) if (t.name == "DayThung") t.gameObject.SetActive(false); nguoiDau = o.transform; nguoiDau.localScale = Vector3.one * 1.35f; var p = o.AddComponent<NpcPose>(); p.model = nguoiDau;
            void Dao1(string ten, Vector3 web, float ti, float ry) { var d = Instantiate(doDao.First(x => x.name == ten), Tam).transform; d.SetPositionAndRotation(Web.T3(web), Quaternion.Euler(0, ry, 0)); d.localScale = Vector3.one * ti; if (d.Find("Model/Xac") is { } xac) xac.gameObject.SetActive(false); }
            RenderSettings.fogStartDistance = 150; RenderSettings.fogEndDistance = 900; Dao1("DaoLon", new(-4, 0, 88), .9f, 200); Dao1("DaoNho", new(52, 0, 150), .9f, 150); foreach (var (x, y, z, k) in new[] { (-6f, 15f, 24f, .8f), (-11, 17, 30, .7f), (2, 13, 20, .9f), (9, 16, 36, .7f) }) { var h = Hinh.Tao("HaiAu", Hinh.HaiAu, vatLieu, Color.white, Tam).transform; h.position = Web.T3(x, y, z); h.localScale = Vector3.one * k; hauDau.Add((h, h.position)); }
        }
        readonly List<(Transform t, Vector3 cho)> hauDau = new();
        /// <summary>Mặt biển trống: không đáy cạn, vết ghe, xoáy nước, luồng gió hay mưa của chặng trước</summary>
        public void DonBien() { bienHaiTrinh.transform.position = Vector3.zero; DayBien.Tat(); var o = new Vector4[4]; Shader.SetGlobalVectorArray("_HTXoay", o); Shader.SetGlobalVectorArray("_HTGio", o); Shader.SetGlobalVector("_HTSo", Vector4.zero); }
        /// <summary>Màu nước của cảnh hải trình: sâu, vừa, cạn, chân trời và đỉnh trời in xuống nước</summary>
        public void MauBien(string sau, string vua, string can, string anh, string dinh) { var m = bienHaiTrinh.material; m.SetColor("_Dinh", Web.Mau(dinh)); m.SetColor("_Deep", Web.Mau(sau)); m.SetColor("_Mid", Web.Mau(vua)); m.SetColor("_Shallow", Web.Mau(can)); m.SetColor("_Anh", Web.Mau(anh)); }
    }
}
