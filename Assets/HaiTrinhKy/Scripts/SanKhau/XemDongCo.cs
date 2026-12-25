using UnityEngine;
#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine.Rendering;
#endif

namespace HTK
{
    /// <summary>Cho thấy đồng cỏ rải bằng GPU ngay trong cửa sổ Scene khi chưa bấm Play (vật EditorOnly, không vào bản build)</summary>
    [ExecuteAlways]
    public sealed class XemDongCo : MonoBehaviour
    {
        public DongCo dong;
#if UNITY_EDITOR
        void OnEnable() { if (!Application.isPlaying) RenderPipelineManager.beginContextRendering += Ve; }
        void OnDisable() { RenderPipelineManager.beginContextRendering -= Ve; if (!Application.isPlaying && dong) dong.ThuHoi(); }
        void Ve(ScriptableRenderContext _, List<Camera> cams)
        {
            if (Application.isPlaying || !dong || !dong.isActiveAndEnabled) return;
            foreach (var c in cams) if (c.cameraType is CameraType.SceneView or CameraType.Game) dong.VeKhiDung(c);
        }
#endif
    }
}
