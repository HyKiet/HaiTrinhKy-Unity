using System.Collections;
using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Máy tính bảng trên bàn chiếu Đại diện phản biện ra giữa phòng: mặt máy bật sáng, luồng sáng tỏa lên, người dựng dần từ chân tới đầu, rút đi thì ngược lại.
    /// Chỉ vẽ theo mức hiện của PhongLuuTru (MucHien), nên gọi HienDoiThu ở đâu cũng khớp.
    /// </summary>
    public class MayChieu : MonoBehaviour
    {
        static readonly Vector3 MatMay = new(.36f, .836f, .625f), ChoNguoi = new(.77f, .12f, 2.35f), CuoiMay = new(.5f, 1.62f, -.5f), CuoiNhin = new(.77f, 1.18f, 2.35f); const float CaoNguoi = 1.8f, MatBan = .82f; const int SoLop = 4;
        PhongLuuTru P; Camera cam; Mesh luoi; Material tia; MeshRenderer veTia, vongMep, quangMay; Light den; BuiVang bui; Renderer may; MaterialPropertyBlock mpb; float bat, dem; readonly Vector3[] dinh = new Vector3[SoLop * 4 + 8];
        /// <summary>Mặt máy bật trước khi có người (đoạn phim), 0..1</summary>
        [System.NonSerialized] public float batTruoc;

        public static MayChieu Lay(SanKhau sk)
        {
            var p = sk.phong; if (p.GetComponentInChildren<MayChieu>(true) is { } cu) return cu; var o = new GameObject("MayChieu").AddComponent<MayChieu>(); o.transform.SetParent(p.transform, false); o.P = p; o.cam = sk.may.Cam; o.mpb = new(); o.may = p.Do("MayTinhBang").GetComponentInChildren<MeshRenderer>();
            o.tia = new Material(Resources.Load<Shader>("HTKTiaChieu")); o.luoi = new Mesh { name = "TiaChieu", hideFlags = HideFlags.HideAndDontSave }; o.luoi.MarkDynamic(); int n = SoLop + 2; var uv = new Vector2[n * 4]; var ix = new int[n * 6]; for (int i = 0; i < n; i++) { uv[i * 4] = new(0, 0); uv[i * 4 + 1] = new(1, 0); uv[i * 4 + 2] = new(0, 1); uv[i * 4 + 3] = new(1, 1); int a = i * 4; new[] { a, a + 2, a + 1, a + 1, a + 2, a + 3 }.CopyTo(ix, i * 6); } o.luoi.vertices = o.dinh; o.luoi.uv = uv; o.luoi.triangles = ix; o.luoi.bounds = new Bounds(new(.5f, 1, 1.5f), new(2.5f, 2.5f, 2.5f)); // máy quay ở trong luồng sáng vẫn phải vẽ
            var g = new GameObject("Tia", typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(o.transform, false); g.GetComponent<MeshFilter>().sharedMesh = o.luoi; o.veTia = g.GetComponent<MeshRenderer>(); o.veTia.sharedMaterial = o.tia; o.veTia.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            MeshRenderer Quang(string ten, Vector3 cho, float to) { var r = Hinh.Tao(ten, Hinh.Tam, sk.vatQuang, Color.white, o.transform); r.transform.localPosition = cho; r.transform.localRotation = Quaternion.Euler(90, 0, 0); r.transform.localScale = Vector3.one * to; r.material.SetColor("_Mau", new Color(.4f, 1.35f, 1.55f)); return r; }
            o.vongMep = Quang("VongMep", ChoNguoi, 1.25f); o.vongMep.material.SetFloat("_Rong", .6f); o.vongMep.material.SetFloat("_Tia", .5f); o.quangMay = Quang("QuangMay", MatMay + Vector3.up * .012f, .8f); o.quangMay.material.SetFloat("_Tia", .7f);
            o.den = new GameObject("Den", typeof(Light)).GetComponent<Light>(); o.den.transform.SetParent(o.transform, false); o.den.transform.localPosition = MatMay + new Vector3(.02f, .30f, .06f); o.den.type = LightType.Point; o.den.color = new Color(.45f, .95f, 1); o.den.range = 2.2f; o.den.shadows = LightShadows.None; o.bui = BuiVang.Tao(sk, o.transform, new Color(.5f, 1.5f, 1.7f)); o.LateUpdate(); return o;
        }
        void OnDestroy() { if (luoi) Destroy(luoi); if (tia) Destroy(tia); }

        void LateUpdate()
        {
            float h = P.MucHien, dt = Mathf.Min(Time.deltaTime, .05f); bool dung = h > .001f && h < .999f; bat = Mathf.MoveTowards(bat, h > .001f ? 1 : batTruoc, dt * 3.2f); bool co = bat > .001f && transform.lossyScale.x < 1.5f;
            veTia.enabled = quangMay.enabled = den.enabled = co; vongMep.enabled = co && dung; float nhay = .92f + .08f * Mathf.Sin(Time.time * 37) * Mathf.Sin(Time.time * 13);
            if (P.CoDien || co) { mpb.SetColor("_BaseColor", Color.Lerp(P.CoDien ? new Color(1.5f, 1.35f, 1.1f) : new Color(.05f, .06f, .08f), new Color(.75f, 1.7f, 1.9f), bat)); may.SetPropertyBlock(co ? mpb : null, 1); } if (!co) return;
            float manh = bat * nhay * (h < .001f ? .35f : dung ? 1 : .26f); tia.SetFloat("_Manh", manh); quangMay.material.SetFloat("_Manh", bat * nhay * (dung || h < .001f ? 1 : .5f)); den.intensity = bat * nhay * (dung ? 1.1f : .55f);
            // Luồng sáng quét theo mép đang dựng: đáy ở mặt bàn, đỉnh ở chỗ vừa dựng tới
            float mep = ChoNguoi.y + CaoNguoi * Mathf.Clamp01(h * 1.22f - .11f), dinhCao = h < .001f ? MatBan + .12f : Mathf.Max(mep, MatBan + .06f), rong = h < .001f ? .16f : .36f; Vector3 a = MatMay, b = new(ChoNguoi.x, 0, h < .001f ? 1.2f : ChoNguoi.z - .02f); if (h < .001f) b.x = .46f; int k = 0;
            void To(Vector3 p0, Vector3 p1, Vector3 q0, Vector3 q1) { dinh[k++] = p0; dinh[k++] = p1; dinh[k++] = q0; dinh[k++] = q1; }
            for (int i = 0; i < SoLop; i++) { float s = i / (SoLop - 1f), z = Mathf.Lerp(.08f, -.08f, s), y = Mathf.Lerp(MatBan, dinhCao, s); To(a + new Vector3(-.12f, 0, z), a + new Vector3(.12f, 0, z), new(b.x - rong, y, b.z), new(b.x + rong, y, b.z)); }
            for (int i = -1; i < 2; i += 2) To(a + new Vector3(.12f * i, 0, .08f), a + new Vector3(.12f * i, 0, -.08f), new(b.x + rong * i, MatBan, b.z), new(b.x + rong * i, dinhCao, b.z)); luoi.SetVertices(dinh);
            if (!dung) return; vongMep.transform.localPosition = new(ChoNguoi.x, mep, ChoNguoi.z); vongMep.material.SetFloat("_Manh", 1.5f * nhay * Mathf.Clamp01(h * 8) * Mathf.Clamp01((1 - h) * 8));
            for (dem += dt * 70; dem > 1; dem--) { var tu = MatMay + new Vector3(Random.Range(-.1f, .1f), .01f, Random.Range(-.07f, .07f)); var toi = new Vector3(ChoNguoi.x + Random.Range(-.3f, .3f), Mathf.Lerp(MatBan, dinhCao, Random.value), ChoNguoi.z); bui.Phun(transform.TransformPoint(tu), 1, .01f, (toi - tu) * 1.5f, .05f, .009f, .75f, 0, .1f); if (Random.value < .4f) bui.Phun(transform.TransformPoint(new(ChoNguoi.x + Random.Range(-.3f, .3f), mep, ChoNguoi.z + Random.Range(-.18f, .1f))), 1, .02f, Vector3.up * .35f, .15f, .010f, .7f); }
        }

        /// <summary>Máy tính bảng rung lên, bật sáng rồi chiếu người ra; khung cuối là góc nhìn lúc đối thoại (NhinCuoi)</summary>
        public static IEnumerator Hien(SanKhau sk, KhungPhim k)
        {
            const float LucBat = .75f, LucChieu = 1.55f, Dai = 3.75f; var P = sk.phong; var c = sk.may.Cam; var o = Lay(sk); float t = 0; int tieng = 0; var ng = P.nguoi; float n = 0; var may = P.Do("MayTinhBang"); var goc = may.localPosition; var quay = may.localRotation;
            var duong = new[] { MocMay.Tu(c, 0, 1.6f), new(1.05f, new(.70f, 1.38f, .06f), new(.38f, .84f, .64f), 34), new(1.75f, new(.66f, 1.44f, -.08f), new(.44f, .94f, .90f), 38), new(Dai, CuoiMay, CuoiNhin, 42) }; P.Phim(cam => MocMay.Dat(cam, t, duong, .003f)); P.HienNguoi(false); ng.rig.them = r => r.Pha("Head", 1, Mathf.Lerp(.30f, -.02f, n), Mathf.Lerp(0, .25f, n));
            while (t < Dai && !k.Nhanh)
            {
                t += Mathf.Min(Time.deltaTime, .05f * Mathf.Max(1, Time.timeScale)); (float, string, float, float)[] ds = { (.30f, "click", .5f, 1.5f), (.52f, "click", .5f, 1.5f), (LucBat, "pop", .6f, 1.4f), (LucChieu, "rise", .7f, 1.15f), (LucChieu + .1f, "wave", .30f, 1.5f), (Dai - .55f, "stamp", .25f, 1.6f) }; while (tieng < ds.Length && t >= ds[tieng].Item1) { var d = ds[tieng++]; sk.am.Sfx(d.Item2, d.Item3, d.Item4); }
                float rung = t < LucBat ? Mathf.Max(0, Mathf.Sin(t * 95)) * (t % .5f < .28f ? 1 : 0) : 0; may.localPosition = goc + new Vector3(rung * .0035f, 0, 0); may.localRotation = quay * Quaternion.Euler(0, rung * .9f, 0); if (t > LucBat) o.batTruoc = 1; if (t > LucChieu) { P.HienDoiThu(true); n = Mathf.Lerp(n, 1, 1 - Mathf.Exp(-4 * Time.deltaTime)); } yield return null;
            }
            may.localPosition = goc; may.localRotation = quay; ng.rig.them = null; P.HienDoiThu(true, k.Nhanh); o.batTruoc = 0; P.CanVat(CuoiMay, CuoiNhin, 42);
            P.HienNguoi(false);
        }
    }
}
