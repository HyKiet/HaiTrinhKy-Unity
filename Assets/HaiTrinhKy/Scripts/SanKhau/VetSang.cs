using System.Collections.Generic;
using UnityEngine;

namespace HTK
{
    /// <summary>Dựng các nét sáng dùng HTK/VetSang: đường sáng theo một dãy điểm, quạt sáng trong một vành, cột sáng đứng. Mỗi thứ một lưới nhỏ, không đổ bóng.</summary>
    public static class VetSang
    {
        static readonly int Kieu = Shader.PropertyToID("_Kieu"), Nhac = Shader.PropertyToID("_Nhac"); public static readonly int Toi = Shader.PropertyToID("_Toi"), Loe = Shader.PropertyToID("_Loe"), Manh = Shader.PropertyToID("_Manh"), Mau = Shader.PropertyToID("_Mau");
        static Material Vl(int kieu, float nhac, float toi) { var m = new Material(Resources.Load<Shader>("HTKVetSang")); m.SetFloat(Kieu, kieu); m.SetFloat(Nhac, nhac); m.SetFloat(Toi, toi); return m; }
        static MeshRenderer Vat(string ten, Transform cha, Mesh m, Material vl)
        {
            var g = new GameObject(ten, typeof(MeshFilter), typeof(MeshRenderer), typeof(DonLuoi)); g.transform.SetParent(cha, false); g.GetComponent<MeshFilter>().sharedMesh = m; var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = vl; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; return r;
        }
        /// <summary>Đường sáng qua các điểm (tọa độ của cha). phap: mặt phẳng nét vẽ nằm trên đó; nua: nửa bề rộng kể cả quầng; kin: nối điểm cuối về điểm đầu</summary>
        public static MeshRenderer Duong(Transform cha, IList<Vector3> p, Vector3 phap, float nua, bool kin, float nhac)
        {
            int n = p.Count, m = kin ? n + 1 : n; var v = new Vector3[m * 2]; var uv = new Vector2[m * 2]; var ix = new int[(m - 1) * 6]; Vector3 P(int i) => kin ? p[(i % n + n) % n] : p[Mathf.Clamp(i, 0, n - 1)];
            for (int i = 0; i < m; i++) { var b = Vector3.Cross(phap, (P(i + 1) - P(i - 1)).normalized) * nua; v[i * 2] = P(i) - b; v[i * 2 + 1] = P(i) + b; uv[i * 2] = new(i / (m - 1f), 0); uv[i * 2 + 1] = new(i / (m - 1f), 1); if (i < m - 1) { int a = i * 2; new[] { a, a + 1, a + 2, a + 2, a + 1, a + 3 }.CopyTo(ix, i * 6); } }
            return Vat("DuongSang", cha, new Mesh { name = "DuongSang", vertices = v, uv = uv, triangles = ix }, Vl(0, nhac, 0));
        }
        /// <summary>Quạt sáng lấp trong vành khép kín</summary>
        public static MeshRenderer Quat(Transform cha, Vector3 tam, IList<Vector3> p, float nhac)
        {
            int n = p.Count, m = n + 1; var v = new Vector3[m * 2]; var uv = new Vector2[m * 2]; var ix = new int[n * 3]; for (int i = 0; i < m; i++) { v[i * 2] = tam; v[i * 2 + 1] = p[i % n]; uv[i * 2] = new(i / (float)n, 0); uv[i * 2 + 1] = new(i / (float)n, 1); if (i < n) { ix[i * 3] = i * 2; ix[i * 3 + 1] = i * 2 + 1; ix[i * 3 + 2] = i * 2 + 3; } }
            return Vat("QuatSang", cha, new Mesh { name = "QuatSang", vertices = v, uv = uv, triangles = ix }, Vl(1, nhac, 0));
        }
        /// <summary>Cột sáng đứng, chân ở gốc; gọi Xoay mỗi khung để quay mặt về máy quay</summary>
        public static MeshRenderer Cot(Transform cha, Vector3 cho, float rong, float cao, float nhac)
        {
            var r = Vat("CotSang", cha, new Mesh { name = "CotSang", vertices = new Vector3[] { new(-rong / 2, 0), new(rong / 2, 0), new(-rong / 2, cao), new(rong / 2, cao) }, uv = new Vector2[] { new(0, 0), new(1, 0), new(0, 1), new(1, 1) }, triangles = new[] { 0, 2, 1, 1, 2, 3 } }, Vl(2, nhac, 1)); r.transform.localPosition = cho; r.sharedMaterial.SetFloat(Manh, 0); return r;
        }
        public static void Xoay(Transform cot, Camera c) { var d = cot.position - c.transform.position; d.y = 0; if (d.sqrMagnitude > 1e-6f) cot.rotation = Quaternion.LookRotation(d); }
    }
}
