using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Phim ngắn trên sa bàn: hai dải đen, từng dòng chữ, cuối cùng có thể đóng một dấu triện.</summary>
    public class PhuDe
    {
        readonly HoatDong h; readonly VisualElement o, khung; readonly IReadOnlyList<string> dong; readonly Action<int> vaoDong; readonly string trien; readonly float dai; readonly Action xong; int i = -1; float con = .7f; bool het;
        public PhuDe(HoatDong h, IReadOnlyList<string> dong, float dai, Action<int> vaoDong, string trien, Action xong)
        {
            this.h = h; this.dong = dong; this.dai = dai; this.vaoDong = vaoDong; this.trien = trien; this.xong = xong; var l = h.g.LopViec; l.Clear(); U.O(l, "den-tren").pickingMode = PickingMode.Ignore; o = U.O(l, "den-duoi"); khung = U.O(o, "phu-de"); U.L(o, "phu-de-nho", "Bấm để xem nhanh"); l.pickingMode = PickingMode.Ignore; o.RegisterCallback<ClickEvent>(_ => Nhanh());
        }
        public void Nhanh() { if (!het && i >= 0) con = 0; }
        /// <summary>Bot: tua từng dòng rồi bấm Tiếp tục</summary>
        public void Bot() { if (het) xong(); else Nhanh(); }
        public void Khung(float dt)
        {
            if (het || (con -= dt) > 0) return; con = dai;
            if (++i < dong.Count) { khung.Clear(); U.Vao(U.L(khung, "phu-de-chu serif", dong[i])); vaoDong?.Invoke(i); return; }
            het = true; if (trien != null) { h.g.am.Sfx("stamp"); U.Vao(U.L(khung, "trien trien-lon b", trien), "truoc-to"); } o.Q<Label>(null, "phu-de-nho")?.RemoveFromHierarchy();
            // Nút nằm riêng ở góc phải, hiện sau dấu triện một nhịp để kịp đọc dấu
            var l = h.g.LopViec; o.schedule.Execute(() => { if (o.panel != null) U.Vao(U.Nut(l, "nut nut-phim", "Tiếp tục", xong), "ngang"); }).StartingIn(trien != null ? 1000 : 300);
        }
    }
}
