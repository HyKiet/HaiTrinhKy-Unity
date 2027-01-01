using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Phần luôn nằm trên màn hình: tên chương, băng nhiệm vụ, ô Sổ Hải Trình, phần thưởng, danh sách việc, hải âu gợi ý.</summary>
    public partial class Game
    {
        VisualElement hudTrai, hudGiua, hudPhai, thuong, viec, haiAu, phimNho; Label chuong, viecTen, viecChu, exp, bao; readonly Label[] so = new Label[3]; string viecCu, haiAuCu, chonMan, phimCu; bool viecHet; float nghi, baoLuc; int mucGoiY;

        /// <summary>Biểu tượng cuốn sổ của bản web (Icon "so"), cung tròn thay bằng đường cong bậc hai</summary>
        const string SACH = "M5 25V6Q5 3 8 3H25V22H8Q5 22 5 25Q5 28 8 28H26M24 22V28M9 3V22M18 9L19.5 12L22.5 13.5L19.5 15L18 18L16.5 15L13.5 13.5L16.5 12Z";
        void DungHud()
        {
            hudTrai = U.O(lopHud, "hud-trai"); U.L(hudTrai, "hud-ten b", "HẢI TRÌNH KÝ"); var hc = U.O(hudTrai, "hang"); U.O(hc, "hud-vach"); chuong = U.L(hc, "hud-chuong lora", ""); U.O(hc, "hud-vach");
            hudGiua = U.O(lopHud, "hud-giua"); viecTen = U.L(hudGiua, "hud-viec-ten lora", ""); viecChu = U.L(hudGiua, "hud-viec b", "");
            hudPhai = U.O(lopHud, "hud-phai"); hudPhai.RegisterCallback<ClickEvent>(_ => MoSo()); var sach = U.O(hudPhai, "hud-sach"); sach.generateVisualContent += c => Net.Ve(c.painter2D, SACH, Matrix4x4.Scale(Vector3.one * (sach.contentRect.width / 32)), null, "#ffe7b8", 2); var a = U.O(hudPhai, "hud-chi-tiet"); U.L(a, "hud-so-ten lora", "Sổ Hải Trình"); var h = U.O(a, "hang giua"); for (int i = 0; i < 3; i++) so[i] = U.L(h, "hud-so b", "?");
            var b = U.O(hudPhai, "hud-exp"); exp = U.L(b, "b hud-chi-tiet", "0 EXP"); U.L(b, "phim", "Tab");
            // Dùng kích thước đã dàn trang, kể cả khi EXP tăng chữ số hoặc vừa đổi cỡ chữ.
            void CanThanh(GeometryChangedEvent _)
            {
                float w = lopHud.layout.width;
                if (!(w > 0)) return;
                float trai = hudTrai.layout.width > 0 ? hudTrai.layout.xMax : 0;
                float phai = hudPhai.layout.width > 0 ? w - hudPhai.layout.xMin : 0;
                float trong = w - 2 * (Mathf.Max(trai, phai) + 18);
                hudGiua.style.maxWidth = Mathf.Clamp(trong, 320, 1040);
            }
            lopHud.RegisterCallback<GeometryChangedEvent>(CanThanh);
            hudTrai.RegisterCallback<GeometryChangedEvent>(CanThanh);
            hudPhai.RegisterCallback<GeometryChangedEvent>(CanThanh);
            thuong = U.O(lopHud, "thuong"); thuong.pickingMode = PickingMode.Ignore; viec = U.O(lopHud, "giay viec-can hide"); bao = U.L(lopHud, "bao hide", "");
            haiAu = U.O(lopHud, "hai-au hide"); phimNho = U.O(lopHud, "phim-nho hide"); phimNho.pickingMode = PickingMode.Ignore;
        }
        /// <summary>Câu nhắc ngắn hiện 6 giây</summary>
        public void Bao(string s) { bao.text = s; baoLuc = Time.unscaledTime; }
        void KhiThuong(int them, int the)
        {
            if (the > 0) am.Sfx("card"); while (thuong.childCount >= 4) thuong.RemoveAt(0);
            var t = U.O(thuong, "thuong-o"); U.L(t, "b", the > 0 ? $"✦ Mở Thẻ Di Sản {the}" : "✦ Hoàn thành"); U.L(t, "thuong-exp b", $"+{them} EXP"); U.Vao(t, "ngang"); t.RegisterCallback<ClickEvent>(_ => MoSo(the)); t.schedule.Execute(() => t.RemoveFromHierarchy()).StartingIn(4200);
        }
        /// <summary>Nhãn góc trái dưới: thẻ đang mở, rồi trang đang mở, rồi hoạt động đang làm</summary>
        void KhungNhan()
        {
            var n = ND.G["nhan"]; var ds = n["hoatDong"]; string k = null; if (lopSo.Q(className: "the-phu") != null) k = ds["trang:the"].S; else if (Dung) { } else if (lopTrang.childCount > 0) { foreach (var c in lopTrang[0].GetClasses()) if (ds.Has("trang:" + c)) k = ds["trang:" + c].S; } else if (Hd != null && !song.CoSong) k = Hd.NhanBuoc is { } b && ds.Has(Hd.id + ":" + b) ? ds[Hd.id + ":" + b].S : ds[Hd.id].S;
            bool them = k != null && k.EndsWith("+"); if (them) k = k[..^1]; nhan.Dat(k, n[k ?? ""].S, them ? n["phongDung"].S : null); nhan.EnableInClassList("nhan-that-tren", lopThoai.Q(className: "thoai") != null);
        }
        string LoiNhac()
        {
            if (Hd != null) { if (Hd.Buoc != null) return Hd.Buoc; var q = ND.G["quests"]["ACTIVITY_QUEST"][Hd.id].S; return q != "" ? q : Hd.def["title"].S; }
            var p = ND.G["quests"]["PICK_QUEST"][td.man].S; return chonMan == td.man && p != "" ? p : ND.Man(td.man)["goal"].S;
        }
        void KhungHud()
        {
            KhungNhan();
            U.Hien(lopHud, !(dangPhim && td?.man == "ch3"));
            bool co = choi && (lopTrang.childCount == 0 || chonMan == td.man) && !(Hd?.AnHud ?? false) && che.resolvedStyle.opacity < .99f && !DangVao;
            U.Hien(hudTrai, co && !(Hd?.HudBien ?? false)); U.Hien(hudGiua, co); U.Hien(hudPhai, choi && (lopTrang.childCount == 0 || chonMan == td.man) && che.resolvedStyle.opacity < .99f && !DangVao && !dangPhim && !song.CoSong); // nút Sổ luôn ở góc, kể cả lúc thu gọn phần còn lại U.Hien(haiAu, false);
            if (hudPhai.style.display != DisplayStyle.None) { exp.text = td.exp + " EXP"; int i = 0; foreach (var n in ND.G["progression"]["KEY_NUMBERS"]) { so[i].text = td.soKhoa.Contains(n["id"].S) ? n["value"].S : "?"; i++; } }
            if (co)
            {
                var m = ND.Man(td.man); chuong.text = ND.TenManh(td.man); var nhac = LoiNhac(); viecChu.text = nhac; var ten = Hd?.def["title"].S; viecTen.text = ten != null && ten != nhac ? ten : m["title"].S;
            }
            lopHud.EnableInClassList("hud-toi", Hd?.id == "intro.flashlight"); bool tau = Hd?.HudBien ?? false; lopHud.EnableInClassList("hud-bien", tau); lopHud.EnableInClassList("hud-gon", tau || (Hd?.HudGon ?? false)); bool canh = Hd?.CanCanh ?? false, bao2B = Hd?.San == San.TramBao; thuong.EnableInClassList("thuong-trai", canh && !bao2B); viec.EnableInClassList("viec-trai", bao2B);
            U.Hien(bao, co && bao.text != "" && Time.unscaledTime - baoLuc < 6);
            bool can = co && Hd != null && Hd.CanCanh; KhungPhim(co ? Hd?.PhimNho : null); U.Hien(viec, can && Hd.Viec != null && !Thoai.Dang);
            if (can && Hd.Viec != null)
            {
                var ds = Hd.Viec; int xong = ds.Count(v => v.xong); var khoa = viecHet + string.Join("|", ds);
                if (khoa != viecCu)
                {
                    viecCu = khoa; viec.Clear(); var d = U.O(viec, "hang gian"); U.L(d, "viec-tua b", $"Việc cần làm {xong}/{ds.Count}"); U.Nut(d, "gach", viecHet ? "Thu gọn ▴" : "Xem hết ▾", () => viecHet = !viecHet);
                    foreach (var v in viecHet ? ds : ds.Where(v => !v.xong).Take(1)) { var o = U.O(viec, "viec-dong"); U.L(o, "viec-hop b" + (v.xong ? " viec-xong" : ""), v.xong ? "✓" : ""); U.L(o, "nho gian-ra" + (v.xong ? " mo" : ""), v.nhan); }
                }
            }
            if (co) KhungHaiAu();
        }
        /// <summary>Phím và thao tác của việc đang làm, nằm gọn ở góc trái. Nhân vật trong game không đọc hướng dẫn phím.</summary>
        void KhungPhim(string k)
        {
            U.Hien(phimNho, k != null); if (k == null || k == phimCu) return; phimCu = k; phimNho.Clear();
            foreach (var p in ND.G["phimNho"][k]) { var h = U.O(phimNho, "phim-dong"); foreach (var f in p[0].S.Split(' ')) U.L(h, "phim-nut b", f.Replace('_', ' ')); U.L(h, "phim-chu", p[1].S); }
        }
        /// <summary>Ngồi yên 10 giây thì hải âu gợi ý, 20 giây thì chỉ rõ hơn; sai 3 lần hoặc xem gợi ý 3 lần ở một bước thì hải âu làm giúp được</summary>
        void KhungHaiAu()
        {
            if (Hd == null || Dung || Thoai.Dang || Hd.DungGoiY) { nghi = 0; if (mucGoiY != 0) { mucGoiY = 0; Hd?.DoiGoiY(0); } return; }
            var p = Pointer.current; bool dong = p != null && p.press.wasPressedThisFrame && !haiAu.worldBound.Contains(RuntimePanelUtils.ScreenToPanel(goc.panel, new Vector2(p.position.ReadValue().x, Screen.height - p.position.ReadValue().y))) || Keyboard.current is { } k && k.anyKey.wasPressedThisFrame;
            nghi = dong ? 0 : nghi + Time.unscaledDeltaTime; int muc = Mathf.Min(nghi >= 20 ? 2 : nghi >= 10 ? 1 : 0, Hd.GoiY.Count);
            if (muc != mucGoiY) { mucGoiY = muc; if (muc > 0) td.GoiY(Hd.id, muc); Hd.DoiGoiY(muc); }
            td.VaoBuoc(Hd.id, Hd.KhoaBuoc); bool giup = Hd.GiupDuoc && td.NhoDuoc(Hd.id); U.Hien(haiAu, muc > 0 || giup); var khoa = $"{Hd.id}|{muc}|{giup}|{(muc > 0 ? Hd.GoiY[muc - 1].S : "")}"; if (khoa == haiAuCu) return; haiAuCu = khoa;
            haiAu.Clear(); U.Anh(haiAu, "hai-au-anh", Anh("bieu-tuong/hai-au")); var o = U.O(haiAu, "giay hai-au-hop"); U.L(o, "b son", "Hải âu"); if (muc > 0) U.L(o, "nho", Hd.GoiY[muc - 1].S); if (giup) U.Nut(o, "nut nut-nhe", "Để hải âu giúp bước này", () => { haiAuCu = null; Hd?.Giup(); });
        }
    }
}
