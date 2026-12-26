using System.Collections.Generic;
using UnityEngine;

namespace HTK
{
    /// <summary>Bó dải mảnh bay theo đường cong (shader HTK/DaiBay): luồng gió bão, tín hiệu Morse. Cả bó là một lưới, một lượt vẽ.</summary>
    public static class DaiBay
    {
        public static readonly int Manh = Shader.PropertyToID("_Manh"), Dau = Shader.PropertyToID("_Dau"), Duoi = Shader.PropertyToID("_Duoi"), Toc = Shader.PropertyToID("_Toc"), Lay = Shader.PropertyToID("_Lay"), Mau = Shader.PropertyToID("_Mau"), Mau2 = Shader.PropertyToID("_Mau2");
        static readonly int Kieu = Shader.PropertyToID("_Kieu");
        /// <summary>duong: các điểm trên tim từng dải, tọa độ của cha; nua(dải, dọc 0..1): nửa bề rộng</summary>
        public static MeshRenderer Tao(string ten, Transform cha, IReadOnlyList<Vector3[]> duong, System.Func<int, float, float> nua, bool morse)
        {
            var g = new GameObject(ten, typeof(MeshFilter), typeof(MeshRenderer), typeof(DonLuoi)); g.transform.SetParent(cha, false); g.GetComponent<MeshFilter>().sharedMesh = Luoi(duong, nua);
            var r = g.GetComponent<MeshRenderer>(); var m = r.sharedMaterial = new Material(Resources.Load<Shader>("HTKDaiBay")); m.SetFloat(Kieu, morse ? 1 : 0); m.SetFloat(Manh, 0); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; r.enabled = false; return r;
        }
        static Mesh Luoi(IReadOnlyList<Vector3[]> duong, System.Func<int, float, float> nua)
        {
            var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var k = new List<Vector3>(); var ix = new List<int>();
            for (int d = 0; d < duong.Count; d++)
            {
                var p = duong[d]; float dai = 0; for (int i = 1; i < p.Length; i++) dai += Vector3.Distance(p[i - 1], p[i]); float di = 0, giong = d * .618f % 1;
                for (int i = 0; i < p.Length; i++)
                {
                    if (i > 0) di += Vector3.Distance(p[i - 1], p[i]); float u = di / dai; var h = (p[Mathf.Min(i + 1, p.Length - 1)] - p[Mathf.Max(i - 1, 0)]).normalized;
                    for (int j = 0; j < 2; j++) { v.Add(p[i]); n.Add(h); uv.Add(new(u, j)); k.Add(new(giong, nua(d, u), dai)); } if (i > 0) { int a = v.Count - 4; ix.AddRange(new[] { a, a + 1, a + 2, a + 2, a + 1, a + 3 }); }
                }
            }
            var m = new Mesh { name = "DaiBay" }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetUVs(1, k); m.SetTriangles(ix, 0); m.RecalculateBounds(); var b = m.bounds; b.Expand(6); m.bounds = b; return m;
        }
    }
}
