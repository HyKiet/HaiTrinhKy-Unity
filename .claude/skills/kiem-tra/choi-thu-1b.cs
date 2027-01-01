// Bot chơi trọn Chương 1B khi đang Play. Chạy qua kiem-tra.sh (unity command script eval --file ...).
// Cố tình khắc sai một lần và rời đảo khi chưa trồng cây, để thử cả hai nhánh "làm sai rồi sửa".
// Dòng cuối trong console: "[BOT] KET QUA 1B: DAT" hoặc "[BOT] KET QUA 1B: HONG".
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

var g = Object.FindAnyObjectByType<HTK.IslandGame>();
var ui = g.ui;
float t0 = Time.time;
int hong = 0;
System.IO.Directory.CreateDirectory("Screenshots");
Application.LogCallback nghe = (m, s, t) => { if (t is LogType.Error or LogType.Exception or LogType.Assert) hong++; };
Application.logMessageReceived += nghe;

void Log(string s) => Debug.Log($"[BOT] {Time.time - t0:F0}s {s}");
void Can(bool ok, string viec) { if (!ok) hong++; Log((ok ? "ok: " : "HONG: ") + viec); }
void Chup(string ten) => ScreenCapture.CaptureScreenshot($"Screenshots/bot_{ten}.png");
Button Nut(string chu) => ui.GetComponent<UIDocument>().rootVisualElement.Query<Button>().ToList().LastOrDefault(b => b.text == chu && b.enabledInHierarchy);
void Bam(string chu)
{
    var b = Nut(chu);
    if (b == null) { Can(false, "không có nút " + chu); return; }
    using var e = NavigationSubmitEvent.GetPooled(); e.target = b; b.SendEvent(e);
}
IEnumerator Cho(System.Func<bool> xong, float toiDa, string viec)
{
    float t = Time.time;
    while (!xong() && Time.time - t < toiDa) { if (g.ChoNhip) g.BamNhip(); yield return null; }
    if (!xong()) Can(false, "quá giờ: " + viec);
}
IEnumerator Thoai() { for (int n = 0; ui.Talking && n < 20; n++) { ui.TalkNext(); yield return null; yield return null; } }
IEnumerator Toi(string id) { g.WalkAndDo(id); yield return Cho(() => !g.player.Walking, 25, "đi tới " + id); }
IEnumerator Khac(bool dung)
{
    foreach (var o in g.Content.blanks) { Bam(o.options.First(x => x.ok == dung).text); yield return null; }
    Bam(g.Content.chu.nutKhac); yield return new WaitForSeconds(.3f);
}

IEnumerator Bot()
{
    yield return Cho(() => ui.Talking, 8, "lời mở đầu"); yield return Thoai();
    yield return Toi("captain"); yield return null; Chup("1_nhan_lenh"); yield return Thoai();
    Can(g.State.Ordered && g.doiTruong.Theo, "nhận chỉ dụ, Chánh đội trưởng đi cùng");

    foreach (var id in new[] { "mieu", "bia" })
    {
        yield return Toi(id); yield return Cho(() => Nut("Ghi vào Sổ Hải Trình") != null, 70, "trang ghi " + id);
        Bam("Ghi vào Sổ Hải Trình"); yield return null; Can(g.State.Recorded.Contains(id), "dựng và ghi " + id);
    }
    Chup("2_mieu_bia");

    yield return Toi("trai"); yield return Cho(() => ui.HasModal, 3, "bảng khắc chữ");
    yield return Khac(false); Can(g.State.Mistakes == g.Content.blanks.Length, "khắc sai thì bị báo sai");
    yield return Khac(true); yield return Cho(() => Nut(g.Content.chu.nutMang) != null, 40, "hai người khắc xong chữ"); Chup("3_khac_chu"); yield return new WaitForSeconds(.3f);
    Bam(g.Content.chu.nutMang); yield return Cho(() => g.State.Inscribed && !g.Busy, 40, "khiêng cọc ra bờ đông"); Can(g.State.Inscribed, "khắc đúng, cọc đã rải dọc bờ");

    bool trat = false, ghi = false; yield return DongHet();
    IEnumerator DongHet() { while (g.State.Planted.Count < HTK.IslandState.Stakes)
    {
        int i = Enumerable.Range(1, HTK.IslandState.Stakes).First(n => !g.State.Planted.Contains(n));
        yield return Toi("coc:" + i); yield return Cho(() => g.State.HammerSlot == i, 3, "mở cọc " + i); // đóng xong một cây thì game tự sang cây kế bên
        for (float s = Time.time; g.State.HammerSlot == i && Time.time - s < 20;) { // Con sóng đầu bỏ mặc cho cọc trồi, các con sau thì ghì
            g.BotHold = g.WaveStep == 2 && trat; if (g.WaveStep == 2) { if (trat) ghi = true; else { while (g.WaveStep == 2) yield return null; trat = true; } }
            if (g.WaveStep == 0 && Mathf.Abs(g.Needle - .5f) < .1f) g.Strike(); yield return null; }
        g.BotHold = false;
        yield return Cho(() => g.State.HammerSlot != i, 3, "đóng xong cọc " + i);
    } }
    Can(trat && ghi, "gặp sóng lớn, cả lúc bỏ mặc lẫn lúc ghì cọc");
    Can(g.State.Planted.Count == HTK.IslandState.Stakes, "đóng đủ cọc"); Chup("4_hang_coc");

    yield return Toi("ghebau"); yield return Cho(() => Nut("Quay lại trồng cây") != null, 20, "tàu mắc cạn");
    Can(g.State.Aground, "thiếu cây thì tàu mắc cạn"); Chup("5_mac_can"); yield return new WaitForSeconds(.3f);
    Bam("Quay lại trồng cây"); yield return Cho(() => !g.Busy, 5, "trở lại đảo");

    for (int i = 1; i <= g.State.TreesNeeded; i++) { yield return Toi("cay:" + i); yield return Cho(() => g.State.Trees.Contains(i) && !g.Busy, 14, "trồng cây " + i); }
    yield return DongHet(); Can(g.State.AllDone, "trồng đủ cây"); yield return Cho(() => ui.Talking, 5, "lời kết"); yield return Thoai();

    yield return Toi("ghebau"); yield return Cho(() => Nut(HTK.CauNoi.TuGame ? "Tiếp tục hải trình" : "Chơi lại từ đầu") != null, 90, "màn kết"); Can(g.caiThuyen.transform.IsChildOf(g.boats[0].transform) && g.player.transform.IsChildOf(g.boats[0].transform), "cai thuyền và người chơi cùng ở trên ghe"); yield return new WaitForSeconds(.5f);
    Chup("6_ket"); yield return new WaitForSeconds(.5f);
    Application.logMessageReceived -= nghe; Time.timeScale = 1;
    Debug.Log("[BOT] KET QUA 1B: " + (hong == 0 ? "DAT" : "HONG"));
    if (HTK.CauNoi.TuGame) Bam("Tiếp tục hải trình");
}

Time.timeScale = 4;
g.StartCoroutine(Bot());
return "bot đang chơi";
