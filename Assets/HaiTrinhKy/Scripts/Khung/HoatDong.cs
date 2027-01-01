using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>
    /// Một hoạt động trong chương. Lớp con dựng bảng của mình trong Vao(), báo kết quả bằng Sai() và Xong().
    /// Thêm hoạt động: viết lớp con trong Scripts/Chuong rồi thêm một dòng ở Game.TaoHoatDong.
    /// </summary>
    public abstract class HoatDong
    {
        public Game g; public J def; public string id => def["id"].S;
        protected SanKhau sk => g.sanKhau; protected TienDo td => g.td; protected VisualElement Lop => g.LopViec;
        /// <summary>Hải âu đã làm giúp: không có điểm thưởng làm đúng lần đầu</summary>
        protected bool nhoGiup;
        /// <summary>Lời nhắc ở băng giấy trên cùng; null thì lấy trong noi-dung.json</summary>
        public string Buoc { get; protected set; }
        /// <summary>Danh sách việc ở cảnh cận (nhãn, đã xong)</summary>
        public List<(string nhan, bool xong)> Viec { get; protected set; }

        public virtual San San => def["stage"].S == "desk" ? San.Ban : San.SaBan;
        public virtual string Khi => ND.ManCua(id);
        /// <summary>Trời trên sa bàn lúc bay tới hoạt động này, phải khớp với cảnh sắp vào: từ trời nào sang trời nào (CacKhi) và câu kể lúc trời đổi. null: theo trời chung của màn</summary>
        public virtual (string tu, string toi, string chu)? TroiSaBan => null;
        public bool CanCanh => San is San.TramBao or San.DungBia or San.DaoXanh;
        /// <summary>Tự mở đầu bằng một đoạn phim nối tiếp cảnh đang có trong phòng, nên không che màn hình lúc vào</summary>
        public virtual bool MoBangPhim => false;
        public abstract void Vao();
        /// <summary>Ngắm cảnh bao nhiêu giây rồi nhân vật mới nói câu dẫn; 0 là theo kiểu chuyển cảnh</summary>
        public virtual float LucNoi => 0;
        public virtual void Khung(float dt) { }
        /// <summary>Chạy cả khi nhân vật đang nói hay sổ đang mở (vẽ lại cảnh)</summary>
        public virtual void Ve(float dt) { }
        public virtual void Roi() { }
        public virtual bool GiupDuoc => false;
        /// <summary>Bước đang làm, để đếm số lần sai và số lần xem gợi ý riêng cho từng bước. Mặc định: mỗi lời nhắc là một bước.</summary>
        public virtual string KhoaBuoc => Buoc ?? "";
        public virtual void Giup() { }
        public virtual J GoiY => def["hints"];
        /// <summary>Đồng hồ gợi ý tạm dừng (đang xem cảnh, đã xong việc)</summary>
        public virtual bool DungGoiY => false;
        /// <summary>Cấp gợi ý vừa đổi: 2 thì chỉ thẳng vào vật</summary>
        public virtual void DoiGoiY(int muc) { }
        /// <summary>Phím Cách khi không có ai nói</summary>
        public virtual void PhimCach() { }
        public virtual bool AnHud => false;
        /// <summary>Thu băng nhiệm vụ thành một dòng nhỏ, nhường chỗ cho cảnh</summary>
        public virtual bool HudGon => false;

        /// <summary>Đang trên biển: băng trên cùng chỉ còn một dòng việc và nút sổ, phần còn lại nhường cho cảnh</summary>
        public virtual bool HudBien => false;
        /// <summary>Có bảng mở đè lên cảnh sống: làm mờ cảnh phía sau</summary>
        public virtual bool NenMo => false;

        /// <summary>Bước đang làm mang nhãn khác nhãn chung của hoạt động (khóa "mã:bước" trong "nhan"); null thì theo nhãn chung</summary>
        public virtual string NhanBuoc => null;
        /// <summary>Chú thích phím ở góc trái (khóa trong "phimNho" của loi-choi-moi.json); null thì không hiện</summary>
        public virtual string PhimNho => ND.G["phimNho"].Has(id) ? id : CanCanh ? "canCanh" : null;

        public void Sai(string loi) => td.Sai(id, loi);
        protected void Xong(float chinhXac = 0) => g.XongViec(this, chinhXac, nhoGiup);
        protected void Noi(IEnumerable<Cau> c, Action xong = null) => g.Thoai.Noi(c, xong);
        /// <summary>Nói một nhịp trong noi-dung.json (narration.BEATS)</summary>
        protected void Noi(string nhip, Action xong = null) => g.Thoai.Noi(ND.Nhip(nhip), xong);
        protected void Noi(Cau c, Action xong = null) => g.Thoai.Noi(c, xong);
        protected void Sfx(string s, float to = 1) => g.am.Sfx(s, to);
        /// <summary>Chạy sau một lúc; đổi hoạt động thì thôi</summary>
        protected void Hen(float giay, Action a) => g.Hen(giay, () => { if (g.Hd == this) a(); });
        protected static J Chu => ND.Chu;
        protected string Loi => def["fail"].S;

        /// <summary>Bảng giấy ở đáy màn hình, hoặc neo cạnh phải trong cảnh cận. Tự ẩn khi nhân vật đang nói.</summary>
        protected VisualElement Bang(string lop = "", bool phai = false)
        {
            Lop.Clear(); var b = U.O(Lop, ("bang " + (phai ? "bang-phai " : "bang-duoi ") + lop).Trim()); U.Vao(b, phai ? "ngang" : "duoi"); DauDe(b); return b;
        }
        void DauDe(VisualElement b)
        {
            var m = ND.Man(ND.ManCua(id)); U.L(b, "dau-de lora", $"{m["years"].S} · {def["title"].S}");
            if (!ND.DanThoai(id) && ND.LoiDan(def) is { } c) U.L(b, "serif loi-dan", c.chu);
        }
        /// <summary>Bàn làm việc: nội dung xếp giữa màn hình trên tranh nền của màn</summary>
        protected VisualElement Ban(string lop = "") { Lop.Clear(); var b = U.O(Lop, ("ban " + lop).Trim()); b.pickingMode = PickingMode.Ignore; return b; }
        /// <summary>Bảng ghép mở ra như trải giấy ngay trên cảnh, thẻ trong khay lần lượt bay lên</summary>
        protected void BangMo(VisualElement o)
        {
            Sfx("paper"); if (o.Q(className: "ghep-ban") is { } to) { to.AddToClassList("trai-ra"); U.Vao(to, "cuon-lai"); } int n = 0; foreach (var e in o.Query(className: "ghep-cot").ToList()) U.Vao(e, "duoi", 90 * n++); foreach (var e in o.Query(className: "ghep-the").ToList()) U.Vao(e, "bay-len", 260 + 110 * n++);
        }
        /// <summary>Bảng thu lại, trả cảnh về cho người xem</summary>
        protected void BangDong(Action sau) { Sfx("paper", .7f); foreach (var e in Lop.Children()) { e.AddToClassList("dong"); e.AddToClassList("cat-bang"); } Hen(.45f, () => { Lop.Clear(); sau(); }); }
        /// <summary>Báo sai kèm chân dung nhân vật dẫn chuyện đang lo; thay câu báo cũ trong cùng bảng</summary>
        public void BaoSai(VisualElement cha, string chu, bool mat = true)
        {
            cha.Q("bao-sai")?.RemoveFromHierarchy(); if (string.IsNullOrEmpty(chu)) return; var h = U.O(cha, "bao-sai"); h.name = "bao-sai"; var lo = ND.NguoiLo(id);
            if (mat && !string.IsNullOrEmpty(lo)) U.Anh(h, "mat-nho", g.AnhMat(lo, "worried")); U.L(h, "bao-sai-chu", "✗ " + chu); U.Rung(h);
        }
        protected static J Nhom(string a, string b) => ND.G[a][b];
        protected static bool Co(IEnumerable<J> l, string id) => l.Any(x => x.S == id);
    }
}
