using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Sa bàn: công trình mọc lên theo tiến độ, nhãn đảo, dải vùng biển, phao và dây dò, tia hải đăng, hải âu.</summary>
    public partial class SanKhau
    {
        class CongTrinh { public string id, mo; public int nam, thu; public Transform t; public Vector3 co; public bool hien; public float s, v, cho; }
        class NhanDat { public VisualElement e, que, dinh; public Label sao; public Label chu; public string ten, id, loai; public Vector3 cho; public float xa; public Rect hop; public bool hien; }
        readonly List<CongTrinh> ct = new(); readonly List<NhanDat> nhanSaBan = new(); readonly HashSet<string> daDung = new(); readonly List<(Transform t, float luc, MeshRenderer r)> song = new();
        readonly List<Transform> hacAu = new(), phao = new(), canhQuat = new(); Transform tiaDen, doDay; MeshRenderer doVong, doDayR; float vungMuc;
        /// <summary>Hoạt động đã xong, để biết công trình nào đã có trên sa bàn</summary>
        public Func<string, bool> DaXong = _ => false;
        /// <summary>Khác null: hiện công trình theo năm trên thanh thời gian (màn kết)</summary>
        [NonSerialized] public int? nam;
        [NonSerialized] public bool nhanBamDuoc, anNhan; [NonSerialized] public int vungSang, vungNhay = -1; [NonSerialized] public bool hienVung;
        public readonly List<string> NhanDaBam = new(); public bool DaXoay, DaPhong; float phuongGoc, xaGoc; bool daToi;
        /// <summary>Có hoạt động đang chờ cú bấm lên mặt biển (tọa độ web x, z)</summary>
        public Action<float, float> BamBien;
        /// <summary>Chỗ nên bấm: dây dò sáng vàng</summary>
        public Func<float, float, bool> ChoBam;

        internal static float SEA => ND.G["archipelago"]["SEA_Y"].F;
        public static IEnumerable<string> MoNhom(string id) { var g = ND.G["structures"]["BUILD_GROUPS"][id]; return g.LaDay ? g.Select(x => x.S) : new[] { id }; }

        void DungSaBan()
        {
            foreach (var v in saBan.vat.Where(v => v.name.EndsWith("__canh"))) { v.SetParent(saBan[v.name[..^6]], true); canhQuat.Add(v); }
            int i = 0; foreach (var j in ND.G["structures"]["STRUCTURES"]) { var t = saBan["CT_" + j["id"].S]; if (!t) continue; ct.Add(new CongTrinh { id = j["id"].S, mo = j["unlock"].S, nam = j["year"].I, thu = i++, t = t, co = t.localScale }); t.gameObject.SetActive(false); }
            for (int k = 0; k < 3; k++) hacAu.Add(Hinh.Tao("HaiAu", Hinh.HaiAu, vatSang, Web.Mau("#fbf6ea"), saBan.transform).transform);
            var den = ND.G["structures"]["STRUCTURES"].First(x => x["id"].S == "hai-dang"); tiaDen = new GameObject("TiaDen").transform; tiaDen.SetParent(saBan.transform, false); tiaDen.localPosition = Web.T3(den["x"].F, den["y"].F + .125f * den["s"].F, den["z"].F);
            var tiaR = Hinh.Tao("Tia", Hinh.Non(.02f), vatMo, Web.Mau("#fff1b8", .03f), tiaDen); tiaR.material.SetFloat("_Dst", 1); var tia = tiaR.transform; tia.localScale = new(.18f, 1.8f, .18f); tia.SetLocalPositionAndRotation(Vector3.right * 1.8f, Quaternion.Euler(0, 0, 90));
            doDay = new GameObject("DoDay").transform; doDay.SetParent(saBan.transform, false); doVong = Hinh.Tao("Vong", Hinh.Vong(.72f), vatMo, Color.white, doDay); doVong.transform.localPosition = Vector3.up * .022f; doVong.transform.localScale = Vector3.one * .042f;
            doDayR = Hinh.Tao("Day", Hinh.Hop, vatMo, Color.white, doDay); doDayR.transform.localPosition = Vector3.up * .15f; doDayR.transform.localScale = new(.005f, .26f, .005f); doDay.gameObject.SetActive(false);
        }
        public void DungNhan(VisualElement lop)
        {
            lopNhan = lop; var a = ND.G["archipelago"];
            void Them(string loai, string id, string ten, Vector3 cho, float xa)
            {
                var n = new NhanDat { loai = loai, id = id, ten = ten, cho = cho, xa = xa }; n.e = U.El<VisualElement>(lop, "bien bien-" + loai); n.que = U.O(n.e, "bien-que"); n.dinh = U.O(n.e, "bien-dinh"); if (loai == "group") { n.sao = U.L(n.e, "bien-chu bien-sao", "✦"); n.sao.pickingMode = PickingMode.Ignore; } n.chu = U.L(n.e, "bien-chu" + (loai == "group" ? " lora" : ""), ten); n.chu.style.whiteSpace = WhiteSpace.NoWrap; n.e.pickingMode = n.chu.pickingMode = loai == "group" ? PickingMode.Position : PickingMode.Ignore;
                if (loai == "group") n.e.RegisterCallback<ClickEvent>(_ => BamNhan(id)); nhanSaBan.Add(n);
            }
            foreach (var g in a["GROUP_LABELS"]) Them("group", g["id"].S, g["name"].S, new(g["x"].F, SEA + .16f, g["z"].F), 1e9f);
            foreach (var i in a["ISLANDS"].Where(i => i["name"].Co).OrderBy(i => i["featured"].B ? 0 : 1)) { bool ran = i["kind"].S == "reef"; Them(ran ? "reef" : "island", i["id"].S, i["name"].S, new(i["x"].F, SEA + (i["kind"].S == "island" ? .1f : ran ? .035f : .07f), i["z"].F), i["featured"].B ? 8.5f : 5.7f); }
            foreach (var p in a["PLACE_LABELS"]) Them("place", p["name"].S, p["name"].S, new(p["x"].F - .7f, SEA + .34f, p["z"].F), 7.5f);
        }
        public void BamNhan(string id) { if (!nhanBamDuoc || NhanDaBam.Contains(id)) return; NhanDaBam.Add(id); am.Sfx("click"); }
        /// <summary>Về trạng thái đầu của một hoạt động: chỉ còn công trình đã có trong tiến độ</summary>
        public void LamMoiSaBan(string tieuDiem, bool luot = true)
        {
            daDung.Clear(); nam = null; vungSang = 0; vungNhay = -1; hienVung = false; vungMuc = 0; BamBien = null; ChoBam = null; NhanDaBam.Clear(); DaXoay = DaPhong = false; daToi = false; nhanBamDuoc = false; phao.Clear(); DonTam();
            var f = ND.G["archipelago"]["FOCUS"][string.IsNullOrEmpty(tieuDiem) ? "center" : tieuDiem]; if (!f.Co) f = ND.G["archipelago"]["FOCUS"]["center"]; var t = new Vector3(f["x"].F, SEA, f["z"].F);
            if (luot) may.Luot(t, f["dist"].F); else may.Dat(t, .7f, .95f, f["dist"].F);
        }
        public void DungCongTrinh(params string[] ids) { foreach (var i in ids) foreach (var x in MoNhom(i)) daDung.Add(x); }
        public void DatPhao(float x, float z, string mau)
        {
            var p = new GameObject("Phao").transform; p.SetParent(Tam, false); p.localPosition = Web.T3(x, SEA, z); var th = Hinh.Tao("Than", Hinh.Non(.75f, 8), vatLieu, Web.Mau(mau), p).transform; th.localScale = new(.024f, .03f, .024f); th.localPosition = Vector3.down * .015f;
            var d = Hinh.Tao("Den", Hinh.Cau, vatSang, Web.Mau("#fff0b0") * 1.3f, p).transform; d.localScale = Vector3.one * .018f; d.localPosition = Vector3.up * .03f; phao.Add(p); GoiSong(x, z, "#f7f3e6");
        }
        public void GoiSong(float x, float z, string mau) { var r = Hinh.Tao("Song", Hinh.Vong(.8f), vatMo, Web.Mau(mau, .8f), Tam); r.transform.position = Web.T3(x, SEA + .02f, z); song.Add((r.transform, Time.time, r)); }
        public MeshRenderer VongVang(float x, float z) { var r = Hinh.Tao("Dich", Hinh.Vong(.7f), vatMo, Web.Mau("#ffd36b", .85f), Tam); r.transform.position = Web.T3(x, SEA + .02f, z); r.transform.localScale = Vector3.one * .05f; return r; }
        public void VeVien(IList<Vector2> diemWeb, string mau, bool ro = false)
        {
            var l = new GameObject("Vien", typeof(LineRenderer)).GetComponent<LineRenderer>(); l.transform.SetParent(Tam, false); l.material = vatMo; l.material.SetColor("_BaseColor", Web.Mau(mau)); l.loop = true; if (ro) { l.material = vatSang; l.material.SetColor("_BaseColor", Web.Mau(mau) * 1.9f); } l.widthMultiplier = ro ? .034f : .022f; l.numCornerVertices = 4; l.positionCount = diemWeb.Count; for (int i = 0; i < diemWeb.Count; i++) l.SetPosition(i, Web.T3(diemWeb[i].x, SEA + .03f, diemWeb[i].y));
        }

        void KhungSaBan(float dt)
        {
            float t = Time.time; bool daLen = SaBanDaLen;
            foreach (var c in ct)
            {
                bool co = daLen && (nam is { } n ? c.nam <= n : DaXong(c.mo) || daDung.Contains(c.id));
                if (co && !c.hien) { c.hien = true; c.s = c.v = 0; c.cho = c.thu % 10 * .06f; c.t.gameObject.SetActive(true); c.t.localScale = Vector3.one * 1e-4f; }
                else if (!co && c.hien) { c.hien = false; c.t.gameObject.SetActive(false); }
                if (!c.hien) continue; if (c.cho > 0) { c.cho -= dt; if (c.cho <= 0) { var p = Web.T3(c.t.position); if (c.thu % 3 == 0) am.Sfx("pop", .5f); GoiSong(p.x, p.z, "#f7f3e6"); } continue; }
                float d = Mathf.Min(dt, 1 / 30f); c.v += (170 * (1 - c.s) - 13.5f * c.v) * d; c.s += c.v * d; c.t.localScale = c.co * Mathf.Max(c.s, 1e-3f);
            }
            foreach (var q in canhQuat) q.Rotate(Vector3.forward, -170 * dt, Space.Self);
            for (int i = song.Count - 1; i >= 0; i--) { var (tr, luc, r) = song[i]; float k = (t - luc) / 1.2f; if (!tr || k > 1) { if (tr) Destroy(tr.gameObject); song.RemoveAt(i); continue; } tr.localScale = Vector3.one * Mathf.Lerp(.05f, .55f, k) * .6f; var m = r.material.GetColor("_BaseColor"); m.a = .8f * (1 - k); r.material.SetColor("_BaseColor", m); }
            for (int i = 0; i < phao.Count; i++) if (phao[i]) { var p = phao[i].localPosition; p.y = SEA + .01f + Mathf.Sin(t * 2.4f + p.x * -7) * .006f; phao[i].localPosition = p; }
            vungMuc = Mathf.MoveTowards(vungMuc, vungSang, dt * 1.6f); var b = bien.material; b.SetFloat("_ZoneLevel", vungMuc); b.SetFloat("_ZonePulse", vungNhay); b.SetFloat("_ZoneShow", hienVung ? 1 : 0);
            for (int i = 0; i < hacAu.Count; i++)
            {
                var g = hacAu[i]; g.gameObject.SetActive(!khi.bao && daLen && !laBan.gameObject.activeSelf); float a = t * (.22f + i * .03f) + i * 2.1f, r = .8f + i * .25f; var p = new Vector3(.7f + Mathf.Cos(a) * r, .95f + i * .13f + Mathf.Sin(t * .7f + i) * .05f, -2.6f + Mathf.Sin(a) * r);
                g.localPosition = Web.T3(p); g.localRotation = Quaternion.LookRotation(Web.T3(-Mathf.Sin(a), 0, Mathf.Cos(a))) * Quaternion.Euler(0, 0, 14); g.localScale = new Vector3(1, .6f + Mathf.Sin(t * 5 + i * 2) * .9f, 1) * .055f;
            }
            tiaDen.gameObject.SetActive(khi.bao && (DaXong("ch2.station") || daDung.Contains("hai-dang"))); tiaDen.Rotate(0, -51.6f * dt, 0);
            var tro = BamBien != null && may.TrenCanh ? TrenMat(may.Chuot, SEA + .02f) : null; bool coTro = tro is { } q0 && Mathf.Abs(q0.x) < 4 && Mathf.Abs(q0.z) < 4; if (doDay.gameObject.activeSelf != coTro) doDay.gameObject.SetActive(coTro);
            if (coTro) { var p = tro.Value; bool vang = ChoBam == null || ChoBam(p.x, p.z); doDay.position = Web.T3(p.x, SEA, p.z); doDay.localScale = Vector3.one * (vang ? 1 + Mathf.Sin(t * 6) * .12f : 1); var c = Web.Mau(vang ? "#ffd36b" : "#f3ead6", .95f); doVong.material.SetColor("_BaseColor", c); doDayR.material.SetColor("_BaseColor", c); }
            if (!daToi && may.DaToi && daLen) { daToi = true; phuongGoc = may.phuong; xaGoc = may.xa; }
            if (daToi) { DaXoay |= Mathf.Abs(may.phuong - phuongGoc) > .35f; DaPhong |= Mathf.Abs(may.xa - xaGoc) > 1.2f; }
            XepNhan();
        }

        /// <summary>Xếp nhãn: cụm đảo trước, đảo chính, rồi tới đảo nhỏ; nhãn nào đè lên nhãn khác hay đè lên đảo thì ẩn</summary>
        void XepNhan()
        {
            if (lopNhan?.panel == null) return; bool an = anNhan || !SaBanDaLen || DiemThap; var cam = may.Cam; float W = lopNhan.resolvedStyle.width, H = lopNhan.resolvedStyle.height; if (float.IsNaN(W) || W < 10) return;
            float tieu = H / 2 / Mathf.Tan(cam.fieldOfView * Mathf.Deg2Rad / 2), xa = may.xa; var dao = ND.G["archipelago"]["ISLANDS"].Where(i => i["kind"].S == "island").Select(i => { var p = Web.T3(i["x"].F, SEA + .13f, i["z"].F); return (p: LenPanel(p), r: tieu * Mathf.Max(.04f, i["r"].F * .83f) / Vector3.Distance(p, cam.transform.position)); }).ToArray();
            for (int i = 0; i < nhanSaBan.Count; i++)
            {
                var n = nhanSaBan[i]; n.hien = false; bool nhom = n.loai == "group"; var u = Web.T3(n.cho); var v = cam.WorldToViewportPoint(u);
                if (!an && v.z > 0 && v.x is >= 0 and <= 1 && v.y is >= 0 and <= 1 && xa <= n.xa && (nhom || Vector2.Distance(new(n.cho.x, n.cho.z), new(may.tam.x, may.tam.z)) < xa * .61f))
                {
                    var p = LenPanel(u); float w = n.e.resolvedStyle.width, h = n.e.resolvedStyle.height; if (float.IsNaN(w) || w < 1) { w = 160; h = 34; } float x = Mathf.Clamp(p.x - w / 2, 5, W - w - 5), gap = nhom ? 10 : n.loai == "island" ? Mathf.Max(16, .095f * tieu / xa) : 13;
                    for (int l = 0; l < 4 && !n.hien; l++)
                    {
                        float off = gap + (l >= 2 ? h + 8 : 0); var r = new Rect(x, l % 2 == 1 ? p.y + off : p.y - off - h, w, h); if (r.y < 4 || r.yMax > H - 4) continue; bool trong = true;
                        for (int j = 0; j < i && trong; j++) { var b = nhanSaBan[j]; if (b.hien && r.x < b.hop.xMax + 6 && r.xMax + 6 > b.hop.x && r.y < b.hop.yMax + 5 && r.yMax + 5 > b.hop.y) trong = false; }
                        if (!nhom) foreach (var d in dao) if (d.p.x + d.r > r.x && d.p.x - d.r < r.xMax && d.p.y + d.r * .72f > r.y && d.p.y - d.r * .72f < r.yMax) { trong = false; break; }
                        if (trong) { n.hien = true; n.hop = r; bool duoi = l % 2 == 1; float ghim = p.x - x; n.que.style.left = ghim - 1; n.que.style.height = off; n.que.style.top = duoi ? -off : h; n.dinh.style.left = ghim - 5; n.dinh.style.top = (duoi ? -off : h + off) - 5; }
                    }
                }
                U.Hien(n.e, true); n.e.style.visibility = n.hien ? Visibility.Visible : Visibility.Hidden; if (!n.hien) continue; n.e.style.left = n.hop.x; n.e.style.top = n.hop.y;
                if (nhom) { bool xong = NhanDaBam.Contains(n.id); n.sao.text = nhanBamDuoc && xong ? "✓" : "✦"; n.e.EnableInClassList("bien-xong", nhanBamDuoc && xong); }
            }
        }
    }
}
