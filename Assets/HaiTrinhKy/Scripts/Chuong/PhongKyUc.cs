using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Hoạt động diễn ra trong Phòng Lưu trữ: đi bộ góc sau lưng, lại gần vật có viền sáng rồi bấm Space, hoặc nhấp chuột vào nó.</summary>
    public abstract class TrongPhong : HoatDong
    {
        protected static readonly Vector3 ChoSo = new(-.62f, 0, .45f), ChoGoi = new(.2f, 0, .45f);
        public override San San => San.Phong; public override string Khi => "phong"; protected PhongLuuTru P => sk.phong; protected J D => ND.G["loiChoi"];
        /// <summary>Một vật có việc: vat là tên món đồ trong phòng, u là chỗ đứng cạnh nó (tọa độ Unity)</summary>
        protected void Cho(string id, string nhan, string vat, Vector3 u, System.Action lam) => sk.XepDiem(new[] { new Diem { id = id, nhan = nhan, cho = Web.T3(u), r = .36f, cao = 1.12f, chinh = true, gan = true, lam = lam, vien = VienSang.Vat(P.Do(vat)) } });
        /// <summary>Máy tính bảng chiếu Đại diện phản biện ra giữa phòng, xong thì làm tiếp</summary>
        protected void NhinDoiThu(System.Action xong) { sk.DonTam(); g.Phim(k => MayChieu.Hien(sk, k), xong); }
        protected void NhinBan() { sk.DonTam(); P.CanVat(new(-.1f, 1.95f, -.35f), new(-.1f, .72f, 1.1f), 44); P.HienNguoi(false); }
        /// <summary>Thứ tự xáo của n lựa chọn, mỗi lượt chơi một khác; chọn sai không xáo lại</summary>
        protected static List<int> Tron(int n) => Tron(n, Random.Range(0, 100000));
        protected static List<int> Tron(int n, int hat) { var r = new System.Random(hat); return Enumerable.Range(0, n).OrderBy(_ => r.Next()).ToList(); }
        public override void Roi() => P.HienDoiThu(false, true); public override string PhimNho => P.Kieu == PhongLuuTru.Nhin.DiBo ? "phong" : P.Kieu == PhongLuuTru.Nhin.SoiDen ? "soiDen" : null;
    }

    /// <summary>Mở đầu 1: mất điện, cầm đèn pin rọi ba tủ kính để tìm ba con số (góc nhìn thứ nhất)</summary>
    public class SoiPhong : TrongPhong
    {
        readonly HashSet<int> thay = new(); VisualElement vong; Label dem, chuTu; int tuDang; float dung; int tro = -1; bool het, dangHien;
        public override string Khi => "phong"; public override bool MoBangPhim => true; public override bool DungGoiY => het || vong == null; float chopKe = 7, chopLuc = -9; bool sam; J Tu(int i) => Nhom("intro", "VITRINES")[i]; static float Giu => Nhom("intro", "REVEAL_MS").F / 1000 * 1.4f;
        /// <summary>Sét đánh, đèn tắt từng ngọn, tìm được đèn pin; ba đốm sáng rời cuốn Sổ chui vào ba tủ kính, nên mới phải soi từng tủ. Câu "mất điện à" nói ngay trong bóng tối nên không nhắc lại.</summary>
        public override void Vao() => g.Phim(k => new MatDien(sk).TatRoiBaDom(k, ND.CacCau(Nhom("narration", "SCENE_ENTRY")["intro"])), BatDauSoi);
        void BatDauSoi()
        {
            Lop.Clear(); Hen(.5f, () => Noi(ND.LoiVao(def, false)));
            vong = U.O(Lop, "soi-vong"); vong.pickingMode = PickingMode.Ignore; vong.generateVisualContent += c => { float a = Mathf.Clamp01(dung / Giu); if (a <= 0) return; var p = c.painter2D; p.lineWidth = 6; p.strokeColor = Web.Mau("#ffd98a"); p.BeginPath(); p.Arc(vong.contentRect.center, vong.contentRect.width / 2 - 4, -90, -90 + 360 * a); p.Stroke(); };
            dem = U.L(Lop, "tu-dem lora", ""); dem.pickingMode = PickingMode.Ignore; Dem();
        }
        void Dem() => dem.text = $"Đã tìm {thay.Count}/3 con số"; public override string KhoaBuoc => $"soi{thay.Count}";
        public override void Khung(float dt)
        {
            if (het || dangHien) return; int k = P.DangSoi; if (k >= 0 && thay.Contains(k)) k = -1; if (k != tro) { tro = k; dung = 0; } if (k >= 0 && (dung += dt) > Giu) Lo(k);
        }
        public override void Ve(float dt)
        {
            if (vong == null) return;
            // Bão vẫn còn ngoài cửa sổ: lâu lâu một tia chớp hắt vào phòng
            if ((chopKe -= dt) < 0) { chopKe = Random.Range(8f, 15f); chopLuc = Time.time; sam = true; } float ch = Mathf.Clamp01(1 - (Time.time - chopLuc) / .55f); if (sam && Time.time > chopLuc + .7f) { sam = false; Sfx("thunder", .3f); } sk.PhaPhong("phong", "phongToi", 1, .45f * ch * ch);
            if (Lop.childCount == 0) return; for (int i = 0; i < 3; i++) P.so[i].tu = i == tro && !g.Thoai.Dang ? Mathf.Clamp01(dung / Giu) : 0;
            U.Hien(vong, tro >= 0 && !g.Thoai.Dang); if (tro >= 0) { Dat(vong, P.so[tro].transform.position); vong.MarkDirtyRepaint(); } if (chuTu != null) Dat(chuTu, P.so[tuDang].transform.position - Vector3.up * .34f);
            void Dat(VisualElement e, Vector3 w) { var p = sk.LenPanel(w); e.style.left = p.x; e.style.top = p.y; }
        }
        void Lo(int k)
        {
            if (dangHien || !thay.Add(k)) return; dangHien = true; P.so[k].Mo(); DomTu.Tan(P, k); Hen(1.9f, () => P.ThapTu(k)); dung = 0; tro = -1; Sfx("ok"); Sfx("rise", .55f); Dem(); Hen(.7f, () => ChuThich(k)); Hen(3.6f, () => { dangHien = false; Ke(k); });
        }
        /// <summary>Tên hiện vật ngay dưới tủ kính vừa soi, đứng yên tới khi kể xong</summary>
        void ChuThich(int k) { BoChuThich(); tuDang = k; chuTu = U.L(Lop, "tu-chu serif", Tu(k)["caption"].S); chuTu.pickingMode = PickingMode.Ignore; U.Vao(chuTu, "truoc"); }
        void BoChuThich() { chuTu?.RemoveFromHierarchy(); chuTu = null; }
        /// <summary>Lời kể đợi con số bừng lên xong mới bắt đầu</summary>
        void Ke(int k)
        {
            var loi = ND.CacCau(Nhom("narration", "BEATS")["flashlightFound"][Tu(k)["id"].S]); if (thay.Count < 3) { Noi(loi, BoChuThich); return; }
            het = true; loi.AddRange(ND.Nhip("flashlightDone")); Noi(loi, () => { vong = null; BoChuThich(); Lop.Clear(); g.Phim(new MatDien(sk).SoVaoLaBan, () => Xong()); });
        }
        public override bool GiupDuoc => true; public override void Giup() { if (vong == null || thay.Count == 3) return; nhoGiup = true; Lo(Enumerable.Range(0, 3).First(i => !thay.Contains(i))); }
        public void Bot() { if (vong != null && thay.Count < 3) Lo(Enumerable.Range(0, 3).First(i => !thay.Contains(i))); }
    }

    /// <summary>Nhịp 1: Sổ sáng lên, Diễn đàn đưa luận điệu, người chơi chọn loại chứng cứ phải đi tìm</summary>
    public partial class ThachThuc : TrongPhong
    {
        int buoc; readonly List<VisualElement> o = new(); List<J> chon; VisualElement b; bool dung;
        public override bool DungGoiY => dung;
        public override bool AnHud => buoc is 2 or 3 or 4;
        public override void Vao() => g.Phim(k => new MatDien(sk).CoDien(k, ND.Nhip("thachThucVao")), () => g.HoaCanh(() => { P.DiBo(); P.NhayMay(); buoc = 1; Cho("so", D["so"].S, "SoHaiTrinh", ChoSo, MoSo); }, () => { }, .9f)); // máy quay đang ở bên kia bàn: hòa cảnh, đừng quét ngang nửa vòng
        void MoSo()
        {
            if (buoc != 1) return; buoc = 2; Sfx("paper"); SoSang.Don(P); NhinBan(); b = Ban("ban-so"); var t = U.O(b, "to-lon to-nam"); U.Vao(t, "duoi"); U.L(t, "tua lora giua-chu", D["nam"].S); int i = 0;
            foreach (var v in ND.G["ch4Forum"]["FORUM_ROUNDS"]) { bool nay = i++ == 0; var h = U.O(t, "nam-dong" + (nay ? " nam-nay" : "")); U.L(h, "nam-so lora", $"{i}"); U.L(h, "gian-ra lora", nay ? "“" + v["claim"].S + "”" : D["khoa"].S); U.L(h, "b", nay ? "0/3" : "?"); }
            U.Nut(t, "nut giua-nut", D["goi"].S, Nghe);
        }
        void Nghe() { if (buoc != 2) return; buoc = 3; Lop.Clear(); NhinDoiThu(() => Noi("thachThucNghe", Hoi)); }
        void Hoi()
        {
            var d = D["thachThuc"]; buoc = 4; Buoc = d["hoi"].S;
            Lop.Clear();
            b = U.O(Lop, "bang bang-duoi thu-thach");
            U.Vao(b, "duoi");
            U.L(b, "tua lora", Buoc);
            var hang = U.O(b, "hang chia");
            chon = Tron(d["chon"].Count).Select(i => d["chon"][i]).ToList();
            foreach (var c in chon)
            {
                var e = U.O(hang, "the-dap");
                U.L(e, "ma-dap lora", ((char)('A' + o.Count)).ToString());
                var cot = U.O(e, "cot-dap");
                U.L(cot, "the-dap-nhan lora", c["nhan"].S);
                U.L(cot, "the-dap-chu", c["chu"].S);
                e.RegisterCallback<ClickEvent>(_ => Chon(c, e));
                o.Add(e);
            }
        }
        void Chon(J c, VisualElement e)
        {
            if (dung || !e.enabledSelf) return; if (!c["dung"].B) { Sai("thachThuc:" + c["id"].S); Sfx("bad"); e.SetEnabled(false); U.Rung(e); BaoSai(b, c["vi"].S); return; }
            dung = true; Sfx("card"); BaoSai(b, null);
            b.Clear();
            U.L(b, "da-dap lora", "✓  " + c["nhan"].S);
            var row = U.O(b, "hang");
            U.L(row, "cot-dap", c["vi"].S);
            U.Nut(row, "nut", D["thachThuc"]["nut"].S, Ve1836);
        }
        void Ve1836() { if (buoc != 4) return; buoc = 5; Lop.Clear(); var loi = ND.Nhip("thachThucXong"); Noi(loi.Where(c => c.nguoi != "narrator"), () => g.VaoKyUc(loi.Where(c => c.nguoi == "narrator").ToList(), () => Xong())); }
        public override void DoiGoiY(int muc) { for (int i = 0; i < o.Count; i++) o[i].EnableInClassList("ghep-sang", muc == 2 && chon[i]["dung"].B); }
        public void Bot() { if (buoc == 1) MoSo(); else if (buoc == 2) Nghe(); else if (buoc == 4) { if (dung) Ve1836(); else { int i = chon.FindIndex(c => c["dung"].B); Chon(chon[i], o[i]); } } }
    }

    /// <summary>Nhịp 3: ghép ai, làm gì, khi nào, sách nào chép thành ba chứng cứ</summary>
    public class GhepChungCu : TrongPhong
    {
        LapLuan l; VisualElement bang, khay, duoi, trang, nhanTrang; Button nutGoiY; readonly VisualElement[,] o = new VisualElement[LapLuan.Hang, LapLuan.Cot]; readonly int[,] buocGoi = new int[LapLuan.Hang, LapLuan.Cot]; readonly List<(int m, VisualElement e)> the = new(); int hang = -1, cot = -1, dangMo, hat; bool mo; J d; List<int> thuTab;
        public override bool DungGoiY => !mo || l.Xong; public override bool TuKyUc => true;
        public override void Vao() { d = D["lapLuan"]; l = new LapLuan(d); hat = Random.Range(0, 100000);
            // Mỗi lượt một khác: chỉ ghi sẵn một ô ở dòng đầu, và trang sổ mở sẵn không phải trang của dòng đó
            int bo = Tron(LapLuan.Hang, hat)[0]; l.Neo(0, 1, bo); thuTab = Tron(LapLuan.Hang, hat + 1); if (thuTab[0] == bo) { thuTab.RemoveAt(0); thuTab.Add(bo); }
            Noi("lapLuanVao", () => Cho("so", D["so"].S, "SoHaiTrinh", ChoSo, Mo)); }
        void Mo()
        {
            if (mo) return; mo = true; Buoc = d["buoc"].S; Sfx("paper"); NhinBan(); var hai = U.O(Ban("ban-lap"), "lap-hai"); U.Vao(hai, "duoi"); var t = U.O(hai, "to-lon to-lap"); U.L(t, "lap-huong giua-chu", d["huong"].S); bang = U.O(t, "lap-bang"); var dau = U.O(bang, "lap-hang"); U.O(dau, "lap-so"); for (int c = 0; c < LapLuan.Cot; c++) U.L(dau, "lap-cot lora", d["cot"][c].S);
            for (int h = 0; h < LapLuan.Hang; h++) { var r = U.O(bang, "lap-hang"); U.L(r, "lap-so lora", $"{h + 1}"); for (int c = 0; c < LapLuan.Cot; c++) { int hh = h, cc = c; var e = o[h, c] = U.O(r, "lap-o"); U.L(e, "lap-chu", "?"); e.RegisterCallback<ClickEvent>(_ => BamO(hh, cc)); } }
            khay = U.O(t, "lap-khay"); duoi = U.O(t, "lap-duoi");
            // Trang sổ bên phải: đọc lại ba thẻ đã mở, câu trả lời nằm sẵn trong đó
            var ghi = U.O(hai, "to-lon lap-ghi"); U.L(ghi, "lap-ghi-tua lora", d["ghi"]["tua"].S); nhanTrang = U.O(ghi, "lap-nhan-hang"); trang = U.O(ghi, "lap-trang"); nutGoiY = U.Nut(ghi, "nut nut-goi", d["ghi"]["goi"].S, GoiO); LatTrang(thuTab[0]); Chon(0, 0);
        }
        /// <summary>Lật tới thẻ của bộ b; cot >= 0 thì tô câu trả lời của cột đó</summary>
        void LatTrang(int b, int cotTo = -1)
        {
            dangMo = b; var bo = d["bo"][b]; var c = ND.G["cards"]["CARDS"].First(x => x["id"].I == bo["trang"].I); nhanTrang.Clear(); foreach (int i in thuTab) { int k = i; U.L(nhanTrang, "lap-nhan b" + (i == b ? " lap-nhan-mo" : ""), d["bo"][i]["nhan"].S).RegisterCallback<ClickEvent>(_ => { Sfx("paper", .5f); LatTrang(k); }); }
            string To(string s) { string cau = cotTo < 0 ? "" : bo["cau"][cotTo].S; return cau != "" && s.Contains(cau) ? s.Replace(cau, $"<mark=#ffcf4a99>{cau}</mark>") : s; }
            trang.Clear(); U.L(trang, "lap-the-tua lora", c["title"].S); U.L(trang, "nho son b", To(c["years"].S)); U.L(trang, "lap-the-chu", To(c["text"].S)); U.L(trang, "lap-the-nguon", "Nguồn: " + To(c["source"].S)); U.Vao(trang, "truoc");
        }
        /// <summary>Gợi ý cho ô đang chọn: lật đúng trang và tô câu, rồi bớt còn hai mẩu, rồi đặt giúp</summary>
        void GoiO()
        {
            if (l.Xong) return; if (hang < 0 || cot < 0 || l.Khoa(hang, cot) || l.O(hang, cot) == l.DungCho(hang, cot)) { int i = Enumerable.Range(0, 12).Select(k => (k, h: k / 4, c: k % 4)).Where(x => !l.Khoa(x.h, x.c) && l.O(x.h, x.c) != l.DungCho(x.h, x.c)).Select(x => x.k).DefaultIfEmpty(-1).First(); if (i < 0) return; Chon(i / 4, i % 4); }
            int muc = ++buocGoi[hang, cot]; td.GoiY(id, Mathf.Min(muc, 3)); if (muc >= 3) { nhoGiup = true; Dat(l.DungCho(hang, cot)); return; } Sfx("paper", .7f); LatTrang(l.Gan()[hang], cot); Chon(hang, cot);
        }
        void BamO(int h, int c) { if (l.Xong) return; if (l.Khoa(h, c)) { LatTrang(l.Gan()[h], c); return; } Sfx("click"); if (h == hang && c == cot && l.O(h, c) >= 0) l.Go(h, c); Chon(h, c); }
        void Chon(int h, int c)
        {
            if (c >= 0 && l.Khoa(h, c)) for (int k = 0; k < 12; k++) if (!l.Khoa(k / 4, k % 4)) { h = k / 4; c = k % 4; break; }
            hang = h; cot = c; khay.Clear(); the.Clear(); if (!l.Xong && c >= 0) { int dung = l.DungCho(h, c); bool it = buocGoi[h, c] >= 2; int moi = it ? Tron(l.mau.Count, hat + 7 + c).First(i => l.mau[i].cot == c && i != dung) : -1; foreach (int m in Tron(l.mau.Count, hat + 7 + c).Where(i => l.mau[i].cot == c && (!it || i == dung || i == moi))) { var e = U.O(khay, "ghep-the lap-the"); U.L(e, "", l.mau[m].chu); e.EnableInClassList("lap-da-dung", l.DaDat(m)); e.RegisterCallback<ClickEvent>(_ => Dat(m)); the.Add((m, e)); } nutGoiY.text = d["ghi"][buocGoi[h, c] switch { 0 => "goi", 1 => "goi2", _ => "goi3" }].S; } VeBang();
        }
        void VeBang() { for (int h = 0; h < LapLuan.Hang; h++) for (int c = 0; c < LapLuan.Cot; c++) { int m = l.O(h, c); var e = o[h, c]; e.Q<Label>().text = m < 0 ? "?" : l.mau[m].chu; e.EnableInClassList("ghep-cho", h == hang && c == cot && !l.Xong); e.EnableInClassList("lap-co", m >= 0); e.EnableInClassList("lap-khoa", l.Khoa(h, c) && !l.Xong); e.EnableInClassList("lap-lech", l.LanSai >= 2 && !l.Xong && l.Lech(h, c)); e.EnableInClassList("ghep-xong", l.Xong); } }
        void Dat(int m)
        {
            if (l.Xong || hang < 0) return; Sfx("card", .6f); l.Dat(hang, m); BaoSai(duoi, null); if (l.Du) { Chon(hang, cot); Kiem(); return; }
            // Sang ô trống kế tiếp: hết hàng thì xuống hàng dưới
            for (int k = 1; k <= 12; k++) { int i = (hang * 4 + cot + k) % 12; if (l.O(i / 4, i % 4) < 0) { Chon(i / 4, i % 4); return; } }
        }
        void Kiem()
        {
            if (!l.Kiem()) { for (int k = 0; k < 12; k++) if (l.Lech(k / 4, k % 4)) { hang = k / 4; cot = k % 4; break; } Sfx("bad"); Sai("lapLuan:" + l.SoHangDung); BaoSai(duoi, l.CoNhieu ? d["saiNhieu"].S : l.LanSai >= 2 ? string.Format(d["dem"].S, l.SoHangDung) + " " + d["lech"].S : d["sai"].S); Chon(hang, cot); return; }
            Sfx("stamp"); BaoSai(duoi, null); Chon(hang, -1); U.Hien(khay, false); U.Hien(nutGoiY, false); for (int h = 0; h < LapLuan.Hang; h++) { var k = U.O(duoi, "hang lap-ket"); U.L(k, "xanh b", "✓"); U.L(k, "gian-ra", d["bo"][l.BoCua(h)]["ket"].S); } U.Vao(U.L(duoi, "trien lap-trien b", d["trien"].S), "truoc-to"); U.L(duoi, "lora giua-chu", d["dung"].S); U.Nut(duoi, "nut giua-nut", d["nut"].S, Cat);
        }
        bool cat; void Cat() { if (cat) return; cat = true; Lop.Clear(); P.DiBo(); Noi("lapLuanXong", () => Xong()); }
        public override void DoiGoiY(int muc) { foreach (var (m, e) in the) e.EnableInClassList("ghep-sang", muc == 2 && l.mau[m].bo >= 0 && !l.DaDat(m)); }
        public override bool GiupDuoc => mo && !l.Xong; public override void Giup() { nhoGiup = true; l.XepMotHang(); if (l.SoHangDung == 3) Kiem(); else Chon(hang, cot); }
        public void Bot() { if (!mo) { if (sk.CacDiem.Count > 0) Mo(); } else if (l.Xong) Cat(); else { l.XepMotHang(); if (l.Du) Kiem(); else Chon(hang, cot); } }
    }

    /// <summary>Nhịp 4: đối mặt Đại diện phản biện, gọi tên thủ đoạn rồi đưa chứng cứ</summary>
    public class TraDon : TrongPhong
    {
        PhanDon t; J d; VisualElement b, ruot; bool mo, cho; readonly List<VisualElement> nut = new(); List<int> thuTu;
        public override bool DungGoiY => !mo || t.pha is PhanDon.Pha.Dap or PhanDon.Pha.Het; public override string KhoaBuoc => t == null ? "" : $"{t.Vong}{t.pha}"; VisualElement NutCua(int i) => nut[thuTu.IndexOf(i)];
        public override void Vao() { d = D["phanDon"]; t = new PhanDon(d["vong"]); Cho("goi", D["goi"].S, "MayTinhBang", ChoGoi, () => { if (mo) return; mo = true; NhinDoiThu(() => Noi("phanDonVao", Vong)); }); }
        void Vong() { Lop.Clear(); Noi(new Cau("phanBien", t.LanSai > 0 || t.Vong == 0 ? "calm" : "flustered", t.Nay["noi"].S), Ve); }
        void Ve()
        {
            bool buoc1 = t.pha == PhanDon.Pha.ThuDoan; b = Bang("bang-dap"); Buoc = d[buoc1 ? "buoc1" : "buoc2"].S; var h = U.O(b, "hang gian"); U.L(h, "b son", $"{t.Vong + 1}/{t.SoVong}"); var th = U.O(h, "the-tran"); ruot = U.Thanh(th, d["luc"].S, t.The).ruot; U.L(b, "luan-dieu lora", "“" + t.Nay["noi"].S + "”"); U.L(b, "b giua-chu", d[buoc1 ? "buoc1" : "buoc2"].S);
            var hg = U.O(b, "hang chia"); nut.Clear(); thuTu = Tron(t.Chon.Count); foreach (int i in thuTu) { var c = t.Chon[i]; var e = U.O(hg, "the-dap" + (buoc1 ? " the-thu-doan" : "")); if (!buoc1) U.L(e, "the-dap-nhan b", c["nhan"].S); U.L(e, buoc1 ? "lora giua-chu" : "the-dap-chu", c["chu"].S); e.RegisterCallback<ClickEvent>(_ => Chon(i, e)); nut.Add(e); }
        }
        void Chon(int i, VisualElement e)
        {
            if (cho || !e.enabledSelf || t.pha is PhanDon.Pha.Dap or PhanDon.Pha.Het) return; var c = t.Chon[i];
            if (!t.Tra(i)) { Sai($"phanDon:{t.Vong}:{c["id"].S}"); Sfx("bad"); e.SetEnabled(false); U.Rung(e); ruot.style.width = Length.Percent(t.The * 100); BaoSai(b, c["vi"].S); return; }
            ruot.style.width = Length.Percent(t.The * 100); BaoSai(b, null); cho = true; if (t.pha == PhanDon.Pha.ChungCu) { Sfx("ok"); foreach (var x in nut) U.Hien(x, x == e); Hen(.5f, () => { cho = false; Ve(); }); return; }
            Sfx("stamp"); sk.may.Rung(.03f, .35f); foreach (var x in nut) U.Hien(x, x == e); U.Vao(U.L(e, "trien trien-bac b", d["trung"].S), "truoc-to"); Hen(.9f, () => { cho = false; Lop.Clear(); Noi(new Cau("intern", "proud", t.Nay["dap"].S), Tiep); });
        }
        void Tiep() { t.Tiep(); if (t.pha != PhanDon.Pha.Het) { Vong(); return; } Noi("phanDonXong", () => { P.HienDoiThu(false); P.DiBo(); Hen(1, () => Xong()); }); }
        public override void DoiGoiY(int muc) { if (mo && !cho && t.pha < PhanDon.Pha.Dap) for (int i = 0; i < nut.Count; i++) nut[i].EnableInClassList("ghep-sang", muc == 2 && t.Chon[thuTu[i]]["dung"].B); }
        public override bool GiupDuoc => mo && !cho && nut.Count > 0 && t.pha < PhanDon.Pha.Dap; public override void Giup() { nhoGiup = true; int i = t.CauDung; Chon(i, NutCua(i)); }
        public void Bot() { if (!mo) { sk.CacDiem[0].lam(); return; } if (GiupDuoc && Lop.childCount > 0) { int i = t.CauDung; Chon(i, NutCua(i)); } }
    }
}
