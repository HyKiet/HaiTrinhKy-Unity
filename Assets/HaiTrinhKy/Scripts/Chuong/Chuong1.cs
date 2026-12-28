using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace HTK
{
    /// <summary>1C: đo rạn, nhìn ngang: thả chì trúng sáu mỏm san hô, rồi sáu điểm nối thành vành rạn trên sa bàn</summary>
    public class DoRan : HoatDong
    {
        static J C => ND.G["doRan"]; ThaDo tha; MatCat mc; readonly HashSet<int> thay = new(); int truot; bool xong, nutTrai, nutPhai; List<Vector2> dich; Vector2[] mom; VisualElement banNho; readonly List<Transform> vang = new(); int goiY;
        public override San San => San.HaiTrinh; public override string Khi => "haiTrinh"; public override bool HudBien => sk.Dang == San.HaiTrinh; public override string PhimNho => null; public override bool AnHud => xong; public override bool DungGoiY => xong;
        public override void Vao()
        {
            foreach (var n in new[] { "Phao", "Ran", "Con" }) sk.haiTrinh[n].gameObject.SetActive(false); sk.bienHaiTrinh.gameObject.SetActive(true); dich = HinhBien.DiemDo(); mom = C["mom"].Select(m => new Vector2(m[0].F, m[1].F)).ToArray(); Lop.Clear(); tha = ThaDo.VanhRan(C); tha.x = mom[0].x + 8; DungBien(); Dem();
            BanLai(Lop, Tha, v => nutTrai = v, v => nutPhai = v, C["dua"].S); banNho = U.O(Lop, "ban-nho"); banNho.pickingMode = PickingMode.Ignore; banNho.generateVisualContent += VeBanNho;
        }
        DayBien dayBien; readonly List<Transform> chim = new();
        /// <summary>Ban ngày quanh vành rạn: ghe đang chạy tới, rồi biển cắt ra như cảnh dò luồng. Vài mỏm đá nhô xa phía sau</summary>
        void DungBien()
        {
            sk.DonBien(); sk.MauBien("#0f4a7c", "#1590a8", "#6fe0d0", "#f1f3e4", "#74bfe6"); sk.nang.color = Web.Mau("#fff1d2"); sk.nang.intensity = 1.05f; sk.nang.shadowStrength = .7f; sk.nang.transform.rotation = Quaternion.LookRotation(-Web.T3(new Vector3(-52, 66, 44))); RenderSettings.fogColor = sk.may.Cam.backgroundColor = Web.Mau("#bfe2e6"); sk.VomTroi("nang", new(-52, 66, 44));
            const float Z = 34; float x = tha.x - 6; sk.ghe.SetPositionAndRotation(Web.T3(x, -.15f, Z), Web.Q(0, Mathf.PI / 2, 0)); var c = sk.may.Cam; c.fieldOfView = 40; c.transform.position = Web.T3(x * .8f, 38, Z + 52); c.transform.LookAt(Web.T3(x * .8f, 0, Z - 11)); mc = new MatCat(sk, Lop, tha, 3, 0, 0, true, .5f); sk.may.tuDat = mc.May;
            dayBien = new DayBien(0); dayBien.Khap((a, z) => mc.CaoDay(a, -z)); var rng = new System.Random(5); float R() => (float)rng.NextDouble(); for (float a = -104; a < 104; a += 15 + R() * 12) { float z = -24 - R() * 16, r = 2.6f + R() * 2.6f; var d = Hinh.Tao("Da", DungDao.Da(r, (int)(a * 7) + 300, true), sk.vatLieu, Color.white, mc.goc); d.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; d.transform.position = Web.T3(a, 0, z); dayBien.Da(a, z, r); } dayBien.Gui();
            for (int i = 0; i < 4; i++) { var t = Hinh.Tao("HaiAu", Hinh.HaiAu, sk.vatSang, Web.Mau("#fdf8ee"), mc.goc); chim.Add(t.transform); }
        }
        public override void Roi() => dayBien?.Bo();
        /// <summary>Hàng phím dưới đáy, dùng chung với cảnh dò luồng của hải trình</summary>
        public static VisualElement BanLai(VisualElement cha, Action tha, Action<bool> trai, Action<bool> phai, string dua)
        {
            var t = ND.G["haiTrinh"]["chu"]; var h = HangPhim.Dung(cha); U.L(h, "phim-loi", t["nhapDo"].S).pickingMode = PickingMode.Ignore; HangPhim.Giu(h, "A", null, trai); HangPhim.Giu(h, "D", dua, phai); HangPhim.Bam(h, "S", t["tha"].S, tha); HangPhim.Moi(h); return h;
        }
        /// <summary>Giữ hay nhấp chuột trên mặt nước thì ghe trôi tới ngay trên chỗ đó</summary>
        public static void LaiToiChuot(SanKhau sk, MatCat mc, ThaDo tha) { if (sk.may.TrenCanh && Pointer.current is { } p && p.press.isPressed && mc.XTai(sk.may.Chuot) is { } x) tha.dich = Mathf.Clamp(x, -tha.rong, tha.rong); }
        void Dem() => Buoc = string.Format(C["buoc"].S, thay.Count, mom.Length);
        void VeBanNho(MeshGenerationContext m)
        {
            var p = m.painter2D; var r = m.visualElement.contentRect; var vanh = HinhBien.Vanh(); var nho = vanh.Aggregate(Vector2.Min); var lon = vanh.Aggregate(Vector2.Max); float ti = r.width * .6f / Mathf.Max(lon.x - nho.x, lon.y - nho.y); Vector2 Q(Vector2 a) => r.center + (a - (nho + lon) / 2) * ti; Vector2 Cho(int i) => Q(dich[i]);
            p.lineWidth = 9; p.strokeColor = Web.Mau("#e79a63", .28f); p.BeginPath(); for (int i = 0; i <= vanh.Count; i++) { var q = Q(vanh[i % vanh.Count]); if (i == 0) p.MoveTo(q); else p.LineTo(q); } p.Stroke(); p.lineWidth = 4; p.strokeColor = Web.Mau("#ffd36b"); for (int i = 0; i < dich.Count; i++) { int j = (i + 1) % dich.Count; if (!thay.Contains(i) || !thay.Contains(j)) continue; p.BeginPath(); p.MoveTo(Cho(i)); p.LineTo(Cho(j)); p.Stroke(); }
            for (int i = 0; i < dich.Count; i++) { p.fillColor = Web.Mau(thay.Contains(i) ? "#ffd36b" : "#f3e6c8", thay.Contains(i) ? 1 : .35f); p.BeginPath(); p.Arc(Cho(i), thay.Contains(i) ? 9 : 6, 0, 360); p.Fill(); }
        }
        void Tha() { if (xong || !mc.DaMo || g.Thoai.Dang) return; if (tha.Tha()) Sfx("click"); }
        public override void PhimCach() => Tha();
        public override void Khung(float dt)
        {
            if (mc != null && !mc.DaMo) return; if (xong) { tha.lai = 0; tha.Buoc(dt); return; } var k = Keyboard.current; tha.lai = (nutPhai || k != null && (k.dKey.isPressed || k.rightArrowKey.isPressed) ? 1 : 0) - (nutTrai || k != null && (k.aKey.isPressed || k.leftArrowKey.isPressed) ? 1 : 0); if (k != null && (k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame)) Tha(); LaiToiChuot(sk, mc, tha); tha.Buoc(dt); var v = tha.vua; tha.vua = ThaDo.Vua.Khong;
            if (v != ThaDo.Vua.Cham) return; mc.Cham(); Sfx("thud", .7f); int i = Array.FindIndex(mom, m => Mathf.Abs(m.x - tha.x) < ThaDo.NuaMom);
            if (i < 0) { truot++; Sfx("miss"); Sai("reef:miss"); mc.Bao(string.Format(C["truot"].S, tha.ketQua), false); return; } if (!thay.Add(i)) { mc.Bao(C["roi"].S, false); return; }
            Sfx("ok"); mc.Bao(string.Format(C["trung"].S, tha.ketQua), true); Dem(); banNho.MarkDirtyRepaint(); CoPhao(i); if (i < vang.Count && vang[i]) vang[i].gameObject.SetActive(false); if (thay.Count < mom.Length) return; xong = true; Hen(1.1f, () => g.Phim(k => new KhepRan(sk, mc, mom).Chay(k), VeSaBan));
        }
        void CoPhao(int i) { var t = Object.Instantiate(sk.haiTrinh["Phao"], mc.goc); t.gameObject.SetActive(true); t.position = Web.T3(mom[i].x, 0, mc.Cat - 1.2f); t.localScale = Vector3.one * .8f; var d = Hinh.Tao("Moc", Hinh.Cau, sk.vatSang, new Color(2.2f, 1.5f, .5f), mc.goc).transform; d.position = mc.Cho(mom[i].x, mom[i].y - .2f); d.localScale = Vector3.one * .8f; }
        /// <summary>Đủ sáu điểm: đoàn ghe mừng (KhepRan) rồi về sa bàn xem vành rạn khép lại (VanhSang)</summary>
        void VeSaBan() => g.DoiCanh(San.SaBan, "ch1", null, () =>
        {
            Lop.Clear(); mc = null; sk.MoLaBan(false); sk.LamMoiSaBan(def["focus"].S, false); var v = HinhBien.Ran(); var giua = new Vector3(v.x + Mathf.Sin(.7f) * v.r * .5f, SanKhau.SEA, v.z + Mathf.Cos(.7f) * v.r * .5f); sk.may.Dat(giua, .52f, .62f, v.r * 8.2f); sk.may.Luot(giua, v.r * 6.6f, 1.1f, .58f, .56f);
            sk.SangVanhRan(HinhBien.Vanh(), dich); float dung = (float)mom.Length / (mom.Length + truot); Hen(VanhSang.LucNoi, () => Noi("reefDone", () => Xong(dung)));
        });
        public override void Ve(float dt)
        {
            if (mc == null) return; mc.Khung(dt); ThuyenVien.Noi(sk, g.Thoai.Dang ? g.Thoai.Hien.nguoi : null); float luc = Time.time; for (int i = 0; i < chim.Count; i++) { float a = luc * (.2f + .03f * i) + i * 1.9f; chim[i].SetPositionAndRotation(Web.T3(tha.x * .6f + Mathf.Cos(a) * (20 + 6 * i), 9 + i * 1.4f, -26 + Mathf.Sin(a) * (12 + 3 * i)), Quaternion.LookRotation(Web.T3(-Mathf.Sin(a), 0, Mathf.Cos(a)))); chim[i].localScale = new(1.2f, 1.2f * (1 + 1.6f * Mathf.Sin(luc * 7 + i * 2)), 1.2f); } if (goiY > 0 && vang.Count == 0) for (int i = 0; i < mom.Length; i++) { var r = Hinh.Tao("Dich", Hinh.Vong(.72f), sk.vatMo, Web.Mau("#ffd36b", .9f), mc.goc).transform; r.rotation = Quaternion.Euler(90, 0, 0); r.position = mc.Cho(mom[i].x, mom[i].y - .4f, .7f); r.gameObject.SetActive(!thay.Contains(i)); vang.Add(r); }
            foreach (var r in vang) if (r) r.localScale = Vector3.one * (1.7f + .25f * Mathf.Sin(Time.time * 4));
        }
        public override void DoiGoiY(int muc) { if (muc == 2) goiY = 2; }
        public override bool GiupDuoc => !xong; public override void Giup() { nhoGiup = true; goiY = 2; }
        public void Bot() { if (xong || mc == null || !mc.DaMo) return; tha.gio = 0; if (tha.pha != ThaDo.Pha.Cho) return; int i = Enumerable.Range(0, mom.Length).First(k => !thay.Contains(k)); tha.x = mom[i].x; tha.v = 0; Tha(); }
    }
}
