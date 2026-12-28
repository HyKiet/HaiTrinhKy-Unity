using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>
    /// Soi mẫu vật bằng kính lúp (góp ý G4): kính đi theo chuột, để yên trên một mẫu một lúc thì ghi nhận. Đủ mẫu mới nhận được tờ hải đồ.
    /// Mẫu vật là hư cấu, dòng nói rõ điều đó luôn hiện trên bảng. Ảnh: Resources/MauVat, do Tools/dung-mau-vat.py dựng.
    /// </summary>
    public class SoiMau
    {
        const float O = 300, Kinh = 270, To = 2.1f; public const float Giu = .9f;
        class Mau { public J d; public VisualElement o, to; public Label ten; public float giu; public bool xong; }
        readonly HoatDong h; readonly VisualElement ban, khay, kinh, vong; readonly Label loi; readonly List<Mau> mau = new(); readonly J chu; readonly Action xong; Button nut; Vector2? tro; float truoc = Time.time;
        public bool Du => mau.All(m => m.xong);

        public SoiMau(HoatDong h, VisualElement cha, J chu, Action xong)
        {
            this.h = h; this.chu = chu; this.xong = xong; ban = U.O(cha, "ban-go"); U.L(ban, "ban-go-tua lora", chu["tua"].S); khay = U.O(ban, "khay-mau");
            kinh = new VisualElement { pickingMode = PickingMode.Ignore }; kinh.AddToClassList("kinh-soi"); kinh.style.width = kinh.style.height = Kinh; var long_ = U.O(kinh, "kinh-soi-long"); long_.pickingMode = PickingMode.Ignore;
            foreach (var d in chu["mau"])
            {
                var anh = Resources.Load<Texture2D>("MauVat/" + d["ma"].S); var m = new Mau { d = d, o = U.O(khay, "o-mau") }; m.o.style.width = m.o.style.height = O; U.Anh(m.o, "o-mau-anh", anh); m.ten = U.L(m.o, "o-mau-ten lora", "?"); m.ten.pickingMode = PickingMode.Ignore;
                m.to = U.Anh(long_, "o-mau-to", anh); m.to.style.width = m.to.style.height = O * To; mau.Add(m);
            }
            loi = U.L(ban, "ban-go-dem mau-loi", chu["dan"].S); U.L(ban, "mau-hu-cau", chu["huCau"].S); khay.Add(kinh);
            vong = U.O(kinh, "phu-ve"); vong.pickingMode = PickingMode.Ignore; vong.generateVisualContent += c => { var p = c.painter2D; float k = Nham is { xong: false } m ? m.giu / Giu : 0; if (k <= 0) return; p.lineWidth = 9; p.strokeColor = Web.Mau("#ffd35c"); p.BeginPath(); p.Arc(new(Kinh / 2, Kinh / 2), Kinh / 2 - 5, -90, -90 + 360 * Mathf.Min(1, k)); p.Stroke(); };
            // Kính nằm sẵn ở góc khay, chuột vào khay thì đi theo
            ban.RegisterCallback<PointerMoveEvent>(e => tro = khay.WorldToLocal(e.position)); ban.RegisterCallback<PointerDownEvent>(e => tro = khay.WorldToLocal(e.position)); ban.schedule.Execute(Ve).Every(16); U.Vao(ban, "truoc-nho");
        }
        Mau Nham => tro is { } p ? mau.FirstOrDefault(m => m.o.layout.Contains(p)) : null;
        void Ve()
        {
            float dt = Mathf.Min(.1f, Time.time - truoc); truoc = Time.time; var g = tro ?? new Vector2(khay.layout.width - 30, khay.layout.height - 10); kinh.style.left = g.x - Kinh / 2; kinh.style.top = g.y - Kinh / 2;
            foreach (var m in mau) { var q = m.o.layout; m.to.style.left = Kinh / 2 - (g.x - q.x) * To; m.to.style.top = Kinh / 2 - (g.y - q.y) * To; } vong.MarkDirtyRepaint();
            var n = Nham; foreach (var m in mau) if (m != n && !m.xong) m.giu = 0; if (n == null) return; if (n.xong) { loi.text = n.d["chu"].S; return; } n.giu += dt; if (n.giu >= Giu) Nhan(n);
        }
        void Nhan(Mau m)
        {
            m.xong = true; m.ten.text = "✓ " + m.d["ten"].S; m.o.AddToClassList("o-mau-xong"); loi.text = m.d["chu"].S; h.g.am.Sfx("ok", .7f); if (Du) nut = U.Nut(ban, "nut ban-go-nut", chu["nut"].S, Cat);
        }
        void Cat() { if (nut == null) return; nut = null; ban.RemoveFromHierarchy(); xong(); }
        public void Bot() { var m = mau.FirstOrDefault(x => !x.xong); if (m == null) Cat(); else { tro = m.o.layout.center; Nhan(m); } }
    }
}
