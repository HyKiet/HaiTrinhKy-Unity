using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Chuyển cảnh có hình: cuốn sổ mở ra và nước dâng ngập phòng khi bước vào ký ức, sóng phủ rồi rút khi sang cảnh biển, trang sổ lật đi trước khi đổi trang.</summary>
    public partial class Game
    {
        SongPhu song; bool dangPhim, dangCat, choNoi; KhungPhim khungPhim;

        /// <summary>Phim bước vào ký ức. phuDe hiện ở chân màn hình; xong chạy lúc sóng đã phủ kín, cảnh kế tiếp hiện ra khi sóng rút.</summary>
        public void VaoKyUc(IReadOnlyList<Cau> phuDe, Action xong)
        {
            var k = sanKhau.phong.kyUc; if (!k) { xong(); return; } var chu = new[] { (1.3f, 6.6f, new Cau("narrator", null, string.Join(" ", phuDe.Select(c => c.chu)))) };
            Phim(p => { p.khiNhanh = k.XemNhanh; return k.Chay(sanKhau, song, t => { p.Theo(t, chu); if (t > 7) p.Het(); }); }, xong);
        }
        /// <summary>Chạy một đoạn phim nối cảnh trong khung hai dải đen; xong thì làm việc tiếp theo. Phím và chuột của game nghỉ trong lúc này.</summary>
        public void Phim(Func<KhungPhim, IEnumerator> phim, Action xong) { LopViec.Clear(); dangVao = StartCoroutine(Co()); IEnumerator Co() { yield return PhimCo(phim); dangVao = null; xong(); } }
        IEnumerator PhimCo(Func<KhungPhim, IEnumerator> phim) { dangPhim = true; catThang = false; khungPhim = new KhungPhim(this, lopPhim); yield return phim(khungPhim); catThang = khungPhim.Kin; khungPhim.Dong(); khungPhim = null; dangPhim = false; }
        /// <summary>Đang giữa phim mà phải đổi việc (chơi thử, thoát ra màn hình đầu)</summary>
        void BoPhim() { khungPhim?.Bo(); khungPhim = null; dangPhim = catThang = false; }

        /// <summary>Mở trang nhật ký đầu màn: ra biển thì sóng phủ rồi rút, ngắm cảnh một nhịp trang sổ mới trượt lên</summary>
        IEnumerator NhatKyCo(string man)
        {
            if (man == "intro") { yield return PhimCo(new MatDien(sanKhau).VaoPhong); TrangNhatKy(man); dangVao = null; yield break; } // đêm mở đầu: phim đưa tới cuốn sổ rồi trang sổ mở ra ngay trên cảnh ấy
            if (man == "ch2" && sanKhau.phong.kyUc) yield return TrangBao(); else yield return song.Dang();
            sanKhau.Mo(San.Ban, man, NenMan(man)); StartCoroutine(song.Rut()); yield return new WaitForSeconds(1.9f); TrangNhatKy(man); dangVao = null;
        }
        /// <summary>Sang chương 2: căn phòng nổi gió, cuốn sổ tự lật tới trang đánh máy, đêm bão trong tranh tràn ra ngoài. Câu của thực tập sinh nói luôn trong phim.</summary>
        IEnumerator TrangBao()
        {
            if (sanKhau.TenNen != "phong") { yield return DoiEm(() => sanKhau.Mo(San.Ban, "ch1", "phong")); yield return new WaitForSeconds(1); } else yield return new WaitForSeconds(.5f); // tờ giấy vừa bay đi, chờ cảnh nét lại
            var cam = sanKhau.may.Cam; float goc = cam.fieldOfView; sanKhau.Mo(San.Phong, "phong"); cam.fieldOfView = goc; var loi = ND.CacCau(ND.G["narration"]["SCENE_ENTRY"]["ch2"]).Where(c => c.nguoi == "intern").ToList(); daKe.UnionWith(loi.Select(c => c.chu)); var chu = loi.Select(c => (1.0f, 7.2f, c)).ToList(); var k = sanKhau.phong.kyUc;
            yield return PhimCo(p => { p.khiNhanh = k.XemNhanh; return k.Chay(sanKhau, song, t => { p.Theo(t, chu); if (t > 7.3f) p.Het(); }, true); });
        }
        readonly HashSet<string> daKe = new();
        /// <summary>Lời nói khi vào một hoạt động, bỏ những câu phim nối cảnh đã nói rồi</summary>
        public List<Cau> LoiVao(J def, bool dauMan) => ND.LoiVao(def, dauMan).Where(c => !daKe.Contains(c.chu)).ToList();
        bool catThang;
        /// <summary>Mọi lần đổi cảnh đều đi qua đây. Màn hình đang bị sóng, bóng tối hay ánh loá che kín thì đổi ngay sau lớp che rồi gỡ nó ra; không thì hòa cảnh cũ vào cảnh mới.</summary>
        IEnumerator DoiEm(Action doi, float giay = 1.2f)
        {
            if (manChuyen3 != null) { doi(); yield break; }
            if (song.Kin) { doi(); StartCoroutine(song.Rut()); } else if (che.resolvedStyle.opacity > .9f) { doi(); SangLai(); } else if (catThang) { catThang = false; doi(); } else { yield return ChupCanh(); doi(); StartCoroutine(TanCanh(giay)); }
        }
        /// <summary>Đổi trang phủ màn hình</summary>
        void DoiTrang(Action mo) { if (che.resolvedStyle.opacity > .9f) { mo(); return; } dangVao = StartCoroutine(Co()); IEnumerator Co() { yield return null; yield return DoiEm(() => { dangVao = null; mo(); }); } }
        /// <summary>Một dòng kể ở chân màn hình, tự tan</summary>
        public void PhuDe(string chu, float giay)
        {
            var l = U.L(lopThoai, "dien-chu phu-de-chu serif truoc", chu); l.pickingMode = PickingMode.Ignore; l.schedule.Execute(() => l.RemoveFromClassList("truoc")).ExecuteLater(30); l.schedule.Execute(() => l.AddToClassList("truoc")).ExecuteLater((long)(giay * 1000)); l.schedule.Execute(l.RemoveFromHierarchy).ExecuteLater((long)(giay * 1000) + 900);
        }
        VisualElement anhCu; RenderTexture anhChup;
        /// <summary>Chụp lại màn hình đang hiện rồi phủ lên trên, để cảnh mới dựng phía sau mà không ai thấy khựng</summary>
        IEnumerator ChupCanh()
        {
            yield return new WaitForEndOfFrame(); if (anhChup && (anhChup.width != Screen.width || anhChup.height != Screen.height)) { anhChup.Release(); Destroy(anhChup); anhChup = null; } if (!anhChup) anhChup = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32) { name = "AnhCu" }; ScreenCapture.CaptureScreenshotIntoRenderTexture(anhChup);
            anhCu.style.backgroundImage = Background.FromRenderTexture(anhChup); anhCu.style.scale = new Scale(new Vector2(1, SystemInfo.graphicsUVStartsAtTop ? -1 : 1)); anhCu.style.opacity = 1; U.Hien(anhCu, true);
        }
        IEnumerator TanCanh(float giay) { yield return null; for (float t = 0; t < 1; t += Mathf.Min(Time.unscaledDeltaTime, .05f) / giay) { anhCu.style.opacity = 1 - Mathf.SmoothStep(0, 1, t); yield return null; } U.Hien(anhCu, false); anhCu.style.backgroundImage = StyleKeyword.None; if (anhChup) { anhChup.Release(); Destroy(anhChup); anhChup = null; } }
        /// <summary>Đổi cảnh giữa hoạt động bằng cách hòa cảnh cũ vào cảnh mới. sau chạy khi cảnh mới đã hiện gần hết.</summary>
        public void HoaCanh(Action doi, Action sau, float giay = 1.4f) { var h = Hd; StartCoroutine(Co()); IEnumerator Co() { yield return ChupCanh(); if (Hd == h) { doi(); Hen(giay * .75f, () => { if (Hd == h) sau(); }); } yield return TanCanh(giay); } }

        void SangLai() { if (dangSang != null) StopCoroutine(dangSang); dangSang = StartCoroutine(Toi(false)); }

        /// <summary>Tờ giấy đang mở lật nghiêng rồi bay đi, sau đó mới làm việc tiếp theo. Bấm hai lần chỉ tính một.</summary>
        void CatTrang(Action sau)
        {
            if (dangCat) return; dangCat = true; am.Sfx("paper"); if (lopTrang.childCount > 0) foreach (var e in lopTrang[0].Children()) e.AddToClassList("cat-trang"); StartCoroutine(Co()); IEnumerator Co() { yield return new WaitForSeconds(.4f); dangCat = false; sau(); }
        }
    }
}
