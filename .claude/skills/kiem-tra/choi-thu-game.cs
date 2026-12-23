// Bot chơi trọn game từ màn hình đầu tới trang kết, khi đang Play cảnh Game. Chạy qua kiem-tra.sh.
// Dùng hàm Bot() của từng hoạt động; tới 1B thì ghi "[BOT] VAO 1B" để script gọi choi-thu-1b.cs, rồi chơi tiếp khi 1B trả về.
// Bản lưu và nhật ký nằm trong Temp/bot, không đụng bản lưu thật. Dòng cuối: "[BOT] KET QUA GAME: DAT" hoặc HONG.
using System.Linq;
using System.Reflection;
using HTK;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

var f = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
var thu = System.IO.Path.GetFullPath("Temp/bot"); if (System.IO.Directory.Exists(thu)) System.IO.Directory.Delete(thu, true); System.IO.Directory.CreateDirectory(thu); System.IO.Directory.CreateDirectory("Screenshots");
double Gio() => UnityEditor.EditorApplication.timeSinceStartup;
int hong = 0, soXong = -1; double dau = Gio(), moc = Gio() + 1, tien = Gio(), vao = 0; string viec = null, trangCu = null; bool o1B = false, daChup = false;
Application.LogCallback nghe = (m, s, t) => { if (t is LogType.Error or LogType.Exception or LogType.Assert) hong++; }; Application.logMessageReceived += nghe;
void Log(string s) => Debug.Log($"[BOT] {Gio() - dau:F0}s {s}");
void Can(bool ok, string s) { if (!ok) hong++; Log((ok ? "ok: " : "HONG: ") + s); }
void Bam(VisualElement e) { if (e is Button) { using var n = NavigationSubmitEvent.GetPooled(); n.target = e; e.SendEvent(n); } else { using var c = ClickEvent.GetPooled(); c.target = e; e.SendEvent(c); } }

UnityEditor.EditorApplication.CallbackFunction buoc = null;
void Het() { UnityEditor.EditorApplication.update -= buoc; Application.logMessageReceived -= nghe; Time.timeScale = 1; PhienChoi.ThuMucThu = null; Debug.Log("[BOT] KET QUA GAME: " + (hong == 0 ? "DAT" : "HONG")); }
buoc = () =>
{
    if (!Application.isPlaying) { UnityEditor.EditorApplication.update -= buoc; Application.logMessageReceived -= nghe; PhienChoi.ThuMucThu = null; return; }
    if (Gio() < moc) return; moc = Gio() + .08;
    try
    {
        var g = Object.FindAnyObjectByType<Game>();
        if (g == null) { if (!o1B && Object.FindAnyObjectByType<IslandGame>()) { o1B = true; tien = Gio(); Log("VAO 1B"); } if (Gio() - tien > 240) { Can(false, "kẹt trong 1B"); Het(); } return; }
        if (g.td == null || g.Thoai == null) return; Time.timeScale = 6;
        if (o1B) { o1B = false; Can(g.td.xong.Contains("ch1.markers"), "1B trả về và được tính là xong"); }
        if (g.td.xong.Count != soXong) { soXong = g.td.xong.Count; tien = Gio(); }
        if (Gio() - tien > 40) { Can(false, $"kẹt ở {g.Hd?.id ?? "trang ngoài"} (màn {g.td.man})"); Het(); return; }
        if (g.DangVao) return; if (g.Thoai.Dang) { g.Thoai.BoQua(); return; }
        var trang = (VisualElement)typeof(Game).GetField("lopTrang", f).GetValue(g);
        if (trang.childCount > 0)
        {
            var ten = string.Join(" ", trang[0].GetClasses()); if (ten != trangCu) { trangCu = ten; moc = Gio() + .25; return; }
            if (trang.Q(className: "o-nhap") is TextField) return;
            var chu = trang.Query<Label>().ToList().Select(l => l.text).ToList();
            if (chu.Contains("Hải trình đã được viết tiếp"))
            {
                var t = g.td; var viecTat = ND.G["scenes"]["SCENES"].SelectMany(m => m["activities"]).Select(a => a["id"].S).ToList();
                Can(viecTat.All(t.xong.Contains), $"đủ {t.xong.Count}/{viecTat.Count} hoạt động"); Can(t.manXong.Count == ND.CacMan.Count, $"đủ {t.manXong.Count} màn"); Can(t.the.Count == ND.G["cards"]["CARDS"].Count, $"đủ {t.the.Count} thẻ"); Can(t.soKhoa.Count == 3, "sáng 3 con số"); Can(t.nhoHaiAu.SequenceEqual(new[] { "ch2.station" }), "hải âu giúp đúng một lần");
                var log = System.IO.File.ReadAllLines(thu + "/nhat-ky.jsonl"); Can(log.Count(x => x.Contains("\"activity_end\"")) >= viecTat.Count - 3 && log.Last().Contains("session_end"), $"nhật ký {log.Length} dòng"); Log($"{t.exp} EXP, hạng {TienDo.Hang(t.exp)}, {t.DanhHieu()}"); ScreenCapture.CaptureScreenshot("Screenshots/bot_g_ket.png"); Het(); return;
            }
            if (trang.Q(className: "viec-o") is { } o) { Bam(o); moc = Gio() + .3; return; }
            var nut = trang.Query<Button>(className: "nut").ToList().LastOrDefault(b => b.enabledInHierarchy); if (nut != null) { Bam(nut); moc = Gio() + .2; } return;
        }
        if (g.Hd == null) return; var h = g.Hd;
        if (viec != h.id) { viec = h.id; vao = Gio(); daChup = false; Log("làm " + viec); if (viec == "ch2.station") { for (int n = 0; n < 4; n++) h.Sai("bot"); Can(g.td.NhoDuoc(viec), "sai 4 lần thì hải âu giúp được"); h.Giup(); } }
        if (!daChup) { if (Gio() - vao < .4) return; daChup = true; ScreenCapture.CaptureScreenshot($"Screenshots/bot_g_{viec}.png"); moc = Gio() + .1; return; }
        h.GetType().GetMethod("Bot", f).Invoke(h, null); h.GetType().GetMethod("BotNhanh", f)?.Invoke(h, new object[] { 6f });
    }
    catch (System.Exception e) { Can(false, $"{viec}: {(e.InnerException ?? e)}"); Het(); }
};
PhienChoi.ThuMucThu = thu; PhienChoi.Mo("BOT"); SceneManager.LoadScene(CauNoi.CanhGame);
UnityEditor.EditorApplication.update += buoc;
return "bot đang chơi";
