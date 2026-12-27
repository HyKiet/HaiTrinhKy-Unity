using System.Collections.Generic;
using System.Linq;

namespace HTK
{
    /// <summary>
    /// Luật ghép chứng cứ: ba hàng, bốn cột (ai, làm gì, khi nào, sách nào). Chỉ xét khi đã điền đủ, và chỉ xác nhận khi cả ba hàng cùng đúng,
    /// nên không thể dò từng ô. Hàng nào chứa bộ nào cũng được. Mẩu có bộ = -1 là mẩu gây nhiễu.
    /// Để người chơi không bí: có thể ghi sẵn một ô (Neo), xét sai thì khóa hàng đã đúng, và biết ô nào lệch để chỉ (Lech).
    /// </summary>
    public class LapLuan
    {
        public const int Hang = 3, Cot = 4;
        public readonly struct Mau { public readonly int bo, cot; public readonly string chu; public Mau(int bo, int cot, string chu) { this.bo = bo; this.cot = cot; this.chu = chu; } }
        public readonly List<Mau> mau = new(); readonly int[,] o = new int[Hang, Cot]; readonly bool[,] khoa = new bool[Hang, Cot];
        public int LanSai { get; private set; } public bool Xong { get; private set; }

        public LapLuan(J d)
        {
            for (int h = 0; h < Hang; h++) for (int c = 0; c < Cot; c++) { o[h, c] = -1; mau.Add(new(h, c, d["bo"][h]["the"][c].S)); }
            for (int c = 0; c < d["nhieu"].Count; c++) mau.Add(new(-1, c, d["nhieu"][c].S));
        }
        /// <summary>Mẩu đang nằm ở một ô, -1 là trống</summary>
        public int O(int h, int c) => o[h, c];
        public bool DaDat(int m) { foreach (var x in o) if (x == m) return true; return false; }
        /// <summary>Đặt mẩu vào hàng h, đúng cột của nó. Mẩu đang ở hàng khác thì dời sang.</summary>
        public void Dat(int h, int m)
        {
            int c = mau[m].cot; if (Xong || khoa[h, c]) return; for (int i = 0; i < Hang; i++) if (o[i, c] == m) { if (khoa[i, c]) return; o[i, c] = -1; } o[h, c] = m;
        }
        public void Go(int h, int c) { if (!Xong && !khoa[h, c]) o[h, c] = -1; }
        /// <summary>Ô đã chắc chắn đúng, không đổi được nữa</summary>
        public bool Khoa(int h, int c) => khoa[h, c];
        /// <summary>Ghi sẵn đúng một ô: hàng h, cột c nhận mẩu của bộ b. Các hàng khác người chơi tự tìm.</summary>
        public void Neo(int h, int c, int b) { Dat(h, mau.FindIndex(m => m.bo == b && m.cot == c)); khoa[h, c] = true; }
        static readonly int[][] HoanVi = { new[] { 0, 1, 2 }, new[] { 0, 2, 1 }, new[] { 1, 0, 2 }, new[] { 1, 2, 0 }, new[] { 2, 0, 1 }, new[] { 2, 1, 0 } };
        /// <summary>Mỗi hàng đang gần với bộ nào nhất (ba hàng ba bộ khác nhau); ô đã khóa thì chắc chắn đúng nên tính nặng hơn mọi ô khác</summary>
        public int[] Gan() => HoanVi.OrderByDescending(p => Enumerable.Range(0, Hang * Cot).Sum(i => o[i / Cot, i % Cot] is >= 0 and var m && mau[m].bo == p[i / Cot] ? khoa[i / Cot, i % Cot] ? 100 : 1 : 0)).First();
        /// <summary>Mẩu đúng cho một ô, tính theo những gì hàng đó đang có</summary>
        public int DungCho(int h, int c) { int b = Gan()[h]; return mau.FindIndex(m => m.bo == b && m.cot == c); }
        public bool Lech(int h, int c) => o[h, c] >= 0 && o[h, c] != DungCho(h, c);
        public bool Du { get { foreach (var x in o) if (x < 0) return false; return true; } }
        /// <summary>Bộ của một hàng khi cả bốn mẩu cùng bộ, không thì -1</summary>
        public int BoCua(int h) { if (o[h, 0] < 0) return -1; int b = mau[o[h, 0]].bo; return b >= 0 && Enumerable.Range(0, Cot).All(c => o[h, c] >= 0 && mau[o[h, c]].bo == b) ? b : -1; }
        public int SoHangDung => Enumerable.Range(0, Hang).Count(h => BoCua(h) >= 0);
        public bool CoNhieu { get { foreach (var x in o) if (x >= 0 && mau[x].bo < 0) return true; return false; } }
        /// <summary>Xét cả bảng; chưa đủ thì không tính là sai</summary>
        public bool Kiem() { if (!Du || Xong) return Xong; if (SoHangDung == Hang) return Xong = true; LanSai++; for (int h = 0; h < Hang; h++) if (BoCua(h) >= 0) for (int c = 0; c < Cot; c++) khoa[h, c] = true; return false; }
        /// <summary>Hải âu xếp đúng một hàng, trả về hàng đó</summary>
        public int XepMotHang()
        {
            int h = Enumerable.Range(0, Hang).Select(BoCua).ToList().IndexOf(-1); if (h < 0) return -1; int b = Gan()[h]; for (int c = 0; c < Cot; c++) Dat(h, mau.FindIndex(m => m.bo == b && m.cot == c)); return h;
        }
    }
}
