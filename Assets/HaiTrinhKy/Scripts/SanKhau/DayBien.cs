using System.Collections.Generic;
using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Đáy biển của một chặng hải trình: gom chân đảo, thềm rạn quanh đá và ba luồng vào một lưới độ cao, dựng lưới cát san hô thấy được qua nước cạn,
    /// rồi gửi ảnh độ cao cho shader biển (_HTDay) để nước đổi màu, bọt ôm bờ và sóng dịu ở chỗ cạn. Tọa độ web: x sang phải, z = -d.
    /// </summary>
    public class DayBien
    {
        const float O = 2, X0 = -130, Rong = 260, Dai = 400; const int W = 131, H = 201; readonly float z0; readonly float[] h = new float[W * H]; readonly bool[] cuaDao = new bool[W * H]; Texture2D anh;
        static readonly int Day = Shader.PropertyToID("_HTDay"), Vung = Shader.PropertyToID("_HTVung");
        /// <param name="dau">Quãng đường ở đầu chặng (m)</param>
        public DayBien(float dau) { z0 = -dau - 350; System.Array.Fill(h, -14); }

        void Quet(float x, float z, float xa, System.Func<float, float, float> cao)
        {
            int i0 = Mathf.Max(0, (int)((x - xa - X0) / O)), i1 = Mathf.Min(W - 1, (int)((x + xa - X0) / O) + 1), j0 = Mathf.Max(0, (int)((z - xa - z0) / O)), j1 = Mathf.Min(H - 1, (int)((z + xa - z0) / O) + 1);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) { float y = cao(X0 + i * O - x, z0 + j * O - z); int k = j * W + i; if (y > h[k]) h[k] = y; }
        }
        /// <summary>Thềm san hô thoai thoải quanh một cụm đá bán kính r</summary>
        public void Da(float x, float z, float r) => Quet(x, z, r + 23, (a, b) => { float e = Mathf.Sqrt(a * a + b * b) - r * .75f; e += (Mathf.PerlinNoise((x + a) * .21f + 50, (z + b) * .21f + 90) - .5f) * 6.5f + (Mathf.PerlinNoise((x + a) * .07f + 10, (z + b) * .07f + 70) - .5f) * 7; return e < 0 ? -.35f : -.35f - .22f * e - .035f * e * e; });
        /// <summary>Đáy cho sẵn bằng công thức (tọa độ web)</summary>
        public void Khap(System.Func<float, float, float> cao) { for (int j = 0; j < H; j++) for (int i = 0; i < W; i++) h[j * W + i] = Mathf.Max(h[j * W + i], cao(X0 + i * O, z0 + j * O)); }
        /// <summary>Luồng cạn giữa hai dải rạn: đáy nhô lên tới độ sâu cho trước</summary>
        public void Luong(float x, float z, float nua, float sau) => Quet(x, z, 26, (a, b) => { float e = Mathf.Max(Mathf.Abs(a) - nua, Mathf.Abs(b) - 5); e = Mathf.Max(0, e + (Mathf.PerlinNoise((x + a) * .17f + 20, (z + b) * .17f + 20) - .5f) * 4); return -sau - .05f * e * e; });
        /// <summary>Lấy độ cao từ chính lưới đất của đảo (kể cả phần chìm dưới nước)</summary>
        public void Dao(Mesh m, Matrix4x4 raUnity)
        {
            var v = m.vertices; var t = m.GetTriangles(0); for (int i = 0; i < v.Length; i++) { var u = raUnity.MultiplyPoint3x4(v[i]); v[i] = new((-u.x - X0) / O, u.y, (u.z - z0) / O); }
            for (int q = 0; q < t.Length; q += 3)
            {
                Vector3 a = v[t[q]], b = v[t[q + 1]], c = v[t[q + 2]]; float mau = (b.z - c.z) * (a.x - c.x) + (c.x - b.x) * (a.z - c.z); if (Mathf.Abs(mau) < 1e-6f) continue;
                int i0 = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(a.x, b.x, c.x))), i1 = Mathf.Min(W - 1, Mathf.FloorToInt(Mathf.Max(a.x, b.x, c.x))), j0 = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(a.z, b.z, c.z))), j1 = Mathf.Min(H - 1, Mathf.FloorToInt(Mathf.Max(a.z, b.z, c.z)));
                for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) { float r = ((b.z - c.z) * (i - c.x) + (c.x - b.x) * (j - c.z)) / mau, s = ((c.z - a.z) * (i - c.x) + (a.x - c.x) * (j - c.z)) / mau; if (r < -.001f || s < -.001f || r + s > 1.001f) continue; float y = r * a.y + s * b.y + (1 - r - s) * c.y; if (y < -5) y = Mathf.Max(-14, -5 + (y + 5) * 2.7f); /* rìa lưới đảo dốc dần xuống biển sâu, không để lộ mép */ int k = j * W + i; if (y > h[k]) h[k] = y; if (y > -8) cuaDao[k] = true; }
            }
        }
        /// <summary>Lưới đất đảo bỏ phần chìm sâu: chỗ ấy đáy biển của DayBien lo, nếu để cả tấm thì mép lưới lòi ra ở cảnh cắt biển</summary>
        public Mesh DatNoi(Mesh m, Matrix4x4 raUnity)
        {
            var v = m.vertices; var t = m.GetTriangles(0); var giu = new List<int>(t.Length); for (int q = 0; q < t.Length; q += 3) if (Mathf.Max(raUnity.MultiplyPoint3x4(v[t[q]]).y, raUnity.MultiplyPoint3x4(v[t[q + 1]]).y, raUnity.MultiplyPoint3x4(v[t[q + 2]]).y) > SauNhat) { giu.Add(t[q]); giu.Add(t[q + 1]); giu.Add(t[q + 2]); }
            datNoi = Object.Instantiate(m); datNoi.SetTriangles(giu, 0); return datNoi;
        }
        const float SauNhat = -6.1f; Mesh datNoi;
        /// <summary>Độ sâu tại một điểm (tọa độ web), để thuyền dịu sóng ở chỗ cạn</summary>
        public float Cao(float x, float z) { int i = Mathf.Clamp(Mathf.RoundToInt((x - X0) / O), 0, W - 1), j = Mathf.Clamp(Mathf.RoundToInt((z - z0) / O), 0, H - 1); return h[j * W + i]; }

        /// <summary>Dựng lưới đáy vào cha và gửi ảnh độ cao cho shader</summary>
        public void Xong(Transform cha, Material vl) { Gui(); DungLuoi(cha, vl); }
        /// <summary>Chỉ gửi ảnh độ cao cho shader, không dựng lưới</summary>
        public void Gui()
        {
            anh = new Texture2D(W, H, TextureFormat.RHalf, false, true) { name = "DayBien", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; var px = new Unity.Collections.NativeArray<ushort>(W * H, Unity.Collections.Allocator.Temp); for (int i = 0; i < px.Length; i++) px[i] = Mathf.FloatToHalf(h[i]); anh.SetPixelData(px, 0); px.Dispose(); anh.Apply(false, true);
            Shader.SetGlobalTexture(Day, anh); Shader.SetGlobalVector(Vung, new Vector4(X0 - O / 2, z0 - O / 2, W * O, H * O));
        }
        void DungLuoi(Transform cha, Material vl)
        {
            // Lưới cát san hô: chỉ những ô đủ nông để thấy, trừ chỗ đảo đã có đất của mình
            var v = new List<Vector3>(); var c = new List<Color>(); var t = new List<int>(); var so = new int[W * H]; System.Array.Fill(so, -1); Color cat = Web.Mau("#efdcae"), sau = Web.Mau("#5f8088"); var san = new[] { Web.Mau("#c97a62"), Web.Mau("#b8637f"), Web.Mau("#7d9a6b"), Web.Mau("#c9a05a"), Web.Mau("#6f8f94") };
            int Dinh(int i, int j)
            {
                int k = j * W + i; if (so[k] >= 0) return so[k]; float x = X0 + i * O, z = z0 + j * O, y = h[k], n = Mathf.PerlinNoise(x * .19f + 31, z * .19f + 77), n2 = Mathf.PerlinNoise(x * .47f + 5, z * .47f + 9); var m = Color.Lerp(cat, sau, Mathf.InverseLerp(-1.2f, -8, y)); int loai = (int)(Mathf.PerlinNoise(x * .06f + 3, z * .06f + 8) * 9.9f) % 5;
                float ran = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.46f, .62f, n)) * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-.2f, -.8f, y)); m = Color.Lerp(m, san[loai], ran * .85f) * (.82f + .32f * n2); m.a = 1; so[k] = v.Count; v.Add(Web.T3(x, y - .06f + ran * n2 * .7f, z)); c.Add(m); return so[k];
            }
            for (int j = 0; j < H - 1; j++) for (int i = 0; i < W - 1; i++) { int k = j * W + i; if (Mathf.Max(h[k], h[k + 1], h[k + W], h[k + W + 1]) < -12.5f || cuaDao[k] && cuaDao[k + 1] && cuaDao[k + W] && cuaDao[k + W + 1]) continue; int a = Dinh(i, j), b = Dinh(i + 1, j), d = Dinh(i, j + 1), e = Dinh(i + 1, j + 1); t.AddRange(new[] { a, b, d, b, e, d }); }
            if (v.Count == 0) return; var me = new Mesh { name = "DayBien" }; me.SetVertices(v); me.SetColors(c); me.SetUVs(0, new Vector2[v.Count]); me.SetTriangles(t, 0); me.RecalculateNormals(); me.RecalculateBounds(); var r = Hinh.Tao("DayBien", me, vl, Color.white, cha); r.receiveShadows = true;
        }
        /// <summary>Không có bản đồ đáy: biển sâu khắp nơi (màn hình đầu, nền trang chữ)</summary>
        public static void Tat() => Shader.SetGlobalVector(Vung, Vector4.zero);
        public void Bo() { if (anh) Object.Destroy(anh); if (datNoi) Object.Destroy(datNoi); }
    }
}
