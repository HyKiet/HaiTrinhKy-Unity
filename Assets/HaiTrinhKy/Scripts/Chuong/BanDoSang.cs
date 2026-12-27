using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>
    /// Bản đồ nhỏ hiện chừng hai giây: bờ biển nước ta, cả hai quần đảo, và quần đảo gắn với tờ giấy vừa chọn sáng lên.
    /// Hình lấy từ dữ liệu sa bàn (bản đồ thật), nên Hoàng Sa và Trường Sa luôn đứng đúng chỗ.
    /// </summary>
    public class BanDoSang
    {
        public const float Dai = 2.3f; const float Ria = 4.31f;
        readonly VisualElement o, bien; readonly string nhom; readonly float luc = Time.time; readonly J D = ND.G["archipelago"];
        public BanDoSang(VisualElement cha, string nhom)
        {
            this.nhom = nhom; o = U.O(cha, "ban-do-sang"); o.pickingMode = PickingMode.Ignore; bien = U.O(o, "ban-do-sang-bien"); bien.pickingMode = PickingMode.Ignore; bien.generateVisualContent += c => Ve(c.painter2D, bien.contentRect);
            foreach (var n in D["GROUP_LABELS"])
            {
                var dao = D["ISLANDS"].Where(x => x["group"].S == n["id"].S).ToList(); if (dao.Count == 0) continue;
                var l = U.L(bien, "ban-do-sang-ten lora", n["name"].S); l.pickingMode = PickingMode.Ignore; l.EnableInClassList("ban-do-sang-chon", n["id"].S == nhom);
                l.style.left = Length.Percent(Ti(Mathf.Max(.9f, dao.Average(x => x["x"].F))) * 100); l.style.top = Length.Percent(Ti(dao.Max(x => x["z"].F) + .45f) * 100);
            }
            U.Vao(o, "truoc-nho"); o.schedule.Execute(bien.MarkDirtyRepaint).Every(33);
        }
        public void Bo() => o.RemoveFromHierarchy();
        static float Ti(float v) => (v + Ria) / (2 * Ria);
        void Ve(Painter2D p, Rect r)
        {
            Vector2 X(float x, float z) => new(r.x + Ti(x) * r.width, r.y + Ti(z) * r.height); float k = r.width / 640, t = Time.time - luc;
            p.lineJoin = LineJoin.Round; p.BeginPath(); var bo = D["COAST"].Select(c => X(c[0].F, c[1].F)).ToList(); p.MoveTo(bo[0]); foreach (var c in bo.Skip(1)) p.LineTo(c); p.LineTo(X(-Ria, -Ria)); p.LineTo(bo[0]); p.fillColor = Web.Mau("#d9c48f"); p.Fill();
            p.BeginPath(); p.MoveTo(bo[0]); foreach (var c in bo.Skip(1)) p.LineTo(c); p.strokeColor = Web.Mau("#6b4a2b"); p.lineWidth = 2.5f * k; p.Stroke();
            foreach (var d in D["ISLANDS"])
            {
                bool chon = d["group"].S == nhom; var tam = X(d["x"].F, d["z"].F); float len = chon ? Mathf.SmoothStep(0, 1, (t - .35f) / .5f) : 0;
                if (len > 0) for (int i = 3; i > 0; i--) Tron(p, tam, (7 + i * (7 + 2.5f * Mathf.Sin(t * 5))) * k * len, Web.Mau("#ffd35c", .16f));
                Tron(p, tam, Mathf.Lerp(3.5f, 6.5f, len) * k, Color.Lerp(Web.Mau("#f3e6c0"), Web.Mau("#fff3b0"), len));
            }
        }
        static void Tron(Painter2D p, Vector2 c, float r, Color mau) { p.BeginPath(); p.Arc(c, r, 0, 360); p.fillColor = mau; p.Fill(); }
    }
}
