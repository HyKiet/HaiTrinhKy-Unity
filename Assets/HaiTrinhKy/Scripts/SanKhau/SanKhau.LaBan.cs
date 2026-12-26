using System;
using System.Linq;
using UnityEngine;

namespace HTK
{
    /// <summary>Màn mở đầu: la bàn đồng trên bàn nghiên cứu, đặt đủ ba mảnh thì bánh răng quay, la bàn nhấc lên, cái bàn tách đôi và sa bàn dâng lên ở giữa.</summary>
    public partial class SanKhau
    {
        const float RangGiay = 2, NangGiay = .9f, MoTruoc = RangGiay + NangGiay, LoDau = 1.85f, LoGiay = 2.5f, MoXong = LoDau + LoGiay; // bánh răng quay, la bàn nhấc lên khỏi bàn; bàn tách đôi; rồi mực trên tấm hải đồ loang ra thành biển
        Transform lb, kim, trien, vanh; Transform[] rang, khe, manh; Vector3 lbGoc; Vector3[] manhNha; Quaternion kimGoc, trienGoc, vanhGoc; Quaternion[] rangGoc; BanMo ban; MeshRenderer khoiSang, songLB; BuiVang buiLB; float vaoLuc = -9; readonly bool[] manhRoi = new bool[3]; bool dangDong; Action dongXong; Transform datDao; static readonly int IdLo = Shader.PropertyToID("_Lo");
        readonly int[] manhO = { -1, -1, -1 }; readonly float[] bayLuc = new float[3]; readonly Vector3[] bayTu = new Vector3[3]; int cam_ = -1, saiManh = -1, saiKhe; float saiLuc = -9, dongHo = 99, rangGoc_; bool choManh, daNut, daNang, luotLen; float saBanY; Vector3 toiTam; float toiXa; readonly MeshRenderer[] quangKhe = new MeshRenderer[3]; readonly float[] datLuc = { -9, -9, -9 }; bool keoManh; Vector2 keoTu;
        /// <summary>Sai một mảnh / vừa đặt đúng một mảnh / sa bàn đã dâng xong</summary>
        public Action<int> LaBanSai; public Action LaBanDung, LaBanMo;
        public int SoManh => manhO.Count(x => x >= 0);
        public bool SaBanDaLen => !choManh && !dangDong && dongHo >= MoXong;
        /// <summary>Máy quay còn sát la bàn thì chưa hiện nhãn đảo</summary>
        bool DiemThap => laBan.gameObject.activeSelf && dongHo < MoXong + .2f;

        void DungLaBan()
        {
            lb = laBan["LaBan"]; lbGoc = lb.localPosition; kim = laBan["LaBan_Kim"]; trien = laBan["LaBan_Trien"]; vanh = laBan["LaBan_Vanh"]; rang = Enumerable.Range(0, 3).Select(i => laBan["LaBan_Rang" + i]).ToArray(); khe = Enumerable.Range(0, 3).Select(i => laBan["LaBan_Khe" + i]).ToArray(); manh = Enumerable.Range(0, 3).Select(i => laBan["LaBan_Manh" + i]).ToArray();
            foreach (var x in rang.Concat(khe).Concat(manh).Append(kim).Append(trien).Append(vanh)) x.SetParent(lb, true);
            kimGoc = kim.localRotation; trienGoc = trien.localRotation; vanhGoc = vanh.localRotation; rangGoc = rang.Select(r => r.localRotation).ToArray(); manhNha = manh.Select(m => m.localPosition).ToArray(); ban = phong.banSaBan.GetComponent<BanMo>();
            khoiSang = Hinh.Tao("KheSang", Hinh.Tam, vatQuang, Color.white, laBan.transform); khoiSang.transform.localRotation = Quaternion.Euler(90, 0, 0); khoiSang.material.SetFloat("_Tia", 0); khoiSang.material.SetColor("_Mau", new Color(2.6f, 1.6f, .62f)); songLB = Hinh.Tao("Song", Hinh.Tam, vatQuang, Color.white, lb); songLB.transform.localPosition = Vector3.up * .60f; songLB.transform.localRotation = Quaternion.Euler(90, 0, 0); songLB.transform.localScale = Vector3.one * 4.4f; songLB.material.SetFloat("_Tia", 0); songLB.material.SetFloat("_Rong", .3f); songLB.material.SetColor("_Mau", new Color(1.5f, 1f, .42f));
            for (int i = 0; i < 3; i++) { var q = quangKhe[i] = Hinh.Tao("QuangKhe", Hinh.Tam, vatQuang, Color.white, lb); q.transform.localPosition = khe[i].localPosition + Vector3.up * .054f; q.transform.localRotation = Quaternion.Euler(90, 0, 0); q.transform.localScale = Vector3.one * .70f; }
            buiLB = BuiVang.Tao(this, transform, new Color(1.6f, 1.15f, .5f)); datDao = saBan.transform.Find("DatDao");
        }
        /// <summary>cho: la bàn chờ đặt mảnh; không thì mở sẵn, sa bàn đã ở trên bàn</summary>
        public void MoLaBan(bool cho)
        {
            Array.Fill(manhO, -1); cam_ = -1; saiManh = -1; choManh = cho; daNut = daNang = false; dongHo = cho ? -MoTruoc : 99; laBan.Hien(cho); lb.gameObject.SetActive(true); luotLen = cho; rangGoc_ = 0;
            for (int i = 0; i < 3; i++) { manh[i].localPosition = manhNha[i]; manh[i].localRotation = Quaternion.identity; } MoBan(cho ? 0 : 1, cho ? 0 : 1); Array.Fill(datLuc, -9); dangDong = false; DatLo(cho ? 0 : 99); vaoLuc = cho ? Time.time : -9; Array.Fill(manhRoi, false); keoManh = false; may.GiuVat = cho ? GiuManh : null; may.KeoVat = null; may.ThaVat = ThaManh;
            if (!cho) return; var f = ND.G["archipelago"]["FOCUS"]["center"]; toiTam = new(f["x"].F, SEA, f["z"].F); toiXa = f["dist"].F; DungGocMo(); may.khoa = true; may.Dat(TamLaBan, 0, .6f, GanLaBan);
        }
        const float GanLaBan = 5.5f; static readonly Vector3 TamLaBan = new(0, .06f, .34f);
        /// <summary>Khe đang được trỏ tới, -1 nếu không</summary>
        public int KheDangTro { get { if (!choManh || !may.TrenCanh && !keoManh) return -1; var r = Tia(may.Chuot); for (int s = 0; s < 3; s++) if (Gan(r, khe[s].position, .21f)) return s; return -1; } }
        public bool KheDaDat(int s) => manhO.Contains(s);
        // Kéo mảnh đồng thả vào khe; nhấp mà không kéo thì là cầm lên, rồi nhấp khe
        bool DangRoi => Time.time < vaoLuc + 1.7f;
        bool GiuManh(Vector2 p) { if (!choManh || DangRoi) return false; var r = Tia(p); for (int i = 0; i < 3; i++) if (manhO[i] < 0 && Gan(r, manh[i].position, .19f)) { ChonManh(i); keoManh = cam_ == i; keoTu = p; return true; } return false; }
        void ThaManh() { if (!keoManh) return; keoManh = false; if (Vector2.Distance(keoTu, may.Chuot) < 8) return; int s = KheDangTro; if (s >= 0 && !manhO.Contains(s)) DatVaoKhe(s); else cam_ = -1; }
        /// <summary>Tấm hải đồ thành biển thật tới bán kính lo (đơn vị sa bàn): 0 là toàn giấy, 99 là toàn biển. Đảo trồi lên khi vòng loang đi qua hai quần đảo.</summary>
        void DatLo(float lo)
        {
            bien.material.SetFloat(IdLo, lo); float x = Mathf.Clamp01((lo - 1.5f) / 3), nay = 1 + 2.2f * Mathf.Pow(x - 1, 3) + 1.2f * Mathf.Pow(x - 1, 2), s = lo > 90 ? 1 : Mathf.Max(.002f, nay); datDao.localScale = new(1, s, 1); datDao.localPosition = Vector3.up * (SEA * (1 - s)); // nhú lên quá tay một chút rồi mới lắng xuống
        }
        /// <summary>Biển rút lại thành nét mực, la bàn nổi lên, sa bàn hạ xuống, hai nửa bàn khép lại rồi la bàn nằm về chỗ cũ</summary>
        public void DongSaBan(Action xong)
        {
            if (dangDong) return; dangDong = true; dongXong = xong; dongHo = MoXong; daNut = daNang = false; laBan.Hien(true); lb.gameObject.SetActive(false); may.khoa = true; may.Luot(new(0, .1f, 0), 13.5f, 1.6f, .12f, 1.12f); am.Sfx("wave", .6f);
            var c = ND.G["intro"]["COMPASS"]; for (int i = 0; i < 3; i++) { bayLuc[i] = -9; for (int s = 0; s < 3; s++) if (c["slots"][s]["accepts"].S == c["items"][i]["id"].S) manhO[i] = s; } // la bàn hiện lại với đủ ba mảnh
        }
        /// <summary>Bàn hở tới k, sa bàn dâng tới l. Sa bàn nở ra theo đúng khoảng hở (mặt biển và hải đồ vẽ theo tọa độ thế giới nên lộ dần ra chứ không bị kéo dãn), chưa hở thì nằm lọt trong lòng bàn.</summary>
        void MoBan(float k, float l)
        {
            const float to = PhongLuuTru.ToSaBan; ban.Mo(k); saBanY = -.55f * Mathf.Pow(1 - l, 3) * (1 + 3 * l) + .045f * Mathf.Pow(Mathf.Sin(l * Mathf.PI), 2);
            saBan.transform.localPosition = new(0, saBanY, BanMo.Tam(k) * to); saBan.transform.localScale = new(1, 1, Mathf.Max(.004f, k));
        }

        public Vector3 ChoManh(int i) => manh[i].position; public Vector3 ChoKhe(int i) => khe[i].position; public bool ManhDaDat(int i) => manhO[i] >= 0; public int ManhDangCam => cam_; public bool ChoDatManh => choManh;
        static bool Gan(Ray r, Vector3 p, float bk) { float t = Vector3.Dot(p - r.origin, r.direction); return Vector3.Distance(r.GetPoint(t), p) < bk; }
        bool NhapLaBan(Vector2 p)
        {
            if (!choManh) return false; if (DangRoi) return true; var r = Tia(p);
            for (int i = 0; i < 3; i++) if (manhO[i] < 0 && Gan(r, manh[i].position, .19f)) { ChonManh(i); return true; }
            for (int s = 0; s < 3; s++) if (Gan(r, khe[s].position, .21f)) { DatVaoKhe(s); return true; }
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
            if (!laBan.gameObject.activeSelf) return; float now = Time.time, dt = Mathf.Min(Time.deltaTime, .18f), truoc = dongHo; if (dangDong) dongHo -= dt * 1.8f; else if (!choManh) dongHo += dt; float t = dongHo;
            float mo = choManh ? 0 : Mathf.Clamp01((t + MoTruoc) / RangGiay), nang = choManh ? 0 : Mathf.SmoothStep(0, 1, (t + NangGiay) / NangGiay), lan = choManh ? 0 : Mathf.Clamp01((t - LoDau + .5f) / .5f), em = mo * mo * (3 - 2 * mo);
            if (!choManh && !daNang && (dangDong ? t < -NangGiay * .75f : nang > 0)) { daNang = true; am.Sfx(dangDong ? "thud" : "rise", .8f, dangDong ? .9f : 1.3f); }
            // La bàn nhấc lên khỏi mặt bàn, lơ lửng xoay chậm trong lúc bàn tách ra, rồi lao xuống tấm hải đồ và tan thành ánh sáng: mực loang ra từ đúng chỗ đó
            float bong = nang * (1.12f + .05f * Mathf.Sin(now * 2.1f)); lb.gameObject.SetActive(lan < 1); lb.localPosition = lbGoc + Vector3.up * (.05f * Mathf.Pow(Mathf.Sin(mo * Mathf.PI), 2) * (1 - nang) + Mathf.Lerp(bong + .35f * Mathf.Sin(lan * Mathf.PI) * (1 - lan), .1f, lan * lan)); lb.localRotation = Quaternion.Euler(4 * nang * Mathf.Sin(now * 1.3f), 0, 4 * nang * Mathf.Cos(now * 1.1f)); lb.localScale = Vector3.one * (1 - lan * lan * lan * .93f);
            if (nang > .02f && lan < 1) for (int i = 0; i < 2; i++) { float g = UnityEngine.Random.value * 6.283f; buiLB.Phun(lb.position + new Vector3(Mathf.Cos(g), .1f, Mathf.Sin(g)) * (.95f * lb.localScale.x), 1, .05f, Vector3.down * (.7f * nang), .15f, .04f, 1, .1f, .5f); }
            if (!dangDong && truoc < LoDau && t >= LoDau) { var x = new Vector3(0, SEA + .06f, 0); buiLB.Phun(x, 90, .12f, Vector3.up * 1.1f, 2.6f, .055f, 1.3f, -1.4f, .5f); GoiSang(x); }
            float xoay = 720 * em + Mathf.Sin(now * 1.7f) * 6.9f * (1 - mo); kim.localRotation = Quaternion.Euler(0, -xoay, 0) * kimGoc; trien.localRotation = Quaternion.Euler(0, em * 135, 0) * trienGoc; rangGoc_ += dt * 183 * mo; vanh.localRotation = Quaternion.Euler(0, rangGoc_ * .35f, 0) * vanhGoc; for (int i = 0; i < 3; i++) rang[i].localRotation = Quaternion.Euler(0, (i % 2 == 0 ? -1 : 1) * rangGoc_ * 1.6f, 0) * rangGoc[i];
            float so = Mathf.Clamp01((mo - .32f) * 1.5f); songLB.gameObject.SetActive(so is > 0 and < 1); songLB.material.SetFloat("_Loang", so); songLB.material.SetFloat("_Manh", .32f * Mathf.Sin(so * Mathf.PI));
            for (int s = 0; s < 3; s++)
            {
                var q = quangKhe[s].material; bool co = manhO.Contains(s); float d = now - datLuc[s], bung = d > 0 && co ? Mathf.Exp(-d * 2.2f) : 0; q.SetFloat("_Rong", .56f); q.SetFloat("_Tia", bung); q.SetFloat("_Loang", d is > 0 and < .9f && co ? .3f + .7f * d / .9f : 0);
                q.SetFloat("_Manh", choManh ? co ? (d > 0 ? .22f + 1.2f * bung : 0) : cam_ >= 0 ? .55f + .25f * Mathf.Sin(now * 4) + (KheDangTro == s ? .7f : 0) : .10f : .3f * (1 - mo));
            }
            for (int i = 0; i < 3; i++)
            {
                var m = manh[i]; float roi = now - vaoLuc - .30f - i * .30f; m.localScale = Vector3.one * (roi < 0 && manhO[i] < 0 ? .001f : 1);
                if (manhO[i] < 0 && roi < .9f)
                {
                    // Ba con số bay từ tủ kính tới, rơi xuống mặt bàn thành ba mảnh đồng còn nóng
                    float u = Mathf.Clamp01(roi / .42f), cao = roi < .42f ? 2.3f * (1 - u * u) : .11f * Mathf.Abs(Mathf.Sin((roi - .42f) / .24f * Mathf.PI)) * (1 - (roi - .42f) / .48f); m.localPosition = manhNha[i] + new Vector3((1 - u) * (i - 1) * .3f, cao, (1 - u) * -1.1f); m.localRotation = Quaternion.Euler((1 - u) * 260, (1 - u) * 420, 0);
                    if (roi is > 0 and < .42f) buiLB.Phun(m.position, 2, .05f, Vector3.up * .3f, .25f, .05f, .5f); if (roi >= .42f && !manhRoi[i]) { manhRoi[i] = true; am.Sfx("stamp", .55f, 1.25f + .12f * i); buiLB.Phun(m.position, 26, .10f, Vector3.up * .5f, 1.1f, .05f, .7f, -1.2f); GoiSang(m.position); } continue;
                }
                if (manhO[i] >= 0) { var den = khe[manhO[i]].localPosition + Vector3.up * .026f; float u = Mathf.Clamp01((now - bayLuc[i]) / .56f), k = u * u * (3 - 2 * u), cung = Mathf.Sin(k * Mathf.PI); m.localPosition = Vector3.Lerp(bayTu[i], den, k) + new Vector3((i - 1) * .115f, .45f, 0) * cung; m.localRotation = Quaternion.Euler(22 * cung, 0, (i == 0 ? 18 : -18) * cung); continue; }
                var dich = manhNha[i]; if (cam_ == i) { dich.y += .14f + Mathf.Sin(now * 3) * .02f; if (keoManh && Vector2.Distance(keoTu, may.Chuot) >= 8 && TrenMat(may.Chuot, .62f) is { } tro) { dich = lb.InverseTransformPoint(Web.T3(tro)); dich.y = .62f; } } float sai = saiManh == i ? now - saiLuc : 9; if (sai < .7f) { float k = Mathf.Sin(sai / .7f * Mathf.PI) * .55f; dich = Vector3.Lerp(manhNha[i], khe[saiKhe].localPosition, k); dich.y = manhNha[i].y + k * 1.1f; }
                float xa = Vector2.Distance(new(dich.x, dich.z), new(m.localPosition.x, m.localPosition.z)); var p = m.localPosition; p.x = Web.Bam(p.x, dich.x, 9, dt); p.z = Web.Bam(p.z, dich.z, 9, dt); p.y = Web.Bam(p.y, dich.y + Mathf.Min(.5f, xa * .5f), 12, dt); m.localPosition = p; m.localRotation = Quaternion.Euler(0, 0, sai < .7f ? Mathf.Sin(sai * 40) * 11 * (1 - sai / .7f) : 0);
            }
            if (choManh) return;
            if (!daNut && (dangDong ? t < 1.55f : t >= 0)) { daNut = true; am.Sfx("gear", dangDong ? .5f : .9f, .62f); am.Sfx("thud", .8f, .7f); if (!dangDong) may.Rung(.03f, .5f); }
            if (dangDong && truoc >= 1.2f && t < 1.2f) may.Luot(new(0, .25f, .1f), 8.2f, 2.2f, 0, .82f);
            // Vết xẻ giữa bàn sáng lên trước, rồi hai nửa bàn trượt ra hai phía; sa bàn dâng lên trong khoảng hở
            float hoBan = Web.Em((t - .08f) / 1.6f), len = Mathf.Clamp01((t - .3f) / 1.6f); MoBan(hoBan, len);
            float dai = Mathf.Clamp01((t + .45f) / .5f), rongHo = BanMo.Hong(hoBan) * PhongLuuTru.ToSaBan; khoiSang.transform.localPosition = new(0, .03f, BanMo.Tam(hoBan) * PhongLuuTru.ToSaBan); khoiSang.transform.localScale = new(11 * dai, .55f + Mathf.Min(1.1f, rongHo), 1); khoiSang.material.SetFloat("_Manh", 1.5f * dai * Mathf.Pow(1 - hoBan, 4));
            if (!dangDong && t is > -.3f and < 1.7f) for (int i = 0; i < 3; i++) buiLB.Phun(new Vector3(UnityEngine.Random.Range(-4.2f, 4.2f) * dai, .03f, BanMo.Tam(hoBan) * PhongLuuTru.ToSaBan + (UnityEngine.Random.value < .5f ? -.5f : .5f) * rongHo), 1, .06f, Vector3.up * 1.1f, .5f, .04f, 1.3f, .25f, .5f);
            // Mực thành nước: vòng sáng loang từ giữa ra, bụi vàng cuốn theo mép
            float lo = Mathf.Clamp01((t - LoDau) / LoGiay), bk = 6.2f * (lo < 1 ? lo * (2 - lo) * .55f + lo * lo * .45f : 1); DatLo(t >= MoXong ? 99 : bk);
            if (!dangDong) { if (truoc < LoDau && t >= LoDau) am.Sfx("wave", .9f); if (truoc < LoDau + .9f && t >= LoDau + .9f) am.Sfx("rise", .5f); if (lo is > 0 and < .85f) for (int i = 0; i < 4; i++) { float g = UnityEngine.Random.value * 6.283f; var p = new Vector3(Mathf.Cos(g) * bk, SEA + .04f, Mathf.Sin(g) * bk); if (Mathf.Abs(p.x) < 3.9f && Mathf.Abs(p.z) < 3.9f) buiLB.Phun(p, 1, .08f, new Vector3(Mathf.Cos(g), 1.2f, Mathf.Sin(g)) * .6f, .3f, .04f, .9f, -.5f); } }
            // Ánh sáng: vàng ấm quanh la bàn đổi dần sang ánh biển xanh hắt lên từ sa bàn, căn phòng vẫn còn tối
            DatDen(new(0, 1.7f + lo * .8f, .7f * (1 - lo)), Color.Lerp(Web.Mau("#ffd08c"), Web.Mau("#7fe9e0"), lo), Mathf.Lerp(2.2f, .54f, lo));
            if (luotLen) { MocMay.Tinh(t, gocMo, out var c, out var n, out _); may.Dat(n, c.x, c.y, c.z); if (t >= gocMo[^1].luc) { luotLen = false; may.khoa = false; daToi = false; } }
            if (truoc < MoXong && t >= MoXong) LaBanMo?.Invoke();
            if (dangDong ? t <= -NangGiay - .15f : t > MoXong + .3f) { if (dangDong) { var f = dongXong; dongXong = null; f?.Invoke(); } else { laBan.Hien(false); MoBan(1, 1); } }
        }
        /// <summary>Đường máy quay lúc sa bàn mở (cho = phương, nghiêng, xa quanh điểm nhìn): kề sát la bàn, ngả ra thấy căn phòng, hạ thấp ngang mặt biển lúc mực loang, rồi lên cao nhìn cả hai quần đảo</summary>
        MocMay[] gocMo;
        void DungGocMo() => gocMo = new MocMay[] { new(-MoTruoc, new(0, .6f, GanLaBan), TamLaBan, 30), new(-1.3f, new(-.05f, .74f, 6.0f), new(0, .25f, .2f), 30), new(-.1f, new(.02f, .88f, 7.4f), new(0, .55f, .1f), 30), new(1.05f, new(.10f, 1.00f, 10.2f), new(0, .42f, 0), 30), new(LoDau + .15f, new(.12f, 1.06f, 10.8f), new(0, .15f, 0), 30), new(LoDau + 1.7f, new(.30f, 1.00f, 11.6f), new(0, .1f, 0), 30), new(MoXong + .9f, new(.7f, .95f, toiXa), toiTam, 30) };
        void GoiSang(Vector3 p) { var r = Hinh.Tao("Song", Hinh.Vong(.8f), vatMo, Web.Mau("#ffd98a", .8f), Tam); r.transform.position = p + Vector3.up * .02f; song.Add((r.transform, Time.time, r)); }
    }
}
