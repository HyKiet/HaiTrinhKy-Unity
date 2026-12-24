using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace HTK
{
    /// <summary>Phần chung của ba cảnh ngoài trạm: người chơi đứng trên đảo, mái và tường trước mở ra để lộ căn phòng</summary>
    public abstract class CanhTram : CanhCan
    {
        protected override float Phuong => .42f; public override San San => San.TramBao; protected static J T => ND.G["tram"]; protected Canh tram; protected bool moNha; float moDan = -1; MeshRenderer[] vo; Material[] voVl;
        /// <summary>Đặt lại cảnh trạm: vật nào cũng về đúng chỗ</summary>
        protected void MoTram() { tram = sk.tramBao; tram.DatLai(); vo = tram["Mai"].GetComponentsInChildren<MeshRenderer>().Concat(tram["TuongTruoc"].GetComponentsInChildren<MeshRenderer>()).ToArray(); voVl = vo.SelectMany(r => r.materials).ToArray(); moDan = -1; moNha = false; VeNhaMo(0); }
        /// <summary>Mái nhấc lên rồi cùng tường trước tan dần</summary>
        protected void VeNhaMo(float dt)
        {
            float den = moNha ? 1 : 0, truoc = moDan; moDan = moDan < 0 ? den : Mathf.MoveTowards(moDan, den, dt / 1.1f); if (moDan == truoc) return; float k = Mathf.SmoothStep(0, 1, moDan); foreach (var r in vo) { r.enabled = k < .97f; r.shadowCastingMode = k > .3f ? UnityEngine.Rendering.ShadowCastingMode.Off : UnityEngine.Rendering.ShadowCastingMode.On; }
            foreach (var m in voVl) m.SetFloat("_Tan", k * 1.02f); tram["Mai"].position = Goc("Mai") + Vector3.up * (k * 3.5f);
        }
        protected Vector3 Goc(string ten) => tram["Tram"].position; // mái, tường và nhà chung một tâm
        /// <summary>Lướt máy quay tới một khung nhìn [x, y, z, xa], xuong: dạt cảnh lên trên để chừa chỗ cho bảng ở đáy</summary>
        protected void Nhin(J n, float xuong = 0, float? nghieng = null) => sk.may.Luot(new Vector3(n[0].F, n[1].F, n[2].F) + new Vector3(Mathf.Sin(Phuong), 0, Mathf.Cos(Phuong)) * (n[3].F * xuong), n[3].F, 2.4f, Phuong, nghieng);
        protected Transform nguoi; protected Rig rig;
        /// <summary>Thực tập sinh trong ký ức; tọa độ web</summary>
        protected void ThemNguoi(Vector3 cho, float quay)
        {
            var o = Object.Instantiate(sk.doDao.First(x => x.name == "ThucTapSinh"), sk.Tam); foreach (var c in o.GetComponentsInChildren<Collider>()) Object.Destroy(c); foreach (var t in o.GetComponentsInChildren<Transform>()) if (t.name == "DayThung") t.gameObject.SetActive(false); nguoi = o.transform; nguoi.localScale = Vector3.one * 1.2f; rig = new Rig(nguoi); DungO(cho, quay);
        }
        protected void DungO(Vector3 cho, float quay) => nguoi.SetPositionAndRotation(Web.T3(cho), Quaternion.Euler(0, quay, 0));
        /// <summary>Góc xoay Unity để nhìn về một phương la bàn (Bắc = 0, thuận chiều kim đồng hồ); Bắc của cảnh là -z web</summary>
        protected static float QuayVe(float phuong) => Mathf.Atan2(-Mathf.Sin(phuong * Mathf.Deg2Rad), -Mathf.Cos(phuong * Mathf.Deg2Rad)) * Mathf.Rad2Deg;
        public override void Roi() { sk.DatDen(Vector3.zero, Color.black, 0); if (!tram) return; moNha = false; moDan = -1; VeNhaMo(0); foreach (var r in vo) r.enabled = true; tram.DatLai(); }
    }

    /// <summary>2A: hồ sơ hỏi bốn câu, mỗi câu chọn đúng một tờ giấy thì một công trình mọc lên trên đảo</summary>
    public class TramKhiTuong : CanhTram
    {
        static J D => T["dung"]; public override string Khi => "ngayTram"; int i; bool sang, xongTo, cho = true; VisualElement b; readonly List<(J ma, VisualElement e)> the = new(); readonly List<(Transform t, Vector3 dich, float tu, float luc)> moc = new(); readonly List<(MeshRenderer r, float luc, float to)> bui = new();
        public override bool DungGoiY => cho || xongTo;
        public override void Vao()
        {
            MoTram(); foreach (var x in D["buoc"]) foreach (var v in x["vat"]) tram[v.S].gameObject.SetActive(false);
            VaoCan(new(-5, 2, -7), 60, .98f, 10, 130); Hen(2, () => Noi(ND.LoiVao(def, !td.xong.Any(x => ND.ManCua(x) == "ch2")), () => { cho = false; VeCau(); }));
        }
        void VeCau()
        {
            xongTo = false; the.Clear(); var x = D["buoc"][i]; Nhin(x["nhin"], .2f, 1.02f); b = Bang("bang-dap bang-giay"); U.L(b, "nho son b giua-chu", $"{string.Format(D["tieu"].S, i + 1, D["buoc"].Count)} · {x["ten"].S}"); U.L(b, "luan-dieu lora", x["hoi"].S); var h = U.O(b, "hang chia");
            foreach (var y in x["giay"]) { var ma = y; var g1 = D["giay"][ma.S]; var e = U.O(h, "the-dap"); U.L(e, "the-dap-nhan b", $"<color=#91291b>{g1["nam"].S}</color>  {g1["ten"].S}"); U.L(e, "the-dap-chu", g1["tom"].S); e.RegisterCallback<ClickEvent>(_ => Chon(ma, e)); the.Add((ma, e)); } Sang();
        }
        void Sang() { foreach (var (ma, e) in the) e.EnableInClassList("ghep-sang", sang && !xongTo && ma.S == D["buoc"][i]["dung"].S); }
        void Chon(J ma, VisualElement e)
        {
            if (cho || xongTo || !e.enabledSelf) return; var x = D["buoc"][i]; if (ma.S != x["dung"].S) { Sfx("bad"); Sai($"station:{x["id"].S}:{ma.S}"); e.SetEnabled(false); U.Rung(e); BaoSai(b, D["giay"][ma.S]["vi"].S); return; }
            xongTo = true; Sfx("stamp"); td.Ghi("station_paper", id, $"{{\"step\":{i + 1},\"paper\":{J.Viet(ma.S)}}}"); Moc(x); b = Bang("bang-xong"); U.L(b, "tua lora xanh", "✓ " + x["ten"].S); U.L(b, "", x["xong"].S); bool cuoi = i + 1 >= D["buoc"].Count; U.Nut(b, "nut giua-nut", cuoi ? D["cuoi"].S : D["tiep"].S, Tiep);
        }
        void Tiep() { if (!xongTo || cho) return; Sfx("click"); if (++i < D["buoc"].Count) { VeCau(); return; } i--; cho = true; Lop.Clear(); Nhin(D["buoc"][i]["nhin"]); sk.may.Luot(new(-6, 4, -10), 74, 1.6f, Phuong + .5f, 1.02f); Hen(1.6f, () => Noi("stationDone", () => Xong())); }
        /// <summary>Công trình trồi lên từ mặt cát, bụi tỏa quanh chân</summary>
        void Moc(J x)
        {
            float tre = .35f; Hen(tre, () => { Sfx("gear"); sk.may.Rung(.05f, 1.6f); }); foreach (var v in x["vat"]) { var t = tram[v.S]; float cao = t.GetComponentsInChildren<Renderer>(true).Max(r => r.bounds.max.y) - Mathf.Min(t.position.y, 1); t.gameObject.SetActive(true); moc.Add((t, t.position, -cao - 1, Time.time + tre)); t.position += Vector3.up * (-cao - 1); if (cao < 3 || v.S == "Mai") continue; var q = HTK.Hinh.Tao("Bui", HTK.Hinh.Vong(.55f), sk.vatMo, Web.Mau("#f3e2bb", 0), sk.Tam); q.transform.position = new(t.position.x, 2.4f, t.position.z); bui.Add((q, Time.time + tre, v.S == "Tram" ? 13 : 6)); }
            Hen(tre + 1.7f, () => { Sfx("thud"); sk.may.Rung(.12f, .3f); });
        }
        public override void Ve(float dt)
        {
            for (int k = moc.Count - 1; k >= 0; k--) { var (t, dich, tu, luc) = moc[k]; float u = Mathf.Clamp01((Time.time - luc) / 1.7f), n = 1 - u; t.position = dich + Vector3.up * (tu * n * n * n); if (u >= 1) moc.RemoveAt(k); }
            for (int k = bui.Count - 1; k >= 0; k--) { var (r, luc, to) = bui[k]; float u = (Time.time - luc) / 2.4f; if (u >= 1) { Object.Destroy(r.gameObject); bui.RemoveAt(k); continue; } u = Mathf.Max(0, u); r.transform.localScale = Vector3.one * (to * (.5f + .7f * u)); r.material.SetColor("_BaseColor", Web.Mau("#f3e2bb", .6f * Mathf.Sin(u * Mathf.PI))); }
            tram["ChenGio"].Rotate(Vector3.up, -90 * dt, Space.World);
        }
        public override void DoiGoiY(int muc) { sang = muc == 2 || nhoGiup; Sang(); }
        public override bool GiupDuoc => !cho && !xongTo; public override void Giup() { nhoGiup = sang = true; Sang(); }
        public void Bot() { if (cho) return; if (xongTo) { Tiep(); return; } foreach (var (ma, e) in the) if (ma.S == D["buoc"][i]["dung"].S) { Chon(ma, e); return; } }
    }

    /// <summary>2B: ba đợt gió. Mỗi đợt: đọc máy đo, suy ra tâm bão, rồi quay máy phát để gửi mã cho một con tàu</summary>
    public class DemBao : CanhTram
    {
        class Tau { public Transform t; public Material den, quang; public Vector2 cho; public float huong; public int chang; public Vector2[] duong; public float coTau; }
        static readonly (Vector2 dau, Vector2[] duong, bool hoi, float co)[] Hinh3 = { (new(-85, -92), new Vector2[] { new(-124, -35), new(-122, 24), new(-78, 64) }, false, 1.2f), (new(-138, -40), new Vector2[] { new(-128, 18), new(-98, 48) }, true, 1), (new(-96, -64), new Vector2[] { new(-127, -12), new(-116, 40), new(-58, 80) }, false, 1.6f) };
        static J D => T["bao"]; static J Vong(int k) => D["vong"][k]; static string Huong(string ma) => D["huong"][ma].S;
        public override string Khi => "baoDao"; public override bool DungGoiY => !mo || het; public override bool HudGon => true;
        bool mo, het, sang, giu; int i, buoc; float con, phatLuc = -99, phuong, xoayMay; bool capXong, huongXong; VisualElement b, than; Label dongHo, chuMa; VisualElement tien; Transform banhDa, chen, chong, haiDang; Vector3 nha; readonly List<Tau> tau = new(); readonly List<MeshRenderer> song = new(), cuaSo = new(); readonly List<(Transform t, float goc)> tia = new(); MeshRenderer tru; readonly List<(string ma, bool cap, Button n)> nut = new(); BanDoBao banDo; KimDien kim; Label tieng; int kyTu;
        /// <summary>Tâm bão theo quy tắc quay lưng về phía gió: lùi một phần tư vòng bên tay trái, tức phương gió cộng 90 độ</summary>
        public static string TamBao(string gio) => Phuong8[(Array.IndexOf(Phuong8, gio) + 2) % 8]; public static readonly string[] Phuong8 = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" }; static float Do(string ma) => Array.IndexOf(Phuong8, ma) * 45;
        public override void Vao()
        {
            MoTram(); nha = Cho(tram["Tram"]); banhDa = tram["BanhDa"]; chen = tram["ChenGio"]; chong = tram["ChongChong"]; haiDang = tram["HaiDang"]; phuong = Do(Vong(0)["gio"].S); VaoCan(nha + Phai * 7 + Vector3.up, 46, .98f, 5, 260, 1.1f);
            tram["TauHoi"].gameObject.SetActive(false); foreach (var (dau, duong, hoi, co) in Hinh3)
            {
                var g0 = new GameObject("Tau").transform; g0.SetParent(sk.Tam, false); var th = Object.Instantiate(hoi ? tram["TauHoi"] : sk.ghe, g0); th.gameObject.SetActive(true); foreach (var x in th.GetComponentsInChildren<BoatBob>()) x.enabled = false; th.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity); th.localScale = Vector3.one * co;
                var d = HTK.Hinh.Tao("Den", HTK.Hinh.Cau, sk.vatSang, Web.Mau("#ffb347") * 2, g0); d.transform.localPosition = Vector3.up * (hoi ? 8.5f : 7); d.transform.localScale = Vector3.one * 2.2f; var q = HTK.Hinh.Tao("Quang", HTK.Hinh.Vong(.88f), sk.vatMo, Web.Mau("#ffb347", .4f), g0); q.transform.localPosition = Vector3.up * .6f; q.transform.localScale = Vector3.one * 13;
                tau.Add(new Tau { t = g0, den = d.material, quang = q.material, cho = dau, duong = duong, coTau = co, huong = Mathf.Atan2(duong[0].x - dau.x, duong[0].y - dau.y) + Mathf.PI * .6f });
            }
            for (int k = 0; k < 3; k++) { var r = HTK.Hinh.Tao("Song", HTK.Hinh.Vong(.97f, 64), sk.vatMo, Web.Mau("#ffd36b", 0), sk.Tam); r.transform.position = tram["CotSong"].position + Vector3.up * 16; song.Add(r); }
            foreach (var x in new[] { 0f, 180 }) { var t = HTK.Hinh.Tao("TiaDen", HTK.Hinh.Non(.02f, 18), sk.vatMo, Web.Mau("#fff1b8", .005f), sk.Tam); t.material.SetFloat("_Dst", 1); t.transform.position = haiDang.position + Vector3.up * 17.1f; t.transform.localScale = new(9, 140, 9); tia.Add((t.transform, x)); }
            foreach (var (x, z) in new[] { (-5.2f, 3.86f), (-2.7f, 3.86f), (2.7f, 3.86f), (5.2f, 3.86f), (-6.86f, -1.9f), (-6.86f, 1.9f), (6.86f, -1.9f), (6.86f, 1.9f) }) { var s = HTK.Hinh.Tao("CuaSo", HTK.Hinh.Hop, sk.vatSang, Color.black, sk.Tam); s.transform.position = Web.T3(nha + new Vector3(x, 2.13f, z)); s.transform.localScale = z > 3 ? new(1.1f, 1.54f, .02f) : new(.02f, 1.54f, 1.1f); cuaSo.Add(s); }
            tru = HTK.Hinh.Tao("ChoTru", HTK.Hinh.Vong(.82f), sk.vatMo, Web.Mau("#7dff9a", 0), sk.Tam); tru.transform.localScale = Vector3.one * 11; ThemNguoi(ChoVuon, 30); Hen(2, () => Noi(ND.LoiVao(def, false), VaoVong));
        }
        static readonly Vector3 ChoVuon = new(-15.4f, 2.42f, -2.9f), ChoMay = new(-7.75f, 2.46f, -8.75f); static readonly float[] NhinVuon = { -14.5f, 5.6f, -4, 17 }, NhinMay = { -5.9f, 3.7f, -9.6f, 8.4f };
        void Toi(float[] n, float ng) => sk.may.Luot(new Vector3(n[0], n[1], n[2]) + Phai * (n[3] * .17f), n[3], 2.4f, Phuong, ng);
        void VaoVong() { moNha = false; DungO(ChoVuon, 30); Toi(NhinVuon, 1.16f); Hen(.9f, () => Noi(ND.CacCau(D["noi"][i]), () => { mo = true; con = D["giay"].F; VeBuoc(0); })); }

        // ---------- Bảng bên phải ----------
        void VeBuoc(int k)
        {
            buoc = k; kim = null; nut.Clear(); giu = false; var v = Vong(i); b = Bang("bang-bao", true); var d = U.O(b, "hang gian"); U.L(d, "b", $"{i + 1}/{D["vong"].Count} · {v["tau"].S}"); dongHo = U.L(d, "nho mo", ""); var h = U.O(b, "hang gian bao-buoc"); for (int n = 0; n < 3; n++) U.L(h, "bao-buoc-o nho b" + (n == k ? " dang" : n < k ? " roi" : ""), (n < k ? "✓ " : $"{n + 1}. ") + D["cacBuoc"][n].S); than = U.O(b, "");
            if (k == 0) VeDoGio(v); else if (k == 1) VeTamBao(v); else VePhat(v); Sang();
        }
        void VeDoGio(J v)
        {
            capXong = huongXong = false; U.L(than, "nho serif giua-chu", v["dau"].S); var h = U.O(than, "hang chia"); var a = U.O(h, "bao-o"); var dh = U.O(a, "bao-mat"); dh.generateVisualContent += c => VeDongHo(c.painter2D, dh.contentRect); for (int n = 0; n <= 12; n += 2) ChuMat(dh, n.ToString(), -135 + n * 22.5f, .33f); U.L(a, "nho b giua-chu", D["hoiCap"].S); foreach (var x in D["cap"]) Chip(a, x["ma"].S, true, $"{x["chu"].S}  ·  <b>{x["ma"].S}</b>");
            var o = U.O(h, "bao-o"); var lb = U.O(o, "bao-mat"); lb.generateVisualContent += c => VeLaBan(c.painter2D, lb.contentRect, phuong); foreach (var (m, chu) in new[] { ("N", "B"), ("E", "Đ"), ("S", "N"), ("W", "T") }) ChuMat(lb, chu, Do(m), .41f); U.L(o, "nho b giua-chu", D["hoiHuong"].S); foreach (var m in new[] { "N", "NE", "E" }) Chip(o, m, false, $"{Huong(m)}  ·  <b>{m}</b>"); dh.schedule.Execute(() => { dh.MarkDirtyRepaint(); lb.MarkDirtyRepaint(); }).Every(50);
        }
        void Chip(VisualElement cha, string ma, bool cap, string chu) { Button n = null; n = U.Nut(cha, "nut nut-ma bao-chip", chu, () => ChonGio(ma, cap, n)); nut.Add((ma, cap, n)); }
        static void ChuMat(VisualElement o, string s, float goc, float r) { var l = U.L(o, "bao-chu nho b", s); l.pickingMode = PickingMode.Ignore; l.style.left = Length.Percent(50 + 100 * r * Mathf.Sin(goc * Mathf.Deg2Rad)); l.style.top = Length.Percent(50 - 100 * r * Mathf.Cos(goc * Mathf.Deg2Rad)); }
        void ChonGio(string ma, bool cap, Button n)
        {
            if (buoc != 0 || (cap ? capXong : huongXong)) return; var v = Vong(i); if (ma != v[cap ? "ma" : "gio"].S) { Sfx("bad"); Sai($"storm:{(cap ? "wind" : "dir")}:{i + 1}:{ma}"); U.Rung(n); BaoSai(b, D[cap ? "saiCap" : "saiHuong"].S); return; }
            Sfx("ok"); n.AddToClassList("bao-dung"); if (cap) capXong = true; else huongXong = true; BaoSai(b, null); Sang(); if (capXong && huongXong) { int k = i; Hen(.7f, () => { if (buoc == 0 && i == k && mo) VeBuoc(1); }); }
        }
        void VeTamBao(J v)
        {
            U.L(than, "b giua-chu", D["hoiTam"].S); U.L(than, "nho serif giua-chu", D["luat"].S); var gio = v["gio"].S; banDo = new BanDoBao(than, Do(gio), D["vong"].Take(i).Select(x => Do(TamBao(x["gio"].S))).ToList()) { tay = i == 0 || sang }; for (int k = 0; k < 4; k++) { var ma = Phuong8[(Array.IndexOf(Phuong8, gio) + k * 2) % 8]; Button n = null; n = U.Nut(banDo.o, "nut nut-ma bao-tam", Huong(ma), () => ChonTam(ma, n)); float g0 = Do(ma) * Mathf.Deg2Rad; n.style.left = Length.Percent(50 + 37 * Mathf.Sin(g0)); n.style.top = Length.Percent(50 - 39 * Mathf.Cos(g0)); nut.Add((ma, false, n)); }
        }
        void ChonTam(string ma, Button n)
        {
            if (buoc != 1 || banDo.tam >= 0) return; if (ma != TamBao(Vong(i)["gio"].S)) { Sfx("bad"); Sai($"storm:center:{i + 1}:{ma}"); U.Rung(n); BaoSai(b, D["saiTam"].S); banDo.tay = true; return; }
            Sfx("card"); banDo.tam = Do(ma); banDo.tay = true; BaoSai(b, null); foreach (var x in nut) U.Hien(x.n, false); int k = i; Hen(1.7f, () => { if (buoc != 1 || i != k || !mo) return; moNha = true; DungO(ChoMay, 100); Toi(NhinMay, 1.12f); VeBuoc(2); });
        }
        static string Ma(J v) => $"{v["ma"].S}-{v["gio"].S}-{TamBao(v["gio"].S)}";
        void VePhat(J v)
        {
            kyTu = 0; chuMa = U.L(than, "bao-ma lora", ""); U.L(than, "nho serif giua-chu", td.thuTha ? D["tuQuay"].S : D["phat"].S); kim = new KimDien(than, v["vung"].F, v["can"].F, i) { tuQuay = td.thuTha || nhoGiup }; tieng = U.L(than, "nho b giua-chu", ""); if (td.thuTha) return;
            var n = U.O(than, "nut giua-nut bao-quay"); U.L(n, "", D["quay"].S + "  (Phím Cách)").pickingMode = PickingMode.Ignore; n.RegisterCallback<PointerDownEvent>(e => { giu = true; n.CapturePointer(e.pointerId); }); n.RegisterCallback<PointerUpEvent>(e => { giu = false; n.ReleasePointer(e.pointerId); }); n.RegisterCallback<PointerCaptureOutEvent>(_ => giu = false);
        }
        void Sang()
        {
            if (!mo) return; var v = Vong(i); foreach (var (ma, cap, n) in nut) { bool dung = buoc == 0 ? cap ? !capXong && ma == v["ma"].S : !huongXong && ma == v["gio"].S : ma == TamBao(v["gio"].S); n.EnableInClassList("ghep-sang", sang && dung); } if (buoc == 1 && banDo != null && sang) banDo.tay = true;
        }
        /// <summary>Mã đã đi hết: sóng tỏa ra, con tàu nhận tin quay mũi vào chỗ trú</summary>
        void DaPhat()
        {
            var v = Vong(i); mo = false; Sfx("radio"); phatLuc = Time.time; td.Ghi("storm_sent", id, $"{{\"bulletin\":{i + 1},\"code\":{J.Viet(Ma(v))}}}"); var s = tau[v["hinh"].I]; s.chang = 0; daBao.Add(v["hinh"].I); tru.transform.position = Web.T3(s.duong[^1].x, .8f, s.duong[^1].y); i++; Lop.Clear(); moNha = false; var bn = U.L(Lop, "bao-nhan lora", string.Format(D["nhan"].S, v["tau"].S)); U.Vao(bn, "duoi");
            Hen(.8f, () => sk.may.Luot(new(-78, 0, -4), 190, 1.7f, Phuong, 1.0f)); Hen(5.6f, () => { Lop.Clear(); if (i < D["vong"].Count) { VaoVong(); return; } het = true; VeNha(); Noi("stormDone", () => Xong()); });
        }
        readonly HashSet<int> daBao = new();
        public override void Khung(float dt)
        {
            if (!mo) return; if (!td.thuTha) { con -= dt; dongHo.text = string.Format(D["tau"].S, Mathf.CeilToInt(Mathf.Max(0, con))); dongHo.EnableInClassList("son", con <= 15); if (con <= 0) { con = D["giay"].F; Sfx("bad"); Sai($"storm:timeout:{i + 1}"); g.Bao(D["hetGio"].S); moNha = false; DungO(ChoVuon, 30); Toi(NhinVuon, 1.16f); VeBuoc(0); return; } }
            if (kim == null) return; var k = UnityEngine.InputSystem.Keyboard.current; bool quay = giu || k != null && k.spaceKey.isPressed; kim.Khung(dt, quay); xoayMay = kim.Dien; var v = Vong(i); var ma = Ma(v); int n = Mathf.Min(ma.Length, Mathf.FloorToInt(kim.Xong * ma.Length + .001f)); if (n > kyTu) { kyTu = n; Sfx("radio", .35f); } chuMa.text = $"<color=#2f7d5c>{ma[..n]}</color><color=#b9a88c>{ma[n..]}</color>"; tieng.text = kim.Trung ? "●  Đang phát" : kim.Dien < kim.Tam ? "Yếu điện: quay thêm" : "Quá tay: thả bớt ra"; tieng.EnableInClassList("xanh", kim.Trung); tieng.EnableInClassList("son", !kim.Trung); if (kim.Xong >= 1) DaPhat();
        }
        public override void Ve(float dt)
        {
            float t = Time.time; var v = Vong(Mathf.Min(i, D["vong"].Count - 1)); float cap = v["cap"].F; phuong = Mathf.LerpAngle(phuong, Do(v["gio"].S), 1 - Mathf.Exp(-1.5f * dt)); chen.Rotate(Vector3.up, -cap * 95 * dt, Space.World); chong.rotation = Quaternion.Euler(0, QuayVe(phuong) + 7 * Mathf.Sin(t * 2.3f) + 4 * Mathf.Sin(t * 5.1f), 0); VeNhaMo(dt);
            bool may = kim != null && mo; if (!may) xoayMay = Web.Bam(xoayMay, .5f, 1, dt); banhDa.Rotate(Vector3.forward, (60 + xoayMay * 330) * dt, Space.World); goc1 ??= tram["MayPhat"].position; tram["MayPhat"].position = goc1.Value + Vector3.right * (Mathf.Sin(t * 60) * .008f * xoayMay);
            float k = .55f + .45f * Mathf.Clamp01(xoayMay * 1.4f); if (may && !kim.Trung) k *= .55f + .45f * Mathf.Abs(Mathf.Sin(t * 31) * Mathf.Sin(t * 11)); sk.DatDen(moNha ? new(-4.4f, 5.4f, -7.6f) : new(-2, 4.2f, -2.6f), Web.Mau("#ffd08a"), (moNha ? 30 : 9) * k); foreach (var s in cuaSo) s.material.SetColor("_BaseColor", Web.Mau("#ffb85c") * (.85f * k)); for (int s = 0; s < 4; s++) cuaSo[s].enabled = !moNha;
            foreach (var (x, goc) in tia) x.rotation = Quaternion.Euler(0, goc - t * 31.5f, -92); DangNguoi(t, may);
            for (int s = 0; s < 3; s++) { float u = (t - phatLuc - s * .35f) / 2.6f; song[s].enabled = u is > 0 and < 1; song[s].transform.localScale = Vector3.one * (2 + u * 140); song[s].material.SetColor("_BaseColor", Web.Mau("#ffd36b", (1 - u) * .75f)); }
            float tr = t - phatLuc; tru.enabled = tr < 14; tru.transform.localScale = Vector3.one * (11 * (1 + Mathf.Sin(t * 4) * .12f)); tru.material.SetColor("_BaseColor", Web.Mau("#7dff9a", Mathf.Clamp01((14 - tr) / 3) * .85f)); for (int s = 0; s < 3; s++) ChayTau(tau[s], daBao.Contains(s), s, Mathf.Min(dt, .1f));
        }
        Vector3? goc1;
        /// <summary>Ngoài vườn: quay lưng về phía gió, dang tay trái; trong nhà: hai tay quay bánh đà</summary>
        void DangNguoi(float t, bool may)
        {
            if (!nguoi) return; rig.Set("Spine", may ? .16f + .06f * Mathf.Sin(t * 7 * xoayMay) : .05f * Mathf.Sin(t * 1.7f)); rig.Set("Head", may ? .1f : .04f * Mathf.Sin(t * 2.1f)); bool tim = buoc == 1 && mo;
            if (may) { float g0 = t * (1 + xoayMay * 5.8f); float x = -1.05f + .32f * Mathf.Sin(g0), y = -.55f + .3f * Mathf.Cos(g0); rig.Set("UpperR", x); rig.Set("ForeR", y); rig.Set("UpperL", x); rig.Set("ForeL", y); return; }
            rig.Set("ForeR", 0); rig.Set("ForeL", 0); rig.Set("UpperR", tim ? 0 : -.05f * Mathf.Sin(t * 1.9f)); float ta = tim && banDo is { tay: true } ? 1 : 0; tayDan = Web.Bam(tayDan, ta, 6, Time.deltaTime); rig.Set("UpperL", 0, 0, -1.45f * tayDan); if (tim) nguoi.rotation = Quaternion.Slerp(nguoi.rotation, Quaternion.Euler(0, QuayVe(phuong + 180), 0), 1 - Mathf.Exp(-5 * Time.deltaTime));
        }
        float tayDan;
        /// <summary>Tàu chồng chành giữa sóng; nhận bản tin rồi thì vòng ngoài rạn vào chỗ khuất gió và thả neo</summary>
        void ChayTau(Tau s, bool bao, int k, float dt)
        {
            bool cuoi = s.chang >= s.duong.Length - 1; var dich = s.duong[s.chang]; float xa = Vector2.Distance(s.cho, dich); if (bao && !cuoi && xa < 10) s.chang++; bool chay = bao && (!cuoi || xa > 2);
            if (chay) { float muon = Mathf.Atan2(dich.x - s.cho.x, dich.y - s.cho.y); s.huong += Mathf.DeltaAngle(s.huong * Mathf.Rad2Deg, muon * Mathf.Rad2Deg) * Mathf.Deg2Rad * Mathf.Min(1, dt * 1.2f); s.cho += new Vector2(Mathf.Sin(s.huong), Mathf.Cos(s.huong)) * ((cuoi ? Mathf.Min(14, xa * .5f + 4) : 14) * dt); }
            float t = Time.time + k * 1.7f, manh = bao && !chay ? .35f : 1; s.t.SetPositionAndRotation(Web.T3(s.cho.x, Mathf.Sin(t * 1.3f) * .6f * manh, s.cho.y), Web.Q(Mathf.Sin(t * .9f) * .09f * manh, s.huong - Mathf.PI / 2, Mathf.Sin(t * 1.3f + 1) * .16f * manh)); var mau = bao && !chay ? "#7dff9a" : "#ffb347"; s.den.SetColor("_BaseColor", Web.Mau(mau) * 2); s.quang.SetColor("_BaseColor", Web.Mau(mau, .28f));
        }

        // ---------- Mặt đồng hồ ----------
        static void Mat(Painter2D p, Vector2 c, float r) { p.fillColor = Web.Mau("#b8803f"); p.BeginPath(); p.Arc(c, r, 0, 360); p.Fill(); p.fillColor = Web.Mau("#fff8e6"); p.BeginPath(); p.Arc(c, r * .93f, 0, 360); p.Fill(); }
        static Vector2 Tren(Vector2 c, float r, float do_) => c + new Vector2(Mathf.Sin(do_ * Mathf.Deg2Rad), -Mathf.Cos(do_ * Mathf.Deg2Rad)) * r;
        void VeDongHo(Painter2D p, Rect o)
        {
            var c = o.center; float r = Mathf.Min(o.width, o.height) / 2, kim = -135 + (Vong(Mathf.Min(i, D["vong"].Count - 1))["cap"].F + .22f * Mathf.Sin(Time.time * 3.1f)) * 22.5f; Mat(p, c, r); foreach (var (a, b2, m) in new[] { (5.5f, 7.5f, "#8cc6a0"), (7.5f, 9.5f, "#f0b45a"), (9.5f, 12, "#dd5f49") }) { p.strokeColor = Web.Mau(m); p.lineWidth = r * .13f; p.BeginPath(); p.Arc(c, r * .82f, -225 + a * 22.5f, -225 + b2 * 22.5f); p.Stroke(); }
            p.strokeColor = Web.Mau("#6b4a30"); p.lineWidth = 2; for (int n = 0; n <= 12; n++) { p.BeginPath(); p.MoveTo(Tren(c, r * .75f, -135 + n * 22.5f)); p.LineTo(Tren(c, r * .88f, -135 + n * 22.5f)); p.Stroke(); } p.fillColor = Web.Mau("#b3261e"); p.BeginPath(); p.MoveTo(Tren(c, r * .74f, kim)); p.LineTo(Tren(c, r * .07f, kim + 90)); p.LineTo(Tren(c, r * .16f, kim + 180)); p.LineTo(Tren(c, r * .07f, kim - 90)); p.ClosePath(); p.Fill(); p.fillColor = Web.Mau("#6b4a30"); p.BeginPath(); p.Arc(c, r * .08f, 0, 360); p.Fill();
        }
        static void VeLaBan(Painter2D p, Rect o, float phuong)
        {
            var c = o.center; float r = Mathf.Min(o.width, o.height) / 2, g0 = phuong + 4 * Mathf.Sin(Time.time * 2.3f); Mat(p, c, r); p.strokeColor = Web.Mau("#c9ab7c"); p.lineWidth = 2; for (int n = 0; n < 8; n++) { p.BeginPath(); p.MoveTo(Tren(c, r * .2f, n * 45)); p.LineTo(Tren(c, r * (n % 2 == 0 ? .58f : .7f), n * 45)); p.Stroke(); }
            MuiTen(p, Tren(c, r * .62f, g0 + 180), Tren(c, r * .74f, g0), r * .1f, "#b3261e");
        }
        public static void MuiTen(Painter2D p, Vector2 a, Vector2 b, float rong, string mau) { var d = (b - a).normalized; var n = new Vector2(-d.y, d.x); var co = b - d * rong * 2.4f; p.fillColor = Web.Mau(mau); p.BeginPath(); p.MoveTo(b); p.LineTo(co + n * rong * 1.25f); p.LineTo(co + n * rong * .4f); p.LineTo(a + n * rong * .4f); p.LineTo(a - n * rong * .4f); p.LineTo(co - n * rong * .4f); p.LineTo(co - n * rong * 1.25f); p.ClosePath(); p.Fill(); }

        public override void Roi() { base.Roi(); goc1 = null; }
        public override void DoiGoiY(int muc) { sang = muc == 2 || nhoGiup; Sang(); }
        public override bool GiupDuoc => mo && !het; public override void Giup() { nhoGiup = sang = true; if (kim != null) kim.tuQuay = true; Sang(); }
        public void Bot() { if (!mo || het || g.Thoai.Dang) return; if (kim != null) { kim.DayDu(); return; } var v = Vong(i); foreach (var (ma, cap, n) in nut.ToList()) if (buoc == 0) { if (ma == v[cap ? "ma" : "gio"].S) ChonGio(ma, cap, n); } else if (ma == TamBao(v["gio"].S)) ChonTam(ma, n); }
    }

    /// <summary>Kim điện của máy phát: giữ để tăng, thả thì giảm; nằm trong vùng xanh thì mã được phát dần. Thuần luật, phần vẽ chỉ đặt vị trí.</summary>
    public class KimDien
    {
        readonly VisualElement kim, vach, ruot; readonly float vung, can; readonly int vong; float van, t; public bool tuQuay; public float Dien { get; private set; } = .2f; public float Xong { get; private set; }
        public float Tam => .62f + .1f * vong / 2 * Mathf.Sin(t * .8f); public bool Trung => Mathf.Abs(Dien - Tam) <= vung / 2; public void DayDu() => Xong = 1;
        public KimDien(VisualElement cha, float vung, float can, int vong) { this.vung = vung; this.can = can; this.vong = vong; if (cha == null) return; var o = U.O(cha, "kim-thanh bao-kim"); vach = U.O(o, "kim-vung"); vach.style.width = Length.Percent(vung * 100); kim = U.O(o, "kim"); ruot = U.O(U.O(cha, "thanh-khung"), "thanh-ruot bao-tien"); }
        public void Khung(float dt, bool quay)
        {
            t += dt; if (tuQuay) quay = Dien < Tam; van = Mathf.MoveTowards(van, quay ? .62f : -.5f, 2.6f * dt); Dien += van * dt; if (Dien is < 0 or > 1) { Dien = Mathf.Clamp01(Dien); van = 0; } if (Trung) Xong = Mathf.Min(1, Xong + dt / can);
            if (kim == null) return; kim.style.left = Length.Percent(Dien * 100); vach.style.left = Length.Percent((Tam - vung / 2) * 100); ruot.style.width = Length.Percent(Xong * 100);
        }
    }

    /// <summary>Hải đồ nhỏ tìm tâm bão: gió thổi vào đảo, người quay lưng về phía gió, tay trái chỉ tâm bão, vết các lần trước nối thành đường đi</summary>
    public class BanDoBao
    {
        public readonly VisualElement o; readonly float gio; readonly List<float> cu; public bool tay; public float tam = -1; float dau;
        public BanDoBao(VisualElement cha, float gio, List<float> cu) { this.gio = gio; this.cu = cu; o = U.O(cha, "bao-hai-do"); o.generateVisualContent += c => Ve(c.painter2D, o.contentRect); o.schedule.Execute(o.MarkDirtyRepaint).Every(40); }
        static Vector2 H(float d) => new(Mathf.Sin(d * Mathf.Deg2Rad), -Mathf.Cos(d * Mathf.Deg2Rad));
        void Ve(Painter2D p, Rect r)
        {
            var c = r.center; float R = r.height / 2, t = Time.unscaledTime; void Tron(Vector2 x, float k, string m, float mo = 1) { p.fillColor = Web.Mau(m, mo); p.BeginPath(); p.Arc(x, k, 0, 360); p.Fill(); }
            p.strokeColor = Web.Mau("#5c9aa3", .5f); p.lineWidth = 1.5f; for (int k = 1; k < 4; k++) { p.BeginPath(); p.Arc(c, R * .3f * k, 0, 360); p.Stroke(); }
            // Gió: các vệt chạy từ phía gió thổi tới, qua đảo
            var g = -H(gio); var n = new Vector2(-g.y, g.x); for (int k = -2; k <= 2; k++) { float s = Mathf.Repeat(t * .5f + k * .37f, 1); var a = c + n * (k * R * .2f) + g * (R * (s * 1.7f - .95f)); p.strokeColor = Web.Mau("#ffffff", .75f * Mathf.Sin(s * Mathf.PI)); p.lineWidth = 4; p.lineCap = LineCap.Round; p.BeginPath(); p.MoveTo(a); p.LineTo(a + g * R * .22f); p.Stroke(); }
            var diem = cu.Select(d => c + H(d) * R * .74f).ToList(); if (tam >= 0) { if (dau == 0) dau = t; float k = Mathf.Clamp01((t - dau) / .8f); var dich = c + H(tam) * R * .74f; diem.Add(diem.Count > 0 ? Vector2.Lerp(diem[^1], dich, k) : dich); }
            p.strokeColor = Web.Mau("#b3261e"); p.lineWidth = 4; for (int k = 1; k < diem.Count; k++) { p.BeginPath(); p.MoveTo(diem[k - 1]); p.LineTo(diem[k]); p.Stroke(); } for (int k = 0; k < diem.Count; k++) Xoay(p, diem[k], R * (k == diem.Count - 1 && tam >= 0 ? .2f : .1f), t, k == diem.Count - 1 && tam >= 0 ? 1 : .45f);
            // Đảo và người nhìn từ trên: vai ngang, mặt quay xuôi gió
            Tron(c, R * .19f, "#e8d09a"); Tron(c + new Vector2(R * .05f, -R * .03f), R * .1f, "#8fbf6a"); var trai = new Vector2(g.y, -g.x); if (tay) DemBao.MuiTen(p, c + trai * R * .06f, c + trai * R * .5f, R * .045f, "#2f8f5e");
            p.strokeColor = Web.Mau("#2f5b8f"); p.lineWidth = R * .1f; p.lineCap = LineCap.Round; p.BeginPath(); p.MoveTo(c + n * R * .08f); p.LineTo(c - n * R * .08f); p.Stroke(); Tron(c + g * R * .02f, R * .065f, "#3b2a22"); Tron(c + g * R * .075f, R * .026f, "#f2c79c");
        }
        /// <summary>Xoáy bão Bắc bán cầu: quay ngược chiều kim đồng hồ</summary>
        static void Xoay(Painter2D p, Vector2 c, float r, float t, float mo) { p.lineCap = LineCap.Round; for (int k = 0; k < 3; k++) { p.strokeColor = Web.Mau("#91291b", mo); p.lineWidth = r * .2f; p.BeginPath(); for (int j = 0; j <= 10; j++) { float u = j / 10f, a = k * 2.094f - t * 2.4f + u * 2.6f, q = r * (.22f + .78f * u); var x = c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * q; if (j == 0) p.MoveTo(x); else p.LineTo(x); } p.Stroke(); } }
    }

    /// <summary>2C: chọn đồ cất vào hộp chống nước, sửa trạm sau chiến tranh, bác bỏ bốn tin đồn bằng giấy tờ mang theo</summary>
    public class HopHoSo : CanhTram
    {
        static J D => ND.G["ch2"]; static J H => T["hop"]; static J S => T["sua"]; enum B { Xep, Sua, TinDon } B b; readonly Dictionary<string, int> cho = new(); DoiDap dap; bool sang, daNhac; Label loi; readonly HashSet<string> daSua = new(); float suaLuc = -9; string dangSua; bool ranh;
        int Cot => D["BOX_COLS"].I; int Hang => D["BOX_ROWS"].I; public override San San => b == B.Sua ? San.TramBao : San.Ban; public override string PhimNho => b == B.Xep ? id : b == B.Sua ? "canCanh" : null;
        public override void Vao() => VeXep(); static J Mon(string id) => D["BOX_ITEMS"].First(x => x["id"].S == id); int Giay => cho.Keys.Count(x => Mon(x)["evidence"].B);
        bool Trong(int o, int w) { if (o % Cot + w > Cot) return false; for (int k = 0; k < w; k++) foreach (var (id, c) in cho) if (o + k >= c && o + k < c + Mon(id)["w"].I) return false; return true; }
        void VeXep()
        {
            b = B.Xep; var o = U.O(Ban(), "hai-to"); var a = U.O(o, "to-lon to-nua"); U.L(a, "tua lora", Chu["box"]["title"].S); U.L(a, "nho serif", H["dan"].S); var k = U.O(a, "hang boc");
            foreach (var m in D["BOX_ITEMS"]) { if (cho.ContainsKey(m["id"].S)) continue; var id = m["id"].S; var e = U.O(k, "mon" + (sang && m["evidence"].B ? " ghep-sang" : "")); U.Anh(e, "mon-anh", g.Anh("hoat-dong/" + id)); U.L(e, "nho giua-chu", m["label"].S + (m["w"].I == 2 ? " · 2\u00a0ô" : "")); e.RegisterCallback<ClickEvent>(_ => Cat(id)); e.RegisterCallback<PointerEnterEvent>(_ => { if (loi != null) loi.text = H["mon"][id].S; }); }
            var h = U.O(o, "hop"); int dung = cho.Keys.Sum(id => Mon(id)["w"].I); U.L(h, "tua lora sang", $"Hộp chống nước · {dung}/{Cot * Hang} ô"); U.L(h, "b hop-dem" + (Giay >= 4 ? " du" : ""), string.Format(H["dem"].S, Giay)); var l = U.O(h, "hop-luoi");
            for (int i = 0; i < Cot * Hang; i++) { var e = U.O(l, "hop-o"); e.style.left = Length.Percent(100f / Cot * (i % Cot)); e.style.top = Length.Percent(100f / Hang * (i / Cot)); e.style.width = Length.Percent(100f / Cot); e.style.height = Length.Percent(100f / Hang); }
            foreach (var (id, c) in cho) { var m = Mon(id); var e = U.O(l, "hop-mon"); e.style.left = Length.Percent(100f / Cot * (c % Cot) + 1); e.style.top = Length.Percent(100f / Hang * (c / Cot) + 2); e.style.width = Length.Percent(100f / Cot * m["w"].I - 2); e.style.height = Length.Percent(100f / Hang - 4); U.Anh(e, "mon-anh", g.Anh("hoat-dong/" + id)); U.L(e, "nho giua-chu", m["label"].S); e.RegisterCallback<ClickEvent>(_ => { Sfx("click"); cho.Remove(id); daNhac = false; VeXep(); }); }
            loi = U.L(h, "serif sang hop-loi", ""); U.Nut(h, "nut giua-nut", "Đóng nắp hộp", DongNap).SetEnabled(cho.Count > 0);
        }
        /// <summary>Bấm một món là tự vào ô trống; món hai ô mà hết chỗ liền nhau thì dồn các món kia lại</summary>
        void Cat(string id)
        {
            int w = Mon(id)["w"].I; if (cho.Keys.Sum(x => Mon(x)["w"].I) + w > Cot * Hang) { Sfx("miss"); g.Bao(H["het"].S); return; }
            if (!Dat(id, w)) { var cu = cho.Keys.Append(id).OrderByDescending(x => Mon(x)["w"].I).ToList(); var luu = new Dictionary<string, int>(cho); cho.Clear(); if (!cu.All(x => Dat(x, Mon(x)["w"].I))) { cho.Clear(); foreach (var (x, c) in luu) cho[x] = c; Sfx("miss"); g.Bao(H["het"].S); return; } }
            Sfx("paper"); VeXep(); loi.text = H["mon"][id].S;
        }
        bool Dat(string id, int w) { for (int n = 0; n < Cot * Hang; n++) if (Trong(n, w)) { cho[id] = n; return true; } return false; }
        void DongNap() { if (Giay < 4 && !daNhac) { daNhac = true; Sfx("miss"); Sai($"box:missing:{Giay}"); loi.text = H["thieu"].S; U.Rung(loi); return; } Sfx("thud"); b = B.Sua; Lop.Clear(); g.DoiCanh(San.TramBao, "ngayTram", null, MoSua); }

        // ---------- 1946: sửa bốn chỗ hỏng ----------
        void MoSua()
        {
            Buoc = S["buoc"].S; MoTram(); tram["CotSong"].rotation = Quaternion.Euler(21, 0, 26); tram["DayDien"].gameObject.SetActive(false); tram["PhongVuBieu"].rotation = Quaternion.Euler(0, 0, 38); tram["ChongChong"].rotation = Quaternion.Euler(28, 40, 24); tram["ChenGio"].rotation = Quaternion.Euler(-30, 0, 34); ThemNguoi(new(-2, 2.1f, -1.2f), 200); VaoCan(new(-4, 3, -7), 46, 1.04f, 9, 110); VeViecSua(); Hen(1.6f, () => Noi(ND.CacCau(S["mo"]), () => { ranh = true; XepCho(); }));
        }
        void VeViecSua() => Viec = S["cho"].Select(x => (string.Format(S["nhan"].S, x["ten"].S), daSua.Contains(x["id"].S))).ToList();
        void XepCho() => sk.XepDiem(S["cho"].Where(x => !daSua.Contains(x["id"].S)).Select(x => { var c = x; return new Diem { id = c["id"].S, nhan = string.Format(S["nhan"].S, c["ten"].S), cho = new(c["cho"][0].F, c["cho"][1].F, c["cho"][2].F), cao = c["cao"].F, r = c["r"].F, chinh = sang, lam = () => Sua(c) }; }));
        void Sua(J c)
        {
            if (!ranh) return; ranh = false; sk.XepDiem(Array.Empty<Diem>()); Nhin(c["nhin"]); moNha = c["id"].S == "khi-ap"; Hen(1.1f, () => { dangSua = c["id"].S; suaLuc = Time.time; Sfx("gear"); if (dangSua == "day-dien") tram["DayDien"].gameObject.SetActive(true); });
            Hen(2.1f, () => { Sfx("ok"); var l = U.L(Lop, "bao-nhan lora", c["noi"].S); U.Vao(l, "duoi"); }); Hen(5, () => { Lop.Clear(); moNha = false; daSua.Add(c["id"].S); dangSua = null; VeViecSua(); VeNha(); if (daSua.Count < S["cho"].Count) { ranh = true; XepCho(); return; } Sfx("radio"); g.Bao(S["xong"].S); Hen(2.6f, () => { b = B.TinDon; g.DoiCanh(San.Ban, "ch2", "tram", TinDon); }); });
        }
        public override void Ve(float dt)
        {
            if (b != B.Sua || !tram) return; VeNhaMo(dt); bool Xong1(string x) => daSua.Contains(x) || dangSua == x; void Ve1(string id, string ten, Quaternion hong) { if (!Xong1(id)) return; float u = daSua.Contains(id) ? 1 : Mathf.Clamp01((Time.time - suaLuc) / .9f); float e = 1 - Mathf.Pow(1 - u, 3); tram[ten].rotation = Quaternion.SlerpUnclamped(hong, Quaternion.identity, e + .12f * Mathf.Sin(u * Mathf.PI)); }
            Ve1("ang-ten", "CotSong", Quaternion.Euler(21, 0, 26)); Ve1("khi-ap", "PhongVuBieu", Quaternion.Euler(0, 0, 38)); if (Xong1("cot-gio")) { tram["ChongChong"].rotation = Quaternion.Euler(0, 40 + 8 * Mathf.Sin(Time.time * 1.7f), 0); tram["ChenGio"].rotation = Quaternion.Euler(0, -Time.time * 170, 0); }
            if (nguoi) { rig.Set("Spine", .03f * Mathf.Sin(Time.time * 1.7f)); rig.Set("Head", .04f * Mathf.Sin(Time.time * 1.3f)); }
        }
        public override void Roi() { if (tram) base.Roi(); }

        // ---------- 1951: bốn tin đồn ----------
        void TinDon()
        {
            Buoc = S["buocTin"].S; var o = U.O(Ban(), "to-lon to-dap"); U.L(o, "nho serif", D["RUMOR_FRAME"].S); var giay = cho.Keys.Select(Mon).Where(m => m["evidence"].B).ToList();
            var vong = D["RUMORS"].Select(r => { var the = giay.Select(m => new TheDap { id = m["id"].S, nhan = m["label"].S, chu = H["mon"][m["id"].S].S, dung = m["id"].S == r["evidence"].S, vi = Chu["box"]["why"].S }).ToList(); if (the.All(t => !t.dung)) the.Add(new TheDap { id = "weak", nhan = "Không có giấy tờ", chu = D["WEAK_REPLY"]["label"].S, yeu = true, vi = D["WEAK_REPLY"]["why"].S }); return new VongDap { luanDieu = r["claim"].S, traLoi = r["reply"].S, the = the }; }).ToList();
            dap = new DoiDap(this, o, vong, Chu["box"]["speaker"].S, 0, (r, t) => td.Ghi("debate_answer", id, $"{{\"round\":{r + 1},\"cardChosen\":{J.Viet(t.id)},\"correct\":{(t.dung ? "true" : "false")}}}"), (r, t) => Sai($"rumor:{D["RUMORS"][r]["id"].S}:{t.id}"), _ => { }, () => Noi("rumorsDone", () => Xong())) { Sang = sang }; dap.BatDau();
        }
        public override void DoiGoiY(int muc) { bool s = muc == 2 || nhoGiup; bool doi = s != sang; sang = s; if (dap != null) dap.Sang = s; else if (doi && b == B.Xep) VeXep(); else if (doi && b == B.Sua && ranh) XepCho(); }
        public override bool DungGoiY => b == B.Sua && !ranh; public override bool GiupDuoc => b != B.Sua; public override void Giup() { nhoGiup = true; DoiGoiY(2); }
        public void Bot() { if (b == B.TinDon) { dap?.ChonDung(); return; } if (b == B.Sua) { if (ranh) Sua(S["cho"].First(x => !daSua.Contains(x["id"].S))); return; } foreach (var m in D["BOX_ITEMS"].Where(m => m["evidence"].B && !cho.ContainsKey(m["id"].S))) { Cat(m["id"].S); return; } DongNap(); }
    }

    /// <summary>Cuối chương 2: phim bàn giao</summary>
    public class BanGiao : HoatDong { PhuDe p; public override bool DungGoiY => true; public override void Vao() => p = new PhuDe(this, Nhom("ch2", "HANDOVER_CAPTIONS").Select(x => x.S).ToList(), 3.6f, null, Chu["handover"]["seal"].S, () => Noi("handoverDone", () => Xong())); public override void Khung(float dt) => p.Khung(dt); public void Bot() => p.Bot(); }
}
