using System.Collections;
using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Sống suốt lần mở game, qua cả cảnh Game lẫn đảo 1B: giữ nhật ký và việc gửi nhật ký để đổi cảnh giữa chừng không mất dòng nào,
    /// đo thời gian người chơi thật sự ngồi chơi, và tắt phần thu thập số liệu có sẵn của Unity (góp ý E5).
    /// </summary>
    public class PhienMay : MonoBehaviour
    {
        static PhienMay may; static NhatKy nk; static string cua;
        static PhienMay May { get { if (!may) { may = new GameObject("PhienMay").AddComponent<PhienMay>(); DontDestroyOnLoad(may.gameObject); } return may; } }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Dat()
        {
            may = null; nk = null; cua = null;
#if !UNITY_EDITOR
            UnityEngine.Analytics.Analytics.enabled = false; UnityEngine.Analytics.Analytics.deviceStatsEnabled = false; UnityEngine.Analytics.Analytics.limitUserTracking = true; UnityEngine.Analytics.PerformanceReporting.enabled = false;
#endif
        }

        /// <summary>Nhật ký của lần mở game này. Test và bot đổi thư mục lưu thì có nhật ký khác.</summary>
        public static NhatKy NhatKy
        {
            get
            {
                if (nk != null && cua == PhienChoi.ThuMuc) return nk; cua = PhienChoi.ThuMuc;
                return nk = new NhatKy(cua, PhienChoi.ThuMucThu != null ? null : System.IO.Path.Combine(Application.streamingAssetsPath, "supabase.json"));
            }
        }
        /// <summary>Gửi nhật ký chạy ở đây chứ không ở cảnh đang mở: cảnh đổi giữa chừng vẫn gửi xong</summary>
        public static void Gui(System.Action<bool> ketQua = null) => May.StartCoroutine(NhatKy.Gui(ketQua));

        /// <summary>Số giây vừa trôi qua mà người chơi đang nhìn game. Sang cửa sổ khác thì không tính; khung hình đầu sau khi quay lại có thể dài bằng cả lúc vắng mặt nên cắt ở nửa giây.</summary>
        public static float GiayChoi => Application.isFocused || Application.isEditor ? Mathf.Min(Time.unscaledDeltaTime, .5f) : 0;
    }
}
