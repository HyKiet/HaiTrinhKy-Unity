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
        B b; GhepO ghep; public LaiGhe lai; float luong = 100; LaiGhe.Pha phaCu; Label chang, tin, nuoc, trangThai; VisualElement tienDo, banLai, banNuoc, nutNho, nutDung; bool dung, sanSang; Transform day; LineRenderer vet; Transform goc; Label nhoChu, dungChu;
        public override San San => San.Ban; public override string NenAnh => "boi-canh/khoang-tau"; public override string Khi => "ch1";
        public override void Vao() { b = B.HaiDo; Buoc = Nhom("quests", "VOYAGE_QUEST")["map"].S; var o = Ban(); U.L(o, "ban-tua lora", Chu["voyage"]["map"]["title"].S); ghep = new GhepO(this, o, D["OLD_MAP"], GhepO.Kieu.HaiDo, "map", Loi, XongHaiDo); }
        void XongHaiDo() { td.MoThe(1); b = B.Lai; g.DoiCanh(San.HaiTrinh, "haiTrinh", null, BatDauLai); }

        // ---------- Lái ghe ----------
        void BatDauLai()
        {
            lai = new LaiGhe(D["LEGS"], D["SAFE_DEPTH"].I); Lop.Clear(); var so = U.O(Lop, "lai-so"); chang = U.L(so, "lora b", ""); tienDo = U.O(U.O(so, "thanh-khung"), "thanh-ruot"); nuoc = U.L(so, "nho", "");
            banLai = U.O(Lop, "lai-ban"); trangThai = U.L(banLai, "lai-tin b", ""); void Lai(string s, Action<bool> dat) { var n = U.Nut(banLai, "nut lai-nut", s, null); n.RegisterCallback<PointerDownEvent>(_ => dat(true), TrickleDown.TrickleDown); n.RegisterCallback<PointerUpEvent>(_ => dat(false)); n.RegisterCallback<PointerCaptureOutEvent>(_ => dat(false)); }
            Lai("‹ A", v => nutTrai = v); U.Nut(banLai, "nut nut-nhe", "S · Thả dây dò", Do); Lai("D ›", v => nutPhai = v); banNuoc = U.O(Lop, "lai-ban hide"); var phu = U.O(Lop, "lai-phu"); nutNho = U.Nut(phu, "nut nut-nhe hide", "Nhờ Cai thuyền", () => { lai.tuLai = !lai.tuLai; if (lai.tuLai) nhoGiup = true; }); nutDung = U.Nut(phu, "nut nut-nhe", "Tạm dừng", () => dung = !dung);
            var h = sk.haiTrinh; h["Phao"].gameObject.SetActive(false); h["Ran"].gameObject.SetActive(false); h["Con"].gameObject.SetActive(false); sk.may.tuDat = May; VaoChang();
        }
        bool nutTrai, nutPhai;
        void VaoChang()
        {
            int c = lai.chang; var l = D["LEGS"][c]; phaCu = lai.pha; sanSang = true; Buoc = string.Format(Chu["voyage"]["sail"].S, c + 1, D["LEGS"].Count); DungCanhBien(c); var loi = c == 0 ? ND.Nhip("mapDone") : new List<Cau>(); loi.Add(new Cau("caiThuyen", "calm", l["line"].S)); Noi(loi);
        }
        static readonly string[][] Troi = { new[] { "#ffedc1", "#063968" }, new[] { "#fce4c5", "#063968" }, new[] { "#ffba87", "#232758" } };
        void DungCanhBien(int c)
        {
            sk.DonTam(); goc = new GameObject("Chang").transform; goc.SetParent(sk.Tam, false); void Dat(string khuon, float x, float y, float z, float s, float ry) { var t = Object.Instantiate(sk.haiTrinh[khuon], goc); t.gameObject.SetActive(true); t.SetLocalPositionAndRotation(Web.T3(x, y, z), Web.Q(0, ry, 0)); t.localScale = Vector3.one * s; }
            foreach (var g in lai.cua.Skip(c * 3).Take(3)) foreach (int d in new[] { -1, 1 }) { Dat("Phao", g.x + d * (LaiGhe.Ho + 1.6f), 0, -g.d, 1.35f, d == 1 ? 0 : Mathf.PI); for (int i = 0; i < 8; i++) { float x = g.x + d * (LaiGhe.Ho + 5 + 6 * i); if (Mathf.Abs(x) <= 52) Dat("Ran", x, -.4f, -g.d + Mathf.Sin(i * 17) * 1.4f, 1.25f + .35f * Mathf.Sin(i * 7), i); } }
            float dau = -c * LaiGhe.Chang; if (c == 0) { Dat("Con", -77, -2, 6, 5.6f, .3f); Dat("Con", 66, -1, -36, 2.7f, -.35f); } Dat("Con", -83, -.9f, dau - 160, 2.85f, .46f); Dat("Con", 91, -1, dau - 244, 3.9f, .7f); if (c == 1) Dat("Con", -40, -1, dau - 392, 2.55f, -.27f); if (c == 2) { Dat("Con", 20, -1, dau - 396, 4.8f, .18f); Dat("Con", -38, -1, dau - 384, 2.8f, -.2f); }
            sk.bienHaiTrinh.transform.position = Web.T3(0, 0, dau - 130); var m = sk.bienHaiTrinh.material; m.SetColor("_Haze", Web.Mau(Troi[c][0])); m.SetColor("_Deep", Web.Mau(Troi[c][1])); sk.vomTroi.material.SetTexture("_BaseMap", sk.troi[c]); RenderSettings.fogColor = Web.Mau(Troi[c][0]);
            day = new GameObject("DayDo").transform; day.SetParent(goc, false); var q = Hinh.Tao("Day", Hinh.Hop, sk.vatSang, Web.Mau("#ffe4a8"), day).transform; q.localPosition = Vector3.down * 2; q.localScale = new(.08f, 4, .08f); q = Hinh.Tao("Chi", Hinh.Cau, sk.vatSang, Web.Mau("#474354"), day).transform; q.localPosition = Vector3.down * 4; q.localScale = Vector3.one * .48f;
            vet = new GameObject("Vet", typeof(LineRenderer)).GetComponent<LineRenderer>(); vet.transform.SetParent(goc, false); vet.transform.rotation = Quaternion.Euler(90, 0, 0); vet.alignment = LineAlignment.TransformZ; vet.sharedMaterial = sk.vatSang; vet.startColor = vet.endColor = Web.Mau("#ffce57"); vet.widthMultiplier = 2.3f; vet.positionCount = 0;
        }
        static float Em(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }
        void May(Camera c)
        {
            var h = lai; float len = h.pha == LaiGhe.Pha.Ngam ? Em(h.qua / 1.65f) * Em((4 - h.qua) / 1.45f) : 0, y = h.pha == LaiGhe.Pha.Lui ? .15f * Mathf.Sin(15 * h.qua) * Mathf.Exp(-h.qua) : 0, t = Time.time;
            var p = Web.T3(h.x, y + .12f * Mathf.Sin(t * 1.5f), -h.d); sk.ghe.SetPositionAndRotation(p, Web.Q(0, Mathf.PI / 2 - h.v * .065f, 0) * Quaternion.Euler(1.2f * Mathf.Sin(t * 1.1f), 0, h.v * .5f)); day.gameObject.SetActive(h.doLuc > 1.1f); day.SetPositionAndRotation(p + Web.T3(2.1f, 2, 3), Quaternion.Euler(0, 0, -20)); day.localScale = new(1, .05f + Mathf.Abs(Mathf.Sin(Mathf.PI * (h.doLuc - 1.1f) / 1.4f)), 1); vet.enabled = len > .13f;
            var cho = new Vector3(h.x * (1 - len), 12.6f + len * 478, -h.d + 29 + len * 198); var nhin = new Vector3(h.x * (1 - len) + h.v * .48f, 4.25f * (1 - len), -h.d - 9 + len * 173); c.fieldOfView = 54; c.transform.position = Web.T3(cho); c.transform.LookAt(Web.T3(nhin)); sk.vomTroi.transform.position = c.transform.position;
            float cao = len * 478; RenderSettings.fogStartDistance = 78 + cao * 1.4f; RenderSettings.fogEndDistance = 207 + cao * 1.6f; sk.bienHaiTrinh.material.SetVector("_Boat", new Vector4(h.x, -h.d, 0, 0));
        }
        void Do() { if (dung || lai.pha != LaiGhe.Pha.Chay || lai.doLuc > 0) return; lai.Do(); Sfx("click"); }
        public override void Khung(float dt)
        {
            if (b != B.Lai || !sanSang) return; var k = Keyboard.current; lai.trai = nutTrai || k != null && (k.aKey.isPressed || k.leftArrowKey.isPressed); lai.phai = nutPhai || k != null && (k.dKey.isPressed || k.rightArrowKey.isPressed); if (k != null && k.sKey.wasPressedThisFrame) Do();
            if (!dung) for (float t = dt; t > 0; t -= 1 / 60f) lai.Buoc(Mathf.Min(t, 1 / 60f)); var h = lai; var l = D["LEGS"][h.chang];
            if (phaCu != h.pha) { phaCu = h.pha; if (h.pha == LaiGhe.Pha.Lui) { Sfx("wave"); Sai("reef:leg" + (h.chang + 1)); } if (h.pha == LaiGhe.Pha.Ngam) { Sfx("ok"); int a = (int)(h.chang * LaiGhe.Chang / 3), n = (int)(LaiGhe.Chang / 3) + 1; vet.positionCount = n; for (int i = 0; i < n; i++) vet.SetPosition(i, Web.T3(h.vet[Mathf.Min(a + i, h.vet.Count - 1)], .42f, -(a + i) * 3)); } if (h.pha == LaiGhe.Pha.Cho) { if (l["resupply"].S != "") HoiNuoc(l["resupply"].S); else Tiep(false); return; } }
            float phan = Mathf.Clamp01(h.d / LaiGhe.Chang - h.chang); chang.text = l["title"].S; tienDo.style.width = Length.Percent(phan * 100); nuoc.text = $"Lương, nước · {Mathf.RoundToInt(luong - Mathf.Min(1, h.xaNhat / LaiGhe.Chang - h.chang) * l["cost"].F)}%";
            trangThai.text = dung ? "Đã dừng" : h.pha == LaiGhe.Pha.Ngam ? $"Đã vượt rạn · {l["title"].S}" : h.pha == LaiGhe.Pha.Lui ? "Chạm san hô · Ghe đang lùi" : h.doLuc > 1.96f ? "Đang thả chì…" : h.doLuc > 0 ? $"{h.doSau} sải · {(h.doSau < D["SAFE_DEPTH"].I ? "Nước cạn!" : "Nước sâu")}" : h.tuLai ? "Cai thuyền đang lái" : !h.ConCua ? "Đã qua rạn" : Mathf.Abs(h.Lech) < LaiGhe.Ho - 1 ? "Giữ thẳng" : h.Lech < 0 ? "Bẻ trái" : "Bẻ phải";
            U.Hien(nutNho, h.dung >= 2); ((Button)nutNho).text = h.tuLai ? "Tự lái" : "Nhờ Cai thuyền"; ((Button)nutDung).text = dung ? "Đi tiếp" : "Tạm dừng";
        }
        void HoiNuoc(string nhan) { Buoc = Nhom("quests", "VOYAGE_QUEST")["resupply"].S; U.Hien(banLai, false); U.Hien(banNuoc, true); banNuoc.Clear(); U.Nut(banNuoc, "nut", nhan, () => Tiep(true)); U.Nut(banNuoc, "nut nut-nhe", "Đi tiếp", () => Tiep(false)); }
        void Tiep(bool lay)
        {
            if (lai.pha != LaiGhe.Pha.Cho) return; if (lai.chang == D["LEGS"].Count - 1) { sanSang = false; b = B.GhiChep; Buoc = Nhom("quests", "VOYAGE_QUEST")["records"].S; g.DoiCanh(San.Ban, "ch1", "boi-canh/khoang-tau", GhiChep); return; }
            luong = Mathf.Min(100, luong - D["LEGS"][lai.chang]["cost"].F + (lay ? 45 : 0)); U.Hien(banLai, true); U.Hien(banNuoc, false); lai.DiTiep(); VaoChang();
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
