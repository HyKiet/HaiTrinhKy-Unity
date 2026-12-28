using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>
    /// Ghép tờ giấy bị gió xé (góp ý G4): kéo từng mảnh vào khung, gần đúng chỗ thì mảnh tự khớp. Đủ mảnh mới đọc được và cất tờ giấy.
    /// Không có bước nào sai, nên không ghi lỗi.
    /// </summary>
    public class GhepManh
    {
        public const float Rong = 468, Cao = 649, Khop = 60;

        /// <summary>
        /// Xé tờ giấy 1×1 (y đi xuống) thành 3 hoặc 4 mảnh: một đường ngang, rồi một đường dọc ở từng nửa; ba mảnh thì nửa trên để nguyên.
        /// Mỗi mảnh là một đa giác theo chiều kim đồng hồ, nhìn từ tâm thấy hết mép nên tô bằng quạt tam giác được.
        /// </summary>
        public static List<Vector2>[] Xe(int manh, int hat)
        {
            var r = new System.Random(hat); float L(float v) => (float)(r.NextDouble() * 2 - 1) * v; const int N = 12;
            var ngang = Enumerable.Range(0, N + 1).Select(i => new Vector2(i / (float)N, .5f + L(.012f) + .016f * Mathf.Sin(i * .9f + hat))).ToList(); var ra = new List<List<Vector2>>();
            for (int h = 0; h < 2; h++)
            {
                bool tren = h == 0; float mep = tren ? 0 : 1; if (tren && manh == 3) { ra.Add(new List<Vector2> { new(0, 0), new(1, 0) }.Concat(Enumerable.Reverse(ngang)).ToList()); continue; }
                var giua = ngang[N / 2]; var doc = Enumerable.Range(0, 9).Select(i => { float t = i / 8f; return new Vector2(.5f + (i is 0 or 8 ? 0 : L(.015f)), Mathf.Lerp(mep, giua.y, t)); }).ToList(); // từ mép tờ giấy vào giữa
                var trai = ngang.Take(N / 2).ToList(); var phai = ngang.Skip(N / 2 + 1).ToList();
                if (tren) { ra.Add(new List<Vector2> { new(0, 0) }.Concat(doc).Concat(Enumerable.Reverse(trai)).ToList()); ra.Add(new List<Vector2> { new(1, 0) }.Concat(Enumerable.Reverse(phai)).Concat(Enumerable.Reverse(doc)).ToList()); }
                else { ra.Add(new List<Vector2> { new(0, 1) }.Concat(trai).Concat(Enumerable.Reverse(doc)).ToList()); ra.Add(new List<Vector2>(doc).Concat(phai).Append(new(1, 1)).ToList()); }
            }
            return ra.ToArray();
        }
        /// <summary>Giữa khung bao của mảnh. Không lấy trung bình các đỉnh: mép rách nhiều đỉnh sẽ kéo tâm sát mép</summary>
        public static Vector2 Tam(List<Vector2> p) => new((p.Min(v => v.x) + p.Max(v => v.x)) / 2, (p.Min(v => v.y) + p.Max(v => v.y)) / 2);

        /// <summary>Một mảnh giấy: ô to bằng cả tờ, chỉ vẽ và chỉ nhận chuột trong hình mảnh</summary>
        class Manh : VisualElement
        {
            public readonly List<Vector2> hinh; public Vector2 lech; public bool xong; public float vet = 1; readonly Texture2D anh; readonly Vector2 tam;
            public Manh(List<Vector2> hinh, Texture2D anh)
            {
                this.hinh = hinh; this.anh = anh; tam = Tam(hinh); AddToClassList("manh-giay"); style.width = Rong; style.height = Cao; style.transformOrigin = new TransformOrigin(tam.x * Rong, tam.y * Cao); generateVisualContent += Ve;
            }
            public void Dat(Vector2 l) { lech = l; style.translate = new Translate(l.x, l.y); }
            public override bool ContainsPoint(Vector2 p)
            {
                if (xong) return false; bool trong = false; var q = new Vector2(p.x / Rong, p.y / Cao); for (int i = 0, j = hinh.Count - 1; i < hinh.Count; j = i++) if (hinh[i].y > q.y != hinh[j].y > q.y && q.x < (hinh[j].x - hinh[i].x) * (q.y - hinh[i].y) / (hinh[j].y - hinh[i].y) + hinh[i].x) trong = !trong; return trong;
            }
            void Ve(MeshGenerationContext c)
            {
                var p = c.painter2D; void Vach(Vector2 d) { p.BeginPath(); p.MoveTo(P(hinh[0]) + d); foreach (var q in hinh.Skip(1)) p.LineTo(P(q) + d); p.LineTo(P(hinh[0]) + d); }
                if (!xong) { Vach(new(4, 7)); p.fillColor = new(.1f, .06f, .03f, .32f); p.Fill(); }
                if (vet > 0) { Vach(Vector2.zero); p.lineJoin = LineJoin.Round; p.lineWidth = 6; p.strokeColor = new(1, .98f, .92f, vet); p.Stroke(); }
                int n = hinh.Count; var m = c.Allocate(n + 1, n * 3, anh); void D(Vector2 v) => m.SetNextVertex(new Vertex { position = new Vector3(v.x * Rong, v.y * Cao, Vertex.nearZ), tint = Color.white, uv = new(v.x, 1 - v.y) });
                D(tam); foreach (var q in hinh) D(q); for (int i = 0; i < n; i++) { m.SetNextIndex(0); m.SetNextIndex((ushort)(i + 1)); m.SetNextIndex((ushort)((i + 1) % n + 1)); }
            }
            static Vector2 P(Vector2 v) => new(v.x * Rong, v.y * Cao);
        }

        readonly HoatDong h; readonly VisualElement ban, khung; readonly Label dem; readonly List<Manh> manh = new(); readonly J chu; readonly Action xong; Button nut; int keo = -1;
        public bool Du => manh.All(m => m.xong);

        public GhepManh(HoatDong h, VisualElement cha, string ma, int so, J chu, Action xong)
        {
            this.h = h; this.chu = chu; this.xong = xong; ban = U.O(cha, "ban-go"); U.L(ban, "ban-go-tua lora", chu["tua"].S); khung = U.O(ban, "khung-ghep"); khung.style.width = Rong; khung.style.height = Cao; dem = U.L(ban, "ban-go-dem", ""); U.Vao(ban, "truoc-nho");
            var anh = Resources.Load<Texture2D>("PhieuTram/" + ma); var hinh = Xe(so, ma.Length * 7); int i = 0; foreach (var p in hinh)
            {
                // Rải xen kẽ hai bên khung, mảnh sau không đè mảnh trước
                var m = new Manh(p, anh); khung.Add(m); manh.Add(m); var t = Tam(p); bool trai = i % 2 == 1; float x = (trai ? -.44f : 1.44f) * Rong, y = (i < 2 ? .74f : .26f) * Cao; if (so == 3 && i == 0) { x = -.53f * Rong; y = .5f * Cao; } else if (so == 3) x = 1.44f * Rong;
                m.Dat(new(x - t.x * Rong, (so == 3 && i > 0 ? (i == 1 ? .76f : .24f) * Cao : y) - t.y * Cao)); m.style.rotate = new Rotate(trai ? -9 : 7); i++;
                m.RegisterCallback<PointerDownEvent>(e => { if (m.xong || keo >= 0) return; keo = e.pointerId; m.CapturePointer(keo); m.BringToFront(); m.style.rotate = new Rotate(0); h.g.am.Sfx("paper", .5f); e.StopPropagation(); });
                m.RegisterCallback<PointerMoveEvent>(e => { if (keo != e.pointerId || !m.HasPointerCapture(keo)) return; var tam = new Vector2(t.x * Rong, t.y * Cao); var d = m.lech + (Vector2)e.deltaPosition + tam; m.Dat(new Vector2(Mathf.Clamp(d.x, -.8f * Rong, 1.8f * Rong), Mathf.Clamp(d.y, 0, Cao)) - tam); });
                m.RegisterCallback<PointerUpEvent>(e => { if (keo != e.pointerId) return; keo = -1; m.ReleasePointer(e.pointerId); Tha(m); }); m.RegisterCallback<PointerCaptureOutEvent>(e => { if (keo == e.pointerId) keo = -1; });
            }
            Dem();
        }
        void Dem() => dem.text = Du ? chu["xong"].S : string.Format(chu["con"].S, manh.Count(m => !m.xong));
        void Tha(Manh m)
        {
            if (m.xong || m.lech.magnitude > Khop) return; m.xong = true; m.pickingMode = PickingMode.Ignore; m.SendToBack(); m.style.rotate = new Rotate(0); m.Dat(Vector2.zero); m.MarkDirtyRepaint(); h.g.am.Sfx("card"); Dem(); if (!Du) return;
            h.g.am.Sfx("ok"); khung.AddToClassList("khung-ghep-xong"); foreach (var x in manh) { var y = x; y.schedule.Execute(() => { y.vet = Mathf.Max(0, y.vet - .05f); y.MarkDirtyRepaint(); }).Every(33).Until(() => y.vet <= 0); } nut = U.Nut(ban, "nut ban-go-nut", chu["nut"].S, Cat);
        }
        void Cat() { if (nut == null) return; nut = null; ban.RemoveFromHierarchy(); xong(); }
        public void Bot() { var m = manh.FirstOrDefault(x => !x.xong); if (m == null) { Cat(); return; } m.Dat(new(12, -9)); Tha(m); }
    }
}
