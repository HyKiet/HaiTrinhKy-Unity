using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Con số khối nổi trong tủ kính. Đang soi: bụi vàng xoáy vào, số lấm tấm. Soi đủ: số cháy sáng hiện ra, hào quang bừng, bụi tung rồi lơ lửng mãi.
    /// PhongBuilder đặt sẵn trong tủ; SoiPhong gọi Tu và Mo.
    /// </summary>
    public class SoHien : MonoBehaviour
    {
        public Renderer so, quang; public Light den; public Material vatDom; /// <summary>Cỡ khi đã yên chỗ, và cỡ lúc bừng lên giữa tủ</summary>
        public float coYen = 1, coBung = 1.2f, cao = .36f, coQuang = 1;
        /// <summary>Mức đang tụ, 0..1</summary>
        [System.NonSerialized] public float tu;
        float tuEm, moLuc = -1; Vector3 goc, choYen; const float Giu = 1.9f, Lang = .9f; /// <summary>Đang bừng giữa tủ (1) hay đã lắng xuống chân tủ (0)</summary>
        public float Bung => DaMo ? 1 - Mathf.SmoothStep(0, 1, (Time.time - moLuc - Giu) / Lang) : 0; MaterialPropertyBlock a, b; Material dom; const int N = 110; readonly Matrix4x4[] mt = new Matrix4x4[N]; static readonly int Tu = Shader.PropertyToID("_Tu"), Mo_ = Shader.PropertyToID("_Mo"), Manh = Shader.PropertyToID("_Manh"), Loang = Shader.PropertyToID("_Loang"), Toi = Shader.PropertyToID("_Toi");
        public bool DaMo => moLuc >= 0;
        /// <summary>Tạo lúc chạy, ngoài tủ kính: khoi là tên khối số trong doDao, co là cỡ khi đã yên chỗ</summary>
        public static SoHien Tao(SanKhau sk, string khoi, Transform cha, Vector3 cho, float co)
        {
            var o = new GameObject("So" + khoi); o.SetActive(false); o.transform.SetParent(cha, false); o.transform.localPosition = cho; var c = o.AddComponent<SoHien>(); var h = Instantiate(System.Array.Find(sk.doDao, g => g.name == khoi), o.transform); h.transform.localRotation = Quaternion.identity; c.so = h.GetComponentInChildren<Renderer>(); c.so.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var q = Hinh.Tao("HaoQuang", Hinh.Tam, sk.vatQuang, Color.white, o.transform); q.transform.localPosition = new(0, 0, -.04f); c.quang = q; c.coQuang = co; c.den = new GameObject("DenSo", typeof(Light)).GetComponent<Light>(); c.den.transform.SetParent(o.transform, false); c.den.transform.localPosition = new(0, .1f, .12f); c.den.color = Web.Mau("#FFC060"); c.den.range = 1.5f; c.den.shadows = LightShadows.None; c.vatDom = sk.vatSang; c.coYen = c.coBung = co; c.cao = .12f; o.SetActive(true); return c;
        }
        void Awake() { a = new(); b = new(); goc = so.transform.localPosition; choYen = transform.localPosition; dom = new Material(vatDom) { enableInstancing = true }; dom.SetColor("_BaseColor", new Color(3.2f, 1.9f, .7f)); }
        void OnDestroy() { if (dom) Destroy(dom); }
        public void Dat(bool mo) { tu = tuEm = 0; moLuc = mo ? Time.time - 20 : -1; }
        public void Mo() { if (!DaMo) moLuc = Time.time; }
        void Update()
        {
            float t = Time.time, m = DaMo ? t - moLuc : -1; tuEm = Mathf.MoveTowards(tuEm, DaMo ? 1 : tu, Time.deltaTime * (tu > tuEm ? 3 : 1.4f)); bool co = DaMo || tuEm > .01f; so.enabled = quang.enabled = co; den.enabled = co; if (!co) return;
            float len = DaMo ? Mathf.SmoothStep(0, 1, m / .5f) * Bung : 0; transform.localPosition = choYen + Vector3.up * (cao * len); quang.transform.localScale = new Vector3(1.25f, 1.05f, 1) * (coQuang * (1 + .5f * len));
            a.SetFloat(Tu, tuEm); a.SetFloat(Mo_, m); so.SetPropertyBlock(a); float bung = DaMo ? Mathf.Exp(-m * 1.5f) : 0; b.SetFloat(Manh, DaMo ? .24f + .05f * Mathf.Sin(t * 1.9f) + .5f * len + 1.3f * bung : tuEm * .30f); b.SetFloat(Loang, DaMo && m < 1.3f ? 1 - Mathf.Pow(1 - m / 1.3f, 2) : 0); b.SetFloat(Toi, .86f * len); quang.SetPropertyBlock(b);
            den.intensity = DaMo ? .55f + .8f * bung : tuEm * .6f; so.transform.localPosition = goc + Vector3.up * (.012f * Mathf.Sin(t * 1.4f)); so.transform.localScale = Vector3.one * (DaMo ? Mathf.Lerp(coYen, coBung, len) * (1 + .12f * Mathf.Sin(Mathf.Clamp01(m / .8f) * Mathf.PI)) : coYen);
            for (int i = 0; i < N; i++)
            {
                float h1 = Mathf.Repeat(i * .6180f, 1), h2 = Mathf.Repeat(i * .7548f, 1), h3 = Mathf.Repeat(i * .5698f, 1), g = h1 * 6.283f, co_; Vector3 p;
                if (!DaMo) { float u = Mathf.Repeat(t * (.5f + h2 * .4f) + h3, 1), r = .5f * (1 - u) * (1 - u) + .02f; g += u * 4.5f; p = new(Mathf.Cos(g) * r, Mathf.Sin(g) * r * .8f, (h2 - .5f) * .12f); co_ = tuEm * Mathf.Sin(u * Mathf.PI) * .006f; }
                else if (m < 1.5f) { float u = 1 - Mathf.Pow(1 - m / 1.5f, 3); p = new(Mathf.Cos(g) * u * (.2f + .38f * h2), Mathf.Sin(g) * u * (.14f + .34f * h3) - m * m * .03f, -(.02f + .1f * h2)); co_ = .008f * (1 - m / 1.5f) + .0012f; }
                else { float u = Mathf.Repeat(t * (.07f + .06f * h2) + h3, 1); p = new((h1 - .5f) * .86f + .02f * Mathf.Sin(t + i), -.2f + u * .62f, (h2 - .5f) * .14f - .03f); co_ = i % 3 == 0 ? .0038f * Mathf.Sin(u * Mathf.PI) * (.6f + .4f * Mathf.Sin(t * 5 + i)) * Mathf.Clamp01(m - 1.4f) : 0; }
                mt[i] = Matrix4x4.TRS(transform.TransformPoint(p), Quaternion.identity, Vector3.one * Mathf.Max(co_, 0));
            }
            Graphics.RenderMeshInstanced(new RenderParams(dom) { worldBounds = new Bounds(transform.position, Vector3.one * 3) }, Hinh.Cau, 0, mt, N);
        }
    }
}
