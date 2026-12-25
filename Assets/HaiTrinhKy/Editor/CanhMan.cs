using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HTK.EditorTools
{
    /// <summary>
    /// Mỗi màn một cảnh riêng: mở ra là thấy đúng khung cảnh của màn, bấm Play là vào thẳng màn đó (lưu riêng, như Chơi thử).
    /// Menu Mở cảnh, Dựng lại cảnh và Góc nhìn nằm ở đây. Riêng 1B do IslandBuilder dựng, phần bày thêm của chương 2 ở TramDayDu.
    /// </summary>
    public static class CanhMan
    {
        const string Goc = "Hải Trình Ký/", ThuMuc = "Assets/HaiTrinhKy/Scenes/", CanhGame = ThuMuc + "Game.unity";
        internal class Man { public string id, ten; public San san; public string khi; public Vector3 tu, toi; public float goc = 45; public string Duong => ThuMuc + ten + ".unity"; }
        internal static readonly Man[] Cac =
        {
            new() { id = "intro", ten = "Man0_PhongLuuTru", san = San.Phong, khi = "phong", tu = new(.3f, 1.95f, -3.3f), toi = new(-.2f, 1.1f, 3), goc = 55 },
            new() { id = "ch1", ten = "Ch1_HaiTrinh", san = San.HaiTrinh, khi = "haiTrinh", tu = new(15, 7, -17), toi = new(-6, 5, 12), goc = 42 },
            new() { id = "ch2", ten = "Ch2_Tram48860", san = San.TramBao, khi = "ngayTram" },
            new() { id = "ch3", ten = "Ch3_DungBia1956", san = San.DungBia, khi = "ngay", tu = new(-2.5f, 5.2f, -2.5f), toi = new(-8.5f, 2.6f, -12.5f) },
            new() { id = "ch4", ten = "Ch4_DaoXanh2026", san = San.DaoXanh, khi = "ngay", tu = new(26, 13, -34), toi = new(0, 4, 4), goc = 42 },
            new() { id = "outro", ten = "ManKet_SaBan", san = San.SaBan, khi = "outro", tu = new(0, 6.6f, 6.6f), toi = new(0, 0, .3f), goc = 42 },
        };
        internal static Man Tim(string id) => Cac.FirstOrDefault(m => m.id == id);

        /// <summary>GameBuilder gọi ngay trước khi lưu cảnh của màn</summary>
        internal static void Bay(Man m, SanKhau sk, Camera cam)
        {
            if (m.id == "ch2") { foreach (var c in new[] { sk.saBan, sk.laBan, sk.dungBia, sk.daoXanh, sk.haiTrinh }) c.Hien(false); sk.phong.gameObject.SetActive(false); TramDayDu.Dung(sk, cam); return; }
            sk.XemKhiDung(m.san, m.khi); cam.fieldOfView = m.goc; cam.transform.SetPositionAndRotation(m.tu, Quaternion.LookRotation(m.toi - m.tu));
        }
        static void Nhin(Vector3 tu, Vector3 toi, float goc)
        {
            var v = SceneView.lastActiveSceneView; if (!v) return; Selection.activeObject = null; v.in2DMode = false; v.sceneLighting = true; v.drawGizmos = false; v.showGrid = false; v.sceneViewState.showFog = v.sceneViewState.showSkybox = v.sceneViewState.showImageEffects = true;
            v.cameraSettings.fieldOfView = goc; v.LookAt(toi, Quaternion.LookRotation(toi - tu), Vector3.Distance(tu, toi) * Mathf.Sin(goc * Mathf.Deg2Rad / 2), false, true); v.Repaint();
        }
        static void NhinMan(Man m) { if (m.id == "ch2") TramDayDu.ToanCanh(); else Nhin(m.tu, m.toi, m.goc); }

        // ---------- Bấm Play trong cảnh của màn thì vào thẳng màn đó ----------
        [InitializeOnLoadMethod]
        static void GanPlay() { EditorApplication.playModeStateChanged -= KhiPlay; EditorApplication.playModeStateChanged += KhiPlay; }
        static void KhiPlay(PlayModeStateChange s)
        {
            if (s != PlayModeStateChange.ExitingEditMode || SessionState.GetString(PhienChoi.KhoaVao, "") != "") return; // menu Chơi thử đã chọn chỗ vào
            var dau = EditorSceneManager.playModeStartScene; var duong = dau ? AssetDatabase.GetAssetPath(dau) : SceneManager.GetActiveScene().path;
            if (Cac.FirstOrDefault(m => m.Duong == duong) is { } man) SessionState.SetString(PhienChoi.KhoaVao, man.id);
        }

        // ---------- Mở cảnh ----------
        const string MC = Goc + "Mở cảnh/";
        [MenuItem(MC + "Mở đầu - Phòng Lưu trữ", false, 20)] static void M0() => Mo("intro");
        [MenuItem(MC + "Chương 1 - Hải trình", false, 21)] static void M1() => Mo("ch1");
        [MenuItem(MC + "Chương 1B - Đảo Hoàng Sa", false, 22)] static void M1B() => MoDuong(IslandBuilder.Scene);
        [MenuItem(MC + "Chương 2 - Trạm 48860", false, 23)] static void M2() => Mo("ch2");
        [MenuItem(MC + "Chương 3 - Dựng bia 1956", false, 24)] static void M3() => Mo("ch3");
        [MenuItem(MC + "Chương 4 - Đảo xanh 2026", false, 25)] static void M4() => Mo("ch4");
        [MenuItem(MC + "Màn kết - Sa bàn", false, 26)] static void MK() => Mo("outro");
        [MenuItem(MC + "Cả game", false, 40)] static void MG() => MoDuong(CanhGame);
        static bool MoDuong(string duong)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { EditorUtility.DisplayDialog("Mở cảnh", "Hãy tắt Play trước rồi chọn lại.", "Được"); return false; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false; EditorSceneManager.OpenScene(duong); return true;
        }
        static void Mo(string id) { var m = Tim(id); if (MoDuong(m.Duong)) NhinMan(m); }

        // ---------- Dựng lại cảnh ----------
        const string DC = Goc + "Dựng lại cảnh/";
        [MenuItem(DC + "Mở đầu - Phòng Lưu trữ", false, 40)] static void D0() => Dung("intro");
        [MenuItem(DC + "Chương 1 - Hải trình", false, 41)] static void D1() => Dung("ch1");
        [MenuItem(DC + "Chương 2 - Trạm 48860", false, 43)] static void D2() => Dung("ch2");
        [MenuItem(DC + "Chương 3 - Dựng bia 1956", false, 44)] static void D3() => Dung("ch3");
        [MenuItem(DC + "Chương 4 - Đảo xanh 2026", false, 45)] static void D4() => Dung("ch4");
        [MenuItem(DC + "Màn kết - Sa bàn", false, 46)] static void DK() => Dung("outro");
        static bool SanSang()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { EditorUtility.DisplayDialog("Dựng lại cảnh", "Hãy tắt Play trước rồi chọn lại.", "Được"); return false; }
            return EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
        }
        static void Dung(string id) { if (!SanSang()) return; var m = Tim(id); GameBuilder.DungCanh(m); NhinMan(m); }

        // ---------- Góc nhìn: bày từng khung cảnh ra xem, không lưu vào cảnh ----------
        const string GN = Goc + "Góc nhìn các màn/";
        [MenuItem(GN + "Phòng Lưu trữ", false, 130)] static void G0() => Xem("intro");
        [MenuItem(GN + "Biển hải trình", false, 131)] static void G1() => Xem("ch1");
        [MenuItem(GN + "Đảo dựng bia 1956", false, 132)] static void G3() => Xem("ch3");
        [MenuItem(GN + "Đảo xanh 2026", false, 133)] static void G4() => Xem("ch4");
        [MenuItem(GN + "Sa bàn", false, 134)] static void GK() => Xem("outro");
        static void Xem(string id) { var m = Tim(id); Object.FindAnyObjectByType<SanKhau>().XemKhiDung(m.san, m.khi); NhinMan(m); }
        [MenuItem(GN + "Phòng Lưu trữ", true), MenuItem(GN + "Biển hải trình", true), MenuItem(GN + "Đảo dựng bia 1956", true), MenuItem(GN + "Đảo xanh 2026", true), MenuItem(GN + "Sa bàn", true)]
        static bool XemDuoc() => !EditorApplication.isPlayingOrWillChangePlaymode && SceneManager.GetActiveScene().path != Tim("ch2").Duong && Object.FindAnyObjectByType<SanKhau>();
    }
}
