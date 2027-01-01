// Chụp bộ góc máy cố định để đo ánh sáng và đo thời gian vẽ. Chạy qua Tools/anh_sang/chup.sh (Editor đang Play cảnh Game).
// Đọc Temp/anh_sang/lenh.txt: dòng 1 tên thư mục ra, dòng 2 lọc tên cảnh (rỗng: tất cả), dòng 3 số khung đo thời gian (0: không đo), dòng 4 mức đồ họa (rỗng: giữ nguyên)
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HTK;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

var lenh = System.IO.File.ReadAllLines("Temp/anh_sang/lenh.txt"); string ra = "Temp/anh_sang/" + lenh[0].Trim(), loc = lenh.Length > 1 ? lenh[1].Trim() : ""; int soDo = lenh.Length > 2 ? int.Parse(lenh[2]) : 0; string muc = lenh.Length > 3 ? lenh[3].Trim() : "";
System.IO.Directory.CreateDirectory(ra); const int W = 1600, H = 900;
// tên cảnh, sân khấu, trời, nền (null: không), rồi các góc: tên, chỗ đứng, chỗ nhìn (tọa độ Unity), góc mở
Vector3 V(float x, float y, float z) => new(x, y, z);
var canh = new (string ten, San san, string khi, string nen, (string, Vector3, Vector3, float)[] goc)[]
{
    ("tieuDe", San.Ban, "", "tieuDe", new[] { ("rong", V(-9.5f, 3.6f, -24), V(-7, 7.2f, 8), 40f) }),
    ("bien", San.Ban, "", "bien", new[] { ("rong", V(15, 7, -17), V(-6, 5, 12), 42f), ("can", V(-3, 4.2f, -9), V(1, 2.4f, 0), 45) }),
    ("phong", San.Ban, "", "phong", new[] { ("rong", V(.3f, 1.95f, -3.3f), V(-.2f, 1.1f, 3), 55f), ("tu", V(-1.2f, 1.6f, .6f), V(-3.4f, 1.2f, 2.6f), 50), ("ban", V(1.3f, 1.75f, -1.3f), V(0, .9f, .8f), 45) }),
    ("phongToi", San.Ban, "", "phongToi", new[] { ("rong", V(.3f, 1.95f, -3.3f), V(-.2f, 1.1f, 3), 55f) }),
    ("saBan1", San.SaBan, "ch1", null, new[] { ("rong", V(0, 6.6f, 6.6f), V(0, 0, .3f), 42f) }),
    ("saBanBao", San.SaBan, "ch2", null, new[] { ("rong", V(0, 6.6f, 6.6f), V(0, 0, .3f), 42f) }),
    ("tramNgay", San.Ban, "", "tramNgay", new[] { ("rong", V(26, 9, -22), V(0, 8, 8), 42f), ("nha", V(9, 4.4f, 9), V(1, 2.2f, -8), 52), ("co", V(19, 4.6f, 9), V(2, 1.4f, -6), 52), ("trongNha", V(3.4f, 2.9f, -7f), V(-2.5f, 1.6f, -12), 60) }),
    ("tramBao", San.Ban, "", "tram", new[] { ("rong", V(26, 9, -22), V(0, 8, 8), 42f), ("nha", V(9, 4.4f, 9), V(1, 2.2f, -8), 52) }),
    ("dungBia", San.DungBia, "ngay", null, new[] { ("rong", V(-2.5f, 5.2f, -2.5f), V(-8.5f, 2.6f, -12.5f), 45f) }),
    ("daoXanh", San.DaoXanh, "ngay", null, new[] { ("rong", V(26, 13, -34), V(0, 4, 4), 42f), ("dat", V(10, 3, -14), V(-4, 3, 4), 52) }),
    ("dao1B", San.Ban, "", "1B", new[] { ("trai", V(-3, 5, 22), V(-9, 2.2f, 12), 50f), ("mieu", V(2, 4.5f, 2), V(-14, 2.6f, -20), 50), ("mieuCan", V(-13, 3.2f, -13), V(-17, 2.4f, -23), 50), ("toan", V(30, 16, 34), V(-4, 1, -4), 50), ("ghe", V(8.63f, 2.75f, 58.88f), V(7.02f, 1.45f, 53.55f), 42) }),
};
if (loc != "") { var l = loc.Split(','); canh = canh.Where(c => l.Any(x => c.ten.StartsWith(x))).ToArray(); }
var so = new System.Text.StringBuilder(); var ketGpu = new List<double>(); Camera cam = null; (Vector3 a, Vector3 b, float fov) the = default;
// Chụp đúng khung hình thật của game (có cỏ GPU, mưa, hạt): đặt máy trong LateUpdate của MayQuay, hoặc ngay trước lúc vẽ với cảnh 1B
void DatMay(Camera c) { if (the.fov == 0) return; c.transform.SetPositionAndRotation(the.a, Quaternion.LookRotation(the.b - the.a)); c.fieldOfView = the.fov; }
IEnumerator Chay()
{
    var ft = new FrameTiming[1]; var mot = new Texture2D(1, 1, TextureFormat.RGB24, false);
    foreach (var c in canh)
    {
        if (c.nen == "1B") { SceneManager.LoadScene("Ch1B_DaoHoangSa"); yield return null; yield return new WaitForSecondsRealtime(2.5f); if (Camera.main.GetComponent<OrbitCamera>() is { } o) o.enabled = false; }
        else { var g = Object.FindAnyObjectByType<Game>(); var sk = g.sanKhau; the = default; sk.mo.gameObject.SetActive(false); sk.Mo(c.san, c.khi == "" ? "phong" : c.khi, c.nen); sk.roNen = true; sk.MoSau(false, true); var (_, a0, b0, f0) = c.goc[0]; the = (a0, b0, f0); sk.may.tuDat = DatMay; yield return new WaitForSecondsRealtime(.9f); }
        cam = Camera.main; if (muc != "") CaiDat.ApDung(cam, int.Parse(muc)); int mat = cam.cullingMask; cam.cullingMask = ~0; Application.targetFrameRate = -1; var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        foreach (var (ten, a, b, fov) in c.goc)
        {
            the = (a, b, fov); cam.targetTexture = rt; for (int k = 0; k < 6; k++) { DatMay(cam); yield return null; DatMay(cam); }
            yield return new WaitForEndOfFrame(); RenderTexture.active = rt; var t = new Texture2D(W, H, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, W, H), 0, 0); t.Apply(); System.IO.File.WriteAllBytes($"{ra}/{c.ten}_{ten}.png", t.EncodeToPNG()); Object.Destroy(t);
            if (soDo > 0)
            {
                // ms card đồ họa của khung hình thật (trung vị), và ms vẽ trọn khung (gọi vẽ liên tục, chờ card vẽ xong, lượt nhanh nhất trong ba)
                ketGpu.Clear(); for (int k = 0; k < soDo; k++) { DatMay(cam); yield return null; DatMay(cam); FrameTimingManager.CaptureFrameTimings(); if (FrameTimingManager.GetLatestTimings(1, ft) > 0 && ft[0].gpuFrameTime > 0) ketGpu.Add(ft[0].gpuFrameTime); } ketGpu.Sort();
                yield return new WaitForEndOfFrame(); double nhanh = 1e9; for (int l = 0; l < 3; l++) { double d = Time.realtimeSinceStartupAsDouble; for (int k = 0; k < 30; k++) cam.Render(); RenderTexture.active = rt; mot.ReadPixels(new Rect(0, 0, 1, 1), 0, 0); nhanh = System.Math.Min(nhanh, (Time.realtimeSinceStartupAsDouble - d) * 1000 / 30); }
                so.Append($"{c.ten}_{ten},{(ketGpu.Count > 0 ? ketGpu[ketGpu.Count / 2] : 0):F2},{nhanh:F2}\n");
            }
            RenderTexture.active = null;
        }
        cam.targetTexture = null; cam.cullingMask = mat; Object.Destroy(rt);
    }
    if (soDo > 0) System.IO.File.WriteAllText(ra + "/thoi_gian.csv", "goc,gpu,ve\n" + so); CaiDat.ApNhip(false); Debug.Log("[ANHSANG] XONG");
}
RenderPipelineManager.beginCameraRendering += Truoc; void Truoc(ScriptableRenderContext _, Camera c) { if (!Application.isPlaying) { RenderPipelineManager.beginCameraRendering -= Truoc; return; } if (c == cam && cam.targetTexture) DatMay(c); }
var chay = new GameObject("ChupAnhSang"); Object.DontDestroyOnLoad(chay); var mb = chay.AddComponent<GameAudio>(); mb.StartCoroutine(Boc()); return "đang chụp " + canh.Length + " cảnh";
IEnumerator Boc() { var e = Chay(); while (true) { object x; try { if (!e.MoveNext()) break; x = e.Current; } catch (System.Exception loi) { Debug.LogError("[ANHSANG] HONG: " + loi); break; } yield return x; } RenderPipelineManager.beginCameraRendering -= Truoc; Object.Destroy(chay); }
