using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Khép vành rạn trên sa bàn: sáu cờ mốc cắm xuống trong cột sáng, một đốm sáng chạy men theo vành rạn thật kéo thành đường vàng, quạt sáng quét theo khắp lòng rạn.
    /// Chạm lại điểm đầu thì cả vành bừng lên một nhịp rồi dịu, còn lại đường sáng mảnh. SanKhau.SangVanhRan tạo; đổi cảnh là mất theo đồ tạm.
    /// </summary>
    public class VanhSang : MonoBehaviour
    {
        const float LucCo = .55f, CachCo = .24f, LucChay = 2.25f, DaiChay = 2.1f, Cao = .012f, Co = .032f; public const float LucKhep = LucChay + DaiChay, LucNoi = LucKhep + 1.0f;
        SanKhau sk; Transform[] co; MeshRenderer[] cot; float[] cho, sang; bool[] cam, cham; MeshRenderer duong, quat, no, dom; readonly List<(MeshRenderer r, float luc)> gon = new(); BuiVang bui; List<Vector3> vanh; Vector3 giua; float t, dem; bool khep;

        public static VanhSang Tao(SanKhau sk, Transform cha, IList<Vector2> vanhWeb, IList<Vector2> diem, GameObject mauCo)
        {
            var o = new GameObject("VanhSang").AddComponent<VanhSang>(); o.transform.SetParent(cha, false); o.sk = sk; Vector3 W(Vector2 p, float y = Cao) => Web.T3(p.x, SanKhau.SEA + y, p.y); int n = vanhWeb.Count, dau = Gan(vanhWeb, diem[0]); o.vanh = Enumerable.Range(0, n).Select(i => W(vanhWeb[(i + dau) % n])).ToList(); o.giua = o.vanh.Aggregate(Vector3.zero, (a, p) => a + p) / n;
            o.duong = VetSang.Duong(o.transform, o.vanh, Vector3.up, .036f, true, .06f); o.quat = VetSang.Quat(o.transform, o.giua, o.vanh, .03f); o.quat.sharedMaterial.SetFloat(VetSang.Manh, .8f); o.quat.sharedMaterial.SetColor(VetSang.Mau, new Color(.50f, 1.15f, .92f)); o.bui = BuiVang.Tao(sk, o.transform, new Color(1.6f, 1.05f, .42f)); int m = diem.Count; o.co = new Transform[m]; o.cot = new MeshRenderer[m]; o.cho = new float[m]; o.sang = new float[m]; o.cam = new bool[m]; o.cham = new bool[m];
            for (int i = 0; i < m; i++)
            {
                o.cho[i] = ((Gan(vanhWeb, diem[i]) - dau + n) % n) / (float)n; o.cot[i] = VetSang.Cot(o.transform, W(diem[i], 0), .10f, .62f, .02f); var c = Instantiate(mauCo, o.transform).transform; c.gameObject.SetActive(false); foreach (var cc in c.GetComponentsInChildren<Collider>()) Destroy(cc); c.localPosition = W(diem[i], 0); c.localRotation = Quaternion.Euler(0, 200 + 37 * i, 0) * mauCo.transform.localRotation; c.localScale = Vector3.one * Co; o.co[i] = c;
            }
            o.dom = Hinh.Tao("Dom", Hinh.Tam, sk.vatQuang, Color.white, o.transform); o.dom.material.SetColor("_Mau", new Color(1.8f, 1.25f, .55f)); o.dom.material.SetFloat("_Tia", .6f); o.dom.material.SetFloat("_Manh", 1.6f); o.dom.gameObject.SetActive(false);
            // Lúc khép: chính hình vành rạn nở ra ngoài rồi tan, không phải một vòng tròn chung chung
            o.no = VetSang.Duong(o.transform, o.vanh.Select(p => p - o.giua).ToList(), Vector3.up, .05f, true, .06f); o.no.transform.localPosition = o.giua; o.no.sharedMaterial.SetFloat(VetSang.Toi, 1); o.no.gameObject.SetActive(false); return o;
        }
        static int Gan(IList<Vector2> ds, Vector2 p) { int hay = 0; for (int i = 1; i < ds.Count; i++) if ((ds[i] - p).sqrMagnitude < (ds[hay] - p).sqrMagnitude) hay = i; return hay; }
        void Gon(Vector3 cho, float to) { var r = Hinh.Tao("Gon", Hinh.Vong(.92f), sk.vatMo, Web.Mau("#ffe2a0", .9f), transform); r.transform.localPosition = new(cho.x, SanKhau.SEA + .022f, cho.z); r.transform.localScale = Vector3.one * .01f; r.name = to.ToString("F2", System.Globalization.CultureInfo.InvariantCulture); gon.Add((r, t)); co_.Add(to); }
        readonly List<float> co_ = new();

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, .05f * Mathf.Max(1, Time.timeScale)); t += dt; var c = sk.may.Cam; if (t < LucNoi) sk.may.dPhuong += dt * .055f;
            for (int i = 0; i < co.Length; i++)
            {
                float s = t - LucCo - i * CachCo; if (s < 0) continue; if (!co[i].gameObject.activeSelf) { co[i].gameObject.SetActive(true); sang[i] = 1; } var p = co[i].localPosition; float roi = Mathf.Clamp01(s / .30f), nay = s > .30f ? Mathf.Exp(-(s - .30f) * 7) * Mathf.Abs(Mathf.Sin((s - .30f) * 15)) : 0;
                p.y = SanKhau.SEA - .004f + .34f * (1 - roi * roi) + .035f * nay + (s > 1 ? .004f * Mathf.Sin(t * 2.4f + i) : 0); co[i].localPosition = p; co[i].localScale = Vector3.one * (Co * Mathf.SmoothStep(0, 1, s / .16f) * (1 + .25f * (cham[i] ? sang[i] : 0)));
                if (roi >= 1 && !cam[i]) { cam[i] = true; sk.am.Sfx("pop", .7f, .85f + .08f * i); Gon(p, .13f); Gon(p, .075f); bui.Phun(transform.TransformPoint(new(p.x, SanKhau.SEA + .02f, p.z)), 16, .01f, Vector3.up * .22f, .16f, .0045f, .8f, -.25f); }
                if (cam[i]) sang[i] = Mathf.MoveTowards(sang[i], 0, dt * .85f); VetSang.Xoay(cot[i].transform, c); cot[i].sharedMaterial.SetFloat(VetSang.Manh, .10f + 1.25f * sang[i] * Mathf.Clamp01(s / .2f)); cot[i].enabled = true;
            }
            float u = Mathf.Clamp01((t - LucChay) / DaiChay), e = u * u * (3 - 2 * u); bool chay = t > LucChay && !khep; duong.sharedMaterial.SetFloat(VetSang.Toi, t < LucChay ? 0 : u >= 1 ? 1 : e * .998f); quat.sharedMaterial.SetFloat(VetSang.Toi, t < LucChay ? 0 : u >= 1 ? 1 : e * .998f); duong.enabled = quat.enabled = t > LucChay;
            if (chay)
            {
                float f = e * vanh.Count; int a = (int)f; var p = Vector3.Lerp(vanh[a % vanh.Count], vanh[(a + 1) % vanh.Count], f - a) + Vector3.up * .028f; if (!dom.gameObject.activeSelf) { dom.gameObject.SetActive(true); sk.am.Sfx("wave", .4f, 1.25f); } dom.transform.localPosition = p; dom.transform.rotation = c.transform.rotation; dom.transform.localScale = Vector3.one * (.20f + .02f * Mathf.Sin(t * 18)); for (dem += dt * 90; dem > 1; dem--) bui.Phun(transform.TransformPoint(p), 1, .008f, Vector3.up * .05f, .05f, .0042f, .8f, .02f);
                for (int i = 0; i < co.Length; i++) if (!cham[i] && e >= cho[i]) { cham[i] = true; sang[i] = .8f; sk.am.Sfx("click", .7f, .9f + .1f * i); Gon(co[i].localPosition, .10f); }
                if (u >= 1)
                {
                    khep = true; dom.gameObject.SetActive(false); no.gameObject.SetActive(true); sk.am.Sfx("ok"); sk.am.Sfx("rise", .55f, 1.1f); for (int i = 0; i < co.Length; i++) { sang[i] = 1; } for (int i = 0; i < vanh.Count; i += 2) bui.Phun(transform.TransformPoint(vanh[i]), 2, .012f, Vector3.up * .20f, .07f, .0050f, 1.5f, -.03f);
                }
            }
            if (khep) { float s = t - LucKhep; float loe = 1.6f * Mathf.Exp(-s * 2.1f); duong.sharedMaterial.SetFloat(VetSang.Loe, loe); quat.sharedMaterial.SetFloat(VetSang.Loe, loe * .55f); float l = Mathf.Clamp01(s / 1.6f), x = 1 - (1 - l) * (1 - l) * (1 - l); no.transform.localScale = new(1 + .75f * x, 1, 1 + .75f * x); no.sharedMaterial.SetFloat(VetSang.Manh, 1.3f * (1 - l) * (1 - l)); if (l >= 1) no.gameObject.SetActive(false); duong.sharedMaterial.SetFloat(VetSang.Manh, .92f + .10f * Mathf.Sin(t * 1.8f)); }
            for (int i = gon.Count - 1; i >= 0; i--) { var (r, luc) = gon[i]; float s = (t - luc) / 1.1f; if (s >= 1) { Destroy(r.gameObject); gon.RemoveAt(i); co_.RemoveAt(i); continue; } r.transform.localScale = Vector3.one * Mathf.Lerp(.012f, co_[i], 1 - (1 - s) * (1 - s)); r.material.SetColor("_BaseColor", Web.Mau("#ffe2a0", .75f * (1 - s) * (1 - s))); }
        }
    }
}
