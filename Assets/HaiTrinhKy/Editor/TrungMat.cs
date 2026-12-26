using System.Collections.Generic; using System.Linq; using UnityEngine;
namespace HTK.EditorTools
{
    /// <summary>Tìm hai mặt khác màu nằm chồng khít nhau trong cảnh. Chỗ đó sẽ nhấp nháy khi máy quay di chuyển. Cùng cách tính với Tools/trung_mat.py</summary>
    public static class TrungMat
    {
        struct Tam { public Vector3 a, b, c, n; public float d; public int mat; public Color mau; public Renderer r; }
        const float Sat = .0012f;

        /// <summary>Các chỗ chồng trong vùng, kèm diện tích (m²), nhiều nhất trước</summary>
        public static List<(float dt, string a, string b, Vector3 cho)> Tim(IEnumerable<Renderer> vat, Bounds vung, float nho = .002f)
        {
            var ds = new List<Tam>(); var o = new Dictionary<(int, int, int, int), List<int>>();
            foreach (var r in vat)
            {
                if (!r.enabled || !r.gameObject.activeInHierarchy || !r.bounds.Intersects(vung) || !r.TryGetComponent<MeshFilter>(out var f) || !f.sharedMesh || !f.sharedMesh.isReadable && !Application.isEditor) continue;
                var m = f.sharedMesh; var v = m.vertices; var mau = m.colors; var M = r.transform.localToWorldMatrix; var W = v.Select(x => M.MultiplyPoint3x4(x)).ToArray(); var vl = r.sharedMaterials;
                for (int s = 0; s < m.subMeshCount; s++)
                {
                    var t = m.GetTriangles(s); var mt = s < vl.Length ? vl[s] : null; if (!mt || mt.renderQueue > 2600) continue;
                    var nen = mt.HasProperty("_BaseColor") ? mt.GetColor("_BaseColor") : Color.white;
                    for (int i = 0; i < t.Length; i += 3)
                    {
                        Vector3 a = W[t[i]], b = W[t[i + 1]], c = W[t[i + 2]], n = Vector3.Cross(b - a, c - a); if (n.magnitude < 4e-4f || !vung.Contains((a + b + c) / 3)) continue;
                        n.Normalize(); var x = new Tam { a = a, b = b, c = c, n = n, d = Vector3.Dot(n, a), mat = mt.GetEntityId().GetHashCode(), r = r, mau = nen * (mau.Length > 0 ? (mau[t[i]] + mau[t[i + 1]] + mau[t[i + 2]]) / 3 : Color.white) };
                        int k = ds.Count; ds.Add(x); for (int e = 0; e < 2; e++) { var q = (Mathf.RoundToInt(n.x * 40), Mathf.RoundToInt(n.y * 40), Mathf.RoundToInt(n.z * 40), Mathf.FloorToInt(x.d / .01f) + e); if (!o.TryGetValue(q, out var l)) o[q] = l = new(); l.Add(k); }
                    }
                }
            }
            var gop = new Dictionary<(Renderer, Renderer, Vector3Int), (float, Vector3)>(); var xet = new HashSet<(int, int)>();
            foreach (var l in o.Values)
            {
                if (l.Count < 2) continue; var n = ds[l[0]].n; var X = Vector3.Cross(n, Mathf.Abs(n.y) < .9f ? Vector3.up : Vector3.right).normalized; var Y = Vector3.Cross(n, X);
                var P = l.Select(i => { var t = ds[i]; var q = new[] { t.a, t.b, t.c }.Select(p => new Vector2(Vector3.Dot(p, X), Vector3.Dot(p, Y))).ToList(); if (Dt(q) < 0) q.Reverse(); return (i, q, x0: q.Min(p => p.x), x1: q.Max(p => p.x), y0: q.Min(p => p.y), y1: q.Max(p => p.y)); }).OrderBy(p => p.x0).ToArray();
                for (int a = 0; a < P.Length; a++) for (int b = a + 1; b < P.Length && P[b].x0 < P[a].x1 - .002f; b++)
                    {
                        if (P[b].y0 > P[a].y1 - .002f || P[a].y0 > P[b].y1 - .002f) continue; Tam s = ds[P[a].i], t = ds[P[b].i]; if (Mathf.Abs(s.d - t.d) > Sat || Vector3.Dot(s.n, t.n) < .9995f || s.mat == t.mat && Lech(s.mau, t.mau) < .06f || !xet.Add((Mathf.Min(P[a].i, P[b].i), Mathf.Max(P[a].i, P[b].i)))) continue;
                        var g = Cat(P[a].q, P[b].q); if (g.Count < 3) continue; float dt = Mathf.Abs(Dt(g)); if (dt < .0002f) continue; var c = g.Aggregate(Vector2.zero, (u, w) => u + w) / g.Count; var cho = X * c.x + Y * c.y + n * s.d;
                        var k = (s.r, t.r, Vector3Int.RoundToInt(cho * 4)); gop.TryGetValue(k, out var cu); gop[k] = (cu.Item1 + dt, cho + n * .01f);
                    }
            }
            return gop.Where(k => k.Value.Item1 >= nho && !Trong(ds, k.Value.Item2)).Select(k => (k.Value.Item1, Ten(k.Key.Item1), Ten(k.Key.Item2), k.Value.Item2)).OrderByDescending(k => k.Item1).ToList();
        }
        static string Ten(Renderer r) => (r.transform.parent ? r.transform.parent.name + "/" : "") + r.name;
        static float Lech(Color a, Color b) => Mathf.Sqrt((a.r - b.r) * (a.r - b.r) + (a.g - b.g) * (a.g - b.g) + (a.b - b.b) * (a.b - b.b));
        static float Dt(List<Vector2> p) { float s = 0; for (int i = 0; i < p.Count; i++) { var a = p[i]; var b = p[(i + 1) % p.Count]; s += a.x * b.y - b.x * a.y; } return s / 2; }
        /// <summary>Giao hai đa giác lồi (đều ngược chiều kim đồng hồ)</summary>
        static List<Vector2> Cat(List<Vector2> p, List<Vector2> q)
        {
            for (int i = 0; i < q.Count && p.Count > 2; i++)
            {
                Vector2 a = q[i], e = q[(i + 1) % q.Count] - a; var r = new List<Vector2>(); float D(Vector2 x) => e.x * (x.y - a.y) - e.y * (x.x - a.x);
                for (int j = 0; j < p.Count; j++) { var u = p[j]; var w = p[(j + 1) % p.Count]; float du = D(u), dw = D(w); if (du >= 0) r.Add(u); if (du >= 0 != dw >= 0) r.Add(Vector2.Lerp(u, w, du / (du - dw))); }
                p = r;
            }
            return p;
        }
        /// <summary>Điểm nằm trong lòng khối kín thì không ai nhìn thấy: đếm số lần tia chui ra trừ số lần chui vào</summary>
        static bool Trong(List<Tam> ds, Vector3 p)
        {
            int kin = 0;
            foreach (var h in new[] { new Vector3(.31f, .93f, .17f).normalized, new Vector3(.87f, .28f, -.41f).normalized, new Vector3(-.52f, .33f, .79f).normalized })
            {
                int dem = 0; foreach (var t in ds) { float m = Vector3.Dot(t.n, h); if (Mathf.Abs(m) < 1e-5f) continue; float k = (t.d - Vector3.Dot(t.n, p)) / m; if (k <= 0) continue; var x = p + h * k; if (Vector3.Dot(Vector3.Cross(t.b - t.a, x - t.a), t.n) >= 0 && Vector3.Dot(Vector3.Cross(t.c - t.b, x - t.b), t.n) >= 0 && Vector3.Dot(Vector3.Cross(t.a - t.c, x - t.c), t.n) >= 0) dem += m > 0 ? 1 : -1; }
                if (dem > 0) kin++;
            }
            return kin >= 2;
        }
    }
}
