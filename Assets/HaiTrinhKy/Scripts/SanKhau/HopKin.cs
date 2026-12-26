using System.Collections.Generic;
using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Hộp chống nước của chương 2: nắp mở sẵn trên bản lề, món nào cất vào thì bay vòng cung tới nằm đúng ô trong lòng hộp. Lúc đóng: nắp sập, bụi phụt ra, hai khóa gài tách một cái, vệt sáng chạy quanh mép nắp cho biết hộp đã kín nước, rồi được nhấc lên.
    /// Các số đo lấy theo Tools/dung-hop-ho-so.py.
    /// </summary>
    public class HopKin : MonoBehaviour
    {
        public const float To = 1.2f, GocMo = 112, KhoaMo = 109, LucSap = .5f, DaiSap = .85f, LucGai = 1.72f, LucKin = 2.3f, DaiKin = .85f, LucCui = 2.9f, LucNhac = 3.45f, Het = 5;
        public static readonly Vector3 BanLe = new(0, .382f, -.332f), Chot = new(.27f, .03f, .684f), Quai = new(.53f, .17f, 0), Long = new(.90f, .25f, .56f); const float SanHop = .147f, DaiBay = .7f;
        class Mon { public Transform t; public Vector3 nha, giua, co, p0, p1; public Quaternion qNha, q0, q1; public float toNha, s0, s1, luc = -9; public bool trong, toi = true; }
        readonly Dictionary<string, Mon> mon = new(); SanKhau sk; Transform nap; readonly Transform[] khoa = new Transform[2]; BuiVang tan, bui; MeshRenderer vet; Vector3 goc; float dongLuc = -1, nay; int buoc;
        /// <summary>Chỗ quai xách bên trái hay phải (±1), nơi hai người nắm vào</summary>
        public Vector3 ChoQuai(int ben) => transform.TransformPoint(new Vector3(Quai.x * ben, Quai.y, 0));
        /// <summary>Mép nắp ở đầu bên trái hay phải, để tay đẩy theo</summary>
        public Vector3 MepNap(int ben) => nap.TransformPoint(new Vector3(.47f * ben, .07f, .52f));
        public float GiayDong => dongLuc < 0 ? 0 : Time.time - dongLuc;

        public static HopKin Tao(SanKhau sk, Transform hop, Transform nap, System.Func<Transform> taoKhoa)
        {
            var o = hop.gameObject.AddComponent<HopKin>(); o.sk = sk; o.nap = nap; o.goc = hop.position; hop.localScale = Vector3.one * To; nap.SetParent(hop, false); nap.localPosition = BanLe; nap.localScale = Vector3.one; nap.localRotation = Quaternion.Euler(-GocMo, 0, 0);
            for (int i = 0; i < 2; i++) { var k = o.khoa[i] = taoKhoa(); k.SetParent(nap, false); k.localPosition = new(Chot.x * (i * 2 - 1), Chot.y, Chot.z); k.localScale = Vector3.one; k.localRotation = Quaternion.Euler(-KhoaMo, 0, 0); }
            var p = new List<Vector3>(); const int n = 72; for (int i = 0; i < n; i++) { float a = i * 2 * Mathf.PI / n + Mathf.PI / 2, c = Mathf.Cos(a), s = Mathf.Sin(a); p.Add(new(.51f * Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), .28f), BanLe.y + .004f, .345f * Mathf.Sign(s) * Mathf.Pow(Mathf.Abs(s), .28f))); } // vòng bo góc ôm mép nắp, bắt đầu từ giữa mặt trước
            o.vet = VetSang.Duong(hop, p, Vector3.up, .085f, true, 0); o.vet.sharedMaterial.SetFloat(VetSang.Toi, 0); o.vet.enabled = false; o.tan = BuiVang.Tao(sk, sk.Tam, new Color(1.7f, 1.25f, .55f)); o.bui = BuiVang.Tao(sk, sk.Tam, new Color(.17f, .135f, .09f)); return o;
        }
        /// <summary>Ghi nhớ một món đang bày trong phòng</summary>
        public void Them(string id, Transform t)
        {
            var b = new Bounds(); bool co = false; foreach (var f in t.GetComponentsInChildren<MeshFilter>()) { var M = t.worldToLocalMatrix * f.transform.localToWorldMatrix; var h = f.sharedMesh.bounds; for (int i = 0; i < 8; i++) { var q = M.MultiplyPoint3x4(h.center + Vector3.Scale(h.extents, new((i & 1) * 2 - 1, (i & 2) - 1, (i >> 1 & 2) - 1))); if (co) b.Encapsulate(q); else { b = new(q, Vector3.zero); co = true; } } }
            mon[id] = new Mon { t = t, nha = t.position, qNha = t.rotation, toNha = t.localScale.x, giua = b.center, co = b.size };
        }
        /// <summary>Chỗ món đồ vẫn bày trong phòng</summary>
        public Vector3 Nha(string id) => mon[id].nha;
        /// <summary>Ô trong lòng hộp cho một món rộng w ô: tâm (tọa độ của hộp), có xoay ngang không và cỡ lớn nhất nằm vừa</summary>
        public static (Vector3 tam, bool xoay, float to) VuaO(Vector3 co, int o, int w, int cot, int hang)
        {
            float cx = Long.x / cot, cz = Long.z / hang, rong = cx * w, a = Mathf.Min(rong / co.x, cz / co.z), b = Mathf.Min(rong / co.z, cz / co.x); bool xoay = b > a * 1.15f; float to = Mathf.Min(Mathf.Max(xoay ? b : a, 0) * .95f, Long.y / co.y * .95f);
            return (new(Long.x / 2 - (o % cot + w / 2f) * cx, SanHop, -Long.z / 2 + (o / cot + .5f) * cz), xoay, to);
        }
        /// <summary>Xếp lại theo chỗ mới: món vừa cất thì bay vào, món vừa bỏ ra thì bay về, món bị dồn thì nhích sang ô khác</summary>
        public void Xep(IReadOnlyDictionary<string, int> cho, System.Func<string, int> rong, int cot, int hang)
        {
            foreach (var (id, m) in mon)
            {
                bool trong = cho.TryGetValue(id, out int o); Vector3 p; Quaternion q; float s;
                if (trong) { var (tam, xoay, to) = VuaO(m.co, o, rong(id), cot, hang); s = Mathf.Min(to, m.toNha / To); q = Quaternion.Euler(0, xoay ? 90 : 0, 0); p = tam + Vector3.up * (m.co.y * s / 2) - q * (m.giua * s); } else { p = m.nha; q = m.qNha; s = m.toNha; }
                if (trong == m.trong && (p - m.p1).sqrMagnitude < 1e-6f || !trong && !m.trong) continue; m.p0 = m.t.position; m.q0 = m.t.rotation; m.s0 = m.t.localScale.x; m.p1 = p; m.q1 = q; m.s1 = s; m.trong = trong; m.luc = Time.time; m.toi = false;
            }
        }
        /// <summary>Bắt đầu đóng nắp</summary>
        public void Dong() { dongLuc = Time.time; buoc = 0; }

        static float E(float u) { u = Mathf.Clamp01(u); return u * u * (3 - 2 * u); }
        /// <summary>Góc nắp (độ, 0 là khép) ở giây t kể từ lúc đóng: nhấc nhẹ lấy đà, rơi nhanh dần, nảy lên hai nhịp rồi nằm im</summary>
        public static float GocNap(float t)
        {
            float u = (t - LucSap) / DaiSap; if (u <= 0) return GocMo; if (u < 1) return GocMo * (1 - Mathf.Pow(u, 2.3f)) + 5 * Mathf.Sin(Mathf.PI * Mathf.Clamp01(u * 3)); float s = t - LucSap - DaiSap; return s > .34f ? 0 : 5.5f * Mathf.Abs(Mathf.Sin(s * Mathf.PI / .17f)) * Mathf.Exp(-s * 9);
        }
        /// <summary>Góc khóa thứ i: bật xuống, quá đà một chút rồi khớp vào móc</summary>
        public static float GocKhoa(int i, float t) { float s = (t - LucGai - i * .27f) / .16f; return s <= 0 ? KhoaMo : s < 1 ? KhoaMo * (1 - s * s) : -9 * Mathf.Exp(-(s - 1) * 1.6f) * Mathf.Cos((s - 1) * 3.4f); }

        /// <summary>tay: độ cao trung bình của các bàn tay đang nắm quai, để hộp lên đúng theo người nhấc</summary>
        public void Ve(float dt, float tay)
        {
            foreach (var m in mon.Values)
            {
                if (!m.t.gameObject.activeSelf || !m.trong && m.toi) continue; float u = Mathf.Clamp01((Time.time - m.luc) / DaiBay); Vector3 p = m.trong ? transform.TransformPoint(m.p1) : m.p1; var q = m.trong ? transform.rotation * m.q1 : m.q1; float s = m.trong ? m.s1 * To : m.s1;
                if (u < 1) { float e = E(u / .82f), xa = Vector3.Distance(m.p0, p); var x = Vector3.Lerp(m.p0, p, e); x.y = Mathf.Lerp(m.p0.y, p.y, u * u) + (.55f + xa * .12f) * Mathf.Sin(u * Mathf.PI) * (xa > .5f ? 1 : .35f); p = x; q = Quaternion.Slerp(m.q0, q, e) * Quaternion.Euler(16 * Mathf.Sin(u * Mathf.PI), 0, 10 * Mathf.Sin(u * 2 * Mathf.PI)); s = Mathf.Lerp(m.s0, s, e); }
                else if (!m.toi) { m.toi = true; if (m.trong) { nay = 1; sk.am.Sfx("pop", .45f, .8f); tan.Phun(p, 12, .10f, Vector3.up * .5f, .5f, .022f, .7f, .2f); } }
                m.t.SetPositionAndRotation(p, q); m.t.localScale = Vector3.one * s;
            }
            nay = Mathf.MoveTowards(nay, 0, dt * 3.2f); float bep = .018f * Mathf.Sin(nay * 9) * nay; transform.localScale = new Vector3(1 + bep, 1 - bep * 1.6f, 1 + bep) * To; if (dongLuc < 0) return;
            float t = Time.time - dongLuc; nap.localRotation = Quaternion.Euler(-GocNap(t), 0, 0); for (int i = 0; i < 2; i++) khoa[i].localRotation = Quaternion.Euler(-GocKhoa(i, t), 0, 0);
            if (buoc == 0 && t >= LucSap + DaiSap)
            {
                buoc = 1; nay = 1.4f; sk.am.Sfx("thud", 1, .92f); sk.may.Rung(.035f, .3f); foreach (var m in mon.Values) if (m.trong) m.t.gameObject.SetActive(false);
                for (int i = 0; i < 22; i++) { float a = i / 22f * 2 * Mathf.PI; var h = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); bui.Phun(transform.TransformPoint(new(.50f * h.x, BanLe.y, .34f * h.z)), 5, .06f, transform.TransformDirection(h) * 1.5f + Vector3.up * .22f, .45f, .13f, 1.0f, .12f, 3.2f); }
            }
            for (int i = 0; i < 2; i++) if (buoc == 1 + i && t >= LucGai + i * .27f + .15f) { buoc++; nay = .5f; sk.am.Sfx("click", 1, 1.15f + i * .15f); tan.Phun(transform.TransformPoint(new(Chot.x * (i * 2 - 1), .33f, .37f)), 16, .015f, transform.forward * .9f + Vector3.up * .5f, 1.1f, .022f, .5f, -2.2f, 1.6f); }
            float k = (t - LucKin) / DaiKin; vet.enabled = k > 0 && k < 2.4f; if (vet.enabled) { vet.sharedMaterial.SetFloat(VetSang.Toi, k >= 1 ? 1 : E(k) * .998f); vet.sharedMaterial.SetFloat(VetSang.Loe, k >= 1 ? 1.5f * Mathf.Exp(-(k - 1) * 3) : 0); vet.sharedMaterial.SetFloat(VetSang.Manh, k < 1 ? 1 : 1 - E((k - 1) / 1.4f)); }
            if (buoc == 3 && k >= 1) { buoc = 4; sk.am.Sfx("ok", .8f); for (int i = 0; i < 16; i++) { float a = i / 16f * 2 * Mathf.PI; tan.Phun(transform.TransformPoint(new(.52f * Mathf.Cos(a), BanLe.y, .36f * Mathf.Sin(a))), 2, .03f, Vector3.up * .55f, .3f, .026f, 1.1f, .35f); } }
            if (t > LucNhac) transform.position = goc + Vector3.up * Mathf.Max(0, (tay - goc.y - Quai.y * To) * E((t - LucNhac) / .35f));
        }
    }
}
