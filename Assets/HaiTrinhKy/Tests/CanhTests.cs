using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HTK.Tests
{
    /// <summary>Những chỗ hình và luật chơi phải khớp nhau: sóng, đáy biển, đảo trên đường ghe, viền sáng, chuyển cảnh</summary>
    public class CanhTests
    {
        const string Goc = "Assets/HaiTrinhKy/"; static string Chu(string f) => AssetDatabase.LoadAssetAtPath<TextAsset>(Goc + "Data/" + f).text;
        [SetUp] public void Truoc() => ND.Nap(Chu("Web/noi-dung.json"), Chu("chu-chuong.json"), Chu("loi-choi-moi.json"), Chu("sa-ban.json"));

        [Test] public void CacCanhDungChungChanDung()
        {
            foreach (var file in Directory.GetFiles(Goc + "Scenes", "*.unity"))
            {
                var scene = EditorSceneManager.OpenPreviewScene(file.Replace('\\', '/'));
                try
                {
                    foreach (var root in scene.GetRootGameObjects())
                    {
                        foreach (var game in root.GetComponentsInChildren<Game>(true))
                        {
                            foreach (string key in new[] { "gio-a", "cai-thuyen" })
                            foreach (string expr in new[] { "calm", "proud", "worried" })
                            {
                                string name = $"chan-dung/{key}-{expr}";
                                int i = System.Array.IndexOf(game.anhTen, name);
                                Assert.GreaterOrEqual(i, 0, file + " " + name);
                                Assert.AreEqual(Goc + "UI/Web/" + name + ".png", AssetDatabase.GetAssetPath(game.anh[i]), file);
                            }
                        }
                        foreach (var island in root.GetComponentsInChildren<IslandUI>(true))
                        {
                            foreach (var (face, expr) in new[] { (island.faceCalm, "calm"), (island.faceProud, "proud"), (island.faceWorried, "worried") })
                                Assert.AreEqual(Goc + $"UI/Web/chan-dung/cai-thuyen-{expr}.png", AssetDatabase.GetAssetPath(face), file);
                        }
                    }
                }
                finally { EditorSceneManager.ClosePreviewScene(scene); }
            }
        }

        [Test] public void SongTinhOMayTrungVoiShader()
        {
            var khoi = Regex.Match(File.ReadAllText(Goc + "Shaders/HTKNuoc.hlsl"), @"SONG_LON\[4\]\s*=\s*\{(.+?)\};").Groups[1].Value; var hlsl = Regex.Matches(khoi, @"-?\d*\.\d+").Select(m => float.Parse(m.Value, CultureInfo.InvariantCulture)).ToArray();
            var cs = ((Vector4[])typeof(SongBien).GetField("Lon", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null)).SelectMany(v => new[] { v.x, v.y, v.z, v.w }).ToArray(); CollectionAssert.AreEqual(cs, hlsl);
        }
        [Test] public void GheNamDungTrenMatSong()
        {
            for (int i = 0; i < 40; i++) { var p = new Vector3(i * 3.7f, 0, i * -2.3f); var (cao, phap) = SongBien.Thuyen(p, Vector3.forward, i * .4f, 1); Assert.Less(Mathf.Abs(cao - SongBien.Cao(p, i * .4f)), .3f); Assert.Greater(phap.y, .9f); Assert.AreEqual(0, SongBien.Thuyen(p, Vector3.forward, i * .4f, 0).cao, 1e-5f); }
        }
        [Test] public void DayBienNhoLenODaVaSauOChoTrong()
        {
            var d = new DayBien(0); Assert.AreEqual(-14, d.Cao(0, -60)); d.Da(0, -60, 6); d.Luong(34, -150, 9, 3.5f); Assert.Greater(d.Cao(0, -60), -1); Assert.Less(d.Cao(0, -60), 0); Assert.AreEqual(-3.5f, d.Cao(34, -150), .6f); Assert.AreEqual(-14, d.Cao(90, -20));
        }
        /// <summary>Đảo là hình tròn bán kính r, chỉ để ngắm: không được chắn đường ghe hay ba luồng qua rạn</summary>
        [Test] public void DaoKhongChanDuongGhe()
        {
            foreach (var c in ND.G["haiTrinh"]["chang"])
            {
                Assert.Greater(c["dao"].Count, 0); foreach (var o in c["dao"])
                {
                    float x = o["x"].F, d = o["d"].F, r = o["r"].F; Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<GameObject>($"{Goc}Art/Prefabs/{o["mau"].S}.prefab"), o["mau"].S); foreach (var v in o["vat"]) Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<GameObject>($"{Goc}Art/Prefabs/{v["ten"].S}.prefab"), v["ten"].S);
                    foreach (var p in c["duong"]) Assert.Greater(Vector2.Distance(new(x, d), new(p[0].F, p[1].F)), r + 5, "đảo đè đường ghe"); foreach (float l in LaiGhe.XLuong) Assert.Greater(Vector2.Distance(new(x, d), new(l, LaiGhe.Ran)), r + LaiGhe.NuaLuong, "đảo chắn luồng");
                }
            }
        }
        /// <summary>Cuối hải trình ghe cập vào chính hòn đảo của 1B: cùng cây cầu gỗ, cùng chỗ đậu; và chiếc tàu ngoài khơi 1B là tàu nước ngoài, không phải ghe bầu</summary>
        [Test] public void GheCapDungDaoVaCauGoCua1B()
        {
            var dao = AssetDatabase.LoadAssetAtPath<GameObject>(Goc + "Art/Prefabs/" + ND.G["haiTrinh"]["chang"][2]["daoBen"].S + ".prefab"); Assert.IsNotNull(dao); Transform cho = dao.transform.Find("ChoGhe"), cau = dao.transform.Find("CauGo"); Assert.IsNotNull(cho); Assert.IsNotNull(cau);
            var canh = EditorSceneManager.OpenPreviewScene(Goc + "Scenes/Ch1B_DaoHoangSa.unity");
            try
            {
                var goc = canh.GetRootGameObjects(); var ig = goc.Select(g => g.GetComponentInChildren<IslandGame>(true)).First(x => x); var cau1B = goc.SelectMany(g => g.GetComponentsInChildren<Transform>(true)).First(t => t.name == "CauGo"); Vector3 a = cau1B.position - ig.boats[0].transform.position, b = cau.localPosition - cho.localPosition;
                Assert.Less(Vector2.Distance(new(a.x, a.z), new(b.x, b.z)), .05f, "cầu gỗ và chỗ ghe đậu lệch nhau giữa hải trình và 1B"); Assert.Less(Quaternion.Angle(ig.boats[0].transform.rotation, cho.localRotation), 1); Assert.AreEqual("TauNuocNgoai", ig.shipPrefab.name);
            }
            finally { EditorSceneManager.ClosePreviewScene(canh); }
        }
        /// <summary>Đổi GameBuilder mà chỉ dựng lại cảnh Game thì chơi thử từ cảnh riêng của từng màn sẽ thiếu đồ rồi kẹt giữa chừng</summary>
        [Test] public void CanhRiengTungManDuDoNhuCanhGame()
        {
            string[] Do(string duong)
            {
                var canh = EditorSceneManager.OpenPreviewScene(duong);
                try { var sk = canh.GetRootGameObjects().Select(g => g.GetComponentInChildren<SanKhau>(true)).FirstOrDefault(x => x); if (!sk) return null; Assert.IsFalse(sk.doDao.Any(o => !o), duong + " có món đồ bị mất"); return sk.doDao.Select(o => o.name).OrderBy(x => x, System.StringComparer.Ordinal).ToArray(); }
                finally { EditorSceneManager.ClosePreviewScene(canh); }
            }
            var game = Do(Goc + "Scenes/Game.unity"); CollectionAssert.Contains(game, ND.G["haiTrinh"]["chang"][2]["daoBen"].S); int n = 0;
            foreach (var d in Directory.GetFiles(Goc + "Scenes", "*.unity")) if (Do(d.Replace('\\', '/')) is { } co) { n++; CollectionAssert.AreEqual(game, co, d + " chưa dựng lại: menu Hải Trình Ký > Dựng lại cảnh"); }
            Assert.GreaterOrEqual(n, 7);
        }
        /// <summary>Phải có lý do mới đi soi ba tủ kính: ba đốm sáng, lời dẫn về cuốn sổ, hai câu của thực tập sinh</summary>
        [Test] public void PhimBaDomCoLoiDanVaoViecSoiDen()
        {
            var cau = ND.CacCau(ND.G["phim"]["baDom"]); CollectionAssert.AreEqual(new[] { "intern", "narrator", "intern" }, cau.Select(c => c.nguoi)); StringAssert.Contains("bốn thế hệ", cau[1].chu); StringAssert.Contains("tủ kính", cau[2].chu); StringAssert.Contains("đốm sáng", ND.G["quests"]["ACTIVITY_QUEST"]["intro.flashlight"].S);
        }
        [Test] public void MoiChoCoViecDeuCoVienSang()
        {
            int dem = 0; foreach (var f in Directory.GetFiles(Goc + "Scripts/Chuong", "*.cs"))
            {
                var s = File.ReadAllText(f); foreach (Match m in Regex.Matches(s, @"new Diem\s*\{")) { int i = m.Index + m.Length, mo = 1; while (mo > 0) { if (s[i] == '{') mo++; else if (s[i] == '}') mo--; i++; } dem++; StringAssert.Contains("vien =", s[m.Index..i], Path.GetFileName(f)); }
            }
            Assert.Greater(dem, 8);
        }
        [Test] public void VaoKyUcCoDuLoiVaTrangNhatKy()
        {
            var loi = ND.Nhip("thachThucXong"); Assert.IsTrue(loi.Any(c => c.nguoi == "phanBien")); Assert.AreEqual("narrator", loi[^1].nguoi, "câu cuối là phụ đề của đoạn phim"); Assert.IsNotEmpty(ND.G["phim"]["nhanh"].S);
            // Chơi thử từ đầu Chương 1 vẫn phải đọc nhật ký sau đoạn phim; vào giữa chương thì coi như đã đọc
            Assert.IsFalse(TienDo.NhayToi("ch1.thachThuc").daDocNhatKy.Contains("ch1")); Assert.IsTrue(TienDo.NhayToi("ch1.voyage").daDocNhatKy.Contains("ch1"));
        }
        [Test] public void ShaderChuyenCanhVaVienSangCoTrongBanBuild() { foreach (var s in new[] { "HTKSongPhu", "HTKVien", "HTKKhacGo", "HTKTiaChieu", "HTKVetSang", "HTKDaiBay", "HTKMatSong" }) { var x = Resources.Load<Shader>(s); Assert.IsNotNull(x, s); Assert.IsTrue(x.isSupported, s); } }
        [Test] public void CuonSoMoDuocCoOMoiCanhCoPhong()
        {
            // Đọc thẳng file cảnh: mở cảnh trong lúc test sẽ đụng cảnh người khác đang sửa
            var ma = AssetDatabase.AssetPathToGUID(Goc + "Scripts/SanKhau/MoKyUc.cs"); var co = new List<string>(); foreach (var f in Directory.GetFiles(Goc + "Scenes", "*.unity")) { var s = File.ReadAllText(f); if (s.Contains(AssetDatabase.AssetPathToGUID(Goc + "Scripts/SanKhau/PhongLuuTru.cs"))) { StringAssert.Contains(ma, s, f + " chưa có SoMo, dựng lại cảnh"); co.Add(f); } } Assert.IsTrue(co.Any(x => x.EndsWith("Game.unity")));
        }
    }
}
