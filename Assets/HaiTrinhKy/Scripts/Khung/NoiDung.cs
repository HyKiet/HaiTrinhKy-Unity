using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HTK
{
    /// <summary>Một câu thoại: ai nói, vẻ mặt, chữ</summary>
    public readonly struct Cau
    {
        public readonly string nguoi, ve, chu;
        public Cau(string nguoi, string ve, string chu) { this.nguoi = nguoi; this.ve = string.IsNullOrEmpty(ve) ? "calm" : ve; this.chu = chu; }
        public Cau(J j) : this(j["speaker"].S, j["expr"].S, j["text"].S) { }
    }

    /// <summary>
    /// Nội dung đã duyệt của mọi chương (Data/Web/noi-dung.json, xuất từ bản web bằng Tools/xuat-noi-dung.mjs)
    /// và chữ kể chuyện nằm rải trong mã bản web (Data/chu-chuong.json).
    /// </summary>
    public static class ND
    {
        public static J G { get; private set; }
        public static J Chu { get; private set; }
        static readonly Dictionary<string, J> man = new(), hoatDong = new(), the = new(), nguoi = new(); static readonly Dictionary<string, string> manCua = new();
        public static List<string> CacMan { get; private set; } = new();

        /// <param name="de">Gộp đè lên nội dung web theo thứ tự: Data/loi-choi-moi.json (thiết kế lại), Data/sa-ban.json (sa bàn theo bản đồ thật)</param>
        public static void Nap(string noiDung, string chuChuong, params string[] de)
        {
            G = J.Doc(noiDung); foreach (var x in de) G = J.Gop(G, J.Doc(x)); Chu = J.Doc(chuChuong); man.Clear(); hoatDong.Clear(); the.Clear(); nguoi.Clear(); manCua.Clear(); CacMan.Clear();
            foreach (var m in G["scenes"]["SCENES"]) { var id = m["id"].S; man[id] = m; CacMan.Add(id); foreach (var h in m["activities"]) { hoatDong[h["id"].S] = h; manCua[h["id"].S] = id; } }
            foreach (var c in G["cards"]["CARDS"]) the[c["id"].S] = c;
            foreach (var c in G["characters"]["CHARACTERS"]) nguoi[c["id"].S] = c; nguoi["narrator"] = G["characters"]["NARRATOR"];
        }
        public static J Man(string id) => man[id];
        public static J HoatDong(string id) => id != null && hoatDong.TryGetValue(id, out var h) ? h : null;
        public static string ManCua(string hoatDong) => manCua[hoatDong];
        public static J The(int id) => the[id.ToString()];
        public static J Nguoi(string id) => nguoi.TryGetValue(id, out var n) ? n : nguoi["narrator"];
        public static string ManKe(string id) { int i = CacMan.IndexOf(id) + 1; return i < CacMan.Count ? CacMan[i] : null; }
        public static string TenManh(string man) => Man(man)["page"].Co ? "Chương " + Man(man)["page"].I : man == "intro" ? "Màn mở đầu" : "Màn kết";

        public static List<Cau> CacCau(J j) => j.LaDay ? j.Select(x => new Cau(x)).ToList() : j.Co ? new List<Cau> { new(j) } : new List<Cau>();
        public static List<Cau> Nhip(string ten) => CacCau(G["narration"]["BEATS"][ten]);
        /// <summary>Màn được dẫn bằng khung thoại (màn kết thì lời dẫn nằm ngay trong bảng)</summary>
        public static bool DanThoai(string hoatDong) => G["narration"]["NARRATED_SCENES"].Any(x => x.S == manCua[hoatDong]);
        public static string NguoiLo(string hoatDong) { var m = manCua[hoatDong]; return m == "intro" ? "intern" : m == "outro" ? null : G["dialogues"]["SCENE_GUIDE"][m].S; }
        public static Cau? LoiDan(J def)
        {
            if (def["line"].S.Trim() == "") return null; var id = def["id"].S; var o = G["dialogues"]["OPENING_SPEAKER"][id];
            return new Cau(o.Has("speaker") ? o["speaker"].S : G["dialogues"]["SCENE_GUIDE"][manCua[id]].S, o["expr"].S, def["line"].S);
        }
        /// <summary>Lời nói khi vào một hoạt động: lời vào màn (nếu là việc đầu tiên), lời dẫn, lời nối</summary>
        public static List<Cau> LoiVao(J def, bool dauMan)
        {
            var id = def["id"].S; var n = G["narration"]; var r = new List<Cau>();
            if (dauMan) r.AddRange(CacCau(n["SCENE_ENTRY"][manCua[id]])); r.AddRange(CacCau(n["BEFORE_OPENING"][id]));
            if (LoiDan(def) is { } c && !n["CAPTION_ONLY"].Any(x => x.S == id)) r.Add(c);
            r.AddRange(CacCau(n["AFTER_OPENING"][id])); return r;
        }

        /// <summary>Tên file giọng đọc của một câu. Phải khớp systems/voiceKey.ts của bản web.</summary>
        public static string KhoaGiong(Cau c, string avatar)
        {
            var s = $"{c.nguoi}|{c.ve}|{c.chu.Normalize(NormalizationForm.FormC).Trim()}";
            uint Bam(uint h) { foreach (var ch in s) { h ^= ch; h = unchecked(h * 0x01000193); } return h; }
            return Bam(0x811c9dc5).ToString("x8") + Bam(0x050c5d1f).ToString("x8") + (c.nguoi == "intern" ? "-" + avatar : "");
        }
    }
}
