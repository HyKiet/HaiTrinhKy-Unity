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
        public override San San => San.Ban; public override string Khi => "ch1"; public override bool HudGon => b == B.Lai; public override string PhimNho => b != B.Lai ? "keoTha" : doNgang ? "doChi" : "laiGhe";
        public override void Vao() { b = B.HaiDo; Buoc = Nhom("quests", "VOYAGE_QUEST")["map"].S; var o = Ban(); U.L(o, "ban-tua lora", Chu["voyage"]["map"]["title"].S); ghep = new GhepO(this, o, D["OLD_MAP"], GhepO.Kieu.HaiDo, "map", Loi, XongHaiDo); }
        void XongHaiDo() { td.MoThe(1); b = B.Lai; g.DoiCanh(San.HaiTrinh, "haiTrinh", null, BatDauLai); }

        // ---------- Lái ghe, nhìn chéo xuống từ sau đuôi ghe ----------
        void BatDauLai()
        {
            lai = new LaiGhe(D["LEGS"], D["SAFE_DEPTH"].I, C["chang"]); Lop.Clear(); for (int i = 0; i < 3; i++) { nhanLuong[i] = U.L(Lop, "nhan-giay b", ""); nhanLuong[i].pickingMode = PickingMode.Ignore; }
            soLai = U.O(Lop, "lai-so"); chang = U.L(soLai, "lora b", ""); tienDo = U.O(U.O(soLai, "thanh-khung"), "thanh-ruot"); nuoc = U.L(soLai, "nho", "");
            banLai = U.O(Lop, "lai-ban"); trangThai = U.L(banLai, "lai-tin b", ""); void Lai(string s, Action<bool> dat) { var n = U.Nut(banLai, "nut lai-nut", s, null); n.RegisterCallback<PointerDownEvent>(_ => dat(true), TrickleDown.TrickleDown); n.RegisterCallback<PointerUpEvent>(_ => dat(false)); n.RegisterCallback<PointerCaptureOutEvent>(_ => dat(false)); }
            Lai("‹ A", v => nutTrai = v); Lai("W · " + T["buom"].S, v => nutNhanh = v); U.Nut(banLai, "nut nut-nhe", "S · " + T["do"].S, Do); Lai("D ›", v => nutPhai = v); banNuoc = U.O(Lop, "lai-ban hide"); var phu = U.O(Lop, "lai-phu"); nutNho = U.Nut(phu, "nut nut-nhe hide", T["nho"].S, () => { lai.tuLai = !lai.tuLai; if (lai.tuLai) nhoGiup = true; }); nutDung = U.Nut(phu, "nut nut-nhe", T["dung"].S, () => dung = !dung);
            var h = sk.haiTrinh; foreach (var n in new[] { "Phao", "Ran", "Con" }) h[n].gameObject.SetActive(false); sk.bienHaiTrinh.gameObject.SetActive(true); sk.ghe.localScale = Vector3.one; sk.may.tuDat = May; VaoChang();
        }
        bool nutTrai, nutPhai, nutNhanh;
        void VaoChang()
        {
            int c = lai.chang; daDo = false; var l = D["LEGS"][c]; phaCu = lai.pha; sanSang = true; vet.Clear(); zoom = 1.7f; mayMoi = true; Buoc = string.Format(Chu["voyage"]["sail"].S, c + 1, D["LEGS"].Count); DungCanhBien(c); var loi = c == 0 ? ND.Nhip("mapDone") : new List<Cau>(); loi.Add(new Cau("caiThuyen", "calm", l["line"].S));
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

        // Mỗi chặng một thời khắc: sáng sớm, hoàng hôn, đêm giông. Nước sâu, vừa, cạn, ánh trời, nắng, độ sáng, hướng nắng, màu trời xa
        static readonly (string sau, string vua, string can, string anh, string nang, float manh, Vector3 huong, string mu)[] Troi =
        {
            ("#0d3a5c", "#137a86", "#5fd0bf", "#ffe3b0", "#fff0cf", .95f, new(-62, 74, 40), "#a9d3d6"), ("#1d2350", "#27566f", "#54a7a2", "#ff9c77", "#ffbe8c", .9f, new(-80, 52, 30), "#c98a8c"), ("#191a3d", "#1f3f58", "#3f8d92", "#b889b4", "#b4bff2", .55f, new(-58, 70, 36), "#2c3659")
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
                for (int i = 0; i < cay; i++) { float a = i * 2.4f + hat, q = r * (.12f + .5f * Mathf.Sqrt((i + .5f) / cay)); Vat(i % 3 == 2 ? "CayBangVuong" : i % 3 == 1 ? "CayPhongBa2" : "CayPhongBa", x + Mathf.Cos(a) * q, d + Mathf.Sin(a) * q, co ? 1.6f : .8f, .62f + .3f * R(), R() * 360); }
                for (int i = 0; i < 4; i++) { float a = i * 1.7f + hat * .3f; Khoi(DungDao.Da(r * .15f, hat + i, true), x + Mathf.Cos(a) * r * 1.03f, d + Mathf.Sin(a) * r * 1.03f); }
                foreach (var v in o["vat"]) Vat(v["ten"].S, x + v["x"].F, d + v["d"].F, v["y"].F, v["s"].F, v["ry"].F);
            }
            foreach (var o in ch.da) Da(o.x, o.d, o.r, true); foreach (var o in C["chang"][c]["dao"]) Dao(o);
            // Dải rạn chắn ngang, chừa ba luồng; mỗi luồng hai phao cờ
            for (float x = -108; x <= 108; x += 6.6f) { float gan = LaiGhe.XLuong.Min(l => Mathf.Abs(x - l)); if (gan > LaiGhe.NuaLuong + 3.2f) Da(x, LaiGhe.Ran + (R() - .5f) * 5, 4.4f + R() * 1.6f, true); }
            foreach (var x in LaiGhe.XLuong) foreach (int s in new[] { -1, 1 }) { var t = Object.Instantiate(sk.haiTrinh["Phao"], goc); t.gameObject.SetActive(true); t.SetPositionAndRotation(Web.T3(x + s * LaiGhe.NuaLuong, 0, -(dau + LaiGhe.Ran - 7)), Web.Q(0, s == 1 ? 0 : Mathf.PI, 0)); t.localScale = Vector3.one * 1.15f; noi.Add(t); }
            for (int i = 0; i < 5; i++) { var t = Hinh.Tao("HaiAu", Hinh.HaiAu, sk.vatSang, Web.Mau("#fdf8ee"), goc); t.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; chim.Add(t.transform); }
            day = new GameObject("DayDo").transform; day.SetParent(goc, false); var q2 = Hinh.Tao("Day", Hinh.Hop, sk.vatSang, Web.Mau("#ffe4a8"), day).transform; q2.localPosition = Vector3.right * 2; q2.localScale = new(4, .16f, .16f); q2 = Hinh.Tao("Chi", Hinh.Cau, sk.vatSang, Web.Mau("#fff3cf"), day).transform; q2.localPosition = Vector3.right * 4; q2.localScale = Vector3.one * .8f;

            var k = Troi[c]; sk.MauBien(k.sau, k.vua, k.can, k.anh); sk.bienHaiTrinh.transform.position = Web.T3(0, 0, -dau - 170); DatNang(c); sk.DatMua(c == 2, c == 2 ? .5f : 1);
            soDa = Mathf.Min(40, da.Count); var a40 = new Vector4[40]; for (int i = 0; i < soDa; i++) a40[i] = da[i]; Shader.SetGlobalVectorArray("_HTDa", a40); var xo = new Vector4[4]; for (int i = 0; i < ch.xoay.Length && i < 4; i++) xo[i] = new(ch.xoay[i].x, -(dau + ch.xoay[i].d), ch.xoay[i].r); Shader.SetGlobalVectorArray("_HTXoay", xo); var gi = new Vector4[4]; for (int i = 0; i < ch.gio.Length && i < 4; i++) gi[i] = new(ch.gio[i].x, -(dau + ch.gio[i].d), ch.gio[i].w, ch.gio[i].l); Shader.SetGlobalVectorArray("_HTGio", gi);
            Shader.SetGlobalVectorArray("_HTLuong", Enumerable.Range(0, 3).Select(i => new Vector4(LaiGhe.XLuong[i], -(dau + LaiGhe.Ran), ch.sau[i] < D["SAFE_DEPTH"].I ? 1 - ch.sau[i] * .1f : 0)).ToArray());
        }
        void DatNang(int c) { var k = Troi[c]; sk.nang.color = Web.Mau(k.nang); sk.nang.intensity = k.manh; sk.nang.transform.rotation = Quaternion.LookRotation(-Web.T3(k.huong)); sk.nang.shadowStrength = .8f; RenderSettings.fogColor = sk.may.Cam.backgroundColor = Web.Mau(k.mu); }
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
            for (int i = 0; i < chim.Count; i++) { float a = t * (.22f + .03f * i) + i * 1.9f; var w = new Vector3(Mathf.Cos(a) * (22 + 5 * i), 8 + i * 1.3f, -h.d - 34 + Mathf.Sin(a) * (17 + 4 * i)); chim[i].SetPositionAndRotation(Web.T3(w), Quaternion.LookRotation(Web.T3(-Mathf.Sin(a), 0, Mathf.Cos(a)))); chim[i].localScale = new(1.3f, 1.3f * (1 + 1.6f * Mathf.Sin(t * 7 + i * 2)), 1.3f); }

            zoom = Mathf.Lerp(zoom, h.pha == LaiGhe.Pha.Ngam ? 1.35f : g.Thoai.Dang ? 1.18f : 1, 1 - Mathf.Exp(-1.6f * dt)); var muon = new Vector2(h.x * .72f + mui.x * 5, h.d + 11 + mui.y * 4); mayCho = mayMoi ? muon : Vector2.Lerp(mayCho, muon, 1 - Mathf.Exp(-3.2f * dt)); mayMoi = false;
            // Nghiêng chừng 32 độ: thấy sườn đảo, cánh buồm và đường đi phía trước
            c.fieldOfView = 40; c.transform.position = Web.T3(mayCho.x, 31 * zoom, -mayCho.y + 49 * zoom); c.transform.LookAt(Web.T3(mayCho.x, 0, -mayCho.y)); RenderSettings.fogStartDistance = 85 * zoom; RenderSettings.fogEndDistance = 290 * zoom;
        }
        float nghieng, huongCu;
        /// <summary>Phím S: tới gần rạn thì chuyển sang góc ngang để thả chì; còn xa thì chỉ báo nước sâu</summary>
        void Do() { if (doNgang) { ThaChi(); return; } if (dung || g.Thoai.Dang || lai.pha != LaiGhe.Pha.Chay || lai.doLuc > 0) return; if (GanRan) { MoDo(); return; } lai.Do(); Sfx("click"); }

        // ---------- Dò luồng, nhìn ngang ----------
        static readonly float[] XDo = { -20, 0, 20 }; ThaDo tha; MatCat mc; bool doNgang, chuyen, daDo; VisualElement lopDo, nutVe; readonly Label[] nhanDo = new Label[3]; string buocCu;
        bool GanRan => !lai.QuaRan && lai.pha == LaiGhe.Pha.Chay && LaiGhe.Ran - lai.Tai < 62;
        /// <summary>Nháy tối thật nhanh rồi đổi góc máy</summary>
        void Chuyen(Action giua) { chuyen = true; var m = U.O(Lop, "man-chuyen"); m.schedule.Execute(() => m.AddToClassList("man-toi")).StartingIn(20); Hen(.36f, () => { giua(); m.BringToFront(); m.RemoveFromClassList("man-toi"); chuyen = false; Hen(.4f, () => m.RemoveFromHierarchy()); }); }
        void MoDo()
        {
            if (chuyen || doNgang) return; daDo = true; Sfx("wave", .6f); Chuyen(() =>
            {
                doNgang = true; goc.gameObject.SetActive(false); foreach (var e in new[] { banLai, soLai, nutNho, nutDung }) e.style.display = DisplayStyle.None; foreach (var n in nhanLuong) U.Hien(n, false); the?.RemoveFromHierarchy(); the = null; sk.DatMua(false, 1); lopDo = U.O(Lop, "phu-ve"); lopDo.pickingMode = PickingMode.Ignore; int an = D["SAFE_DEPTH"].I; var ten = D["LEGS"][lai.chang]["channels"];
                tha = ThaDo.BaLuong(lai.Nay.sau, XDo); tha.x = -10; mc = new MatCat(sk, lopDo, tha, lai.chang, an, false); for (int i = 0; i < 3; i++) { mc.kenh.Add(new MatCat.Kenh { x = XDo[i], nua = 11, sau = lai.Nay.sau[i], daMo = lai.biet[i], mo = lai.biet[i] ? 1 : 0 }); nhanDo[i] = U.L(lopDo, "nhan-giay b", ten[i]["label"].S); nhanDo[i].pickingMode = PickingMode.Ignore; }
                sk.may.tuDat = mc.May; DoRan.BanLai(lopDo, ThaChi, v => nutTrai = v, v => nutPhai = v, T["tha"].S); nutVe = U.Nut(lopDo, "nut do-ve", T["veLai"].S, DongDo); buocCu = Buoc; Buoc = string.Format(T["buocDo"].S, an);
            });
        }
        void DongDo()
        {
            if (chuyen || !doNgang) return; Sfx("click"); Chuyen(() =>
            {
                doNgang = false; nutTrai = nutPhai = false; mc.Bo(); mc = null; lopDo.RemoveFromHierarchy(); goc.gameObject.SetActive(true); foreach (var e in new[] { banLai, soLai, nutNho, nutDung }) e.style.display = StyleKeyword.Null; Buoc = buocCu; DatNang(lai.chang); sk.DatMua(lai.chang == 2, 1); sk.may.tuDat = May; mayMoi = true; zoom = 1.25f; vet.Clear();
                lai.d = Mathf.Min(lai.d, lai.Dau + LaiGhe.Ran - 44); lai.toc = 5; int s = lai.LuongSau; if (lai.biet[s]) Tin(string.Format(T["vaoLuong"].S, D["LEGS"][lai.chang]["channels"][s]["label"].S), 6);
            });
        }
        void ThaChi() { if (chuyen || !doNgang || g.Thoai.Dang) return; if (tha.Tha()) Sfx("click"); }
        public override void PhimCach() { if (!doNgang) return; if (lai.biet[lai.LuongSau] && tha.pha == ThaDo.Pha.Cho) DongDo(); else ThaChi(); }
        void KhungDo(float dt)
        {
            var k = Keyboard.current; tha.lai = (nutPhai || k != null && (k.dKey.isPressed || k.rightArrowKey.isPressed) ? 1 : 0) - (nutTrai || k != null && (k.aKey.isPressed || k.leftArrowKey.isPressed) ? 1 : 0); if (k != null && (k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame)) ThaChi(); tha.Buoc(dt); nutVe.EnableInClassList("do-ve-sang", lai.biet[lai.LuongSau]);
            var v = tha.vua; tha.vua = ThaDo.Vua.Khong; if (v != ThaDo.Vua.Cham) return; mc.Cham(); int an = D["SAFE_DEPTH"].I, i = Array.FindIndex(XDo, x => Mathf.Abs(x - tha.x) < 6);
            if (i < 0) { Sfx("miss"); mc.Bao(T["mepRan"].S, false); return; } lai.biet[i] = mc.kenh[i].daMo = true; bool tot = lai.Nay.sau[i] >= an; Sfx(tot ? "ok" : "thud"); mc.Bao(string.Format(T[tot ? "doSau" : "doCan"].S, lai.Nay.sau[i]), tot); if (tot) Buoc = T["buocVe"].S;
        }
        void VeDo(float dt)
        {
            mc.Khung(dt); int an = D["SAFE_DEPTH"].I; var ten = D["LEGS"][lai.chang]["channels"]; for (int i = 0; i < 3; i++) { bool biet = lai.biet[i]; int s = lai.Nay.sau[i]; var q = sk.LenPanel(mc.Cho(XDo[i], !biet ? 8 : s < 12 ? s + 2.2f : 7)); nhanDo[i].style.left = q.x; nhanDo[i].style.top = q.y; nhanDo[i].text = ten[i]["label"].S + (biet ? $" · {s} sải" : " · ?"); nhanDo[i].EnableInClassList("luong-sau", biet && s >= an); nhanDo[i].EnableInClassList("luong-can", biet && s < an); }
        }
        void Tin(string s, float giay = 2.6f) { tinRieng = s; tinHet = Time.time + giay; }
        public override void Khung(float dt)
        {
            if (b != B.Lai || !sanSang || chuyen) return; if (doNgang) { KhungDo(dt); return; } if (!daDo && !lai.tuLai && GanRan && LaiGhe.Ran - lai.Tai < 50) { MoDo(); return; } var k = Keyboard.current; lai.trai = nutTrai || k != null && (k.aKey.isPressed || k.leftArrowKey.isPressed); lai.phai = nutPhai || k != null && (k.dKey.isPressed || k.rightArrowKey.isPressed); lai.nhanh = nutNhanh || k != null && (k.wKey.isPressed || k.upArrowKey.isPressed); if (k != null && (k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame)) Do();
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
            if (doNgang && mc != null) { VeDo(dt); return; } if (b != B.Lai || lai == null || nhanLuong[0]?.panel == null) return; int an = D["SAFE_DEPTH"].I; var ten = D["LEGS"][lai.chang]["channels"];
            for (int i = 0; i < 3; i++)
            {
                var w = Web.T3(LaiGhe.XLuong[i], 6, -(lai.Dau + LaiGhe.Ran)); var v = sk.may.Cam.WorldToViewportPoint(w); bool on = !lai.QuaRan && v.z > 0 && v.x is > .04f and < .96f && v.y is > .05f and < .86f; U.Hien(nhanLuong[i], on); if (!on) continue; int s = lai.Nay.sau[i]; var q = sk.LenPanel(w);
                nhanLuong[i].style.left = q.x; nhanLuong[i].style.top = q.y; nhanLuong[i].text = ten[i]["label"].S + (lai.biet[i] ? $" · {s} sải" : " · ?"); nhanLuong[i].EnableInClassList("luong-sau", lai.biet[i] && s >= an); nhanLuong[i].EnableInClassList("luong-can", lai.biet[i] && s < an);
            }
        }
        void HoiNuoc(string nhan) { Buoc = Nhom("quests", "VOYAGE_QUEST")["resupply"].S; U.Hien(banLai, false); U.Hien(banNuoc, true); banNuoc.Clear(); foreach (var n in nhanLuong) U.Hien(n, false); U.Nut(banNuoc, "nut", nhan, () => Tiep(true)); U.Nut(banNuoc, "nut nut-nhe", "Đi tiếp", () => Tiep(false)); }
        void Tiep(bool lay)
        {
            if (lai.pha != LaiGhe.Pha.Cho) return; if (lai.chang == D["LEGS"].Count - 1) { sanSang = false; b = B.GhiChep; Buoc = Nhom("quests", "VOYAGE_QUEST")["records"].S; g.DoiCanh(San.Ban, "ch1", "bien", GhiChep); return; }
            luong = Mathf.Clamp(luong - (lai.mat - matCu) - D["LEGS"][lai.chang]["cost"].F + (lay ? 45 : 0), 15, 100); matCu = lai.mat; U.Hien(banLai, true); U.Hien(banNuoc, false); lai.DiTiep(); VaoChang();
        }
        void GhiChep() { var c = Chu["voyage"]["records"]; var o = Ban(); U.L(o, "ban-tua lora", c["title"].S); ghep = new GhepO(this, U.O(o, "to-lon to-ghep"), D["WESTERN_RECORDS"], GhepO.Kieu.Hang, "records", c["fail"].S, () => Noi("recordsDone", () => Xong())); Noi("recordsIntro"); }

        public override J GoiY => b == B.Lai ? def["hints"] : Chu["voyage"][b == B.HaiDo ? "map" : "records"]["hints"]; public override bool DungGoiY => b == B.Lai && lai != null && (lai.pha != LaiGhe.Pha.Chay || dung || lai.tuLai); public override void DoiGoiY(int muc) { if (b != B.Lai && ghep != null) ghep.Sang = muc == 2 || nhoGiup; }
        public override bool GiupDuoc => b != B.Lai; public override void Giup() { nhoGiup = true; ghep.Sang = true; }
        public void Bot() { if (b != B.Lai) { ghep.DatDung(); return; } if (lai == null || chuyen) return; if (doNgang) { if (tha.pha != ThaDo.Pha.Cho) return; int s = lai.LuongSau; if (lai.biet[s]) { DongDo(); return; } tha.x = XDo[s]; tha.v = 0; ThaChi(); return; } if (!daDo && GanRan) { MoDo(); return; } lai.tuLai = true; if (lai.pha == LaiGhe.Pha.Cho) Tiep(true); }
        public void BotNhanh(float giay) { if (b == B.Lai && lai != null && sanSang) for (float t = 0; t < giay && !doNgang && !chuyen && (daDo || !GanRan) && lai.pha is LaiGhe.Pha.Chay or LaiGhe.Pha.Lui; t += 1 / 60f) lai.Buoc(1 / 60f); }
    }

    /// <summary>1C: đo rạn, nhìn ngang: thả chì trúng sáu mỏm san hô, rồi sáu điểm nối thành vành rạn trên sa bàn</summary>
    public class DoRan : HoatDong
    {
        static J C => ND.G["doRan"]; ThaDo tha; MatCat mc; readonly HashSet<int> thay = new(); int truot; bool xong, nutTrai, nutPhai; List<Vector2> dich; Vector2[] mom; VisualElement banNho; readonly List<Transform> vang = new(); int goiY;
        public override San San => San.HaiTrinh; public override string Khi => "haiTrinh"; public override bool HudGon => true; public override bool AnHud => xong; public override bool DungGoiY => xong;
        public override void Vao()
        {
            foreach (var n in new[] { "Phao", "Ran", "Con" }) sk.haiTrinh[n].gameObject.SetActive(false); dich = HinhBien.DiemDo(); mom = C["mom"].Select(m => new Vector2(m[0].F, m[1].F)).ToArray(); Lop.Clear(); tha = ThaDo.VanhRan(C); tha.x = mom[0].x + 8; mc = new MatCat(sk, Lop, tha, 3, 0, true); sk.may.tuDat = mc.May; Dem();
            BanLai(Lop, Tha, v => nutTrai = v, v => nutPhai = v, C["tha"].S); banNho = U.O(Lop, "ban-nho"); banNho.pickingMode = PickingMode.Ignore; banNho.generateVisualContent += VeBanNho;
        }
        /// <summary>Hàng nút dưới đáy, dùng chung với cảnh dò luồng của hải trình</summary>
        public static VisualElement BanLai(VisualElement cha, Action tha, Action<bool> trai, Action<bool> phai, string chu)
        {
            var b = U.O(cha, "do-ban"); void Lai(string s, Action<bool> dat) { var n = U.Nut(b, "nut lai-nut", s, null); n.RegisterCallback<PointerDownEvent>(_ => dat(true), TrickleDown.TrickleDown); n.RegisterCallback<PointerUpEvent>(_ => dat(false)); n.RegisterCallback<PointerCaptureOutEvent>(_ => dat(false)); }
            Lai("‹ A", trai); U.Nut(b, "nut", chu, tha); Lai("D ›", phai); return b;
        }
        void Dem() => Buoc = string.Format(C["buoc"].S, thay.Count, mom.Length);
        void VeBanNho(MeshGenerationContext m)
        {
            var p = m.painter2D; var r = m.visualElement.contentRect; var v = HinhBien.Ran(); var o = r.center; float R = r.width * .34f; Vector2 Cho(int i) => o + (dich[i] - new Vector2(v.x, v.z)) / v.r * R;
            p.lineWidth = 9; p.strokeColor = Web.Mau("#e79a63", .28f); p.BeginPath(); var vanh = HinhBien.Vanh(); for (int i = 0; i <= vanh.Count; i++) { var q = o + (vanh[i % vanh.Count] - new Vector2(v.x, v.z)) / v.r * R; if (i == 0) p.MoveTo(q); else p.LineTo(q); } p.Stroke(); p.lineWidth = 4; p.strokeColor = Web.Mau("#ffd36b"); for (int i = 0; i < dich.Count; i++) { int j = (i + 1) % dich.Count; if (!thay.Contains(i) || !thay.Contains(j)) continue; p.BeginPath(); p.MoveTo(Cho(i)); p.LineTo(Cho(j)); p.Stroke(); }
            for (int i = 0; i < dich.Count; i++) { p.fillColor = Web.Mau(thay.Contains(i) ? "#ffd36b" : "#f3e6c8", thay.Contains(i) ? 1 : .35f); p.BeginPath(); p.Arc(Cho(i), thay.Contains(i) ? 9 : 6, 0, 360); p.Fill(); }
        }
        void Tha() { if (xong || g.Thoai.Dang) return; if (tha.Tha()) Sfx("click"); }
        public override void PhimCach() => Tha();
        public override void Khung(float dt)
        {
            if (xong) { tha.lai = 0; tha.Buoc(dt); return; } var k = Keyboard.current; tha.lai = (nutPhai || k != null && (k.dKey.isPressed || k.rightArrowKey.isPressed) ? 1 : 0) - (nutTrai || k != null && (k.aKey.isPressed || k.leftArrowKey.isPressed) ? 1 : 0); if (k != null && (k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame)) Tha(); tha.Buoc(dt); var v = tha.vua; tha.vua = ThaDo.Vua.Khong;
            if (v != ThaDo.Vua.Cham) return; mc.Cham(); Sfx("thud", .7f); int i = Array.FindIndex(mom, m => Mathf.Abs(m.x - tha.x) < ThaDo.NuaMom);
            if (i < 0) { truot++; Sfx("miss"); Sai("reef:miss"); mc.Bao(string.Format(C["truot"].S, tha.ketQua), false); return; } if (!thay.Add(i)) { mc.Bao(C["roi"].S, false); return; }
            Sfx("ok"); mc.Bao(string.Format(C["trung"].S, tha.ketQua), true); Dem(); banNho.MarkDirtyRepaint(); CoPhao(i); if (i < vang.Count && vang[i]) vang[i].gameObject.SetActive(false); if (thay.Count < mom.Length) return; xong = true; Hen(1.8f, VeSaBan);
        }
        void CoPhao(int i) { var t = Object.Instantiate(sk.haiTrinh["Phao"], mc.goc); t.gameObject.SetActive(true); t.position = Web.T3(mom[i].x, 0, -2.4f); t.localScale = Vector3.one * .8f; var d = Hinh.Tao("Moc", Hinh.Cau, sk.vatSang, new Color(2.2f, 1.5f, .5f), mc.goc).transform; d.position = Web.T3(mom[i].x, -mom[i].y * MatCat.Sai + .3f, 0); d.localScale = Vector3.one * .8f; }
        /// <summary>Đủ sáu điểm: về sa bàn xem vành rạn khép lại</summary>
        void VeSaBan() => g.DoiCanh(San.SaBan, "ch1", null, () =>
        {
            Lop.Clear(); mc = null; sk.MoLaBan(false); sk.LamMoiSaBan(def["focus"].S, false); var v = HinhBien.Ran(); var giua = new Vector3(v.x + Mathf.Sin(.7f) * v.r * .5f, SanKhau.SEA, v.z + Mathf.Cos(.7f) * v.r * .5f); sk.may.Luot(giua, v.r * 6.6f, 2.2f, null, .5f); for (int i = 0; i < dich.Count; i++) { int k = i; Hen(.7f + i * .22f, () => { Sfx("pop"); sk.DatPhao(dich[k].x, dich[k].y, "#ff8a3d"); }); }
            Hen(2.3f, () => { Sfx("ok"); sk.VeVien(HinhBien.Vanh(), "#ffb02e", true); }); float dung = (float)mom.Length / (mom.Length + truot); Hen(3.6f, () => Noi("reefDone", () => Xong(dung)));
        });
        public override void Ve(float dt)
        {
            if (mc == null) return; mc.Khung(dt); if (goiY > 0 && vang.Count == 0) for (int i = 0; i < mom.Length; i++) { var r = Hinh.Tao("Dich", Hinh.Vong(.72f), sk.vatMo, Web.Mau("#ffd36b", .9f), mc.goc).transform; r.rotation = Quaternion.Euler(90, 0, 0); r.position = Web.T3(mom[i].x, -mom[i].y * MatCat.Sai + .6f, .6f); r.gameObject.SetActive(!thay.Contains(i)); vang.Add(r); }
            foreach (var r in vang) if (r) r.localScale = Vector3.one * (1.7f + .25f * Mathf.Sin(Time.time * 4));
        }
        public override void DoiGoiY(int muc) { if (muc == 2) goiY = 2; }
        public override bool GiupDuoc => !xong; public override void Giup() { nhoGiup = true; goiY = 2; }
        public void Bot() { if (xong || mc == null) return; tha.gio = 0; if (tha.pha != ThaDo.Pha.Cho) return; int i = Enumerable.Range(0, mom.Length).First(k => !thay.Contains(k)); tha.x = mom[i].x; tha.v = 0; Tha(); }
    }

    /// <summary>Cuối chương 1: đặt địa danh lên Toàn đồ 1838</summary>
    public class ToanDo1838 : HoatDong
    {
        GhepO ghep; public override string CanhNen => "phong";
        public override void Vao() => ghep = new GhepO(this, Ban(), ND.G["ch1Voyage"]["MAP_1838"], GhepO.Kieu.ToanDo, "map1838", Loi, () => Noi("map1838Done", () => Xong()));
        public override void DoiGoiY(int muc) => ghep.Sang = muc == 2 || nhoGiup; public override bool GiupDuoc => true; public override void Giup() { nhoGiup = true; ghep.Sang = true; } public void Bot() => ghep.DatDung();
    }
}
