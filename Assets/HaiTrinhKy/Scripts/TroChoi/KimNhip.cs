using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Thanh kim chạy qua lại; bấm khi kim nằm trong vùng xanh ở giữa</summary>
    public class KimNhip
    {
        readonly VisualElement kim; readonly float vung, toc; float t; public float ViTri { get; private set; } = .5f;
        public bool Trung => Mathf.Abs(ViTri - .5f) <= vung / 2;
        public KimNhip(VisualElement cha, float vung, float toc) { this.vung = vung; this.toc = toc; var b = U.O(cha, "kim-thanh"); var v = U.O(b, "kim-vung"); v.style.left = Length.Percent(50 - vung * 50); v.style.width = Length.Percent(vung * 100); kim = U.O(b, "kim"); }
        public void Khung(float dt) { t += dt; ViTri = (Mathf.Sin(toc * t) + 1) / 2; kim.style.left = Length.Percent(ViTri * 100); }
    }
}
