using UnityEngine;

namespace HTK
{
    /// <summary>Đốm sáng nằm lại trong tủ kính: thở nhè nhẹ sau lớp kính cho biết tủ nào còn phải soi, soi ra con số thì tan. Đổi cảnh là mất theo phòng (PhongLuuTru.Vao dọn).</summary>
    public class DomTu : MonoBehaviour
    {
        MeshRenderer quang; Light den; Camera cam; int so; float hien, tan = -1;
        /// <summary>Chỗ đốm sáng nằm trong tủ thứ i</summary>
        public static Vector3 Cho(PhongLuuTru p, int i) => p.so[i].transform.position + p.transform.localScale.x * new Vector3(0, .10f, .14f);
        static string Ten(int i) => "DomTu" + i;
        public static void Tao(SanKhau sk, PhongLuuTru p, int i)
        {
            if (p.transform.Find(Ten(i))) return; var o = new GameObject(Ten(i)).AddComponent<DomTu>(); o.so = i; o.transform.SetParent(p.transform, false); o.transform.position = Cho(p, i); o.cam = sk.may.Cam; o.quang = Hinh.Tao("Quang", Hinh.Tam, sk.vatQuang, Color.white, o.transform); o.quang.material.SetColor("_Mau", new Color(1.6f, 1.05f, .45f)); o.quang.material.SetFloat("_Tia", .45f);
            o.den = new GameObject("Den", typeof(Light)).GetComponent<Light>(); o.den.transform.SetParent(o.transform, false); o.den.type = LightType.Point; o.den.color = Web.Mau("#FFC060"); o.den.range = 1.1f; o.den.shadows = LightShadows.None; o.Update();
        }
        /// <summary>Soi ra con số: đốm nở bừng rồi tan vào nó</summary>
        public static void Tan(PhongLuuTru p, int i) { if (p.transform.Find(Ten(i)) is { } t && t.TryGetComponent<DomTu>(out var d) && d.tan < 0) d.tan = 0; }
        public static void Don(PhongLuuTru p) { for (int i = 0; i < 3; i++) if (p.transform.Find(Ten(i)) is { } t) { t.name = "Bo"; Destroy(t.gameObject); } }
        void Update()
        {
            hien = Mathf.MoveTowards(hien, 1, Time.deltaTime / .6f); if (tan >= 0 && (tan += Time.deltaTime / .5f) >= 1) { Destroy(gameObject); return; }
            float mat = tan < 0 ? 1 : 1 - tan, k = (.62f + .38f * Mathf.Sin(Time.time * 1.7f + so * 2.1f)) * hien * mat; quang.transform.rotation = cam.transform.rotation; quang.transform.localScale = Vector3.one * (.24f + (tan < 0 ? 0 : .3f * tan)); quang.material.SetFloat("_Manh", .8f * k); den.intensity = .28f * k;
        }
    }
}
