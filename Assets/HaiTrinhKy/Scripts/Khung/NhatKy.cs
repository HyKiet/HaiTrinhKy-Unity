using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace HTK
{
    /// <summary>
    /// Nhật ký thực nghiệm, cùng cột với bảng telemetry_logs của bản web. Xếp hàng trong máy trước, có mạng thì gửi lên Supabase.
    /// Chỉ ghi mã ẩn danh; không ghi tên, email, IP hay chữ người chơi tự gõ.
    /// Người có mã thì mỗi mã có thêm một file nhat-ky-<Mã>.jsonl giữ đủ mọi dòng của riêng người đó, gửi đi rồi vẫn còn để đối chiếu.
    /// Nối Supabase: đặt StreamingAssets/supabase.json {"url":"…","anonKey":"…"} (file này không commit). Không có thì nhật ký nằm trong máy.
    /// </summary>
    public class NhatKy
    {
        readonly List<string> hang = new(); readonly List<(string ma, string dong)> rieng = new(); readonly string file, thuMuc; string url, khoa; bool dangGui, doi;
        public int ConLai => hang.Count;
        public bool DaNoi => !string.IsNullOrEmpty(url);

        public NhatKy(string thuMuc, string cauHinh = null)
        {
            this.thuMuc = thuMuc; file = Path.Combine(thuMuc, "nhat-ky.jsonl"); if (File.Exists(file)) hang.AddRange(File.ReadAllLines(file).Where(x => x.StartsWith("{")));
            if (cauHinh == null || !File.Exists(cauHinh)) return;
            var c = J.Doc(File.ReadAllText(cauHinh)); url = c["url"].S.TrimEnd('/'); khoa = c["anonKey"].S;
        }
        public static string Dong(string suKien, string hoatDong, string chiTiet, string ma, string phien, DateTime luc) =>
            $"{{\"id\":\"{Guid.NewGuid()}\",\"session_code\":{J.Viet(ma)},\"event_name\":{J.Viet(suKien)},\"activity_id\":{(hoatDong == null ? "null" : J.Viet(hoatDong))},\"payload\":{chiTiet},\"client_timestamp\":\"{luc:yyyy-MM-ddTHH:mm:ss.fffZ}\",\"synced\":false,\"session_id\":\"{phien}\"}}";
        public void Ghi(string suKien, string hoatDong, string chiTiet) { var d = Dong(suKien, hoatDong, chiTiet, PhienChoi.MaGhi, PhienChoi.Id, DateTime.UtcNow); hang.Add(d); if (PhienChoi.ThucNghiem) rieng.Add((PhienChoi.Ma, d)); doi = true; }
        public static string FileRieng(string thuMuc, string ma) => Path.Combine(thuMuc, $"nhat-ky-{ma}.jsonl");
        /// <summary>Cất xuống máy. File đang bị khóa thì giữ trong bộ nhớ, lần sau cất lại.</summary>
        public void Cat() { if (!doi) return; try { File.WriteAllLines(file, hang); while (rieng.Count > 0) { var ma = rieng[0].ma; File.AppendAllLines(FileRieng(thuMuc, ma), rieng.Where(x => x.ma == ma).Select(x => x.dong)); rieng.RemoveAll(x => x.ma == ma); } doi = false; } catch (IOException e) { Debug.LogWarning($"[HTK] Chưa cất được nhật ký: {e.Message}"); } }

        /// <summary>Gửi hết hàng đợi (mỗi lần 50 dòng). ketQua(true) khi đã gửi sạch.</summary>
        public IEnumerator Gui(Action<bool> ketQua = null)
        {
            Cat(); if (!DaNoi || dangGui) { ketQua?.Invoke(hang.Count == 0); yield break; }
            dangGui = true; bool tot = true;
            for (int lan = 0; tot && hang.Count > 0 && lan < 40; lan++)
            {
                var lo = hang.Take(50).ToList(); var than = "[" + string.Join(",", lo.Select(x => x.Replace("\"synced\":false", "\"synced\":true"))) + "]";
                using var r = new UnityWebRequest(url + "/rest/v1/telemetry_logs?on_conflict=id", "POST") { uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(than)), downloadHandler = new DownloadHandlerBuffer(), timeout = 15 };
                r.SetRequestHeader("Content-Type", "application/json"); r.SetRequestHeader("apikey", khoa); r.SetRequestHeader("Authorization", "Bearer " + khoa); r.SetRequestHeader("Prefer", "resolution=ignore-duplicates,return=minimal");
                yield return r.SendWebRequest(); tot = r.result == UnityWebRequest.Result.Success; if (tot) { hang.RemoveRange(0, lo.Count); doi = true; Cat(); }
            }
            dangGui = false; ketQua?.Invoke(hang.Count == 0);
        }
        /// <summary>Thông tin máy cho sự kiện mở và đóng phiên</summary>
        public static string ThongTinMay(TienDo t, string lyDo = null, string man = null) =>
            $"{{\"device\":{J.Viet(Application.platform.ToString())},\"browser\":{J.Viet("Unity " + Application.version)},\"gpu\":{J.Viet(SystemInfo.graphicsDeviceName)},\"screen\":\"{Screen.width}x{Screen.height}\",\"isRelaxedMode\":{(t.thuTha ? "true" : "false")},\"isExperimentMode\":{(t.thucNghiem ? "true" : "false")}{(lyDo == null ? "" : $",\"reason\":\"{lyDo}\"")}{(man == null ? "" : $",\"scene\":\"{man}\"")},\"playedMs\":{(long)(t.phienGiay * 1000)}}}";
    }
}
