using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using HTK.EditorTools;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HTK.Tests
{
    /// <summary>Đồ vật phải là một ở mọi cảnh, không chồng mặt, không hở; hiệu ứng chương 2 đúng với luật bão và mã Morse</summary>
    public class DoVatTests
    {
        const string Goc = "Assets/HaiTrinhKy/"; static string Chu(string f) => AssetDatabase.LoadAssetAtPath<TextAsset>(Goc + "Data/" + f).text; static GameObject Mau(string ten) => AssetDatabase.LoadAssetAtPath<GameObject>(Goc + "Art/Prefabs/" + ten + ".prefab");
        static string Ma(string duong) => AssetDatabase.AssetPathToGUID(Goc + duong); static readonly string Game = File.ReadAllText(Goc + "Scenes/Game.unity");
        [SetUp] public void Truoc() => ND.Nap(Chu("Web/noi-dung.json"), Chu("chu-chuong.json"), Chu("loi-choi-moi.json"), Chu("sa-ban.json"));
        static Bounds Khung(IEnumerable<Renderer> r) { var ds = r.ToList(); var b = ds[0].bounds; foreach (var x in ds) b.Encapsulate(x.bounds); return b; }

        [Test] public void NamPhieuCoAnhRiengDungTiLe()
        {
            var ds = ND.G["tram"]["dung"];
            var anh = new HashSet<Texture2D>();
            foreach (var ma in ds["choGiay"].Khoa)
            {
                var a = Resources.Load<Texture2D>("PhieuTram/" + ma);
                Assert.IsNotNull(a, ma);
                Assert.IsTrue(anh.Add(a), ma);
                Assert.AreEqual(.62f/.86f, (float)a.width/a.height, .01f, ma);
            }
            Assert.AreEqual(5, anh.Count);
        }

        [Test] public void TrangThaiMayPhatKhongDungChamDac()
        {
            foreach(var text in ND.G["tram"]["bao"]["kim"])
                StringAssert.DoesNotContain("\u25cf", text.S);
        }

        // ---------- Mặt chồng nhau (nhấp nháy khi máy quay đi) ----------
        [Test] public void TimRaHaiMatChongNhau()
        {
            var canh = EditorSceneManager.NewPreviewScene(); var a = GameObject.CreatePrimitive(PrimitiveType.Cube); var b = GameObject.CreatePrimitive(PrimitiveType.Cube); var va = new Material(Shader.Find("Universal Render Pipeline/Lit")); var vb = new Material(va) { color = Color.red };
            try
            {
                foreach (var o in new[] { a, b }) EditorSceneManager.MoveGameObjectToScene(o, canh); a.GetComponent<Renderer>().sharedMaterial = va; b.GetComponent<Renderer>().sharedMaterial = vb; b.transform.localScale = new(.5f, 1, .5f); var r = new[] { a.GetComponent<Renderer>(), b.GetComponent<Renderer>() }; var vung = new Bounds(Vector3.zero, Vector3.one * 4);
                Assert.IsNotEmpty(TrungMat.Tim(r, vung), "mặt trên và dưới của hai khối nằm chồng khít"); b.transform.position = Vector3.up * .02f; Assert.IsEmpty(TrungMat.Tim(r, vung));
            }
            finally { Object.DestroyImmediate(a); Object.DestroyImmediate(b); Object.DestroyImmediate(va); Object.DestroyImmediate(vb); EditorSceneManager.ClosePreviewScene(canh); }
        }
        [Test] public void NhaTramKhongCoHaiMatChongNhau()
        {
            var canh = EditorSceneManager.OpenPreviewScene(Goc + "Scenes/Game.unity"); try { var sk = canh.GetRootGameObjects().Select(g => g.GetComponentInChildren<SanKhau>(true)).First(x => x); var tram = sk.tramBao; foreach (var t in tram.GetComponentsInParent<Transform>(true)) t.gameObject.SetActive(true); var ds = TrungMat.Tim(tram.GetComponentsInChildren<Renderer>(), new Bounds(new(2, 4, -10), new(20, 9, 16))); Assert.IsEmpty(ds, string.Join("\n", ds.Take(8))); }
            finally { EditorSceneManager.ClosePreviewScene(canh); }
        }

        // ---------- Phòng lưu trữ ----------
        [Test] public void LaBanTrenBanVaLaBanGanDongXuLaMot()
        {
            int so = Regex.Matches(Game, "m_SourcePrefab: \\{fileID: \\d+, guid: " + Ma("Art/Prefabs/LaBanKy.prefab")).Count; Assert.AreEqual(2, so, "một trên bàn, một ở cảnh gắn đồng xu"); StringAssert.DoesNotContain(Ma("Art/Models/Web/LaBan.fbx"), Game);
        }
        [Test] public void BanTachDoiKhepLaiVuaKhitBanLuuTru()
        {
            var a = Object.Instantiate(Mau("BanNghienCuu")); var b = Object.Instantiate(Mau("BanSaBan")); try
            {
                Bounds nguyen = Khung(a.GetComponentsInChildren<Renderer>()), nua = Khung(b.GetComponentsInChildren<Renderer>().Where(r => r.name.StartsWith("Nua"))); Assert.AreEqual(nguyen.size.x, nua.size.x, .03f, "bề ngang"); Assert.AreEqual(nguyen.max.y, nua.max.y, .02f, "mặt bàn");
            }
            finally { Object.DestroyImmediate(a); Object.DestroyImmediate(b); }
            Assert.AreEqual(0, BanMo.Hong(0), 1e-4f); Assert.Greater(BanMo.Hong(1), 1.5f);
        }
        [Test] public void ManHinhMayTinhBangLaVatLieuThuHai() { var r = Mau("MayTinhBang").GetComponentInChildren<MeshRenderer>(); Assert.GreaterOrEqual(r.sharedMaterials.Length, 2); StringAssert.Contains("ManHinhMay", r.sharedMaterials[1].name, "lúc chiếu phản biện, MayChieu làm sáng ô vật liệu này"); }

        // ---------- Đêm bão ----------
        [Test] public void LuongGioThoiQuaNguoiRoiUonVeBenTrai()
        {
            for (int k = 0; k < 18; k++)
            {
                var p = LuongBao.Duong(k); int n = Enumerable.Range(0, p.Length - 1).OrderBy(i => Mathf.Abs(p[i].x)).First(); var h = (p[n + 1] - p[n]).normalized; Assert.Greater(h.x, .93f, "chỗ người đứng: gió đi thẳng tới trước"); var cuoi = p[^1]; Assert.Greater(cuoi.z, 40, "cuối đường gió nằm hẳn bên trái"); Assert.Greater(cuoi.y, 15);
                if (k < 6) Assert.Greater(p.Min(q => new Vector2(q.x, q.z).magnitude), .3f, "gió rẽ quanh người, không xuyên qua"); for (int i = 1; i < p.Length; i++) Assert.Less(Vector3.Distance(p[i], p[i - 1]), 4.5f);
            }
        }
        [Test] public void MoiBanTinDeuPhatDuocThanhMorse()
        {
            CollectionAssert.AreEqual(new float[] { 1, 1, 1, 0, 1, 1, 1, 0, 1, 0, 0, 0 }, SongTin.Morse("G")); foreach (var v in ND.G["tram"]["bao"]["vong"]) foreach (var c in v["ma"].S + v["gio"].S + DemBao.TamBao(v["gio"].S)) Assert.Greater(SongTin.Morse(c.ToString()).Sum(), 0, "chưa có mã Morse cho " + c);
        }

        // ---------- Hộp hồ sơ ----------
        [Test] public void HopDongTheoDungThuTu()
        {
            Assert.AreEqual(HopKin.GocMo, HopKin.GocNap(0), .01f); for (float t = 0; t < HopKin.Het; t += .02f) { Assert.GreaterOrEqual(HopKin.GocNap(t), 0, "nắp không lún vào thân hộp"); Assert.LessOrEqual(HopKin.GocNap(t), HopKin.GocMo + 6); }
            Assert.Less(HopKin.GocNap(HopKin.LucGai), .01f, "nắp nằm im rồi mới gài khóa"); for (int i = 0; i < 2; i++) { Assert.AreEqual(HopKin.KhoaMo, HopKin.GocKhoa(i, HopKin.LucGai), .01f); Assert.Less(Mathf.Abs(HopKin.GocKhoa(i, HopKin.LucKin + .1f)), 6, "gài xong rồi mới sáng mép nắp"); }
            Assert.Less(HopKin.LucKin + HopKin.DaiKin, HopKin.LucNhac + .01f, "kín nước rồi mới nhấc"); Assert.Less(HopKin.LucNhac + 1, HopKin.Het);
        }
        [Test] public void MonNaoCungNamGonTrongO()
        {
            const int cot = 3, hang = 2; foreach (var co in new[] { new Vector3(.62f, .1f, .66f), new Vector3(1.2f, .23f, .17f), new Vector3(.3f, .56f, .3f), new Vector3(.62f, .2f, .48f) }) foreach (int w in new[] { 1, 2 }) for (int o = 0; o < cot * hang; o++)
                    {
                        if (o % cot + w > cot) continue; var (tam, xoay, to) = HopKin.VuaO(co, o, w, cot, hang); float x = (xoay ? co.z : co.x) * to / 2, z = (xoay ? co.x : co.z) * to / 2; Assert.Greater(to, 0); Assert.LessOrEqual(Mathf.Abs(tam.x) + x, HopKin.Long.x / 2 + 1e-3f); Assert.LessOrEqual(Mathf.Abs(tam.z) + z, HopKin.Long.z / 2 + 1e-3f); Assert.LessOrEqual(co.y * to, HopKin.Long.y);
                    }
        }
        [Test] public void SoDoBanLeKhopVoiModelHop()
        {
            var than = Object.Instantiate(Mau("HopChongNuoc")); var nap = Object.Instantiate(Mau("NapHop")); try
            {
                nap.transform.position = HopKin.BanLe; Bounds a = Khung(than.GetComponentsInChildren<Renderer>()), b = Khung(nap.GetComponentsInChildren<Renderer>()); Assert.AreEqual(a.center.x, b.center.x, .01f); Assert.AreEqual(a.center.z, b.center.z, .03f, "nắp úp đúng lên thân"); Assert.AreEqual(a.max.y, b.min.y, .03f, "nắp sát miệng hộp");
            }
            finally { Object.DestroyImmediate(than); Object.DestroyImmediate(nap); }
        }

        /// <summary>Cầu tàu chương 2 đi được từ bãi ra tới đầu cầu, không bước hụt ra ngoài mép sàn, không đi xuyên hàng xếp trên cầu</summary>
        [Test] public void CauTauDiDuocTuBaiRaDauCau()
        {
            for (float z = -29; z > -52.4f; z -= .1f) Assert.IsTrue(System.Linq.Enumerable.Range(0, 18).Any(i => DaoTram.TrenCau(-10.85f + i * .1f, z)), "cầu bị chặn ở z = " + z);
            Assert.IsFalse(DaoTram.TrenCau(-8.6f, -40), "mép phải"); Assert.IsFalse(DaoTram.TrenCau(-11.4f, -40), "mép trái"); Assert.IsFalse(DaoTram.TrenCau(-10, -53.2f), "đầu cầu"); Assert.IsFalse(DaoTram.TrenCau(-9.26f, -38.5f), "thùng gỗ");
        }
    }
}
