using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace HTK.Tests
{
    public class IslandTests
    {
        static IslandContent Content() => IslandContent.Load(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/HaiTrinhKy/Data/Ch1B/ch1b.json"));
        /// <summary>Đã nhận chỉ dụ, dựng miếu, lập bia, khắc chữ: sẵn sàng đóng cọc</summary>
        static IslandState San() { var s = new IslandState(4); s.ReceiveOrder(); s.Record("mieu"); s.Record("bia"); s.FinishInscription(); return s; }
        static IslandState CoreDone()
        {
            var s = San();
            for (int i = 1; i <= 10; i++) { Assert.IsTrue(s.StartHammer(i)); Assert.IsFalse(s.Hit(true)); Assert.IsTrue(s.Hit(true)); }
            return s;
        }
        /// <summary>Ghép đúng ba ô thì ra nguyên câu chuyên gia đã duyệt (C1.8), chữ nào trên đảo cũng lấy từ dữ liệu</summary>
        [Test] public void CauKhacTrenBaiGoDungNguyenVan()
        {
            var c = Content(); Assert.AreEqual("Năm Minh Mạng thứ 17, năm Bính Thân, thủy quân chánh đội trưởng suất đội Phạm Hữu Nhật, vâng mệnh ra Hoàng Sa xem xét đo đạc, đến đây lưu dấu để ghi nhớ.", string.Concat(c.parts.Select(p => string.IsNullOrEmpty(p.blank) ? p.text : c.blanks.First(b => b.id == p.blank).options.First(o => o.ok).text)));
            foreach (var f in typeof(IslandContent.Chu).GetFields()) Assert.IsNotEmpty((string)f.GetValue(c.chu), f.Name); Assert.IsNotNull(c.LineOf("thuy_quan"));
        }
        [Test] public void NothingBeforeOrder()
        {
            var s = new IslandState(4);
            Assert.IsFalse(s.Place("mieu")); Assert.IsFalse(s.PlantTree(1)); Assert.IsFalse(s.StartHammer(1));
            Assert.AreEqual(IslandState.Leave.NotReady, s.TryLeave());
        }
        [Test] public void PhaiDungMieuRoiLapBiaMoiDuocLamViecKhac()
        {
            var c = Content(); var s = new IslandState(4); Assert.AreEqual("captain", s.Viec); s.ReceiveOrder(); Assert.AreEqual("mieu", s.Viec);
            Assert.AreEqual("mieu", s.ChuaToi("trai")); Assert.AreEqual("mieu", s.ChuaToi("bia")); Assert.IsFalse(s.Place("bia")); Assert.IsFalse(s.PlantTree(1)); s.FinishInscription(); Assert.IsFalse(s.Inscribed);
            Assert.IsTrue(s.Place("mieu")); Assert.AreEqual("mieu", s.Viec, "còn phải ghi chép"); s.Record("mieu"); Assert.AreEqual("bia", s.Viec); Assert.IsNull(s.ChuaToi("bia")); Assert.AreEqual("bia", s.ChuaToi("cay"));
            s.Place("bia"); s.Record("bia"); Assert.AreEqual("cay", s.Viec); Assert.IsNull(s.ChuaToi("trai")); for (int i = 1; i <= 4; i++) s.PlantTree(i); Assert.AreEqual("trai", s.Viec); s.FinishInscription(); Assert.AreEqual("coc", s.Viec);
            foreach (var id in new[] { "viec_mieu", "viec_bia", "viec_cay", "viec_khac", "viec_coc", "viec_thieu_cay" }) { var l = c.LineOf(id); Assert.IsNotNull(l, id); Assert.IsNotEmpty(l.text, id); Assert.IsFalse(l.text.Any(char.IsDigit), id); }
        }
        [Test] public void HaiAuNhacSauMuoiGiayRoiBayToiSauHaiMuoiGiay()
        {
            Assert.AreEqual(0, IslandGame.MucNhac(9, 9)); Assert.AreEqual(1, IslandGame.MucNhac(10, 10)); Assert.AreEqual(2, IslandGame.MucNhac(20, 20)); Assert.AreEqual(1, IslandGame.MucNhac(0, 20), "chạy quanh mà chưa làm gì cũng được nhắc");
        }
        [Test] public void MuiTenMepManHinhChiDungPhia()
        {
            Assert.Greater(IslandUI.HuongNgoai(new(5, 0, 5), new(1.4f, .5f)).x, .9f); Assert.Less(IslandUI.HuongNgoai(new(-5, 0, 5), new(-.4f, .5f)).x, -.9f); Assert.Less(IslandUI.HuongNgoai(new(-1, 0, -5), new(.6f, .5f)).x, 0, "chỗ cần tới ở sau lưng, lệch trái");
        }
        [Test] public void MissingTreesRunsShipAgroundThenCanBeFixed()
        {
            var s = CoreDone();
            Assert.AreEqual(IslandState.Leave.Aground, s.TryLeave());
            for (int i = 1; i <= 4; i++) Assert.IsTrue(s.PlantTree(i));
            Assert.IsFalse(s.PlantTree(5));
            Assert.IsTrue(s.AllDone); Assert.AreEqual(IslandState.Leave.Safe, s.TryLeave());
        }
        [Test] public void BadHitsSinkHalfAsMuch()
        {
            var s = San(); s.StartHammer(3);
            for (int i = 0; i < 3; i++) Assert.IsFalse(s.Hit(false));
            Assert.IsTrue(s.Hit(false)); Assert.IsTrue(s.Planted.Contains(3));
        }
        [Test] public void BigWaveLiftsStakeOnlyWhenNotHeld()
        {
            var s = San(); Assert.IsFalse(s.BigWave(false)); s.StartHammer(1); s.Hit(true); s.Hit(false); float d = s.HammerDepth;
            Assert.IsFalse(s.BigWave(true)); Assert.AreEqual(d, s.HammerDepth); Assert.IsTrue(s.BigWave(false)); Assert.Less(s.HammerDepth, d); s.BigWave(false); s.BigWave(false); Assert.GreaterOrEqual(s.HammerDepth, 0);
        }
        [Test] public void TideTopplesTwoStakesThatCanBePlantedAgain()
        {
            var s = CoreDone(); CollectionAssert.AreEqual(new[] { 10, 9 }, s.TideRose()); Assert.AreEqual(8, s.Planted.Count); Assert.AreEqual(1, s.Mistakes); Assert.AreEqual(IslandState.Leave.NotReady, s.TryLeave());
            foreach (int n in new[] { 9, 10 }) { Assert.IsTrue(s.StartHammer(n)); for (int i = 0; i < 2; i++) s.Hit(true); } for (int i = 1; i <= 4; i++) s.PlantTree(i); Assert.IsTrue(s.AllDone); Assert.IsEmpty(s.TideRose());
        }
        [Test] public void ContentIsComplete()
        {
            var c = Content();
            Assert.AreEqual(10, c.StakeSlots().Length);
            Assert.AreEqual(3, c.blanks.Length);
            foreach (var b in c.blanks) { Assert.AreEqual(1, b.options.Count(o => o.ok)); foreach (var o in b.options.Where(o => !o.ok)) Assert.IsNotEmpty(o.why); }
            foreach (var id in new[] { "open", "order1", "order2", "order3", "done" }) Assert.LessOrEqual(c.LineOf(id).text.Split(' ').Length, 40);
            foreach (var id in new[] { "trai", "khac", "mieu", "bia" }) Assert.IsNotNull(c.NoteOf(id));
            foreach (var m in new[] { c.moc.lenh, c.moc.mieu, c.moc.coc }) StringAssert.IsMatch(@"\d{4}", m); Assert.IsNotEmpty(c.leaveCard.ghiChu);
        }
        [Test] public void DoiTruongCungLamCoLoiChoTungViec()
        {
            var c = Content(); foreach (var id in new[] { "nhat_cung", "nhat_mieu", "nhat_ganh", "nhat_ngoi", "nhat_mieu_xong", "nhat_bia", "nhat_bia_xong", "nhat_cay", "nhat_coc", "nhat_song", "nhat_coc_xong", "nhat_ngoai_nhin", "cai_len_ghe" })
            {
                var l = c.LineOf(id); Assert.IsNotNull(l, id); Assert.IsNotEmpty(l.text, id); Assert.LessOrEqual(l.text.Split(' ').Length, 40, id); Assert.IsFalse(l.text.Any(char.IsDigit), id + ": lời mới không tự thêm năm hay số liệu");
            }
        }
        [Test] public void DoiTruongCoTayKhongDeLam()
        {
            var tay = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/HaiTrinhKy/Art/Models/PhamHuuNhat_TayKhong.asset"); Assert.IsNotNull(tay);
            foreach (var ten in new[] { "Mieu", "BinhPhong", "BiaDa", "CocGo", "CayCon", "DoXay", "GiengDa", "MieuCo" }) Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/HaiTrinhKy/Art/Models/{ten}.fbx"), ten);
        }
        [Test] public void CarveReportsWrongBlanks()
        {
            var c = Content(); var s = new IslandState(4);
            var right = c.blanks.Select(b => System.Array.FindIndex(b.options, o => o.ok)).ToArray();
            Assert.IsEmpty(s.Carve(c.blanks, right));
            right[1] = (right[1] + 1) % 3;
            CollectionAssert.AreEqual(new[] { 1 }, s.Carve(c.blanks, right));
        }
        [Test] public void StakesStandOnLand()
        {
            var c = Content();
            foreach (var m in c.StakeSlots()) Assert.Greater(c.height.Sample(m.Pos.x, m.Pos.z), 0f, m.id);
            Assert.Less(c.height.Sample(130, 100), -2f);
        }
    }
}
