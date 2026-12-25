using UnityEngine;

namespace HTK
{
    /// <summary>Độ cao mặt biển hải trình tính ở CPU, trùng với SongLon và Lom trong HTKNuoc.hlsl, HTKBienHaiTrinh.shader: thuyền, phao nhấp nhô đúng theo mặt nước nhìn thấy. Tọa độ Unity.</summary>
    public static class SongBien
    {
        // Hướng x, z, số sóng, biên độ (m)
        static readonly Vector4[] Lon = { new(.970f, .243f, .139f, .34f), new(.707f, -.707f, .214f, .21f), new(.316f, .949f, .331f, .12f), new(-.832f, .555f, .503f, .065f) };
        public static float Cao(Vector3 p, float t) { float y = 0; foreach (var s in Lon) y += s.w * Mathf.Sin((p.x * s.x + p.z * s.y) * s.z - t * 2.35f * Mathf.Sqrt(s.z)); return y; }
        /// <summary>Lòng xoáy nước lõm xuống bao nhiêu; xoay: x, z web, bán kính</summary>
        public static float Xoay(Vector3 p, Vector4[] xoay) { float y = 0; if (xoay != null) foreach (var q in xoay) { if (q.z <= 0) continue; float dx = -p.x - q.x, dz = p.z - q.y, s = q.z * .30f; y -= q.z * .17f * Mathf.Exp(-(dx * dx + dz * dz) / (s * s)); } return y; }
        /// <summary>Đặt ghe lên mặt nước: độ cao lấy trung bình dọc thân, pháp tuyến theo sóng dọc và ngang thân. to: sóng còn bao nhiêu ở chỗ này (cạn thì dịu)</summary>
        public static (float cao, Vector3 phap) Thuyen(Vector3 p, Vector3 mui, float t, float to, Vector4[] xoay = null)
        {
            const float Dai = 4, Rong = 1.7f; var ngang = Vector3.Cross(Vector3.up, mui); float H(Vector3 v) => Cao(v, t) * to + Xoay(v, xoay); float a = H(p + mui * Dai), b = H(p - mui * Dai), c = H(p + ngang * Rong), d = H(p - ngang * Rong);
            return (.4f * H(p) + .2f * (a + b) + .1f * (c + d), (Vector3.up - mui * ((a - b) / (2 * Dai)) - ngang * ((c - d) / (2 * Rong))).normalized);
        }

        static Mesh luoi;
        /// <summary>Lưới mặt biển: dày ở giữa (ô 2,4 m) cho sóng cuộn mịn, thưa dần tới chân trời. Ít đỉnh hơn lưới đều mà tới xa gấp đôi</summary>
        public static Mesh Luoi()
        {
            if (luoi) return luoi; const int Giua = 124, Ngoai = 16, N = Giua + Ngoai * 2; const float O = 2.4f; float M(int i) { int k = i - N / 2; float a = Mathf.Abs(k); return Mathf.Sign(k) * (a <= Giua / 2 ? a * O : Giua / 2 * O + O * (Mathf.Pow(1.34f, a - Giua / 2) - 1) / .34f); }
            var v = new Vector3[(N + 1) * (N + 1)]; var t = new int[N * N * 6]; for (int j = 0, q = 0; j <= N; j++) for (int i = 0; i <= N; i++) { int k = j * (N + 1) + i; v[k] = new(M(i), 0, M(j)); if (i < N && j < N) { t[q++] = k; t[q++] = k + N + 1; t[q++] = k + 1; t[q++] = k + 1; t[q++] = k + N + 1; t[q++] = k + N + 2; } }
            luoi = new Mesh { name = "LuoiSong", vertices = v, triangles = t }; luoi.bounds = new Bounds(Vector3.zero, new Vector3(M(N) * 2, 12, M(N) * 2)); return luoi;
        }
        /// <summary>Dời lưới theo máy quay từng ô một để đỉnh không trượt trên sóng</summary>
        public static Vector3 Neo(Vector3 p) => new(Mathf.Round(p.x / 2.4f) * 2.4f, 0, Mathf.Round(p.z / 2.4f) * 2.4f);
    }
}
