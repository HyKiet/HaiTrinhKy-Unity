using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Đêm mở đầu ở Phòng Lưu trữ, hai đoạn phim nối liền nhau.
    /// VaoPhong: khuya, bão tới gần, thực tập sinh đi quét tài liệu rồi thấy cuốn Sổ cũ. Tat: sét đánh, đèn tắt từng ngọn, lần tìm đèn pin rồi chuyển sang góc nhìn thứ nhất.
    /// </summary>
    public partial class MatDien
    {
        readonly SanKhau sk; readonly PhongLuuTru P; readonly List<MocMay> may = new(); float t, chop, rung; int tieng; GameObject quet; Light denQuet;
        // Chỗ đứng (tọa độ phòng): trước máy quét, trước cuốn sổ trên bàn
        static readonly Vector3 ChoAnh = new(-.82f, 0, -.35f), ChoQuet = new(1.12f, 0, -2.74f), ChoDoc = new(-.62f, 0, .16f);
        /// <summary>Góc máy cuối đoạn VaoPhong và đầu đoạn Tat: bên kia bàn, nhìn thấy mặt người đọc và cuốn sổ</summary>
        static MocMay GocDoc(float luc) => new(luc, new(-.28f, 1.42f, 2.42f), new(-.58f, 1.16f, .30f), 40);
        public MatDien(SanKhau sk) { this.sk = sk; P = sk.phong; }

        static float M(float a, float b, float x) => Mathf.SmoothStep(0, 1, (x - a) / (b - a));
        /// <summary>Tia chớp lóe hai nhịp rồi tắt</summary>
        internal static float Loe(float t, float luc) { float x = t - luc; return x < 0 || x > .9f ? 0 : x < .07f ? 1 : x < .13f ? .25f : Mathf.Exp(-(x - .13f) * 6.5f) * .9f; }
        void Tieng(params (float luc, string id, float to, float nhip)[] ds) { while (tieng < ds.Length && t >= ds[tieng].luc) { var d = ds[tieng++]; sk.am.Sfx(d.id, d.to, d.nhip); } }
        float Buoc() => Mathf.Min(Time.deltaTime, .05f * Mathf.Max(1, Time.timeScale));
        void May(Camera c) => MocMay.Dat(c, t, may, .004f + rung);

        // ---------- Đoạn 1: khuya ở phòng ----------
        public const float DaiVao = 13.2f;
        public IEnumerator VaoPhong(KhungPhim k)
        {
            var c = sk.may.Cam; bool tuHoSo = sk.TenNen == "hoSo"; var dau = tuHoSo ? MocMay.Tu(c, 0, 3.2f) : new MocMay(0, new(.25f, 1.5f, -3.45f), new(.3f, 1.22f, 0), 44);
            sk.Mo(San.Phong, "phong"); P.Bao(true); may.Clear(); may.AddRange(new[] { dau, new(3.0f, new(-2.75f, 1.95f, -1.25f), new(2.5f, 1.15f, -1.75f), 50), new(5.4f, new(-.85f, 1.60f, -1.62f), new(1.22f, 1.16f, -3.20f), 40), new(7.4f, new(-.80f, 1.60f, -1.68f), new(1.18f, 1.16f, -3.10f), 40), new(9.5f, new(-2.65f, 1.70f, -.75f), new(-.55f, 1.18f, .35f), 44), new(11.4f, new(-2.15f, 1.60f, 1.75f), new(-.60f, 1.14f, .45f), 42), GocDoc(DaiVao) });
            t = 0; tieng = 0; P.Phim(May); P.DatNguoi(true, ChoAnh, 158); var ng = P.nguoi; float nhanhCu = ng.speed; ng.speed = 1.55f; MayQuet(true); var loi = ND.CacCau(ND.G["phim"]["matDien"]); var chu = new List<(float, float, Cau)> { (.9f, 4.5f, loi[0]), (5.0f, 7.9f, loi[1]), (9.7f, 12.9f, loi[2]) };
            int buoc = 0; float xoay = 0;
            while (t < DaiVao && !k.Nhanh)
            {
                t += Buoc(); k.Theo(t, chu); chop = Loe(t, 2.7f) * .75f; sk.DatDen(Web.T3(new Vector3(-1.5f, 2.1f, -2.6f)), Web.Mau("#ffe2b8"), 2.2f * (tuHoSo ? 1 - M(0, 1.6f, t) : 0)); sk.PhaPhong("phong", "phongToi", 0, chop); Quet(t, 1);
                Tieng((.05f, "paper", .5f, 1), (3.5f, "thunder", .28f, 1), (4.4f, "gear", .22f, .8f), (10.9f, "paper", .8f, 1));
                if (buoc == 0 && t > .45f) { buoc = 1; ng.GoTo(ChoQuet, .12f); }
                if (buoc == 1 && t > 1 && (!ng.Walking || t > 4.2f)) { buoc = 2; ng.Cancel(); xoay = ng.transform.eulerAngles.y; ng.rig.dang.Lam(DangLam.Kieu.Cui, .25f); }
                if (buoc == 2) ng.Quay(Quaternion.Euler(0, xoay = Mathf.MoveTowardsAngle(xoay, 172, 260 * Time.deltaTime), 0));
                if (buoc == 2 && t > 7.0f) { buoc = 3; ng.rig.dang.Lam(DangLam.Kieu.Khong); ng.GoTo(ChoDoc, .1f); }
                if (buoc == 3 && t > 7.4f && (!ng.Walking || t > 10.6f)) { buoc = 4; ng.Cancel(); xoay = ng.transform.eulerAngles.y; ng.rig.dang.Lam(DangLam.Kieu.Cui, .55f); }
                if (buoc == 4) ng.Quay(Quaternion.Euler(0, xoay = Mathf.MoveTowardsAngle(xoay, 0, 260 * Time.deltaTime), 0));
                yield return null;
            }
            t = DaiVao; ng.speed = nhanhCu; DungDoc(); chop = 0; sk.PhaPhong("phong", "phongToi", 0);
        }
        /// <summary>Thực tập sinh đứng cúi đọc sổ, tư thế nối giữa hai đoạn</summary>
        void DungDoc() { var ng = P.nguoi; P.DatNguoi(true, ChoDoc, 0); ng.Quay(Quaternion.identity); ng.rig.dang.Lam(DangLam.Kieu.Cui, .55f); }

        /// <summary>Đèn pin nằm trong lòng bàn tay phải, chĩa về phía ngam. Gọi sau khi đã đặt xong tư thế tay.</summary>
        void CamDen(Rig r, Vector3 ngam)
        {
            var h = r.Bone("HandR").position; var long_ = h + (h - r.Bone("ForeR").position).normalized * .075f; var q = Quaternion.LookRotation(ngam - long_); P.denPinTay.SetPositionAndRotation(long_ + q * new Vector3(0, 0, .03f), q); // chỗ tay nắm trên thân đèn lùi về sau tâm 3 cm
        }

        // ---------- Đoạn 2: mất điện ----------
        const float LucSet = 1.75f, LucTat = 3.35f, LucNoi = 4.0f; float lucBat = 8, dai = 9;
        public IEnumerator Tat(KhungPhim k, IReadOnlyList<Cau> loi)
        {
            var c = sk.may.Cam; P.Bao(true); may.Clear(); float noi = Mathf.Max(3.9f, loi.Sum(x => KhungPhim.DocXong(x.chu))); lucBat = LucNoi + noi; dai = lucBat + .62f;
            may.AddRange(new[] { GocDoc(0), new(LucSet + .1f, new(-.02f, 1.62f, 2.72f), new(-.30f, 1.12f, -.2f), 50), new(LucTat, new(.10f, 1.72f, 2.95f), new(-.32f, 1.14f, -.4f), 52), new(lucBat - .7f, new(.02f, 1.58f, 2.30f), new(-.55f, 1.18f, .1f), 40), new(dai, new(-.18f, 1.48f, 1.55f), new(-.58f, 1.20f, .15f), 40) });
            t = 0; tieng = 0; P.Phim(May); DungDoc(); MayQuet(true); var ng = P.nguoi; var chu = KhungPhim.Xep(LucNoi, loi); float nhinNgang = 0, nhinLen = 0; var pin = P.denPinTay;
            ng.rig.them = r =>
            {
                if (Mathf.Abs(nhinNgang) + Mathf.Abs(nhinLen) > .001f) r.Pha("Head", 1, nhinLen, nhinNgang); float len = Mathf.SmoothStep(0, 1, (t - lucBat + .75f) / .6f); if (len <= 0) return; // nhấc đèn pin lên ngang ngực, chĩa về phía ống kính
                r.Voi("R", ng.transform.position + new Vector3(.20f, 1.10f, .34f), new Vector3(.5f, -.8f, -.4f), len); if (!pin.gameObject.activeSelf) pin.gameObject.SetActive(true); CamDen(r, Vector3.Lerp(ng.transform.position + new Vector3(.2f, .6f, 1.2f), c.transform.position, len));
            };
            // Mỗi ngọn: bắt đầu chập chờn lúc nào, tắt hẳn lúc nào
            var tat = new (float chap, float tat)[P.den.Length]; tat[0] = (1.95f, 3.10f); tat[1] = (1.85f, 2.35f); tat[2] = (1.90f, 2.70f); tat[3] = (2.1f, 2.9f); for (int i = 4; i < tat.Length; i++) tat[i] = (2.0f, 2.52f + .12f * (i - 4)); bool het = false; MeshRenderer loaDen = null;
            while (t < dai && !k.Nhanh)
            {
                t += Buoc(); k.Theo(t, chu); chop = Mathf.Max(Loe(t, LucSet), Loe(t, LucTat + 1.7f) * .6f); rung = .03f * M(LucSet, LucSet + .1f, t) * (1 - M(LucSet + .2f, LucSet + 1.1f, t));
                Tieng((.35f, "thunder", .22f, .7f), (LucSet + .16f, "thunder", 1, 1), (2.35f, "click", .8f, .7f), (2.70f, "click", .8f, .62f), (3.10f, "thud", .8f, .55f), (LucTat + 2.5f, "thunder", .3f, .75f), (lucBat - 1.5f, "paper", .35f, .7f), (lucBat - .8f, "thud", .25f, 1.3f), (lucBat, "click", 1, 1));
                float con = 0; for (int i = 0; i < tat.Length; i++) { var (a, b) = tat[i]; float s = t < a ? 1 : t >= b ? 0 : Mathf.PerlinNoise(t * 19, i * 7) > .42f ? .55f + .45f * Mathf.PerlinNoise(t * 31, i) : .06f; if (!het) P.Sang(i, s); if (i < 3) con += s / 3; }
                if (!het) { P.ManHinh(t < 2.95f ? 1 : Mathf.Clamp01(1 - (t - 2.95f) / .3f)); Quet(t, t < 2.95f ? 1 : Mathf.Clamp01(1 - (t - 2.95f) / .4f), 2.95f); sk.PhaPhong("phong", "phongToi", 1 - Mathf.Lerp(con, 1, 0), chop); if (t > LucTat) { het = true; P.DatDen(false); MayQuet(false); } } else sk.PhaPhong("phong", "phongToi", .90f, chop);
                // Giật mình ngẩng lên nhìn cửa sổ, rồi nhìn máy quét, rồi cúi xuống lần tìm đèn pin
                if (t > LucSet + .12f && t < lucBat - 2.2f) ng.rig.dang.Lam(DangLam.Kieu.Khong); else if (t >= lucBat - 2.2f && t < lucBat - .5f) ng.rig.dang.Lam(DangLam.Kieu.Xep, .28f + .12f * Mathf.Sin(t * 6)); else if (t >= lucBat - .5f) ng.rig.dang.Lam(DangLam.Kieu.Cui, 0);
                float muonNgang = t < LucSet + .12f ? 0 : t < LucTat + .9f ? .85f : t < lucBat - 2.2f ? -.55f * Mathf.Sin((t - LucTat) * 1.5f) : 0, muonLen = t < LucSet + .12f || t > lucBat - 2.2f ? 0 : -.12f; float n = 1 - Mathf.Exp(-7 * Time.deltaTime); nhinNgang = Mathf.Lerp(nhinNgang, muonNgang, n); nhinLen = Mathf.Lerp(nhinLen, muonLen, n);
                // Đèn pin bật, rọi thẳng vào ống kính rồi loá trắng: nối sang góc nhìn thứ nhất
                if (t >= lucBat)
                {
                    float u = (t - lucBat) / (dai - lucBat); if (!loaDen) { loaDen = Hinh.Tao("LoaDen", Hinh.Tam, sk.vatQuang, Color.white, P.transform); loaDen.material.SetColor("_Mau", new Color(1.6f, 1.35f, .95f)); loaDen.material.SetFloat("_Tia", .3f); } var tay = pin.TransformPoint(0, 0, .13f); loaDen.transform.position = Vector3.MoveTowards(tay, c.transform.position, .25f); loaDen.transform.rotation = c.transform.rotation; loaDen.transform.localScale = Vector3.one * Mathf.Lerp(.5f, 6, u * u); loaDen.material.SetFloat("_Manh", Mathf.Lerp(1, 3, u)); k.Loa(M(.35f, 1, u), Web.Mau("#fff1d2"));
                }
                yield return null;
            }
            if (loaDen) Object.Destroy(loaDen.gameObject); pin.gameObject.SetActive(false); ng.rig.them = null; ng.rig.dang.Lam(DangLam.Kieu.Khong); if (k.Nhanh) sk.am.Sfx("click"); MayQuet(false); P.DatDen(false); sk.PhaPhong("phong", "phongToi", 1);
        }

        // ---------- Đoạn 3: ba con số bay vào la bàn ----------
        /// <summary>Ba con số trong tủ kính tan thành ba đốm sáng, bay một vòng qua phòng rồi xoáy xuống la bàn trên bàn. Khung cuối trùng góc máy lúc la bàn mở (SanKhau.MoLaBan) nên hai cảnh nối liền trong một ánh vàng.</summary>
        public IEnumerator SoVaoLaBan(KhungPhim k)
        {
            const float Bay = 2.7f, Xoay = 1.15f, Dai = 5.5f; var c = sk.may.Cam; may.Clear(); may.AddRange(new[] { MocMay.Tu(c, 0, 3.6f), new(1.0f, new(0, 1.60f, -.55f), new(0, 1.35f, 3.1f), 46), new(2.7f, new(1.05f, 1.86f, -.30f), new(.05f, 1.12f, 1.55f), 46), new(4.2f, new(.40f, 1.80f, .06f), new(.01f, .88f, .95f), 38), new(Dai, new(0, 1.710f, .261f), new(0, .802f, .882f), 30) });
            t = 0; tieng = 0; P.Phim(May); P.DatNguoi(false, new Vector3(0, 0, -1.6f), 0); var tam = P.Do("LaBanKy").position + Vector3.up * .11f; var goc = new GameObject("SoBay").transform; goc.SetParent(P.transform, false); var bui = BuiVang.Tao(sk, goc, new Color(1.6f, 1.05f, .42f)); var dom = new MeshRenderer[3]; var den = new Light[3]; var tu = new Vector3[3]; var roi = new bool[3];
            for (int i = 0; i < 3; i++) { tu[i] = P.so[i].transform.position; dom[i] = Hinh.Tao("DomSo", Hinh.Tam, sk.vatQuang, Color.white, goc); dom[i].material.SetColor("_Mau", new Color(1.7f, 1.15f, .5f)); dom[i].material.SetFloat("_Tia", .5f); den[i] = new GameObject("Den", typeof(Light)).GetComponent<Light>(); den[i].transform.SetParent(dom[i].transform, false); den[i].type = LightType.Point; den[i].color = Web.Mau("#FFC060"); den[i].range = 2.4f; den[i].shadows = LightShadows.None; dom[i].gameObject.SetActive(false); }
            var vong = Hinh.Tao("VongSang", Hinh.Tam, sk.vatQuang, Color.white, goc); vong.transform.position = tam + Vector3.down * .04f; vong.transform.rotation = Quaternion.Euler(90, 0, 0); vong.transform.localScale = Vector3.one * .62f; vong.material.SetColor("_Mau", new Color(1.5f, .95f, .38f)); vong.material.SetFloat("_Rong", .55f); vong.material.SetFloat("_Tia", .4f); float dem = 0;
            while (t < Dai && !k.Nhanh)
            {
                float dt = Buoc(); t += dt; dem += dt * 60; int phun = (int)dem; dem -= phun; float gom = 0; sk.PhaPhong("phong", "phongToi", .96f); Tieng((.45f, "rise", .55f, 1), (.5f, "pop", .6f, .8f), (.78f, "pop", .6f, .9f), (1.06f, "pop", .6f, 1), (3.3f, "wave", .35f, 1), (4.35f, "gear", .35f, 1.2f));
                for (int i = 0; i < 3; i++)
                {
                    float s = t - .5f - i * .28f; if (s < 0) continue; if (!dom[i].gameObject.activeSelf) { dom[i].gameObject.SetActive(true); P.so[i].Dat(false); bui.Phun(tu[i], 46, .16f, Vector3.back * .3f, .9f, .016f, 1.1f); }
                    // Bay vòng cung ra giữa phòng rồi nhập vào vòng xoáy trên la bàn, vòng nhỏ dần và chúc xuống
                    float u = Mathf.Clamp01(s / Bay), e = u * u * (3 - 2 * u), v = Mathf.Clamp01((s - Bay) / Xoay), g = i * 2.094f + 1.2f + (s - Bay) * 5.2f, r = .34f * (1 - v * v * .96f); var vao = tam + new Vector3(Mathf.Cos(g) * r, .46f * (1 - v * v), Mathf.Sin(g) * r); var g1 = tu[i] + new Vector3((i - 1) * .45f, .75f, -1.7f); var g2 = tam + new Vector3((i - 1) * -.9f, 1.05f, -.35f); float w = 1 - e;
                    var p = u < 1 ? w * w * w * tu[i] + 3 * w * w * e * g1 + 3 * w * e * e * g2 + e * e * e * vao : vao; dom[i].transform.position = p; dom[i].transform.rotation = c.transform.rotation; float co = Mathf.SmoothStep(0, 1, s / .3f) * (1 - .55f * v); dom[i].transform.localScale = Vector3.one * (.34f * co * (1 + .10f * Mathf.Sin(t * 14 + i * 2))); dom[i].material.SetFloat("_Manh", 1.7f); den[i].intensity = 1.0f * co; if (phun > 0) bui.Phun(p, phun * 2, .018f, Vector3.zero, .10f, .010f, .85f, -.12f);
                    if (v >= 1 && !roi[i]) { roi[i] = true; dom[i].gameObject.SetActive(false); bui.Phun(tam, 40, .05f, Vector3.up * .5f, .9f, .012f, .8f, -.6f); sk.am.Sfx("click", .8f, 1 + .12f * i); } if (roi[i]) gom += 1f / 3;
                }
                vong.material.SetFloat("_Manh", .25f + 1.6f * gom + .15f * Mathf.Sin(t * 5)); vong.material.SetFloat("_Loang", t > 4.7f ? Mathf.Clamp01((t - 4.7f) / .8f) : 0); k.Loa(M(4.85f, Dai - .05f, t), Web.Mau("#ffd790")); yield return null;
            }
            Object.Destroy(goc.gameObject); k.Loa(1, Web.Mau("#ffd790"));
        }

        // ---------- Đoạn 4: có điện lại ----------
        /// <summary>Phòng tối, đèn chập chờn rồi sáng lại từng ngọn; cuốn sổ trên bàn tự sáng lên. Câu của thực tập sinh nói luôn trong phim.</summary>
        public IEnumerator CoDien(KhungPhim k, IReadOnlyList<Cau> loi)
        {
            const float LucNoi = 2.7f; float dai = LucNoi + Mathf.Max(4.6f, loi.Sum(x => KhungPhim.DocXong(x.chu))) + .2f; may.Clear(); may.AddRange(new MocMay[] { new(0, new(2.55f, 2.0f, 2.35f), new(-.6f, 1.05f, -.5f), 52), new(2.4f, new(1.35f, 1.75f, 2.75f), new(-.25f, 1.08f, .1f), 48), new(4.6f, new(-.05f, 1.50f, 2.62f), new(-.12f, 1.10f, .38f), 42), new(dai, new(-.28f, 1.36f, 2.12f), new(-.38f, 1.02f, .62f), 38) });
            t = 0; tieng = 0; P.Phim(May); P.DatNguoi(true, new Vector3(.38f, 0, .10f), 0); P.DatDen(false); P.Bao(true); var ng = P.nguoi; ng.Quay(Quaternion.identity); float ngang = 0, len = 0; ng.rig.them = r => r.Pha("Head", 1, len, ngang); var chu = KhungPhim.Xep(LucNoi, loi); var bat = new float[P.den.Length]; bat[1] = .95f; bat[2] = 1.40f; bat[0] = 1.95f; bat[3] = 2.25f; for (int i = 4; i < bat.Length; i++) bat[i] = 2.3f + .13f * (i - 4);
            var so = SoSang.Tao(sk, P); so.muc = 0;
            while (t < dai && !k.Nhanh)
            {
                t += Buoc(); k.Theo(t, chu); Tieng((.95f, "click", .9f, .8f), (1.0f, "thud", .35f, 1.5f), (1.40f, "click", .9f, .72f), (1.95f, "click", 1, .66f), (2.0f, "thud", .5f, 1.2f), (2.3f, "gear", .16f, .8f), (LucNoi + 1.5f, "rise", .55f, 1));
                float con = 0; for (int i = 0; i < bat.Length; i++) { float x = t - bat[i], s = x < 0 ? 0 : x < .5f ? Mathf.PerlinNoise(t * 24, i * 9) > .45f ? 1.15f : .08f : 1 + .25f * Mathf.Exp(-(x - .5f) * 6); P.Sang(i, s); if (i < 3) con += Mathf.Min(1, s) / 3; } P.ManHinh(Mathf.Clamp01((t - 2.35f) * 3)); sk.PhaPhong("phong", "phongToi", 1 - con);
                float n = 1 - Mathf.Exp(-6 * Time.deltaTime); bool thay = t > LucNoi + 1.5f; ngang = Mathf.Lerp(ngang, t < 1.2f ? .5f : t < 2 ? -.55f : thay ? -.75f : .1f, n); len = Mathf.Lerp(len, t < 2.6f ? -.22f : thay ? .25f : 0, n); so.muc = M(LucNoi + 1.3f, LucNoi + 2.8f, t); yield return null;
            }
            ng.rig.them = null; so.muc = 1; P.DatDen(true); P.Bao(false); sk.PhaPhong("phong", "phongToi", 0);
        }

        // ---------- Vạch sáng của máy quét ----------
        void MayQuet(bool co)
        {
            if (!co) { if (quet) Object.Destroy(quet); quet = null; return; } if (quet) return; if (P.transform.Find("VachQuet") is { } cu) { quet = cu.gameObject; denQuet = quet.GetComponentInChildren<Light>(true); return; } // đoạn trước để lại cho đoạn sau
            var r = Hinh.Tao("VachQuet", Hinh.Hop, sk.vatMo, Color.white, P.transform); r.transform.localScale = new(.016f, .008f, .23f); r.material.SetColor("_BaseColor", new Color(1.4f, 2.6f, 2.7f, 1)); quet = r.gameObject; denQuet = new GameObject("DenQuet", typeof(Light)).GetComponent<Light>(); denQuet.transform.SetParent(quet.transform, false); denQuet.type = LightType.Point; denQuet.range = 1.7f; denQuet.color = new Color(.55f, 1, .98f); denQuet.shadows = LightShadows.None;
        }
        void Quet(float t, float manh, float dung = 99)
        {
            if (!quet) return; float x = Mathf.PingPong(Mathf.Min(t, dung) * .30f, .34f); quet.transform.localPosition = new(1.28f + x, .912f, -3.46f); quet.SetActive(manh > .01f); denQuet.transform.localPosition = new(0, 14, 0); denQuet.intensity = .85f * manh * (.85f + .15f * Mathf.Sin(t * 40));
        }
    }
}
