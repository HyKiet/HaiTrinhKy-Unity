using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Hàm ngắn để dựng giao diện UI Toolkit bằng mã. Hình thức nằm trong file .uss, đặt bằng tên lớp.</summary>
    public static class U
    {
        public static T El<T>(VisualElement cha, string lop, string chu = null) where T : VisualElement, new()
        {
            var e = new T(); if (lop != null) foreach (var c in lop.Split(' ')) e.AddToClassList(c); if (chu != null && e is TextElement t) t.text = chu; cha?.Add(e); return e;
        }
        public static VisualElement O(VisualElement cha, string lop) => El<VisualElement>(cha, lop);
        public static Label L(VisualElement cha, string lop, string chu) { var l = El<Label>(cha, (lop + " wrap").Trim(), chu); l.enableRichText = true; return l; }
        /// <summary>Nút không nhận tiêu điểm bàn phím, để phím Cách không bấm nhầm nút khi đang quay máy hay nện bia</summary>
        public static Button Nut(VisualElement cha, string lop, string chu, Action a) { var b = new Button(a) { text = chu, focusable = false }; b.ClearClassList(); foreach (var c in lop.Split(' ')) b.AddToClassList(c); cha?.Add(b); return b; }
        public static VisualElement Anh(VisualElement cha, string lop, Texture2D t) { var e = O(cha, lop); e.pickingMode = PickingMode.Ignore; if (t) e.style.backgroundImage = new StyleBackground(t); return e; }
        public static void Hien(VisualElement e, bool co) => e.EnableInClassList("hide", !co);
        /// <summary>Hiện dần: thêm lớp "truoc" rồi bỏ ở khung sau, chuyển động do .uss lo</summary>
        public static T Vao<T>(T e, string truoc = "truoc", long tre = 0) where T : VisualElement { e.AddToClassList("dong"); e.AddToClassList(truoc); e.schedule.Execute(() => e.RemoveFromClassList(truoc)).StartingIn(30 + tre); return e; }
        public static void Rung(VisualElement e) { int n = 0; float[] x = { -7, 7, -4, 0 }; e.schedule.Execute(() => { e.style.translate = new Translate(x[Mathf.Min(n, 3)], 0); n++; }).Every(60).Until(() => n > 3); }
        public static Label Hen(VisualElement e, long ms, Action a) { e.schedule.Execute(a).StartingIn(ms); return e as Label; }
        /// <summary>Thanh tiến độ có nhãn. Trả về phần ruột để đổi width.</summary>
        public static (Label nhan, VisualElement ruot) Thanh(VisualElement cha, string nhan, float v, string lop = "") { var h = O(cha, "thanh"); var l = L(h, "thanh-nhan", nhan); var r = O(O(h, "thanh-khung"), ("thanh-ruot " + lop).Trim()); r.style.width = Length.Percent(Mathf.Clamp01(v) * 100); return (l, r); }
    }
}
