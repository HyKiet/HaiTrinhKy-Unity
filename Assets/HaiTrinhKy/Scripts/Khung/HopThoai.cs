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
            hop = U.O(lop, "thoai" + (phai ? " thoai-phai" : "")); hop.RegisterCallback<ClickEvent>(_ => Tiep()); if (i == 0) U.Vao(hop, "duoi");
            U.L(U.O(hop, "hang"), "thoai-vai", n["title"].S + (n["fictional"].B ? " · nhân vật hư cấu" : "")); chu = U.L(hop, "thoai-chu lora" + (ke ? " nghieng" : ""), ""); hien = 0; luc = Time.unscaledTime; g.am.Voice(ND.KhoaGiong(c, g.td.avatar));
            var duoi = U.O(hop, "thoai-duoi"); U.Nut(duoi, "gach", "Bỏ qua", null).RegisterCallback<ClickEvent>(e => { e.StopPropagation(); BoQua(); }); U.O(duoi, "thoai-gach"); if (hang.Count > 1) U.L(duoi, "nho", $"{i + 1}/{hang.Count}"); U.L(duoi, "thoai-tiep b", (i + 1 < hang.Count ? "Tiếp" : "Đóng") + "  ▸"); U.L(duoi, "thoai-phim", "Space");
            // Tranh sơn dầu và cuốn sổ nằm trong khung tròn; tranh bán thân đứng trên mép hộp. Phản biện vẽ sẵn mặt nhìn sang trái.
            bool tron = ke || c.nguoi is "intern" or "caiThuyen"; var mat = U.Anh(hop, "thoai-mat" + (tron ? " thoai-tron" : ""), g.AnhMat(c.nguoi, c.ve)); if (phai != (c.nguoi == "phanBien")) mat.style.scale = new Scale(new Vector2(-1, 1)); U.L(hop, "thoai-ten lora", n["name"].S); Khung();
        }
        public void Khung()
        {
            if (!Dang) return; var s = hang[i].chu; int n = Mathf.Min(s.Length, (int)((Time.unscaledTime - luc) * ChuMoiGiay)); if (n == hien && chu.text != "") return;
            // Phần chưa hiện vẫn chiếm chỗ (trong suốt) để khung không giật khi chữ xuống dòng
            hien = n; chu.text = s[..n] + "<alpha=#00>" + s[n..];
        }
    }
}
