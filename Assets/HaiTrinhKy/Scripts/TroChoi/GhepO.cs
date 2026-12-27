using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>
    /// Ghép thẻ vào ô (hải đồ, Toàn đồ 1838, bảng ghim theo năm): kéo thẻ thả vào ô, hoặc bấm thẻ rồi bấm ô.
    /// Dữ liệu là một câu đố trong noi-dung.json: items, slots (accepts, x, y theo %), why.
    /// </summary>
    public partial class GhepO
    {
        public enum Kieu { Hang, HaiDo, ToanDo }
        class The { public string id, nhan; public VisualElement e; public string o; }
        class O { public string id, nhan, nhanDung; public VisualElement e; public Label chu; public The co; }
        readonly HoatDong h; readonly VisualElement cha, ban; readonly List<The> the = new(); readonly List<O> o = new(); readonly J cau; readonly string loi; readonly Kieu kieu; readonly Action<string> dung; readonly Action xong; The chon; Label huongDan, dem; (The t, Vector2 tu, bool keo, int id)? keo; VisualElement bong; readonly VisualElement goc; VisualElement duong; IVisualElementScheduledItem veTuyen; Vector2 tu, den; float duongLuc = -9; bool duongDung, sang;
        /// <summary>Tiền tố của mã lỗi trong nhật ký, ví dụ "map" thành map:cu-lao-re</summary>
        readonly string ma; public int SoSai { get; private set; }
        /// <summary>Hải âu chỉ chỗ: ô trống kế tiếp và thẻ của nó sáng lên</summary>
        public bool Sang { get => sang; set { sang = value; Ve(); } }

        public GhepO(HoatDong h, VisualElement cha, J cau, Kieu kieu, string ma, string loi, Action xong, Action<string> dung = null)
        {
            this.h = h; this.cha = cha; this.cau = cau; this.kieu = kieu; this.ma = ma; this.loi = loi; this.xong = xong; this.dung = dung; goc = U.O(cha, "ghep ghep-" + kieu.ToString().ToLower());
            ban = U.O(goc, kieu == Kieu.Hang ? "ghep-cac-cot" : "ghep-ban"); if (kieu == Kieu.HaiDo) { ban.style.backgroundImage = new StyleBackground((Texture2D)h.g.sanKhau.vatHaiDo.GetTexture("_BaseMap")); ban.AddToClassList("to-hai-do"); } if (kieu == Kieu.ToanDo) { ban.style.backgroundImage = new StyleBackground((Texture2D)h.g.sanKhau.vatToanDo.GetTexture("_BaseMap")); ban.AddToClassList("to-hai-do"); }
            duong = U.O(ban, "phu-ve"); duong.pickingMode = PickingMode.Ignore; duong.generateVisualContent += VeDuong;
            foreach (var s in cau["slots"])
            {
                var x = new O { id = s["id"].S, nhan = s["label"].S, nhanDung = s["accepts"].S }; var bao = ban; if (kieu == Kieu.Hang) { bao = U.O(ban, "ghep-cot"); U.L(bao, "ghep-nam lora", x.nhan); }
                x.e = U.O(bao, kieu == Kieu.HaiDo ? "ghep-o hai-do-o" : "ghep-o"); x.chu = U.L(x.e, kieu == Kieu.HaiDo ? "ghep-o-chu lora" : "ghep-o-chu b", kieu == Kieu.Hang ? "" : "?"); x.chu.pickingMode = PickingMode.Ignore; if (kieu != Kieu.Hang) { x.e.style.left = Length.Percent(s["x"].F); x.e.style.top = Length.Percent(s["y"].F); } x.e.RegisterCallback<ClickEvent>(_ => { if (chon != null) Dat(chon, x); }); o.Add(x);
            }
            var khay = U.O(goc, "ghep-khay"); if (kieu == Kieu.ToanDo) { U.L(khay, "son lora giua-chu", h.g is null ? "" : ND.Chu["map1838"]["legend"].S); U.L(khay, "tua lora giua-chu", "Ghép địa danh"); dem = U.L(khay, "nho giua-chu", ""); }
            var hang = U.O(khay, kieu == Kieu.ToanDo ? "" : "hang giua boc"); foreach (var i in cau["items"])
            {
                var t = new The { id = i["id"].S, nhan = i["label"].S }; t.e = U.O(hang, "ghep-the"); U.L(t.e, "ghep-the-chu lora", t.nhan).pickingMode = PickingMode.Ignore; if (i["sub"].S != "") U.L(t.e, "nho mo", i["sub"].S).pickingMode = PickingMode.Ignore; the.Add(t);
                t.e.RegisterCallback<PointerDownEvent>(e => { if (t.o != null || keo != null) return; keo = (t, e.position, false, e.pointerId); t.e.CapturePointer(e.pointerId); e.StopPropagation(); });
                t.e.RegisterCallback<PointerMoveEvent>(e => { if (keo is not { } k || k.t != t || k.id != e.pointerId) return; var d = (Vector2)e.position - k.tu; if (!k.keo && d.magnitude < 6) return; if (!k.keo) { keo = (t, k.tu, true, k.id); chon = t; Ve(); NhacLen(t); } var o0 = goc.WorldToLocal(t.e.worldBound.position); bong.style.left = o0.x + d.x; bong.style.top = o0.y + d.y; });
                t.e.RegisterCallback<PointerUpEvent>(e => Tha(t, e.position, e.pointerId)); t.e.RegisterCallback<PointerCaptureOutEvent>(_ => { if (keo?.t == t) { keo = null; VeCho(t); } });
            }
            if (kieu == Kieu.HaiDo) U.L(khay, "ten-hai-do serif", cau["title"].S); if (kieu != Kieu.Hang) huongDan = U.L(khay, kieu == Kieu.HaiDo ? "nho giua-chu chi-hai-do" : "nho giua-chu", ""); Ve();
        }
        /// <summary>Bản sao của thẻ bay theo chuột, nằm trên mọi thứ. Thẻ thật ở yên trong khay nên các thẻ khác không xô chỗ.</summary>
        void NhacLen(The t)
        {
            bong?.RemoveFromHierarchy(); bong = U.O(goc, "ghep-the chon dang-keo"); bong.pickingMode = PickingMode.Ignore; bong.style.width = t.e.resolvedStyle.width; bong.style.height = t.e.resolvedStyle.height; foreach (var l in t.e.Children().OfType<Label>()) { var x = new Label(l.text) { pickingMode = PickingMode.Ignore }; foreach (var c in l.GetClasses()) x.AddToClassList(c); bong.Add(x); } t.e.AddToClassList("dang-nhac");
        }
        void VeCho(The t) { bong?.RemoveFromHierarchy(); bong = null; t.e.RemoveFromClassList("dang-nhac"); }
        void Tha(The t, Vector2 p, int pid)
        {
            if (keo is not { } k || k.t != t) return; keo = null; if (t.e.HasPointerCapture(pid)) t.e.ReleasePointer(pid); VeCho(t);
            if (!k.keo) { chon = chon == t ? null : t; h.g.am.Sfx("click"); Ve(); return; } var x = o.FirstOrDefault(x => x.e.worldBound.Contains(p)); if (x != null) Dat(t, x); else { chon = null; Ve(); }
        }
        void Dat(The t, O x)
        {
            if (x.co != null || t.o != null) return;
            chon = null;
            var tuyen = ND.G["ch1Voyage"]["OLD_MAP_ROUTE"];
            bool coDuong = kieu == Kieu.HaiDo && tuyen["item"].S == t.id;
            if (coDuong)
            {
                var r = ban.contentRect;
                tu = new(r.width * tuyen["from"]["x"].F / 100, r.height * tuyen["from"]["y"].F / 100);
                duongDung = x.nhanDung == t.id;
                den = ban.WorldToLocal(x.e.worldBound.center);
                // Nhãn nằm dưới đảo để chừa khoảng trống cho nét mực.
                if (duongDung) den.y -= r.height * .11f;
                duongLuc = Time.unscaledTime;
                veTuyen?.Pause();
                veTuyen = duong.schedule.Execute(duong.MarkDirtyRepaint).Every(40).ForDuration(2600);
            }
            if (x.nhanDung != t.id)
            {
                SoSai++;
                h.g.am.Sfx("bad");
                h.Sai($"{ma}:{t.id}");
                // Ô trên bản đồ dùng translate theo phần trăm để neo tâm tại địa danh.
                // Chỉ rung chữ để không ghi đè điểm neo khi người chơi thử lại.
                U.Rung(kieu == Kieu.Hang ? x.e : x.chu);
                Ve();
                string vi = cau["why"][t.id].S is { Length: > 0 } w ? w : loi;
                if (kieu == Kieu.HaiDo)
                {
                    huongDan.AddToClassList("sai-vi-tri");
                    huongDan.text = vi;
                }
                else h.BaoSai(cha, vi, kieu != Kieu.ToanDo);
                return;
            }
            h.g.am.Sfx("stamp"); t.o = x.id; x.co = t; x.chu.text = kieu == Kieu.Hang ? "✓ " + t.nhan : t.nhan; x.e.AddToClassList("ghep-xong");
            if (kieu == Kieu.HaiDo) t.e.style.visibility = Visibility.Hidden;
            else U.Hien(t.e, false);
            h.BaoSai(cha, null); Ve(); dung?.Invoke(x.id);
            if (o.All(a => a.co != null)) h.g.Hen(kieu == Kieu.Hang ? .7f : 1.25f, () => { if (h.g.Hd == h) xong(); });
        }
        void Ve()
        {
            var ke = sang ? o.FirstOrDefault(x => x.co == null) : null; foreach (var x in o) { x.e.EnableInClassList("ghep-sang", x == ke); x.e.EnableInClassList("ghep-cho", chon != null && x.co == null); } foreach (var t in the) { t.e.EnableInClassList("chon", t == chon); t.e.EnableInClassList("ghep-sang", ke != null && ke.nhanDung == t.id); }
            int n = o.Count(x => x.co != null); if (dem != null) dem.text = $"Đã đặt {n} / {o.Count} nhãn"; if (huongDan == null) return;
            huongDan.RemoveFromClassList("sai-vi-tri");
            huongDan.text = kieu == Kieu.ToanDo ? n == o.Count ? "Đủ hai địa danh. Toàn đồ đã hoàn thành." : chon != null ? "Chọn ô tương ứng trên bản đồ." : "Kéo nhãn vào ô, hoặc bấm nhãn rồi bấm ô. Có một nhãn thừa." : n == o.Count ? "Đã đặt đủ ba địa danh." : chon == null ? "Kéo nhãn vào ô hoặc chọn nhãn rồi chọn ô." : "Chọn ô trên hải đồ.";
        }
        void VeDuong(MeshGenerationContext c)
        {
            float t = Time.unscaledTime - duongLuc; if (t < 0 || !duongDung && t > 2.4f || duongLuc < 0) return; float a = duongDung ? .85f : 1 - t / 2.4f; Net.Dut(c.painter2D, tu, Vector2.Lerp(tu, den, Mathf.Clamp01(t / .8f)), Web.Mau(duongDung ? "#302C32" : "#b3261e", a), 4);
        }
        /// <summary>Tấm bản đồ đã trải hết ra, các ô rộng đúng cỡ (lúc mở nó cuộn từ giữa ra hai bên)</summary>
        public bool DaTrai => ban.worldBound.width > ban.layout.width * .99f; public bool DuCa => o.All(x => x.co != null);
        /// <summary>Đáp án: cặp (thẻ, ô), dùng cho bot chơi thử và hải âu</summary>
        public void DatDung() { var x = o.FirstOrDefault(x => x.co == null); if (x == null) return; var r = x.e.worldBound; if (r.width < 90 || r.height < 40) Debug.LogError($"Ô ghép {ma}:{x.id} chỉ còn {r.width:F0}x{r.height:F0}, người chơi không thả thẻ vào được"); Dat(the.First(t => t.id == x.nhanDung), x); }
    }
}
