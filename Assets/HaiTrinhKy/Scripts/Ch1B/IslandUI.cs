using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Toàn bộ giao diện 2D của 1B. Hình thức nằm ở UI/Island.uss, chữ nằm ở Data/ch1b.json.</summary>
    [RequireComponent(typeof(UIDocument))]
    public class IslandUI : MonoBehaviour
    {
        public StyleSheet style;
        public Texture2D faceCalm, faceProud, faceWorried, faceOng, faceOngVui, gull;
        VisualElement root, tags, toasts, nam, modal, gullBox, mui, lopDung, cau, nhip, nhipThanh; Label cauTen, cauChu; float cauHet; Label quest, questStep, tide, hint, keys;
        readonly Dictionary<SpotMarker, (VisualElement o, Label phim, Label chu)> tagOf = new();
        Label muiChu; Vector2 muiHuong = Vector2.up; VisualElement needle; Label sink, hitMsg; Label talkText; string talkFull; float talkAt; int talkShown; Action talkNext;
        float hintUntil;

        static T El<T>(VisualElement parent, string cls, string text = null) where T : VisualElement, new()
        {
            var e = new T(); foreach (var c in cls.Split(' ')) e.AddToClassList(c);
            if (text != null && e is TextElement t) t.text = text;
            parent?.Add(e); return e;
        }
        static Label L(VisualElement p, string cls, string text) { var l = El<Label>(p, cls + " wrap", text); l.enableRichText = true; return l; }
        /// <summary>Nút tự viết: không nhận tiêu điểm bàn phím, để phím Cách không bấm nhầm nút khi đang nện vồ</summary>
        static Button Btn(VisualElement p, string cls, string text, Action a)
        {
            var b = new Button(a) { text = text, focusable = false }; b.ClearClassList(); foreach (var c in cls.Split(' ')) b.AddToClassList(c); p.Add(b); return b;
        }
        static VisualElement Img(VisualElement p, string cls, Texture2D t) { var e = El<VisualElement>(p, cls); e.style.backgroundImage = new StyleBackground(t); return e; }

        PanelSettings panel, original;
        void OnDisable()
        {
            if (!panel) return;
            var ui = GetComponent<UIDocument>();
            if (ui && ui.panelSettings == panel) ui.panelSettings = original;
            Destroy(panel);
        }

        void OnEnable()
        {
            var ui = GetComponent<UIDocument>();
            original = ui.panelSettings;
            ui.panelSettings = panel = Instantiate(original);
            var doc = ui.rootVisualElement; doc.Clear(); doc.styleSheets.Add(style); doc.pickingMode = PickingMode.Ignore;
            root = El<VisualElement>(doc, "root"); root.pickingMode = PickingMode.Ignore;
            U.CoGiaoDien(panel, root, CaiDat.CoChu);
            tags = El<VisualElement>(root, "tags"); tags.pickingMode = PickingMode.Ignore;
            var q = El<VisualElement>(root, "paper quest"); questStep = L(q, "quest-step b", ""); quest = L(q, "quest-text b", "");
            tide = L(root, "paper tide b hide", "");
            keys = L(root, "paper keys", "");
            nutDung = Btn(root, "nut-dung b hide", "", () => BamDung?.Invoke());
            mui = El<VisualElement>(root, "mui hide"); mui.pickingMode = PickingMode.Ignore; var tam = El<VisualElement>(mui, "mui-tam"); tam.pickingMode = PickingMode.Ignore; tam.generateVisualContent += VeMui; muiChu = L(mui, "mui-chu b", ""); muiChu.pickingMode = PickingMode.Ignore;
            nam = El<VisualElement>(root, "nam hide"); L(nam, "nam-chu lora", "").pickingMode = PickingMode.Ignore; nam.pickingMode = PickingMode.Ignore;
            toasts = El<VisualElement>(root, "toasts"); toasts.pickingMode = PickingMode.Ignore;
            gullBox = El<VisualElement>(root, "gull hide"); Img(gullBox, "gull-img", gull); hint = L(gullBox, "paper gull-text", "");
            nhip = El<VisualElement>(root, "nhip hide"); var np = El<VisualElement>(nhip, "nhip-hang"); L(np, "nhip-phim b", ""); L(np, "nhip-chu lora", ""); nhipThanh = El<VisualElement>(El<VisualElement>(nhip, "nhip-ray"), "nhip-thanh"); foreach (var e in nhip.Query<VisualElement>().ToList()) e.pickingMode = PickingMode.Ignore;
            cau = El<VisualElement>(root, "cau hide"); cauTen = L(cau, "cau-ten lora", ""); cauChu = L(cau, "cau-chu", ""); foreach (var e in cau.Query<VisualElement>().ToList()) e.pickingMode = PickingMode.Ignore;
            modal = El<VisualElement>(root, "tags"); modal.pickingMode = PickingMode.Ignore; lopDung = El<VisualElement>(root, "tags"); lopDung.pickingMode = PickingMode.Ignore; root.Add(nhanThat = new NhanThat());
        }
        /// <summary>Nhãn góc trái dưới: cả chuyến đi là mô phỏng và gộp nhiều năm; lúc hiện câu ghi năm hay trang có nguồn (tên "tu-lieu") thì là tư liệu thật</summary>
        public void DatNhan(IslandContent.Nhan n) => nhanThat.schedule.Execute(() => { bool that = !nam.ClassListContains("hide") || modal.Q("tu-lieu") != null; nhanThat.Dat(that ? NhanThat.That : NhanThat.MoPhong, that ? n.that : n.moPhong, that ? null : n.phongDung); nhanThat.EnableInClassList("nhan-that-tren", Talking); }).Every(150);
        NhanThat nhanThat;
        public void ApCoChu() => U.CoGiaoDien(panel, root, CaiDat.CoChu);

        // ---------- Tạm dừng ----------
        Button nutDung; [NonSerialized] public Action BamDung;
        /// <summary>Nút tạm dừng luôn nằm ở góc phải phía trên, cho người không biết phím Esc</summary>
        public void NutDung(string chu, Action bam) { BamDung = bam; nutDung.text = ""; nutDung.Clear(); L(nutDung, "", chu).pickingMode = PickingMode.Ignore; L(nutDung, "nut-dung-phim", "Esc").pickingMode = PickingMode.Ignore; Show(nutDung, true); }
        public void TamDung(IslandContent.TamDung c, Action tiep, Action veDau)
        {
            lopDung.Clear(); var p = El<VisualElement>(El<VisualElement>(lopDung, "dim"), "sheet panel tam-dung"); L(p, "title lora", c.tua); var h = El<VisualElement>(p, "hang-nut"); Btn(h, "btn b", c.tiep, tiep); if (veDau != null) { Btn(h, "btn btn-soft", c.veDau, veDau); L(p, "source", c.nhac); }
            BangCaiDat.Dung(El<VisualElement>(p, "cai-dat"));
        }
        public void HetTamDung() => lopDung.Clear();

        // ---------- Mũi tên chỉ hướng ----------
        void VeMui(MeshGenerationContext m)
        {
            var c = m.visualElement.contentRect.center; Vector2 d = new(muiHuong.x, -muiHuong.y), n = new(-d.y, d.x); var p = m.painter2D; p.lineJoin = LineJoin.Round; p.fillColor = new Color(1, .82f, .38f); p.strokeColor = new Color(.04f, .14f, .18f, .92f); p.lineWidth = 5;
            Vector2 a = c + d * 34, b = c - d * 16 + n * 27, e = c - d * 4, g = c - d * 16 - n * 27; p.BeginPath(); p.MoveTo(a); p.LineTo(b); p.LineTo(e); p.LineTo(g); p.LineTo(a); p.Fill(); p.Stroke();
        }
        /// <summary>Hướng từ giữa màn hình tới một điểm nằm ngoài khung nhìn (x phải, y lên). Điểm ở sau lưng thì chỉ sang bên gần hơn, chếch xuống.</summary>
        public static Vector2 HuongNgoai(Vector3 trongMay, Vector2 khung) => (trongMay.z > 0 ? new Vector2((khung.x - .5f) * 16 / 9f, khung.y - .5f) : new Vector2(trongMay.x < 0 ? -1 : 1, -.45f)).normalized;
        /// <summary>Chỗ cần tới đang nằm ngoài màn hình: mũi tên ở mép chỉ về hướng đó</summary>
        void MuiTen(SpotMarker s, Camera cam, bool visible)
        {
            var v = s == null ? default : cam.WorldToViewportPoint(s.Tip); bool ngoai = s != null && visible && !(v.z > 0 && v.x > .03f && v.x < .97f && v.y > .05f && v.y < .95f); Show(mui, ngoai); if (!ngoai) return;
            var size = root.layout.size; var d = HuongNgoai(cam.transform.InverseTransformPoint(s.Tip), v); float w = size.x / 2 - 130, h = size.y / 2 - 150, k = Mathf.Min(w / Mathf.Max(.001f, Mathf.Abs(d.x)), h / Mathf.Max(.001f, Mathf.Abs(d.y)));
            mui.style.left = size.x / 2 + d.x * k; mui.style.top = size.y / 2 - d.y * k; muiHuong = d; mui[0].MarkDirtyRepaint(); muiChu.text = s.label;
        }
        static void Show(VisualElement e, bool on) => e.EnableInClassList("hide", !on);
        public bool HasModal => modal.childCount > 0;
        bool daBietPhim; public void HideKeys() { daBietPhim = true; Show(keys, false); }
        public void HudVisible(bool on) { Show(quest.parent, on); Show(tags, on); if (!on) { Show(mui, false); Show(tide, false); Show(gullBox, false); } Show(keys, on && !daBietPhim); } // đoạn phim mở đầu chỉ giấu tạm bảng phím
        public void ClearModal() { modal.Clear(); needle = null; talkText = null; talkNext = null; }

        /// <summary>Con trỏ có đang ở trên bảng nào không (tọa độ màn hình, gốc dưới trái)</summary>
        public bool Over(Vector2 screen)
        {
            var p = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(screen.x, Screen.height - screen.y));
            return root.panel.Pick(p) != null;
        }
        public void Quest(string text, int step) { quest.text = text; questStep.text = $"{step}/7"; }
        public void Tide(float left, bool on)
        {
            Show(tide, on); if (!on) return;
            int s = Mathf.CeilToInt(left); tide.text = $"Nước dâng sau {s / 60}:{s % 60:00}"; tide.EnableInClassList("warn", s <= 30);
        }
        public void Toast(string text)
        {
            while (toasts.childCount > 1) toasts.RemoveAt(0);
            var l = L(toasts, "toast", text); l.pickingMode = PickingMode.Ignore; l.schedule.Execute(() => l.RemoveFromHierarchy()).StartingIn(4500);
        }
        /// <summary>Việc vừa làm thuộc năm nào: dòng chữ giữa phía trên, 4 giây rồi tự tắt, không chặn thao tác</summary>
        public void Nam(string text) { nam.Q<Label>().text = text; Show(nam, true); toasts.AddToClassList("toasts-ha"); namHet?.Pause(); namHet = nam.schedule.Execute(() => { Show(nam, false); toasts.RemoveFromClassList("toasts-ha"); }); namHet.ExecuteLater(4000); }
        IVisualElementScheduledItem namHet;
        public void Hint(string text) { hint.text = text; Show(gullBox, true); hintUntil = Time.time + 9; }
        string phimLam = "";
        public void BangPhim(string bang, string lam) { keys.text = bang; phimLam = lam; }
        public void HideHint() => Show(gullBox, false);

        /// <summary>Nhãn trên vật có viền sáng: việc chính luôn hiện, việc khác chỉ hiện khi lại gần; đứng cạnh thì phím Space nổi lên</summary>
        public void Tags(List<SpotMarker> spots, SpotMarker near, Camera cam, Vector3 player, bool visible)
        {
            foreach (var gone in tagOf.Keys.Where(k => !spots.Contains(k)).ToList()) { tagOf[gone].o.RemoveFromHierarchy(); tagOf.Remove(gone); }
            foreach (var s in spots)
            {
                if (!tagOf.TryGetValue(s, out var t)) { var o = El<VisualElement>(tags, "tag"); t = tagOf[s] = (o, L(o, "tag-phim b", phimLam), L(o, "b", "")); foreach (var e in new VisualElement[] { t.o, t.phim, t.chu }) e.pickingMode = PickingMode.Ignore; }
                var l = t.o; var top = s.Tip; var v = cam.WorldToViewportPoint(top);
                bool on = visible && v.z > 0 && v.x > .02f && v.x < .98f && v.y > .02f && v.y < .98f && (s == near || s.primary || Vector3.Distance(player, s.foot) < (s.chua == null ? 9 : 5));
                Show(l, on); if (!on) continue;
                t.chu.text = s.label; Show(t.phim, s == near); l.EnableInClassList("tag-near", s == near); l.EnableInClassList("tag-chua", s.chua != null);
                var size = root.layout.size;
                float half = l.layout.width > 0 ? l.layout.width / 2 + 8 : 8;
                l.style.left = Mathf.Clamp(v.x * size.x, half, size.x - half);
                l.style.top = Mathf.Clamp((1 - v.y) * size.y, l.layout.height > 0 ? l.layout.height + 8 : 8, size.y - 8);
            }
            MuiTen(spots.Find(s => s.primary), cam, visible);
        }

        // ---------- Lúc hai người đang làm ----------
        /// <summary>Mời bấm nhịp "Hò… dô!"; phim = null thì cất đi</summary>
        public void Nhip(string phim, string chu) { Show(nhip, phim != null); if (phim == null) return; nhip.Q<Label>(null, "nhip-phim").text = phim; nhip.Q<Label>(null, "nhip-chu").text = chu; NhipCon(1); }
        public void NhipCon(float k) => nhipThanh.style.width = Length.Percent(Mathf.Clamp01(k) * 100);
        /// <summary>Câu nói lúc đang làm: hiện dưới màn hình rồi tự tắt. Đang đóng cọc thì nhích lên trên bảng nện vồ.</summary>
        public void Cau(string ten, string chu, float giay) { Show(cau, chu != null); if (chu == null) return; cauTen.text = ten; cauChu.text = chu; cauHet = Time.time + giay; }

        // ---------- Khung thoại ----------
        public void Talk(string text, string expr, string ten, bool ong, Action next)
        {
            ClearModal(); Show(cau, false);
            var face = ong ? expr == "proud" ? faceOngVui : faceOng : expr == "proud" ? faceProud : expr == "worried" ? faceWorried : faceCalm;
            HopThoai.Tao(modal, ten, face, false, false, TalkNext, out talkText);
            talkFull = text; talkAt = Time.unscaledTime; talkShown = -1; talkNext = next;
        }
        public bool Talking => talkNext != null;
        /// <summary>Lần đầu: hiện hết câu. Lần sau: sang câu kế.</summary>
        public void TalkNext()
        {
            if (talkNext == null) return;
            if (talkShown < talkFull.Length) { talkAt = -999; return; }
            var n = talkNext; ClearModal(); n();
        }

        // ---------- Trang ghi chép ----------
        public void Note(IslandContent.Note n, Action record)
        {
            ClearModal();
            var p = El<VisualElement>(modal, "sheet note"); p.name = "tu-lieu"; L(p, "kicker b", "Ghi chép"); L(p, "title lora", n.title); L(p, "source", n.source); L(p, "note-text", n.text);
            Btn(El<VisualElement>(p, "end"), "btn b", "Ghi vào Sổ Hải Trình", () => { ClearModal(); record(); });
        }

        // ---------- Khắc chữ ----------
        /// <param name="khac">Chữ đã chọn đúng: chạy cảnh khắc, xong thì gọi lại để hiện lời giải nghĩa</param>
        public void Inscription(IslandContent c, IslandState st, Action<string> sfx, Action<Action> khac, Action done)
        {
            var picked = Enumerable.Repeat(-1, c.blanks.Length).ToArray(); int active = 0; List<(int b, string why)> wrong = new(); bool carved = false;
            void Draw()
            {
                ClearModal();
                var p = El<VisualElement>(El<VisualElement>(modal, "dim"), "sheet panel");
                L(p, "kicker b", c.chu.khac); L(p, "title lora", carved ? c.chu.khacXong : c.chu.chon);
                var wood = El<VisualElement>(p, "wood");
                foreach (var part in c.parts)
                {
                    int b = string.IsNullOrEmpty(part.blank) ? -1 : Array.FindIndex(c.blanks, x => x.id == part.blank);
                    if (b < 0) { foreach (var w in part.text.Split(' ', StringSplitOptions.RemoveEmptyEntries)) L(wood, "word serif", w); continue; }
                    var s = Btn(wood, "slot lora" + (b == active && !carved ? " slot-on" : ""), picked[b] < 0 ? "…" : c.blanks[b].options[picked[b]].text, () => { if (carved) return; active = b; Draw(); });
                }
                if (carved) { Finished(p); return; }
                L(p, "note-text", $"Ô đang chọn cần ghi rõ <b>{c.blanks[active].meaning}</b>:").style.marginTop = 18;
                var row = El<VisualElement>(p, "row"); var opts = c.blanks[active].options;
                for (int k = 0; k < opts.Length; k++)
                {
                    int i = (k + active + 1) % opts.Length;
                    Btn(row, "chip b" + (picked[active] == i ? " chip-on" : ""), opts[i].text, () =>
                    {
                        sfx("paper"); picked[active] = i; wrong.Clear(); int e = Array.IndexOf(picked, -1); if (e >= 0) active = e; Draw();
                    });
                }
                foreach (var (b, why) in wrong) L(p, "why", $"<b>Ô {c.blanks[b].meaning} chưa ổn.</b> {why}");
                Btn(El<VisualElement>(p, "end"), "btn b", c.chu.nutKhac, () =>
                {
                    var bad = st.Carve(c.blanks, picked); wrong = bad.Select(b => (b, c.blanks[b].options[picked[b]].why)).ToList();
                    if (bad.Count == 0) { sfx("stamp"); ClearModal(); khac(() => { carved = true; Draw(); }); return; } else { sfx("bad"); foreach (var b in bad) picked[b] = -1; active = bad[0]; }
                    Draw();
                }).SetEnabled(picked.All(x => x >= 0));
            }
            void Finished(VisualElement p)
            {
                p.name = "tu-lieu"; L(p, "source", c.chu.nguon).style.marginTop = 16;
                var row = El<VisualElement>(p, "row"); row.style.marginTop = 14; row.style.flexWrap = Wrap.NoWrap; row.style.alignItems = Align.Stretch;
                for (int b = 0; b < picked.Length; b++) L(row, "proof", $"<b>{c.blanks[b].options[picked[b]].text}</b>\nchứng minh {c.blanks[b].meaning}");
                L(p, "note-text", c.chu.yNghia).style.marginTop = 14; L(p, "source", c.chu.phongDung).style.marginTop = 10;
                Btn(El<VisualElement>(p, "end"), "btn b", c.chu.nutMang, () => { ClearModal(); done(); });
            }
            Draw();
        }

        // ---------- Đóng cọc ----------
        public void Hammer(IslandContent.Chu c, int slot, int daDong, float zone, Action strike, Action cancel, string holdLabel, Action<bool> hold)
        {
            ClearModal();
            var p = El<VisualElement>(modal, "paper hammer"); var top = El<VisualElement>(p, "hammer-top");
            L(top, "lora talk-name", string.Format(c.dong, slot, daDong, IslandState.Stakes)); hitMsg = L(top, "b", ""); sink = L(top, "b", "Lún 0%");
            var bar = El<VisualElement>(p, "bar"); var z = El<VisualElement>(bar, "zone"); z.style.left = Length.Percent((.5f - zone / 2) * 100); z.style.width = Length.Percent(zone * 100);
            needle = El<VisualElement>(bar, "needle");
            var end = El<VisualElement>(p, "end"); L(end, "talk-next", "Nhấp chuột hoặc bấm Space khi kim vào vùng xanh.").style.flexGrow = 1;
            Btn(end, "btn btn-soft", "Để sau", cancel); var h = El<VisualElement>(end, "btn btn-soft hold"); L(h, "", holdLabel).pickingMode = PickingMode.Ignore; h.RegisterCallback<PointerDownEvent>(e => { h.CapturePointer(e.pointerId); hold(true); }); h.RegisterCallback<PointerUpEvent>(e => { h.ReleasePointer(e.pointerId); hold(false); }); h.RegisterCallback<PointerCaptureOutEvent>(_ => hold(false)); Btn(end, "btn b", "Nện vồ", strike);
        }
        public void HammerTick(float pos, float depth) { if (needle == null) return; needle.style.left = Length.Percent(pos * 100); sink.text = $"Lún {Mathf.RoundToInt(depth * 100)}%"; }
        public void HammerSay(string text, bool good) { if (needle == null) return; hitMsg.text = text; hitMsg.EnableInClassList("good", good); hitMsg.EnableInClassList("warn", !good); }
        public void HammerHit(bool good) { if (needle == null) return; hitMsg.text = good ? "Chuẩn!" : "Lệch tay"; hitMsg.EnableInClassList("good", good); hitMsg.EnableInClassList("warn", !good); }

        // ---------- Tàu buôn, rời đảo ----------
        public void Caption(string text) { ClearModal(); if (text != null) L(modal, "caption serif", text).pickingMode = PickingMode.Ignore; }
        public void Aground(IslandContent.Card c, Action back)
        {
            ClearModal(); var p = El<VisualElement>(modal, "sheet aground"); Img(p, "face", faceWorried);
            var b = El<VisualElement>(p, ""); b.style.flexShrink = 1; b.style.marginLeft = 30; L(b, "kicker b", "Hậu quả"); L(b, "title lora", c.title); L(b, "note-text", c.text);
            Btn(El<VisualElement>(b, "end"), "btn b", "Quay lại trồng cây", () => { ClearModal(); back(); });
        }
        /// <summary>Màn đêm và tờ giấy cuối tan đi, nhường cho con sóng phủ lên cảnh</summary>
        public void TatDem() { if (modal.Q(className: "night") is not { } n) return; n.SetEnabled(false); float t0 = Time.time, a = n.resolvedStyle.opacity; n.schedule.Execute(() => n.style.opacity = a * (1 - Mathf.Clamp01((Time.time - t0) / .7f))).Every(16); }
        public void Ending(string[] lines, IslandContent.Card c, Action again)
        {
            ClearModal(); var n = El<VisualElement>(modal, "night"); n.style.opacity = 0; float t0 = Time.time;
            n.schedule.Execute(() => n.style.opacity = Mathf.Clamp01((Time.time - t0) / 1.2f)).Every(16).Until(() => Time.time - t0 > 1.3f);
            for (int i = 0; i < lines.Length; i++) { var s = lines[i]; n.schedule.Execute(() => L(n, "night-line serif", s)).StartingIn(600 + 1700 * i); }
            n.schedule.Execute(() =>
            {
                var p = El<VisualElement>(n, "sheet panel"); p.style.marginTop = 24; L(p, "title lora", c.title); L(p, "note-text", c.text); if (!string.IsNullOrEmpty(c.ghiChu)) L(p, "ghi-chu", c.ghiChu);
                Btn(El<VisualElement>(p, "end"), "btn b", CauNoi.TuGame ? "Tiếp tục hải trình" : "Chơi lại từ đầu", again);
            }).StartingIn(600 + 1700 * lines.Length + 600);
        }

        void Update()
        {
            if (talkText != null)
            {
                int n = Mathf.Clamp((int)((Time.unscaledTime - talkAt) * 45), 0, talkFull.Length);
                if (n != talkShown) talkText.text = HopThoai.HienChu(talkFull, talkShown = n);
            }
            if (Time.time > hintUntil) HideHint(); if (Time.time > cauHet) Show(cau, false); cau.EnableInClassList("cau-cao", needle != null);
        }
    }
}
