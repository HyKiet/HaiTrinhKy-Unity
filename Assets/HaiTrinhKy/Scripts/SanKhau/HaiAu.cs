using System;
using System.Collections.Generic;
using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Một con hải âu (Tools/dung-hai-au.py): bay lượn vòng, bay tới đậu ở một chỗ, hoặc đậu sẵn trên cát và vỗ cánh bay lên khi có người lại gần.
    /// </summary>
    public class HaiAu : MonoBehaviour
    {
        enum Kieu { Luon, Toi, Dau }
        Kieu kieu; Transform canhT, canhP; GameObject gap, chan; Quaternion q0T, q0P; float pha, t, giay; Vector3 tam, tu, dich, giua; float ban, toc, cao; Action xong;
        /// <summary>Có người lại gần thì bay lên lượn một lúc rồi về chỗ cũ</summary>
        [NonSerialized] public Transform so; Vector3 choDau; float choVe;

        void Awake()
        {
            foreach (var x in GetComponentsInChildren<Transform>(true)) { if (x.name == "CanhT") canhT = x; else if (x.name == "CanhP") canhP = x; else if (x.name == "Gap") gap = x.gameObject; else if (x.name == "Chan") chan = x.gameObject; }
            q0T = canhT.localRotation; q0P = canhP.localRotation; pha = UnityEngine.Random.value * 9; Xoe(true);
        }
        void Xoe(bool co) { canhT.gameObject.SetActive(co); canhP.gameObject.SetActive(co); gap.SetActive(!co); chan.SetActive(!co); }
        public void Luon(Vector3 quanh, float r, float h, float v) { kieu = Kieu.Luon; tam = quanh; ban = r; cao = h; toc = v; Xoe(true); }
        /// <summary>Bay một đường cong tới chỗ đậu; toi = gọi khi vừa đáp xuống</summary>
        public void BayToi(Vector3 p, Action toi = null, float nhanh = 11) { tu = transform.position; dich = p; giua = (tu + p) / 2 + Vector3.up * Mathf.Clamp(Vector3.Distance(tu, p) * .28f, 1.5f, 9); giay = Mathf.Clamp(Vector3.Distance(tu, p) / nhanh, 1.1f, 5); t = 0; xong = toi; kieu = Kieu.Toi; Xoe(true); }
        public void DauO(Vector3 p, float huong) { transform.SetPositionAndRotation(choDau = p, Quaternion.Euler(0, huong, 0)); kieu = Kieu.Dau; Xoe(false); }

        void Update()
        {
            float dt = Time.deltaTime, g = Time.time + pha; var o = transform.position;
            if (kieu == Kieu.Luon)
            {
                float a = g * toc / ban; var p = tam + new Vector3(Mathf.Cos(a) * ban, cao + Mathf.Sin(g * .7f) * .8f, Mathf.Sin(a) * ban * .8f); var n = Vector3.MoveTowards(o, p, 14 * dt); Huong(p - o, dt, -18); transform.position = (p - o).sqrMagnitude > 9 ? n : p;
                Vo(Mathf.Sin(g * .55f) > .1f ? 8 : 0, 26);
                if (so && Time.time > choVe) BayToi(choDau, () => DauO(choDau, transform.eulerAngles.y), 7);
            }
            else if (kieu == Kieu.Toi)
            {
                t = Mathf.Min(1, t + dt / giay); float e = 1 - (1 - t) * (1 - t); var p = Vector3.Lerp(Vector3.Lerp(tu, giua, e), Vector3.Lerp(giua, dich, e), e); Huong(p - o, dt, 0); transform.position = p; Vo(t > .7f ? 15 : 9, 34);
                if (t < 1) return; var h = transform.eulerAngles; transform.rotation = Quaternion.Euler(0, h.y, 0); kieu = Kieu.Dau; Xoe(false); var x = xong; xong = null; x?.Invoke();
            }
            else
            {
                // Đậu: thỉnh thoảng ngó nghiêng, gật nhẹ
                transform.rotation *= Quaternion.Euler(0, Mathf.Sin(g * .9f) * Mathf.Max(0, Mathf.Sin(g * .23f)) * 24 * dt, 0);
                if (so && (so.position - o).sqrMagnitude < 14) { choDau = o; choVe = Time.time + 9 + pha; var ra = (o - so.position).normalized; Luon(o + ra * 5, 5 + pha * .4f, 6 + pha * .5f, 7); }
            }
        }
        void Huong(Vector3 d, float dt, float nghieng) { if (d.sqrMagnitude < 1e-7f) return; var q = Quaternion.LookRotation(d) * Quaternion.Euler(0, 0, nghieng); transform.rotation = Quaternion.Slerp(transform.rotation, q, 1 - Mathf.Exp(-7 * dt)); }
        /// <summary>Vỗ cánh quanh trục dọc thân; nhanh = 0 thì xoè cánh lượn</summary>
        void Vo(float nhanh, float goc)
        {
            float a = nhanh > 0 ? Mathf.Sin((Time.time + pha) * nhanh) * goc + 6 : 7; var cha = canhT.parent; var truc = cha.InverseTransformDirection(transform.forward);
            canhT.localRotation = Quaternion.AngleAxis(a, truc) * q0T; canhP.localRotation = Quaternion.AngleAxis(-a, truc) * q0P;
        }

        /// <summary>Cả đàn cho một hòn đảo: vài con lượn trên cao, vài con đậu rải trên cát</summary>
        public static List<HaiAu> Dan(GameObject mau, Transform cha, Vector3 giua, int bay, IEnumerable<Vector3> choDau, Transform nguoi, float to = 1.35f)
        {
            var ds = new List<HaiAu>(); var r = new System.Random(7); HaiAu Moi() { var c = Instantiate(mau, cha).GetComponent<HaiAu>(); c.transform.localScale = Vector3.one * to; ds.Add(c); return c; }
            for (int i = 0; i < bay; i++) { var c = Moi(); var tam = giua + new Vector3(r.Next(-26, 27), 0, r.Next(-22, 23)); c.Luon(tam, 9 + r.Next(14), 11 + r.Next(9), 6 + r.Next(3)); c.transform.position = tam + Vector3.up * 14; }
            foreach (var p in choDau) { var c = Moi(); c.DauO(p, r.Next(360)); c.so = nguoi; }
            return ds;
        }
    }
}
