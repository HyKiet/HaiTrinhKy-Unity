using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Sân khấu trên sàn ghe: Cai thuyền và thực tập sinh đứng hai đầu cái rương gỗ. Máy quay nhìn vào giữa hai người và ngả về phía người đang nói.
    /// Trai(): Cai thuyền trải hải đồ lên nắp rương. MoRuong(): nắp bật, hai trang ghi chép bay ra. Mọi chỗ đứng tính theo ghe (x âm là mũi, z dương là mạn quay ra máy).
    /// </summary>
    public class CanhThuyen
    {
        const float San = 1f, X = -.78f, Z = -.12f; readonly float DaiBanDo, RongBanDo; const int Doan = 72;
        readonly SanKhau sk; readonly Transform nap, ban, cuonChan1, cuonChan2; readonly Transform[] trang = new Transform[2]; readonly Mesh luoi; readonly Vector3[] v = new Vector3[(Doan + 1) * 4], n = new Vector3[(Doan + 1) * 4]; readonly NpcPose tapSu, caiThuyen;
        float trai = -1, cuon = -1, mo = -1, dong = -1, lech, gan, cao, nhin, soi, sCu = -1, gio;
        /// <summary>Máy quay cúi xuống tấm bản đồ (bảng ghép sắp mở ngay trên đó)</summary>
        public bool nhinBan;
        public bool DaTrai => trai >= 0; public bool TraiXong => trai > 2.1f; public bool DaMo => mo >= 0; public bool TrangRa => mo > 2.5f; public bool DaDong => dong > 1.5f;

        /// <param name="giay">Vật liệu của tấm bản đồ sẽ trải ra; bỏ trống là tấm hải đồ chép tay</param>
        public CanhThuyen(SanKhau sk, Material giay = null, float dai = 1.42f, float rong = .89f)
        {
            this.sk = sk; DaiBanDo = dai; RongBanDo = rong; var goc = ThuyenVien.Len(sk); tapSu = goc.Find(ThuyenVien.NguoiChoi).GetComponent<NpcPose>(); caiThuyen = goc.Find("CaiThuyen").GetComponent<NpcPose>();
            Transform Vat(string ten, Vector3 cho) { var t = Object.Instantiate(sk.doDao.First(d => d.name == ten), goc).transform; t.name = ten; foreach (var c in t.GetComponentsInChildren<Collider>()) Object.Destroy(c); t.localPosition = cho; t.localRotation = Quaternion.identity; return t; }
            Vat("RuongGo", new(X, San, Z)); nap = Vat("NapRuong", new(X, San + .56f, Z - .45f));
            // Tấm bản đồ: mặt trên có hình, mặt dưới là giấy trơn; cuộn lại và trải ra bằng cách tính lại đỉnh lưới
            var uv = new Vector2[v.Length]; var tam = new List<int>(); int H = Doan + 1; for (int i = 0; i <= Doan; i++) { float u = i / (float)Doan; uv[i] = new(u, 0); uv[H + i] = new(u, 1); uv[2 * H + i] = new(.5f + .1f * u, .55f); uv[3 * H + i] = new(.5f + .1f * u, .65f); if (i == Doan) break; int a = i, b = H + i; tam.AddRange(new[] { a, b, a + 1, a + 1, b, b + 1 }); a = 2 * H + i; b = 3 * H + i; tam.AddRange(new[] { a, a + 1, b, a + 1, b + 1, b }); }
            luoi = new Mesh { name = "BanDoTrai" }; luoi.MarkDynamic(); luoi.vertices = v; luoi.uv = uv; luoi.SetTriangles(tam, 0); luoi.colors = Enumerable.Repeat(Color.white, v.Length).ToArray(); luoi.bounds = new Bounds(Vector3.zero, Vector3.one * 4);
            ban = Giay("BanDo", luoi, giay ? giay : sk.vatHaiDo, goc); ban.localPosition = new(X + DaiBanDo / 2, San + .652f, Z); Uon(0); cuonChan1 = Vat("ConChan", new(X + DaiBanDo / 2 - .09f, San + .655f, Z - RongBanDo / 2 + .1f)); cuonChan2 = Vat("ConChan", new(X + DaiBanDo / 2 - .09f, San + .655f, Z + RongBanDo / 2 - .1f)); cuonChan1.localScale = cuonChan2.localScale = Vector3.zero;
            for (int i = 0; i < 2; i++) { trang[i] = Giay("Trang" + i, Trang(i), sk.vatTrangGhi, goc); trang[i].gameObject.SetActive(false); }
        }
        static Transform Giay(string ten, Mesh m, Material vl, Transform cha) { var r = Hinh.Tao(ten, m, vl, Color.white, cha); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; r.receiveShadows = true; return r.transform; }
        /// <summary>Một trang giấy đứng, hơi cong; ảnh hai trang nằm cạnh nhau nên mỗi trang lấy một nửa</summary>
        static Mesh Trang(int k)
        {
            const int N = 8; const float w = .5f, h = .7f; var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); var n = new List<Vector3>();
            for (int mat = 0; mat < 2; mat++) for (int i = 0; i <= N; i++) for (int j = 0; j < 2; j++) { float y = i / (float)N; float z = .05f * Mathf.Sin(y * Mathf.PI) + .03f * y * y; v.Add(new((j - .5f) * w, (y - .5f) * h, z - mat * .003f)); uv.Add(mat == 0 ? new((k + 1 - j) * .5f, y) : new(.03f, .97f)); n.Add(mat == 0 ? Vector3.forward : Vector3.back); if (i == N || j == 1) continue; int a = mat * (N + 1) * 2 + i * 2; t.AddRange(mat == 0 ? new[] { a, a + 1, a + 2, a + 1, a + 3, a + 2 } : new[] { a, a + 2, a + 1, a + 1, a + 2, a + 3 }); }
            var m = new Mesh { name = "Trang" + k }; m.SetVertices(v); m.SetUVs(0, uv); m.SetNormals(n); m.SetTriangles(t, 0); m.colors = Enumerable.Repeat(Color.white, v.Count).ToArray(); m.RecalculateBounds(); return m;
        }

        /// <summary>Điểm trên mặt tấm bản đồ đã trải (cảnh); u, v tính theo ảnh từ góc trên bên trái</summary>
        public Vector3 ChoTrenBanDo(float u, float v) => sk.ghe.TransformPoint(new Vector3(X + DaiBanDo * (.5f - u), San + .665f, Z + RongBanDo * (v - .5f)));
        /// <summary>Thay ảnh trên tấm bản đồ</summary>
        public void DoiAnh(Texture anh) => ban.GetComponent<MeshRenderer>().material.SetTexture("_BaseMap", anh);
        public void Trai() { if (DaTrai) return; trai = 0; sk.am.Sfx("paper"); }
        /// <summary>Cuộn hải đồ lại rồi cất đi</summary>
        public void Cuon() { if (cuon < 0 && DaTrai) { cuon = 0; sk.am.Sfx("paper", .6f); } }
        public void MoRuong() { if (DaMo) return; ban.gameObject.SetActive(false); cuonChan1.gameObject.SetActive(false); cuonChan2.gameObject.SetActive(false); mo = 0; sk.am.Sfx("thud", .45f); }
        /// <summary>Hai trang bay về rương, nắp đóng lại</summary>
        public void DongRuong() { if (dong < 0) { dong = 0; sk.am.Sfx("paper"); } }

        /// <summary>Uốn lưới: s mét đầu nằm phẳng, phần còn lại cuộn tròn lên trên</summary>
        void Uon(float s)
        {
            if (Mathf.Abs(s - sCu) < 1e-4f) return; sCu = s; const float day = .011f; int H = Doan + 1; float con = DaiBanDo - s, R = Mathf.Sqrt(.03f * .03f + con * day / Mathf.PI), goc = 0, q0 = s;
            for (int i = 0; i <= Doan; i++)
            {
                float q = i * DaiBanDo / Doan; Vector2 p; Vector2 ph;
                if (q <= s) { p = new(q, .006f * Mathf.Sin(q * 5.2f) * Mathf.Min(1, con * 8)); ph = Vector2.up; }
                else { float r = Mathf.Sqrt(Mathf.Max(.0004f, R * R - (q - s) * day / Mathf.PI)); goc += (q - q0) / r; q0 = q; p = new(s + r * Mathf.Sin(goc), R - r * Mathf.Cos(goc)); ph = new(-Mathf.Sin(goc), Mathf.Cos(goc)); }
                for (int m = 0; m < 2; m++) for (int k = 0; k < 2; k++) { int j = (m * 2 + k) * H + i; v[j] = new Vector3(-p.x, p.y, (.5f - k) * RongBanDo) - new Vector3(-ph.x, ph.y, 0) * (m * .003f); n[j] = new Vector3(-ph.x, ph.y, 0) * (m == 0 ? 1 : -1); }
            }
            luoi.vertices = v; luoi.normals = n;
        }
        static float Doi(float t, float a, float b) => LuotMay.Em(Mathf.InverseLerp(a, b, t));

        /// <summary>Chạy mỗi khung, kể cả lúc nhân vật đang nói. nguoi: ai đang nói, null là không ai.</summary>
        public void Khung(float dt, string nguoi)
        {
            gio += dt; tapSu.speaking = nguoi == "intern"; caiThuyen.speaking = nguoi == "caiThuyen"; if (trai >= 0) trai += dt; if (cuon >= 0) cuon += dt; if (mo >= 0) mo += dt; if (dong >= 0) dong += dt;
            float ve = 1 - Mathf.Exp(-2.2f * dt); lech = Mathf.Lerp(lech, nguoi == "caiThuyen" ? 1 : nguoi == "intern" ? -1 : 0, ve); gan = Mathf.Lerp(gan, nguoi != null ? 1 : 0, ve); cao = Mathf.MoveTowards(cao, DaTrai && !DaMo ? 1 : 0, dt / 1.4f); nhin = Mathf.MoveTowards(nhin, nhinBan ? 1 : 0, dt / 1.5f); soi = Mathf.MoveTowards(soi, DaMo && dong < 0 ? 1 : 0, dt / 1.6f);
            if (ban.gameObject.activeSelf) { float s = trai < 0 ? 0 : Doi(trai, .45f, 1.95f) * (DaiBanDo - .05f); if (cuon >= 0) s *= 1 - Doi(cuon, .1f, 1.2f); Uon(s); float de = cuon >= 0 ? 1 - Doi(cuon, 0, .25f) : Doi(trai, .5f, .9f); cuonChan1.localScale = cuonChan2.localScale = Vector3.one * de; }
            // Cai thuyền khom xuống đẩy cuộn giấy ra rồi gõ tay lên bản đồ; thực tập sinh cúi theo mà nhìn
            float day = trai >= 0 && cuon < 0 ? Doi(trai, 0, .45f) : 0, buong = Doi(trai, 1.9f, 2.4f); caiThuyen.vuon = day * (1 - buong) + (mo >= 0 && dong < 0 ? Doi(mo, 0, .35f) * (1 - Doi(mo, .9f, 1.4f)) : 0); caiThuyen.go = day * buong * (nguoi == "narrator" || nguoi == "caiThuyen" ? 1 : 0); caiThuyen.cui = Mathf.Max(day * (1 - .45f * buong), caiThuyen.vuon); tapSu.cui = Mathf.Max(day * Doi(trai, .7f, 1.6f) * .8f, mo >= 0 && dong < 0 ? Doi(mo, .6f, 1.4f) * .55f : 0);
            if (mo < 0) return; float he = Doi(mo, .25f, 1.15f) * (dong < 0 ? 1 : 1 - Doi(dong, .75f, 1.45f)); nap.localRotation = Quaternion.Euler(-104 * he - 4 * Mathf.Sin(Mathf.Clamp01(mo - 1.15f) * 9) * Mathf.Exp(-Mathf.Max(0, mo - 1.15f) * 4) * (dong < 0 ? 1 : 0), 0, 0);
            for (int i = 0; i < 2; i++)
            {
                float k = Doi(mo, .85f + i * .3f, 2.1f + i * .3f) * (dong < 0 ? 1 : 1 - Doi(dong, i * .12f, .75f + i * .12f)); trang[i].gameObject.SetActive(k > .01f); if (k <= .01f) continue; float ben = i == 0 ? 1 : -1;
                var a = new Vector3(X - .3f, San + .3f, Z); var b = new Vector3(X + ben * .34f, San + 1.72f + .025f * Mathf.Sin(gio * 1.6f + i * 2), Z + .72f); var giua = new Vector3(X + ben * .75f, San + 1.9f, Z + .1f); trang[i].localPosition = Vector3.Lerp(Vector3.Lerp(a, giua, k), Vector3.Lerp(giua, b, k), k);
                trang[i].localRotation = Quaternion.Euler(-12 + (1 - k) * 86 + 2.5f * Mathf.Sin(gio * 1.3f + i), ben * 9 + (1 - k) * ben * 210, ben * -5 + 2 * Mathf.Sin(gio * 1.1f + i * 1.7f)); trang[i].localScale = Vector3.one * Mathf.Lerp(.45f, 1, k);
            }
        }
        /// <summary>Đặt máy quay theo ghe; bỏ bớt độ chòng chành của sóng cho đỡ chóng mặt</summary>
        public void May(Camera c)
        {
            var g = sk.ghe; var ngang = Vector3.ProjectOnPlane(g.forward, Vector3.up).normalized; var q = Quaternion.LookRotation(ngang); var o = g.position; o.y *= .5f; Vector3 T(float x, float y, float z) => o + q * new Vector3(x, y, z); float t = Time.time, l = LuotMay.Em(nhin), r = LuotMay.Em(soi);
            var toi = T(X + lech * .42f, 1.78f, 0); var tu = T(X - lech * 2.1f + .16f * Mathf.Sin(t * .31f), 2.65f + .06f * Mathf.Sin(t * .43f), 5.9f - gan * .55f); float gocNhin = 36, h = LuotMay.Em(cao); toi += q * new Vector3(0, -.3f, 0) * h; tu += q * new Vector3(0, 1.05f, -.75f) * h;
            if (r > 0) { toi = Vector3.Lerp(toi, T(X, 2.3f, Z), r); tu = Vector3.Lerp(tu, T(X + .06f * Mathf.Sin(t * .31f), 3.1f, 3.7f), r); }
            if (l > 0) { toi = Vector3.Lerp(toi, T(X, San + .6f, Z + .02f), l); tu = Vector3.Lerp(tu, T(X, San + 2.55f, Z + 1.35f), l); gocNhin = Mathf.Lerp(gocNhin, 32, l); }
            c.fieldOfView = gocNhin; c.transform.position = tu; c.transform.LookAt(toi); RenderSettings.fogStartDistance = 110; RenderSettings.fogEndDistance = 420;
        }
    }
}
