using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace HTK
{
    /// <summary>
    /// Cảnh thả dây dò: biển bị cắt đứng một lát ngay trước mạn ghe, máy quay nhìn chéo từ trên xuống thấy cả mặt biển lẫn lòng nước, rạn san hô và vách đất.
    /// Dựng ngay trong cảnh hải trình ở vệt z0 (z web) nên lúc mở, lát cắt quét từ phía máy quay tới sát ghe còn ghe quay ngang lại, không phải đổi cảnh.
    /// Luật ở ThaDo; hình ở HTKDayCat (phần đặc), HTKMatCat (mặt nước đứng), HTKBienHaiTrinh (mặt biển). Dựng vào sk.Tam nên đổi hoạt động là tự dọn.
    /// </summary>
    public class MatCat
    {
        /// <summary>Mét cảnh cho mỗi sải; độ sâu (m) ngoài rạn; bề ngang nửa khối; ghe lùi sau lát cắt bấy nhiêu; dây dò nhô ra trước lát cắt; số giây mở</summary>
        public const float Sai = 1.62f, Khoi = 27, Nua = 118, GheLui = 2.7f, DayTruoc = .55f, GiayMo = 1.9f, CoGhe = 1.25f; public const int SoMau = 256;
        public class Kenh { public float x, nua, mo; public int sau; public bool daMo; }
        public readonly ThaDo tha; public readonly List<Kenh> kenh = new(); public readonly Transform goc; readonly SanKhau sk; readonly Transform day, chi, sao, dan, thuocCot; readonly List<Transform> nut = new(), bui = new(); readonly bool theo; float chamLuc = -9, mayX, buiLuc = -9, mo, cho; Vector2 chamCho; readonly float[] buiX = new float[16]; readonly Label dem, bao; readonly List<(Label l, int s)> thuoc = new(); readonly VisualElement lop;
        readonly float z0, gheHuong, coTu; readonly Vector3 gheTu, mayTu; readonly Quaternion gheQuay, mayQuay; readonly float mayRong; readonly Color suong;
        /// <summary>Đã mở xong, bắt đầu thả chì được</summary>
        public bool DaMo => mo >= 1; public float Cat => z0;
        // Nước cạn, vừa, sâu; độ tối dưới đáy: sáng sớm, hoàng hôn, đêm giông, ban ngày quanh rạn
        static readonly (string nong, string vua, string sau, float toi)[] Mau = { ("#74dccb", "#158a96", "#0b3358", 0), ("#86c3b4", "#2b6d88", "#1a2450", .15f), ("#4f9ba4", "#225269", "#10142f", .5f), ("#80e6d4", "#1b97a6", "#0c3f6c", 0) };

        /// <param name="mau">0–2 theo chặng, 3 là ban ngày quanh rạn</param>
        /// <param name="anToan">Vạch vàng ở độ sâu này (sải), 0 thì không vẽ</param>
        /// <param name="z0">z web của lát cắt lúc đã mở</param>
        /// <param name="cho">Số giây đứng yên trước khi mở</param>
        /// <param name="theo">Máy quay chạy theo ghe hay đứng gần yên một chỗ</param>
        public MatCat(SanKhau sk, VisualElement lop, ThaDo tha, int mau, int anToan, float z0, bool theo, float cho = 0)
        {
            this.sk = sk; this.tha = tha; this.theo = theo; this.lop = lop; this.z0 = z0; this.cho = cho; goc = new GameObject("MatCat").transform; goc.SetParent(sk.Tam, false); var c = Mau[mau];
            var cam = sk.may.Cam; (mayTu, mayQuay, mayRong) = (cam.transform.position, cam.transform.rotation, cam.fieldOfView); (gheTu, gheQuay, coTu) = (sk.ghe.position, sk.ghe.rotation, sk.ghe.localScale.x); suong = RenderSettings.fogColor;
            var ds = new float[SoMau]; for (int i = 0; i < SoMau; i++) ds[i] = tha.Day(Mathf.Lerp(-Nua, Nua, i / (SoMau - 1f))); Shader.SetGlobalFloatArray("_MCSauDay", ds); Shader.SetGlobalVector("_MCRong", new Vector4(-Nua, Nua)); so = new Vector4(Sai, anToan, c.toi, 0); Shader.SetGlobalVector("_MCGoc", new Vector4(0, z0));
            Shader.SetGlobalColor("_MCNong", Web.Mau(c.nong)); Shader.SetGlobalColor("_MCVua", Web.Mau(c.vua)); Shader.SetGlobalColor("_MCSau", Web.Mau(c.sau));

            Lop("DayBien", DungDay(mau), sk.vatDayCat, 0, 2000); Lop("Vach", TamCat(2, 0), sk.vatDayCat, 1, 2001); phong = Lop("Phong", TamPhong(), sk.vatDayCat, 2, 2980).transform; Lop("MatNuoc", TamCat(180, 1), sk.vatMatCat, 0, 3000); var an = DungSanHo(mau); if (an) Lop("SanHo", an, sk.vatDayCat, 0, 2000);
            // Dây dò: sào chìa từ mũi ghe ra trước lát cắt, dây có nút mỗi sải, quả chì
            sao = Hinh.Tao("Sao", Hinh.Hop, sk.vatLieu, Web.Mau("#8a5a34"), goc).transform; day = Hinh.Tao("Day", Hinh.Hop, sk.vatSang, Web.Mau("#fff0c8"), goc).transform; for (int i = 0; i < 16; i++) { var n = Hinh.Tao("Nut", Hinh.Cau, sk.vatSang, Web.Mau(i % 5 == 4 ? "#ff7a4a" : "#ffe08a"), goc).transform; n.localScale = Vector3.one * (i % 5 == 4 ? .52f : .34f); nut.Add(n); }
            chi = new GameObject("Chi").transform; chi.SetParent(goc, false); var th = Hinh.Tao("Than", Hinh.Non(.35f), sk.vatLieu, Web.Mau("#5c6670"), chi).transform; th.localScale = new(.62f, 1.6f, .62f); var vg = Hinh.Tao("Vong", Hinh.Non(.9f), sk.vatLieu, Web.Mau("#e0a94a"), chi).transform; vg.localPosition = Vector3.up * .35f; vg.localScale = new(.66f, .26f, .66f);
            for (int i = 0; i < 16; i++) { buiX[i] = (i * .618f + .13f) % 1; var b = Hinh.Tao("Bui", Hinh.Cau, sk.vatMo, Web.Mau("#ffeec4", .8f), goc).transform; b.gameObject.SetActive(false); bui.Add(b); }
            thuocCot = Hinh.Tao("Thuoc", CotThuoc(anToan), sk.vatSang, Color.white, goc).transform; ThuyenVien.Len(sk);
            for (int i = 0; i <= 15; i++) if (i % 5 == 0 || i == anToan) { var l = U.L(lop, "thuoc thuoc-lon b" + (i == anToan && i > 0 ? " thuoc-an" : ""), i == 0 ? "0 sải" : i == anToan ? $"{i} sải · đủ sâu" : $"{i}"); l.pickingMode = PickingMode.Ignore; thuoc.Add((l, i)); }
            dem = U.L(lop, "do-dem b hide", ""); bao = U.L(lop, "do-bao lora hide", ""); dem.pickingMode = bao.pickingMode = PickingMode.Ignore; mayX = MayMuon; Shader.SetGlobalVectorArray("_MCKenh", new Vector4[3]); Shader.SetGlobalVector("_MCChi", new Vector4(0, 0, 1, 0)); DatCat();
        }
        /// <summary>Đá, đảo của cảnh đang lái nằm trước lát cắt: chìm xuống khi lát cắt quét qua, nổi lại khi khép</summary>
        public void ChimTruoc(Transform canh) { foreach (Transform t in canh) if (t.position.z > z0 - 5 && t.GetComponentInChildren<Renderer>() && t.gameObject.activeSelf) { var b = t.GetComponentInChildren<Renderer>().bounds; foreach (var r in t.GetComponentsInChildren<Renderer>()) b.Encapsulate(r.bounds); chim.Add((t, t.position.y, b.center.z, Mathf.Min(b.extents.z, 9), b.max.y + 1)); } }
        readonly List<(Transform t, float y, float z, float r, float cao)> chim = new();
        void Chim(float cat) { foreach (var (t, y, z, r, cao) in chim) { float k = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(cat - r - 7, cat - r, z)); var p = t.position; p.y = y - k * cao; t.position = p; t.gameObject.SetActive(k < 1); } }
        Vector4 so; readonly Transform phong;
        MeshRenderer Lop(string ten, Mesh m, Material vl, int loai, int hang) { var r = Hinh.Tao(ten, m, vl, Color.white, goc); m.bounds = new Bounds(Web.T3(0, -20, z0 - 5), new(Nua * 2.4f, 100, 170)); if (vl == sk.vatDayCat) r.material.SetFloat("_Loai", loai); r.material.renderQueue = hang; return r; }

        // ---------- Đáy biển ----------
        /// <summary>Độ cao đáy (m): đúng mặt cắt ThaDo ở z0, gồ ghề dần về phía sau, thoải xuống biển sâu cả trước lẫn sau rạn. s = mét về phía sau lát cắt. Phía trước trùng với DayCat trong HTKCat.hlsl</summary>
        public float CaoDay(float x, float s)
        {
            float y = tha.Day(x) * Sai; if (s < 0) return -Mathf.Lerp(Khoi, y, GanRan(-s)); float lech = (Mathf.PerlinNoise(x * .13f + 40, s * .11f + 9) - .5f) * 7 * Mathf.SmoothStep(0, 1, s / 14); y = Mathf.Lerp(y, tha.Day(x + lech) * Sai, Mathf.SmoothStep(0, 1, s / 6)); float go = Mathf.SmoothStep(0, 1, (s - .4f) / 5) * ((Mathf.PerlinNoise(x * .21f + 7, s * .21f + 31) - .5f) * 2.6f + (Mathf.PerlinNoise(x * .52f + 70, s * .52f + 3) - .5f) * .9f); return -Mathf.Max(.9f, Mathf.Lerp(y + go, Khoi + go, Mathf.SmoothStep(0, 1, (s - 19) / 24)));
        }
        /// <summary>Hình đáy hiện ra bao nhiêu khi lát cắt còn cách rạn bấy nhiêu mét</summary>
        static float GanRan(float truoc) => 1 - Mathf.SmoothStep(0, 1, truoc / 34);
        Mesh DungDay(int mau)
        {
            const int W = 256; var hang = new List<float>(); for (float s = -46; s < -.01f; s += 4.6f) hang.Add(s); for (float s = 0, b = .8f; s < 48; s += b, b = Mathf.Min(2.6f, b * 1.07f)) hang.Add(s); int H = hang.Count; var v = new Vector3[W * H]; var c = new Color[W * H]; var t = new List<int>();
            Color cat = Web.Mau("#f4dfae"), bun = Web.Mau("#7f9a94"); var san = new[] { Web.Mau("#d5806a"), Web.Mau("#c0688a"), Web.Mau("#8aa66f"), Web.Mau("#d3a95f"), Web.Mau("#7a86a8") };
            for (int j = 0; j < H; j++) for (int i = 0; i < W; i++)
            {
                float x = Mathf.Lerp(-Nua, Nua, i / (W - 1f)), s = hang[j], y = CaoDay(x, s), n = Mathf.PerlinNoise(x * .17f + 31, s * .17f + 77), n2 = Mathf.PerlinNoise(x * .55f + 5, s * .55f + 9); int loai = (int)(Mathf.PerlinNoise(x * .07f + 3, s * .07f + 8) * 9.9f) % 5;
                float ran = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.38f, .58f, n)) * Mathf.InverseLerp(-13, -6, y); var m = Color.Lerp(Color.Lerp(cat, bun, Mathf.InverseLerp(-9, -22, y) * .8f), san[loai], ran * .85f) * (.84f + .32f * n2); m.a = 1; v[j * W + i] = Web.T3(x, y + (s > 1 ? ran * n2 * .6f : 0), z0 - s); c[j * W + i] = m;
                if (i < W - 1 && j < H - 1) { int k = j * W + i; t.Add(k); t.Add(k + W); t.Add(k + 1); t.Add(k + 1); t.Add(k + W); t.Add(k + W + 1); }
            }
            var me = new Mesh { name = "DayCat", vertices = v, colors = c }; me.SetTriangles(t, 0); me.RecalculateNormals(); if (me.normals[W * (H - 8) + W / 2].y < 0) { t.Reverse(); me.SetTriangles(t, 0); me.RecalculateNormals(); } return me;
        }
        /// <summary>Tấm nằm đúng lát cắt (z do shader đặt): n ô ngang; cao 0 là vách đất tới y = -60, cao 1 là y 0..1 để shader bám mặt sóng</summary>
        static Mesh TamCat(int n, int cao) { var v = new Vector3[(n + 1) * 2]; var t = new int[n * 6]; for (int i = 0; i <= n; i++) { float x = Mathf.Lerp(-Nua, Nua, i / (float)n); v[i * 2] = new(x, cao == 1 ? 0 : -60); v[i * 2 + 1] = new(x, cao == 1 ? 1 : 0); if (i < n) { int k = i * 2, q = i * 6; t[q] = k; t[q + 1] = k + 1; t[q + 2] = k + 2; t[q + 3] = k + 2; t[q + 4] = k + 1; t[q + 5] = k + 3; } } return new Mesh { name = "TamCat", vertices = v, triangles = t, colors = Enumerable.Repeat(Color.white, v.Length).ToArray(), normals = Enumerable.Repeat(Vector3.forward, v.Length).ToArray() }; }
        Mesh TamPhong() { float z = z0 - 47; var m = new Mesh { name = "Phong", vertices = new[] { new Vector3(-Nua * 2, -60, z), new(-Nua * 2, -.7f, z), new(Nua * 2, -60, z), new(Nua * 2, -.7f, z) }, triangles = new[] { 0, 1, 2, 2, 1, 3 } }; m.colors = Enumerable.Repeat(Color.white, 4).ToArray(); m.normals = Enumerable.Repeat(Vector3.forward, 4).ToArray(); return m; }
        /// <summary>San hô và đá gắn dọc rạn, gộp một lưới: hàng sát lát cắt dày và to, hàng sau thưa dần</summary>
        Mesh DungSanHo(int mau)
        {
            var rng = new System.Random(11 + mau); float R() => (float)rng.NextDouble(); var gop = new List<CombineInstance>(); var bo = Enumerable.Range(0, 10).Select(i => SanHo(i * 7 + 3, 1.7f, i < 6 ? 2 : 1)).ToArray(); var da = Enumerable.Range(0, 4).Select(i => DungDao.Da(1, i * 5 + 2, true)).ToArray();
            foreach (var (s0, s1, buoc, to, dau) in new[] { (.5f, 1.8f, 1.7f, 1.05f, 0), (3f, 6f, 2.6f, 1.25f, 0), (7.5f, 13f, 4.4f, 1.6f, 6) }) for (float x = -78; x < 78; x += buoc * (.6f + .8f * R()))
            {
                float s = Mathf.Lerp(s0, s1, R()), sai = tha.Day(x), doc = Mathf.Abs(tha.Day(x + .8f) - tha.Day(x - .8f)); if (sai > 6 && R() < .62f || doc > 3.2f) continue; bool san = sai < 6.5f && R() < .74f; float co = to * (.62f + .75f * R()) * (san ? 1 : .55f), y = CaoDay(x, s); if (y > -2.2f) co *= .7f;
                gop.Add(new CombineInstance { mesh = san ? bo[dau + rng.Next(dau == 0 ? 6 : 4)] : da[rng.Next(4)], transform = Matrix4x4.TRS(Web.T3(x, y - .12f * co, z0 - s), Quaternion.Euler(0, 360 * R(), 0), Vector3.one * co) });
            }
            if (gop.Count == 0) return null; var m = new Mesh { name = "SanHo", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.CombineMeshes(gop.ToArray(), true, true); foreach (var b in bo) Object.Destroy(b); foreach (var b in da) Object.Destroy(b); return m;
        }
        /// <summary>Bụi san hô: chùm nhánh thuôn xòe ra, đầu nhánh sáng màu; alpha màu đỉnh nhỏ hơn 1 ở ngọn để shader cho lay theo nước</summary>
        static Mesh SanHo(int hat, float cao, int capDau)
        {
            var rng = new System.Random(hat); float R() => (float)rng.NextDouble(); var v = new List<Vector3>(); var c = new List<Color>(); var (goc, dau) = new[] { ("#c8402e", "#ff9a6b"), ("#c43f78", "#ffa3c4"), ("#d98a1e", "#ffe08a"), ("#6d4bb0", "#c3a4f5"), ("#1f8f86", "#8ff0d6"), ("#d2553f", "#ffc08a") }[hat / 7 % 6]; Color cg = Web.Mau(goc), cd = Web.Mau(dau);
            void Nhanh(Vector3 a, Vector3 huong, float dai, float day, float t0, int cap)
            {
                const int S = 5; var b = a + huong * dai; var u = Vector3.Cross(huong, Vector3.forward).normalized; if (u.sqrMagnitude < .1f) u = Vector3.right; var w = Vector3.Cross(huong, u); float t1 = Mathf.Min(1, t0 + .5f), r2 = day * .62f; Color m0 = Color.Lerp(cg, cd, t0), m1 = Color.Lerp(cg, cd, t1);
                for (int i = 0; i < S; i++) { float g0 = i * Mathf.PI * 2 / S, g1 = (i + 1) * Mathf.PI * 2 / S; Vector3 d0 = u * Mathf.Cos(g0) + w * Mathf.Sin(g0), d1 = u * Mathf.Cos(g1) + w * Mathf.Sin(g1); float s = .86f + .22f * R(); void T(Vector3 x, Vector3 y, Vector3 z, Color p, Color q, Color r) { if (Vector3.Dot(Vector3.Cross(y - x, z - x), d0 + d1 + huong * .01f) < 0) { (y, z) = (z, y); (q, r) = (r, q); } v.Add(x); v.Add(y); v.Add(z); c.Add(p * s); c.Add(q * s); c.Add(r * s); } T(a + d0 * day, a + d1 * day, b + d0 * r2, m0, m0, m1); T(a + d1 * day, b + d1 * r2, b + d0 * r2, m0, m1, m1); T(b + d0 * r2, b + d1 * r2, b + huong * r2 * 1.1f, m1, m1, cd); }
                if (cap > 0) for (int i = 0; i < 2; i++) { float g = (i == 0 ? -1 : 1) * (.35f + .35f * R()); Nhanh(b - huong * day * .3f, (Quaternion.Euler(30 * (R() - .5f), 0, g * Mathf.Rad2Deg) * huong).normalized, dai * (.62f + .25f * R()), r2 * .95f, t1, cap - 1); }
            }
            int n = 4 + rng.Next(3); for (int k = 0; k < n; k++) { float g = Mathf.Lerp(-.85f, .85f, (k + .5f) / n) + .2f * (R() - .5f); Nhanh(new Vector3(g * .22f, 0, (R() - .5f) * .5f), new Vector3(Mathf.Sin(g), Mathf.Cos(g), (R() - .5f) * 1.3f).normalized, cao * (.36f + .16f * R()), .15f + .05f * R(), 0, capDau); }
            for (int i = 0; i < c.Count; i++) { var m = c[i]; m.a = 1 - .3f * Mathf.Clamp01(v[i].y / cao); c[i] = m; } var me = new Mesh { name = "SanHo" }; me.SetVertices(v); me.SetColors(c); me.SetUVs(0, new Vector2[v.Count]); me.SetTriangles(Enumerable.Range(0, v.Count).ToArray(), 0); me.RecalculateNormals(); me.RecalculateBounds(); return me;
        }
        /// <summary>Cọc đo ở mép trái: vạch từng sải, vạch dài mỗi năm sải</summary>
        static Mesh CotThuoc(int anToan)
        {
            var v = new List<Vector3>(); var c = new List<Color>(); var t = new List<int>(); float zz = 0; void Hop(float x, float y, float w, float h, Color m) { int k = v.Count; v.Add(new(-x, y - h / 2, zz)); v.Add(new(-x, y + h / 2, zz)); v.Add(new(-x - w, y - h / 2, zz)); v.Add(new(-x - w, y + h / 2, zz)); for (int i = 0; i < 4; i++) c.Add(m); t.AddRange(new[] { k, k + 1, k + 2, k + 2, k + 1, k + 3 }); }
            Color sang = Web.Mau("#fff4d6"), vang = Web.Mau("#ffd36b"), toi = Web.Mau("#123240"); for (int v2 = 0; v2 < 2; v2++) { bool vien = v2 == 0; float n = vien ? .12f : 0; zz = v2 * .05f; Hop(-n, -7.5f * Sai + .5f, .2f + 2 * n, 15 * Sai + 1 + 2 * n, vien ? toi : sang); for (int i = 0; i <= 15; i++) { bool to = i % 5 == 0 || i == anToan; if (vien) { Hop(.2f, -i * Sai, (to ? 1.7f : .75f) + n, (to ? .2f : .12f) + 2 * n, toi); continue; } Hop(.2f, -i * Sai, to ? 1.7f : .75f, to ? .2f : .12f, i == anToan && i > 0 ? vang : sang); } }
            var m = new Mesh { name = "Thuoc" }; m.SetVertices(v); m.SetColors(c); m.SetTriangles(t.Concat(t.AsEnumerable().Reverse()).ToArray(), 0); m.SetNormals(Enumerable.Repeat(Vector3.up, v.Count).ToArray()); m.RecalculateBounds(); return m;
        }

        // ---------- Chạy ----------
        float MayMuon => theo ? Mathf.Clamp(tha.x + 2, -tha.rong + 24, tha.rong - 22) : tha.x * .42f;
        /// <summary>Vòng loang và bụi cát chỗ chì vừa chạm</summary>
        public void Cham() { chamLuc = buiLuc = Time.time; chamCho = new(tha.x, -tha.sau * Sai); }
        public void Bao(string s, bool tot) { bao.text = s; bao.EnableInClassList("do-tot", tot); bao.EnableInClassList("do-xau", !tot); bao.RemoveFromClassList("hide"); U.Vao(bao, "do-nho"); var c = s; bao.schedule.Execute(() => { if (bao.text == c) bao.AddToClassList("hide"); }).StartingIn(2300); }
        /// <summary>Vị trí trên lát cắt; truoc: mét về phía máy quay</summary>
        /// <summary>Chỗ con trỏ chỉ vào trên mặt cắt, tính bằng x của ThaDo</summary>
        public float? XTai(Vector2 chuot) { Vector3 a = Cho(0, 0), b = Cho(1, 0); var tia = sk.may.Cam.ScreenPointToRay(chuot); return new Plane(a, b, Cho(0, 1)).Raycast(tia, out float t) ? Vector3.Dot(tia.GetPoint(t) - a, (b - a).normalized) : null; }
        public Vector3 Cho(float x, float sau, float truoc = .3f) => Web.T3(x, -sau * Sai, z0 + truoc);
        static float Em(float t) { t = Mathf.Clamp01(t); return t * t * t * (t * (6 * t - 15) + 10); }
        /// <summary>Lát cắt luôn đi trước mạn ghe, từ phía máy quay quét vào</summary>
        void DatCat() { float cat = Mathf.Lerp(Mathf.Max(gheTu.z + GheLui, z0) + 34, z0, Em(mo * 1.08f)); DatCat(cat); }

        public void Khung(float dt)
        {
            if ((cho -= dt) <= 0) mo = Mathf.MoveTowards(mo, 1, dt / GiayMo); DatCat(); float t = Time.time, x = tha.x, y = -tha.sau * Sai, e = Em(mo), zg = z0 - GheLui, zd = z0 + DayTruoc;
            var p = Web.T3(x - 10.6f, 0, zg); var (cao, phap) = SongBien.Thuyen(p, Vector3.left, t, .55f); p.y = cao - .15f; var q = Quaternion.FromToRotation(Vector3.up, phap) * Quaternion.Euler(0, 0, tha.v * .22f); sk.ghe.SetPositionAndRotation(Vector3.Lerp(gheTu, p, e), Quaternion.Slerp(gheQuay, q, Em((mo - .22f) / .78f))); sk.ghe.localScale = Vector3.one * Mathf.Lerp(coTu, CoGhe, e);
            bool tren = tha.pha == ThaDo.Pha.Cho, hien = mo > .82f && !cat; foreach (var o in new[] { sao, day, chi, thuocCot }) o.gameObject.SetActive(hien); float dau = 4.9f + cao * .6f; if (tren) y = 1.7f + .2f * Mathf.Sin(t * 1.9f); float lac = tren ? -tha.v * .05f + .12f * Mathf.Sin(t * 1.9f) : 0;
            Vector3 a = Web.T3(x - 3.4f, dau - .5f, zg + .3f), b = Web.T3(x + .1f, dau + .05f, zd); sao.position = (a + b) / 2; sao.localScale = new(.2f, .2f, Vector3.Distance(a, b)); sao.rotation = Quaternion.LookRotation(b - a); day.position = Web.T3(x + lac / 2, (dau + y + 1) / 2, zd); day.localScale = new(.13f, Mathf.Max(.05f, dau - y - 1), .13f); day.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(lac, dau - y) * -Mathf.Rad2Deg); chi.position = Web.T3(x + lac, y, zd);
            for (int i = 0; i < nut.Count; i++) { float ny = y + 1.2f + (i + 1) * Sai; nut[i].gameObject.SetActive(hien && ny < dau - .1f && ny < 1); nut[i].position = Web.T3(x, ny, zd); }
            float bu = t - buiLuc; for (int i = 0; i < 16; i++) { bool co = bu < 1.1f; bui[i].gameObject.SetActive(co); if (!co) continue; float u = bu / 1.1f, g = Mathf.PI * (.08f + .84f * buiX[i]); bui[i].position = Web.T3(chamCho.x + Mathf.Cos(g) * 3.6f * u, chamCho.y + Mathf.Sin(g) * 3 * u * (1.4f - u) + .2f, zd + (buiX[(i * 5) % 16] - .3f) * 2 * u); bui[i].localScale = Vector3.one * .55f * (1 - u) * (.5f + buiX[(i * 7) % 16]); }
            var kg = new Vector4[3]; for (int i = 0; i < kenh.Count && i < 3; i++) { var k = kenh[i]; if (k.daMo) k.mo = Mathf.MoveTowards(k.mo, 1, dt * .9f); kg[i] = new(k.x, k.nua, k.mo, k.sau); } Shader.SetGlobalVectorArray("_MCKenh", kg); Shader.SetGlobalVector("_MCChi", new Vector4(chamCho.x, chamCho.y, Mathf.Clamp01((t - chamLuc) / 1.1f), 0));

            // Cọc đo đứng ở mép trái khung hình, đi theo máy quay
            var cam = sk.may.Cam; float W = lop.resolvedStyle.width; if (hien) { var tia = cam.ViewportPointToRay(new(.045f, .46f)); float xt = -tia.GetPoint((zd - tia.origin.z) / tia.direction.z).x; thuocCot.position = Web.T3(xt, 0, zd); foreach (var (l, s) in thuoc) { var v = sk.LenPanel(Web.T3(xt + 2.2f, -s * Sai, zd)); l.style.left = v.x; l.style.top = v.y; } } foreach (var (l, _) in thuoc) U.Hien(l, hien);
            U.Hien(dem, hien && tha.pha == ThaDo.Pha.Xuong && tha.sau > .4f); if (tha.pha == ThaDo.Pha.Xuong) dem.text = Mathf.FloorToInt(tha.sau) + " sải"; var n2 = sk.LenPanel(Web.T3(x, y + .6f, zd)); dem.style.left = Mathf.Clamp(n2.x + 28, 12, Mathf.Max(12, W - 130)); dem.style.top = n2.y; var bq = sk.LenPanel(Web.T3(chamCho.x, chamCho.y + 3.4f, zd)); bao.style.left = Mathf.Clamp(bq.x, 260, Mathf.Max(260, W - 260)); bao.style.top = bq.y;
        }
        public void May(Camera c)
        {
            // Đứng phía mũi ghe, lệch phải và cao hơn mặt nước, nhìn chéo xuống lát cắt
            const float Lech = 21 * Mathf.Deg2Rad, Cui = 15.5f * Mathf.Deg2Rad, Goc = 33; mayX = Mathf.Lerp(mayX, MayMuon, 1 - Mathf.Exp(-2.6f * Mathf.Min(Time.deltaTime, .1f))); float xa = (theo ? 78 : 83) * Mathf.Max(1, 1.7778f / c.aspect); var nhin = Web.T3(mayX - 1.5f, -6.8f, z0); var cho = nhin + Web.T3(Mathf.Sin(Lech) * Mathf.Cos(Cui), Mathf.Sin(Cui), Mathf.Cos(Lech) * Mathf.Cos(Cui)) * xa; var q = Quaternion.LookRotation(nhin - cho);
            float e = Em(mo); c.fieldOfView = Mathf.Lerp(mayRong, Goc, e); c.transform.SetPositionAndRotation(Vector3.Lerp(mayTu, cho, e), Quaternion.Slerp(mayQuay, q, e)); RenderSettings.fogStartDistance = Mathf.Lerp(85, 105, e); RenderSettings.fogEndDistance = Mathf.Lerp(290, 330, e); RenderSettings.fogColor = c.backgroundColor = suong; sk.bienHaiTrinh.transform.position = SongBien.Neo(Web.T3(mayX, 0, Mathf.Lerp(gheTu.z, z0 - 10, e)));
        }
        bool cat; /// <summary>Đo xong: cất dây dò, cọc đo và chữ, biển vẫn cắt</summary>
        public void CatDo() { cat = true; U.Hien(bao, false); }
        /// <summary>Bắt đầu khép: cất dây dò, cọc đo và chữ, ghi lại chỗ máy quay và ghe đang đứng</summary>
        public void Khep() { foreach (var o in new[] { sao, day, chi, thuocCot }) o.gameObject.SetActive(false); foreach (var o in nut.Concat(bui)) o.gameObject.SetActive(false); foreach (var (l, _) in thuoc) U.Hien(l, false); U.Hien(dem, false); U.Hien(bao, false); var c = sk.may.Cam.transform; khep = (c.position, c.rotation, sk.may.Cam.fieldOfView, sk.ghe.position, sk.ghe.rotation, Time.time); }
        (Vector3 mp, Quaternion mq, float goc, Vector3 gp, Quaternion gq, float luc) khep;
        /// <summary>Gọi sau khi cảnh lái ghe đã đặt máy quay và ghe vào chỗ của nó: kéo dần từ chỗ cũ sang, lát cắt lùi về phía máy quay. Trả về true khi xong</summary>
        public bool DangKhep(Camera c)
        {
            float e = Em((Time.time - khep.luc) / 1.6f), cat = Mathf.Lerp(z0, Mathf.Max(sk.ghe.position.z, z0) + 40, Em((Time.time - khep.luc) / 1.6f * 1.1f)); DatCat(cat);
            c.fieldOfView = Mathf.Lerp(khep.goc, c.fieldOfView, e); c.transform.SetPositionAndRotation(Vector3.Lerp(khep.mp, c.transform.position, e), Quaternion.Slerp(khep.mq, c.transform.rotation, e)); sk.ghe.SetPositionAndRotation(Vector3.Lerp(khep.gp, sk.ghe.position, e), Quaternion.Slerp(khep.gq, sk.ghe.rotation, e)); sk.ghe.localScale = Vector3.one * Mathf.Lerp(CoGhe, 1, e); return e >= 1;
        }
        /// <summary>Dọn hẳn: biển liền lại, chữ và cọc đo biến mất</summary>
        public void Bo() { Chim(1e6f); if (goc) Object.Destroy(goc.gameObject); foreach (var (l, _) in thuoc) l.RemoveFromHierarchy(); dem.RemoveFromHierarchy(); bao.RemoveFromHierarchy(); Tat(); }
        void DatCat(float cat) { CatNay = cat; Shader.SetGlobalVector("_HTCat", new Vector4(cat, 1)); so.w = GanRan(cat - z0); Shader.SetGlobalVector("_MCSo", so); Chim(cat); }
        /// <summary>z của lát cắt lúc này; null khi biển còn liền. Mưa chỉ rơi phía sau nó</summary>
        public static float? CatNay { get; private set; }
        public static void Tat() { CatNay = null; Shader.SetGlobalVector("_HTCat", Vector4.zero); }
    }

    /// <summary>Hai người trên ghe bầu: người chơi trong vai thủy thủ học việc đứng phía mũi, Cai thuyền ở giữa thân. Đứng yên trên ghe qua mọi cảnh trên biển.</summary>
    public static class ThuyenVien
    {
        public const string NguoiChoi = "ThuyThuHocViec";
        public static Transform Len(SanKhau sk)
        {
            var co = sk.ghe.Find("ThuyenVien"); if (co) return co; var goc = new GameObject("ThuyenVien").transform; goc.SetParent(sk.ghe, false);
            void Nguoi(string ten, float x, float y, float ry, Vector2 tay) { var o = Object.Instantiate(sk.doDao.First(g => g.name == ten), goc); o.name = ten; foreach (var cc in o.GetComponentsInChildren<Collider>()) Object.Destroy(cc); foreach (var t in o.GetComponentsInChildren<Transform>()) if (t.name == "DayThung") t.gameObject.SetActive(false); o.transform.localPosition = new(x, y, -.05f); o.transform.localRotation = Quaternion.Euler(0, ry, 0); o.transform.localScale = Vector3.one * 1.2f; var p = o.AddComponent<NpcPose>(); p.model = o.transform; p.phaseOffset = x; p.tayVuon = tay; }
            Nguoi(NguoiChoi, -2.16f, .94f, 60, new(-1.05f, -.3f)); Nguoi("CaiThuyen", .66f, .82f, -62, new(-.5f, .6f)); return goc;
        }
        /// <summary>Ai đang nói thì người đó đưa tay</summary>
        public static void Noi(SanKhau sk, string nguoi) { var g = sk.ghe.Find("ThuyenVien"); if (!g) return; for (int i = 0; i < g.childCount; i++) if (g.GetChild(i).TryGetComponent<NpcPose>(out var p)) p.speaking = nguoi != null && string.Equals(p.name, nguoi == "intern" ? NguoiChoi : nguoi, System.StringComparison.OrdinalIgnoreCase); }
        public static void Xuong(SanKhau sk) { var co = sk.ghe.Find("ThuyenVien"); if (co) { co.name = "x"; Object.Destroy(co.gameObject); } }
    }
}
