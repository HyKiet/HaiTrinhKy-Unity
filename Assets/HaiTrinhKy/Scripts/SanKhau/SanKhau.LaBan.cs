using System;
using System.Linq;
using UnityEngine;

namespace HTK
{
    /// <summary>Màn mở đầu: la bàn đồng trên bàn, đặt đủ ba mảnh thì bánh răng quay, mặt bàn tách ra và sa bàn dâng lên.</summary>
    public partial class SanKhau
    {
        const float RangGiay = 1.5f, ChimGiay = .7f, MoTruoc = RangGiay + ChimGiay;
        Transform lb, kim, trien, vanh; Transform[] rang, khe, manh; Vector3 lbGoc; Vector3[] manhNha; Quaternion kimGoc, trienGoc, vanhGoc; Quaternion[] rangGoc; Transform napT, napP; Vector3 napTGoc, napPGoc; MeshRenderer khoiSang, songLB; Transform[] dom;
        readonly int[] manhO = { -1, -1, -1 }; readonly float[] bayLuc = new float[3]; readonly Vector3[] bayTu = new Vector3[3]; int cam_ = -1, saiManh = -1, saiKhe; float saiLuc = -9, dongHo = 99, rangGoc_; bool choManh, daNut, daChim, luotLen; float saBanY; Vector3 toiTam; float toiXa; readonly MeshRenderer[] quangKhe = new MeshRenderer[3]; readonly float[] datLuc = { -9, -9, -9 }; bool keoManh; Vector2 keoTu;
        /// <summary>Sai một mảnh / vừa đặt đúng một mảnh / sa bàn đã dâng xong</summary>
        public Action<int> LaBanSai; public Action LaBanDung, LaBanMo;
        public int SoManh => manhO.Count(x => x >= 0);
        public bool SaBanDaLen => !choManh && dongHo >= 2.11f;
        /// <summary>Máy quay còn sát la bàn thì chưa hiện nhãn đảo</summary>
        bool DiemThap => laBan.gameObject.activeSelf && dongHo < 2.4f;

        void DungLaBan()
        {
            lb = laBan["LaBan"]; lbGoc = lb.localPosition; kim = laBan["LaBan_Kim"]; trien = laBan["LaBan_Trien"]; vanh = laBan["LaBan_Vanh"]; rang = Enumerable.Range(0, 3).Select(i => laBan["LaBan_Rang" + i]).ToArray(); khe = Enumerable.Range(0, 3).Select(i => laBan["LaBan_Khe" + i]).ToArray(); manh = Enumerable.Range(0, 3).Select(i => laBan["LaBan_Manh" + i]).ToArray();
            foreach (var x in rang.Concat(khe).Concat(manh).Append(kim).Append(trien).Append(vanh)) x.SetParent(lb, true);
            kimGoc = kim.localRotation; trienGoc = trien.localRotation; vanhGoc = vanh.localRotation; rangGoc = rang.Select(r => r.localRotation).ToArray(); manhNha = manh.Select(m => m.localPosition).ToArray(); napT = laBan["NapTrai"]; napP = laBan["NapPhai"]; napTGoc = napT.localPosition; napPGoc = napP.localPosition;
            khoiSang = Hinh.Tao("KheSang", Hinh.Hop, vatMo, Web.Mau("#ffe3a0", 0), laBan.transform); khoiSang.transform.localPosition = Vector3.up * .13f; songLB = Hinh.Tao("Song", Hinh.Vong(.98f), vatMo, Web.Mau("#ffe7a1", 0), lb); songLB.transform.localPosition = Vector3.up * .22f;
            for (int i = 0; i < 3; i++) { var q = quangKhe[i] = Hinh.Tao("QuangKhe", Hinh.Tam, vatQuang, Color.white, lb); q.transform.localPosition = khe[i].localPosition + Vector3.up * .054f; q.transform.localRotation = Quaternion.Euler(90, 0, 0); q.transform.localScale = Vector3.one * .78f; }
            dom = Enumerable.Range(0, 90).Select(i => { var d = Hinh.Tao("Dom", Hinh.Cau, vatMo, Web.Mau("#ffd98a"), laBan.transform).transform; d.localScale = Vector3.one * .035f; return d; }).ToArray();
        }
        /// <summary>cho: la bàn chờ đặt mảnh; không thì mở sẵn, sa bàn đã ở trên bàn</summary>
        public void MoLaBan(bool cho)
        {
            Array.Fill(manhO, -1); cam_ = -1; saiManh = -1; choManh = cho; daNut = daChim = false; dongHo = cho ? -MoTruoc : 99; laBan.Hien(cho); luotLen = cho; rangGoc_ = 0;
            for (int i = 0; i < 3; i++) { manh[i].localPosition = manhNha[i]; manh[i].localRotation = Quaternion.identity; } DatSaBanY(cho ? -1.4f : 0); foreach (var d in dom) d.gameObject.SetActive(false); Array.Fill(datLuc, -9); keoManh = false; may.GiuVat = cho ? GiuManh : null; may.KeoVat = null; may.ThaVat = ThaManh;
            if (!cho) return; var f = ND.G["archipelago"]["FOCUS"]["center"]; toiTam = new(f["x"].F, SEA, f["z"].F); toiXa = f["dist"].F; may.khoa = true; may.Dat(TamLaBan, .7f, .6f, GanLaBan);
        }
        const float GanLaBan = 5.1f; static readonly Vector3 TamLaBan = new(Mathf.Sin(.7f) * .4f, .06f, Mathf.Cos(.7f) * .4f);
        /// <summary>Khe đang được trỏ tới, -1 nếu không</summary>
        public int KheDangTro { get { if (!choManh || !may.TrenCanh && !keoManh) return -1; var r = Tia(may.Chuot); for (int s = 0; s < 3; s++) if (Gan(r, khe[s].position, .19f)) return s; return -1; } }
        public bool KheDaDat(int s) => manhO.Contains(s);
        // Kéo mảnh đồng thả vào khe; nhấp mà không kéo thì là cầm lên, rồi nhấp khe
        bool GiuManh(Vector2 p) { if (!choManh) return false; var r = Tia(p); for (int i = 0; i < 3; i++) if (manhO[i] < 0 && Gan(r, manh[i].position, .19f)) { ChonManh(i); keoManh = cam_ == i; keoTu = p; return true; } return false; }
        void ThaManh() { if (!keoManh) return; keoManh = false; if (Vector2.Distance(keoTu, may.Chuot) < 8) return; int s = KheDangTro; if (s >= 0 && !manhO.Contains(s)) DatVaoKhe(s); else cam_ = -1; }
        void DatSaBanY(float y) { saBanY = y; saBan.transform.localPosition = Vector3.up * y; }

        public Vector3 ChoManh(int i) => manh[i].position; public Vector3 ChoKhe(int i) => khe[i].position; public bool ManhDaDat(int i) => manhO[i] >= 0; public int ManhDangCam => cam_; public bool ChoDatManh => choManh;
        static bool Gan(Ray r, Vector3 p, float bk) { float t = Vector3.Dot(p - r.origin, r.direction); return Vector3.Distance(r.GetPoint(t), p) < bk; }
        bool NhapLaBan(Vector2 p)
        {
            if (!choManh) return false; var r = Tia(p);
            for (int i = 0; i < 3; i++) if (manhO[i] < 0 && Gan(r, manh[i].position, .19f)) { ChonManh(i); return true; }
            for (int s = 0; s < 3; s++) if (Gan(r, khe[s].position, .19f)) { DatVaoKhe(s); return true; }
            return true;
        }
        public void ChonManh(int i) { if (!choManh || manhO[i] >= 0) return; am.Sfx("click"); cam_ = cam_ == i ? -1 : i; }
        public void DatVaoKhe(int s)
        {
            if (!choManh || cam_ < 0 || manhO.Contains(s)) return; var c = ND.G["intro"]["COMPASS"]; int i = cam_; cam_ = -1;
            if (c["slots"][s]["accepts"].S != c["items"][i]["id"].S) { saiManh = i; saiKhe = s; saiLuc = Time.time; am.Sfx("bad"); LaBanSai?.Invoke(i); return; }
            am.Sfx("stamp"); Gan(i, s); LaBanDung?.Invoke(); if (SoManh == 3) MoKhoa();
        }
        void Gan(int i, int s) { manhO[i] = s; datLuc[s] = Time.time + .5f; bayLuc[i] = Time.time; bayTu[i] = manh[i].localPosition; }
        public void HaiAuDatHet() { var c = ND.G["intro"]["COMPASS"]; for (int i = 0; i < 3; i++) if (manhO[i] < 0) for (int s = 0; s < 3; s++) if (c["slots"][s]["accepts"].S == c["items"][i]["id"].S) Gan(i, s); LaBanDung?.Invoke(); MoKhoa(); }
        void MoKhoa() { if (!choManh) return; choManh = false; am.Sfx("gear", 1, .5f); }

        void KhungLaBan()
        {
            if (!laBan.gameObject.activeSelf) return; float now = Time.time, dt = Mathf.Min(Time.deltaTime, .18f), truoc = dongHo; if (!choManh) dongHo += dt; float t = dongHo;
            float mo = choManh ? 0 : Mathf.Clamp01((t + MoTruoc) / RangGiay), chim = choManh ? 0 : Mathf.Clamp01((t + ChimGiay) / ChimGiay), em = mo * mo * (3 - 2 * mo);
            if (!choManh && !daChim && chim > 0) { daChim = true; am.Sfx("thud", 1, .7f); }
            lb.gameObject.SetActive(chim < 1); lb.localPosition = lbGoc + Vector3.up * (.11f * Mathf.Pow(Mathf.Sin(mo * Mathf.PI), 2) - chim * chim * .37f); lb.localScale = Vector3.one * (1 - chim * chim * .98f);
            float xoay = 720 * em + Mathf.Sin(now * 1.7f) * 6.9f * (1 - mo); kim.localRotation = Quaternion.Euler(0, -xoay, 0) * kimGoc; trien.localRotation = Quaternion.Euler(0, em * 135, 0) * trienGoc; rangGoc_ += dt * 183 * mo; vanh.localRotation = Quaternion.Euler(0, rangGoc_ * .35f, 0) * vanhGoc; for (int i = 0; i < 3; i++) rang[i].localRotation = Quaternion.Euler(0, (i % 2 == 0 ? -1 : 1) * rangGoc_ * 1.6f, 0) * rangGoc[i];
            float so = Mathf.Clamp01((mo - .32f) * 1.5f); songLB.transform.localScale = Vector3.one * (.36f + so * 1.74f); songLB.material.SetColor("_BaseColor", Web.Mau("#ffe7a1", .85f * Mathf.Sin(so * Mathf.PI)));
            for (int s = 0; s < 3; s++)
            {
                var q = quangKhe[s].material; bool co = manhO.Contains(s); float d = now - datLuc[s], bung = d > 0 && co ? Mathf.Exp(-d * 2.2f) : 0; q.SetFloat("_Rong", .56f); q.SetFloat("_Tia", bung); q.SetFloat("_Loang", d is > 0 and < .9f && co ? .3f + .7f * d / .9f : 0);
                q.SetFloat("_Manh", choManh ? co ? (d > 0 ? .22f + 1.2f * bung : 0) : cam_ >= 0 ? .55f + .25f * Mathf.Sin(now * 4) + (KheDangTro == s ? .7f : 0) : .10f : .3f * (1 - mo));
            }
            for (int i = 0; i < 3; i++)
            {
                var m = manh[i];
                if (manhO[i] >= 0) { var den = khe[manhO[i]].localPosition + Vector3.up * .034f; float u = Mathf.Clamp01((now - bayLuc[i]) / .56f), k = u * u * (3 - 2 * u), cung = Mathf.Sin(k * Mathf.PI); m.localPosition = Vector3.Lerp(bayTu[i], den, k) + new Vector3(-(i - 1) * .115f, .39f, 0) * cung; m.localRotation = Quaternion.Euler(22 * cung, 0, (i == 0 ? 18 : -18) * cung); continue; }
                var dich = manhNha[i]; if (cam_ == i) { dich.y += .14f + Mathf.Sin(now * 3) * .02f; if (keoManh && Vector2.Distance(keoTu, may.Chuot) >= 8 && TrenMat(may.Chuot, .42f) is { } tro) { dich = lb.InverseTransformPoint(Web.T3(tro)); dich.y = .36f; } } float sai = saiManh == i ? now - saiLuc : 9; if (sai < .7f) { float k = Mathf.Sin(sai / .7f * Mathf.PI) * .55f; dich = Vector3.Lerp(manhNha[i], khe[saiKhe].localPosition, k); dich.y = manhNha[i].y + k * .5f; }
                float xa = Vector2.Distance(new(dich.x, dich.z), new(m.localPosition.x, m.localPosition.z)); var p = m.localPosition; p.x = Web.Bam(p.x, dich.x, 9, dt); p.z = Web.Bam(p.z, dich.z, 9, dt); p.y = Web.Bam(p.y, dich.y + Mathf.Min(.35f, xa * .4f), 12, dt); m.localPosition = p; m.localRotation = Quaternion.Euler(0, 0, sai < .7f ? Mathf.Sin(sai * 40) * 11 * (1 - sai / .7f) : 0);
            }
            if (choManh) return;
            if (!daNut && t >= 0) { daNut = true; am.Sfx("rise"); }
            float rung = t is > 0 and < 1.3f ? Mathf.Min(1, t / .36f) * .008f * Mathf.Sin(70 * t) : 0, moNap = Web.Em((t - .36f) / 1);
            napT.localPosition = napTGoc + new Vector3(1.4f * moNap + rung, -.35f * moNap, 0); napP.localPosition = napPGoc + new Vector3(-1.4f * moNap - rung, -.35f * moNap, 0); napT.localRotation = Quaternion.Euler(0, 0, 65.9f * moNap); napP.localRotation = Quaternion.Euler(0, 0, -65.9f * moNap);
            float l = Mathf.Clamp01((t - .28f) / 1.48f); DatSaBanY(-1.4f * Mathf.Pow(1 - l, 3) * (1 + 3 * l) + .052f * Mathf.Pow(Mathf.Sin(l * Mathf.PI), 2));
            float dai = Mathf.Clamp01(t / .36f), mat = 1 - Mathf.Clamp01((t - 1) / 1.4f); khoiSang.transform.localScale = new(.03f + moNap * 2.8f, .01f, 8.6f * dai); khoiSang.material.SetColor("_BaseColor", Web.Mau("#ffe3a0", t < 0 ? 0 : .9f * mat * (1 - moNap * .75f)));
            float sang = Mathf.Clamp01((t - .22f) / .4f) * (1 - Mathf.Clamp01((t - 2.4f) / 1.2f));
            for (int i = 0; i < dom.Length; i++) { dom[i].gameObject.SetActive(sang > .01f); if (sang <= .01f) continue; float doi = Mathf.Max(0, t - .216f - (Mathf.Sin(i * 7.9f) * .5f + .5f) * .9f), v = .6f + (Mathf.Sin(i * 13.1f) * .5f + .5f) * 1.6f; dom[i].localPosition = new(-(Mathf.Sin(i * 91.7f) * .25f + Mathf.Sin(doi * 3 + i) * .12f * doi), SEA + .15f + doi * v, Mathf.Sin(i * 37.3f) * 4.2f); dom[i].localScale = Vector3.one * (doi > 0 ? .035f * sang : 0); }
            if (luotLen)
            {
                float f = t + MoTruoc, day = Web.Em(f / MoTruoc), k = Web.Em((f - RangGiay + .24f) / (3.4f + ChimGiay + .24f)); may.Dat(Vector3.Lerp(TamLaBan, toiTam, k), .7f + Mathf.Sin(k * Mathf.PI) * .32f, Mathf.Lerp(.6f, .95f, k), Mathf.Lerp(GanLaBan * (1 - .07f * day), toiXa, 1 - (1 - k) * (1 - k)));
                if (f >= MoTruoc + 3.4f) { luotLen = false; may.khoa = false; daToi = false; }
            }
            if (truoc < 2.11f && t >= 2.11f) LaBanMo?.Invoke();
            if (t > 3.8f) { laBan.Hien(false); DatSaBanY(0); }
        }
    }
}
