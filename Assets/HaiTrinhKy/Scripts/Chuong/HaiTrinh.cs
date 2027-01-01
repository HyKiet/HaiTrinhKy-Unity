using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace HTK
{
    /// <summary>
    /// 1A, cả hoạt động diễn ra trên một chiếc ghe: trò chuyện và trải hải đồ trên sàn (CanhThuyen), lái ba chặng (LaiGhe), dò luồng (MatCat), ghe tự tấp vào Bãi Cát Vàng, mở rương xếp hai trang ghi chép.
    /// Đổi góc bằng máy quay lướt, không tối màn hình. Phần biển và máy quay ở HaiTrinh.Bien.cs.
    /// </summary>
    public partial class HaiTrinh : HoatDong
    {
        static J D => ND.G["ch1Voyage"]; static J C => ND.G["haiTrinh"]; static J T => C["chu"]; enum B { HaiDo, Lai, GhiChep }
        B b; GhepO ghep; public LaiGhe lai; CanhThuyen canh; float luong = 100, matCu, zoom = 1, vetKe, tuVao; LaiGhe.Pha phaCu; bool sanSang, daNghe, dangMoBang, gioCu; Transform day, goc; Vector2 mayCho; bool mayMoi;
        VisualElement lopLai, dichLai, tuyen, banNuoc, nutNho, the, hangPhim; Label nuoc, tin; float tinHet, phan; readonly Label[] nhanLuong = new Label[3]; readonly List<Vector3> vet = new(); readonly List<Transform> chim = new(), noi = new();
        public override San San => San.HaiTrinh; public override string Khi => "haiTrinh"; public override bool HudBien => true; public override string PhimNho => null; public override string NhanBuoc => b == B.GhiChep && ghep != null ? "ghiChep" : null;
        /// <summary>Đang xem phim trên sàn ghe thì chỉ còn khung thoại</summary>
        public override bool AnHud => b == B.Lai ? !sanSang || lai.pha == LaiGhe.Pha.Cap || HoiNay : ghep == null;
        public override bool NenMo => ghep != null || HoiNay; bool HoiNay => banNuoc != null && !banNuoc.ClassListContains("hide");

        public override void Vao()
        {
            b = B.HaiDo; Buoc = Nhom("quests", "VOYAGE_QUEST")["map"].S; Lop.Clear(); lai = new LaiGhe(D["LEGS"], D["SAFE_DEPTH"].I, C["chang"]); foreach (var n in new[] { "Phao", "Ran", "Con" }) sk.haiTrinh[n].gameObject.SetActive(false); sk.bienHaiTrinh.gameObject.SetActive(true);
            DungCanhBien(0); canh = new CanhThuyen(sk); gocMay = Goc.San; mayMoi = true; sk.may.tuDat = MayGhe;
        }

        // ---------- Ghép hải đồ ----------
        /// <summary>Nói xong, bản đồ đã trải thì máy cúi xuống và bảng ghép mở ra ngay trên đó</summary>
        void KhungHaiDo()
        {
            if (dangMoBang || !daNghe && tuVao < 1.8f) return; canh.Trai(); if (!canh.TraiXong) return; dangMoBang = true; canh.nhinBan = true;
            Hen(1.15f, () => { var o = Ban("ban-trong"); ghep = new GhepO(this, o, D["OLD_MAP"], GhepO.Kieu.HaiDo, "map", Loi, XongHaiDo); BangMo(o); });
        }
        void DongBang(Action sau) => BangDong(() => { ghep = null; sau(); });
        void XongHaiDo() { td.MoThe(1); DongBang(() => { canh.nhinBan = false; b = B.Lai; lai.vua = LaiGhe.Vua.Khong; var loi = ND.Nhip("mapDone"); loi.Add(LoiChang(0)); Noi(loi, RaKhoi); }); }
        static Cau LoiChang(int c) => new("caiThuyen", "calm", D["LEGS"][c]["line"].S);

        // ---------- Lái ghe, nhìn chéo xuống từ sau đuôi ghe ----------
        void DungLopLai()
        {
            Lop.Clear(); lopLai = U.O(Lop, "phu-ve hide"); lopLai.pickingMode = PickingMode.Ignore; for (int i = 0; i < 3; i++) { nhanLuong[i] = U.L(lopLai, "nhan-giay lora", ""); nhanLuong[i].pickingMode = PickingMode.Ignore; }
            var tren = U.O(lopLai, "tuyen"); tren.pickingMode = PickingMode.Ignore; tuyen = U.O(tren, "tuyen-ve"); tuyen.pickingMode = PickingMode.Ignore; tuyen.generateVisualContent += VeTuyen; var gi = U.O(tren, "tuyen-giot"); gi.pickingMode = PickingMode.Ignore; gi.generateVisualContent += VeGiot; nuoc = U.L(tren, "tuyen-so b", ""); nuoc.pickingMode = PickingMode.Ignore;
            tin = U.L(lopLai, "bao-lai lora dong truoc", ""); tin.pickingMode = PickingMode.Ignore; dichLai = U.O(lopLai, "dich-lai hide"); dichLai.pickingMode = PickingMode.Ignore; hangPhim = HangPhim.Dung(lopLai); U.L(hangPhim, "phim-loi", T["nhapLai"].S).pickingMode = PickingMode.Ignore; HangPhim.Giu(hangPhim, "A", null, v => nutTrai = v); HangPhim.Giu(hangPhim, "D", T["re"].S, v => nutPhai = v); HangPhim.Giu(hangPhim, "W", T["buom"].S, v => nutNhanh = v); HangPhim.Bam(hangPhim, "S", T["do"].S, Do);
            nutNho = U.Nut(lopLai, "nut nut-nhe nho-lai hide", T["nho"].S, () => { lai.tuLai = !lai.tuLai; if (lai.tuLai) nhoGiup = true; }); banNuoc = U.O(Lop, "hoi-nuoc-nen hide");
        }
        bool nutTrai, nutPhai, nutNhanh;
        /// <summary>Từ sàn ghe máy lùi lên cao sau đuôi ghe, rồi mới tới lượt người chơi</summary>
        void RaKhoi()
        {
            if (lopLai == null) DungLopLai(); daDo = false; phaCu = lai.pha; vet.Clear(); zoom = 1; mayMoi = true; nutTrai = nutPhai = nutNhanh = false; phan = 0; Buoc = string.Format(Chu["voyage"]["sail"].S, lai.chang + 1, D["LEGS"].Count); Sfx("wave", .7f); canh.Cuon(); DoiGoc(Goc.Lai, 2.6f); lai.toc = 3;
            Hen(1.9f, () => { sanSang = true; U.Hien(lopLai, true); HangPhim.Moi(hangPhim); TheTen(D["LEGS"][lai.chang]["title"].S); });
        }
        /// <summary>Sang chặng mới: cảnh cũ tan dần vào cảnh mới, Cai thuyền nói một câu trên sàn ghe</summary>
        void VaoChang() => g.HoaCanh(() => { DungCanhBien(lai.chang); vet.Clear(); mayMoi = true; gocMay = Goc.San; luot.Tat(); }, () => Noi(LoiChang(lai.chang), RaKhoi));
        /// <summary>Tên chặng hiện lớn ở góc rồi tự tan</summary>
        void TheTen(string ten)
        {
            the?.RemoveFromHierarchy(); var t = ten.Split(" · "); the = U.O(Lop, "ten-chang"); the.pickingMode = PickingMode.Ignore; var ho = U.O(the, "ten-chang-la-ban"); ho.generateVisualContent += LaBan; var c = U.O(the, ""); U.L(c, "ten-chang-nho", t[0].ToUpper()); U.L(c, "ten-chang-to", t[^1].ToUpper()); U.Vao(the, "ngang"); var nay = the;
            Hen(3.1f, () => nay.AddToClassList("truoc")); Hen(3.6f, () => { nay.RemoveFromHierarchy(); if (the == nay) the = null; });
        }
        internal static void LaBan(MeshGenerationContext m)
        {
            var p = m.painter2D; var o = m.visualElement.contentRect.center; float r = o.x - 3; p.strokeColor = Web.Mau("#f0c471"); p.lineWidth = 3; p.BeginPath(); p.Arc(o, r * .78f, 0, 360); p.Stroke();
            for (int i = 0; i < 8; i++) { float dai = i % 2 == 0 ? r : r * .5f, a = i * Mathf.PI / 4; Vector2 V(float g, float x) => o + new Vector2(Mathf.Sin(g), -Mathf.Cos(g)) * x; for (int k = -1; k <= 1; k += 2) { p.fillColor = Web.Mau(k < 0 ? "#f7d793" : "#b9822f"); p.BeginPath(); p.MoveTo(o); p.LineTo(V(a, dai)); p.LineTo(V(a + k * Mathf.PI / 8, r * .24f)); p.LineTo(o); p.Fill(); } }
        }
        /// <summary>Đường hải trình ba chặng: ghe nhỏ trượt trên nét đứt, chấm cuối là Bãi Cát Vàng</summary>
        void VeTuyen(MeshGenerationContext m)
        {
            var p = m.painter2D; var r = m.visualElement.contentRect; float x0 = 12, w = r.width - 24, y = r.height * .62f, k = Mathf.Clamp01((lai.chang + phan) / 3); Vector2 P(float u) => new(x0 + w * u, y - Mathf.Sin(u * Mathf.PI * 3) * 3); p.lineCap = LineCap.Round;
            for (int i = 0; i < 36; i++) { float a = i / 36f; p.strokeColor = Web.Mau(a < k ? "#ffd36b" : "#fff2d4", a < k ? 1 : .4f); p.lineWidth = a < k ? 3.4f : 2.2f; p.BeginPath(); p.MoveTo(P(a)); p.LineTo(P(a + .6f / 36)); p.Stroke(); }
            for (int i = 0; i <= 3; i++) { p.fillColor = Web.Mau(i / 3f <= k + .001f ? "#ffd36b" : "#cfd9d2"); p.BeginPath(); p.Arc(P(i / 3f), i == 3 ? 6.5f : 4.5f, 0, 360); p.Fill(); }
            var o = P(k) - new Vector2(0, 3); void Hinh2(string mau, params float[] d) { p.fillColor = Web.Mau(mau); p.BeginPath(); p.MoveTo(o + new Vector2(d[0], d[1])); for (int i = 2; i < d.Length; i += 2) p.LineTo(o + new Vector2(d[i], d[i + 1])); p.LineTo(o + new Vector2(d[0], d[1])); p.Fill(); }
            Hinh2("#8d3524", -11, -3, 11, -3, 7, 4, -7, 4); Hinh2("#fff2d4", -1, -5, -1, -20, 9, -6); Hinh2("#f0c471", -3, -5, -3, -15, -9, -6);
        }
        void VeGiot(MeshGenerationContext m)
        {
            var p = m.painter2D; var r = m.visualElement.contentRect; float R = r.height * .5f; var o = r.center; float con = Con; p.fillColor = Web.Mau(con < 35 ? "#ff9d7a" : "#8fe3e6"); p.BeginPath(); p.MoveTo(o + new Vector2(0, -R)); p.BezierCurveTo(o + new Vector2(.15f, -.45f) * R, o + new Vector2(.72f, -.1f) * R, o + new Vector2(.72f, .3f) * R); p.BezierCurveTo(o + new Vector2(.72f, 1.2f) * R, o + new Vector2(-.72f, 1.2f) * R, o + new Vector2(-.72f, .3f) * R); p.BezierCurveTo(o + new Vector2(-.72f, -.1f) * R, o + new Vector2(-.15f, -.45f) * R, o + new Vector2(0, -R)); p.Fill();
        }
        float Con => Mathf.Max(5, luong - (lai.mat - matCu) - phan * D["LEGS"][lai.chang]["cost"].F);

        /// <summary>Phím S: tới gần rạn thì cắt biển ra để thả chì; còn xa thì chỉ báo nước sâu</summary>
        void Do() { if (doNgang) { ThaChi(); return; } if (!sanSang || g.Thoai.Dang || lai.pha != LaiGhe.Pha.Chay || lai.doLuc > 0) return; if (GanRan) { MoDo(); return; } lai.Do(); Sfx("click"); }

        // ---------- Dò luồng trong khối biển cắt ----------
        static readonly float[] XDo = LaiGhe.XLuong; ThaDo tha; MatCat mc; bool doNgang, chuyen, daDo; VisualElement lopDo, nutVe; readonly Label[] nhanDo = new Label[3]; string buocCu;
        bool GanRan => !lai.QuaRan && lai.pha == LaiGhe.Pha.Chay && LaiGhe.Ran - lai.Tai < 62;
        /// <summary>Ghe lướt tới mép rạn rồi quay ngang, mặt biển phía trước được cắt ra cho thấy ba luồng. Lát cắt nằm ngay trước dải rạn nên đá, phao phía sau vẫn là cảnh đang lái</summary>
        void MoDo()
        {
            if (chuyen || doNgang) return; daDo = doNgang = true; Sfx("wave", .8f); AnLai(true); sk.DatMua(DangMua, 1); goc.Find("DayBien")?.gameObject.SetActive(false); int an = D["SAFE_DEPTH"].I; var ten = D["LEGS"][lai.chang]["channels"];
            lopDo = U.O(Lop, "phu-ve"); lopDo.pickingMode = PickingMode.Ignore; tha = ThaDo.BaLuong(lai.Nay.sau, XDo); tha.x = Mathf.Clamp(lai.x + 6, -30, 30); mc = new MatCat(sk, lopDo, tha, lai.chang, an, -(lai.Dau + LaiGhe.Ran - 12), false); mc.ChimTruoc(goc); for (int i = 0; i < 3; i++) { mc.kenh.Add(new MatCat.Kenh { x = XDo[i], nua = 9.4f, sau = lai.Nay.sau[i], daMo = lai.biet[i], mo = lai.biet[i] ? 1 : 0 }); nhanDo[i] = U.L(lopDo, "nhan-giay lora", ten[i]["label"].S); nhanDo[i].pickingMode = PickingMode.Ignore; }
            sk.may.tuDat = mc.May; DoRan.BanLai(lopDo, ThaChi, v => nutTrai = v, v => nutPhai = v, T["dua"].S); nutVe = U.Nut(lopDo, "nut do-ve", T["veLai"].S, DongDo); buocCu = Buoc; Buoc = string.Format(T["buocDo"].S, an);
        }
        void AnLai(bool an) { U.Hien(lopLai, !an); if (!an) return; the?.RemoveFromHierarchy(); the = null; tinHet = 0; }
        /// <summary>Đã biết luồng sâu và đang đứng ngay đó thì ghe quay mũi vào thẳng luồng; chưa biết thì lùi ra lấy chỗ mà lái</summary>
        void DongDo()
        {
            if (chuyen || !doNgang || !mc.DaMo) return; Sfx("wave", .6f); chuyen = true; doNgang = nutTrai = nutPhai = false; int s = lai.LuongSau; bool vao = lai.biet[s] && Mathf.Abs(tha.x - XDo[s]) < 7; lai.x = vao ? XDo[s] : Mathf.Clamp(tha.x - 8, -40, 40); lai.d = lai.Dau + LaiGhe.Ran - (vao ? 22 : 44); lai.huong = huongCu = nghieng = 0; lai.toc = 5; lopDo.RemoveFromHierarchy(); Buoc = buocCu; mayMoi = true; zoom = 1.25f; vet.Clear(); mc.Khep();
            sk.may.tuDat = c => { May(c); if (!mc.DangKhep(c)) return; mc.Bo(); mc = null; goc.Find("DayBien")?.gameObject.SetActive(true); sk.may.tuDat = MayGhe; AnLai(false); chuyen = false; if (lai.biet[s]) Tin(string.Format(T["vaoLuong"].S, D["LEGS"][lai.chang]["channels"][s]["label"].S), 5); };
        }
        void ThaChi() { if (chuyen || !doNgang || !mc.DaMo || g.Thoai.Dang) return; if (tha.Tha()) Sfx("click"); }
        public override void PhimCach() { if (!doNgang) { if (b == B.Lai) Do(); return; } if (lai.biet[lai.LuongSau] && tha.pha == ThaDo.Pha.Cho) DongDo(); else ThaChi(); }
        void KhungDo(float dt)
        {
            if (!mc.DaMo) return; var k = Keyboard.current; tha.lai = (nutPhai || k != null && (k.dKey.isPressed || k.rightArrowKey.isPressed) ? 1 : 0) - (nutTrai || k != null && (k.aKey.isPressed || k.leftArrowKey.isPressed) ? 1 : 0); if (k != null && (k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame)) ThaChi(); DoRan.LaiToiChuot(sk, mc, tha); tha.Buoc(dt); nutVe.EnableInClassList("do-ve-sang", lai.biet[lai.LuongSau]);
            var v = tha.vua; tha.vua = ThaDo.Vua.Khong; if (v != ThaDo.Vua.Cham) return; mc.Cham(); int an = D["SAFE_DEPTH"].I, i = Array.FindIndex(XDo, x => Mathf.Abs(x - tha.x) < 6);
            if (i < 0) { Sfx("miss"); mc.Bao(T["mepRan"].S, false); return; } lai.biet[i] = mc.kenh[i].daMo = true; bool tot = lai.Nay.sau[i] >= an; Sfx(tot ? "ok" : "thud"); mc.Bao(string.Format(T[tot ? "doSau" : "doCan"].S, lai.Nay.sau[i]), tot); if (tot) Buoc = T["buocVe"].S;
        }
        void VeDo(float dt)
        {
            mc.Khung(dt); CanhDong(dt, false); int an = D["SAFE_DEPTH"].I; var ten = D["LEGS"][lai.chang]["channels"]; for (int i = 0; i < 3; i++) { U.Hien(nhanDo[i], mc.DaMo); bool biet = lai.biet[i]; int s = lai.Nay.sau[i]; var q = sk.LenPanel(mc.Cho(XDo[i], !biet ? 8 : s < 12 ? Mathf.Max(7.8f, s + 2.2f) : 7)); nhanDo[i].style.left = Mathf.Clamp(q.x, 330, Mathf.Max(330, lopDo.resolvedStyle.width - 130)); nhanDo[i].style.top = q.y; nhanDo[i].text = ten[i]["label"].S + (biet ? $" · {s} sải" : " · ?"); nhanDo[i].EnableInClassList("luong-sau", biet && s >= an); nhanDo[i].EnableInClassList("luong-can", biet && s < an); }
        }

        // ---------- Vòng khung ----------
        /// <summary>Câu báo ngắn cho việc vừa xảy ra, tự tan; lúc bình thường màn hình không có dòng chữ nào ngoài băng nhiệm vụ</summary>
        void Tin(string s, float giay = 2.4f) { tin.text = s; tinHet = Time.time + giay; }
        public override void Khung(float dt)
        {
            if (b == B.HaiDo) { KhungHaiDo(); return; } if (b == B.GhiChep) { KhungGhiChep(); return; } if (!sanSang || chuyen) return; if (doNgang) { KhungDo(dt); return; } if (!daDo && !lai.tuLai && GanRan && LaiGhe.Ran - lai.Tai < 50) { MoDo(); return; }
            var k = Keyboard.current; lai.trai = nutTrai || k != null && (k.aKey.isPressed || k.leftArrowKey.isPressed); lai.phai = nutPhai || k != null && (k.dKey.isPressed || k.rightArrowKey.isPressed); lai.nhanh = nutNhanh || k != null && (k.wKey.isPressed || k.upArrowKey.isPressed); if (k != null && (k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame)) Do(); if (doNgang) return;
            // Nhấp hay giữ chuột trên mặt nước: ghe tự bẻ lái tới đó
            if (!lai.tuLai && sk.may.TrenCanh && Pointer.current is { } tro && tro.press.isPressed && sk.TrenMat(sk.may.Chuot, 0) is { } nuocCho) lai.LaiToi(nuocCho.x, -nuocCho.z - lai.Dau);
            for (float t = dt; t > 0; t -= 1 / 60f) { lai.Buoc(Mathf.Min(t, 1 / 60f)); Viec1(); } var h = lai;
            if (phaCu != h.pha)
            {
                phaCu = h.pha; if (h.pha == LaiGhe.Pha.Ngam) { Sfx("ok"); Tin(T["quaRan"].S, 3); } if (h.pha == LaiGhe.Pha.Cap) { Buoc = T["capBen"].S; U.Hien(lopLai, false); DoiGoc(Goc.CapBen, 2.4f); return; }
                if (h.pha == LaiGhe.Pha.Cho) { if (D["LEGS"][h.chang]["resupply"].S is { Length: > 0 } n) HoiNuoc(n); else Tiep(false); return; }
            }
            phan = Mathf.Clamp01(h.xaNhat / LaiGhe.Chang - h.chang); if (h.trongGio && !gioCu) Tin(T["gio"].S, 1.8f); gioCu = h.trongGio; U.Hien(nutNho, h.dung >= 2 || h.mat >= 30); ((Button)nutNho).text = T[h.tuLai ? "thoiNho" : "nho"].S;
        }
        /// <summary>Tiếng, rung và chữ báo cho việc vừa xảy ra</summary>
        void Viec1()
        {
            var v = lai.vua; if (v == LaiGhe.Vua.Khong) return; lai.vua = LaiGhe.Vua.Khong; int an = D["SAFE_DEPTH"].I;
            if (v == LaiGhe.Vua.Da) { Sfx("thud"); sk.may.Rung(.9f, .4f); Tin(T["da"].S); } else if (v == LaiGhe.Vua.Xoay) { Sfx("wave"); sk.may.Rung(1.2f, .6f); Tin(T["xoay"].S); } else if (v == LaiGhe.Vua.Can) { Sfx("bad"); Sfx("wave"); sk.may.Rung(1.1f, .5f); Tin(string.Format(T["can"].S, lai.doSau), 3.4f); Sai("reef:leg" + (lai.chang + 1)); }
            else if (v == LaiGhe.Vua.DoXong) { Sfx(lai.doSau >= an ? "ok" : "miss"); Tin(lai.doSau >= 20 ? T["doSauXa"].S : string.Format(T[lai.doSau >= an ? "doSau" : "doCan"].S, lai.doSau), 3); } else if (v == LaiGhe.Vua.QuaRan) { Sfx("pop"); Tin(T["quaRan"].S, 3); } else if (v == LaiGhe.Vua.CapBen) { Sfx("thud", .6f); Sfx("wave", .6f); sk.may.Rung(.35f, .5f); }
        }
        public override void Ve(float dt)
        {
            tuVao += dt; bool noiNay = g.Thoai.Dang; var nguoi = noiNay ? g.Thoai.Hien.nguoi : null; if (canh != null && !g.Dung) { canh.Khung(dt, nguoi); if (b == B.HaiDo && noiNay) { if (nguoi == "narrator" && daNghe) canh.Trai(); daNghe |= nguoi == "caiThuyen"; } }
            if (doNgang && mc != null) { VeDo(dt); return; } if (b != B.Lai || lopLai?.panel == null) return; tin.EnableInClassList("truoc", Time.time > tinHet); if (sanSang) { nuoc.text = Mathf.RoundToInt(Con) + "%"; tuyen.MarkDirtyRepaint(); } bool coDich = sanSang && !chuyen && lai.diem != null; U.Hien(dichLai, coDich); if (coDich) { var q0 = sk.LenPanel(Web.T3(lai.diem.Value.x, 0, -(lai.Dau + lai.diem.Value.y))); dichLai.style.left = q0.x; dichLai.style.top = q0.y; } int an = D["SAFE_DEPTH"].I; var ten = D["LEGS"][lai.chang]["channels"];
            for (int i = 0; i < 3; i++)
            {
                var w = Web.T3(LaiGhe.XLuong[i], 6, -(lai.Dau + LaiGhe.Ran)); var v = sk.may.Cam.WorldToViewportPoint(w); bool on = sanSang && !chuyen && !lai.QuaRan && v.z > 0 && v.x is > .04f and < .96f && v.y is > .05f and < .83f; U.Hien(nhanLuong[i], on); if (!on) continue; int s = lai.Nay.sau[i]; var q = sk.LenPanel(w);
                nhanLuong[i].style.left = Mathf.Clamp(q.x, 138, Mathf.Max(138, lopLai.resolvedStyle.width - 138)); nhanLuong[i].style.top = q.y; nhanLuong[i].text = ten[i]["label"].S + (lai.biet[i] ? $" · {s} sải" : " · ?"); nhanLuong[i].EnableInClassList("luong-sau", lai.biet[i] && s >= an); nhanLuong[i].EnableInClassList("luong-can", lai.biet[i] && s < an);
            }
        }

        // ---------- Cuối chặng ----------
        const int NuocThem = 45;
        int LuongSau(bool lay) => Mathf.RoundToInt(Mathf.Clamp(luong - (lai.mat - matCu) - D["LEGS"][lai.chang]["cost"].F + (lay ? NuocThem : 0), 15, 100));
        /// <summary>Cuối chặng có cồn cát: tờ giấy giữa màn hình hỏi có ghé lấy nước ngọt không</summary>
        void HoiNuoc(string nhan)
        {
            Buoc = Nhom("quests", "VOYAGE_QUEST")["resupply"].S; U.Hien(lopLai, false); U.Hien(banNuoc, true); banNuoc.BringToFront(); banNuoc.Clear(); Sfx("pop");
            var to = U.Vao(U.O(banNuoc, "giay hoi-nuoc"), "truoc-nho"); var ve = U.O(to, "hoi-nuoc-hinh"); ve.generateVisualContent += VeGiotNuoc; U.L(to, "hoi-nuoc-nho", T["nuocDau"].S); U.L(to, "hoi-nuoc-to", nhan); U.L(to, "hoi-nuoc-ta", T["nuocTa"].S);
            var (chu, ruot) = U.Thanh(to, $"{T["luong"].S} · {LuongSau(false)}%", LuongSau(false) / 100f, "ruot-nuoc"); var h = U.O(to, "hoi-nuoc-nut"); Button bo = null, lay = null; int them = LuongSau(true) - LuongSau(false);
            bo = U.Nut(h, "nut nut-nhe", T["nuocBo"].S, () => { bo.SetEnabled(false); lay.SetEnabled(false); Tiep(false); }); lay = U.Nut(h, "nut nut-to", string.Format(T["nuocLay"].S, them), () => { bo.SetEnabled(false); lay.SetEnabled(false); Sfx("wave"); chu.text = $"{T["luong"].S} · {LuongSau(true)}%"; ruot.style.width = Length.Percent(LuongSau(true)); Hen(1.15f, () => Tiep(true)); });
        }
        /// <summary>Huy hiệu giọt nước trên hai lằn sóng</summary>
        static void VeGiotNuoc(MeshGenerationContext c)
        {
            var p = c.painter2D; var r = c.visualElement.contentRect; var o = r.center; float R = Mathf.Min(r.width, r.height) / 2 - 3; Vector2 D(float x, float y) => o + new Vector2(x, y) * R;
            p.fillColor = Web.Mau("#154c51"); p.BeginPath(); p.Arc(o, R, 0, 360); p.Fill(); p.strokeColor = Web.Mau("#e0b45a"); p.lineWidth = 4; p.BeginPath(); p.Arc(o, R, 0, 360); p.Stroke(); p.lineWidth = 1.5f; p.BeginPath(); p.Arc(o, R * .88f, 0, 360); p.Stroke();
            p.fillColor = Web.Mau("#8fe3e6"); p.BeginPath(); p.MoveTo(D(0, -.66f)); p.BezierCurveTo(D(.1f, -.4f), D(.4f, -.16f), D(.4f, .1f)); p.BezierCurveTo(D(.4f, .34f), D(.22f, .48f), D(0, .48f)); p.BezierCurveTo(D(-.22f, .48f), D(-.4f, .34f), D(-.4f, .1f)); p.BezierCurveTo(D(-.4f, -.16f), D(-.1f, -.4f), D(0, -.66f)); p.Fill();
            p.strokeColor = Web.Mau("#f2ffff"); p.lineWidth = 5; p.lineCap = LineCap.Round; p.BeginPath(); p.Arc(D(0, .1f), R * .25f, 100, 170); p.Stroke();
            p.strokeColor = Web.Mau("#e0b45a"); p.lineWidth = 3.5f; for (int k = 0; k < 2; k++) { p.BeginPath(); float y = .56f + k * .15f, w = .56f - k * .16f; p.MoveTo(D(-w, y)); for (int i = 0; i < 4; i++) { float a = -w + w / 2 * i, b = a + w / 2; p.QuadraticCurveTo(D((a + b) / 2, y + (i % 2 == 0 ? -.13f : .13f)), D(b, y)); } p.Stroke(); }
        }
        void Tiep(bool lay)
        {
            if (lai.pha != LaiGhe.Pha.Cho || !sanSang) return; sanSang = false; if (lai.chang == D["LEGS"].Count - 1) { LenBai(); return; }
            luong = LuongSau(lay); matCu = lai.mat; U.Hien(lopLai, false); U.Hien(banNuoc, false); lai.DiTiep(); VaoChang();
        }

        // ---------- Tới bãi: mở rương, xếp hai trang ghi chép ----------
        /// <summary>Ghe đã mắc mũi lên cát: máy lướt xuống sàn ghe, Cai thuyền nói rồi mở rương</summary>
        void LenBai() { b = B.GhiChep; Buoc = Nhom("quests", "VOYAGE_QUEST")["records"].S; Hen(.9f, () => { Lop.Clear(); DoiGoc(Goc.San, 2.6f); Hen(2, () => { Noi("recordsIntro"); Hen(1.3f, canh.MoRuong); }); }); dangMoBang = false; }
        void KhungGhiChep()
        {
            if (!canh.TrangRa || dangMoBang) return; dangMoBang = true; Hen(.25f, () => { var o = Ban("ban-trong"); ghep = new GhepO(this, U.O(o, "to-lon to-ghep"), D["WESTERN_RECORDS"], GhepO.Kieu.Hang, "records", Chu["voyage"]["records"]["fail"].S, () => DongBang(() => { canh.DongRuong(); Noi("recordsDone", () => Hen(.5f, () => Xong())); })); U.Vao(o[0], "duoi"); BangMo(o); });
        }

        public override J GoiY => b == B.Lai ? def["hints"] : Chu["voyage"][b == B.HaiDo ? "map" : "records"]["hints"]; public override bool DungGoiY => b == B.Lai ? lai.pha != LaiGhe.Pha.Chay || lai.tuLai || !sanSang || doNgang : ghep == null; public override void DoiGoiY(int muc) { if (b != B.Lai && ghep != null) ghep.Sang = muc == 2 || nhoGiup; }
        public override bool GiupDuoc => ghep != null; public override void Giup() { nhoGiup = true; if (ghep != null) ghep.Sang = true; }
        public void Bot()
        {
            if (b != B.Lai) { if (ghep is { DaTrai: true }) ghep.DatDung(); return; } if (!sanSang || chuyen) return; if (doNgang) { if (!mc.DaMo || tha.pha != ThaDo.Pha.Cho) return; int s = lai.LuongSau; if (lai.biet[s]) { DongDo(); return; } tha.x = XDo[s]; tha.v = 0; ThaChi(); return; }
            if (!daDo && GanRan) { MoDo(); return; } lai.tuLai = true; if (lai.pha == LaiGhe.Pha.Cho && NenMo) Tiep(true);
        }
        public void BotNhanh(float giay) { if (b == B.Lai && sanSang) for (float t = 0; t < giay && !doNgang && !chuyen && (daDo || !GanRan) && lai.pha is LaiGhe.Pha.Chay or LaiGhe.Pha.Lui; t += 1 / 60f) lai.Buoc(1 / 60f); }
    }
}
