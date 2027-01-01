using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    public partial class Game
    {
        // Nằm ngoài LopViec và lopPhim để sống qua cả RoiViec lẫn việc mở phim mới.
        VisualElement manChuyen3;
        internal bool DangChuyen3 => manChuyen3 != null;

        void SangSau3()
        {
            var ke = td.LamDuoc();
            Chuyen3(ke.Count == 0 ? "ket" : ke[0], SangMan);
        }

        public void Chuyen3(string ma, Action doi)
        {
            if (manChuyen3 != null) return;
            StartCoroutine(ChuyenCanh3(ma,doi));
        }

        IEnumerator ChuyenCanh3(string ma, Action doi)
        {
            // UI Toolkit được vẽ sau hiệu ứng nước. Chặn thao tác bằng một lớp
            // trong suốt, cho giấy và HUD mờ đi khi sóng bắt đầu lên.
            var giaoDien = che.parent;
            var cu = giaoDien.style.opacity;
            var chan = manChuyen3 = U.O(goc,"lop");
            chan.name = "chuyen-" + ma;
            chan.pickingMode = PickingMode.Position;
            IEnumerator TheoSong(IEnumerator songNuoc)
            {
                while (songNuoc.MoveNext())
                {
                    giaoDien.style.opacity = Mathf.SmoothStep(1,0,Mathf.InverseLerp(.04f,.27f,song.Muc));
                    yield return songNuoc.Current;
                }
            }
            try
            {
                if (!song.CoSong && ma != "ch3.memorial1974") am.Sfx("wave",.7f);
                yield return TheoSong(song.Dang());
                if (che.resolvedStyle.opacity > .9f) SangLai();
                catThang = false;
                doi();
                // Để máy quay và bố cục mới cập nhật dưới mặt nước.
                yield return null;
                yield return TheoSong(song.Rut());
            }
            finally
            {
                giaoDien.style.opacity = cu;
                chan.RemoveFromHierarchy();
                if (manChuyen3 == chan) manChuyen3 = null;
            }
        }
    }
}
