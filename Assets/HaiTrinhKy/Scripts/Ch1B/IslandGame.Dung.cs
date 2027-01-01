using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Người chơi và Chánh đội trưởng cùng làm: dựng miếu (nền, khung, tường, mái), dựng bia bằng dây kéo, trồng cây con.
    /// Mỗi nhịp hiện "Hò… dô!": bấm phím Cách thì làm ngay, không bấm thì hai người vẫn làm tiếp sau một lúc.
    /// </summary>
    public partial class IslandGame
    {
        public DoiTruong doiTruong; public GameObject cayConPrefab, doXayPrefab; public ParticleSystem bui; public Material vatDay;
        static readonly Color Cat = new(.95f, .86f, .68f, .55f), Dat = new(.62f, .44f, .3f, .7f), Vua = new(.93f, .9f, .84f, .6f), Vang = new(1, .85f, .45f, .8f);
        PlayerRig Ta => player.rig; PlayerRig Ong => doiTruong.rig; bool choNhip, bamNhip; float nhipTu;
        const float NhipCho = 1.7f;

        // ---------- Dùng chung ----------
        /// <summary>Bấm nhịp thay người chơi (bot chơi thử)</summary>
        public void BamNhip() { if (choNhip) bamNhip = true; }
        public bool ChoNhip => choNhip;
        IEnumerator Nhip()
        {
            choNhip = true; bamNhip = false; nhipTu = Time.time; ui.Nhip(Content.nhipPhim, Content.nhip); while (!bamNhip && Time.time - nhipTu < NhipCho) { ui.NhipCon(1 - (Time.time - nhipTu) / NhipCho); yield return null; }
            choNhip = false; ui.Nhip(null, null); sound.Sfx("pop", .5f);
        }
        /// <summary>Câu nói lúc đang làm việc: hiện dưới màn hình rồi tự tắt, không chặn tay người chơi</summary>
        void Noi(string id, float giay = 4.2f) { var l = Content.LineOf(id); if (l == null) return; sound.StopVoice(); sound.Voice(GiongCua(l)); ui.Cau(TenNgan(l), l.text, giay); }
        void Bui(Vector3 p, int n, float rong, Color mau, float to = 1)
        {
            for (int i = 0; i < n; i++)
            {
                var r = UnityEngine.Random.insideUnitCircle * rong; var m = mau; m.a *= UnityEngine.Random.Range(.6f, 1);
                bui.Emit(new ParticleSystem.EmitParams { position = p + new Vector3(r.x, .12f, r.y), velocity = new Vector3(r.x, 0, r.y).normalized * UnityEngine.Random.Range(.3f, 1.1f) * to + Vector3.up * UnityEngine.Random.Range(.25f, .8f), startSize = UnityEngine.Random.Range(.5f, 1.2f) * to, startLifetime = UnityEngine.Random.Range(.9f, 1.7f), startColor = m, rotation = UnityEngine.Random.value * 360 }, 1);
            }
        }
        // Máy quay lúc xây: đặt chỗ đứng và chỗ nhìn mới thì máy trượt êm tới, không nhảy cảnh
        Vector3 mat, nhin, matNay, nhinNay, vMat, vNhin; float lac;
        void MayXay(Vector3 m, Vector3 n) { mat = m; nhin = n; if (lac < 0) { lac = 0; matNay = m; nhinNay = n; vMat = vNhin = Vector3.zero; cam.Shot(() => { lac += Time.deltaTime; matNay = Vector3.SmoothDamp(matNay, mat, ref vMat, .85f); nhinNay = Vector3.SmoothDamp(nhinNay, nhin, ref vNhin, .7f); return (matNay + Vector3.right * (.5f * Mathf.Sin(lac * .35f)), nhinNay, 46f); }); } }
        /// <summary>
        /// Chọn góc máy cận cho việc hai người cùng làm: máy đứng phía có nắng để mặt sáng rõ, việc nằm giữa, mỗi người một bên.
        /// Trả về chỗ đứng của người chơi (gần chỗ đang đứng hơn) và của ông.
        /// </summary>
        (Vector3 ta, Vector3 ong) MayLam(Vector3 p, float xaTa, float xaOng, float xa, float cao, float nhinCao)
        {
            var nang = -Bang(sun.transform.forward).normalized; var nhinVao = p + Vector3.up * nhinCao; Vector3 h = nang, cho = default;
            foreach (float g in new[] { 0f, 25, -25, 50, -50, 80, -80 }) { h = Quaternion.Euler(0, g, 0) * nang; cho = p + h * xa; cho.y = Mathf.Max(Content.height.Sample(cho.x, cho.z), .3f) + cao; if (!Physics.CheckSphere(cho, .5f) && !Physics.Linecast(nhinVao, cho, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) break; }
            Vector3 Ben(float goc, float r) => OnDat(p + Quaternion.Euler(0, goc, 0) * h * r); float ben = Flat(Ben(135, 1), player.transform.position) < Flat(Ben(-135, 1), player.transform.position) ? 1 : -1;
            float t0 = Time.time; cam.Shot(() => (cho + Vector3.Cross(Vector3.up, h) * (.25f * Mathf.Sin((Time.time - t0) * .5f)), nhinVao, 42f), 1.1f); cam.yaw = Quaternion.LookRotation(-h).eulerAngles.y; // làm xong máy về sau lưng theo đúng hướng này, không quay ngoắt
            return (Ben(135 * ben, xaTa), Ben(-100 * ben, xaOng));
        }
        static IEnumerator Chay(float giay, Action<float> buoc) { for (float t = 0; t < 1; t += Time.deltaTime / giay) { buoc(t); yield return null; } buoc(1); }
        static float Em(float t) => t * t * (3 - 2 * t);
        /// <summary>Vọt lố rồi về đúng chỗ</summary>
        static float Nay(float t) { t = Mathf.Clamp01(t) - 1; return 1 + 2.3f * t * t * t + 1.3f * t * t; }
        /// <summary>Hai người cùng tới chỗ làm; đi quá lâu thì cho tới luôn để cảnh không bị treo</summary>
        IEnumerator HaiNguoiToi(Vector3 ta, Vector3 nhinTa, Vector3 ong, Vector3 nhinOng, float toiDa = 6)
        {
            ta = OnDat(ta); ong = OnDat(ong); bool toi = false; player.GoTo(ta, .16f, () => toi = true); doiTruong.Toi(ong, nhinOng); float t = 0;
            while ((!toi || !doiTruong.DaToi) && (t += Time.deltaTime) < toiDa) yield return null;
            player.Cancel(); if (!toi && Flat(player.transform.position, ta) > .6f) player.Teleport(ta + Vector3.up * .05f); if (!doiTruong.DaToi) doiTruong.Dat(ong, nhinOng); player.Face(nhinTa); yield return new WaitForSeconds(.25f);
        }
        Vector3 OnDat(Vector3 p) => Content.height.OnGround(p.x, p.z);
        void CaHai(PlayerRig.Tool t) { Ta.Hold(t); Ong.Hold(t); }
        void CaHai(DangLam.Kieu k, float nhip = 0) { Ta.dang.Lam(k, nhip); Ong.dang.Lam(k, nhip); }
        /// <summary>Đặt vật dưới một gốc nằm đúng mặt nền, để kéo cao hay hạ xuống theo phương đứng mà không méo</summary>
        static Transform Goc(Transform vat, Vector3 chan) { var g = new GameObject("Goc_" + vat.name).transform; g.SetParent(vat.parent.parent, false); g.SetPositionAndRotation(chan, vat.parent.parent.rotation); vat.SetParent(g, true); return g; }
        static void TraVe(Transform g, Transform cha) { g.localScale = Vector3.one; foreach (var c in g.Cast<Transform>().ToArray()) c.SetParent(cha, true); Destroy(g.gameObject); }
        Transform Do(string ten, Vector3 cho, Quaternion q) { var mau = doXayPrefab.transform.Find("Model/" + ten); var g = new GameObject(ten).transform; g.SetParent(transform); var t = Instantiate(mau, g); t.SetLocalPositionAndRotation(mau.localPosition, mau.localRotation); g.SetPositionAndRotation(cho, q); return g; }

        IEnumerator Build(string id)
        {
            Busy = true; ui.HudVisible(false); player.Cancel(); doiTruong.DiCung();
            yield return id == "mieu" ? XayMieu() : XayBia();
            CaHai(PlayerRig.Tool.None); CaHai(DangLam.Kieu.Khong); State.Place(id); ui.HudVisible(true); cam.LookToward((id == "mieu" ? mieu : bia).transform.position); cam.Shot(null); Busy = false; OpenNote(id); if (id == "mieu") ui.Nam(Content.moc.mieu); doiTruong.Thoi();
        }

        // ---------- Miếu ----------
        IEnumerator XayMieu()
        {
            var c = mieu.transform.position; var model = mieu.transform.Find("Model"); Vector3 P(float x, float z, float y = 0) => c + new Vector3(x, y, z);
            var ten = new[] { "Nen", "Khung", "Tuong", "Cua", "Mai0", "Mai1", "Mai2", "MaiTren", "Noc" }; var g = new Dictionary<string, Transform>(); foreach (var col in mieu.GetComponentsInChildren<Collider>()) col.enabled = false;
            mieu.SetActive(true); foreach (var n in ten) { var t = model.Find(n); g[n] = Goc(t, P(0, 0, n == "Nen" ? 0 : .42f)); g[n].gameObject.SetActive(false); }
            lac = -1; MayXay(P(0, 11.5f, 3.4f), P(0, 2.4f, 1.1f));

            // 1. Nền: hai người cùng bổ cuốc, đá nền trồi dần lên
            var da1 = Do("DongDa", P(-4.6f, 3.4f), Quaternion.Euler(0, 40, 0)); var da2 = Do("DongNgoi", P(4.7f, 4.4f), Quaternion.Euler(0, -30, 0)); Bui(da1.position, 5, .6f, Cat); Bui(da2.position, 5, .6f, Cat); Noi("nhat_mieu", 5);
            yield return HaiNguoiToi(P(-2.1f, 5f), P(-1.2f, 2), P(2.1f, 5f), P(1.2f, 2)); CaHai(PlayerRig.Tool.Hoe); var nen = g["Nen"];
            for (int i = 0; i < 3; i++)
            {
                yield return Nhip(); Ta.Swing(); Ong.Swing(); yield return new WaitForSeconds(.36f); sound.Sfx("thud"); nen.gameObject.SetActive(true); float a = new[] { -.56f, -.3f, -.13f }[i], b = new[] { -.3f, -.13f, 0 }[i]; Puff(P(-1.6f, 3.9f), 12, .4f); Puff(P(1.6f, 3.9f), 12, .4f); for (int k = -2; k <= 2; k++) Bui(P(k * 1.4f, 3.2f), 4, .8f, Cat, 1.3f);
                yield return Chay(.5f, t => nen.position = P(0, 0, Mathf.Lerp(a, b, Nay(t))));
            }
            CaHai(PlayerRig.Tool.None);

            // 2. Khung: khiêng xà vào, hô nhịp cho cột đứng lên rồi gác xà
            Noi("nhat_ganh"); var xa = Do("XaGo", P(0, 8.6f, .2f), Quaternion.Euler(0, 90, 0)); Bui(xa.position, 6, 1.2f, Cat); MayXay(P(8.4f, 9.4f, 2.6f), P(0, 6.6f, 1.1f));
            yield return HaiNguoiToi(P(.25f, 9.9f), P(.25f, 0), P(.25f, 7.2f), P(.25f, 0), 5); CaHai(DangLam.Kieu.Xep, 1); yield return new WaitForSeconds(.45f);
            CaHai(DangLam.Kieu.Vai); var tu = xa.position; yield return Chay(.6f, t => xa.position = Vector3.Lerp(tu, Vai(), Em(t))); Vector3 Vai() => (player.transform.position + doiTruong.transform.position) / 2 + new Vector3(-.25f, 1.48f, 0);
            bool xong = false; player.GoTo(OnDat(P(.25f, 7.3f)), .12f, () => xong = true); player.speed = 2.4f; doiTruong.nhanh = 2.4f; doiTruong.Toi(OnDat(P(.25f, 4.6f)), P(.25f, 0)); for (float t = 0; t < 2.4f && !(xong && doiTruong.DaToi); t += Time.deltaTime) { xa.position = Vai() + Vector3.up * (.03f * Mathf.Sin(Time.time * 9)); yield return null; }
            player.Cancel(); player.speed = 6; doiTruong.nhanh = 5.6f; player.Face(P(.25f, 0)); var khung = g["Khung"]; MayXay(P(8.8f, 10.6f, 3.4f), P(0, 3.2f, 1.9f));
            yield return Nhip(); khung.gameObject.SetActive(true); khung.localScale = new(1, .02f, 1); CaHai(DangLam.Kieu.Tung, 1); sound.Sfx("thud"); for (int k = 0; k < 4; k++) Bui(P((k % 2 * 2 - 1) * (k < 2 ? 2.3f : 1), 1.9f, .45f), 5, .4f, Vua);
            tu = xa.position; var qu = xa.rotation; var den = P(0, 1.95f, .42f + 2.72f); yield return Chay(.95f, t => { khung.localScale = new(1, Mathf.Max(.02f, Nay(Mathf.Clamp01(t * 1.5f))), 1); float e = Em(Mathf.Clamp01(t * 1.1f)); xa.SetPositionAndRotation(Vector3.Lerp(tu, den, e) + Vector3.up * (1.5f * Mathf.Sin(e * Mathf.PI)), Quaternion.Slerp(qu, Quaternion.identity, e)); });
            sound.Sfx("thud"); Bui(den, 7, 1.4f, Vua, .7f); Destroy(xa.gameObject); CaHai(DangLam.Kieu.Khong);

            // 3. Tường: mỗi nhịp thêm một lớp đá
            MayXay(P(0, 12.2f, 3.4f), P(0, 1.9f, 1)); yield return HaiNguoiToi(P(-2.9f, 4.5f), P(-2.4f, 0), P(2.9f, 4.5f), P(2.4f, 0), 4); var tuong = g["Tuong"]; tuong.gameObject.SetActive(true); tuong.localScale = new(1, .02f, 1);
            for (int i = 0; i < 2; i++)
            {
                yield return Nhip(); CaHai(DangLam.Kieu.Xep, 1); yield return new WaitForSeconds(.3f); sound.Sfx("thud"); foreach (float x in new[] { -2.4f, 2.4f }) for (int k = 0; k < 3; k++) Bui(P(x, 2.2f - k * 1.7f, .5f + i), 4, .5f, Vua); float a = Mathf.Max(.02f, i / 2f);
                yield return Chay(.55f, t => tuong.localScale = new(1, Mathf.Lerp(a, (i + 1) / 2f, Nay(t)), 1)); CaHai(DangLam.Kieu.Khieng);
            }
            var cua = g["Cua"]; cua.gameObject.SetActive(true); sound.Sfx("pop"); yield return Chay(.4f, t => cua.localScale = new(1, Mathf.Max(.02f, Nay(t)), 1)); CaHai(DangLam.Kieu.Khong);

            // 4. Mái: ông leo giàn giáo, người chơi tung ngói lên, mái lợp dần từ diềm tới nóc
            var gian = Do("GianGiao", c, Quaternion.identity); sound.Sfx("rise", .6f); Bui(P(3.9f, 2.4f), 6, .8f, Cat); Bui(P(-3.9f, 2.4f), 6, .8f, Cat); MayXay(P(9.9f, 12.6f, 5), P(2.5f, 2.4f, 1.9f));
            StartCoroutine(Chay(.7f, t => gian.localScale = new(1, Mathf.Max(.02f, Nay(t)), 1))); yield return HaiNguoiToi(P(4.3f, 6.2f), P(4, 1), P(3.62f, 3.4f), P(3.62f, 0), 4); yield return LeoGian(true, c); Noi("nhat_ngoi", 3.4f); player.Face(P(3.95f, .6f)); doiTruong.Nhin(player.transform.position);
            foreach (var n in new[] { "Mai0", "Mai1", "Mai2", "MaiTren", "Noc" })
            {
                yield return Nhip(); yield return TungNgoi(c); doiTruong.Nhin(P(0, .6f)); Ong.dang.Lam(DangLam.Kieu.Don, 1); var m = g[n]; m.gameObject.SetActive(true); var o = m.position; bool to = n is "MaiTren" or "Noc";
                yield return Chay(.42f, t => { m.position = o + Vector3.up * ((1 - Em(t)) * (to ? 1.5f : .7f)); m.localScale = Vector3.one * Mathf.Lerp(1.04f, 1, t); }); sound.Sfx("thud", to ? 1 : .7f); for (int k = 0; k < 6; k++) { float q = k * Mathf.PI / 3; Bui(P(Mathf.Cos(q) * (to ? 1.8f : 2.9f), Mathf.Sin(q) * (to ? 1 : 2.5f), to ? 4.6f : 3.4f), 3, .5f, Vua, .8f); }
                Ong.dang.Lam(DangLam.Kieu.Don, 0); doiTruong.Nhin(player.transform.position);
            }
            Ong.dang.Lam(DangLam.Kieu.Khong); Ta.dang.Lam(DangLam.Kieu.Khong);

            // 5. Dỡ giàn, dựng bình phong, đứng lại nhìn
            MayXay(P(2.4f, 18.4f, 4.6f), P(0, 3.4f, 2.4f)); yield return LeoGian(false, c);
            yield return Chay(.6f, t => gian.localScale = new(1, Mathf.Max(.02f, 1 - Em(t)), 1)); Destroy(gian.gameObject); foreach (var x in new[] { da1, da2 }) { Bui(x.position, 5, .5f, Cat); Destroy(x.gameObject); }
            yield return HaiNguoiToi(P(-3.4f, 9.4f), P(-1.6f, 9.4f), P(3.4f, 9.4f), P(1.6f, 9.4f), 5); CaHai(DangLam.Kieu.Xep, 1); yield return Nhip(); binhPhong.SetActive(true); var bp = binhPhong.transform.position; CaHai(DangLam.Kieu.Keo, 1); sound.Sfx("thud");
            for (int k = -2; k <= 2; k++) Bui(bp + Vector3.right * k * .8f, 4, .5f, Cat, 1.2f); yield return Chay(.8f, t => binhPhong.transform.position = bp + Vector3.down * (2.9f * (1 - Nay(t)))); CaHai(DangLam.Kieu.Khong);
            foreach (var n in ten) TraVe(g[n], model); mieu.GetComponent<Collider>().enabled = true;
            player.Face(c); doiTruong.Nhin(c); Noi("nhat_mieu_xong"); sound.Sfx("ok"); for (int k = 0; k < 14; k++) { var r = UnityEngine.Random.insideUnitSphere; Bui(P(r.x * 3.2f, 1 + r.z * 2, 3 + r.y * 2.4f), 1, .2f, Vang, .22f); }
            yield return new WaitForSeconds(.9f); Ta.dang.Lam(DangLam.Kieu.LauTran); yield return new WaitForSeconds(1.6f);
        }
        /// <summary>Ông chạy lên (hoặc xuống) thanh tre chéo của giàn giáo bên phải</summary>
        IEnumerator LeoGian(bool len, Vector3 c)
        {
            doiTruong.TuDo = true; var t = doiTruong.transform; var a = OnDat(c + new Vector3(3.6f, 0, 3.2f)); var b = c + new Vector3(3.62f, 2.44f, .3f); var d = c + new Vector3(3.95f, 2.44f, .9f); var (p0, p1) = len ? (a, b) : (b, a); if (!len) yield return Buoc(t.position, b, .3f);
            IEnumerator Buoc(Vector3 u, Vector3 v, float giay) { Ong.speed = Vector3.Distance(u, v) / giay; var h = v - u; h.y = 0; return Chay(giay, k => { t.position = Vector3.Lerp(u, v, k); if (h.sqrMagnitude > .01f) t.rotation = Quaternion.Slerp(t.rotation, Quaternion.LookRotation(h), .2f); }); }
            if (len) yield return Buoc(t.position, a, .25f); yield return Buoc(p0, p1, len ? 1.1f : .9f); if (len) yield return Buoc(b, d, .3f); Ong.speed = 0; if (!len) { doiTruong.TuDo = false; doiTruong.Toi(a, c); }
            else { var q = Quaternion.LookRotation(new Vector3(.2f, 0, 1)); yield return Chay(.25f, k => t.rotation = Quaternion.Slerp(t.rotation, q, k)); }
        }
        IEnumerator TungNgoi(Vector3 c)
        {
            Ta.dang.Lam(DangLam.Kieu.Tung, 0); yield return new WaitForSeconds(.22f); Ta.dang.nhip = 1; sound.Sfx("paper", .5f); int con = 3;
            IEnumerator Bay(int i)
            {
                yield return new WaitForSeconds(.08f * i); var n = Do("NgoiRoi", Ta.GiuaTay, UnityEngine.Random.rotation); var a = n.position; var truc = UnityEngine.Random.onUnitSphere;
                yield return Chay(.55f, t => { n.position = Vector3.Lerp(a, Ong.GiuaTay, t) + Vector3.up * (1.5f * Mathf.Sin(t * Mathf.PI)); n.Rotate(truc, 420 * Time.deltaTime, Space.World); }); sound.Sfx("click", .7f); Destroy(n.gameObject); con--;
            }
            for (int i = 0; i < 3; i++) StartCoroutine(Bay(i)); while (con > 0) yield return null; Ta.dang.nhip = 0;
        }

        // ---------- Bia: phiến đá nằm trên con lăn, hai người kéo hai dây cho đứng lên ----------
        IEnumerator XayBia()
        {
            var c = bia.transform.position; var model = bia.transform.Find("Model"); Vector3 P(float x, float z, float y = 0) => c + new Vector3(x, y, z); foreach (var col in bia.GetComponentsInChildren<Collider>()) col.enabled = false; bia.SetActive(true);
            var be = Goc(model.Find("Be"), c); var than = Goc(model.Find("Bia"), P(0, -.1f, .42f)); be.position = c + Vector3.down * .6f; than.gameObject.SetActive(false);
            lac = -1; MayXay(P(4.6f, 5.4f, 2.3f), P(0, .9f, 1)); Noi("nhat_bia", 5);
            yield return HaiNguoiToi(P(-1.25f, 1.5f), P(-.3f, .2f), P(1.25f, 1.5f), P(.3f, .2f)); yield return Nhip(); CaHai(DangLam.Kieu.Xep, 1); yield return new WaitForSeconds(.3f); sound.Sfx("thud"); Bui(c, 12, .9f, Cat); Puff(c, 14, .7f); yield return Chay(.5f, t => be.position = c + Vector3.down * (.6f * (1 - Nay(t)))); CaHai(DangLam.Kieu.Khong);

            // Phiến bia nằm ngửa phía sau bệ, chân tì vào bệ
            const float Nam = 82; var lan = Do("ConLan", P(0, -1.15f), Quaternion.identity); void Goc_(float d) { float k = d / Nam; than.SetPositionAndRotation(P(0, Mathf.Lerp(-.1f, -.42f, k), Mathf.Lerp(.42f, .2f, k)), bia.transform.rotation * Quaternion.Euler(-d, 0, 0)); }
            than.gameObject.SetActive(true); Goc_(Nam); Bui(P(0, -1.2f), 9, .8f, Cat); sound.Sfx("thud", .8f); yield return HaiNguoiToi(P(-1f, 3.1f), P(-.4f, 0), P(1f, 3.1f), P(.4f, 0), 4);
            LineRenderer Day() { var l = new GameObject("DayKeo").AddComponent<LineRenderer>(); l.transform.SetParent(transform); l.sharedMaterial = vatDay; l.positionCount = 14; l.widthMultiplier = .045f; l.numCornerVertices = 2; l.startColor = l.endColor = new Color(.85f, .73f, .5f); l.generateLightingData = true; return l; }
            var d1 = Day(); var d2 = Day(); bool buoc = true; float cang = 0; void Cang(LineRenderer l, Vector3 a, Vector3 b) { for (int i = 0; i < 14; i++) { float t = i / 13f; l.SetPosition(i, Vector3.Lerp(a, b, t) + Vector3.down * ((1 - cang) * .55f * Mathf.Sin(t * Mathf.PI))); } }
            IEnumerator Giu() { while (buoc) { Cang(d1, than.TransformPoint(new(-.5f, 1.32f, .14f)), Ta.GiuaTay); Cang(d2, than.TransformPoint(new(.5f, 1.32f, .14f)), Ong.GiuaTay); yield return null; } } StartCoroutine(Giu());
            CaHai(DangLam.Kieu.Keo, 0); MayXay(P(5.6f, 3.8f, 2f), P(0, 1, 1)); yield return new WaitForSeconds(.4f); var moc = new[] { Nam, 55, 24, 0 };
            for (int i = 0; i < 3; i++)
            {
                yield return Nhip(); CaHai(DangLam.Kieu.Keo, 1); sound.Sfx("rise", .5f); float a = moc[i], b = moc[i + 1]; bool cuoi = i == 2; if (i == 1) MayXay(P(4.2f, 5.6f, 1.6f), P(0, 1.2f, 1.1f));
                yield return Chay(.85f, t => { cang = Mathf.Max(cang, Mathf.Clamp01(t * 4)); Goc_(Mathf.Lerp(a, b, cuoi ? t * t : Em(t))); if (t < .7f && UnityEngine.Random.value < .3f) Bui(P(UnityEngine.Random.Range(-1, 1f), 3.1f), 1, .3f, Cat, .6f); }); if (i == 0) { Bui(lan.position, 6, .7f, Cat); Destroy(lan.gameObject); }
                if (!cuoi) CaHai(DangLam.Kieu.Keo, 0); cang = cuoi ? 0 : .75f;
            }
            sound.Sfx("thud"); sound.Sfx("thud", 1, .7f); Puff(c, 22, .9f); Bui(P(0, 0, .3f), 14, 1, Cat, 1.2f); yield return new WaitForSeconds(.25f); buoc = false; Destroy(d1.gameObject); Destroy(d2.gameObject); TraVe(be, model); TraVe(than, model); CaHai(DangLam.Kieu.LauTran);
            MayXay(P(0, 7.4f, 2.5f), P(0, 1, 1.05f)); yield return new WaitForSeconds(1); Noi("nhat_bia_xong", 4.4f); yield return HaiNguoiToi(P(-.85f, 2.5f), c, P(.85f, 2.5f), c, 2.5f);
            CaHai(DangLam.Kieu.Cui, 0); yield return new WaitForSeconds(.5f); CaHai(DangLam.Kieu.Cui, 1); yield return new WaitForSeconds(1.3f); CaHai(DangLam.Kieu.Cui, 0); yield return new WaitForSeconds(.6f); foreach (var col in bia.GetComponentsInChildren<Collider>()) col.enabled = true;
        }

        // ---------- Trồng cây con: người chơi cuốc hố, ông đặt cây và vun gốc ----------
        readonly Dictionary<int, Transform> cayCon = new();
        IEnumerator Dig(int n)
        {
            Busy = true; doiTruong.DiCung(); var p = trees[n - 1]; if (State.Trees.Count == 0) Noi("nhat_cay"); var (ta, ong) = MayLam(p, 1.05f, .95f, 4.3f, 2, .6f);
            yield return HaiNguoiToi(ta, p, ong, p, 3); var cay = Instantiate(cayConPrefab, p, Quaternion.Euler(0, n * 77, 0), transform).transform; var m = cay.Find("Model"); var con = Goc(m.Find("CayCon"), p); var mo = Goc(m.Find("MoDat"), p); con.gameObject.SetActive(false); mo.localScale = Vector3.one * .01f;
            Ta.Hold(PlayerRig.Tool.Hoe); for (int i = 0; i < 2; i++) { Ta.Swing(); yield return new WaitForSeconds(.38f); sound.Sfx("thud"); VaiDat(p, 14); Bui(p, 4, .3f, Dat, .7f); float a = i * .32f; StartCoroutine(Chay(.25f, t => mo.localScale = new Vector3(1, .8f, 1) * Mathf.Lerp(a, a + .32f, Nay(t)))); yield return new WaitForSeconds(.24f); }
            Ong.dang.Lam(DangLam.Kieu.Quy); yield return new WaitForSeconds(.45f); con.gameObject.SetActive(true); sound.Sfx("pop"); yield return Chay(.45f, t => { con.localScale = Vector3.one * Mathf.Max(.05f, Nay(t)); con.position = p + Vector3.up * (.35f * (1 - Em(t))); });
            Ta.Hold(PlayerRig.Tool.None); Ta.dang.Lam(DangLam.Kieu.Quy); for (int i = 0; i < 2; i++) { yield return new WaitForSeconds(.34f); sound.Sfx("thud", .45f); VaiDat(p, 8); Bui(p, 3, .4f, Dat, .6f); float a = .64f + .18f * i; StartCoroutine(Chay(.25f, t => { mo.localScale = Vector3.one * Mathf.Lerp(a, a + .18f, Nay(t)); con.localRotation = Quaternion.Euler(4 * Mathf.Sin(t * 9) * (1 - t), 0, 3 * Mathf.Sin(t * 7) * (1 - t)); })); }
            yield return new WaitForSeconds(.35f); CaHai(DangLam.Kieu.Khong); TraVe(con, m); TraVe(mo, m); cayCon[n] = cay; cam.Shot(null); doiTruong.Thoi(); State.PlantTree(n); sound.Sfx("ok", .6f); Busy = false;
            int left = State.TreesNeeded - State.Trees.Count; ui.Toast(left > 0 ? $"Cây đã bén đất. Còn {left} chỗ trồng." : "Đủ cây quanh miếu. Thuyền bè sẽ nhận ra đảo từ xa."); if (left <= 0) NoiViec();
        }
        /// <summary>Đất văng ra khi bổ cuốc và vun gốc</summary>
        void VaiDat(Vector3 p, int n)
        {
            for (int i = 0; i < n; i++) { var r = UnityEngine.Random.insideUnitCircle; sand.Emit(new ParticleSystem.EmitParams { position = p + new Vector3(r.x * .25f, .1f, r.y * .25f), velocity = new Vector3(r.x * 1.3f, UnityEngine.Random.Range(1.2f, 2.6f), r.y * 1.3f), startSize = UnityEngine.Random.Range(.03f, .085f), startColor = Color.Lerp(new Color(.72f, .54f, .42f), new Color(.92f, .7f, .52f), UnityEngine.Random.value), rotation3D = UnityEngine.Random.insideUnitSphere * 180 }, 1); }
        }

        // ---------- Ông giữ cọc cho người chơi nện ----------
        IEnumerator VaoCoc(int n)
        {
            var coc = driving; var c = OnDat(slots.First(q => q.order == n).Pos) + Vector3.up * StakeRaise; doiTruong.DiCung(); if (noiTiep) yield return new WaitForSeconds(.35f); // chờ ông chèn đá xong cây trước
            var (ta, ong) = MayLam(c, .95f, .62f, 4.8f, 2, .5f); if (State.Planted.Count == 0) Noi("nhat_coc"); player.rig.Hold(PlayerRig.Tool.Mallet); player.speed = doiTruong.nhanh = 7.4f;
            yield return HaiNguoiToi(ta, c, ong, c, 3.6f); player.speed = 6; doiTruong.nhanh = 5.6f; if (driving != coc) yield break; yield return DungCoc(coc, c, HuongCoc(n)); giuXong = true; needlePhase = 0; waveAt = Time.time + .5f;
            ui.Hammer(Content.chu, n, State.Planted.Count, hammerZone, Strike, () => { if (striking) return; State.CancelHammer(); StartCoroutine(NgaCoc(driving, n)); EndHammer(); doiTruong.Thoi(); }, Content.waveHold, on => holdButton = on);
        }
        bool giuXong;
        void TickGiu() { if (!driving || !doiTruong.Lam) return; if (doiTruong.DaToi || Flat(doiTruong.transform.position, driving.position) < .9f) Ong.dang.Lam(DangLam.Kieu.Giu, Holding || waveStep == 2 ? 1 : 0); }
        /// <summary>Đóng xong: ông chèn đá quanh gốc, buộc dải vải điều</summary>
        IEnumerator ChenDa(Transform coc, bool conNua)
        {
            var da = coc.Find("Model/DaKe"); Ong.dang.Lam(DangLam.Kieu.Xep, 1); foreach (var x in coc.GetComponentsInChildren<Collider>()) x.enabled = true; yield return new WaitForSeconds(conNua ? .2f : .4f); if (da) { var g = Goc(da, coc.position); da.gameObject.SetActive(true); sound.Sfx("thud", .5f); Bui(coc.position, 6, .4f, Cat, .8f); yield return Chay(.4f, t => g.localScale = Vector3.one * Mathf.Max(.02f, Nay(t))); if (coc) TraVe(g, coc.Find("Model")); }
            if (State.HammerSlot == 0) doiTruong.Thoi(); else if (!giuXong) Ong.dang.Lam(DangLam.Kieu.Khong); if (State.Planted.Count == IslandState.Stakes) { Noi("nhat_coc_xong"); yield return new WaitForSeconds(4.4f); if (State.Viec == "cay" && !Busy && !cutscene) NoiViec(); }
        }
    }
}
