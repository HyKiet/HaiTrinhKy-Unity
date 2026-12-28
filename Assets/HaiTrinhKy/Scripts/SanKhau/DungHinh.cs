using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>
    /// Đang mở Sổ hay bảng tạm dừng thì cảnh 3D đứng yên: chụp lại một khung rồi tắt máy quay, chỉ còn vẽ giao diện (góp ý E7, đỡ hao pin).
    /// Chờ một giây cho cảnh nhòe xong mới chụp. Đổi cỡ cửa sổ hay đổi Cài đặt thì vẽ lại rồi chụp lại.
    /// </summary>
    public class DungHinh
    {
        const float Cho = 1; readonly Camera cam; readonly VisualElement anh; RenderTexture khung; float tu = -1;
        public bool DangDung => khung;

        /// <param name="lopDuoi">Lớp giao diện nằm dưới cùng: ảnh chụp trải ở đáy lớp này</param>
        public DungHinh(Camera cam, VisualElement lopDuoi)
        {
            this.cam = cam; anh = new VisualElement { pickingMode = PickingMode.Ignore }; anh.style.position = Position.Absolute; anh.style.left = anh.style.top = anh.style.right = anh.style.bottom = 0;
            anh.style.display = DisplayStyle.None; lopDuoi.Insert(0, anh); CaiDat.Doi += Tha;
        }
        /// <summary>Gọi mỗi khung hình. nghi: cảnh đang đứng yên sau một bảng che</summary>
        public void Khung(bool nghi)
        {
            if (!nghi) { if (tu >= 0) Tha(); tu = -1; return; }
            if (khung && (khung.width != Screen.width || khung.height != Screen.height)) Tha(); if (tu < 0) tu = Time.unscaledTime;
            if (khung) { if (cam.targetTexture) { cam.targetTexture = null; cam.enabled = false; } return; } if (Time.unscaledTime - tu < Cho || !cam.enabled) return;
            // Vẽ vào ảnh trong đúng một khung hình bình thường (không gọi cam.Render) để cỏ, mưa do GPU rải cũng có mặt
            khung = new RenderTexture(Screen.width, Screen.height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { name = "CanhDung" };
            cam.targetTexture = khung;
            anh.style.backgroundImage = Background.FromRenderTexture(khung); anh.style.display = DisplayStyle.Flex;
        }
        void Tha() { tu = tu < 0 ? -1 : Time.unscaledTime; if (!khung) return; if (cam) { cam.targetTexture = null; cam.enabled = true; } anh.style.display = DisplayStyle.None; anh.style.backgroundImage = StyleKeyword.None; khung.Release(); Object.Destroy(khung); khung = null; }
        public void Bo() { CaiDat.Doi -= Tha; Tha(); }
    }
}
