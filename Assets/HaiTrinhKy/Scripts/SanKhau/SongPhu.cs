using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace HTK
{
    /// <summary>
    /// Đổi cảnh bằng sóng: nước dâng kín màn hình, đổi cảnh trong lúc che kín, rồi nước rút xuống lộ cảnh mới.
    /// Dùng: yield return song.Dang(); đổi cảnh; StartCoroutine(song.Rut()). Lúc không dùng thì không tốn lượt vẽ nào.
    /// </summary>
    public class SongPhu
    {
        Material vl; Lop lop; bool dangMo; float phu, rut, luc; int dot;
        /// <summary>Màn hình đang bị nước che kín</summary>
        public bool Kin => dangMo && phu >= 1 && rut <= 0;
        public bool CoSong => dangMo;
        // Cùng mức nước với shader HTK/SongPhu, từ màn trống đến phủ kín.
        public float Muc => rut > 0 ? 1 - rut : phu;
        /// <summary>1: con sóng đêm bão, nước sẫm và không có nắng. Tự về 0 khi sóng rút hết.</summary>
        public float toi;

        public IEnumerator Dang(float giay = 1.05f)
        {
            if (Kin) yield break; int d = ++dot; Mo(); float dau = Muc; rut = 0; for (float t = dau; t < 1; t += Buoc(giay)) { phu = Mathf.Lerp(t, t * t * (3 - 2 * t), .6f); yield return null; if (d != dot) yield break; } phu = 1; yield return null;
        }
        public IEnumerator Rut(float giay = 1.7f)
        {
            if (!dangMo) yield break; int d = ++dot; phu = 1; // con sóng mới tới thì con sóng cũ thôi
            for (float t = .0001f; t < 1; t += Buoc(giay)) { rut = Mathf.Lerp(t, 1 - (1 - t) * (1 - t), .55f); yield return null; if (d != dot) yield break; } Tat();
        }
        static float Buoc(float giay) => Mathf.Min(Time.deltaTime, .05f * Mathf.Max(1, Time.timeScale)) / giay; // khung hình đầu sau khi nạp cảnh thường dài, đừng để sóng nhảy cóc
        /// <summary>Đặt thẳng một thời điểm của con sóng (chụp ảnh, xem thử)</summary>
        public void Dat(float phu, float rut) { if (phu <= 0) { Tat(); return; } Mo(); this.phu = phu; this.rut = rut; }
        void Mo()
        {
            if (dangMo) return; dangMo = true; phu = rut = 0; luc = Random.value * 20; VatLieu(); lop ??= new Lop(); lop.vl = vl; RenderPipelineManager.beginCameraRendering += TruocKhiVe;
        }
        public void Tat() { if (!dangMo) return; dangMo = false; phu = rut = toi = 0; RenderPipelineManager.beginCameraRendering -= TruocKhiVe; }
        public void Bo() { Tat(); if (vl) Object.Destroy(vl); if (luoi) { luoi.Release(); Object.Destroy(luoi); } }
        void TruocKhiVe(ScriptableRenderContext _, Camera c)
        {
            if (c.cameraType != CameraType.Game) return; vl.SetFloat("_Phu", phu); vl.SetFloat("_Rut", rut); vl.SetFloat("_Luc", luc + Time.time); vl.SetFloat("_Toi", toi); c.GetUniversalAdditionalCameraData().scriptableRenderer.EnqueuePass(lop);
        }
        void VatLieu() { if (!vl) vl = new Material(Resources.Load<Shader>("HTKSongPhu")) { hideFlags = HideFlags.HideAndDontSave }; }
        RenderTexture luoi;
        /// <summary>Lưới nắng dưới nước, vẽ lại mỗi lần gọi; gắn vào Light.cookie</summary>
        public Texture LuoiNang()
        {
            if (!luoi) luoi = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear) { name = "LuoiNang", wrapMode = TextureWrapMode.Clamp }; VatLieu(); vl.SetFloat("_Luc", Time.time); var cu = RenderTexture.active; Graphics.SetRenderTarget(luoi); vl.SetPass(1); Graphics.DrawProceduralNow(MeshTopology.Triangles, 3); RenderTexture.active = cu; luoi.IncrementUpdateCount(); return luoi;
        }

        class Lop : ScriptableRenderPass
        {
            public Material vl; static readonly int Canh = Shader.PropertyToID("_HTKCanh"); class DuLieu { public Material vl; public TextureHandle canh; }
            public Lop() { renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing + 1; requiresIntermediateTexture = true; }
            public override void RecordRenderGraph(RenderGraph rg, ContextContainer frame)
            {
                var res = frame.Get<UniversalResourceData>(); if (res.isActiveTargetBackBuffer) return; var d = frame.Get<UniversalCameraData>().cameraTargetDescriptor; d.msaaSamples = 1; d.depthStencilFormat = UnityEngine.Experimental.Rendering.GraphicsFormat.None; var ra = UniversalRenderer.CreateRenderGraphTexture(rg, d, "_HTKSongPhu", false, FilterMode.Bilinear);
                using (var b = rg.AddRasterRenderPass<DuLieu>("HTK sóng phủ", out var p))
                {
                    p.vl = vl; p.canh = res.activeColorTexture; b.UseTexture(p.canh); b.SetRenderAttachment(ra, 0);
                    b.SetRenderFunc(static (DuLieu p, RasterGraphContext c) => { var k = c.renderGraphPool.GetTempMaterialPropertyBlock(); k.SetTexture(Canh, p.canh); c.cmd.DrawProcedural(Matrix4x4.identity, p.vl, 0, MeshTopology.Triangles, 3, 1, k); });
                }
                res.cameraColor = ra;
            }
        }
    }
}
