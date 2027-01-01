using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>
    /// Điều phối cả game: màn hình vào game, trang nhật ký, từng hoạt động, trang cuối màn. Chạy trước các script khác để nội dung có sẵn.
    /// Các trang ở Game.Trang.cs, băng nhiệm vụ và hải âu ở Game.Hud.cs, cuốn sổ và cài đặt ở Game.So.cs.
    /// </summary>
    [DefaultExecutionOrder(-100), RequireComponent(typeof(UIDocument))]
    public partial class Game : MonoBehaviour
    {
        public TextAsset noiDung, chuChuong, loiChoi, banDo; public StyleSheet kieu; public SanKhau sanKhau; public GameAudio am;
        /// <summary>Ảnh trong UI/Web và đường dẫn của từng ảnh (không đuôi), do GameBuilder điền</summary>
        public Texture2D[] anh; public string[] anhTen;

        [NonSerialized] public TienDo td; public HoatDong Hd { get; private set; } public HopThoai Thoai { get; private set; }
        public VisualElement LopViec { get; private set; }
        VisualElement goc, lopSan, lopHud, lopThoai, lopTrang, lopPhim, lopSo, che; NhatKy nk; readonly Dictionary<string, Texture2D> kho = new(); PanelSettings bang;
        readonly List<(float luc, Action a)> hen = new(); float gio, guiLuc = 20; Coroutine dangVao; bool choi; float moLuc;
        /// <summary>Cuốn sổ hoặc cài đặt đang mở: game đứng yên</summary>
        public bool Dung => lopSo.childCount > 0;
        public bool DangVao => dangVao != null || DangChuyen3;

        public Texture2D Anh(string ten) => ten != null && kho.TryGetValue(ten, out var t) ? t : null;
        /// <summary>Người chơi mở sổ rồi hóa thân thành người của từng thời (góp ý C1): tên và chân dung theo màn, khai ở `vai` trong loi-choi-moi.json. Đang ở Phòng Lưu trữ thì vẫn là thực tập sinh.</summary>
        internal J Vai => ND.G["vai"][Hd == null || sanKhau.Dang is San.Phong or San.SaBan ? "phong" : ND.ManCua(Hd.id)];
        /// <summary>Tên hiện trên khung thoại</summary>
        public string TenNguoi(string nguoi) => nguoi == "intern" && Vai["ten"].Co ? Vai["ten"].S : ND.Nguoi(nguoi)["name"].S;
        /// <summary>Chân dung khung thoại của một nhân vật; thiếu vẻ mặt thì dùng mặt bình thường</summary>
        public Texture2D AnhMat(string nguoi, string ve)
        {
            string Kieu(string s) => string.Concat(s.Select(c => char.IsUpper(c) ? "-" + char.ToLowerInvariant(c) : c.ToString()));
            string key = nguoi == "intern" ? Vai["anh"].Co ? Vai["anh"].S : "gio-" + td.avatar : Kieu(nguoi);
            string bust = nguoi == "intern" ? "intern-" + td.avatar : key;
            // Phản biện có chân dung in màu riêng cho khung thoại.
            if (nguoi == "khaoSatVien")
                return Anh($"ban-than/{key}-{ve}") ?? Anh($"ban-than/{key}-calm") ?? Anh($"chan-dung/{key}-calm");
            return Anh($"chan-dung/{key}-{ve}") ?? Anh($"chan-dung/{key}-calm")
                ?? Anh($"ban-than/{bust}-{ve}") ?? Anh($"ban-than/{bust}-calm");
        }

        void Awake()
        {
            ND.Nap(noiDung.text, chuChuong.text, loiChoi.text, banDo.text); for (int i = 0; i < anh.Length; i++) kho[anhTen[i]] = anh[i];
            td = PhienChoi.Mo(); sanKhau.am = am; sanKhau.DaXong = id => td.xong.Contains(id);
            song = CauNoi.Song ?? new SongPhu(); CauNoi.Song = null; nk = PhienMay.NhatKy;
        }
        void Start()
        {
            // Bản sao riêng của bảng hiển thị: đổi cỡ chữ không ghi vào asset
            var doc = GetComponent<UIDocument>(); bang = Instantiate(doc.panelSettings); doc.panelSettings = bang;
            goc = doc.rootVisualElement; goc.Clear(); goc.styleSheets.Add(kieu); goc.pickingMode = PickingMode.Ignore; var r = U.O(goc, "root"); r.pickingMode = PickingMode.Ignore;
            VisualElement Lop(string lop) { var e = U.O(r, "lop " + lop); e.pickingMode = PickingMode.Ignore; return e; }
            lopSan = Lop("lop-san"); LopViec = Lop("lop-viec"); lopHud = Lop("lop-hud"); lopThoai = Lop("lop-thoai"); lopTrang = Lop("lop-trang"); lopPhim = Lop("lop-phim"); lopSo = Lop("lop-so"); anhCu = Lop("anh-cu hide"); che = Lop("che");
            Thoai = new HopThoai(this, lopThoai); sanKhau.DungNhan(lopSan); sanKhau.may.TrenGiaoDien = p => Dung || goc.panel.Pick(RuntimePanelUtils.ScreenToPanel(goc.panel, new Vector2(p.x, Screen.height - p.y))) != null;
            DungHud(); CaiDat.Doi += ApDungCaiDat; ApDungCaiDat(); NoiTienDo(); dungHinh = new DungHinh(sanKhau.may.Cam, r); sanKhau.DaGanLaBan = () => td.xong.Contains("intro.compass"); sanKhau.Mo(San.Ban, "intro");
            if (CauNoi.HetGio) { CauNoi.HetGio = false; td.dangLam = Dao1B; HetGio(); }
            else if (CauNoi.Xong) { CauNoi.Xong = false; VaoLai1B(); }
            else if (CauNoi.Nghi) { CauNoi.Nghi = false; MoTieuDe(); if (song.Kin) StartCoroutine(song.Rut()); }
            else if (PhienChoi.VaoThang is { } dich)
            {
                PhienChoi.VaoThang = null; var t = TienDo.NhayToi(dich); if (t == null) { Debug.LogWarning("[HTK] Không có màn hay hoạt động " + dich); MoTieuDe(); return; }
                td.Thuong -= KhiThuong; td = t; NoiTienDo(); Luu(); VaoGame(); if (td.LamDuoc().Count > 1 && td.LamDuoc().Contains(dich)) VaoViec(dich);
            }
            else MoTieuDe();
        }
        void OnDestroy() { if (daDung) Time.timeScale = 1; if (CauNoi.Song != song) song.Bo(); CaiDat.Doi -= ApDungCaiDat; dungHinh?.Bo(); if (bang) Destroy(bang); }
        void OnApplicationQuit() { if (choi) { nk.Ghi("session_end", td.dangLam, NhatKy.ThongTinMay(td, "quit", td.man)); PhienChoi.Luu(td); } nk.Cat(); }
        void OnApplicationPause(bool p) { if (p) nk?.Cat(); }
        void ApDungCaiDat()
        {
            CaiDat.ApDung(sanKhau.may.Cam); am.nenVolume = .55f * CaiDat.Nhac; am.Volume(CaiDat.HieuUng, CaiDat.Giong); U.CoGiaoDien(bang, lopHud.parent, CaiDat.CoChu);
        }
        void NoiTienDo() { td.avatar = "a"; td.Ghi = nk.Ghi; td.Thuong += KhiThuong; }
        void DoiNguoi(string ma) { td.Thuong -= KhiThuong; td = PhienChoi.Mo(ma); daKe.Clear(); NoiTienDo(); }
        public bool Luu() { bool ok = PhienChoi.Luu(td); nk.Cat(); return ok; }
        public void Hen(float giay, Action a) => hen.Add((gio + giay, a));

        /// <summary>Cảnh 3D để mờ sau trang chữ của một màn (tên trong SanKhau.CacNen)</summary>
        static string NenMan(string man) => man switch { "ch1" => "bien", "ch2" => "tram", "ch4" => "dao", "outro" => "binhMinh", _ => "phong" };

        // ---------- Dòng chảy ----------
        void VaoGame()
        {
            if (td.HetGio(PhienChoi.Phut)) { TrangHetGio(); return; }
            choi = true; moLuc = Time.realtimeSinceStartup; nk.Ghi("session_start", null, NhatKy.ThongTinMay(td)); SangMan();
        }
        public const string Dao1B = "ch1.markers";
        void VaoLai1B()
        {
            choi = true; td.dangLam = Dao1B; td.Xong(Dao1B); /* lỗi, gợi ý, thời gian: đảo 1B tự ghi (IslandGame.Ghi.cs) */ Luu(); sanKhau.Mo(San.SaBan, "ch1"); sanKhau.MoLaBan(false); sanKhau.LamMoiSaBan("dao-hoang-sa", false); SangMan(); if (song.Kin) StartCoroutine(song.Rut());
        }
        /// <summary>Đi tiếp theo tiến độ: đọc nhật ký, làm hoạt động kế, chọn việc, hay lật trang cuối màn</summary>
        void SangMan()
        {
            lopHud.parent.EnableInClassList("tram-48860", td.man == "ch2");
            RoiViec(); lopTrang.Clear(); var m = td.man; if (m != "ch2" || !td.daDocNhatKy.Contains(m)) am.Nen("nen_" + ND.G["audio"]["SCENE_AMBIENCE"][m].S); // chương 2: tiếng nền đi theo trời (TroiSaBan, DaoTram.DoiTroi)
            var c = td.LamDuoc(); bool truoc = c.Count > 0 && ND.HoatDong(c[0])["truocNhatKy"].B; if (!truoc && !td.daDocNhatKy.Contains(m)) { if (che.resolvedStyle.opacity > .9f) MoNhatKy(m); else dangVao = StartCoroutine(NhatKyCo(m)); return; }
            if (c.Count == 1) { VaoViec(c[0]); return; } if (c.Count > 1 && sanKhau.Dang == San.SaBan) MoChonViec(c); else DoiTrang(() => { if (c.Count > 1) MoChonViec(c); else if (ND.ManKe(m) == null) MoKetGame(); else MoCuoiMan(m); });
        }
        void RoiViec() { if (dangVao != null) { StopCoroutine(dangVao); dangVao = null; che.style.opacity = 0; } BoPhim(); Hd?.Roi(); Hd = null; Thoai.Xoa(); hen.Clear(); choNoi = false; LopViec.Clear(); nghi = 0; mucGoiY = 0; sanKhau.anNhan = false; }
        void VaoViec(string id)
        {
            RoiViec();
            lopTrang.Clear();
            // Khi mở thẳng bàn thẩm định, DoiEm có thể gọi Bay ngay trong StartCoroutine.
            // Nếu đã gắn hoạt động thì giữ dangVao rỗng để đồng hồ và HUD chạy.
            var chuyen = StartCoroutine(VaoViecCo(id));
            if (Hd == null) dangVao = chuyen;
        }

        IEnumerator Toi(bool toi)
        {
            float a = che.resolvedStyle.opacity, b = toi ? 1 : 0; for (float t = 0; t < 1; t += Time.unscaledDeltaTime / .42f) { che.style.opacity = Mathf.Lerp(a, b, t); yield return null; } che.style.opacity = b;
        }
        IEnumerator VaoViecCo(string id)
        {
            var def = ND.HoatDong(id); var man = ND.ManCua(id); bool dauMan = !td.xong.Any(x => ND.ManCua(x) == man); td.BatDau(id); Luu();
            if (def["kind"].S == "optional")
            {
                void TuongNiem() { sanKhau.Mo(San.Ban, man); MoTuongNiem(id); }
                if (man == "ch3" && manChuyen3 == null) yield return ChuyenCanh3(id, TuongNiem);
                else yield return DoiEm(TuongNiem);
                dangVao = null;
                yield break;
            }
            var h = id == Dao1B ? null : TaoHoatDong(id); if (h != null) { h.g = this; h.def = def; }
            var tieu = def["focus"].S; var troi = h?.TroiSaBan; string khiSa = troi?.tu ?? man; bool doiTroi = troi is { } dt && dt.tu != dt.toi;
            void SaBan(bool luot) { if (sanKhau.Dang != San.SaBan) luot = false; sanKhau.Mo(San.SaBan, khiSa); sanKhau.MoLaBan(false); sanKhau.LamMoiSaBan(tieu, luot); if (troi != null) am.Nen(sanKhau.TiengTroi); }
            if (h is DungBia) am.Nen("nen_sea");
            // Hai ca trực nối nhau trên cùng đảo. Giữ máy quay hiện tại trong lúc mây kéo tới.
            else if (sanKhau.Dang == San.TramBao && h is DemBao or HopHoSo)
            {
                if (h is DemBao)
                {
                    sanKhau.dao.DoiKhi(h.Khi, 3.2f);
                    PhuDe(troi.Value.chu, 2.6f);
                    yield return new WaitForSeconds(3.5f);
                }
            }
            else if (h is { CanCanh: true } && sanKhau.TenNen != null && sanKhau.CanhDang == h.San)
            {
                // Trang nhật ký vừa mở ngay trên hòn đảo này: trời đổi tại chỗ, không vòng qua sa bàn nữa
                yield return new WaitForSeconds(.5f); if (doiTroi) { PhuDe(troi.Value.chu, 3.4f); sanKhau.dao.DoiKhi(h.Khi, 3.2f); yield return new WaitForSeconds(3.4f); }
            }
            else if (h == null || h.CanCanh)
            {
                // Lướt trên sa bàn tới hòn đảo trước, rồi mới vào cận cảnh
                if (sanKhau.Dang != San.SaBan) { if (sanKhau.TrenBien) yield return song.Dang(); yield return DoiEm(() => SaBan(false)); yield return new WaitForSeconds(1.1f); } else SaBan(true); yield return new WaitForSeconds(doiTroi ? .5f : 1.3f);
                if (doiTroi)
                {
                    PhuDe(troi.Value.chu, 3); sanKhau.anNhan = true; sanKhau.DoiKhi(troi.Value.toi, 2.4f); am.Nen(sanKhau.TiengTroi); yield return new WaitForSeconds(3);
                }
            }
            if (h == null)
            {
                // Ra đảo 1B: sóng phủ kín rồi mới nạp cảnh; con sóng đi theo sang bên ấy và rút xuống khi đảo hiện ra
                am.Sfx("wave", .8f); yield return song.Dang(); Luu(); CauNoi.TuGame = true; CauNoi.Xong = false; CauNoi.Song = song; U.L(lopPhim, "dang-tai lora", ND.G["dangTai"].S); yield return SceneManager.LoadSceneAsync(CauNoi.Canh1B); yield break;
            }
            if (h is BangChuyen && dauMan)
            {
                var cau = ND.CacCau(ND.G["narration"]["SCENE_ENTRY"][man]).First(c => c.nguoi == "intern");
                yield return ChuyenCanh3("moHop", () =>
                {
                    sanKhau.Mo(San.Ban, man);
                    sanKhau.may.Cam.cullingMask = ~0;
                });
                yield return PhimCo(k => PhimChuong3.MoHop(sanKhau, k, cau));
                daKe.Add(cau.chu);
            }
            string nen = NenMan(man); choNoi = ND.DanThoai(id) && !h.CanCanh && h is not TrongPhong && h is not ThangTu1975; bool saSan = h.San == San.SaBan && sanKhau.Dang == San.SaBan;
            // Vừa đọc nhật ký giữa biển xong thì làm việc luôn trên cảnh biển đó; đang ở trong phòng mà hoạt động tự mở bằng phim thì phim nối tiếp luôn khung hình đang có
            bool cungNen = h.San == San.Ban && sanKhau.TenNen == nen, phim = h.MoBangPhim && sanKhau.Dang == San.Phong && che.resolvedStyle.opacity < .1f && !song.CoSong;
            void Bay()
            {
                if (h.San == San.SaBan) SaBan(saSan); else if (cungNen || phim) sanKhau.DonTam(); else sanKhau.Mo(h.San, h.Khi, nen); if (h.San == San.HaiTrinh) am.Nen("nen_sea");
                Hd = h; dangVao = null; h.Vao();
            }
            if (man == "ch3")
            {
                // Vào thẳng từ menu cũng có màn chuyển. Đi tiếp trong chương đã có lớp phủ từ SangSau3.
                if (manChuyen3 != null) Bay();
                else yield return ChuyenCanh3(id, Bay);
            }
            else if (saSan || phim) { yield return null; Bay(); } else if (cungNen) { yield return new WaitForSeconds(.32f); Bay(); }
            else { if (h.TuKyUc || sanKhau.TrenBien != (h.San == San.HaiTrinh)) yield return song.Dang(); yield return DoiEm(Bay); }
            if (choNoi) Hen(h.LucNoi > 0 ? h.LucNoi : saSan || cungNen ? .6f : 1.4f, () => { choNoi = false; if (Hd == h && !Thoai.Dang) Thoai.Noi(LoiVao(def, dauMan && !def["truocNhatKy"].B || man == "ch1" && id == "ch1.voyage")); });
        }
        Coroutine dangSang;
        /// <summary>Đổi cảnh giữa chừng một hoạt động: cảnh cũ tan vào cảnh mới</summary>
        public void DoiCanh(San s, string khi, string canhNen, Action giua) => StartCoroutine(DoiEm(() => { sanKhau.Mo(s, khi, canhNen); giua(); }));

        public void XongViec(HoatDong h, float chinhXac, bool nhoGiup)
        {
            if (Hd != h) return; td.Xong(h.id, chinhXac, nhoGiup); Luu();
            if (td.man == "ch3") SangSau3(); else SangMan();
        }
        /// <summary>Chỗ duy nhất nối id hoạt động với mã của nó</summary>
        public static HoatDong TaoHoatDong(string id) => id switch
        {
            "intro.flashlight" => new SoiPhong(), "intro.compass" => new LaBanDong(), "intro.sandtable" => new XemSaBan(),
            "ch1.voyage" => new HaiTrinh(), "ch1.reef" => new DoRan(), "ch1.map1838" => new ToanDo1838(),
            "ch1.thachThuc" => new ThachThuc(), "ch1.lapLuan" => new GhepChungCu(), "ch1.phanDon" => new TraDon(),
            "ch2.station" => new TramKhiTuong(), "ch2.storm" => new DemBao(), "ch2.archiveBox" => new HopHoSo(), "ch2.handover" => new BanGiao(),
            "ch3.conveyor" => new BangChuyen(), "ch3.stele1956" => new DungBia(), "ch3.records" => new HoSo6173(), "ch3.april1975" => new ThangTu1975(),
            "ch4.bulletin" => new BanTinBien(), "ch4.legalChart" => new HaiDoPhapLy(), "ch4.greenIsland" => new DaoXanh(), "ch4.forum" => new DienDan(),
            "outro.timeline" => new ThanhThoiGian(), "outro.summary" => new CanCuoc(), "outro.pledge" => new CamKet(),
            _ => throw new ArgumentException("Chưa có hoạt động " + id)
        };

        /// <summary>Hết giờ buổi thực nghiệm (góp ý E3): lưu, ghi đang làm dở hoạt động nào, gửi nhật ký rồi hiện trang cảm ơn</summary>
        void HetGio()
        {
            GhiDocThe(); lopSo.Clear(); nk.Ghi("session_end", td.dangLam, NhatKy.ThongTinMay(td, "timeout", td.man)); choi = false; RoiViec(); Luu(); TrangHetGio();
        }
        DungHinh dungHinh; bool daDung, nghiHinh;
        void Update()
        {
            // Mở Sổ giữa lúc chơi: thời gian đứng yên, nên mọi đồng hồ, nhịp và hoạt cảnh cùng dừng
            if (daDung != (Dung && choi)) { daDung = !daDung; Time.timeScale = daDung ? 0 : 1; am.TamNgung(daDung); }
            if (nghiHinh != Dung) CaiDat.ApNhip(nghiHinh = Dung); dungHinh.Khung(Dung);
            if (choi) { td.Troi(PhienMay.GiayChoi); if (td.HetGio(PhienChoi.Phut) && !DangVao && !dangCat && !dangPhim && manChuyen3 == null && !song.CoSong) HetGio(); } // đang chuyển cảnh thì chờ chuyển xong
            bool noi = Thoai.Dang || choNoi; sanKhau.roNen = song.CoSong || DangVao && !Dung || noi && Hd != null; sanKhau.MoSau(Dung || !Thoai.Dang && (Hd != null ? Hd.NenMo : sanKhau.Dang == San.Phong && lopTrang.childCount > 0));
            PhimTat(); float dt = Mathf.Min(Time.deltaTime, .1f); LopViec.EnableInClassList("dang-noi", noi); lopSan.EnableInClassList("hide", song.CoSong); LopViec.pickingMode = PickingMode.Ignore;
            if (!Dung && manChuyen3 == null)
            {
                Thoai.Khung(); gio += dt; for (int i = 0; i < hen.Count; i++) if (hen[i].luc <= gio) { var a = hen[i].a; hen.RemoveAt(i--); a(); if (i >= hen.Count) break; }
                if (Hd != null && !DangVao && !noi) Hd.Khung(dt);
            }
            Hd?.Ve(Dung ? 0 : dt); KhungHud(); if ((guiLuc -= Time.unscaledDeltaTime) < 0) { guiLuc = 20; if (choi) PhienChoi.Luu(td); PhienMay.Gui(); }
        }
        void PhimTat()
        {
            if (manChuyen3 != null) return;
            var k = Keyboard.current; if (k == null || goc.panel?.focusController.focusedElement is TextField or TextElement) return;
            if (k.tabKey.wasPressedThisFrame && choi && !dangPhim) { if (Dung) DongSo(); else MoSo(); return; }
            if (k.escapeKey.wasPressedThisFrame) { if (Dung) DongSo(); else if (choi && !dangPhim) MoSo(0, true); return; }
            if (Dung) return; bool cach = k.spaceKey.wasPressedThisFrame, vao = k.enterKey.wasPressedThisFrame;
            if ((cach || vao) && Thoai.Dang) { Thoai.Tiep(); return; } if (cach && Hd != null && !DangVao && !sanKhau.LamViecCanh()) Hd.PhimCach();
        }
    }
}
