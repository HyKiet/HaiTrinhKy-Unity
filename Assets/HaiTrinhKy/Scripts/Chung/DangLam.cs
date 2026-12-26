using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Dáng làm việc phủ lên dáng đứng, dáng đi: khiêng, kéo dây, giữ cọc, quỳ vun đất, tung ngói…
    /// Đổi Kieu thì dáng cũ tan dần sang dáng mới. Nhip (0..1) là pha của động tác, do cảnh điều khiển.
    /// </summary>
    public class DangLam
    {
        public enum Kieu { Khong, Khieng, Keo, Giu, Quy, Tung, Don, Xep, Chi, Vay, Cui, LauTran, Vai, Mung, So }
        public Kieu kieu; public float nhip;
        readonly float[] w = new float[(int)Kieu.So]; float n;

        public bool Dang { get { if (kieu != Kieu.Khong) return true; foreach (var x in w) if (x > 0) return true; return false; } }
        public void Lam(Kieu k, float nhipMoi = 0) { kieu = k; nhip = nhipMoi; }
        public void Chay(Rig r, float dt)
        {
            n = Mathf.Lerp(n, nhip, 1 - Mathf.Exp(-14 * dt));
            for (int i = 1; i < w.Length; i++) { w[i] = Mathf.MoveTowards(w[i], (int)kieu == i ? 1 : 0, dt * 4.5f); if (w[i] > 0) Ap((Kieu)i, r, Mathf.SmoothStep(0, 1, w[i])); }
        }
        static float L(float a, float b, float t) => Mathf.LerpUnclamped(a, b, t);
        /// <summary>Hai tay như nhau; khep: khép vào giữa thân</summary>
        static void Tay(Rig r, float w, float vai, float khuyu, float khep) { r.Pha("UpperR", w, vai, 0, -khep); r.Pha("UpperL", w, vai, 0, khep); r.Pha("ForeR", w, khuyu); r.Pha("ForeL", w, khuyu); }
        static void Chan(Rig r, float w, float duiR, float ongR, float duiL, float ongL) { r.Pha("ThighR", w, duiR); r.Pha("ShinR", w, ongR); r.Pha("ThighL", w, duiL); r.Pha("ShinL", w, ongL); }
        static void Lung(Rig r, float w, float lung, float dau) { r.Pha("Spine", w, lung); r.Pha("Head", w, dau); }
        void Ap(Kieu k, Rig r, float w)
        {
            float t = Time.time;
            switch (k)
            {
                case Kieu.Khieng: Tay(r, w, -.8f, -.95f, .1f); Lung(r, w, -.05f, .02f); break;
                case Kieu.Vai: r.Pha("UpperR", w, -2.35f, 0, .1f); r.Pha("ForeR", w, -1.35f); r.Pha("UpperL", w, -1.3f, 0, .35f); r.Pha("ForeL", w, -1.5f); Lung(r, w, .06f, -.04f); break;
                case Kieu.Keo: Tay(r, w, L(-1.45f, -.72f, n), L(-.1f, -1.45f, n), .16f); Lung(r, w, L(.3f, -.34f, n), L(-.2f, .16f, n)); Chan(r, w, L(-.62f, -.5f, n), L(.7f, .15f, n), L(.34f, .5f, n), L(.12f, .35f, n)); break;
                case Kieu.Giu: Tay(r, w, L(-1.12f, -1.0f, n), L(-.35f, -.62f, n), .2f); Lung(r, w, L(.14f, .4f, n), L(-.05f, -.25f, n)); Chan(r, w, L(-.3f, -.6f, n), L(.32f, .75f, n), L(.2f, .4f, n), L(.14f, .3f, n)); break;
                case Kieu.Quy: { float v = Mathf.Sin(t * 7) * .12f; r.Pha("UpperR", w, -.95f + v, 0, -.18f); r.Pha("UpperL", w, -.95f - v, 0, .18f); r.Pha("ForeR", w, -.35f - v); r.Pha("ForeL", w, -.35f + v); Lung(r, w, .5f, .05f); Chan(r, w, -1.5f, 1.5f, -.02f, 1.6f); break; }
                case Kieu.Tung: Tay(r, w, L(-.35f, -2.5f, n), L(-1.25f, -.12f, n), .12f); Lung(r, w, L(.3f, -.16f, n), L(-.1f, -.3f, n)); Chan(r, w, L(-.5f, -.12f, n), L(.85f, .1f, n), L(-.1f, .16f, n), L(.75f, .06f, n)); break;
                case Kieu.Don: Tay(r, w, L(-2.05f, -.95f, n), L(-.4f, -.3f, n), .16f); Lung(r, w, L(-.06f, .75f, n), L(-.05f, .1f, n)); Chan(r, w, L(-.1f, -.75f, n), L(.1f, 1.05f, n), L(.1f, -.3f, n), L(.06f, .95f, n)); break;
                case Kieu.Xep: Tay(r, w, L(-.7f, -1.05f, n), L(-.95f, -.15f, n), .1f); Lung(r, w, L(.12f, .85f, n), L(0, .05f, n)); Chan(r, w, L(-.15f, -.85f, n), L(.2f, 1.15f, n), L(.05f, -.4f, n), L(.1f, 1.05f, n)); break;
                case Kieu.Chi: r.Pha("UpperR", w, -1.5f, 0, .12f); r.Pha("ForeR", w, -.06f); r.Pha("Spine", w, .02f); break;
                case Kieu.Vay: r.Pha("UpperR", w, -2.75f, 0, .22f); r.Pha("ForeR", w, -.15f, 0, .42f * Mathf.Sin(t * 7.5f)); Lung(r, w, -.05f, -.06f); break;
                case Kieu.Mung: { float nhun = Mathf.Abs(Mathf.Sin(t * 5.2f)), v = .16f * Mathf.Sin(t * 10.4f); r.Pha("UpperR", w, -2.7f + .2f * nhun, 0, .34f + v * .5f); r.Pha("UpperL", w, -2.7f + .2f * nhun, 0, -.34f - v * .5f); r.Pha("ForeR", w, -.35f + .2f * nhun, 0, v); r.Pha("ForeL", w, -.35f + .2f * nhun, 0, -v); Lung(r, w, -.10f, -.14f); float g = .34f * (1 - nhun); Chan(r, w, -g, 2 * g, -g, 2 * g); break; }
                case Kieu.Cui: Tay(r, w, -.62f, -1.1f, .34f); Lung(r, w, L(.05f, .62f, n), L(0, .3f, n)); break;
                case Kieu.LauTran: r.Pha("UpperR", w, -1.75f, 0, -.42f); r.Pha("ForeR", w, -1.95f, .25f * Mathf.Sin(t * 5)); r.Pha("UpperL", w, .1f, 0, -.25f); r.Pha("ForeL", w, -.9f, 0, .7f); Lung(r, w, -.06f, -.12f); break;
            }
        }
    }
}
