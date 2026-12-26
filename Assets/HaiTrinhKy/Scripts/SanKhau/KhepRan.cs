using System.Collections;
using System.Linq;
using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Vừa đo xong mỏm rạn thứ sáu: sáu mốc dưới đáy lần lượt dựng cột sáng lên khỏi mặt nước, một nét vàng nối chúng lại, rồi máy quay lượn lên ghe nơi Cai thuyền và người bạn đường giơ tay mừng.
    /// Khung cuối loá vàng, nối sang sa bàn (VanhSang).
    /// </summary>
    public class KhepRan
    {
        readonly SanKhau sk; readonly MatCat mc; readonly Vector2[] mom;
        public KhepRan(SanKhau sk, MatCat mc, Vector2[] mom) { this.sk = sk; this.mc = mc; this.mom = mom.OrderBy(m => m.x).ToArray(); }
        static float M(float a, float b, float x) => Mathf.SmoothStep(0, 1, (x - a) / (b - a));

        public IEnumerator Chay(KhungPhim k)
        {
            const float Dai = 4.7f, Cach = .17f, LucNoi = .55f; var c = sk.may.Cam; float t = 0; int keu = 0; mc.CatDo(); var goc = new GameObject("KhepRan").transform; goc.SetParent(mc.goc, false); int n = mom.Length; var cho = mom.Select(m => mc.Cho(m.x, m.y - .2f, .9f)).ToArray(); var cot = cho.Select(p => VetSang.Cot(goc, p, 5.2f, 21, 0)).ToArray(); var bui = BuiVang.Tao(sk, goc, new Color(1.6f, 1.05f, .42f));
            var diem = new System.Collections.Generic.List<Vector3>(); for (int i = 0; i < n - 1; i++) for (int j = 0; j < 14; j++) { float s = j / 14f; diem.Add(Vector3.Lerp(cho[i], cho[i + 1], s) + Vector3.up * (1.9f * Mathf.Sin(s * Mathf.PI))); } diem.Add(cho[^1]); var noi = VetSang.Duong(goc, diem, Vector3.back, .85f, false, 0);
            var doan = ThuyenVien.Len(sk); var nguoi = doan.GetComponentsInChildren<NpcPose>(); var quay = nguoi.Select(p => p.transform.localRotation).ToArray(); (Vector3 p, Quaternion q, float g) dau = (c.transform.position, c.transform.rotation, c.fieldOfView); var datCu = sk.may.tuDat;
            sk.may.tuDat = cam =>
            {
                // Lúc đầu lùi ra một chút cho thấy cả dãy mốc, rồi lượn lên sát mạn ghe
                var g = nguoi.Aggregate(Vector3.zero, (a, p) => a + p.transform.position) / nguoi.Length; float e = M(1.55f, 3.35f, t), lui = M(0, 1.3f, t) * (1 - e); var toi = g + Web.T3(new Vector3(3.6f - .5f * (t - 3), 3.0f, 10.2f)); var qToi = Quaternion.LookRotation(g + Vector3.up * 1.15f - toi);
                cam.transform.SetPositionAndRotation(Vector3.Lerp(dau.p - dau.q * Vector3.forward * (7 * lui), toi, e) + Vector3.up * (3 * Mathf.Sin(e * Mathf.PI)), Quaternion.Slerp(dau.q, qToi, e)); cam.fieldOfView = Mathf.Lerp(dau.g, 34, e);
            };
            while (t < Dai && !k.Nhanh)
            {
                t += Mathf.Min(Time.deltaTime, .05f * Mathf.Max(1, Time.timeScale)); float toiNoi = M(LucNoi, LucNoi + 1.35f, t); noi.sharedMaterial.SetFloat(VetSang.Toi, toiNoi >= 1 ? 1 : toiNoi * .998f); noi.sharedMaterial.SetFloat(VetSang.Loe, 1.3f * Mathf.Exp(-Mathf.Max(0, t - LucNoi - 1.35f) * 2) * (toiNoi >= 1 ? 1 : 0));
                for (int i = 0; i < n; i++) { float s = t - .12f - i * Cach; if (s < 0) continue; if (keu == i) { keu++; sk.am.Sfx("pop", .7f, .85f + .09f * i); bui.Phun(cho[i], 26, .4f, Vector3.up * 5, 2.4f, .13f, 1.3f, -1.5f); } VetSang.Xoay(cot[i].transform, c); cot[i].sharedMaterial.SetFloat(VetSang.Manh, Mathf.Clamp01(s / .18f) * (.42f + .9f * Mathf.Exp(-s * 1.6f))); cot[i].transform.localScale = new(1, Mathf.SmoothStep(0, 1, s / .4f), 1); }
                if (keu == n && t > LucNoi + 1.35f) { keu++; sk.am.Sfx("ok"); sk.am.Sfx("rise", .5f, 1.1f); }
                if (t > 1.7f) for (int i = 0; i < nguoi.Length; i++) { var p = nguoi[i].transform; var d = c.transform.position - p.position; d.y = 0; p.rotation = Quaternion.Slerp(p.rotation, Quaternion.LookRotation(d) * Quaternion.Euler(0, i == 0 ? 16 : -16, 0), 1 - Mathf.Exp(-5 * Time.deltaTime)); if (t > 2.1f + i * .25f) nguoi[i].dang.Lam(DangLam.Kieu.Mung); }
                k.Loa(M(Dai - .5f, Dai - .04f, t), Web.Mau("#ffd790")); yield return null;
            }
            k.Loa(1, Web.Mau("#ffd790")); for (int i = 0; i < nguoi.Length; i++) { nguoi[i].dang.Lam(DangLam.Kieu.Khong); nguoi[i].transform.localRotation = quay[i]; } sk.may.tuDat = datCu; if (goc) Object.Destroy(goc.gameObject);
        }
    }
}
