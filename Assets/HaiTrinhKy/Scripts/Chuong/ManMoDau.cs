using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace HTK
{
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
