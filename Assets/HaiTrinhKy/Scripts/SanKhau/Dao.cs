using System.Collections.Generic;
using UnityEngine;

namespace HTK
{
    /// <summary>Dựng cụm đá stylized bằng mã cho cảnh hải trình (tọa độ Unity). Mỗi hạt giống cho một hình, lượt nào cũng giống nhau. Đảo thì là prefab, xem DaoBienBuilder.cs.</summary>
    public static class DungDao
    {
        static (Vector3[] v, int[] t) cau;
        /// <summary>Mặt cầu đều chia nhỏ hai lần, dùng chung cho mọi tảng đá</summary>
        static (Vector3[] v, int[] t) Cau()
        {
            if (cau.v != null) return cau; float g = (1 + Mathf.Sqrt(5)) / 2; var v = new List<Vector3> { new(-1, g, 0), new(1, g, 0), new(-1, -g, 0), new(1, -g, 0), new(0, -1, g), new(0, 1, g), new(0, -1, -g), new(0, 1, -g), new(g, 0, -1), new(g, 0, 1), new(-g, 0, -1), new(-g, 0, 1) }.ConvertAll(x => x.normalized);
            var t = new List<int> { 0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8, 3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1 };
            for (int l = 0; l < 2; l++) { var nho = new Dictionary<(int, int), int>(); int Giua(int a, int b) { var k = a < b ? (a, b) : (b, a); if (!nho.TryGetValue(k, out var i)) { i = v.Count; v.Add((v[a] + v[b]).normalized); nho[k] = i; } return i; } var m = new List<int>(); for (int i = 0; i < t.Count; i += 3) { int a = t[i], b = t[i + 1], d = t[i + 2], x = Giua(a, b), y = Giua(b, d), z = Giua(d, a); m.AddRange(new[] { a, x, z, b, y, x, d, z, y, x, y, z }); } t = m; }
            return cau = (v.ToArray(), t.ToArray());
        }
        /// <summary>Cụm đá trong bán kính r: vài tảng to, đá con ở mép; san hô đỏ hồng lẫn vào khi sanHo. Mỗi tảng là phần chung của nhiều mặt phẳng, cạnh bo tròn (cùng cách dựng với Tools/dung-co-da.py)</summary>
        static readonly float Nen = Mathf.Pow(.7f, 15);
        public static Mesh Da(float r, int hat, bool sanHo)
        {
            var rng = new System.Random(hat); float R() => (float)rng.NextDouble(); Vector3 Huong() { Vector3 h; do h = new Vector3(R() - .5f, R() - .5f, R() - .5f); while (h.sqrMagnitude < .02f || h.sqrMagnitude > .25f); return h.normalized; }
            var v = new List<Vector3>(); var n0 = new List<Vector3>(); var c = new List<Color>(); var t = new List<int>(); int n = 4 + (int)(r * .9f); string[] mau = { "#a5876c", "#94796a", "#b39476", "#a98f7c", "#8d7b74" }, hong = { "#e0705a", "#ee9474", "#d4628a" }; var (cv, ct) = Cau(); var truc = new[] { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            for (int k = 0; k < n; k++)
            {
                bool to = k < 3; float xa = to ? r * .38f * R() : r * (.45f + .5f * R()), g = k * 2.4f + R(), b = to ? r * (.36f + .2f * R()) : r * (.14f + .16f * R()); var tam = new Vector3(Mathf.Cos(g) * xa, b * (.12f + .2f * R()), Mathf.Sin(g) * xa); var m = Web.Mau(sanHo && !to && R() < .55f ? hong[rng.Next(3)] : mau[rng.Next(5)]); const int S = 15; // lũy thừa 14 tính bằng phép nhân: một chặng biển có ba chục cụm đá, dùng Pow thì khựng thấy rõ
                var co = new Vector3(b * (.95f + .25f * R()), b * (.8f + .5f * R()), b * (.95f + .25f * R())); var mp = new Vector3[11]; for (int i = 0; i < 11; i++) mp[i] = i < 6 ? (truc[i] + Huong() * .35f).normalized / (.78f + .2f * R()) : Huong() / (.84f + .2f * R()); int dau = v.Count;
                foreach (var h in cv)
                {
                    float tong = Nen, lon = tong; var ph = h * tong; foreach (var q in mp) { float x = Vector3.Dot(h, q); if (x <= 0) continue; float x2 = x * x, x4 = x2 * x2, y = x4 * x4 * x4 * x2; ph += q * y; tong += y * x; lon = Mathf.Max(lon, y * x); }
                    var p = h * Mathf.Pow(tong, -1f / S); var nn = new Vector3(ph.x / co.x, ph.y / co.y, ph.z / co.z).normalized; float s = Mathf.Clamp01(.5f + .42f * nn.y + .16f * p.y) * .62f + .66f + .2f * (1 - lon / tong); v.Add(tam + Vector3.Scale(p, co)); n0.Add(nn); c.Add(new(Mathf.Min(1, m.r * s), Mathf.Min(1, m.g * s), Mathf.Min(1, m.b * s), 1));
                }
                foreach (var i in ct) t.Add(dau + i);
            }
            var me = new Mesh { name = "Da" }; me.SetVertices(v); me.SetNormals(n0); me.SetColors(c); me.SetUVs(0, new Vector2[v.Count]); me.SetTriangles(t, 0); me.RecalculateBounds(); return me;
        }
    }
}
