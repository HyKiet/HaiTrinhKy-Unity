using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HTK
{
    /// <summary>Cảnh phim cuối 1B: tàu buôn mắc cạn (thiếu cây) hoặc cả ba người lên ghe, nhổ neo, cây trên đảo lớn dần rồi tàu buôn đi qua an toàn.</summary>
    public partial class IslandGame
    {
        /// <summary>Ngả nắng về chiều trong cảnh tàu buôn (0 = ban ngày, 1 = chiều tối)</summary>
        IEnumerator Dusk(float to, float giay = 2.5f)
        {
            day ??= (sun.color, sun.intensity, RenderSettings.fogColor, RenderSettings.ambientSkyColor, RenderSettings.ambientEquatorColor); var d = day.Value; float from = dusk; AnhSang.Dat(to > .5f ? "hoangHon" : "dao1B", giay);
            for (float t = 0; t <= 1; t += Time.deltaTime / giay)
            {
                dusk = Mathf.Lerp(from, to, Mathf.SmoothStep(0, 1, t));
                sun.color = Color.Lerp(d.sun, new Color(1, .62f, .36f), dusk); sun.intensity = Mathf.Lerp(d.power, .95f, dusk); sky.material.SetColor("_BaseColor", Color.Lerp(Color.white, new Color(1, .70f, .60f), dusk));
                RenderSettings.fogColor = Color.Lerp(d.fog, new Color(.93f, .68f, .56f), dusk); RenderSettings.ambientSkyColor = Color.Lerp(d.top, new Color(.62f, .55f, .72f), dusk); RenderSettings.ambientEquatorColor = Color.Lerp(d.side, new Color(.78f, .60f, .58f), dusk);
                yield return null;
            }
        }
        (Color sun, float power, Color fog, Color top, Color side)? day; float dusk;

        IEnumerator Ship(bool aground, Action<Transform> started)
        {
            var from = new Vector3(-175, 0, -55); Vector3[] path;
            if (aground)
            {
                var goal = new Vector3(-18, 0, 8); var p = from; var step = (goal - from).normalized;
                while (Vector3.Distance(p, goal) > 5 && Content.height.Sample(p.x, p.z) < -2.6f) p += step;
                path = new[] { from, Vector3.Lerp(from, p, .5f), p };
            }
            else path = new[] { from, new Vector3(-105, 0, 5), new Vector3(-150, 0, 85) };
            var ship = Instantiate(shipPrefab, from, Quaternion.identity).transform; started(ship);
            // Mũi tàu trong model hướng về -X
            var bow = Quaternion.Euler(0, 90, 0); float dur = 6.5f; float tilt = 0;
            Vector3 At(float t) => aground ? Vector3.Lerp(path[0], path[2], t) : Vector3.Lerp(Vector3.Lerp(path[0], path[1] * 1.0f, t), Vector3.Lerp(path[1], path[2], t), t);
            for (float t = 0; t < 1; t += Time.deltaTime / dur)
            {
                float e = aground ? 1 - Mathf.Pow(1 - t, 1.6f) : t; var p = At(e); var d = At(Mathf.Min(1, e + .02f)) - At(Mathf.Max(0, e - .02f)); d.y = 0;
                ship.SetPositionAndRotation(p + Vector3.up * (.15f * Mathf.Sin(Time.time * 1.1f)), Quaternion.LookRotation(d) * bow * Quaternion.Euler(1.8f * Mathf.Sin(Time.time * 1.3f), 0, 0)); yield return null;
            }
            if (!aground) yield break;
            sound.Sfx("bad"); sound.Sfx("wave"); var rest = ship.rotation; var at = ship.position;
            for (float t = 0; t < 1; t += Time.deltaTime / .9f) { tilt = Mathf.SmoothStep(0, 17, t); ship.SetPositionAndRotation(at + Vector3.down * (.5f * t), rest * Quaternion.Euler(tilt, 0, tilt * .25f)); yield return null; }
        }
        IEnumerator RunAground()
        {
            cutscene = true; Busy = true; ui.HudVisible(false); StartCoroutine(Dusk(1)); ui.Caption(Content.tauHien); Transform ship = null; var look = new Vector3(-150, 6, -45);
            cam.Shot(() => { if (ship) look = Vector3.Lerp(look, ship.position + Vector3.up * 5, 1 - Mathf.Exp(-3 * Time.deltaTime)); return (new Vector3(-24, 13, 30), look, 34f); });
            yield return Ship(true, s => ship = s); yield return new WaitForSeconds(.5f);
            bool back = false; ui.Aground(Content.aground, () => back = true); while (!back) yield return null;
            Destroy(ship.gameObject); StartCoroutine(Dusk(0)); cam.Shot(null); ui.HudVisible(true); cutscene = false; Busy = false; Refresh();
        }
        // Chỗ đứng trên boong, tọa độ riêng của ghe (mũi ghe là -x, bờ đảo ở phía -z)
        /// <summary>Hết dốc lên cầu gỗ, rồi tới đầu cầu sát mạn ghe</summary>
        Vector3[] cauVan => new[] { dock + new Vector3(0, .88f, 5), dock + new Vector3(0, .88f, 16.4f) };
        static readonly Vector3 BoongTa = new(-.25f, .8f, -.35f), BoongOng = new(.85f, .8f, -1.15f), BoongCai = new(-1.75f, .91f, .75f), BuocXuong = new(0, .8f, -1.3f);
        Transform Ghe => boats[0].transform; bool caiTrenGhe;
        /// <summary>Gọi người chơi xong thì cai thuyền ra ghe trước. Chỉ dời lúc máy quay không nhìn thấy ông.</summary>
        IEnumerator CaiRaGhe() { var c = cam.GetComponent<Camera>(); while (!caiTrenGhe) { var v = c.WorldToViewportPoint(caiThuyen.transform.position + Vector3.up); if (!cutscene && (v.z < 0 || v.x < -.1f || v.x > 1.1f || v.z > 60)) CaiLenGhe(); yield return new WaitForSeconds(.3f); } }
        void CaiLenGhe()
        {
            if (caiTrenGhe) return; caiTrenGhe = true; var t = caiThuyen.transform; foreach (var x in t.GetComponentsInChildren<Collider>()) x.enabled = false;
            t.SetParent(Ghe, true); t.position = Ghe.TransformPoint(BoongCai); t.rotation = Quaternion.LookRotation(Bang(dock - t.position)); caiThuyen.DatGoc(); caiThuyen.dang.Lam(DangLam.Kieu.Vay);
        }
        static Vector3 Bang(Vector3 a) { a.y = 0; return a; }
        IEnumerator Leave()
        {
            cutscene = true; Busy = true; ui.HudVisible(false); foreach (var s in spots) if (s.vien != null) s.vien.an = true;
            var body = player.transform; int xong = 0; player.Release(); CaiLenGhe(); doiTruong.DiCung(); doiTruong.TuDo = true; var ong = doiTruong.transform;
            cam.Shot(() => (new Vector3(dock.x + 11, 6.2f, dock.z + 5), Vector3.Lerp(dock, deck, .55f) + Vector3.up * 1.4f, 46f));
            IEnumerator Di(Transform ai, PlayerRig r, Vector3 to, float nhanh, bool trenGhe = false)
            {
                Vector3 Dang() => trenGhe ? ai.localPosition : ai.position; var a = Dang(); float dur = Mathf.Max(.15f, Vector3.Distance(a, to) / nhanh); r.speed = nhanh;
                for (float t = 0; t < 1; t += Time.deltaTime / dur)
                {
                    var p = Vector3.Lerp(a, to, t); if (trenGhe) ai.localPosition = p; else ai.position = p; var d = Bang(trenGhe ? Ghe.TransformVector(to - a) : to - a); if (d.sqrMagnitude > .001f) ai.rotation = Quaternion.Slerp(ai.rotation, Quaternion.LookRotation(d), 1 - Mathf.Exp(-12 * Time.deltaTime)); yield return null;
                }
                if (trenGhe) ai.localPosition = to; else ai.position = to; r.speed = 0;
            }
            IEnumerator Quay(Transform ai, Func<Vector3> nhin, float giay) { for (float t = 0; t < giay; t += Time.deltaTime) { var d = Bang(nhin() - ai.position); if (d.sqrMagnitude > .01f) ai.rotation = Quaternion.Slerp(ai.rotation, Quaternion.LookRotation(d), 1 - Mathf.Exp(-9 * Time.deltaTime)); yield return null; } }
            IEnumerator LenGhe(Transform ai, PlayerRig r, Vector3 cho, float tre)
            {
                yield return new WaitForSeconds(tre); yield return Di(ai, r, dock, Mathf.Clamp(Flat(ai.position, dock) / 2.2f, 3.4f, 9)); foreach (var p in cauVan) yield return Di(ai, r, p, 5); yield return Di(ai, r, deck, 3.6f); ai.SetParent(Ghe, true); sound.Sfx("thud", .4f);
                yield return Di(ai, r, BuocXuong, 2.6f, true); yield return Di(ai, r, cho, 2.4f, true); yield return Quay(ai, () => caiThuyen.transform.position, .5f); xong++;
            }
            StartCoroutine(LenGhe(ong, Ong, BoongOng, 1.1f)); StartCoroutine(LenGhe(body, Ta, BoongTa, 0)); while (body.parent != Ghe) yield return null;

            // Trên boong: cai thuyền và người chơi vào khung hình, bờ đảo ở phía sau
            cam.Shot(() => (Ghe.TransformPoint(new Vector3(.35f, 2.75f, 4.9f)), Ghe.TransformPoint(new Vector3(-.5f, 1.45f, -.6f)), 42f)); while (xong < 2) yield return null;
            caiThuyen.dang.Lam(DangLam.Kieu.Khong); Noi("cai_len_ghe", 3.2f); caiThuyen.speaking = true; yield return new WaitForSeconds(2.4f); caiThuyen.speaking = false; caiThuyen.dang.Lam(DangLam.Kieu.Chi); sound.Sfx("rise", .5f); boats[0].Sail(); sound.Sfx("wave"); yield return new WaitForSeconds(1.4f); caiThuyen.dang.Lam(DangLam.Kieu.Khong);
            Vector3 Dao() => mieu.transform.position; StartCoroutine(Quay(ong, Dao, 1.2f)); StartCoroutine(Quay(body, Dao, 1.6f)); Noi("nhat_ngoai_nhin", 3.6f); yield return new WaitForSeconds(1); Ong.dang.Lam(DangLam.Kieu.Chi); yield return new WaitForSeconds(2.4f);

            // Ghe ra khơi
            ui.Cau(null, null, 0); ui.Caption(Content.leaveLines[0]); var bo = new Vector3(dock.x + 9, 4.4f, dock.z + 3); float nhoNeo = Time.time; cam.Shot(() => (bo + Vector3.up * (8 * Mathf.Sin(Mathf.PI * Mathf.Clamp01((Time.time - nhoNeo) / 2.4f))), Ghe.position + Vector3.up * 3.2f, 44f), 2.4f); /* vòng lên cao cho khỏi xuyên mui ghe */ Ong.dang.Lam(DangLam.Kieu.Vay); Ta.dang.Lam(DangLam.Kieu.Vay); yield return new WaitForSeconds(4.6f);
            yield return CayLon();
            StartCoroutine(Dusk(1)); ui.Caption(Content.safePass); Transform ship = null; var look = new Vector3(-140, 8, -30);
            cam.Shot(() => { if (ship) look = Vector3.Lerp(look, ship.position + Vector3.up * 5, 1 - Mathf.Exp(-3 * Time.deltaTime)); return (new Vector3(-24, 13, 30), look, 34f); }, 2.6f);
            yield return Ship(false, s => ship = s);
            sound.Sfx("paper"); /* từ Game thì câu "hai năm sau" để cảnh toàn đồ nói */ ui.Ending(CauNoi.TuGame ? System.Array.Empty<string>() : Content.leaveLines[1..], Content.leaveCard, () =>
            {
                if (!CauNoi.TuGame) { SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); return; }
                CauNoi.TuGame = false; CauNoi.Xong = true; StartCoroutine(VeGame());
            });
        }
        /// <summary>Sóng phủ kín rồi mới về cảnh Game; con sóng đi theo và rút xuống ở bên ấy</summary>
        IEnumerator VeGame() { CatGhi(); ui.TatDem(); sound.Sfx("wave", .8f); song ??= new SongPhu(); yield return song.Dang(1.2f); CauNoi.Song = song; SceneManager.LoadScene(CauNoi.CanhGame); }
        /// <summary>Mấy mùa trôi qua trên đảo: nắng lên xuống, cây con lớn thành hàng cây quanh miếu</summary>
        IEnumerator CayLon()
        {
            ui.Caption(Content.cayLon); var c = mieu.transform.position; float t0 = Time.time; cam.Shot(() => (c + new Vector3(-13 + (Time.time - t0) * .9f, 6.4f, 17), c + new Vector3(0, 2, 1), 46f), 2.6f); yield return new WaitForSeconds(1.8f); var lon = new System.Collections.Generic.List<Transform>();
            foreach (var (n, con) in cayCon) { var t = Instantiate(treePrefab, trees[n - 1], Quaternion.Euler(0, n * 77, 0), transform).transform; foreach (var x in t.GetComponentsInChildren<Collider>()) x.enabled = false; t.localScale = Vector3.one * .01f; lon.Add(t); }
            StartCoroutine(Mua()); for (float t = 0; t < 1; t += Time.deltaTime / 4.4f)
            {
                int i = 0; foreach (var (n, con) in cayCon) { float k = Mathf.Clamp01(t * 1.35f - i * .09f), bac = (Mathf.Floor(k * 3) + Nay(Mathf.Clamp01(k * 3 % 1 * 1.6f))) / 3; if (k >= 1) bac = 1; lon[i].localScale = Vector3.one * Mathf.Max(.01f, bac * (.6f + .05f * n)); if (con) con.localScale = Vector3.one * Mathf.Clamp01(1 - k * 4); i++; } yield return null;
            }
            yield return new WaitForSeconds(.8f);
            IEnumerator Mua() { for (int i = 0; i < 2; i++) { yield return Dusk(.75f, .95f); yield return Dusk(0, .95f); } }
        }
    }
}
