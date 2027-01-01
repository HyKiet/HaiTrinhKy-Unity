using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    public class TheDap { public string id, nhan, chu, vi; public bool dung, yeu; }
    public class VongDap { public string luanDieu, traLoi; public List<TheDap> the; }

    /// <summary>Đối đáp: mỗi vòng một luận điệu, chọn thẻ căn cứ để bác bỏ. Thẻ yếu vẫn qua vòng nhưng được chỉ chỗ yếu.</summary>
    public class DoiDap
    {
        readonly HoatDong h; readonly VisualElement o; readonly List<VongDap> vong; readonly string nguoi; readonly int giay; readonly Action<int, TheDap> sai, traLoi; readonly Action<int> hetGio; readonly Action xong; int i; float conLai; Label dongHo; bool daXong; readonly List<(TheDap t, VisualElement e)> nut = new(); VisualElement ket; bool sang;
        public int Vong => i; public Action<int> VaoVong; /// <summary>Chữ đóng dấu lên luận điệu khi đã trả lời xong; null thì không đóng</summary>
        public string DauGia; VisualElement loiGia;
        public bool Sang { get => sang; set { sang = value; foreach (var (t, e) in nut) e.EnableInClassList("ghep-sang", sang && t.dung && !daXong); } }
        public DoiDap(HoatDong h, VisualElement cha, List<VongDap> vong, string nguoi, int giay, Action<int, TheDap> traLoi, Action<int, TheDap> sai, Action<int> hetGio, Action xong)
        { this.h = h; this.vong = vong; this.nguoi = nguoi; this.giay = giay; this.traLoi = traLoi; this.sai = sai; this.hetGio = hetGio; this.xong = xong; o = U.O(cha, "doi-dap"); }
        public void BatDau() => Ve();
        void Ve()
        {
            o.Clear(); nut.Clear(); daXong = false; conLai = giay; var v = vong[i]; var d = U.O(o, "hang gian"); U.L(d, "b son", $"Vòng {i + 1}/{vong.Count}"); dongHo = U.L(d, "b", ""); U.L(o, "nho mo", nguoi); loiGia = U.O(o, ""); U.L(loiGia, "luan-dieu lora", $"“{v.luanDieu}”"); var hg = U.O(o, "hang chia");
            foreach (var t in v.the) { var e = U.O(hg, "the-dap"); U.L(e, "the-dap-nhan b", t.nhan); U.L(e, "the-dap-chu", t.chu); e.RegisterCallback<ClickEvent>(_ => Chon(t, e)); nut.Add((t, e)); } ket = U.O(o, "ket-dap"); Sang = sang; VaoVong?.Invoke(i);
        }
        void Chon(TheDap t, VisualElement e)
        {
            if (daXong || !e.enabledSelf) return; traLoi(i, t);
            if (!t.dung && !t.yeu) { h.g.am.Sfx("bad"); sai(i, t); e.SetEnabled(false); e.Q<Label>().text = "✗ Chưa bác được"; U.Rung(e); h.BaoSai(ket, string.IsNullOrEmpty(t.vi) ? "Thẻ này chưa trúng điểm yếu của luận điệu." : t.vi); return; }
            if (t.yeu) sai(i, t); daXong = true; h.g.am.Sfx("card"); Sang = sang; foreach (var (_, x) in nut) U.Hien(x, x == e); dongHo.text = "";
            h.g.Hen(.26f, () =>
            {
                if (h.g.Hd != h) return; h.g.am.Sfx("stamp"); U.Rung(o); ket.Clear(); if (!t.yeu) { var tr = U.L(e, "trien trien-bac b", "BÁC BỎ"); U.Vao(tr, "truoc-to"); } if (DauGia != null) U.Vao(U.L(loiGia, "trien trien-gia b", DauGia), "truoc-to"); var k = U.O(ket, "ket-tot"); U.L(k, "b" + (t.yeu ? " son" : " xanh"), (t.yeu ? "△ " : "✓ ") + t.nhan); if (t.yeu) U.L(k, "", t.vi); U.L(k, "", vong[i].traLoi);
                U.Nut(ket, "nut phai-nut", i + 1 < vong.Count ? "Vòng tiếp theo" : "Kết thúc phiên đối đáp", VongSau); coNut = true;
            });
        }
        bool coNut; void VongSau() { coNut = false; h.g.am.Sfx("click"); if (++i < vong.Count) Ve(); else { i--; xong(); } }
        /// <summary>Bot: chọn thẻ đúng, hoặc bấm sang vòng sau</summary>
        public void ChonDung() { if (daXong) { if (coNut) VongSau(); return; } foreach (var (t, e) in nut) if (t.dung || nut.All(n => !n.t.dung) && t.yeu) { Chon(t, e); return; } }
        public void Khung(float dt)
        {
            if (giay <= 0 || daXong) return; conLai -= dt; int s = Mathf.CeilToInt(conLai); dongHo.text = $"⏱ {Mathf.Max(0, s)}s"; dongHo.EnableInClassList("son", s <= 10); if (conLai > 0) return; conLai = giay; hetGio(i); h.g.am.Sfx("bad"); h.BaoSai(ket, "Hết giờ. Đọc lại luận điệu và chọn thẻ có căn cứ phù hợp.");
        }
    }
}
