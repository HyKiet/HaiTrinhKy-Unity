using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Mở đầu 1: rê đèn pin qua ba tủ kính tìm ba con số</summary>
    public class DenPin : HoatDong
    {
        static readonly string[] Ten = { "Cọc gỗ", "Trạm khí tượng", "Bản đồ cổ" }; static Texture2D toi;
        VisualElement den, tay; readonly List<VisualElement> o = new(), quet = new(); readonly HashSet<int> thay = new(); Label dem; float dung; int tro = -1; bool het;
        public override string NenAnh => "boi-canh/tu-kinh"; public override bool DungGoiY => het;
        public override void Vao()
        {
            Lop.Clear(); Sfx("click"); den = U.O(Lop, "den-pin"); den.pickingMode = PickingMode.Ignore; den.style.backgroundImage = new StyleBackground(Toi()); int i = 0; foreach (var v in Nhom("intro", "VITRINES")) { int k = i++; var e = U.O(Lop, "tu-kinh"); e.style.left = Length.Percent(v["x"].F); var nh = U.O(e, "tu-nhan"); U.L(nh, "tu-so lora", $"0{k + 1}"); U.L(nh, "tu-ten lora", Ten[k]); quet.Add(U.O(nh, "tu-quet")); e.RegisterCallback<ClickEvent>(_ => Lo(k)); o.Add(e); }
            dem = U.L(Lop, "tu-dem lora", "◆   Đã tìm 0/3 con số   ◆"); dem.pickingMode = PickingMode.Ignore;
        }
        /// <summary>Màn tối có một lỗ sáng mềm ở giữa</summary>
        static Texture2D Toi()
        {
            if (toi) return toi; const int n = 256; toi = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; var c = new Color[n * n];
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { float d = Vector2.Distance(new(x, y), new(n / 2f, n / 2f)) / (n / 2f), a = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.05f, .17f, d)); c[y * n + x] = Color.Lerp(new(1, .78f, .42f, .13f), new(.01f, .015f, .04f, .9f), a); } toi.SetPixels(c); toi.Apply(); return toi;
        }
        public override void Ve(float dt)
        {
            if (Pointer.current == null || den.panel == null) return; var p = Pointer.current.position.ReadValue(); var q = RuntimePanelUtils.ScreenToPanel(den.panel, new(p.x, Screen.height - p.y)); den.style.left = q.x; den.style.top = q.y;
            int k = o.FindIndex(e => Mathf.Abs(e.worldBound.center.x - q.x) < e.worldBound.width * .6f && q.y < den.panel.visualTree.worldBound.height * .72f); if (k != tro) { tro = k; dung = 0; } for (int i = 0; i < quet.Count; i++) quet[i].style.width = Length.Percent(thay.Contains(i) ? 100 : i == tro ? Mathf.Clamp01(dung * 1000 / Nhom("intro", "REVEAL_MS").F) * 100 : 0);
        }
        public override void Khung(float dt) { if (tro >= 0 && !thay.Contains(tro) && (dung += dt) * 1000 > Nhom("intro", "REVEAL_MS").F) Lo(tro); }
        void Lo(int k)
        {
            if (!thay.Add(k)) return; var v = Nhom("intro", "VITRINES")[k]; Sfx("ok"); U.Vao(U.L(o[k], "tu-con-so lora" + (v["id"].S == "tram" ? " tu-tram" : ""), v["number"].S)); dem.text = $"◆   Đã tìm {thay.Count}/3 con số   ◆"; var loi = ND.CacCau(Nhom("narration", "BEATS")["flashlightFound"][v["id"].S]);
            if (thay.Count < 3) { Noi(loi); return; } het = true; loi.AddRange(ND.Nhip("flashlightDone")); Noi(loi, () => Xong());
        }
        public override void DoiGoiY(int muc) { for (int i = 0; i < 3; i++) o[i].EnableInClassList("ghep-sang", muc == 2 && !thay.Contains(i)); }
        public override bool GiupDuoc => true; public override void Giup() { nhoGiup = true; Lo(Enumerable.Range(0, 3).First(i => !thay.Contains(i))); }
        public void Bot() { if (thay.Count < 3) Lo(Enumerable.Range(0, 3).First(i => !thay.Contains(i))); }
    }

    /// <summary>Mở đầu 2: đặt ba mảnh đồng vào la bàn, sa bàn dâng lên</summary>
    public class LaBanDong : HoatDong
    {
        Label dem; VisualElement b; Label[] manh, khe; bool xong; float cho = 12;
        public override bool AnHud => xong; public override bool DungGoiY => xong;
        public override void Vao()
        {
            sk.MoLaBan(true); b = Bang(); U.L(b, "", "Bấm một mảnh đồng trên bàn, rồi bấm vào khe có hình khắc cùng ý nghĩa."); dem = U.L(b, "b", "Đã khớp 0/3 mảnh"); var c = Nhom("intro", "COMPASS");
            Label Nhan(string s, string lop) { var l = U.L(Lop, "nhan-giay b " + lop, s); return l; } manh = c["items"].Select((x, i) => { var l = Nhan(x["label"].S, "nhan-dong"); l.RegisterCallback<ClickEvent>(_ => sk.ChonManh(i)); return l; }).ToArray(); khe = c["slots"].Select((x, i) => { var l = Nhan(x["label"].S, ""); l.RegisterCallback<ClickEvent>(_ => sk.DatVaoKhe(i)); return l; }).ToArray();
            sk.LaBanSai = i => { Sai("compass:" + c["items"][i]["id"].S); BaoSai(b, Loi); }; sk.LaBanDung = () => { BaoSai(b, null); dem.text = $"Đã khớp {sk.SoManh}/3 mảnh"; if (sk.SoManh == 3) { xong = true; Lop.Clear(); } }; sk.LaBanMo = Ket;
        }
        void Ket() { sk.LaBanMo = null; Hen(1.8f, () => Xong()); }
        public override void Ve(float dt)
        {
            if (xong || Lop.childCount == 0) return; void Dat(Label l, Vector3 p, bool co) { U.Hien(l, co); if (!co) return; var q = sk.LenPanel(p); l.style.left = q.x; l.style.top = q.y - 26; }
            for (int i = 0; i < 3; i++) { Dat(manh[i], sk.ChoManh(i), !sk.ManhDaDat(i)); manh[i].EnableInClassList("nhan-chinh", sk.ManhDangCam == i); Dat(khe[i], sk.ChoKhe(i), !g.Thoai.Dang); }
        }
        public override void Khung(float dt) { if (xong && (cho -= dt) < 0) { cho = 99; Xong(); } }
        public override void DoiGoiY(int muc) { }
        public override bool GiupDuoc => true; public override void Giup() { nhoGiup = true; sk.HaiAuDatHet(); }
        public override void Roi() { sk.LaBanSai = null; sk.LaBanDung = sk.LaBanMo = null; }
        public void Bot() { var c = Nhom("intro", "COMPASS"); for (int i = 0; i < 3; i++) if (!sk.ManhDaDat(i)) { sk.ChonManh(i); for (int s = 0; s < 3; s++) if (c["slots"][s]["accepts"].S == c["items"][i]["id"].S) sk.DatVaoKhe(s); return; } }
    }

    /// <summary>Mở đầu 3: xoay, phóng to và tìm hai quần đảo trên sa bàn</summary>
    public class XemSaBan : HoatDong
    {
        Label[] buoc; bool xong; static readonly string[] Chu4 = { "Xoay sa bàn (kéo chuột phải)", "Phóng to hoặc thu nhỏ (lăn chuột)", "Bấm nhãn \"Quần đảo Hoàng Sa\"", "Bấm nhãn \"Quần đảo Trường Sa\"" };
        public override bool DungGoiY => xong;
        public override void Vao() { sk.nhanBamDuoc = true; var b = Bang(); var h = U.O(b, "hang boc"); buoc = Chu4.Select(s => U.L(h, "buoc", s)).ToArray(); }
        public override void Khung(float dt)
        {
            if (xong) return; var co = new[] { sk.DaXoay, sk.DaPhong, sk.NhanDaBam.Contains("hoang-sa"), sk.NhanDaBam.Contains("truong-sa") }; for (int i = 0; i < 4; i++) { buoc[i].text = (co[i] ? "✓ " : "◇ ") + Chu4[i]; buoc[i].EnableInClassList("xanh", co[i]); }
            if (co.All(x => x)) { xong = true; Sfx("ok"); Noi("sandtableDone", () => Xong()); }
        }
        public override bool GiupDuoc => true; public override void Giup() { nhoGiup = true; Bot(); }
        public void Bot() { sk.DaXoay = sk.DaPhong = true; sk.BamNhan("hoang-sa"); sk.BamNhan("truong-sa"); }
    }
}
