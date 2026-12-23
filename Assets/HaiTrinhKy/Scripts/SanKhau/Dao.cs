using System.Collections.Generic;
using UnityEngine;

namespace HTK
{
    /// <summary>Dựng đảo và cụm đá low-poly bằng mã cho cảnh hải trình (tọa độ Unity). Mỗi hạt giống cho một hình, lượt nào cũng giống nhau.</summary>
    public static class DungDao
    {
        static float Nhieu(float a, int hat, float to) => 1 + to * (.55f * Mathf.Sin(a * 2 + hat * 1.7f) + .3f * Mathf.Sin(a * 3 + hat * .9f) + .25f * Mathf.Sin(a * 5 + hat * 2.3f));
        static Mesh Xong(List<Vector3> v, List<Color> c) { var m = new Mesh { name = "Dao" }; m.SetVertices(v); m.SetColors(c); var t = new int[v.Count]; for (int i = 0; i < t.Length; i++) t[i] = i; m.SetTriangles(t, 0); m.SetUVs(0, new Vector2[v.Count]); m.RecalculateNormals(); m.RecalculateBounds(); return m; }
        /// <summary>Tam giác phẳng, tự lật cho mặt quay về hướng ra</summary>
        static void Tam(List<Vector3> v, List<Color> c, Vector3 a, Vector3 b, Vector3 d, Vector3 ra, Color mau) { if (Vector3.Dot(Vector3.Cross(b - a, d - a), ra) < 0) (b, d) = (d, b); v.Add(a); v.Add(b); v.Add(d); c.Add(mau); c.Add(mau); c.Add(mau); }

        /// <summary>Đảo: bãi cát thoải, bên trong là cỏ. co = 0 thì chỉ có cồn cát</summary>
        public static Mesh Dao(float r, int hat, bool co)
        {
            var rng = new System.Random(hat); const int N = 26; float R() => (float)rng.NextDouble();
            (float r, float y, string mau)[] vong = co ? new (float r, float y, string mau)[] { (1.10f, -1.6f, "#b9935c"), (1, .25f, "#d8b67c"), (.86f, 1.0f, "#efd9a4"), (.74f, 1.35f, "#8fae4a"), (.5f, 2.3f, "#6f9a3c"), (.24f, 2.9f, "#5f8b38") } : new (float r, float y, string mau)[] { (1.10f, -1.6f, "#c49f68"), (1, .2f, "#dfbf86"), (.8f, .75f, "#f1dcaa"), (.5f, 1.15f, "#f6e6bd"), (.24f, 1.4f, "#f2dfb0") };
            var p = new Vector3[vong.Length, N]; for (int k = 0; k < vong.Length; k++) for (int i = 0; i < N; i++) { float a = i * Mathf.PI * 2 / N, x = r * vong[k].r * Nhieu(a, hat, .13f) * (1 + (R() - .5f) * .05f); p[k, i] = new(Mathf.Cos(a) * x, vong[k].y + (k > 1 ? (R() - .5f) * .35f : 0), Mathf.Sin(a) * x); }
            var v = new List<Vector3>(); var c = new List<Color>(); Color M(int k) { var m = Web.Mau(vong[k].mau); float s = .93f + R() * .13f; return new(m.r * s, m.g * s, m.b * s, 1); }
            for (int k = 0; k + 1 < vong.Length; k++) for (int i = 0; i < N; i++) { int j = (i + 1) % N; Tam(v, c, p[k, i], p[k, j], p[k + 1, i], Vector3.up, M(k)); Tam(v, c, p[k, j], p[k + 1, j], p[k + 1, i], Vector3.up, M(k)); }
            int z = vong.Length - 1; for (int i = 0; i < N; i++) Tam(v, c, p[z, i], p[z, (i + 1) % N], Vector3.up * (vong[z].y + .15f), Vector3.up, M(z)); return Xong(v, c);
        }

        /// <summary>Cụm đá trong bán kính r: vài tảng to, đá con ở mép; san hô đỏ hồng lẫn vào khi sanHo</summary>
        public static Mesh Da(float r, int hat, bool sanHo)
        {
            var rng = new System.Random(hat); float R() => (float)rng.NextDouble(); var v = new List<Vector3>(); var c = new List<Color>(); int n = 4 + (int)(r * .9f); string[] mau = { "#6d5344", "#5a463d", "#7d6250", "#8a7060", "#4e4240" }, hong = { "#c8543f", "#d9785c", "#b5405a" };
            for (int k = 0; k < n; k++)
            {
                bool to = k < 3; float xa = to ? r * .38f * R() : r * (.45f + .5f * R()), g = k * 2.4f + R(), b = to ? r * (.36f + .2f * R()) : r * (.14f + .16f * R()); var tam = new Vector3(Mathf.Cos(g) * xa, b * (.12f + .2f * R()), Mathf.Sin(g) * xa); var m = Web.Mau(sanHo && !to && R() < .55f ? hong[rng.Next(3)] : mau[rng.Next(5)]);
                const int A = 8, B = 5; var p = new Vector3[B + 1, A]; float cao = .8f + .5f * R(); for (int i = 0; i <= B; i++) for (int j = 0; j < A; j++) { float f = i * Mathf.PI / B, a = (j + (i % 2) * .5f) * Mathf.PI * 2 / A, s = b * (i == 0 || i == B ? .92f : .84f + .32f * R()); p[i, j] = new Vector3(Mathf.Sin(f) * Mathf.Cos(a) * s, Mathf.Cos(f) * s * cao, Mathf.Sin(f) * Mathf.Sin(a) * s); }
                for (int i = 0; i < B; i++) for (int j = 0; j < A; j++)
                {
                    int l = (j + 1) % A; void T(Vector3 a, Vector3 d, Vector3 e) { if (Vector3.Cross(d - a, e - a).sqrMagnitude < 1e-6f) return; float s = .86f + .16f * R() + .16f * Mathf.Clamp01((a.y + d.y + e.y) / (3 * b)); Tam(v, c, tam + a, tam + d, tam + e, a + d + e, new Color(m.r * s, m.g * s, m.b * s, 1)); } T(p[i, j], p[i, l], p[i + 1, j]); T(p[i, l], p[i + 1, l], p[i + 1, j]);
                }
            }
            return Xong(v, c);
        }
    }
}
