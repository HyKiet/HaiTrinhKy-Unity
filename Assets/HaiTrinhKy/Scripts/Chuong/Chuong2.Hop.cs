using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace HTK
{
    /// <summary>2C: đi quanh nhà trạm nhặt đồ cất vào hộp chống nước (1939), sửa trạm sau chiến tranh (1946), bác bỏ bốn tin đồn bằng giấy tờ mang theo (1951)</summary>
    public partial class HopHoSo : CanhDao
    {
        static J D => ND.G["ch2"]; static J H => T["hop"]; static J S => T["sua"]; enum B { Xep, Dong, Sua, TinDon } B b; readonly Dictionary<string, int> cho = new(); readonly Dictionary<string, Transform> vat = new(); DoiDap dap; bool sang, daNhac, ranh; Transform hop; HopKin kin; VisualElement khung; readonly HashSet<string> daSua = new(); float suaLuc = -9; string dangSua;
        static readonly Dictionary<string, string> Mau3D = new() { ["chau-ban"] = "MonChauBan", ["nghi-dinh"] = "MonNghiDinh", ["so-truc"] = "MonSoTruc", ["toan-do"] = "MonToanDo", ["den-bao"] = "MonDenBao", ["ao-mua"] = "MonAoMua", ["am-tra"] = "MonAmTra" };
        static readonly Quaternion CotNga = Quaternion.Euler(21, 0, 26), ApNga = Quaternion.Euler(0, 0, 38);
        int Cot => D["BOX_COLS"].I; int Hang => D["BOX_ROWS"].I; public override San San => b == B.TinDon ? San.Ban : San.TramBao; public override string Khi => "ngayTram"; public override (string, string, string)? TroiSaBan => ("ch2nang", "ch2nang", null); public override string PhimNho => b == B.TinDon ? null : base.PhimNho;
        static J Mon(string id) => D["BOX_ITEMS"].First(x => x["id"].S == id); int Giay => cho.Keys.Count(x => Mon(x)["evidence"].B); int Dung => cho.Keys.Sum(x => Mon(x)["w"].I);

        // ---------- 1939: xếp hộp ----------
        public override void Vao()
        {
            MoTram(true); dao.DoiTroi("hoangHon", 0); dao.phuongGio = 210; GameObject Dat(string ten, float x, float z, float quay, float to) { var o = Object.Instantiate(sk.doDao.First(d => d.name == ten), sk.Tam); foreach (var c in o.GetComponentsInChildren<Collider>()) Object.Destroy(c); var v = Web.T3(x, 0, z); v.y = dao.DoCao(v); o.transform.SetPositionAndRotation(v, Quaternion.Euler(0, quay, 0)); o.transform.localScale = Vector3.one * to; return o; }
            foreach (var m in D["BOX_ITEMS"]) { var c = H["cho"][m["id"].S]; vat[m["id"].S] = Dat(Mau3D[m["id"].S], c[0].F, c[1].F, c[2].F, 1.35f).transform; } var h = H["hop"]; hop = Dat("HopChongNuoc", h[0].F, h[1].F, h[2].F, 1).transform; Transform Roi1(string ten) => Dat(ten, h[0].F, h[1].F, 0, 1).transform; kin = HopKin.Tao(sk, hop, Roi1("NapHop"), () => Roi1("KhoaHop")); foreach (var (id, t) in vat) kin.Them(id, t);
            dao.DatNguoi(-2.1f, 1.4f, 0); dao.DatBan(-.4f, .2f, 220); dao.Bay(Duong(8, 46, (new(34, 15, 34), new(-4, 4, -8)), (new(12, 8, 22), new(-3, 4, -6)), (new(2.5f, 4.4f, 6.4f), new(-1.6f, 3.6f, -.6f)))); Hen(1.5f, () => Noi(ND.LoiVao(def, false), () => Xem(.8f, () => { ranh = true; DiLai(true); Sfx("card"); VeHop(null); XepMon(); })));
        }
        void XepMon()
        {
            Buoc = Giay >= 4 ? H["dongHop"].S : string.Format(H["viec"].S, Giay); var ds = new List<Diem>(); foreach (var m in D["BOX_ITEMS"]) { var id = m["id"].S; if (cho.ContainsKey(id)) continue; bool chi = sang && m["evidence"].B; var v = Web.T3(kin.Nha(id)); ds.Add(new Diem { id = id, nhan = m["label"].S, cho = v, cao = 1.1f, r = .62f, gan = !chi, xa = chi, chinh = chi, lam = () => Cat(id), vien = VienSang.Vat(vat[id]) }); }
            ds.Add(new Diem { id = "hop", nhan = H[cho.Count == 0 ? "ten" : "nhat"].S, cho = Web.T3(hop.position), cao = 1.3f, r = 1, gan = Giay < 4 && cho.Count > 0, xa = Giay >= 4 || cho.Count == 0, chinh = Giay >= 4, lam = DongNap, vien = VienSang.Vat(hop) }); sk.XepDiem(ds);
        }
        /// <summary>Hộp thu nhỏ ở mép phải: thấy còn mấy ô, nhấp vào món thì lấy ra</summary>
        void VeHop(string loi)
        {
            khung?.RemoveFromHierarchy(); khung = U.O(Lop, "hop hop-dao"); U.L(khung, "b sang", string.Format(H["tua"].S, Dung, Cot * Hang)); U.L(khung, "nho b hop-dem" + (Giay >= 4 ? " du" : ""), string.Format(H["dem"].S, Giay)); var l = U.O(khung, "hop-luoi");
            VisualElement O(string lop, int c, int w, float le) { var e = U.O(l, lop); e.style.left = Length.Percent(100f / Cot * (c % Cot) + le); e.style.top = Length.Percent(100f / Hang * (c / Cot) + le * 1.6f); e.style.width = Length.Percent(100f / Cot * w - le * 2); e.style.height = Length.Percent(100f / Hang - le * 3.2f); return e; }
            for (int i = 0; i < Cot * Hang; i++) O("hop-o", i, 1, 0); foreach (var (id, c) in cho) { var k = id; var e = O("hop-mon", c, Mon(id)["w"].I, 1.2f); U.Anh(e, "mon-anh", g.Anh("hoat-dong/" + id)); e.RegisterCallback<ClickEvent>(_ => Bo(k)); }
            U.L(khung, "nho sang hop-loi", loi ?? (cho.Count == 0 ? H["dan"].S : H["bo"].S));
        }
        void Bo(string id) { if (b != B.Xep || !ranh) return; Sfx("click"); cho.Remove(id); XepLong(); daNhac = false; VeHop(null); XepMon(); }
        bool Trong(int o, int w) { if (o % Cot + w > Cot) return false; for (int k = 0; k < w; k++) foreach (var (id, c) in cho) if (o + k >= c && o + k < c + Mon(id)["w"].I) return false; return true; }
        /// <summary>Nhặt một món là tự vào ô trống; món hai ô mà hết chỗ liền nhau thì dồn các món kia lại</summary>
        void Cat(string id)
        {
            if (b != B.Xep || !ranh || cho.ContainsKey(id)) return; int w = Mon(id)["w"].I; if (Dung + w > Cot * Hang) { HetCho(); return; }
            if (!DatO(id, w)) { var cu = cho.Keys.Append(id).OrderByDescending(x => Mon(x)["w"].I).ToList(); var luu = new Dictionary<string, int>(cho); cho.Clear(); if (!cu.All(x => DatO(x, Mon(x)["w"].I))) { cho.Clear(); foreach (var (x, c) in luu) cho[x] = c; HetCho(); return; } }
            Sfx("paper"); XepLong(); VeHop(H["mon"][id].S); XepMon();
        }
        /// <summary>Đồ trong lòng hộp nằm theo đúng ô đang vẽ ở mép phải</summary>
        void XepLong() => kin.Xep(cho, x => Mon(x)["w"].I, Cot, Hang);
        void HetCho() { Sfx("miss"); VeHop(H["het"].S); U.Rung(khung); }
        bool DatO(string id, int w) { for (int n = 0; n < Cot * Hang; n++) if (Trong(n, w)) { cho[id] = n; return true; } return false; }
        void DongNap()
        {
            if (b != B.Xep || !ranh) return; if (cho.Count == 0) { Sfx("miss"); VeHop(H["rong"].S); return; } if (Giay < 4 && !daNhac) { daNhac = true; Sfx("miss"); Sai($"box:missing:{Giay}"); VeHop(H["thieu"].S); U.Rung(khung); return; }
            b = B.Dong; ranh = false; sk.XepDiem(Array.Empty<Diem>()); Lop.Clear(); khung = null; phim = ""; g.HoaCanh(QuayDong, () => { }, .8f);
        }
        /// <summary>Đoạn phim đóng hộp: Thực tập sinh khép nắp, khóa gài, mép nắp sáng lên một vòng, rồi hai người nắm quai nhấc hộp đi</summary>
        void QuayDong()
        {
            moNha = true; var c = Web.T3(hop.position); const float Dung = 1.02f; dao.DatNguoi(c.x + Dung, c.z, 270); dao.DatBan(c.x - Dung, c.z, 90); kin.Dong();
            dao.Bay(Duong(HopKin.Het, 38, (c + new Vector3(1.1f, 2.5f, 3.9f), c + new Vector3(.05f, .86f, 0)), (c + new Vector3(.6f, 1.8f, 3.3f), c + new Vector3(0, .74f, .1f)), (c + new Vector3(-.4f, 1.45f, 2.7f), c + new Vector3(0, .58f, .1f)), (c + new Vector3(-1.5f, 2.0f, 3.9f), c + new Vector3(0, 1.0f, 0))));
            Xem(HopKin.Het, () => { dao.nguoi.rig.dang.Lam(DangLam.Kieu.Khong); dao.ban.dang.Lam(DangLam.Kieu.Khong); Noi("dongHop", () => g.DoiCanh(San.TramBao, "ngayTram", null, MoSua)); });
        }
        /// <summary>Tay đẩy nắp, rồi cúi nắm quai và nhấc lên</summary>
        void DangDong(Rig r)
        {
            float t = kin.GiayDong, w = Mathf.Clamp01(t / .4f) * Mathf.Clamp01((HopKin.LucSap + HopKin.DaiSap + .35f - t) / .3f); if (w > 0) { var sau = dao.nguoi.transform; int ben = Vector3.Dot(sau.position - hop.position, hop.right) > 0 ? 1 : -1; r.Pha("Spine", w, .16f); foreach (var tay in new[] { "R", "L" }) r.Voi(tay, kin.MepNap(ben) + sau.right * (tay == "R" ? .09f : -.09f), Vector3.down + sau.right * (tay == "R" ? .7f : -.7f), w); }
        }
        void NguoiDong()
        {
            float t = kin.GiayDong; if (t < HopKin.LucCui) return; float nhip = t < HopKin.LucNhac ? 1 : 0; dao.nguoi.rig.dang.Lam(DangLam.Kieu.Xep, nhip); dao.ban.dang.Lam(DangLam.Kieu.Xep, nhip);
        }

        // ---------- 1946: sửa bốn chỗ hỏng ----------
        void MoSua()
        {
            b = B.Sua; hop = null; kin = null; Buoc = S["buoc"].S; MoTram(true); dao.DoiTroi("suong", 0); dao.phuongGio = 210; tram["CotSong"].rotation = CotNga; tram["DayDien"].gameObject.SetActive(false); tram["PhongVuBieu"].rotation = ApNga; tram["ChongChong"].rotation = Quaternion.Euler(28, 40, 24); tram["ChenGio"].rotation = Quaternion.Euler(-30, 0, 34);
            dao.DatNguoi(-4.4f, 3.2f, 320); dao.DatBan(-6, 1.9f, 130); dao.Bay(Duong(7, 46, (new(-30, 11, 14), new(-12, 6, -10)), (new(-14, 7, 15), new(-9, 5, -8)), (new(-2.2f, 4.2f, 8.2f), new(-5.4f, 3.4f, 1)))); VeViecSua(); Hen(1.5f, () => Noi(ND.CacCau(S["mo"]), () => Xem(.6f, () => { ranh = true; DiLai(true); XepCho(); })));
        }
        void VeViecSua() => Viec = S["cho"].Select(x => (string.Format(S["nhan"].S, x["ten"].S), daSua.Contains(x["id"].S))).ToList();
        void XepCho() => sk.XepDiem(S["cho"].Where(x => !daSua.Contains(x["id"].S)).Select(x => { var c = x; var v = Web.T3(c["cho"][0].F, 0, c["cho"][2].F); return new Diem { id = c["id"].S, nhan = string.Format(S["nhan"].S, c["ten"].S), cho = new(c["cho"][0].F, dao.DoCao(v), c["cho"][2].F), cao = c["cao"].F, r = c["r"].F, chinh = sang, xa = true, lam = () => Sua(c), vien = VienSang.Vat(tram[c["vat"].S], c["vat"].S == "ChenGio" ? tram["ChongChong"] : null) }; }));
        void Sua(J c)
        {
            if (!ranh || b != B.Sua) return; ranh = false; sk.XepDiem(Array.Empty<Diem>()); phim = ""; moNha = c["id"].S == "khi-ap"; var n = c["nhin"]; var toi = new Vector3(n[0].F, n[1].F, n[2].F); float xa = n[3].F * .62f;
            // Người chơi đứng ngay chỗ hỏng mà làm: máy quay ở sau vai, rồi lùi ra cho thấy cả trạm khi vật đã sửa xong
            float cx = c["cho"][0].F, cz = c["cho"][2].F; dao.DatNguoi(cx, cz, moNha ? 345 : Mathf.Atan2(toi.x - cx, cz - toi.z) * Mathf.Rad2Deg); var ng = new Vector3(cx, dao.DoCao(Web.T3(cx, 0, cz)), cz); var h = new Vector3(toi.x - cx, 0, toi.z - cz).normalized; var ben = new Vector3(-h.z, 0, h.x);
            if (moNha) dao.Phim(toi + new Vector3(1.2f, 2.4f, 5), toi + new Vector3(0, .5f, -2), 44, 3); else dao.Bay(Duong(4.6f, 46, (ng - h * 3.4f + ben * 2.2f + Vector3.up * 2.5f, ng + h * 1.5f + Vector3.up * 2.2f), (ng - h * 4.2f + ben * 2.8f + Vector3.up * 2.4f, ng + h * 2 + Vector3.up * 2.9f), (toi + new Vector3(.55f, .3f, .78f) * xa, toi)));
            Hen(.3f, () => { dangSua = c["id"].S; suaLuc = Time.time + 1.3f; }); Hen(1.6f, () => { Sfx("gear"); if (dangSua == "day-dien") tram["DayDien"].gameObject.SetActive(true); }); Hen(2.4f, () => { Sfx("ok"); Nhan(c["noi"].S, 0); });
            Hen(5.4f, () => { Lop.Clear(); daSua.Add(c["id"].S); dangSua = null; VeViecSua(); if (daSua.Count < S["cho"].Count) { ranh = true; DiLai(); XepCho(); return; } PhatLai(); });
        }

        void PhatLai()
        {
            Viec = null;
            Buoc = S["xong"].S;
            moNha = false;
            dao.Phim(new(6, 9, 18), new(-8, 5, -8), 48, 1.4f);
            Sfx("radio");
            Hen(2.5f, () => Noi("suaXong", () =>
            {
                b = B.TinDon;
                Buoc = null;
                Sfx("paper");
                g.DoiCanh(San.Ban, "ch2", "tramNgay", MoHoSo);
            }));
        }

        void MoHoSo()
        {
            tram = null;
            sk.DatDen(Vector3.zero, Color.black, 0);
            // Chỉ kể về cuốn sổ nếu chính người chơi đã giữ nó.
            var loi = ND.Nhip("moHoSo");
            loi.AddRange(ND.Nhip(cho.ContainsKey("so-truc") ? "conSo" : "thieuSo"));
            loi.AddRange(ND.Nhip(Giay == 4 ? "duGiay" : "thieuGiay"));
            Hen(1.4f, () => Noi(loi, TinDon));
        }
        /// <summary>Đang cúi làm: hai tay đưa ra trước, gõ vặn</summary>
        void Dang(Rig r) { if (b == B.Dong && kin) { DangDong(r); return; } if (dangSua == null) return; float t = Time.time * 9; r.Set("UpperR", -1.1f + .16f * Mathf.Sin(t)); r.Set("ForeR", -.7f + .2f * Mathf.Cos(t)); r.Set("UpperL", -.95f); r.Set("ForeL", -.8f); r.Set("Spine", .22f); }
        public override void Ve(float dt)
        {
            if (b == B.TinDon) return; base.Ve(dt); if (!tram) return; dao.nguoi.rig.them = Dang; sk.DatDen(moNha ? new(-1.4f, 5.6f, -8.2f) : new(-2, 4.2f, -2.6f), Web.Mau("#ffd08a"), b == B.Sua ? 8 : moNha ? 26 : 7);
            if (b != B.Sua) { tram["ChenGio"].Rotate(Vector3.up, -140 * dt, Space.World); if (kin) { if (b == B.Dong && kin.GiayDong > 0) NguoiDong(); kin.Ve(dt, (dao.nguoi.rig.GiuaTay.y + dao.ban.GiuaTay.y) / 2); } return; }
            bool Xong1(string x) => daSua.Contains(x) || dangSua == x && Time.time >= suaLuc; void Ve1(string id, string ten, Quaternion hong) { if (!Xong1(id)) return; float u = daSua.Contains(id) ? 1 : Mathf.Clamp01((Time.time - suaLuc) / .9f); float e = 1 - Mathf.Pow(1 - u, 3); tram[ten].rotation = Quaternion.SlerpUnclamped(hong, Quaternion.identity, e + .12f * Mathf.Sin(u * Mathf.PI)); }
            Ve1("ang-ten", "CotSong", CotNga); Ve1("khi-ap", "PhongVuBieu", ApNga); if (Xong1("cot-gio")) { tram["ChongChong"].rotation = Quaternion.LookRotation(DaoTram.HuongLa(dao.phuongGio + 8 * Mathf.Sin(Time.time * 1.7f))); tram["ChenGio"].rotation = Quaternion.Euler(0, -Time.time * 170, 0); }
        }

        // ---------- 1951: bốn tin đồn ----------
        /// <summary>Báo trước và sau bốn tin đồn rằng đây là dữ liệu giả lập, để không ai chụp màn hình rồi nhớ nhầm thành chuyện thật (góp ý C2.10)</summary>
        void BaoGiaLap(bool truoc, Action sau)
        {
            var g0 = ND.G["giaLap"]; var o = U.O(Lop.Q(className: "to-dap"), "gia-lap"); U.Vao(o, "truoc"); U.L(o, "trien trien-gia-to b", g0["dau"].S); U.L(o, "tua lora giua-chu", g0[truoc ? "tuaTruoc" : "tuaSau"].S); U.L(o, "lora giua-chu gia-lap-chu", g0["chu"].S); giaLap = () => { giaLap = null; Sfx("click"); o.RemoveFromHierarchy(); sau(); }; U.Nut(o, "nut giua-nut", g0[truoc ? "vao" : "ra"].S, () => giaLap?.Invoke());
        }
        Action giaLap;
        void TinDon()
        {
            tram = null; Buoc = S["buocTin"].S; var o = U.O(Ban(), "to-lon to-dap"); U.L(o, "nho serif", S["phien"].S); var giay = cho.Keys.Select(Mon).Where(m => m["evidence"].B).ToList(); int r0 = 0;
            // Mỗi tin đồn chỉ đưa ra ba tờ (có tờ đúng) để đọc kịp
            var vong = D["RUMORS"].Select(r => { int k = r0++; var ds = giay.Count <= 3 ? giay : giay.Where(m => m["id"].S != giay.Where(x => x["id"].S != r["evidence"].S).ElementAt(k % (giay.Count - 1))["id"].S).ToList(); var the = ds.Select(m => new TheDap { id = m["id"].S, nhan = m["label"].S, chu = H["mon"][m["id"].S].S, dung = m["id"].S == r["evidence"].S, vi = Chu["box"]["why"].S }).ToList(); if (the.All(t => !t.dung)) the.Add(new TheDap { id = "weak", nhan = "Không có giấy tờ", chu = D["WEAK_REPLY"]["label"].S, yeu = true, vi = D["WEAK_REPLY"]["why"].S }); return new VongDap { luanDieu = r["claim"].S, traLoi = r["reply"].S, the = the }; }).ToList();
            dap = new DoiDap(this, o, vong, Chu["box"]["speaker"].S, 0, (r, t) => td.Ghi("debate_answer", id, $"{{\"round\":{r + 1},\"cardChosen\":{J.Viet(t.id)},\"correct\":{(t.dung ? "true" : "false")}}}"), (r, t) => Sai($"rumor:{D["RUMORS"][r]["id"].S}:{t.id}"), _ => { }, () => { o.Clear(); BaoGiaLap(false, () => { Lop.Clear(); Noi(Giay == 4 ? "rumorsDone" : "rumorsMissing", () => Xong()); }); }) { Sang = sang, DauGia = ND.G["giaLap"]["dau"].S }; BaoGiaLap(true, dap.BatDau);
        }
        public override void DoiGoiY(int muc) { bool s = muc == 2 || nhoGiup, doi = s != sang; sang = s; if (dap != null) dap.Sang = s; else if (doi && ranh) { if (b == B.Xep) XepMon(); else if (b == B.Sua) XepCho(); } }
        public override bool DungGoiY => b != B.TinDon && !ranh; public override bool GiupDuoc => b is B.TinDon || b == B.Xep && ranh; public override void Giup() { nhoGiup = true; DoiGoiY(2); }
        public void Bot()
        {
            if (DangXem) { PhimCach(); return; } if (b == B.TinDon) { if (giaLap != null) giaLap(); else dap?.ChonDung(); return; } if (!ranh) return; if (b == B.Sua) { Sua(S["cho"].First(x => !daSua.Contains(x["id"].S))); return; }
            foreach (var m in D["BOX_ITEMS"].Where(m => m["evidence"].B && !cho.ContainsKey(m["id"].S))) { Cat(m["id"].S); return; } DongNap();
        }
    }
}
