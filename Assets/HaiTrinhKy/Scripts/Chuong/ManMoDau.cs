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
        VisualElement b; Label[] khe; VisualElement[] cham; bool xong; float cho = 12; int goiY; public override bool HudGon => true; public override (string, string, string)? TroiSaBan => ("introToi", "introToi", ""); public override float LucNoi => 1.9f;
        public override bool AnHud => xong; public override bool DungGoiY => xong;
        public override void Vao()
        {
            sk.MoLaBan(true); Buoc = ND.G["laBan"]["buoc"].S; Lop.Clear(); b = U.O(Lop, "la-ban-bao"); b.pickingMode = PickingMode.Ignore; var h = U.O(Lop, "la-ban-cham"); h.pickingMode = PickingMode.Ignore; cham = Enumerable.Range(0, 3).Select(_ => U.O(h, "cham")).ToArray(); var c = Nhom("intro", "COMPASS");
            // Tên hình chỉ hiện khi trỏ vào khe hoặc khi hải âu gợi ý, để màn hình thoáng
            khe = c["slots"].Select(x => { var l = U.L(Lop, "nhan-giay b hide", x["label"].S); l.pickingMode = PickingMode.Ignore; return l; }).ToArray();
            sk.LaBanSai = i => { Sai("compass:" + c["items"][i]["id"].S); BaoSai(b, Loi); }; sk.LaBanDung = () => { BaoSai(b, null); for (int i = 0; i < 3; i++) cham[i].EnableInClassList("cham-xong", i < sk.SoManh); if (sk.SoManh == 3) { xong = true; Lop.Clear(); Hen(2.6f, () => sk.DoiKhi("introBien", 2.6f)); } }; sk.LaBanMo = Ket;
        }
        void Ket() { sk.LaBanMo = null; Hen(1.1f, () => Xong()); }
        public override void Ve(float dt)
        {
            if (xong || Lop.childCount == 0) return; void Dat(Label l, Vector3 p, bool co) { U.Hien(l, co); if (!co) return; var q = sk.LenPanel(p); l.style.left = q.x; l.style.top = q.y - 62; }
            int tro = sk.KheDangTro; for (int i = 0; i < 3; i++) Dat(khe[i], sk.ChoKhe(i), !g.Thoai.Dang && (tro == i || goiY > 0 && !sk.KheDaDat(i)));
        }
        public override void Khung(float dt) { if (xong && (cho -= dt) < 0) { cho = 99; Xong(); } }
        public override void DoiGoiY(int muc) => goiY = muc;
        public override bool GiupDuoc => true; public override void Giup() { nhoGiup = true; sk.HaiAuDatHet(); }
        public override void Roi() { sk.LaBanSai = null; sk.LaBanDung = sk.LaBanMo = null; }
        public void Bot() { var c = Nhom("intro", "COMPASS"); for (int i = 0; i < 3; i++) if (!sk.ManhDaDat(i)) { sk.ChonManh(i); for (int s = 0; s < 3; s++) if (c["slots"][s]["accepts"].S == c["items"][i]["id"].S) sk.DatVaoKhe(s); return; } }
    }

    /// <summary>Mở đầu 3: xoay, phóng to và tìm hai quần đảo trên sa bàn</summary>
    public class XemSaBan : HoatDong
    {
        VisualElement[] buoc; bool xong, dong; public override bool AnHud => dong;
        public override bool DungGoiY => xong; public override (string, string, string)? TroiSaBan => ("introBien", "introBien", "");
        public override void Vao()
        {
            sk.nhanBamDuoc = true; Lop.Clear(); var b = U.O(Lop, "sa-ban-buoc"); b.pickingMode = PickingMode.Ignore; U.Vao(b, "duoi");
            buoc = ND.G["saBanBuoc"].Select(x => { var o = U.O(b, "hang giua sb-buoc"); U.O(o, "cham"); U.L(o, "b", x.S); return o; }).ToArray(); var gc = U.L(Lop, "sa-ban-ghi lora", ND.G["nhan"]["saBan"].S); gc.pickingMode = PickingMode.Ignore;
        }
        public override void Khung(float dt)
        {
            if (xong) return; var co = new[] { sk.DaXoay, sk.DaPhong, sk.NhanDaBam.Contains("hoang-sa"), sk.NhanDaBam.Contains("truong-sa") }; for (int i = 0; i < 4; i++) { buoc[i][0].EnableInClassList("cham-xong", co[i]); buoc[i].EnableInClassList("sb-xong", co[i]); }
            if (co.All(x => x)) { xong = true; Sfx("ok"); Noi("sandtableDone", () => { Lop.Clear(); dong = true; sk.DongSaBan(() => Xong()); }); }
        }
        public override bool GiupDuoc => true; public override void Giup() { nhoGiup = true; Bot(); }
        public void Bot() { sk.DaXoay = sk.DaPhong = true; sk.BamNhan("hoang-sa"); sk.BamNhan("truong-sa"); }
    }
}
