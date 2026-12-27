using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>
    /// 2B: đêm bão, hai đợt gió (số đợt theo dữ liệu tram.bao.vong). Mỗi đợt người chơi đội gió ra vườn đọc máy đo, xoay người quay lưng về phía gió để tay trái chỉ tâm bão,
    /// rồi báo tin cho một con tàu bằng một việc khác nhau: gõ mã, giữ dây néo ăng-ten (còn kiểu "quay" máy phát, nay không dùng). Không tính giờ, không thua.
    /// </summary>
    public partial class DemBao : CanhDao
    {
        static readonly (Vector2 dau, Vector2[] duong)[] Hinh3 = { (new(-85, -92), new Vector2[] { new(-124, -35), new(-122, 24), new(-78, 64) }), (new(-138, -40), new Vector2[] { new(-128, 18), new(-98, 48) }), (new(-96, -64), new Vector2[] { new(-127, -12), new(-116, 40), new(-58, 80) }) };
        enum P { Phim, RaVuon, DoGio, Xoay, TamBao, ToiViec, Lam } P p; static J D => T["bao"]; static J Vong(int k) => D["vong"][k]; static J Viec1(int k) => D["viec"][k]; static string Huong(string ma) => D["huong"][ma].S;
        public override string Khi => "baoDao"; public override (string, string, string)? TroiSaBan => ("ch2nang", "ch2", T["troi"]["keo"].S); public override bool DungGoiY => p is P.Phim or P.RaVuon or P.ToiViec; public override J GoiY => D[p == P.DoGio ? "goiDo" : p == P.Lam ? "goiLam" : "goiTam"]; public const int SoGo = 3;
        int i, go; bool sang, giu, capXong, huongXong, matDien; float phuong, dienMay = .5f, tayDan, xoayTay, dungLuc, damLuc = -9; VisualElement b; Label chuMa, tieng, dan; readonly List<(string ma, bool cap, Button n)> nut = new(); BanDoBao banDo; KimDien kim; KimNhip nhip; GiuDay day;
        Transform banhDa, chen, chong; Vector3 nha, gocMay, gocCot; Quaternion gocCotQ; readonly List<Tau> tau = new(); readonly HashSet<int> daBao = new(); readonly List<MeshRenderer> cuaSo = new(); readonly List<(Transform t, float goc)> tia = new(); SongTin songTin;
        /// <summary>Tâm bão theo quy tắc quay lưng về phía gió: lùi một phần tư vòng bên tay trái, tức phương gió cộng 90 độ</summary>
        public static string TamBao(string gio) => Phuong8[(Array.IndexOf(Phuong8, gio) + 2) % 8]; public static readonly string[] Phuong8 = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" }; static float Do(string ma) => Array.IndexOf(Phuong8, ma) * 45; static string Doi(string ma) => Phuong8[(Array.IndexOf(Phuong8, ma) + 4) % 8];
        /// <summary>Bốn hướng để chọn tâm bão: tay trái (đúng), tay phải, phía gió thổi tới, phía gió thổi đi</summary>
        public static string[] BonHuong(string gio) => new[] { TamBao(gio), Doi(TamBao(gio)), gio, Doi(gio) };
        /// <summary>Chọn sai vì lẽ gì, để giải thích đúng chỗ nhầm: "gio" (nơi gió thổi tới), "xuoi" (nơi gió thổi đi), "phai" (bên tay phải); đúng thì null</summary>
        public static string LeSai(string gio, string chon) => chon == TamBao(gio) ? null : chon == gio ? "gio" : chon == Doi(gio) ? "xuoi" : "phai";
        /// <summary>Việc của đợt này là giữ dây néo cột ăng-ten</summary>
        bool ViecDay => i < D["viec"].Count && Viec1(i)["kieu"].S == "day"; public override string KhoaBuoc => $"{i}{p}";
        static string Ma(J v) => $"{v["ma"].S}-{v["gio"].S}-{TamBao(v["gio"].S)}";

        void KhoiTaoTram()
        {
            MoTram(true); nha = Cho(tram["Tram"]); banhDa = tram["BanhDa"]; chen = tram["ChenGio"]; chong = tram["ChongChong"]; gocMay = tram["MayPhat"].position; gocCot = tram["CotSong"].position; gocCotQ = tram["CotSong"].rotation; phuong = Do(Vong(0)["gio"].S); dao.phuongGio = phuong; DungTauVaDen();
            dao.nguoi.rig.them = Dang; dao.DatNguoi(-2.6f, -10.2f, 30); dao.DatBan(.4f, -11.6f, 210); phim = "";
        }
        public override void Vao()
        {
            KhoiTaoTram();
            // Từ ngoài khơi lao vào giữa cơn giông, qua cửa sổ sáng đèn rồi tới căn phòng
            dao.Bay(Duong(8, 46, (new(-70, 12, 62), new(-8, 6, -8)), (new(-34, 9, 30), new(-6, 5, -8)), (new(-9, 5.6f, 7), new(-2, 4, -8)))); Hen(1.4f, () => Noi(ND.LoiVao(def, false), () => Xem(1.2f, VaoVong)));
        }
        void DungTauVaDen()
        {
            DungTau();
            songTin = SongTin.Tao(sk, sk.Tam, tram["CotSong"]);
            foreach (var x in new[] { 0f, 180 }) { var t = HTK.Hinh.Tao("TiaDen", HTK.Hinh.Non(.02f, 18), sk.vatMo, Web.Mau("#fff1b8", .005f), sk.Tam); t.material.SetFloat("_Dst", 1); t.transform.position = tram["HaiDang"].position + Vector3.up * 17.1f; t.transform.localScale = new(9, 140, 9); tia.Add((t.transform, x)); }
            foreach (var (x, z) in new[] { (-5.2f, 3.86f), (-2.7f, 3.86f), (2.7f, 3.86f), (5.2f, 3.86f), (-6.86f, -1.9f), (-6.86f, 1.9f), (6.86f, -1.9f), (6.86f, 1.9f) }) { var s = HTK.Hinh.Tao("CuaSo", HTK.Hinh.Hop, sk.vatSang, Color.black, sk.Tam); s.transform.position = Web.T3(nha + new Vector3(x, 2.13f, z)); s.transform.localScale = z > 3 ? new(1.1f, 1.54f, .02f) : new(.02f, 1.54f, 1.1f); cuaSo.Add(s); }
            DungGio();
        }
        static Vector3 ChoVuon => new(-14.1f, 2.42f, -2.2f);
        void VaoVong()
        {
            p = P.Phim; matDien = false; if (i > 0) { dao.DatNguoi(-3.4f, -4.3f, 100); dao.DatBan(-.9f, -4.7f, 280); } DiLai(true); Buoc = null;
            Noi(ND.CacCau(D["noi"][i]), () => { p = P.RaVuon; Buoc = D["viecDo"].S; Sfx("card"); sk.XepDiem(new[] { new Diem { id = "do", nhan = D["mayDo"].S, cho = ChoVuon, cao = 3, r = 1.2f, xa = true, lam = DocGio, vien = VienSang.Vat(new Bounds(new(15, 6.2f, -5), new(2.6f, 7, 2.2f)), tram["KhiTuong"], tram["ChenGio"], tram["ChongChong"]) } }); });
        }

        // ---------- 1. Đọc máy đo ----------
        void DauBang(int k)
        {
            Lop.Clear(); nut.Clear(); banDo = null; var v = Vong(i); b = U.O(Lop, "bang bang-phai bang-bao"); U.Vao(b,"ngang"); U.L(b, "b", $"{i + 1}/{D["vong"].Count} · {v["tau"].S}"); var h = U.O(b, "hang gian bao-buoc"); for (int n = 0; n < 3; n++) U.L(h, "bao-buoc-o nho b" + (n == k ? " dang" : n < k ? " roi" : ""), (n < k ? "✓ " : $"{n + 1}. ") + D["cacBuoc"][n].S);
        }
        void DocGio()
        {
            if (p != P.RaVuon) return;
            TatTamBao();
            p = P.DoGio; moNha = false; sk.XepDiem(Array.Empty<Diem>()); phim = ""; dao.DatNguoi(ChoVuon.x, ChoVuon.z, 330); dao.Phim(new(-16.4f, 3.85f, 3.4f), new(-13.4f, 6.05f, -5), 52, 3); Buoc = null; capXong = huongXong = false; DauBang(0); var v = Vong(i); U.L(b, "nho serif giua-chu", v["dau"].S);
            var h = U.O(b, "hang chia"); var a = U.O(h, "bao-o"); var dh = U.O(a, "bao-mat"); dh.generateVisualContent += c => VeDongHo(c.painter2D, dh.contentRect); for (int n = 0; n <= 12; n += 2) ChuMat(dh, n.ToString(), -135 + n * 22.5f, .33f); U.L(a, "nho b giua-chu", D["hoiCap"].S);
            var cap = D["cap"].ToList(); int dung = cap.FindIndex(x => x["ma"].S == v["ma"].S), kia = dung == 1 ? i % 2 * 2 : 1; foreach (var x in cap.Where((_, n) => n == dung || n == kia)) Chip(a, x["ma"].S, true, $"{x["chu"].S}  ·  <b>{x["ma"].S}</b>");
            var o = U.O(h, "bao-o"); var lb = U.O(o, "bao-mat"); lb.generateVisualContent += c => VeLaBan(c.painter2D, lb.contentRect, phuong); foreach (var (m, chu) in new[] { ("N", "B"), ("E", "Đ"), ("S", "N"), ("W", "T") }) ChuMat(lb, chu, Do(m), .41f); U.L(o, "nho b giua-chu", D["hoiHuong"].S); var gio = v["gio"].S; foreach (var m in new[] { gio, Doi(gio) }.OrderBy(m => (Do(m) + i * 180) % 360)) Chip(o, m, false, $"{Huong(m)}  ·  <b>{m}</b>");
            dh.schedule.Execute(() => { dh.MarkDirtyRepaint(); lb.MarkDirtyRepaint(); }).Every(50); Sang();
        }
        void Chip(VisualElement cha, string ma, bool cap, string chu) { Button n = null; n = U.Nut(cha, "nut nut-ma bao-chip", chu, () => ChonGio(ma, cap, n)); nut.Add((ma, cap, n)); }
        static void ChuMat(VisualElement o, string s, float goc, float r) { var l = U.L(o, "bao-chu nho b", s); l.pickingMode = PickingMode.Ignore; l.style.left = Length.Percent(50 + 100 * r * Mathf.Sin(goc * Mathf.Deg2Rad)); l.style.top = Length.Percent(50 - 100 * r * Mathf.Cos(goc * Mathf.Deg2Rad)); }
        void ChonGio(string ma, bool cap, Button n)
        {
            if (p != P.DoGio || (cap ? capXong : huongXong)) return; var v = Vong(i); if (ma != v[cap ? "ma" : "gio"].S) { Sfx("bad"); Sai($"storm:{(cap ? "wind" : "dir")}:{i + 1}:{ma}"); U.Rung(n); BaoSai(b, D[cap ? "saiCap" : "saiHuong"].S); return; }
            Sfx("ok"); n.AddToClassList("bao-dung"); if (cap) capXong = true; else huongXong = true; BaoSai(b, null); Sang(); if (capXong && huongXong) Hen(.7f, VaoXoay);
        }

        // ---------- 2. Quay lưng về phía gió ----------
        void VaoXoay()
        {
            if (p != P.DoGio) return; p = P.Xoay; phim = "daoXoay"; dungLuc = 0; Lop.Clear(); nut.Clear(); Buoc = D["viecTam"].S; float g0 = Do(Vong(i)["gio"].S); var c = Web.T3(dao.ChoNguoi); dao.nguoi.Quay(Quaternion.LookRotation(DaoTram.HuongLa(g0 + 18))); dao.Phim(c + new Vector3(1.6f, 6.2f, 6.4f), c + new Vector3(0, .9f, -.4f), 48, 3);
            b = U.O(Lop, "dao-lam"); dan = U.L(b, "dao-dan lora", D["xoay"].S); var h = U.O(b, "hang giua"); foreach (var (chu, d) in new[] { ("xoayTrai", -1f), ("xoayPhai", 1f) }) { var n = NutGiu(h, D[chu].S, co => xoayTay = co ? d : 0); n.style.marginRight = 14; }
        }
        void KhungXoay(float dt)
        {
            var k = Keyboard.current; float x = xoayTay; if (k != null) { if (k.aKey.isPressed || k.leftArrowKey.isPressed) x = -1; if (k.dKey.isPressed || k.rightArrowKey.isPressed) x = 1; } if (sang && x == 0) x = 1; float lech = Mathf.DeltaAngle(DaoTram.PhuongLa(dao.nguoi.transform.forward), Do(Vong(i)["gio"].S) + 180); bool duoc = Mathf.Abs(lech) < 32;
            if (duoc && x == 0 || Mathf.Abs(lech) < 8) dungLuc += dt; else dungLuc = 0; if (dungLuc < .35f) { dao.nguoi.Quay(dao.nguoi.transform.rotation * Quaternion.Euler(0, x * 135 * dt, 0)); return; }
            p = P.TamBao; xoayTay = 0; phim = ""; Sfx("ok"); var v = Vong(i); var gio = v["gio"].S; dao.nguoi.Quay(Quaternion.LookRotation(DaoTram.HuongLa(Do(gio) + 180))); Buoc = null; Hen(1, () => HoiTam(v, gio));
        }
        void HoiTam(J v, string gio)
        {
            DauBang(1); U.L(b, "nho serif giua-chu", D["duLung"].S); U.L(b, "b giua-chu", D["hoiTam"].S); banDo = new BanDoBao(b, Do(gio), D["vong"].Take(i).Select(x => Do(TamBao(x["gio"].S))).ToList()) { tay = sang };
            foreach (var ma in BonHuong(gio)) { var m = ma; Button n = null; n = U.Nut(banDo.o, "nut nut-ma bao-tam", Huong(m), () => ChonTam(m, n)); float g0 = Do(m) * Mathf.Deg2Rad; n.style.left = Length.Percent(50 + 37 * Mathf.Sin(g0)); n.style.top = Length.Percent(50 - 39 * Mathf.Cos(g0)); nut.Add((m, false, n)); } Sang();
        }
        void ChonTam(string ma, Button n)
        {
            if (p != P.TamBao || banDo == null || banDo.tam >= 0) return; var tam = TamBao(Vong(i)["gio"].S); if (ma != tam) { Sfx("bad"); Sai($"storm:center:{i + 1}:{ma}"); U.Rung(banDo.o); BaoSai(b, D["saiTam"][LeSai(Vong(i)["gio"].S, ma)].S); n.SetEnabled(false); banDo.tay = true; return; }
            Sfx("card"); banDo.tam = Do(ma); BaoSai(b, null); foreach (var x in nut) U.Hien(x.n, false);
            // Máy quay lia theo cánh tay ra khơi, nơi xoáy bão hiện lên
            var h = Web.T3(DaoTram.HuongLa(Do(tam))); var c = Web.T3(dao.ChoNguoi); Hen(1.1f, () => { Lop.Clear(); LiaTam(c,h); Sfx("thunder", .8f); sk.may.Rung(.05f, 1.2f); Xem(3, () => g.HoaCanh(ToiViec, () => { }, .65f)); });
        }

        // ---------- 3. Báo tin ----------
        void ToiViec()
        {
            var x = Viec1(i); var kieu = x["kieu"].S; p = P.Phim; if (kieu != "go") { matDien = kieu == "quay"; Sfx("thunder"); sk.may.Rung(.1f, .5f); } dao.DatBan(-1.6f, -11.2f, 180); if (kieu != "day") dao.DatNguoi(-14.6f, 1.1f, 62); else dao.DatNguoi(-14.6f, 1.1f, 320); DiLai(true);
            Noi(ND.CacCau(D["suCo"][i]), () => { p = P.ToiViec; Buoc = x["viec"].S; var c = x["cho"]; var v = Web.T3(c[0].F, 0, c[1].F); sk.XepDiem(new[] { new Diem { id = "viec", nhan = x["ten"].S, cho = new(c[0].F, dao.DoCao(v), c[1].F), cao = 2.4f, r = 1, xa = true, lam = Lam, vien = VienViec(x["kieu"].S) } }); });
        }
        /// <summary>Viền quanh cái máy phải tới: máy phát tin nằm chung lưới với căn nhà nên lấy phần trong hộp</summary>
        VienSang VienViec(string kieu) => kieu == "go" ? VienSang.Vat(new Bounds(new(-.7f, 3.9f, -12.9f), new(1.9f, 1.5f, 1.5f)), tram["Tram"]) : kieu == "quay" ? VienSang.Vat(tram["MayPhat"], tram["BanhDa"]) : VienSang.Vat(tram["CotSong"]);
        void Lam()
        {
            if (p != P.ToiViec) return; p = P.Lam; sk.XepDiem(Array.Empty<Diem>()); var x = Viec1(i); var v = Vong(i); var c = x["cho"]; dao.DatNguoi(c[0].F, c[1].F, c[2].F); Quay6(x["may"], true, 46); moNha = DaoTram.TrongNhaTai(dao.ChoNguoi); Buoc = null; giu = false; kim = null; nhip = null; day = null; go = 0;
            b = U.O(Lop, "dao-lam dao-lam-to"); U.L(b, "nho giua-chu", x["dan"].S); chuMa = U.L(b, "bao-ma lora", ""); VeMa(v, 0); tieng = null;
            switch (x["kieu"].S)
            {
                case "go": phim = "daoGo"; nhip = new KimNhip(b, td.thuTha ? .6f : .36f, td.thuTha ? 1.5f : 2.1f); U.Nut(b, "nut giua-nut", x["nut"].S, GoMa); break;
                case "quay": phim = "daoQuay"; kim = new KimDien(b, v["vung"].F, v["can"].F, 0) { tuQuay = td.thuTha || nhoGiup }; var row = U.O(b, "hang dieu-khien-may");
                    tieng = U.L(row, "nho b", "");
                    NutGiu(row, D["quay"].S, co => giu = co); break;
                default: phim = "daoDay"; day = new GiuDay { nhe = td.thuTha }; tieng = U.L(b, "dao-dan lora", ""); ruotDay = U.O(U.O(b, "thanh-khung"), "thanh-ruot bao-tien"); NutGiu(b, x["nut"].S, co => giu = co); break;
            }
        }
        VisualElement ruotDay; int kyTu;
        void VeMa(J v, float k) { var ma = Ma(v); int n = Mathf.Min(ma.Length, Mathf.FloorToInt(k * ma.Length + .001f)); if (n > kyTu) Sfx("radio", .35f); kyTu = n; chuMa.text = $"<color=#7fe0a8>{ma[..n]}</color><color=#d9cdb6>{ma[n..]}</color>"; }
        void GoMa()
        {
            if (nhip == null || p != P.Lam || Time.time - damLuc < .25f) return; damLuc = Time.time; if (!nhip.Trung && !nhoGiup) { Sfx("miss"); U.Rung(b); return; } go++; Sfx("ok", .6f); VeMa(Vong(i), (float)go / SoGo); if (go >= SoGo) { nhip = null; Hen(.5f, DaPhat); }
        }
        public override void PhimCach() { if (nhip != null) GoMa(); else base.PhimCach(); }
        /// <summary>Mã đã đi hết: sóng tỏa ra, con tàu nhận tin quay mũi vào chỗ trú</summary>
        void DaPhat()
        {
            if (p != P.Lam) return; var v = Vong(i); p = P.Phim; kim = null; day = null; nhip = null; matDien = false; Sfx("radio"); td.Ghi("storm_sent", id, $"{{\"bulletin\":{i + 1},\"code\":{J.Viet(Ma(v))}}}");
            int h = v["hinh"].I;
            var s = tau[h];
            s.chang = 0;
            songTin.DaToi = () =>
            {
                daBao.Add(h);
                Sfx("radio", .7f);
                Sfx("ok", .6f);
                Nhan(string.Format(D["nhan"].S, v["tau"].S), 0);
            };
            songTin.Phat(Ma(v), s.den);
            i++;
            Lop.Clear();
            phim = "";
            moNha = false;
            // Giữ đoạn lia từ trạm, sau đó tiến gần mạn tàu ở phía đảo.
            var ra=(new Vector3(s.cho.x,6,s.cho.y)-new Vector3(-20,0,0)).normalized;
            dao.Bay(t => {
                float gan=Mathf.SmoothStep(0,1,(t-1.75f)/2.85f);
                var tam=new Vector3(s.cho.x,3.2f,s.cho.y);
                var tu=Vector3.Lerp(new Vector3(-24,34,6)+ra*(t*3),tam+new Vector3(21,6,-11),gan);
                var toi=Vector3.Lerp(new(-13,14,-12),tam,Mathf.SmoothStep(0,1,(t-.39f)/1.81f));
                return (tu,toi,40);
            });
            Xem(6,SauPhat);
        }
        void SauPhat()
        {
            // Khi bấm Cách trước tín hiệu đáp, vẫn đưa tàu vào trú và dừng hiệu ứng.
            daBao.Add(Vong(i - 1)["hinh"].I);
            songTin.Tat();
            Lop.Clear(); if (i < D["vong"].Count) { g.HoaCanh(VaoVong, () => { }, .8f); return; }
            // Trời tạnh, rạng đông lên sau trạm
            dao.DoiTroi("rangDong", 5); dao.nguoi.rig.them = null; dao.Bay(Duong(12, 48, (new(-24, 8, 14), new(-6, 5, -8)), (new(4, 11, 24), new(-8, 5, -14)), (new(30, 16, 22), new(-14, 6, -14))), false); Hen(3.5f, () => Noi("stormDone", () => Xem(2, () => Xong())));
        }

        public override void Khung(float dt)
        {
            if (p == P.Xoay) { KhungXoay(dt); return; } if (p != P.Lam) return; bool g0 = giu || PhimGiu; var v = Vong(i); nhip?.Khung(dt); if (sang && nhip is { Trung: true } && nhoGiup) GoMa();
            if (kim != null) { kim.Khung(dt, g0); dienMay = kim.Dien; VeMa(v, kim.Xong); tieng.text = D["kim"][kim.Trung ? 0 : kim.Dien < kim.Tam ? 1 : 2].S;
                tieng.EnableInClassList("xanh",kim.Trung); if (kim.Xong >= 1) DaPhat(); }
            else if (day != null)
            {
                int cu = day.Dot; bool giat = day.DangGiat; day.Khung(dt, g0 || nhoGiup); if (day.DangGiat && !giat) { Sfx("rise"); sk.may.Rung(.06f, 1.8f); } if (day.Dot > cu) Sfx("ok", .7f); VeMa(v, (float)day.Dot / GiuDay.Can); tieng.text = Viec1(i)[day.DangGiat ? "toi" : "nghi"].S; tieng.EnableInClassList("dao-gap", day.DangGiat); ruotDay.style.width = Length.Percent(100 * (day.Dot + day.Phan) / GiuDay.Can); if (day.Xong) DaPhat();
            }
        }
        void Sang()
        {
            var v = Vong(Mathf.Min(i, D["vong"].Count - 1)); foreach (var (ma, cap, n) in nut) n.EnableInClassList("ghep-sang", sang && (p == P.DoGio ? cap ? !capXong && ma == v["ma"].S : !huongXong && ma == v["gio"].S : ma == TamBao(v["gio"].S)));
        }

        // ---------- Cảnh vật ----------
        public override void Ve(float dt)
        {
            base.Ve(dt); if (!tram || !chen) return; float t = Time.time; var v = Vong(Mathf.Min(i, D["vong"].Count - 1)); float cap = v["cap"].F; phuong = Mathf.LerpAngle(phuong, Do(v["gio"].S), 1 - Mathf.Exp(-1.5f * dt)); dao.phuongGio = phuong; bool bao = dao.DangTroi == "bao"; dao.Giat(!bao ? 0 : i * .24f + (day is { DangGiat: true } ? .9f : .22f * Mathf.Max(0, Mathf.Sin(t * .7f) * Mathf.Sin(t * .23f + 1))));
            float giat = Mathf.PerlinNoise(t * .94f, 7.1f) - .5f;
            chen.Rotate(Vector3.up, -cap * (43 + giat*13) * dt, Space.World);
            chong.rotation = Quaternion.Slerp(chong.rotation, Quaternion.LookRotation(DaoTram.HuongLa(phuong + 12*giat)), 1-Mathf.Exp(-5*dt));
            if (kim == null) dienMay = Web.Bam(dienMay, matDien ? 0 : .5f, matDien ? 4 : 1, dt); banhDa.Rotate(Vector3.forward, (matDien && kim == null ? 0 : 60 + dienMay * 330) * dt, Space.World); tram["MayPhat"].position = gocMay + Vector3.right * (Mathf.Sin(t * 60) * .008f * dienMay);
            float k = (matDien ? kim == null ? .03f : Mathf.Clamp01(kim.Xong * 1.3f) : 1) * (.8f + .2f * Mathf.PerlinNoise(t * 5, 0)); if (kim is { Trung: false }) k *= .55f + .45f * Mathf.Abs(Mathf.Sin(t * 31) * Mathf.Sin(t * 11)); if (!bao) k *= .5f;
            dao.BatDenTram(!matDien || k>.25f);
            sk.DatDen(moNha ? new(-1.4f, 5.6f, -8.2f) : new(-2, 4.2f, -2.6f), Web.Mau("#ffd08a"), (moNha ? 30 : 9) * k); foreach (var s in cuaSo) s.material.SetColor("_BaseColor", Web.Mau("#ffb85c") * (.85f * k)); for (int s = 0; s < 4; s++) cuaSo[s].enabled = !moNha;
            foreach (var (x, goc) in tia) x.rotation = Quaternion.Euler(0, goc - t * 31.5f, -92); VeGio(t); VeTayChi(t, dt);
            // Cột ăng-ten chao theo gió, giữ dây thì đứng lại
            float ngh = day?.Nghieng ?? (ViecDay && p is P.ToiViec or P.Phim && matCot ? .5f : 0); matCot = ViecDay && p is P.ToiViec or P.Lam; tram["CotSong"].rotation = Quaternion.AngleAxis(ngh * 9 + (matCot ? 1.4f * Mathf.Sin(t * 5) : 0), Vector3.Cross(Vector3.up, dao.HuongThoi)) * gocCotQ;
            for (int s = 0; s < tau.Count; s++) ChayTau(tau[s], daBao.Contains(s), s, Mathf.Min(dt, .1f)); songTin.Ve(dt);
        }
        bool matCot;
        /// <summary>Vệt gió trắng lướt qua quanh người chơi, để thấy gió đang thổi về đâu</summary>
        // Các luồng khí có đầu mảnh, uốn theo gió. Dùng chung một vật liệu cho tất cả vệt.
        readonly List<LineRenderer> vet = new();
        void DungGio()
        {
            var rong=new AnimationCurve(new Keyframe(0,0),new Keyframe(.34f,.019f),new Keyframe(.76f,.028f),new Keyframe(1,0));
            for(int j=0;j<6;j++) {
                var l=new GameObject("LuongGio",typeof(LineRenderer)).GetComponent<LineRenderer>();
                l.transform.SetParent(sk.Tam,false);
                l.sharedMaterial=sk.vatMo;
                l.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                l.receiveShadows=false;
                l.widthCurve=rong;
                l.positionCount=14;
                l.enabled=false;
                vet.Add(l);
            }
        }

        static readonly Color SuongGio=new Color(.86f,.94f,.98f,1);
        void VeGio(float t)
        {
            var h=dao.HuongThoi;
            var ngang=Vector3.Cross(Vector3.up,h);
            bool co = !dao.TrongNha && dao.DangTroi == "bao" && p is P.Xoay or P.DoGio or P.RaVuon;
            for (int k=0; k<vet.Count; k++)
            {
                var l=vet[k];
                float u=Mathf.Repeat(t*(.64f+.046f*k)+k*.38197f,1);
                bool hien=co && u < .64f;
                l.enabled=hien;
                if (!hien) continue;
                float n=u/.64f, seed=k*5.38f;
                float alpha=(p==P.Xoay ? .50f : .22f)*Mathf.Sin(n*Mathf.PI);
                l.startColor=new Color(.72f,.84f,.91f,alpha*.07f);
                l.endColor=new Color(SuongGio.r,SuongGio.g,SuongGio.b,alpha);
                float cross=(k%3-1)*1.84f + .36f*Mathf.Sin(.8f*t+seed);
                var c=dao.ChoNguoi + ngang*cross + Vector3.up*(.35f+(k*.79f)%1.65f);
                for (int j=0;j<l.positionCount;j++)
                {
                    float v=(float)j/(l.positionCount-1);
                    float x=(n-.5f)*8 + (v-.6f)*(1.2f+.33f*(k%4));
                    float w=x*1.7f-t*1.9f+seed;
                    l.SetPosition(j,c+h*x+ngang*(.10f*Mathf.Sin(w)) + Vector3.up*(.075f*Mathf.Cos(w*.82f)));
                }
            }
        }
        /// <summary>Quay lưng về phía gió: gió thổi từ sau lưng, uốn về bên tay trái.</summary>
        void VeTayChi(float t, float dt)
        {
            bool chi = p == P.TamBao; tayDan = Web.Bam(tayDan, chi ? 1 : 0, chi ? 6 : 4, dt); bool co = chi && banDo is { tam: >= 0 }; hienXoay = Web.Bam(hienXoay, co ? 1 : 0, 1.6f, dt);
            if(co) {
                if(lucHien<0) lucHien=t;
                huongTam=DaoTram.HuongLa(banDo.tam);
            }
            if(lucHien>=0) {
                dao.DatTamBao(huongTam,hienXoay,t-lucHien);
                if(!co && hienXoay<.003f) TatTamBao();
            }
        }
        float hienXoay,lucHien=-1;
        Vector3 huongTam;

        void LiaTam(Vector3 c,Vector3 h)
        {
            // Nâng máy, xuôi theo gió ra bãi cỏ rồi nhìn về tâm bão: giữ khoảng cách với vùng mây xoáy.
            var gio=Web.T3(dao.HuongThoi);
            dao.Bay(t=>{
                float u=Mathf.SmoothStep(0,1,t/2.65f);
                var tu=c+h*Mathf.Lerp(-4.6f,1.5f,u)+gio*Mathf.Lerp(0,22f,u)+Vector3.up*Mathf.Lerp(4.4f,10.4f,u);
                return (tu,tu+h*60+Vector3.up*Mathf.Lerp(10,15.6f,u),Mathf.Lerp(54,48,u));
            },false);
        }
        void TatTamBao()
        {
            lucHien=-1; hienXoay=0;
            if(dao) dao.DatTamBao(Vector3.zero,0,0);
        }
        public override void Roi()
        {
            TatTamBao();
            base.Roi();
        }
        /// <summary>Dáng theo việc: dang tay trái, hai tay quay bánh đà, ghì dây, gõ máy; đi ngược gió thì chúi người</summary>
        void Dang(Rig r)
        {
            float t = Time.time; if (tayDan > .02f) { r.Set("UpperL", 0, 0, -1.45f * tayDan); r.Set("ForeL", 0); } if (kim != null) { float q = t * (1 + dienMay * 5.8f), x = -1.05f + .32f * Mathf.Sin(q), y = -.55f + .3f * Mathf.Cos(q); foreach (var s in new[] { "R", "L" }) { r.Set("Upper" + s, x); r.Set("Fore" + s, y); } r.Set("Spine", .16f + .06f * Mathf.Sin(t * 7 * dienMay)); return; }
            if (day != null) { float c = day.DangGiat ? 1 : .4f, run = c * .03f * Mathf.Sin(t * 37); r.Set("UpperR", -1.5f + run); r.Set("UpperL", -1.35f - run); r.Set("ForeR", -.35f); r.Set("ForeL", -.5f); r.Set("Spine", -.2f * c + run); r.Set("ThighR", -.25f * c); r.Set("ThighL", .3f * c); return; }
            if (nhip != null) { float d = Mathf.Clamp01(1 - (t - damLuc) / .18f); r.Set("UpperR", -.85f - .1f * d); r.Set("ForeR", -.7f + .28f * d); r.Set("UpperL", -.6f); r.Set("ForeL", -.8f); r.Set("Spine", .12f); r.Set("Head", .2f); return; }
            if (dao.DangDi && !dao.TrongNha && dao.Manh > .9f) { float nguoc = Mathf.Clamp01(Vector3.Dot(dao.nguoi.transform.forward, -dao.HuongThoi)); r.Set("Spine", .1f + .22f * nguoc); if (nguoc > .3f) { r.Set("UpperR", -1.75f * nguoc, 0, .35f * nguoc); r.Set("ForeR", -1.1f * nguoc); } }
        }
        /// <summary>Tàu chồng chành giữa sóng; nhận bản tin rồi thì vòng ngoài rạn vào chỗ khuất gió và thả neo</summary>
        void ChayTau(Tau s, bool bao, int k, float dt)
        {
            bool cuoi = s.chang >= s.duong.Length - 1; var dich = s.duong[s.chang]; float xa = Vector2.Distance(s.cho, dich); if (bao && !cuoi && xa < 10) s.chang++; bool chay = bao && (!cuoi || xa > 2);
            float toc = chay ? (cuoi ? Mathf.Min(14, xa * .5f + 4) : 14) : 0;
            // Lấy trớn sau khi nhận tín hiệu, tránh bật ra một vệt bọt dài lúc còn xoay mũi.
            s.vanToc = Mathf.MoveTowards(s.vanToc, toc, 10 * dt);
            toc = chay ? s.vanToc : 0;
            if (chay) { float muon = Mathf.Atan2(dich.x - s.cho.x, dich.y - s.cho.y); s.huong += Mathf.DeltaAngle(s.huong * Mathf.Rad2Deg, muon * Mathf.Rad2Deg) * Mathf.Deg2Rad * Mathf.Min(1, dt * 1.2f); s.cho += new Vector2(Mathf.Sin(s.huong), Mathf.Cos(s.huong)) * (toc * dt); }
            DatThanTau(s, bao && !chay, toc, k, dt);
        }

        // ---------- Mặt đồng hồ ----------
        static void Mat(Painter2D p, Vector2 c, float r)
        {
            void Dia(float f, string mau) {
                p.fillColor=Web.Mau(mau); p.BeginPath(); p.Arc(c,r*f,0,360); p.Fill();
            }
            Dia(1,"#55391e"); Dia(.98f,"#d8a356"); Dia(.94f,"#ffdf92");
            Dia(.92f,"#305356"); Dia(.89f,"#fff2ce");
            for(int k=0;k<72;k++) {
                p.strokeColor=Web.Mau("#82653d"); p.lineWidth=k%3==0?1.7f:1;
                p.BeginPath(); p.MoveTo(Tren(c,r*.887f,k*5)); p.LineTo(Tren(c,r*(k%3==0?.816f:.856f),k*5)); p.Stroke();
            }
            for(int k=0;k<8;k++) {
                var tip=Tren(c,r*(k%2==0?.58f:.43f),k*45);
                for(int j=-1;j<=1;j+=2) {
                    p.fillColor=Web.Mau(j==1?"#d0b983":"#a2b6a1");
                    p.BeginPath(); p.MoveTo(c); p.LineTo(tip);
                    p.LineTo(Tren(c,r*.16f,k*45+22.5f*j)); p.ClosePath(); p.Fill();
                }
            }
        }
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

        public override void DoiGoiY(int muc) { sang = muc == 2 || nhoGiup; if (sang && banDo != null) banDo.tay = true; Sang(); }
        public override bool GiupDuoc => p is P.DoGio or P.Xoay or P.TamBao or P.Lam; public override void Giup() { nhoGiup = sang = true; if (banDo != null) banDo.tay = true; if (kim != null) kim.tuQuay = true; Sang(); }
        public void Bot()
        {
            if (DangXem) { PhimCach(); return; } var v = Vong(Mathf.Min(i, D["vong"].Count - 1));
            switch (p)
            {
                case P.RaVuon or P.ToiViec: sk.CacDiem.FirstOrDefault()?.lam(); break;
                case P.DoGio: foreach (var (ma, cap, n) in nut.ToList()) if (ma == v[cap ? "ma" : "gio"].S) ChonGio(ma, cap, n); break;
                case P.Xoay: dao.nguoi.Quay(Quaternion.LookRotation(DaoTram.HuongLa(Do(v["gio"].S) + 180))); break;
                case P.TamBao: foreach (var (ma, _, n) in nut.ToList()) if (ma == TamBao(v["gio"].S)) ChonTam(ma, n); break;
                case P.Lam: if (nhip != null) { if (nhip.Trung) GoMa(); } else if (kim != null) kim.DayDu(); else day?.BoQua(); break;
            }
        }
    }

    /// <summary>Giữ dây néo cột ăng-ten: gió giật từng đợt, giữ đủ lâu trong lúc giật thì qua một đợt; buông tay thì đợt đó giật lại, không thua. Thuần luật.</summary>
    public class GiuDay
    {
        public const int Can = 3; public const float Nghi = 1.7f, Giat = 2.4f; float t, giu; public bool nhe; public int Dot { get; private set; } public float Nghieng { get; private set; }
        public bool DangGiat => !Xong && t > Nghi; public bool Xong => Dot >= Can; public float Phan => Xong ? 0 : Mathf.Clamp01(giu / Muc); float Muc => Giat * (nhe ? .35f : .6f); public void BoQua() => Dot = Can;
        public void Khung(float dt, bool tay)
        {
            if (Xong) return; t += dt; if (DangGiat && tay) giu += dt; Nghieng = Mathf.MoveTowards(Nghieng, DangGiat ? tay ? .25f : 1 : 0, dt * 1.8f); if (t < Nghi + Giat) return; if (giu >= Muc) Dot++; t = 0; giu = 0;
        }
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
        static void Xoay(Painter2D p, Vector2 c, float r, float t, float mo) {
            p.fillColor=Web.Mau("#bbe4ee",mo*.68f);
            p.BeginPath(); p.Arc(c,r*.94f,0,360); p.Fill();
            p.lineCap = LineCap.Round;
            for (int k = 0; k < 4; k++) { p.strokeColor = Web.Mau(k%2==0 ? "#942c21" : "#c55230", mo); p.lineWidth = r * .164f; p.BeginPath(); for (int j = 0; j <= 10; j++) { float u = j / 10f, a = k * 1.570796f - t * 1.76f + u * 2.3f, q = r * (.22f + .78f * u); var x = c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * q; if (j == 0) p.MoveTo(x); else p.LineTo(x); } p.Stroke(); } }
    }

}
