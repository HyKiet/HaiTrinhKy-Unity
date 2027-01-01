using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace HTK
{
    /// <summary>Bàn thẩm định: công văn trôi trên băng chuyền, soi kính lúp, đối chiếu bảng luật rồi đóng dấu (dùng cho 3A và 3C)</summary>
    public abstract partial class BanThamDinh : HoatDong
    {
        protected static J ChuSo => Chu["vanKho"];
        static J D => ND.G["ch3"]; protected abstract J Luat { get; } List<(J[] to, bool nhanh, string nhan)> Nhip;
        protected abstract List<(J[], bool, string)> ChonTo(); protected abstract void HetGiay(); protected virtual void Lot(string to) { }
        int r, d, muc; bool dangDong, giua, het; readonly List<VisualElement> vet = new(); float con, dai; VisualElement o, giay, bang; Label mucChu, dem; VisualElement loMuc, nut; Label cho; VisualElement han; J To => Nhip[r].to[d];
        public override bool DungGoiY => het || giua || dangDong;
        public override J GoiY => ChuSo[khuon == null ? "goiYSoi" : "goiYIn"];
        public override string PhimNho => khuon == null ? base.PhimNho : "dauMuc";
        protected bool Dung(J t) => Luat.Any(l => l["year"].I == t["year"].I && l["island"].S == t["island"].S && l["province"].S == t["province"].S && l["decree"].S == t["decree"].S);
        public override void Vao()
        {
            Nhip = ChonTo();
            muc = 0; o = Ban("ban-tham-dinh"); var t = U.O(o, "td-trai"); var l = U.O(t, "giay td-luat"); U.L(l, "b son lora", ChuSo["kiem"].S);
            foreach (var x in Luat)
            {
                U.L(l, "lora vk-moc", x["year"].S + "  ·  " + x["island"].S);
                U.L(l, "nho", x["province"].S + "  ·  " + x["decree"].S);
            }
            loMuc = U.O(t, "lo-muc hang gian");
            mucChu = U.L(loMuc, "b", "");
            var hang = U.O(loMuc, "hang");
            for (int i = 0; i < D["INK_CHARGES"].I; i++) vet.Add(U.O(hang, "vk-muc"));
            dem = U.L(t, "nho sang b", "");
            var p = U.O(o, "td-phai");
            han = U.O(p, "bang-chuyen");
            bang = U.O(han, "bang-chuyen-ruot");
            giay = U.O(p, "td-giay");
            cho = U.L(p, "nho sang giua-chu vk-nhac", ChuSo["nhac"].S);
            nut = U.O(p, "hang giua");
            duyetTo = U.Nut(nut, "nut nut-to vk-khay", ChuSo["duyet"].S, () => LayDau(true));
            loaiTo = U.Nut(nut, "nut nut-to nut-loai vk-khay", ChuSo["loai"].S, () => LayDau(false));
            VeMuc(); VeTo();
        }
        void VeMuc()
        {
            mucChu.text = ChuSo[muc == 0 ? "het" : "muc"].S;
            loMuc.EnableInClassList("lo-can", muc == 0);
            for (int i = 0; i < vet.Count; i++) vet[i].EnableInClassList("vk-day", i < muc);
        }
        void VeTo()
        {
            BoKeo(); CatKinh();
            giay.Clear(); var (to, nhanh, nhan) = Nhip[r]; dai = con = D["BELT_SECONDS"][nhanh ? "fast" : "normal"].F * (td.thuTha ? D["BELT_SECONDS"]["relaxedFactor"].F : 1); dem.text = string.Format(ChuSo["soTo"].S, nhan, d + 1, to.Length);
            U.Hien(cho, true); U.Hien(han, true);
            bang.EnableInClassList("vk-gap", false);
            bang.style.width = Length.Percent(100);
            U.Hien(nut, true); var t = To; var e = U.O(giay, "giay cong-van"); U.Vao(e, "ngang-trai");
            GanKinh(e, t);
            if (nhoGiup) U.L(giay, "sang giua-chu", "Hải âu: " + (Dung(t) ? "tờ này khớp bảng luật." : "tờ này sai tên tỉnh hoặc số hiệu."));
            dangDong = false;
        }

        Button duyetTo, loaiTo;
        VisualElement banSao, toDangGiu;
        int ngon = -1;
        Vector2 diemDau;

        public static bool? Khay(Vector2 p, Rect duyet, Rect loai) =>
            duyet.Contains(p) ? true : loai.Contains(p) ? false : null;

        void BoKeo()
        {
            var to = toDangGiu; int idGiu = ngon;
            toDangGiu = null; ngon = -1;
            banSao?.RemoveFromHierarchy(); banSao = null;
            if (to == null) return;
            to.RemoveFromClassList("vk-dang-keo");
            duyetTo.RemoveFromClassList("vk-nhan");
            loaiTo.RemoveFromClassList("vk-nhan");
            if (to.HasPointerCapture(idGiu)) to.ReleasePointer(idGiu);
        }

        void KeoCongVan(VisualElement to, J duLieu)
        {
            to.RegisterCallback<PointerDownEvent>(v =>
            {
                if (v.button != 0 || ngon >= 0 || dangDong || giua || het || g.Dung || g.Thoai.Dang) return;
                toDangGiu = to; ngon = v.pointerId; diemDau = v.position;
                DatBut(v.position);
                to.CapturePointer(ngon);
                v.StopPropagation();
            });
            to.RegisterCallback<PointerMoveEvent>(v =>
            {
                if (toDangGiu != to || v.pointerId != ngon) return;
                if (g.Dung || g.Thoai.Dang) { BoKeo(); return; }
                Vector2 p = v.position;
                if (dongBut != null) { KeBut(p); return; }
                if (banSao == null)
                {
                    if ((p - diemDau).sqrMagnitude < 64) return;
                    Sfx("paper");
                    CatKinh();
                    to.AddToClassList("vk-dang-keo");
                    banSao = U.O(o, "giay vk-to-keo");
                    banSao.pickingMode = PickingMode.Ignore;
                    var ten = U.L(banSao, "lora giua-chu", duLieu["title"].S);
                    ten.pickingMode = PickingMode.Ignore;
                }
                var viTri = o.WorldToLocal(p);
                banSao.style.left = viTri.x;
                banSao.style.top = viTri.y;
                var luaChon = Khay(p, duyetTo.worldBound, loaiTo.worldBound);
                duyetTo.EnableInClassList("vk-nhan", luaChon == true);
                loaiTo.EnableInClassList("vk-nhan", luaChon == false);
            });
            to.RegisterCallback<PointerUpEvent>(v =>
            {
                if (toDangGiu != to || v.pointerId != ngon) return;
                bool? luaChon = banSao == null ? null : Khay(v.position, duyetTo.worldBound, loaiTo.worldBound);
                BoKeo(); CatKinh();
                if (luaChon.HasValue && !g.Dung && !g.Thoai.Dang) LayDau(luaChon.Value);
            });
            to.RegisterCallback<PointerCancelEvent>(v => { if (to == toDangGiu && v.pointerId == ngon) BoKeo(); });
            to.RegisterCallback<PointerCaptureOutEvent>(v => { if (to == toDangGiu && v.pointerId == ngon) BoKeo(); });
        }

        public override void Ve(float dt)
        {
            if (g.Dung || g.Thoai.Dang) { BoKeo(); CatKinh(); CatDau(); }
        }
        void Dong(bool duyet, bool troi = false)
        {
            BoKeo(); CatKinh();
            if (dangDong || giua || het) return; if (!troi && muc <= 0) { Sfx("miss"); BaoSai(giay, "Dấu khô mực, không in được. Chấm dấu vào lọ mực đã."); return; } dangDong = true; var t = To; if (!troi) { muc--; VeMuc(); Sfx("stamp"); var m = U.L(giay.Q(null, "cong-van"), "dau-to b" + (duyet ? "" : " dau-loai"), duyet ? "DUYỆT" : "LOẠI"); U.Vao(m, "truoc-to"); }
            bool dung = Dung(t); if (duyet != dung) { Sai($"{(duyet ? "approve" : "reject")}:{t["id"].S}{(troi ? ":belt" : "")}"); loiCu = troi ? $"Tờ \"{t["title"].S}\" trôi qua mà chưa ai kiểm. {Loi}" : Loi; if (duyet) Lot(t["id"].S); } else loiCu = null; if (loiCu != null) BaoSai(giay, loiCu); Hen(troi ? .4f : .75f, Ke);
        }
        string loiCu;
        void Ke()
        {
            if (d + 1 < Nhip[r].to.Length) { d++; VeTo(); if (loiCu != null) BaoSai(giay, loiCu); return; } if (r + 1 >= Nhip.Count) { het = true; HetGiay(); return; }
            giua = true; U.Hien(cho, false); U.Hien(han, false); giay.Clear(); U.Hien(nut, false); var b = U.O(giay, "giay cong-van"); U.L(b, "tua lora giua-chu", ChuSo["tangToc"].S); U.Nut(b, "nut giua-nut", "Bắt đầu", () => { giua = false; r++; d = 0; VeTo(); });
        }
        public override void Khung(float dt) { if (het || giua || dangDong) return;
            if (khuon != null) { TangLuc(dt); return; }
            Soi();
            if (!DaDoc || toDangGiu != null) return;
            con -= dt; bang.EnableInClassList("vk-gap", con < dai * .3f); bang.style.width = Length.Percent(Mathf.Clamp01(con / dai) * 100); if (con <= 0) Dong(true, true); }
        public override bool GiupDuoc => !het;
        public override void Giup()
        {
            nhoGiup = true;
            if (giua || dangDong) return;
            if (khuon != null) { muc = 1; luc = .6f; InDau(); return; }
            daSoi = 3;
            DocLai();
            danhDau = To["fake"].S;
            cho.text = ChuSo[Dung(To) ? "goiYDuyet" : "goiYLoai"].S;
        }

        public virtual void Bot()
        {
            if (het || dangDong && !giua) return;
            if (giua) { giua = false; r++; d = 0; VeTo(); return; }
            if (khuon == null) { daSoi = 3; DocLai(); danhDau = To["fake"].S; LayDau(Dung(To)); return; }
            if (muc == 0) DiDau(loMuc.worldBound.center);
            luc = .58f; InDau();
        }
    }
    /// <summary>3A: đêm trước chuyến tàu 1956</summary>
    public partial class BangChuyen : BanThamDinh
    {
        protected override J Luat => Nhom("ch3", "RULES_1956"); protected override List<(J[], bool, string)> ChonTo() => new() { (SoVanKho.CongVan("DOCS_1956_A"), false, Chu["conveyor"]["rounds"][0].S), (SoVanKho.CongVan("DOCS_1956_B"), true, Chu["conveyor"]["rounds"][1].S) };
        protected override void Lot(string to) { if (!td.giayLot.Contains(to)) td.giayLot.Add(to); td.daSuaGiay = false; } protected override void HetGiay() => Noi("conveyorDone", () => Xong());
    }
    /// <summary>3C: hồ sơ 1961 và 1973, cuối cùng chồng ba lớp bản đồ</summary>
    public partial class HoSo6173 : BanThamDinh
    {
        bool chong; protected override J Luat => Nhom("ch3", "RULES_1961_1973"); protected override List<(J[], bool, string)> ChonTo() => new() { (SoVanKho.CongVan("DOCS_1961_1973"), true, Chu["records"]["round"].S) };
        SoVanKho so;
        J nam, noi;
        Label nhac;
        bool dangGhep;
        public override J GoiY => can != null ? ChuSo["goiYDo"] : dangGhep ? ChuSo["goiY"] : base.GoiY;
        public override string KhoaBuoc => dangGhep ? "records:" + so.So : base.KhoaBuoc;
        public override bool GiupDuoc => can != null || dangGhep || base.GiupDuoc;
        public override bool DungGoiY => can == null && !dangGhep && base.DungGoiY;
        public override string PhimNho => can != null ? "banSang" : so != null ? null : base.PhimNho;
        protected override void HetGiay()
        {
            so = new SoVanKho();
            g.Chuyen3("noiDay", MoSo);
        }

        public override void Giup()
        {
            if (can != null) { nhoGiup = true; CanTuDong(); return; }
            if (!dangGhep) { base.Giup(); return; }
            nhoGiup = true;
            NoiDungGhim();
        }

        void Luu() { if (!chong) return; chong = false; Noi("overlayDone", () => Xong()); }
        public override void Bot()
        {
            if (can != null) CanTuDong();
            else if (dangGhep) NoiDungGhim();
            else if (chong) Luu();
            else base.Bot();
        }
    }

    /// <summary>3B: đưa bia và con dấu lên bệ, sửa giấy lọt lưới nếu có, rồi nện bia ba nhát</summary>
    public partial class DungBia : CanhCan
    {
        protected override float Phuong => .5f; public override San San => San.DungBia; public override string Khi => "ngay";
        const float TruNen = .45f, Dinh = .95f, Lun = .36f; Transform be, bia, dau; Vector3 nBe, nBia, nDau; bool daDat, daDau, choSua, xong, briefXong; int nen; float choiLuc = -9, dauLuc = -9, dung; string cam; KimNhip kim; VisualElement b; Label ket, lunChu; MeshRenderer dauIn, bui; float buiLuc = -9; Quaternion biaXoay;
        public override bool DungGoiY => !laiXuong && dap == null && (xong || !briefXong); RaSoat soat;
        Transform dauCu, beCu, hom;
        Vector3 coDau;
        Vector3 choHom;
        static Vector3 DichHom => new(-2.25f, 0, .6f);
        Transform DatMau(string ten, Vector3 viTri, float goc = 0)
        {
            var mau = Resources.Load<GameObject>("VanKho/" + ten);
            if (!mau) return null;
            var t = UnityEngine.Object.Instantiate(mau, sk.Tam).transform;
            t.position = Web.T3(viTri);
            t.Rotate(Vector3.up, goc, Space.World);
            foreach (var r in t.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = sk.vatLieu;
            return t;
        }
        bool Lotluoi => soat.Con > 0 && !td.daSuaGiay;
        public override void Vao()
        {
            var c = sk.dungBia;
            bia = c["Bia"]; beCu = c["Be"]; dauCu = c["Dau"];
            soat = new RaSoat(td.giayLot);
            hom = c["ThungGo"];
            choHom = hom.position;
            hom.position += Web.T3(DichHom);
            nBe = Cho(beCu);
            nBia = new Vector3(8, 2.99f, -12.05f) + DichHom;
            nDau = new Vector3(10.2f, 2.6f, -12.6f) + DichHom;
            be = DatMau("BeDa", nBe) ?? beCu;
            dau = DatMau("DauVanKho", nDau) ?? dauCu;
            coDau = dau.localScale;
            if (be != beCu) beCu.gameObject.SetActive(false);
            if (dau != dauCu) dauCu.gameObject.SetActive(false);
            TaoPhoi();
            BoTriDao();
            DatVo(DatMau("DoNghe", nBe + new Vector3(4.25f, -.01f, -1.15f), -18));
            DatMau("DayCoc", nBe + new Vector3(-2.6f, -.01f, -3.45f), 6);
            bia.position = Web.T3(nBia); dau.position = Web.T3(nDau); biaXoay = Quaternion.identity;
            LenDao();
            sk.nang.color = Web.Mau("#fff0d1");
            sk.nang.shadowStrength = .68f;
            dauIn = Hinh.Tao("DauIn", Hinh.Vong(.62f, 4), sk.vatMo, Web.Mau("#c62a20", 0), sk.Tam); dauIn.transform.SetPositionAndRotation(Web.T3(nBe + new Vector3(-.55f, TruNen + .012f, .6f)), Quaternion.Euler(0, 45, 0)); dauIn.transform.localScale = Vector3.one * .42f; bui = Hinh.Tao("Bui", Hinh.Vong(.72f), sk.vatMo, Web.Mau("#e9dfc6", 0), sk.Tam); bui.transform.position = Web.T3(nBe + new Vector3(0, Dinh + .02f, -.35f));
            MoPhimLenDao();
        }
        void DatBia()
        {
            if (!DaLam || cam != "bia" || daDat || choSua) return; dai.gameObject.SetActive(false); DatXuong(); if (Lotluoi) { choSua = true; choiLuc = Time.time; Sfx("thud"); Sai("stele:leaked-document"); Xep(); CanBe(); Hen(1.6f, () => Noi(new Cau(ND.NguoiLo(id), "worried", Loi), BangSua)); return; }
            Sfx("thud"); MoCanBia();
        }
        void BangSua()
        {
            var to = soat.To;
            b = Bang("", true);
            U.L(b, "b son", string.Format(Chu["vanKho"]["con"].S, soat.Con));
            U.L(b, "", $"Tờ lọt lưới: <b>{to["title"].S}</b> · tỉnh {to["province"].S} · số hiệu {to["decree"].S}. Sai ở đâu?");
            var h = U.O(b, "hang boc");
            void Tra(string f)
            {
                if (!choSua || soat.To != to) return;
                if (!soat.Sua(f))
                {
                    Sfx("bad"); Sai("stele:fix:" + f); BaoSai(b, Chu["stele"]["wrong"].S);
                    return;
                }
                Lop.Clear(); Sfx("ok");
                if (soat.Con > 0) { BangSua(); return; }
                td.daSuaGiay = true;
                choSua = false;
                g.Bao(Chu["stele"]["fixed"].S);
                suaDung = null; TheoNguoi(); Xep();
            }
            U.Nut(h, "nut", "Sai tên tỉnh", () => Tra("province"));
            U.Nut(h, "nut", "Sai số hiệu sắc lệnh", () => Tra("decree"));
            suaDung = () => Tra(to["fake"].S);
        }
        Action suaDung;
        static J LoiVo => Chu["vanKho"];
        void DongDau()
        {
            if (!daDat || daDau) return;
            DatXuong(); daDau = true; dauLuc = Time.time;
            Hen(.4f, () => Sfx("stamp"));
            Xep();
            CanBe();
            Hen(1.1f, () => { if (!vo) CamVo(); else { TheoNguoi(); Xep(); } });
        }

        void CamVo()
        {
            if (!choVo) return;
            camVo = true;
            nguoi.rig.dang.Lam(DangLam.Kieu.Khieng);
            Sfx("click"); Xep();
        }

        void BatDauNen()
        {
            if (!camVo || kim != null) return;
            g.Chuyen3("nen", MoNhip);
        }
        void MoNhip()
        {
            CanBe();
            nhacLuc = Time.time;
            nguoi.rig.dang.Lam(DangLam.Kieu.Khong);
            nguoi.rig.Hold(PlayerRig.Tool.Mallet);
            b = Bang("", true);
            lunChu = U.L(b, "b", string.Format(LoiVo["nhip"].S, 0));
            kim = new KimNhip(b, td.thuTha ? .6f : .3f, 2.4f);
            ket = U.L(b, "nho b", "");
            U.Nut(b, "nut", LoiVo["nen"].S, Nen);
            Xep();
        }

        void Nen()
        {
            if (kim == null || xong || g.Dung || g.Thoai.Dang || Time.time - nhacLuc < .55f || Time.time - goLuc < .4f) return;
            bool ok = kim.Trung;
            ket.text = LoiVo[ok ? "trung" : "lechnhip"].S;
            ket.EnableInClassList("xanh", ok); ket.EnableInClassList("son", !ok);
            if (!ok) { Sfx("miss"); Sai("stele:hammer"); return; }
            Danh();
        }
        void Danh()
        {
            if (xong || Time.time - goLuc < .4f || Time.time - nhacLuc < .55f) return;
            goLuc = Time.time;
            nguoi.rig.Swing();
            Hen(.12f, Trung);
        }
        void Trung()
        {
            cua?.GiatMinh();
            nen++; Sfx("thud"); sk.may.Rung(.35f, .25f); buiLuc = Time.time;
            lunChu.text = string.Format(LoiVo["nhip"].S, nen);
            if (nen < 3) return;
            xong = true; Sfx("ok"); Lop.Clear(); Xep(); nguoi.rig.Hold(PlayerRig.Tool.None); nguoi.rig.dang.Lam(DangLam.Kieu.Mung); Nhin(nBe + Vector3.up * 1.3f, 9);
            Hen(.55f, () => g.Chuyen3("banDap", InBanDap));
        }
        public override void PhimCach() => Nen();
        static Vector3 Bam3(Vector3 a, Vector3 b, float k, float dt) => Vector3.Lerp(a, b, 1 - Mathf.Exp(-k * dt));
        public override void Khung(float dt) { if (laiXuong) Cheo(dt); else if (dap != null) dap.Khung(); else if (canBia) CanThang(dt); else if (dangLam) KhungDa(dt); else kim?.Khung(dt); }
        public override void Ve(float dt)
        {
            if (g.Dung || g.Thoai.Dang) dap?.Ngat();
            if (daDat) sk.nang.color = Color.Lerp(sk.nang.color,Web.Mau("#ffd39b"),dt*.35f);
            GioBien(dt);
            BuocChan();
            float t = Time.time; VeVo(t); cua?.Ve(dt); var ngoi = nBe + new Vector3(0, Dinh, -.35f); float len = 1, nghieng = 0, s = t - choiLuc; Vector3 den;
            if (daDat || canBia) den = ngoi + Vector3.up * (Lun * (1 - nen / 3f)); else if (choSua && s < 1.8f) { den = ngoi + Vector3.up * (Lun + .05f); nghieng = s < 1.1f ? Mathf.Sin(s * 17) * .07f * (1 + s * 3) : .55f; } else { den = nBia + (dangLam ? Vector3.up * 1.3f : Vector3.zero); len = 0; }
            var xoay = Web.Q(0, 0, nghieng);
            if (cam == "bia")
            {
                den = Web.T3(nguoi.rig.Vai + nguoi.transform.right * .17f + nguoi.transform.forward * .86f);
                xoay = nguoi.transform.rotation * Quaternion.Euler(0, 0, 90);
            }
            dung = Web.Bam(dung, len, 8, dt);
            bia.position = Web.T3(Bam3(Cho(bia), den, cam == "bia" ? 32 : 14, dt));
            biaXoay = Quaternion.Slerp(biaXoay, xoay, 1 - Mathf.Exp(-20 * dt));
            bia.rotation = biaXoay * Web.Q(-Mathf.PI / 2 * (1 - dung), 0, 0);
            if (canBia) bia.rotation *= Quaternion.Euler(lech.y*14,0,lech.x*14);
            bia.localScale = Bam3(bia.localScale,Vector3.one*(cam=="bia" ? .76f : 1),12,dt);
            var mark = nBe + new Vector3(-.55f, TruNen, .6f); float k = 10, d = t - dauLuc; Vector3 dd; if (daDau) { if (d < .35f) dd = mark + Vector3.up * 1.2f; else if (d < .5f) { dd = mark; k = 40; } else if (d < 1) dd = mark + Vector3.up * .9f; else dd = nBe + new Vector3(.75f, TruNen, .55f); } else if (cam == "dau")
            {
                dd = Web.T3(nguoi.rig.GiuaTay - Vector3.up * .23f);
                k = 32;
            }
            else dd = nDau;
            dau.localScale = Bam3(dau.localScale, coDau * (cam == "dau" ? .49f : daDau ? .68f : 1), 14, dt);
            dau.position = Web.T3(Bam3(Cho(dau), dd, k, dt));
            dauIn.material.SetColor("_BaseColor", Web.Mau("#c62a20", daDau ? Mathf.Clamp01((d - .4f) * 5) * .95f : 0)); float u = Mathf.Clamp01((t - buiLuc) / .6f); bui.enabled = u < 1; bui.transform.localScale = Vector3.one * (1.25f * (1 + u * 2.2f)); bui.material.SetColor("_BaseColor", Web.Mau("#e9dfc6", (1 - u) * .7f)); VeTau(t);
        }
        public override void Roi()
        {
            if (laiXuong || dap != null) sk.may.tuDat = null;
            dap?.Don();
            DonDa();
            if (hom) hom.position = choHom;
            if (dau) dau.localScale = coDau;
            if (dauCu && dauCu != dau) dauCu.gameObject.SetActive(true);
            if (beCu && beCu != be) beCu.gameObject.SetActive(true);
            if(deGiay) UnityEngine.Object.Destroy(deGiay);
            if(mauChan) UnityEngine.Object.Destroy(mauChan);
            if(mauChim) UnityEngine.Object.Destroy(mauChim);
            if (nguoi) { nguoi.rig.them=null; nguoi.Release(); }
            sk.nguoiBia = null;
            if (tauCu) tauCu.gameObject.SetActive(tauDaHien);
        }
        public override J GoiY => laiXuong ? LoiVo["goiYLai"] : dap != null ? LoiVo["goiYDap"] : canBia || dangLam && DaLam && BuocDay ? LenhPhu["goiY"] : dangLam ? LenhDa["goiY"] : choSua || kim != null ? Nhom("ch3", "STELE_HINTS")[choSua ? "sua" : "nen"]
            : LoiVo[choVo ? "goiYVo" : "goiYDi"];
        public override bool GiupDuoc => laiXuong || dap != null || briefXong && !xong;
        public override void Giup() { nhoGiup = true; if (laiXuong) hoLai = true; else if (dangLam) GiupDa(100); else Bot(); }
        public void Bot()
        {
            if (laiXuong) { botLai = Time.time+2; return; }
            if (dap != null) { dap.Giup(); return; }
            if (!briefXong || xong) return;
            if (dangLam) { if (Chuyen >= 1) GiupDa(4); return; }
            if (canBia) { mucCan.Chinh(-lech,0); return; }
            if (choSua) { suaDung?.Invoke(); return; }
            if (kim != null) { Danh(); return; }
            if (DiDuoc && !nguoi.Walking && sk.CacDiem.Count == 1) sk.CacDiem[0].lam();
        }
    }
}
