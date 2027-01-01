using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Hoạt động diễn ra trong Phòng Lưu trữ: đi bộ góc sau lưng, lại gần vật có viền sáng rồi bấm Space, hoặc nhấp chuột vào nó.</summary>
    public abstract class TrongPhong : HoatDong
    {
        public override San San => San.Phong; public override string Khi => "phong"; protected PhongLuuTru P => sk.phong;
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
}
