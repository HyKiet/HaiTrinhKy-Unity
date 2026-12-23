using UnityEngine;

namespace HTK
{
    /// <summary>Đổi tọa độ, góc và màu của bản web (three.js) sang Unity. Trục x ngược nhau, nên mọi số vị trí chép từ web đều đi qua đây.</summary>
    public static class Web
    {
        public static Vector3 T3(float x, float y, float z) => new(-x, y, z);
        /// <summary>Đổi cả hai chiều: web sang Unity hay Unity sang web đều là đổi dấu x</summary>
        public static Vector3 T3(Vector3 p) => new(-p.x, p.y, p.z);
        public static Quaternion Q(float rx, float ry, float rz) { const float d = Mathf.Rad2Deg; return Quaternion.AngleAxis(rx * d, Vector3.right) * Quaternion.AngleAxis(-ry * d, Vector3.up) * Quaternion.AngleAxis(-rz * d, Vector3.forward); }
        public static Color Mau(string hex, float a = 1) { ColorUtility.TryParseHtmlString(hex, out var c); c.a = a; return c; }
        /// <summary>Vào ra êm (bậc ba)</summary>
        public static float Em(float t) { t = Mathf.Clamp01(t); return t < .5f ? 4 * t * t * t : 1 - Mathf.Pow(-2 * t + 2, 3) / 2; }
        public static float Bam(float tu, float den, float toc, float dt) => Mathf.Lerp(tu, den, 1 - Mathf.Exp(-toc * dt));
    }
}
