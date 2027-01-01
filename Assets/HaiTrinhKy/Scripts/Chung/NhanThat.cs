using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>
    /// Nhãn cố định ở góc trái dưới (thẩm định sử 1.2): Tư liệu thật (viền liền, triện đỏ) hay Tình huống mô phỏng (viền nét đứt, giấy nhạt).
    /// Hai nhãn khác nhau cả hình lẫn màu. Dùng chung cho cảnh Game và đảo 1B; hoạt động nào mang nhãn nào khai ở "nhan" trong loi-choi-moi.json.
    /// </summary>
    public class NhanThat : VisualElement
    {
        public const string That = "that", MoPhong = "mo-phong";
        readonly Label chu, phu; string dang;
        public NhanThat()
        {
            AddToClassList("nhan-that"); pickingMode = PickingMode.Ignore; var hinh = new VisualElement { pickingMode = PickingMode.Ignore }; hinh.AddToClassList("nhan-that-hinh"); hinh.generateVisualContent += VeHinh; Add(hinh);
            var cot = new VisualElement { pickingMode = PickingMode.Ignore }; Add(cot); cot.Add(chu = new Label { pickingMode = PickingMode.Ignore }); chu.AddToClassList("nhan-that-chu"); cot.Add(phu = new Label { pickingMode = PickingMode.Ignore }); phu.AddToClassList("nhan-that-phu"); generateVisualContent += VeVien; Dat(null, null, null);
        }
        /// <summary>loai: That, MoPhong hay rỗng (ẩn). them: dòng "phỏng dựng" khi gộp nhiều năm hoặc phóng to đảo, không có thì null</summary>
        public void Dat(string loai, string ten, string them)
        {
            string khoa = loai + "|" + ten + "|" + them; if (khoa == dang) return; dang = khoa; style.display = string.IsNullOrEmpty(loai) ? DisplayStyle.None : DisplayStyle.Flex; EnableInClassList("nhan-that-mo-phong", loai == MoPhong);
            chu.text = ten ?? ""; phu.text = them ?? ""; phu.style.display = string.IsNullOrEmpty(them) ? DisplayStyle.None : DisplayStyle.Flex; this.Query<VisualElement>().ForEach(e => e.MarkDirtyRepaint());
        }
        bool Gia => ClassListContains("nhan-that-mo-phong");
        void VeVien(MeshGenerationContext c)
        {
            var p = c.painter2D; var r = new Rect(1.5f, 1.5f, layout.width - 3, layout.height - 3); if (r.width <= 0) return; p.lineWidth = 2.5f; p.strokeColor = Web.Mau(Gia ? "#3f6672" : "#91291b"); var g = new[] { r.min, new Vector2(r.xMax, r.y), r.max, new Vector2(r.x, r.yMax) };
            for (int i = 0; i < 4; i++) { Vector2 a = g[i], z = g[(i + 1) % 4]; float dai = Vector2.Distance(a, z); int n = Gia ? Mathf.Max(2, Mathf.RoundToInt(dai / 15)) : 1; for (int k = 0; k < n; k++) { p.BeginPath(); p.MoveTo(Vector2.Lerp(a, z, k / (float)n)); p.LineTo(Vector2.Lerp(a, z, (k + (Gia ? .58f : 1)) / n)); p.Stroke(); } }
        }
        /// <summary>Tư liệu thật: con triện vuông đỏ. Mô phỏng: khối lập phương vẽ nét.</summary>
        void VeHinh(MeshGenerationContext c)
        {
            var p = c.painter2D; var r = c.visualElement.contentRect; float s = Mathf.Min(r.width, r.height); if (s <= 0) return; Vector2 P(float x, float y) => r.min + new Vector2(x, y) * s;
            void Net(float day, string mau, bool dong, params float[] d) { p.lineWidth = day * s; p.strokeColor = Web.Mau(mau); p.BeginPath(); p.MoveTo(P(d[0], d[1])); for (int i = 2; i < d.Length; i += 2) p.LineTo(P(d[i], d[i + 1])); if (dong) p.ClosePath(); p.Stroke(); }
            if (Gia) { Net(.07f, "#3f6672", true, .5f, .06f, .9f, .28f, .9f, .74f, .5f, .96f, .1f, .74f, .1f, .28f); Net(.07f, "#3f6672", false, .1f, .28f, .5f, .5f, .9f, .28f); Net(.07f, "#3f6672", false, .5f, .5f, .5f, .96f); return; }
            p.fillColor = Web.Mau("#B3261E"); p.BeginPath(); p.MoveTo(P(.05f, .08f)); p.LineTo(P(.93f, .04f)); p.LineTo(P(.96f, .95f)); p.LineTo(P(.07f, .93f)); p.ClosePath(); p.Fill(); Net(.06f, "#fff3da", true, .18f, .19f, .82f, .17f, .83f, .82f, .19f, .81f); Net(.11f, "#fff3da", false, .32f, .5f, .46f, .65f, .71f, .34f);
        }
    }
}
