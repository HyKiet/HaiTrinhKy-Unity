using System;
using System.Collections;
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
        /// <summary>Màn hình đầu: ghe bầu lúc rạng đông là cảnh 3D thật, chữ và thực đơn xếp bên trái</summary>
        void MoTieuDe()
        {
            lopHud.parent.RemoveFromClassList("tram-48860");
            choi = false; am.Nen("nen_archive"); sanKhau.Mo(San.Ban, "intro", "tieuDe"); var t = Trang("tieu-de"); U.O(t, "tieu-toi").style.backgroundImage = new StyleBackground(LoangTrai); var c = ND.G["title"]["TITLE"]; var cot = U.O(t, "tieu-cot"); U.Vao(cot, "ngang-trai");
            U.L(cot, "tieu-phu b", c["subtitle"].S.ToUpper()); U.L(cot, "tieu-ten lora", c["name"].S); var g = U.O(cot, "tieu-gach"); g.generateVisualContent += VeSong; U.L(cot, "tieu-loi serif", c["blurb"].S); MenuChinh(U.O(cot, "tieu-giua"));
            // Ba con số của Sổ: dấu hỏi cho tới khi người chơi tự tìm ra
            var so3 = U.O(t, "tieu-so3"); foreach (var n in ND.G["progression"]["KEY_NUMBERS"]) { bool mo = td.soKhoa.Contains(n["id"].S); var o = U.O(so3, "tieu-so" + (mo ? " tieu-so-mo" : "")); o.generateVisualContent += VanhSo; U.L(o, "lora", mo ? n["value"].S : "?"); } U.Vao(so3, "ngang", 250);
            U.L(t, "tieu-tin", string.Join("   ·   ", CacTin(PhienChoi.DungSau)) + "\n" + c["honesty"].S);
        }
        /// <summary>Dòng tin cuối màn hình đầu. Bản chơi thử chưa đủ sáu màn thì nói rõ có tới đâu, không ghi thời lượng của cả game (góp ý E6).</summary>
        public static IEnumerable<string> CacTin(string dungSau) { var tin = ND.G["title"]["TITLE"]["facts"].Select(x => x.S); return dungSau != null && ND.G["banThu"]["dai"][dungSau].S is { Length: > 0 } dai ? tin.Skip(1).Prepend(dai) : tin; }
        // Vạch chia trên ba ô số lấy theo vành la bàn. Chỉ vẽ lại khi ô đổi.
        static void VanhSo(MeshGenerationContext ctx)
        {
            var box = ctx.visualElement.contentRect;
            var r = Mathf.Min(box.width, box.height) * .5f - 2;
            if (r < 10) return;
            var p = ctx.painter2D;
            p.strokeColor = Web.Mau("#edca8e", .9f);
            p.lineWidth = 1.6f;
            p.BeginPath();
            for (int j = 0; j < 32; j++)
            {
                float a = j * Mathf.PI / 16;
                var d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                p.MoveTo(box.center + d * r);
                p.LineTo(box.center + d * (r - (j % 4 == 0 ? 6 : 2.5f)));
            }
            p.Stroke();
        }
        static Texture2D loangTrai;
        /// <summary>Dải tối nhạt dần từ trái sang phải, để chữ sáng đọc rõ trên cảnh 3D</summary>
        static Texture2D LoangTrai { get { if (loangTrai) return loangTrai; loangTrai = new Texture2D(64, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int i = 0; i < 64; i++) { float k = Mathf.SmoothStep(1, 0, i / 63f); loangTrai.SetPixel(i, 0, new Color(.035f, .10f, .16f, .84f * k)); } loangTrai.Apply(); return loangTrai; } }
        static void VeSong(MeshGenerationContext m) { var p = m.painter2D; p.strokeColor = Web.Mau("#f2b45a"); p.lineWidth = 4; p.lineCap = LineCap.Round; p.BeginPath(); p.MoveTo(new(2, 8)); for (int i = 0; i < 6; i++) p.QuadraticCurveTo(new(2 + i * 36 + 18, i % 2 == 0 ? -2 : 18), new(2 + (i + 1) * 36, 8)); p.Stroke(); }
        void MenuChinh(VisualElement o)
        {
            o.Clear(); var c = ND.G["title"]["TITLE"]; bool do_ = td.daDocNhatKy.Count > 0; void Muc(string chu, Action a) { var n = U.Nut(o, "tieu-muc lora", chu, a); n.RegisterCallback<PointerEnterEvent>(_ => am.Sfx("paper", .12f)); }
            if (PhienChoi.ThucNghiem) U.L(o, "tieu-the", $"<b>Mã người chơi: {PhienChoi.Ma}</b>\n{c["experiment"].S}");
            var chinh = U.Nut(o, "nut nut-lon tieu-chinh", do_ ? "" : "Bắt đầu", () => { am.Sfx("click"); if (do_) VaoTuTieuDe(); else HoSo(); }); if (do_) U.L(chinh, "giua-chu", "Chơi tiếp"); if (do_) U.L(chinh, "tieu-dang-do", $"{ND.Man(td.man)["title"].S} · {td.exp} EXP");
            if (do_ && !PhienChoi.ThucNghiem) Muc("Chơi lại từ đầu", () => HoiXoa(o)); if (!PhienChoi.ThucNghiem && PhienChoi.DungSau == null) Muc("Nhập mã người chơi", () => NhapMa(o)); Muc("Cài đặt", () => MoSo(0, true)); Muc("Thoát", Application.Quit);
        }
        /// <summary>Hồ sơ: nhân vật đứng trong Phòng Lưu trữ, thẻ đeo của thực tập sinh ở bên phải</summary>
        void HoSo()
        {
            sanKhau.Mo(San.Ban, "intro", "hoSo"); am.Sfx("paper"); var t = Trang("ho-so"); var c = ND.G["title"]["TITLE"]; var d = ND.G["hoSo"]; var cot = U.O(t, "hs-cot"); U.Vao(cot, "ngang");
            var day = U.O(cot, "hs-day"); day.generateVisualContent += VeDayDeo; var the = U.O(cot, "hs-the"); U.L(U.O(the, "hs-dau"), "lora", d["noi"].S.ToUpper()); var h = U.O(the, "hs-than");
            var anhThe = U.O(h, "hs-anh"); U.Anh(anhThe, "hs-mat", AnhMat("intern", "calm")); var chu = U.O(h, "gian-ra"); void Dong(string nhan, string gt, string lop = "") { U.L(chu, "hs-nhan b", nhan); U.L(chu, ("hs-gia-tri " + lop).Trim(), gt); }
            Dong(d["vai"].S, ND.Man("intro")["role"].S, "lora hs-to"); Dong(d["nam"].S, ND.Man("intro")["years"].S); Dong(d["ma"].S, PhienChoi.ThucNghiem ? PhienChoi.Ma : d["maChung"].S);
            U.L(the, "hs-viec", $"<b>{d["viec"].S}</b>  {ND.Man("intro")["goal"].S}"); U.O(the, "hs-vach").generateVisualContent += VeMaVach;
            if (!PhienChoi.ThucNghiem) Danh(cot, c["relaxed"].S, () => td.thuTha, v => td.thuTha = v); var n = U.O(cot, "hang xuong"); U.Nut(n, "nut nut-lon lora", d["vao"].S, () => { if (dangVao == null) CatTrang(() => { Luu(); VaoGame(); }); }); U.Nut(n, "nut-chu", "Quay lại", MoTieuDe);
        }
        static void VeDayDeo(MeshGenerationContext m) { var p = m.painter2D; var r = m.visualElement.contentRect; float x = r.center.x; foreach (int s in new[] { -1, 1 }) { p.strokeColor = Web.Mau(s < 0 ? "#8d2a1e" : "#b23a2b"); p.lineWidth = 26; p.BeginPath(); p.MoveTo(new(x + s * 92, -20)); p.LineTo(new(x, r.height - 26)); p.Stroke(); } p.fillColor = Web.Mau("#d9b36a"); p.BeginPath(); p.Arc(new(x, r.height - 16), 17, 0, 360); p.Fill(); p.fillColor = Web.Mau("#5a4322"); p.BeginPath(); p.Arc(new(x, r.height - 16), 8, 0, 360); p.Fill(); }
        static void VeMaVach(MeshGenerationContext m) { var p = m.painter2D; var r = m.visualElement.contentRect; p.strokeColor = Web.Mau("#2b221c"); float x = 0; var rng = new System.Random(48860); while (x < r.width - 6) { float w = 2 + rng.Next(3); p.lineWidth = w; p.BeginPath(); p.MoveTo(new(x + w / 2, 0)); p.LineTo(new(x + w / 2, r.height)); p.Stroke(); x += w + 3 + rng.Next(4); } }
        void NhapMa(VisualElement o)
        {
            o.Clear(); var c = ND.G["title"]["TITLE"]; U.L(o, "tieu-tua lora", "Mã người chơi"); var f = new TextField { maxLength = 32 }; f.AddToClassList("o-nhap"); o.Add(f); U.L(o, "tieu-that", c["codeHelp"].S); var loi = U.L(o, "tieu-loi-nhap b", ""); f.schedule.Execute(() => f.Focus()).StartingIn(50);
            void Vao() { var ma = PhienChoi.ChuanHoa(f.value); if (ma == null) { loi.text = "✗ Mã chưa đúng dạng. " + c["codeHelp"].S; return; } DoiNguoi(ma); MoTieuDe(); }
            f.RegisterCallback<KeyDownEvent>(e => { if (e.keyCode is KeyCode.Return or KeyCode.KeypadEnter) Vao(); }, TrickleDown.TrickleDown); var d = U.O(o, "hang xuong"); U.Nut(d, "nut nut-lon lora", "Vào", Vao); U.Nut(d, "nut-chu", "Quay lại", () => MenuChinh(o));
        }
        void HoiXoa(VisualElement o)
        {
            o.Clear(); U.L(o, "tieu-the b", "Xóa tiến độ trên máy này và bắt đầu lại từ Màn mở đầu?"); var d = U.O(o, "hang xuong"); U.Nut(d, "nut", "Xóa và bắt đầu lại", () => { PhienChoi.Xoa(); DoiNguoi(null); MoTieuDe(); }); U.Nut(d, "nut-chu", "Thôi", () => MenuChinh(o));
        }
        /// <summary>Ô đánh dấu có chữ dài</summary>
        static void Danh(VisualElement cha, string chu, Func<bool> doc, Action<bool> ghi) { var h = U.O(cha, "danh"); var o = U.L(h, "danh-o b", doc() ? "✓" : ""); U.L(h, "danh-chu", chu); h.RegisterCallback<ClickEvent>(_ => { ghi(!doc()); o.text = doc() ? "✓" : ""; }); }
        /// <summary>Chơi tiếp từ màn hình đầu: con sóng ngoài biển ập vào, rút đi thì đã ở chỗ đang chơi dở. Không có trang chờ.</summary>
        void VaoTuTieuDe()
        {
            if (dangVao != null) return; am.Sfx("wave", .5f); dangVao = StartCoroutine(Co());
            IEnumerator Co() { yield return song.Dang(); dangVao = null; Luu(); VaoGame(); }
        }

        // ---------- Trang nhật ký đầu màn ----------
        void MoNhatKy(string man) { sanKhau.Mo(San.Ban, man, NenMan(man)); TrangNhatKy(man); }
        void TrangNhatKy(string man)
        {
            var m = ND.Man(man); var t = Trang("nhat-ky"); var s = U.SoMo(t, true); s.style.backgroundImage = new StyleBackground(Anh("so/trang-doi")); U.Vao(s, "duoi"); am.Sfx("paper"); var a = U.O(s, "so-trai"); var b = U.O(s, "so-phai");
            U.L(a, "so-nho lora", "Sổ Hải Trình · " + (man == "intro" ? "Bìa sổ" : m["page"].Co ? "Trang " + m["page"].I : "Trang cuối")); U.L(a, "so-ten lora", m["title"].S); U.L(a, "so-nho", m["years"].S); var h = U.O(a, "hang xuong");
            foreach (var n in ND.G["progression"]["KEY_NUMBERS"]) U.L(h, "so-so b", td.soKhoa.Contains(n["id"].S) ? n["value"].S : "?"); if (m["goal"].S != "") U.L(a, "so-dich", m["goal"].S);
            // Chữ hiện dần theo cụm bốn từ, chừa sẵn chỗ để dòng không nhảy
            var chu = m["diary"]["text"].S; var l = U.L(b, "so-chu serif", ""); var ky = U.L(b, "so-ky serif nghieng", "— " + m["diary"]["writer"].S); var tu = chu.Split(' '); int cum = 0; void VeChu() { int n = Mathf.Min(tu.Length, cum * 4); l.text = string.Join(" ", tu.Take(n)) + "<alpha=#00> " + string.Join(" ", tu.Skip(n)); }
            VeChu(); l.schedule.Execute(() => { cum++; VeChu(); }).Every(220).Until(() => cum * 4 >= tu.Length); s.RegisterCallback<ClickEvent>(_ => { cum = tu.Length; VeChu(); });
            U.Nut(b, "nut lora so-nut", man == "intro" ? "Mở Sổ" : "Lật trang", () => CatTrang(() => { td.daDocNhatKy.Add(man); Luu(); SangMan(); }));
        }

        void MoChonViec(List<string> ds)
        {
            if (sanKhau.Dang != San.SaBan) { sanKhau.Mo(San.SaBan, td.man); sanKhau.MoLaBan(false); sanKhau.LamMoiSaBan(null, false); } else sanKhau.LamMoiSaBan(null);
            // Nghe nhân vật nói xong rồi bảng chọn mới hiện, để hai thứ không đè nhau
            lopTrang.Clear(); chonMan = td.man; var man = td.man; Hen(.5f, () => Thoai.Noi(ND.CacCau(ND.G["narration"]["BEATS"]["pick"][man]), () => BangChonViec(ds)));
        }
        void BangChonViec(List<string> ds)
        {
            var b = U.O(lopTrang, "bang bang-duoi chon-viec"); U.Vao(b, "duoi"); U.L(b, "tua lora giua-chu", "Bạn muốn làm việc nào trước?"); var h = U.O(b, "hang chia");
            foreach (var id in ds) { var d = ND.HoatDong(id); var o = U.O(h, "viec-o"); U.L(o, "nho son b", $"Khoảng {d["minutes"].S} phút"); U.L(o, "viec-o-ten lora", d["title"].S); U.L(o, "nho", d["does"].S); o.RegisterCallback<ClickEvent>(_ => { am.Sfx("click"); chonMan = null; VaoViec(id); }); }
        }

        // ---------- Cuối màn ----------
        void MoCuoiMan(string man)
        {
            var m = ND.Man(man); sanKhau.Mo(San.Ban, man, man == "intro" ? "phongToi" : man is "ch1" or "ch2" ? "phong" : NenMan(man)); am.Sfx("rise", .7f); var t = Trang("cuoi-man"); var b = U.O(t, "to-lon"); U.Vao(b, "duoi"); var kn = ND.G["progression"]["KEY_NUMBERS"]; var soMoi = m["numbers"].Select(n => kn.First(k => k["id"].S == n.S)).ToList();
            U.L(b, "so-nho lora giua-chu", man == "ch1" ? "SỔ HẢI TRÌNH · TRANG 01" : m["page"].Co ? $"Trang {m["page"].I} của Sổ Hải Trình sáng lên" : m["title"].S); U.L(b, "so-ten lora giua-chu", m["title"].S);
            if (soMoi.Count > 0) { var h = U.O(b, "hang giua"); foreach (var n in soMoi) { var o = U.O(h, "so-lon-o"); U.L(o, "so-lon lora", n["value"].S); U.L(o, "nho giua-chu", n["label"].S != "" ? n["label"].S : n["meaning"].S); } }
            if (m["badge"].S != "") U.L(b, "huy-hieu lora", "✦ Huy hiệu: " + ND.G["progression"]["BADGES"][m["badge"].S].S); var the = td.the.Where(i => ND.The(i)["chapter"].S == man).ToList();
            if (the.Count > 0) { U.L(b, "b giua-chu", "Thẻ Di Sản đã mở"); foreach (var i in the) U.L(b, "nho giua-chu", $"{i:00}  {ND.The(i)["title"].S}"); }
            if (man == PhienChoi.DungSau) { var x = ND.G["banThu"]; U.L(b, "tua lora giua-chu", x["tua"].S); U.L(b, "giua-chu", x["loi"].S); U.Nut(b, "nut lora giua-nut", x["nut"].S, () => CatTrang(MoTieuDe)); return; }
            // Lưu được rồi mới nói là đã lưu. Bấm nghỉ thì lật sẵn sang trang sau, để lần tới Chơi tiếp là vào thẳng chương kế.
            if (Luu()) U.L(b, "nho giua-chu luu-roi", ND.G["luuRoi"].S); void Lat() { td.man = ND.ManKe(man); Luu(); }
            var hai = U.O(b, "hang giua hai-nut"); U.Nut(hai, "nut nut-nhe", "Nghỉ, về màn hình đầu", () => CatTrang(() => { Lat(); VeTieuDe(); })); U.Nut(hai, "nut lora", "Lật sang trang tiếp", () => CatTrang(() => { Lat(); SangMan(); }));
        }

        /// <summary>Trang tưởng niệm: đứng yên, lúc nào cũng bỏ qua được, không điểm, không thẻ, không huy hiệu, không âm báo; nhạc nền chuyển dần sang bản lặng (thẩm định sử mục 5)</summary>
        void MoTuongNiem(string id)
        {
            var c = ND.G["memorials"]["MEMORIALS"].First(x => x["activityId"].S == id); am.Nen("nen_archive"); var t = Trang("tuong-niem"); U.Vao(t, "truoc-cham"); void Ra(bool bo) { if (manChuyen3 != null) return; td.XongTuyChon(id, c["item"].S, bo); Luu(); if (td.man == "ch3") SangSau3(); else SangMan(); }
            U.L(t, "niem-ngay lora", c["date"].S); U.L(t, "niem-ten lora", c["title"].S); if (c["nhom"].S != "") { U.L(t, "niem-ngay lora", c["quanDao"].S); BanDoSang.Tinh(t, c["nhom"].S, c["dao"].S).AddToClassList("niem-ban-do"); } foreach (var d in c["text"].LaDay ? c["text"].Select(x => x.S) : c["text"].S.Split('\n')) U.L(t, "niem-chu serif", d);
            U.Nut(t, "nut nut-sang", "Tiếp tục hải trình", () => Ra(false)); U.Nut(t, "nut-chu niem-bo", "Bỏ qua", () => Ra(true));
        }

        // ---------- Kết game ----------
        void MoKetGame()
        {
            sanKhau.Mo(San.Ban, "outro", NenMan("outro")); var t = Trang("cuoi-man"); var b = U.O(t, "to-lon"); U.Vao(b, "duoi"); U.L(b, "so-ten lora giua-chu", "Hải trình đã được viết tiếp"); U.L(b, "giua-chu", "Cảm ơn bạn đã cùng gia tộc giữ gìn Sổ Hải Trình.");
            if (choi) { nk.Ghi("session_end", null, NhatKy.ThongTinMay(td, "finished")); choi = false; } var tt = U.L(b, "giua-chu nho", "");
            if (PhienChoi.ThucNghiem)
            {
                tt.text = "Đang lưu kết quả…"; GuiVaBao(tt); return;
            }
            PhienMay.Gui(); var h = U.O(b, "hang giua xuong"); U.Nut(h, "nut", "Kho Tư Liệu Thật", MoKhoTuLieu); U.Nut(h, "nut", "Góc Giám Định Sử Học", () => { nk.Ghi("optional_opened", null, "{\"item\":\"appraisal\"}"); GiamDinh(0, 0); }); U.Nut(h, "nut nut-nhe", "Về màn hình đầu", MoTieuDe);
        }
        void GuiVaBao(Label tt) => PhienMay.Gui(xong => tt.text = xong ? "<b>Đã lưu xong.</b> Mời bạn chuyển sang làm phiếu khảo sát sau trải nghiệm." : nk.DaNoi ? $"Chưa gửi được {nk.ConLai} dòng log (mất mạng?). Hãy báo người điều phối; dữ liệu vẫn lưu trong máy." : "Bản chạy thử chưa nối Supabase: log chỉ nằm trong máy.");
        /// <summary>Trang cảm ơn khi hết giờ thực nghiệm. Mở lại game bằng mã này vẫn vào đây.</summary>
        void TrangHetGio()
        {
            lopHud.parent.RemoveFromClassList("tram-48860"); am.Nen("nen_archive"); sanKhau.Mo(San.Ban, "intro", "tieuDe"); var x = ND.G["hetGio"]; var b = U.O(Trang("cuoi-man"), "to-lon"); U.Vao(b, "duoi"); U.L(b, "so-ten lora giua-chu", x["tua"].S); U.L(b, "giua-chu", x["loi"].S);
            var tt = U.L(b, "giua-chu nho", x["dangGui"].S); GuiVaBao(tt); U.Nut(b, "nut giua-nut", x["thoat"].S, Application.Quit);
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
