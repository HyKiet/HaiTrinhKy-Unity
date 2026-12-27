using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Khung thoại có chân dung ở cạnh dưới: chữ chạy dần, có giọng đọc, nhấp hoặc phím Cách để sang câu.</summary>
    public class HopThoai
    {
        const float ChuMoiGiay = 45;
        readonly Game g; readonly VisualElement lop; List<Cau> hang = new(); int i; Action xong; Label chu; float luc; int hien; VisualElement hop;
        public HopThoai(Game g, VisualElement lop) { this.g = g; this.lop = lop; }
        public bool Dang => i < hang.Count;
        public Cau Hien => hang[i];

        /// <summary>Thay lời đang nói bằng các câu mới; xong chạy khi nói hết hoặc bị bỏ qua</summary>
        public void Noi(IEnumerable<Cau> cau, Action xong = null)
        {
            hang = cau.Where(c => c.chu.Trim() != "").ToList(); i = 0; this.xong = xong; if (hang.Count == 0) { Dong(); return; } Ve();
        }
        public void Noi(Cau c, Action xong = null) => Noi(new[] { c }, xong);
        public void Tiep()
        {
            if (!Dang) return; if (hien < hang[i].chu.Length) { luc = -999; return; }
            g.am.Sfx("paper", .35f); if (++i >= hang.Count) Dong(); else Ve();
        }
        public void BoQua() { if (Dang) Dong(); }
        /// <summary>Đóng khung mà không chạy tiếp việc phía sau (đổi hoạt động)</summary>
        public void Xoa() { hang = new(); i = 0; xong = null; lop.Clear(); hop = null; g.am.StopVoice(); }
        void Dong() { var x = xong; Xoa(); x?.Invoke(); }

        void Ve()
        {
            lop.Clear(); var c = hang[i]; var n = ND.Nguoi(c.nguoi); bool ke = c.nguoi == "narrator", phai = n["right"].B || g.Hd?.id == "intro.flashlight" && c.nguoi == "intern";
            hop = Tao(lop, g.TenNguoi(c.nguoi), g.AnhMat(c.nguoi, c.ve), phai, phai != (c.nguoi == "phanBien"),
                Tiep, out chu, BoQua, i, hang.Count);
            if (i == 0) U.Vao(hop, "duoi");
            chu.EnableInClassList("nghieng", ke);
            hien = 0; luc = Time.unscaledTime;
            g.am.Voice(ND.KhoaGiong(c, g.td.avatar));
            Khung();
        }

        // Hai luồng thoại dùng cùng bố cục, quản lý giọng đọc và tiến độ riêng.
        internal static VisualElement Tao(VisualElement lop, string ten, Texture2D anh,
            bool phai, bool lat, Action tiep, out Label chu, Action boQua = null, int index = 0, int count = 0)
        {
            var hop = U.O(lop, phai ? "thoai thoai-phai" : "thoai");
            hop.RegisterCallback<ClickEvent>(_ => tiep());
            chu = U.L(hop, "thoai-chu lora", "");
            var duoi = U.O(hop, "thoai-duoi");
            if (boQua != null) U.Nut(duoi, "gach", "Bỏ qua", null).RegisterCallback<ClickEvent>(e => { e.StopPropagation(); boQua(); });
            U.O(duoi, "thoai-gach");
            if (count > 1) U.L(duoi, "nho", $"{index + 1}/{count}");
            U.L(duoi, "thoai-tiep b", count == index + 1 ? "Đóng  ▸" : "Tiếp  ▸");
            U.L(duoi, "thoai-phim", "Space");
            var mat = U.Anh(hop, "thoai-mat", anh);
            if (lat) mat.style.scale = new Scale(new Vector2(-1, 1));
            U.L(hop, "thoai-ten lora", ten);
            return hop;
        }

        internal static string HienChu(string text, int n) =>
            n >= text.Length ? text : text[..n] + "<alpha=#00>" + text[n..];

        public void Khung()
        {
            if (!Dang) return; var s = hang[i].chu; int n = Mathf.Min(s.Length, (int)((Time.unscaledTime - luc) * ChuMoiGiay)); if (n == hien && chu.text != "") return;
            // Phần chưa hiện vẫn chiếm chỗ (trong suốt) để khung không giật khi chữ xuống dòng
            hien = n; chu.text = HienChu(s, n);
        }
    }
}
