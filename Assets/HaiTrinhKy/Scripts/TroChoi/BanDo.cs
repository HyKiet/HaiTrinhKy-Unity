using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Hai tấm bản đồ minh họa của câu đố đặt nhãn, vẽ lại đúng nét của bản web. Không dùng làm bản đồ định vị.</summary>
    public static class BanDo
    {
        const string Bo1838 = "M12 12H238l-12 14-20 3-8 9-19 5-12 15-24 10-13 18-12 6 12 15 13 4 17 26 11 1 15 17 28 7 13 13 24 6 8 14 9 3-3 9 10 30-4 11 8 9-6 12 3 15-12 10-6 19-18 8-7 12-29 6-12 13-10 2-20 25-11 1-8 19-34 20-19-5 4-27-18-4-13-14-51-4Z";
        static readonly float[][] Nui = { new[] { 26, 24, 1.3f }, new[] { 72, 45, 1f }, new[] { 40, 64, .87f }, new[] { 67, 91, .67f }, new[] { 82, 113, .93f }, new[] { 100, 140, 1.3f }, new[] { 143, 155, 1f }, new[] { 126, 177, 1.45f }, new[] { 172, 194, .98f }, new[] { 158, 213, 1.6f }, new[] { 202, 239, 1.1f }, new[] { 152, 243, 1f }, new[] { 182, 266, 1.1f }, new[] { 142, 282, 1.3f }, new[] { 119, 299, .78f }, new[] { 195, 302, .7f } };
        static readonly float[][] Bai = { new[] { 334, 137, 1f }, new[] { 368, 118, .8f }, new[] { 392, 131, .54f }, new[] { 368, 239, .64f }, new[] { 390, 273, .98f }, new[] { 373, 300, .58f }, new[] { 425, 303, 1f }, new[] { 410, 330, .8f }, new[] { 452, 346, .81f }, new[] { 194, 408, .69f }, new[] { 56, 380, .65f } };

        public static void Ve1838(MeshGenerationContext c)
        {
            var p = c.painter2D; var r = c.visualElement.contentRect; var g = Matrix4x4.Scale(new(r.width / 720, r.height / 460, 1)); void V(string d, string to = null, string net = null, float w = 1, float mo = 1) => Net.Ve(p, d, g, to, net, w, mo);
            V("M12 12H708V448H12Z", "#63aaa1", null, 1, .54f); for (int j = 0; j < 9; j++) for (int i = 0; i < 8; i++) Net.Ve(p, "M3 11q9-8 19 0t19 0m7 24q9-8 19 0t19 0M8 15q6-4 12 0m36 24q5-4 11 0", g * Net.Dat(i * 92 - 12, j * 50 + 4), null, "#196364", 1.35f, .32f);
            V(Bo1838, null, "#edecc6", 16, .66f); V(Bo1838, "#e6c082", "#72512f", 2.6f); V("M70 35Q99 51 113 49T145 69M36 306Q98 301 108 337T153 378M118 349l-11 21-12 13m15-44-17-3-16 11m54 18-8 38", null, "#458a83", 3);
            foreach (var n in Nui) { var m = g * Net.Dat(n[0], n[1], n[2]); Net.Ve(p, "M0 28Q8 24 15 10L20 8 24 1 33 9 35 16 49 28", m, "#749275", "#3e5945", 1.65f); Net.Ve(p, "M2 28L16 14 21 13 24 3 24 18 20 16 18 22 11 24 9 28", m, "#c6c893"); Net.Ve(p, "M25 10l4 8 6 6m-10-6 3 6m3-11 4 7m-26 10h21m-8 3h24", m, null, "#3e5945", 1.65f); }
            foreach (var b in Bai) { var m = g * Net.Dat(b[0], b[1], b[2]); Net.Ve(p, "M0 6Q6-3 13 2L21 7 5 9Z M29 13l7-4 8 5-9 2Z", m, "#f8d38c", "#216460", 1.6f); Net.Ve(p, "M-7 10q13 10 28 2m5 7q8 6 19 0", m, null, "#216460", 1.6f); }
            foreach (var (x, y, a, b, q) in new[] { (373f, 136f, 53f, 32f, -22f), (418f, 306f, 49f, 78f, -43f) }) for (int i = 0; i < 44; i++) { Vector2 D(float k) { float t = k * Mathf.PI * 2 / 44; return (g * Net.Dat(x, y, 1, q)).MultiplyPoint3x4(new(Mathf.Cos(t) * a, Mathf.Sin(t) * b)); } p.BeginPath(); p.MoveTo(D(i)); p.LineTo(D(i + .5f)); p.strokeColor = Web.Mau("#1c6468"); p.lineWidth = 1.8f * g.m00; p.Stroke(); }
            V("M418 135h55m-18 169h62", null, "#743828", 2); var hoa = g * Net.Dat(630, 387); Net.Tron(p, default, 32, hoa, null, "#75432d"); for (int i = 0; i < 8; i++) { var m = hoa * Net.Dat(0, 0, i % 2 == 1 ? .7f : 1, 45 * i); Net.Ve(p, "M0 -40L6 -6 0 0 -6 -6Z", m, "#9d472e"); Net.Ve(p, "M0 -40L0 0 -6 -6Z", m, "#f6da9f"); } Net.Tron(p, default, 4, hoa, "#59361d");
            var t0 = g * Net.Dat(316, 198); Net.Ve(p, "M0 21q38 9 80-4L65 30 16 32Z", t0, "#975434", "#694428", 1.8f); Net.Ve(p, "M31 23v-58m21 56v-42", t0, null, "#694428", 1.8f); Net.Ve(p, "M30-32Q13-20 9 15L30 13ZM52-20Q40-10 36 15L52 12Z", t0, "#ffdf9f", "#694428", 1.8f); Net.Ve(p, "M31-35l-17 3 17 4Z", t0, "#ae3723", "#694428", 1.8f); Net.Ve(p, "M16 37h46m-20 4h33", t0, null, "#694428", 1.8f);
            Net.Tron(p, new(253, 195), 5, g, "#a22b1a"); V("M10 10H710V450H10Z", null, "#874423", 4); V("M17 17H703V443H17Z", null, "#874423");
        }
        public static void Chu1838(VisualElement e)
        {
            void L(float x, float y, string s, string lop = "") { var l = U.L(e, "chu-ban-do b " + lop, s); l.style.left = Length.Percent(x / 7.2f); l.style.top = Length.Percent(y / 4.6f); l.pickingMode = PickingMode.Ignore; l.style.whiteSpace = WhiteSpace.NoWrap; }
            L(30, 138, "Đ\nẠ\nI\n\nN\nA\nM"); L(177, 190, "Huế"); L(144, 302, "Gia Định"); L(36, 419, "Lược đồ minh họa · Khoảng năm 1838", "chu-nho"); L(388, 26, "Đại Nam Nhất Thống Toàn Đồ", "chu-to");
        }
        public static void VeChepTay(MeshGenerationContext c)
        {
            var p = c.painter2D; var r = c.visualElement.contentRect; var g = Matrix4x4.Scale(new(r.width / 160, r.height / 100, 1)); void V(string d, string to = null, string net = null, float w = 1, float mo = 1) => Net.Ve(p, d, g, to, net, w, mo);
            V("M0 0H28Q27 14 28.5 26T27 40Q23 48 25 60T26 82Q25 92 24 100H0Z", "#c9b07c", "#6b4a2b", .8f); for (int j = 0; j < 3; j++) for (int i = 0; i < 3; i++) Net.Ve(p, "M0 0q4-3 8 0t8 0", g * Net.Dat(60 + i * 30, 15 + j * 30), null, "#6b4a2b", .6f, .35f);
            Net.Tron(p, new(36, 44), 2.6f, g, "#c9b07c", "#6b4a2b", .6f); Net.Tron(p, new(142, 84), 7, g, null, "#6b4a2b", .6f); V("M142 75L144 84 142 93 140 84Z", "#c96f55", "#6b4a2b", .5f);
        }
    }
}
