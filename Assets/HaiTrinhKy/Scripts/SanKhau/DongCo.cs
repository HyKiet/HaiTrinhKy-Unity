using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace HTK
{
    /// <summary>Số liệu mặt đất của đảo chương 2 (Data/dao-tram.bytes, do Tools/dung-dao-tram.py sinh): độ cao và mặt nạ cỏ, lối mòn, vạt hoa, bóng cây</summary>
    public class DatDao
    {
        public readonly Heightmap cao = new(); readonly byte[] mat;
        public DatDao(byte[] b)
        {
            cao.cols = BitConverter.ToInt32(b, 0); cao.rows = BitConverter.ToInt32(b, 4); cao.x0 = BitConverter.ToSingle(b, 8); cao.y0 = BitConverter.ToSingle(b, 12); cao.step = BitConverter.ToSingle(b, 16);
            int n = cao.cols * cao.rows; cao.cm = new int[n]; for (int i = 0; i < n; i++) cao.cm[i] = BitConverter.ToInt16(b, 20 + i * 2); mat = new byte[n * 4]; Buffer.BlockCopy(b, 20 + n * 2, mat, 0, n * 4);
        }
        /// <summary>Mặt nạ tại một chỗ (toạ độ Unity), kênh 0..3 = cỏ, lối mòn, hoa, bóng</summary>
        public float Mat(float x, float z, int kenh)
        {
            float fx = (-x - cao.x0) / cao.step, fy = (-z - cao.y0) / cao.step; if (fx < 0 || fy < 0 || fx > cao.cols - 1 || fy > cao.rows - 1) return 0; int i = Mathf.Min((int)fx, cao.cols - 2), j = Mathf.Min((int)fy, cao.rows - 2); float tx = fx - i, ty = fy - j; float V(int a, int b) => mat[(b * cao.cols + a) * 4 + kenh];
            return Mathf.Lerp(Mathf.Lerp(V(i, j), V(i + 1, j), tx), Mathf.Lerp(V(i, j + 1), V(i + 1, j + 1), tx), ty) / 255f;
        }
        public Rect Vung => new(-cao.x0 - (cao.cols - 1) * cao.step, -cao.y0 - (cao.rows - 1) * cao.step, (cao.cols - 1) * cao.step, (cao.rows - 1) * cao.step);
    }

    /// <summary>
    /// Rải cỏ và hoa bằng GPU: gieo một lần theo mặt nạ, chia ô vuông, mỗi khung hình chỉ vẽ ô trong tầm máy quay.
    /// Mức chi tiết và độ thưa tính theo từng khóm trong HTKCoDay.shader (thu dần rồi mới đổi), nên đi lại không thấy cỏ nhảy từng mảng.
    /// Không tạo GameObject cho từng khóm nên cả trăm nghìn khóm vẫn nhẹ.
    /// </summary>
    [DefaultExecutionOrder(200)]
    public class DongCo : MonoBehaviour
    {
        /// <summary>Một loài: các mức chi tiết gần tới xa, khoảng cách gieo (m), tầm nhìn (m), cỡ</summary>
        [Serializable] public class Loai { public string ten; public Mesh[] luoi; public Material vat; public float cach = .3f, xa = 90, cao0 = .7f, cao1 = 1.1f; public bool hoa; public float nguong = .3f; }
        /// <summary>Gió và màu cỏ cho cảnh không có trời riêng (đảo 1B). Đảo chương 2 để trống vì DaoTram đã lo</summary>
        [Serializable] public class Rieng { public bool bat; public Color ngon = Color.green, kho = Color.yellow, goc = Color.black; public float phuongGio = 60, manhGio = .5f; }
        public Loai[] loai; public TextAsset so; public float o = 8; public Rieng rieng;
        /// <summary>Khoảng cách (m) đổi từ lưới gần sang vừa, vừa sang xa. HTKCoDay đọc cùng hai số này</summary>
        public const float GanVua = 10, VuaXa = 27; /// <summary>Luồng gió lướt qua đồng cỏ lúc trời đẹp, m/s</summary>
        public const float TocLang = 2.2f; const float Lech = .12f;
        class O { public Bounds hop; public int[] dau, dem; }
        GraphicsBuffer kho; readonly List<O> cacO = new(); MaterialPropertyBlock mpb; readonly Plane[] mat = new Plane[6]; DatDao dat;
        static readonly int Khom = Shader.PropertyToID("_Khom"), Dau = Shader.PropertyToID("_Dau"), Dem = Shader.PropertyToID("_Dem"), Xa = Shader.PropertyToID("_Xa"), Muc = Shader.PropertyToID("_Muc");
        public DatDao Dat => dat ??= new DatDao(so.bytes);
        /// <summary>Số khóm đã gieo và số tam giác vẽ ở khung hình vừa rồi (để đo)</summary>
        public int SoKhom { get; private set; } public int TamGiac { get; private set; }

        /// <summary>Gieo cả trăm nghìn khóm mất vài chục mili giây nên lúc chơi tính ở luồng nền, xong thì nạp vào GPU; cỏ hiện chậm vài khung hình</summary>
        Task<List<Vector4>> viec;
        void Awake() { if (kho != null) return; _ = Dat; var ra = transform.localToWorldMatrix; float xoay = transform.eulerAngles.y * Mathf.Deg2Rad; viec = Task.Run(() => Gieo(ra, xoay)); }
        void OnDestroy() => ThuHoi();
        void Nap(List<Vector4> ds) { SoKhom = ds.Count / 2; mpb = new(); kho = new GraphicsBuffer(GraphicsBuffer.Target.Structured, Mathf.Max(1, ds.Count), 16); kho.SetData(ds); }
        /// <summary>Có cỏ để vẽ chưa</summary>
        bool SanSang { get { if (viec == null) return kho != null; if (!viec.IsCompleted) return false; var v = viec; viec = null; if (v.IsFaulted) { Debug.LogException(v.Exception.InnerException); return false; } Nap(v.Result); return true; } }
        void OnDisable() { if (!rieng.bat) return; Shader.SetGlobalVector("_HTKGio", Vector4.zero); Shader.SetGlobalColor("_HTKCoNgon", Color.clear); }
        internal void ThuHoi() { kho?.Release(); kho = null; cacO.Clear(); }

#if UNITY_EDITOR
        internal void VeKhiDung(Camera cam)
        {
            if (!so || loai == null || loai.Length == 0) return; if (kho == null) Nap(Gieo(transform.localToWorldMatrix, transform.eulerAngles.y * Mathf.Deg2Rad)); if (rieng.bat) ApRieng(0); Ve(cam, true);
        }
#endif
        List<Vector4> Gieo(Matrix4x4 ra, float xoay)
        {
            // Đảo có thể được đặt ở chỗ khác gốc tọa độ (bến cuối hải trình): gieo theo tọa độ riêng của đảo rồi mới dời ra cảnh
            var v = Dat.Vung; var rng = new System.Random(5); float R() => (float)rng.NextDouble(); int nx = Mathf.CeilToInt(v.width / o), nz = Mathf.CeilToInt(v.height / o); var ds = new List<Vector4>(400000); cacO.Clear();
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
            {
                var x = new O { dau = new int[loai.Length], dem = new int[loai.Length] }; float thap = 1e9f, cao = -1e9f; int tong = 0;
                for (int k = 0; k < loai.Length; k++)
                {
                    var l = loai[k]; x.dau[k] = ds.Count / 2; int n = Mathf.Max(1, Mathf.RoundToInt(o / l.cach)); var tam = new List<(Vector4 a, Vector4 b)>(); float x0 = v.x + i * o, z0 = v.y + j * o;
                    for (int q = 0; q < n * n; q++)
                    {
                        float px = x0 + (q % n + R()) * o / n, pz = z0 + (q / n + R()) * o / n, m = Dat.Mat(px, pz, 0), bo = R(), sac = R(), rieng = R(), goc = R() * 6.283f, co = R(); if (m < (l.hoa ? .3f : .14f)) continue; if (l.hoa) { float h = Dat.Mat(px, pz, 2); if (h < l.nguong + bo * .5f) continue; sac = Mathf.Repeat(Mathf.PerlinNoise(px * .09f + k * 9, pz * .09f + 40) * 2.6f + (rieng - .5f) * .12f, 1); } else if (m < .35f && bo > m * 2.6f) continue;
                        // Chừa mép cho cánh lá và gió ở hai bên lối đi.
                        if (Dat.Mat(px, pz, 1) > .21f || m < .30f) continue;
                        float y = Dat.cao.Sample(px, pz); thap = Mathf.Min(thap, y); cao = Mathf.Max(cao, y); float s = Mathf.Lerp(l.cao0, l.cao1, co) * (l.hoa ? 1 : .5f + .62f * m); var cho = ra.MultiplyPoint3x4(new(px, y - .02f, pz)); tam.Add((new(cho.x, cho.y, cho.z, goc + xoay), new(l.hoa ? s : Mathf.Lerp(.87f, 1.18f, rieng), s, sac, rieng)));
                    }
                    // Xáo trộn: thứ tự trong ô cũng là thứ tự thưa dần theo khoảng cách
                    for (int q = tam.Count - 1; q > 0; q--) { int r = rng.Next(q + 1); (tam[q], tam[r]) = (tam[r], tam[q]); } foreach (var (a, b) in tam) { ds.Add(a); ds.Add(b); } x.dem[k] = tam.Count; tong += tam.Count;
                }
                if (tong == 0) continue; float be = (o + 2) * (Mathf.Abs(Mathf.Cos(xoay)) + Mathf.Abs(Mathf.Sin(xoay))); x.hop = new Bounds(ra.MultiplyPoint3x4(new(v.x + (i + .5f) * o, (thap + cao) / 2 + .6f, v.y + (j + .5f) * o)), new(be, cao - thap + 2.6f, be)); cacO.Add(x);
            }
            return ds;
        }

        void ApRieng(float t)
        {
            var g = -DaoTram.HuongLa(rieng.phuongGio); float gio = rieng.manhGio * (1 + .16f * Mathf.Sin(t * .31f)); Shader.SetGlobalVector("_HTKGio", new(g.x, g.z, gio, t * TocLang));
            Shader.SetGlobalColor("_HTKCoNgon", rieng.ngon.linear); Shader.SetGlobalColor("_HTKCoKho", rieng.kho.linear); Shader.SetGlobalColor("_HTKCoGoc", rieng.goc.linear);
        }
        void LateUpdate() { if (rieng.bat) ApRieng(Time.time); Ve(Camera.main, false); }

        // ---------- Vẽ ----------
        /// <summary>Phần khóm còn giữ ở khoảng cách d, 1 là đủ. HTKCoDay tính cùng công thức rồi thu nhỏ dần khóm sắp bỏ</summary>
        public static float ConLai(float d, float xa, bool hoa) => Mathf.Lerp(1.08f, hoa ? .45f : .34f, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(hoa ? 6 : 14, xa, d)));
        void Ve(Camera cam, bool xem)
        {
            if (!cam || !SanSang) return; GeometryUtility.CalculateFrustumPlanes(cam, mat); var p = cam.transform.position; float nhe = !xem && CaiDat.DoHoa == 0 ? .6f : 1; TamGiac = 0; float cheo = o * 1.42f + 3;
            foreach (var x in cacO)
            {
                if (!GeometryUtility.TestPlanesAABB(mat, x.hop)) continue; float d = Mathf.Sqrt(x.hop.SqrDistance(p));
                for (int k = 0; k < loai.Length; k++)
                {
                    var l = loai[k]; float xa = l.xa * nhe; if (x.dem[k] == 0 || d > xa) continue; int n = Mathf.CeilToInt(x.dem[k] * Mathf.Min(1, ConLai(d, xa, l.hoa)));
                    for (int c = 0; c < l.luoi.Length; c++)
                    {
                        // Ô nằm vắt qua hai mức thì vẽ cả hai, shader chọn cho từng khóm
                        float tu = c == 0 ? -1 : (c == 1 ? GanVua : VuaXa) * nhe, den = c == l.luoi.Length - 1 ? 1e4f : (c == 0 ? GanVua : VuaXa) * nhe; if (d * (1 - Lech) > den || (d + cheo) * (1 + Lech) < tu) continue; var m = l.luoi[c]; if (!m) continue;
                        mpb.SetBuffer(Khom, kho); mpb.SetInteger(Dau, x.dau[k]); mpb.SetFloat(Dem, x.dem[k]); mpb.SetFloat(Xa, xa); mpb.SetVector(Muc, new(tu, den, l.luoi.Length > 1 ? 1 : 0, nhe));
                        Graphics.RenderMeshPrimitives(new RenderParams(l.vat) { camera = xem ? cam : null, worldBounds = x.hop, matProps = mpb, receiveShadows = true, shadowCastingMode = ShadowCastingMode.Off }, m, 0, n); TamGiac += n * (int)m.GetIndexCount(0) / 3;
                    }
                }
            }
        }
    }
}
