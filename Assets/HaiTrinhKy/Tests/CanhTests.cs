using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace HTK.Tests
{
    /// <summary>Những chỗ hình và luật chơi phải khớp nhau: sóng, đáy biển, đảo trên đường ghe, viền sáng, chuyển cảnh</summary>
    public class CanhTests
    {
        const string Goc = "Assets/HaiTrinhKy/"; static string Chu(string f) => AssetDatabase.LoadAssetAtPath<TextAsset>(Goc + "Data/" + f).text;
        [SetUp] public void Truoc() => ND.Nap(Chu("Web/noi-dung.json"), Chu("chu-chuong.json"), Chu("loi-choi-moi.json"), Chu("sa-ban.json"));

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
        [Test] public void ShaderChuyenCanhVaVienSangCoTrongBanBuild() { foreach (var s in new[] { "HTKSongPhu", "HTKVien" }) { var x = Resources.Load<Shader>(s); Assert.IsNotNull(x, s); Assert.IsTrue(x.isSupported, s); } }
        [Test] public void CuonSoMoDuocCoOMoiCanhCoPhong()
        {
            // Đọc thẳng file cảnh: mở cảnh trong lúc test sẽ đụng cảnh người khác đang sửa
            var ma = AssetDatabase.AssetPathToGUID(Goc + "Scripts/SanKhau/MoKyUc.cs"); var co = new List<string>(); foreach (var f in Directory.GetFiles(Goc + "Scenes", "*.unity")) { var s = File.ReadAllText(f); if (s.Contains(AssetDatabase.AssetPathToGUID(Goc + "Scripts/SanKhau/PhongLuuTru.cs"))) { StringAssert.Contains(ma, s, f + " chưa có SoMo, dựng lại cảnh"); co.Add(f); } } Assert.IsTrue(co.Any(x => x.EndsWith("Game.unity")));
        }
    }
}
