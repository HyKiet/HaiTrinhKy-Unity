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
        [SetUp] public void Truoc() { ND.Nap(Chu("Web/noi-dung.json"), Chu("chu-chuong.json"), Chu("loi-choi-moi.json")); thu = Path.Combine(Path.GetTempPath(), "htk-test-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(thu); PhienChoi.ThuMucThu = thu; t = new TienDo(); }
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
            foreach (var id in new[] { "ch1.voyage", "ch1.reef" }) foreach (var c in ND.LoiVao(ND.HoatDong(id), false)) if (!co.Contains(ND.KhoaGiong(c, "a"))) thieu.Add(id + ": " + c.chu); Assert.IsEmpty(thieu);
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

        static LaiGhe Ghe() { var c = ND.G["ch1Voyage"]; return new LaiGhe(c["LEGS"], c["SAFE_DEPTH"].I); }
        [Test] public void LaiDungLuongThiQuaBaChangKhongMacCan()
        {
            var g = Ghe(); g.tuLai = true; for (int i = 0; i < 60 * 400 && g.chang < 3; i++) { g.Buoc(1 / 60f); if (g.pha == LaiGhe.Pha.Cho) { if (g.chang == 2) break; g.DiTiep(); } } Assert.AreEqual(2, g.chang); Assert.AreEqual(LaiGhe.Pha.Cho, g.pha); Assert.AreEqual(0, g.dung);
        }
        [Test] public void KhongLaiThiMacCanVaLuiLai() { var g = Ghe(); g.trai = true; for (int i = 0; i < 60 * 30 && g.pha != LaiGhe.Pha.Lui; i++) g.Buoc(1 / 60f); Assert.AreEqual(LaiGhe.Pha.Lui, g.pha); Assert.AreEqual(1, g.dung); float d = g.d; for (int i = 0; i < 60 * 3; i++) g.Buoc(1 / 60f); Assert.Less(g.d, d); }
    }
}
