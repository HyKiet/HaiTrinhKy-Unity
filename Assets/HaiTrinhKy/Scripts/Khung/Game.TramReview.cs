#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using UnityEngine;

namespace HTK
{
    public partial class Game
    {
        // Chụp ba lượt phát bằng chính máy quay và đường đi của đoạn phim trong game.
        IEnumerator TourSongTin()
        {
            yield return new WaitForSecondsRealtime(1);
            choi = true;
            for (int k = 0; k < 3; ++k)
            {
                RoiViec();
                lopTrang.Clear();
                string id = "ch2.storm";
                td = TienDo.NhayToi(id);
                td.BatDau(id);
                NoiTienDo();
                var d = (DemBao)TaoHoatDong(id);
                d.g = this;
                d.def = ND.HoatDong(id);
                sanKhau.Mo(d.San, d.Khi, NenMan(td.man));
                Hd = d;
                d.ReviewTau(k);
                yield return Snap($"Tau{k}-cho", 1.3f);
                d.ReviewPhat();
                float batDau = Time.time;
                foreach (var (moc, ten) in new[] { (.46f,"phat"), (1.18f,"truyen"), (2.23f,"nhan"), (4.92f,"chay"), (5.64f,"lai") })
                {
                    while (Time.time - batDau < moc) yield return null;
                    yield return Snap($"Tau{k}-{ten}", 0);
                    d.KiemTraTin(moc >= 2);
                }
            }
            RoiViec();
        }

        IEnumerator TourTram()
        {
            yield return new WaitForSecondsRealtime(1.2f);
            choi = true;
            HoatDong Open(string id)
            {
                RoiViec();
                lopTrang.Clear();
                td = TienDo.NhayToi(id);
                td.BatDau(id);
                NoiTienDo();
                var h = TaoHoatDong(id);
                h.g = this;
                h.def = ND.HoatDong(id);
                lopHud.parent.EnableInClassList("tram-48860",td.man == "ch2");
                sanKhau.Mo(h.San,h.Khi,NenMan(td.man));
                Hd = h;
                return h;
            }
            var q = (ThachThuc)Open("ch1.thachThuc");
            var phong = sanKhau.phong;
            phong.DatDen(true);
            phong.DatNguoi(true,new Vector3(.5f,0,-.45f),0);
            phong.NhayMay();
            q.ReviewMayChieu();
            yield return new WaitForSecondsRealtime(5.25f);
            Thoai.Tiep();
            yield return null;
            Thoai.Tiep();
            yield return null;
            Thoai.Tiep();
            yield return Snap("PhanBien");
            yield return Layouts("PhanBien");
            Thoai.Xoa();
            phong.HienDoiThu(false,true);
            phong.kyUc.Xem(sanKhau,song,6.94f);
            yield return Snap("NuocDang");
            phong.kyUc.DonDep();
            var v = (TramKhiTuong)Open("ch2.station");
            v.ReviewVuon();
            yield return Snap("Vuon",1.5f);
            var paper = v.ReviewGiay();
            yield return Snap("Giay");
            Destroy(paper.gameObject);
            v.ReviewBai();
            yield return Snap("TraLoi");
            yield return Layouts("TraLoi");
            var d = (DemBao)Open("ch2.storm");
            d.ReviewVuon();
            yield return Snap("DoGio",1.5f);
            yield return Layouts("DoGio");
            d.ReviewXoay();
            yield return Snap("Xoay",1.6f);
            yield return Layouts("Xoay");
            d.ReviewDung();
            yield return Snap("HaiDo",2.2f);
            yield return Layouts("HaiDo");
            d.ReviewTam();
            yield return Snap("TamBao",3.62f);
            foreach(var (i,ten) in new[]{(1,"MayPhat"),(0,"DienBao"),(2,"Day")})
            {
                d = (DemBao)Open("ch2.storm");
                d.ReviewMay(i);
                yield return Snap(ten,1.55f);
                yield return Layouts(ten);
            }
            var hop = (HopHoSo)Open("ch2.archiveBox");
            hop.Vao();
            yield return new WaitForSecondsRealtime(1.5f);
            Thoai.BoQua();
            yield return Snap("Hop",1.65f);
            yield return Layouts("Hop");
            hop.ReviewTinDon();
            yield return Snap("TinDon");
            yield return Layouts("TinDon");
            Open("ch2.handover").Vao();
            yield return Snap("BanGiao",2f);
            yield return Layouts("BanGiao");
            RoiViec();
        }
    }

    public partial class HopHoSo
    {
        internal void ReviewTinDon()
        {
            b = B.TinDon;
            foreach(var m in D["BOX_ITEMS"].Where(m => m["evidence"].B))
                cho[m["id"].S] = cho.Count;
            Lop.Clear();
            sk.Mo(San.Ban, "ch2", "tramNgay");
            TinDon();
        }
    }
    public partial class ThachThuc
    {
        internal void ReviewMayChieu() { buoc = 2; NhinBan(); Nghe(); }
    }
    public partial class TramKhiTuong
    {
        internal void ReviewVuon()
        {
            MoTram(true);
            dao.DatNguoi(-12,1.5f,330);
            dao.Phim(new(-17.7f,6.1f,6.6f),new(-15,5.25f,-3.7f),48,3,true);
        }
        internal Transform ReviewGiay()
        {
            var pos = tram["ChenGio"].position + new Vector3(0,-4,-3.5f);
            dao.Phim(Web.T3(pos + Vector3.back * 2.2f),Web.T3(pos),46,4,true);
            var t = Object.Instantiate(sk.doDao.First(d=>d.name=="GiayBay"),sk.Tam).transform;
            t.localScale = Vector3.one * 1.7f;
            InGiay(t,"thua-thien");
            t.SetPositionAndRotation(pos,Quaternion.LookRotation(Vector3.back)*Quaternion.Euler(78,0,0));
            return t;
        }
        internal void ReviewBai()
        {
            p = P.Dung;
            Hoi(D["buoc"].Last());
            var x = the.First(t=>t.ma.S!=dang["dung"].S);
            Chon(x.ma,x.e);
        }
    }
    public partial class DemBao
    {
        internal void ReviewTau(int k)
        {
            KhoiTaoTram();
            i = k;
            p = P.Phim;
            for (int j = 0; j < k; j++)
            {
                int h = Vong(j)["hinh"].I;
                var daTru = tau[h];
                daTru.cho = daTru.duong[^1];
                daTru.chang = daTru.duong.Length - 1;
                daBao.Add(h);
                DatThanTau(daTru, true, 0, h, 0);
            }
            var pos = tau[Vong(i)["hinh"].I].cho;
            var tam = new Vector3(pos.x, 3.2f, pos.y);
            dao.Phim(tam + new Vector3(21, 7, -12), tam, 40, 3, true);
        }
        internal void ReviewPhat() { p = P.Lam; DaPhat(); }
        internal void KiemTraTin(bool daNhan)
        {
            int h = Vong(i - 1)["hinh"].I;
            Debug.Assert(daBao.Contains(h) == daNhan && (tau[h].toc > 0) == daNhan,
                "Sai thời điểm nhận tin hoặc khởi hành của " + MauTau[h].ten);
        }
        internal void ReviewVuon() { KhoiTaoTram(); p=P.RaVuon; DocGio(); }
        internal void ReviewXoay()
        {
            foreach (var (ma,cap,n) in nut)
                if(ma==Vong(i)[cap ? "ma" : "gio"].S) ChonGio(ma,cap,n);
        }
        internal void ReviewDung() => dao.nguoi.Quay(Quaternion.LookRotation(DaoTram.HuongLa(Do(Vong(i)["gio"].S)+180)));
        internal void ReviewTam() => ChonTam(TamBao(Vong(i)["gio"].S),null);
        internal void ReviewMay(int k)
        {
            KhoiTaoTram();
            i=k;
            p=P.ToiViec;
            matDien=Viec1(i)["kieu"].S=="quay";
            Lam();
            if(kim!=null) kim.tuQuay=true;
        }
    }
}
#endif
