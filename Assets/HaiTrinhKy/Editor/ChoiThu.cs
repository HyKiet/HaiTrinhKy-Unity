using UnityEditor;
using UnityEditor.SceneManagement;

namespace HTK.EditorTools
{
    /// <summary>Menu Hải Trình Ký > Chơi thử: bấm Play và vào thẳng một màn hay một hoạt động, không đụng bản lưu thật</summary>
    public static class ChoiThu
    {
        const string M = "Hải Trình Ký/Chơi thử/";
        [MenuItem(M + "Chương 1", false, 1)] static void C1() => Vao("ch1");
        [MenuItem(M + "Chương 2", false, 2)] static void C2() => Vao("ch2");
        [MenuItem(M + "Chương 3", false, 3)] static void C3() => Vao("ch3");
        [MenuItem(M + "Chương 4", false, 4)] static void C4() => Vao("ch4");
        [MenuItem(M + "Chương 2: Đêm bão", false, 21)] static void Bao() => Vao("ch2.storm");
        [MenuItem(M + "Chương 2: Hộp hồ sơ", false, 22)] static void Hop() => Vao("ch2.archiveBox");
        [MenuItem(M + "Chương 2: Bàn giao", false, 23)] static void Giao() => Vao("ch2.handover");

        static void Vao(string dich)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { EditorUtility.DisplayDialog("Chơi thử", "Hãy tắt Play trước rồi chọn lại.", "Được"); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene("Assets/HaiTrinhKy/Scenes/Game.unity"); SessionState.SetString(PhienChoi.KhoaVao, dich); EditorApplication.EnterPlaymode();
        }
    }
}
