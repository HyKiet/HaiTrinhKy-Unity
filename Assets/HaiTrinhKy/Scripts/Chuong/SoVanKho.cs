using System.Collections.Generic;
using System.Linq;

namespace HTK
{
    /// <summary>Rà từng tờ lọt qua. Giữ nguyên danh sách trong tiến độ cho phần tổng kết.</summary>
    public sealed class RaSoat
    {
        readonly Queue<J> cho;
        public int Con => cho.Count;
        public J To => cho.Peek();

        public RaSoat(IEnumerable<string> ma)
        {
            var d = ND.G["ch3"];
            var ds = d["DOCS_1956_A"].Concat(d["DOCS_1956_B"]);
            cho = new Queue<J>(ds.Where(t => ma.Contains(t["id"].S) && t["fake"].Co));
        }

        public bool Sua(string truong)
        {
            if (Con == 0 || To["fake"].S != truong) return false;
            cho.Dequeue();
            return true;
        }
    }

    /// <summary>Ghép số hiệu với năm và địa bàn. Chỉ kiểm khi đã ghép đủ cả hai.</summary>
    public sealed class SoVanKho
    {
        // Chỉ rút gọn lượt chơi. Giữ bộ gốc để nhận cả mã giấy trong bản lưu cũ.
        public static J[] CongVan(string nhom)
        {
            var goc = ND.G["ch3"][nhom];
            var chon = ND.Chu["vanKho"]["toChon"][nhom];
            var to = chon.Select(ma => goc.FirstOrDefault(t => t["id"].S == ma.S)).ToArray();
            return to.Length > 0 && to.All(t => t != null) ? to : goc.ToArray();
        }

        public readonly J[] Moc;
        public int So { get; private set; }
        public bool Xong => So == Moc.Length;
        public J To => Moc[So];

        public SoVanKho()
        {
            var d = ND.G["ch3"];
            Moc = d["RULES_1956"].Concat(d["RULES_1961_1973"]).ToArray();
        }

        public bool Ghep(J nam, J noi)
        {
            if (Xong || nam == null || noi == null || nam["year"].I != To["year"].I ||
                noi["island"].S != To["island"].S || noi["province"].S != To["province"].S)
                return false;
            So++;
            return true;
        }
    }
}
