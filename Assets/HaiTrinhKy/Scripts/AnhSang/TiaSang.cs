using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace HTK
{
    /// <summary>
    /// Tia nắng xuyên kẽ lá, qua cửa sổ; quầng sáng quanh đèn và chùm đèn pin. Vẽ ở nửa độ phân giải rồi chồng lên hình, trước hậu kỳ.
    /// Độ mạnh và số bước lấy từ AnhSang (theo từng trời và mức đồ họa); mạnh bằng 0 thì không tốn gì.
    /// </summary>
    public class TiaSang : ScriptableRendererFeature
    {
        public Shader shader; Material vat; Luot luot;
        public override void Create() { luot = new Luot { renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing }; }
        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData data)
        {
            if (!shader || data.cameraData.cameraType != CameraType.Game || !AnhSang.CoTia) return;
            if (!vat) vat = CoreUtils.CreateEngineMaterial(shader);
            luot.Gan(vat); luot.ConfigureInput(ScriptableRenderPassInput.Depth); luot.requiresIntermediateTexture = true; renderer.EnqueuePass(luot);
        }
        protected override void Dispose(bool _) { CoreUtils.Destroy(vat); vat = null; }

        class Luot : ScriptableRenderPass
        {
            const int MaxDen = 8; static readonly int So = Shader.PropertyToID("_TiaSo"), Pha = Shader.PropertyToID("_TiaPha"), Mau = Shader.PropertyToID("_TiaMau"), Co = Shader.PropertyToID("_TiaCo"), Huong = Shader.PropertyToID("_TiaHuong"), DenCho = Shader.PropertyToID("_TiaDenCho"), DenMau = Shader.PropertyToID("_TiaDenMau"), DenHuong = Shader.PropertyToID("_TiaDenHuong"), SoDen = Shader.PropertyToID("_TiaSoDen");
            Material vat; readonly Vector4[] cho = new Vector4[MaxDen], mau = new Vector4[MaxDen], huong = new Vector4[MaxDen];
            public void Gan(Material m) { vat = m; profilingSampler ??= new ProfilingSampler("Tia sang"); }
            class DuLieu { public Material vat; public int luot; public TextureHandle nguon; public Vector2 huong; }

            public override void RecordRenderGraph(RenderGraph g, ContextContainer khung)
            {
                var tn = khung.Get<UniversalResourceData>(); var cam = khung.Get<UniversalCameraData>(); var den = khung.Get<UniversalLightData>(); if (tn.isActiveTargetBackBuffer || !tn.cameraDepthTexture.IsValid()) return;
                DatSo(den); int w = Mathf.Max(1, cam.cameraTargetDescriptor.width / 2), h = Mathf.Max(1, cam.cameraTargetDescriptor.height / 2); vat.SetVector(Co, new(1f / w, 1f / h, w, h));
                var td = new TextureDesc(w, h) { format = UnityEngine.Experimental.Rendering.GraphicsFormat.B10G11R11_UFloatPack32, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = "_TiaA", clearBuffer = false };
                var a = g.CreateTexture(td); td.name = "_TiaB"; var b = g.CreateTexture(td);
                Ve(g, tn, "Tia sang: do tia", TextureHandle.nullHandle, a, 0, default); Ve(g, tn, "Tia sang: lam min ngang", a, b, 1, Vector2.right); Ve(g, tn, "Tia sang: lam min doc", b, a, 1, Vector2.up); Ve(g, tn, "Tia sang: chong len", a, tn.activeColorTexture, 2, default);
            }
            void Ve(RenderGraph g, UniversalResourceData tn, string ten, TextureHandle nguon, TextureHandle dich, int luot, Vector2 huong)
            {
                using var x = g.AddRasterRenderPass<DuLieu>(ten, out var d, profilingSampler); d.vat = vat; d.luot = luot; d.nguon = nguon; d.huong = huong;
                if (nguon.IsValid()) x.UseTexture(nguon); x.UseTexture(tn.cameraDepthTexture); if (luot == 0 && tn.mainShadowsTexture.IsValid()) x.UseTexture(tn.mainShadowsTexture); x.SetRenderAttachment(dich, 0, AccessFlags.Write); x.AllowGlobalStateModification(true);
                x.SetRenderFunc(static (DuLieu d, RasterGraphContext c) => { c.cmd.SetGlobalVector(Huong, d.huong); if (d.nguon.IsValid()) Blitter.BlitTexture(c.cmd, d.nguon, new Vector4(1, 1, 0, 0), d.vat, d.luot); else Blitter.BlitTexture(c.cmd, new Vector4(1, 1, 0, 0), d.vat, d.luot); });
            }
            void DatSo(UniversalLightData l)
            {
                var v = AnhSang.Dang; vat.SetVector(So, new(AnhSang.SoBuoc, v.tiaXa, v.tia, v.tiaCao)); vat.SetVector(Pha, new(.68f, .05f, v.tiaDen, v.tiaNen));
                int n = 0; var ds = l.visibleLights; Color nang = Color.black;
                for (int i = 0; i < ds.Length; i++)
                {
                    var x = ds[i]; if (i == l.mainLightIndex) { nang = x.finalColor; continue; } if (n == MaxDen || v.tiaDen <= 0 || x.lightType is not (LightType.Point or LightType.Spot)) continue; bool pin = x.lightType == LightType.Spot; if (pin && x.spotAngle > 90) continue;
                    var m = x.localToWorldMatrix; cho[n] = m.GetColumn(3); cho[n].w = 1 / Mathf.Max(x.range, .01f); mau[n] = x.finalColor; mau[n].w = pin ? 1 : 0; huong[n] = ((Vector3)m.GetColumn(2)).normalized; huong[n].w = Mathf.Cos(x.spotAngle * .5f * Mathf.Deg2Rad); n++;
                }
                vat.SetColor(Mau, nang * v.tiaNang); vat.SetInteger(SoDen, n); vat.SetVectorArray(DenCho, cho); vat.SetVectorArray(DenMau, mau); vat.SetVectorArray(DenHuong, huong);
            }
        }
    }
}
