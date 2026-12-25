using System;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Một hàng phím nhỏ ở đáy cảnh lái ghe: vừa là lời nhắc, vừa bấm được bằng chuột. Vài giây sau thì mờ bớt, rê chuột vào lại rõ.</summary>
    public static class HangPhim
    {
        public static VisualElement Dung(VisualElement cha) { var h = U.O(cha, "hang-phim"); h.pickingMode = PickingMode.Ignore; return h; }
        /// <summary>Hiện rõ lại rồi mờ dần sau 9 giây</summary>
        public static void Moi(VisualElement h) { h.RemoveFromClassList("hang-phim-mo"); h.schedule.Execute(() => h.AddToClassList("hang-phim-mo")).StartingIn(9000); }
        static Button Phim(VisualElement h, string phim, string viec, Action a) { var n = U.Nut(h, "phim-bam", null, a); U.L(n, "phim-nut b", phim).pickingMode = PickingMode.Ignore; if (viec != null) U.L(n, "phim-chu", viec).pickingMode = PickingMode.Ignore; return n; }
        public static Button Bam(VisualElement h, string phim, string viec, Action a) => Phim(h, phim, viec, a);
        /// <summary>Phím giữ: đè chuột thì bật, thả ra thì tắt</summary>
        public static Button Giu(VisualElement h, string phim, string viec, Action<bool> dat) { var n = Phim(h, phim, viec, null); n.RegisterCallback<PointerDownEvent>(_ => dat(true), TrickleDown.TrickleDown); n.RegisterCallback<PointerUpEvent>(_ => dat(false)); n.RegisterCallback<PointerCaptureOutEvent>(_ => dat(false)); return n; }
    }
}
