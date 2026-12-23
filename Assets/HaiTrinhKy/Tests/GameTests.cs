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
        [SetUp] public void Truoc() { ND.Nap(Chu("Web/noi-dung.json"), Chu("chu-chuong.json")); thu = Path.Combine(Path.GetTempPath(), "htk-test-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(thu); PhienChoi.ThuMucThu = thu; t = new TienDo(); }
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

        static LaiGhe Ghe() { var c = ND.G["ch1Voyage"]; return new LaiGhe(c["LEGS"], c["SAFE_DEPTH"].I); }
        [Test] public void LaiDungLuongThiQuaBaChangKhongMacCan()
        {
            var g = Ghe(); g.tuLai = true; for (int i = 0; i < 60 * 400 && g.chang < 3; i++) { g.Buoc(1 / 60f); if (g.pha == LaiGhe.Pha.Cho) { if (g.chang == 2) break; g.DiTiep(); } } Assert.AreEqual(2, g.chang); Assert.AreEqual(LaiGhe.Pha.Cho, g.pha); Assert.AreEqual(0, g.dung);
        }
        [Test] public void KhongLaiThiMacCanVaLuiLai() { var g = Ghe(); g.trai = true; for (int i = 0; i < 60 * 30 && g.pha != LaiGhe.Pha.Lui; i++) g.Buoc(1 / 60f); Assert.AreEqual(LaiGhe.Pha.Lui, g.pha); Assert.AreEqual(1, g.dung); float d = g.d; for (int i = 0; i < 60 * 3; i++) g.Buoc(1 / 60f); Assert.Less(g.d, d); }
    }
}
