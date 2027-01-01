using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>
    /// Bản đồ nhỏ: bờ biển nước ta và cả hai quần đảo. Người chơi kéo ghim năm (hoặc nhấp thẳng lên bản đồ) tới quần đảo mà tờ giấy nhắc tới; đúng thì quần đảo sáng lên chừng hai giây (góp ý G4).
    /// Hình lấy từ dữ liệu sa bàn (bản đồ thật), nên Hoàng Sa và Trường Sa luôn đứng đúng chỗ.
    /// </summary>
    public class BanDoSang
    {
        /// <summary>Để bản đồ sáng bao lâu sau khi ghim đúng; có đường nối tới tỉnh thì lâu hơn để kịp đọc tên tỉnh</summary>
        public float Dai => noi == null ? 2.3f : 3.6f; const float Ria = 4.31f;
        readonly VisualElement o, bien; readonly string nhom; float luc = float.MaxValue; readonly J D = ND.G["archipelago"]; readonly VisualElement ghim; readonly Label loi; readonly List<(string id, Vector2 tam, Label ten)> dam = new(); readonly Action xong; readonly Action<string> sai; readonly string chuSai, tom; readonly J noi; readonly Label tenTinh; int keo = -1; Vector2 tuKeo; bool nhoGiup;
        public bool DaGhim => luc < float.MaxValue;
        /// <summary>Hải âu chỉ chỗ: tên quần đảo đúng sáng lên</summary>
        public void Giup() { nhoGiup = true; bien.MarkDirtyRepaint(); }
        public BanDoSang(VisualElement cha, string nhom, string nam, string tua, string tom, string chuSai, J noi, Action xong, Action<string> sai)
        {
            this.nhom = nhom; this.xong = xong; this.sai = sai; this.chuSai = chuSai; this.tom = tom; this.noi = noi; o = U.O(cha, "ban-do-sang"); o.pickingMode = PickingMode.Ignore; U.L(o, "ban-do-sang-tua lora", tua).pickingMode = PickingMode.Ignore; loi = U.L(o, "ban-do-sang-loi", tom); loi.pickingMode = PickingMode.Ignore; bien = U.O(o, "ban-do-sang-bien"); bien.generateVisualContent += c => Ve(c.painter2D, bien.contentRect);
            foreach (var n in D["GROUP_LABELS"])
            {
                var dao = D["ISLANDS"].Where(x => x["group"].S == n["id"].S).ToList(); if (dao.Count == 0) continue;
                var l = U.L(bien, "ban-do-sang-ten lora", n["name"].S); l.pickingMode = PickingMode.Ignore; dam.Add((n["id"].S, new(dao.Average(x => x["x"].F), dao.Average(x => x["z"].F)), l));
                l.style.left = Length.Percent(Ti(Mathf.Max(.9f, dao.Average(x => x["x"].F))) * 100); l.style.top = Length.Percent(Ti(dao.Max(x => x["z"].F) + .45f) * 100);
            }
            if (noi != null) { tenTinh = U.L(bien, "ban-do-sang-tinh lora", noi["ten"].S); tenTinh.pickingMode = PickingMode.Ignore; tenTinh.style.left = Length.Percent(Ti(noi["x"].F) * 100); tenTinh.style.top = Length.Percent(Ti(noi["z"].F) * 100); }
            ghim = U.O(bien, "ghim-nam"); U.L(ghim, "ghim-nam-chu lora", nam).pickingMode = PickingMode.Ignore; var mui = U.O(ghim, "ghim-nam-mui"); mui.pickingMode = PickingMode.Ignore; mui.generateVisualContent += c => { var p = c.painter2D; var r = mui.contentRect; p.BeginPath(); p.MoveTo(new(0, 0)); p.LineTo(new(r.width, 0)); p.LineTo(new(r.width / 2, r.height)); p.LineTo(new(0, 0)); p.fillColor = Web.Mau("#91291b"); p.Fill(); };
            VeCho(); ghim.RegisterCallback<PointerDownEvent>(e => { if (DaGhim || keo >= 0) return; keo = e.pointerId; tuKeo = e.position; ghim.CapturePointer(keo); e.StopPropagation(); });
            ghim.RegisterCallback<PointerMoveEvent>(e => { if (keo == e.pointerId) DatGhim(bien.WorldToLocal(e.position)); });
            ghim.RegisterCallback<PointerUpEvent>(e => { if (keo != e.pointerId) return; keo = -1; ghim.ReleasePointer(e.pointerId); if (((Vector2)e.position - tuKeo).magnitude < 6) VeCho(); else Tha(bien.WorldToLocal(e.position)); });
            bien.RegisterCallback<PointerDownEvent>(e => { if (!DaGhim && keo < 0) Tha(bien.WorldToLocal(e.position)); });
            U.Vao(o, "truoc-nho"); o.schedule.Execute(bien.MarkDirtyRepaint).Every(33);
        }
        void DatGhim(Vector2 p) { ghim.style.left = p.x; ghim.style.top = p.y; }
        /// <summary>Ghim nằm chờ ở góc dưới bản đồ, trên đất liền phía tây nam</summary>
        void VeCho() { ghim.style.left = Length.Percent(12); ghim.style.top = Length.Percent(90); }
        void Tha(Vector2 p)
        {
            var r = bien.contentRect; if (DaGhim || r.width <= 0) return; Vector2 q = new(p.x / r.width * 2 * Ria - Ria, p.y / r.height * 2 * Ria - Ria); var gan = dam.OrderBy(d => (d.tam - q).sqrMagnitude).First(); if ((gan.tam - q).magnitude > 1.9f) { VeCho(); return; }
            if (gan.id != nhom) { VeCho(); loi.text = chuSai; U.Rung(loi); sai(gan.id); return; }
            loi.text = tom; luc = Time.time; DatGhim(new(Ti(gan.tam.x) * r.width, Ti(gan.tam.y) * r.height)); gan.ten.AddToClassList("ban-do-sang-chon"); ghim.pickingMode = PickingMode.Ignore; tenTinh?.AddToClassList("ban-do-sang-tinh-hien"); xong();
        }
        public void Bot() { var r = bien.contentRect; var d = dam.First(x => x.id == nhom); Tha(new(Ti(d.tam.x) * r.width, Ti(d.tam.y) * r.height)); }
        public void Bo() => o.RemoveFromHierarchy();
        /// <summary>Bản đồ đứng yên, chỉ đánh dấu một quần đảo và (nếu có) một đảo; dùng ở trang tưởng niệm</summary>
        public static VisualElement Tinh(VisualElement cha, string nhom, string dao)
        {
            var D = ND.G["archipelago"]; var e = U.O(cha, "ban-do-tinh"); e.pickingMode = PickingMode.Ignore; e.generateVisualContent += c =>
            {
                var p = c.painter2D; var r = e.contentRect; if (r.width <= 0) return; DatLien(p, r, D, "#3a3f45", "#7d8288"); foreach (var d in D["ISLANDS"]) { bool chon = dao == "" ? d["group"].S == nhom : d["id"].S == dao; var tam = Diem(r, d["x"].F, d["z"].F); if (chon && dao != "") { p.strokeColor = Web.Mau("#C9A66B"); p.lineWidth = 2; p.BeginPath(); p.Arc(tam, 11, 0, 360); p.Stroke(); } Tron(p, tam, chon ? 4.5f : d["group"].S == nhom ? 3 : 2, Web.Mau(chon ? "#F3EAD6" : d["group"].S == nhom ? "#C9A66B" : "#7d8288")); }
            };
            foreach (var n in D["GROUP_LABELS"]) { var ds = D["ISLANDS"].Where(x => x["group"].S == n["id"].S).ToList(); var l = U.L(e, "ban-do-tinh-ten lora" + (n["id"].S == nhom ? " ban-do-tinh-chon" : ""), n["name"].S); l.style.left = Length.Percent(Ti(Mathf.Max(.9f, ds.Average(x => x["x"].F))) * 100); l.style.top = Length.Percent(Ti(ds.Max(x => x["z"].F) + .35f) * 100); }
            return e;
        }
        static Vector2 Diem(Rect r, float x, float z) => new(r.x + Ti(x) * r.width, r.y + Ti(z) * r.height);
        static void DatLien(Painter2D p, Rect r, J D, string dat, string bo, float net = 1.5f)
        {
            p.lineJoin = LineJoin.Round; p.BeginPath(); var ds = D["COAST"].Select(c => Diem(r, c[0].F, c[1].F)).ToList(); p.MoveTo(ds[0]); foreach (var c in ds.Skip(1)) p.LineTo(c); p.LineTo(Diem(r, -Ria, -Ria)); p.LineTo(ds[0]); p.fillColor = Web.Mau(dat); p.Fill();
            p.BeginPath(); p.MoveTo(ds[0]); foreach (var c in ds.Skip(1)) p.LineTo(c); p.strokeColor = Web.Mau(bo); p.lineWidth = net; p.Stroke();
        }
        static float Ti(float v) => (v + Ria) / (2 * Ria);
        void Ve(Painter2D p, Rect r)
        {
            Vector2 X(float x, float z) => Diem(r, x, z); float k = r.width / 640, t = DaGhim ? Time.time - luc : Time.time;
            DatLien(p, r, D, "#d9c48f", "#6b4a2b", 2.5f * k);
            foreach (var d in D["ISLANDS"])
            {
                bool chon = d["group"].S == nhom; var tam = X(d["x"].F, d["z"].F); float len = !chon ? 0 : DaGhim ? Mathf.SmoothStep(0, 1, t / .5f) : nhoGiup ? .6f : 0;
                if (len > 0) for (int i = 3; i > 0; i--) Tron(p, tam, (7 + i * (7 + 2.5f * Mathf.Sin(t * 5))) * k * len, Web.Mau("#ffd35c", .16f));
                Tron(p, tam, Mathf.Lerp(3.5f, 6.5f, len) * k, Color.Lerp(Web.Mau("#f3e6c0"), Web.Mau("#fff3b0"), len));
            }
            // Đường nối quần đảo với tỉnh quản lý, chạy từ tỉnh ra đảo
            if (noi == null || !DaGhim) return; float u = Mathf.SmoothStep(0, 1, (t - .4f) / 1.1f); if (u <= 0) return; var q = dam.First(x => x.id == nhom).tam; Vector2 a = X(noi["x"].F, noi["z"].F), b = X(q.x, q.y); p.BeginPath(); p.MoveTo(a); p.LineTo(Vector2.Lerp(a, b, u)); p.strokeColor = Web.Mau("#ffd35c"); p.lineWidth = 4 * k; p.Stroke(); Tron(p, a, 8 * k, Web.Mau("#91291b")); Tron(p, a, 4 * k, Web.Mau("#fff3b0"));
        }
        static void Tron(Painter2D p, Vector2 c, float r, Color mau) { p.BeginPath(); p.Arc(c, r, 0, 360); p.fillColor = mau; p.Fill(); }
    }
}
