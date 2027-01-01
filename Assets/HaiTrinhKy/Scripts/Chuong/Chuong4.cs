using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>4A: bản tin 1982–1994</summary>
    public class BanTinBien : HoatDong { PhuDe p; public override bool DungGoiY => true; public override void Vao() => p = new PhuDe(this, Nhom("ch4", "BULLETIN_CAPTIONS").Select(x => x.S).ToList(), 3.6f, null, null, () => Xong()); public override void Khung(float dt) => p.Khung(dt); public void Bot() => p.Bot(); }

    /// <summary>4B: thả phao cho năm vùng biển (dải thứ k trên sa bàn là vùng thứ k trong dữ liệu), xử lý giông, rồi gắn các mốc lên hải đồ</summary>
    public class HaiDoPhapLy : HoatDong
    {
        static J Vung => ND.G["ch4"]["SEA_ZONES"]; static J Chu4 => ND.G["ch4"]["VUNG"]; static int So => Vung.Count; int k, truot; bool giong, choGiong; GhepO ghep; VisualElement b; public override string NhanBuoc => ghep != null ? "moc" : null; public override bool DungGoiY => giong;
        public override void Vao() { sk.hienVung = true; sk.BamBien = Tha; Ve(); }
        void Ve() { sk.vungSang = k; sk.vungNhay = k < So ? k : -1; b = Bang(); if (k >= So) { U.L(b, "b xanh", Chu4["du"].S); return; } U.L(b, "", string.Format(Chu4["viec"].S, Vung[k]["label"].S, Vung[k]["note"].S)); U.L(b, "nho", Chu4["dan"].S + (nhoGiup ? " " + Chu4["giup"].S : "")); U.Thanh(b, string.Format(Chu4["dem"].S, k, So), (float)k / So); }
        void Tha(float x, float z)
        {
            if (g.Thoai.Dang || giong || k >= So) return; int v = HinhBien.Vung(x, z); if (v != k) { Sfx("miss"); truot++; Sai($"zone:{Vung[k]["id"].S}:got{v}"); BaoSai(b, Loi); return; }
            Sfx("pop"); sk.DatPhao(x, z, "#ffd36b"); k++; Ve(); if (k == 2 && !choGiong) { giong = choGiong = true; Hen(.6f, Giong); } if (k == So) { sk.BamBien = null; Hen(.9f, Moc); }
        }
        void Giong()
        {
            Sfx("thunder"); var s = Nhom("ch4", "SQUALL"); b = Bang(); U.L(b, "tua lora", s["title"].S); U.L(b, "", s["text"].S); var h = U.O(b, "hang boc"); foreach (var o in s["options"]) U.Nut(h, "nut", o["label"].S, () => { if (!o["ok"].B) { Sfx("bad"); Sai("squall:ignore"); BaoSai(b, o["why"].S); return; } QuaGiong(); });
        }
        void QuaGiong() { Sfx("ok"); giong = false; g.Bao(Nhom("ch4", "SQUALL")["done"].S); Ve(); }
        void Moc() { b = Bang("bang-rong"); U.L(b, "tua lora", Chu["legal"]["title"].S); ghep = new GhepO(this, b, Nhom("ch4", "LEGAL_MILESTONES"), GhepO.Kieu.Hang, "milestone", Chu["legal"]["fail"].S, () => Noi("legalChartDone", () => Xong((float)So / (So + truot)))); }
        public override void DoiGoiY(int muc) { if (ghep != null) ghep.Sang = muc == 2 || nhoGiup; } public override bool GiupDuoc => !giong; public override void Giup() { nhoGiup = true; if (ghep != null) { ghep.Sang = true; return; } Ve(); }
        public void Bot() { if (giong) { if (b.Q<Button>() != null) QuaGiong(); return; } if (ghep != null) { ghep.DatDung(); return; } if (k < So) { var x = Enumerable.Range(0, 300).Select(i => -2 + i * .02f).Where(x => HinhBien.Vung(x, .5f) == k).ToList(); Tha(x[x.Count / 2], .5f); } }
    }

    /// <summary>4C: phủ xanh đảo và xem nhà giàn DK1 (ở khối biển riêng, góp ý C4.2). Vỏ tàu ĐNa 90152 và bảy sắc bằng là mục tham khảo thêm, xem hay không đều qua chương (C4.3)</summary>
    public class DaoXanh : CanhCan
    {
        class Cho3 { public string id, viec, vat; public Vector3 p; public float r, cao, hien; public bool co; }
        protected override float Phuong => .45f; public override San San => San.DaoXanh; public override string Khi => "ngay"; static J D => ND.G["ch4"]; readonly List<Cho3> cho = new(); bool nhinXa, ban, hoi, quetXong, het, vaoXong; int sac; Vector3 nBan, nNgam; const string Gian = "DX_-92_52"; readonly List<Renderer> an = new(); static J Them4 => D["THAM_KHAO"]; bool daNgam; VisualElement b; QuetTau quet; Label tien; VisualElement ruot; readonly List<(MeshRenderer r, float luc)> song = new();
        public override string NhanBuoc => quetXong && !het ? "thamKhao" : null; public override bool DungGoiY => het || nhinXa || hoi || !vaoXong;
        public override void Vao()
        {
            var c = sk.daoXanh; void Them(string id, string viec, string vat, float r, float cao) { var t = c[vat]; cho.Add(new Cho3 { id = id, viec = viec, vat = vat, p = Cho(t), r = r, cao = cao }); t.localScale = Vector3.one * 1e-4f; t.gameObject.SetActive(false); }
            Them("vuon-rau", "vuon-rau", "DX_-14_2", 3.4f, 3.6f); Them("tuabin", "tuabin", "DX_1_-14", 2, 4.5f); Them("tuabin-2", "tuabin", "DX_11_-10", 2, 4.5f); Them("bang-vuong-1", "bang-vuong", "DX_-2_8", 1.6f, 3.6f); Them("bang-vuong-2", "bang-vuong", "DX_4_12", 1.6f, 3.6f); Them("bang-vuong-3", "bang-vuong", "DX_-8_12", 1.6f, 3.6f);
            foreach (var v in new[] { "DX_1_-14__canh", "DX_11_-10__canh" }) { c[v].localScale = Vector3.one * 1e-4f; c[v].gameObject.SetActive(false); } nBan = Cho(c["DX_9_4"]); nNgam = Cho(c["DX_-12_24"]); c[Gian].gameObject.SetActive(false); VaoCan(new(2, 2, 1), 58, .95f, 12, 140); Xep(); Hen(2.4f, () => Noi(ND.LoiVao(def, false), () => vaoXong = true));
        }
        bool DaoXong => daNgam && cho.All(x => x.co); static string Nhan(string v) => D["ISLAND_TASKS"].First(x => x["id"].S == v)["label"].S;
        void Xep()
        {
            Buoc = het || DaoXong && !ban ? Them4["buoc"].S : D["GREEN_BUOC"][!DaoXong ? "dao" : !quetXong ? "quet" : "sac"].S;
            string Dem(string v) { var l = cho.Where(x => x.viec == v).ToList(); return l.Count > 1 ? $" {l.Count(x => x.co)}/{l.Count}" : ""; } bool Du(string v) => v == "dk1" ? daNgam : cho.Where(x => x.viec == v).All(x => x.co); Viec = ban ? null : D["ISLAND_TASKS"].Select(x => (x["label"].S + Dem(x["id"].S), Du(x["id"].S))).ToList();
            var ds = new List<Diem>(); bool ban_ = nhinXa || ban; var cay = cho.FirstOrDefault(x => x.viec == "bang-vuong" && !x.co); foreach (var x in cho.Where(x => !x.co)) ds.Add(new Diem { id = x.id, nhan = (x.viec == "vuon-rau" ? "▦  " : x.viec == "tuabin" ? "✣  " : "♣  ") + Nhan(x.viec), cho = x.p, r = x.r, cao = x.cao, chinh = true, vien = VienSang.Bong(.1f, sk.daoXanh[x.vat], sk.daoXanh[x.vat + "__canh"]), anNhan = ban_ || x.viec == "bang-vuong" && x != cay, lam = () => Dat(x) });
            if (!daNgam) ds.Add(new Diem { id = "dk1", nhan = "◉  " + Nhan("dk1"), cho = nNgam, r = 1.6f, cao = 3.4f, chinh = true, anNhan = ban_, lam = Ngam, vien = VienSang.Vat(sk.daoXanh["DX_-12_24"]) }); sk.XepDiem(ds);
        }
        static string Loi4(string viec) => D["ISLAND_TASKS"].First(x => x["id"].S == viec)["line"].S; void Ke(string viec) { Sfx("ok"); Noi(new Cau("khaoSatVien", "proud", Loi4(viec)), ThamKhao); }
        void Dat(Cho3 x)
        {
            if (x.co || g.Thoai.Dang) return; x.co = true; Sfx("pop"); foreach (var v in new[] { x.vat, x.vat + "__canh" }) if (sk.daoXanh[v] is { } t && t) t.gameObject.SetActive(true); var s = Hinh.Tao("Xanh", Hinh.Vong(.86f), sk.vatMo, Web.Mau("#a8f08a", .8f), sk.Tam); s.transform.position = Web.T3(x.p) + Vector3.up * .4f; song.Add((s, Time.time)); Xep(); if (cho.Where(y => y.viec == x.viec).All(y => y.co)) Ke(x.viec);
        }
        /// <summary>DK1 không nằm cạnh đảo: màn hình chuyển sang một khối biển khác, chỉ có nhà giàn</summary>
        void Ngam()
        {
            if (daNgam || nhinXa || g.Thoai.Dang) return; nhinXa = true; Sfx("click"); Xep(); g.HoaCanh(() =>
            {
                foreach (var r in sk.daoXanh.GetComponentsInChildren<Renderer>()) if (r.enabled) { an.Add(r); r.enabled = false; } var t = sk.daoXanh[Gian]; t.gameObject.SetActive(true); foreach (var r in t.GetComponentsInChildren<Renderer>()) r.enabled = true; var p = Cho(t) + Vector3.up * 2; sk.may.Dat(p, .2f, 1.1f, 74); sk.may.Luot(p, 58, 6, .8f, 1.1f);
            }, () => { Sfx("ok"); b = Bang(); U.L(b, "tua lora", D["DK1"]["tua"].S); U.L(b, "", Loi4("dk1")); U.Nut(b, "nut giua-nut", D["DK1"]["nut"].S, RoiGian); xemGian = true; });
        }
        bool xemGian; void RoiGian() { if (!xemGian) return; xemGian = false; Sfx("click"); Lop.Clear(); g.HoaCanh(() => { HienDao(); VeNha(true); }, () => { daNgam = true; nhinXa = false; Xep(); ThamKhao(); }); }
        void HienDao() { foreach (var r in an) if (r) r.enabled = true; an.Clear(); if (sk.daoXanh[Gian] is { } t && t) t.gameObject.SetActive(false); }
        public override void Roi() => HienDao();
        /// <summary>Việc trên đảo đã đủ: hỏi có xem thêm không. Chọn đi tiếp thì qua chương luôn.</summary>
        void ThamKhao()
        {
            if (!DaoXong || hoi || ban || het || nhinXa) return; hoi = true; Xep(); b = Bang(); U.L(b, "tua lora", Them4["tua"].S); U.L(b, "", Them4["chu"].S); var h = U.O(b, "hang giua"); U.Nut(h, "nut nut-nhe", Them4["xem"].S, MoBan); U.Nut(h, "nut", Them4["di"].S, Ket);
        }
        void NutThoi() => U.Nut(b, "nut nut-nhe giua-nut", Them4["thoi"].S, Ket);
        void MoBan()
        {
            if (ban) return; ban = true; hoi = false; Sfx("click"); Nhin(nBan + Phai * 6 + Vector3.up, 22); Xep(); b = Bang("bang-cao", true); U.L(b, "", Chu["green"]["scan"].S); quet = new QuetTau(b); (tien, ruot) = U.Thanh(b, "Đã quét 0%", 0); var h = U.O(b, "hang giua"); U.Nut(h, "nut nut-nhe", "⟲ Xoay trái", () => quet.Xoay(-1)); U.Nut(h, "nut nut-nhe", "Xoay phải ⟳", () => quet.Xoay(1)); NutThoi();
        }
        void MoSacBang()
        {
            b = Bang("bang-cao", true); U.L(b, "b xanh", "✓ " + Them4["tau"].S); U.L(b, "", Chu["green"]["decrees"].S); var dem = U.L(b, "b", ""); var h = U.O(b, "hang boc"); var chan = U.O(b, ""); int n = D["DECREE_COUNT"].I; void Dem() => dem.text = $"Đã mở {sac}/{n} cuộn"; Dem();
            // Mặt chữ của bảy sắc bằng để trống tới khi có ảnh và lời dịch đã duyệt: TODO(su)
            for (int i = 0; i < n; i++) { int k = i; var e = U.O(h, "sac-bang"); U.L(e, "nho b giua-chu", "Sắc bằng " + (i + 1)); e.RegisterCallback<ClickEvent>(_ => { if (e.ClassListContains("sac-mo")) return; e.AddToClassList("sac-mo"); Sfx("paper"); sac++; Dem(); if (sac >= n) U.Vao(U.L(chan, "serif", Them4["sac"].S), "truoc"); }); }
            U.L(b, "nho mo", Them4["nguonSac"].S); NutThoi();
        }
        void Ket() { if (het) return; het = true; Lop.Clear(); VeNha(); Xep(); Sfx("ok"); Noi("greenIslandDone", () => Xong()); }
        public override void Khung(float dt) { if (quet == null || quetXong || het) return; quet.Khung(dt); tien.text = $"Đã quét {Mathf.RoundToInt(quet.Tien * 100)}%"; ruot.style.width = Length.Percent(quet.Tien * 100); if (quet.Tien < 1) return; quetXong = true; Xep(); Sfx("ok"); MoSacBang(); }
        public override void Ve(float dt)
        {
            foreach (var x in cho) if (x.co) { x.hien = Mathf.Min(1, x.hien + dt * 1.8f); float u = x.hien - 1, s = 1 + 2.7f * u * u * u + 1.7f * u * u; foreach (var v in new[] { x.vat, x.vat + "__canh" }) if (sk.daoXanh[v] is { } t && t) { t.localScale = Vector3.one * Mathf.Max(s, 1e-3f); if (v.EndsWith("__canh")) t.Rotate(Vector3.forward, -100 * dt, Space.Self); } }
            for (int i = song.Count - 1; i >= 0; i--) { float u = (Time.time - song[i].luc) / 1.8f; if (u > 1 || !song[i].r) { if (song[i].r) UnityEngine.Object.Destroy(song[i].r.gameObject); song.RemoveAt(i); continue; } song[i].r.transform.localScale = Vector3.one * (1 + u * 14); song[i].r.material.SetColor("_BaseColor", Web.Mau("#a8f08a", (1 - u) * .8f)); }
        }
        public override J GoiY => D["GREEN_HINTS"][!DaoXong ? "dao" : !quetXong ? "quet" : "sac"]; public override bool GiupDuoc => vaoXong && !het && !nhinXa && !hoi; public override void Giup() { nhoGiup = true; if (quet != null && !quetXong) quet.QuetHet(); else Bot(); }
        public void Bot() { if (xemGian) { RoiGian(); return; } if (!vaoXong || het || nhinXa || g.Thoai.Dang) return; if (cho.FirstOrDefault(x => !x.co) is { } c) { Dat(c); return; } if (!daNgam) Ngam(); else if (!ban) { if (hoi) MoBan(); } else if (!quetXong) quet.Xoay(1); else if (sac < D["DECREE_COUNT"].I) { sac = D["DECREE_COUNT"].I; Ket(); } }
    }

    /// <summary>Khung kính lúp quét vỏ tàu, vẽ bằng Painter2D. Vỏ tàu là khối tạm, không theo bản vẽ hay hiện trạng thật.</summary>
    public class QuetTau
    {
        const float Dai = 6, Luot = 1.4f; static readonly Vector3 Mat = new(0, 3.4f, 10.5f); readonly VisualElement e; readonly (Vector3 p, Vector3 n)[] mau; readonly bool[] da; int dem; float goc = .35f, dich = .35f, t, laser; public float Tien => Mathf.Min(1, dem / (float)mau.Length / .9f); Vector3? keo;
        static Vector3 Vo(float t, float u) { float nua = 1.15f * Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.PI * (.18f + .82f * t))), .7f), sau = .95f * (.55f + .45f * Mathf.Sin(Mathf.PI * t)), san = .45f + .5f * t * t * t; return new((t - .5f) * Dai, san - sau * Mathf.Pow(Mathf.Max(0, Mathf.Cos(u)), 1.3f), nua * Mathf.Sin(u)); }
        static Vector3 Phap(float t, float u) { const float h = 1e-2f; var p = Vo(t, u); var n = Vector3.Cross(Vo(Mathf.Min(1, t + h), u) - Vo(Mathf.Max(0, t - h), u), Vo(t, u + h) - Vo(t, u - h)).normalized; return Vector3.Dot(n, p - new Vector3(p.x, Vo(t, 0).y + .5f, 0)) < 0 ? -n : n; }
        public QuetTau(VisualElement cha)
        {
            mau = Enumerable.Range(0, 41).SelectMany(i => Enumerable.Range(0, 19).Select(k => (t: i / 40f, u: -Mathf.PI / 2 + k / 18f * Mathf.PI))).Select(x => (Vo(x.t, x.u), Phap(x.t, x.u))).Where(x => x.Item2.y >= -.55f).ToArray(); da = new bool[mau.Length]; e = U.O(cha, "quet-tau"); e.generateVisualContent += Ve;
            e.RegisterCallback<PointerDownEvent>(v => { keo = v.position; e.CapturePointer(v.pointerId); }); e.RegisterCallback<PointerMoveEvent>(v => { if (keo is not { } k) return; float d = (v.position.x - k.x) * .012f; dich += d; goc += d; keo = v.position; }); e.RegisterCallback<PointerUpEvent>(v => { keo = null; e.ReleasePointer(v.pointerId); });
        }
        public void Xoay(int huong) => dich += huong * Mathf.PI / 4; public void QuetHet() { Array.Fill(da, true); dem = mau.Length; }
        static Vector3 Q(Vector3 p, float a) => new(p.x * Mathf.Cos(a) + p.z * Mathf.Sin(a), p.y, -p.x * Mathf.Sin(a) + p.z * Mathf.Cos(a));
        public void Khung(float dt)
        {
            t += dt; goc = Web.Bam(goc, dich, 8, dt); laser = (t % Luot / Luot * 1.1f - .55f) * Dai; for (int i = 0; i < mau.Length; i++) if (!da[i] && Mathf.Abs(mau[i].p.x - laser) <= .2f && Vector3.Dot(Q(mau[i].n, goc), (Mat - Q(mau[i].p, goc)).normalized) >= .25f) { da[i] = true; dem++; } e.MarkDirtyRepaint();
        }
        void Ve(MeshGenerationContext c)
        {
            var p = c.painter2D; var r = c.visualElement.contentRect; var f = (new Vector3(0, .1f, 0) - Mat).normalized; var ph = Vector3.Cross(f, Vector3.up).normalized; var tr = Vector3.Cross(ph, f); float s = r.height / 2 / Mathf.Tan(19 * Mathf.Deg2Rad);
            Vector3 Man(Vector3 w) { var d = w - Mat; float z = Vector3.Dot(d, f); return new(r.width / 2 + Vector3.Dot(d, ph) / z * s, r.height / 2 - Vector3.Dot(d, tr) / z * s, z); } void Duong(Vector3 a, Vector3 b, string mau) { p.BeginPath(); p.MoveTo(Man(a)); p.LineTo(Man(b)); p.strokeColor = Web.Mau(mau); p.lineWidth = 1; p.Stroke(); }
            for (int i = 0; i <= 18; i++) { float x = i * .5f - 4.5f; Duong(new(x, -.75f, -4.5f), new(x, -.75f, 4.5f), "#1b4750"); Duong(new(-4.5f, -.75f, x), new(4.5f, -.75f, x), "#1b4750"); }
            const int S = 24, K = 12; var o = new List<(float z, Vector3[] v, Color m)>(); var nang = new Vector3(3, 5, 4).normalized; for (int i = 0; i < S; i++) for (int k = 0; k < K; k++) { Vector3 P(int a, int b) => Q(Vo(a / (float)S, -Mathf.PI / 2 + b / (float)K * Mathf.PI), goc); var v = new[] { P(i, k), P(i + 1, k), P(i + 1, k + 1), P(i, k + 1) }; var n = Vector3.Cross(v[2] - v[0], v[3] - v[1]).normalized; if (Vector3.Dot(n, Mat - v[0]) < 0) n = -n; var m = v.Select(Man).ToArray(); o.Add((m.Average(x => x.z), m, Web.Mau(k % 2 == 0 ? "#a8794a" : "#8a6038") * (.5f + .7f * Mathf.Max(0, Vector3.Dot(n, nang))))); }
            foreach (var (_, v, m) in o.OrderByDescending(x => x.z)) { var mm = m; mm.a = 1; p.BeginPath(); p.MoveTo(v[0]); p.LineTo(v[1]); p.LineTo(v[2]); p.LineTo(v[3]); p.ClosePath(); p.fillColor = p.strokeColor = mm; p.lineWidth = .8f; p.Fill(); p.Stroke(); }
            p.fillColor = Web.Mau("#3fe0d0"); for (int i = 0; i < mau.Length; i++) if (da[i]) { if (Vector3.Dot(Q(mau[i].n, goc), (Mat - Q(mau[i].p, goc)).normalized) < 0) continue; var m = Man(Q(mau[i].p + mau[i].n * .03f, goc)); p.BeginPath(); p.MoveTo(new(m.x - 2, m.y - 2)); p.LineTo(new(m.x + 2, m.y - 2)); p.LineTo(new(m.x + 2, m.y + 2)); p.LineTo(new(m.x - 2, m.y + 2)); p.ClosePath(); p.Fill(); }
            var l = new[] { new Vector3(laser, -1.3f, -1.5f), new(laser, 1.3f, -1.5f), new(laser, 1.3f, 1.5f), new(laser, -1.3f, 1.5f) }.Select(x => Man(Q(x, goc))).ToArray(); p.BeginPath(); p.MoveTo(l[0]); foreach (var x in l.Skip(1)) p.LineTo(x); p.ClosePath(); p.fillColor = Web.Mau("#ff3b30", .28f); p.Fill();
        }
    }

    /// <summary>4D: phiên đối đáp ở Diễn đàn Luật Biển</summary>
    public class DienDan : HoatDong
    {
        DoiDap dap; Label tin; VisualElement ta, phan; public override void Vao()
        {
            Lop.Clear(); sk.hienVung = true; ta = U.O(Lop, "dai-bieu dai-bieu-ta"); phan = U.O(Lop, "dai-bieu dai-bieu-phan"); ta.pickingMode = phan.pickingMode = PickingMode.Ignore; var b = U.O(Lop, "bang bang-duoi bang-dap"); U.Vao(b, "duoi"); tin = U.L(b, "nho giua-chu xanh b", "");
            var vong = Nhom("ch4Forum", "FORUM_ROUNDS").Select(r => new VongDap { luanDieu = r["claim"].S, traLoi = r["reply"].S, the = r["options"].Select(o => new TheDap { id = o["id"].S, nhan = o["basis"].S == "legal" ? "Căn cứ pháp lý" : "Căn cứ lịch sử", chu = o["text"].S, dung = o["correct"].B, vi = o["why"].S }).ToList() }).ToList(); var ten = ND.Nguoi("phanBien")["name"].S;
            dap = new DoiDap(this, b, vong, ten, td.thuTha ? 0 : 30, TraLoi, (r, t) => { Sai($"debate:r{r + 1}:{t.id}"); Mat("worried", "calm"); }, r => Sai($"debate:r{r + 1}:timeout"), () => Noi("forumDone", () => Xong())); dap.VaoVong = _ => Mat("calm", "calm"); dap.BatDau();
        }
        void Mat(string a, string c) { ta.style.backgroundImage = new StyleBackground(g.AnhMat("khaoSatVien", a)); phan.style.backgroundImage = new StyleBackground(g.Anh("ban-than/phan-bien-" + c) ?? g.AnhMat("phanBien", c)); }
        void TraLoi(int r, TheDap t)
        {
            td.Ghi("debate_answer", id, $"{{\"round\":{r + 1},\"cardChosen\":{J.Viet(t.id)},\"correct\":{(t.dung ? "true" : "false")}}}"); if (!t.dung) return; Mat("proud", "flustered"); sk.vungSang = r + 1; tin.text = $"✦ {Nhom("ch4Forum", "FORUM_ZONES")[r].S} sáng lên trên sa bàn";
        }
        public override void Khung(float dt) => dap.Khung(dt); public override void DoiGoiY(int muc) => dap.Sang = muc == 2 || nhoGiup; public override bool GiupDuoc => true; public override void Giup() { nhoGiup = true; dap.Sang = true; } public void Bot() { dap.ChonDung(); }
    }
}
