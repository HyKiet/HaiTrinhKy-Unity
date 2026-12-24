using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace HTK
{
    /// <summary>Cảnh 3D để mờ sau tờ giấy, trang sổ; riêng màn hình đầu và hồ sơ thì để nét. Người chơi không chạm vào cảnh, máy quay chỉ lắc nhẹ cho nền có hồn.</summary>
    public partial class SanKhau
    {
        /// <summary>Lớp hậu kỳ làm mờ, chỉ bật khi có tờ giấy che phía trước</summary>
        public Volume mo; San canh = San.Ban; bool coNen, netRo;
        /// <summary>Đang mở sổ hay cài đặt trên cảnh chơi: cũng làm mờ cảnh</summary>
        public void MoSau(bool co) => mo.enabled = co || coNen && !netRo;
        /// <summary>Cảnh nào, trời nào, máy quay đứng đâu và nhìn đâu (tọa độ Unity)</summary>
        static readonly Dictionary<string, (San san, string khi, Vector3 tu, Vector3 toi, float goc)> CacNen = new()
        {
            ["bien"] = (San.HaiTrinh, "haiTrinh", new(15, 7, -17), new(-6, 5, 12), 42),
            ["binhMinh"] = (San.HaiTrinh, "binhMinh", new(-15, 5, -19), new(5, 6, 12), 42),
            ["phong"] = (San.Phong, "phong", new(.3f, 1.75f, -3.2f), new(-.2f, 1.15f, 3), 50),
            ["tram"] = (San.TramBao, "baoDao", new(26, 9, -22), new(0, 8, 8), 42),
            ["tramNgay"] = (San.TramBao, "ngayTram", new(26, 9, -22), new(0, 8, 8), 42),
            ["dao"] = (San.DaoXanh, "ngay", new(26, 13, -34), new(0, 4, 4), 42),
            ["tieuDe"] = (San.HaiTrinh, "binhMinh", new(-9.5f, 3.6f, -24), new(-7, 7.2f, 8), 40),
            ["hoSo"] = (San.Phong, "phong", new(.25f, 1.5f, -3.45f), new(.3f, 1.22f, 0), 44),
        };
        void DatNen(string ten)
        {
            var n = CacNen[ten]; may.khoa = true; if (ten == "hoSo") { phong.LamAnh(); DatDen(Web.T3(new Vector3(-1.5f, 2.1f, -2.6f)), Web.Mau("#ffe2b8"), 2.2f); } else if (n.san == San.Phong) phong.LamNen(); if (ten == "tieuDe") DungTieuDe();
            if (n.san == San.HaiTrinh)
            {
                foreach (var x in new[] { "Phao", "Ran", "Con" }) haiTrinh[x].gameObject.SetActive(false); bienHaiTrinh.gameObject.SetActive(true); bienHaiTrinh.transform.position = Vector3.zero; ghe.localScale = Vector3.one; Shader.SetGlobalVector("_HTSo", Vector4.zero);
                if (ten == "bien") MauBien("#0d3a5c", "#137a86", "#5fd0bf", "#ffe3b0"); else MauBien("#2a3f68", "#4a7f92", "#8fc4b8", "#ffb98a");
            }
            float dau = Time.time; may.tuDat = c =>
            {
                float t = Time.time - dau; if (n.san == San.HaiTrinh) ghe.SetPositionAndRotation(Vector3.up * (.12f * Mathf.Sin(t * 1.2f) - .15f), Web.Q(0, Mathf.PI / 2, 0) * Quaternion.Euler(1.8f * Mathf.Sin(t * .9f), 0, 1.3f * Mathf.Sin(t * 1.1f)));
                if (ten == "tieuDe" && nguoiDau) { nguoiDau.SetPositionAndRotation(ghe.TransformPoint(new(-5.1f, 1.75f, .75f)), ghe.rotation * Quaternion.Euler(0, 20, 0)); for (int i = 0; i < hauDau.Count; i++) if (hauDau[i].t) { hauDau[i].t.position = hauDau[i].cho + new Vector3(Mathf.Sin(t * .22f + i) * 5, Mathf.Sin(t * .7f + i * 2) * .5f, Mathf.Cos(t * .22f + i) * 3); hauDau[i].t.rotation = Quaternion.Euler(0, 90 - (t * .22f + i) * Mathf.Rad2Deg, 12 * Mathf.Sin(t * .7f + i * 2)); } }
                var ngang = Vector3.Cross(Vector3.up, n.toi - n.tu); c.fieldOfView = n.goc; c.transform.position = n.tu + ngang * (.022f * Mathf.Sin(t * .23f)) + Vector3.up * (ngang.magnitude * .008f * Mathf.Sin(t * .31f)); c.transform.LookAt(n.toi);
            };
        }
        Transform nguoiDau;
        /// <summary>Cảnh màn hình đầu: thực tập sinh đứng trên ghe của người xưa, đảo có hàng cây phía xa</summary>
        void DungTieuDe()
        {
            hauDau.Clear(); var o = Instantiate(doDao.First(g => g.name == "ThucTapSinh"), Tam); foreach (var c in o.GetComponentsInChildren<Collider>()) Destroy(c); foreach (var t in o.GetComponentsInChildren<Transform>()) if (t.name == "DayThung") t.gameObject.SetActive(false); nguoiDau = o.transform; nguoiDau.localScale = Vector3.one * 1.35f; var p = o.AddComponent<NpcPose>(); p.model = nguoiDau;
            void Dao1(Vector3 web, float r, int hat, int cay)
            {
                var d = Hinh.Tao("Dao", DungDao.Dao(r, hat, true), vatLieu, Color.white, Tam).transform; d.position = Web.T3(web); var rng = new System.Random(hat);
                for (int i = 0; i < cay; i++) { float g = i * 2.4f, q = r * .5f * Mathf.Sqrt((i + .5f) / cay); var ten = i % 3 == 0 ? "CayBangVuong" : i % 3 == 1 ? "CayPhongBa" : "CayPhongBa2"; var c = Instantiate(doDao.First(x => x.name == ten), Tam).transform; c.position = Web.T3(web + new Vector3(Mathf.Cos(g) * q, r * .1f, Mathf.Sin(g) * q)); c.rotation = Quaternion.Euler(0, i * 77, 0); c.localScale = Vector3.one * (1.5f + .7f * (float)rng.NextDouble()); }
            }
            RenderSettings.fogStartDistance = 150; RenderSettings.fogEndDistance = 900; BauTroi(); Dao1(new(-12, -.6f, 62), 15, 5, 9); Dao1(new(38, -.8f, 104), 13, 8, 6); foreach (var (x, y, z, k) in new[] { (-6f, 15f, 24f, .8f), (-11, 17, 30, .7f), (2, 13, 20, .9f), (9, 16, 36, .7f) }) { var h = Hinh.Tao("HaiAu", Hinh.HaiAu, vatLieu, Color.white, Tam).transform; h.position = Web.T3(x, y, z); h.localScale = Vector3.one * k; hauDau.Add((h, h.position)); }
        }
        /// <summary>Bầu trời rạng đông vẽ bằng màu đỉnh: xanh dịu ở trên, hồng đào sát biển, quầng nắng sau cánh buồm, mây cụm tròn</summary>
        void BauTroi()
        {
            const int N = 48, M = 28; var v = new List<Vector3>(); var c = new List<Color>(); var t = new List<int>(); Color a0 = Web.Mau("#ffd9a0"), a1 = Web.Mau("#f8b08c"), a2 = Web.Mau("#a9a9cc"), a3 = Web.Mau("#4f86b4"), nang = Web.Mau("#fff0c4"); var tam = new Vector2(.60f, .10f);
            for (int j = 0; j <= M; j++) for (int i = 0; i <= N; i++) { float x = (float)i / N, y = (float)j / M; v.Add(new((x - .5f) * 640, y * 210 - 14, 0)); var m = y < .14f ? Color.Lerp(a0, a1, y / .14f) : y < .42f ? Color.Lerp(a1, a2, (y - .14f) / .28f) : Color.Lerp(a2, a3, Mathf.Min(1, (y - .42f) / .4f)); float q = Mathf.Exp(-((new Vector2(x, y * .36f) - new Vector2(tam.x, tam.y * .36f)).sqrMagnitude) * 90); c.Add(Color.Lerp(m, nang, q)); if (i < N && j < M) { int k = j * (N + 1) + i; t.AddRange(new[] { k, k + N + 1, k + 1, k + 1, k + N + 1, k + N + 2 }); } }
            // Mây: chùm hình tròn, đáy phẳng, đỉnh sáng
            var rng = new System.Random(4); float R() => (float)rng.NextDouble(); foreach (var (mx, my, to) in new[] { (-150f, 58f, 24f), (-70, 92, 18), (96, 74, 26), (168, 50, 20), (28, 112, 16), (-215, 98, 22) })
                for (int k = 0; k < 9; k++) { float g = (k - 4) / 4f, r = to * (.62f - .34f * Mathf.Abs(g)) * (.85f + .3f * R()); var o = new Vector3(mx + g * to * 1.7f, my + r * .35f, -1 - k * .01f); int d = v.Count; v.Add(o); c.Add(Web.Mau("#ffe6cf")); for (int i = 0; i <= 22; i++) { float u = i * Mathf.PI * 2 / 22, y = Mathf.Max(-.35f, Mathf.Sin(u)); v.Add(o + new Vector3(Mathf.Cos(u) * r, y * r, 0)); c.Add(Color.Lerp(Web.Mau("#e9a99b"), Web.Mau("#fff4e2"), y * .6f + .4f)); if (i < 22) t.AddRange(new[] { d, d + i + 2, d + i + 1 }); } }
            var me = new Mesh { name = "BauTroi" }; me.SetVertices(v); me.SetColors(c); me.SetTriangles(t, 0); me.RecalculateBounds(); var o1 = Hinh.Tao("BauTroi", me, vatSang, new Color(1.5f, 1.42f, 1.36f), Tam); o1.transform.position = new Vector3(0, 0, 240);
        }
        readonly List<(Transform t, Vector3 cho)> hauDau = new();
        /// <summary>Màu nước của cảnh hải trình: sâu, vừa, cạn, ánh trời</summary>
        public void MauBien(string sau, string vua, string can, string anh) { var m = bienHaiTrinh.material; m.SetColor("_Deep", Web.Mau(sau)); m.SetColor("_Mid", Web.Mau(vua)); m.SetColor("_Shallow", Web.Mau(can)); m.SetColor("_Anh", Web.Mau(anh)); }
    }
}
