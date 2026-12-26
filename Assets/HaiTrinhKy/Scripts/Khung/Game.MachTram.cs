#if UNITY_EDITOR
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    public partial class Game
    {
        [MenuItem("Tools/HTK/Choi lien mach Chuong 2")]
        static void ThuMach() => Review("MachTram");
        [MenuItem("Tools/HTK/Choi Chuong 2 thieu so truc")]
        static void ThuThieu() => Review("MachThieu");

        // Dùng hồ sơ tạm của Atlas, chỉ tự động hóa thao tác. Để Game tự chuyển giữa các hoạt động.
        IEnumerator ChoiMachTram()
        {
            yield return new WaitForSecondsRealtime(1);
            string log = dir+"nhat-ky.txt";
            File.WriteAllText(log, "");
            td.Thuong -= KhiThuong;
            bool thieu = dir.EndsWith("/MachThieu/");
            td = TienDo.NhayToi(thieu ? "ch2.archiveBox" : "ch2");
            NoiTienDo();
            Time.timeScale = 3;
            VaoGame();
            string cu = "", canh = "";
            float batDau = Time.realtimeSinceStartup;
            int n = 0;
            bool lat = false;
            void Ghi(string s) => File.AppendAllText(log, $"{Time.realtimeSinceStartup-batDau:F1}  {s}\n");
            while(Time.realtimeSinceStartup-batDau < 240)
            {
                yield return new WaitForSecondsRealtime(.13f);
                string moi = (Hd?.id ?? "…")+" / "+sanKhau.Dang;
                if(moi!=canh) { Ghi(moi); canh=moi; }
                if(td.xong.Contains("ch2.handover"))
                {
                    yield return Snap("KetChuong",1.7f);
                    Ghi("HOÀN THÀNH");
                    yield break;
                }
                if(Thoai.Dang)
                {
                    string loi=Thoai.Hien.chu;
                    if(loi!=cu)
                    {
                        cu=loi;
                        Ghi($"{++n:00} {Thoai.Hien.nguoi}   {loi}");
                        Thoai.Tiep();
                        // Đợi màn hòa cảnh (theo thời gian thực) tan hẳn trước khi chụp.
                        yield return Snap($"Cau{n:00}",1.35f);
                    }
                    Thoai.Tiep();
                    continue;
                }
                if(!lat && lopTrang.Q(className:"so-nut")!=null)
                {
                    lat=true;
                    Ghi("Lật nhật ký");
                    CatTrang(()=>{td.daDocNhatKy.Add("ch2"); Luu(); SangMan();});
                    continue;
                }
                if(DangVao || Hd==null || Hd.PhimNho=="daoXem") continue;
                switch(Hd)
                {
                    case TramKhiTuong a: a.Bot(); break;
                    case DemBao b: b.Bot(); break;
                    case HopHoSo c: if(thieu) c.ThuBoSo(); else c.Bot(); break;
                    case BanGiao d:
                        if(LopViec.Q(className:"trien")!=null) d.Bot();
                        break;
                }
            }
            Debug.LogError("Chương 2 dừng ở "+canh);
        }
    }

    public partial class HopHoSo
    {
        internal void ThuBoSo()
        {
            if (b!=B.Xep || !ranh) { Bot(); return; }
            foreach (string ma in new[]{"chau-ban","nghi-dinh","toan-do"})
                if(!cho.ContainsKey(ma)) { Cat(ma); return; }
            DongNap();
        }
    }
}
#endif
