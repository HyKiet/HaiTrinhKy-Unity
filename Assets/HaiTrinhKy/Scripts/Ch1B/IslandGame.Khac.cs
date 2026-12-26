using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HTK
{
    /// <summary>
    /// Mười cây cọc từ lúc còn là gỗ trơn: kê trên giá ở trại, hai người cùng khắc (mỗi người một hàng chữ), khiêng ra bờ đông, rải sẵn ở từng chỗ,
    /// rồi dựng dậy để đóng. Đóng xong cây này thì tự sang cây kế bên.
    /// </summary>
    public partial class IslandGame
    {
        const int Hang = 14; const float DayCoc = .11f, GiuaCoc = .4f;   // số chữ mỗi hàng; bề dày một lớp cọc xếp chồng; điểm giữa thân cọc tính từ mặt đất
        static readonly Vector3 ChoKhac = new(-17.4f, 0, 16.4f);
        Transform cocKhac; readonly List<Transform> cocCho = new(); readonly Dictionary<int, Transform> cocNam = new(); Material goTrong, goDangKhac, goChu, veKhac; RenderTexture anhKhac; Vector3 doc, ngang, mat3; bool noiTiep;

        // ---------- Cọc chờ ở trại ----------
        void KeCoc()
        {
            doc = Bang(sun.transform.forward).normalized; ngang = Vector3.Cross(Vector3.up, doc); trai = OnDat(ChoKhac); dongCoc = new GameObject("CocChoKhac").transform; dongCoc.SetParent(transform); dongCoc.position = trai;
            goChu = stakePrefab.GetComponentsInChildren<Renderer>(true).SelectMany(r => r.sharedMaterials).First(m => m && m.name.StartsWith("M_CocGo1836")); goTrong = new Material(goChu) { mainTexture = gocCocTrong }; goDangKhac = new Material(goTrong);
            Vector3 a = OnDat(trai - doc * .62f), b = OnDat(trai + doc * .62f); foreach (var p in new[] { a, b }) Do("GiaKe", p, Quaternion.LookRotation(doc)).SetParent(dongCoc, true);
            var truc = (b - a).normalized; mat3 = Vector3.Cross(truc, ngang).normalized; cocKhac = Coc(dongCoc, goDangKhac); cocKhac.SetPositionAndRotation((a + b) / 2 + mat3 * (.42f + .055f) - truc * GiuaCoc, Quaternion.LookRotation(mat3, truc));
            var dong = OnDat(trai + ngang * 1.95f - doc * .1f); Vector3 c = OnDat(dong - doc), d = OnDat(dong + doc), t2 = (d - c).normalized, m2 = Vector3.Cross(t2, ngang).normalized;
            for (int i = 0; i < IslandState.Stakes - 1; i++) { var x = Coc(dongCoc, goTrong); cocCho.Add(x); x.SetPositionAndRotation((c + d) / 2 + m2 * (.06f + i / 3 * DayCoc) + ngang * ((i % 3 - 1) * .335f + (i / 3 % 2) * .03f) - t2 * (GiuaCoc + .05f * Mathf.Sin(i * 2.3f)), Quaternion.LookRotation(m2, t2) * Quaternion.Euler(0, 0, 2.2f * Mathf.Sin(i * 4.1f))); }
            void Chan(Vector3 p, Vector3 to) { var g = new GameObject("Chan").transform; g.SetParent(dongCoc); g.SetPositionAndRotation(p + Vector3.up * to.y / 2, Quaternion.LookRotation(doc)); g.gameObject.AddComponent<BoxCollider>().size = to; } Chan(trai, new(.6f, 1.1f, 2)); Chan(dong, new(1.1f, .9f, 2));
        }
        /// <summary>Một cây cọc chưa cắm xuống đất: không đá kê, không vật cản</summary>
        Transform Coc(Transform cha, Material matChu)
        {
            var t = Instantiate(stakePrefab, cha).transform; foreach (var c in t.GetComponentsInChildren<Collider>()) c.enabled = false; if (t.Find("Model/DaKe") is { } da) da.gameObject.SetActive(false); ThayGo(t, matChu); return t;
        }
        void ThayGo(Transform coc, Material m) { foreach (var r in coc.GetComponentsInChildren<Renderer>(true)) { var ms = r.sharedMaterials; bool doi = false; for (int i = 0; i < ms.Length; i++) if (ms[i] == goChu || ms[i] == goTrong || ms[i] == goDangKhac) { ms[i] = m; doi = true; } if (doi) r.sharedMaterials = ms; } }

        // ---------- Khắc chữ ----------
        /// <summary>Tâm của một chữ trên mặt cọc đang khắc (cột 0 bên phải người chơi, cột 1 bên trái); hàng tính từ đầu cọc xuống</summary>
        Vector3 Chu(int cot, float hang) => cocKhac.TransformPoint(new((cot == 0 ? -1 : 1) * .0485f, .13f + (1 - (145 + hang * 132.3f) / 2048) * 1.16f, .054f));
        IEnumerator KhacCoc(Action xong)
        {
            Busy = true; ui.HudVisible(false); player.Cancel(); doiTruong.DiCung(); foreach (var c in dongCoc.GetComponentsInChildren<Collider>()) c.enabled = false;
            var tam = Chu(0, 7) + ngang * .05f; Noi("nhat_khac", 5); float t0 = Time.time, luot = 0;
            cam.Shot(() => (tam - doc * Mathf.Lerp(1.95f, 1.3f, luot) + Vector3.up * Mathf.Lerp(1.5f, 1.05f, luot) + ngang * (.12f * Mathf.Sin((Time.time - t0) * .45f)), tam + doc * Mathf.Lerp(.1f, -.16f, luot) + Vector3.up * Mathf.Lerp(.12f, 0, luot), 41f), 1.5f); cam.yaw = Quaternion.LookRotation(doc).eulerAngles.y;
            // Hai người quỳ hai bên, vừa khắc vừa nhích dần từ đầu cọc xuống chân cọc
            Vector3 Quy(int i, float h) { float k = Mathf.Clamp(h, 1.5f, Hang - 1.5f); return OnDat(Chu(i, k) + (i == 0 ? ngang : -ngang) * (i == 0 ? .54f : .62f)); }
            yield return HaiNguoiToi(Quy(0, 0), Chu(0, 1.5f), Quy(1, 0), Chu(1, 1.5f), 4); player.Release(); doiTruong.TuDo = true; CaHai(DangLam.Kieu.Quy);

            anhKhac = new RenderTexture(384, 2048, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { useMipMap = true, autoGenerateMips = true, anisoLevel = 8, name = "MatCocDangKhac" }; veKhac = new Material(Resources.Load<Shader>("HTKKhacGo")); veKhac.SetTexture("_Chu", goChu.mainTexture);
            float[] tien = { 0, 0 }, muon = { 0, 0 }, go = { -9, -9 }; float quet = -4, tuoi = 1, w = 0; bool lam = true; Vector4 cu = new(-9, 0); goDangKhac.mainTexture = anhKhac;
            var duc = new[] { Do("Duc", tam, Quaternion.identity), Do("Duc", tam, Quaternion.identity) }; var vo = new[] { Do("VoNho", tam, Quaternion.identity), Do("VoNho", tam, Quaternion.identity) };
            // Đục và vồ nằm đúng nét đang khắc, hai cánh tay với theo chúng (chạy sau dáng quỳ, mỗi khung hình)
            void Tay(Rig r, int i)
            {
                var ben = i == 0 ? ngang : -ngang; float h = tien[i], s = Time.time - go[i], nhac = s < 0 ? Em(Mathf.Clamp01(-s / .11f)) : Em(Mathf.Clamp01(s / .17f)); var truc = (mat3 * .84f + ben * .46f - doc * .12f).normalized;
                var p = Chu(i, Mathf.Clamp(h - .5f, 0, Hang - 1)) + ngang * (.026f * Mathf.Sin(h * 7.1f)) - doc * (.03f * Mathf.Sin(h * 9.7f)) + truc * (.004f + .03f * (1 - w)); duc[i].SetPositionAndRotation(p, Quaternion.FromToRotation(Vector3.up, truc));
                var dinh = p + truc * .355f; float goc = nhac * 1.0f; var d = -ben * Mathf.Cos(goc) + truc * Mathf.Sin(goc); var tayVo = dinh + ben * .26f + truc * (.05f * nhac); vo[i].SetPositionAndRotation(tayVo, Quaternion.LookRotation(Vector3.ProjectOnPlane(truc, d), d));
                r.Voi("L", p + truc * .17f + ben * .05f, ben + Vector3.down * .6f - doc * (i == 0 ? .5f : -.5f), w); r.Voi("R", tayVo + ben * .05f, ben + Vector3.down * .3f + doc * (i == 0 ? .6f : -.6f), w);
            }
            Ta.them = r => Tay(r, 0); Ong.them = r => Tay(r, 1);
            IEnumerator Ve() { while (lam) { w = Mathf.MoveTowards(w, tuoi > 0 ? 1 : 0, Time.deltaTime * 3); for (int i = 0; i < 2; i++) tien[i] = Mathf.MoveTowards(tien[i], muon[i], Time.deltaTime * 9); var v = new Vector4(tien[0], tien[1], quet, .25f + .75f * Mathf.Max(0, tuoi)); if (tuoi > .99f) foreach (var (ai, i) in new[] { (player.transform, 0), (doiTruong.transform, 1) }) { ai.position = Vector3.Lerp(ai.position, Quy(i, tien[i]), 1 - Mathf.Exp(-4 * Time.deltaTime)); ai.rotation = Quaternion.Slerp(ai.rotation, Quaternion.LookRotation(i == 0 ? -ngang : ngang), 1 - Mathf.Exp(-8 * Time.deltaTime)); } if (v != cu) { cu = v; veKhac.SetVector("_Tien", v); Graphics.Blit(gocCocTrong, anhKhac, veKhac); } yield return null; } }
            StartCoroutine(Ve()); yield return new WaitForSeconds(.4f);
            IEnumerator Nhat(int i, float h, bool doiChu) { go[i] = Time.time + .11f; yield return new WaitForSeconds(.11f); if (doiChu) muon[i] = h; sound.Sfx("click", .55f, i == 0 ? .82f : .7f); Mun(Chu(i, Mathf.Min(h, Hang) - .5f), i == 0 ? ngang : -ngang); }
            for (int k = 0; k < 3; k++)
            {
                yield return Nhip(); int a = new[] { 0, 5, 10 }[k], b = new[] { 5, 10, Hang }[k];
                for (int h = a + 1; h <= b; h++) { StartCoroutine(Nhat(0, h, true)); yield return new WaitForSeconds(.17f); StartCoroutine(Nhat(1, h, true)); yield return new WaitForSeconds(.17f); }
                yield return new WaitForSeconds(.12f);
            }

            // Thổi mùn gỗ: nắng lướt dọc hàng chữ, máy hạ sát mặt cọc
            Ta.them = Ong.them = null; foreach (var x in duc.Concat(vo)) Destroy(x.gameObject); CaHai(DangLam.Kieu.Khong); player.enabled = true; player.Teleport(player.transform.position + Vector3.up * .05f); doiTruong.TuDo = false; doiTruong.Dat(doiTruong.transform.position, tam); player.Face(tam); sound.Sfx("ok"); for (int h = 0; h < Hang; h += 2) Bui(Chu(h / 2 % 2, h) - Vector3.up * .1f, 1, .1f, new Color(.93f, .78f, .55f, .4f), .35f);
            yield return Chay(1.5f, t => { luot = Em(t); quet = Mathf.Lerp(-3, Hang + 3, t); tuoi = 1 - t; }); lam = false; yield return null; ThayGo(cocKhac, goChu); foreach (var c in cocCho) ThayGo(c, goChu); anhKhac.Release(); Destroy(anhKhac); Destroy(veKhac); xong();
        }
        /// <summary>Mùn gỗ và dăm bào văng ra dưới lưỡi đục</summary>
        void Mun(Vector3 p, Vector3 ben)
        {
            for (int i = 0; i < 5; i++) { var r = UnityEngine.Random.insideUnitSphere; sand.Emit(new ParticleSystem.EmitParams { position = p + mat3 * .01f, velocity = (-ben * .5f + r * .5f) * UnityEngine.Random.Range(.5f, 1.2f) + Vector3.up * UnityEngine.Random.Range(.7f, 1.5f), startSize = UnityEngine.Random.Range(.014f, .036f), startColor = Color.Lerp(new Color(.86f, .62f, .36f), new Color(1, .84f, .58f), UnityEngine.Random.value), rotation3D = r * 180 }, 1); }
        }

        // ---------- Khiêng cọc ra bờ đông, rải mỗi chỗ một cây ----------
        IEnumerator MangCoc()
        {
            Busy = true; doiTruong.DiCung(); var duong = new[] { new Vector3(-16.3f, 0, 18.6f), new Vector3(-15.8f, 0, 21.5f), new Vector3(-16.1f, 0, 24.4f), new Vector3(-17.4f, 0, 27), new Vector3(-20.6f, 0, 28.6f) }; const float Cach = 1.3f; // nửa quãng hai người
            Vector3 Tren(float s) { for (int i = 1; i < duong.Length; i++) { float d = Vector3.Distance(duong[i - 1], duong[i]); if (s <= d || i == duong.Length - 1) return OnDat(Vector3.LerpUnclamped(duong[i - 1], duong[i], s / d)); s -= d; } return default; }
            float dai = 0; for (int i = 1; i < duong.Length; i++) dai += Vector3.Distance(duong[i - 1], duong[i]); float di = Cach; Vector3 Giua() => (Tren(di - Cach) + Tren(di + Cach)) / 2; float doi = 0;
            cam.Shot(() => { var g = Giua(); return (g + Vector3.Lerp(new Vector3(4.6f, 2.1f, 2.6f), new Vector3(-1.6f, 2.5f, 5.6f), Em(doi)), g + Vector3.up * .95f, 43f); }, 1.7f);
            yield return HaiNguoiToi(Tren(0), Tren(Cach), Tren(Cach * 2), Tren(Cach * 3), 3.4f); CaHai(DangLam.Kieu.Vai); player.Release(); doiTruong.TuDo = true; Transform ta = player.transform, ong = doiTruong.transform; var don = Do("DonKhieng", ta.position, Quaternion.identity); float nang = 0; bool khieng = true; Noi("nhat_vac", 4);
            void Dat() { var a = Ta.Vai; var b = Ong.Vai; don.SetPositionAndRotation((a + b) / 2 + Vector3.down * nang, Quaternion.LookRotation(b - a)); } IEnumerator Giu() { while (khieng) { Dat(); nang = Mathf.Lerp(nang, 0, 1 - Mathf.Exp(-9 * Time.deltaTime)); yield return null; } }
            Dat(); don.localScale = Vector3.one * .01f; StartCoroutine(Giu()); StartCoroutine(Chay(.35f, t => don.localScale = Vector3.one * Mathf.Max(.01f, Nay(t)))); sound.Sfx("pop"); yield return new WaitForSeconds(.3f);

            // Từng cây nhảy từ giá, từ đống vào hai vòng dây
            var ca = cocCho.AsEnumerable().Reverse().Prepend(cocKhac).ToArray(); int vao = 0;
            IEnumerator Nhay(Transform c, int i)
            {
                c.SetParent(don, true); var p0 = c.localPosition; var q0 = c.localRotation; var q1 = Quaternion.LookRotation(Vector3.up, Vector3.forward); var p1 = new Vector3((i % 2 - .5f) * .33f, -1.055f + .075f + i / 2 * (DayCoc + .012f), -GiuaCoc);
                yield return Chay(.42f, t => { float e = Em(t); c.localPosition = Vector3.Lerp(p0, p1, e) + Vector3.up * (.75f * Mathf.Sin(e * Mathf.PI)); c.localRotation = Quaternion.Slerp(q0, q1, e); }); nang = .05f; sound.Sfx("thud", .45f, .9f + .05f * i); vao++;
            }
            for (int i = 0; i < ca.Length; i++) { StartCoroutine(Nhay(ca[i], i)); yield return new WaitForSeconds(.085f); } while (vao < ca.Length) yield return null; Destroy(dongCoc.gameObject, .1f); foreach (Transform c in dongCoc) c.gameObject.SetActive(false);

            // Bước đều ra bãi, đòn nhún theo nhịp chân
            float het = dai - Cach, nhanh = 0; int buoc = 0; while (di < het)
            {
                float dt = Mathf.Min(Time.deltaTime, .1f); nhanh = Mathf.Min(Mathf.Lerp(nhanh, 3.1f, 1 - Mathf.Exp(-4 * dt)), .5f + (het - di) * 3); di = Mathf.Min(het, di + nhanh * dt); doi = Mathf.Clamp01((di - Cach) / (het - Cach)); Ta.speed = Ong.speed = nhanh; nang = .016f * (1 + Mathf.Sin(Time.time * 6.6f)); if ((int)(di / .8f) > buoc) { buoc = (int)(di / .8f); Bui(Tren(di + (buoc % 2 * 2 - 1) * Cach), 1, .15f, Cat, .5f); }
                foreach (var (ai, s) in new[] { (ta, di - Cach), (ong, di + Cach) }) { ai.position = Tren(s); var h = Bang(Tren(s + .35f) - Tren(s - .15f)); if (h.sqrMagnitude > .0001f) ai.rotation = Quaternion.Slerp(ai.rotation, Quaternion.LookRotation(h), 1 - Mathf.Exp(-10 * dt)); } yield return null;
            }
            Ta.speed = Ong.speed = 0; sound.Sfx("rise", .5f);

            // Máy nâng dần lên nhìn dọc bờ đông: mười cây cọc rải xuống từng chỗ, từ gần ra xa
            float len = Time.time; cam.Shot(() => { float k = Em(Mathf.Clamp01((Time.time - len) / 4.2f)); return (Vector3.Lerp(new(-10, 7, 35.5f), new(-15, 15.5f, 35), k), Vector3.Lerp(new(-24, 1, 22), new(-35, 0, 9), k), 50f); }, 1.8f); yield return new WaitForSeconds(1); CaHai(DangLam.Kieu.Xep, 1);
            for (int i = 0; i < ca.Length; i++) { var c = ca[ca.Length - 1 - i]; StartCoroutine(Tha(c, i + 1)); yield return new WaitForSeconds(.16f); }
            IEnumerator Tha(Transform c, int n) { var (p, q) = ChoNam(n); c.SetParent(transform, true); cocNam[n] = c; yield return Chay(.45f, t => c.SetPositionAndRotation(p + Vector3.up * (3.2f * (1 - t * t)), q * Quaternion.Euler(0, 0, 70 * (1 - t)))); sound.Sfx("thud", .6f, .8f + .05f * n); Bui(p, 7, .8f, Cat, 1.5f); Bui(p + Vector3.up * .3f, 5, .9f, Vang, .3f); Puff(p, 10, .7f); }
            yield return new WaitForSeconds(1.1f); khieng = false; Destroy(don.gameObject); CaHai(DangLam.Kieu.Khong); player.enabled = true; player.Teleport(ta.position + Vector3.up * .05f); doiTruong.Thoi(); cam.yaw = 250; cam.Shot(null); Busy = false; ui.HudVisible(true); State.FinishInscription(); ui.Toast(Content.rai);
        }
        /// <summary>Chỗ cọc nằm chờ: phía trong bờ, cạnh chỗ sẽ đóng, ngửa mặt chữ lên trời</summary>
        (Vector3, Quaternion) ChoNam(int n)
        {
            var p = Ground(slots[n - 1]); var trong = Bang(mieu.transform.position - p).normalized; var docBo = Quaternion.Euler(0, 14 * Mathf.Sin(n * 2.7f), 0) * Vector3.Cross(Vector3.up, trong); p = OnDat(p + trong * .85f); var truc = (OnDat(p + docBo * .7f) - OnDat(p - docBo * .7f)).normalized; return (p - truc * GiuaCoc + Vector3.up * .07f, Quaternion.LookRotation(Vector3.Cross(truc, Vector3.Cross(Vector3.up, truc)), truc));
        }

        // ---------- Dựng cọc nằm lên để đóng ----------
        Transform LayCoc(int n) { if (cocNam.Remove(n, out var t) && t) return t; t = Coc(transform, goChu); var (p, q) = ChoNam(n); t.SetPositionAndRotation(p, q); return t; }
        IEnumerator DungCoc(Transform t, Vector3 cho, Quaternion huong)
        {
            var p = t.position; var q = t.rotation; Ong.dang.Lam(DangLam.Kieu.Xep, 1); sound.Sfx("paper", .4f); yield return new WaitForSeconds(.16f); Ong.dang.Lam(DangLam.Kieu.Giu);
            yield return Chay(.42f, k => { float e = Em(k); t.SetPositionAndRotation(Vector3.Lerp(p, cho, e) + Vector3.up * (.38f * Mathf.Sin(e * Mathf.PI)), Quaternion.Slerp(q, huong, e)); }); sound.Sfx("thud", .5f); Puff(cho, 8, .3f);
        }
        /// <summary>Để sau: hạ cọc nằm lại chỗ cũ</summary>
        IEnumerator NgaCoc(Transform t, int n) { cocNam[n] = t; var (b, c) = ChoNam(n); var p = t.position; var q = t.rotation; for (float k = 0; k < 1 && driving != t; k += Time.deltaTime / .4f) { t.SetPositionAndRotation(Vector3.Lerp(p, b, Em(k)), Quaternion.Slerp(q, c, Em(k))); yield return null; } if (driving != t) t.SetPositionAndRotation(b, c); }
        /// <summary>Cọc chưa đóng gần nhất để làm tiếp luôn; 0 là hết, hoặc còn thì xa quá nên để người chơi tự đi</summary>
        int KeTiep(int vua)
        {
            var o = slots[vua - 1].Pos; int n = 0; float gan = 14; foreach (var x in slots) if (!State.Planted.Contains(x.order) && Flat(x.Pos, o) is var d && d < gan) { gan = d; n = x.order; }
            noiTiep = n > 0; return n;
        }
    }
}
