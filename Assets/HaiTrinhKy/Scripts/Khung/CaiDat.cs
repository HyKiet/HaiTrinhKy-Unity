using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace HTK
{
    /// <summary>Cài đặt của máy (âm lượng, đồ họa, cỡ chữ), lưu trong PlayerPrefs, dùng chung cho mọi người chơi trên máy.</summary>
    public static class CaiDat
    {
        static float F(string k, float d) => PlayerPrefs.GetFloat("cd-" + k, d);
        static void F(string k, float v, bool _) { PlayerPrefs.SetFloat("cd-" + k, v); PlayerPrefs.Save(); Doi?.Invoke(); }
        public static event System.Action Doi;
        public static float Nhac { get => F("nhac", .6f); set => F("nhac", value, true); }
        public static float HieuUng { get => F("hieu-ung", .8f); set => F("hieu-ung", value, true); }
        public static float Giong { get => F("giong", .9f); set => F("giong", value, true); }
        /// <summary>1, 1.125 hoặc 1.25</summary>
        public static float CoChu { get => F("co-chu", 1); set => F("co-chu", value, true); }
        /// <summary>0 thấp, 1 vừa, 2 cao. Lần đầu đoán theo card đồ họa.</summary>
        public static int DoHoa { get => (int)F("do-hoa", DoanDoHoa(SystemInfo.graphicsDeviceName)); set => F("do-hoa", value, true); }
        /// <summary>0 tự động, 1 theo màn hình, 2 tiết kiệm</summary>
        public static int DoNet { get => (int)F("do-net", 0); set => F("do-net", value, true); }

        public static int DoanDoHoa(string card)
        {
            card = card.ToLowerInvariant(); foreach (var x in new[] { "intel", "llvmpipe", "software", "basic render" }) if (card.Contains(x)) return 0;
            foreach (var x in new[] { "nvidia", "geforce", "rtx", "gtx", "quadro", "radeon rx", "radeon pro" }) if (card.Contains(x)) return 2; return 1;
        }
        /// <summary>Số hình mỗi giây: 60 là đủ mượt, vẽ hơn chỉ tốn pin (góp ý E7). Đồ họa thấp hoặc đang mở Sổ thì 30.</summary>
        public static int NhipHinh(int doHoa, bool nghi) => nghi || doHoa == 0 ? 30 : 60;
        public static void ApNhip(bool nghi) { QualitySettings.vSyncCount = 0; Application.targetFrameRate = NhipHinh(DoHoa, nghi); }
        public static void ApDung(Camera cam) => ApDung(cam, DoHoa);
        /// <summary>q: mức đồ họa 0..2</summary>
        public static void ApDung(Camera cam, int q)
        {
            ApNhip(false); float net = DoNet == 1 ? 1 : DoNet == 2 ? .7f : q == 0 ? .8f : 1;
            if (cam)
            {
                var d = cam.GetUniversalAdditionalCameraData(); d.renderPostProcessing = q > 0; d.renderShadows = q > 0;
                AnhSang.ApMuc(q); cam.allowMSAA = q == 2; Shader.SetGlobalFloat("_HTKMsaa", q == 2 ? 1 : 0);
            }
            if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset rp && !Application.isEditor) { rp.renderScale = net; rp.mainLightShadowmapResolution = q == 2 ? 4096 : 2048; }
        }
    }
}
