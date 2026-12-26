#if UNITY_EDITOR
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    public partial class Game
    {
        IEnumerator TourHaiDo()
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
                sanKhau.Mo(h.San, h.Khi, NenMan(td.man));
                Hd = h;
                return h;
            }
            var q = (ThachThuc)Open("ch1.thachThuc");
            sanKhau.phong.DatDen(true);
            sanKhau.phong.NhayMay();
            Thoai.Noi(new Cau("intern", "calm", "Từ từ thôi. Cứ rọi đèn vào mặt kính, giữ yên một chút là con số hiện ra."));
            Thoai.Tiep();
            yield return Snap("LoiThoai");
            yield return Layouts("LoiThoai");
            Thoai.Xoa();
            q.ReviewHoi();
            yield return Snap("Chon");
            yield return Layouts("Chon");
            q.ReviewSai();
            yield return Snap("Sai");
            yield return Layouts("Sai");
            q.Bot();
            yield return Snap("Dung");
            yield return Layouts("Dung");

            var sb = Open("intro.sandtable");
            sanKhau.MoLaBan(false);
            sanKhau.LamMoiSaBan(sb.def["focus"].S, false);
            sb.Vao();
            yield return Snap("SaBan",1.5f);
            sanKhau.BamNhan("hoang-sa");
            sanKhau.BamNhan("truong-sa");
            yield return Snap("QuanDao");
            yield return Layouts("QuanDao");

            var v = (HaiTrinh)Open("ch1.voyage");
            v.Vao();
            yield return Snap("TrenGhe", 4.05f);
            yield return Snap("HaiDo", 2.5f);
            yield return Layouts("HaiDo");
            yield return new WaitForEndOfFrame();
            var slot = LopViec.Q(className: "hai-do-o");
            var anchor = slot.worldBound.center;
            v.ReviewMap();
            yield return Snap("NhamCho", .85f);
            if (Vector2.Distance(slot.worldBound.center, anchor) > 1.5f)
                Debug.LogError("Ô địa danh lệch tâm sau khi thả sai.");
            yield return Layouts("NhamCho");
            v.Bot(); v.Bot(); v.Bot();
            yield return Snap("Ghep",.96f);
            yield return new WaitForSecondsRealtime(1.6f);
            Thoai.BoQua();
            yield return new WaitForSecondsRealtime(4f);
            v.ReviewGio();
            yield return Snap("Gio",.45f);
            v.ReviewDo();
            yield return Snap("DoRan",3f);
            yield return Layouts("DoRan");
            v.ReviewCan();
            yield return Snap("DoCan", .82f);
            yield return Layouts("DoCan");
            yield return new WaitForSecondsRealtime(2f);
            v.Bot();
            float end = Time.realtimeSinceStartup + 5;
            while (!v.lai.biet[v.lai.LuongSau] && Time.realtimeSinceStartup < end) yield return null;
            yield return Snap("DoSau", .4f);
            yield return Layouts("DoSau");
            RoiViec();
        }
    }
    public partial class ThachThuc
    {
        internal void ReviewSai() => Chon(D["thachThuc"]["chon"][0], o[0]);
        internal void ReviewHoi() { P.HienDoiThu(true, true); Hoi(); }
    }
    public partial class GhepO
    {
        internal void ReviewMap() => Dat(the.Find(t => t.id == "bai-cat-vang"), o.Find(x => x.nhanDung == "quang-ngai"));
    }
    public partial class HaiTrinh
    {
        internal void ReviewMap() => ghep.ReviewMap();
        internal void ReviewCan()
        {
            tha.x = XDo[0];
            tha.v = 0;
            ThaChi();
        }
        internal void ReviewGio() => Tin(T["gio"].S, 2);
        internal void ReviewDo()
        {
            lai.x = LaiGhe.XLuong[lai.LuongSau];
            lai.d = lai.Dau + LaiGhe.Ran - 55;
            Do();
        }
    }
}
#endif
