#if UNITY_EDITOR
using System;

namespace HTK
{
    public partial class SanKhau
    {
        /// <summary>Bày một nhóm vật cùng ánh sáng của nó ra để nhìn khi chưa bấm Play. Lúc chơi, Awake tự ẩn hết rồi mở theo hoạt động.</summary>
        public void XemKhiDung(San s, string khiSac)
        {
            if (UnityEngine.Application.isPlaying) throw new InvalidOperationException("Chỉ dùng khi chưa bấm Play");
            canh = s; saBan.Hien(s == San.SaBan); laBan.Hien(false); tramBao.Hien(s == San.TramBao); dungBia.Hien(s == San.DungBia); daoXanh.Hien(s == San.DaoXanh); haiTrinh.Hien(s == San.HaiTrinh);
            HienPhong(s); bienDao.SetActive(s is San.TramBao or San.DungBia or San.DaoXanh); DatKhi(khiSac);
            if (s == San.HaiTrinh) foreach (var n in new[] { "Phao", "Ran", "Con" }) haiTrinh[n].gameObject.SetActive(false); // khuôn để nhân ra lúc chơi
        }
    }
}
#endif
