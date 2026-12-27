using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace HTK
{
    /// <summary>Đọc JSON nội dung thành cây nút: J["cards"]["CARDS"][0]["title"].S. Nút không có thì trả nút rỗng, không ném lỗi.</summary>
    public sealed class J : IEnumerable<J>
    {
        static readonly J Rong = new(null);
        readonly object v;
        J(object v) => this.v = v;
        public J this[string k] => v is Dictionary<string, J> d && d.TryGetValue(k, out var x) ? x : Rong;
        public J this[int i] => v is List<J> l && i >= 0 && i < l.Count ? l[i] : Rong;
        public bool Co => v != null;
        public bool Has(string k) => this[k].Co;
        public int Count => v is List<J> l ? l.Count : v is Dictionary<string, J> d ? d.Count : 0;
        public string S => v as string ?? (v is double n ? n.ToString(CultureInfo.InvariantCulture) : "");
        public float F => v is double n ? (float)n : 0;
        public int I => v is double n ? (int)Math.Round(n) : 0;
        public bool B => v is bool b && b;
        public bool LaDay => v is List<J>;
        public IEnumerable<string> Khoa => v is Dictionary<string, J> d ? d.Keys : Array.Empty<string>();
        public IEnumerator<J> GetEnumerator() => (v is List<J> l ? l : v is Dictionary<string, J> d ? (IEnumerable<J>)d.Values : Array.Empty<J>()).GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        /// <summary>Gộp them đè lên goc: đối tượng gộp từng khóa, danh sách có id gộp theo id (mục mới chèn trước mục "_truoc" nếu có), danh sách không có id thì sửa từng mục bằng đối tượng khóa số thứ tự ({"2": {…}}), danh sách rỗng là xóa hết, còn lại thay hẳn</summary>
        public static J Gop(J goc, J them)
        {
            if (!goc.Co) return them; if (!them.Co) return goc;
            if (goc.v is Dictionary<string, J> a && them.v is Dictionary<string, J> b) { var d = new Dictionary<string, J>(a); foreach (var (k, x) in b) d[k] = d.TryGetValue(k, out var cu) ? k == "CAPTION_ONLY" ? Noi(cu, x) : Gop(cu, x) : x; return new(d); }
            if (goc.v is List<J> cuDs && them.v is Dictionary<string, J> so && so.Count > 0) { var ds = new List<J>(cuDs); foreach (var (k, x) in so) if (int.TryParse(k, out int i) && i >= 0 && i < ds.Count) ds[i] = Gop(ds[i], x); else throw new FormatException($"Gộp danh sách: không có mục {k}"); return new(ds); }
            if (goc.v is not List<J> l || them.v is not List<J> m || m.Count == 0 || !m.TrueForAll(x => x.Has("id"))) return them; var r = new List<J>(l);
            foreach (var x in m) { int i = r.FindIndex(y => y["id"].S == x["id"].S); if (x.Has("_bo")) { if (i >= 0) r.RemoveAt(i); continue; } if (i >= 0) { r[i] = Gop(r[i], x); continue; } int t = x.Has("_truoc") ? r.FindIndex(y => y["id"].S == x["_truoc"].S) : -1; r.Insert(t < 0 ? r.Count : t, x); }
            return new(r);
        }
        static J Noi(J a, J b) { var l = new List<J>(a); l.AddRange(b); return new(l); }

        public static J Doc(string s) { int i = 0; var x = Nut(s, ref i); Trang(s, ref i); if (i < s.Length) throw new FormatException($"JSON thừa chữ ở vị trí {i}"); return x; }
        static void Trang(string s, ref int i) { while (i < s.Length && (char.IsWhiteSpace(s[i]) || s[i] == '\uFEFF')) i++; }
        static J Nut(string s, ref int i)
        {
            Trang(s, ref i); char c = s[i];
            if (c == '{')
            {
                var d = new Dictionary<string, J>(); i++; Trang(s, ref i); if (s[i] == '}') { i++; return new(d); }
                while (true)
                {
                    Trang(s, ref i); var k = Chuoi(s, ref i); Trang(s, ref i); if (s[i++] != ':') throw new FormatException($"JSON thiếu ':' ở {i}");
                    d[k] = Nut(s, ref i); Trang(s, ref i); if (s[i] == ',') { i++; continue; } if (s[i++] == '}') return new(d); throw new FormatException($"JSON hỏng ở {i}");
                }
            }
            if (c == '[')
            {
                var l = new List<J>(); i++; Trang(s, ref i); if (s[i] == ']') { i++; return new(l); }
                while (true) { l.Add(Nut(s, ref i)); Trang(s, ref i); if (s[i] == ',') { i++; continue; } if (s[i++] == ']') return new(l); throw new FormatException($"JSON hỏng ở {i}"); }
            }
            if (c == '"') return new(Chuoi(s, ref i));
            if (string.CompareOrdinal(s, i, "true", 0, 4) == 0) { i += 4; return new(true); }
            if (string.CompareOrdinal(s, i, "false", 0, 5) == 0) { i += 5; return new(false); }
            if (string.CompareOrdinal(s, i, "null", 0, 4) == 0) { i += 4; return Rong; }
            int a = i; while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0) i++;
            return new(double.Parse(s.Substring(a, i - a), CultureInfo.InvariantCulture));
        }
        static string Chuoi(string s, ref int i)
        {
            var b = new StringBuilder(); i++;
            while (s[i] != '"')
            {
                if (s[i] != '\\') { b.Append(s[i++]); continue; }
                char e = s[i + 1]; i += 2;
                if (e == 'u') { b.Append((char)Convert.ToInt32(s.Substring(i, 4), 16)); i += 4; }
                else b.Append(e switch { 'n' => '\n', 't' => '\t', 'r' => '\r', 'b' => '\b', 'f' => '\f', _ => e });
            }
            i++; return b.ToString();
        }
        /// <summary>Viết một chuỗi vào JSON (có dấu ngoặc kép)</summary>
        public static string Viet(string s)
        {
            var b = new StringBuilder("\""); foreach (var c in s) b.Append(c switch { '"' => "\\\"", '\\' => "\\\\", '\n' => "\\n", '\r' => "\\r", '\t' => "\\t", < ' ' => $"\\u{(int)c:x4}", _ => c.ToString() });
            return b.Append('"').ToString();
        }
    }
}
