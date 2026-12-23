using System;

namespace HTK
{
    /// <summary>Luật phản đòn: mỗi vòng gọi tên thủ đoạn, rồi đưa chứng cứ. Thế trận nghiêng qua lại nhưng không có thua; sai thì chọn lại.</summary>
    public class PhanDon
    {
        public enum Pha { ThuDoan, ChungCu, Dap, Het }
        readonly J vong; public int Vong { get; private set; } public Pha pha { get; private set; } public int LanSai { get; private set; } bool saiBuocNay;
        /// <summary>0 = đối phương áp đảo, 1 = mình thắng thế</summary>
        public float The { get; private set; } = .4f;
        public PhanDon(J vong) => this.vong = vong;
        public int SoVong => vong.Count; public J Nay => vong[Vong]; public J Chon => pha == Pha.ThuDoan ? Nay["thuDoan"] : Nay["chungCu"];
        public bool Tra(int i)
        {
            if (pha is Pha.Dap or Pha.Het) return false;
            if (!Chon[i]["dung"].B) { LanSai++; saiBuocNay = true; The = Math.Max(.1f, The - .1f); return false; }
            The = Math.Min(1, The + (saiBuocNay ? .06f : .1f)); saiBuocNay = false; pha = pha == Pha.ThuDoan ? Pha.ChungCu : Pha.Dap; return true;
        }
        public void Tiep() { if (pha != Pha.Dap) return; if (Vong + 1 < SoVong) { Vong++; pha = Pha.ThuDoan; } else { pha = Pha.Het; The = 1; } }
        public int CauDung { get { for (int i = 0; i < Chon.Count; i++) if (Chon[i]["dung"].B) return i; return -1; } }
    }
}
