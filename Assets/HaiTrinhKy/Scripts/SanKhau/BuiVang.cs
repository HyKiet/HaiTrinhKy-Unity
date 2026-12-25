using UnityEngine;
using UnityEngine.Rendering;

namespace HTK
{
    /// <summary>
    /// Bụi sáng cho các đoạn chuyển cảnh: phun từng nhúm tại một chỗ, hạt bay, chậm dần rồi tắt. Cả đám nằm chung một lưới, một lượt vẽ; không có hạt nào thì không tốn gì.
    /// Dùng: var b = BuiVang.Tao(sk, cha, mau); b.Phun(chỗ, 20, ...). Hủy vật cha là hết.
    /// </summary>
    public class BuiVang : MonoBehaviour
    {
        struct H { public Vector3 p, v; public float t, doi, co, nang, can; }
        const int So = 420; readonly H[] h = new H[So]; readonly Vector3[] dinh = new Vector3[So * 4]; int ke; float het; Mesh luoi; Material vl; Camera cam;

        public static BuiVang Tao(SanKhau sk, Transform cha, Color mau, float manh = 1.5f)
        {
            var b = new GameObject("BuiVang").AddComponent<BuiVang>(); b.transform.SetParent(cha, false); b.cam = sk.may.Cam; b.vl = new Material(sk.vatQuang); b.vl.SetFloat("_Tia", 0); b.vl.SetFloat("_Manh", manh); b.vl.SetColor("_Mau", mau); return b;
        }
        void OnDestroy() { if (vl) Destroy(vl); if (luoi) Destroy(luoi); }
        /// <summary>toa: rải quanh chỗ phun (mét); toc: hướng bay chung; tan: tốc độ bay tản; co: cỡ hạt; doi: sống bao lâu; nang: bay lên (âm là rơi); can: sức cản</summary>
        public void Phun(Vector3 cho, int n, float toa, Vector3 toc, float tan, float co, float doi, float nang = 0, float can = 1.4f)
        {
            for (int i = 0; i < n; i++) { float d = doi * Random.Range(.6f, 1.3f); h[ke] = new H { p = cho + Random.insideUnitSphere * toa, v = toc + Random.insideUnitSphere * tan, doi = d, co = co * Random.Range(.5f, 1.4f), nang = nang, can = can }; ke = (ke + 1) % So; het = Mathf.Max(het, Time.time + d); }
        }
        void LateUpdate()
        {
            if (Time.time > het) return; float dt = Mathf.Min(Time.deltaTime, .05f); Vector3 p = cam.transform.right, l = cam.transform.up;
            if (!luoi)
            {
                luoi = new Mesh { name = "BuiVang", hideFlags = HideFlags.HideAndDontSave }; luoi.MarkDynamic(); var uv = new Vector2[So * 4]; var ix = new int[So * 6]; for (int i = 0; i < So; i++) { for (int j = 0; j < 4; j++) uv[i * 4 + j] = new(j & 1, j >> 1); int o = i * 4; new[] { o, o + 1, o + 2, o + 2, o + 1, o + 3 }.CopyTo(ix, i * 6); }
                luoi.vertices = dinh; luoi.uv = uv; luoi.SetIndices(ix, MeshTopology.Triangles, 0, false);
            }
            for (int i = 0; i < So; i++)
            {
                ref var x = ref h[i]; float co = 0; if (x.t < x.doi) { x.t += dt; x.v = x.v * Mathf.Exp(-x.can * dt) + Vector3.up * (x.nang * dt); x.p += x.v * dt; float s = Mathf.Clamp01(x.t / x.doi); co = x.co * Mathf.Min(1, s * 8) * (1 - s * s) * (.75f + .25f * Mathf.Sin(x.t * 17 + i)); }
                for (int j = 0; j < 4; j++) dinh[i * 4 + j] = co <= 0 ? Vector3.zero : x.p + ((j & 1) * 2 - 1) * co * p + ((j >> 1) * 2 - 1) * co * l;
            }
            luoi.SetVertices(dinh); Graphics.RenderMesh(new RenderParams(vl) { worldBounds = new Bounds(cam.transform.position, Vector3.one * 400), shadowCastingMode = ShadowCastingMode.Off }, luoi, 0, Matrix4x4.identity);
        }
    }
}
