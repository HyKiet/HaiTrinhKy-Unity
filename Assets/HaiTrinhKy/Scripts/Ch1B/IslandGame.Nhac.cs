using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace HTK
{
    /// <summary>
    /// Giúp người chơi luôn biết việc kế tiếp: câu chỉ việc sau mỗi bước, hải âu nhắc ở giây 10 rồi bay tới đậu cạnh chỗ cần làm ở giây 20.
    /// Đàn hải âu trên đảo và bảng tạm dừng (phím Esc) cũng ở đây.
    /// </summary>
    public partial class IslandGame
    {
        public GameObject haiAuPrefab;
        float im, chua, nhacLuc; int mucNhac; HaiAu chimNhac;

        /// <summary>Vừa xong một việc: Chánh đội trưởng nói luôn việc kế và chỗ làm. Không chặn tay người chơi.</summary>
        void NoiViec()
        {
            var id = State.Viec switch { "bia" => "viec_bia", "cay" => State.Planted.Count == IslandState.Stakes ? "viec_thieu_cay" : "viec_cay", "trai" => "viec_khac", "coc" => "viec_coc", _ => null }; if (id != null) Noi(id, 6);
        }

        // ---------- Hải âu nhắc việc ----------
        /// <summary>Mức nhắc: không thao tác 10 giây thì 1, 20 giây thì 2. Có thao tác (đi, xoay máy) mà 20 giây chưa bắt tay vào việc nào cũng nhắc.</summary>
        public static int MucNhac(float im, float chua) => im >= 20 || chua >= 30 ? 2 : im >= 10 || chua >= 20 ? 1 : 0;
        void DemNhac(bool free, Keyboard k, Mouse m)
        {
            if (!free || cam.Intro < 1) { im = 0; ui.HideHint(); return; }
            bool dong = k != null && k.anyKey.isPressed || m != null && (m.leftButton.isPressed || m.rightButton.isPressed || m.scroll.ReadValue().y != 0); im = dong ? 0 : im + Time.deltaTime; chua += Time.deltaTime;
            int muc = MucNhac(im, chua); if (muc > mucNhac || muc > 0 && Time.time - nhacLuc > 25) { mucNhac = Mathf.Max(mucNhac, muc); nhacLuc = Time.time; HienGoiY(muc, false); }
            if (mucNhac == 2 && !chimNhac && spots.Find(s => s.primary) is { } cho)
            {
                var ve = Bang(player.transform.position - cho.foot).normalized; var t = cam.transform; chimNhac = Instantiate(haiAuPrefab, t.position - t.forward * 3 + t.right * 5 + Vector3.up * 4, t.rotation, transform).GetComponent<HaiAu>();
                chimNhac.transform.localScale = Vector3.one * 1.7f; chimNhac.BayToi(OnDat(cho.foot + ve * Mathf.Max(.9f, cho.radius * .78f)));
            }
        }
        /// <summary>Bắt tay vào việc hoặc vừa xong việc: đếm lại từ đầu, hải âu bay đi</summary>
        void ThoiNhac()
        {
            im = chua = 0; mucNhac = 0; if (!chimNhac) return; var c = chimNhac; chimNhac = null; c.BayToi(c.transform.position + new Vector3(24, 22, -30), () => Destroy(c.gameObject));
        }
        public bool ChimDangNhac => chimNhac;

        // ---------- Đàn hải âu ----------
        void ThaHaiAu()
        {
            var r = new System.Random(36); var cho = new List<Vector3>(); var ban = Content.MarkOf("Mark_Spawn").Pos; for (int i = 0; i < 900 && cho.Count < 14; i++)
            {
                // Đậu thành từng nhóm nhỏ trên bãi cát thấp, chừa chỗ đóng cọc và lối đi
                var p = cho.Count % 4 != 0 ? cho[^1] + new Vector3((float)r.NextDouble() * 4.4f - 2.2f, 0, (float)r.NextDouble() * 4.4f - 2.2f) : new Vector3(r.Next(-46, 47), 0, r.Next(-40, 41)); p = OnDat(p);
                if (p.y is < .45f or > 2.2f || slots.Any(s => Flat(s.Pos, p) < 3) || Flat(p, ban) < 7 || Flat(p, dock) < 6 || cho.Any(q => Flat(q, p) < 1.1f)) continue; cho.Add(p);
            }
            HaiAu.Dan(haiAuPrefab, new GameObject("DanHaiAu").transform, Vector3.zero, 9, cho, player.transform);
        }

        // ---------- Tạm dừng ----------
        /// <summary>Bảng tạm dừng đang mở: thời gian đứng yên, mọi đồng hồ và nhịp đóng cọc dừng theo</summary>
        public bool Dung { get; private set; }
        float tocDo = 1;
        void ApDungCaiDat() { CaiDat.ApDung(cam.GetComponent<Camera>()); sound.Volume(CaiDat.HieuUng, CaiDat.Giong); sound.seaVolume = .35f * CaiDat.Nhac / .6f; ui.ApCoChu(); }
        public void TamDung()
        {
            if (Dung) return; Dung = true; tocDo = Time.timeScale; Time.timeScale = 0; cam.InputEnabled = false; holdButton = false; sound.Sfx("paper"); ui.TamDung(Content.tamDung, ChoiTiep, CauNoi.TuGame ? VeDau : null);
        }
        public void ChoiTiep() { if (!Dung) return; Dung = false; Time.timeScale = tocDo; cam.InputEnabled = true; ui.HetTamDung(); }
        void VeDau() { CatGhi("title"); Time.timeScale = tocDo; Dung = false; CauNoi.TuGame = CauNoi.Xong = false; CauNoi.Nghi = true; SceneManager.LoadScene(CauNoi.CanhGame); }
    }
}
