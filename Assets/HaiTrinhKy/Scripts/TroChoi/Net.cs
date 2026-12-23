using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Vẽ nét theo cú pháp đường của SVG (M L H V Q T Z, hoa và thường) bằng Painter2D, để dùng lại hình vẽ của bản web.</summary>
    public static class Net
    {
        static readonly Regex Manh = new(@"[MLHVQTZmlhvqtz]|-?(?:\d+\.?\d*|\.\d+)");
        /// <summary>m đưa tọa độ hình vẽ về tọa độ phần tử. fill / net rỗng thì bỏ qua phần đó.</summary>
        public static void Ve(Painter2D p, string d, Matrix4x4 m, string to = null, string net = null, float rong = 1, float mo = 1)
        {
            // Mỗi hình con một đường riêng: ClosePath của Painter2D nối nhầm về gốc (0, 0) nên tự kéo nét về điểm đầu
            var tk = Manh.Matches(d); int i = 0; Vector2 c = default, dau = default, q = default; char lenh = 'M'; bool dangVe = false; p.lineJoin = LineJoin.Round; p.lineCap = LineCap.Round;
            Vector2 X(Vector2 v) => m.MultiplyPoint3x4(v); bool So() => i < tk.Count && !char.IsLetter(tk[i].Value[0]); float N() => float.Parse(tk[i++].Value, CultureInfo.InvariantCulture); Vector2 D(bool td) { var v = new Vector2(N(), N()); return td ? v + c : v; }
            void Xong()
            {
                if (!dangVe) return; dangVe = false;
                if (to != null) { p.fillColor = Web.Mau(to, mo); p.Fill(FillRule.NonZero); }
                if (net != null) { p.strokeColor = Web.Mau(net, mo); p.lineWidth = rong * new Vector2(m.m00, m.m10).magnitude; p.Stroke(); }
            }
            while (i < tk.Count)
            {
                if (!So()) lenh = tk[i++].Value[0]; bool td = char.IsLower(lenh); char L = char.ToUpper(lenh);
                if (L == 'M') { Xong(); c = dau = q = D(td); lenh = td ? 'l' : 'L'; p.BeginPath(); p.MoveTo(X(c)); dangVe = true; continue; }
                if (L == 'Z') { p.LineTo(X(dau)); c = q = dau; Xong(); continue; }
                if (!dangVe) { p.BeginPath(); p.MoveTo(X(c)); dangVe = true; }
                switch (L)
                {
                    case 'L': c = q = D(td); p.LineTo(X(c)); break;
                    case 'H': c = q = new(N() + (td ? c.x : 0), c.y); p.LineTo(X(c)); break;
                    case 'V': c = q = new(c.x, N() + (td ? c.y : 0)); p.LineTo(X(c)); break;
                    case 'Q': { var a = D(td); var b = D(td); p.QuadraticCurveTo(X(a), X(b)); q = a; c = b; break; }
                    case 'T': { var a = 2 * c - q; var b = D(td); p.QuadraticCurveTo(X(a), X(b)); q = a; c = b; break; }
                }
            }
            Xong();
        }
        public static void Tron(Painter2D p, Vector2 tam, float r, Matrix4x4 m, string to = null, string net = null, float rong = 1)
        {
            float k = new Vector2(m.m00, m.m10).magnitude; p.BeginPath(); p.Arc(m.MultiplyPoint3x4(tam), r * k, 0, 360); if (to != null) { p.fillColor = Web.Mau(to); p.Fill(); } if (net != null) { p.strokeColor = Web.Mau(net); p.lineWidth = rong * k; p.Stroke(); }
        }
        /// <summary>Đường đứt đoạn giữa hai điểm</summary>
        public static void Dut(Painter2D p, Vector2 a, Vector2 b, Color mau, float rong, float dai = 12)
        {
            p.strokeColor = mau; p.lineWidth = rong; p.lineCap = LineCap.Round; float L = Vector2.Distance(a, b); var d = (b - a) / Mathf.Max(L, .01f); for (float s = 0; s < L; s += dai * 1.8f) { p.BeginPath(); p.MoveTo(a + d * s); p.LineTo(a + d * Mathf.Min(L, s + dai)); p.Stroke(); }
        }
        public static Matrix4x4 Dat(float x, float y, float s = 1, float goc = 0) => Matrix4x4.TRS(new(x, y), Quaternion.Euler(0, 0, goc), new(s, s, 1));
    }
}
