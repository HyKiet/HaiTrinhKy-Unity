using UnityEngine;

namespace HTK
{
    /// <summary>Cuốn Sổ Hải Trình trên bàn tự sáng: một ngọn đèn vàng, quầng sáng và bụi vàng bay lên. Đổi cảnh là mất theo phòng (PhongLuuTru.Vao dọn).</summary>
    public class SoSang : MonoBehaviour
    {
        [System.NonSerialized] public float muc = 1; Light den; MeshRenderer quang; BuiVang bui; Camera cam; float dem;
        public static SoSang Tao(SanKhau sk, PhongLuuTru p)
        {
            Don(p); var so = p.Do("SoHaiTrinh"); var o = new GameObject("SoSang").AddComponent<SoSang>(); o.transform.SetParent(p.transform, false); o.transform.position = so.position + Vector3.up * .09f; o.cam = sk.may.Cam; o.den = new GameObject("Den", typeof(Light)).GetComponent<Light>(); o.den.transform.SetParent(o.transform, false); o.den.transform.localPosition = Vector3.up * .28f; o.den.type = LightType.Point; o.den.color = Web.Mau("#FFC466"); o.den.range = 1.9f; o.den.shadows = LightShadows.None;
            o.quang = Hinh.Tao("Quang", Hinh.Tam, sk.vatQuang, Color.white, o.transform); o.quang.transform.localRotation = Quaternion.Euler(90, 0, 0); o.quang.transform.localScale = Vector3.one * 1.05f; o.quang.material.SetColor("_Mau", new Color(1.5f, 1, .42f)); o.quang.material.SetFloat("_Tia", .35f); o.bui = BuiVang.Tao(sk, o.transform, new Color(1.6f, 1.1f, .45f)); return o;
        }
        public static void Don(PhongLuuTru p) { if (p.transform.Find("SoSang") is { } cu) { cu.name = "Bo"; Destroy(cu.gameObject); } }
        void Update()
        {
            float nhip = .85f + .15f * Mathf.Sin(Time.time * 2.4f); den.intensity = .95f * muc * nhip; den.enabled = muc > .01f; quang.material.SetFloat("_Manh", .85f * muc * nhip); dem += Time.deltaTime * 16 * muc; while (dem > 1) { dem--; bui.Phun(transform.position + new Vector3(Random.Range(-.15f, .15f), 0, Random.Range(-.2f, .2f)), 1, .02f, Vector3.up * .16f, .06f, .009f, 2.2f, .05f, .5f); }
        }
    }
}
