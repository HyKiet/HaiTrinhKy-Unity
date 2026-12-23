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
        static string File => Path.Combine(ThuMuc, $"luu-{Ma ?? "tu-do"}.json");

        public static string ChuanHoa(string s) { s = (s ?? "").Trim().ToUpperInvariant(); return Regex.IsMatch(s, "^[A-Z0-9-]{2,32}$") ? s : null; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Dat()
        {
            Ma = null; MaGhi = null; var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-code"); if (i >= 0 && i + 1 < a.Length) Ma = ChuanHoa(a[i + 1]);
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
        public static void Luu(TienDo t)
        {
            var chu = JsonUtility.ToJson(t); var tam = File + ".tam";
            for (int lan = 1; ; lan++)
                try { System.IO.File.WriteAllText(tam, chu); if (System.IO.File.Exists(File)) System.IO.File.Replace(tam, File, null); else System.IO.File.Move(tam, File); return; }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException) { if (lan == 5) { Debug.LogWarning($"[HTK] Chưa ghi được bản lưu: {e.Message}"); return; } System.Threading.Thread.Sleep(15); }
        }
        public static void Xoa() { if (System.IO.File.Exists(File)) System.IO.File.Delete(File); }
    }
}
