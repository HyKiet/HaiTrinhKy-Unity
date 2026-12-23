using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HTK
{
    /// <summary>Luật lái ghe ba chặng (systems/helm.ts của bản web). Mét; đi tới là d tăng. Thuần luật, test được.</summary>
    public class LaiGhe
    {
        public const float Chang = 345, Toc = Chang / 46, Ho = 11; public enum Pha { Chay, Lui, Ngam, Cho }
        public struct Cua { public float d, x; public int sau, can; }
        public readonly Cua[] cua; public float x, d, v, qua, moc, doLuc, gio, xaNhat; public int chang, cuaKe, dung, doSau; public Pha pha; public bool trai, phai, tuLai; public readonly List<float> vet = new();

        public LaiGhe(J chang, int an)
        {
            var lech = new[] { new[] { 0f, -12, 7 }, new[] { 3f, 19, 0 }, new[] { -4f, -20, 0 } }; var xa = new[] { 76f, 179, 278 };
            cua = chang.SelectMany((c, k) => { var l = c["channels"].Select(y => y["depth"].I).ToList(); int s = l.FindIndex(y => y >= an); var can = l.Where(y => y < an).ToList(); return xa.Select((m, i) => new Cua { d = k * Chang + m, x = (s - 1) * 17 + lech[k][i], sau = l[s], can = can[i % 2] }); }).ToArray();
        }
        public void Do() { if (pha != Pha.Chay || doLuc > 0) return; doLuc = 2.5f; doSau = cuaKe < cua.Length && cua[cuaKe].d - d < 65 ? Mathf.Abs(x - cua[cuaKe].x) <= Ho ? cua[cuaKe].sau : cua[cuaKe].can : 16; }
        public void DiTiep() { if (pha != Pha.Cho) return; chang++; pha = Pha.Chay; trai = phai = false; qua = doLuc = 0; }
        /// <summary>Lệch so với giữa hai phao kế tiếp; vừa qua cửa thì chưa nhắm cửa sau</summary>
        public float Lech => cuaKe > 0 && d < cua[cuaKe - 1].d + 7 ? 0 : cuaKe < cua.Length ? cua[cuaKe].x - x : 0;
        public bool ConCua => cuaKe < cua.Length && cua[cuaKe].d < (chang + 1) * Chang;
        public void Buoc(float dt)
        {
            if (pha == Pha.Cho) return; gio += dt; qua += dt; doLuc = Mathf.Max(0, doLuc - dt); if (pha == Pha.Ngam) { if (qua >= 4) pha = Pha.Cho; return; }
            if (pha == Pha.Lui) { d = moc - 32 * (1 - Mathf.Cos(Mathf.Min(1, qua / 2.6f) * Mathf.PI)) / 2; if (qua >= 2.6f) { pha = Pha.Chay; qua = 0; } }
            else
            {
                bool coCua = cuaKe < cua.Length; float nham = cuaKe > 0 && d < cua[cuaKe - 1].d + 7 ? x : coCua && cua[cuaKe].d <= (chang + 1) * Chang ? cua[cuaKe].x : 0, lai = tuLai ? Mathf.Clamp((nham - x) * .35f, -1, 1) : (phai ? 1 : 0) - (trai ? 1 : 0);
                v += (lai * 7.3f - v) * (1 - Mathf.Exp(-dt * 4)); x = Mathf.Clamp(x + v * dt, -30, 30); d += Toc * dt; xaNhat = Mathf.Max(xaNhat, d);
                if (coCua && d >= cua[cuaKe].d - 6) { if (Mathf.Abs(x - cua[cuaKe].x) > Ho) { pha = Pha.Lui; moc = d; qua = 0; v = 0; dung++; doSau = cua[cuaKe].can; } else cuaKe++; }
                if (d >= (chang + 1) * Chang) { d = (chang + 1) * Chang; pha = Pha.Ngam; qua = 0; v = 0; }
            }
            int k = (int)(d / 3); while (vet.Count <= k) vet.Add(x); vet[k] = x;
        }
    }

    /// <summary>Hình học của rạn đo sâu và năm vùng biển trên sa bàn (tọa độ web)</summary>
    public static class HinhBien
    {
        static J Dao => ND.G["archipelago"]["ISLANDS"];
        public static float XaDat(float x, float z) => Dao.Where(l => l["kind"].S != "reef").Min(l => new Vector2(x - l["x"].F, z - l["z"].F).magnitude - l["r"].F);
        public static (float x, float z, float r) Ran() { var i = Dao.First(k => k["id"].S == "luoi-liem"); return (i["x"].F, i["z"].F, i["r"].F * .86f); }
        /// <summary>Các điểm đo trên vành rạn: chỗ ngập nước, dàn xa nhau nhất; cố định mọi lượt chơi</summary>
        public static List<Vector2> DiemDo()
        {
            var v = Ran(); Vector2 P(int g) => new(v.x + Mathf.Cos(g * Mathf.Deg2Rad) * v.r, v.z + Mathf.Sin(g * Mathf.Deg2Rad) * v.r); float trong = ND.G["ch1Voyage"]["REEF_LAND_CLEARANCE"].F; var nuoc = Enumerable.Range(0, 360).Select(g => (g, c: XaDat(P(g).x, P(g).y))).Where(w => w.c >= trong).ToList();
            var chon = new List<int> { nuoc.Aggregate((a, b) => b.c > a.c ? b : a).g }; int Cach(int a, int b) => Math.Min(Math.Abs(a - b), 360 - Math.Abs(a - b));
            while (chon.Count < Math.Min(ND.G["ch1Voyage"]["REEF_POINTS"].I, nuoc.Count)) { var hay = nuoc[0]; int xa = -1; foreach (var w in nuoc) { int c = chon.Min(k => Cach(w.g, k)); if (c > xa || c == xa && w.c > hay.c) { hay = w; xa = c; } } chon.Add(hay.g); }
            return chon.OrderBy(g => g).Select(P).ToList();
        }
        public static bool TrenVanh(float x, float z) { var v = Ran(); return Mathf.Abs(new Vector2(x - v.x, z - v.z).magnitude - v.r) <= ND.G["ch1Voyage"]["REEF_TOLERANCE"].F && XaDat(x, z) >= 0; }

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
