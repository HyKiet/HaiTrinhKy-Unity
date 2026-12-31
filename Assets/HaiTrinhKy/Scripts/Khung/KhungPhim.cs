using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>
    /// Khung của mọi đoạn phim nối cảnh: hai dải đen, phụ đề có giọng đọc, bấm chuột hay phím Cách để xem nhanh.
    /// Game.Phim tạo và dọn; đoạn phim chỉ gọi Theo(t, phụ đề) mỗi khung và tự rút ngắn khi Nhanh.
    /// </summary>
    public class KhungPhim
    {
        readonly Game g; readonly VisualElement o, loa; readonly Label chu; int dang = -1; readonly HashSet<int> daNoi = new(); float loaMuc;
        /// <summary>Ánh loá đang che kín màn hình: đổi cảnh ngay phía sau được</summary>
        public bool Kin => loaMuc > .985f;
        /// <summary>Người chơi muốn bỏ qua đoạn này</summary>
        public bool Nhanh { get; private set; }
        internal bool ChoSong => g.DangChuyen3;
        /// <summary>Đoạn nào có việc cần làm khi bấm xem nhanh thì gắn vào đây</summary>
        public System.Action khiNhanh;

        public KhungPhim(Game g, VisualElement lop)
        {
            this.g = g; o = U.O(lop, "dien"); o.RegisterCallback<PointerDownEvent>(_ => Bam()); foreach (var s in new[] { "dien-tren", "dien-duoi" }) { var d = U.O(o, "dien-dai " + s); d.pickingMode = PickingMode.Ignore; U.Vao(d, "dien-an"); }
            chu = U.L(o, "dien-chu phu-de-chu serif truoc dong", ""); chu.pickingMode = PickingMode.Ignore; var nhac = U.L(o, "dien-nhac", ND.G["phim"]["nhanh"].S); nhac.pickingMode = PickingMode.Ignore; U.Vao(nhac, "truoc-cham");
            loa = U.O(o, "dien-loa"); loa.pickingMode = PickingMode.Ignore; loa.style.opacity = 0;
        }
        void Bam() { if (Nhanh) return; Nhanh = true; khiNhanh?.Invoke(); }
        /// <summary>Gọi mỗi khung: câu nào đang trong khoảng của nó thì hiện, câu có giọng thì đọc một lần</summary>
        public void Theo(float t, IReadOnlyList<(float tu, float toi, Cau cau)> ds)
        {
            if (Keyboard.current is { } b && (b.spaceKey.wasPressedThisFrame || b.enterKey.wasPressedThisFrame)) Bam();
            int i = -1; for (int k = 0; k < ds.Count; k++) if (t >= ds[k].tu && t < ds[k].toi) i = k;
            if (i == dang) return; dang = i; if (i < 0) { chu.AddToClassList("truoc"); return; }
            var c = ds[i].cau; chu.text = c.nguoi is null or "narrator" ? c.chu : "“" + c.chu + "”"; chu.RemoveFromClassList("truoc"); if (daNoi.Add(i) && !Nhanh) g.am.Voice(ND.KhoaGiong(c, g.td.avatar));
        }
        /// <summary>Đoạn phim nối thêm có danh sách câu riêng: đếm lại từ đầu</summary>
        public void CauMoi() { dang = -1; daNoi.Clear(); chu.AddToClassList("truoc"); }
        /// <summary>Ánh sáng loá che ống kính, 0..1</summary>
        public void Loa(float k, Color mau) { loaMuc = k; mau.a = 1; loa.style.backgroundColor = mau; loa.style.opacity = k; }
        /// <summary>Kéo hai dải đen ra, chữ tắt</summary>
        public void Het() { o.AddToClassList("dien-het"); chu.AddToClassList("truoc"); o.pickingMode = PickingMode.Ignore; }
        /// <summary>Gỡ khung sau khi hai dải đen đã kéo ra hết và ánh loá đã tan</summary>
        public void Dong() { Het(); if (loaMuc > 0) loa.schedule.Execute(() => loa.style.opacity = loaMuc = Mathf.Max(0, loaMuc - Mathf.Min(Time.unscaledDeltaTime, .03f) / .8f)).Every(1); o.schedule.Execute(o.RemoveFromHierarchy).ExecuteLater(1600); }
        public void Bo() => o.RemoveFromHierarchy();

        /// <summary>Xếp các câu nối đuôi nhau từ lúc tu, mỗi câu đủ thời gian để đọc</summary>
        public static List<(float, float, Cau)> Xep(float tu, IEnumerable<Cau> cau, float cach = .35f) { var r = new List<(float, float, Cau)>(); foreach (var c in cau) { float d = DocXong(c.chu); r.Add((tu, tu + d, c)); tu += d + cach; } return r; }
        /// <summary>Số giây để đọc kịp một câu phụ đề</summary>
        public static float DocXong(string chu) => Mathf.Clamp(1.1f + chu.Split(' ').Length * .19f, 2, 7);
    }

    /// <summary>Đường máy quay qua nhiều mốc: đi liền một nét, không khựng ở mốc giữa, êm ở hai đầu</summary>
    public readonly struct MocMay
    {
        public readonly float luc, goc; public readonly Vector3 cho, nhin;
        public MocMay(float luc, Vector3 cho, Vector3 nhin, float goc) { this.luc = luc; this.cho = cho; this.nhin = nhin; this.goc = goc; }
        public static MocMay Tu(Camera c, float luc, float xa) => new(luc, c.transform.position, c.transform.position + c.transform.forward * xa, c.fieldOfView);
        public static void Tinh(float t, IReadOnlyList<MocMay> m, out Vector3 cho, out Vector3 nhin, out float goc)
        {
            t = Mathf.Clamp(t, m[0].luc, m[^1].luc); int i = 0; while (i < m.Count - 2 && t > m[i + 1].luc) i++; float d = m[i + 1].luc - m[i].luc, s = (t - m[i].luc) / d;
            float h1 = s * s * (3 - 2 * s), h0 = 1 - h1, a = s * (1 - s) * (1 - s) * d, b = s * s * (s - 1) * d;
            Vector3 Noi(System.Func<MocMay, Vector3> f) { Vector3 Doc(int k) => k == 0 || k == m.Count - 1 ? Vector3.zero : (f(m[k + 1]) - f(m[k - 1])) / (m[k + 1].luc - m[k - 1].luc); return f(m[i]) * h0 + f(m[i + 1]) * h1 + Doc(i) * a + Doc(i + 1) * b; }
            cho = Noi(x => x.cho); nhin = Noi(x => x.nhin); goc = Mathf.Lerp(m[i].goc, m[i + 1].goc, h1);
        }
        public static void Dat(Camera c, float t, IReadOnlyList<MocMay> m, float rung = 0)
        {
            Tinh(t, m, out var p, out var n, out var g); if (rung > 0) p += new Vector3(Mathf.PerlinNoise(t * 9, 1) - .5f, Mathf.PerlinNoise(t * 8, 5) - .5f, 0) * rung; c.transform.position = p; c.transform.LookAt(n); c.fieldOfView = g;
        }
    }
}
