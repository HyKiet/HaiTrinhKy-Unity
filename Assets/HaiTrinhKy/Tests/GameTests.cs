using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace HTK.Tests
{
    /// <summary>Luật chung của cả game: tiến độ, điểm, bản lưu, nhật ký, mã giọng, lái ghe, vùng biển</summary>
    public class GameTests
    {
        string thu; TienDo t;
        static string Chu(string f) => AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/HaiTrinhKy/Data/" + f).text;
        [SetUp] public void Truoc() { ND.Nap(Chu("Web/noi-dung.json"), Chu("chu-chuong.json"), Chu("loi-choi-moi.json"), Chu("sa-ban.json")); thu = Path.Combine(Path.GetTempPath(), "htk-test-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(thu); PhienChoi.ThuMucThu = thu; t = new TienDo(); }
        [TearDown] public void Sau() { PhienChoi.Mo("TEST"); PhienChoi.ThuMucThu = null; Directory.Delete(thu, true); }
        void XongMan(string man) { t.man = man; for (var l = t.LamDuoc(); l.Count > 0; l = t.LamDuoc()) t.Xong(l[0]); }

        [Test] public void Chuong1SangHaiSoVaBonThe()
        {
            XongMan("ch1"); CollectionAssert.Contains(t.manXong, "ch1"); CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, t.the); Assert.AreEqual(2, t.soKhoa.Count); CollectionAssert.Contains(t.huyHieu, "nguoi-ve-hai-do");
        }
        [Test] public void ChoiHetGameDuTheVaSo()
        {
            foreach (var m in ND.CacMan) XongMan(m); Assert.AreEqual(ND.CacMan.Count, t.manXong.Count); Assert.AreEqual(18, t.the.Count); Assert.AreEqual(3, t.soKhoa.Count);
        }
        [Test] public void LamDungLanDauDuocThuongThem()
        {
            var e = ND.G["progression"]["EXP"]; int co = 0, sai = 0; t.Thuong += (n, the) => { if (the == 0) co += n; }; t.Xong("ch2.station");
            var u = new TienDo(); u.Thuong += (n, the) => { if (the == 0) sai += n; }; u.Sai("ch2.station", "x"); u.Xong("ch2.station"); Assert.AreEqual(e["firstTry"].I, co - sai); int truoc = t.exp; t.Xong("ch2.station"); Assert.AreEqual(truoc, t.exp, "làm lại không cộng điểm");
        }
        [Test] public void HaiAuChiGiupSauHonBaLanVuong()
        {
            for (int i = 0; i < 3; i++) t.Sai("ch2.station", "x"); Assert.IsFalse(t.NhoDuoc("ch2.station")); t.GoiY("ch2.station", 1); Assert.IsTrue(t.NhoDuoc("ch2.station")); t.Xong("ch2.station", 0, true); CollectionAssert.Contains(t.nhoHaiAu, "ch2.station");
        }
        [Test] public void BanLuuGiuNguyenVaTachTheoMa()
        {
            var a = PhienChoi.Mo("P01"); a.exp = 123; a.Xong("intro.flashlight"); PhienChoi.Luu(a); PhienChoi.Luu(a); Assert.AreEqual(0, PhienChoi.Mo("P02").xong.Count); var b = PhienChoi.Mo("P01"); Assert.AreEqual(a.exp, b.exp); CollectionAssert.AreEqual(a.xong, b.xong);
            File.WriteAllText(Path.Combine(thu, "luu-P02.json"), "{hỏng"); UnityEngine.TestTools.LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("Bản lưu hỏng")); Assert.AreEqual(0, PhienChoi.Mo("P02").exp);
        }
        [Test] public void BuoiThucNghiemKhoaThuTha() { PhienChoi.Mo("P03"); var a = new TienDo { thuTha = true }; PhienChoi.Luu(a); Assert.IsFalse(PhienChoi.Mo("P03").thuTha); }
        [TestCase(" p01 ", "P01")] [TestCase("a", null)] [TestCase("Nguyễn", null)] [TestCase("a b", null)] public void ChuanHoaMa(string vao, string ra) => Assert.AreEqual(ra, PhienChoi.ChuanHoa(vao));

        [Test] public void NhatKyConNguyenSauKhiMoLai()
        {
            PhienChoi.Mo("P04"); var n = new NhatKy(thu); t.Ghi = n.Ghi; t.BatDau("ch2.station"); t.Sai("ch2.station", "lỗi \"lạ\""); n.Cat(); var m = new NhatKy(thu); Assert.AreEqual(2, m.ConLai); Assert.IsFalse(m.DaNoi);
            var d = J.Doc(File.ReadAllLines(Path.Combine(thu, "nhat-ky.jsonl"))[1]); Assert.AreEqual("P04", d["session_code"].S); Assert.AreEqual("attempt_fail", d["event_name"].S); Assert.AreEqual("lỗi \"lạ\"", d["payload"]["errorType"].S);
        }
        [Test] public void MaGiongKhopFileAmThanhCuaWeb()
        {
            var co = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/HaiTrinhKy/Audio" }).Select(g => Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(g))).ToHashSet(); var thieu = new List<string>();
            foreach (var id in new[] { "ch1.voyage", "ch1.map1838" }) foreach (var c in ND.LoiVao(ND.HoatDong(id), false)) if (!co.Contains(ND.KhoaGiong(c, "a"))) thieu.Add(id + ": " + c.chu); Assert.IsEmpty(thieu);
            var x = new Cau("narrator", "calm", "Hoàng Sa".Normalize(NormalizationForm.FormD)); Assert.AreEqual(ND.KhoaGiong(new Cau("narrator", "", "Hoàng Sa"), "a"), ND.KhoaGiong(x, "a"));
        }
        [Test] public void CatDoanKhongMatChu() { foreach (var c in ND.G["cards"]["CARDS"]) { var d = Game.CatDoan(c["text"].S); Assert.IsTrue(d.All(x => x.Split(' ').Length <= 40)); Assert.AreEqual(string.Join(" ", c["text"].S.Split(' ', StringSplitOptions.RemoveEmptyEntries)), string.Join(" ", d)); } }

        // ---------- Lối chơi mới (Data/loi-choi-moi.json) ----------
        [Test] public void GopNoiDungGiuCuThemMoi()
        {
            var a = J.Gop(J.Doc("{\"x\":1,\"l\":[{\"id\":\"a\",\"v\":1},{\"id\":\"b\"}],\"s\":[1,2]}"), J.Doc("{\"y\":2,\"l\":[{\"id\":\"c\",\"_truoc\":\"b\"},{\"id\":\"a\",\"v\":5}],\"s\":[3]}"));
            Assert.AreEqual(1, a["x"].I); Assert.AreEqual(2, a["y"].I); Assert.AreEqual("a,c,b", string.Join(",", a["l"].Select(o => o["id"].S))); Assert.AreEqual(5, a["l"][0]["v"].I); Assert.AreEqual(1, a["s"].Count);
        }
        [Test] public void Chuong1BatDauBangThachThucKetBangPhanDon()
        {
            t.man = "ch1"; var thuTu = new List<string>(); for (var l = t.LamDuoc(); l.Count > 0; l = t.LamDuoc()) { thuTu.Add(l[0]); t.Xong(l[0]); }
            Assert.AreEqual("ch1.thachThuc", thuTu[0]); CollectionAssert.AreEqual(new[] { "ch1.map1838", "ch1.lapLuan", "ch1.phanDon" }, thuTu.Skip(thuTu.Count - 3)); Assert.IsNotEmpty(ND.G["scenes"]["SCENES"].First(m => m["id"].S == "ch1")["title"].S);
        }
        static LapLuan Bang() => new(ND.G["loiChoi"]["lapLuan"]);
        static int Mau(LapLuan l, int bo, int cot) => l.mau.FindIndex(m => m.bo == bo && m.cot == cot);
        [Test] public void LapLuanChiXacNhanKhiCaBaHangDung()
        {
            var l = Bang(); Assert.IsFalse(l.Kiem()); Assert.AreEqual(0, l.LanSai, "chưa đủ thì không tính sai");
            for (int h = 0; h < 3; h++) for (int c = 0; c < 4; c++) l.Dat(h, Mau(l, (h + 1) % 3, c)); // khác thứ tự hàng vẫn đúng
            int nhieu = Mau(l, -1, 1), dung = l.O(0, 1); l.Dat(0, nhieu); Assert.IsTrue(l.CoNhieu); Assert.IsFalse(l.Kiem()); Assert.AreEqual(2, l.SoHangDung); Assert.AreEqual(1, l.LanSai); l.Dat(0, dung); Assert.IsTrue(l.Kiem()); Assert.IsTrue(l.Xong);
        }
        [Test] public void LapLuanDoiMauSangHangKhacKhongNhanDoi() { var l = Bang(); int m = Mau(l, 0, 0); l.Dat(0, m); l.Dat(2, m); Assert.AreEqual(-1, l.O(0, 0)); Assert.AreEqual(m, l.O(2, 0)); for (int i = 0; i < 3; i++) l.XepMotHang(); Assert.IsTrue(l.Kiem()); }
        [Test] public void LapLuanGhiSanVaGoiYLuonDanToiLoiGiai()
        {
            var l = Bang(); l.Neo(1); int viec = l.O(2, 1); l.Go(2, 1); l.Dat(0, viec); Assert.AreEqual(viec, l.O(2, 1), "ô ghi sẵn không đổi được");
            for (int h = 0; h < 3; h++) for (int c = 0; c < 4; c++) if (c != 1) l.Dat(h, Mau(l, h == 2 && c == 0 ? -1 : h, c)); Assert.IsFalse(l.Kiem()); Assert.IsTrue(l.Khoa(0, 0) && l.Khoa(1, 3) && !l.Khoa(2, 0)); Assert.IsTrue(l.Lech(2, 0)); Assert.IsFalse(l.Lech(2, 2));
            l.Dat(2, l.DungCho(2, 0)); Assert.IsTrue(l.Kiem());
        }
        [Test] public void CauGoiYLapLuanCoTrongThe()
        {
            foreach (var b in ND.G["loiChoi"]["lapLuan"]["bo"]) { var c = ND.G["cards"]["CARDS"].First(x => x["id"].I == b["trang"].I); var chu = c["years"].S + "|" + c["text"].S + "|" + c["source"].S; foreach (var x in b["cau"]) StringAssert.Contains(x.S, chu); }
        }
        // ---------- Chương 2 ----------
        [Test] public void MoiCauDungTramCoDungMotToGiay()
        {
            var d = ND.G["tram"]["dung"]; var dung = d["buoc"].Select(x => x["dung"].S).ToList(); Assert.AreEqual(4, dung.Distinct().Count()); foreach (var x in d["buoc"]) { Assert.AreEqual(2, x["giay"].Count, x["id"].S); Assert.AreEqual(1, x["giay"].Count(y => y.S == x["dung"].S), x["id"].S); foreach (var y in x["giay"]) Assert.IsTrue(d["giay"].Has(y.S) && d["choGiay"].Has(y.S), y.S); }
        }
        [Test] public void QuayLungVePhiaGioTayTraiChiTamBao()
        {
            Assert.AreEqual("E", DemBao.TamBao("N")); Assert.AreEqual("SE", DemBao.TamBao("NE")); Assert.AreEqual("S", DemBao.TamBao("E")); Assert.AreEqual("N", DemBao.TamBao("W")); var b = ND.G["tram"]["bao"];
            foreach (var v in b["vong"]) { float c = v["cap"].F; Assert.AreEqual(c < 7.5f ? "G7" : c < 9.5f ? "G9" : "GX", v["ma"].S); Assert.IsTrue(b["huong"].Has(v["gio"].S)); } CollectionAssert.AreEquivalent(new[] { 0, 1, 2 }, b["vong"].Select(v => v["hinh"].I));
        }
        [Test] public void QuayMayDeuTayThiPhatXongConGiuMaiThiKhong()
        {
            var b = ND.G["tram"]["bao"]; for (int k = 0; k < 3; k++) { var v = b["vong"][k]; var m = new KimDien(null, v["vung"].F, v["can"].F, k); float t = 0; bool quay = false; for (; t < b["giay"].F && m.Xong < 1; t += 1 / 60f) { if ((int)(t * 60) % 9 == 0) quay = m.Dien < m.Tam; m.Khung(1 / 60f, quay); } Assert.Less(t, 25, "đợt " + (k + 1)); m = new KimDien(null, v["vung"].F, v["can"].F, k); for (int i = 0; i < 60 * 30; i++) m.Khung(1 / 60f, true); Assert.Less(m.Xong, 1, "giữ mãi đợt " + (k + 1)); }
        }
        [Test] public void GiuDayQuaBaDotGioKhiGiuDungLuc()
        {
            var d = new GiuDay(); float t = 0; for (; t < 60 && !d.Xong; t += 1 / 60f) d.Khung(1 / 60f, d.DangGiat); Assert.IsTrue(d.Xong); Assert.Less(t, 16); d = new GiuDay(); for (int i = 0; i < 60 * 40; i++) d.Khung(1 / 60f, false); Assert.AreEqual(0, d.Dot, "không giữ thì gió giật lại, không thua"); Assert.LessOrEqual(d.Nghieng, 1);
        }
        [Test] public void HopDuChoChoBonGiayToVaMoiMonCoLoiGiaiThich()
        {
            var d = ND.G["ch2"]; Assert.LessOrEqual(d["BOX_ITEMS"].Where(x => x["evidence"].B).Sum(x => x["w"].I), d["BOX_COLS"].I * d["BOX_ROWS"].I); foreach (var x in d["BOX_ITEMS"]) Assert.IsNotEmpty(ND.G["tram"]["hop"]["mon"][x["id"].S].S); foreach (var r in d["RUMORS"]) Assert.IsTrue(d["BOX_ITEMS"].Any(x => x["evidence"].B && x["id"].S == r["evidence"].S)); Assert.AreEqual(4, ND.G["tram"]["sua"]["cho"].Count);
        }
        [Test] public void PhanDonSaiThiChonLaiChuKhongThua()
        {
            var v = ND.G["loiChoi"]["phanDon"]["vong"]; var p = new PhanDon(v); for (int i = 0; i < 20; i++) Assert.IsFalse(p.Tra((p.CauDung + 1) % p.Chon.Count)); Assert.Greater(p.The, 0); Assert.AreEqual(0, p.Vong);
            while (p.pha != PhanDon.Pha.Het) { Assert.IsTrue(p.Tra(p.CauDung)); Assert.IsTrue(p.Tra(p.CauDung)); Assert.AreEqual(PhanDon.Pha.Dap, p.pha); p.Tiep(); } Assert.AreEqual(1, p.The);
        }
        [Test] public void MoiLuaChonCoMotCauDungVaCauSaiCoLyDo()
        {
            var d = ND.G["loiChoi"]; var ds = new List<J> { d["thachThuc"]["chon"] }; foreach (var v in d["phanDon"]["vong"]) { ds.Add(v["thuDoan"]); ds.Add(v["chungCu"]); }
            foreach (var l in ds) { Assert.AreEqual(1, l.Count(c => c["dung"].B)); foreach (var c in l.Where(c => !c["dung"].B)) Assert.IsNotEmpty(c["vi"].S); }
        }

        static LaiGhe Ghe(int chang = 0) { var c = ND.G["ch1Voyage"]; var g = new LaiGhe(c["LEGS"], c["SAFE_DEPTH"].I, ND.G["haiTrinh"]["chang"]); while (g.chang < chang) { g.pha = LaiGhe.Pha.Cho; g.DiTiep(); } return g; }
        [Test] public void CaiThuyenLaiQuaBaChangKhongVaCham()
        {
            var g = Ghe(); g.tuLai = true; for (int i = 0; i < 60 * 300; i++) { g.Buoc(1 / 60f); if (g.vua == LaiGhe.Vua.Da) Assert.Fail($"va đá ở chặng {g.chang + 1}, x {g.x:F0}, d {g.Tai:F0}"); if (g.pha == LaiGhe.Pha.Cho) { if (g.chang == 2) break; g.DiTiep(); } } Assert.AreEqual(2, g.chang); Assert.AreEqual(LaiGhe.Pha.Cho, g.pha); Assert.AreEqual(0, g.dung); Assert.AreEqual(0, g.mat);
        }
        [Test] public void MoiChangCoDungMotLuongDuSau() { for (int c = 0; c < 3; c++) Assert.AreEqual(1, Ghe(c).Nay.sau.Count(s => s >= ND.G["ch1Voyage"]["SAFE_DEPTH"].I)); }
        [Test] public void VaoLuongCanThiMacCanLuiLaiVaBietDoSau()
        {
            var g = Ghe(); g.x = LaiGhe.XLuong[0]; g.d = LaiGhe.Ran - 8; g.Buoc(1 / 60f); for (int i = 0; i < 60 && g.pha == LaiGhe.Pha.Chay; i++) g.Buoc(1 / 60f); Assert.AreEqual(LaiGhe.Pha.Lui, g.pha); Assert.AreEqual(1, g.dung); Assert.IsTrue(g.biet[0]); for (int i = 0; i < 60 * 3; i++) g.Buoc(1 / 60f); Assert.Less(g.Tai, LaiGhe.Ran); Assert.Greater(g.mat, 0);
        }
        [Test] public void DayDoChiDoDuocKhiGanRan()
        {
            var g = Ghe(1); g.Do(); for (int i = 0; i < 180; i++) g.Buoc(1 / 60f); Assert.IsFalse(g.biet.Any(b => b)); g.x = LaiGhe.XLuong[0]; g.huong = 0; g.d = g.Dau + LaiGhe.Ran - 50; g.doLuc = 0; g.Do(); for (int i = 0; i < 100; i++) g.Buoc(1 / 60f); Assert.IsTrue(g.biet[0]); Assert.AreEqual(g.Nay.sau[0], g.doSau);
        }
        [Test] public void XoayNuocHatGheRaChuKhongGiuLai() { var g = Ghe(1); var o = g.Nay.xoay[0]; g.x = o.x + 6; g.d = g.Dau + o.d; bool hat = false; for (int i = 0; i < 60 * 25 && g.Tai < LaiGhe.Ran - 10; i++) { g.Buoc(1 / 60f); hat |= g.vua == LaiGhe.Vua.Xoay; g.vua = LaiGhe.Vua.Khong; } Assert.IsTrue(hat || g.Tai > o.d + o.r); Assert.Greater(Vector2.Distance(new(g.x, g.Tai), new(o.x, o.d)), o.r * .5f); }

        static ThaDo.Vua ThaTai(ThaDo t, float x) { t.x = x; t.v = 0; Assert.IsTrue(t.Tha()); for (int i = 0; i < 60 * 6; i++) { t.Buoc(1 / 60f); if (t.vua != ThaDo.Vua.Khong) { var v = t.vua; t.vua = ThaDo.Vua.Khong; while (t.pha != ThaDo.Pha.Cho) t.Buoc(1 / 60f); return v; } } return ThaDo.Vua.Khong; }
        [Test] public void DoNgangRaDungDoSauCuaTungLuong()
        {
            var x = new float[] { -20, 0, 20 }; for (int c = 0; c < 3; c++) { var sau = Ghe(c).Nay.sau; for (int i = 0; i < 3; i++) { var t = ThaDo.BaLuong(sau, x); foreach (float lech in new[] { -5f, 0, 5f }) { Assert.AreEqual(ThaDo.Vua.Cham, ThaTai(t, x[i] + lech)); Assert.AreEqual(sau[i], t.ketQua, $"chặng {c + 1}, luồng {i}"); } } }
        }
        [Test] public void SaBanTheoBanDoThat()
        {
            var a = ND.G["archipelago"]; Vector2 Cho(string id) { var i = a["ISLANDS"].First(x => x["id"].S == id); return new(i["x"].F, i["z"].F); }
            Assert.IsFalse(a["ISLANDS"].Any(i => i.Has("_bo") || i["id"].S == "ts-ran-1")); foreach (var i in a["ISLANDS"]) { Assert.Less(Mathf.Abs(i["x"].F), 4, i["id"].S); Assert.Less(Mathf.Abs(i["z"].F), 4, i["id"].S); }
            Assert.Greater(Cho("phu-lam").x, Cho("hoang-sa").x); Assert.Less(Cho("song-tu-tay").y, Cho("nam-yet").y); Assert.Less(Cho("nam-yet").y, Cho("sinh-ton").y); Assert.Less(Cho("truong-sa-lon").x, Cho("sinh-ton").x); Assert.Greater(Cho("truong-sa-lon").y, Cho("sinh-ton").y);
            foreach (var d in HinhBien.DiemDo()) Assert.GreaterOrEqual(HinhBien.XaDat(d.x, d.y), 0); var vung = Enumerable.Range(0, 300).Select(i => HinhBien.Vung(-2 + i * .02f, .5f)).ToHashSet(); for (int v = 0; v < 5; v++) Assert.IsTrue(vung.Contains(v), "thiếu dải biển " + v);
            foreach (var s in ND.G["structures"]["STRUCTURES"]) { Assert.IsTrue(s.Has("s"), s["id"].S + " chưa có chỗ trên sa bàn mới"); if (s["id"].S is "dk1" or "tau-de-lanessan") continue; Assert.Less(HinhBien.XaDat(s["x"].F, s["z"].F), .03f, s["id"].S + " đứng ngoài đảo"); } // XaDat coi đảo là hình tròn, bờ thật lồi lõm nên chừa .03 (một phần năm bán kính)
        }
        [Test] public void ChoiThuVaoDungCho()
        {
            foreach (var m in ND.CacMan) { var x = TienDo.NhayToi(m); Assert.AreEqual(m, x.man); Assert.AreEqual(ND.CacMan.IndexOf(m), x.manXong.Count, m); Assert.IsFalse(x.xong.Any(v => ND.ManCua(v) == m), m); }
            var b = TienDo.NhayToi("ch2.storm"); Assert.AreEqual("ch2", b.man); Assert.Contains("ch2.storm", b.LamDuoc()); Assert.Contains("ch2.station", b.xong); Assert.IsNull(TienDo.NhayToi("khong-co"));
        }
        [Test] public void VanhRanCoDuSauMomThaTrungDuoc()
        {
            var d = ND.G["doRan"]; Assert.AreEqual(HinhBien.DiemDo().Count, d["mom"].Count); var t = ThaDo.VanhRan(d); foreach (var m in d["mom"]) { Assert.AreEqual(ThaDo.Vua.Cham, ThaTai(t, m[0].F)); Assert.Less(t.ketQua, 5); Assert.LessOrEqual(Mathf.Abs(m[0].F), t.rong); }
        }
    }
}
