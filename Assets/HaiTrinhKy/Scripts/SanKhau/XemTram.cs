using UnityEngine;
#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine.Rendering;
#endif

namespace HTK
{
    // Chỉ gắn lên nhóm EditorOnly của Ch2_Tram48860. Dùng lại lưới GPU của game.
    [ExecuteAlways]
    public sealed partial class XemTram : MonoBehaviour
    {
#if UNITY_EDITOR
        public DongCo dong;
        void OnEnable()
        {
            if (Application.isPlaying) return;
            // Unity không lưu MaterialPropertyBlock vào scene. Gắn lại ảnh sau mỗi lần mở.
            var giay = transform.Find("GiayBay");
            if (giay)
            {
                var duLieu = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/HaiTrinhKy/Data/loi-choi-moi.json");
                int i = 0;
                foreach (var ma in J.Doc(duLieu.text)["tram"]["dung"]["choGiay"].Khoa)
                {
                    if (i >= giay.childCount) break;
                    TramKhiTuong.InGiay(giay.GetChild(i++), ma);
                }
            }
            RenderPipelineManager.beginContextRendering += Ve;
            RenderPipelineManager.endContextRendering += KetThuc;
            EditorApplication.update+=Nhip;
        }

        void Ve(ScriptableRenderContext context, List<Camera> cameras)
        {
            if (Application.isPlaying || !dong || !dong.isActiveAndEnabled ||
                gameObject.scene != UnityEngine.SceneManagement.SceneManager.GetActiveScene()) return;
            if(dangVe || !DungCanh) return;
            string ten=Kieu;
            float t=(float)(EditorApplication.timeSinceStartup % 960);
            DaoTram.MauKhiXem(ten,t);
            if(ten!="nang") BatDau(ten,t);
            foreach (var cam in cameras)
                if (cam.cameraType == CameraType.SceneView || cam.cameraType == CameraType.Game)
                {
                    dong.VeKhiDung(cam);
                    Mua(cam);
                }
        }

        void OnDisable()
        {
            RenderPipelineManager.beginContextRendering -= Ve;
            Don();
            if (Application.isPlaying) return;
            if (dong) dong.ThuHoi();
            Shader.SetGlobalVector("_HTKGio", Vector4.zero);
            Shader.SetGlobalVector("_HTKMay", Vector4.zero);
        }
#endif
    }
}
