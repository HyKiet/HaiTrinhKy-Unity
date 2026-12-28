using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Ai đang chơi và lưu ở đâu. Có mã người chơi = buổi thực nghiệm (khóa Thư thả); không mã = chơi tự do với mã ẩn danh.
    /// Mã chỉ giữ trong lần mở game này. Mở sẵn mã khi chạy bản Windows: HaiTrinhKy.exe -code P01
    /// </summary>
    public static class PhienChoi
    {
        public static string Ma { get; private set; }
        public static bool ThucNghiem => Ma != null;
        public static string MaGhi { get; private set; }
        public static readonly string Id = Guid.NewGuid().ToString();
        public static string ThuMuc => ThuMucThu ?? Application.persistentDataPath;
        /// <summary>Test và bot đặt thư mục riêng để không đụng bản lưu thật và không gửi nhật ký lên mạng</summary>
        public static string ThuMucThu;
        /// <summary>Chơi thử: vào thẳng một màn ("ch2") hay một hoạt động ("ch2.storm"), lưu riêng trong thư mục choi-thu. Đặt bằng menu Hải Trình Ký > Chơi thử, hoặc HaiTrinhKy.exe -vao ch2</summary>
        public static string VaoThang;
        /// <summary>Bản gửi nhóm chơi thử: màn cuối cùng được chơi ("ch2"), hết màn đó là dừng. Lưu riêng, không gửi nhật ký. Bản thường không có file ban-thu.json thì để trống.</summary>
        public static string DungSau;
        /// <summary>Đọc màn dừng từ {"dungSau":"ch2"}, file do .claude/skills/build-windows/ban-thu.sh đặt vào StreamingAssets của bản build</summary>
        public static string DocBanThu(string file) { try { return System.IO.File.Exists(file) && J.Doc(System.IO.File.ReadAllText(file))["dungSau"].S is { Length: > 0 } m ? m : null; } catch (Exception) { return null; } }
        /// <summary>Số phút của một buổi thực nghiệm, 0 = không giới hạn; chỉ tính khi có mã. Sửa ở StreamingAssets/thuc-nghiem.json {"phut":33}, hoặc HaiTrinhKy.exe -code P01 -phut 2</summary>
        public static float Phut;
        public static float DocPhut(string file) { try { return System.IO.File.Exists(file) ? Mathf.Max(0, J.Doc(System.IO.File.ReadAllText(file))["phut"].F) : 0; } catch (Exception) { Debug.LogWarning("[HTK] thuc-nghiem.json hỏng, buổi này không giới hạn thời gian"); return 0; } }
        public const string KhoaVao = "htk-vao-thang";
        static string File => Path.Combine(ThuMuc, $"luu-{Ma ?? "tu-do"}.json");

        public static string ChuanHoa(string s) { s = (s ?? "").Trim().ToUpperInvariant(); return Regex.IsMatch(s, "^[A-Z0-9-]{2,32}$") ? s : null; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Dat()
        {
            Ma = null; MaGhi = null; ThuMucThu = null; VaoThang = null; var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-code"); if (i >= 0 && i + 1 < a.Length) Ma = ChuanHoa(a[i + 1]);
            Phut = DocPhut(Path.Combine(Application.streamingAssetsPath, "thuc-nghiem.json")); i = Array.IndexOf(a, "-phut"); if (i >= 0 && i + 1 < a.Length && float.TryParse(a[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float ph)) Phut = Mathf.Max(0, ph);
            ChuyenBanCu(Application.persistentDataPath); i = Array.IndexOf(a, "-vao"); if (i >= 0 && i + 1 < a.Length) VaoThang = a[i + 1];
#if UNITY_EDITOR
            VaoThang = UnityEditor.SessionState.GetString(KhoaVao, null); UnityEditor.SessionState.EraseString(KhoaVao);
#endif
            DungSau = DocBanThu(Path.Combine(Application.streamingAssetsPath, "ban-thu.json")); if (string.IsNullOrEmpty(VaoThang)) VaoThang = null;
            if (VaoThang == null && DungSau == null) return;
            Ma = null; ThuMucThu = Path.Combine(Application.persistentDataPath, VaoThang != null ? "choi-thu" : "ban-thu"); Directory.CreateDirectory(ThuMucThu);
        }
        /// <summary>Tên công ty từng là DefaultCompany (góp ý E9), đổi tên thì Unity đổi luôn thư mục lưu. Lần đầu mở bản mới: chép bản lưu và nhật ký cũ sang, bản cũ để nguyên.</summary>
        public static void ChuyenBanCu(string moi)
        {
            try
            {
                var cu = Path.Combine(moi, "..", "..", "DefaultCompany", "HaiTrinhKy"); if (!Directory.Exists(cu) || Directory.Exists(moi) && Directory.GetFiles(moi, "luu-*.json").Length > 0) return; Directory.CreateDirectory(moi);
                foreach (var f in Directory.GetFiles(cu, "luu-*.json")) System.IO.File.Copy(f, Path.Combine(moi, Path.GetFileName(f)), false); var nk = Path.Combine(cu, "nhat-ky.jsonl"); if (System.IO.File.Exists(nk) && !System.IO.File.Exists(Path.Combine(moi, "nhat-ky.jsonl"))) System.IO.File.Copy(nk, Path.Combine(moi, "nhat-ky.jsonl"));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { Debug.LogWarning($"[HTK] Chưa chép được bản lưu cũ: {e.Message}"); }
        }
        public static TienDo Mo(string ma) { Ma = ma; return Mo(); }
        public static TienDo Mo()
        {
            if (Ma == null)
            {
                MaGhi = PlayerPrefs.GetString("ma-an-danh", ""); if (MaGhi == "") { MaGhi = "AN" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant(); PlayerPrefs.SetString("ma-an-danh", MaGhi); PlayerPrefs.Save(); }
            }
            else MaGhi = Ma;
            TienDo t = null;
            try { if (System.IO.File.Exists(File)) t = JsonUtility.FromJson<TienDo>(System.IO.File.ReadAllText(File)); }
            catch (Exception e) { Debug.LogWarning($"[HTK] Bản lưu hỏng, bắt đầu lượt mới: {e.Message}"); }
            t ??= new TienDo(); t.thucNghiem = ThucNghiem; if (ThucNghiem) t.thuTha = false; return t;
        }
        /// <summary>Ghi ra file tạm rồi mới thay, để mất điện giữa chừng không hỏng bản lưu. Windows có thể khóa file trong chốc lát (diệt virus): thử lại, vẫn không được thì chờ lần lưu sau.</summary>
        public static bool Luu(TienDo t)
        {
            var chu = JsonUtility.ToJson(t); var tam = File + ".tam";
            for (int lan = 1; ; lan++)
                try { System.IO.File.WriteAllText(tam, chu); if (System.IO.File.Exists(File)) System.IO.File.Replace(tam, File, null); else System.IO.File.Move(tam, File); return true; }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException) { if (lan == 5) { Debug.LogWarning($"[HTK] Chưa ghi được bản lưu: {e.Message}"); return false; } System.Threading.Thread.Sleep(15); }
        }
        public static void Xoa() { if (System.IO.File.Exists(File)) System.IO.File.Delete(File); }
    }
}
