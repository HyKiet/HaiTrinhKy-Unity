using UnityEditor;
using UnityEditor.SceneManagement;

namespace HTK.EditorTools
{
    /// <summary>
    /// Menu Hải Trình Ký > Chơi thử: bấm Play và vào thẳng một màn hay một hoạt động, không đụng bản lưu thật. Đang Play thì tự dừng rồi vào chỗ mới.
    /// Thêm hoạt động mới thì thêm một dòng ở đây (test ChoiThuDuMoiHoatDong nhắc nếu quên).
    /// </summary>
    public static class ChoiThu
    {
        const string M = "Hải Trình Ký/Chơi thử/", M0 = M + "Mở đầu/", M1 = M + "Chương 1/", M2 = M + "Chương 2/", M3 = M + "Chương 3/", M4 = M + "Chương 4/", MK = M + "Màn kết/", Ca = "Cả màn", Cho = "htk-cho-choi";
        [MenuItem(M + "Cả game từ màn hình đầu", false, 0)] static void Dau() => Vao("");

        [MenuItem(M0 + Ca, false, 11)] static void A() => Vao("intro");
        [MenuItem(M0 + "1. Soi đèn pin", false, 30)] static void A1() => Vao("intro.flashlight");
        [MenuItem(M0 + "2. Khôi phục la bàn", false, 31)] static void A2() => Vao("intro.compass");
        [MenuItem(M0 + "3. Làm quen sa bàn", false, 32)] static void A3() => Vao("intro.sandtable");

        [MenuItem(M1 + Ca, false, 12)] static void B() => Vao("ch1");
        [MenuItem(M1 + "1. Lời thách thức", false, 30)] static void B1() => Vao("ch1.thachThuc");
        [MenuItem(M1 + "2. Hải trình", false, 31)] static void B2() => Vao("ch1.voyage");
        [MenuItem(M1 + "3a. Dựng mốc Hoàng Sa (1B)", false, 32)] static void B3() => Vao("ch1.markers");
        [MenuItem(M1 + "3b. Đo rạn Hoàng Sa", false, 33)] static void B4() => Vao("ch1.reef");
        [MenuItem(M1 + "4. Đại Nam Nhất Thống Toàn Đồ", false, 34)] static void B5() => Vao("ch1.map1838");
        [MenuItem(M1 + "5. Lập luận", false, 35)] static void B6() => Vao("ch1.lapLuan");
        [MenuItem(M1 + "6. Phản đòn", false, 36)] static void B7() => Vao("ch1.phanDon");

        [MenuItem(M2 + Ca, false, 13)] static void C() => Vao("ch2");
        [MenuItem(M2 + "1. Dựng trạm và khảo sát", false, 30)] static void C1() => Vao("ch2.station");
        [MenuItem(M2 + "2. Đêm bão", false, 31)] static void C2() => Vao("ch2.storm");
        [MenuItem(M2 + "3. Hộp hồ sơ", false, 32)] static void C3() => Vao("ch2.archiveBox");
        [MenuItem(M2 + "4. San Francisco 1951 và Geneva 1954", false, 33)] static void C4() => Vao("ch2.handover");

        [MenuItem(M3 + Ca, false, 14)] static void D() => Vao("ch3");
        [MenuItem(M3 + "1. Đêm trước chuyến tàu (1956)", false, 30)] static void D1() => Vao("ch3.conveyor");
        [MenuItem(M3 + "2. Dựng bia 1956", false, 31)] static void D2() => Vao("ch3.stele1956");
        [MenuItem(M3 + "3. Hồ sơ 1961 và 1973", false, 32)] static void D3() => Vao("ch3.records");
        [MenuItem(M3 + "4. Tháng 4-1975", false, 33)] static void D4() => Vao("ch3.april1975");
        [MenuItem(M3 + "Tưởng niệm 1974 (tùy chọn)", false, 50)] static void D5() => Vao("ch3.memorial1974");

        [MenuItem(M4 + Ca, false, 15)] static void E() => Vao("ch4");
        [MenuItem(M4 + "1. Bản tin 1982–1994", false, 30)] static void E1() => Vao("ch4.bulletin");
        [MenuItem(M4 + "2. Hải đồ pháp lý", false, 31)] static void E2() => Vao("ch4.legalChart");
        [MenuItem(M4 + "3. Đảo xanh và số hóa 2026", false, 32)] static void E3() => Vao("ch4.greenIsland");
        [MenuItem(M4 + "4. Diễn đàn Luật Biển", false, 33)] static void E4() => Vao("ch4.forum");
        [MenuItem(M4 + "Tưởng niệm Gạc Ma 1988 (tùy chọn)", false, 50)] static void E5() => Vao("ch4.memorial1988");

        [MenuItem(MK + Ca, false, 16)] static void F() => Vao("outro");
        [MenuItem(MK + "1. Thanh trượt thời gian", false, 30)] static void F1() => Vao("outro.timeline");
        [MenuItem(MK + "2. Thẻ Căn Cước Hải Trình", false, 31)] static void F2() => Vao("outro.summary");
        [MenuItem(MK + "3. Lời cam kết", false, 32)] static void F3() => Vao("outro.pledge");

        /// <summary>dich: id màn hay hoạt động; rỗng: màn hình đầu với bản lưu thật</summary>
        static void Vao(string dich)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { SessionState.SetString(Cho, dich + "|"); EditorApplication.ExitPlaymode(); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; var man = CanhMan.Tim(dich.Split('.')[0]);
            EditorSceneManager.OpenScene(man?.Duong ?? "Assets/HaiTrinhKy/Scenes/Game.unity"); SessionState.SetString(PhienChoi.KhoaVao, dich); EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod]
        static void GanCho() { EditorApplication.playModeStateChanged -= VaoTiep; EditorApplication.playModeStateChanged += VaoTiep; }
        static void VaoTiep(PlayModeStateChange s)
        {
            if (s != PlayModeStateChange.EnteredEditMode || SessionState.GetString(Cho, "") is not { Length: > 0 } d) return; SessionState.EraseString(Cho); EditorApplication.delayCall += () => Vao(d[..^1]);
        }
    }
}
