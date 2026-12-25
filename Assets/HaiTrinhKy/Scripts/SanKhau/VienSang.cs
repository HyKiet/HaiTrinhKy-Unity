using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace HTK
{
    /// <summary>
    /// Viền sáng ôm quanh mô hình có việc cần làm: nhìn thấy từ xa, bị che thì mờ đi, lại gần thì đậm lên.
    /// Dùng: var v = VienSang.Vat(transform); ... v.Bo(). Không có vật nào thì không tốn lượt vẽ nào.
    /// </summary>
    public class VienSang
    {
        static readonly List<VienSang> ds = new(); static Material chung; static Lop lop;
        readonly List<(Renderer r, int so, Material m)> ve = new(); readonly List<(Mesh g, int so, Matrix4x4 M, Material m)> bong = new(); readonly List<Material> vl = new();
        /// <summary>0..1 độ sáng; ganLai: người chơi đang đứng cạnh hoặc trỏ chuột vào</summary>
        public float manh = .8f, lap; public bool ganLai, an; Bounds? hop;

        /// <summary>Viền quanh các vật đang hiện. hop: chỉ lấy phần nằm trong hộp này (tọa độ thế giới), dùng khi vật nằm chung lưới với căn nhà.</summary>
        public static VienSang Vat(Bounds? hop, params Transform[] vat)
        {
            var v = new VienSang { hop = hop }; foreach (var t in vat) if (t) foreach (var r in t.GetComponentsInChildren<Renderer>()) if (r is MeshRenderer or SkinnedMeshRenderer) v.Them(r); return v.Vao();
        }
        public static VienSang Vat(params Transform[] vat) => Vat(null, vat);
        /// <summary>Bóng của vật chưa dựng, đặt tại chỗ nó sẽ đứng (vật đang tắt hoặc đang thu nhỏ cũng được)</summary>
        public static VienSang Bong(float lap, params Transform[] vat) { var v = new VienSang { lap = lap }; foreach (var t in vat) if (t) v.Them(t, Matrix4x4.TRS(t.position, t.rotation, t.lossyScale.x < .01f ? Vector3.one : t.lossyScale)); return v.Vao(); }
        /// <summary>Bóng của một prefab đặt ở chỗ cho trước</summary>
        public static VienSang Bong(float lap, Transform mau, Matrix4x4 dat) { var v = new VienSang { lap = lap }; v.Them(mau, dat); return v.Vao(); }
        void Them(Transform t, Matrix4x4 dat)
        {
            foreach (var f in t.GetComponentsInChildren<MeshFilter>(true)) if (f.sharedMesh && f.TryGetComponent<MeshRenderer>(out var r)) { var M = dat * t.worldToLocalMatrix * f.transform.localToWorldMatrix; var ms = r.sharedMaterials; for (int i = 0; i < f.sharedMesh.subMeshCount; i++) { var m = ms[Mathf.Min(i, ms.Length - 1)]; if (m && m.renderQueue < 3000) bong.Add((f.sharedMesh, i, M, Lieu(m))); } }
        }
        void Them(Renderer r) { var ms = r.sharedMaterials; for (int i = 0; i < ms.Length; i++) if (ms[i] && ms[i].renderQueue < 3000) ve.Add((r, i, Lieu(ms[i]))); }
        /// <summary>Lá cây cắt theo ảnh, còn lại lấy nguyên khối</summary>
        Material Lieu(Material goc)
        {
            bool cat = goc && goc.HasProperty("_Cat") && goc.HasProperty("_BaseMap"); var anh = cat ? goc.GetTexture("_BaseMap") : null; foreach (var x in vl) if (x.GetTexture("_BaseMap") == anh && (x.GetFloat("_Cat") > 0) == cat) return x;
            var m = new Material(Do()) { hideFlags = HideFlags.HideAndDontSave }; m.SetTexture("_BaseMap", anh); m.SetFloat("_Cat", cat ? goc.GetFloat("_Cat") : 0); if (hop is { } h) { m.SetVector("_HopTam", h.center); m.SetVector("_HopNua", h.extents); } vl.Add(m); return m;
        }
        VienSang Vao() { if (ve.Count + bong.Count > 0) { ds.Add(this); Mo(); } return this; }
        public bool Rong => ve.Count + bong.Count == 0;
        public void Bo() { ds.Remove(this); foreach (var m in vl) UnityEngine.Object.Destroy(m); vl.Clear(); ve.Clear(); bong.Clear(); if (ds.Count == 0) Dong(); }

        // ---------- Lượt vẽ ----------
        static Shader Do() => Resources.Load<Shader>("HTKVien"); static bool dangMo;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void DatLai() { Dong(); ds.Clear(); chung = null; lop = null; }
        static void Mo() { if (dangMo) return; dangMo = true; if (!chung) chung = new Material(Do()) { hideFlags = HideFlags.HideAndDontSave }; lop ??= new Lop(); RenderPipelineManager.beginCameraRendering += TruocKhiVe; }
        static void Dong() { if (!dangMo) return; dangMo = false; RenderPipelineManager.beginCameraRendering -= TruocKhiVe; }
        static void TruocKhiVe(ScriptableRenderContext _, Camera c)
        {
            if (c.cameraType != CameraType.Game || c.cullingMask == 0) return; Vector4 vung = new(1, 1, 0, 0); var P = GeometryUtility.CalculateFrustumPlanes(c); lop.lam.Clear(); float nhip = .88f + .12f * Mathf.Sin(Time.time * 3.2f);
            foreach (var v in ds)
            {
                if (v.an) continue; bool co = false; float m = Mathf.Clamp01(v.manh) * (v.ganLai ? 1 : nhip);
                foreach (var (r, _, _) in v.ve) if (r && r.enabled && r.gameObject.activeInHierarchy) co |= Goi(c, P, v.hop ?? r.bounds, ref vung);
                foreach (var (g, _, M, _) in v.bong) co |= Goi(c, P, GeometryUtility.CalculateBounds(Goc8(g.bounds), M), ref vung);
                if (!co) continue; lop.lam.Add(v); foreach (var x in v.vl) { x.SetFloat("_Manh", m); x.SetFloat("_Lap", v.lap * nhip); }
            }
            if (lop.lam.Count == 0) return; float dem = 20f / 1080; chung.SetVector("_Vung", new(Mathf.Clamp01(vung.x - dem), Mathf.Clamp01(vung.y - dem), Mathf.Clamp01(vung.z + dem), Mathf.Clamp01(vung.w + dem))); chung.SetColor("_Mau", new Color(1.3f, .74f, .15f)); chung.SetFloat("_Net", 3.2f);
            c.GetUniversalAdditionalCameraData().scriptableRenderer.EnqueuePass(lop);
        }
        static Vector3[] Goc8(Bounds b) { var a = new Vector3[8]; for (int i = 0; i < 8; i++) a[i] = b.center + Vector3.Scale(b.extents, new((i & 1) * 2 - 1, (i & 2) - 1, (i >> 1 & 2) - 1)); return a; }
        /// <summary>Nới vùng màn hình phải dò cho vừa hộp bao; ngoài tầm nhìn thì bỏ qua</summary>
        static bool Goi(Camera c, Plane[] P, Bounds b, ref Vector4 v)
        {
            if (!GeometryUtility.TestPlanesAABB(P, b)) return false;
            foreach (var g in Goc8(b)) { var p = c.WorldToViewportPoint(g); if (p.z < .05f) { v = new(0, 0, 1, 1); return true; } v = new(Mathf.Min(v.x, p.x), Mathf.Min(v.y, p.y), Mathf.Max(v.z, p.x), Mathf.Max(v.w, p.y)); } return true;
        }

        class Lop : ScriptableRenderPass
        {
            public readonly List<VienSang> lam = new(); static readonly int Mat = Shader.PropertyToID("_HTKVienMat"), Nhoe = Shader.PropertyToID("_HTKVienNhoe"); class DuLieu { public List<VienSang> lam; public Material vl; public TextureHandle mat, nhoe; public int luot; }
            public Lop() { renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing; ConfigureInput(ScriptableRenderPassInput.Depth); }
            public override void RecordRenderGraph(RenderGraph rg, ContextContainer frame)
            {
                var res = frame.Get<UniversalResourceData>(); var d = frame.Get<UniversalCameraData>().cameraTargetDescriptor; d.msaaSamples = 1; d.depthStencilFormat = UnityEngine.Experimental.Rendering.GraphicsFormat.None; d.graphicsFormat = UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm;
                var mat = UniversalRenderer.CreateRenderGraphTexture(rg, d, "_HTKVienMat", true, FilterMode.Bilinear);
                using (var b = rg.AddRasterRenderPass<DuLieu>("HTK viền: mặt nạ", out var p))
                {
                    p.lam = lam; b.SetRenderAttachment(mat, 0); if (res.cameraDepthTexture.IsValid()) b.UseTexture(res.cameraDepthTexture);
                    b.SetRenderFunc(static (DuLieu p, RasterGraphContext c) => { foreach (var v in p.lam) { foreach (var (r, so, m) in v.ve) if (r && r.enabled && r.gameObject.activeInHierarchy) c.cmd.DrawRenderer(r, m, so, 0); foreach (var (g, so, M, m) in v.bong) c.cmd.DrawMesh(g, M, m, so, 0); } });
                }
                // Quầng sáng làm nhòe ở một phần tư cỡ ảnh cho rẻ, phóng lên lại vẫn mịn
                d.width = Mathf.Max(1, d.width / 4); d.height = Mathf.Max(1, d.height / 4); d.graphicsFormat = UnityEngine.Experimental.Rendering.GraphicsFormat.R8_UNorm; var n1 = UniversalRenderer.CreateRenderGraphTexture(rg, d, "_HTKVienNhoe1", true, FilterMode.Bilinear); var n2 = UniversalRenderer.CreateRenderGraphTexture(rg, d, "_HTKVienNhoe2", true, FilterMode.Bilinear);
                Phu("HTK viền: nhòe ngang", 1, mat, TextureHandle.nullHandle, n1); Phu("HTK viền: nhòe dọc", 2, n1, TextureHandle.nullHandle, n2); Phu("HTK viền: nét", 3, mat, n2, res.activeColorTexture);
                void Phu(string ten, int luot, TextureHandle tu, TextureHandle nhoe, TextureHandle ra)
                {
                    using var b = rg.AddRasterRenderPass<DuLieu>(ten, out var p); p.vl = chung; p.mat = tu; p.nhoe = nhoe; p.luot = luot; b.SetRenderAttachment(ra, 0); b.UseTexture(tu); if (nhoe.IsValid()) b.UseTexture(nhoe);
                    b.SetRenderFunc(static (DuLieu p, RasterGraphContext c) => { var k = c.renderGraphPool.GetTempMaterialPropertyBlock(); k.SetTexture(Mat, p.mat); if (p.nhoe.IsValid()) k.SetTexture(Nhoe, p.nhoe); c.cmd.DrawProcedural(Matrix4x4.identity, p.vl, p.luot, MeshTopology.Triangles, 6, 1, k); });
                }
            }
        }
    }
}
