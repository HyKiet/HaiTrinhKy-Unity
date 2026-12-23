using System.Collections.Generic;
using UnityEngine;

namespace HTK
{
    /// <summary>Hình khối nhỏ dựng bằng mã cho hiệu ứng (vòng sáng, phao, hạt). Tọa độ Unity.</summary>
    public static class Hinh
    {
        static readonly Dictionary<string, Mesh> kho = new();
        static Mesh Nho(string k, System.Func<(List<Vector3> v, List<int> t)> f)
        {
            if (kho.TryGetValue(k, out var m) && m) return m; var (v, t) = f(); m = new Mesh { name = k }; m.SetVertices(v); m.SetTriangles(t, 0);
            var c = new Color[v.Count]; System.Array.Fill(c, Color.white); m.colors = c; m.RecalculateNormals(); m.RecalculateBounds(); return kho[k] = m;
        }
        /// <summary>Vành khăn nằm ngang, bán kính ngoài 1</summary>
        public static Mesh Vong(float trong, int n = 48) => Nho($"vong{trong}/{n}", () =>
        {
            var v = new List<Vector3>(); var t = new List<int>();
            for (int i = 0; i <= n; i++) { float a = i * Mathf.PI * 2 / n; var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); v.Add(d * trong); v.Add(d); if (i < n) { int k = i * 2; t.AddRange(new[] { k, k + 2, k + 1, k + 1, k + 2, k + 3 }); } }
            return (v, t);
        });
        /// <summary>Thân tròn xoay dọc trục y từ 0 tới 1, bán kính đáy 1 và đỉnh r</summary>
        public static Mesh Non(float r, int n = 16) => Nho($"non{r}/{n}", () =>
        {
            var v = new List<Vector3>(); var t = new List<int>();
            for (int i = 0; i <= n; i++) { float a = i * Mathf.PI * 2 / n; var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); v.Add(d); v.Add(d * r + Vector3.up); if (i < n) { int k = i * 2; t.AddRange(new[] { k, k + 1, k + 2, k + 2, k + 1, k + 3 }); } }
            int c = v.Count; v.Add(Vector3.zero); v.Add(Vector3.up); for (int i = 0; i < n; i++) t.AddRange(new[] { c, i * 2, i * 2 + 2, c + 1, i * 2 + 3, i * 2 + 1 }); return (v, t);
        });
        /// <summary>Hải âu: hai cánh chữ V</summary>
        public static Mesh HaiAu => Nho("haiau", () => (new() { new(0, 0, .12f), new(0, 0, -.12f), new(1, .28f, -.1f), new(-1, .28f, -.1f), new(.45f, .3f, .1f), new(-.45f, .3f, .1f) }, new() { 0, 4, 1, 4, 2, 1, 0, 1, 5, 5, 1, 3, 0, 1, 4, 4, 1, 2, 0, 5, 1, 5, 3, 1 }));
        public static Mesh Hop => Nho("hop", () =>
        {
            var v = new List<Vector3>(); var t = new List<int>();
            foreach (var n in new[] { Vector3.up, Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back })
            { var a = new Vector3(n.y, n.z, n.x); var b = Vector3.Cross(n, a); int k = v.Count; v.Add((n - a - b) / 2); v.Add((n - a + b) / 2); v.Add((n + a - b) / 2); v.Add((n + a + b) / 2); t.AddRange(new[] { k, k + 1, k + 2, k + 2, k + 1, k + 3 }); }
            return (v, t);
        });
        /// <summary>Tấm vuông đứng cạnh 1, có UV</summary>
        public static Mesh Tam { get { var m = Nho("tam", () => (new() { new(-.5f, -.5f), new(.5f, -.5f), new(-.5f, .5f), new(.5f, .5f) }, new() { 0, 2, 1, 1, 2, 3 })); if (m.uv.Length == 0) m.uv = new Vector2[] { new(0, 0), new(1, 0), new(0, 1), new(1, 1) }; return m; } }
        /// <summary>Cá bơi về +x, dài chừng 2</summary>
        public static Mesh Ca => Nho("ca", () => (new() { new(1, 0, 0), new(.1f, .42f, 0), new(.1f, -.36f, 0), new(.2f, 0, .2f), new(.2f, 0, -.2f), new(-.7f, 0, 0), new(-1.2f, .42f, 0), new(-1.15f, -.38f, 0), new(-.25f, .62f, 0) }, new() { 0, 1, 3, 0, 3, 2, 0, 4, 1, 0, 2, 4, 5, 3, 1, 5, 2, 3, 5, 1, 4, 5, 4, 2, 5, 6, 7, 1, 8, 5 }));
        static Mesh cau; public static Mesh Cau { get { if (!cau) { var g = GameObject.CreatePrimitive(PrimitiveType.Sphere); cau = g.GetComponent<MeshFilter>().sharedMesh; Object.Destroy(g); } return cau; } }

        public static MeshRenderer Tao(string ten, Mesh m, Material vl, Color mau, Transform cha)
        {
            var g = new GameObject(ten, typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(cha, false); g.GetComponent<MeshFilter>().sharedMesh = m; var r = g.GetComponent<MeshRenderer>();
            r.material = vl; r.material.SetColor("_BaseColor", mau); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; return r;
        }
    }
}
