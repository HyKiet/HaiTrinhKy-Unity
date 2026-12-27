using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Kết 1: kéo thanh thời gian từ thế kỷ XVII tới 2026, công trình lần lượt mọc lên</summary>
    public class ThanhThoiGian : HoatDong
    {
        static J D => ND.G["outro"]; Slider s; Label nam; int cu; const float MoiMoc = 100;
        /// <summary>Các mốc nằm cách đều trên thanh, dù khoảng năm giữa chúng dài ngắn khác nhau: vị trí trên thanh đổi ra năm</summary>
        public static int NamTai(float v) { var m = D["TIMELINE_MARKS"]; int n = m.Count - 1, i = Mathf.Clamp((int)(v / MoiMoc), 0, n - 1); return Mathf.RoundToInt(Mathf.Lerp(m[i]["year"].I, m[i + 1]["year"].I, v / MoiMoc - i)); }
        public override void Vao()
        {
            int dau = D["TIMELINE_START"].I, cuoi = D["TIMELINE_END"].I; cu = dau; sk.nam = dau; var b = Bang("bang-rong"); var tren = U.O(b, "hang gian"); nam = U.L(tren, "nam-lon lora son", dau.ToString()); var ten = U.L(tren, "tua lora", ""); s = new Slider(0, (D["TIMELINE_MARKS"].Count - 1) * MoiMoc) { value = 0, focusable = false }; s.AddToClassList("cd-keo"); s.AddToClassList("thanh-nam"); b.Add(s); var h = U.O(b, "moc-nam");
            foreach (var m in D["TIMELINE_MARKS"]) U.L(h, "nho mo giua-chu", m["year"].S); var n = U.Nut(b, "nut phai-nut", Chu["outro"]["timeline"].S, () => Xong()); n.SetEnabled(false);
            s.RegisterValueChangedCallback(v => { int y = NamTai(v.newValue); nam.text = y.ToString(); sk.nam = y; foreach (var m in D["TIMELINE_MARKS"]) if (m["year"].I > cu && m["year"].I <= y) Sfx("pop"); cu = y; int k = 0; foreach (var m in D["TIMELINE_MARKS"]) { var l = h[k++]; bool qua = m["year"].I <= y; l.EnableInClassList("mo", !qua); l.EnableInClassList("b", qua); } var c = D["TIMELINE_MARKS"].LastOrDefault(m => m["year"].I <= y); ten.text = c != null ? c["label"].S : ""; if (y >= cuoi) n.SetEnabled(true); });
        }
        public override bool GiupDuoc => true; public override void Giup() { nhoGiup = true; s.value = s.highValue; } public void Bot() { if (s.value < s.highValue) s.value = Mathf.Min(s.highValue, s.value + 80); else Xong(); }
    }
    /// <summary>Kết 2: Thẻ Căn Cước Hải Trình</summary>
    public class CanCuoc : HoatDong
    {
        public override bool DungGoiY => true; public override void Vao()
        {
            var o = Ban(); var v = U.O(o, "ve"); U.Vao(v, "duoi"); var a = U.O(v, "ve-than"); var d = U.O(a, "hang gian"); var t = U.O(d, "gian-ra"); U.L(t, "nho mo", Chu["outro"]["pass"].S.ToUpper()); U.L(t, "so-ten lora", td.DanhHieu()); U.L(t, "nho", "Hành khách: " + (PhienChoi.Ma ?? "Thực tập sinh số hóa")); U.L(d, "hang-chu lora", TienDo.Hang(td.exp)); var k = Nhom("outro", "DIARY_SPAN"); var h = U.O(a, "hang gian"); U.L(h, "tua lora", k["from"].S); U.L(h, "nho mo", "- - - - - - - -  " + k["label"].S + "  - - - - - - - -"); U.L(h, "so-ten lora", k["to"].S);
            var s = U.O(a, "hang chia"); void So(string n, string x) { var e = U.O(s, "ve-so"); U.L(e, "nho mo giua-chu", n); U.L(e, "tua lora giua-chu", x); } So("Cọc mốc", $"{(td.xong.Contains("ch1.markers") ? 10 : 0)}/10"); So("Thẻ Di Sản", $"{td.the.Count}/{Nhom("cards", "CARDS").Count}"); So("EXP", td.exp.ToString()); So("Cổng", $"{new[] { "ch1", "ch2", "ch3", "ch4" }.Count(td.manXong.Contains)}/4"); var hh = U.O(a, "hang boc"); foreach (var b in td.huyHieu) U.L(hh, "huy-nho nho b", Nhom("progression", "BADGES")[b].S);
            var c = U.O(v, "ve-cuong"); U.L(c, "nho mo giua-chu", "MÃ HẢI TRÌNH"); foreach (var n in Nhom("progression", "KEY_NUMBERS")) U.L(c, "ve-ma b giua-chu", n["value"].S); var m = U.O(c, "hang giua ve-vach"); for (int i = 0; i < 28; i++) U.O(m, "").style.width = i * 7 % 3 == 0 ? 4 : 1; foreach (var x in m.Children()) { x.style.backgroundColor = Web.Mau("#302C32"); x.style.marginRight = 3; } U.Nut(o, "nut giua-nut", "Nhận thẻ · Viết lời cam kết", Bot);
        }
        public void Bot() { Sfx("stamp"); Xong(); }
    }
    /// <summary>Kết 3: lời cam kết riêng tư. Không đưa vào nhật ký; buổi thực nghiệm không lưu.</summary>
    public class CamKet : HoatDong
    {
        static J D => ND.G["pledge"]; public override bool DungGoiY => true; public override void Vao()
        {
            int toiDa = D["PLEDGE_MAX"].I; var b = U.O(Ban(), "to-lon"); U.L(b, "tua lora", "Trang cuối Sổ Hải Trình"); if (ND.LoiDan(def) is { } c) U.L(b, "serif", c.chu); var f = new TextField { multiline = true, maxLength = toiDa }; f.AddToClassList("o-nhap"); f.AddToClassList("o-cam-ket"); b.Add(f); var dem = U.L(b, "nho phai-chu", $"0/{toiDa}"); f.RegisterValueChangedCallback(v => dem.text = $"{v.newValue.Length}/{toiDa}");
            U.L(b, "nho", (PhienChoi.ThucNghiem ? "Lời cam kết chỉ để bạn tự viết cho mình, game không lưu lại." : "Lời cam kết được lưu riêng tư trên máy này.") + " Đừng ghi tên hay thông tin cá nhân."); var h = U.O(b, "hang phai-nut"); U.Nut(h, "nut nut-nhe", "Bỏ qua", () => Xong());
            U.Nut(h, "nut", "Đóng dấu cam kết", () => { Sfx("stamp"); if (!PhienChoi.ThucNghiem) { PlayerPrefs.SetString("cam-ket", f.value.Trim()); PlayerPrefs.Save(); } Xong(); });
        }
        public void Bot() => Xong();
    }
}
