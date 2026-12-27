using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Cuốn Sổ Hải Trình (phím Tab): ba con số, bốn trang nhật ký, huy hiệu, 18 Thẻ Di Sản, cài đặt.</summary>
    public partial class Game
    {
        VisualElement soPhai; int theMo; float theLuc;
        void DongSo() { GhiDocThe(); lopSo.Clear(); am.Sfx("paper"); }
        void GhiDocThe() { if (theMo > 0) { td.DocThe(theMo, (Time.realtimeSinceStartup - theLuc) * 1000); theMo = 0; } }
        void MoSo(int the = 0, bool caiDat = false)
        {
            if (!caiDat && !choi) return; lopSo.Clear(); am.Sfx("paper"); var phu = U.O(lopSo, "phu"); var s = U.SoMo(phu); s.style.backgroundImage = new StyleBackground(Anh("so/trang-doi")); U.Vao(s, "duoi"); var a = new ScrollView(); a.AddToClassList("so-trai"); s.Add(a); soPhai = U.O(s, "so-phai");
            U.L(a, "so-ten lora", "Sổ Hải Trình"); var ba = U.O(a, "hang so-khoa"); foreach (var n in ND.G["progression"]["KEY_NUMBERS"]) { bool co = td.soKhoa.Contains(n["id"].S); var h = U.O(ba, "so-khoa-o" + (co ? "" : " mo")); U.L(h, "so-khoa-so lora giua-chu" + (co ? " son" : ""), co ? n["value"].S : "?"); U.L(h, "nho giua-chu", co ? n["meaning"].S : "Chưa giải mã"); }
            U.L(a, "tua lora", "Bốn trang, bốn thế hệ"); foreach (var id in ND.CacMan) { var m = ND.Man(id); if (!m["page"].Co) continue; bool xong = td.manXong.Contains(id); var d = U.O(a, "hang gian so-trang" + (xong ? "" : " so-trang-chua")); U.L(d, "b" + (xong ? " son" : ""), $"Trang {m["page"].I} · {m["title"].S}"); U.L(d, "nho", $"({m["years"].S})"); if (xong) U.L(a, "so-trich serif nghieng", m["diary"]["text"].S); }
            U.L(a, "tua lora", "Huy hiệu"); if (td.huyHieu.Count == 0) U.L(a, "nho mo", "Chưa có huy hiệu nào."); else foreach (var x in td.huyHieu) U.L(a, "nho b son", "✦ " + ND.G["progression"]["BADGES"][x].S);
            if (caiDat) MoCaiDat(); else if (the > 0) MoThe(the); else MoLuoiThe();
        }
        void DauSo(int tab)
        {
            GhiDocThe(); soPhai.Clear(); var h = U.O(soPhai, "hang so-tab"); U.Nut(h, "tab" + (tab == 0 ? " tab-on" : ""), $"Thẻ Di Sản {td.the.Count}/{ND.G["cards"]["CARDS"].Count}", MoLuoiThe); U.Nut(h, "tab" + (tab == 1 ? " tab-on" : ""), "Cài đặt", MoCaiDat); U.Nut(h, "tab tab-dong", "Gấp sổ (Tab)", DongSo);
        }
        /// <summary>Ảnh của thẻ: thẻ đổi số thì khai "anh" trong dữ liệu, không thì lấy ảnh cùng số</summary>
        Texture2D AnhThe(J t) => Anh("the/" + (t["anh"].S is { Length: > 0 } a ? a : "the-" + t["id"].I));
        void MoLuoiThe()
        {
            DauSo(0); var c = new ScrollView(); c.AddToClassList("cuon-the"); soPhai.Add(c); var l = U.O(c.contentContainer, "luoi-the");
            foreach (var t in ND.G["cards"]["CARDS"]) { int id = t["id"].I; bool co = td.the.Contains(id); var o = U.O(l, "the-o" + (co ? "" : " the-khoa")); U.L(o, "the-so lora", id.ToString()); if (!co) { U.L(o, "the-chua", "Chưa mở"); continue; } o.style.rotate = new Rotate(id % 2 == 1 ? -.65f : .6f); U.L(o, "the-nam", t["years"].S); U.Anh(o, "the-anh", AnhThe(t)); U.L(o, "the-ten lora", t["title"].S); o.RegisterCallback<ClickEvent>(_ => { am.Sfx("card"); MoThe(id); }); }
        }
        /// <summary>Cắt bài đọc thành từng đoạn ngắn (tối đa 40 từ), ngắt ở cuối câu gần nhất</summary>
        public static List<string> CatDoan(string chu, int toiDa = 40)
        {
            var r = new List<string>(); var tu = chu.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
            while (tu.Count > toiDa) { int c = tu.FindLastIndex(toiDa - 1, w => w[^1] is '.' or '!' or '?' && w != "TP."); if (c < 7) c = tu.FindLastIndex(toiDa - 1, w => w[^1] is ',' or ';' or ':'); if (c < 7) c = toiDa - 1; r.Add(string.Join(" ", tu.Take(c + 1))); tu.RemoveRange(0, c + 1); }
            if (tu.Count > 0) r.Add(string.Join(" ", tu)); return r;
        }
        void MoThe(int id)
        {
            MoLuoiThe(); theMo = id; theLuc = Time.realtimeSinceStartup; var t = ND.The(id); var phu = U.O(lopSo, "phu the-phu"); void Gap() { am.Sfx("paper"); GhiDocThe(); phu.RemoveFromHierarchy(); } phu.RegisterCallback<ClickEvent>(e => { if (e.target == phu) Gap(); });
            var b = U.O(phu, "to-lon the-mo"); U.Vao(b, "duoi"); var dau = U.O(b, "hang gian"); var ten = U.O(dau, "gian-ra"); U.L(ten, "nho mo lora", $"Thẻ Di Sản {id} · {t["years"].S}"); U.L(ten, "the-mo-ten lora", t["title"].S);
            var than = U.O(b, "hang the-than"); var doan = CatDoan(t["text"].S); int i = 0; var chu = U.L(than, "the-mo-chu gian-ra", ""); U.Anh(than, "the-mo-anh", AnhThe(t)); var lat = U.O(b, "hang gian the-lat"); var truoc = U.Nut(lat, "gach", "‹ Đoạn trước", null); var dem = U.L(lat, "nho", ""); var sau = U.Nut(lat, "gach", "Đoạn sau ›", null);
            void VeDoan() { chu.text = doan[i]; dem.text = $"{i + 1}/{doan.Count}"; truoc.SetEnabled(i > 0); sau.SetEnabled(i < doan.Count - 1); } truoc.clicked += () => { i--; VeDoan(); }; sau.clicked += () => { i++; VeDoan(); }; U.Hien(lat, doan.Count > 1); VeDoan();
            U.L(b, "nho mo", "Nguồn: " + t["source"].S); if (t["ghiChu"].S != "") { var gc = U.O(b, "the-ghi-chu"); U.L(gc, "the-ghi-chu-tua lora", ND.G["cards"]["ghiChuTua"].S); U.L(gc, "the-ghi-chu-chu", t["ghiChu"].S); } if (t["review"].S == "draft") U.L(b, "nho mo nghieng", "Bản nháp, đang chờ duyệt sử liệu."); var h = U.O(b, "hang gian xuong"); U.Nut(h, "gach", "Gấp thẻ lại", Gap); if (!PhienChoi.ThucNghiem) U.Nut(h, "nut nut-nhe", "Lưu ảnh thẻ để chia sẻ", () => StartCoroutine(LuuAnh(b, id)));
        }
        System.Collections.IEnumerator LuuAnh(VisualElement o, int id)
        {
            yield return new WaitForEndOfFrame(); var r = o.worldBound; var W = goc.worldBound; float k = Screen.width / W.width; var px = new Rect(r.x * k, Screen.height - r.yMax * k, r.width * k, r.height * k); px = Rect.MinMaxRect(Mathf.Max(0, px.xMin), Mathf.Max(0, px.yMin), Mathf.Min(Screen.width, px.xMax), Mathf.Min(Screen.height, px.yMax));
            var t = new Texture2D((int)px.width, (int)px.height, TextureFormat.RGB24, false); t.ReadPixels(px, 0, 0); t.Apply(); var f = System.IO.Path.Combine(Application.persistentDataPath, $"the-di-san-{id}.png"); System.IO.File.WriteAllBytes(f, t.EncodeToPNG()); Destroy(t); am.Sfx("ok"); Application.OpenURL("file:///" + Application.persistentDataPath.Replace('\\', '/'));
        }

        void MoCaiDat()
        {
            DauSo(1); var b = U.O(soPhai, "cai-dat"); void Keo(string ten, Func<float> doc, Action<float> ghi) { var h = U.O(b, "hang cd-dong"); U.L(h, "cd-ten b", ten); var s = new Slider(0, 1) { value = doc(), focusable = false }; s.AddToClassList("cd-keo"); h.Add(s); s.RegisterValueChangedCallback(e => ghi(e.newValue)); }
            void Chon(string ten, string[] nhan, Func<int> doc, Action<int> ghi) { var h = U.O(b, "hang cd-dong"); U.L(h, "cd-ten b", ten); var ds = new List<Button>(); for (int i = 0; i < nhan.Length; i++) { int k = i; ds.Add(U.Nut(h, "tab" + (doc() == i ? " tab-on" : ""), nhan[i], () => { ghi(k); for (int j = 0; j < ds.Count; j++) ds[j].EnableInClassList("tab-on", j == k); })); } }
            Keo("Nhạc", () => CaiDat.Nhac, v => CaiDat.Nhac = v); Keo("Hiệu ứng", () => CaiDat.HieuUng, v => CaiDat.HieuUng = v); Keo("Giọng nói", () => CaiDat.Giong, v => CaiDat.Giong = v);
            Chon("Đồ họa", new[] { "Thấp (máy yếu)", "Vừa", "Cao" }, () => CaiDat.DoHoa, v => CaiDat.DoHoa = v); Chon("Độ nét cảnh 3D", new[] { "Tự động", "Theo màn hình", "Tiết kiệm" }, () => CaiDat.DoNet, v => CaiDat.DoNet = v); Chon("Cỡ chữ", new[] { "Vừa", "Lớn", "Rất lớn" }, () => Mathf.RoundToInt((CaiDat.CoChu - 1) * 8), v => CaiDat.CoChu = 1 + v * .125f);
            if (!PhienChoi.ThucNghiem) Danh(b, ND.G["title"]["TITLE"]["relaxed"].S, () => td.thuTha, v => { td.thuTha = v; if (choi) Luu(); });
            if (choi) U.Nut(b, "nut nut-nhe", "Về màn hình đầu", () => { Luu(); nk.Ghi("session_end", null, NhatKy.ThongTinMay(td, "title")); lopSo.Clear(); RoiViec(); sanKhau.Mo(San.Ban, "intro"); MoTieuDe(); });
        }
    }
}
