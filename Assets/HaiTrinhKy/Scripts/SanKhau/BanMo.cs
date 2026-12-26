using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Bàn nghiên cứu tách đôi để sa bàn dâng lên giữa. Khép lại thì trùng khít cái bàn trong Phòng Lưu trữ (cùng một model của artist, xẻ theo khe ván bằng Tools/dung-la-ban.py).
    /// Số đo theo mét, như model: nửa trước trượt về phía người đứng, nửa sau trượt về phía tủ kính, lòng bàn kéo dài theo khoảng hở.
    /// </summary>
    public class BanMo : MonoBehaviour
    {
        /// <summary>Vết xẻ cách tâm bàn (về phía người đứng), và khoảng hở khi mở hết: vừa khung sa bàn</summary>
        public const float Xe = .092f, Ho = 1.772f;
        public Transform nuaTruoc, nuaSau, longBan, doTruoc, doSau; Vector3 a, b, c, d, e; bool nho; float cu = -1;
        /// <summary>Bề rộng khoảng hở và tâm của nó (dương là về phía người đứng) khi mở tới k</summary>
        public static float Hong(float k) => Ho * k; public static float Tam(float k) => Xe * (1 - k);
        /// <summary>0 khép kín, 1 mở hết</summary>
        public void Mo(float k)
        {
            if (!nho) { nho = true; a = nuaTruoc.localPosition; b = nuaSau.localPosition; c = longBan.localPosition; d = doTruoc.localPosition; e = doSau.localPosition; }
            k = Mathf.Clamp01(k); if (k == cu) return; cu = k; var t = Vector3.forward * ((Ho / 2 - Xe) * k); var s = Vector3.back * ((Ho / 2 + Xe) * k);
            nuaTruoc.localPosition = a + t; doTruoc.localPosition = d + t; nuaSau.localPosition = b + s; doSau.localPosition = e + s;
            longBan.gameObject.SetActive(k > .001f); longBan.localPosition = c + Vector3.forward * Tam(k); longBan.localScale = new(1, Mathf.Max(.001f, Hong(k)), 1); // trục dài của lòng bàn là trục y của khối Blender
        }
    }
}
