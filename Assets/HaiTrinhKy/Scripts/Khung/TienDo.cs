using System;
using System.Collections.Generic;
using System.Linq;

namespace HTK
{
    /// <summary>
    /// Tiến độ một lượt chơi và luật tính điểm, thẻ, huy hiệu. Không đụng tới cảnh hay giao diện nên test được.
    /// Lưu bằng JsonUtility: chỉ thêm trường, đừng đổi tên trường đang có.
    /// </summary>
    [Serializable]
    public class TienDo
    {
        [Serializable] public class Dem { public string id; public int n; }
        [Serializable] public class Luc { public string id; public double giay; }
        public int exp; public string man = "intro", avatar = "a";
        public bool thuTha;
        public List<string> xong = new(), nhoHaiAu = new(), manXong = new(), huyHieu = new(), soKhoa = new(), daDocNhatKy = new(), giayLot = new();
        public List<int> the = new(); public List<Dem> sai = new(), goiY = new(); public bool daSuaGiay;
        /// <summary>Số giây đã ngồi làm từng hoạt động, cộng dồn qua mọi lần chơi; và tổng số giây đã chơi của người này</summary>
        public List<Luc> daLam = new(); public double phienGiay;
        [NonSerialized] public string dangLam; [NonSerialized] public bool thucNghiem;

        /// <summary>Có phần thưởng: EXP vừa cộng, số thẻ vừa mở (0 = không phải thẻ)</summary>
        public event Action<int, int> Thuong;
        /// <summary>Ghi nhật ký: tên sự kiện, hoạt động, phần chi tiết (JSON)</summary>
        public Action<string, string, string> Ghi = (_, _, _) => { };

        static J Diem => ND.G["progression"]["EXP"];
        static int Lay(List<Dem> l, string id) => l.Find(x => x.id == id)?.n ?? 0;
        static int Tang(List<Dem> l, string id) { var d = l.Find(x => x.id == id); if (d == null) l.Add(d = new Dem { id = id }); return ++d.n; }
        public int SoLanSai(string id) => Lay(sai, id);
        public int SoGoiY(string id) => Lay(goiY, id);
        /// <summary>Sai hoặc xem gợi ý bấy nhiêu lần ở cùng một bước thì hải âu làm giúp được</summary>
        public const int LanDeGiup = 3;
        [NonSerialized] string cuaViec, cuaBuoc; [NonSerialized] int saiBuoc, goiYBuoc;
        void DemCua(string id) { if (cuaViec == id) return; cuaViec = id; cuaBuoc = null; saiBuoc = goiYBuoc = 0; }
        /// <summary>Đang ở bước nào của hoạt động; sang bước mới thì đếm lại từ đầu</summary>
        public void VaoBuoc(string id, string buoc) { DemCua(id); if (cuaBuoc == buoc) return; if (cuaBuoc != null) saiBuoc = goiYBuoc = 0; cuaBuoc = buoc; }
        public bool NhoDuoc(string id) => cuaViec == id && (saiBuoc >= LanDeGiup || goiYBuoc >= LanDeGiup);

        /// <summary>Những hoạt động được làm lúc này. Rỗng = màn đã xong.</summary>
        public static List<string> LamDuoc(J man, ICollection<string> xong)
        {
            foreach (var buoc in man["sequence"]) { var con = (buoc.LaDay ? buoc.Select(x => x.S) : new[] { buoc.S }).Where(x => !xong.Contains(x)).ToList(); if (con.Count > 0) return con; }
            return new();
        }
        public List<string> LamDuoc() => LamDuoc(ND.Man(man), xong);

        /// <summary>Người chơi vừa ngồi chơi thêm bấy nhiêu giây (PhienMay.GiayChoi)</summary>
        public void Troi(double giay) { phienGiay += giay; if (dangLam == null) return; var l = daLam.Find(x => x.id == dangLam); if (l == null) daLam.Add(l = new Luc { id = dangLam }); l.giay += giay; }
        public double DaLam(string id) => daLam.Find(x => x.id == id)?.giay ?? 0;
        /// <summary>Hết khung thời gian của buổi thực nghiệm. Chơi tự do thì không bao giờ hết.</summary>
        public bool HetGio(float phut) => thucNghiem && phut > 0 && phienGiay >= phut * 60;

        public bool BatDau(string id) { if (xong.Contains(id) || dangLam == id) return false; Ghi("activity_start", id, "{}"); dangLam = id; return true; }
        public void Sai(string id, string loi) { DemCua(id); saiBuoc++; int n = Tang(sai, id); Ghi("attempt_fail", id, $"{{\"errorType\":{J.Viet(loi)},\"attempt\":{n}}}"); }
        /// <summary>tuXin: người chơi tự hỏi, không phải hải âu tự nhắc</summary>
        public void GoiY(string id, int muc, bool tuXin = false) { Ghi("hint_shown", id, $"{{\"level\":{muc},\"asked\":{(tuXin ? "true" : "false")}}}"); DemCua(id); goiYBuoc++; Tang(goiY, id); }

        public void Xong(string id, float chinhXac = 0, bool nhoGiup = false)
        {
            if (xong.Contains(id)) return; var def = ND.HoatDong(id); int loi = SoLanSai(id); bool dau = loi == 0 && !nhoGiup;
            float k = def["measured"].B ? Math.Clamp(chinhXac, 0, 1) : 0;
            int them = def["kind"].S != "play" ? 0 : Diem["activity"].I + (dau ? Diem["firstTry"].I : 0) + (int)Math.Floor(k * Diem["accuracyMax"].I + .5f);
            long ms = (long)(DaLam(id) * 1000);
            if (nhoGiup) { Ghi("auto_resolved", id, $"{{\"fails\":{loi},\"hints\":{SoGoiY(id)}}}"); nhoHaiAu.Add(id); }
            Ghi("activity_end", id, $"{{\"durationMs\":{ms},\"exp\":{them},\"firstTry\":{(dau ? "true" : "false")},\"assisted\":{(nhoGiup ? "true" : "false")}}}");
            exp += them; xong.Add(id); dangLam = null; if (them > 0) Thuong?.Invoke(them, 0);
            foreach (var c in def["cards"]) MoThe(c.I); XongMan(ND.ManCua(id));
        }
        /// <summary>Trang tưởng niệm: xem hay bỏ qua đều được, không tính điểm</summary>
        public void XongTuyChon(string id, string muc, bool boQua)
        {
            if (xong.Contains(id)) return; Ghi("optional_opened", id, $"{{\"item\":{J.Viet(muc)},\"skipped\":{(boQua ? "true" : "false")}}}"); xong.Add(id); dangLam = null; XongMan(ND.ManCua(id));
        }
        public void MoThe(int id)
        {
            if (the.Contains(id)) return; Ghi("card_opened", dangLam, $"{{\"cardId\":{id},\"readMs\":0,\"source\":\"unlock\"}}");
            the.Add(id); the.Sort(); exp += Diem["card"].I; Thuong?.Invoke(Diem["card"].I, id);
        }
        public void DocThe(int id, float ms) { if (the.Contains(id)) Ghi("card_opened", dangLam, $"{{\"cardId\":{id},\"readMs\":{(int)ms},\"source\":\"notebook\"}}"); }
        /// <summary>Chơi thử: lượt mới đứng ngay trước một màn hay một hoạt động, coi như đã làm xong mọi việc trước đó. Id sai thì trả về null.</summary>
        public static TienDo NhayToi(string dich)
        {
            var t = new TienDo();
            foreach (var m in ND.CacMan)
            {
                t.man = m; if (m == dich) return t; t.daDocNhatKy.Add(m);
                for (var c = t.LamDuoc(); c.Count > 0; c = t.LamDuoc()) { if (c.Contains(dich)) { if (ND.HoatDong(dich)["truocNhatKy"].B) t.daDocNhatKy.Remove(m); return t; } if (ND.HoatDong(c[0])["kind"].S == "optional") t.XongTuyChon(c[0], "", true); else t.Xong(c[0]); }
            }
            return null;
        }
        void XongMan(string m)
        {
            var def = ND.Man(m); if (manXong.Contains(m) || LamDuoc(def, xong).Count > 0) return;
            foreach (var c in def["cards"]) MoThe(c.I); manXong.Add(m); foreach (var n in def["numbers"]) if (!soKhoa.Contains(n.S)) soKhoa.Add(n.S);
            if (def["badge"].S != "" && !huyHieu.Contains(def["badge"].S)) huyHieu.Add(def["badge"].S);
        }

        public static string Hang(int exp) => ND.G["progression"]["RANKS"].Where(r => exp >= r["min"].I).Select(r => r["rank"].S).FirstOrDefault() ?? "C";
        /// <summary>Danh hiệu cuối game theo việc làm tốt nhất (như bản web)</summary>
        public string DanhHieu()
        {
            var t = ND.G["outro"]["TITLES"]; bool Sach(string id) => xong.Contains(id) && SoLanSai(id) == 0;
            if (Sach("ch4.forum")) return t["forum"].S;
            if (Sach("ch3.conveyor") && Sach("ch3.records") && giayLot.Count == 0) return t["archive"].S;
            if (Sach("ch1.markers")) return t["markers"].S;
            if (Sach("ch2.storm")) return t["storm"].S; return t["default"].S;
        }
    }
}
