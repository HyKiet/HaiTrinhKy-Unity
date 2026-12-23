using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace HTK
{
    /// <summary>
    /// Cảnh nhìn ngang khi thả dây dò: ghe nằm ngang trên mặt nước, bên dưới là mặt cắt lòng biển (kiểu trò đào vàng).
    /// Dùng trong cảnh HaiTrinh; luật ở ThaDo. Dựng vào sk.Tam nên đổi hoạt động là tự dọn.
    /// </summary>
    public class MatCat
    {
        public const float Sai = 1.62f; // mét cảnh cho mỗi sải
        public class Kenh { public float x, nua, mo; public int sau; public bool daMo; }
        public readonly ThaDo tha; public readonly List<Kenh> kenh = new(); public readonly Transform goc; readonly SanKhau sk; readonly Transform day, chi, sao, dan; readonly List<Transform> nut = new(), ca = new(), bui = new(); readonly bool theo; float chamLuc = -9, mayX, buiLuc = -9; Vector2 chamCho; readonly float[] buiX = new float[16]; readonly Label dem, bao; readonly List<Label> thuoc = new(); readonly VisualElement lop;
        // Trời cao, trời thấp, nước mặt, nước giữa, nước sâu, nắng, độ sáng: sáng sớm, hoàng hôn, đêm giông, ban ngày
        static readonly (string cao, string thap, string nong, string vua, string sau, string nang, float manh)[] Mau = { ("#5fb4cf", "#ffe6bd", "#6fd6c6", "#15808c", "#0c2c4e", "#fff0cf", .95f), ("#4d4f8f", "#ffae78", "#8ac0ae", "#2a627c", "#191d47", "#ffbe8c", .95f), ("#171a3c", "#4a4a80", "#4c8f98", "#22495f", "#12132f", "#b9c2f2", .75f), ("#6ab9dd", "#e8f6ee", "#7fe3d2", "#1b8f9c", "#0d3a63", "#fff4dc", 1) };

        /// <param name="mau">0–2 theo chặng, 3 là ban ngày quanh rạn</param>
        /// <param name="anToan">Vạch vàng ở độ sâu này (sải), 0 thì không vẽ</param>
        public MatCat(SanKhau sk, VisualElement lop, ThaDo tha, int mau, int anToan, bool theo)
        {
            this.sk = sk; this.tha = tha; this.theo = theo; this.lop = lop; goc = new GameObject("MatCat").transform; goc.SetParent(sk.Tam, false); var c = Mau[mau]; float het = tha.rong + 46;
            MeshRenderer Lop(string ten, float z, float truoc) { var r = Hinh.Tao(ten, Hinh.Tam, sk.vatMatCat, Color.white, goc); r.transform.position = Web.T3(0, -12, z); r.transform.localScale = new(het * 2, 76, 1); var m = r.material; m.SetFloat("_Truoc", truoc); m.renderQueue = truoc > 0 ? 3010 : 2990; m.SetColor("_TroiCao", Web.Mau(c.cao)); m.SetColor("_TroiThap", Web.Mau(c.thap)); m.SetColor("_Nong", Web.Mau(c.nong)); m.SetColor("_Vua", Web.Mau(c.vua)); m.SetColor("_Sau", Web.Mau(c.sau)); return r; }
            Lop("LongBien", -4.2f, 0); Lop("NuocTruoc", 4.6f, 1); var ds = new float[128]; for (int i = 0; i < 128; i++) ds[i] = tha.Day(Mathf.Lerp(-het, het, i / 127f)); Shader.SetGlobalFloatArray("_MCDay", ds); Shader.SetGlobalVector("_MCRong", new Vector4(-het, het)); Shader.SetGlobalVector("_MCSo", new Vector4(Sai, anToan, mau == 2 ? 1 : 0, -29));
            sk.nang.color = Web.Mau(c.nang); sk.nang.intensity = c.manh * 1.35f; sk.nang.transform.rotation = Quaternion.LookRotation(-Web.T3(new Vector3(-40, 46, 60))); sk.nang.shadowStrength = .5f; sk.bienHaiTrinh.gameObject.SetActive(false); sk.ghe.localScale = Vector3.one * 1.2f;

            // San hô và đá 3D gắn dọc sườn rạn, cho mặt cắt có chiều sâu
            var rng = new System.Random(11 + mau); float R() => (float)rng.NextDouble(); for (float x = -het + 4; x < het - 4; x += 2.1f + R() * 1.6f) { float s = tha.Day(x); if (s > 5.5f && R() < .45f) continue; bool san = s < 5.5f && R() < .68f; float r = s < 4.5f ? .8f + R() * .7f : .5f + R() * .6f; var o = Hinh.Tao(san ? "SanHo" : "Da", san ? SanHo((int)(x * 17) + mau, 1.1f + R() * 1.1f) : DungDao.Da(r, (int)(x * 13) + mau, s < 5.5f), sk.vatLieu, Color.Lerp(Color.white, Web.Mau(c.vua), Mathf.Clamp01(s / 16) * .7f + .04f), goc); o.transform.position = Web.T3(x, -s * Sai - (san ? .15f : r * .12f), -1.5f + R() * .7f); if (s > 1.7f) an.Add((o.transform, x)); }
            foreach (var k in tha.ca) { var o = Hinh.Tao("Ca", Hinh.Ca, sk.vatLieu, Web.Mau(new[] { "#f2a24a", "#e5674f", "#f4d060" }[ca.Count % 3]), goc).transform; ca.Add(o); }
            // Dây dò: sào ở mũi ghe, dây có nút mỗi sải, quả chì
            sao = Hinh.Tao("Sao", Hinh.Hop, sk.vatLieu, Web.Mau("#8a5a34"), goc).transform; day = Hinh.Tao("Day", Hinh.Hop, sk.vatSang, Web.Mau("#fff0c8"), goc).transform; for (int i = 0; i < 16; i++) { var n = Hinh.Tao("Nut", Hinh.Cau, sk.vatSang, Web.Mau(i % 5 == 4 ? "#ff7a4a" : "#ffe08a"), goc).transform; n.localScale = Vector3.one * (i % 5 == 4 ? .42f : .28f); nut.Add(n); }
            chi = new GameObject("Chi").transform; chi.SetParent(goc, false); var th = Hinh.Tao("Than", Hinh.Non(.35f), sk.vatLieu, Web.Mau("#5c6670"), chi).transform; th.localScale = new(.52f, 1.35f, .52f); var vg = Hinh.Tao("Vong", Hinh.Non(.9f), sk.vatLieu, Web.Mau("#e0a94a"), chi).transform; vg.localPosition = Vector3.up * .3f; vg.localScale = new(.56f, .22f, .56f);
            for (int i = 0; i < 16; i++) { buiX[i] = R(); var b = Hinh.Tao("Bui", Hinh.Cau, sk.vatMo, Web.Mau("#ffeec4", .8f), goc).transform; b.gameObject.SetActive(false); bui.Add(b); }
            // Người trên ghe
            dan = new GameObject("NguoiTrenGhe").transform; dan.SetParent(goc, false); void Nguoi(string ten, float x, float y, float ry, bool noi) { var o = Object.Instantiate(sk.doDao.First(g => g.name == ten), dan); foreach (var cc in o.GetComponentsInChildren<Collider>()) Object.Destroy(cc); foreach (var t in o.GetComponentsInChildren<Transform>()) if (t.name == "DayThung") t.gameObject.SetActive(false); o.transform.localPosition = new(-x, y, 1.0f); o.transform.localRotation = Quaternion.Euler(0, ry, 0); o.transform.localScale = Vector3.one * 1.5f; var p = o.AddComponent<NpcPose>(); p.model = o.transform; p.speaking = noi; p.phaseOffset = x; }
            Nguoi("ThucTapSinh", 5.6f, 2.0f, -70, true); Nguoi("CaiThuyen", 2.6f, 2.0f, -50, false);
            for (int i = 0; i <= 15; i++) { var l = U.L(lop, "thuoc" + (i % 5 == 0 ? " thuoc-lon b" : "") + (i == anToan && i > 0 ? " thuoc-an b" : ""), i == 0 ? "0 sải" : i == anToan ? $"{i} · đủ sâu" : i % 5 == 0 ? $"{i} sải" : "–"); l.pickingMode = PickingMode.Ignore; thuoc.Add(l); }
            dem = U.L(lop, "do-dem b hide", ""); bao = U.L(lop, "do-bao b hide", ""); dem.pickingMode = bao.pickingMode = PickingMode.Ignore; mayX = MayMuon; Shader.SetGlobalVectorArray("_MCKenh", new Vector4[3]); Shader.SetGlobalVector("_MCChi", new Vector4(0, 0, 1, 0));
        }
        /// <summary>Bụi san hô: chùm nhánh thuôn xòe ra, đầu nhánh sáng màu</summary>
        static Mesh SanHo(int hat, float cao)
        {
            var rng = new System.Random(hat); float R() => (float)rng.NextDouble(); var v = new List<Vector3>(); var c = new List<Color>(); var (goc, dau) = new[] { ("#c8402e", "#ff9a6b"), ("#c43f78", "#ffa3c4"), ("#d98a1e", "#ffe08a"), ("#6d4bb0", "#c3a4f5"), ("#1f8f86", "#8ff0d6") }[rng.Next(5)]; Color cg = Web.Mau(goc), cd = Web.Mau(dau);
            void Nhanh(Vector3 a, Vector3 huong, float dai, float day, float t0, int cap)
            {
                var b = a + huong * dai; var u = Vector3.Cross(huong, Vector3.forward).normalized; if (u.sqrMagnitude < .1f) u = Vector3.right; var w = Vector3.Cross(huong, u); float t1 = Mathf.Min(1, t0 + .5f), r2 = day * .62f; Color m0 = Color.Lerp(cg, cd, t0), m1 = Color.Lerp(cg, cd, t1);
                for (int i = 0; i < 6; i++) { float g0 = i * Mathf.PI / 3, g1 = (i + 1) * Mathf.PI / 3; Vector3 d0 = u * Mathf.Cos(g0) + w * Mathf.Sin(g0), d1 = u * Mathf.Cos(g1) + w * Mathf.Sin(g1); float s = .86f + .22f * R(); void T(Vector3 x, Vector3 y, Vector3 z, Color p, Color q, Color r) { if (Vector3.Dot(Vector3.Cross(y - x, z - x), d0 + d1 + huong * .01f) < 0) { (y, z) = (z, y); (q, r) = (r, q); } v.Add(x); v.Add(y); v.Add(z); c.Add(p * s); c.Add(q * s); c.Add(r * s); } T(a + d0 * day, a + d1 * day, b + d0 * r2, m0, m0, m1); T(a + d1 * day, b + d1 * r2, b + d0 * r2, m0, m1, m1); T(b + d0 * r2, b + d1 * r2, b + huong * r2 * 1.1f, m1, m1, cd); }
                if (cap > 0) for (int i = 0; i < 2; i++) { float g = (i == 0 ? -1 : 1) * (.35f + .35f * R()); Nhanh(b - huong * day * .3f, (Quaternion.Euler(14 * (R() - .5f), 0, g * Mathf.Rad2Deg) * huong).normalized, dai * (.62f + .25f * R()), r2 * .95f, t1, cap - 1); }
            }
            int n = 3 + rng.Next(3); for (int k = 0; k < n; k++) { float g = Mathf.Lerp(-.85f, .85f, (k + .5f) / n) + .2f * (R() - .5f); Nhanh(new Vector3(g * .22f, 0, (R() - .5f) * .3f), new Vector3(Mathf.Sin(g), Mathf.Cos(g), (R() - .5f) * .5f).normalized, cao * (.36f + .16f * R()), .13f + .05f * R(), 0, 2); }
            for (int i = 0; i < c.Count; i++) { var m = c[i]; m.a = 1; c[i] = m; } var me = new Mesh { name = "SanHo" }; me.SetVertices(v); me.SetColors(c); me.SetTriangles(Enumerable.Range(0, v.Count).ToArray(), 0); me.RecalculateNormals(); me.RecalculateBounds(); return me;
        }
        readonly List<(Transform t, float x)> an = new();
        float MayMuon => theo ? Mathf.Clamp(tha.x - 3, -tha.rong + 14, tha.rong - 20) : -3 + tha.x * .12f;
        /// <summary>Vòng loang và bụi cát chỗ chì vừa chạm</summary>
        public void Cham() { chamLuc = buiLuc = Time.time; chamCho = new(tha.x, -tha.sau * Sai); }
        public void Bao(string s, bool tot) { bao.text = s; bao.EnableInClassList("do-tot", tot); bao.EnableInClassList("do-xau", !tot); bao.RemoveFromClassList("hide"); U.Vao(bao, "do-nho"); var c = s; bao.schedule.Execute(() => { if (bao.text == c) bao.AddToClassList("hide"); }).StartingIn(2300); }
        public Vector3 Cho(float x, float sau) => Web.T3(x, -sau * Sai, 0);

        public void Khung(float dt)
        {
            float t = Time.time, x = tha.x, y = -tha.sau * Sai; sk.ghe.SetPositionAndRotation(Web.T3(x - 10.6f, -.25f + .16f * Mathf.Sin(t * 1.3f), 0), Quaternion.Euler(0, 0, 1.3f * Mathf.Sin(t * 1.1f) + tha.v * .22f)); dan.SetPositionAndRotation(sk.ghe.position, sk.ghe.rotation);
            bool tren = tha.pha == ThaDo.Pha.Cho; float dau = 4.3f + .16f * Mathf.Sin(t * 1.3f); if (tren) y = 1.5f + .2f * Mathf.Sin(t * 1.9f); float lac = tren ? -tha.v * .05f + .12f * Mathf.Sin(t * 1.9f) : 0;
            sao.position = Web.T3(x - 1.5f, dau - .1f, 0); sao.localScale = new(3.4f, .16f, .16f); sao.rotation = Quaternion.Euler(0, 0, -7); day.position = Web.T3(x + lac / 2, (dau + y + 1) / 2, 0); day.localScale = new(.11f, Mathf.Max(.05f, dau - y - 1), .11f); day.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(lac, dau - y) * -Mathf.Rad2Deg); chi.position = Web.T3(x + lac, y, 0);
            for (int i = 0; i < nut.Count; i++) { float ny = y + 1 + (i + 1) * Sai; nut[i].gameObject.SetActive(ny < dau - .1f && ny < 1); nut[i].position = Web.T3(x, ny, .1f); }
            for (int i = 0; i < ca.Count; i++) { var k = tha.ca[i]; ca[i].SetPositionAndRotation(Web.T3(k.x, -k.sau * Sai + .2f * Mathf.Sin(t * 2 + i), .3f), Quaternion.Euler(0, (k.quay ? 0 : 180) + 14 * Mathf.Sin(t * 9 + i), 0)); ca[i].localScale = Vector3.one * 1.15f; }
            float bu = t - buiLuc; for (int i = 0; i < 16; i++) { bool co = bu < 1.1f; bui[i].gameObject.SetActive(co); if (!co) continue; float u = bu / 1.1f, g = Mathf.PI * (.08f + .84f * buiX[i]); bui[i].position = Web.T3(chamCho.x + Mathf.Cos(g) * 3.2f * u, chamCho.y + Mathf.Sin(g) * 2.6f * u * (1.4f - u) + .2f, .4f); bui[i].localScale = Vector3.one * .42f * (1 - u) * (.5f + buiX[(i * 7) % 16]); }
            var kg = new Vector4[3]; for (int i = 0; i < kenh.Count && i < 3; i++) { var k = kenh[i]; if (k.daMo) k.mo = Mathf.MoveTowards(k.mo, 1, dt * .9f); kg[i] = new(k.x, k.nua, k.mo, k.sau); } Shader.SetGlobalVectorArray("_MCKenh", kg); Shader.SetGlobalVector("_MCChi", new Vector4(chamCho.x, chamCho.y, Mathf.Clamp01((t - chamLuc) / 1.1f), 0));
            foreach (var (o, ox) in an) { var k = kenh.FirstOrDefault(k => Mathf.Abs(k.x - ox) < k.nua + 1); o.gameObject.SetActive(k == null || k.mo > .5f); }

            float W = lop.resolvedStyle.width; for (int i = 0; i < thuoc.Count; i++) thuoc[i].style.top = sk.LenPanel(Cho(mayX, i)).y; U.Hien(dem, tha.pha is ThaDo.Pha.Xuong or ThaDo.Pha.Cham && tha.sau > .4f); if (tha.pha == ThaDo.Pha.Xuong) dem.text = Mathf.FloorToInt(tha.sau) + " sải"; else if (tha.pha == ThaDo.Pha.Cham) dem.text = tha.ketQua + " sải"; var q = sk.LenPanel(Web.T3(x, y + .6f, 0)); dem.style.left = q.x + 26; dem.style.top = q.y; var bq = sk.LenPanel(Web.T3(chamCho.x, chamCho.y + 3.4f, 0)); bao.style.left = Mathf.Clamp(bq.x, 260, Mathf.Max(260, W - 260)); bao.style.top = bq.y;
        }
        public void May(Camera c)
        {
            mayX = Mathf.Lerp(mayX, MayMuon, 1 - Mathf.Exp(-3 * Mathf.Min(Time.deltaTime, .1f))); c.fieldOfView = 26; float cao = 42 * Mathf.Max(1, 1.7778f / c.aspect); c.transform.position = Web.T3(mayX, -7.2f, cao / 2 / Mathf.Tan(13 * Mathf.Deg2Rad)); c.transform.rotation = Quaternion.LookRotation(Web.T3(new Vector3(0, 0, -1))); RenderSettings.fogStartDistance = 600; RenderSettings.fogEndDistance = 1200;
        }
        public void Bo() { if (goc) Object.Destroy(goc.gameObject); foreach (var l in thuoc) l.RemoveFromHierarchy(); dem.RemoveFromHierarchy(); bao.RemoveFromHierarchy(); sk.ghe.localScale = Vector3.one; sk.bienHaiTrinh.gameObject.SetActive(true); }
    }
}
