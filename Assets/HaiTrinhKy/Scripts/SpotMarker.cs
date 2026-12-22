using UnityEngine;

namespace HTK
{
    /// <summary>Mũi tên 3D chĩa xuống chỗ có việc cần làm, nhún nhẹ và xoay chậm.</summary>
    public class SpotMarker : MonoBehaviour
    {
        [System.NonSerialized] public string id, label;
        [System.NonSerialized] public Vector3 foot;
        [System.NonSerialized] public float radius, lift;
        [System.NonSerialized] public bool primary;
        static Mesh mesh;

        public static SpotMarker Create(Transform parent, Material mat)
        {
            var g = new GameObject("MuiTen", typeof(MeshFilter), typeof(MeshRenderer), typeof(SpotMarker));
            g.transform.SetParent(parent, false);
            g.GetComponent<MeshFilter>().sharedMesh = mesh ? mesh : mesh = Build();
            g.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return g.GetComponent<SpotMarker>();
        }
        public Vector3 Tip => foot + Vector3.up * lift;
        void Update()
        {
            float s = primary ? 1 : .62f;
            transform.position = Tip + Vector3.up * (.16f + .16f * Mathf.Sin(Time.time * 3.2f)) * s;
            transform.rotation = Quaternion.Euler(0, Time.time * 50, 0);
            transform.localScale = Vector3.one * s;
        }
        /// <summary>Đầu nhọn hình chóp 4 mặt và cán vuông, mỗi mặt một pháp tuyến riêng cho ra nét low-poly</summary>
        static Mesh Build()
        {
            var v = new System.Collections.Generic.List<Vector3>(); var t = new System.Collections.Generic.List<int>();
            void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d) { int i = v.Count; v.AddRange(new[] { a, b, c, d }); t.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 }); }
            Vector3 P(float r, float y, int k) => new(r * Mathf.Cos(k * Mathf.PI / 2), y, r * Mathf.Sin(k * Mathf.PI / 2));
            for (int k = 0; k < 4; k++)
            {
                Quad(Vector3.zero, P(.42f, .6f, k), P(.42f, .6f, k + 1), Vector3.zero);
                Quad(P(.42f, .6f, k), P(.17f, .62f, k), P(.17f, .62f, k + 1), P(.42f, .6f, k + 1));
                Quad(P(.17f, .62f, k), P(.17f, 1.15f, k), P(.17f, 1.15f, k + 1), P(.17f, .62f, k + 1));
            }
            Quad(P(.17f, 1.15f, 0), P(.17f, 1.15f, 3), P(.17f, 1.15f, 2), P(.17f, 1.15f, 1));
            var m = new Mesh { name = "MuiTen" }; m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds(); return m;
        }
    }
}
