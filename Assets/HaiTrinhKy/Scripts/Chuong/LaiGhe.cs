using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Luật lái ghe ba chặng, nhìn chéo xuống từ sau đuôi ghe. Ghe tự chạy theo mũi, người chơi bẻ lái, căng thêm buồm và thả dây dò.
    /// Mỗi chặng: né đá và xoáy nước, rồi tới dải rạn chắn ngang có ba luồng (độ sâu lấy từ LEGS), chỉ một luồng đủ sâu.
    /// Mét; x sang phải, d đi tới. Thuần luật, test được. Vị trí đá, xoáy, gió ở loi-choi-moi.json (haiTrinh.chang).
    /// </summary>
    public class LaiGhe
    {
        public const float Chang = 210, Ran = 150, Bien = 54, NuaLuong = 8; public static readonly float[] XLuong = { -34, 0, 34 };
        /// <summary>Cap: đã qua rạn cuối, ghe tự lượn vào bến</summary>
        public enum Pha { Chay, Lui, Ngam, Cap, Cho }
        /// <summary>Việc vừa xảy ra trong bước này, để phát tiếng và rung máy</summary>
        public enum Vua { Khong, Da, Xoay, Can, DoXong, QuaRan, CapBen }
        public readonly struct Tron { public readonly float x, d, r; public Tron(J j) { x = j[0].F; d = j[1].F; r = j[2].F; } }
        public class ChangDuong { public Tron[] da, xoay; public (float x, float d, float w, float l)[] gio; public Vector2[] duong; public int[] sau; public float giat; /* chỗ ghe tấp vào: x, d, hướng mũi (rad); null là chặng không có bến */ public Vector3? ben; }
        public readonly ChangDuong[] chan; readonly int an;
        public float x, d = 8, huong, toc = 6, qua, doLuc, gio, xaNhat, mat, capBen; public int chang, dung, doSau; public Pha pha; public Vua vua; public bool trai, phai, nhanh, tuLai, trongGio;
        /// <summary>Chỗ người chơi vừa nhấp trên mặt nước (x, Tai). Tới nơi thì ghe tự trả lái, chạy thẳng tới; bẻ lái bằng phím là bỏ điểm này.</summary>
        public Vector2? diem; bool traLai;
        public void LaiToi(float x, float tai) { diem = new(Mathf.Clamp(x, -Bien, Bien), Mathf.Max(tai, Tai + 7)); traLai = false; }
        /// <summary>Luồng nào đã dò hoặc đã mắc cạn thì biết độ sâu</summary>
        public readonly bool[] biet = new bool[3]; Vector2 day, luiTu, capTu; float capHuong, capGiay, capToc; float huongLui, xoayLai, nghi; int luongLui; bool daQua;

        public LaiGhe(J legs, int an, J canh)
        {
            this.an = an; chan = legs.Select((l, i) => { var c = canh[i]; return new ChangDuong { da = c["da"].Select(j => new Tron(j)).ToArray(), xoay = c["xoay"].Select(j => new Tron(j)).ToArray(), gio = c["gio"].Select(j => (j[0].F, j[1].F, j[2].F, j[3].F)).ToArray(), duong = c["duong"].Select(j => new Vector2(j[0].F, j[1].F)).ToArray(), giat = c["giat"].F, ben = c["ben"].Co ? new Vector3(c["ben"][0].F, c["ben"][1].F, c["ben"][2].F * Mathf.Deg2Rad) : null, sau = l["channels"].Select(k => k["depth"].I).ToArray() }; }).ToArray();
        }
        public ChangDuong Nay => chan[chang]; public float Dau => chang * Chang; public float Tai => d - Dau; public int LuongSau => Array.FindIndex(Nay.sau, s => s >= an); public bool QuaRan => daQua;
        static int GanLuong(float x) => Enumerable.Range(0, 3).OrderBy(i => Mathf.Abs(XLuong[i] - x)).First();
        /// <summary>Thả dây dò: gần rạn thì đo luồng gần nhất, xa thì chỉ thấy nước sâu</summary>
        public void Do() { if (pha == Pha.Chay && doLuc <= 0) { doLuc = 2.4f; doSau = -1; } }
        public void DiTiep() { if (pha != Pha.Cho) return; chang++; pha = Pha.Chay; qua = doLuc = 0; x = 0; huong = 0; d = Dau + 8; toc = 6; daQua = traLai = false; diem = null; day = default; Array.Clear(biet, 0, 3); }

        void Day(Vector2 v, float matMat, Vua viec) { day = v; mat += matMat; toc = 1.5f; nghi = .7f; vua = viec; }
        public void Buoc(float dt)
        {
            if (pha == Pha.Cho) return; gio += dt; qua += dt; nghi -= dt; if (pha == Pha.Ngam) { d += toc * dt * .6f; if (qua >= 3.2f) pha = Pha.Cho; return; }
            if (pha == Pha.Cap) { Cap(); return; }
            if (doLuc > 0) { float cu = doLuc; doLuc = Mathf.Max(0, doLuc - dt); if (cu > 1.2f && doLuc <= 1.2f) { int k = GanLuong(x); bool gan = !daQua && Ran - Tai < 62; doSau = gan ? Nay.sau[k] : 20; if (gan) biet[k] = true; vua = Vua.DoXong; } }
            if (pha == Pha.Lui) { float t = Mathf.Clamp01(qua / 2.1f); t = t * t * (3 - 2 * t); x = Mathf.Lerp(luiTu.x, XLuong[luongLui], t); d = Mathf.Lerp(luiTu.y, Dau + Ran - 36, t); huong = Mathf.LerpAngle(huongLui * Mathf.Rad2Deg, 0, t) * Mathf.Deg2Rad; toc = 0; if (qua >= 2.1f) { pha = Pha.Chay; qua = 0; } return; }

            float lai = (phai ? 1 : 0) - (trai ? 1 : 0); if (trai || phai) { diem = null; traLai = false; } if (diem is { } di && Tai > di.y - 5) { diem = null; traLai = true; }
            if (diem is { } dn) lai = Mathf.Clamp((Mathf.Atan2(dn.x - x, dn.y - Tai) - huong) * 2.6f, -1, 1); else if (traLai) { lai = Mathf.Clamp(-huong * 2.6f, -1, 1); if (Mathf.Abs(huong) < .02f) traLai = false; }
            if (tuLai) { var m = Dich(); lai = Mathf.Clamp((Mathf.Atan2(m.x - x, m.y - Tai) - huong) * 2.6f, -1, 1); }
            xoayLai += (lai * 1.25f - xoayLai) * (1 - Mathf.Exp(-dt * 5)); huong = Mathf.Clamp(huong + xoayLai * dt, -2, 2); trongGio = Nay.gio.Any(g => Mathf.Abs(x - g.x) < g.w && Mathf.Abs(Tai - g.d) < g.l);
            float muon = (doLuc > 0 ? 5 : nhanh ? 15 : 10.5f) + (trongGio ? 5 : 0); toc += (muon - toc) * (1 - Mathf.Exp(-dt * 1.4f)); var v = new Vector2(Mathf.Sin(huong), Mathf.Cos(huong)) * toc + day; day *= Mathf.Exp(-dt * 2.6f); v.x += Nay.giat * Mathf.Sin(gio * .8f);
            foreach (var o in Nay.xoay)
            {
                var k = new Vector2(o.x - x, o.d - Tai); float xa = k.magnitude; if (xa > o.r || tuLai) continue; k /= Mathf.Max(xa, .01f); float s = 1 - xa / o.r; v += k * (8.5f * s) + new Vector2(-k.y, k.x) * (9 * s); huong = Mathf.Clamp(huong + 1.1f * s * dt, -2, 2); if (xa < o.r * .24f && nghi <= 0) { Day(-k * 34, 7, Vua.Xoay); v = day; }
            }
            x += v.x * dt; d += v.y * dt; if (Mathf.Abs(x) > Bien) { x = Mathf.Sign(x) * Bien; huong = Mathf.MoveTowards(huong, 0, dt * 1.5f); } if (Tai < 2) { d = Dau + 2; huong = Mathf.MoveTowards(huong, 0, dt * 2); }
            // Xét cả thân lẫn mũi ghe, để mũi không lọt vào tảng đá
            foreach (var o in Nay.da) foreach (float truoc in new[] { 0, 5.5f })
            {
                var m = new Vector2(Mathf.Sin(huong), Mathf.Cos(huong)) * truoc; var k = new Vector2(x + m.x - o.x, Tai + m.y - o.d); float xa = k.magnitude, can = o.r + (truoc > 0 ? 1.4f : 2.8f); if (xa >= can) continue;
                k = xa < .01f ? Vector2.down : k / xa; x += k.x * (can - xa); d += k.y * (can - xa); if (nghi <= 0) Day(k * 13, 5, Vua.Da);
            }
            if (!daQua && Tai > Ran - 11)
            {
                int k = GanLuong(x); if (Mathf.Abs(x - XLuong[k]) > NuaLuong) { d = Dau + Ran - 11; if (nghi <= 0) Day(new Vector2(0, -14), 5, Vua.Da); }
                else if (Nay.sau[k] < an && Tai > Ran - 5) { pha = Pha.Lui; qua = 0; luiTu = new(x, d); huongLui = huong; luongLui = k; biet[k] = true; dung++; mat += 8; doSau = Nay.sau[k]; vua = Vua.Can; day = default; return; }
                else if (Tai > Ran + 6) { daQua = true; vua = Vua.QuaRan; if (Nay.ben is { } b) { pha = Pha.Cap; qua = 0; capTu = new(x, d); capHuong = huong; capGiay = Mathf.Clamp(Vector2.Distance(capTu, new(b.x, Dau + b.y)) / 10, 6, 11); capToc = toc; } }
            }
            xaNhat = Mathf.Max(xaNhat, d); if (Tai >= Chang) { pha = Pha.Ngam; qua = 0; xaNhat = Dau + Chang; }
        }
        /// <summary>Lượn theo đường cong từ cửa rạn tới bến: vào cua bằng đúng tốc độ đang chạy, cuối đường chậm dần rồi dừng hẳn</summary>
        void Cap()
        {
            var b = Nay.ben.Value; float u = Mathf.Clamp01(qua / capGiay); capBen = u; Vector2 H(float g) => new(Mathf.Sin(g), Mathf.Cos(g)); Vector2 p0 = capTu, p3 = new(b.x, Dau + b.y); float k = Vector2.Distance(p0, p3) * .38f, w = u, dau = Mathf.Min(2.4f, capToc * capGiay / (3 * k)); u = dau * w * (1 - w) * (1 - w) + w * w * (3 - 2 * w); Vector2 p1 = p0 + H(capHuong) * k, p2 = p3 - H(b.z) * k; float v = 1 - u;
            var p = p0 * (v * v * v) + p1 * (3 * v * v * u) + p2 * (3 * v * u * u) + p3 * (u * u * u); var t = (p1 - p0) * (v * v) + (p2 - p1) * (2 * v * u) + (p3 - p2) * (u * u); toc = 3 * t.magnitude * (dau * (1 - w) * (1 - 3 * w) + 6 * w * (1 - w)) / capGiay; x = p.x; d = p.y; huong = Mathf.Atan2(t.x, t.y); xaNhat = Dau + Mathf.Lerp(Ran, Chang, capBen); if (capBen < 1) return; pha = Pha.Cho; toc = 0; vua = Vua.CapBen;
        }
        /// <summary>Điểm Cai thuyền nhắm tới: đường né có sẵn, rồi luồng sâu</summary>
        Vector2 Dich()
        {
            foreach (var p in Nay.duong) if (p.y > Tai + 2) return p; int k = LuongSau; if (Tai < Ran - 24) return new(XLuong[k], Ran - 20); return Tai < Ran + 14 ? new(XLuong[k], Ran + 24) : new(0, Chang + 20);
        }
    }

    /// <summary>Hình học của rạn đo sâu và năm vùng biển trên sa bàn (tọa độ web)</summary>
    public static class HinhBien
    {
        static J Dao => ND.G["archipelago"]["ISLANDS"];
        public static float XaDat(float x, float z) => Dao.Where(l => l["kind"].S != "reef").Min(l => new Vector2(x - l["x"].F, z - l["z"].F).magnitude - l["r"].F);
        /// <summary>Đường vành rạn thật, khép kín, mỗi 3 độ một điểm quanh tâm</summary>
        public static List<Vector2> Vanh() => ND.G["archipelago"]["VANH"].Select(p => new Vector2(p[0].F, p[1].F)).ToList();
        /// <summary>Tâm và bán kính trung bình của vành rạn Lưỡi Liềm</summary>
        public static (float x, float z, float r) Ran() { var i = Dao.First(k => k["id"].S == "luoi-liem"); var c = new Vector2(i["x"].F, i["z"].F); return (c.x, c.y, Vanh().Average(p => Vector2.Distance(p, c))); }
        /// <summary>Các điểm đo trên vành rạn: chỗ ngập nước, dàn xa nhau nhất; cố định mọi lượt chơi</summary>
        public static List<Vector2> DiemDo()
        {
            var vanh = Vanh(); int B = 360 / vanh.Count; Vector2 P(int g) => vanh[g / B % vanh.Count]; float trong = ND.G["ch1Voyage"]["REEF_LAND_CLEARANCE"].F; var nuoc = Enumerable.Range(0, vanh.Count).Select(i => i * B).Select(g => (g, c: XaDat(P(g).x, P(g).y))).Where(w => w.c >= trong).ToList();
            var chon = new List<int> { nuoc.Aggregate((a, b) => b.c > a.c ? b : a).g }; int Cach(int a, int b) => Math.Min(Math.Abs(a - b), 360 - Math.Abs(a - b));
            while (chon.Count < Math.Min(ND.G["ch1Voyage"]["REEF_POINTS"].I, nuoc.Count)) { var hay = nuoc[0]; int xa = -1; foreach (var w in nuoc) { int c = chon.Min(k => Cach(w.g, k)); if (c > xa || c == xa && w.c > hay.c) { hay = w; xa = c; } } chon.Add(hay.g); }
            return chon.OrderBy(g => g).Select(P).ToList();
        }

        /// <summary>Khoảng cách tới bờ biển đất liền; 0 là trên đất</summary>
        public static float XaBo(float x, float z)
        {
            var m = ND.G["archipelago"]["MAINLAND"].Select(p => new Vector2(p[0].F, p[1].F)).ToList(); var q = new Vector2(x, z); bool trong = false;
            for (int i = 0, j = m.Count - 1; i < m.Count; j = i++) if (m[i].y > z != m[j].y > z && x < (m[j].x - m[i].x) * (z - m[i].y) / (m[j].y - m[i].y) + m[i].x) trong = !trong; if (trong) return 0;
            float gan = 1e9f; for (int i = 0; i + 1 < m.Count - 3; i++) { var a = m[i]; var d = m[i + 1] - a; float t = Mathf.Clamp01(Vector2.Dot(q - a, d) / d.sqrMagnitude); gan = Mathf.Min(gan, Vector2.Distance(q, a + d * t)); } return gan;
        }
        /// <summary>Dải biển 0–4 từ bờ ra khơi; −1 là trên đất hoặc ngoài cùng</summary>
        public static int Vung(float x, float z) { float d = XaBo(x, z); if (d <= 0) return -1; var k = new[] { .12f, .34f, .56f, 2.05f, 2.95f }; for (int i = 0; i < 5; i++) if (d < k[i]) return i; return -1; }
    }
}
