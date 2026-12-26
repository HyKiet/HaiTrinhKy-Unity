using System.Collections.Generic;
using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Luồng gió quanh người đo gió: thổi từ sau lưng tới, rẽ qua người rồi uốn dần về bên trái, cuộn xoáy vào tâm bão. Người chơi thấy tận mắt vì sao quay lưng về phía gió thì tâm bão ở bên tay trái (bắc bán cầu, gió xoáy ngược chiều kim đồng hồ).
    /// </summary>
    public class LuongBao : MonoBehaviour
    {
        const int SoDai = 18, SoDiem = 48; const float R = 62, Truoc = .42f, Sau = 1.55f;
        /// <summary>Đầu kia của luồng gió lệch về phía xuôi gió chừng này mét so với người đo; máy quay đứng ở đó thì thấy gió cuộn thẳng vào mắt bão</summary>
        public const float LechTam = 22;
        /// <summary>Phần đường ứng với chỗ người đứng</summary>
        public const float ChoNguoi = Truoc / (Truoc + Sau);
        /// <summary>Muốn dải gió hiện tới đâu (1 là tới tâm bão) và rõ cỡ nào</summary>
        [System.NonSerialized] public float muonDau, muonManh; float dau, manh; MeshRenderer ve; Material vl;

        public static LuongBao Tao(Transform cha) { var o = new GameObject("LuongBao").AddComponent<LuongBao>(); o.transform.SetParent(cha, false); return o; }
        /// <summary>Đường gió thứ k trong hệ: gốc ở người đo, x là hướng gió thổi tới, z là bên trái khi quay lưng về phía gió</summary>
        public static Vector3[] Duong(int k)
        {
            float lech = k < 6 ? (k % 2 == 0 ? 1 : -1) * (.35f + k * .16f) : (k * .618f % 1 - .5f) * 17, cao = k < 6 ? .55f + k * .27f : .5f + k * .37f % 1 * 4.6f; var p = new Vector3[SoDiem];
            for (int i = 0; i < SoDiem; i++)
            {
                float g = Mathf.Lerp(-Truoc, Sau, i / (SoDiem - 1f)), s = Mathf.SmoothStep(0, 1, g / Sau), r = (R + lech) * (1 - .62f * s); var q = new Vector3(r * Mathf.Sin(g), cao + 21 * s * Mathf.Sqrt(s), R - r * Mathf.Cos(g));
                if (k < 6) q.z -= Mathf.Sign(lech) * .42f * Mathf.Exp(-q.x * q.x / 3.2f); p[i] = q; // gió rẽ ra hai bên người
            }
            return p;
        }
        /// <summary>Đặt luồng gió quanh một chỗ đứng. gio: hướng gió thổi tới</summary>
        public void Dat(Vector3 cho, Vector3 gio)
        {
            if (!ve) { var ds = new List<Vector3[]>(); for (int k = 0; k < SoDai; k++) ds.Add(Duong(k)); ve = DaiBay.Tao("Dai", transform, ds, (k, u) => Mathf.Lerp(k < 6 ? .032f : .050f, .85f, Mathf.Pow(Mathf.Clamp01((u - ChoNguoi) / (1 - ChoNguoi)), 1.6f)), false); vl = ve.sharedMaterial; }
            transform.SetPositionAndRotation(cho, Quaternion.LookRotation(Vector3.Cross(gio, Vector3.up), Vector3.up)); dau = 0; manh = 0;
        }
        public void Ve(float dt)
        {
            if (!ve) return; dau = Mathf.MoveTowards(dau, muonDau, dt * .62f); manh = Web.Bam(manh, muonManh, muonManh > manh ? 2.4f : 1.5f, dt); ve.enabled = manh > .012f; if (!ve.enabled) { dau = Mathf.Min(dau, muonDau); return; }
            vl.SetFloat(DaiBay.Manh, manh); vl.SetFloat(DaiBay.Dau, dau * 1.18f);
        }
    }
}
