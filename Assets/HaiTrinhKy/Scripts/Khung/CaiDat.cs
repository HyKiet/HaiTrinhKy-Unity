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
        public static void ApDung(Camera cam)
        {
            int q = DoHoa; float net = DoNet == 1 ? 1 : DoNet == 2 ? .7f : q == 0 ? .8f : 1;
            if (cam)
            {
                var d = cam.GetUniversalAdditionalCameraData(); d.renderPostProcessing = q > 0; d.renderShadows = q > 0;
                cam.allowMSAA = q == 2; Shader.SetGlobalFloat("_HTKMsaa", q == 2 ? 1 : 0);
            }
            if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset && !Application.isEditor) ((UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline).renderScale = net;
        }
    }
}
