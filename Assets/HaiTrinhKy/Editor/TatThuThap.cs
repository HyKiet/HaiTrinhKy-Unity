using UnityEditor;
using UnityEditor.EngineDiagnostics;

namespace HTK.EditorTools
{
    /// <summary>
    /// Tắt Engine Diagnostics của Unity (góp ý E5: game chỉ gửi số liệu về Supabase của nhóm).
    /// Unity cất công tắc này trong Library, mỗi máy một bản và mặc định là bật, nên mở project ở máy nào cũng phải tắt lại.
    /// </summary>
    static class TatThuThap
    {
        [InitializeOnLoadMethod] static void Tat() => EditorApplication.delayCall += () => { if (EngineDiagnosticsSettings.enabled) EngineDiagnosticsSettings.enabled = false; };
    }
}
