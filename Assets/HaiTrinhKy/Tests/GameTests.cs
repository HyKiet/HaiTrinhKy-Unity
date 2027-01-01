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

        [Test] public void CongVanChiNhanKhiThaTrongKhay()
        {
            Rect duyet = new(30, 40, 150, 50), loai = new(190, 40, 150, 50);
            Assert.IsTrue(BanThamDinh.Khay(duyet.center, duyet, loai));
            Assert.IsFalse(BanThamDinh.Khay(loai.center, duyet, loai));
            Assert.IsNull(BanThamDinh.Khay(new Vector2(185, 56), duyet, loai));
            Assert.IsNull(BanThamDinh.Khay(Vector2.zero, duyet, loai));
        }

        [Test] public void CanDoCanDuViTriGocTiLeVaThoiGian()
        {
            foreach (var n in new[] { 1, 2 })
            {
                var a = new CanBanDo(n);
                Assert.IsFalse(a.Soi(true, 1));
                a.Dich(Vector2.zero, -a.goc, 0);
                Assert.IsFalse(a.Khop);
                a.Dich(Vector2.zero, 6, 1 - a.co);
                Assert.IsFalse(a.Khop);
                a.Dich(Vector2.right*22, -6, 0);
                Assert.IsFalse(a.Khop);
                a.Dich(Vector2.zero, 0, 0);
                Assert.IsFalse(a.Soi(true, .45f));
                Assert.IsFalse(a.Soi(false, .1f));
                Assert.IsFalse(a.Soi(true, .32f));
                Assert.IsTrue(a.Soi(true, .32f));
            }
        }

        [Test] public void DauInTheoLuc()
        {
            Assert.IsFalse(BanThamDinh.VuaLuc(.28f, false));
            Assert.IsTrue(BanThamDinh.VuaLuc(.28f, true));
            Assert.IsTrue(BanThamDinh.VuaLuc(.59f, false));
            Assert.IsFalse(BanThamDinh.VuaLuc(.98f, true));
        }

        [Test] public void CuaBienDuKhop()
        {
            var cua = Resources.Load<GameObject>("VanKho/CuaBien");
            Assert.IsNotNull(cua);
            foreach (var ten in new[] { "Mai", "CangT", "CangP", "ChanA", "ChanB" })
                Assert.IsNotNull(cua.transform.Find(ten), ten);
        }

        [Test] public void VanKhoRutGonVanDuBaMocVaHaiLoaiSai()
        {
            var to = new[] { "DOCS_1956_A", "DOCS_1956_B", "DOCS_1961_1973" }
                .SelectMany(SoVanKho.CongVan).ToArray();
            Assert.AreEqual(8, to.Length);
            CollectionAssert.AllItemsAreUnique(to.Select(x => x["id"].S).ToArray());
            CollectionAssert.AreEquivalent(new SoVanKho().Moc.Select(x => x["year"].I).ToArray(),
                to.Where(x => !x["fake"].Co).Select(x => x["year"].I).Distinct().ToArray());
            foreach (var nua in new[] { to.Take(4), to.Skip(4) })
                CollectionAssert.AreEquivalent(new[] { "province", "decree" },
                    nua.Where(x => x["fake"].Co).Select(x => x["fake"].S).ToArray());
        }

        [Test] public void PhimThangTuDuCoTheoThuTu()
        {
            var dao = ND.G["ch3"]["APRIL_1975"].ToArray();
            var co = ND.G["structures"]["STRUCTURES"].Where(x => x["unlock"].S == "ch3.april1975");
            Assert.AreEqual(5, dao.Length);
            Assert.AreEqual(5, dao.Select(x => x["island"].S).Distinct().Count());
            foreach (var d in dao)
                Assert.AreEqual(1, co.Count(x => x["id"].S == "co-" + d["island"].S));
            var ngay = dao.Select(x => DateTime.ParseExact(x["date"].S, "d/M/yyyy", System.Globalization.CultureInfo.InvariantCulture));
            CollectionAssert.IsOrdered(ngay.ToArray());
        }

        [TestCase(true)]
        [TestCase(false)]
        public void ChuyenCanhDuCacChangChuongBa(bool boQua)
        {
            var td = TienDo.NhayToi("ch3");
            foreach (var ma in new[] { "ch3.conveyor", "ch3.stele1956", "ch3.records",
                "ch3.april1975", "ch3.memorial1974" })
            {
                CollectionAssert.AreEqual(new[] { ma }, td.LamDuoc());
                td.BatDau(ma);
                if (ma == "ch3.memorial1974") td.XongTuyChon(ma, "memorial-1974", boQua);
                else td.Xong(ma);
            }
            Assert.IsEmpty(td.LamDuoc());
            Assert.Contains("ch3", td.manXong);
        }

        [Test] public void VatLieuHoangHonChuongBa()
        {
            var shader=Resources.Load<Shader>("HTKHoangHon3");
            Assert.IsNotNull(shader);
            Assert.IsTrue(shader.isSupported);
            Assert.IsFalse(ShaderUtil.ShaderHasError(shader));
        }

        [Test] public void DaoDungBiaDuDaoCu()
        {
            foreach (var ten in new[] { "TuVanKho", "NganKeo", "TapHoSo", "BanTraCuu", "PhongVanKho", "KinhLup", "BeDa", "DoNghe", "VoGo", "DayCoc", "DaCat", "BuiHoa", "DuaBien", "Soi", "MaiBat", "Bia1956", "ChuBia", "DucDa", "BanMai", "BanDuc", "XuongGo", "PhaoCo", "RanNgam", "DaiThu", "NumDai",
                "MayChu3", "Quat3", "CanhQuat3", "DongHo3", "MuongBien3", "PhongBa3", "SaoBien3",
                "ChoiDa3", "MaiCheo3", "BanChungCu3", "Ghim3", "TepGiay3", "SanHo3", "CotCo3", "VuKe3", "KhiaNum3" })
            {
                var mau = Resources.Load<GameObject>("VanKho/" + ten);
                Assert.IsNotNull(mau, ten);
                var mesh = mau.GetComponentInChildren<MeshFilter>().sharedMesh;
                Assert.IsTrue(mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Color), ten);
            }
        }

        [TestCase(.016f)]
        [TestCase(.1f)]
        public void XuongQuaRanPhaiDungBen(float dt)
        {
            var l = new LuongXuong();
            for (float t=0; t<24 && !l.Toi; t+=dt)
                Assert.IsFalse(l.Di(dt,(l.DichLai-l.Ngang)*.6f,1));
            Assert.IsTrue(l.Toi);
            Assert.LessOrEqual(Mathf.Abs(l.Ngang),LuongXuong.Cua);
            var lan = new LuongXuong();
            Assert.IsTrue(Enumerable.Range(0,60).Any(_=>lan.Di(.1f,0,1)));
            Assert.IsFalse(lan.Toi);
        }

        [Test] public void DayPhaiQuaDungMocVaNoiLaiSauKhiTha()
        {
            var d = new DayBia();
            Assert.IsFalse(d.Keo(d.Moc[1],true));
            Assert.IsTrue(d.Keo(d.Moc[0],true));
            Assert.IsFalse(d.Keo(d.Moc[2],true));
            Assert.IsTrue(d.Keo(d.Moc[1],true));
            d.Keo(d.Moc[1],false);
            Assert.IsFalse(d.Keo(d.Moc[2],true));
            Assert.IsFalse(d.Keo(d.Moc[1],true));
            Assert.IsTrue(d.Keo(d.Moc[2],true));
            Assert.IsTrue(d.Keo(d.Moc[3],true));
            Assert.IsFalse(d.Xong);
            Assert.IsTrue(d.Keo(d.Moc[0],true));
            Assert.IsTrue(d.Xong);
            Assert.IsFalse(d.Keo(d.Moc[0],true));
        }

        [Test] public void CanBiaPhaiOnDinhLienTuc()
        {
            var c = new CanMuc();
            Assert.IsFalse(c.Chinh(Vector2.zero,1));
            Assert.IsFalse(c.Chinh(-c.Lech,.76f));
            Assert.IsFalse(c.Chinh(Vector2.up*.15f,.08f));
            Assert.AreEqual(0,c.Vung);
            Assert.IsFalse(c.Chinh(-c.Lech,.4f));
            Assert.IsTrue(c.Chinh(Vector2.zero,.4f));
        }

        [Test] public void CheoDungNhipTangTocNhungVanPhanhDuoc()
        {
            var a = new LuongXuong();
            var b = new LuongXuong();
            for(int i=0;i<18;i++)
            {
                a.Di(.1f,0,1);
                b.Di(.1f,0,1,true);
            }
            Assert.Greater(b.Toc,a.Toc);
            float cu=b.Toc;
            b.Di(.1f,0,-1,true);
            Assert.Less(b.Toc,cu);
        }

        [Test] public void DaiCanDungHaiNumVaLienTucMotGiay()
        {
            var dai=new TinHieu();
            dai.Chinh(TinHieu.TanDung-dai.Tan,0,2);
            Assert.AreEqual(0,dai.On);
            dai.Chinh(0,TinHieu.PhaDung-dai.Pha,.7f);
            Assert.Less(dai.On,1);
            dai.Chinh(.2f,0,.5f);
            Assert.AreEqual(0,dai.On);
            dai.Chinh(-.2f,0,1);
            Assert.AreEqual(1,dai.On);
        }

        [Test] public void BiaPhaiGotMaiKhacTheoThuTu()
        {
            var da = new PhoiDa();
            var q = da.Canh(0);
            Assert.IsFalse(da.Keo(q,q));
            Assert.IsFalse(da.Keo(new(-.2f,.9f),new(.2f,.9f))); // Đường kéo cách xa cả hai mép.
            Assert.AreEqual(0,da.TiLe);
            da.Keo(da.Net.First(),da.Net.Last()); // Sát mép trái, chỉ có thể làm vỡ đá thừa.
            Assert.IsTrue(da.TiLe > 0 && da.TiLe < 1);
            Assert.IsFalse(da.Khac.Any(x => x));
            Assert.IsTrue(da.Min.All(x => x == 0));
            foreach (var v in da.Vien.Select((_,i) => da.Canh(i)))
                if (da.Buoc == PhoiDa.CongDoan.Got) da.Keo(v,v+Vector2.right*.02f);
            Assert.AreEqual(PhoiDa.CongDoan.Mai,da.Buoc);
            Assert.IsTrue(da.Tach.All(x => x));
            Assert.AreEqual(0,da.TiLe);
            for (int i = 0; i < 10 && da.Buoc == PhoiDa.CongDoan.Mai; i++)
                da.Keo(new(-.72f,-.24f+i*.24f),new(.72f,-.24f+i*.24f));
            Assert.AreEqual(PhoiDa.CongDoan.Khac,da.Buoc);
            Assert.IsTrue(da.Min.All(x => x == 1));
            Assert.IsFalse(da.Khac.Any(x => x));
            foreach (var v in da.Net) da.Keo(v,v+Vector2.up*.006f);
            Assert.AreEqual(PhoiDa.CongDoan.Xong,da.Buoc);
            Assert.IsTrue(da.Khac.All(x => x));
            Assert.IsFalse(da.Keo(q,q+Vector2.right));
        }

        [Test] public void RaSoatPhaiSuaHetVaGiuLichSu()
        {
            var d = ND.G["ch3"];
            var gia = d["DOCS_1956_A"].Concat(d["DOCS_1956_B"]).Where(x => x["fake"].Co).ToArray();
            var ma = gia.Select(x => x["id"].S).ToList();
            var so = new RaSoat(ma.Concat(new[] { ma[0], "ma-cu" }));
            Assert.Greater(so.Con, 1);
            Assert.IsFalse(so.Sua("sai"));
            Assert.AreEqual(ma.Count, so.Con);
            foreach (var x in gia) Assert.IsTrue(so.Sua(x["fake"].S));
            Assert.AreEqual(0, so.Con);
            Assert.IsFalse(so.Sua("province"));
            Assert.AreEqual(gia.Length, ma.Count);
        }

        [Test] public void GhepHoSoCanDungCaNamVaDiaBan()
        {
            var so = new SoVanKho();
            Assert.AreEqual(3, so.Moc.Length);
            Assert.IsFalse(so.Ghep(null, null));
            Assert.IsFalse(so.Ghep(so.Moc[1], so.Moc[0]));
            Assert.IsFalse(so.Ghep(so.Moc[0], so.Moc[1]));
            Assert.AreEqual(0, so.So);
            foreach (var m in so.Moc) Assert.IsTrue(so.Ghep(m, m));
            Assert.IsTrue(so.Xong);
            Assert.IsFalse(so.Ghep(so.Moc[0], so.Moc[0]));
        }

        [Test] public void DauVanKhoCoMauDinhVaDungTiLe()
        {
            var mau = Resources.Load<GameObject>("VanKho/DauVanKho");
            Assert.IsNotNull(mau);
            var luoi = mau.GetComponentInChildren<MeshFilter>().sharedMesh;
            Assert.IsTrue(luoi.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Color));
            var o = UnityEngine.Object.Instantiate(mau);
            try
            {
                var hop = o.GetComponentInChildren<Renderer>().bounds;
                Assert.That(hop.size.y, Is.InRange(1.35f, 1.45f));
                Assert.That(hop.min.y, Is.EqualTo(0).Within(.01f));
            }
            finally { UnityEngine.Object.DestroyImmediate(o); }
        }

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
        [Test] public void HaiAuGiupSauBaLanSaiHoacBaGoiYCuaDungBuocDo()
        {
            t.VaoBuoc("ch2.station", "a"); t.Sai("ch2.station", "x"); t.Sai("ch2.station", "x"); Assert.IsFalse(t.NhoDuoc("ch2.station")); t.Sai("ch2.station", "x"); Assert.IsTrue(t.NhoDuoc("ch2.station"));
            t.VaoBuoc("ch2.station", "b"); Assert.IsFalse(t.NhoDuoc("ch2.station"), "sang bước mới thì đếm lại"); t.Sai("ch2.station", "y"); for (int i = 1; i <= 3; i++) t.GoiY("ch2.station", i); Assert.IsTrue(t.NhoDuoc("ch2.station")); t.Xong("ch2.station", 0, true); CollectionAssert.Contains(t.nhoHaiAu, "ch2.station");
        }
        [Test] public void BanLuuGiuNguyenVaTachTheoMa()
        {
            var a = PhienChoi.Mo("P01"); a.exp = 123; a.Xong("intro.flashlight"); PhienChoi.Luu(a); PhienChoi.Luu(a); Assert.AreEqual(0, PhienChoi.Mo("P02").xong.Count); var b = PhienChoi.Mo("P01"); Assert.AreEqual(a.exp, b.exp); CollectionAssert.AreEqual(a.xong, b.xong);
            File.WriteAllText(Path.Combine(thu, "luu-P02.json"), "{hỏng"); UnityEngine.TestTools.LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("Bản lưu hỏng")); Assert.AreEqual(0, PhienChoi.Mo("P02").exp);
        }
        /// <summary>Góp ý E5: game chỉ gửi số liệu về Supabase của nhóm, không gửi cho Unity</summary>
        [Test] public void KhongGuiSoLieuChoUnity() { Assert.IsFalse(UnityEditor.EngineDiagnostics.EngineDiagnosticsSettings.enabled, "Project Settings đang bật Engine Diagnostics"); Assert.IsFalse(UnityEditor.Analytics.AnalyticsSettings.enabled); }
        [Test] public void BuoiThucNghiemKhoaThuTha() { PhienChoi.Mo("P03"); var a = new TienDo { thuTha = true }; PhienChoi.Luu(a); Assert.IsFalse(PhienChoi.Mo("P03").thuTha); }
        [TestCase(" p01 ", "P01")] [TestCase("a", null)] [TestCase("Nguyễn", null)] [TestCase("a b", null)] public void ChuanHoaMa(string vao, string ra) => Assert.AreEqual(ra, PhienChoi.ChuanHoa(vao));

        /// <summary>Bản gửi nhóm chơi thử đọc màn dừng từ file; thiếu file hay file hỏng thì là bản đủ game</summary>
        [Test] public void BanThuDungDungMan()
        {
            var f = Path.Combine(thu, "ban-thu.json"); Assert.IsNull(PhienChoi.DocBanThu(f)); File.WriteAllText(f, "{\"dungSau\":\"ch2\"}"); Assert.AreEqual("ch2", PhienChoi.DocBanThu(f));
            CollectionAssert.Contains(ND.CacMan, "ch2"); Assert.AreNotEqual("", ND.G["banThu"]["loi"].S); File.WriteAllText(f, "hỏng"); Assert.IsNull(PhienChoi.DocBanThu(f));
        }
        [Test] public void NhatKyConNguyenSauKhiMoLai()
        {
            PhienChoi.Mo("P04"); var n = new NhatKy(thu); t.Ghi = n.Ghi; t.BatDau("ch2.station"); t.Sai("ch2.station", "lỗi \"lạ\""); n.Cat(); var m = new NhatKy(thu); Assert.AreEqual(2, m.ConLai); Assert.IsFalse(m.DaNoi);
            var d = J.Doc(File.ReadAllLines(Path.Combine(thu, "nhat-ky.jsonl"))[1]); Assert.AreEqual("P04", d["session_code"].S); Assert.AreEqual("attempt_fail", d["event_name"].S); Assert.AreEqual("lỗi \"lạ\"", d["payload"]["errorType"].S);
        }
        // ---------- Số liệu thực nghiệm (góp ý nhóm E) ----------
        static List<J> DongLog(string file) => File.ReadAllLines(file).Select(J.Doc).ToList();
        [Test] public void HaiMaChoHaiBoDuLieuRieng()
        {
            var n = new NhatKy(thu); foreach (var ma in new[] { "A01", "A02", "A01" }) { var a = PhienChoi.Mo(ma); a.Ghi = n.Ghi; a.GoiY("ch2.storm", 1); n.Cat(); }
            var m1 = DongLog(NhatKy.FileRieng(thu, "A01")); Assert.AreEqual(2, m1.Count); Assert.IsTrue(m1.All(d => d["session_code"].S == "A01")); Assert.AreEqual(1, DongLog(NhatKy.FileRieng(thu, "A02")).Count); Assert.AreEqual(3, n.ConLai);
        }
        [Test] public void ThoiGianLamCongDonQuaHaiLanMo()
        {
            var a = PhienChoi.Mo("A03"); a.BatDau("ch2.storm"); for (int i = 0; i < 3600; i++) a.Troi(1 / 60.0); PhienChoi.Luu(a);
            var b = PhienChoi.Mo("A03"); long ms = 0; b.Ghi = (s, _, c) => { if (s == "activity_end") ms = (long)J.Doc(c)["durationMs"].F; }; b.Troi(5); b.BatDau("ch2.storm"); b.Troi(60); b.Xong("ch2.storm"); Assert.AreEqual(120000, ms, 50); Assert.AreEqual(125, b.phienGiay, .05);
        }
        [Test] public void HetGioChiTinhKhiCoMa()
        {
            var a = PhienChoi.Mo("A04"); a.Troi(119); Assert.IsFalse(a.HetGio(2)); a.Troi(1); Assert.IsTrue(a.HetGio(2)); Assert.IsFalse(a.HetGio(0), "0 phút là không giới hạn"); PhienChoi.Luu(a); Assert.IsTrue(PhienChoi.Mo("A04").HetGio(2), "mở lại game không được thêm giờ");
            var td = PhienChoi.Mo((string)null); td.Troi(9999); Assert.IsFalse(td.HetGio(2)); foreach (var k in new[] { "tua", "loi", "dangGui", "thoat" }) Assert.AreNotEqual("", ND.G["hetGio"][k].S);
        }
        [Test] public void DocSoPhutCuaBuoi()
        {
            var f = Path.Combine(thu, "thuc-nghiem.json"); Assert.AreEqual(0, PhienChoi.DocPhut(f)); File.WriteAllText(f, "{\"phut\":2.5}"); Assert.AreEqual(2.5f, PhienChoi.DocPhut(f));
            File.WriteAllText(f, "hỏng"); UnityEngine.TestTools.LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("thuc-nghiem.json hỏng")); Assert.AreEqual(0, PhienChoi.DocPhut(f)); Assert.Greater(PhienChoi.DocPhut("Assets/StreamingAssets/thuc-nghiem.json"), 0);
        }
        [Test] public void GoiYGhiDuMoiLanVaBietAiGoi()
        {
            var c = new List<J>(); t.Ghi = (s, id, x) => { Assert.AreEqual("hint_shown", s); Assert.AreEqual(Game.Dao1B, id); c.Add(J.Doc(x)); }; t.GoiY(Game.Dao1B, 1); t.GoiY(Game.Dao1B, 2); t.GoiY(Game.Dao1B, 1, true); Assert.AreEqual(3, c.Count); Assert.IsTrue(c[2]["asked"].B); Assert.IsFalse(c[0]["asked"].B); Assert.AreEqual(3, t.SoGoiY(Game.Dao1B));
        }
        [Test] public void DongTinManHinhDau()
        {
            var thuBan = Game.CacTin("ch2").ToList(); Assert.AreEqual("Bản chơi thử: màn mở đầu và hai chương", thuBan[0]); Assert.IsFalse(thuBan.Any(x => x.Contains("33"))); CollectionAssert.Contains(thuBan, "Chuột kết hợp phím tắt"); Assert.AreEqual("Khoảng 33 phút", Game.CacTin(null).First());
        }
        [Test] public void NhipHinhKhongQua60() { Assert.AreEqual(60, CaiDat.NhipHinh(2, false)); Assert.AreEqual(60, CaiDat.NhipHinh(1, false)); Assert.AreEqual(30, CaiDat.NhipHinh(0, false)); Assert.AreEqual(30, CaiDat.NhipHinh(2, true)); }
        [Test] public void DoiTenCongTyKhongMatBanLuu()
        {
            var cu = Path.Combine(thu, "DefaultCompany", "HaiTrinhKy"); var moi = Path.Combine(thu, "HaiTrinhKy", "Moi"); Directory.CreateDirectory(cu); File.WriteAllText(Path.Combine(cu, "luu-P01.json"), "a"); PhienChoi.ChuyenBanCu(moi); Assert.AreEqual("a", File.ReadAllText(Path.Combine(moi, "luu-P01.json"))); Assert.IsTrue(File.Exists(Path.Combine(cu, "luu-P01.json")));
            File.WriteAllText(Path.Combine(moi, "luu-P01.json"), "b"); PhienChoi.ChuyenBanCu(moi); Assert.AreEqual("b", File.ReadAllText(Path.Combine(moi, "luu-P01.json")), "đã có bản mới thì không chép đè");
        }
        /// <summary>Bản thử không có giọng đọc (góp ý D1); mã giọng vẫn phải ổn định để sau này thu lại</summary>
        [Test] public void KhongConGiongDoc()
        {
            Assert.IsFalse(AssetDatabase.IsValidFolder("Assets/HaiTrinhKy/Audio/Voice"));
            var x = new Cau("narrator", "calm", "Hoàng Sa".Normalize(NormalizationForm.FormD)); Assert.AreEqual(ND.KhoaGiong(new Cau("narrator", "", "Hoàng Sa"), "a"), ND.KhoaGiong(x, "a"));
        }
        /// <summary>Mỗi thời một vai: đủ ba chân dung, có tên, và đồ của Thực tập sinh không lọt vào năm 1836 (góp ý C1)</summary>
        [Test] public void VaiTungThoiDuChanDung()
        {
            foreach (var m in new[] { "ch1", "ch2", "ch3", "ch4" })
            {
                var v = ND.G["vai"][m]; Assert.IsNotEmpty(v["ten"].S, m);
                foreach (var nt in new[] { "calm", "proud", "worried" }) Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/HaiTrinhKy/UI/Web/chan-dung/{v["anh"].S}-{nt}.png"), m + " " + nt);
            }
            Assert.IsFalse(AssetDatabase.GetDependencies("Assets/HaiTrinhKy/Scenes/Ch1B_DaoHoangSa.unity", true).Any(x => x.EndsWith("/ThucTapSinh.fbx")), "đảo năm 1836 còn Thực tập sinh mặc đồ hiện đại");
            Assert.AreEqual("ThuyThuHocViec", ThuyenVien.NguoiChoi);
        }
        /// <summary>Đảo năm 1836 là cồn cát: không cây to, không hoa, chỗ cao nhất chỉ vài mét (góp ý C6)</summary>
        [Test] public void DaoNam1836LaConCat()
        {
            var vat = J.Doc(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/HaiTrinhKy/Data/Ch1B/ch1b_vitri.json").text)["items"].Where(x => x["m"].S.StartsWith("Cay") || x["m"].S.StartsWith("Bui")).ToList();
            Assert.IsNotEmpty(vat); Assert.IsTrue(vat.All(x => x["s"][1].F <= (x["m"].S.StartsWith("Cay") ? .35f : 1)), "có cây to"); Assert.IsFalse(vat.Any(x => x["m"].S == "BuiHoa"));
            var dat = new DatDao(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/HaiTrinhKy/Data/Ch1B/dong-co-1b.bytes").bytes); int kho = 0, co = 0; for (float x = -60; x <= 60; x++) for (float z = -44; z <= 44; z++) { if (dat.cao.Sample(x, z) < .4f) continue; kho++; if (dat.Mat(x, z, 0) > .3f) co++; }
            Assert.Less(co / (float)kho, .25f, "cỏ phủ quá nhiều"); foreach (var t in new[] { "DaoLon", "DaoNho", "ConCat" }) Assert.Less(AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/HaiTrinhKy/Art/Models/{t}.fbx").GetComponentsInChildren<MeshRenderer>().Single(r => r.name == "Dat").bounds.max.y, 4, t + " có đồi");
        }
        [Test] public void CatDoanKhongMatChu() { foreach (var c in ND.G["cards"]["CARDS"]) { var d = Game.CatDoan(c["text"].S); Assert.IsTrue(d.All(x => x.Split(' ').Length <= 40)); Assert.IsFalse(d.Any(x => x.EndsWith("TP.")), "đừng ngắt giữa TP. và tên thành phố"); Assert.AreEqual(string.Join(" ", c["text"].S.Split(' ', StringSplitOptions.RemoveEmptyEntries)), string.Join(" ", d)); } }

        // ---------- Đoạn phim nối cảnh ----------
        [Test] public void MayQuayPhimDiQuaDungMocVaKhongGiat()
        {
            var m = new List<MocMay> { new(0, new(0, 1, -4), new(0, 1, 0), 44), new(2, new(1, 2, -2), new(0, 1, 1), 40), new(3, new(1.4f, 1.6f, 0), new(0, 1, 2), 36), new(6, new(0, 1.2f, 2), new(0, 1, 5), 30) };
            foreach (var k in m) { MocMay.Tinh(k.luc, m, out var c, out var n, out var goc); Assert.Less((c - k.cho).magnitude, 1e-3f); Assert.Less((n - k.nhin).magnitude, 1e-3f); Assert.AreEqual(k.goc, goc, 1e-3f); }
            const float dt = 1 / 60f; MocMay.Tinh(-1, m, out var truoc, out _, out _); var v0 = Vector3.zero; for (float t = 0; t < 7; t += dt) { MocMay.Tinh(t, m, out var c, out _, out _); var v = (c - truoc) / dt; Assert.Less((v - v0).magnitude, .35f, "giật ở giây " + t); truoc = c; v0 = v; }
        }
        [Test] public void PhuDePhimNoiDuoiNhauVaDuGioDoc()
        {
            var cau = ND.CacCau(ND.G["phim"]["matDien"]); Assert.AreEqual(3, cau.Count); var ds = KhungPhim.Xep(1.5f, cau); for (int i = 0; i < ds.Count; i++) { Assert.GreaterOrEqual(ds[i].Item2 - ds[i].Item1, 2); if (i > 0) Assert.Greater(ds[i].Item1, ds[i - 1].Item2); }
            Assert.IsNotEmpty(ND.G["phim"]["nhanh"].S); Assert.IsNotEmpty(ND.G["toanDo"]["sau"].S); Assert.AreEqual(4, ND.G["saBanBuoc"].Count());
        }
        [Test] public void CauDaNoiTrongPhimKhongLapLaiKhiVaoTram()
        {
            var phim = ND.CacCau(ND.G["narration"]["SCENE_ENTRY"]["ch2"]).Where(c => c.nguoi == "intern").Select(c => c.chu).ToList(); Assert.IsNotEmpty(phim, "phim sổ bão không có câu nào để nói");
            var vao = ND.LoiVao(ND.HoatDong("ch2.station"), true).Select(c => c.chu).ToList(); CollectionAssert.IsSubsetOf(phim, vao); Assert.IsNotEmpty(vao.Except(phim), "vào trạm rồi thì không còn câu nào");
        }

        // ---------- Lối chơi mới (Data/loi-choi-moi.json) ----------
        [Test] public void GopNoiDungGiuCuThemMoi()
        {
            var a = J.Gop(J.Doc("{\"x\":1,\"l\":[{\"id\":\"a\",\"v\":1},{\"id\":\"b\"}],\"s\":[1,2]}"), J.Doc("{\"y\":2,\"l\":[{\"id\":\"c\",\"_truoc\":\"b\"},{\"id\":\"a\",\"v\":5}],\"s\":[3]}"));
            Assert.AreEqual(1, a["x"].I); Assert.AreEqual(2, a["y"].I); Assert.AreEqual("a,c,b", string.Join(",", a["l"].Select(o => o["id"].S))); Assert.AreEqual(5, a["l"][0]["v"].I); Assert.AreEqual(1, a["s"].Count);
            var b = J.Gop(J.Doc("{\"s\":[1,2],\"r\":[{\"v\":1},{\"v\":2,\"w\":3}]}"), J.Doc("{\"s\":[],\"r\":{\"1\":{\"v\":9}}}")); Assert.AreEqual(0, b["s"].Count, "danh sách rỗng là xóa hết"); Assert.AreEqual(1, b["r"][0]["v"].I); Assert.AreEqual(9, b["r"][1]["v"].I); Assert.AreEqual(3, b["r"][1]["w"].I);
            Assert.Throws<System.FormatException>(() => J.Gop(J.Doc("[1]"), J.Doc("{\"4\":2}")), "sửa mục không có thì phải báo");
        }
        /// <summary>Góp ý nhóm A: thẻ nào cũng có nguồn, ghi chú phần hư cấu và ảnh; mở đúng lúc, mỗi thẻ một lần</summary>
        [Test] public void MuoiTamTheDuNguonVaGhiChu()
        {
            var the = ND.G["cards"]["CARDS"]; Assert.AreEqual(18, the.Count); Assert.IsNotEmpty(ND.G["cards"]["ghiChuTua"].S);
            foreach (var c in the)
            {
                string ma = "thẻ " + c["id"].I; foreach (var k in new[] { "title", "years", "text", "source", "ghiChu" }) Assert.IsNotEmpty(c[k].S, ma + " thiếu " + k); StringAssert.StartsWith("Nội dung thẻ là tư liệu. Hư cấu:", c["ghiChu"].S, ma);
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/HaiTrinhKy/UI/Web/the/" + (c["anh"].S is { Length: > 0 } a ? a : "the-" + c["id"].I) + ".png"), ma + " thiếu ảnh");
            }
            var mo = ND.G["scenes"]["SCENES"].SelectMany(m => m["activities"]).SelectMany(h => h["unlocks"]).Select(x => x.I).ToList(); CollectionAssert.AllItemsAreUnique(mo); foreach (int i in mo) Assert.That(i, Is.InRange(1, 18));
        }
        [Test] public void KhongConMocDaBo()
        {
            var s = string.Join("\n", new[] { ND.G["outro"], ND.G["cards"], ND.G["scenes"], ND.G["ch4Forum"], ND.G["loiChoi"], ND.G["progression"] }.SelectMany(MoiChu)); StringAssert.DoesNotContain("1490", s); StringAssert.DoesNotContain("48860 năm 1938", s);
            Assert.AreEqual(1686, ND.G["outro"]["TIMELINE_START"].I); foreach (var b in TramDung()["buoc"]) if (b["sang"].S != "") CollectionAssert.Contains(ND.G["archipelago"]["GROUP_LABELS"].Select(x => x["id"].S), b["sang"].S); Assert.IsNotEmpty(TramDung()["huCau"].S);
        }
        /// <summary>Mỗi hoạt động (trừ Chương 3 do người khác làm) có nhãn Tư liệu thật hay Tình huống mô phỏng; mã trong bảng nhãn phải có thật (thẩm định sử 1.2)</summary>
        [Test] public void HoatDongNaoCungCoNhan()
        {
            var n = ND.G["nhan"]; var ds = n["hoatDong"]; foreach (var a in ND.G["scenes"]["SCENES"].SelectMany(m => m["activities"]).Select(a => a["id"].S).Where(x => !x.StartsWith("ch3") && !x.Contains("memorial") && x is not (Game.Dao1B or "outro.summary" or "outro.pledge"))) Assert.IsTrue(ds.Has(a), a);
            foreach (var k in ds.Khoa) { Assert.IsNotEmpty(n[ds[k].S.TrimEnd('+')].S, k); if (!k.StartsWith("trang:")) Assert.IsNotEmpty(ND.HoatDong(k.Split(':')[0])["title"].S, k); }
            var dao = IslandContent.Load(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/HaiTrinhKy/Data/Ch1B/ch1b.json")).nhan; Assert.AreEqual(n["that"].S, dao.that); Assert.AreEqual(n["mo-phong"].S, dao.moPhong); Assert.AreEqual(n["phongDung"].S, dao.phongDung);
        }
        /// <summary>Trang tưởng niệm 1988: đúng câu đã duyệt, chỉ đúng đảo, không tính điểm hay thẻ (thẩm định sử mục 5)</summary>
        [Test] public void SaBanKhongConBiaKhongCoTuLieu() { var ds = ND.G["structures"]["STRUCTURES"].Select(x => x["id"].S).ToArray(); CollectionAssert.DoesNotContain(ds, "bia-truong-sa"); CollectionAssert.DoesNotContain(ds, "bia-hoang-sa"); CollectionAssert.Contains(ds, "bia-1956"); foreach (var id in SanKhau.MoNhom("tram-48860")) CollectionAssert.Contains(ds, id); }
        [Test] public void TrangTuongNiemKhongTinhDiem()
        {
            var c = ND.G["memorials"]["MEMORIALS"][1]; StringAssert.Contains("64 cán bộ, chiến sĩ", c["text"].S); StringAssert.DoesNotContain("vòng tròn", c["text"].S); var dao = ND.G["archipelago"]["ISLANDS"].First(x => x["id"].S == c["dao"].S); Assert.AreEqual("truong-sa", dao["group"].S);
            t.man = "ch4"; int exp = t.exp, the = t.the.Count; t.XongTuyChon("ch4.memorial1988", c["item"].S, true); Assert.AreEqual(exp, t.exp); Assert.AreEqual(the, t.the.Count);
        }
        /// <summary>Chữ đã bỏ theo bản thẩm định sử ngày 31/12/2026 không được lọt lại vào dữ liệu. Chương 3 (cả overlayDone và chu/records) có người khác sửa nên chưa xét; ch1Island là dữ liệu bản web, game không dùng.</summary>
        [Test] public void KhongConChuDaBoTheoThamDinh()
        {
            var bo = new[] { "gió nồm", "ghe bầu", "cọc mốc", "cọc gỗ", "gián đoạn", "chồng khít", "15/6/1938", "đơn vị thủy quân đặc trách", "hai trăm năm trước" }; var sai = new List<string>();
            void Xet(J x, string noi) { if (new[] { "ch3", "ch1Island", "/_", "overlayDone", "chu/records" }.Any(noi.Contains)) return; if (x.Count == 0) { foreach (var b in bo) if (x.S.ToLowerInvariant().Contains(b)) sai.Add($"{noi}: {b} | {x.S}"); return; } if (x.Khoa.Any()) foreach (var k in x.Khoa) Xet(x[k], noi + "/" + k); else { int i = 0; foreach (var c in x) Xet(c, noi + "/" + (c.Khoa.Any() && c["id"].S != "" ? c["id"].S : (i++).ToString())); } }
            Xet(ND.G, ""); Xet(ND.Chu, "chu"); Xet(J.Doc(File.ReadAllText("Assets/HaiTrinhKy/Data/Ch1B/ch1b.json")), "1b"); Assert.IsEmpty(sai, string.Join("\n", sai));
        }
        static IEnumerable<string> MoiChu(J x) => x.Count == 0 ? new[] { x.S } : x.SelectMany(MoiChu);
        static J TramDung() => ND.G["tram"]["dung"];
        /// <summary>Chương 1 kết ở tấm toàn đồ, không còn phần lập luận và phản đòn (góp ý G5)</summary>
        [Test] public void Chuong1DiTuHaiTrinhToiToanDo()
        {
            t.man = "ch1"; var thuTu = new List<string>(); for (var l = t.LamDuoc(); l.Count > 0; l = t.LamDuoc()) { thuTu.Add(l[0]); t.Xong(l[0]); }
            CollectionAssert.AreEqual(new[] { "ch1.voyage", "ch1.markers", "ch1.reef", "ch1.map1838" }, thuTu);
        }
        // ---------- Chương 2 ----------
        [Test] public void MoiCauDungTramCoDungMotToGiay()
        {
            var d = ND.G["tram"]["dung"]; var dung = d["buoc"].Select(x => x["dung"].S).ToList(); Assert.AreEqual(5, dung.Distinct().Count()); CollectionAssert.AreEquivalent(d["choGiay"].Khoa, d["giay"].Khoa); Assert.AreEqual(5, d["giay"].Khoa.Count(), "câu nào cũng chọn trong đủ năm tờ"); foreach (var y in dung) Assert.IsTrue(d["giay"].Has(y), y); foreach (var y in d["giay"].Khoa) Assert.IsNotEmpty(d["giay"][y]["vi"].S, y);
        }
        [Test] public void QuayLungVePhiaGioTayTraiChiTamBao()
        {
            Assert.AreEqual("E", DemBao.TamBao("N")); Assert.AreEqual("SE", DemBao.TamBao("NE")); Assert.AreEqual("S", DemBao.TamBao("E")); Assert.AreEqual("N", DemBao.TamBao("W")); var b = ND.G["tram"]["bao"];
            foreach (var v in b["vong"]) { float c = v["cap"].F; Assert.AreEqual(c < 7.5f ? "G7" : c < 9.5f ? "G9" : "GX", v["ma"].S); Assert.IsTrue(b["huong"].Has(v["gio"].S)); } int n = b["vong"].Count; Assert.AreEqual(2, n); Assert.AreEqual(n, b["vong"].Select(v => v["hinh"].I).Distinct().Count()); foreach (var k in new[] { "viec", "suCo", "noi" }) Assert.AreEqual(n, b[k].Count, k); Assert.Less(ND.HoatDong("ch2.storm")["minutes"].F, 4);
        }
        [Test] public void TimTamBaoCoBonHuongVaGiaiThichDungChoNham()
        {
            var b = ND.G["tram"]["bao"]; foreach (var v in b["vong"]) { var gio = v["gio"].S; var h = DemBao.BonHuong(gio); Assert.AreEqual(4, h.Distinct().Count()); Assert.AreEqual(1, h.Count(m => DemBao.LeSai(gio, m) == null)); CollectionAssert.AreEquivalent(new[] { "gio", "xuoi", "phai" }, h.Select(m => DemBao.LeSai(gio, m)).Where(x => x != null)); }
            foreach (var k in new[] { "gio", "xuoi", "phai" }) StringAssert.Contains("tay trái", b["saiTam"][k].S); Assert.AreEqual("gio", DemBao.LeSai("N", "N")); Assert.AreEqual("xuoi", DemBao.LeSai("N", "S")); Assert.AreEqual("phai", DemBao.LeSai("N", "W"));
        }
        [Test] public void QuayMayDeuTayThiPhatXongConGiuMaiThiKhong()
        {
            var b = ND.G["tram"]["bao"]; for (int k = 0; k < b["vong"].Count; k++) { var v = b["vong"][k]; var m = new KimDien(null, v["vung"].F, v["can"].F, k); float t = 0; bool quay = false; for (; t < b["giay"].F && m.Xong < 1; t += 1 / 60f) { if ((int)(t * 60) % 9 == 0) quay = m.Dien < m.Tam; m.Khung(1 / 60f, quay); } Assert.Less(t, 25, "đợt " + (k + 1)); m = new KimDien(null, v["vung"].F, v["can"].F, k); for (int i = 0; i < 60 * 30; i++) m.Khung(1 / 60f, true); Assert.Less(m.Xong, 1, "giữ mãi đợt " + (k + 1)); }
        }
        [Test] public void GiuDayQuaBaDotGioKhiGiuDungLuc()
        {
            var d = new GiuDay(); float t = 0; for (; t < 60 && !d.Xong; t += 1 / 60f) d.Khung(1 / 60f, d.DangGiat); Assert.IsTrue(d.Xong); Assert.Less(t, 16); d = new GiuDay(); for (int i = 0; i < 60 * 40; i++) d.Khung(1 / 60f, false); Assert.AreEqual(0, d.Dot, "không giữ thì gió giật lại, không thua"); Assert.LessOrEqual(d.Nghieng, 1);
        }
        [Test] public void HopDuChoChoBonGiayToVaMoiMonCoLoiGiaiThich()
        {
            var d = ND.G["ch2"]; Assert.AreEqual(d["BOX_COLS"].I * d["BOX_ROWS"].I, d["BOX_ITEMS"].Where(x => x["evidence"].B).Sum(x => x["w"].I), "bốn món giấy tờ vừa khít, mang đồ dùng thì phải bỏ bớt giấy"); foreach (var x in d["BOX_ITEMS"]) Assert.IsNotEmpty(ND.G["tram"]["hop"]["mon"][x["id"].S].S); foreach (var r in d["RUMORS"]) Assert.IsTrue(d["BOX_ITEMS"].Any(x => x["evidence"].B && x["id"].S == r["evidence"].S)); Assert.AreEqual(4, ND.G["tram"]["sua"]["cho"].Count);
        }
        [Test] public void ThanhNamDungOMocNaoCungCachDeu()
        {
            var m = ND.G["outro"]["TIMELINE_MARKS"]; for (int i = 0; i < m.Count; i++) Assert.AreEqual(m[i]["year"].I, ThanhThoiGian.NamTai(i * 100)); for (int v = 1; v <= (m.Count - 1) * 100; v++) Assert.GreaterOrEqual(ThanhThoiGian.NamTai(v), ThanhThoiGian.NamTai(v - 1));
        }
        [Test] public void MoiKyTuTrongGameDeuCoPhong()
        {
            const string G = "Assets/HaiTrinhKy/"; var co = new HashSet<char>(); var can = new Dictionary<char, string>(); UnityEngine.TextCore.LowLevel.FontEngine.InitializeFontEngine();
            foreach (var f in new[] { "Data/loi-choi-moi.json", "Data/chu-chuong.json", "Data/sa-ban.json", "Data/Web/noi-dung.json", "Data/Ch1B/ch1b.json" }) foreach (char c in File.ReadAllText(G + f)) if (c > 127) can[c] = f;
            foreach (var f in Directory.GetFiles(G + "Scripts", "*.cs", SearchOption.AllDirectories)) foreach (var d in File.ReadLines(f)) { var s = d.TrimStart(); if (s.StartsWith("//") || s.StartsWith("///")) continue; foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(s, "\"[^\"]*\"")) foreach (char c in m.Value) if (c > 127) can[c] = f; }
            foreach (var ten in new[] { "BeVietnamPro-Regular", "KyHieu" }) { UnityEngine.TextCore.LowLevel.FontEngine.LoadFontFace(AssetDatabase.LoadAssetAtPath<Font>(G + $"Fonts/{ten}.ttf"), 90); foreach (var c in can.Keys) if (UnityEngine.TextCore.LowLevel.FontEngine.TryGetGlyphIndex(c, out var g) && g > 0) co.Add(c); }
            var thieu = can.Where(x => !co.Contains(x.Key) && x.Key != '\uFEFF' && !char.IsSurrogate(x.Key)).Select(x => $"{x.Key} U+{(int)x.Key:X4} ({x.Value})").ToList(); Assert.IsEmpty(thieu, "thêm vào Tools/dung-ky-hieu.py: " + string.Join(", ", thieu));
            var p = AssetDatabase.LoadAssetAtPath<UnityEngine.UIElements.PanelSettings>(G + "Settings/GiaoDien.asset"); Assert.IsNotNull(p.textSettings, "GiaoDien.asset chưa gắn phông dự phòng"); var kh = p.textSettings.fallbackFontAssets.FirstOrDefault(x => x && x.name == "KyHieu"); Assert.IsNotNull(kh); Assert.AreEqual(UnityEngine.TextCore.Text.AtlasPopulationMode.Dynamic, kh.atlasPopulationMode, "phông tĩnh thì ✓ ✗ ▸ vẽ ra khoảng trống"); Assert.IsNotNull(kh.sourceFontFile);
        }
        [Test] public void KhongConChuGenZTrongGame()
        {
            foreach (var c in ND.G["characters"]["CHARACTERS"]) StringAssert.DoesNotContain("Gen Z", c["name"].S); foreach (var c in ND.G["scenes"]["SCENES"]) StringAssert.DoesNotContain("Gen Z", c["role"].S);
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
        /// <summary>Góp ý G3: chơi được chỉ bằng chuột. Nhấp lần lượt các điểm trên mặt nước là qua hết ba chặng, không cần phím nào.</summary>
        [Test] public void LaiGheChiBangChuot()
        {
            var g = Ghe(); int nhap = 0; for (int i = 0; i < 60 * 300; i++)
            {
                if (g.pha == LaiGhe.Pha.Chay && g.diem == null) { float t = g.Tai; var p = g.Nay.duong.Where(q => q.y > t + 8).Append(new(LaiGhe.XLuong[g.LuongSau], LaiGhe.Ran - 20)).Append(new(LaiGhe.XLuong[g.LuongSau], LaiGhe.Ran + 24)).Append(new(0, LaiGhe.Chang + 20)).First(q => q.y > t + 8); g.LaiToi(p.x, p.y); nhap++; }
                g.Buoc(1 / 60f); if (g.pha == LaiGhe.Pha.Cho) { if (g.chang == 2) break; g.DiTiep(); Assert.IsNull(g.diem, "sang chặng mới thì quên điểm cũ"); }
            }
            Assert.AreEqual(2, g.chang); Assert.AreEqual(LaiGhe.Pha.Cho, g.pha); Assert.AreEqual(0, g.dung, "không mắc cạn"); Assert.Less(nhap, 30);
        }
        /// <summary>Góp ý G4: các mảnh xé ghép lại vừa kín tờ giấy, không hở không đè</summary>
        [Test] public void ManhGiayGhepLaiVuaKinToGiay()
        {
            foreach (int so in new[] { 3, 4 }) for (int hat = 0; hat < 60; hat++)
            {
                var m = GhepManh.Xe(so, hat); Assert.AreEqual(so, m.Length); float tong = 0; foreach (var p in m) { var c = GhepManh.Tam(p); for (int i = 0; i < p.Count; i++) { var a = p[i] - c; var b = p[(i + 1) % p.Count] - c; float s = (a.x * b.y - a.y * b.x) / 2; Assert.GreaterOrEqual(s, 0, $"mảnh lõm quá, hạt {hat}"); tong += s; } } Assert.AreEqual(1, tong, 1e-3f);
            }
        }
        [Test] public void DungTramDuBaViecTrongThietKe()
        {
            var d = ND.G["tram"]["dung"]; Assert.That(d["manh"]["patenotre"].I, Is.InRange(3, 4)); Assert.IsFalse(d["giay"].Has("phap-thanh"), "Công ước 1887 chỉ để tham khảo thêm"); foreach (var b in d["buoc"].Where(b => b["them"].S != "")) Assert.IsNotEmpty(d["them"][b["them"].S]["chu"].S); foreach (var ma in d["manh"].Khoa.Append(d["soi"]["to"].S)) { Assert.IsTrue(d["giay"].Has(ma)); Assert.IsNotNull(Resources.Load<Texture2D>("PhieuTram/" + ma)); }
            Assert.AreEqual(3, d["soi"]["mau"].Count); foreach (var m in d["soi"]["mau"]) Assert.IsNotNull(Resources.Load<Texture2D>("MauVat/" + m["ma"].S), m["ma"].S); StringAssert.Contains("hư cấu", d["soi"]["huCau"].S);
            foreach (var b in d["buoc"].Where(b => b["noi"].S != "")) Assert.IsTrue(d["tinh"].Has(b["noi"].S)); Assert.IsTrue(d["buoc"].All(b => b["thuTu"].B == (b["sang"].S != "")), "ba mốc hành chính xếp theo thứ tự năm");
            CollectionAssert.AreEqual(new[] { "1932", "1933", "1938" }, d["buoc"].Where(b => b["sang"].S != "").Select(b => d["giay"][b["dung"].S]["nam"].S));
        }
        [Test] public void BeLaiBangPhimThiBoDiemVuaNhap() { var g = Ghe(); g.LaiToi(30, 60); g.trai = true; g.Buoc(1 / 60f); Assert.IsNull(g.diem); }
        [Test] public void NhapMatNuocThiGheTroiToiDo()
        {
            var t = ThaDo.VanhRan(ND.G["doRan"]); foreach (float x in new[] { -30f, 22f, 0 }) { t.dich = x; for (int i = 0; i < 60 * 8; i++) t.Buoc(1 / 60f); for (int i = 0; i < 60 * 12; i++) { t.Buoc(1 / 60f); Assert.AreEqual(x, t.x, ThaDo.NuaMom / 3, "tới nơi rồi thì ghì lại, không trôi"); } }
            t.dich = 40; t.lai = -1; t.Buoc(1 / 60f); Assert.IsNull(t.dich, "bấm phím thì theo phím");
        }
        [Test] public void XoayNuocHatGheRaChuKhongGiuLai() { var g = Ghe(1); var o = g.Nay.xoay[0]; g.x = o.x + 6; g.d = g.Dau + o.d; bool hat = false; for (int i = 0; i < 60 * 25 && g.Tai < LaiGhe.Ran - 10; i++) { g.Buoc(1 / 60f); hat |= g.vua == LaiGhe.Vua.Xoay; g.vua = LaiGhe.Vua.Khong; } Assert.IsTrue(hat || g.Tai > o.d + o.r); Assert.Greater(Vector2.Distance(new(g.x, g.Tai), new(o.x, o.d)), o.r * .5f); }

        /// <summary>Qua rạn cuối, đứng đâu trong luồng và mũi hướng nào ghe cũng tự lượn êm vào bến: không nhảy chỗ, không bẻ gắt, không đè lên đảo</summary>
        [Test] public void QuaRanCuoiGheTuTapVaoBen()
        {
            var ben = Ghe(2).Nay.ben; Assert.IsTrue(ben.HasValue, "chặng 3 chưa có bến"); Assert.IsNull(Ghe(0).Nay.ben); Assert.IsNull(Ghe(1).Nay.ben); var dao = ND.G["haiTrinh"]["chang"][2]["dao"];
            foreach (float lech in new[] { -7.5f, -4, 0, 4, 7.5f }) foreach (float mui in new[] { -.6f, 0, .6f })
            {
                var g = Ghe(2); g.x = LaiGhe.XLuong[g.LuongSau] + lech; g.d = g.Dau + LaiGhe.Ran + 5.95f; g.toc = 9; g.huong = mui; g.Buoc(1 / 60f); Assert.AreEqual(LaiGhe.Pha.Cap, g.pha); int khung = 0;
                while (g.pha == LaiGhe.Pha.Cap && khung++ < 60 * 20)
                {
                    float x = g.x, d = g.d, h = g.huong; g.Buoc(1 / 60f); Assert.Less(Vector2.Distance(new(x, d), new(g.x, g.d)), .5f, "ghe nhảy chỗ"); if (khung > 1) Assert.Less(Mathf.Abs(Mathf.DeltaAngle(h * Mathf.Rad2Deg, g.huong * Mathf.Rad2Deg)), 2.5f, $"bẻ lái gắt, x {x:F0} d {d - g.Dau:F0}");
                    foreach (var o in dao) Assert.Greater(Vector2.Distance(new(o["x"].F, o["d"].F), new(g.x, g.Tai)), o["r"].F + 2, "ghe đè lên đảo");
                }
                Assert.AreEqual(LaiGhe.Pha.Cho, g.pha); Assert.Less(khung, 60 * 12, "cặp bến lâu quá"); Assert.AreEqual(ben.Value.x, g.x, .05f); Assert.AreEqual(ben.Value.y, g.Tai, .05f); Assert.AreEqual(ben.Value.z * Mathf.Rad2Deg, g.huong * Mathf.Rad2Deg, 1.5f); Assert.AreEqual(1, g.capBen);
            }
        }
        /// <summary>Sa bàn chương 2 phải cùng trời với hòn đảo sắp vào: chỉ Đêm bão mới mưa</summary>
        [Test] public void TroiSaBanKhopVoiCanhSapVao()
        {
            var khi = (System.Collections.IDictionary)typeof(SanKhau).GetField("CacKhi", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).GetValue(null); bool Bao(string ten) { Assert.IsTrue(khi.Contains(ten), ten); var k = khi[ten]; return (bool)k.GetType().GetField("bao").GetValue(k); }
            foreach (var id in ND.Man("ch2")["activities"].Select(a => a["id"].S)) { var h = Game.TaoHoatDong(id); Assert.IsTrue(h.TroiSaBan.HasValue, id); var (tu, toi, chu) = h.TroiSaBan.Value; Assert.AreEqual(Bao(h.Khi), Bao(toi), id); Bao(tu); if (tu != toi) Assert.IsNotEmpty(chu, id); }
        }
        /// <summary>Game đổi tầm bóng đổ lúc ở sa bàn và trong phòng; dừng Play phải trả lại, nếu không cảnh ngoài trời mở lên mất bóng ở xa</summary>
        [Test] public void MoiTroiDeuCoKhongKhi() { foreach (var t in DaoTram.CacTroi.Concat(new[] { "phong", "phongToi", "saBan", "saBanToi", "dao1B" })) CollectionAssert.Contains(AnhSang.CacVe, t, "AnhSang.Cac thiếu trời này nên cảnh giữ màu của cảnh trước"); }
        [Test] public void TiaSangDaGanVaoBoVe() { var t = AssetDatabase.LoadAllAssetsAtPath("Assets/Settings/PC_Renderer.asset").FirstOrDefault(x => x && x.name == "TiaSang"); Assert.IsNotNull(t, "PC_Renderer chưa có TiaSang"); var o = new SerializedObject(t); Assert.IsNotNull(o.FindProperty("shader").objectReferenceValue, "TiaSang mất shader thì bản build không có tia nắng"); Assert.IsTrue(o.FindProperty("m_Active").boolValue); }
        [Test] public void TamBongDoConDungTamNgoaiTroi() => Assert.AreEqual(170, new SerializedObject(AssetDatabase.LoadMainAssetAtPath("Assets/HaiTrinhKy/Settings/HTK_RP.asset")).FindProperty("m_ShadowDistance").floatValue);
        /// <summary>Nhịp lắc của cỏ không được nhân thời gian với sức gió đang đổi: pha sẽ nhảy, cỏ rung bần bật</summary>
        [Test] public void NhipCoKhongPhuThuocSucGioDangDoi()
        {
            var s = File.ReadAllText("Assets/HaiTrinhKy/Shaders/HTKDao.hlsl"); int i = s.IndexOf("float nhip ="); Assert.Greater(i, 0); StringAssert.DoesNotContain("_HTKGio.z", s[i..s.IndexOf(';', i)]); StringAssert.DoesNotContain("* m", s[i..s.IndexOf(';', i)]);
        }
        [Test] public void CoThuaDanTheoKhoangCach()
        {
            foreach (bool hoa in new[] { false, true }) { float truoc = 9; for (float d = 0; d <= 120; d += 2) { float k = DongCo.ConLai(d, 120, hoa); Assert.LessOrEqual(k, truoc); Assert.Greater(k, .3f); truoc = k; } Assert.GreaterOrEqual(DongCo.ConLai(0, 120, hoa), 1); }
        }
        /// <summary>Khối biển cắt: C# và shader dùng chung độ dày khối và số mẫu đáy</summary>
        [Test] public void SoLieuKhoiBienCatTrungVoiShader()
        {
            var s = File.ReadAllText("Assets/HaiTrinhKy/Shaders/HTKCat.hlsl"); StringAssert.Contains($"return lerp({MatCat.Khoi},", s); StringAssert.Contains($"_MCSauDay[{MatCat.SoMau}]", s); StringAssert.Contains($"* {MatCat.SoMau - 1}; int i = min((int)u, {MatCat.SoMau - 2})", s);
        }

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
        [Test] public void ChoiThuDuMoiHoatDong()
        {
            var ma = System.Text.RegularExpressions.Regex.Matches(System.IO.File.ReadAllText("Assets/HaiTrinhKy/Editor/ChoiThu.cs"), "=> Vao\\(\"(.+?)\"\\)").Select(x => x.Groups[1].Value).ToList(); CollectionAssert.AllItemsAreUnique(ma);
            foreach (var x in ma) Assert.IsNotNull(TienDo.NhayToi(x), x + " không vào được"); foreach (var m in ND.CacMan) { Assert.Contains(m, ma); foreach (var a in ND.Man(m)["activities"]) Assert.Contains(a["id"].S, ma, "menu Chơi thử thiếu"); }
        }
        [Test] public void VanhRanCoDuSauMomThaTrungDuoc()
        {
            var d = ND.G["doRan"]; Assert.AreEqual(HinhBien.DiemDo().Count, d["mom"].Count); var t = ThaDo.VanhRan(d); foreach (var m in d["mom"]) { Assert.AreEqual(ThaDo.Vua.Cham, ThaTai(t, m[0].F)); Assert.Less(t.ketQua, 5); Assert.LessOrEqual(Mathf.Abs(m[0].F), t.rong); }
        }
    }
}
