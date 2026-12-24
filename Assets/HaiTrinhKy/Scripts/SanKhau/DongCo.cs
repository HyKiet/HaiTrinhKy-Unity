using System;
using System.Collections.Generic;
using System.Linq;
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
    /// Rải cỏ và hoa bằng GPU: gieo một lần theo mặt nạ, chia ô 12 m, mỗi khung hình chỉ vẽ ô trong tầm máy quay và thưa dần theo khoảng cách.
    /// Không tạo GameObject cho từng khóm nên cả trăm nghìn khóm vẫn nhẹ.
    /// </summary>
    [DefaultExecutionOrder(200)]
    public class DongCo : MonoBehaviour
    {
        /// <summary>Một loài: ba mức chi tiết gần tới xa, khoảng cách gieo (m), tầm nhìn (m), cỡ</summary>
        [Serializable] public class Loai { public string ten; public Mesh[] luoi; public Material vat; public float cach = .3f, xa = 90, cao0 = .7f, cao1 = 1.1f; public bool hoa; public float nguong = .3f; }
        public Loai[] loai; public TextAsset so; public float o = 12;
        class O { public Bounds hop; public int[] dau, dem; }
        GraphicsBuffer kho; readonly List<O> cacO = new(); MaterialPropertyBlock mpb; readonly Plane[] mat = new Plane[6]; DatDao dat;
        static readonly int Khom = Shader.PropertyToID("_Khom"), Dau = Shader.PropertyToID("_Dau"), Xa = Shader.PropertyToID("_Xa"), Rong = Shader.PropertyToID("_Rong");
        public DatDao Dat => dat ??= new DatDao(so.bytes);
        /// <summary>Số khóm đã gieo và số tam giác vẽ ở khung hình vừa rồi (để đo)</summary>
        public int SoKhom { get; private set; } public int TamGiac { get; private set; }

        void Awake() => Gieo();
        void OnDestroy() => kho?.Release();
        void Gieo()
        {
            var v = Dat.Vung; var rng = new System.Random(5); float R() => (float)rng.NextDouble(); int nx = Mathf.CeilToInt(v.width / o), nz = Mathf.CeilToInt(v.height / o); var ds = new List<Vector4>(400000); mpb = new();
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
            {
                var x = new O { dau = new int[loai.Length], dem = new int[loai.Length] }; float thap = 1e9f, cao = -1e9f; int tong = 0;
                for (int k = 0; k < loai.Length; k++)
                {
                    var l = loai[k]; x.dau[k] = ds.Count / 2; int n = Mathf.RoundToInt(o / l.cach); var tam = new List<(Vector4 a, Vector4 b)>(); float x0 = v.x + i * o, z0 = v.y + j * o;
                    for (int q = 0; q < n * n; q++)
                    {
                        float px = x0 + (q % n + R()) * o / n, pz = z0 + (q / n + R()) * o / n, m = Dat.Mat(px, pz, 0), bo = R(), sac = R(), rieng = R(), goc = R() * 6.283f, co = R(); if (m < (l.hoa ? .3f : .14f)) continue; if (l.hoa) { float h = Dat.Mat(px, pz, 2); if (h < l.nguong + bo * .5f) continue; sac = Mathf.Repeat(Mathf.PerlinNoise(px * .09f + k * 9, pz * .09f + 40) * 2.6f + (rieng - .5f) * .12f, 1); } else if (m < .35f && bo > m * 2.6f) continue;
                        float y = Dat.cao.Sample(px, pz); thap = Mathf.Min(thap, y); cao = Mathf.Max(cao, y); float s = Mathf.Lerp(l.cao0, l.cao1, co) * (l.hoa ? 1 : .5f + .62f * m); tam.Add((new(px, y - .02f, pz, goc), new(l.hoa ? s : Mathf.Lerp(.9f, 1.25f, rieng), s, sac, rieng)));
                    }
                    // Xáo trộn để khi vẽ thưa chỉ cần lấy phần đầu
                    for (int q = tam.Count - 1; q > 0; q--) { int r = rng.Next(q + 1); (tam[q], tam[r]) = (tam[r], tam[q]); } foreach (var (a, b) in tam) { ds.Add(a); ds.Add(b); } x.dem[k] = tam.Count; tong += tam.Count;
                }
                if (tong == 0) continue; x.hop = new Bounds(new(v.x + (i + .5f) * o, (thap + cao) / 2 + .6f, v.y + (j + .5f) * o), new(o + 2, cao - thap + 2.6f, o + 2)); cacO.Add(x);
            }
            SoKhom = ds.Count / 2; kho = new GraphicsBuffer(GraphicsBuffer.Target.Structured, Mathf.Max(1, ds.Count), 16); kho.SetData(ds);
        }
        void LateUpdate()
        {
            var cam = Camera.main; if (!cam || kho == null) return; GeometryUtility.CalculateFrustumPlanes(cam, mat); var p = cam.transform.position; float mat_ = CaiDat.DoHoa == 0 ? .55f : 1; TamGiac = 0;
            foreach (var x in cacO)
            {
                if (!GeometryUtility.TestPlanesAABB(mat, x.hop)) continue; float d = Mathf.Sqrt(x.hop.SqrDistance(p));
                for (int k = 0; k < loai.Length; k++)
                {
                    var l = loai[k]; if (x.dem[k] == 0 || d > l.xa * mat_) continue; int c = l.luoi.Length == 1 ? 0 : d < 14 ? 0 : d < 42 ? 1 : 2; float thua = l.hoa ? Mathf.Lerp(1, .45f, d / l.xa) : c == 0 ? 1 : Mathf.Lerp(.95f, .4f, (d - 14) / (l.xa - 14)); int n = Mathf.CeilToInt(x.dem[k] * thua * mat_); var m = l.luoi[c];
                    mpb.SetBuffer(Khom, kho); mpb.SetInteger(Dau, x.dau[k]); mpb.SetFloat(Xa, l.xa * mat_); mpb.SetFloat(Rong, l.hoa ? 1 : c == 0 ? 1 : c == 1 ? 1.35f : 1.9f);
                    Graphics.RenderMeshPrimitives(new RenderParams(l.vat) { worldBounds = x.hop, matProps = mpb, receiveShadows = true, shadowCastingMode = ShadowCastingMode.Off }, m, 0, n); TamGiac += n * (int)m.GetIndexCount(0) / 3;
                }
            }
        }
    }
}
