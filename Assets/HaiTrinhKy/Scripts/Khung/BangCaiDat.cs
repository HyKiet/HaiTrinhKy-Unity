using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Các dòng cài đặt, dùng chung cho cuốn Sổ (cảnh Game) và bảng tạm dừng trên đảo 1B.</summary>
    public static class BangCaiDat
    {
        public static void Dung(VisualElement b)
        {
            void Keo(string ten, Func<float> doc, Action<float> ghi) { var h = U.O(b, "hang cd-dong"); U.L(h, "cd-ten b", ten); var s = new Slider(0, 1) { value = doc(), focusable = false }; s.AddToClassList("cd-keo"); h.Add(s); s.RegisterValueChangedCallback(e => ghi(e.newValue)); }
            void Chon(string ten, string[] nhan, Func<int> doc, Action<int> ghi) { var h = U.O(b, "hang cd-dong"); U.L(h, "cd-ten b", ten); var ds = new List<Button>(); for (int i = 0; i < nhan.Length; i++) { int k = i; ds.Add(U.Nut(h, "tab" + (doc() == i ? " tab-on" : ""), nhan[i], () => { ghi(k); for (int j = 0; j < ds.Count; j++) ds[j].EnableInClassList("tab-on", j == k); })); } }
            Keo("Nhạc", () => CaiDat.Nhac, v => CaiDat.Nhac = v); Keo("Hiệu ứng", () => CaiDat.HieuUng, v => CaiDat.HieuUng = v); Keo("Giọng nói", () => CaiDat.Giong, v => CaiDat.Giong = v);
            Chon("Đồ họa", new[] { "Thấp (máy yếu)", "Vừa", "Cao" }, () => CaiDat.DoHoa, v => CaiDat.DoHoa = v); Chon("Độ nét cảnh 3D", new[] { "Tự động", "Theo màn hình", "Tiết kiệm" }, () => CaiDat.DoNet, v => CaiDat.DoNet = v); Chon("Cỡ chữ", new[] { "Vừa", "Lớn", "Rất lớn" }, () => Mathf.RoundToInt((CaiDat.CoChu - 1) * 8), v => CaiDat.CoChu = 1 + v * .125f);
        }
    }
}
