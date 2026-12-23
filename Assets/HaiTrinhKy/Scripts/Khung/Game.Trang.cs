using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Các trang phủ kín màn hình: vào game, nhật ký, chọn việc, cuối màn, tưởng niệm, kết game.</summary>
    public partial class Game
    {
        VisualElement Trang(string lop) { lopTrang.Clear(); chonMan = null; var t = U.O(lopTrang, "trang " + lop); return t; }

        // ---------- Vào game ----------
        void MoTieuDe()
        {
            choi = false; am.Nen("nen_archive"); var t = Trang("tieu-de"); t.style.backgroundImage = new StyleBackground(Anh("vao-game/tien-ghe")); var c = ND.G["title"]["TITLE"]; var cot = U.O(t, "tieu-cot"); U.Vao(cot, "ngang-trai");
            U.L(cot, "tieu-phu lora", c["subtitle"].S.ToUpper()); var ten = c["name"].S; int cach = ten.LastIndexOf(' '); U.L(cot, "tieu-ten lora", ten[..cach] + " <color=#F2A24B>" + ten[(cach + 1)..] + "</color>"); U.O(cot, "tieu-gach"); U.L(cot, "tieu-loi lora", c["blurb"].S);
            var so3 = U.O(cot, "hang"); foreach (var n in ND.G["progression"]["KEY_NUMBERS"]) U.L(U.O(so3, "tieu-so"), "b", td.soKhoa.Contains(n["id"].S) ? n["value"].S : "?");
            var giua = U.O(cot, "tieu-giua"); MenuChinh(giua); U.L(cot, "tieu-tin b", string.Join("   |   ", c["facts"].Select(x => x.S))); U.L(cot, "tieu-that", c["honesty"].S);
        }
        void MenuChinh(VisualElement o)
        {
            o.Clear(); var c = ND.G["title"]["TITLE"]; bool do_ = td.daDocNhatKy.Count > 0;
            if (PhienChoi.ThucNghiem) U.L(o, "tieu-the", $"<b>Mã người chơi: {PhienChoi.Ma}</b>\n{c["experiment"].S}"); if (do_) U.L(o, "tieu-the", $"Đang dở\n<b>{ND.Man(td.man)["title"].S} · {td.exp} EXP</b>");
            U.Nut(o, "nut nut-lon lora", (do_ ? "Chơi tiếp" : "Bắt đầu") + "   →", () => { am.Sfx("click"); if (do_) QuaCua(); else ChonNguoi(o); }); var h = U.O(o, "hang xuong");
            if (do_ && !PhienChoi.ThucNghiem) U.Nut(h, "nut-chu", "Chơi lại từ đầu", () => HoiXoa(o)); U.Nut(h, "nut-chu", "⚙  Cài đặt", () => MoSo(0, true)); if (!PhienChoi.ThucNghiem) U.Nut(h, "nut-chu", "Tôi có mã người chơi", () => NhapMa(o)); U.Nut(h, "nut-chu", "Thoát", Application.Quit);
        }
        void ChonNguoi(VisualElement o)
        {
            o.Clear(); var c = ND.G["title"]["TITLE"]; U.L(o, "tieu-muc lora", "Hồ sơ thực tập sinh"); U.L(o, "tieu-that", ND.Man("intro")["role"].S); U.L(o, "tieu-that b", "Chọn nhân vật"); var h = U.O(o, "hang"); var nut = new List<VisualElement>();
            foreach (var a in ND.G["characters"]["AVATARS"]) { var id = a["id"].S; var n = U.O(h, "chon-nguoi"); U.Anh(n, "chon-mat", Anh($"chan-dung/ben-{id}-calm") ?? Anh($"ban-than/intern-{id}-calm")); U.L(n, "nho", a["label"].S); n.EnableInClassList("chon", td.avatar == id); nut.Add(n); n.RegisterCallback<ClickEvent>(_ => { am.Sfx("click"); td.avatar = id; foreach (var x in nut) x.EnableInClassList("chon", x == n); }); }
            if (!PhienChoi.ThucNghiem) Danh(o, c["relaxed"].S, () => td.thuTha, v => td.thuTha = v);
            var d = U.O(o, "hang xuong"); U.Nut(d, "nut nut-lon lora", "Vào Phòng Lưu trữ", QuaCua); U.Nut(d, "nut-chu", "Quay lại", () => MenuChinh(o));
        }
        void NhapMa(VisualElement o)
        {
            o.Clear(); var c = ND.G["title"]["TITLE"]; U.L(o, "tieu-muc lora", "Mã người chơi"); var f = new TextField { maxLength = 32 }; f.AddToClassList("o-nhap"); o.Add(f); U.L(o, "tieu-that", c["codeHelp"].S); var loi = U.L(o, "tieu-loi-nhap b", ""); f.schedule.Execute(() => f.Focus()).StartingIn(50);
            void Vao() { var ma = PhienChoi.ChuanHoa(f.value); if (ma == null) { loi.text = "✗ Mã chưa đúng dạng. " + c["codeHelp"].S; return; } DoiNguoi(ma); MoTieuDe(); }
            f.RegisterCallback<KeyDownEvent>(e => { if (e.keyCode is KeyCode.Return or KeyCode.KeypadEnter) Vao(); }, TrickleDown.TrickleDown); var d = U.O(o, "hang xuong"); U.Nut(d, "nut nut-lon lora", "Vào", Vao); U.Nut(d, "nut-chu", "Quay lại", () => MenuChinh(o));
        }
        void HoiXoa(VisualElement o)
        {
            o.Clear(); U.L(o, "tieu-the b", "Xóa tiến độ trên máy này và bắt đầu lại từ Màn mở đầu?"); var d = U.O(o, "hang xuong"); U.Nut(d, "nut", "Xóa và bắt đầu lại", () => { PhienChoi.Xoa(); DoiNguoi(null); MoTieuDe(); }); U.Nut(d, "nut-chu", "Thôi", () => MenuChinh(o));
        }
        /// <summary>Ô đánh dấu có chữ dài</summary>
        static void Danh(VisualElement cha, string chu, Func<bool> doc, Action<bool> ghi) { var h = U.O(cha, "danh"); var o = U.L(h, "danh-o b", doc() ? "✓" : ""); U.L(h, "danh-chu", chu); h.RegisterCallback<ClickEvent>(_ => { ghi(!doc()); o.text = doc() ? "✓" : ""; }); }
        void QuaCua()
        {
            var t = Trang("qua-cua"); t.style.backgroundImage = new StyleBackground(Anh("vao-game/phong-luu-tru")); Hen(.18f, () => am.Sfx("wave", .56f)); U.L(t, "qua-cua-chu", ND.G["title"]["TITLE"]["enterSkip"].S); bool xong = false; void Xong() { if (xong) return; xong = true; Luu(); VaoGame(); }
            U.Vao(t); t.RegisterCallback<ClickEvent>(_ => Xong()); Hen(2.25f, Xong);
        }

        // ---------- Trang nhật ký đầu màn ----------
        void MoNhatKy(string man)
        {
            sanKhau.Mo(San.Ban, man); Nen(NenMan(man)); var m = ND.Man(man); var t = Trang("nhat-ky"); var s = U.O(t, "so-mo"); s.style.backgroundImage = new StyleBackground(Anh("so/trang-doi")); U.Vao(s, "duoi"); am.Sfx("paper"); var a = U.O(s, "so-trai"); var b = U.O(s, "so-phai");
            U.L(a, "so-nho lora", "Sổ Hải Trình · " + (man == "intro" ? "Bìa sổ" : m["page"].Co ? "Trang " + m["page"].I : "Trang cuối")); U.L(a, "so-ten lora", m["title"].S); U.L(a, "so-nho", m["years"].S); var h = U.O(a, "hang xuong");
            foreach (var n in ND.G["progression"]["KEY_NUMBERS"]) U.L(h, "so-so b", td.soKhoa.Contains(n["id"].S) ? n["value"].S : "?"); if (m["goal"].S != "") U.L(a, "so-dich", m["goal"].S);
            // Chữ hiện dần theo cụm bốn từ, chừa sẵn chỗ để dòng không nhảy
            var chu = m["diary"]["text"].S; var l = U.L(b, "so-chu serif", ""); var ky = U.L(b, "so-ky serif nghieng", "— " + m["diary"]["writer"].S); var tu = chu.Split(' '); int cum = 0; void VeChu() { int n = Mathf.Min(tu.Length, cum * 4); l.text = string.Join(" ", tu.Take(n)) + "<alpha=#00> " + string.Join(" ", tu.Skip(n)); }
            VeChu(); l.schedule.Execute(() => { cum++; VeChu(); }).Every(220).Until(() => cum * 4 >= tu.Length); s.RegisterCallback<ClickEvent>(_ => { cum = tu.Length; VeChu(); });
            U.Nut(b, "nut lora so-nut", man == "intro" ? "Mở Sổ" : "Lật trang", () => { am.Sfx("paper"); td.daDocNhatKy.Add(man); Luu(); SangMan(); });
        }

        void MoChonViec(List<string> ds)
        {
            if (sanKhau.Dang != San.SaBan) { sanKhau.Mo(San.SaBan, td.man); Nen(null); sanKhau.MoLaBan(false); sanKhau.LamMoiSaBan(null, false); } else { Nen(null); sanKhau.LamMoiSaBan(null); }
            lopTrang.Clear(); chonMan = td.man; var b = U.O(lopTrang, "bang bang-duoi chon-viec"); U.Vao(b, "duoi"); U.L(b, "tua lora", "Bạn muốn làm việc nào trước?"); var h = U.O(b, "hang chia");
            foreach (var id in ds) { var d = ND.HoatDong(id); var o = U.O(h, "viec-o"); U.L(o, "nho son b", $"{d["key"].S} · khoảng {d["minutes"].S} phút"); U.L(o, "viec-o-ten lora", d["title"].S); U.L(o, "nho", d["does"].S); o.RegisterCallback<ClickEvent>(_ => { am.Sfx("click"); chonMan = null; VaoViec(id); }); }
            var loi = ND.G["narration"]["BEATS"]["pick"][td.man]; Hen(.5f, () => { if (chonMan == td.man) Thoai.Noi(ND.CacCau(loi)); });
        }

        // ---------- Cuối màn ----------
        void MoCuoiMan(string man)
        {
            var m = ND.Man(man); sanKhau.Mo(San.Ban, man); Nen(man == "ch1" ? "boi-canh/luu-tru-son-dau" : NenMan(man)); am.Sfx("rise", .7f); var t = Trang("cuoi-man"); var b = U.O(t, "to-lon"); U.Vao(b, "duoi"); var kn = ND.G["progression"]["KEY_NUMBERS"]; var soMoi = m["numbers"].Select(n => kn.First(k => k["id"].S == n.S)).ToList();
            U.L(b, "so-nho lora giua-chu", man == "ch1" ? "SỔ HẢI TRÌNH · TRANG 01" : m["page"].Co ? $"Trang {m["page"].I} của Sổ Hải Trình sáng lên" : m["title"].S); U.L(b, "so-ten lora giua-chu", m["title"].S);
            if (soMoi.Count > 0) { var h = U.O(b, "hang giua"); foreach (var n in soMoi) { var o = U.O(h, "so-lon-o"); U.L(o, "so-lon lora", n["value"].S); U.L(o, "nho giua-chu", n["label"].S != "" ? n["label"].S : n["meaning"].S); } }
            if (m["badge"].S != "") U.L(b, "huy-hieu lora", "✦ Huy hiệu: " + ND.G["progression"]["BADGES"][m["badge"].S].S); var the = td.the.Where(i => ND.The(i)["chapter"].S == man).ToList();
            if (the.Count > 0) { U.L(b, "b giua-chu", "Thẻ Di Sản đã mở"); foreach (var i in the) U.L(b, "nho giua-chu", $"{i:00}  {ND.The(i)["title"].S}"); }
            U.Nut(b, "nut lora giua-nut", "Lật sang trang tiếp", () => { am.Sfx("paper"); td.man = ND.ManKe(man); Luu(); SangMan(); });
        }

        void MoTuongNiem(string id)
        {
            var c = ND.G["memorials"]["MEMORIALS"].First(x => x["activityId"].S == id); am.Nen(null); var t = Trang("tuong-niem"); U.Vao(t, "truoc-cham"); void Ra(bool bo) { td.XongTuyChon(id, c["item"].S, bo); Luu(); SangMan(); }
            U.L(t, "niem-ngay lora", c["date"].S); U.L(t, "niem-ten lora", c["title"].S); foreach (var d in c["text"].LaDay ? c["text"].Select(x => x.S) : c["text"].S.Split('\n')) U.L(t, "niem-chu serif", d);
            U.Nut(t, "nut nut-sang", "Tiếp tục hải trình", () => Ra(false)); U.Nut(t, "nut-chu niem-bo", "Bỏ qua", () => Ra(true));
        }

        // ---------- Kết game ----------
        void MoKetGame()
        {
            sanKhau.Mo(San.Ban, "outro"); Nen(NenMan("outro")); var t = Trang("cuoi-man"); var b = U.O(t, "to-lon"); U.Vao(b, "duoi"); U.L(b, "so-ten lora giua-chu", "Hải trình đã được viết tiếp"); U.L(b, "giua-chu", "Cảm ơn bạn đã cùng gia tộc giữ gìn Sổ Hải Trình.");
            if (choi) { nk.Ghi("session_end", null, NhatKy.ThongTinMay(td, "finished")); choi = false; } var tt = U.L(b, "giua-chu nho", "");
            if (PhienChoi.ThucNghiem)
            {
                tt.text = "Đang lưu kết quả…"; StartCoroutine(nk.Gui(xong => tt.text = xong ? "<b>Đã lưu xong.</b> Mời bạn chuyển sang làm phiếu khảo sát sau trải nghiệm." : nk.DaNoi ? $"Chưa gửi được {nk.ConLai} dòng log (mất mạng?). Hãy báo người điều phối; dữ liệu vẫn lưu trong máy." : "Bản chạy thử chưa nối Supabase: log chỉ nằm trong máy.")); return;
            }
            StartCoroutine(nk.Gui()); var h = U.O(b, "hang giua xuong"); U.Nut(h, "nut", "Kho Tư Liệu Thật", MoKhoTuLieu); U.Nut(h, "nut", "Góc Giám Định Sử Học", () => { nk.Ghi("optional_opened", null, "{\"item\":\"appraisal\"}"); GiamDinh(0, 0); }); U.Nut(h, "nut nut-nhe", "Về màn hình đầu", MoTieuDe);
        }
        void MoKhoTuLieu()
        {
            nk.Ghi("optional_opened", null, "{\"item\":\"archive\"}"); var b = U.O(Trang("cuoi-man"), "to-lon"); U.L(b, "tua lora", "Kho Tư Liệu Thật"); U.L(b, "nho", ND.Chu["outro"]["archive"].S); var c = new ScrollView(); c.AddToClassList("cuon"); b.Add(c);
            foreach (var x in ND.G["outro"]["ARCHIVE"]) { var o = U.O(c, "dong-tu-lieu"); U.L(o, "b", x["title"].S); U.L(o, "nho", $"{x["kind"].S} · {x["year"].S}"); } U.Nut(b, "nut giua-nut", "Đóng", MoKetGame);
        }
        void GiamDinh(int i, int dung)
        {
            var ds = ND.G["outro"]["APPRAISAL"]; var b = U.O(Trang("cuoi-man"), "to-lon"); U.L(b, "tua lora", "Góc Giám Định Sử Học"); if (i >= ds.Count) { U.L(b, "giua-chu b", $"Bạn phân biệt đúng {dung}/{ds.Count} thẻ."); U.Nut(b, "nut giua-nut", "Đóng", MoKetGame); return; }
            var x = ds[i]; U.L(b, "nho giua-chu", $"{i + 1}/{ds.Count}"); U.L(U.O(b, "the-giam-dinh"), "serif giua-chu", x["text"].S); var h = U.O(b, "hang giua xuong");
            void Tra(bool that) { bool ok = that == x["fact"].B; am.Sfx(ok ? "ok" : "bad"); h.Clear(); U.L(b, "giua-chu", $"<b>{(ok ? "✓ Chính xác." : "✗ Chưa đúng.")}</b> {(x["fact"].B ? "Sự thật lịch sử" : "Chi tiết hư cấu")}: {x["why"].S}"); U.Nut(b, "nut giua-nut", "Thẻ tiếp", () => GiamDinh(i + 1, dung + (ok ? 1 : 0))); }
            U.Nut(h, "nut nut-nhe", "← Hư cấu", () => Tra(false)); U.Nut(h, "nut", "Sự thật →", () => Tra(true));
        }
    }
}
