using System.Collections.Generic;
using System.Linq;

namespace HTK
{
    /// <summary>
    /// Luật ghép chứng cứ: ba hàng, bốn cột (ai, làm gì, khi nào, sách nào). Chỉ xét khi đã điền đủ, và chỉ xác nhận khi cả ba hàng cùng đúng,
    /// nên không thể dò từng ô. Hàng nào chứa bộ nào cũng được. Mẩu có bộ = -1 là mẩu gây nhiễu.
    /// </summary>
    public class LapLuan
    {
        public const int Hang = 3, Cot = 4;
        public readonly struct Mau { public readonly int bo, cot; public readonly string chu; public Mau(int bo, int cot, string chu) { this.bo = bo; this.cot = cot; this.chu = chu; } }
        public readonly List<Mau> mau = new(); readonly int[,] o = new int[Hang, Cot];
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
            if (Xong) return; int c = mau[m].cot; for (int i = 0; i < Hang; i++) if (o[i, c] == m) o[i, c] = -1; o[h, c] = m;
        }
        public void Go(int h, int c) { if (!Xong) o[h, c] = -1; }
        public bool Du { get { foreach (var x in o) if (x < 0) return false; return true; } }
        /// <summary>Bộ của một hàng khi cả bốn mẩu cùng bộ, không thì -1</summary>
        public int BoCua(int h) { if (o[h, 0] < 0) return -1; int b = mau[o[h, 0]].bo; return b >= 0 && Enumerable.Range(0, Cot).All(c => o[h, c] >= 0 && mau[o[h, c]].bo == b) ? b : -1; }
        public int SoHangDung => Enumerable.Range(0, Hang).Count(h => BoCua(h) >= 0);
        public bool CoNhieu { get { foreach (var x in o) if (x >= 0 && mau[x].bo < 0) return true; return false; } }
        /// <summary>Xét cả bảng; chưa đủ thì không tính là sai</summary>
        public bool Kiem() { if (!Du || Xong) return Xong; if (SoHangDung == Hang) return Xong = true; LanSai++; return false; }
        /// <summary>Hải âu xếp đúng một hàng, trả về hàng đó</summary>
        public int XepMotHang()
        {
            var co = Enumerable.Range(0, Hang).Select(BoCua).ToList(); int h = co.IndexOf(-1); if (h < 0) return -1; int b = Enumerable.Range(0, Hang).First(x => !co.Contains(x)); for (int c = 0; c < Cot; c++) Dat(h, mau.FindIndex(m => m.bo == b && m.cot == c)); return h;
        }
    }
}
