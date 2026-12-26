using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace HTK
{
    /// <summary>Phần biển của hải trình: trời từng chặng, đá, đảo, vết nước, thuyền trên sóng và các góc máy. Luật lái ở LaiGhe, luồng chơi ở HaiTrinh.cs.</summary>
    public partial class HaiTrinh
    {
        // Mỗi chặng một thời khắc: sáng sớm, hoàng hôn, đêm giông. Nước sâu, vừa, cạn, chân trời và đỉnh trời in xuống nước, nắng, độ sáng, hướng nắng, màu trời xa
        static readonly (string sau, string vua, string can, string anh, string dinh, string nang, float manh, Vector3 huong, string mu)[] Troi =
        {
            ("#0d3a5c", "#137a86", "#5fd0bf", "#e9f0e2", "#6fb2cf", "#fff0cf", .95f, new(-62, 74, 40), "#a9d3d6"), ("#1d2350", "#27566f", "#54a7a2", "#ffa27d", "#7f6fa8", "#ffbe8c", .9f, new(-80, 52, 30), "#c98a8c"), ("#191a3d", "#1f3f58", "#3f8d92", "#8d86b8", "#39457a", "#b4bff2", .55f, new(-58, 70, 36), "#2c3659")
        };
        /// <summary>Qua rạn cuối cùng thì mây tan, nắng hửng lên hai hòn đảo của Bãi Cát Vàng</summary>
        static readonly (string sau, string vua, string can, string anh, string dinh, string nang, float manh, Vector3 huong, string mu) Hung = ("#0f4a7c", "#168ea2", "#66dccb", "#fff0d2", "#74bbe2", "#ffeabf", 1.12f, new(-46, 60, 52), "#c6e4e4");
        float hung;
        /// <summary>Đêm giông của chặng cuối: mưa suốt từ lúc lái tới lúc dừng ở rạn thả dây dò, chỉ ngớt khi đã qua rạn</summary>
        bool DangMua => lai.chang == 2 && hung < .5f;
        void TroiChang(int c, float k)
        {
            var a = Troi[c]; string M(string x, string y) => k <= 0 ? x : "#" + ColorUtility.ToHtmlStringRGB(Color.Lerp(Web.Mau(x), Web.Mau(y), k)); sk.MauBien(M(a.sau, Hung.sau), M(a.vua, Hung.vua), M(a.can, Hung.can), M(a.anh, Hung.anh), M(a.dinh, Hung.dinh));
            sk.nang.color = Web.Mau(M(a.nang, Hung.nang)); sk.nang.intensity = Mathf.Lerp(a.manh, Hung.manh, k); sk.nang.transform.rotation = Quaternion.LookRotation(-Web.T3(Vector3.Lerp(a.huong, Hung.huong, k))); sk.nang.shadowStrength = .8f; RenderSettings.fogColor = sk.may.Cam.backgroundColor = Web.Mau(M(a.mu, Hung.mu)); sk.VomTroi(k > .5f ? "nang" : c == 0 ? "suong" : c == 1 ? "hoangHon" : "bao", Vector3.Lerp(a.huong, Hung.huong, k));
        }
        void DungCanhBien(int c)
        {
            sk.DonTam(); chim.Clear(); noi.Clear(); goc = new GameObject("Chang").transform; goc.SetParent(sk.Tam, false); float dau = c * LaiGhe.Chang; dayBien?.Bo(); var db = dayBien = new DayBien(dau); var ch = lai.Nay; var rng = new System.Random(40 + c); float R() => (float)rng.NextDouble();
            MeshRenderer Khoi(Mesh m, float x, float d, float y = 0) { var r = Hinh.Tao("Khoi", m, sk.vatLieu, Color.white, goc); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; r.receiveShadows = true; r.transform.position = Web.T3(x, y, -(dau + d)); return r; }
            Transform Vat(string ten, float x, float d, float y, float s, float ry) { var t = Object.Instantiate(sk.doDao.First(o => o.name == ten), goc).transform; t.SetPositionAndRotation(Web.T3(x, y, -(dau + d)), Quaternion.Euler(0, ry, 0)); t.localScale = Vector3.one * s; return t; }
            void Da(float x, float d, float r, bool hong) { Khoi(DungDao.Da(r, (int)(x * 7 + d * 3) + c * 100, hong), x, d); db.Da(x, -(dau + d), r); }
            // Đảo là prefab (Tools/dung-dao-bien.py) bán kính 30 m; vật kê thêm tính theo tọa độ của đảo, tự đứng lên mặt đất
            void Dao(J o)
            {
                float x = o["x"].F, d = o["d"].F, s = o["r"].F / 30, ry = o["ry"].F, cos = Mathf.Cos(ry * Mathf.Deg2Rad), sin = Mathf.Sin(ry * Mathf.Deg2Rad); var t = Vat(o["mau"].S, x, d, 0, s, ry); if (!o["xac"].B && t.Find("Model/Xac") is { } xac) xac.gameObject.SetActive(false);
                var dat = t.Find("Model/Dat").GetComponent<MeshFilter>(); db.Dao(dat.sharedMesh, dat.transform.localToWorldMatrix); foreach (var v in o["vat"]) { float a = v["x"].F * s, b = v["d"].F * s, vx = x + a * cos + b * sin, vd = d - a * sin + b * cos; Vat(v["ten"].S, vx, vd, db.Cao(vx, -(dau + vd)) - .05f, v["s"].F, v["ry"].F + ry); }
            }
            // Hòn đảo của Chương 1B: đặt sao cho chỗ ghe đậu ở 1B trùng đúng chỗ ghe cập bến, nên vào 1B thấy lại y cây cầu gỗ và bãi cát ấy
            void DaoBen(string ten, Vector3 ben)
            {
                var mau = sk.doDao.First(o => o.name == ten).transform; var cho = mau.Find("ChoGhe"); var q = Web.Q(0, Mathf.PI / 2 - ben.z, 0) * Quaternion.Inverse(cho.localRotation); var p = Web.T3(ben.x, 0, -(dau + ben.y)) - q * cho.localPosition;
                var t = Object.Instantiate(mau, p, q, goc); var dat = t.Find("DiaHinh").GetComponentInChildren<MeshFilter>(); db.Dao(dat.sharedMesh, dat.transform.localToWorldMatrix); dat.sharedMesh = db.DatNoi(dat.sharedMesh, dat.transform.localToWorldMatrix);
            }
            foreach (var o in ch.da) Da(o.x, o.d, o.r, true); foreach (var o in C["chang"][c]["dao"]) Dao(o); if (ch.ben is { } ben && C["chang"][c]["daoBen"].Co) DaoBen(C["chang"][c]["daoBen"].S, ben);
            // Dải rạn chắn ngang, chừa ba luồng; mỗi luồng hai phao cờ
            for (float x = -108; x <= 108; x += 6.6f) { float gan = LaiGhe.XLuong.Min(l => Mathf.Abs(x - l)); if (gan > LaiGhe.NuaLuong + 3.2f) Da(x, LaiGhe.Ran + (R() - .5f) * 5, 4.4f + R() * 1.6f, true); }
            foreach (var x in LaiGhe.XLuong) foreach (int s in new[] { -1, 1 }) { var t = Object.Instantiate(sk.haiTrinh["Phao"], goc); t.gameObject.SetActive(true); t.SetPositionAndRotation(Web.T3(x + s * LaiGhe.NuaLuong, 0, -(dau + LaiGhe.Ran - 7)), Web.Q(0, s == 1 ? 0 : Mathf.PI, 0)); t.localScale = Vector3.one * 1.15f; noi.Add(t); }
            for (int i = 0; i < 5; i++) { var t = Hinh.Tao("HaiAu", Hinh.HaiAu, sk.vatSang, Web.Mau("#fdf8ee"), goc); t.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; chim.Add(t.transform); }
            day = new GameObject("DayDo").transform; day.SetParent(goc, false); var q2 = Hinh.Tao("Day", Hinh.Hop, sk.vatSang, Web.Mau("#ffe4a8"), day).transform; q2.localPosition = Vector3.right * 2; q2.localScale = new(4, .16f, .16f); q2 = Hinh.Tao("Chi", Hinh.Cau, sk.vatSang, Web.Mau("#fff3cf"), day).transform; q2.localPosition = Vector3.right * 4; q2.localScale = Vector3.one * .8f;

            for (int i = 0; i < 3; i++) if (ch.sau[i] < D["SAFE_DEPTH"].I) db.Luong(LaiGhe.XLuong[i], -(dau + LaiGhe.Ran), LaiGhe.NuaLuong, .5f + ch.sau[i] * .22f); sk.DonBien(); db.Xong(goc, sk.vatLieu); TroiChang(c, hung = 0); sk.DatMua(c == 2, c == 2 ? .5f : 1);
            xo = new Vector4[4]; for (int i = 0; i < ch.xoay.Length && i < 4; i++) xo[i] = new(ch.xoay[i].x, -(dau + ch.xoay[i].d), ch.xoay[i].r); Shader.SetGlobalVectorArray("_HTXoay", xo); var gi = new Vector4[4]; for (int i = 0; i < ch.gio.Length && i < 4; i++) gi[i] = new(ch.gio[i].x, -(dau + ch.gio[i].d), ch.gio[i].w, ch.gio[i].l); Shader.SetGlobalVectorArray("_HTGio", gi);
        }
        DayBien dayBien; Vector4[] xo; readonly Vector4[] vetGui = new Vector4[32];
        void May(Camera c)
        {
            var h = lai; float t = Time.time, dt = Mathf.Min(Time.deltaTime, .1f); float lac = h.pha == LaiGhe.Pha.Lui ? 7 * Mathf.Sin(13 * h.qua) * Mathf.Exp(-1.6f * h.qua) : 0; var mui = new Vector2(Mathf.Sin(h.huong), Mathf.Cos(h.huong)); var p = Web.T3(h.x, 0, -h.d); float dayCho = Mathf.Lerp(.1f, 1, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-.4f, -7, dayBien.Cao(h.x, -h.d)))); var (cao, phap) = SongBien.Thuyen(p, Web.T3(mui.x, 0, -mui.y), t, dayCho, xo); p.y = cao - .15f;
            nghieng = Mathf.Lerp(nghieng, Mathf.Clamp(Mathf.DeltaAngle(huongCu * Mathf.Rad2Deg, h.huong * Mathf.Rad2Deg) / Mathf.Max(dt, .001f) * .16f, -10, 10), 1 - Mathf.Exp(-4 * dt)); huongCu = h.huong; sk.ghe.SetPositionAndRotation(p, Quaternion.FromToRotation(Vector3.up, phap) * Web.Q(0, Mathf.PI / 2 - h.huong, 0) * Quaternion.Euler(1.2f * Mathf.Sin(t * 1.1f) + nghieng + lac, 0, 0));
            if (h.chang == 2 && h.QuaRan && hung < 1) { float cu = hung; hung = Mathf.Min(1, hung + dt / 3.5f); TroiChang(2, Mathf.SmoothStep(0, 1, hung)); sk.DatMua(DangMua, Mathf.Pow(2, hung - cu)); }
            day.gameObject.SetActive(h.doLuc > .3f && !doNgang); day.SetPositionAndRotation(p + Vector3.up * 1.2f, Quaternion.Euler(0, 20, -14)); day.localScale = new(.2f + .8f * Mathf.Clamp01((2.4f - h.doLuc) * 1.4f), 1, 1);
            CanhDong(dt, h.toc > 2 && !chuyen);

            zoom = Mathf.Lerp(zoom, h.pha == LaiGhe.Pha.Ngam ? 1.3f : 1, 1 - Mathf.Exp(-1.6f * dt)); var muon = new Vector2(h.x * .72f + mui.x * 5, h.d + 11 + mui.y * 4); mayCho = mayMoi ? muon : Vector2.Lerp(mayCho, muon, 1 - Mathf.Exp(-3.2f * dt)); mayMoi = false;
            sk.bienHaiTrinh.transform.position = SongBien.Neo(Web.T3(mayCho.x, 0, -mayCho.y));
            // Nghiêng chừng 32 độ: thấy sườn đảo, cánh buồm và đường đi phía trước
            c.fieldOfView = 40; c.transform.position = Web.T3(mayCho.x, 31 * zoom, -mayCho.y + 49 * zoom); c.transform.LookAt(Web.T3(mayCho.x, 0, -mayCho.y)); RenderSettings.fogStartDistance = 85 * zoom; RenderSettings.fogEndDistance = 290 * zoom;
        }
        float nghieng, huongCu;
        /// <summary>Phần động của cảnh, chạy cả lúc lái lẫn lúc thả chì: vết nước tan dần, phao nhấp nhô, hải âu lượn</summary>
        void CanhDong(float dt, bool keVet)
        {
            var h = lai; float t = Time.time; var mui = new Vector2(Mathf.Sin(h.huong), Mathf.Cos(h.huong));
            // Vết nước: điểm mới sau đuôi ghe, tuổi tăng dần
            for (int i = 0; i < vet.Count; i++) vet[i] += Vector3.forward * (dt / 3.6f); vet.RemoveAll(v => v.z >= 1); if ((vetKe -= dt) < 0 && keVet) { vetKe = .125f; vet.Insert(0, new(h.x - mui.x * 5, -h.d + mui.y * 5, 0)); while (vet.Count > 31) vet.RemoveAt(31); }
            int n = Mathf.Min(32, vet.Count + 1); var dau = sk.ghe.position; vetGui[0] = keVet ? new(h.x + mui.x * 3, -h.d - mui.y * 3, 0) : vet.Count > 0 ? vet[0] : new(-dau.x, dau.z, 1); var hop = new Vector4(vetGui[0].x, vetGui[0].y, vetGui[0].x, vetGui[0].y); for (int i = 1; i < n; i++) { var v = vetGui[i] = new(vet[i - 1].x, vet[i - 1].y, vet[i - 1].z); hop = new(Mathf.Min(hop.x, v.x), Mathf.Min(hop.y, v.y), Mathf.Max(hop.z, v.x), Mathf.Max(hop.w, v.y)); } Shader.SetGlobalVectorArray("_HTVet", vetGui); Shader.SetGlobalVector("_HTVetHop", hop + new Vector4(-8, -8, 8, 8)); Shader.SetGlobalVector("_HTSo", new Vector4(h.chang == 2 ? .10f * (1 - hung) : 0, n, h.chang == 2 ? 1 - hung : 0, sk.Chop));
            for (int i = 0; i < noi.Count; i++) { var w = noi[i].position; w.y = SongBien.Cao(w, t) * .4f; noi[i].position = w; }
            for (int i = 0; i < chim.Count; i++) { float a = t * (.22f + .03f * i) + i * 1.9f; var w = new Vector3(Mathf.Cos(a) * (22 + 5 * i), 8 + i * 1.3f, -h.d - 34 + Mathf.Sin(a) * (17 + 4 * i)); chim[i].SetPositionAndRotation(Web.T3(w), Quaternion.LookRotation(Web.T3(-Mathf.Sin(a), 0, Mathf.Cos(a)))); chim[i].localScale = new(1.3f, 1.3f * (1 + 1.6f * Mathf.Sin(t * 7 + i * 2)), 1.3f); }
        }

        // ---------- Góc máy ----------
        enum Goc { San, Lai, CapBen } Goc gocMay; readonly LuotMay luot = new();
        /// <summary>Đặt ghe trên sóng, chọn góc máy của lúc này rồi lướt êm từ góc trước sang</summary>
        void MayGhe(Camera c) { May(c); if (gocMay == Goc.San) canh.May(c); else if (gocMay == Goc.CapBen) MayCapBen(c); luot.Noi(c, Xa(gocMay), Vat); }
        void DoiGoc(Goc moi, float giay) { luot.Tu(sk.may.Cam, giay, Xa(gocMay), Vat); gocMay = moi; }
        Vector3 Vat => new(sk.ghe.position.x, 0, sk.ghe.position.z); float Xa(Goc g) => g == Goc.San ? 6 : g == Goc.Lai ? 58 * zoom : 26;
        /// <summary>Ghe tự vào bến: máy hạ thấp dần xuống bên mạn, đảo hiện ra sau cánh buồm</summary>
        void MayCapBen(Camera c)
        {
            float k = LuotMay.Em(lai.capBen); var p = sk.ghe.position; p.y = 0; var truoc = Web.T3(Mathf.Sin(lai.huong), 0, -Mathf.Cos(lai.huong)); var ben = Web.T3(Mathf.Cos(lai.huong), 0, Mathf.Sin(lai.huong)); c.fieldOfView = 40;
            c.transform.position = p + Vector3.Lerp(ben * 13 - truoc * 36 + Vector3.up * 19, ben * 17 - truoc * 11 + Vector3.up * 7.5f, k); c.transform.LookAt(p + Vector3.Lerp(truoc * 16, truoc * 4 + Vector3.up * 3.2f, k)); RenderSettings.fogStartDistance = 110; RenderSettings.fogEndDistance = 420;
        }
    }
}
