using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Bàn thẩm định: công văn trôi trên băng chuyền, soi kính lúp, đối chiếu bảng luật rồi đóng dấu (dùng cho 3A và 3C)</summary>
    public abstract class BanThamDinh : HoatDong
    {
        static J D => ND.G["ch3"]; protected abstract J Luat { get; } protected abstract List<(J to, bool nhanh, string nhan)> Nhip { get; } protected abstract void HetGiay(); protected virtual void Lot(string to) { }
        int r, d, muc; bool dangDong, giua, soi, het; float con, dai; VisualElement o, giay, bang; Label mucChu, dem; VisualElement loMuc, nut; Label cho; J To => Nhip[r].to[d];
        public override string NenAnh => "boi-canh/van-kho"; public override bool DungGoiY => het;
        protected bool Dung(J t) => Luat.Any(l => l["year"].I == t["year"].I && l["island"].S == t["island"].S && l["province"].S == t["province"].S && l["decree"].S == t["decree"].S);
        public override void Vao()
        {
            muc = D["INK_CHARGES"].I; o = Ban("ban-tham-dinh"); var t = U.O(o, "td-trai"); var l = U.O(t, "giay td-luat"); U.L(l, "b son lora", "Bảng luật"); foreach (var x in Luat) U.L(l, "nho", x["text"].S); U.L(l, "nho mo", Chu["conveyor"]["compare"].S);
            loMuc = U.O(t, "lo-muc"); U.L(loMuc, "b", "Lọ mực dấu"); mucChu = U.L(loMuc, "nho", ""); loMuc.RegisterCallback<ClickEvent>(_ => { Sfx("ink"); muc = D["INK_CHARGES"].I; VeMuc(); }); dem = U.L(t, "nho sang", ""); var p = U.O(o, "td-phai"); bang = U.O(U.O(p, "bang-chuyen"), "bang-chuyen-ruot"); cho = U.L(p, "hide", ""); giay = U.O(p, "td-giay"); nut = U.O(p, "hang giua"); U.Nut(nut, "nut nut-to", "Đóng dấu DUYỆT", () => Dong(true)); U.Nut(nut, "nut nut-to nut-loai", "Đóng dấu LOẠI", () => Dong(false)); VeMuc(); VeTo();
        }
        void VeMuc() { mucChu.text = $"Mực còn {muc}/{D["INK_CHARGES"].I} lần · bấm để nạp"; loMuc.EnableInClassList("lo-can", muc == 0); }
        void VeTo()
        {
            giay.Clear(); var (to, nhanh, nhan) = Nhip[r]; dai = con = D["BELT_SECONDS"][nhanh ? "fast" : "normal"].F * (td.thuTha ? D["BELT_SECONDS"]["relaxedFactor"].F : 1); dem.text = $"{nhan} · tờ {d + 1}/{to.Count}"; U.Hien(nut, true); var t = To; var e = U.O(giay, "giay cong-van"); U.Vao(e, "ngang-trai");
            U.L(e, "nho mo giua-chu", "CÔNG VĂN · " + t["year"].S); U.L(e, "cv-ten lora giua-chu", t["title"].S); U.L(e, "serif", "Về việc: quần đảo " + t["island"].S); var a = U.L(e, "serif", ""); var b = U.L(e, "serif", ""); U.L(e, "nho mo phai-chu", "Văn khố · bản lưu"); var kinh = U.O(e, "kinh-lup hide"); kinh.pickingMode = PickingMode.Ignore; U.Anh(kinh, "phu-ve", g.Anh("hoat-dong/kinh-lup"));
            void Ro(bool ro) { ro |= nhoGiup; var m = ro ? "" : "<alpha=#55>"; a.text = m + "Thuộc tỉnh: " + (ro ? $"<b>{t["province"].S}</b>" : "▒▒▒▒▒▒▒"); b.text = m + "Căn cứ văn bản số: " + (ro ? $"<b>{t["decree"].S}</b>" : "▒▒▒▒▒▒"); } Ro(false);
            e.RegisterCallback<PointerMoveEvent>(v => { Ro(true); U.Hien(kinh, true); kinh.style.left = v.localPosition.x; kinh.style.top = v.localPosition.y; }); e.RegisterCallback<PointerLeaveEvent>(_ => { Ro(false); U.Hien(kinh, false); }); if (nhoGiup) U.L(giay, "sang giua-chu", "Hải âu: " + (Dung(t) ? "tờ này khớp bảng luật." : "tờ này sai tên tỉnh hoặc số hiệu.")); dangDong = false;
        }
        void Dong(bool duyet, bool troi = false)
        {
            if (dangDong || giua || het) return; if (!troi && muc <= 0) { Sfx("miss"); BaoSai(giay, "Dấu khô mực, không in được. Chấm dấu vào lọ mực đã."); return; } dangDong = true; var t = To; if (!troi) { muc--; VeMuc(); Sfx("stamp"); var m = U.L(giay.Q(null, "cong-van"), "dau-to b" + (duyet ? "" : " dau-loai"), duyet ? "DUYỆT" : "LOẠI"); U.Vao(m, "truoc-to"); }
            bool dung = Dung(t); if (duyet != dung) { Sai($"{(duyet ? "approve" : "reject")}:{t["id"].S}{(troi ? ":belt" : "")}"); loiCu = troi ? $"Tờ \"{t["title"].S}\" trôi qua mà chưa ai kiểm. {Loi}" : Loi; if (duyet) Lot(t["id"].S); } else loiCu = null; if (loiCu != null) BaoSai(giay, loiCu); Hen(troi ? .4f : .75f, Ke);
        }
        string loiCu;
        void Ke()
        {
            if (d + 1 < Nhip[r].to.Count) { d++; VeTo(); if (loiCu != null) BaoSai(giay, loiCu); return; } if (r + 1 >= Nhip.Count) { het = true; HetGiay(); return; }
            giua = true; giay.Clear(); U.Hien(nut, false); var b = U.O(giay, "giay cong-van"); U.L(b, "tua lora giua-chu", "Nhịp tiếp theo: băng chuyền chạy nhanh hơn"); U.Nut(b, "nut giua-nut", "Bắt đầu", () => { giua = false; r++; d = 0; VeTo(); });
        }
        public override void Khung(float dt) { if (het || giua || dangDong) return; con -= dt; bang.style.width = Length.Percent(Mathf.Clamp01(con / dai) * 100); if (con <= 0) Dong(true, true); }
        public override bool GiupDuoc => !het; public override void Giup() { nhoGiup = true; if (!giua && !dangDong) VeTo(); }
        public virtual void Bot() { if (het) return; if (giua) { giua = false; r++; d = 0; VeTo(); return; } if (muc == 0) muc = 3; Dong(Dung(To)); }
    }
    /// <summary>3A: đêm trước chuyến tàu 1956</summary>
    public class BangChuyen : BanThamDinh
    {
        protected override J Luat => Nhom("ch3", "RULES_1956"); protected override List<(J, bool, string)> Nhip => new() { (Nhom("ch3", "DOCS_1956_A"), false, Chu["conveyor"]["rounds"][0].S), (Nhom("ch3", "DOCS_1956_B"), true, Chu["conveyor"]["rounds"][1].S) };
        protected override void Lot(string to) { if (!td.giayLot.Contains(to)) td.giayLot.Add(to); td.daSuaGiay = false; } protected override void HetGiay() => Noi("conveyorDone", () => Xong());
    }
    /// <summary>3C: hồ sơ 1961 và 1973, cuối cùng chồng ba lớp bản đồ</summary>
    public class HoSo6173 : BanThamDinh
    {
        bool chong; protected override J Luat => Nhom("ch3", "RULES_1961_1973"); protected override List<(J, bool, string)> Nhip => new() { (Nhom("ch3", "DOCS_1961_1973"), true, Chu["records"]["round"].S) };
        protected override void HetGiay()
        {
            var o = Ban("ban-chong"); var c = U.O(o, "chong-ban-do"); int i = 0; foreach (var n in Chu["records"]["maps"]) { var e = U.O(c, "lop-ban-do lop-" + i); var a = i; if (i > 0) e.AddToClassList(i == 1 ? "tu-trai" : "tu-phai"); U.L(e, "lora b phai-chu", "Bản đồ " + n.S); if (i > 0) Hen(.4f + i * .9f, () => { e.RemoveFromClassList(a == 1 ? "tu-trai" : "tu-phai"); Sfx("paper"); }); i++; }
            Hen(2.6f, () => U.L(o, "lora sang giua-chu", Chu["records"]["done"].S)); Hen(3.2f, () => { chong = true; U.Nut(o, "nut giua-nut", "Lưu hồ sơ", Luu); });
        }
        void Luu() { chong = false; Noi("overlayDone", () => Xong()); } public override void Bot() { if (chong) Luu(); else base.Bot(); }
    }

    /// <summary>3B: đưa bia và con dấu lên bệ, sửa giấy lọt lưới nếu có, rồi nện bia ba nhát</summary>
    public class DungBia : CanhCan
    {
        protected override float Phuong => .5f; public override San San => San.DungBia; public override string Khi => "ngay";
        const float TruNen = .45f, Dinh = .95f, Lun = .36f, BanKinhTha = 3.4f; Transform be, bia, dau; Vector3 nBe, nBia, nDau, cho; bool daDat, daDau, choSua, xong, briefXong; int nen; float choiLuc = -9, dauLuc = -9, dung; string cam, keo; Vector3 keoCho; KimNhip kim; VisualElement b; Label ket, lunChu; MeshRenderer dauIn, bui; float buiLuc = -9; Quaternion biaXoay; Vector2 keoTu; bool keoThat;
        public override bool DungGoiY => xong || !briefXong; bool Lotluoi => td.giayLot.Count > 0 && !td.daSuaGiay;
        public override void Vao()
        {
            var c = sk.dungBia; be = c["Be"]; bia = c["Bia"]; dau = c["Dau"]; nBe = Cho(be); nBia = new(8, 2.99f, -12.05f); nDau = new(10.2f, 2.6f, -12.6f); bia.position = Web.T3(nBia); dau.position = Web.T3(nDau); biaXoay = Quaternion.identity; VaoCan(new(1, nBe.y + 1, -10.5f), 25, .95f, 9, 120);
            dauIn = Hinh.Tao("DauIn", Hinh.Vong(.62f, 4), sk.vatMo, Web.Mau("#c62a20", 0), sk.Tam); dauIn.transform.SetPositionAndRotation(Web.T3(nBe + new Vector3(-.55f, TruNen + .012f, .6f)), Quaternion.Euler(0, 45, 0)); dauIn.transform.localScale = Vector3.one * .42f; bui = Hinh.Tao("Bui", Hinh.Vong(.72f), sk.vatMo, Web.Mau("#e9dfc6", 0), sk.Tam); bui.transform.position = Web.T3(nBe + new Vector3(0, Dinh + .02f, -.35f));
            sk.may.GiuVat = Giu; sk.may.KeoVat = Keo; sk.may.ThaVat = Tha; Xep(); Hen(2.4f, () => Noi(ND.LoiVao(def, false), () => briefXong = true));
        }
        void Xep()
        {
            Buoc = choSua ? "Sửa lại giấy tờ trên bảng bên phải rồi dựng bia tiếp" : !daDat ? "Kéo bia chủ quyền từ thùng gỗ thả lên bệ đá" : !daDau ? "Kéo con dấu xác nhận thả lên bệ đá" : xong ? "Bia đã đứng vững" : "Nện bia đúng nhịp ba lần cho bia đứng vững"; Viec = choSua || daDau ? null : new() { ("Kéo bia chủ quyền lên bệ đá", daDat), ("Kéo con dấu xác nhận lên bệ", daDau), ("Nện bia cho lún chắc", xong) };
            var ds = new List<Diem>(); if (!choSua && !daDat) ds.Add(new Diem { id = "bia", nhan = cam == "bia" ? "▲ Đang bê bia" : "▲ Bia chủ quyền", cho = new(8, 2.08f, -11.25f), r = 1.3f, cao = 3.4f, chinh = cam == null, lam = () => Cam("bia") }); if (daDat && !daDau) ds.Add(new Diem { id = "dau", nhan = cam == "dau" ? "◆ Đang cầm con dấu" : "◆ Con dấu xác nhận", cho = new(10.2f, 2, -11.7f), r = 1, cao = 3, chinh = cam == null, mau = Web.Mau("#ff8a7a"), lam = () => Cam("dau") });
            if (!choSua && !daDau) { var c = cam ?? keo; ds.Add(new Diem { id = "be", nhan = c == "bia" ? "▼ Đặt bia lên bệ" : c == "dau" ? "▼ Đóng dấu lên bệ" : "▼ Bệ đá", cho = nBe + Vector3.up * TruNen, r = 2.1f, cao = 4.4f, chinh = c != null, mau = Web.Mau(c != null ? "#ffd36b" : "#f3ead6"), lam = ThaLenBe }); } sk.XepDiem(ds);
        }
        void Cam(string x) { Sfx("click"); cam = cam == x ? null : x; Xep(); }
        void ThaLenBe() { if (cam == "bia") DatBia(); else if (cam == "dau") DongDau(); else g.Bao(daDat ? "Bấm nhãn Con dấu xác nhận trước, rồi bấm bệ đá." : "Bấm nhãn Bia chủ quyền trước, rồi bấm bệ đá."); }
        void DatBia()
        {
            if (daDat || choSua) return; cam = null; if (Lotluoi) { choSua = true; choiLuc = Time.time; Sfx("thud"); Sai("stele:leaked-document"); Xep(); Nhin(nBe + Phai * 6 + new Vector3(0, 1, 3), 24); Hen(1.6f, () => Noi(new Cau(ND.NguoiLo(id), "worried", Loi), BangSua)); return; }
            daDat = true; Sfx("thud"); Xep();
        }
        void BangSua()
        {
            var to = Nhom("ch3", "DOCS_1956_A").Concat(Nhom("ch3", "DOCS_1956_B")).First(t => t["id"].S == td.giayLot[^1]); b = Bang("", true); U.L(b, "", $"Tờ lọt lưới: <b>{to["title"].S}</b> · tỉnh {to["province"].S} · số hiệu {to["decree"].S}. Sai ở đâu?"); var h = U.O(b, "hang boc");
            void Tra(string f) { if (to["fake"].S == f) { td.daSuaGiay = true; choSua = false; Lop.Clear(); Sfx("ok"); g.Bao(Chu["stele"]["fixed"].S); VeNha(); Xep(); } else { Sfx("bad"); Sai("stele:fix:" + f); BaoSai(b, Chu["stele"]["wrong"].S); } } U.Nut(h, "nut", "Sai tên tỉnh", () => Tra("province")); U.Nut(h, "nut", "Sai số hiệu sắc lệnh", () => Tra("decree")); suaDung = () => Tra(to["fake"].S);
        }
        Action suaDung;
        void DongDau()
        {
            if (!daDat || daDau) return; cam = null; daDau = true; dauLuc = Time.time; Hen(.4f, () => Sfx("stamp")); Xep(); Nhin(nBe + Phai * 2.6f + Vector3.up * 1.3f, 13); Hen(1.1f, () => { b = Bang("", true); U.L(b, "", "Nện đúng nhịp ba lần để bia lún chắc xuống bệ." + (td.giayLot.Count > 0 ? " (hồ sơ đã sửa lại tại chỗ)" : "")); kim = new KimNhip(b, td.thuTha ? .6f : .26f, 2.4f); lunChu = U.L(b, "b", "Bia lún 0/3"); ket = U.L(b, "nho b", ""); U.Nut(b, "nut", "Nện bia  (Phím Cách)", Nen); });
        }
        void Nen()
        {
            if (kim == null || xong || g.Thoai.Dang) return; bool ok = kim.Trung; ket.text = ok ? "✓ Chắc tay" : "✗ Lệch nhịp"; ket.EnableInClassList("xanh", ok); ket.EnableInClassList("son", !ok); if (!ok) { Sfx("miss"); Sai("stele:hammer"); return; } Trung();
        }
        void Trung() { nen++; Sfx("thud"); sk.may.Rung(.35f, .25f); buiLuc = Time.time; lunChu.text = $"Bia lún {nen}/3"; if (nen < 3) return; xong = true; Sfx("ok"); Lop.Clear(); Xep(); Nhin(nBe + Vector3.up * 1.3f, 15); Hen(1.3f, () => Noi("steleDone", () => Xong())); }
        public override void PhimCach() => Nen();
        bool Giu(Vector2 p) { if (choSua || g.Thoai.Dang) return false; string x = !daDat && sk.Cham(p, Cho(bia) - Vector3.up * .3f, 1.3f, 1.4f, out _) ? "bia" : daDat && !daDau && sk.Cham(p, Cho(dau), .9f, 1.4f, out _) ? "dau" : null; if (x == null) return false; keo = x; keoTu = p; keoThat = false; return true; }
        void Keo(Vector2 p) { if (!keoThat && Vector2.Distance(p, keoTu) > 6) { keoThat = true; cam = null; Xep(); } if (keoThat && sk.TrenMat(p, nBe.y + .2f) is { } q) keoCho = q; }
        void Tha() { var x = keo; keo = null; if (!keoThat) { Cam(x); return; } keoThat = false; bool gan = new Vector2(keoCho.x - nBe.x, keoCho.z - nBe.z).magnitude < BanKinhTha; if (gan) { if (x == "bia") DatBia(); else DongDau(); } Xep(); }
        static Vector3 Bam3(Vector3 a, Vector3 b, float k, float dt) => Vector3.Lerp(a, b, 1 - Mathf.Exp(-k * dt));
        public override void Khung(float dt) => kim?.Khung(dt);
        public override void Ve(float dt)
        {
            float t = Time.time; var ngoi = nBe + new Vector3(0, Dinh, -.35f); float len = 1, nghieng = 0, s = t - choiLuc; Vector3 den;
            if (daDat) den = ngoi + Vector3.up * (Lun * (1 - nen / 3f)); else if (choSua && s < 1.8f) { den = ngoi + Vector3.up * (Lun + .05f); nghieng = s < 1.1f ? Mathf.Sin(s * 17) * .07f * (1 + s * 3) : .55f; } else if (keo == "bia" && keoThat) den = keoCho + Vector3.up * 1.4f; else if (cam == "bia") den = nBia + Vector3.up * (1.6f + Mathf.Sin(t * 3) * .08f); else { den = nBia; len = 0; }
            var p = Bam3(Cho(bia), den, daDat ? 14 : 10, dt); dung = Web.Bam(dung, len, 8, dt); bia.position = Web.T3(p); biaXoay = Quaternion.Slerp(biaXoay, Web.Q(0, 0, nghieng), 1 - Mathf.Exp(-20 * dt)); bia.rotation = biaXoay * Web.Q(-Mathf.PI / 2 * (1 - dung), 0, 0);
            var mark = nBe + new Vector3(-.55f, TruNen, .6f); float k = 10, d = t - dauLuc; Vector3 dd; if (daDau) { if (d < .35f) dd = mark + Vector3.up * 1.2f; else if (d < .5f) { dd = mark; k = 40; } else if (d < 1) dd = mark + Vector3.up * .9f; else dd = nBe + new Vector3(.75f, TruNen, .55f); } else if (keo == "dau" && keoThat) dd = keoCho + Vector3.up * 1.4f; else if (cam == "dau") dd = nDau + Vector3.up * (1.3f + Mathf.Sin(t * 3) * .08f); else dd = nDau; dau.position = Web.T3(Bam3(Cho(dau), dd, k, dt));
            dauIn.material.SetColor("_BaseColor", Web.Mau("#c62a20", daDau ? Mathf.Clamp01((d - .4f) * 5) * .95f : 0)); float u = Mathf.Clamp01((t - buiLuc) / .6f); bui.enabled = u < 1; bui.transform.localScale = Vector3.one * (1.25f * (1 + u * 2.2f)); bui.material.SetColor("_BaseColor", Web.Mau("#e9dfc6", (1 - u) * .7f)); var tau = sk.dungBia["Tau"]; tau.position = Web.T3(-45, Mathf.Sin(t * .8f) * .25f, -100);
        }
        public override void Roi() { var m = sk.may; m.GiuVat = null; m.KeoVat = null; m.ThaVat = null; } public override J GoiY => Nhom("ch3", "STELE_HINTS")[choSua ? "sua" : !daDat ? "bia" : !daDau ? "dau" : "nen"];
        public override bool GiupDuoc => briefXong && !xong; public override void Giup() { nhoGiup = true; Bot(); }
        public void Bot() { if (!briefXong || xong) return; if (choSua) { suaDung?.Invoke(); return; } if (!daDat) DatBia(); else if (!daDau) DongDau(); else if (kim != null) Trung(); }
    }
    /// <summary>Tháng 4/1975: năm đảo lần lượt sáng đèn</summary>
    public class ThangTu1975 : HoatDong
    {
        PhuDe p; public override bool DungGoiY => true;
        public override void Vao() { var ds = Nhom("ch3", "APRIL_1975").ToList(); var dong = ds.Select(x => string.Format(Chu["april"]["line"].S, x["date"].S, x["name"].S)).Append(Chu["april"]["last"].S).ToList(); p = new PhuDe(this, dong, 2.6f, i => { if (i < ds.Count) { sk.DungCongTrinh("co-" + ds[i]["island"].S); Sfx("pop"); } }, null, () => Noi("april1975Done", () => Xong())); }
        public override void Khung(float dt) => p.Khung(dt); public void Bot() => p.Bot();
    }
}
