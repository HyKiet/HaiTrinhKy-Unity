using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace HTK
{
    /// <summary>2A: ghim năm tờ giấy vào đúng năm, công trình mọc lên trên sa bàn</summary>
    public class TramKhiTuong : HoatDong
    {
        GhepO ghep; public override void Vao() => ghep = new GhepO(this, Bang("bang-rong"), Nhom("ch2", "STATION_PINS"), GhepO.Kieu.Hang, "pin", Loi, () => Hen(.9f, () => Noi("stationDone", () => Xong())), o => { var b = Nhom("ch2", "STATION_BUILDS")[o].S; if (b != "") sk.DungCongTrinh(b); });
        public override void DoiGoiY(int muc) => ghep.Sang = muc == 2 || nhoGiup; public override bool GiupDuoc => true; public override void Giup() { nhoGiup = true; ghep.Sang = true; } public void Bot() => ghep.DatDung();
    }

    /// <summary>2B: đêm bão, giữ điện cho máy phát và phát ba bản tin</summary>
    public class DemBao : CanhCan
    {
        class Tau { public Transform t; public Material den, quang; public Vector2 cho; public float huong; public int chang; public Vector2[] duong; public float coTau; }
        static readonly (Vector2 dau, Vector2[] duong, bool hoi, float co)[] Hinh3 = { (new(-85, -92), new Vector2[] { new(-124, -35), new(-122, 24), new(-78, 64) }, false, 1.2f), (new(-138, -40), new Vector2[] { new(-128, 18), new(-98, 48) }, true, 1), (new(-96, -64), new Vector2[] { new(-127, -12), new(-116, 40), new(-58, 80) }, false, 1.6f) };
        protected override float Phuong => .42f; public override San San => San.TramBao; public override string Khi => "baoDao"; public override bool DungGoiY => !mo || het;
        static J D => ND.G["ch2"]; bool mo, het, maiMo; int i; float dien = 70, con, phatLuc = -99, hutLuc = -99, maiCao, noi = -99; VisualElement b, tin, ruot; Label pt, dongHo, ketNhip; KimNhip kim; readonly List<Tau> tau = new(); Transform nha, mayPhat, tay, chen, haiDang, mai; Vector3 maiGoc, mayGoc; readonly List<MeshRenderer> song = new(); MeshRenderer tru; bool sangMa; MeshRenderer[] maiVe; readonly List<MeshRenderer> cuaSo = new();
        public override void Vao()
        {
            var c = sk.tramBao; nha = c["Tram"]; mayPhat = c["BanhDa"]; mayGoc = mayPhat.position; tay = c["TayQuay"]; chen = c["ChenGio"]; haiDang = c["HaiDang"]; mai = c["Mai"]; maiGoc = Web.T3(-2, 2.11f, -10); mai.position = maiGoc; var n = Cho(nha); VaoCan(n + Phai * 7 + Vector3.up, 46, .8f, 12, 260);
            c["TauHoi"].gameObject.SetActive(false); foreach (var (dau, duong, hoi, co) in Hinh3)
            {
                var g0 = new GameObject("Tau").transform; g0.SetParent(sk.Tam, false); var th = Object.Instantiate(hoi ? c["TauHoi"] : sk.ghe, g0); th.gameObject.SetActive(true); foreach (var x in th.GetComponentsInChildren<BoatBob>()) x.enabled = false; th.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity); th.localScale = Vector3.one * co;
                var d = HTK.Hinh.Tao("Den", HTK.Hinh.Cau, sk.vatSang, Web.Mau("#ffb347") * 2, g0); d.transform.localPosition = Vector3.up * (hoi ? 8.5f : 7); d.transform.localScale = Vector3.one * 2.2f; var q = HTK.Hinh.Tao("Quang", HTK.Hinh.Vong(0), sk.vatMo, Web.Mau("#ffb347", .28f), g0); q.transform.localPosition = Vector3.up * .6f; q.transform.localScale = Vector3.one * 13;
                tau.Add(new Tau { t = g0, den = d.material, quang = q.material, cho = dau, duong = duong, coTau = co, huong = Mathf.Atan2(duong[0].x - dau.x, duong[0].y - dau.y) + Mathf.PI * .6f });
            }
            for (int k = 0; k < 3; k++) { var r = HTK.Hinh.Tao("Song", HTK.Hinh.Vong(.97f, 64), sk.vatMo, Web.Mau("#ffd36b", 0), sk.Tam); r.transform.position = Web.T3(n.x + 9, n.y + 17, n.z - 1); song.Add(r); }
            foreach (var x in new[] { 0f, 180 }) { var t = HTK.Hinh.Tao("TiaDen", HTK.Hinh.Non(.02f, 18), sk.vatMo, Web.Mau("#fff1b8", .005f), sk.Tam); t.material.SetFloat("_Dst", 1); t.transform.position = haiDang.position + Vector3.up * 17.1f; t.transform.localScale = new(9, 140, 9); tia.Add((t.transform, x)); }
            maiVe = mai.GetComponentsInChildren<MeshRenderer>(); foreach (var (x, z) in new[] { (-5.2f, 4.02f), (-2.4f, 4.02f), (2.4f, 4.02f), (5.2f, 4.02f), (-7.02f, -1.76f), (-7.02f, 1.76f) }) { var s = HTK.Hinh.Tao("CuaSo", HTK.Hinh.Hop, sk.vatSang, Color.black, sk.Tam); s.transform.position = Web.T3(n + new Vector3(x, 2.3f, z)); s.transform.localScale = z > 4 ? new(1.05f, 1.2f, .1f) : new(.1f, 1.2f, 1.05f); cuaSo.Add(s); }
            tru = HTK.Hinh.Tao("ChoTru", HTK.Hinh.Vong(.82f), sk.vatMo, Web.Mau("#7dff9a", 0), sk.Tam); tru.transform.localScale = Vector3.one * 11; Viec = new() { ("Phát bản tin", false) };
            VeViec(); Hen(2, () => { maiMo = true; }); Hen(2.4f, () => Noi(ND.LoiVao(def, false), MoBan));
        }
        readonly List<(Transform t, float goc)> tia = new();
        void VeViec() => Viec = D["BULLETINS"].Select((x, k) => ($"Bản tin {k + 1}: {x["ship"].S}", k < i)).ToList();
        void MoBan()
        {
            mo = true; var n = Cho(nha); Nhin(n + new Vector3(1 + Phai.x * 5.5f, 1.2f, -2.6f + Phai.z * 5.5f), 27); b = Bang("", true); var m = U.O(b, "o-nho"); U.L(m, "b", "Máy phát điện" + (td.thuTha ? " (tự quay)" : "")); if (!td.thuTha) kim = new KimNhip(m, D["GENERATOR"]["zone"].F, 2.6f); (pt, ruot) = U.Thanh(m, "Điện", .7f); if (!td.thuTha) { ketNhip = U.L(m, "nho b", ""); U.Nut(m, "nut", "Quay máy  (Phím Cách)", Quay); }
            tin = U.O(b, "o-nho"); var c = U.O(b, "o-nho o-ma"); U.L(c, "lora son", "Bảng mã khí tượng (rút gọn cho game)"); var h = U.O(c, "hang boc"); foreach (var x in D["CODEBOOK"]["wind"].Concat(D["CODEBOOK"]["direction"].Select(x => x))) U.L(h, "ma-o nho", $"{(D["CODEBOOK"]["direction"].Contains(x) ? "Hướng " : "")}{x["label"].S} → <b>{x["code"].S}</b>"); VeTin();
        }
        void VeTin()
        {
            tin.Clear(); if (i >= D["BULLETINS"].Count) { U.L(tin, "b xanh", Chu["storm"]["done"].S); return; } con = D["BULLETIN_SECONDS"].F; var x = D["BULLETINS"][i]; var d = U.O(tin, "hang gian"); U.L(d, "b", $"Bản tin {i + 1}/{D["BULLETINS"].Count}"); dongHo = U.L(d, "b", ""); U.L(tin, "", $"{x["ship"].S}: <b>{x["observation"].S}</b>"); var h = U.O(tin, "hang boc"); foreach (var o in x["options"]) { var ma = o.S; U.Nut(h, "nut nut-ma" + (sangMa && ma == x["answer"].S ? " ghep-sang" : ""), ma, () => Phat(ma)); }
        }
        void Quay() { if (!mo || het || td.thuTha || g.Thoai.Dang) return; bool ok = kim.Trung; if (ok) dien = Mathf.Min(100, dien + D["GENERATOR"]["boost"].F); Sfx(ok ? "generator" : "miss"); ketNhip.text = ok ? "✓ Đúng nhịp" : "✗ Lệch nhịp"; ketNhip.EnableInClassList("xanh", ok); ketNhip.EnableInClassList("son", !ok); }
        public override void PhimCach() => Quay();
        void Phat(string ma)
        {
            if (het || i >= D["BULLETINS"].Count) return; if (dien < 25) { Sfx("bad"); hutLuc = Time.time; Sai($"storm:power:{i + 1}"); BaoSai(b, Loi); return; } if (ma != D["BULLETINS"][i]["answer"].S) { Sfx("bad"); Sai($"storm:code:{i + 1}:{ma}"); BaoSai(b, Chu["storm"]["wrong"].S); return; }
            Sfx("radio"); dien = Mathf.Max(0, dien - 18); phatLuc = Time.time; i++; BaoSai(b, null); sangMa = nhoGiup; VeTin(); VeViec(); tru.transform.position = Web.T3(tau[i - 1].duong[^1].x, .8f, tau[i - 1].duong[^1].y); Nhin(new(-72, 0, -6), 215); noi = Time.time;
            if (i < D["BULLETINS"].Count) return; het = true; Hen(2.6f, () => { maiMo = false; Noi("stormDone", () => Xong()); });
        }
        public override void Khung(float dt)
        {
            if (!mo) return; kim?.Khung(dt); if (!het) dien = Mathf.Clamp(dien + dt * (td.thuTha ? 10 : -D["GENERATOR"]["drainPerSec"].F), 0, 100); pt.text = $"Điện {Mathf.RoundToInt(dien)}%"; ruot.style.width = Length.Percent(dien); ruot.EnableInClassList("thanh-do", dien < 25);
            if (het || td.thuTha) return; con -= dt; dongHo.text = $"⏱ {Mathf.CeilToInt(Mathf.Max(0, con))}s"; dongHo.EnableInClassList("son", con <= 10); if (con > 0) return; con = D["BULLETIN_SECONDS"].F; Sfx("bad"); Sai($"storm:timeout:{i + 1}"); BaoSai(b, Loi);
        }
        public override void Ve(float dt)
        {
            float t = Time.time, k = .25f + .75f * dien / 100; if (dien < 25) k *= .35f + .65f * Mathf.Abs(Mathf.Sin(t * 37) * Mathf.Sin(t * 11)); if (t - hutLuc < .7f) k *= (t - hutLuc) % .14f < .07f ? .05f : .4f; sk.DatDen(Cho(nha) + new Vector3(3.2f, 2.7f, -2.6f), Web.Mau("#ffc977"), 16 * k); foreach (var s in cuaSo) s.material.SetColor("_BaseColor", Web.Mau("#ffb85c") * (.8f * k));
            tay.Rotate(Vector3.right, (1.5f + dien * .14f) * dt * 57.3f, Space.World); mayPhat.position = mayGoc + Vector3.right * (Mathf.Sin(t * 60) * .012f * dien / 100); chen.Rotate(Vector3.up, -516 * dt, Space.World); foreach (var (x, goc) in tia) x.rotation = Quaternion.Euler(0, goc - t * 31.5f, -92);
            maiCao = Web.Bam(maiCao, maiMo ? 6 : 0, 3, dt); mai.position = maiGoc + Vector3.up * maiCao; TanMai(maiCao / 6);
            for (int s = 0; s < 3; s++) { float u = (t - phatLuc - s * .35f) / 2.6f; song[s].enabled = u is > 0 and < 1; song[s].transform.localScale = Vector3.one * (2 + u * 140); song[s].material.SetColor("_BaseColor", Web.Mau("#ffd36b", (1 - u) * .75f)); }
            float tr = t - phatLuc; tru.enabled = tr < 14; tru.transform.localScale = Vector3.one * (11 * (1 + Mathf.Sin(t * 4) * .12f)); tru.material.SetColor("_BaseColor", Web.Mau("#7dff9a", Mathf.Clamp01((14 - tr) / 3) * .85f));
            if (noi > 0 && t - noi > 6) { noi = -99; if (!het) Nhin(Cho(nha) + new Vector3(1 + Phai.x * 5.5f, 1.2f, -2.6f + Phai.z * 5.5f), 27); else VeNha(); }
            for (int s = 0; s < 3; s++) ChayTau(tau[s], i > s, s, Mathf.Min(dt, .1f));
        }
        /// <summary>Tàu chồng chành giữa sóng; nhận bản tin rồi thì vòng ngoài rạn vào chỗ khuất gió và thả neo</summary>
        void ChayTau(Tau s, bool bao, int k, float dt)
        {
            bool cuoi = s.chang >= s.duong.Length - 1; var dich = s.duong[s.chang]; float xa = Vector2.Distance(s.cho, dich); if (bao && !cuoi && xa < 10) s.chang++; bool chay = bao && (!cuoi || xa > 2);
            if (chay) { float muon = Mathf.Atan2(dich.x - s.cho.x, dich.y - s.cho.y); s.huong += Mathf.DeltaAngle(s.huong * Mathf.Rad2Deg, muon * Mathf.Rad2Deg) * Mathf.Deg2Rad * Mathf.Min(1, dt * 1.2f); s.cho += new Vector2(Mathf.Sin(s.huong), Mathf.Cos(s.huong)) * ((cuoi ? Mathf.Min(14, xa * .5f + 4) : 14) * dt); }
            float t = Time.time + k * 1.7f, manh = bao && !chay ? .35f : 1; s.t.SetPositionAndRotation(Web.T3(s.cho.x, Mathf.Sin(t * 1.3f) * .6f * manh, s.cho.y), Web.Q(Mathf.Sin(t * .9f) * .09f * manh, s.huong - Mathf.PI / 2, Mathf.Sin(t * 1.3f + 1) * .16f * manh)); var mau = bao && !chay ? "#7dff9a" : "#ffb347"; s.den.SetColor("_BaseColor", Web.Mau(mau) * 2); s.quang.SetColor("_BaseColor", Web.Mau(mau, .28f));
        }
        /// <summary>Mái nhấc lên thì tan dần để lộ căn phòng</summary>
        void TanMai(float k) { foreach (var r in maiVe) { r.enabled = k < .97f; r.shadowCastingMode = k > .5f ? UnityEngine.Rendering.ShadowCastingMode.Off : UnityEngine.Rendering.ShadowCastingMode.On; foreach (var m in r.materials) m.SetFloat("_Tan", Mathf.Clamp01(k * 1.05f)); } }
        public override void Roi() { sk.DatDen(Vector3.zero, Color.black, 0); mai.position = maiGoc; TanMai(0); mayPhat.position = mayGoc; sk.tramBao["TauHoi"].gameObject.SetActive(true); }
        public override void DoiGoiY(int muc) { if (muc == 2) { sangMa = true; if (tin != null) VeTin(); } }
        public override bool GiupDuoc => mo && !het; public override void Giup() { nhoGiup = sangMa = true; dien = 100; Phat(D["BULLETINS"][i]["answer"].S); }
        public void Bot() { if (!mo || het) return; dien = 100; Phat(D["BULLETINS"][i]["answer"].S); }
    }

    /// <summary>2C: xếp hộp chống nước, khôi phục trạm, bác bỏ bốn tin đồn bằng giấy tờ mang theo</summary>
    public class HopHoSo : HoatDong
    {
        static J D => ND.G["ch2"]; enum B { Xep, Sua, TinDon } B b; J chon; readonly Dictionary<string, int> cho = new(); DoiDap dap; bool sang;
        public override string NenAnh => "boi-canh/tram-bao"; int Cot => D["BOX_COLS"].I; int Hang => D["BOX_ROWS"].I;
        public override void Vao() => VeXep(); static J Mon(string id) => D["BOX_ITEMS"].First(x => x["id"].S == id);
        bool Trong(int o, int w, string bo = null) { if (o % Cot + w > Cot) return false; for (int k = 0; k < w; k++) foreach (var (id, c) in cho) if (id != bo && o + k >= c && o + k < c + Mon(id)["w"].I) return false; return true; }
        void VeXep()
        {
            b = B.Xep; var o = U.O(Ban(), "hai-to"); var a = U.O(o, "to-lon to-nua"); U.L(a, "tua lora", Chu["box"]["title"].S); U.L(a, "nho", "Bấm một món, rồi bấm ô trong hộp. Món dài chiếm 2 ô. Bấm món đã xếp để lấy ra."); var k = U.O(a, "hang boc");
            foreach (var m in D["BOX_ITEMS"]) { if (cho.ContainsKey(m["id"].S)) continue; var c = m; var e = U.O(k, "mon" + (chon == m ? " chon" : "") + (sang && m["evidence"].B ? " ghep-sang" : "")); U.Anh(e, "mon-anh", g.Anh("hoat-dong/" + m["id"].S)); U.L(e, "nho giua-chu", m["label"].S + (m["w"].I == 2 ? " · 2\u00a0ô" : "")); e.RegisterCallback<ClickEvent>(_ => { Sfx("click"); chon = chon == c ? null : c; VeXep(); }); }
            var h = U.O(o, "hop"); int dung = cho.Keys.Sum(id => Mon(id)["w"].I); U.L(h, "tua lora sang", $"Hộp chống nước · {dung}/{Cot * Hang} ô"); var l = U.O(h, "hop-luoi");
            for (int i = 0; i < Cot * Hang; i++) { int n = i; var e = U.O(l, "hop-o"); e.style.left = Length.Percent(100f / Cot * (i % Cot)); e.style.top = Length.Percent(100f / Hang * (i / Cot)); e.style.width = Length.Percent(100f / Cot); e.style.height = Length.Percent(100f / Hang); e.RegisterCallback<ClickEvent>(_ => { if (chon == null) return; if (!Trong(n, chon["w"].I)) { Sfx("miss"); g.Bao("Chỗ này không vừa. Chọn ô khác nhé."); return; } Dat(chon["id"].S, n); }); }
            foreach (var (id, c) in cho) { var m = Mon(id); var e = U.O(l, "hop-mon"); e.style.left = Length.Percent(100f / Cot * (c % Cot) + 1); e.style.top = Length.Percent(100f / Hang * (c / Cot) + 2); e.style.width = Length.Percent(100f / Cot * m["w"].I - 2); e.style.height = Length.Percent(100f / Hang - 4); U.Anh(e, "mon-anh", g.Anh("hoat-dong/" + id)); U.L(e, "nho giua-chu", m["label"].S); e.RegisterCallback<ClickEvent>(_ => { Sfx("click"); cho.Remove(id); VeXep(); }); }
            U.Nut(h, "nut giua-nut", "Đóng nắp hộp", DongNap).SetEnabled(cho.Count > 0);
        }
        void Dat(string id, int n) { cho[id] = n; chon = null; Sfx("paper"); VeXep(); }
        void DongNap() { Sfx("thud"); b = B.Sua; var o = U.O(Ban(), "to-lon"); U.L(o, "tua lora", Chu["box"]["repair"].S); float t = 0; foreach (var l in D["REPAIR_LINES"]) { var s = l.S; Hen(t += .9f, () => { U.Vao(U.L(o, "serif doan", s)); Sfx("paper", .5f); }); } Hen(t + .9f, () => U.Nut(o, "nut giua-nut", Chu["box"]["go"].S, TinDon)); }
        void TinDon()
        {
            b = B.TinDon; var o = U.O(Ban(), "to-lon to-dap"); U.L(o, "nho serif", D["RUMOR_FRAME"].S); var giay = cho.Keys.Select(Mon).Where(m => m["evidence"].B).ToList();
            var vong = D["RUMORS"].Select(r => { var the = giay.Select(m => new TheDap { id = m["id"].S, nhan = "Giấy tờ trong hộp", chu = m["label"].S, dung = m["id"].S == r["evidence"].S, vi = Chu["box"]["why"].S }).ToList(); if (the.All(t => !t.dung)) the.Add(new TheDap { id = "weak", nhan = "Không có giấy tờ", chu = D["WEAK_REPLY"]["label"].S, yeu = true, vi = D["WEAK_REPLY"]["why"].S }); return new VongDap { luanDieu = r["claim"].S, traLoi = r["reply"].S, the = the }; }).ToList();
            dap = new DoiDap(this, o, vong, Chu["box"]["speaker"].S, 0, (r, t) => td.Ghi("debate_answer", id, $"{{\"round\":{r + 1},\"cardChosen\":{J.Viet(t.id)},\"correct\":{(t.dung ? "true" : "false")}}}"), (r, t) => Sai($"rumor:{D["RUMORS"][r]["id"].S}:{t.id}"), _ => { }, () => Noi("rumorsDone", () => Xong())); dap.BatDau();
        }
        public override void DoiGoiY(int muc) { bool s = muc == 2 || nhoGiup; if (dap != null) dap.Sang = s; else if (b == B.Xep && s != sang) { sang = s; VeXep(); } }
        public override bool GiupDuoc => b != B.Sua; public override void Giup() { nhoGiup = true; DoiGoiY(2); }
        public void Bot() { if (b == B.TinDon) { dap.ChonDung(); return; } if (b == B.Sua) { if (Lop.Q<Button>() != null) TinDon(); return; } foreach (var m in D["BOX_ITEMS"].Where(m => m["evidence"].B && !cho.ContainsKey(m["id"].S)).OrderByDescending(m => m["w"].I)) for (int n = 0; n < Cot * Hang; n++) if (Trong(n, m["w"].I)) { Dat(m["id"].S, n); return; } DongNap(); }
    }

    /// <summary>Cuối chương 2: phim bàn giao</summary>
    public class BanGiao : HoatDong { PhuDe p; public override bool DungGoiY => true; public override void Vao() => p = new PhuDe(this, Nhom("ch2", "HANDOVER_CAPTIONS").Select(x => x.S).ToList(), 3.6f, null, Chu["handover"]["seal"].S, () => Noi("handoverDone", () => Xong())); public override void Khung(float dt) => p.Khung(dt); public void Bot() => p.Bot(); }
}
