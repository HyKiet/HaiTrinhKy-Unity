using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace HTK
{
    /// <summary>1A: ghép hải đồ, lái ghe ba chặng, xếp hai trang ghi chép phương Tây</summary>
    public class HaiTrinh : HoatDong
    {
        static J D => ND.G["ch1Voyage"]; enum B { HaiDo, Lai, GhiChep }
        B b; GhepO ghep; public LaiGhe lai; float luong = 100, matCu, zoom = 1, vetKe; LaiGhe.Pha phaCu; Label chang, nuoc, trangThai; VisualElement tienDo, banLai, banNuoc, nutNho, nutDung, soLai, the; bool dung, sanSang; Transform day, goc; string tinRieng; float tinHet;
        readonly Label[] nhanLuong = new Label[3]; readonly List<Vector3> vet = new(); readonly List<Transform> chim = new(), noi = new(); static J C => ND.G["haiTrinh"]; static J T => C["chu"]; Vector2 mayCho; bool mayMoi;
        public override San San => San.Ban; public override string NenAnh => "boi-canh/khoang-tau"; public override string Khi => "ch1";
        public override void Vao() { b = B.HaiDo; Buoc = Nhom("quests", "VOYAGE_QUEST")["map"].S; var o = Ban(); U.L(o, "ban-tua lora", Chu["voyage"]["map"]["title"].S); ghep = new GhepO(this, o, D["OLD_MAP"], GhepO.Kieu.HaiDo, "map", Loi, XongHaiDo); }
        void XongHaiDo() { td.MoThe(1); b = B.Lai; g.DoiCanh(San.HaiTrinh, "haiTrinh", null, BatDauLai); }

        // ---------- Lái ghe, nhìn từ trên xuống ----------
        void BatDauLai()
        {
            lai = new LaiGhe(D["LEGS"], D["SAFE_DEPTH"].I, C["chang"]); Lop.Clear(); for (int i = 0; i < 3; i++) { nhanLuong[i] = U.L(Lop, "nhan-giay b", ""); nhanLuong[i].pickingMode = PickingMode.Ignore; }
            soLai = U.O(Lop, "lai-so"); chang = U.L(soLai, "lora b", ""); tienDo = U.O(U.O(soLai, "thanh-khung"), "thanh-ruot"); nuoc = U.L(soLai, "nho", "");
            banLai = U.O(Lop, "lai-ban"); trangThai = U.L(banLai, "lai-tin b", ""); void Lai(string s, Action<bool> dat) { var n = U.Nut(banLai, "nut lai-nut", s, null); n.RegisterCallback<PointerDownEvent>(_ => dat(true), TrickleDown.TrickleDown); n.RegisterCallback<PointerUpEvent>(_ => dat(false)); n.RegisterCallback<PointerCaptureOutEvent>(_ => dat(false)); }
            Lai("‹ A", v => nutTrai = v); Lai("W · " + T["buom"].S, v => nutNhanh = v); U.Nut(banLai, "nut nut-nhe", "S · " + T["do"].S, Do); Lai("D ›", v => nutPhai = v); banNuoc = U.O(Lop, "lai-ban hide"); var phu = U.O(Lop, "lai-phu"); nutNho = U.Nut(phu, "nut nut-nhe hide", T["nho"].S, () => { lai.tuLai = !lai.tuLai; if (lai.tuLai) nhoGiup = true; }); nutDung = U.Nut(phu, "nut nut-nhe", T["dung"].S, () => dung = !dung);
            var h = sk.haiTrinh; foreach (var n in new[] { "Phao", "Ran", "Con" }) h[n].gameObject.SetActive(false); sk.may.tuDat = May; VaoChang();
        }
        bool nutTrai, nutPhai, nutNhanh;
        void VaoChang()
        {
            int c = lai.chang; var l = D["LEGS"][c]; phaCu = lai.pha; sanSang = true; vet.Clear(); zoom = 1.7f; mayMoi = true; Buoc = string.Format(Chu["voyage"]["sail"].S, c + 1, D["LEGS"].Count); DungCanhBien(c); var loi = c == 0 ? ND.Nhip("mapDone") : new List<Cau>(); loi.Add(new Cau("caiThuyen", "calm", l["line"].S));
            the?.RemoveFromHierarchy(); the = null; Noi(loi, () => TheTen(l["title"].S));
        }
        /// <summary>Tên chặng hiện lớn ở góc rồi nhường chỗ cho bảng hải trình</summary>
        void TheTen(string ten)
        {
            var t = ten.Split(" · "); the = U.O(Lop, "ten-chang"); the.pickingMode = PickingMode.Ignore; var ho = U.O(the, "ten-chang-la-ban"); ho.generateVisualContent += LaBan; var c = U.O(the, ""); U.L(c, "ten-chang-nho", t[0].ToUpper()); U.L(c, "ten-chang-to", t[^1].ToUpper()); U.Vao(the, "ngang"); var nay = the; U.Hien(soLai, false);
            Hen(3.4f, () => { if (the == nay) { nay.RemoveFromHierarchy(); the = null; } U.Hien(soLai, true); });
        }
        static void LaBan(MeshGenerationContext m)
        {
            var p = m.painter2D; var o = m.visualElement.contentRect.center; float r = o.x - 3; p.strokeColor = Web.Mau("#f0c471"); p.lineWidth = 3; p.BeginPath(); p.Arc(o, r * .78f, 0, 360); p.Stroke();
            for (int i = 0; i < 8; i++) { float dai = i % 2 == 0 ? r : r * .5f, a = i * Mathf.PI / 4; Vector2 V(float g, float x) => o + new Vector2(Mathf.Sin(g), -Mathf.Cos(g)) * x; for (int k = -1; k <= 1; k += 2) { p.fillColor = Web.Mau(k < 0 ? "#f7d793" : "#b9822f"); p.BeginPath(); p.MoveTo(o); p.LineTo(V(a, dai)); p.LineTo(V(a + k * Mathf.PI / 8, r * .24f)); p.LineTo(o); p.Fill(); } }
        }

        // Mỗi chặng một thời khắc: sáng sớm, hoàng hôn, đêm giông. Nước sâu, vừa, cạn, ánh trời, nắng, độ sáng
        static readonly (string sau, string vua, string can, string anh, string nang, float manh, Vector3 huong)[] Troi =
        {
            ("#0d3a5c", "#137a86", "#5fd0bf", "#ffe3b0", "#fff0cf", .95f, new(-62, 74, 40)), ("#1d2350", "#27566f", "#54a7a2", "#ff9c77", "#ffbe8c", .9f, new(-80, 52, 30)), ("#191a3d", "#1f3f58", "#3f8d92", "#b889b4", "#b4bff2", .55f, new(-58, 70, 36))
        };
        void DungCanhBien(int c)
        {
            sk.DonTam(); chim.Clear(); noi.Clear(); goc = new GameObject("Chang").transform; goc.SetParent(sk.Tam, false); float dau = c * LaiGhe.Chang; var da = new List<Vector4>(); var ch = lai.Nay; var rng = new System.Random(40 + c); float R() => (float)rng.NextDouble();
            void Khoi(Mesh m, float x, float d, float y = 0) { var r = Hinh.Tao("Khoi", m, sk.vatLieu, Color.white, goc); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; r.receiveShadows = true; r.transform.position = Web.T3(x, y, -(dau + d)); }
            Transform Vat(string ten, float x, float d, float y, float s, float ry) { var t = Object.Instantiate(sk.doDao.First(o => o.name == ten), goc).transform; t.SetPositionAndRotation(Web.T3(x, y, -(dau + d)), Quaternion.Euler(0, ry, 0)); t.localScale = Vector3.one * s; return t; }
            void Da(float x, float d, float r, bool hong) { Khoi(DungDao.Da(r, (int)(x * 7 + d * 3) + c * 100, hong), x, d); da.Add(new(x, -(dau + d), r * .86f, 4.5f)); }
            void Dao(J o)
            {
                float x = o["x"].F, d = o["d"].F, r = o["r"].F; int hat = (int)(x + d); bool co = o["co"].B; Khoi(DungDao.Dao(r, hat, co), x, d); da.Add(new(x, -(dau + d), r * 1.02f, 11)); int cay = o["cay"].I;
                for (int i = 0; i < cay; i++) { float a = i * 2.4f + hat, q = r * (.12f + .5f * Mathf.Sqrt((i + .5f) / cay)); Vat(i % 3 == 2 ? "CayBangVuong" : "CayPhongBa", x + Mathf.Cos(a) * q, d + Mathf.Sin(a) * q, co ? 1.6f : .8f, .62f + .3f * R(), R() * 360); }
                for (int i = 0; i < 4; i++) { float a = i * 1.7f + hat * .3f; Khoi(DungDao.Da(r * .15f, hat + i, true), x + Mathf.Cos(a) * r * 1.03f, d + Mathf.Sin(a) * r * 1.03f); }
                foreach (var v in o["vat"]) Vat(v["ten"].S, x + v["x"].F, d + v["d"].F, v["y"].F, v["s"].F, v["ry"].F);
            }
            foreach (var o in ch.da) Da(o.x, o.d, o.r, true); foreach (var o in C["chang"][c]["dao"]) Dao(o);
            // Dải rạn chắn ngang, chừa ba luồng; mỗi luồng hai phao cờ
            for (float x = -76; x <= 76; x += 6.6f) { float gan = LaiGhe.XLuong.Min(l => Mathf.Abs(x - l)); if (gan > LaiGhe.NuaLuong + 3.2f) Da(x, LaiGhe.Ran + (R() - .5f) * 5, 4.4f + R() * 1.6f, true); }
            foreach (var x in LaiGhe.XLuong) foreach (int s in new[] { -1, 1 }) { var t = Object.Instantiate(sk.haiTrinh["Phao"], goc); t.gameObject.SetActive(true); t.SetPositionAndRotation(Web.T3(x + s * LaiGhe.NuaLuong, 0, -(dau + LaiGhe.Ran - 7)), Web.Q(0, s == 1 ? 0 : Mathf.PI, 0)); t.localScale = Vector3.one * 1.15f; noi.Add(t); }
            for (int i = 0; i < 5; i++) { var t = Hinh.Tao("HaiAu", Hinh.HaiAu, sk.vatSang, Web.Mau("#fdf8ee"), goc); t.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; chim.Add(t.transform); }
            day = new GameObject("DayDo").transform; day.SetParent(goc, false); var q2 = Hinh.Tao("Day", Hinh.Hop, sk.vatSang, Web.Mau("#ffe4a8"), day).transform; q2.localPosition = Vector3.right * 2; q2.localScale = new(4, .16f, .16f); q2 = Hinh.Tao("Chi", Hinh.Cau, sk.vatSang, Web.Mau("#fff3cf"), day).transform; q2.localPosition = Vector3.right * 4; q2.localScale = Vector3.one * .8f;

            var m = sk.bienHaiTrinh.material; var k = Troi[c]; m.SetColor("_Deep", Web.Mau(k.sau)); m.SetColor("_Mid", Web.Mau(k.vua)); m.SetColor("_Shallow", Web.Mau(k.can)); m.SetColor("_Anh", Web.Mau(k.anh)); sk.bienHaiTrinh.transform.position = Web.T3(0, 0, -dau - 170); sk.nang.color = Web.Mau(k.nang); sk.nang.intensity = k.manh; sk.nang.transform.rotation = Quaternion.LookRotation(-Web.T3(k.huong)); sk.nang.shadowStrength = .8f; sk.DatMua(c == 2, c == 2 ? .5f : 1);
            soDa = Mathf.Min(40, da.Count); var a40 = new Vector4[40]; for (int i = 0; i < soDa; i++) a40[i] = da[i]; Shader.SetGlobalVectorArray("_HTDa", a40); var xo = new Vector4[4]; for (int i = 0; i < ch.xoay.Length && i < 4; i++) xo[i] = new(ch.xoay[i].x, -(dau + ch.xoay[i].d), ch.xoay[i].r); Shader.SetGlobalVectorArray("_HTXoay", xo); var gi = new Vector4[4]; for (int i = 0; i < ch.gio.Length && i < 4; i++) gi[i] = new(ch.gio[i].x, -(dau + ch.gio[i].d), ch.gio[i].w, ch.gio[i].l); Shader.SetGlobalVectorArray("_HTGio", gi);
            Shader.SetGlobalVectorArray("_HTLuong", Enumerable.Range(0, 3).Select(i => new Vector4(LaiGhe.XLuong[i], -(dau + LaiGhe.Ran), ch.sau[i] < D["SAFE_DEPTH"].I ? 1 - ch.sau[i] * .1f : 0)).ToArray());
        }
        int soDa; readonly Vector4[] vetGui = new Vector4[32];
        void May(Camera c)
        {
            var h = lai; float t = Time.time, dt = Mathf.Min(Time.deltaTime, .1f); float lac = h.pha == LaiGhe.Pha.Lui ? 7 * Mathf.Sin(13 * h.qua) * Mathf.Exp(-1.6f * h.qua) : 0; var p = Web.T3(h.x, .1f * Mathf.Sin(t * 1.5f) - .15f, -h.d);
            nghieng = Mathf.Lerp(nghieng, Mathf.Clamp(Mathf.DeltaAngle(huongCu * Mathf.Rad2Deg, h.huong * Mathf.Rad2Deg) / Mathf.Max(dt, .001f) * .16f, -10, 10), 1 - Mathf.Exp(-4 * dt)); huongCu = h.huong; sk.ghe.SetPositionAndRotation(p, Web.Q(0, Mathf.PI / 2 - h.huong, 0) * Quaternion.Euler(1.6f * Mathf.Sin(t * 1.1f) + nghieng + lac, 0, 1.2f * Mathf.Sin(t * 1.4f)));
            day.gameObject.SetActive(h.doLuc > .3f); day.SetPositionAndRotation(p + Vector3.up * 1.2f, Quaternion.Euler(0, 20, -14)); day.localScale = new(.2f + .8f * Mathf.Clamp01((2.4f - h.doLuc) * 1.4f), 1, 1);
            // Vết nước: điểm mới sau đuôi ghe, tuổi tăng dần
            var mui = new Vector2(Mathf.Sin(h.huong), Mathf.Cos(h.huong)); for (int i = 0; i < vet.Count; i++) vet[i] += Vector3.forward * (dt / 3.6f); vet.RemoveAll(v => v.z >= 1); if ((vetKe -= dt) < 0 && h.pha != LaiGhe.Pha.Cho) { vetKe = .125f; if (h.toc > 2) vet.Insert(0, new(h.x - mui.x * 5, -h.d + mui.y * 5, 0)); while (vet.Count > 31) vet.RemoveAt(31); }
            int n = Mathf.Min(32, vet.Count + 1); vetGui[0] = new(h.x + mui.x * 3, -h.d - mui.y * 3, 0); for (int i = 1; i < n; i++) vetGui[i] = new(vet[i - 1].x, vet[i - 1].y, vet[i - 1].z); Shader.SetGlobalVectorArray("_HTVet", vetGui); Shader.SetGlobalVector("_HTSo", new Vector4(soDa, n, h.chang == 2 ? 1 : 0, sk.Chop));
            for (int i = 0; i < noi.Count; i++) { var w = noi[i].position; w.y = .25f * Mathf.Sin(t * 1.7f + i); noi[i].position = w; }
            for (int i = 0; i < chim.Count; i++) { float a = t * (.22f + .03f * i) + i * 1.9f; var w = new Vector3(Mathf.Cos(a) * (22 + 5 * i), 15 + i * 1.6f, -h.d - 14 + Mathf.Sin(a) * (17 + 4 * i)); chim[i].SetPositionAndRotation(Web.T3(w), Quaternion.LookRotation(Web.T3(-Mathf.Sin(a), 0, Mathf.Cos(a)))); chim[i].localScale = new(2.1f, 2.1f * (1 + 1.6f * Mathf.Sin(t * 7 + i * 2)), 2.1f); }

            zoom = Mathf.Lerp(zoom, h.pha == LaiGhe.Pha.Ngam ? 1.35f : g.Thoai.Dang ? 1.18f : 1, 1 - Mathf.Exp(-1.6f * dt)); var muon = new Vector2(h.x * .72f + mui.x * 5, h.d + 9 + mui.y * 4); mayCho = mayMoi ? muon : Vector2.Lerp(mayCho, muon, 1 - Mathf.Exp(-3.2f * dt)); mayMoi = false;
            c.fieldOfView = 36; c.transform.position = Web.T3(mayCho.x, 82 * zoom, -mayCho.y + 43 * zoom); c.transform.LookAt(Web.T3(mayCho.x, 0, -mayCho.y)); RenderSettings.fogStartDistance = 600; RenderSettings.fogEndDistance = 1200;
        }
        float nghieng, huongCu;
        void Do() { if (dung || g.Thoai.Dang || lai.pha != LaiGhe.Pha.Chay || lai.doLuc > 0) return; lai.Do(); Sfx("click"); }
        void Tin(string s, float giay = 2.6f) { tinRieng = s; tinHet = Time.time + giay; }
        public override void Khung(float dt)
        {
            if (b != B.Lai || !sanSang) return; var k = Keyboard.current; lai.trai = nutTrai || k != null && (k.aKey.isPressed || k.leftArrowKey.isPressed); lai.phai = nutPhai || k != null && (k.dKey.isPressed || k.rightArrowKey.isPressed); lai.nhanh = nutNhanh || k != null && (k.wKey.isPressed || k.upArrowKey.isPressed); if (k != null && (k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame)) Do();
            if (!dung) for (float t = dt; t > 0; t -= 1 / 60f) { lai.Buoc(Mathf.Min(t, 1 / 60f)); Viec1(); } var h = lai; var l = D["LEGS"][h.chang]; int an = D["SAFE_DEPTH"].I;
            if (phaCu != h.pha) { phaCu = h.pha; if (h.pha == LaiGhe.Pha.Ngam) Sfx("ok"); if (h.pha == LaiGhe.Pha.Cho) { if (l["resupply"].S != "") HoiNuoc(l["resupply"].S); else Tiep(false); return; } }
            float phan = Mathf.Clamp01(h.xaNhat / LaiGhe.Chang - h.chang); chang.text = l["title"].S; tienDo.style.width = Length.Percent(phan * 100); nuoc.text = $"{T["luong"].S} · {Mathf.RoundToInt(Mathf.Max(5, luong - (h.mat - matCu) - phan * l["cost"].F))}%"; if (Time.time > tinHet) tinRieng = null;
            trangThai.text = dung ? T["dangDung"].S : tinRieng ?? (h.pha == LaiGhe.Pha.Ngam ? T["quaRan"].S : h.doLuc > 1.2f ? T["dangDo"].S : h.tuLai ? T["tuLai"].S : h.trongGio ? T["gio"].S : h.QuaRan ? T["thang"].S : LaiGhe.Ran - h.Tai < 75 ? T["chonLuong"].S : T["ne"].S);
            U.Hien(nutNho, h.dung >= 2 || h.mat >= 30); ((Button)nutNho).text = T[h.tuLai ? "thoiNho" : "nho"].S; ((Button)nutDung).text = T[dung ? "di" : "dung"].S;
        }
        /// <summary>Tiếng, rung và chữ báo cho việc vừa xảy ra</summary>
        void Viec1()
        {
            var v = lai.vua; if (v == LaiGhe.Vua.Khong) return; lai.vua = LaiGhe.Vua.Khong; int an = D["SAFE_DEPTH"].I;
            if (v == LaiGhe.Vua.Da) { Sfx("thud"); sk.may.Rung(.9f, .4f); Tin(T["da"].S); } else if (v == LaiGhe.Vua.Xoay) { Sfx("wave"); sk.may.Rung(1.2f, .6f); Tin(T["xoay"].S); } else if (v == LaiGhe.Vua.Can) { Sfx("bad"); Sfx("wave"); sk.may.Rung(1.1f, .5f); Tin(string.Format(T["can"].S, lai.doSau), 3.4f); Sai("reef:leg" + (lai.chang + 1)); }
            else if (v == LaiGhe.Vua.DoXong) { Sfx(lai.doSau >= an ? "ok" : "miss"); Tin(lai.doSau >= 20 ? T["doSauXa"].S : string.Format(T[lai.doSau >= an ? "doSau" : "doCan"].S, lai.doSau), 3); } else if (v == LaiGhe.Vua.QuaRan) { Sfx("pop"); Tin(T["quaRan"].S, 3); }
        }
        public override void Ve(float dt)
        {
            if (b != B.Lai || lai == null || nhanLuong[0]?.panel == null) return; int an = D["SAFE_DEPTH"].I; var ten = D["LEGS"][lai.chang]["channels"];
            for (int i = 0; i < 3; i++)
            {
                var w = Web.T3(LaiGhe.XLuong[i], 1, -(lai.Dau + LaiGhe.Ran + 7)); var v = sk.may.Cam.WorldToViewportPoint(w); bool on = !lai.QuaRan && v.z > 0 && v.x is > .04f and < .96f && v.y is > .05f and < .86f; U.Hien(nhanLuong[i], on); if (!on) continue; int s = lai.Nay.sau[i]; var q = sk.LenPanel(w);
                nhanLuong[i].style.left = q.x; nhanLuong[i].style.top = q.y; nhanLuong[i].text = ten[i]["label"].S + (lai.biet[i] ? $" · {s} sải" : " · ?"); nhanLuong[i].EnableInClassList("luong-sau", lai.biet[i] && s >= an); nhanLuong[i].EnableInClassList("luong-can", lai.biet[i] && s < an);
            }
        }
        void HoiNuoc(string nhan) { Buoc = Nhom("quests", "VOYAGE_QUEST")["resupply"].S; U.Hien(banLai, false); U.Hien(banNuoc, true); banNuoc.Clear(); foreach (var n in nhanLuong) U.Hien(n, false); U.Nut(banNuoc, "nut", nhan, () => Tiep(true)); U.Nut(banNuoc, "nut nut-nhe", "Đi tiếp", () => Tiep(false)); }
        void Tiep(bool lay)
        {
            if (lai.pha != LaiGhe.Pha.Cho) return; if (lai.chang == D["LEGS"].Count - 1) { sanSang = false; b = B.GhiChep; Buoc = Nhom("quests", "VOYAGE_QUEST")["records"].S; g.DoiCanh(San.Ban, "ch1", "boi-canh/khoang-tau", GhiChep); return; }
            luong = Mathf.Clamp(luong - (lai.mat - matCu) - D["LEGS"][lai.chang]["cost"].F + (lay ? 45 : 0), 15, 100); matCu = lai.mat; U.Hien(banLai, true); U.Hien(banNuoc, false); lai.DiTiep(); VaoChang();
        }
        void GhiChep() { var c = Chu["voyage"]["records"]; var o = Ban(); U.L(o, "ban-tua lora", c["title"].S); ghep = new GhepO(this, U.O(o, "to-lon to-ghep"), D["WESTERN_RECORDS"], GhepO.Kieu.Hang, "records", c["fail"].S, () => Noi("recordsDone", () => Xong())); Noi("recordsIntro"); }

        public override J GoiY => b == B.Lai ? def["hints"] : Chu["voyage"][b == B.HaiDo ? "map" : "records"]["hints"]; public override bool DungGoiY => b == B.Lai && lai != null && (lai.pha != LaiGhe.Pha.Chay || dung || lai.tuLai); public override void DoiGoiY(int muc) { if (b != B.Lai && ghep != null) ghep.Sang = muc == 2 || nhoGiup; }
        public override bool GiupDuoc => b != B.Lai; public override void Giup() { nhoGiup = true; ghep.Sang = true; }
        public void Bot() { if (b != B.Lai) { ghep.DatDung(); return; } if (lai == null) return; lai.tuLai = true; if (lai.pha == LaiGhe.Pha.Cho) Tiep(true); }
        public void BotNhanh(float giay) { if (b == B.Lai && lai != null && sanSang) for (float t = 0; t < giay && lai.pha is LaiGhe.Pha.Chay or LaiGhe.Pha.Lui; t += 1 / 60f) lai.Buoc(1 / 60f); }
    }

    /// <summary>1C: chấm sáu điểm đo quanh vành rạn</summary>
    public class DoRan : HoatDong
    {
        List<Vector2> dich; readonly HashSet<int> thay = new(); int truot; VisualElement b, thanh; Label nhan, dem; readonly List<MeshRenderer> vang = new(); public override bool DungGoiY => thay.Count == dich.Count;
        public override void Vao()
        {
            dich = HinhBien.DiemDo(); b = Bang(); (nhan, thanh) = U.Thanh(b, "Điểm đo 0/6", 0); dem = U.L(b, "nho mo", ""); Dem(); sk.ChoBam = HinhBien.TrenVanh; sk.BamBien = Cham;
        }
        void Dem() { nhan.text = $"Điểm đo {thay.Count}/{dich.Count}"; thanh.style.width = Length.Percent(100f * thay.Count / dich.Count); dem.text = $"Chấm trượt: {truot}. Độ chính xác càng cao, EXP càng nhiều."; }
        void Cham(float x, float z)
        {
            if (g.Thoai.Dang || thay.Count == dich.Count) return; int k = Enumerable.Range(0, dich.Count).Where(i => !thay.Contains(i)).OrderBy(i => Vector2.Distance(dich[i], new(x, z))).First();
            if (Vector2.Distance(dich[k], new(x, z)) > ND.G["ch1Voyage"]["REEF_TOLERANCE"].F) { truot++; Sfx("miss"); sk.GoiSong(x, z, "#b23a2b"); Sai("reef:miss"); BaoSai(b, Loi); Dem(); return; }
            thay.Add(k); Sfx("pop"); sk.DatPhao(dich[k].x, dich[k].y, "#ff8a3d"); BaoSai(b, null); Dem(); foreach (var v in vang.Where(v => v && Vector3.Distance(Web.T3(v.transform.position), new(dich[k].x, v.transform.position.y, dich[k].y)) < .01f)) v.enabled = false;
            if (thay.Count < dich.Count) return; sk.BamBien = null; Sfx("ok"); sk.VeVien(dich, "#ffd36b"); float dung = (float)dich.Count / (dich.Count + truot); Hen(.9f, () => Noi("reefDone", () => Xong(dung)));
        }
        void ChiCho() { if (vang.Count == 0) for (int i = 0; i < dich.Count; i++) if (!thay.Contains(i)) vang.Add(sk.VongVang(dich[i].x, dich[i].y)); }
        public override void DoiGoiY(int muc) { if (muc == 2) ChiCho(); }
        public override bool GiupDuoc => true; public override void Giup() { nhoGiup = true; ChiCho(); }
        public void Bot() { if (thay.Count >= dich.Count) return; var p = dich[Enumerable.Range(0, dich.Count).First(i => !thay.Contains(i))]; Cham(p.x, p.y); }
    }

    /// <summary>Cuối chương 1: đặt địa danh lên Toàn đồ 1838</summary>
    public class ToanDo1838 : HoatDong
    {
        GhepO ghep; public override string NenAnh => "boi-canh/luu-tru-son-dau";
        public override void Vao() => ghep = new GhepO(this, Ban(), ND.G["ch1Voyage"]["MAP_1838"], GhepO.Kieu.ToanDo, "map1838", Loi, () => Noi("map1838Done", () => Xong()));
        public override void DoiGoiY(int muc) => ghep.Sang = muc == 2 || nhoGiup; public override bool GiupDuoc => true; public override void Giup() { nhoGiup = true; ghep.Sang = true; } public void Bot() => ghep.DatDung();
    }
}
