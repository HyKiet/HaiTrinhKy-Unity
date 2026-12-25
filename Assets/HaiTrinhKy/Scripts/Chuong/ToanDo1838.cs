using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace HTK
{
    /// <summary>
    /// Toàn đồ 1838, diễn trên sàn ghe như hai nhịp trước: đội thuyền neo gần bờ lúc rạng đông, máy hạ xuống sàn, Cai thuyền vừa nói vừa trải tấm toàn đồ, bảng ghép mở ngay trên đó.
    /// Đặt đủ hai cái tên thì tên hiện trên tấm bản đồ thật, bừng sáng; cuốn Sổ bay lên với hai con số, máy lao vào Sổ rồi sóng phủ, về lại phòng.
    /// </summary>
    public class ToanDo1838 : HoatDong
    {
        static J D => ND.G["ch1Voyage"]["MAP_1838"]; static J T => ND.G["toanDo"]; const float Dai = 1.46f, Rong = .933f, MoDau = 5.2f;
        GhepO ghep; CanhThuyen canh; readonly LuotMay luot = new(); BuiVang bui; Transform so; readonly SoHien[] soNoi = new SoHien[2]; readonly MeshRenderer[] quang = new MeshRenderer[2]; float tVao, noiLau, dat = -1, hien = -1, lao = -1; bool daNghe, moBang; int nhip; Vector3 soCho;
        public override San San => San.HaiTrinh; public override string Khi => "haiTrinh"; public override bool HudBien => true; public override string PhimNho => null; public override float LucNoi => 4.3f;
        public override bool AnHud => ghep == null; public override bool NenMo => ghep != null; public override bool DungGoiY => ghep == null;

        public override void Vao()
        {
            Lop.Clear(); foreach (var n in new[] { "Phao", "Ran", "Con" }) sk.haiTrinh[n].gameObject.SetActive(false); sk.bienHaiTrinh.gameObject.SetActive(true); sk.DonBien(); sk.DonTam();
            // Rạng đông gần bờ: nắng vàng từ phía máy quay để thấy rõ mặt hai người
            var huong = new Vector3(-58, 46, 54); sk.MauBien("#1f4f78", "#2f8fa0", "#8fd8c4", "#ffdcae", "#86b3d6"); sk.nang.color = Web.Mau("#ffdcaa"); sk.nang.intensity = 1.08f; sk.nang.shadowStrength = .75f; sk.nang.transform.rotation = Quaternion.LookRotation(-Web.T3(huong)); RenderSettings.fogColor = sk.may.Cam.backgroundColor = Web.Mau("#f0d3b4"); sk.VomTroi("rangDong", huong);
            DatGhe(); var goc = new GameObject("BenThuyen").transform; goc.SetParent(sk.Tam, false);
            void Dat(string ten, float x, float z, float s, float ry) { var t = Object.Instantiate(sk.doDao.First(o => o.name == ten), goc).transform; t.SetPositionAndRotation(Cho(x, -.2f, z), Quaternion.Euler(0, ry, 0)); t.localScale = Vector3.one * s; if (t.Find("Model/Xac") is { } xac) xac.gameObject.SetActive(false); }
            Dat("DaoLon", -74, -150, 2.3f, 20); Dat("DaoLon", 58, -172, 2.6f, 150); Dat("DaoNho", -6, -205, 3.2f, 70); Dat("DaoNho", 130, -160, 2.4f, 200);
            foreach (var (x, z, ry) in new[] { (-34f, -46f, 24f), (31f, -62f, -14f) }) { var t = Object.Instantiate(sk.ghe.gameObject, goc).transform; t.name = "GhePhu"; t.SetPositionAndRotation(Cho(x, 0, z), sk.ghe.rotation * Quaternion.Euler(0, ry, 0)); foreach (var c in t.GetComponentsInChildren<Collider>()) Object.Destroy(c); t.gameObject.AddComponent<GheNeo>(); }
            canh = new CanhThuyen(sk, sk.vatToanDo, Dai, Rong); bui = BuiVang.Tao(sk, goc, new Color(1.6f, 1.05f, .42f));
            foreach (int i in new[] { 0, 1 }) { var q = quang[i] = Hinh.Tao("QuangTen", Hinh.Tam, sk.vatQuang, Color.white, sk.ghe.Find("ThuyenVien")); q.material.SetFloat("_Tia", .4f); q.material.SetFloat("_Manh", 0); q.gameObject.SetActive(false); }
            var cam = sk.may.Cam; cam.fieldOfView = 40; cam.transform.position = Cho(-15, 9.5f, 30); cam.transform.LookAt(Cho(-4, 3.4f, -14)); RenderSettings.fogStartDistance = 130; RenderSettings.fogEndDistance = 620; luot.Tu(cam, MoDau, 30, Vector3.zero); sk.may.tuDat = May;
            if (T["sau"].S is { Length: > 0 } s) Hen(.5f, () => g.PhuDe(s, 3));
        }
        void DatGhe() { float t = Time.time; var (cao, phap) = SongBien.Thuyen(Vector3.zero, Vector3.right, t, .5f); sk.ghe.SetPositionAndRotation(Vector3.up * (cao - .15f), Quaternion.FromToRotation(Vector3.up, phap) * Web.Q(0, Mathf.PI / 2, 0) * Quaternion.Euler(1.1f * Mathf.Sin(t * .9f), 0, 0)); }
        /// <summary>Chỗ trong cảnh, tính theo hướng ghe nhưng bỏ độ nghiêng của sóng (x âm là mũi, z dương là phía máy quay)</summary>
        Vector3 Cho(float x, float y, float z) => Quaternion.LookRotation(Vector3.ProjectOnPlane(sk.ghe.forward, Vector3.up).normalized) * new Vector3(x, y, z);
        void May(Camera c)
        {
            DatGhe(); canh.May(c); RenderSettings.fogStartDistance = 130; RenderSettings.fogEndDistance = 620;
            // Sổ hiện lên thì máy ngả sang phía thực tập sinh; nói xong thì lao thẳng vào Sổ
            if (hien >= 0) { float k = LuotMay.Em(hien / 1.8f), l = lao < 0 ? 0 : Mathf.Pow(Mathf.Clamp01(lao / 1.15f), 2.2f); var q = c.transform.rotation; var p = c.transform.position; var pa = Cho(-1.35f, 2.75f, 4.7f) + Vector3.up * (sk.ghe.position.y * .5f); var nhin = Vector3.Lerp(sk.ghe.TransformPoint(new(-1.42f, 2.2f, .3f)), so.position, l); p = Vector3.Lerp(p, pa, k); p = Vector3.Lerp(p, so.position + sk.ghe.forward * .42f, l); c.transform.SetPositionAndRotation(p, Quaternion.Slerp(q, Quaternion.LookRotation(nhin - p), k)); }
            luot.Noi(c, 6, Vector3.zero);
        }

        public override void Khung(float dt)
        {
            if (moBang || !daNghe && tVao < LucNoi + 2) return; canh.Trai(); if (!canh.TraiXong) return; moBang = true; canh.nhinBan = true;
            Hen(1.15f, () => { var o = Ban("ban-trong"); ghep = new GhepO(this, o, D, GhepO.Kieu.ToanDo, "map1838", Loi, XongGhep); BangMo(o); });
        }
        void XongGhep() { canh.DoiAnh(sk.anhToanDoXong); BangDong(() => { ghep = null; dat = 0; nhip = 0; }); }

        public override void Ve(float dt)
        {
            if (g.Dung) return; tVao += dt; var nguoi = g.Thoai.Dang ? g.Thoai.Hien.nguoi : null; canh.Khung(dt, nguoi);
            if (dat < 0) { if (nguoi == "caiThuyen") { daNghe = true; if ((noiLau += dt) > 1.6f) canh.Trai(); } return; }
            dat += dt; var cho = new[] { canh.ChoTrenBanDo(.76f, .30f), canh.ChoTrenBanDo(.80f, .66f) };
            // Hai cái tên lần lượt bừng lên trên giấy, bụi vàng bay ra biển
            for (int i = 0; i < 2; i++)
            {
                float m = dat - (.35f + .75f * i); if (m < 0) continue; if (nhip == i) { nhip++; Sfx("stamp", .8f); Sfx("rise", .4f); bui.Phun(cho[i], 46, .06f, Vector3.up * .25f, .42f, .014f, 1.6f, .18f, 2); quang[i].gameObject.SetActive(true); }
                var q = quang[i]; q.transform.SetPositionAndRotation(cho[i] + sk.ghe.up * .012f, sk.ghe.rotation * Quaternion.Euler(90, 0, 0)); q.transform.localScale = new(.62f, .34f, 1); q.material.SetFloat("_Manh", 1.2f * Mathf.Exp(-m * 1.1f) + .22f); q.material.SetFloat("_Loang", m < 1 ? Mathf.Max(.02f, m) : 0); if (Random.value < dt * 9) bui.Phun(cho[i], 1, .12f, Vector3.up * .1f, .05f, .009f, 1.8f, .1f);
            }
            if (nhip == 2 && dat > 2.9f) { nhip = 3; canh.nhinBan = false; Hen(.9f, () => Noi("map1838Done", LaoVaoSo)); }
            if (nhip == 3 && nguoi == "intern") HienSo(); if (hien < 0) return; hien += dt; if (lao >= 0) lao += dt;
            // Sổ bay lên trước mặt thực tập sinh, bìa quay ra ngoài, xoay nhẹ
            float k = LuotMay.Em(hien / 1.3f); soCho = new(-1.24f, Mathf.Lerp(1.75f, 2.36f, k) + .025f * Mathf.Sin(Time.time * 1.7f), Mathf.Lerp(.1f, .5f, k)); so.localPosition = soCho; so.localRotation = Quaternion.Euler(90 - 12 * (1 - k), 0, 0) * Quaternion.Euler(0, 14 * Mathf.Sin(Time.time * .8f) * k + 160 * (1 - k), 0); so.localScale = Vector3.one * (1.4f * Mathf.Clamp01(hien * 2));
            for (int i = 0; i < 2; i++) { soNoi[i].transform.localRotation = Quaternion.identity; if (hien > .9f + .5f * i && !soNoi[i].DaMo) { soNoi[i].Mo(); Sfx("ok", .7f); } } if (Random.value < dt * 26) bui.Phun(so.position, 1, .28f, Vector3.up * .12f, .1f, .012f, 1.5f, .15f);
        }
        void HienSo()
        {
            if (so) return; hien = 0; Sfx("rise", .6f); var cha = sk.ghe.Find("ThuyenVien"); so = Object.Instantiate(sk.doDao.First(o => o.name == "SoHaiTrinh"), cha).transform; foreach (var c in so.GetComponentsInChildren<Collider>()) Object.Destroy(c); so.localPosition = new(-1.24f, 1.75f, .1f); so.localScale = Vector3.one * .01f; bui.Phun(sk.ghe.TransformPoint(new(-1.24f, 1.9f, .3f)), 40, .1f, Vector3.up * .5f, .5f, .014f, 1.4f, .1f);
            soNoi[0] = SoHien.Tao(sk, "SoNoi0", cha, new(-.92f, 2.72f, .56f), .72f); soNoi[1] = SoHien.Tao(sk, "SoNoi2", cha, new(-1.5f, 2.72f, .56f), .62f);
        }
        void LaoVaoSo() { HienSo(); lao = 0; Sfx("wave", .5f); bui.Phun(so.position, 80, .15f, sk.ghe.forward * .8f, 1.1f, .02f, 1.3f); Hen(.85f, () => Xong()); }

        public override void DoiGoiY(int muc) { if (ghep != null) ghep.Sang = muc == 2 || nhoGiup; } public override bool GiupDuoc => ghep != null; public override void Giup() { nhoGiup = true; if (ghep != null) ghep.Sang = true; }
        public void Bot() { if (ghep is { DaTrai: true }) ghep.DatDung(); }
    }

    /// <summary>Ghe neo phía xa, nhấp nhô theo sóng</summary>
    public class GheNeo : MonoBehaviour
    {
        Vector3 cho; Quaternion quay; void Start() { cho = transform.position; quay = Quaternion.LookRotation(Vector3.ProjectOnPlane(transform.forward, Vector3.up)); }
        void Update() { var (cao, phap) = SongBien.Thuyen(cho, transform.right, Time.time, .6f); transform.SetPositionAndRotation(new(cho.x, cao - .15f, cho.z), Quaternion.FromToRotation(Vector3.up, phap) * quay * Quaternion.Euler(1.4f * Mathf.Sin(Time.time * .8f + cho.x), 0, 0)); }
    }
}
