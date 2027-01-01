using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HTK
{
    /// <summary>Các đoạn phim dùng chung khung, đường máy, giọng đọc và nút xem nhanh của game.</summary>
    internal static class PhimChuong3
    {
        public static IEnumerator Chay(SanKhau sk, KhungPhim khung, IReadOnlyList<MocMay> moc,
            IReadOnlyList<(float, float, Cau)> chu, Action<float> ve = null, bool sangTrang = false, MocMay[] can = null)
        {
            var may = sk.may;
            var cu = may.tuDat;
            bool khoa = may.khoa;
            float t = 0, dai = can == null ? moc[^1].luc : can[^1].luc;
            may.khoa = true;
            may.tuDat = c => MocMay.Dat(c, t, can != null && t >= can[0].luc ? can : moc);
            try
            {
                // Đặt máy ngay, giữ khung đầu cho tới khi thấy rõ phim và phụ đề.
                while (khung.ChoSong) yield return null;
                while (t < dai && !khung.Nhanh)
                {
                    khung.Theo(t, chu);
                    if (khung.Nhanh) break;
                    ve?.Invoke(t);
                    if (sangTrang && dai - t < .55f)
                        khung.Loa(Mathf.SmoothStep(1, 0, (dai - t) / .55f), Web.Mau("#ffedc1"));
                    yield return null;
                    t += Mathf.Min(Time.deltaTime, .05f * Mathf.Max(1, Time.timeScale));
                }
                if (sangTrang) khung.Loa(1, Web.Mau("#ffedc1"));
            }
            finally
            {
                sk.am.StopVoice();
                may.tuDat = cu;
                may.khoa = khoa;
            }
        }

        // Hộp được khóa ở trạm 48860. Giữ nguyên bản lề, hai chốt và các mẫu tài liệu của Chương 2.
        public static IEnumerator MoHop(SanKhau sk, KhungPhim k, Cau cau)
        {
            var ban = new GameObject("Ban48860").transform;
            ban.SetParent(sk.Tam, false);
            Transform Mon(string ten, Transform cha, Vector3 p, float co = 1, float goc = 0)
            {
                var t = UnityEngine.Object.Instantiate(sk.doDao.First(x => x.name == ten), cha).transform;
                t.SetLocalPositionAndRotation(p, Quaternion.Euler(0, goc, 0));
                t.localScale = Vector3.one * co;
                return t;
            }
            void Mat(string ten, float y, float rong, float sau, string mau)
            {
                var t = Hinh.Tao(ten, Hinh.Hop, sk.vatLieu, Web.Mau(mau), ban).transform;
                t.localScale = new(rong, .03f, sau);
                t.localPosition = Vector3.up * (y - .015f);
            }
            Mat("Go", -.012f, 12, 12, "#6f3925");
            Mat("Vien", -.006f, 2.75f, 1.8f, "#c99852");
            Mat("Da", 0, 2.71f, 1.76f, "#1c4844");
            var hop = Mon("HopChongNuoc", ban, Vector3.zero);
            var nap = Mon("NapHop", hop, HopKin.BanLe);
            var trai = Mon("KhoaHop", nap, HopKin.Chot);
            var phai = Mon("KhoaHop", nap, Vector3.Scale(HopKin.Chot, new(-1, 1, 1)));
            Mon("MonChauBan", hop, new(.18f, .16f, 0), .69f);
            var giay = Mon("MonNghiDinh", hop, new(-.18f, .21f, 0), .73f);
            Mon("MonToanDo", ban, new(.83f, 0, .06f), .97f, 75);
            Mon("MonSoTruc", ban, new(-.86f, 0, .15f), 1.12f, -16);
            var dau = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("VanKho/DauVanKho"), ban);
            dau.transform.localPosition = new(.63f, 0, .58f);
            dau.transform.localScale *= .28f;
            foreach (var r in dau.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = sk.vatLieu;
            var moc = new MocMay[] {
                new(0, new(-.82f, .82f, 1.95f), new(0,.24f,0), 41),
                new(2, new(-.17f,.65f,1.45f), new(0,.3f,.18f), 36),
                new(4, new(.26f,1.4f,1.17f), new(0,.4f,0), 43),
                new(6, new(.12f,1.38f,.47f), new(-.1f,.38f,.04f), 36)
            };
            int nhip = 0;
            yield return Chay(sk, k, moc, new[] { (.48f, 5.65f, cau) }, t =>
            {
                float Xoay(float luc, float dai) => Mathf.SmoothStep(0, 1, (t - luc) / dai);
                if (nhip == 0 && t > 1.45f) { nhip++; sk.am.Sfx("click"); }
                if (nhip == 1 && t > 1.8f) { nhip++; sk.am.Sfx("click"); }
                if (nhip == 2 && t > 4) { nhip++; sk.am.Sfx("paper"); }
                trai.localRotation = Quaternion.Euler(-HopKin.KhoaMo * Xoay(1.4f, .34f), 0, 0);
                phai.localRotation = Quaternion.Euler(-HopKin.KhoaMo * Xoay(1.75f, .34f), 0, 0);
                nap.localRotation = Quaternion.Euler(-HopKin.GocMo * Xoay(2.16f, 1.25f), 0, 0);
                float u = Xoay(3.95f, 1.8f);
                giay.localPosition = new(-.18f + .11f * u, .21f + .39f * u, .08f * u);
                giay.localRotation = Quaternion.Euler(-12 * u, 8 * u, 0);
            }, true);
        }
    }
}
