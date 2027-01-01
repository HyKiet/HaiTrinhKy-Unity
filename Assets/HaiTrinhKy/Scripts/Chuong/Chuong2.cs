using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace HTK
{
    /// <summary>
    /// Phần chung của chương 2: người chơi đi lại trên đảo Trạm 48860 (DaoTram). Lo khóa chân khi có người nói, máy quay hai người lúc thoại,
    /// mở mái khi vào nhà, đoạn phim xem nhanh được bằng phím Cách, nút giữ.
    /// </summary>
    public abstract class CanhDao : HoatDong
    {
        protected static J T => ND.G["tram"]; protected DaoTram dao => sk.dao; protected Canh tram; protected string phim; Action xemXong; int phimNoi = -1; bool khoaCu; float moDan = -1; MeshRenderer[] vo; Material[] voVl; protected bool moNha; protected readonly List<Transform> dayGio = new();
        public override San San => San.TramBao; public override bool HudGon => true;
        public override bool AnHud => g.Thoai.Dang || this is BanGiao;
        public override string PhimNho => !tram ? null : xemXong != null ? "daoXem" : phim == "" ? null : phim ?? (dao.DangDi ? "dao" : null);
        /// <summary>Công trình của trạm theo thứ tự dựng trong dữ liệu</summary>
        protected static IEnumerable<string> CongTrinh => T["dung"]["buoc"].SelectMany(x => x["vat"]).Select(v => v.S);

        /// <summary>Đặt lại cảnh trạm: vật nào cũng về đúng chỗ. co: trạm đã dựng xong</summary>
        protected void MoTram(bool co)
        {
            tram = sk.tramBao; tram.DatLai(); vo = tram["Mai"].GetComponentsInChildren<MeshRenderer>().Concat(tram["TuongTruoc"].GetComponentsInChildren<MeshRenderer>()).ToArray(); voVl = vo.SelectMany(r => r.materials).ToArray(); moDan = -1; moNha = false; VeNhaMo(0);
            tram["TauHoi"].gameObject.SetActive(false); foreach (var v in CongTrinh) tram[v].gameObject.SetActive(co); dao.VaChamHet(co); dao.nguoi.day = Vector3.zero; dao.nguoi.rig.them = null; dao.AnBan();
        }
        /// <summary>Mái nhấc lên rồi cùng tường trước tan dần</summary>
        void VeNhaMo(float dt)
        {
            float den = moNha ? 1 : 0, truoc = moDan; moDan = moDan < 0 ? den : Mathf.MoveTowards(moDan, den, dt / .7f); if (moDan == truoc) return; float k = Mathf.SmoothStep(0, 1, moDan); foreach (var r in vo) { r.enabled = k < .97f; r.shadowCastingMode = k > .3f ? UnityEngine.Rendering.ShadowCastingMode.Off : UnityEngine.Rendering.ShadowCastingMode.On; }
            foreach (var m in voVl) m.SetFloat("_Tan", k * 1.02f); tram["Mai"].position = tram["Tram"].position + Vector3.up * (k * 3.5f); // mái, tường và nhà chung một tâm
        }
        protected static Vector3 V(J j) => new(j[0].F, j[1].F, j[2].F);
        protected static Vector3 Cho(Transform t) => Web.T3(t.position);
        /// <summary>Đặt máy theo sáu số [chỗ đứng, chỗ nhìn] trong dữ liệu</summary>
        protected void Quay6(J q, bool cat, float goc = 45) => dao.Phim(new(q[0].F, q[1].F, q[2].F), new(q[3].F, q[4].F, q[5].F), goc, 2.4f, cat);
        protected void DiLai(bool cat = false) { phim = null; dao.DiBo(cat); khoaCu = false; }
        /// <summary>Chiếu một đoạn phim rồi làm tiếp; phím Cách thì sang ngay</summary>
        protected void Xem(float dai, Action sau) { Action mot = null; mot = () => { if (xemXong != mot) return; xemXong = null; sau(); }; xemXong = mot; Hen(dai, mot); }
        public override void PhimCach() => xemXong?.Invoke();
        protected bool DangXem => xemXong != null;
        /// <summary>Dòng chữ ngắn ở đáy màn hình, tự tắt</summary>
        protected Label Nhan(string chu, float dai) { var l = U.L(Lop, "bao-nhan lora", chu); l.pickingMode = PickingMode.Ignore; U.Vao(l, "duoi"); if (dai > 0) l.schedule.Execute(l.RemoveFromHierarchy).StartingIn((long)(dai * 1000)); return l; }
        /// <summary>Nút phải giữ (chuột, chạm) hoặc giữ phím Cách</summary>
        protected VisualElement NutGiu(VisualElement cha, string chu, Action<bool> doi)
        {
            var n = U.O(cha, "nut giua-nut bao-quay"); U.L(n, "", chu).pickingMode = PickingMode.Ignore; n.RegisterCallback<PointerDownEvent>(e => { doi(true); n.CapturePointer(e.pointerId); }); n.RegisterCallback<PointerUpEvent>(e => { doi(false); n.ReleasePointer(e.pointerId); }); n.RegisterCallback<PointerCaptureOutEvent>(_ => doi(false)); return n;
        }
        protected static bool PhimGiu => Keyboard.current is { } k && k.spaceKey.isPressed;

        public override void Ve(float dt)
        {
            if (!tram) return; bool noi = g.Thoai.Dang; var ai = noi ? g.Thoai.Hien.nguoi : null; dao.ban.speaking = ai == "kyThuatVien";
            // Máy quay hai người khi đang nói chuyện ngoài trời, nói xong thì về sau lưng
            if (noi && phimNoi < 0 && ai is "kyThuatVien" or "intern" && dao.Kieu == DaoTram.Nhin.DiBo && dao.ban.gameObject.activeSelf && !dao.TrongNha) CanhNoi();
            if (!noi && phimNoi >= 0) { if (dao.LanPhim == phimNoi && dao.Kieu == DaoTram.Nhin.Phim) DiLai(); phimNoi = -1; }
            if (dao.Kieu == DaoTram.Nhin.DiBo) { bool khoa = noi || g.Dung || phim != null; if (khoa != khoaCu) { khoaCu = khoa; dao.Khoa(khoa); } moNha = dao.TrongNha; }
            VeNhaMo(dt);
        }
        void CanhNoi()
        {
            Vector3 a = dao.ChoNguoi, b = dao.ban.transform.position; if (Vector3.Distance(a, b) is > 7 or < .5f) return; var giua = (a + b) / 2 + Vector3.up * 1.25f; var ngang = Vector3.Cross(Vector3.up, (b - a).normalized); float xa = 2.9f + Vector3.Distance(a, b) * .4f;
            foreach (var h in new[] { ngang, -ngang }.OrderBy(h => Vector3.Dot(h, sk.nang.transform.forward))) // đứng về phía có nắng để thấy rõ mặt
            {
                var cho = giua + (h + (a - b).normalized * .35f).normalized * xa + Vector3.up * .55f; cho.y = Mathf.Max(cho.y, dao.co.Dat.cao.Sample(cho.x, cho.z) + .7f); if (Physics.Linecast(giua, cho, ~(1 << 2), QueryTriggerInteraction.Ignore)) continue;
                dao.Phim(Web.T3(cho), Web.T3(giua - Vector3.up * .35f), 40, 3.4f); phimNoi = dao.LanPhim; var d = b - a; d.y = 0; dao.nguoi.Face(b); return;
            }
        }
        public override void Roi()
        {
            sk.DatDen(Vector3.zero, Color.black, 0); if (!tram) return; moNha = false; moDan = -1; VeNhaMo(0); foreach (var r in vo) r.enabled = true; tram.DatLai(); dao.nguoi.rig.them = null; dao.Giat(0); dao.AnBan(); dao.ban.speaking = false; dao.AnNguoi(true);
        }
        /// <summary>Đường bay của máy quay qua vài mốc (chỗ đứng, chỗ nhìn), êm ở hai đầu</summary>
        protected static Func<float, (Vector3, Vector3, float)> Duong(float dai, float goc, params (Vector3 tu, Vector3 toi)[] m) => t =>
        {
            float u = Mathf.SmoothStep(0, 1, t / dai) * (m.Length - 1); int i = Mathf.Min((int)u, m.Length - 2); float k = u - i; Vector3 C(Func<(Vector3 tu, Vector3 toi), Vector3> f) { var a = f(m[Mathf.Max(i - 1, 0)]); var b = f(m[i]); var c = f(m[i + 1]); var d = f(m[Mathf.Min(i + 2, m.Length - 1)]); return .5f * (2 * b + (c - a) * k + (2 * a - 5 * b + 4 * c - d) * k * k + (3 * b - a - 3 * c + d) * k * k * k); } return (C(x => x.tu), C(x => x.toi), goc);
        };
    }

    /// <summary>2A: gió thổi bay năm tờ giấy, chạy trên đồng cỏ nhặt lại (tờ rách thì ghép mảnh, tờ hải đồ thì soi mẫu vật) rồi mang tới từng bãi căng dây; đúng tờ, ghim đúng mốc thì công trình mọc lên</summary>
    public partial class TramKhiTuong : CanhDao
    {
        class To { public string ma; public Transform t; public Vector3[] cho; public Vector3 tu, toi, mat; public float luc, dai; public int chang; public bool nhat; }
        enum P { Vao, Nhat, Ghep, Soi, Gap, Dung, Hoi, Ghim, Xong } P p; static J D => T["dung"]; public override string Khi => "ngayTram"; public override (string, string, string)? TroiSaBan => ("ch2", "ch2nang", T["troi"]["tan"].S); static J Buoc1(string id) => D["buoc"].First(x => x["id"].S == id);
        GhepManh ghep; SoiMau soi; BanDoSang banDo; readonly List<To> to = new(); To dich; J dang; bool sang; VisualElement b; readonly List<(string ma, VisualElement e)> the = new(); readonly HashSet<string> daDung = new(); readonly Dictionary<string, GameObject> coc = new(); Action tiep; readonly List<(Transform t, Vector3 dich, float tu, float luc)> moc = new(); readonly List<(MeshRenderer r, float luc, float to)> bui = new();
        public override string NhanBuoc => p is P.Hoi ? "hoSo" : null; public override bool DungGoiY => p != P.Hoi; public override string KhoaBuoc => p == P.Hoi ? dang["id"].S : p == P.Ghim ? "ghim:" + dang["id"].S : "";

        public override void Vao()
        {
            MoTram(false); foreach (var x in D["buoc"]) DungCoc(x); dao.phuongGio = 170; dao.DatNguoi(4.6f, 61.5f, 350); dao.DatBan(2.7f, 59.4f, 160);
            dao.Bay(Duong(11, 48, (new(46, 26, 96), new(4, 2, 30)), (new(30, 12, 78), new(-2, 3, 20)), (new(9, 5, 71), new(3, 2, 50)), (new(1.4f, 2.9f, 66), new(3.3f, 2, 58)))); var loi = g.LoiVao(def, !td.xong.Any(x => ND.ManCua(x) == "ch2"));
            // Lời dẫn đọc trên cảnh bay, tới lượt kỹ thuật viên thì máy quay đã đứng cạnh hai người
            Hen(1.35f, () => Noi(loi.Take(loi.Count - 1), () => Xem(1.5f, () => { DiLai(true); Noi(loi.Skip(loi.Count - 1), GioGiat); })));
        }
        /// <summary>Bốn cọc và dây căng quanh chỗ sắp dựng, thêm một tấm biển gỗ</summary>
        void DungCoc(J x)
        {
            var c = x["coc"]; var o = new GameObject("Coc_" + x["id"].S); o.transform.SetParent(sk.Tam, false); var mau = sk.doDao.First(d => d.name == "CocMoc"); var goc = new[] { (-.5f, -.5f), (.5f, -.5f), (.5f, .5f), (-.5f, .5f) }.Select(k => Dat(c[0].F + k.Item1 * c[2].F, c[1].F + k.Item2 * c[3].F)).ToArray();
            for (int k = 0; k < 4; k++) { Vector3 a = goc[k], z = goc[(k + 1) % 4]; int n = Mathf.Max(1, Mathf.RoundToInt(Vector3.Distance(a, z) / 4)); for (int j = 0; j < n; j++) { var u = Dat(-Mathf.Lerp(a.x, z.x, (float)j / n), Mathf.Lerp(a.z, z.z, (float)j / n)); var w = Dat(-Mathf.Lerp(a.x, z.x, (j + 1f) / n), Mathf.Lerp(a.z, z.z, (j + 1f) / n)); Object.Instantiate(mau, u, Quaternion.Euler(3, k * 40 + j * 25, 3), o.transform); Day(u + Vector3.up * .77f, w + Vector3.up * .77f, o.transform); } }
            var bg = Object.Instantiate(sk.doDao.First(d => d.name == "BangGo"), o.transform); var s = x["dung_"]; var q = Web.T3(s[0].F + 1.7f, 0, s[1].F - .5f); q.y = dao.co.Dat.cao.Sample(q.x, q.z); bg.transform.SetPositionAndRotation(q, Quaternion.LookRotation(DaoTram.HuongLa(s[2].F + 180))); coc[x["id"].S] = o; o.SetActive(x["id"].S != "nha");
        }

        Vector3 Dat(float x, float z) { var v = Web.T3(x, 0, z); v.y = Mathf.Max(dao.co.Dat.cao.Sample(v.x, v.z), -.2f); return v; }
        /// <summary>Dây chùng giữa hai cọc</summary>
        void Day(Vector3 a, Vector3 z, Transform cha)
        {
            var g0 = new GameObject("Day", typeof(LineRenderer)); g0.transform.SetParent(cha, false); var l = g0.GetComponent<LineRenderer>(); l.positionCount = 9; for (int k = 0; k <= 8; k++) l.SetPosition(k, Vector3.Lerp(a, z, k / 8f) + Vector3.down * (.16f * Mathf.Sin(k / 8f * Mathf.PI))); l.widthMultiplier = .028f; l.material = sk.vatSang; l.material.SetColor("_BaseColor", Web.Mau("#efe0b8")); l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        // ---------- Nhặt giấy ----------
        public static void InGiay(Transform t, string ma)
        {
            var hinh = t.GetComponentInChildren<MeshRenderer>(true);
            var anh = Resources.Load<Texture2D>("PhieuTram/" + ma);
            if (!anh || !hinh) { Debug.LogWarning("Thiếu phiếu " + ma); return; }
            var block = new MaterialPropertyBlock();
            hinh.GetPropertyBlock(block);
            block.SetTexture("_BaseMap", anh);
            block.SetFloat("_Net", .08f);
            hinh.SetPropertyBlock(block);
        }
        static int SoManh(string ma) => D["manh"].Has(ma) ? D["manh"][ma].I : 0;
        /// <summary>Tờ giấy bay. Tờ rách là một chùm mảnh nhỏ, mỗi mảnh in một góc của tờ</summary>
        Transform TaoTo(string ma)
        {
            var mau = sk.doDao.First(d => d.name == "GiayBay"); int n = SoManh(ma); if (n == 0) { var t = Object.Instantiate(mau, sk.Tam).transform; t.localScale = Vector3.one * 1.7f; InGiay(t, ma); return t; }
            var c = new GameObject("GiayRach").transform; c.SetParent(sk.Tam, false); for (int i = 0; i < n; i++)
            {
                var t = Object.Instantiate(mau, c).transform; t.localScale = Vector3.one * 1.05f; t.localPosition = new((i % 2 - .5f) * .62f, (i * 37 % 5 - 2) * .06f, (i / 2 - .5f) * .74f); t.localRotation = Quaternion.Euler(8 * (i % 3 - 1), i * 47 - 60, 10 * (i % 2)); InGiay(t, ma); var r = t.GetComponentInChildren<MeshRenderer>(true); var k = new MaterialPropertyBlock(); r.GetPropertyBlock(k); k.SetVector("_BaseMap_ST", new(.5f, .5f, i % 2 * .5f, i / 2 * .5f)); r.SetPropertyBlock(k);
            }
            return c;
        }
        void GioGiat()
        {
            Sfx("rise"); dao.Khoa(true); int n = 0; foreach (var ma in D["choGiay"].Khoa) { var t = TaoTo(ma); var o = new To { ma = ma, t = t, cho = D["choGiay"][ma].Select(c => { var w = Web.T3(c[0].F, 0, c[1].F); w.y = dao.co.Dat.cao.Sample(w.x, w.z) + 1.15f; return w; }).ToArray() }; to.Add(o); BayToi(o, dao.ban.transform.position + Vector3.up * 1.3f, o.cho[0], 2.6f + n++ * .35f); }
            phim = ""; dao.Phim(new(6.4f, 3.4f, 65.6f), new(1, 3.4f, 48), 50, 2.6f); giatLuc = Time.time; Hen(3.2f, () => Noi(ND.CacCau(D["gio"]), () => { dao.AnBan(); p = P.Nhat; Sfx("card"); DiLai(); ChonDich(); }));
        }
        float giatLuc = -99;
        static void BayToi(To o, Vector3 tu, Vector3 toi, float dai) { o.tu = tu; o.toi = toi; o.luc = Time.time; o.dai = dai; }
        /// <summary>Chỉ đường tới tờ gần nhất chưa nhặt; các tờ khác vẫn bay phấp phới cho người chơi tự thấy</summary>
        void ChonDich()
        {
            int n = to.Count(x => x.nhat); Buoc = string.Format(D["nhat"].S, n); if (n == to.Count) { DuGiay(); return; } dich = to.Where(x => !x.nhat).OrderBy(x => Vector3.Distance(x.toi, dao.ChoNguoi)).First(); var c = Web.T3(dich.toi); c.y -= 1.1f; sk.XepDiem(new[] { new Diem { id = "giay", nhan = D["toGiay"].S, cho = c, cao = 2.4f, r = 1, xa = true, vien = VienSang.Vat(to.Where(x => !x.nhat).Select(x => x.t).ToArray()) } });
        }
        void Nhat(To o)
        {
            o.nhat = true; o.t.gameObject.SetActive(false); Sfx("paper"); Sfx("ok", .5f); Lop.Clear(); int n = SoManh(o.ma); if (n == 0 && D["soi"]["to"].S != o.ma) { CatTo(o); return; }
            sk.XepDiem(Array.Empty<Diem>()); phim = ""; void Xong_() { ghep = null; soi = null; p = P.Nhat; DiLai(); CatTo(o); } // đứng yên cho tới khi làm xong
            if (n > 0) { p = P.Ghep; Buoc = D["ghep"]["viec"].S; ghep = new(this, Lop, o.ma, n, D["ghep"], Xong_); } else { p = P.Soi; Buoc = D["soi"]["viec"].S; soi = new(this, Lop, D["soi"], Xong_); }
        }
        void CatTo(To o)
        {
            Lop.Clear(); var y = D["giay"][o.ma]; var c = U.O(Lop, "the-dap dao-the"); c.pickingMode = PickingMode.Ignore; U.L(c, "the-dap-nhan b", $"<color=#91291b>{y["nam"].S}</color>  {y["ten"].S}"); U.L(c, "the-dap-chu", y["tom"].S); U.Vao(c, "ngang"); c.schedule.Execute(c.RemoveFromHierarchy).StartingIn(6500); ChonDich();
        }
        void DuGiay()
        {
            p = P.Gap; Buoc = D["gap"].S; dao.DatBan(.6f, 10.5f, 180); sk.XepDiem(new[] { new Diem { id = "ban", nhan = D["ban"].S, cho = new(.6f, dao.ban.transform.position.y, 10.5f), cao = 2.6f, r = 1.1f, xa = true, lam = GapBan, vien = VienSang.Vat(dao.ban.transform) } });
        }
        void GapBan() { if (p != P.Gap) return; p = P.Vao; sk.XepDiem(Array.Empty<Diem>()); Noi(ND.CacCau(D["nhatDu"]), () => { p = P.Dung; XepBai(); }); }

        // ---------- Dựng trạm ----------
        /// <summary>Bãi thường làm theo thứ tự nào cũng được. Xong hết mới tới ba mốc hành chính (thuTu), lần lượt theo năm 1932, 1933, 1938</summary>
        void XepBai()
        {
            Buoc = string.Format(D["dungTram"].S, daDung.Count); var con = D["buoc"].Where(x => !daDung.Contains(x["id"].S)).ToList(); if (con.Any(x => !x["thuTu"].B)) con.RemoveAll(x => x["thuTu"].B); else con = con.Take(1).ToList(); foreach (var x in con) coc[x["id"].S].SetActive(true);
            sk.XepDiem(con.Select(x => { var c = x; var s = x["dung_"]; var v = Web.T3(s[0].F, 0, s[1].F); v.y = dao.DoCao(v); return new Diem { id = c["id"].S, nhan = c["ten"].S, cho = Web.T3(v), cao = 2.6f, r = 1.3f, xa = true, lam = () => Hoi(c), vien = VienSang.Bong(.07f, c["vat"].Select(k => tram[k.S]).ToArray()) }; }));
        }
        void Hoi(J x)
        {
            if (p != P.Dung) return; p = P.Hoi; dang = x; sk.XepDiem(Array.Empty<Diem>()); var s = x["dung_"]; dao.DatNguoi(s[0].F, s[1].F, s[2].F); float r = s[2].F * Mathf.Deg2Rad; dao.DatBan(s[0].F - Mathf.Cos(r) * 1.5f, s[1].F - Mathf.Sin(r) * 1.5f, s[2].F + 40); phim = ""; Quay6(x["quay"], true); Sfx("paper"); the.Clear();
            Lop.Clear(); b = U.O(Lop, "bang bang-duoi thu-thach bang-giay"); U.Vao(b,"duoi"); U.L(b, "tua lora", x["hoi"].S); var h = U.O(b, "hang chia"); foreach (var y in D["giay"].Khoa) { var ma = y; var g1 = D["giay"][ma]; var e = U.O(h, "the-dap"); U.L(e,"ma-dap lora", ((char)('A'+the.Count)).ToString()); var cot = U.O(e,"cot-dap"); U.L(cot, "the-dap-nhan lora", $"<color=#91291b>{g1["nam"].S}</color>  {g1["ten"].S}"); U.L(cot, "the-dap-chu", g1["tom"].S); e.RegisterCallback<ClickEvent>(_ => Chon(ma, e)); the.Add((ma, e)); } Sang();
        }
        void Sang() { foreach (var (ma, e) in the) e.EnableInClassList("ghep-sang", sang && p == P.Hoi && ma == dang["dung"].S); }
        void Chon(string ma, VisualElement e)
        {
            if (p != P.Hoi || !e.enabledSelf) return; var x = dang; if (ma != x["dung"].S) { Sfx("bad"); Sai($"station:{x["id"].S}:{ma}"); e.SetEnabled(false); U.Rung(e); BaoSai(b, D["giay"][ma]["vi"].S, false); return; }
            bool ghim = x["sang"].S != ""; p = ghim ? P.Ghim : P.Xong; daDung.Add(x["id"].S); Sfx("stamp"); td.Ghi("station_paper", id, $"{{\"step\":{daDung.Count},\"paper\":{J.Viet(ma)}}}"); Lop.Clear(); Buoc = string.Format(D["dungTram"].S, daDung.Count); coc[x["id"].S].SetActive(false); if (!ghim) { Dung(x); return; }
            // Ghim mốc năm lên đúng quần đảo rồi công trình mới hiện
            var y = D["giay"][ma]; var c = D["ghim"]; Buoc = string.Format(c["viec"].S, y["nam"].S); banDo = new(Lop, x["sang"].S, y["nam"].S, string.Format(c["tua"].S, y["nam"].S, y["ten"].S), y["tom"].S, c["sai"].S, x["noi"].S == "" ? null : D["tinh"][x["noi"].S], () => { p = P.Xong; Sfx("stamp"); Sfx("rise", .6f); Buoc = string.Format(D["dungTram"].S, daDung.Count); Hen(banDo.Dai, () => { banDo.Bo(); banDo = null; Dung(x); }); }, q => { Sfx("bad"); Sai($"station:ghim:{x["id"].S}:{q}"); });
        }
        void Dung(J x)
        {
            Moc(x); Hen(2.4f, () => { var k = U.O(Lop, "bang bang-duoi bang-xong"); U.L(k, "tua lora xanh", "✓ " + x["ten"].S); U.L(k, "", x["xong"].S); if (x["sang"].S != "") U.L(k, "nho mo nghieng", D["huCau"].S); ThemThamKhao(k, x["them"].S); tiep = Tiep; U.Nut(k, "nut giua-nut", D["tiep"].S, Tiep); });
        }
        /// <summary>Văn bản tham khảo thêm, không bắt buộc xem (góp ý C2.3)</summary>
        void ThemThamKhao(VisualElement k, string ma)
        {
            if (ma == "") return; var y = D["them"][ma]; Button n = null; n = U.Nut(k, "nut nut-nhe giua-nut", D["themNut"].S, () => { Sfx("paper"); var o = U.O(k, "ket-tot"); k.Insert(k.IndexOf(n), o); n.RemoveFromHierarchy(); U.L(o, "b", $"<color=#91291b>{y["nam"].S}</color>  {y["ten"].S}"); U.L(o, "", y["chu"].S); });
        }
        void Tiep()
        {
            if (tiep == null) return; tiep = null; Sfx("click"); Lop.Clear(); if (daDung.Count < D["buoc"].Count) { p = P.Dung; DiLai(true); XepBai(); return; }
            // Bay một vòng quanh trạm vừa dựng xong
            sk.XepDiem(Array.Empty<Diem>()); phim = null; dao.Bay(Duong(9, 48, (new(20, 9, 16), new(-6, 4, -8)), (new(-2, 14, 30), new(-10, 5, -12)), (new(-34, 13, 16), new(-12, 5, -14)), (new(-46, 9, -4), new(-20, 7, -20)))); Hen(2.2f, () => Noi("stationDone", () => Xem(2.5f, () => Xong())));
        }
        /// <summary>Công trình trồi lên từ mặt đất, bụi tỏa quanh chân</summary>
        void Moc(J x)
        {
            float tre = .35f; Hen(tre, () => { Sfx("gear"); sk.may.Rung(.05f, 1.6f); }); foreach (var v in x["vat"]) { var t = tram[v.S]; float cao = t.GetComponentsInChildren<Renderer>(true).Max(r => r.bounds.max.y) - Mathf.Min(t.position.y, 1); t.gameObject.SetActive(true); moc.Add((t, t.position, -cao - 1, Time.time + tre)); t.position += Vector3.up * (-cao - 1); }
            // Cụm bụi phồng lên quanh chân công trình
            foreach (var bc in new[] { x["coc"] }) for (int k = 0; k < 34; k++) { float a = k * 2.399f, rx = bc[2].F * .55f, rz = bc[3].F * .55f, m = Mathf.Max(Mathf.Abs(Mathf.Cos(a)), Mathf.Abs(Mathf.Sin(a))); var c = Dat(bc[0].F + Mathf.Cos(a) / m * rx, bc[1].F + Mathf.Sin(a) / m * rz); var q = HTK.Hinh.Tao("Bui", HTK.Hinh.Cau, sk.vatMo, Web.Mau("#f6ead0", 0), sk.Tam); q.material.SetFloat("_Mem", 1); q.transform.position = c + Vector3.up * .3f; bui.Add((q, Time.time + tre + k % 5 * .22f, 1.6f + k % 4 * .5f)); }
            Hen(tre + 1.7f, () => { Sfx("thud"); sk.may.Rung(.12f, .3f); foreach (var v in x["vat"]) dao.VaCham(v.S, true); });
        }
        public override void Ve(float dt)
        {
            base.Ve(dt); if (!tram) return; float t = Time.time; dao.Giat(Mathf.Max(0, 1 - Mathf.Abs(t - giatLuc - 1.4f) / 1.8f) * .8f);
            for (int k = moc.Count - 1; k >= 0; k--) { var (v, d, tu, luc) = moc[k]; float u = Mathf.Clamp01((t - luc) / 1.7f), n = 1 - u; v.position = d + Vector3.up * (tu * n * n * n); if (u >= 1) moc.RemoveAt(k); }
            for (int k = bui.Count - 1; k >= 0; k--) { var (r, luc, co) = bui[k]; float u = (t - luc) / 2.4f; if (u >= 1) { Object.Destroy(r.gameObject); bui.RemoveAt(k); continue; } u = Mathf.Max(0, u); r.transform.localScale = new Vector3(1, .62f, 1) * (co * (.6f + 1.3f * Mathf.Sqrt(u))); r.transform.position += Vector3.up * (.5f * dt * (1 - u)); r.material.SetColor("_BaseColor", Web.Mau("#e9d3a4", u <= 0 ? 0 : .8f * (1 - u) * (1 - u))); }
            tram["ChenGio"].Rotate(Vector3.up, -90 * dt, Space.World); foreach (var o in to) if (!o.nhat) VeTo(o, t);
        }
        void VeTo(To o, float t)
        {
            float u = Mathf.Clamp01((t - o.luc) / o.dai), k = 1 - (1 - u) * (1 - u); var c = Vector3.Lerp(o.tu, o.toi, k); c.y += Mathf.Sin(u * Mathf.PI) * (2 + Vector3.Distance(o.tu, o.toi) * .12f) + .16f * Mathf.Sin(t * 2.1f + o.toi.x); if (u < 1) c += new Vector3(Mathf.Sin(t * 3 + o.toi.x), 0, Mathf.Cos(t * 2.6f)) * (1.1f * (1 - u)); float lac = u < 1 ? 1 : .35f; o.mat = sk.may.Cam.transform.position - c; o.mat.y = 0;
            o.t.SetPositionAndRotation(c, Quaternion.LookRotation(o.mat) * Quaternion.Euler(78 + 34 * lac * Mathf.Sin(t * 3.7f + o.toi.z), 70 * lac * Mathf.Sin(t * 1.7f + o.toi.x), 30 * lac * Mathf.Sin(t * 2.9f)));
            if (p != P.Nhat || u < 1 || g.Thoai.Dang) return; var d = dao.ChoNguoi - o.toi; d.y = 0; float xa = d.magnitude;
            // Vài tờ còn bị gió hất đi một lần nữa khi sắp với tới
            if (o.chang + 1 < o.cho.Length && xa < 4) { o.chang++; BayToi(o, o.t.position, o.cho[o.chang], 1.7f); giatLuc = t - .9f; Sfx("rise", .6f); if (dich == o) ChonDich(); return; } if (xa < 1.9f) Nhat(o);
        }
        public override void DoiGoiY(int muc) { sang = muc == 2 || nhoGiup; Sang(); }
        public override bool GiupDuoc => p is P.Hoi or P.Ghim; public override void Giup() { nhoGiup = true; if (p == P.Ghim) banDo.Giup(); else { sang = true; Sang(); } }
        public void Bot()
        {
            if (DangXem) { PhimCach(); return; } if (tiep != null) { Tiep(); return; }
            switch (p)
            {
                case P.Nhat: { var o = to.FirstOrDefault(x => !x.nhat && Time.time > x.luc + x.dai); if (o != null) dao.nguoi.Teleport(o.toi - Vector3.up); break; }
                case P.Ghep: ghep.Bot(); break; case P.Soi: soi.Bot(); break; case P.Ghim: banDo.Bot(); break; case P.Gap: GapBan(); break; case P.Dung: sk.CacDiem.FirstOrDefault()?.lam(); break; case P.Hoi: foreach (var (ma, e) in the) if (ma == dang["dung"].S) { Chon(ma, e); return; } break;
            }
        }
    }

    /// <summary>Cuối chương 2: phim bàn giao trên nền hòn đảo lúc hoàng hôn</summary>
    public class BanGiao : CanhDao
    {
        PhuDe p; public override string Khi => "ngayTram"; public override (string, string, string)? TroiSaBan => ("ch2chieu", "ch2chieu", null); public override string PhimNho => null; public override bool DungGoiY => true;
        public override void Vao()
        {
            MoTram(true); dao.DoiTroi("hoangHon", 0); dao.Bay(Duong(26, 46, (new(14, 6, 24), new(-6, 4.5f, -8)), (new(34, 10, 30), new(-6, 4, -10)), (new(52, 17, 10), new(-8, 4, -14)), (new(56, 30, 60), new(-4, 0, -4))));
            p = new PhuDe(this, Nhom("ch2", "HANDOVER_CAPTIONS").Select(x => x.S).ToList(),
                4.2f, null, Chu["handover"]["seal"].S, BanGiaoHop);
        }
        void BanGiaoHop()
        {
            if (p == null) return;
            p = null;
            Lop.Clear();
            Noi("handoverDone", () =>
            {
                // Trở về đúng căn phòng đã mở ký ức 48860, trước khi sang văn khố.
                tram = null;
                sk.DatDen(Vector3.zero, Color.black, 0);
                Sfx("paper");
                g.DoiCanh(San.Ban, "phong", "phong", () =>
                    Hen(1.3f, () => Noi("vePhong48860", () => Xong())));
            });
        }
        public override void Khung(float dt) => p?.Khung(dt); public override void PhimCach() => p?.Nhanh(); public void Bot() => p?.Bot();
    }
}
