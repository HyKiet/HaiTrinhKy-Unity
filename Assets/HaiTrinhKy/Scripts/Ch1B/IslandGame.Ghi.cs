using UnityEngine;
using UnityEngine.SceneManagement;

namespace HTK
{
    /// <summary>
    /// Số liệu thực nghiệm trên đảo 1B: từng lần gợi ý hiện ra (góp ý E2), từng lần sai, thời gian làm, và hết giờ thì dừng (E3).
    /// Đảo mở bản lưu của người đang chơi, ghi thẳng vào đó rồi trả lại cho cảnh Game. Chạy riêng cảnh này để thử thì không ghi gì.
    /// </summary>
    public partial class IslandGame
    {
        TienDo td; NhatKy nk; int loiDaGhi; float luuLuc = 20; DungHinh dungHinh;

        void NoiGhi()
        {
            dungHinh = new DungHinh(cam.GetComponent<Camera>(), ui.GetComponent<UnityEngine.UIElements.UIDocument>().rootVisualElement);
            if (!CauNoi.TuGame) return; td = PhienChoi.Mo(); nk = PhienMay.NhatKy; td.Ghi = nk.Ghi; td.dangLam = Game.Dao1B;
        }
        /// <summary>Gợi ý hiện ra lần nào thì ghi lần đó, dù hải âu tự nhắc hay người chơi bấm H</summary>
        void HienGoiY(int muc, bool tuXin) { ui.Hint(State.Hint(Content.hints)); td?.GoiY(Game.Dao1B, muc, tuXin); }

        /// <summary>Gọi mỗi khung hình, cả lúc tạm dừng. Trả về true khi đã hết giờ và đang rời đảo.</summary>
        bool GhiKhung()
        {
            if (td == null) return false; if (CauNoi.HetGio) return true; td.Troi(PhienMay.GiayChoi); for (; loiDaGhi < State.Mistakes; loiDaGhi++) td.Sai(Game.Dao1B, "1b");
            if ((luuLuc -= Time.unscaledDeltaTime) < 0) { luuLuc = 20; CatGhi(); PhienMay.Gui(); }
            if (!td.HetGio(PhienChoi.Phut)) return false;
            CatGhi(); Time.timeScale = 1; Dung = false; CauNoi.TuGame = CauNoi.Xong = false; CauNoi.HetGio = true; SceneManager.LoadScene(CauNoi.CanhGame); return true;
        }
        /// <summary>Cất bản lưu và nhật ký; có lý do thì ghi luôn là phiên dừng ở đây</summary>
        void CatGhi(string lyDo = null) { if (td == null) return; for (; loiDaGhi < State.Mistakes; loiDaGhi++) td.Sai(Game.Dao1B, "1b"); if (lyDo != null) nk.Ghi("session_end", Game.Dao1B, NhatKy.ThongTinMay(td, lyDo, td.man)); PhienChoi.Luu(td); nk.Cat(); }
        void OnApplicationQuit() => CatGhi("quit");
    }
}
